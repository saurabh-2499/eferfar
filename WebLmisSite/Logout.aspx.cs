using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] != null && Application["Users"]!=null)
        {
            List<User> users = (List<User>)Application["Users"];
            users.RemoveAll(w => w.UserName == Convert.ToString(Session["UserName"]));
            Application["Users"] = users;
        }

        Response.Redirect("utility_pgLogout.aspx", false);
    }
}