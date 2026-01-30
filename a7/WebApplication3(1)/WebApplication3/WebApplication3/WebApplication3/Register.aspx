<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="WebApplication3.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Register a New Account!</h2>
            Current number of members:<asp:Label ID="Label7" runat="server" Text="Label"></asp:Label>
            , come and join us!<br />
            If you become one of our users, you&#39;ll be able to save highlights you find in articles for later viewing.<br />
            <br />
            *User Name:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox1" runat="server" Width="162px"></asp:TextBox>
            <asp:Label ID="Label3" runat="server" ForeColor="Red" Text="Label"></asp:Label>
            <br />
            <br />
            *Password:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:TextBox ID="TextBox2" runat="server" Width="164px"></asp:TextBox>
            <br />
            <br />
            *Confirm Password:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox3" runat="server" Width="159px"></asp:TextBox>
            <asp:Label ID="Label4" runat="server" ForeColor="Red" Text="Label"></asp:Label>
            <br />
            <br />
            *Email Adress:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:TextBox ID="TextBox4" runat="server" Width="151px"></asp:TextBox>
&nbsp;( format: <a href="mailto:xxx@xxx.xxx">xxx@xxx.xxx</a> )
            <asp:Label ID="Label5" runat="server" ForeColor="Red" Text="Label"></asp:Label>
            <br />
            <br />
            *Confirm Email Adress:&nbsp;&nbsp;
            <asp:TextBox ID="TextBox5" runat="server" Width="157px"></asp:TextBox>
            <asp:Label ID="Label6" runat="server" ForeColor="Red" Text="Label"></asp:Label>
            <br />
            <br />
            *Captcha:&nbsp;
            <asp:TextBox ID="TextBox6" runat="server" Width="153px"></asp:TextBox>
            <br />
            <br />
            <asp:Image ID="Image1" runat="server" />
&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Get New Capcha" />
            <br />
            <br />
            <br />
            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Register!" />
&nbsp;&nbsp;
            <asp:Label ID="Label2" runat="server" ForeColor="Red" Text="Label"></asp:Label>
        </div>
    </form>
</body>
</html>
