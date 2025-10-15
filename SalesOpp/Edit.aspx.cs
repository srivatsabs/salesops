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

public partial class Edit : System.Web.UI.Page
{
    // Variables for the record info
    int Recid;
    String Sales;
    Int64 Cust;
    Int64 ItemID;
    String ProjVolume;
    String ExistingFcst;
    DateTime StartDate;
    DateTime EndDate;
    String SalesNotes;
    String SpecialReq;
    Boolean SpotBuy;
    Boolean IsSpecialGrade;
    Boolean IsForecastOnceApproved;
    Boolean IsKosher;
    Boolean IsSalesOrder;
    String NPR;
    String FOBLocation;

    public bool CanEdit = false;
    public bool CanApprove = false;
    public bool CanQAApprove = false;
    private DataRepository _dataRepository;
    public Edit()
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


        // If we can't parse the ID into an int then bomb out back to default
        if (!int.TryParse(Request.QueryString["ID"], out Recid))
            Response.Redirect("DEFAULT.aspx?Error=EditNoSuchRecord");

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

        if (!IsPostBack)
        {
            // Set up sql connection & Prep the safe string for insert
            //string connStr = "Data Source=Oregano;Initial Catalog=shf_datawarehouse;Persist Security Info=True;User ID=productionreports;Password=SP123";
            string connStr = ConfigurationManager.ConnectionStrings["SupherbCustomConnectionString"].ToString();
            string query = "SELECT [USERID], [CUSTOMER], [ITEM], [ProjVolume], [ExistingFcstVolume], [Start Date], [End Date], [SalesNotes], [SpecialReq], [SpotBuy],[IsSpecialGrade]" +
      ",[IsForecastOnceApproved],[IsKosher],[IsSalesOrder],[NPR],[FOBLocation],SR.Id AS ID,[Attachment],[AttachmentPath] From SALESOPPS AS SO LEFT JOIN[dbo].[SpecialRequestAttachment] AS SR ON SO.ID=SR.RequestID WHERE SO.ID = @Recid";

            SqlConnection conn = new SqlConnection(connStr);


            lblDebug.Text = lblDebug.Text + " Connection made |";

            SqlCommand comm = new SqlCommand(query);

            lblDebug.Text = lblDebug.Text + " Command Created |";

            comm.Connection = conn;
            comm.Parameters.AddWithValue("@Recid", Recid);

            lblDebug.Text = lblDebug.Text + comm.CommandText.ToString() + " | " + comm.Parameters[0].Value;

            comm.Connection.Open();
            string attachment = string.Empty;
            string attachmentPath = string.Empty;
            long id = 0;
            SqlDataReader sqlreader = comm.ExecuteReader();
            try
            {
                if (sqlreader.Read())
                {
                    lblDebug.Text = lblDebug.Text + " | Query Run | " + sqlreader.GetString(0);

                    // Populate our baseline variables, we use these for load and reset
                    Sales = sqlreader.IsDBNull(0) ? "" : sqlreader.GetString(0); //sqlreader.GetString(0);
                    Cust = sqlreader.IsDBNull(1) ? 0 : sqlreader.GetInt64(1);
                    ItemID = sqlreader.IsDBNull(2) ? 0: sqlreader.GetInt64(2);
                    ProjVolume = sqlreader.IsDBNull(3) ?"0.00": sqlreader.GetDouble(3).ToString();
                    ExistingFcst = sqlreader.IsDBNull(4) ? "0.00": sqlreader.GetDouble(4).ToString();
                    StartDate = sqlreader.GetDateTime(5);
                    EndDate = sqlreader.GetDateTime(6);
                    SalesNotes = sqlreader.IsDBNull(7) ? "" : sqlreader.GetString(7);
                    SpecialReq = sqlreader.IsDBNull(8) ? "" : sqlreader.GetString(8); /**/
                    SpotBuy = sqlreader.IsDBNull(9) ? false : sqlreader.GetBoolean(9); ;
                    IsSpecialGrade = sqlreader.IsDBNull(10) ? false : sqlreader.GetBoolean(10); ;
                    IsForecastOnceApproved = sqlreader.IsDBNull(11) ? false : sqlreader.GetBoolean(11); ;
                    IsKosher = sqlreader.IsDBNull(12) ? false : sqlreader.GetBoolean(12); ;
                    IsSalesOrder = sqlreader.IsDBNull(13) ? false : sqlreader.GetBoolean(13); ;
                    NPR = sqlreader.IsDBNull(14) ? "" : sqlreader.GetString(14) ; //sqlreader.GetString(14);
                    FOBLocation = sqlreader.IsDBNull(15) ? "" : sqlreader.GetString(15);
                    id = sqlreader.IsDBNull(16) ? 0 : sqlreader.GetInt32(16); //sqlreader.GetInt32(16);
                    attachment = sqlreader.IsDBNull(17) ? "" : sqlreader.GetString(17);
                    attachmentPath = sqlreader.IsDBNull(18) ? "" : sqlreader.GetString(18);
                }

                else
                    Response.Redirect("DEFAULT.aspx?Error=EditNoSuchRecord"); ;
            }
            catch (Exception ev)
            {
                comm.Connection.Close();
                lblSalesPerson.Text = ev.StackTrace;
            }


            txtSalesNotes.Text = " Query done";

            //Call when page loading first time

            PopulateWidgets(id, attachment, attachmentPath, Recid);
            comm.Connection.Close();
        }
    }

    protected void DownloadButton_Click(object sender, EventArgs e)
    {
        try
        {
            string filePath = (sender as LinkButton).CommandArgument;
            Response.ContentType = ContentType;
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
            Response.WriteFile(filePath);
            Response.End();
        }
        catch (Exception ex)
        {

        }
    }

    protected void SqlDataSource1_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
    {

    }

    protected void PopulateWidgets(long id, string attachment, string attachmentPath, int ID)
    {
        DateTime dt = new DateTime(1900, 1, 1);
        // Populate widgets with proper values from load query
        ddlInvoiceAccount.SelectedValue = Cust.ToString();
        ddlSalesPerson.SelectedValue = Sales;
        ddlItemID.SelectedValue = ItemID.ToString();
        txtProjectedVolume.Text = ProjVolume;
        txtExistingForecast.Text = ExistingFcst;
        txtStartDate.Text = (StartDate  == dt) ? "mm/dd/yyyy": StartDate.ToString("yyyy-MM-dd");
        txtEndDate.Text = (EndDate == dt) ? "mm/dd/yyyy" : EndDate.ToString("yyyy-MM-dd");
        txtSalesNotes.Text = SalesNotes;
        txtSpecialReqs.Text = SpecialReq;
        chkSpotbuy.Checked = SpotBuy;
        chkForecastOnceApproved.Checked = IsForecastOnceApproved;
        chkKosher.Checked = IsKosher;
        chkSalesOrder.Checked = IsSalesOrder;
        chkSpecialGrade.Checked = IsSpecialGrade;
        txtFOBLocation.Text = FOBLocation;
        txtNPR.Text = NPR;
        DataTable dataTable = BindAttachment(ID, 'S');
        if (dataTable != null)
        {
            gvProjectFiles.DataSource = dataTable;
            gvProjectFiles.DataBind();
        }
        dataTable = BindAttachment(ID, 'A');
        if (dataTable != null)
        {
            gvAppFiles.DataSource = dataTable;
            gvAppFiles.DataBind();
        }
    }
    private DataTable BindAttachment(int ID, char type)
    {
        DataTable dataTable = new DataTable();
        try
        {
            string connStr = ConfigurationManager.ConnectionStrings["SupherbCustomConnectionString"].ToString();

            string query = @"SELECT [Id], [Attachment], [AttachmentPath], [AttachmentType]
                         FROM [dbo].[SpecialRequestAttachment] 
                         WHERE RequestID = @RequestID AND AttachmentType = @AttachmentType";

            using (SqlConnection connection = new SqlConnection(connStr))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RequestID", ID);
                    command.Parameters.AddWithValue("@AttachmentType", type);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return dataTable;
        }
        return dataTable;

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblDebug.Text = "";

        // Split Strings
        string sales = ddlSalesPerson.SelectedValue;
        string item = ddlItemID.SelectedValue;
        string cust = ddlInvoiceAccount.SelectedValue;

        // Set up sql connection & Prep the safe string for insert
        //string connStr = "Data Source=Oregano;Initial Catalog=shf_datawarehouse;Persist Security Info=True;User ID=productionreports;Password=SP123";
        string connStr = ConfigurationManager.ConnectionStrings["SupherbCustomConnectionString"].ToString();
        string query
        = "UPDATE SalesOpps SET " +
            "[USERID] = @USERID, [Customer] = @Customer, [Item] = @Item, " +
            "[ProjVolume] = @ProjVolume, [ExistingFcstVolume] = @ExistingFcstVolume, " +
            "[Start Date] =  @StartDate, [End Date] = @EndDate, " +
            "[SalesNotes] = @SalesNotes, [SpecialReq] =  @SpecialReq, [SpotBuy] = @SpotBuy, " +
            "IsForecastOnceApproved = @IsForecastOnceApproved, [IsKosher] =  @IsKosher, [IsSalesOrder] = @IsSalesOrder, " +
            "[IsSpecialGrade] = @IsSpecialGrade, [FOBLocation] =  @FOBLocation, [NPR] = @NPR " +
            "WHERE ID = @RECID";


        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand comm = new SqlCommand())
            {
                comm.Connection = conn;
                comm.CommandType = CommandType.Text;
                comm.CommandText = query;
                comm.Parameters.AddWithValue("@USERID", sales);
                comm.Parameters.AddWithValue("@Customer", cust);
                comm.Parameters.AddWithValue("@Item", item);
                comm.Parameters.AddWithValue("@ProjVolume", txtProjectedVolume.Text);
                comm.Parameters.AddWithValue("@ExistingFcstVolume", txtExistingForecast.Text);
                comm.Parameters.AddWithValue("@StartDate", txtStartDate.Text);
                comm.Parameters.AddWithValue("@EndDate", txtEndDate.Text);
                comm.Parameters.AddWithValue("@SalesNotes", txtSalesNotes.Text);
                comm.Parameters.AddWithValue("@SpecialReq", txtSpecialReqs.Text);
                comm.Parameters.AddWithValue("@SpotBuy", chkSpotbuy.Checked);
                comm.Parameters.AddWithValue("@RECID", Recid);

                comm.Parameters.AddWithValue("@IsForecastOnceApproved", chkForecastOnceApproved.Checked);
                comm.Parameters.AddWithValue("@IsKosher", chkKosher.Checked);
                comm.Parameters.AddWithValue("@IsSalesOrder", chkSalesOrder.Checked);
                comm.Parameters.AddWithValue("@IsSpecialGrade", chkSpecialGrade.Checked);
                comm.Parameters.AddWithValue("@FOBLocation", txtFOBLocation.Text);
                comm.Parameters.AddWithValue("@NPR", txtNPR.Text);
                



                try
                {
                    conn.Open();

                    comm.ExecuteNonQuery();
                    comm.Parameters.Clear();
                    if (fileAttachment.HasFiles)
                    {
                        string folderPath = Server.MapPath("~/Files/SpecialRequests/" + Recid + "/");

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
                            dt.Rows.Add(Recid, uploadedFile.FileName, filePath);
                        }
                        if (dt.Rows.Count > 0)
                        {
                            var result = _dataRepository.AddAttachments(dt, 'S');
                        }
                    }
                    if (fileApprovalDoc.HasFiles)
                    {
                        string folderPath = Server.MapPath("~/Files/ApprovalDocs/" + Recid + "/");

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
                            dt.Rows.Add(Recid, uploadedFile.FileName, filePath);
                        }
                        if (dt.Rows.Count > 0)
                        {
                            var result = _dataRepository.AddAttachments(dt, 'A');
                        }
                    }
                    lblDebug.Text = comm.CommandText.ToString();
                    Response.Redirect("Default.aspx" + "?" + "Updated");
                }
                catch (SqlException ex)
                {
                    lblDebug.Text = "";
                    lblDebug.Text = ex.Message;
                }
            }
        }


    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        //PopulateWidgets();
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        Response.Redirect("New.aspx");
    }

    protected void btnOpenList_Click(object sender, EventArgs e)
    {
        Response.Redirect("Default.aspx");
    }

    protected void btnReports_Click(object sender, EventArgs e)
    {

    }
}