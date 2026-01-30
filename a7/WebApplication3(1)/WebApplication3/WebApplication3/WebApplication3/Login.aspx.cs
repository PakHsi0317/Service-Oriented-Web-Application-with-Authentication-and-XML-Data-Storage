using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Encryption;

namespace WebApplication3
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            // Check if the page is loaded for the first time
            Label1.Text = "";
            if (!IsPostBack)
            {
                // Show image
                Image1.Visible = true;

                // Initialize image verification service client
                ImageService.ServiceClient client = new ImageService.ServiceClient();

                // Get a random captcha string of length 4
                string captcha = client.GetVerifierString("4");

                // Define a regular expression to match alphanumeric characters
                Regex regex = new Regex(@"^[A-Za-z0-9]+$");

                // Generate a new captcha string if it does not match the regular expression
                while (!regex.IsMatch(captcha))
                {
                    captcha = client.GetVerifierString("4");
                }

                // Generate the URL of the captcha image
                string url = "http://venus.sod.asu.edu/WSRepository/Services/ImageVerifier/Service.svc/GetImage/" + captcha;

                // Set the URL of the captcha image
                Image1.ImageUrl = url; 
            }

            // Get the IP address of the client
            HttpRequest request = HttpContext.Current.Request;
            string result = request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(result)) { result = request.ServerVariables["REMOTE_ADDR"]; }
            if (string.IsNullOrEmpty(result)) { result = request.UserHostAddress; }
            if (string.IsNullOrEmpty(result)) { result = "0.0.0.0"; }

            // Check if the user is already authenticated
            HttpCookie myCookies = Request.Cookies["myCookieId"];   
            if ((myCookies != null) && (myCookies["Name"] != ""))
            {
                // Redirect the user to the home page
                FormsAuthentication.RedirectFromLoginPage(myCookies["Name"], CheckBox1.Checked);
            }
        }

        // This method is executed when the captcha refresh button is clicked
        protected void Button2_Click(object sender, EventArgs e)
        {
            // Show image
            Image1.Visible = true;

            // Initialize image verification service client
            ImageService.ServiceClient client = new ImageService.ServiceClient();

            // Get a random captcha string of length 4
            string captcha = client.GetVerifierString("4");

            // Define a regular expression to match alphanumeric characters
            Regex regex = new Regex(@"^[A-Za-z0-9]+$");

            // Generate a new captcha string if it does not match the regular expression
            while (!regex.IsMatch(captcha))
            {
                captcha = client.GetVerifierString("4");
            }

            // Generate the URL of the captcha image

            string url = "http://venus.sod.asu.edu/WSRepository/Services/ImageVerifier/Service.svc/GetImage/" + captcha;

            // Set the URL of the captcha image
            Image1.ImageUrl = url; 
        }

        // This method is executed when the login button is clicked
        protected void Button3_Click(object sender, EventArgs e)
        {
            // Check if the captcha has been obtained
            if (Image1.ImageUrl == "")
            {
                Label1.Text = "Please get captcha first.";
                return;
            }

            // Extract the captcha string from the image URL
            string captcha = Image1.ImageUrl.Substring(Image1.ImageUrl.Length - 4); 

            if (TextBox3.Text != captcha)
            {
                Label1.Text = "Captcha Error!";
                return;
            }

            XmlDocument xmlDoc = new XmlDocument();
            string fLocation = Path.Combine(HttpRuntime.AppDomainAppPath, @"App_Data\Member.xml");
            xmlDoc.Load(fLocation);
            XmlNode root = xmlDoc.SelectSingleNode("Accounts");

            XmlNodeList child = root.ChildNodes;
            List<String> list = new List<String>();
            for (int i = 0; i < child.Count; i++)   
            {
                if (child[i].ChildNodes[0].InnerText == TextBox1.Text)  
                {
                    if (child[i].ChildNodes[1].InnerText == encrypt.Encrypt(TextBox2.Text))  
                    {
                        Label1.Text = "Welcome " + child[i].ChildNodes[0].InnerText;

                        HttpCookie myCookies = new HttpCookie("myCookieId");   
                        myCookies["Name"] = TextBox1.Text;      
                        myCookies["Password"] = TextBox2.Text;
                        myCookies.Expires = DateTime.Now.AddDays(2);  
                        Response.Cookies.Add(myCookies);   

                        FormsAuthentication.RedirectFromLoginPage(TextBox1.Text, CheckBox1.Checked);


                        return;
                    }
                    else
                    {
                        Label1.Text = "Password is wrong!";
                        return;
                    }

                }

            }

            Label1.Text = "Username is not exist!";
            return;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }

        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}