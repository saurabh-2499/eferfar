using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;

public partial class utility_pgNoticeDateRequest : System.Web.UI.Page
{

    StringBuilder sb = new StringBuilder();
    clscommonfun objclsCommFun;
    clsCommonFunction objclsCommFunction;
    clscommonfunedit objclscommonfunedit;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(0));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclsCommFun = new clscommonfun((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objclsCommFunction = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                bindGrid();
                bindDropDown();
               // objclsCommFun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlVillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as v join " + Convert.ToString(Session["SchemaName"]) + ".m_officermast as o on v.ccode=o.ccode", "distinct v.ccode,v.village_name", "o.username='" + Convert.ToString(Session["UserName"]) + "'", "village_name");
                Cache[Page.Request.FilePath + "page_heading"] = "मागील नोटीस बजावल्याची दिनांक भरण्यासाठी विनंती करणे";
                Page.Title = "मागील नोटीस बजावल्याची दिनांक भरण्यासाठी विनंती करणे";
            }
            catch (Exception ex)
            {
                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                if (Session["UserName"] != null)
                    error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
                else
                    error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
                string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
    }

    private void bindDropDown()
    {
        try{
        objclsCommFun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlferfar, Convert.ToString(Session["SchemaName"]) + ".mutregister as a join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as b on a.ccode=b.ccode", "distinct a.mut_no,a.mut_no", "a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.mut_no>b.pending_mut_no_cnt and mut_status_code=1 and a.mut_no not in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".notice_date_permission  where ccode='" + Convert.ToString(Session["ccode"]) + "')", "");
             }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }    
    }


    protected void tbnSave_Click1(object sender, EventArgs e)
    {
        try
        {
            if (ddlferfar.SelectedIndex > 0 && txtRemark.Text != "")
            {
                objclsCommFunction.funInsertValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".notice_date_permission", " ccode, mut_no,  application_date, talathi_remark", "'" + Convert.ToString(Session["ccode"]) + "'," + ddlferfar.SelectedValue + ",now(),'" + txtRemark.Text + "'", Convert.ToString(Session["UserName"]));
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript' >alert('माहिती साठवली.');</script>");
                bindGrid();
                ddlferfar.SelectedIndex = 0;
                txtRemark.Text = "";
                bindDropDown();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript' >alert('योग्य माहिती भरा.');</script>");
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

    private void bindGrid()
    {
        try
        {
            DataSet dsmasterdata = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".notice_date_permission", "distinct mut_no,to_char(application_date,'DD/MM/YYYY') as application_date,talathi_remark,decision_date,case when decision_date is null then 'निर्णय प्रलंबित आहे' else case when permission_granted is true then 'परवानगी दिलेली आहे' else 'परवानगी नाकारलेली आहे' end end as permission_granted,permission_granted as permission_granted1", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no in (select distinct a.mut_no from " + (string)Session["SchemaName"] + ".mutregister as a join " + (string)Session["SchemaName"] + ".m_village_census as b on a.ccode=b.ccode where a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.mut_no>b.pending_mut_no_cnt and a.mut_status_code=1)", "mut_no");

            if (dsmasterdata != null && dsmasterdata.Tables[0].Rows.Count > 0)
            {
                gdvCertify.DataSource = dsmasterdata;
                gdvCertify.DataBind();
            }
            //else
            //{
            //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript'>alert('माहिती उपलब्ध नाही');</script>");
            //}
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void gdvCertify_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string descision = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "permission_granted1"));
                string date = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "decision_date"));
                if (descision != "")
                {
                    if (Convert.ToBoolean(descision))
                    {
                        e.Row.BackColor = System.Drawing.Color.LightGreen;
                    }
                    else
                    {
                        if (date == "")
                        {
                            e.Row.BackColor = System.Drawing.Color.Yellow;
                        }
                        else
                        {
                            e.Row.BackColor = System.Drawing.Color.Crimson;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}