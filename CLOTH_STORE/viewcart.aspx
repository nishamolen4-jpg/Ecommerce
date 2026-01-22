<%@ Page Title="" Language="C#" MasterPageFile="~/CLOTH.Master" AutoEventWireup="true" CodeBehind="viewcart.aspx.cs" Inherits="CLOTH_STORE.viewcart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="CART_ID" OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowDeleting="GridView1_RowDeleting" OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating">
                    <Columns>
                        <asp:CommandField HeaderText="EDIT" ShowEditButton="True" />
                        <asp:CommandField HeaderText="DELETE" ShowDeleteButton="True" />
                        <asp:BoundField DataField="PRO_NAME" HeaderText="PRODUCT NAME" />
                        <asp:BoundField DataField="PRICE" HeaderText="PRICE" />
                        <asp:BoundField DataField="QUANTITY" HeaderText="QUANTITY" />
                        <asp:BoundField DataField="SUBTOTAL" HeaderText="SUBTOTAL" />
                        <asp:ImageField DataImageUrlField="PRO_IMAGE" HeaderText="IMAGE">
                            <ControlStyle Height="100px" Width="100px" />
                        </asp:ImageField>
                    </Columns>
                </asp:GridView>
    
    
                <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Place Order" />
           
    
</asp:Content>
