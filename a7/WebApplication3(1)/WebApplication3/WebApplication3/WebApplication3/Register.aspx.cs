using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using Encryption;
using System.Xml;
using System.IO;

namespace WebApplication3
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Clear the labels
            Label2.Text = " ";
            Label3.Text = " ";
            Label4.Text = " ";
            Label5.Text = " ";
            Label6.Text = " ";

            if (!IsPostBack)
            {
                // Show the captcha image
                Image1.Visible = true;

                // Call the captcha generation web service to get a new captcha 
                ImageService.ServiceClient client = new ImageService.ServiceClient();
                string captcha = client.GetVerifierString("4");

                // Check that the captcha string only contains alphanumeric 
                Regex regex = new Regex(@"^[A-Za-z0-9]+$");
                while (!regex.IsMatch(captcha))
                {
                    captcha = client.GetVerifierString("4");
                }

                // Construct the URL of the captcha image and set it as the image source
                string url = "http://venus.sod.asu.edu/WSRepository/Services/ImageVerifier/Service.svc/GetImage/" + captcha;
                Image1.ImageUrl = url;  
                
            }

            XmlDocument xmlDoc = new XmlDocument();//Creat XmlDocument instance
            string fLocation = Path.Combine(HttpRuntime.AppDomainAppPath, @"App_Data\Member.xml");
            xmlDoc.Load(fLocation);
            XmlNode root = xmlDoc.SelectSingleNode("Accounts");//find node
            XmlNodeList child = root.ChildNodes;//return childe node as a list
            Label7.Text = child.Count.ToString();   //show how much member users now.

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            // Show the captcha image
            Image1.Visible = true;

            // Call the captcha generation web service to get a new captcha 
            ImageService.ServiceClient client = new ImageService.ServiceClient();
            string captcha = client.GetVerifierString("4");

            // Check that the captcha string only contains alphanumeric characters
            Regex regex = new Regex(@"^[A-Za-z0-9]+$");
            while (!regex.IsMatch(captcha))
            {
                captcha = client.GetVerifierString("4");
            }

            // Construct the URL of the captcha image and set it as the image source
            string url = "http://venus.sod.asu.edu/WSRepository/Services/ImageVerifier/Service.svc/GetImage/" + captcha;
            Image1.ImageUrl = url;  
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            // Check that all required fields are filled
            if (TextBox1.Text == "" || TextBox2.Text == "" || TextBox3.Text == "" || TextBox4.Text == "" || TextBox5.Text == "")
            {
                Label2.Text = "Please input all required fields";
                return;
            }

            // Check that the passwords match
            if (TextBox2.Text != TextBox3.Text)
            {
                Label4.Text = "Two times the password input does not match. Please check.";
                return;
            }

            // Check that the email is in the correct format
            if (!Regex.IsMatch(TextBox4.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Label5.Text = "Wrong format of email";
                return;
            }

            // Check that the email confirmation matches the email
            if (TextBox4.Text != TextBox5.Text)
            {
                Label6.Text = "Two times the email input does not match. Please check.";
                return;
            }

            // Get the user input for username, password, and email
            string user_name = TextBox1.Text;
            string password = encrypt.Encrypt(TextBox2.Text);   
            string email = TextBox4.Text;

            XmlDocument xmlDoc = new XmlDocument();
            string fLocation = Path.Combine(HttpRuntime.AppDomainAppPath, @"App_Data\Member.xml");
            xmlDoc.Load(fLocation);
            XmlNode root = xmlDoc.SelectSingleNode("Accounts");

            XmlNodeList child = root.ChildNodes;
            List<String> list = new List<String>();
            for (int i = 0; i < child.Count; i++)
            {
                list.Add(child[i].ChildNodes[0].InnerText);
            }

            if (list.Contains(user_name))  
            {
                Label3.Text = "Username already exists!";
                return;
            }

           
            if (Image1.ImageUrl == "")
            {
                Label2.Text = "Please get captcha first.";
                return;
            }
            string captcha = Image1.ImageUrl.Substring(Image1.ImageUrl.Length - 4); 

            if (captcha != TextBox6.Text)
            {
                Label2.Text = "Captcha Wrong!";
                return;
            }

            XmlElement ac = xmlDoc.CreateElement("Account");
            XmlElement ele1 = xmlDoc.CreateElement("User");
            ele1.InnerText = user_name;
            ac.AppendChild(ele1);   

            XmlElement ele2 = xmlDoc.CreateElement("Password");
            ele2.InnerText = password;
            ac.AppendChild(ele2);

            XmlElement ele3 = xmlDoc.CreateElement("email");
            ele3.InnerText = email;
            ac.AppendChild(ele3);

            root.AppendChild(ac);
            xmlDoc.Save(fLocation);

            Response.Write("<script>alert('Register successfully！');window.location='Login.aspx';</script>");
        

        }
    }
}