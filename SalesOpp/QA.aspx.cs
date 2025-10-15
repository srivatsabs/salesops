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

public partial class QA : System.Web.UI.Page
{// Variables for the record info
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
    String Approval;
    String ApprovalComments;
    Boolean SpotBuy;
    Boolean? IsSpecialGrade;
    Boolean? IsForecastOnceApproved;
    Boolean? IsKosher;
    Boolean? IsSalesOrder;
    String NPR;
    String FOBLocation;
    DateTime CustomerCommitDate, DateOfSupply, SupplyChain, EstimatedProdDate;



    public bool CanEdit = false;
    public bool CanApprove = false;
    public bool CanQAApprove = false;
    private DataRepository _dataRepository;

    public QA()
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
                case "IT Department":
                    CanEdit = true;
                    CanApprove = true;
                    CanQAApprove = true;
                    break;
                case "OppApprover":
                    CanApprove = true;
                    break;
                case "OppManager":
                    CanEdit = true;
                    break;
                case "Spec Manager":
                    CanQAApprove = true;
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
        if (!CanQAApprove)
            Response.Redirect("DEFAULT.aspx?Error=NoPermission");
        if (!IsPostBack)
        {
            // Set up sql connection & Prep the safe string for insert
            //string connStr = "Data Source=Oregano;Initial Catalog=shf_datawarehouse;Persist Security Info=True;User ID=productionreports;Password=SP123";
            string connStr = ConfigurationManager.ConnectionStrings["SupherbCustomConnectionString"].ToString();
            //string query = "SELECT [USERID], [CUSTOMER], [ITEM], [ProjVolume], [ExistingFcstVolume], [Start Date], [End Date], [SalesNotes], [SpecialReq], [APPROVAL], ISNULL(ApprovalComments, '') AS ApprovalComments, SpotBuy From SALESOPPS WHERE ID = @Recid";

            string query = "SELECT [USERID], [CUSTOMER], [ITEM], [ProjVolume], [ExistingFcstVolume], [Start Date], [End Date], [SalesNotes], [SpecialReq], [APPROVAL], ISNULL(ApprovalComments, '') AS ApprovalComments, SpotBuy," +
                "[IsSpecialGrade],[IsForecastOnceApproved],[IsKosher] ,[IsSalesOrder] ,[NPR] ,[FOBLocation], [Attachment],[AttachmentPath],CustomerCommitDate,DateOfSupply,SupplyChain,EstimatedProdDate  From SALESOPPS  AS SO LEFT JOIN [dbo].[SpecialRequestAttachment] AS SR ON SO.ID=SR.RequestID WHERE SO.ID =@Recid";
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
            SqlDataReader sqlreader = comm.ExecuteReader();
            if (sqlreader.Read())
            {
                lblDebug.Text = lblDebug.Text + " | Query Run | " + sqlreader.GetString(0);

                // Populate our baseline variables, we use these for load and reset
                Sales = sqlreader.GetString(0);
                Cust = sqlreader.GetInt64(1);
                ItemID = sqlreader.GetInt64(2);
                ProjVolume = sqlreader.GetDouble(3).ToString();
                ExistingFcst = sqlreader.GetDouble(4).ToString();
                StartDate = sqlreader.GetDateTime(5);
                EndDate = sqlreader.GetDateTime(6);
                SalesNotes = sqlreader.GetString(7);
                SpecialReq = sqlreader.GetString(8); /**/
                Approval = sqlreader.GetString(9);
                ApprovalComments = sqlreader.GetString(10);
                SpotBuy = sqlreader.GetBoolean(11);
                IsSpecialGrade = sqlreader.IsDBNull(12) ? false : sqlreader.GetBoolean(12);
                IsForecastOnceApproved = sqlreader.IsDBNull(13) ? false : sqlreader.GetBoolean(13);
                IsKosher = sqlreader.IsDBNull(14) ? false : sqlreader.GetBoolean(14);
                IsSalesOrder = sqlreader.IsDBNull(15) ? false : sqlreader.GetBoolean(15);
                NPR = sqlreader.IsDBNull(16) ? "" : sqlreader.GetString(16);
                FOBLocation = sqlreader.IsDBNull(17) ? "" : sqlreader.GetString(17);
                if (!sqlreader.IsDBNull(18))
                {
                    attachment = string.IsNullOrEmpty(sqlreader.GetString(18)) ? "" : sqlreader.GetString(18);
                }
                if (!sqlreader.IsDBNull(19))
                {
                    attachmentPath = string.IsNullOrEmpty(sqlreader.GetString(19)) ? "" : sqlreader.GetString(19);
                }
                CustomerCommitDate = sqlreader.IsDBNull(20)  ? System.DateTime.MinValue: sqlreader.GetDateTime(20);
                DateOfSupply = sqlreader.IsDBNull(21) ? System.DateTime.MinValue : sqlreader.GetDateTime(21);
                SupplyChain = sqlreader.IsDBNull(22) ? System.DateTime.MinValue : sqlreader.GetDateTime(22);
                EstimatedProdDate = sqlreader.IsDBNull(23) ? System.DateTime.MinValue : sqlreader.GetDateTime(23);
                //attachment = string.IsNullOrEmpty(sqlreader.GetString(18)) ? "" : sqlreader.GetString(18);
                //attachmentPath = sqlreader.GetString(19);//) ? "" : sqlreader.GetString(19);

            }
            else
                lblDebug.Text = "No data to read" + lblDebug.Text;



            txtSalesNotes.Text = " Query done";

            //Call when page loading first time

            PopulateWidgets(Recid, attachment, attachmentPath);
            ProtectWidgets();
        }
    }
    protected void PopulateWidgets(int ID, string attachment, string attachmentPath)
    {
        // Populate widgets with proper values from load query
        ddlInvoiceAccount.SelectedValue = Cust.ToString();
        ddlSalesPerson.SelectedValue = Sales;
        ddlItemID.SelectedValue = ItemID.ToString();
        txtProjectedVolume.Text = ProjVolume;
        txtExistingForecast.Text = ExistingFcst;
        txtStartDate.Text = StartDate.ToString("yyyy-MM-dd");
        txtEndDate.Text = EndDate.ToString("yyyy-MM-dd");
        txtSalesNotes.Text = SalesNotes;
        txtSpecialReqs.Text = SpecialReq;
        ddlApproval.SelectedValue = Approval;
        txtApprovalComments.Text = ApprovalComments;
        chkSpotbuy.Checked = SpotBuy;
        chkForecastOnceApproved.Checked = IsForecastOnceApproved.HasValue ? IsForecastOnceApproved.Value : false ;
        chkKosher.Checked = IsKosher.HasValue ? IsKosher.Value : false;
        chkSalesOrder.Checked = IsSalesOrder.HasValue ? IsSalesOrder.Value : false;
        chkSpecialGrade.Checked = IsSpecialGrade.HasValue ? IsSpecialGrade.Value : false;
        txtFOBLocation.Text = FOBLocation;
        txtNPR.Text = NPR;

        DateTime dt = new DateTime(1901, 1, 1);
        DateTime dtx = new DateTime(0001, 1, 1);
        DateTime dtx1 = new DateTime(1900, 1, 1);
        txtCommitDate.Text = (CustomerCommitDate == dt || CustomerCommitDate == dtx || CustomerCommitDate == dtx1) ? "mm/dd/yyyy" : CustomerCommitDate.ToString("yyyy-MM-dd");
        txtDateOfSupply.Text = (DateOfSupply == dt || DateOfSupply == dtx || DateOfSupply == dtx1) ? "mm/dd/yyyy" : DateOfSupply.ToString("yyyy-MM-dd");
        txtSupplyChainDate.Text = (SupplyChain == dt || SupplyChain == dtx || SupplyChain == dtx1) ? "mm/dd/yyyy" : SupplyChain.ToString("yyyy-MM-dd");
        txtEstimatedProdDate.Text = (EstimatedProdDate == dt || EstimatedProdDate == dtx || EstimatedProdDate == dtx1) ? "mm/dd/yyyy" : EstimatedProdDate.ToString("yyyy-MM-dd");
        txtStartDate.Text = (StartDate == dt || StartDate == dtx || StartDate == dtx1) ? "mm/dd/yyyy" : StartDate.ToString("yyyy-MM-dd"); 
        txtEndDate.Text = (EndDate == dt || EndDate == dtx || EndDate == dtx1) ? "mm/dd/yyyy" : EndDate.ToString("yyyy-MM-dd");

        //txtCommitDate.Text = CustomerCommitDate.ToString("yyyy-MM-dd");
        //txtDateOfSupply.Text = DateOfSupply.ToString("yyyy-MM-dd");
        //txtSupplyChainDate.Text = SupplyChain.ToString("yyyy-MM-dd");
        //txtEstimatedProdDate.Text = EstimatedProdDate.ToString("yyyy-MM-dd");

        DataTable dataTable = BindAttachment(ID, 'S');
        if(dataTable != null)
        {
            gvProjectFiles.DataSource = dataTable;
            gvProjectFiles.DataBind();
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
    
    protected void ProtectWidgets()
    {
        ddlItemID.Enabled = false;
        ddlInvoiceAccount.Enabled = false;
        ddlSalesPerson.Enabled = false;
        txtEndDate.Enabled = false;
        txtExistingForecast.Enabled = false;
        txtProjectedVolume.Enabled = false;
        txtSalesNotes.Enabled = false;
        txtSpecialReqs.Enabled = false;
        txtStartDate.Enabled = false;
        chkForecastOnceApproved.Enabled = false;
        chkKosher.Enabled = false;
        chkSalesOrder.Enabled = false;
        chkSpecialGrade.Enabled = false;
        txtFOBLocation.Enabled = false;
        txtNPR.Enabled = false;
        chkSpotbuy.Enabled = false;
        txtDateOfSupply.Enabled = false;
        txtEstimatedProdDate.Enabled = false;
        txtSupplyChainDate.Enabled = false;
        txtCommitDate.Enabled = false;
        ddlApproval.Enabled = false;
        TextBox1.Enabled = false;
        //chkSpotbuy.Enabled = false;
    }
    protected void SqlDataSource1_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
    {

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        // Split Strings & grab Big Ints

        // Silly status string
        int status = rbl1.SelectedIndex;
        string strReasonCode = ddlReasonCode.SelectedValue;
        string comments = txtApprovalComments.Text;
        if (!int.TryParse(Request.QueryString["ID"], out Recid))
            Recid = 0;

        int id = (int)_dataRepository.InsertQAApproval(Recid, status, strReasonCode, comments);

        if (id > 0)
        {
            Response.Redirect("Default.aspx");
        }


    }

    protected void btnClear_Click(object sender, EventArgs e)
    {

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