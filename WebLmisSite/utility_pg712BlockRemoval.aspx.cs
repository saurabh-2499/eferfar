using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using System.Data;
using Npgsql;

public partial class utility_pg712BlockRemoval : System.Web.UI.Page
{
    clsCommonFunction objclscommonfun;
    clscommonfunedit objclscommonfunedit;
    clsKhataSeperation objKhataSeperation;
    ExceptionHandling excpt = new ExceptionHandling();
    string error = "";
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objclscommonfun = new clsCommonFunction((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objKhataSeperation = new clsKhataSeperation((clsUser)Session["User"]);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bindGrid();
            Cache[Page.Request.FilePath + "page_heading"] = "सर्वे / गट क्रमांकाचे निर्बंध  काढणे";
            Page.Title = "सर्वे / गट क्रमांकाचे निर्बंध  काढणे";
        }
    }

    protected void bindGrid()
    {
        try
        {
            DataSet ds1 = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DistCode"]), "  select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no " +
            "from  " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi  where ccode='" + Convert.ToString(Session["ccode"]) + "' and or_code4=5  and ( pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no) not in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_circle_flag_removal where ccode='" + Convert.ToString(Session["ccode"]) + "' ) and mut_no > (select pending_mut_no_cnt from " + Convert.ToString(Session["SchemaName"]) + ".m_village_census   where ccode='" + Convert.ToString(Session["ccode"]) + "') ");


            if (ds1 == null || ds1.Tables[0].Rows.Count == 0)
            {
                Button1.Enabled = false;
                string popupScript = "alert('माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            }
            {
                gdvSurveySearch.DataSource = ds1;
                gdvSurveySearch.DataBind();
            }
        }
        catch (Exception ex)
        {
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }

    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            string pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "", mut_no = "";
            int rno = 0;

            int rowcount = gdvSurveySearch.Rows.Count;

            while (rowcount > 0)
            {
                CheckBox chk = (CheckBox)gdvSurveySearch.Rows[rno].FindControl("chkselect");

                //new change

                if (chk.Checked == true)
                {
                    Button btn = (Button)gdvSurveySearch.Rows[rno].FindControl("Preview");

                    pin = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumn")).Text;
                    pin1 = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumn1")).Text;
                    pin2 = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumn2")).Text;
                    pin3 = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumn3")).Text;
                    pin4 = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumn4")).Text;
                    pin5 = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumn5")).Text;
                    pin6 = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumn6")).Text;
                    pin7 = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumn7")).Text;
                    pin8 = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumn8")).Text;
                    mut_no = ((Label)gdvSurveySearch.Rows[rno].FindControl("lblColumnmut_no")).Text;

                    chk1.Enabled = true;
                    chk2.Enabled = true;
                    chk1.Checked = false;
                    chk2.Checked = false;

                    Session["pin"] = pin;
                    Session["pin1"] = pin1;
                    Session["pin2"] = pin2;
                    Session["pin3"] = pin3;
                    Session["pin4"] = pin4;
                    Session["pin5"] = pin5;
                    Session["pin6"] = pin6;
                    Session["pin7"] = pin7;
                    Session["pin8"] = pin8;

                    Session["reportType"] = "HTML";
                    Session["MutationDetail"] = mut_no + "#";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", "window.open('repo_PgHtml712.aspx');window.open('CopyofReport_6D.aspx');", true);
                }

                rno++;
                rowcount--;
            }

          




        }
        catch (Exception ex)
        {
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            int cnt = 0;
            string pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "", mut_no = "";
            for (int i = 0; i < gdvSurveySearch.Rows.Count; i++)
            {
                CheckBox chk = (CheckBox)gdvSurveySearch.Rows[i].FindControl("chkselect");
                if (chk.Checked == true)
                {
                    cnt = 1;
                    pin = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn")).Text;
                    pin1 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn1")).Text;
                    pin2 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn2")).Text;
                    pin3 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn3")).Text;
                    pin4 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn4")).Text;
                    pin5 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn5")).Text;
                    pin6 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn6")).Text;
                    pin7 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn7")).Text;
                    pin8 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn8")).Text;
                    mut_no = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumnmut_no")).Text;

                   

                    string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);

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

                                    dbCmd4.Transaction = transaction;
                                    dbCmd4.CommandType = CommandType.Text;
                                    //objclscommonfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cdm_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname, confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,mut_no_old, mut_type_old, mut_name_old, entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date, tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag, certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, correction_deal_co, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark, dis_approve_date", "(select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname, confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,mut_no_old, mut_type_old, mut_name_old, entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date, tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag, certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, correction_deal_co, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark, dis_approve_date from  " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cdm  where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no_old=" + mut_no + ")", ref dbCmd4);
                                    
                                    //08-08-2025 count check
                                    // objclscommonfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cdm_his", "", "(select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname, confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,mut_no_old, mut_type_old, mut_name_old, entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date, tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag, certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, correction_deal_co, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark, dis_approve_date from  " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cdm  where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no_old=" + mut_no + ")", ref dbCmd4);

                                    int cnt1 = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cdm_his", "count(*)", "mut_no_old=" + mut_no + " and ccode = '" + (string)Session["ccode"] + "' ", "");
                                    if (cnt1 == 0)
                                    {
                                        objclscommonfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cdm_his", "", "(select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname, confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,mut_no_old, mut_type_old, mut_name_old, entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date, tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag, certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, correction_deal_co, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark, dis_approve_date from  " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cdm  where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no_old=" + mut_no + ")", ref dbCmd4);
                                    }

                                   
                                    //  insert into mhrorkol_cha.edit_mut_new_cdm_his select * from  mhrorkol_cha.edit_mut_new_cdm  where ccode='273400120428720000' and mut_no_old=1837 ;
                                    objclscommonfunedit.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cdm", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no_old=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "'  and pin7='" + pin7 + "'  and pin8='" + pin8 + "' ", Convert.ToString(Session["UserName"]), ref dbCmd4);
                                    //delete from  mhrorkol_cha.edit_mut_new_cdm  where ccode='273400120428720000' and mut_no_old=1837 ;
                                    objclscommonfunedit.funUpdateValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) , Convert.ToString(Session["SchemaName"])+".mut_kharedi_copy", "wrong_effects=false", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "'  and pin7='" + pin7 + "'  and pin8='" + pin8 + "'", ref dbCmd4);
                                    //update  mhrorkol_cha.mut_kharedi_copy set wrong_effects=false  where ccode='273400120428720000' and mut_no=1837 ;  

