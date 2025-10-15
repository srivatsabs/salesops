<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Edit.aspx.cs" Inherits="Edit" %>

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
    </style>
    <link rel="stylesheet" type="text/css" href="Scripts/StyleSheet.css">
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
                    <asp:SqlDataSource ID="SalesPeople" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT * FROM [vw_SalesOppsSalesman]"></asp:SqlDataSource>
                </td>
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
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblItemId" runat="server" Text="ItemID:"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlItemID" runat="server" DataSourceID="Item" DataTextField="Label" DataValueField="Value">
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="Item" runat="server" ConnectionString="<%$ ConnectionStrings:SupherbCustomConnectionString %>" SelectCommand="SELECT * FROM [vw_SalesOppsItem] ORDER BY [Label]"></asp:SqlDataSource>
                </td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblStartDate" runat="server" Text="Start Date:"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtStartDate" runat="server" TextMode="Date"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblEndDate" runat="server" Text="End Date:"></asp:Label>
                </td>
                <td>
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
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblExistingForecast" runat="server" Text="Existing Forecast:"></asp:Label>
                </td>
                <td>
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
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblSpecialReqs" runat="server" Text="Special Requirements:"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtSpecialReqs" runat="server" Height="150px" TextMode="MultiLine" Width="450px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblSpecialGrade" runat="server" Text="Is Special Grade?"></asp:Label>
                </td>
                <td>
                    <asp:CheckBox ID="chkSpecialGrade" runat="server" />
                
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
                    <asp:FileUpload ID="fileAttachment" runat="server" AllowMultiple="true" />
                </td>
                
            </tr>
            <tr>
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

            </tr>

            <tr>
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

            </tr>
            <tr>
                <td class="auto-style1">
                    <asp:Label ID="lblNPR" runat="server" Text="NPR"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtNPR" runat="server" />
                </td>

            </tr>
            <tr>
                <td  class="auto-style1">
                    <asp:Label ID="lblAttachment" runat="server" Text="Attachment"></asp:Label>
                </td>
                <td>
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
                    <asp:FileUpload ID="fileApprovalDoc" runat="server" AllowMultiple="true" />
                </td>

            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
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
