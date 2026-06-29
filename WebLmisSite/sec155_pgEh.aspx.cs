using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using LandRecordMasterLibrary;
using System.ComponentModel;
using System.Reflection;

public partial class pgEh : System.Web.UI.Page
{
    clscommonfun con;
    NIC.WebLMISLibrary.clsCommonFunction obj;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         con = new clscommonfun((clsUser)Session["User"]);
         obj = new NIC.WebLMISLibrary.clsCommonFunction((clsUser)Session["User"]);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                if (Convert.ToString(Session["ccode"]).Trim() != string.Empty)
                {

                    DataTable dtMutNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), "rcis_uni.mut155", "distinct mut_no_old,mut_name_old", "ccode='" + Convert.ToString(Session["ccode"]) + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''", "mut_no_old");
                    if (dtMutNo != null && dtMutNo.Rows.Count > 0)
                    {
                        drpMutNo.DataSource = dtMutNo.DefaultView;
                        drpMutNo.DataValueField = Convert.ToString(dtMutNo.Columns["mut_no_old"]);
                        drpMutNo.DataTextField = Convert.ToString(dtMutNo.Columns["mut_no_old"]);
                        drpMutNo.DataBind();
                        drpMutNo.Items.Insert(0, "--- निवडा---");
                        drpMutNo.Enabled = true;
                       // Session["mut_name"] = Convert.ToString(dtMutNo.Rows[0]["mut_name"]);
                    }
                    else
                    {
                        drpMutNo.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('फेरफाराचा अंमल ७/१२ वर योग्यरीत्या न झाल्याची दुरुस्ती करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }

                }
                else
                {
                    string popupscript = "<script language='javascript'>alert('गाव निवडा.');</Script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupscript);
                }
                Cache[Page.Request.FilePath + "page_heading"] = "फेरफाराची दुरुस्ती करणे";
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            Session["index"] = e.NewSelectedIndex;
            Session["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
            Session["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            Session["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            Session["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            Session["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            Session["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            Session["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            Session["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            Session["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;
            Session["survey"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblSurvey")).Text;
            Session["village_trans_cnt"] =  ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblTransNo")).Text;
            Session["mut_name"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblMutName")).Text;
            Session["mut_type"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblMutType")).Text;

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }



        //  ClientScript.RegisterStartupScript(this.GetType(), "७/१२ पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_PgHtml712.aspx"));
       
        // DataTable dt = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".eh_mut", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey", "ccode='" + Convert.ToString("") + "'  and mut_no = '" + drpMutNo.SelectedItem.Text + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
    }
    protected void drpMutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (drpMutNo.SelectedIndex != 0)
            {
                Session["mut_no"] = drpMutNo.SelectedItem.Value.ToString();
                ////DataTable dtSurveyNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), "rcis_uni.mut155", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey,mut_type_old,mut_name_old,correction_deal_co", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no_old = '" + drpMutNo.SelectedItem.Text + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                DataTable dtSurveyNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), "rcis_uni.mut155", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey,mut_no_old,mut_type_old,mut_name_old,correction_deal_co", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no_old = '" + drpMutNo.SelectedItem.Text + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                if (dtSurveyNo != null && dtSurveyNo.Rows.Count > 0)
                {
                    gdvSurveySearch.DataSource = dtSurveyNo.DefaultView;
                    gdvSurveySearch.DataBind();
                    lblSurveyNo.Visible = false;
                    ////lblmuttypeDisp.Visible = true;
                    ////lblmuttypeDisp.Text = drpMutNo.SelectedItem.Text.ToString();

                }
                else
                {
                    lblSurveyNo.Visible = false;
                    string poupscript = "<script language='javascript'>alert(' सर्व्हे क्रमांकाची माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PoupScript", poupscript);
                }
            }
            else
            {
                string poupScript = "<script language='javascript'>alert('फेरफार क्रमांक निवडा.');</Script>";
                ClientScript.RegisterStartupScript(GetType(), "PoupScript", poupScript);
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
        
    }
    protected void lnkselectSurvey_Click(object sender, EventArgs e)
    {
        try
        {

            //ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_LocalNameAdd').style.display = 'block';", true);
            //pnlLocalNameAdd.Visible = true;
            Response.Redirect("sec155_pgCIR.aspx", false);
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void lnkselect_Click(object sender, EventArgs e)
    {
        try
        {
            ClientScript.RegisterStartupScript(this.GetType(), "७/१२ पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_PgHtml712.aspx"));
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnAgriLocalNameSave_Click(object sender, EventArgs e)
    {
        Response.Redirect("sec155_pgEdit712.aspx", false);
    }
    protected void Button1_Click1(object sender, EventArgs e)
    {
        Response.Redirect("sec155_pgEh_Rejection.aspx", false);
    }
    protected void txtAgriLocalName_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtBoundryId_TextChanged(object sender, EventArgs e)
    {

    }
}