using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for DataRepository
/// </summary>
public class DataRepository
{
    private static string _salesAppConnectionString = string.Empty;
    public DataRepository()
    {
        _salesAppConnectionString = ConfigurationManager.ConnectionStrings["SupherbCustomConnectionString"].ToString();
    }

    public FormData GetClosedRequest(int id)
    {
        DataTable dt = new DataTable();
        FormData d = new FormData();

        string query = "SELECT [USERID], [CUSTOMER], [ITEM], [ProjVolume], [ExistingFcstVolume], [Start Date], [End Date], [SalesNotes], [SpecialReq], [SpotBuy],[IsSpecialGrade]" + 
      ",[IsForecastOnceApproved],[IsKosher] ,[IsSalesOrder] ,[NPR] ,[FOBLocation] From SALESOPPS WHERE ID = @Recid";

        SqlConnection conn = new SqlConnection(_salesAppConnectionString);

        SqlCommand comm = new SqlCommand(query);

        comm.Connection = conn;
        comm.Parameters.AddWithValue("@Recid", id);

        comm.Connection.Open();

        SqlDataReader sqlreader = comm.ExecuteReader();
        if (sqlreader.Read())
        {
            d.Sales = sqlreader.GetString(0);
            d.Cust = sqlreader.GetInt64(1);
            d.ItemID = sqlreader.GetInt64(2);
            d.ProjVolume = sqlreader.GetDouble(3).ToString();
            d.ExistingFcst = sqlreader.GetDouble(4).ToString();
            d.StartDate = sqlreader.GetDateTime(5);
            d.EndDate = sqlreader.GetDateTime(6);
            d.SalesNotes = sqlreader.GetString(7);
            d.SpecialReq = sqlreader.GetString(8); /**/
            d.SpotBuy = sqlreader.GetBoolean(9);
            d.IsSpecialGrade = sqlreader.GetBoolean(10);
            d.IsForecastOnceApproved = sqlreader.GetBoolean(11);
            d.IsKosher = sqlreader.GetBoolean(12);
            d.IsSalesOrder = sqlreader.GetBoolean(13);
            d.NPR = sqlreader.GetString(14);
            d.FOBLocation = sqlreader.GetString(15);
            
        }
        return d;
    }
    public object InsertNewFormData(FormData data)
    {
        SqlParameter[] paramList =
                {
                new SqlParameter("@EntryDate", data.EntryDate),
                new SqlParameter("@USERID", data.USERID),
                new SqlParameter("@InvoiceAccount", data.InvoiceAccount.ToString()),
                new SqlParameter("@ItemID", data.Item),
                new SqlParameter("@ProjVolume", data.ProjVolume),
                new SqlParameter("@ExistingFcstVolume", data.ExistingFcst),
                new SqlParameter("@StartDate", data.StartDateStr),
                new SqlParameter("@EndDate", data.EndDateStr),
                new SqlParameter("@SalesNotes", data.SalesNotes),
                new SqlParameter("@SpecialReq", data.SpecialReq),
                new SqlParameter("@STATUS", data.STATUS),
                new SqlParameter("@SpotBuy", data.SpotBuy),
                new SqlParameter("@ID", data.ID),
                new SqlParameter("@IsForecastOnceApproved", data.IsForecastOnceApproved),
                new SqlParameter("@IsKosher", data.IsKosher),
                new SqlParameter("@IsSalesOrder", data.IsSalesOrder),
                new SqlParameter("@IsSpecialGrade", data.IsSpecialGrade),
                new SqlParameter("@FOBLocation", data.FOBLocation),
                new SqlParameter("@NPR", data.NPR)

    };
        return SqlHelper.ExecuteScalar(CommandType.StoredProcedure, "[dbo].[InserOrUpdateSalesApp]", paramList);
    }

    public object InsertQAApproval(int appID, int status, string reasonCode, string comments)
    {
        SqlParameter[] paramList =
                {
                new SqlParameter("@SalesAppId", appID),
                new SqlParameter("@Status", status),
                new SqlParameter("@ReasonCode", reasonCode),
                new SqlParameter("@ApprovalComments", comments),
                new SqlParameter("@UserName", "")

    };
        return SqlHelper.ExecuteScalar(CommandType.StoredProcedure, "[dbo].[InsertQAApproval]", paramList);
    }

    public object AddAttachments(DataTable attachment, char type )
    {
        SqlParameter[] paramList =
                {
                new SqlParameter("@tblAttachment" , attachment),
                new SqlParameter("@Type", type)  // Pass 'S' or 'A'
            };
        return SqlHelper.ExecuteScalar(CommandType.StoredProcedure, "[dbo].[SpecialRequestAttachment_PROC]", paramList);
    }

    public  DataTable GetQAApproval(int id)
    {
        List<SqlParameter> sp = new List<SqlParameter>()
        {
            new SqlParameter() {ParameterName = "@SalesAppId", SqlDbType = SqlDbType.Int, Value = id}

        };
        DataTable dt = SqlHelper.ExecStoreProc("GetQAApproval", sp);
        return dt;
    }
}
