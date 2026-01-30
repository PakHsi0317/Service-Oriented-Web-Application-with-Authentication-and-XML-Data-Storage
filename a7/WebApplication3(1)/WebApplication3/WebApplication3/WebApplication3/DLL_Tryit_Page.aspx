<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DLL_Tryit_Page.aspx.cs" Inherits="WebApplication3.DLL_Tryit_Page" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>
                <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Back" />
            </h1>
            <h1>TryIt Page</h1>
            <h3>Encryption DLL</h3>
            <p>&nbsp;</p>
            <p>Password: <asp:TextBox ID="TextBox1" runat="server" Width="168px"></asp:TextBox>
            </p>
            <p>
                <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Encrypt" />
            </p>
            <p>Result:</p>
            <p>
                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
            </p>
        </div>
    </form>
</body>
</html>
