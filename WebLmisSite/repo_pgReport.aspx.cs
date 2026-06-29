using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
public partial class pgReport : System.Web.UI.Page
{
   

    clscommonfun con ;
    string page_name = "pgReport";
    protected void Page_PreInit(Object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToString(Session["user_type"]) == "T")
            {
                this.MasterPageFile = "~/InnerMaster.master";
            }
            else if (Convert.ToString(Session["user_type"]) == "C")
            {
                this.MasterPageFile = "~/circlemaster.master";
            }
            con = new clscommonfun((clsUser)Session["User"]);
        }
        catch (Exception ex)
        {

            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript); ;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
               
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
                Cache[Page.Request.FilePath + "page_heading"] = "आदेश व परिशिष्ट क पाहणे";

                //string userExist = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
                //if (Convert.ToUInt32(userExist) == 0)
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);
                //}
                Session["page_heading"] = "आदेश व परिशिष्ट क";
                clscommonfunedit objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);

                pnlmutno.Visible = true;
                pnltransno.Visible = false;
                objclscommonfunedit.funSetGridList((string)Session["DataBaseName"], ref grd_mutation, (string)Session["SchemaName"] + ".mutregister as mr  ", "distinct  mr.mut_no,mr.mut_name", " mr.ccode='" + Convert.ToString(Session["ccode"]) + "'  and mr.mut_type in (102,103,108,109,110,112,113,114,118,119,121,122,124,125,127)", "mr.mut_no");
                int cnt = grd_mutation.Rows.Count;
                if (cnt > 0)
                {
                    grd_mutation.HeaderRow.Cells[1].Text = "फेरफार क्रमांक";
                    grd_mutation.HeaderRow.Cells[2].Text = "फेरफार प्रकार";
                }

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
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript); ;
        }
    }
    protected void grd_mutation_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Session["MutationDetail"] = grd_mutation.SelectedRow.Cells[1].Text + "#";

            Session["mut_no"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
            Session["sub_mut_name"] = grd_mutation.SelectedRow.Cells[2].Text;
            // Session["sub_mut_type"] = grd_mutation.SelectedRow.Cells[3].Text ;
            ClientScript.RegisterStartupScript(this.GetType(), "आदेश व परिशिष्ट क", String.Format("<script>window.open('{0}');</script>", "sec155_FerfarOLDNEW_summary.aspx?report=mutno"));
        }
        catch (Exception ex)
        {

            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript); ;
        }
    }
    protected void rbtnlist_SelectedIndexChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    clscommonfunedit objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        //    if (rbtnlist.SelectedValue == "1")
        //    {
        //        pnlmutno.Visible = true;
        //        pnltransno.Visible = false;
        //        objclscommonfunedit.funSetGridList((string)Session["DataBaseName"], ref grd_mutation, (string)Session["SchemaName"] + ".mutregister_audit as mr  " , "distinct  mr.mut_no,mr.mut_name", " mr.ccode='" + Convert.ToString(Session["ccode"])+"'  and mr.mut_type in (102,103,108,109,110,111,112)", "mr.mut_no");
        //        int cnt = grd_mutation.Rows.Count;
        //        if (cnt > 0)
        //        {
        //            grd_mutation.HeaderRow.Cells[1].Text = "फेरफार क्रमांक";
        //            grd_mutation.HeaderRow.Cells[2].Text = "फेरफार प्रकार";
        //        }
        //    }
        //    else if (rbtnlist.SelectedValue == "2")
        //    {
        //        pnlmutno.Visible = false;
        //        pnltransno.Visible = true;
        //        objclscommonfunedit.funSetDropDownList((string)Session["DataBaseName"], ref ddltransno, (string)Session["SchemaName"] + ".mut_deal_audit as m ," + (string)Session["SchemaName"] + ".edit_mut_new e ", "distinct  m.deal_text_old::int,m.deal_text_old", "m.ccode='" + Convert.ToString(Session["ccode"]) + "' and m.ccode=e.ccode and e.edit_mut_no=m.mut_no and e.edit_appname='reEdit' and   m.deal_text_old <>'' and app_name='reEdit'", "m.deal_text_old::INT");
                
        //    }
        //}
        //catch (Exception ex)
        //{

        //    ExceptionHandling excpt = new ExceptionHandling();
        //    if (Session["UserName"] != null)
        //        Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
        //    else
        //        Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
        //    string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript); ;
        //}

    }
    protected void ddltransno_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            int tranno = Convert.ToInt32(ddltransno.SelectedValue);
            Session["transno"] = tranno;
            ClientScript.RegisterStartupScript(this.GetType(), "आदेश व परिशिष्ट क", String.Format("<script>window.open('{0}');</script>", "sec155_FerfarOLDNEW_summary.aspx?report=transno"));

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
}