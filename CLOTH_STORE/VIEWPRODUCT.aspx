<%@ Page Title="" Language="C#" MasterPageFile="~/CLOTH.Master" AutoEventWireup="true" CodeBehind="VIEWPRODUCT.aspx.cs" Inherits="CLOTH_STORE.VIEWPRODUCT" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="w-100">
        <tr>
            <td>
                <asp:DataList ID="DataList1" runat="server" RepeatColumns="5">
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Eval("PRO_NAME") %>'></asp:Label>
                        <br />
                        <asp:ImageButton ID="ImageButton1" runat="server" CommandArgument='<%# Eval("PRO_ID") %>' Height="208px" ImageUrl='<%# Eval("PRO_IMAGE") %>' OnCommand="ImageButton1_Command" Width="231px" />
                        <br />
                        <asp:Label ID="Label2" runat="server" Text='<%# Eval("DESCRIPTION") %>'></asp:Label>
                    </ItemTemplate>
                </asp:DataList>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
