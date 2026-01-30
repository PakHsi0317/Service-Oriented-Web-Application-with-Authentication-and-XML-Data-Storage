<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Staff.aspx.cs" Inherits="WebApplication3.Costomers.Staff" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" style="height: 26px" Text="Sign Out" />
            <br />
            <br />
            We now have <asp:Label ID="Label1" runat="server" BorderColor="Black" ForeColor="#FF0066" Text="Label"></asp:Label>
&nbsp;member.<br />
            <br />
            TA:
            <br />
            <asp:ListBox ID="ListBox2" runat="server" Height="172px" Width="156px"></asp:ListBox>
            <br />
            <br />
            <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Delete" />
&nbsp;<asp:Label ID="Label3" runat="server" Text="Label"></asp:Label>
            <br />
            <br />
            User name: <asp:TextBox ID="TextBox1" runat="server" Width="142px"></asp:TextBox>
            <br />
            <br />
            Password:
            <asp:TextBox ID="TextBox2" runat="server" Width="143px"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Add" />
        </div>
    </form>
</body>
</html>
