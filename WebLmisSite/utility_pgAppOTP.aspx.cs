using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;

public partial class pgAppOTP : System.Web.UI.Page
{
    clsCommonFunction obj;
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        obj = new clsCommonFunction((clsUser)Session["User"]);
        
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bool cond = Convert.ToBoolean(obj.funReturnSingleValueInteger("rcis_uni.tbl_App_otp", "case when (((max(timestatus)+'10 minute'::INTERVAL))<now()) is null then true else (((max(timestatus)+'10 minute'::INTERVAL))<now()) end", "sevarthid='" + Convert.ToString(Session["UserName"]) + "'", ""));
            if (!cond)
            {
                btnOTP.Enabled = false;
            }
        }
    }
    protected void btnOTP_Click(object sender, EventArgs e)
    {
        string otp = SFix.RandomString_alphanumeric().ToString();
     
        obj.funInsertValueLinkage("rcis_uni.tbl_App_otp", "sevarthid, otp,timestatus", "'" + Convert.ToString(Session["UserName"]) + "','" + otp + "',now()");

        lblmsg.Text = "DDM आज्ञावली वापरण्यासाठी पुढील  सांकेतांक वापरावा : ";
            lblOTP.Text = otp;
            btnOTP.Enabled = false;

    }
}