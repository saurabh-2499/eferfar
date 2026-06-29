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
    clscommonfunedit objclscommonfunedit;
    string page_name = "pgReport";
    protected void Page_PreInit(Object sender, EventArgs e)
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
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            //string userExist = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
            //if (Convert.ToUInt32(userExist) == 0)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);
            //}
            Session["page_heading"] = "आदेश व परिशिष्ट क";

        }
    }
    protected void grd_mutation_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session["MutationDetail"] = grd_mutation.SelectedRow.Cells[1].Text + "#";

        Session["mut_no"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
        Session["sub_mut_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[1];
        ClientScript.RegisterStartupScript(this.GetType(), "आदेश व परिशिष्ट क", String.Format("<script>window.open('{0}');</script>", "sec155_FerfarOLDNEW_summary_cdf.aspx?report=mutno"));
    }
    protected void rbtnlist_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            if (rbtnlist.SelectedValue == "1")
            {
                pnlmutno.Visible = true;
                pnltransno.Visible = false;
                objclscommonfunedit.funSetGridList((string)Session["DataBaseName"], ref grd_mutation, (string)Session["SchemaName"] + ".edit_mut_new_cdm", "distinct mut_no,mut_name", " ccode='" + Convert.ToString(Session["ccode"])+ "' and edit_trans_no <> 0 and edit_mut_no <> 0  and report_status='Generated' and lock_flag='Lock' and approve_flag_tah='True'", "mut_no");
                int cnt = grd_mutation.Rows.Count;
                if (cnt > 0)
                {
                    grd_mutation.HeaderRow.Cells[1].Text = "फेरफार क्रमांक";
                    grd_mutation.HeaderRow.Cells[2].Text = "फेरफार प्रकार";
                }
            }
            else if (rbtnlist.SelectedValue == "2")
            {
                pnlmutno.Visible = false;
                pnltransno.Visible = true;
                objclscommonfunedit.funSetDropDownList((string)Session["DataBaseName"], ref ddltransno, (string)Session["SchemaName"] + ".edit_mut_new_cdm", "distinct edit_trans_no,edit_trans_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no <> 0 and report_status='Generated' and approve_flag_tah='True'", "edit_trans_no");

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
    protected void ddltransno_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            int tranno = Convert.ToInt32(ddltransno.SelectedValue);
            Session["transno"] = tranno;
            ClientScript.RegisterStartupScript(this.GetType(), "आदेश व परिशिष्ट क", String.Format("<script>window.open('{0}');</script>", "sec155_FerfarOLDNEW_summary_cdf.aspx?report=transno"));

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