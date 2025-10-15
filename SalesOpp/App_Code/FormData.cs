using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for FormData
/// </summary>
public class FormData
{
    public String Sales { get; set; }
    public Int64 Cust { get; set; }
    public Int64 ItemID { get; set; }
    public String ProjVolume { get; set; }
    public String ExistingFcst { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public String SalesNotes { get; set; }
    public String SpecialReq { get; set; }
    public Boolean SpotBuy { get; set; }
    public string EntryDate { get; set; }
    public string USERID { get; set; }
    public string InvoiceAccount { get; set; }
    public string STATUS { get; set; }
    public string Item { get; set; }
    public string StartDateStr { get; set; }
    public string EndDateStr { get; set; }
    public int ID { get; set; }
    public Boolean IsSpecialGrade { get; set; }
    public Boolean IsForecastOnceApproved { get; set; }
    public Boolean IsKosher { get; set; }
    public Boolean IsSalesOrder { get; set; }
    public string FOBLocation { get; set; }
    public string NPR { get; set; }
}