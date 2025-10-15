<%@ Page Language="C#" AutoEventWireup="true" CodeFile="QA - Copy.aspx.cs" Inherits="QA" %>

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
