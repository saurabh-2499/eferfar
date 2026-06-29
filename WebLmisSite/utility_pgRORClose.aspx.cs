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



public partial class utility_pgRORClose : System.Web.UI.Page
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

            Cache[Page.Request.FilePath + "page_heading"] = "७/१२ बंद करणे";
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
                                DataTable ds_survey = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_khata", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,fname,mname,lname,topan_name,mut_no", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and   pin ='" + Convert.ToString(Session["pin"]) + "'    and pin1='" + Convert.ToString(Session["pin1"]) + "'  and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "'  and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and  marked<>'Y' and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no) in (select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and   pin ='" + Convert.ToString(Session["pin"]) + "'    and pin1='" + Convert.ToString(Session["pin1"]) + "'  and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "'  and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and  khata_no<>'500001' and marked<>'Y'  and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ) in ( select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and   pin ='" + Convert.ToString(Session["pin"]) + "'    and pin1='" + Convert.ToString(Session["pin1"]) + "'  and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "'  and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and khata_no='500001') ) ; ", "");

                                    if (ds_survey != null && ds_survey.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < ds_survey.Rows.Count; i++)
                                        {
                                            con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_khata", "marked='Y'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and   pin ='" + Convert.ToString(Session["pin"]) + "'    and pin1='" + Convert.ToString(Session["pin1"]) + "'  and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "'  and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and  marked<>'Y' and  khata_no ='" + Convert.ToString(ds_survey.Rows[i]["khata_no"]) + "'  and  fname ='" + Convert.ToString(ds_survey.Rows[i]["fname"]) + "' and  mname ='" + Convert.ToString(ds_survey.Rows[i]["mname"]) + "'  and  lname ='" + Convert.ToString(ds_survey.Rows[i]["lname"]) + "' and  topan_name ='" + Convert.ToString(ds_survey.Rows[i]["topan_name"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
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
                                //}
                                //else
                                //{
                                //    string popupScript = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक " + lblSelectedSn.Text.ToString() + " वर आदेशाने ७/१२ बंद करणे हि नोंद आपण घेतली नसल्या कारणास्तव आपणास उपलब्ध करता येणार नाही याची नोंद घ्यावी. कृपया, समस्या निराकरणासाठी आपल्या विभागीय मदत कक्ष तज्ञाशी संपर्क करावा.');</script>";
                                //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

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

            ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and   pin ='" + txtsurvey.Text + "' and marked='Y'", "");
            if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0)
            {
                gdvSurveySearch.Visible = true;
                pnlSurveySelection.Visible = true;
                Session["ds_survey"] = ds1;
            }
            else 
            {
                    string popupScript = "<script language='javascript'>alert('गावातील सदर सर्व्हे क्रमांक " + txtsurvey.Text.Trim() + " हा कलम १५५ च्या आदेशाने नवीन ७/१२ तयार करण्यासाठी उपलब्ध नाही याची नोंद घ्यावी.');</script>";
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