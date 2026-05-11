using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LOGINAPP
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text;
            string password = txtpassword.Text;

            if(username == "admin" && password == "admin@123")
            {

                Response.Redirect("welcome.aspx?username=admin");
            }
            else if(username == "user" && password == "user@123")
            {
                Response.Redirect("welcome.aspx?username=user");
            }
            else
            {
                Lblerror.Text = "Invalid username or password";
            }
        }
    }
}