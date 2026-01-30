<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StaffLogin.aspx.cs" Inherits="WebApplication3.StaffLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Welcome Staff!<br />
            ex. User name: TA<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Password: Cse44598!<br />
            <br />
            User name:
            <asp:TextBox ID="TextBox1" runat="server" Width="170px"></asp:TextBox>
            <br />
            <br />
            Password:
            <asp:TextBox ID="TextBox2" runat="server" Width="165px" TextMode="Password"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Log in" />
&nbsp;<br />
            <br />
            <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
        </div>
    </form>
</body>
</html>
