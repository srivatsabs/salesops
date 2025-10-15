<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Approve.aspx.cs" Inherits="Approve" %>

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
    <link rel="stylesheet" type="text/css" href="Scripts/StyleSheet.css" />
    <script type="text/javascript">
        function validateCommitDate(sender, args) {
            var selectedValue = document.getElementById("ddlApproval").value;
            if (selectedValue == "DENIED" || selectedValue == "PENDING") {
                args.IsValid = true;
                return;
            }
            var minDate = new Date("2021-01-01"); // Replace with your desired minimum date
            var inputDate = new Date(args.Value);
            var invalidDate = new Date("0001-01-01"); // Invalid date to check against
            if (inputDate < minDate || inputDate.getTime() === invalidDate.getTime()) {
                args.IsValid = false;
            } else {
                args.IsValid = true;
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <header>
            <h1>Approve Opportunity</h1>
            <nav>
                <asp:Button ID="btnNew" runat="server" Text="New Opportunity" OnClick="btnNew_Click" />
                <asp:Button ID="btnOpenList" runat="server" OnClick="btnOpenList_Click" Text="Open List" />
                <asp:Button ID="btnReports" runat="server" OnClick="btnReports_Click" Text="Reports" />
            </nav>
        </header>
        <table>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblSalesPerson" runat="server" Text="Sales Person:"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlSalesPerson" runat="server" DataSourceID="SalesPeople" DataTextField="Label" DataValueField="Value">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SalesPeople" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT * FROM vw_SalesOppsSalesman Order by Label"></asp:SqlDataSource>
                </td>
                <td class="auto-style5">&nbsp;</td>
                <td class="auto-style5">&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblInvoiceAccount" runat="server" Text="Invoice Account:"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlInvoiceAccount" runat="server" DataSourceID="SqlDataSource1" DataTextField="Label" DataValueField="VALUE">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" OnSelecting="SqlDataSource1_Selecting" SelectCommand="SELECT * FROM VW_SALESOPPSCUST"></asp:SqlDataSource>
                </td>
                <td class="auto-style5">&nbsp;</td>
                <td class="auto-style5">&nbsp;</td>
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
                <td class="auto-style5">&nbsp;</td>
                <td class="auto-style5">&nbsp;</td>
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
                    <asp:GridView ID="gvProjectFiles" CssClass="gridView" runat="server" CellPadding="5" ShowHeader="false" AutoGenerateColumns="false" Width="100%" border="0" GridLines="None">
                        <Columns>
                            <asp:TemplateField ItemStyle-CssClass="Attachment" ControlStyle-BorderWidth="0">
                                <ItemTemplate>
                                    <asp:Label Text='<%# Eval("Attachment") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField ControlStyle-BorderWidth="0">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDownload" Text="Download" CommandArgument='<%# Eval("AttachmentPath") %>' runat="server" OnClick="DownloadButton_Click"></asp:LinkButton>

                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblSpecialGrade" runat="server" Text="Is Special Grade?"></asp:Label>
                </td>
                <td>
                    <asp:CheckBox ID="chkSpecialGrade" runat="server" />
                </td>
                <td class="auto-style1">
                    <asp:Label ID="lblForecastOnceApproved" runat="server" Text="Forecast Once Approved"></asp:Label>
                </td>
                <td>
                    <asp:CheckBox ID="chkForecastOnceApproved" runat="server" />
                </td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblKosher" runat="server" Text="Kosher Required"></asp:Label>
                </td>
                <td>
                    <asp:CheckBox ID="chkKosher" runat="server" />
                </td>
                <td class="auto-style1">
                    <asp:Label ID="lblSalesOrder" runat="server" Text="Sales Order Hold"></asp:Label>
                </td>
                <td>
                    <asp:CheckBox ID="chkSalesOrder" runat="server" />
                </td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblFOBLocation" runat="server" Text="FOB Location"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtFOBLocation" runat="server" />
                </td>
                <td class="auto-style1">
                    <asp:Label ID="lblNPR" runat="server" Text="NPR"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtNPR" runat="server" />
                </td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblCommitDate" runat="server" Text="Customer Commit by date:"></asp:Label>
                </td>
                <td class="auto-style5">
                    <asp:TextBox ID="txtCommitDate" runat="server" TextMode="Date"></asp:TextBox>
                    <asp:CustomValidator ID="valCommitDate" runat="server" ControlToValidate="txtCommitDate"
                        ClientValidationFunction="validateCommitDate" ErrorMessage="Please enter a valid commit date"></asp:CustomValidator>
                </td>
                <td class="auto-style1">
                    <asp:Label ID="lblDateOfSupply" runat="server" Text="Date of Supply:"></asp:Label>
                </td>
                <td class="auto-style5">
                    <asp:TextBox ID="txtDateOfSupply" runat="server" TextMode="Date"></asp:TextBox>
                    <asp:CustomValidator ID="valDateOfSupply" runat="server" ControlToValidate="txtDateOfSupply"
                        ClientValidationFunction="validateCommitDate" ErrorMessage="Please enter a valid date of supply"></asp:CustomValidator>
                </td>


            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblSupplyChainDate" runat="server" Text="Supply Chain:"></asp:Label>
                </td>
                <td class="auto-style5">
                    <asp:TextBox ID="txtSupplyChainDate" runat="server" TextMode="Date"></asp:TextBox>
                    <asp:CustomValidator ID="valSupplyChainDate" runat="server" ControlToValidate="txtSupplyChainDate"
                        ClientValidationFunction="validateCommitDate" ErrorMessage="Please enter a valid supply chain date"></asp:CustomValidator>
                </td>

                <td class="auto-style1">
                    <asp:Label ID="lblEstimatedProdDate" runat="server" Text="Estimated Production Date:"></asp:Label>
                </td>
                <td class="auto-style5">
                    <asp:TextBox ID="txtEstimatedProdDate" runat="server" TextMode="Date"></asp:TextBox>
                    <asp:CustomValidator ID="valEstimatedDate" runat="server" ControlToValidate="txtEstimatedProdDate"
                        ClientValidationFunction="validateCommitDate" ErrorMessage="Please enter a valid estimated date"></asp:CustomValidator>
                </td>
            </tr>
            <tr>
                <td class="auto-style1" colspan="2" >
                    <asp:Label ID="lblAppAttach" runat="server" Text="Approval Attachment Supporting document:"></asp:Label>
                    
                </td>
                <td class="auto-style5" colspan="2">
                    <asp:GridView ID="gvAppFiles" CssClass="gridView" runat="server" CellPadding="5" ShowHeader="false" AutoGenerateColumns="false" Width="100%" border="0" GridLines="None">
                        <Columns>
                            <asp:TemplateField ItemStyle-CssClass="Attachment" ControlStyle-BorderWidth="0">
                                <ItemTemplate>
                                    <asp:Label Text='<%# Eval("Attachment") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField ControlStyle-BorderWidth="0">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDownload" Text="Download" CommandArgument='<%# Eval("AttachmentPath") %>' runat="server" OnClick="DownloadButton_Click"></asp:LinkButton>

                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td class="auto-style1">Approval Status:</td>
                <td>
                    <asp:DropDownList ID="ddlApproval" runat="server" DataSourceID="Status" DataTextField="Label" DataValueField="Value">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="Status" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT 'PENDING' as Value, 'PENDING' AS Label
UNION
SELECT 'APPROVED' as Value, 'APPROVED' AS Label
UNION
SELECT 'DENIED' as Value, 'DENIED' AS Label"></asp:SqlDataSource>
                    <br />
                    
                </td>
                <td class="auto-style5">Approval Notes:</td>
                <td class="auto-style5">
                    <asp:TextBox ID="txtApprovalComments" runat="server" Height="150px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
                </td>
                <td>
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                </td>
                <td class="auto-style5">&nbsp;</td>
                <td class="auto-style5">&nbsp;</td>
            </tr>
        </table>
        <asp:Label Visible="false" ID="lblDebug" runat="server" Text="Debug"></asp:Label>
    </form>
</body>
</html>
