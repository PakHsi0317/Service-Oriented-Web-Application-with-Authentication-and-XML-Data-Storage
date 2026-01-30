using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace WebApplication3
{
    public partial class _Default : Page
    {
        // This method is called when the page is loaded request
        protected void Page_Load(object sender, EventArgs e)
        {

            // Check if a cookie with the name "myCookieId" exists in the 
            HttpCookie myCookies = Request.Cookies["myCookieId"];   

            if ((myCookies != null) && (myCookies["Name"] != ""))
            {
                // If the cookie exists and has a non-empty value for the "Name" key,
                // show the "Go to member page" button and welcome message
                Button1.Visible = false;    
                Button2.Visible = true;     
                Label1.Text = "Welcome " + myCookies["Name"] + " !";    
                Label2.Text = "Go to member page";
            }
            else
            {
                // If the cookie does not exist or has an empty value for the "Name" key,
                // hide the buttons and clear the welcome message
                Button1.Visible = true;     
                Button2.Visible = false;
                Label2.Text = "";
                Label1.Text = "";
            }
        }

        // This method is called when the "Go to member page" button is clicked
        protected void Button2_Click(object sender, EventArgs e)
        {
            // Clear all cookies in the current request
            if (HttpContext.Current != null)
            {
                int cookieCount = HttpContext.Current.Request.Cookies.Count;
                for (var i = 0; i < cookieCount; i++)
                {
                    var cookie = HttpContext.Current.Request.Cookies[i];
                    if (cookie != null)
                    {
                        // Set the expiration date of each cookie to a date in the past to delete it
                        var expiredCookie = new HttpCookie(cookie.Name)
                        {
                            Expires = DateTime.Now.AddDays(-1),
                            Domain = cookie.Domain
                        };
                        // Add the expired cookie to the response to delete it
                        HttpContext.Current.Response.Cookies.Add(expiredCookie);
                    }
                }
                // Clear all cookies in the requests
                HttpContext.Current.Request.Cookies.Clear();
            }

            // Clear the welcome message and hide the "Go to member page" button, and sign the user 
            Label1.Text = "";
            Button1.Visible = true; 
            Button2.Visible = false;
            FormsAuthentication.SignOut(); 
            Response.Redirect(Request.Url.ToString());
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            
        }

        protected void Button4_Click1(object sender, EventArgs e)
        {
            Response.Redirect("StaffLogin.aspx");
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            WordCount1.Service1Client service1Client = new WordCount1.Service1Client();
            string result = service1Client.Number2Words(TextBox3.Text);

            // Display the result in TextBox3
            TextBox4.Text = result;
        }
    }
}