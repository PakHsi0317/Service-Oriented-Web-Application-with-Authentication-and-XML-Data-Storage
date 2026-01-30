<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebApplication3._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    

    <p>
        <br />
        <h1>Welcome to WorldFilter Service</h1>
    <a href="DLL_Tryit_Page"><asp:Label ID="Label3" runat="server" Text="DLL TryIt Page"></asp:Label></a>
    </p>
    <p>
        If you are a member:</p>
    <p>
        <asp:Button ID="Button1" runat="server" Text="Sign In" OnClick="Button1_Click" />
&nbsp;&nbsp;
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
&nbsp;&nbsp;
        <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Sign Out" />
    &nbsp;
        <a href="Costomers/Member"><asp:Label ID="Label2" runat="server" ForeColor="#3399FF" Text="Go to member page"></asp:Label></a>
    </p>
    <p>
       <h3>We will help you find easy-words to memorize!</h3>
<p>
    Ex:</p>
    <p>
        You can type in 278, and it will give you &#39;ASU&#39; back. Because &#39;ASU&#39; belongs to my dictionary set.</p>
<p>
        Please enter a sequnce of digit:
        <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
        <asp:Button ID="Button5" runat="server" OnClick="Button5_Click" Text="Button" />
</p>
<p>
        Here is your easy-words:<asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
    </p>
<p>
        &nbsp;</p>
<p>
        &nbsp;</p>
<p>
        If you are TA</p>
    <p>
        Staff Login:
        <asp:Button ID="Button4" runat="server" OnClick="Button4_Click1" Text="Login" />
    </p>
    
    

</asp:Content>
