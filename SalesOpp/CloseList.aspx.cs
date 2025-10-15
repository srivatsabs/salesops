using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.DirectoryServices.AccountManagement;
public partial class _Default : System.Web.UI.Page 
{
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
        //lblDebug.Text = HttpContext.Current.User.Identity.Name + HttpContext.Current.User.Identity.Name.Length;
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

            lblDebug.Text = lblDebug.Text + "<BR/>" + gr.ToString();
        }

        // Fix things up appropriately
        if (!CanEdit && !CanApprove)
        {
            GridView1.Enabled = false;
            GridView1.AutoGenerateEditButton = false;
            btnApprove.Enabled = false;
            btnNew.Enabled = false;
            btnReports.Enabled = false;
        }



    }

    // Redirect to a version of default for only approved opportunities for Sales to close them
    protected void btnClose_Click(object sender, EventArgs e)
    {

    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        Response.Redirect("New.aspx");
    }


    protected void btnReports_Click(object sender, EventArgs e)
    {

    }

    protected void OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        //Get the Command Name.
        string commandName = e.CommandName;
        long commandArg = Convert.ToInt64(e.CommandArgument);

        lblDebug.Text = commandName + " - " + commandArg.ToString();

        switch (e.CommandName)
        {
            case "Edit":
                Response.Redirect("Edit.aspx?ID=" + commandArg.ToString());
                break;
            case "Approve":
                Response.Redirect("Approve.aspx?ID=" + commandArg.ToString());
                break;
            case "Close":
                Response.Redirect("Close.aspx?ID=" + commandArg.ToString());
                break;
        }

    }


    protected void rbApproved_CheckedChanged(object sender, EventArgs e)
    {/*
        string Status;
        if (rbApproved.Checked == true || rbPending.Checked == false)
            Status = "Approved";
        else
            Status = "Pending";

        string Query =
            "SELECT[ID], o.Department AS[SalesDept], [EntryDate], o.Employee[SalesPerson], c.Code AS[InvoiceAcct], c.Description AS[CustomerDesc], i.Code AS[ItemID], i.Description AS[ItemDesc], [ProjVolume], [ExistingFcstVolume], [Start Date] AS Start_Date, [End Date] AS End_Date " +
            "FROM[SalesOpps] s, BI360DW.dbo.d_Customer c, BI360DW.dbo.d_Item i, vw_DAXOrgChartSrc o " +
            "WHERE[APPROVAL] = '" + Status + "' and s.CUSTOMER = c.MemberId and s.item = i.MemberId and s.USERID = o.ADUserID " +
            "Order by ID DESC";

        SalesOpps.SelectCommand = Query;
        SalesOpps.Select(DataSourceSelectArguments.Empty);
        GridView1.DataSourceID = "";
        GridView1.DataSource = SalesOpps;

        SalesOpps.EnableCaching = false;
        GridView1.DataBind();
        SalesOpps.EnableCaching = true;

        lblDebug.Text = SalesOpps.SelectCommand;*/
    }

    protected void btnApprove_Click(object sender, EventArgs e)
    {
        Response.Redirect("Default.aspx");
    }
}