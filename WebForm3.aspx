<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm3.aspx.cs" Inherits="WebApplication2.TableTableChast" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <a href="http://localhost:44367/Default.aspx">Home page</a>

            <b>Приходная накладная</b>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" 
                DataSourceID="ObjectDataSource1">
                <Columns>
                    <asp:CommandField ShowEditButton="True" />
                    <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" SortExpression="Id" />
                    <asp:TemplateField HeaderText="Nomenklatura" SortExpression="Nomenklatura">
                        <EditItemTemplate>
                            <asp:DropDownList ID="DropDownList1" runat="server" DataSourceID="ObjectDataSource2"
                                DataTextField="Nomenklatura" DataValueField="Id" SelectedValue='<%# Bind("Nomenklatura") %>'>
                            </asp:DropDownList>
                            <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" SelectMethod="GetData"
                                TypeName="WebApplication2.Nomenklatura"></asp:ObjectDataSource>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("NomenklaturaName") %>'></asp:Label>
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
                    <asp:BoundField DataField="Kolichestvo" HeaderText="Kolichestvo" SortExpression="Kolichestvo" />
                    <asp:BoundField DataField="Cena" HeaderText="Cena" SortExpression="Cena" />
                    <asp:BoundField DataField="Summa" HeaderText="Summa" SortExpression="Summa" />
                    <asp:BoundField DataField="Uid" HeaderText="Uid" ReadOnly="True" SortExpression="Uid" />

                </Columns>
            </asp:GridView>

            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="WebApplication2.TableTableChast" UpdateMethod="Update">
                <UpdateParameters>
                    <asp:Parameter Name="Id" Type="Int32" />
                    <asp:Parameter Name="Nomenklatura" Type="Int32" />
                    <asp:Parameter Name="EdIzm" Type="Int32" />
                    <asp:Parameter Name="Kolichestvo" Type="Decimal" />
                    <asp:Parameter Name="Cena" Type="Decimal" />
                    <asp:Parameter Name="Summa" Type="Decimal" />
                    <asp:Parameter Name="Uid" Type="Int32" />
                </UpdateParameters>
            </asp:ObjectDataSource>
        </div>
    </form>
</body>
</html>
