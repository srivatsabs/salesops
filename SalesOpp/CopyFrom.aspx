<%@ Page Language="C#" AutoEventWireup="true"  CodeFile="CopyFrom.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<script runat="server">


</script>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" type="text/css" href="Scripts/StyleSheet.css" />
<script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script type="text/javascript" src="https://cdn.datatables.net/1.10.20/js/jquery.dataTables.min.js"></script>
<link href="https://cdn.datatables.net/1.10.20/css/jquery.dataTables.css" rel="stylesheet" type="text/css" />
<script type="text/javascript">
    $(function () {
        $("#GridView1").DataTable(
        {
            
        });
    });
</script>
</head>
<body>

    <form id="form1" runat="server">
        <header>
            <h1>Approved/Closed Opportunity</h1>
            <nav>
                <asp:Button ID="btnOpenList" runat="server" OnClick="btnOpenList_Click" Text="Open List" />
                <asp:Button ID="btnReports" runat="server" OnClick="btnReports_Click" Text="Reports" />
                
            </nav>
        </header>
        <main>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataSourceID="SalesOpps" OnRowCommand="OnRowCommand" PageSize="100" >
                <Columns>
                    <asp:TemplateField HeaderText=""  >
                        <ItemTemplate>
                            <asp:Button ID="btnCopy" runat="server" CausesValidation="false" CommandName="Copy" Text="Copy" CommandArgument='<%# Eval("id") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="ID" HeaderText="ID" SortExpression="ID" InsertVisible="False" ReadOnly="True" />
                    <asp:BoundField DataField="SalesDept" HeaderText="SalesDept" SortExpression="SalesDept" />
                    <asp:BoundField DataField="EntryDate" HeaderText="EntryDate" SortExpression="EntryDate" DataFormatString="{0:MM/dd/yyyy}" />
                    <asp:BoundField DataField="SalesPerson" HeaderText="SalesPerson" SortExpression="SalesPerson" />
                    <asp:BoundField DataField="InvoiceAcct" HeaderText="InvoiceAcct" SortExpression="InvoiceAcct" />
                    <asp:BoundField DataField="CustomerDesc" HeaderText="CustomerDesc" SortExpression="CustomerDesc" />
                    <asp:BoundField DataField="ItemID" HeaderText="ItemID" SortExpression="ItemID" />
                    <asp:BoundField DataField="ItemDesc" HeaderText="ItemDesc" SortExpression="ItemDesc" />
                    <asp:BoundField DataField="ProjVolume" HeaderText="ProjVolume" SortExpression="ProjVolume" DataFormatString="{0:#,###}" />
                    <asp:BoundField DataField="ExistingFcstVolume" HeaderText="ExistingFcstVolume" SortExpression="ExistingFcstVolume" DataFormatString="{0:#,###}" />
                    <asp:BoundField DataField="Start_Date" HeaderText="Start_Date" SortExpression="Start_Date" DataFormatString="{0:MM/dd/yyyy}" />
                    <asp:BoundField DataField="End_Date" HeaderText="End_Date" SortExpression="End_Date"  DataFormatString="{0:MM/dd/yyyy}" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SalesOpps" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT [ID], CASE WHEN o.Department = 'Sales' THEN 'Industrial Sales' ELSE o.Department END AS [SalesDept], [EntryDate], o.Employee [SalesPerson], c.Code AS [InvoiceAcct], c.Description AS [CustomerDesc], i.Code AS [ItemID], i.Description AS [ItemDesc], [ProjVolume], [ExistingFcstVolume], [Start Date] AS Start_Date, [End Date] AS End_Date 
    FROM [SalesOpps] s, BI360DW.dbo.d_Customer c, BI360DW.dbo.d_Item i, vw_DAXOrgChartSrc o
    WHERE [APPROVAL] IN ('Approved', 'DENIED') and s.CUSTOMER = c.MemberId and s.item = i.MemberId and s.USERID = o.ADUserID 
    Order by ID DESC"></asp:SqlDataSource>
            <asp:Label Visible="false" ID="lblDebug" runat="server"></asp:Label>
        </main>
    </form>
</body>
</html>
