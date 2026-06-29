using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;
public partial class LandingPageSDO : System.Web.UI.Page
{
    clscommonfunedit objclscommonfunedit;
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);



    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataSet set = objclscommonfunedit.funReturnDataSet("select district_name,district_code from rcis_uni.m_district_census where district_code='" + Convert.ToString(Session["DistCode"]) + "' and district_code::int<37 and district_code::int<>0 order by district_name");
            ddlDistrict.DataSource = set.Tables[0].DefaultView;
            ddlDistrict.DataValueField = set.Tables[0].Columns[1].ColumnName;
            ddlDistrict.DataTextField = set.Tables[0].Columns[0].ColumnName;
            ddlDistrict.DataBind();
            ddlDistrict.Items.Insert(0, "-------निवडा------");
            ddlDistrict.SelectedIndex = 0;
        }
    }
    protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlDistrict.SelectedIndex != 0)
        {
            clsUser objUser = new clsUser();
            objUser.databaseType = "";
            objUser.userName = Convert.ToString(Session["UserName"]);
            objUser.userType = Convert.ToString(Session["user_type"]);
            objUser.district_code = ddlDistrict.SelectedValue.Trim();
            objUser.val = "";
            Session["User"] = objUser;
            Session["DataBaseName"] = ddlDistrict.SelectedValue;
            Session["DistrictName"] = ddlDistrict.SelectedItem.Text;
            objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
            objclscommonfunedit.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlTaluka, "rcis_uni.m_taluka_census  order by taluka_name", "taluka_code||'#'||sch_name,taluka_name", "", "");
        }
    }
    protected void ddlTaluka_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlTaluka.SelectedIndex != 0)
        {
            Session["TalukaName"] = ddlTaluka.SelectedItem.Text;
            Session["TalukaCode"] = ddlTaluka.SelectedValue.Split('#')[0];
            Session["SchemaName"] = ddlTaluka.SelectedValue.Split('#')[1];
            
        }
    }
}