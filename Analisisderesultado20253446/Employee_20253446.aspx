<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employee_20253446.aspx.cs" Inherits="Analisisderesultado20253446.Employee_20253446" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>CRUD Employee 20253446</title>
    <style type="text/css">
        body { font-family: Arial, sans-serif; background: #f4f6f8; }
        .auto-style1 { width: 760px; }
        .auto-style3 { font-size: large; width: 210px; }
        .auto-style4 { font-size: large; width: 20px; }
        .auto-style5 { font-size: large; width: 420px; }
        .auto-style6 { font-size: large; margin: 4px; }
        .mensaje { color: red; font-size: medium; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
                <h1>CRUD EMPLOYEE 20253446</h1>
                <p><a href="Default_20253446.aspx">Volver al inicio</a></p>
                <table class="auto-style1">
                    <tr><td class="auto-style3">EmployeeID</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox1" runat="server"></asp:TextBox> <asp:Button ID="Button6" runat="server" Text="Search" OnClick="Button6_Click" /><br /><asp:Label ID="Label1" runat="server" CssClass="mensaje"></asp:Label></td></tr>
                    <tr><td class="auto-style3">LastName</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox2" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">FirstName</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox3" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">MiddleInitial</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox4" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">Address</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox5" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">City</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox6" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">State</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox7" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">ZipCode</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox8" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">Phone</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox9" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">EmailAddress</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox10" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">Password</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox11" runat="server"></asp:TextBox></td></tr>
                    <tr><td class="auto-style3">Status</td><td class="auto-style4">:</td><td class="auto-style5"><asp:TextBox ID="TextBox12" runat="server"></asp:TextBox></td></tr>
                </table>
                <p>
                    <asp:Button ID="Button1" runat="server" CssClass="auto-style6" Text="New" OnClick="Button1_Click" />
                    <asp:Button ID="Button2" runat="server" CssClass="auto-style6" Text="Save" OnClick="Button2_Click" />
                    <asp:Button ID="Button3" runat="server" CssClass="auto-style6" Text="Update" OnClick="Button3_Click" />
                    <asp:Button ID="Button4" runat="server" CssClass="auto-style6" Text="Delete" OnClick="Button4_Click" />
                    <asp:Button ID="Button5" runat="server" CssClass="auto-style6" Text="Show" OnClick="Button5_Click" />
                </p>
                <p>
                    <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Width="1200px">
                        <AlternatingRowStyle BackColor="White" />
                        <EditRowStyle BackColor="#2461BF" />
                        <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                        <RowStyle BackColor="#EFF3FB" />
                        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                    </asp:GridView>
                </p>
            </center>
        </div>
    </form>
</body>
</html>
