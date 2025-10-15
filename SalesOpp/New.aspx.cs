using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.DirectoryServices.AccountManagement;
using System.Configuration;
using System.IO;

public partial class Default2 : System.Web.UI.Page
{

    public bool CanEdit = false;
    public bool CanApprove = false;
    public bool CanQAApprove = false;
    int Recid = 0;
    private DataRepository _dataRepository;

    public Default2()
    {
        this._dataRepository = new DataRepository();
    }

    public List<string> GetGroupNames()
    {

        PrincipalContext pc = new PrincipalContext(ContextType.Domain, "SUPHERB", "adreader", "Scr00geMcDuck");
        var src = UserPrincipal.FindByIdentity(pc, HttpContext.Current.User.Identity.Name).GetGroups(pc);
        var result = new List<string>();
        src.ToList().ForEach(sr => result.Add(sr.SamAccountName));
        return result;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!int.TryParse(Request.QueryString["ID"], out Recid))
            Recid = 0;

        List<string> Groups = GetGroupNames();
        Groups = Groups.OrderBy(q => q).ToList();
        foreach (string gr in Groups)
        {
            switch (gr)
            {
                // These are temporary, need to create dedicated groups
                case "IT":
                    CanEdit = true;
                    CanApprove = true;
                    CanQAApprove = true;
                    break;
                case "IT Department":
                    CanEdit = true;
                    CanApprove = true;
                    break;
                case "OppApprover":
                    CanApprove = true;
                    break;
                case "OppManager":
                    CanEdit = true;
                    break;
                default:
                    break;
            }

        }
        bool isDevelopement = Convert.ToBoolean(ConfigurationManager.AppSettings["Developement"].ToString());
        if (isDevelopement)
        {
            CanApprove = true;
            CanEdit = true;
            CanQAApprove = true;
        }
        if (!CanEdit)
            Response.Redirect("DEFAULT.aspx?Error=NoPermission");
        if (Recid > 0)
        {
            FormData dt = _dataRepository.GetClosedRequest(Recid);
            if (dt != null)
            {

                ddlInvoiceAccount.SelectedValue = dt.Cust.ToString();
                ddlSalesPerson.SelectedValue = dt.Sales;
                ddlItemID.SelectedValue = dt.ItemID.ToString();
                txtProjectedVolume.Text = dt.ProjVolume;
                txtExistingForecast.Text = dt.ExistingFcst;
                txtStartDate.Text = dt.StartDate.ToString("yyyy-MM-dd");
                txtEndDate.Text = dt.EndDate.ToString("yyyy-MM-dd");
                txtSalesNotes.Text = dt.SalesNotes;
                txtSpecialReqs.Text = dt.SpecialReq;
                chkSpotbuy.Checked = dt.SpotBuy;
                chkForecastOnceApproved.Checked = dt.IsForecastOnceApproved;
                chkKosher.Checked = dt.IsKosher;
                chkSalesOrder.Checked = dt.IsSalesOrder;
                chkSpecialGrade.Checked = dt.IsSpecialGrade;
                txtFOBLocation.Text = dt.FOBLocation;
                txtNPR.Text = dt.NPR;

            }
        }
    }

    protected void SqlDataSource1_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
    {

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        // Split Strings & grab Big Ints
        string sales = ddlSalesPerson.SelectedValue;
        string item = ddlItemID.SelectedValue.ToString();
        string cust = ddlInvoiceAccount.SelectedValue.ToString();

        // Silly status string
        string status = "PENDING";

        // Set up sql connection & Prep the safe string for insert
        //string connStr = "Data Source=IT-APPDEV;initial catalog=SupherbCustom;integrated security=true";
        string connStr = ConfigurationManager.ConnectionStrings["SupherbCustomConnectionString"].ToString();
        FormData data = new FormData();
        data.EntryDate = DateTime.Today.ToString("yyyy-MM-dd");
        data.USERID = sales;
        data.InvoiceAccount = cust;
        data.Item = item;
        data.ProjVolume = txtProjectedVolume.Text;
        data.ExistingFcst = txtExistingForecast.Text;
        data.StartDateStr = txtStartDate.Text;
        data.EndDateStr = txtEndDate.Text;
        data.SalesNotes = txtSalesNotes.Text;
        data.SpecialReq = txtSpecialReqs.Text;
        data.STATUS = status;
        data.SpotBuy = chkSpotbuy.Checked;
        data.ID = 0;
        data.IsForecastOnceApproved = chkForecastOnceApproved.Checked;
        data.IsKosher = chkKosher.Checked;
        data.IsSalesOrder = chkSalesOrder.Checked;
        data.IsSpecialGrade = chkSpecialGrade.Checked;
        data.FOBLocation = txtFOBLocation.Text;
        data.NPR = txtNPR.Text;
        int id = (int)_dataRepository.InsertNewFormData(data);
        if (id > 0)
        {
            if (fileAttachment.HasFiles)
            {
                string folderPath = Server.MapPath("~/Files/SpecialRequests/" + id + "/");

                //Check whether Directory (Folder) exists.
                if (!Directory.Exists(folderPath))
                {
                    //If Directory (Folder) does not exists. Create it.
                    Directory.CreateDirectory(folderPath);
                }
                string filePath = folderPath + Path.GetFileName(fileAttachment.FileName);
                //Save the File to the Directory (Folder).
                //fileAttachment.SaveAs(folderPath + Path.GetFileName(fileAttachment.FileName));

                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[3] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("Attachment",typeof(string)),
                    new DataColumn("AttachmentPath",typeof(string))});
                //sharedPath = sharedPath + "\\Files\\" + objUser.UserId + "\\Project\\";
                //string sharedPath = string.Concat("\\Files\\", id, "\\SpecialRequests\\");
                //bool folderExists = Directory.Exists(sharedPath);
                //if (!folderExists)
                //    Directory.CreateDirectory(sharedPath);

                foreach (HttpPostedFile uploadedFile in fileAttachment.PostedFiles)
                {
                    //string filePath = sharedPath + Path.GetFileName(uploadedFile.FileName);
                    uploadedFile.SaveAs(folderPath + Path.GetFileName(uploadedFile.FileName));
                    dt.Rows.Add(id, uploadedFile.FileName, filePath);
                }
                if (dt.Rows.Count > 0)
                {
                    var result = _dataRepository.AddAttachments(dt, 'S');
                }
            }
            if (fileApprovalDoc.HasFiles)
            {
                string folderPath = Server.MapPath("~/Files/ApprovalDocs/" + id + "/");

                //Check whether Directory (Folder) exists.
                if (!Directory.Exists(folderPath))
                {
                    //If Directory (Folder) does not exists. Create it.
                    Directory.CreateDirectory(folderPath);
                }
                string filePath = folderPath + Path.GetFileName(fileApprovalDoc.FileName);
                //Save the File to the Directory (Folder).
                //fileAttachment.SaveAs(folderPath + Path.GetFileName(fileAttachment.FileName));

                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[3] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("Attachment",typeof(string)),
                    new DataColumn("AttachmentPath",typeof(string))});
                //sharedPath = sharedPath + "\\Files\\" + objUser.UserId + "\\Project\\";
                //string sharedPath = string.Concat("\\Files\\", id, "\\SpecialRequests\\");
                //bool folderExists = Directory.Exists(sharedPath);
                //if (!folderExists)
                //    Directory.CreateDirectory(sharedPath);

                foreach (HttpPostedFile uploadedFile in fileApprovalDoc.PostedFiles)
                {
                    //string filePath = sharedPath + Path.GetFileName(uploadedFile.FileName);
                    uploadedFile.SaveAs(folderPath + Path.GetFileName(uploadedFile.FileName));
                    dt.Rows.Add(id, uploadedFile.FileName, filePath);
                }
                if (dt.Rows.Count > 0)
                {
                    var result = _dataRepository.AddAttachments(dt, 'A');
                }
            }
            Response.Redirect("Default.aspx");
        }



    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlSalesPerson.SelectedIndex = 0;
        ddlItemID.SelectedIndex = 0;
        ddlInvoiceAccount.SelectedIndex = 0;
        txtStartDate.Text = "";
        txtEndDate.Text = "";
        txtProjectedVolume.Text = "";
        txtExistingForecast.Text = "";
        txtSalesNotes.Text = "";
        txtSpecialReqs.Text = "";
        chkSpotbuy.Checked = false;
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        Response.Redirect("New.aspx");
    }

    protected void btnOpenList_Click(object sender, EventArgs e)
    {
        Response.Redirect("Default.aspx");
    }
    protected void btnCopyFrom_Click(object sender, EventArgs e)
    {
        Response.Redirect("CopyFrom.aspx");
    }

    protected void btnReports_Click(object sender, EventArgs e)
    {

    }

    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {

    }
}