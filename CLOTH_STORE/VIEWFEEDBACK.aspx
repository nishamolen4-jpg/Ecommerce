<%@ Page Title="" Language="C#" MasterPageFile="~/CLOTH.Master" AutoEventWireup="true" CodeBehind="VIEWFEEDBACK.aspx.cs" Inherits="CLOTH_STORE.VIEWFEEDBACK" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="w-100">
        <tr>
            <td>
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="USER_ID" OnRowCommand="GridView1_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="USER_NAME" HeaderText="CUSTOMER NAME" />
                        <asp:BoundField DataField="FB_MSG" HeaderText="FEED BACK" />
                        <asp:TemplateField HeaderText="REPLAY">
                            <ItemTemplate>
                                <asp:Button ID="Button1" runat="server" CommandArgument='<%# Eval("USER_ID") %>' Text="Replay" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                   
                </asp:GridView>
            </td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
