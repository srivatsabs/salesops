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
{

    public bool CanEdit = false;
    public bool CanApprove = false;
    public bool CanQAApprove = false;
    int Recid = 0;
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
        //Added by Sri
        CanQAApprove = true;
        CanEdit = true;
        if (!CanQAApprove)
            Response.Redirect("DEFAULT.aspx?Error=NoPermission");
        if (Recid > 0)
        {

        }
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