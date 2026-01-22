<%@ Page Title="" Language="C#" MasterPageFile="~/CLOTH.Master" AutoEventWireup="true" CodeBehind="ADMINHOME.aspx.cs" Inherits="CLOTH_STORE.ADMINHOME" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 460px;
        }
        .auto-style2 {
            width: 474px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="w-100">
        <tr>
            <td>&nbsp;</td>
            <td class="auto-style1">CATEGORY</td>
            <td class="auto-style2">PRODUCT</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td class="auto-style1">
                <asp:ImageButton ID="ImageButton1" runat="server" Height="251px" PostBackUrl="~/CATEGORY.aspx" ImageUrl="~/images.jpg" Width="175px" />
            &nbsp;&nbsp;
                <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/EDIT_CATEGORY.aspx" Font-Bold="True">EDIT CATEGORY</asp:HyperLink>
            </td>
            <td class="auto-style2">
                <asp:ImageButton ID="ImageButton2" runat="server" Height="251px" PostBackUrl="~/PRODUCTS.aspx" ImageUrl="~/screenshot-1081-1709717744322-compressed.png" Width="211px" />
            &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/EDITPRODUCT.aspx" Font-Bold="True">EDIT PRODUCT</asp:HyperLink>
            </td>
            <td>
                <asp:Panel ID="Panel1" runat="server">
                    <table class="w-100">
                        <tr>
                            <td>
                                <asp:LinkButton ID="LinkButton1" runat="server" Font-Bold="True" Font-Italic="True" Font-Size="Medium" ForeColor="Maroon" PostBackUrl="~/VIEWSTATUS.aspx">VIEW AND UPDATE STATUS</asp:LinkButton>
                            </td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="LinkButton2" runat="server" Font-Bold="True" Font-Italic="True" Font-Size="Medium" ForeColor="Maroon" PostBackUrl="~/VIEWFEEDBACK.aspx">VIEW FEEDBACKS</asp:LinkButton>
                            </td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="LinkButton3" runat="server" Font-Bold="True" Font-Italic="True" Font-Size="Medium" ForeColor="Maroon" PostBackUrl="VIEW_USER.aspx">CUSTOMER PROFILE</asp:LinkButton>
                            </td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td class="auto-style1">
                &nbsp;</td>
            <td class="auto-style2">
                &nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td class="auto-style1">
                &nbsp;</td>
            <td class="auto-style2">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td class="auto-style1">
                &nbsp;</td>
            <td class="auto-style2">&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
