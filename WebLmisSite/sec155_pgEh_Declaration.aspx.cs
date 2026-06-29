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
using System.Web;
using System.Web.UI;
using System.Data.Common;
using Npgsql;
using NpgsqlTypes;
using Microsoft.VisualBasic;
using System.IO;
using System.Drawing;
using System.Threading;
using System.Net;
using System.Web.Caching;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using SecuGen.FDxSDKPro.Windows;
using System.Runtime.InteropServices;
using System.Text;


public partial class pgEh_Declaration : System.Web.UI.Page
{
    clscommonfun con;
    NIC.WebLMISLibrary.clsCommonFunction obj ;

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

                    DataTable dtMutNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), "rcis_uni.eh_mut", "distinct mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''", "mut_no");
                    if (dtMutNo != null && dtMutNo.Rows.Count > 0)
                    {
                        drpMutNo.DataSource = dtMutNo.DefaultView;
                        drpMutNo.DataValueField = Convert.ToString(dtMutNo.Columns["mut_no"]);
                        drpMutNo.DataTextField = Convert.ToString(dtMutNo.Columns["mut_no"]);
                        drpMutNo.DataBind();
                        drpMutNo.Items.Insert(0, "--- निवडा---");
                        drpMutNo.Enabled = true;
                        Cache[Page.Request.FilePath + "page_heading"] = "फेरफाराची दुरुस्ती झाल्याची घोषणा  करणे";
                    }
                    else
                    {
                        drpMutNo.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('फेरफाराचा अंमल ७/१२ वर योग्यरीत्या न झाल्याची, दुरुस्त्या केलेली माहिती, घोषणा करण्यासाठी उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                }
                else
                {
                    string popupscript = "<script language='javascript'>alert('गाव निवडा.');</Script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupscript);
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
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void drpMutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            bindsurvey();
            //if (drpMutNo.SelectedIndex != 0)
            //{
            //    Session["mut_no"] = drpMutNo.SelectedItem.Value.ToString();
            //    DataTable dtSurveyNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), "rcis_uni.eh_mut", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey,edit_trans_no,mut_type,mut_name,attempt", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no = '" + drpMutNo.SelectedItem.Text + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + "rcis_uni.edit_mut_deal where ccode='" + Convert.ToString(Session["ccode"]) + "'  )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            //    if (dtSurveyNo != null && dtSurveyNo.Rows.Count > 0)
            //    {
            //        gdvSurveySearch.DataSource = dtSurveyNo.DefaultView;
            //        gdvSurveySearch.DataBind();
            //        lblSurveyNo.Visible = true;

            //    }
            //    else
            //    {
            //        lblSurveyNo.Visible = false;
            //        string poupscript = "<script language='javascript'>alert(' सर्व्हे क्रमांकाची माहिती उपलब्ध नाही.');</script>";
            //        ClientScript.RegisterStartupScript(GetType(), "PoupScript", poupscript);
            //    }
            //}
            //else
            //{
            //    string poupScript = "<script language='javascript'>alert('फेरफार क्रमांक निवडा.');</Script>";
            //    ClientScript.RegisterStartupScript(GetType(), "PoupScript", poupScript);
            //}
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
        Session["village_trans_cnt"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblTransNo")).Text;
        Session["mut_name"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblMutName")).Text;
        Session["mut_type"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblMutType")).Text;
        Session["attempt"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblAttempt")).Text;
    }
    
    protected void btnSave_Click(object sender, EventArgs e)
    {

    }
    protected void btnBack_Click(object sender, EventArgs e)
    {

    }
    protected void btnEhDecSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtTalEhDec.Text.Trim() != string.Empty)
            {
                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
                try
                {
                    using (DbConnection connection = new NpgsqlConnection(_connectionString))
                    {
                        connection.Open();
                        using (DbTransaction transaction = connection.BeginTransaction())
                        {
                            try
                            {
                                DbCommand dbCmd4;
                                using (dbCmd4 = connection.CreateCommand())
                                {

                                    int cnt_mr = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), "rcis_uni.mutregister", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + Convert.ToString(Session["mut_no"]) + " ", "");
                                    if (cnt_mr == 0)
                                    {
                                        con.funPopulateValueSevarth(Convert.ToString(Session["SchemaName"]), "rcis_uni.mutregister", "ccode, mut_no, mut_date, mut_type, mut_name,talathi_id, mut_status_code", "ccode, mut_no, mut_date, mut_type, mut_name,talathi_id, 1  ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + Convert.ToString(Session["mut_no"]) + "", Convert.ToString(Session["SchemaName"]) + ".mutregister", Convert.ToString(Session["UserName"]), ref dbCmd4);
                                    }
                                    else
                                    {
                                        con.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), "rcis_uni.mutregister", "mut_status_code =1 ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no ='" + Convert.ToString(Session["mut_no"]) + "' ", Convert.ToString(Session["UserName"]), ref dbCmd4);
                                    }
                                    con.funPopulateValueSevarth(Convert.ToString(Session["SchemaName"]), "rcis_uni.mut_kharedi", " ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, table_name,or_code4", " ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, table_name,1", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + Convert.ToString(Session["mut_no"]) + " and pin ='" + Convert.ToString(Session["pin"]) + "' and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", Convert.ToString(Session["UserName"]), ref dbCmd4);
                                    con.funPopulateValueSevarth(Convert.ToString(Session["SchemaName"]), "rcis_uni.mut_deal", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,deal_text", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,deal_text", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + Convert.ToString(Session["mut_no"]) + " and pin ='" + Convert.ToString(Session["pin"]) + "' and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["SchemaName"]) + ".mut_deal", Convert.ToString(Session["UserName"]), ref dbCmd4);
                                    con.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), "rcis_uni.eh_mut", "lock_flag='Lock',lock_date=now(),correction_deal_tal='"+txtTalEhDec.Text.Trim()+"'", "ccode='" + Convert.ToString(Session["ccode"]) + "'   and mut_no ='" + Convert.ToString(Session["mut_no"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "' and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8 ='" + Convert.ToString(Session["pin8"]) + "'  and mut_type ='" + Convert.ToString(Session["mut_type"]) + "' and mut_name ='" + Convert.ToString(Session["mut_name"]) + "' and edit_trans_no ='" + Convert.ToString(Session["village_trans_cnt"]) + "' and attempt ='" + Convert.ToString(Session["attempt"]) + "' and entry_flag='revert' and  lock_flag = '' and certify_flag='' and approve_flag=''", Convert.ToString(Session["UserName"]), ref dbCmd4);
                                    transaction.Commit();
                                    bindsurvey_again();
                                }
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                string popupScript = "alert('" + ex.Message.Replace("'", " ") + "');";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                        connection.Close();
                    }

                }
                catch (Exception ex)
                {
                    string popupScript = "alert('updateRecord : " + ex.Message.Replace("'", " ") + " ');";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
            else
            {
               // Panel3.Enabled = true;

                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopupTalEh').style.display = 'block';", true);
                pnlTalEh.Visible = true;
                pnlgdvSurveySearch.Enabled = false;
                string popupScript = "(<Script langauge='javascript' >alert('फेरफाराचा अंमल ७/१२ वर योग्यरीत्या न झाल्याची माहिती भरणे आवश्यक आहे.');</Script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            string popupScript = "alert('" + error + "');";
           // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void btnTalEhDec_Click(object sender, EventArgs e)
    {

    }
    protected void txtTalEhDec_TextChanged(object sender, EventArgs e)
    {

    }
    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
        
    }

    protected void lnkselectSurvey_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopupTalEh').style.display = 'block';", true);
        pnlTalEh.Visible = true;
        pnlgdvSurveySearch.Enabled = false;
    }
    public void bindsurvey()
    {
        try
        {
            if (drpMutNo.SelectedIndex != 0)
            {
                Session["mut_no"] = drpMutNo.SelectedItem.Value.ToString();
                DataTable dtSurveyNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), "rcis_uni.eh_mut", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey,edit_trans_no,mut_type,mut_name,attempt", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no = '" + drpMutNo.SelectedItem.Text + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + "rcis_uni.edit_mut_deal where ccode='" + Convert.ToString(Session["ccode"]) + "'  )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                if (dtSurveyNo != null && dtSurveyNo.Rows.Count > 0)
                {
                    gdvSurveySearch.DataSource = dtSurveyNo.DefaultView;
                    gdvSurveySearch.DataBind();
                    lblSurveyNo.Visible = true;

                }
                else
                {
                    lblSurveyNo.Visible = false;
                    string poupscript = "<script language='javascript'>alert('फेरफाराची दुरुस्ती झाल्याची घोषणा करण्यासाठी दुरुस्ती न केल्याने माहिती उपलब्ध नाही.');</script>";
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

    public void bindsurvey_again()
    {
        try
        {
                Session["mut_no"] = drpMutNo.SelectedItem.Value.ToString();
                DataTable dtSurveyNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), "rcis_uni.eh_mut", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey,edit_trans_no,mut_type,mut_name,attempt", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no = '" + drpMutNo.SelectedItem.Text + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + "rcis_uni.edit_mut_deal where ccode='" + Convert.ToString(Session["ccode"]) + "'  )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    gdvSurveySearch.DataSource = dtSurveyNo.DefaultView;
                    gdvSurveySearch.DataBind();
                    lblSurveyNo.Visible = true;
                    string popupScript = "<Script language='JavaScript'> alert('फेरफाराची दुरुस्ती झाल्याची घोषणा केलेली माहिती साठवली.');</Script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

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