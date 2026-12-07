<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication2.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Справочник номенклатуры</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <a href="http://localhost:44367/Default.aspx">Home page</a>
            <b>Справочник номенклатуры</b>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
                DataSourceID="ObjectDataSource1">
                <Columns>
                    <asp:CommandField ShowEditButton="True" />
                    <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" SortExpression="Id" />
                    <asp:BoundField DataField="Nomenklatura" HeaderText="Nomenklatura" SortExpression="Nomenklatura" />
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
                    <asp:TemplateField HeaderText="EdIzmName" SortExpression="EdIzmName">
                        <EditItemTemplate>
                            <asp:DropDownList ID="DropDownList2" runat="server" DataSourceID="ObjectDataSource3"
                                DataTextField="Naimenovanie" DataValueField="Id" SelectedValue='<%# Bind("EdIzm") %>'>
                            </asp:DropDownList>
                            <asp:ObjectDataSource ID="ObjectDataSource3" runat="server" SelectMethod="GetData"
                                TypeName="WebApplication2.Edizm"></asp:ObjectDataSource>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("EdIzmName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="WebApplication2.Nomenklatura" UpdateMethod="Update">
                <UpdateParameters>
                    <asp:Parameter Name="Original_Id" Type="Int32" />
                    <asp:Parameter Name="Nomenklatura" Type="String" />
                    <asp:Parameter Name="Kontragent" Type="Int32" />
                    <asp:Parameter Name="EdIzm" Type="Int32" />
                    <asp:Parameter Name="Id" Type="Int32" />
                </UpdateParameters>
            </asp:ObjectDataSource>

        </div>
    </form>

</body>
</html>
