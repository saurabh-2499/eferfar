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
using System.Linq;

public partial class pgOtherRightsChanges : System.Web.UI.Page
{
    clscommonfun con ;
    clsCommonFunction obj;
    clscommonfunedit objedit;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         con = new clscommonfun((clsUser)Session["User"]);
         obj = new clsCommonFunction((clsUser)Session["User"]);
         objedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलने";

                string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

                if (Convert.ToBoolean(imaginary_mut_no_flag))
                {
                    Session["imaginary_mutno"] = "100000";
                }
                else
                {
                    Session["imaginary_mutno"] = "5000000";
                }
                objedit.funSetDropDownList((string)Session["DataBaseName"], ref ddlnew_orcode, (string)Session["SchemaName"] + ".m_other_rights", "other_rights_code,other_rights_name", "other_rights_code<>0", "");
                this.funenblecomfirmbtn();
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
    private void funenblecomfirmbtn()
    {
        if (0 < objedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and tah_approval_status=false  and  tal_work_done=false", ""))
        {
            btnConfirm.Enabled = true;
        }
    }
    protected void gdvFerfarNoSearch_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btnSearchFerfarNo_Click(object sender, EventArgs e)
    {
        try
        {
            lblFerfarNoDisp.Visible = false;
            lblFerfarNo.Text = string.Empty;
            gdvFerfarNoSearch.Focus();
            txtFerfarNo.Text = txtFerfarNo.Text;
            if (txtFerfarNo.Text != "")
            {
                gdvFerfarNoSearch.Visible = true;
                pnlFerfarNoSearch.Visible = true;
                DataTable dt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_orights", "distinct mut_no,other_rights_code,other_rights_sub_code,'' as other_rights_name, '' as other_rights_sub_name ", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  mut_no ='" + txtFerfarNo.Text + "' and   ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "'  and khata_no='500001')", "other_rights_code,other_rights_sub_code");
                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string other_rights_name = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_other_rights", "other_rights_name", "other_rights_code='" + Convert.ToInt32(dt.Rows[i]["other_rights_code"]) + "'", "");
                        string other_rights_sub_name = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_other_rights_sub", "other_rights_sub_name", "other_rights_code='" + Convert.ToInt32(dt.Rows[i]["other_rights_code"]) + "' and  other_rights_sub_code='" + Convert.ToInt32(dt.Rows[i]["other_rights_sub_code"]) + "'", "");
                        dt.Rows[i]["other_rights_name"] = other_rights_name;
                        dt.Rows[i]["other_rights_sub_name"] = other_rights_sub_name;
                    }
                    gdvFerfarNoSearch.DataSource = dt.DefaultView;
                    gdvFerfarNoSearch.DataBind();
                    btnAdd.Text = "फेरफार क्रमांक " + Convert.ToString(txtFerfarNo.Text) + " असलेले सर्व्हे क्रमांक.";
                    btnAdd.ToolTip = "फेरफार क्रमांक " + Convert.ToString(txtFerfarNo.Text) + " असलेले सर्व्हे क्रमांक.";
                    // btnAdd.Visible = true;
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert(' फेरफार क्रमांक " + Convert.ToString(txtFerfarNo.Text) + "  ची माहिती उपलब्ध नाही .');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert(' फेरफार क्रमांक भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
        int i = 0;
        foreach (var item in gdvFerfarNoSearch.Rows)
        {
            if (((CheckBox)((GridViewRow)item).FindControl("chkselect")).Checked == true)
            {
                i++;
            }
        }
        if (i == gdvFerfarNoSearch.Rows.Count)
            ((CheckBox)(gdvFerfarNoSearch.HeaderRow.FindControl("chkeffect"))).Checked = true;
        else
            ((CheckBox)(gdvFerfarNoSearch.HeaderRow.FindControl("chkeffect"))).Checked = false;
        if (i > 0)
        {
            btnAdd.Visible = true;
            btnAdd.Enabled = true;
        }
        else
        {
            btnAdd.Enabled = false;
        }
    }
    protected void chkeffect_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (((CheckBox)gdvFerfarNoSearch.HeaderRow.FindControl("chkeffect")).Checked == true)
            {
                for (int i = 0; i < gdvFerfarNoSearch.Rows.Count; i++)
                {
                    ((CheckBox)gdvFerfarNoSearch.Rows[i].FindControl("chkselect")).Checked = true;
                    btnAdd.Visible = true;
                    btnAdd.Enabled = true;
                }
            }
            else
            {
                for (int i = 0; i < gdvFerfarNoSearch.Rows.Count; i++)
                {
                    ((CheckBox)gdvFerfarNoSearch.Rows[i].FindControl("chkselect")).Checked = false;
                }
                btnAdd.Enabled = false;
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
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtOtherRightsSurvey = new DataTable();
            dtOtherRightsSurvey.Columns.Add("mut_no");
            dtOtherRightsSurvey.Columns.Add("other_rights_code");
            dtOtherRightsSurvey.Columns.Add("other_rights_sub_code");
            dtOtherRightsSurvey.Columns.Add("other_rights_name");
            dtOtherRightsSurvey.Columns.Add("other_rights_sub_name");
            dtOtherRightsSurvey.Columns.Add("pin");
            dtOtherRightsSurvey.Columns.Add("pin1");
            dtOtherRightsSurvey.Columns.Add("pin2");
            dtOtherRightsSurvey.Columns.Add("pin3");
            dtOtherRightsSurvey.Columns.Add("pin4");
            dtOtherRightsSurvey.Columns.Add("pin5");
            dtOtherRightsSurvey.Columns.Add("pin6");
            dtOtherRightsSurvey.Columns.Add("pin7");
            dtOtherRightsSurvey.Columns.Add("pin8");
            dtOtherRightsSurvey.Columns.Add("pins");
            dtOtherRightsSurvey.Columns.Add("tenant_name");
            dtOtherRightsSurvey.Columns.Add("selected");
            string pincase = "rtrim((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END),'/')AS pins";


            if (gdvFerfarNoSearch.Rows.Count > 0)
            {

                for (int i = 0; i < gdvFerfarNoSearch.Rows.Count; i++)
                {
                    if (((CheckBox)gdvFerfarNoSearch.Rows[i].FindControl("chkSelect")).Checked == true)
                    {
                       // DataTable dtsurvey = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_orights", " distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,other_rights_code,other_rights_sub_code,tenant_name," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and other_rights_code='" + ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblOtherRightsCode")).Text + "' and other_rights_sub_code='" + ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblOtherRightsSubCode")).Text + "' and mut_no ='" + ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblMutNo")).Text + "' and   ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "'  and khata_no='500001')   and   ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,other_rights_code,other_rights_sub_code) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,old_or_code,old_or_subcode from " + Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode where ccode ='" + Convert.ToString(Session["ccode"]) + "'  and new_mut_no<>0 and   tah_approval_status =true and  tah_approval_date is not null)", "");
                        DataTable dtsurvey = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_orights", " distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,other_rights_code,other_rights_sub_code,tenant_name," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and other_rights_code='" + ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblOtherRightsCode")).Text + "' and other_rights_sub_code='" + ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblOtherRightsSubCode")).Text + "' and mut_no ='" + ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblMutNo")).Text + "' and   ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "'  and khata_no='500001')   and   ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,other_rights_code,other_rights_sub_code) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,old_or_code,old_or_subcode from " + Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode where ccode ='" + Convert.ToString(Session["ccode"]) + "'  and  tal_work_done = true)", "");
                        for (int j = 0; j < dtsurvey.Rows.Count; j++)
                        {
                            DataRow dr = dtOtherRightsSurvey.NewRow();
                            dr["mut_no"] = ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblMutNo")).Text;
                            dr["other_rights_code"] = ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblOtherRightsCode")).Text;
                            dr["other_rights_sub_code"] = ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblOtherRightsSubCode")).Text;
                            dr["other_rights_name"] = ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblOtherRightsName")).Text;
                            dr["other_rights_sub_name"] = ((Label)gdvFerfarNoSearch.Rows[i].FindControl("lblOtherRightsSubName")).Text;
                            dr["pin"] = dtsurvey.Rows[j]["pin"].ToString();
                            dr["pin1"] = dtsurvey.Rows[j]["pin1"].ToString();
                            dr["pin2"] = dtsurvey.Rows[j]["pin2"].ToString();
                            dr["pin3"] = dtsurvey.Rows[j]["pin3"].ToString();
                            dr["pin4"] = dtsurvey.Rows[j]["pin4"].ToString();
                            dr["pin5"] = dtsurvey.Rows[j]["pin5"].ToString();
                            dr["pin6"] = dtsurvey.Rows[j]["pin6"].ToString();
                            dr["pin7"] = dtsurvey.Rows[j]["pin7"].ToString();
                            dr["pin8"] = dtsurvey.Rows[j]["pin8"].ToString();
                            dr["pins"] = dtsurvey.Rows[j]["pins"].ToString();
                            dr["tenant_name"] = dtsurvey.Rows[j]["tenant_name"].ToString();
                            dr["selected"] = "N";
                            dtOtherRightsSurvey.Rows.Add(dr);
                        }
                    }

                }
                if (dtOtherRightsSurvey != null && dtOtherRightsSurvey.Rows.Count > 0)
                {

                    gdvOtherRightsNew.DataSource = dtOtherRightsSurvey.DefaultView;
                    gdvOtherRightsNew.DataBind();
                    gdvOtherRightsNew.Visible = true;
                    Session["dtOtherRightsSurvey"] = dtOtherRightsSurvey;
                    // this.EnblDsblCtrl(true);
                    //btnSave.Enabled = true;
                }
                else
                {
                    gdvOtherRightsNew.Visible = false;
                    string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक " + Convert.ToString(txtFerfarNo.Text) + " असलेले सर्व्हे क्रमांक आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलण्यासाठी उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
            else
            {
                btnSave.Enabled = false;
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string savestring = "";
            string new_or_code = "";
            string new_orsub_code = "";
            if (txtReason.Text.Trim() != "")
            {
                if (false == objedit.FunIsContainSpecialChar(txtReason))
                {
                    DataTable dt11 = ((DataTable)Session["dtOtherRightsSurvey"]);
                    if (ddlnew_orcode.SelectedValue == "-------Select Item------")
                        new_or_code = "0";
                    else
                        new_or_code = ddlnew_orcode.SelectedValue;
                    if (ddlnew_orsubcode.SelectedValue == "-------Select Item------")
                        new_orsub_code = "0";
                    else
                        new_orsub_code = ddlnew_orsubcode.SelectedValue;
                    savestring = objedit.FunSave_OR_Change_CRI((string)Session["DataBaseName"], (string)Session["SchemaName"], Convert.ToString(Session["ccode"]), ((DataTable)Session["dtOtherRightsSurvey"]), txtReason.Text, new_or_code, new_orsub_code, Convert.ToString(Session["UserName"]));
                    if (savestring == "DONE")
                    {
                        this.EnblDsblCtrl(false);
                        this.btnCancel_Click(sender, e);
                        ddlnew_orcode.SelectedIndex = 0;
                        ddlnew_orsubcode.SelectedIndex = 0;
                        ddlnew_orsubcode.Items.Clear();
                        this.funenblecomfirmbtn();
                        string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे......!!!!!!');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    else
                    {
                        string popupScript = "<script language='javascript'>alert('माहिती साठवली नाही . " + savestring + ".');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया विशिष्ट चिन्हे (Special Character) वापरू नका ....!!!!');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('इतर अधिकाराचा प्रकार बदलण्याचे कारण भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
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
    protected void btnbackOwnerMutNo_Click(object sender, EventArgs e)
    {

    }
    protected void chkselectnew_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            int i = 0;
            foreach (GridViewRow gvr in gdvOtherRightsNew.Rows)
            {
                if (((CheckBox)gvr.FindControl("chkselectnew")).Checked == true)
                {
                    btnSave.Visible = true;
                    btnSave.Enabled = true;
                    DataRow dr = ((DataTable)Session["dtOtherRightsSurvey"]).AsEnumerable().Where(r => ((string)r["mut_no"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblMutNoNew")).Text)) && ((string)r["other_rights_code"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsCodeNew")).Text))
                        && ((string)r["other_rights_sub_code"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsSubCodeNew")).Text))
                    && ((string)r["other_rights_name"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsNameNew")).Text))
                     && ((string)r["other_rights_sub_name"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsSubNameNEw")).Text))
                      && ((string)r["pin"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin")).Text))
                       && ((string)r["pin1"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin1")).Text))
                        && ((string)r["pin2"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin2")).Text))
                         && ((string)r["pin3"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin3")).Text))
                          && ((string)r["pin4"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin4")).Text))
                           && ((string)r["pin5"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin5")).Text))
                            && ((string)r["pin6"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin6")).Text))
                             && ((string)r["pin7"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin7")).Text))
                              && ((string)r["pin8"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin8")).Text))
                               && ((string)r["tenant_name"]).Equals(Convert.ToString(((Label)gvr.FindControl("lbltenantNameNew")).Text))).First(); // getting the row to edit , change it as you need
                    dr["selected"] = "Y";
                    ddlnew_orcode.Enabled = true;
                    txtReason.Enabled = true;
                    txtReason.Visible = true;

                    i++;
                }
            }
            ((DataTable)Session["dtOtherRightsSurvey"]).AcceptChanges();
            if (i == gdvOtherRightsNew.Rows.Count)
                ((CheckBox)(gdvOtherRightsNew.HeaderRow.FindControl("chkeffectnew"))).Checked = true;
            else
                ((CheckBox)(gdvOtherRightsNew.HeaderRow.FindControl("chkeffectnew"))).Checked = false;
            if (i > 0)
                this.EnblDsblCtrl(true);
            else
                this.EnblDsblCtrl(false);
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
    protected void chkeffectnew_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            CheckBox chkeffectnew = (CheckBox)sender;
            if (chkeffectnew.Checked == true)
            {
                foreach (GridViewRow gvr in gdvOtherRightsNew.Rows)
                {
                    ((CheckBox)gvr.FindControl("chkselectnew")).Checked = true;
                    btnSave.Visible = true;
                    btnSave.Enabled = true;
                    DataRow dr = ((DataTable)Session["dtOtherRightsSurvey"]).AsEnumerable().Where(r => ((string)r["mut_no"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblMutNoNew")).Text)) && ((string)r["other_rights_code"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsCodeNew")).Text))
                        && ((string)r["other_rights_sub_code"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsSubCodeNew")).Text))
                    && ((string)r["other_rights_name"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsNameNew")).Text))
                     && ((string)r["other_rights_sub_name"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsSubNameNEw")).Text))
                      && ((string)r["pin"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin")).Text))
                       && ((string)r["pin1"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin1")).Text))
                        && ((string)r["pin2"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin2")).Text))
                         && ((string)r["pin3"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin3")).Text))
                          && ((string)r["pin4"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin4")).Text))
                           && ((string)r["pin5"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin5")).Text))
                            && ((string)r["pin6"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin6")).Text))
                             && ((string)r["pin7"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin7")).Text))
                              && ((string)r["pin8"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin8")).Text))
                               && ((string)r["tenant_name"]).Equals(Convert.ToString(((Label)gvr.FindControl("lbltenantNameNew")).Text))).First(); // getting the row to edit , change it as you need
                    dr["selected"] = "Y";
                    ddlnew_orcode.Enabled = true;
                    txtReason.Enabled = true;
                    txtReason.Visible = true;
                    this.EnblDsblCtrl(true);
                }
            }
            else
            {
                foreach (GridViewRow gvr in gdvOtherRightsNew.Rows)
                {
                    ((CheckBox)gvr.FindControl("chkselectnew")).Checked = false;
                    btnSave.Visible = true;
                    btnSave.Enabled = true;
                    DataRow dr = ((DataTable)Session["dtOtherRightsSurvey"]).AsEnumerable().Where(r => ((string)r["mut_no"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblMutNoNew")).Text)) && ((string)r["other_rights_code"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsCodeNew")).Text))
                        && ((string)r["other_rights_sub_code"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsSubCodeNew")).Text))
                    && ((string)r["other_rights_name"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsNameNew")).Text))
                     && ((string)r["other_rights_sub_name"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblOtherRightsSubNameNEw")).Text))
                      && ((string)r["pin"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin")).Text))
                       && ((string)r["pin1"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin1")).Text))
                        && ((string)r["pin2"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin2")).Text))
                         && ((string)r["pin3"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin3")).Text))
                          && ((string)r["pin4"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin4")).Text))
                           && ((string)r["pin5"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin5")).Text))
                            && ((string)r["pin6"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin6")).Text))
                             && ((string)r["pin7"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin7")).Text))
                              && ((string)r["pin8"]).Equals(Convert.ToString(((Label)gvr.FindControl("lblpin8")).Text))
                               && ((string)r["tenant_name"]).Equals(Convert.ToString(((Label)gvr.FindControl("lbltenantNameNew")).Text))).First(); // getting the row to edit , change it as you need
                    dr["selected"] = "N";
                    this.EnblDsblCtrl(false);
                }
                btnSave.Enabled = false;
            }
            ((DataTable)Session["dtOtherRightsSurvey"]).AcceptChanges();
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
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        this.EnblDsblCtrl(false);
        gdvFerfarNoSearch.DataSource = null;
        gdvFerfarNoSearch.DataBind();
        gdvFerfarNoSearch.Visible = false;


        gdvOtherRightsNew.DataSource = null;
        gdvOtherRightsNew.DataBind();
        gdvOtherRightsNew.Visible = false;
    }
    private void EnblDsblCtrl(bool b)
    {
        try
        {
            btnSave.Visible = b;
            lblChangeReason.Visible = b;
            txtReason.Visible = b;
            lblnewor.Visible = b;
            ddlnew_orcode.Visible = b;
            lblneworsub.Visible = b;
            ddlnew_orsubcode.Visible = b;
            btnAdd.Visible = b;

            txtFerfarNo.Text = string.Empty;
            txtReason.Text = string.Empty;
            //ddlnew_orcode.SelectedIndex = 0;
            //ddlnew_orsubcode.SelectedIndex = 0;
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
    protected void ddlnew_orcode_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objedit.funSetDropDownList((string)Session["DataBaseName"], ref ddlnew_orsubcode, (string)Session["SchemaName"] + ".m_other_rights_sub", "other_rights_sub_code,other_rights_sub_name", "other_rights_code=" + ddlnew_orcode.SelectedValue + " and  other_rights_code<>0", "");
            ddlnew_orsubcode.Enabled = true;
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
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        try
        {
            ClientScript.RegisterStartupScript(this.GetType(), "काम संपल्याची घोषणा करणे", String.Format("<script>window.open('{0}');</script>", "sec155_pgOtherRightsCodeChangeConfirm.aspx"));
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