using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;

public partial class utility_pgAllowNoticeDate : System.Web.UI.Page
{

    StringBuilder sb = new StringBuilder();
    clscommonfun objclsCommFun;
    clsCommonFunction objclsCommFunction;
    clscommonfunedit objclscpmmonfunedit;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclsCommFun = new clscommonfun((clsUser)Session["User"]);
        objclsCommFunction = new clsCommonFunction((clsUser)Session["User"]);
        objclscpmmonfunedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                objclsCommFun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlVillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as v", "distinct v.ccode,v.village_name", "1=1", "village_name");
                Cache[Page.Request.FilePath + "page_heading"] = "मागील नोटीस बजावल्याची दिनांक भरण्यासाठीची विनंती मान्य अथवा अमान्य करणे";
                Page.Title = "मागील नोटीस बजावल्याची दिनांक भरण्यासाठीची विनंती मान्य अथवा अमान्य करणे";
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
    protected void ddlVillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlVillage.SelectedIndex > 0)
        {
            bindGrid();
        }
    }

    private void bindGrid()
    {
        try
        {
            DataSet dsmasterdata = objclscpmmonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".notice_date_permission as a join " + (string)Session["SchemaName"] + ".mutregister as b on a.ccode=b.ccode and a.mut_no=b.mut_no  ", "distinct a.mut_no,b.mut_name,to_char(application_date,'DD/MM/YYYY') as application_date,a.talathi_remark", "a.ccode='" + Convert.ToString(ddlVillage.SelectedValue) + "' and  b.mut_status_code=1 and decision_date is null", "a.mut_no");

            if (dsmasterdata != null && dsmasterdata.Tables[0].Rows.Count > 0)
            {
                gdvCertify.DataSource = dsmasterdata;
                gdvCertify.DataBind();
            }
            else
            {
                gdvCertify.DataSource = null;
                gdvCertify.DataBind();
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript'>alert('माहिती उपलब्ध नाही');</script>");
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
    protected void btnMutationRegister_Click(object sender, EventArgs e)
    {
        try
        {

            Session["ccode"] = ddlVillage.SelectedValue;
            Session["villagename"] = ddlVillage.SelectedItem.Text;
            Session["mut_type"] = (string)ViewState["mut_type"];
            Session["mut_name"] = (string)ViewState["mut_name"];
            Session["val"] = Session["mut_no"];

            Session["UserOprationType"] = " " + "#" + "C";
            Session["MutationDetail"] = (string)Session["mut_no"];
            Session["VillageDetail"] = ddlVillage.SelectedValue + "#" + ddlVillage.SelectedItem.Text + "#" + " " + "#" + Convert.ToString(Session["DistrictName"]) + "#" + " " + "#" + Convert.ToString(Session["TalukaName"]);
            // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "newWindow", String.Format("window.open('{0}');", "repo_Report_6D.aspx"));
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript'>window.open('CopyofReport_6D.aspx');</script>");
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
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            int rno = 0;

            int rowcount = gdvCertify.Rows.Count;

            while (rowcount > 0)
            {
                CheckBox chk = (CheckBox)gdvCertify.Rows[rno].FindControl("CheckBox1");
                //new change

                if (chk.Checked == true)
                {


                    ViewState["rowIndex"] = rno;
                    Button btn = (Button)gdvCertify.Rows[rno].FindControl("btnMutationRegister");
                    btn.Enabled = true;

                    btnOK.Enabled = true;
                    btnCancel.Enabled = true;
                    gdvCertify.Rows[rno].Focus();
                    gdvCertify.SelectedIndex = rno;
                    gdvCertify.SelectedRow.Focus();

                    gdvCertify.Rows[rno].BackColor = System.Drawing.Color.Orange;

                }
                else
                {
                    Button btn = (Button)gdvCertify.Rows[rno].FindControl("btnMutationRegister");
                    btn.Enabled = false;

                    gdvCertify.Rows[rno].BackColor = System.Drawing.Color.Transparent;
                }

                rno++;
                rowcount--;
            }

            Session["mut_no"] = ((Label)gdvCertify.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblColumn0")).Text;
            //Session["mut_type"] = ((Label)gdvCertify.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblColumn0")).Text;
            Session["mut_name"] = ((Label)gdvCertify.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblmut_name")).Text;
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
    protected void btnOK_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlVillage.SelectedIndex > 0 && txtRemark.Text != "" && Session["mut_no"] != null)
            {
                objclsCommFunction.funUpdateValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".notice_date_permission", "remark='" + txtRemark.Text + "', decision_date=now(),permission_granted=true", "ccode='" + ddlVillage.SelectedValue + "' and mut_no=" + Convert.ToString(Session["mut_no"]) + " and decision_date is null", Convert.ToString(Session["UserName"]));
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript' >alert('माहिती साठवली.');</script>");
                bindGrid();
                txtRemark.Text = "";


            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript' >alert('योग्य माहिती भरा.');</script>");
            }

            btnOK.Enabled = false;
            btnCancel.Enabled = false;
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
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlVillage.SelectedIndex > 0 && txtRemark.Text != "" && Session["mut_no"] != null)
            {
                objclsCommFunction.funUpdateValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".notice_date_permission", "remark='" + txtRemark.Text + "', decision_date=now(),permission_granted=false", "ccode='" + ddlVillage.SelectedValue + "' and mut_no=" + Convert.ToString(Session["mut_no"]) + " and decision_date is null", Convert.ToString(Session["UserName"]));
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript' >alert('माहिती साठवली.');</script>");
                bindGrid();
                txtRemark.Text = "";
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript' >alert('योग्य माहिती भरा.');</script>");
            }
            btnOK.Enabled = false;
            btnCancel.Enabled = false;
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