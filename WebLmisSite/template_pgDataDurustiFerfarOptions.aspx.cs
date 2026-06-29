using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
public partial class pgCIR : System.Web.UI.Page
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
        if (!Page.IsPostBack)
        {

            Cache[Page.Request.FilePath + "page_heading"] = "डाटा दुरुस्ती फेरफाराची माहिती भरणे";
        }
         
    }
    protected void rdblCIROptions_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (rdblCIROptions.SelectedValue == "1")
        {
            Session["option"] = 1;
            Response.Redirect("template_SurveyDuplicateCorrections.aspx", false);
         
        }
        if (rdblCIROptions.SelectedValue == "2")
        {
            Session["option"] =2;
            Response.Redirect("template_SurveyDuplicate7AreaCorrections.aspx", false);
        }
       
        
    }
}