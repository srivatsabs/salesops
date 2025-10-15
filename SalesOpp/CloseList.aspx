<%@ Page Language="C#" AutoEventWireup="true"  CodeFile="CloseList.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<script runat="server">


</script>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" type="text/css" href="Scripts/StyleSheet.css">
<%--    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.19/css/jquery.dataTables.css">
  
<script type="text/javascript" charset="utf8" src="https://cdn.datatables.net/1.10.19/js/jquery.dataTables.js >
    window.$ = window.jquery = require('./node_modules/jquery');
window.dt = require('./node_modules/datatables.net')();
window.$('#GridView1').DataTable();
</script>--%>
</head>
<body>

    <form id="form1" runat="server">
        <header>
            <h1>Approved Sales Opportunties</h1>
            <nav>
                <asp:Button ID="btnNew" runat="server" Text="New Opportunity" />
                <asp:Button ID="btnApprove" runat="server" OnClick="btnApprove_Click" Text="Open List" />
                <asp:Button ID="btnReports" runat="server" OnClick="btnReports_Click" Text="Reports" />
            </nav>
            <br />
            <br />
        </header>
        <main>
            <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False" DataSourceID="SalesOpps" OnRowCommand="OnRowCommand" PageSize="100" >
                <Columns>
                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:Button ID="btnClose" runat="server" CausesValidation="false" Enabled = "<%# this.CanEdit %>" CommandName="Close" Text="Close" CommandArgument='<%# Eval("id") %>' />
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
    WHERE [APPROVAL] = 'Approved' and s.CUSTOMER = c.MemberId and s.item = i.MemberId and s.USERID = o.ADUserID and [CustomerApproval] = 'Pending'
    Order by ID DESC"></asp:SqlDataSource>
            <asp:Label Visible="false" ID="lblDebug" runat="server"></asp:Label>
        </main>
    </form>
</body>
</html>
