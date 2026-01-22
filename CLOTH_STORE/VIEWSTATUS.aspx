<%@ Page Title="" Language="C#" MasterPageFile="~/CLOTH.Master" AutoEventWireup="true" CodeBehind="VIEWSTATUS.aspx.cs" Inherits="CLOTH_STORE.VIEWSTATUS" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="ORDER_ID" OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating">
        <Columns>
            <asp:CommandField HeaderText="EDIT" ShowEditButton="True" />
            <asp:BoundField DataField="PRO_NAME" HeaderText="PRODUCT NAME" />
            <asp:BoundField DataField="QUANTITY" HeaderText="QUANTITY" />
            <asp:BoundField DataField="SUBTOTAL" HeaderText="SUBTOTAL" />
            <asp:BoundField DataField="DATE" HeaderText="DATE" />
            <asp:BoundField DataField="ORDER_STATUS" HeaderText="ORDER STATUS" />
        </Columns>
    </asp:GridView>
</asp:Content>
