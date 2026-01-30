using Encryption;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

// Defining the namespace for the current file
namespace WebApplication3
{
    // Defining a partial class called StaffLogin which inherits from System.Web.UI.Page
    public partial class StaffLogin : System.Web.UI.Page
    {
        // Code to be executed on Page_Load event
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = "";
        }

        // Code to be executed when Button1 is clicked
        protected void Button1_Click(object sender, EventArgs e)
        {
            // Creating a new XmlDocument object
            XmlDocument xmlDoc = new XmlDocument();
            // Getting the location of Staff.xml file
            string fLocation = Path.Combine(HttpRuntime.AppDomainAppPath, @"App_Data\Staff.xml");
            // Loading the Staff.xml file into the XmlDocument object
            xmlDoc.Load(fLocation);
            // Getting the root node of the XmlDocument object
            XmlNode root = xmlDoc.SelectSingleNode("Accounts");

            // Getting the child nodes of the root node
            XmlNodeList child = root.ChildNodes;

            // Creating a new list object
            List<String> list = new List<String>();

            // Looping through each child node
            for (int i = 0; i < child.Count; i++)
            {
                // Checking if the first child node of the current child node has the same value as TextBox1
                if (child[i].ChildNodes[0].InnerText == TextBox1.Text)
                {
                    // Checking if the second child node of the current child node has the same value as the encrypted TextBox2 text
                    if (child[i].ChildNodes[1].InnerText == encrypt.Encrypt(TextBox2.Text))
                    {
                        // Redirecting to Staff.aspx page with an alert message
                        Response.Write("<script>alert('As a staff login！');window.location='Costomers/Staff.aspx';</script>");
                        
                    }
                    else
                    {
                        // Setting the error message if the password is wrong and returning
                        Label1.Text = "Password is wrong!";
                        return;
                    }

                }

            }

            // Setting the error message if the username is not found and returning
            Label1.Text = "Username is not exist!";
            return;
        }
    }
}