                                    objclscommonfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_circle_flag_removal", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,sevarthid, declaration1, declaration2, flag_removal_date", "'" + Convert.ToString(Session["ccode"]) + "','" + pin + "','" + pin1 + "','" + pin2 + "','" + pin3 + "','" + pin4 + "','" + pin5 + "','" + pin6 + "','" + pin7 + "','" + pin8 + "','" + mut_no + "','" + Convert.ToString(Session["UserName"]) + "','" + chk1.Checked + "','" + chk2.Checked + "',now()", ref dbCmd4);

                                    dbCmd4.Transaction.Commit();
                                    string popupScript1 = "alert('माहिती साठवली आहे.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript1, true);
                                    chk1.Checked = false;
                                    chk2.Checked = false;
                                    bindGrid();

                                }
                            }

                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                string popupScript = "alert('updateRecord : " + ex.Message.Replace("'", " ") + " ');";
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                            }
                        }
                        connection.Close();
                    }
                }
            }

                if (cnt == 0)
                {
                    string popupScript = "alert('सर्व्हे/गट क्रमांक निवडा.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    return;
                }

                if (chk1.Checked == false && chk2.Checked == false)
                {
                    string popupScript = "alert('कृपया, योग्य पर्याय निवडा.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    return;
                }

               

                bindGrid();

            
        }
        catch (Exception ex)
        {
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }


    }

    protected void chk1_CheckedChanged(object sender, EventArgs e)
    {
        chk2.Checked = false;
    }
    protected void chk2_CheckedChanged(object sender, EventArgs e)
    {
        chk1.Checked = false;
    }
}
