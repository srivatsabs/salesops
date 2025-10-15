<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Close.aspx.cs" Inherits="Default2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 184px;
        }
        .auto-style2 {
            width: 184px;
            text-align: center;
        }
        .auto-style3 {
            width: 184px;
            height: 160px;
        }
        .auto-style4 {
            height: 160px;
        }
        .auto-style5 {
            width: 138px;
        }
        .auto-style6 {
            height: 160px;
            width: 138px;
        }
    </style>
    <link rel="stylesheet" type="text/css" href="Scripts/StyleSheet.css">
</head>
<body>
    <form id="form1" runat="server">
        <Header>
            <h1>Close Sales Opportunity</h1>
            <nav>
                <asp:Button ID="btnNew" runat="server" Text="New Opportunity" OnClick="btnNew_Click" />
                <asp:Button ID="btnCloseList" runat="server" OnClick="btnCloseList_Click" Text="Approved List" />
                <asp:Button ID="btnReports" runat="server" OnClick="btnReports_Click" Text="Reports" />
            </nav>
        </Header>
        <div class="form">
            <table>
                <tr>
                    <td class="auto-style1">
                        <asp:Label ID="lblSalesPerson" runat="server" Text="Sales Person:"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlSalesPerson" runat="server" DataSourceID="SalesPeople" DataTextField="Label" DataValueField="Value">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="SalesPeople" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT * FROM [vw_SalesOppsSalesman]"></asp:SqlDataSource>
                    </td>
                    <td class="auto-style5">
                        <asp:Label ID="lblInvoiceAccount" runat="server" Text="Invoice Account:"></asp:Label>
                    </td>
                    <td class="auto-style5">
                        <asp:DropDownList ID="ddlInvoiceAccount" runat="server" DataSourceID="SqlDataSource1" DataTextField="Label" DataValueField="VALUE">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" OnSelecting="SqlDataSource1_Selecting" SelectCommand="SELECT * FROM vw_SalesOppsCust"></asp:SqlDataSource>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        <asp:Label ID="lblItemId" runat="server" Text="ItemID:"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlItemID" runat="server" DataSourceID="Item" DataTextField="Label" DataValueField="Value">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="Item" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT * FROM vw_SalesOppsItem"></asp:SqlDataSource>
                    </td>
                    <td class="auto-style5">
                        &nbsp;</td>
                    <td class="auto-style5">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        <asp:Label ID="lblStartDate" runat="server" Text="Start Date:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtStartDate" runat="server" TextMode="Date"></asp:TextBox>
                    </td>
                    <td class="auto-style5">
                        <asp:Label ID="lblEndDate" runat="server" Text="End Date:"></asp:Label>
                    </td>
                    <td class="auto-style5">
                        <asp:TextBox ID="txtEndDate" runat="server" TextMode="Date"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        <asp:Label ID="lblProjVolume" runat="server" Text="Projected Volume:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtProjectedVolume" runat="server" TextMode="Number"></asp:TextBox>
                    </td>
                    <td class="auto-style5">
                        <asp:Label ID="lblExistingForecast" runat="server" Text="Existing Forecast:"></asp:Label>
                    </td>
                    <td class="auto-style5">
                        <asp:TextBox ID="txtExistingForecast" runat="server" TextMode="Number"></asp:TextBox>
                        <asp:CheckBox ID="chkSpotbuy" runat="server" Text="Is Spotbuy?" />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style3">
                        <asp:Label ID="lblSalesNotes" runat="server" Text="Sales Notes:"></asp:Label>
                    </td>
                    <td class="auto-style4">
                        <asp:TextBox ID="txtSalesNotes" runat="server" Height="150px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                    </td>
                    <td class="auto-style6">
                        <asp:Label ID="lblSpecialReqs" runat="server" Text="Special Requirements:"></asp:Label>
                    </td>
                    <td class="auto-style6">
                        <asp:TextBox ID="txtSpecialReqs" runat="server" Height="150px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        Approval Status:</td>
                    <td>
                        <asp:DropDownList ID="ddlApproval" runat="server" DataSourceID="Status" DataTextField="Label" DataValueField="Value">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="Status" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT 'PENDING' as Value, 'PENDING' AS Label
UNION
SELECT 'APPROVED' as Value, 'APPROVED' AS Label
UNION
SELECT 'DENIED' as Value, 'DENIED' AS Label"></asp:SqlDataSource>
                    </td>
                    <td class="auto-style5">
                        Approval Notes:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="txtApprovalComments" runat="server" Height="150px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        Customer Approval:</td>
                    <td>
                        <asp:DropDownList ID="ddlCustomerStatus" runat="server" DataSourceID="Status0" DataTextField="Label" DataValueField="Value">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="Status0" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT 'PENDING' as Value, 'PENDING' AS Label
UNION
SELECT 'APPROVED' as Value, 'APPROVED' AS Label
UNION
SELECT 'DENIED' as Value, 'DENIED' AS Label"></asp:SqlDataSource>
                    </td>
                    <td class="auto-style5">
                        Customer Feedback:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="txtCustomerFeedback" runat="server" Height="150px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">
                        Reason Lost:</td>
                    <td>
                        <asp:DropDownList ID="ddlReasonLost" runat="server" DataSourceID="LostReasons" DataTextField="Label" DataValueField="Value">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="LostReasons" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT '' as Value, '' AS Label
UNION
SELECT 'Price' as Value, 'Price' AS Label
UNION
SELECT 'Supply' as Value, 'Supply' AS Label
UNION
SELECT 'Specs' as Value, 'Specs' AS Label
UNION
SELECT 'Other' as Value, 'Other' AS Label

"></asp:SqlDataSource>
                    </td>
                    <td class="auto-style5">
                        Actual Volume:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="txtActualVolume" runat="server" TextMode="Number"></asp:TextBox>
                    </td>
                </tr>
                                <tr>
                    <td class="auto-style1">
                        Actual <asp:Label ID="lblStartDate0" runat="server" Text="Start Date:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtActStartDate" runat="server" TextMode="Date"></asp:TextBox>
                    </td>
                    <td class="auto-style5">
                        Actual
                        <asp:Label ID="lblEndDate0" runat="server" Text="End Date:"></asp:Label>
                    </td>
                    <td class="auto-style5">
                        <asp:TextBox ID="txtActEndDate" runat="server" TextMode="Date"></asp:TextBox>
                    </td>
                </tr>
                                <tr>
                    <td class="auto-style1">
                        Competitive Price:</td>
                    <td>
                        <asp:TextBox ID="txtCompetitivePrice" runat="server" TextMode="Number" Step="any"></asp:TextBox>
                                    </td>
                    <td class="auto-style5">
                        SHF Price:</td>
                    <td class="auto-style5">
                        <asp:TextBox ID="txtSHFPrice" runat="server" TextMode="Number" Step="any"></asp:TextBox>
                                    </td>
                </tr>
                                <tr>
                    <td class="auto-style1">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td class="auto-style5">
                        &nbsp;</td>
                    <td class="auto-style5">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                    </td>
                    <td class="auto-style5">
                        &nbsp;</td>
                    <td class="auto-style5">
                        &nbsp;</td>
                </tr>
            </table>
        </div>
        <asp:Label Visible ="false" ID="lblDebug" runat="server" Text="Debug"></asp:Label>
    </form>
</body>
</html>
