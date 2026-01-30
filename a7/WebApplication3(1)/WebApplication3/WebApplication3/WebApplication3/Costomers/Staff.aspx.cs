using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Encryption;   //using local DLL 
using Microsoft.Ajax.Utilities;

namespace WebApplication3.Costomers
{
    public partial class Staff : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //access member.xml
            XmlDocument xmlDoc = new XmlDocument();//Creat XmlDocument instance
            string fLocation = Path.Combine(HttpRuntime.AppDomainAppPath, @"App_Data\Member.xml");
            xmlDoc.Load(fLocation);
            XmlNode root = xmlDoc.SelectSingleNode("Accounts");//find node
            XmlNodeList child = root.ChildNodes;//return childe node as a list
            Label1.Text = child.Count.ToString();   //show how much member users now.

            //access staff.xml
            XmlDocument xmlDoc2 = new XmlDocument();//Creat XmlDocument instance
            string fLocation2 = Path.Combine(HttpRuntime.AppDomainAppPath, @"App_Data\Staff.xml");
            xmlDoc2.Load(fLocation2);
            XmlNode root2 = xmlDoc2.SelectSingleNode("Accounts");//find node
            XmlNodeList child2 = root2.ChildNodes;//return childe node as a list

            

            if (!IsPostBack) //get info from staff.xml and show in listbox
            {
                List<String> list2 = new List<String>();//store use name
                for (int i = 0; i < child2.Count; i++)// traverse all user name and add in a list
                {
                    list2.Add(child2[i].ChildNodes[0].InnerText);
                }
                ListBox2.DataSource = list2;//show in listbox
                ListBox2.DataBind();//bind to listbox
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            FormsAuthentication.SignOut();
            //Server.Transfer("~/Default.aspx");
            Response.Redirect("~/Default.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            XmlDocument xmlDoc = new XmlDocument();//Creat XmlDocument instance
            string fLocation = Path.Combine(HttpRuntime.AppDomainAppPath, @"App_Data\Staff.xml");
            xmlDoc.Load(fLocation);
            XmlNode root = xmlDoc.SelectSingleNode("Accounts");
            XmlNodeList child = root.ChildNodes;

            //traverse all node and find the node we want to delete
            for (int i = 0; i < child.Count; i++)
            {
                if (child[i].ChildNodes[0].InnerText == ListBox2.SelectedValue.ToString())//find node
                {
                    root.RemoveChild(child[i]);//delete that node and their all child
                    //Label2.Text = "Delete successfully";
                    xmlDoc.Save(fLocation);//save xml

                    Response.Redirect(Request.Url.ToString());//refresh page and reload user in listbox.
                    return;
                }

            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            //access staff.xml as always and omit comments~
            XmlDocument xmlDoc = new XmlDocument();//access staff.xml as always
            string fLocation = Path.Combine(HttpRuntime.AppDomainAppPath, @"App_Data\Staff.xml");
            xmlDoc.Load(fLocation);
            XmlNode root = xmlDoc.SelectSingleNode("Accounts");

            XmlElement ac = xmlDoc.CreateElement("Account");//create a node 
            XmlElement ele1 = xmlDoc.CreateElement("User");//create a node
            ele1.InnerText = TextBox1.Text;//set node's value
            ac.AppendChild(ele1);   //add this node to others as its child

            XmlElement ele2 = xmlDoc.CreateElement("Password");// same as above
            ele2.InnerText = encrypt.Encrypt(TextBox2.Text);// same as above but set value after encryption by calling local dll
            ac.AppendChild(ele2);// same as above

            root.AppendChild(ac);//add this node to others as its child
            xmlDoc.Save(fLocation);//save
            Response.Redirect(Request.Url.ToString());  //refresh page and reload user in listbox.
        }
    }
}