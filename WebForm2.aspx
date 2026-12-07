<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="WebApplication2.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <a href="http://localhost:44367/Default.aspx">Home page</a>

            <b>Список документов</b>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
                DataSourceID="ObjectDataSource1">
                <Columns>
                    <asp:CommandField ShowEditButton="True" />
                    <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" SortExpression="Id" />
                    <asp:BoundField DataField="DataDoc" HeaderText="DataDoc" SortExpression="DataDoc" />
                    <asp:BoundField DataField="NomerDoc" HeaderText="NomerDoc" SortExpression="NomerDoc" />
                    <asp:TemplateField HeaderText="KontragentName" SortExpression="KontragentName">
                        <EditItemTemplate>
                            <asp:DropDownList ID="DropDownList1" runat="server" DataSourceID="ObjectDataSource2"
                                DataTextField="Naimenovanie" DataValueField="Id" SelectedValue='<%# Bind("Kontragent") %>'>
                            </asp:DropDownList>
                            <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" SelectMethod="GetData"
                                TypeName="WebApplication2.Kontragent"></asp:ObjectDataSource>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("KontragentName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Uid" HeaderText="Uid" ReadOnly="True" SortExpression="Uid" />
                    <asp:TemplateField HeaderText="Действия">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" ID="RedTableChast" NavigateUrl="http://localhost:44367/WebForm3.aspx?n1=76">Редактировать табличную часть</asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="WebApplication2.TableDoc" UpdateMethod="Update">
                <UpdateParameters>
                    <asp:Parameter Name="Id" Type="Int32" />
                    <asp:Parameter Name="DataDoc" Type="DateTime" />
                    <asp:Parameter Name="NomerDoc" Type="String" />
                    <asp:Parameter Name="Kontragent" Type="Int32" />
                    <asp:Parameter Name="Uid" Type="Int32" />
                </UpdateParameters>
            </asp:ObjectDataSource>
        </div>
    </form>
</body>
</html>
