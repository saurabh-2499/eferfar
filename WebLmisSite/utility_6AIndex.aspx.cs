using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;

public partial class utility_6AIndex : System.Web.UI.Page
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
            Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
        }
        else
        {
           
             Cache[Page.Request.FilePath + "page_heading"] ="विवादग्रस्त प्रकरणांचा चालू  क्रमांक भरणे";
            if (Convert.ToString(Session["pageid"]) != Convert.ToString(ViewState[Convert.ToString(Session["pageid"])]))
            {
                try
                {
                    Session["ccode"] = "";
                    Response.Redirect("utility_pgVillageSelection.aspx", true);
                }
                catch (Exception ex) { }
                return;
            }
        }
        if (!IsPostBack)
        {
            int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".ahwal6a_running_index", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and ahwal6a_no <>0 ", "");
            if (cnt == 0)
            {
                txt_6a_index.Enabled = true;
                btnSave.Enabled = true;
            }
            else
            {
                txt_6a_index.Enabled = false;
                btnSave.Enabled = false;
            }

            txt_6a_index.Attributes.Add("onkeypress", "IsDigit(this,event)");
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (txt_6a_index.Text != "")
        {
            int cnt = obj.funInsertValue(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".ahwal6a_running_index", "ccode,ahwal6a_no", "'" + Convert.ToString(Session["ccode"]) + "'," + txt_6a_index.Text);
            txt_6a_index.Enabled = false;
            btnSave.Enabled = false;
            lblMessage.Text = "माहिती साठवली.";
            lblMessage.ForeColor = System.Drawing.Color.Red;
        }
        else
        {
            lblMessage.Text = "कृपया , विवादग्रस्त प्रकरणांचा  चालू  अनुक्रमांक भरा ";
            lblMessage.ForeColor = System.Drawing.Color.Red;

        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("notice_pgsellerDate.aspx", false);
    }
}