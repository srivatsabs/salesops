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

public partial class Default2 : System.Web.UI.Page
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
    String ReasonLost;
    double VolumeWon;
    DateTime RealStartDate;
    DateTime RealEndDate;
    decimal CompetitivePrice;
    decimal FinalSHFPrice;

    /*
     *  [ReasonLost] [nvarchar](255) NULL,
		[VolumeWon] [float] NULL,
		[RealStartDate] [datetime] NULL,
		[RealEndDate] [datetime] NULL,
		[CompetivePrice] DECIMAL (10, 3) NULL,
		[FinalSHFPrice] DECIMAL (10, 3) NULL;
     */

    public bool CanEdit = false;
    public bool CanApprove = false;
    public bool CanQAApprove = false;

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
        if (!int.TryParse(Request.QueryString["ID"],out Recid))
            Response.Redirect("CloseList.aspx?Error=EditNoSuchRecord");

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
            string query = "SELECT [USERID], [CUSTOMER], [ITEM], [ProjVolume], [ExistingFcstVolume], [Start Date], [End Date], [SalesNotes], [SpecialReq], [APPROVAL], [ApprovalComments], [SpotBuy], [ReasonLost], [VolumeWon], [RealStartDate], [RealEndDate], [CompetivePrice], [FinalSHFPrice] From SALESOPPS WHERE ID = @Recid and Approval = 'Approved' ";

            SqlConnection conn = new SqlConnection(connStr);


            lblDebug.Text = lblDebug.Text + " Connection made |";

            SqlCommand comm = new SqlCommand(query);

            lblDebug.Text = lblDebug.Text + " Command Created |";

            comm.Connection = conn;
            comm.Parameters.AddWithValue("@Recid", Recid);

            lblDebug.Text = lblDebug.Text + comm.CommandText.ToString() + " | " + comm.Parameters[0].Value;

            comm.Connection.Open();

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
                ReasonLost = sqlreader.GetString(12);
                VolumeWon = sqlreader.GetDouble(13);
                RealStartDate = sqlreader.GetDateTime(14);
                RealEndDate = sqlreader.GetDateTime(15);
                CompetitivePrice = sqlreader.GetDecimal(16);
                FinalSHFPrice = sqlreader.GetDecimal(17);
                //[ReasonLost], [VolumeWon], [RealStartDate], [RealEndDate], [CompetivePrice], [FinalSHFPrice]

            }
            else
                Response.Redirect("DEFAULT.aspx?Error=CloseInvalidRecord");



            txtSalesNotes.Text = " Query done";

                //Call when page loading first time
       
            PopulateWidgets();
            ProtectWidgets();
         }
    }

    protected void SqlDataSource1_Selecting(object sender, SqlDataSourceSelectingEventArgs e)
    {

    }

    protected void PopulateWidgets ()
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
        ddlReasonLost.SelectedValue = ReasonLost.ToString();
        txtActualVolume.Text = VolumeWon.ToString();
        txtActStartDate.Text = RealStartDate.ToString("yyyy-MM-dd");
        txtActEndDate.Text = RealEndDate.ToString("yyyy-MM-dd");
        txtCompetitivePrice.Text = CompetitivePrice.ToString();
        txtSHFPrice.Text = FinalSHFPrice.ToString();
    }

    protected void ProtectWidgets ()
    {
        // Make sure that only the fields that should be edited can be edited. 
        ddlItemID.Enabled = false;
        ddlInvoiceAccount.Enabled = false;
        ddlSalesPerson.Enabled = false;
        txtEndDate.Enabled = false;
        txtExistingForecast.Enabled = false;
        txtProjectedVolume.Enabled = false;
        txtSalesNotes.Enabled = false;
        txtSpecialReqs.Enabled = false;
        txtStartDate.Enabled = false;
        ddlApproval.Enabled = false;
        txtApprovalComments.Enabled = false;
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
        string custapprove = ddlCustomerStatus.SelectedValue;

        // Set up sql connection & Prep the safe string for insert
        //string connStr = "Data Source=Oregano;Initial Catalog=shf_datawarehouse;Persist Security Info=True;User ID=productionreports;Password=SP123";
        string connStr = ConfigurationManager.ConnectionStrings["SupherbCustomConnectionString"].ToString();
        string query 
        =   "UPDATE SalesOpps SET " +
            "[USERID] = @USERID, [Customer] = @Customer, [Item] = @Item, " +
            "[ProjVolume] = @ProjVolume, [ExistingFcstVolume] = @ExistingFcstVolume, " +
            "[Start Date] =  @StartDate, [End Date] = @EndDate, " +
            "[SalesNotes] = @SalesNotes, [SpecialReq] =  @SpecialReq, " +
            "[Approval] = @Approval, [ApprovalComments] = @ApprovalComments, " +
            "[CustomerApproval] = @CustomerApproval, [CustomerFeedback] = @CustomerFeedback, " +
            "[ReasonLost] = @ReasonLost, [VolumeWon] = @VolumeWon," +
            "[RealStartDate] = @RealStartDate, [RealEndDate] = @RealEndDate, " + 
            "[CompetivePrice] = @CompetitivePrice, [FinalSHFPrice] = @SHFPrice, [ClosureDate] = @Today " +
            "WHERE ID = @RECID";
        // //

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
                comm.Parameters.AddWithValue("@RECID", Recid);
                comm.Parameters.AddWithValue("@Approval", approve);
                comm.Parameters.AddWithValue("@ApprovalComments", txtApprovalComments.Text);
                comm.Parameters.AddWithValue("@CustomerAPproval", custapprove);
                comm.Parameters.AddWithValue("@CustomerFeedback", txtCustomerFeedback.Text);
                comm.Parameters.AddWithValue("@ReasonLost", ddlReasonLost.SelectedValue.ToString());
                comm.Parameters.AddWithValue("@VolumeWon", txtActualVolume.Text);
                comm.Parameters.AddWithValue("@RealStartDate", txtActStartDate.Text);
                comm.Parameters.AddWithValue("@RealEndDate", txtActEndDate.Text);
                comm.Parameters.AddWithValue("@CompetitivePrice", txtCompetitivePrice.Text);
                comm.Parameters.AddWithValue("@SHFPrice", txtSHFPrice.Text);
                comm.Parameters.AddWithValue("@Today", DateTime.Today);

                try
                {
                    conn.Open();
                    comm.ExecuteNonQuery();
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

    protected void btnReset_Click(object sender, EventArgs e)
    {
        PopulateWidgets();
    }

    protected void btnCloseList_Click(object sender, EventArgs e)
    {
        Response.Redirect("CloseList.aspx");
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        Response.Redirect("New.aspx");
    }

    protected void btnReports_Click(object sender, EventArgs e)
    {

    }
}