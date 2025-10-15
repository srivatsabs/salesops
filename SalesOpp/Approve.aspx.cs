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
using System.Globalization;

public partial class Approve : System.Web.UI.Page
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
    public Approve()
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
                case "QA SQF Admin":
                    CanQAApprove = true;
                    break;

                default:
                    break;
            }

        }
        //Added by SriBOOL
        bool isDevelopement = Convert.ToBoolean(ConfigurationManager.AppSettings["Developement"].ToString());
        if (isDevelopement)
        {
            CanApprove = true;
            CanEdit = true;
            CanQAApprove = true;
        }
        
        if (!CanApprove)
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
                CustomerCommitDate = sqlreader.IsDBNull(20) ? System.DateTime.MinValue : sqlreader.GetDateTime(20);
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

            PopulateWidgets(Recid,attachment, attachmentPath);
            ProtectWidgets();
        }
    }

    protected void SqlDataSource1_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
    {

    }

    protected void PopulateWidgets(int ID,string attachment, string attachmentPath)
    {
        // Populate widgets with proper values from load query
        ddlInvoiceAccount.SelectedValue = Cust.ToString();
        ddlSalesPerson.SelectedValue = Sales;
        ddlItemID.SelectedValue = ItemID.ToString();
        txtProjectedVolume.Text = ProjVolume;
        txtExistingForecast.Text = ExistingFcst;
       
        txtSalesNotes.Text = SalesNotes;
        txtSpecialReqs.Text = SpecialReq;
        ddlApproval.SelectedValue = Approval;
        txtApprovalComments.Text = ApprovalComments;
        chkSpotbuy.Checked = SpotBuy;
        chkForecastOnceApproved.Checked = IsForecastOnceApproved.Value;
        chkKosher.Checked = IsKosher.Value;
        chkSalesOrder.Checked = IsSalesOrder.Value;
        chkSpecialGrade.Checked = IsSpecialGrade.Value;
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
    protected void DownloadButton_Click(object sender, EventArgs e)
    {
        string filePath = (sender as LinkButton).CommandArgument;
        Response.ContentType = ContentType;
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
        Response.WriteFile(filePath);
        Response.End();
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
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblDebug.Text = "";

        // Split Strings
        string sales = ddlSalesPerson.SelectedValue;
        string item = ddlItemID.SelectedValue;
        string cust = ddlInvoiceAccount.SelectedValue;
        string approve = ddlApproval.SelectedValue;
        bool spotbuy = chkSpotbuy.Checked;

        // Set up sql connection & Prep the safe string for insert
        //string connStr = "Data Source=Oregano;Initial Catalog=shf_datawarehouse;Persist Security Info=True;User ID=productionreports;Password=SP123";
        string connStr = ConfigurationManager.ConnectionStrings["SupherbCustomConnectionString"].ToString();
        string query
        = "UPDATE SalesOpps SET " +
            "[Approval] = @Approval, [ApproveDate] = @Date, [ApprovalComments] = @ApprovalComments, [SpotBuy] = @SpotBuy,[CustomerCommitDate] = @CustomerCommitDate, DateOfSupply = @SupplyDate, SupplyChain = @SupplyChainDate, EstimatedProdDate= @EstimatedProdDate " +
            "WHERE ID = @RECID";


        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand comm = new SqlCommand())
            {
                comm.Connection = conn;
                comm.CommandType = CommandType.Text;
                comm.CommandText = query;
                comm.Parameters.AddWithValue("@RECID", Recid);
                comm.Parameters.AddWithValue("@Approval", approve);
                comm.Parameters.AddWithValue("@ApprovalComments", txtApprovalComments.Text);
                comm.Parameters.AddWithValue("@Date", DateTime.Today.ToString("yyyy-MM-dd"));
                comm.Parameters.AddWithValue("@SpotBuy", spotbuy.ToString());
                comm.Parameters.AddWithValue("@CustomerCommitDate", GetDate(txtCommitDate.Text));
                comm.Parameters.AddWithValue("@SupplyDate", GetDate(txtDateOfSupply.Text) );
                comm.Parameters.AddWithValue("@SupplyChainDate", GetDate(txtSupplyChainDate.Text) );
                comm.Parameters.AddWithValue("@EstimatedProdDate", GetDate(txtEstimatedProdDate.Text) );

                try
                {
                    conn.Open();
                    try
                    {
                        comm.ExecuteNonQuery();
                    }
                    catch (Exception eee)
                    {

                    }

                    comm.Parameters.Clear();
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

    private DateTime? GetDate(string date)
    {
        //DateTime result;
        //if (DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out result) && result != DateTime.MinValue)
        //{
        //    return result;
        //}
        //else
        //{
        //    DateTime sqlMinValue = new DateTime(1754, 1, 1);
        //    return sqlMinValue;
        //}
        DateTime result;
        DateTime sqlMinValue = new DateTime(1901, 1, 1);
        if (string.IsNullOrEmpty(date))
        {
            return sqlMinValue;
        }
        if (DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
        {
            if (result == DateTime.MinValue)
            {
                return sqlMinValue;
            }
            else
            {
                return result;
            }
        }
        else
        {
            return null;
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