<%@ Page Language="C#" AutoEventWireup="true" CodeFile="QA.aspx.cs" Inherits="QA" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 210px;
        }

        .auto-style2 {
            width: 210px;
            text-align: center;
        }

        .auto-style3 {
            width: 210px;
            height: 160px;
        }

        .auto-style4 {
            height: 160px;
        }
    </style>
    <link rel="stylesheet" type="text/css" href="Scripts/StyleSheet.css">
    <script src="scripts/jquery-3.3.1.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            //alert('test');
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <header>
            <h1>QA</h1>
            <nav>
                <asp:Button ID="btnOpenList" runat="server" OnClick="btnOpenList_Click" Text="Open List" />
                <asp:Button ID="btnReports" runat="server" OnClick="btnReports_Click" Text="Reports" />
                <asp:Button ID="btnCopyFrom" runat="server" OnClick="btnCopyFrom_Click" Text="Copy From" />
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
                    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" OnSelecting="SqlDataSource1_Selecting" SelectCommand="SELECT * FROM vw_SalesOppsCust"></asp:SqlDataSource>
                </td>
                <td class="auto-style5">&nbsp;</td>
                <td class="auto-style5">&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblItemId" runat="server" Text="ItemID:"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlItemID" runat="server" DataSourceID="SqlDataSource2" DataTextField="Label" DataValueField="Value">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT * FROM vw_SalesOppsItem"></asp:SqlDataSource>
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
                                    <asp:LinkButton ID="lnkDownload" Text="Download" CommandArgument='<%# Eval("AttachmentPath") %>' runat="server" ></asp:LinkButton>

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
                </td>
                <td class="auto-style1">
                    <asp:Label ID="lblDateOfSupply" runat="server" Text="Date of Supply:"></asp:Label>
                </td>
                <td class="auto-style5">
                    <asp:TextBox ID="txtDateOfSupply" runat="server" TextMode="Date"></asp:TextBox>
                </td>


            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblSupplyChainDate" runat="server" Text="Supply Chain:"></asp:Label>
                </td>
                <td class="auto-style5">
                    <asp:TextBox ID="txtSupplyChainDate" runat="server" TextMode="Date"></asp:TextBox>
                </td>

                <td class="auto-style1">
                    <asp:Label ID="lblEstimatedProdDate" runat="server" Text="Estimated Production Date:"></asp:Label>
                </td>
                <td class="auto-style5">
                    <asp:TextBox ID="txtEstimatedProdDate" runat="server" TextMode="Date"></asp:TextBox>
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
                </td>
                <td class="auto-style5">Approval Notes:</td>
                <td class="auto-style5">
                    <asp:TextBox ID="TextBox1" runat="server" Height="150px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                </td>
            </tr>
            
        </table>
        <table>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblAprove" runat="server" Text="Approve/Reject"></asp:Label>
                </td>
                <td>
                    <asp:RadioButtonList ID="rbl1" runat="server" RepeatDirection="Horizontal" Width="100%">
                    <asp:ListItem Text="Approve" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Deny" Value="2"></asp:ListItem>
                    </asp:RadioButtonList>                    
                </td>
            </tr>
            
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblReasonCode" runat="server" Text="Reason Code:"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlReasonCode" runat="server" DataSourceID="Item" DataTextField="ReasonCode" DataValueField="ReasonCode">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="Item" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT * FROM [ReasonCode]"></asp:SqlDataSource>
                </td>
            </tr>
            
            
            <tr>
                <td class="auto-style3">
                    <asp:Label ID="lblApprovalComments" runat="server" Text="Approval comments:"></asp:Label>
                </td>
                <td class="auto-style4">
                    <asp:TextBox ID="txtApprovalComments" runat="server" Height="150px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                </td>
            </tr>
            
            

            <tr>
                <td class="auto-style2">
                    <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
                </td>
                <td>
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                </td>
            </tr>
        </table>
        </div>
        <asp:Label Visible="false" ID="lblDebug" runat="server" Text="Debug"></asp:Label>
        
    </form>
</body>
</html>
