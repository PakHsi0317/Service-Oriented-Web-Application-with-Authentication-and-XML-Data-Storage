using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using System.Reflection.Emit;

namespace WebApplication3.Costomers
{
    public partial class Member : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Top10ContentWord.ServiceClient myproxy = new Top10ContentWord.ServiceClient();

            string str = TextBox1.Text;
            List<string> res = new List<string>(myproxy.GetTop10(str));
            for (int i = 0; i < res.Count; i++)
            {
                res[i] = (i + 1).ToString() + ". " + res[i];
            }

            TextBox2.Text = String.Join(" ", res);
        }
    }
}