using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using NpgsqlTypes;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Security.Cryptography;



public partial class utility_pg_tah_permission : System.Web.UI.Page
{

    clscommonfun con;
    clsCommonFunction obj;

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

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Convert.ToString(Session["ccode"]) == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('कृपया गाव निवडणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

            Cache[Page.Request.FilePath + "page_heading"] = "भूधारणा सरकार असलेल्या सर्व्हे क्रमांकावर फेरफार घेण्यासाठी परवानगी घेणे दुरुस्ती";
        }
    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
        try
        {
            gdvSurveySearch.DataSource = null;
            gdvSurveySearch.DataBind();
            gdvSurveySearch.Visible = false;

            gdvSurveySearch.Focus();

            if (txtsurvey.Text != "")
            {
                bindsurve();
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('सर्व्हे क्रमांक भरणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
                using (DbConnection connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    DbTransaction dbTransaction;
                    using (dbTransaction = connection.BeginTransaction())
                    {
                        DbCommand dbCommand;
                        using (dbCommand = connection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;
                            dbCommand.CommandType = CommandType.StoredProcedure;
                            try
                            {
                                //if (Convert.ToString(Session["sn_sevarthid"]) == Convert.ToString(Session["UserName"]))
                                //{
                                DataTable ds_survey = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_tah_permission", "distinct dist_code, taluka_code, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey_no, tenure_code, tenure_sub_code, tenure_sub_code1,tenure_code_text, tenure_sub_code_text, tenure_sub_code1_text,tahsildar_sevarthid, order_no, order_date, order_entry_date,order_status, approval_flag, approve_date, tahsildar_remark,talathi_sevarthid, mut_date, mut_type, mut_name, mut_no, mut_status, file_name, file_timestatus, circle_sevarthid, certify_date, certify_status, circle_remark", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and   pin ='" + Convert.ToString(Session["pin"]) + "'    and pin1='" + Convert.ToString(Session["pin1"]) + "'  and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "'  and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' ", "");
                                    if (ds_survey != null && ds_survey.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < ds_survey.Rows.Count; i++)
                                        {
                                              con.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] +".tbl_tah_permission","ccode ='" + Convert.ToString(Session["ccode"]) + "' and   pin ='" + Convert.ToString(Session["pin"]) + "'    and pin1='" + Convert.ToString(Session["pin1"]) + "'  and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "'  and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'",Convert.ToString(Session["UserName"]), ref dbCommand);
                                        }
                                        dbTransaction.Commit();
                                        string popupScript = "<script language='javascript'>alert('माहिती साठवली.');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    }
                                    else
                                    {
                                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                        return;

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
                    }






                    connection.Close();
                }
            }


            Session["pin"] = string.Empty;
            Session["pin1"] = string.Empty;
            Session["pin2"] = string.Empty;
            Session["pin3"] = string.Empty;
            Session["pin4"] = string.Empty;
            Session["pin5"] = string.Empty;
            Session["pin6"] = string.Empty;
            Session["pin7"] = string.Empty;
            Session["pin8"] = string.Empty;


            lblSelectedSnDisp.Visible = false;
            lblSelectedSn.Visible = false;
            lblSelectedSn.Text = string.Empty;
            gdvSurveySearch.Visible = true;
            txtsurvey.Visible = true;
            txtsurvey.Text = string.Empty;
            btnSearchSurveyNo.Visible = true;
            txtsurvey.Enabled = true;
            btnSearchSurveyNo.Enabled = true;
            btnSave.Enabled = false;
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
    protected void btnBacktoOptions_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("utility_pgris.aspx", false);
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
            Session["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
            Session["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            Session["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            Session["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            Session["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            Session["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            Session["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            Session["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            Session["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;
            


            string pins = Session["pin"] + "/" + Session["pin1"] + "/" + Session["pin2"] + "/" + Session["pin3"] + "/" + Session["pin4"] + "/" + Session["pin5"] + "/" + Session["pin6"] + "/" + Session["pin7"] + "/" + Session["pin8"];
            pins = pins.Trim('/');

            lblSelectedSnDisp.Visible = true;
            lblSelectedSn.Visible = true;
            lblSelectedSn.Text = pins;

            txtsurvey.Enabled = false;
            txtsurvey.Text = string.Empty;
            btnSearchSurveyNo.Enabled = false;
            gdvSurveySearch.DataSource = null;
            gdvSurveySearch.DataBind();
            gdvSurveySearch.Visible = false;

            btnSave.Visible = true;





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


    public void bindsurve()
    {
        try
        {
            DataSet ds1 = new DataSet();

            //ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".tbl_newsurvey", "distinct newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,mut_no", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  newpin ='" + txtsurvey.Text + "' and  circle_remark<>'Certify' and mut_no>0 and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,mut_no) not in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no from  " + (string)Session["SchemaName"] + ".mut_kharedi where ccode ='" + Convert.ToString(Session["ccode"]) + "'  ) ", "");

           // ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".tbl_tah_permission  a join " + (string)Session["SchemaName"] + ".form7 b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 ", "distinct a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8, a.survey_no, a.tenure_code, a.tenure_sub_code, a.tenure_sub_code1, a.tenure_code_text, a.tenure_sub_code_text, a.tenure_sub_code1_text, a.tahsildar_sevarthid, a.order_no, a.order_date::text, a.order_entry_date, a.order_status, a.approval_flag, a.approve_date, a.tahsildar_remark, a.talathi_sevarthid, a.mut_date, a.mut_type, a.mut_name, a.mut_no, a.mut_status, a.file_name, a.file_timestatus, a.circle_sevarthid, a.certify_date, a.certify_status, a.circle_remark", "a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  a.pin ='" + txtsurvey.Text + "' and  a.tenure_code in (3,4) and (a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5,a.pin6, a.pin7, a.pin8) not in (select distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".form1c where ccode='" + Convert.ToString(Session["ccode"]) + "' )or (a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8) in (select distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".form1c where ccode='" + Convert.ToString(Session["ccode"]) + "' and restriction='' )", "");
           
            ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".tbl_tah_permission  a join " + (string)Session["SchemaName"] + ".form7 b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 ", "distinct a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8, a.survey_no, a.tenure_code, a.tenure_sub_code, a.tenure_sub_code1, a.tenure_code_text, a.tenure_sub_code_text, a.tenure_sub_code1_text, a.tahsildar_sevarthid, a.order_no, a.order_date::text, a.order_entry_date, a.order_status, a.approval_flag, a.approve_date, a.tahsildar_remark, a.talathi_sevarthid, a.mut_date, a.mut_type, a.mut_name, a.mut_no, a.mut_status, a.file_name, a.file_timestatus, a.circle_sevarthid, a.certify_date, a.certify_status, a.circle_remark", "a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  a.pin ='" + txtsurvey.Text + "' and  a.tenure_code in (3,4) and (a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5,a.pin6, a.pin7, a.pin8) not in (select distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".form1c where ccode='" + Convert.ToString(Session["ccode"]) + "' and  a.pin ='" + Convert.ToString(Session["pin"]) + "' and  a.pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  a.pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  a.pin3 ='" + Convert.ToString(Session["pin3"]) + "' and  a.pin4 ='" + Convert.ToString(Session["pin4"]) + "' and  a.pin5 ='" + Convert.ToString(Session["pin5"]) + "' and  a.pin6 ='" + Convert.ToString(Session["pin6"]) + "' and  a.pin7 ='" + Convert.ToString(Session["pin7"]) + "' and  a.pin8 ='" + Convert.ToString(Session["pin8"]) + "')or (a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8) in (select distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".form1c where ccode='" + Convert.ToString(Session["ccode"]) + "' and restriction='' and  a.pin ='" + Convert.ToString(Session["pin"]) + "' and  a.pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  a.pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  a.pin3 ='" + Convert.ToString(Session["pin3"]) + "' and  a.pin4 ='" + Convert.ToString(Session["pin4"]) + "' and  a.pin5 ='" + Convert.ToString(Session["pin5"]) + "' and  a.pin6 ='" + Convert.ToString(Session["pin6"]) + "' and  a.pin7 ='" + Convert.ToString(Session["pin7"]) + "' and  a.pin8 ='" + Convert.ToString(Session["pin8"]) + "')", "");          
            
            if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0)
            {
                gdvSurveySearch.Visible = true;
                pnlSurveySelection.Visible = true;
                Session["ds_survey"] = ds1;
            }
            else 
            {
                string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                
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
}