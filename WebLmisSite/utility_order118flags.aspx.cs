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

public partial class utility_order118flags : System.Web.UI.Page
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
        try
        {
            Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारची स्थिती अद्यावत करणे";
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
    protected void btnSearchMutNo_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtMutNo.Text.Trim() != string.Empty && Convert.ToInt32(txtMutNo.Text) != 0)
            {
                int mutTypeCheck = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister", "distinct Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type=118 and mut_no = '" + txtMutNo.Text.Trim() + "' ", "");
                if (mutTypeCheck > 0)
                {
                        DataTable dtnewSurveyMutationEntry = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey c," + (string)Session["SchemaName"] + ".mutregister m ," + (string)Session["SchemaName"] + ".mut_kharedi mk ", "distinct newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,descripancy_status", "m.ccode='" + Convert.ToString(Session["ccode"]) + "' and m.ccode=c.ccode and m.mut_no=c.mut_no and m.ccode=mk.ccode and m.mut_no=mk.mut_no and c.ccode=mk.ccode and c.mut_no=mk.mut_no and c.newpin=mk.pin and c.newpin1=mk.pin1 and c.newpin2=mk.pin2 and c.newpin3=mk.pin3 and c.newpin4=mk.pin4 and c.newpin5=mk.pin5 and c.newpin6=mk.pin6 and c.newpin7=mk.pin7 and c.newpin8=mk.pin8  and m.mut_status_code<>1 and m.mut_type=118 and mk.or_code4=2 and c.descripancy_status='' and c.mut_no='" + Convert.ToString(txtMutNo.Text.Trim()) + "'", "");
                            if (dtnewSurveyMutationEntry != null && dtnewSurveyMutationEntry.Rows.Count > 0)
                            {
                                    btnSave.Visible = true;
                                    btnSave.Enabled = true;
                                    txtMutNo.Enabled = false;

                                    string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारची स्थिती अद्यावत करणे या बटणावर क्लिक करा.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारची स्थिती अद्यावत करण्यासाठी उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            } 
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक, आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारचा नाही याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक भरणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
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

                                con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "descripancy_status ='OK'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(txtMutNo.Text.Trim()) + "' and descripancy_status='' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक   " + txtMutNo.Text.Trim() + " ची आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारची स्थिती अद्यावत करण्यात आलेली आहे याची नोंद घ्यावी.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                dbTransaction.Commit();

                                Session["survey"] = string.Empty;
                                Session["transno"] = string.Empty;

                                txtMutNo.Enabled = true;
                                txtMutNo.Text = string.Empty;
                                btnSave.Visible = false;
                                btnSave.Enabled = false;

                                //}
                                //else
                                //{
                                //    string popupScript = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक " + lblSelectedSn.Text.ToString() + " वर कलम १५५ च्या आदेशाने नवीन ७/१२ तयार करणे हि नोंद आपण घेतली नसल्या कारणास्तव आपणास उपलब्ध करता येणार नाही याची नोंद घ्यावी. कृपया, समस्या निराकरणासाठी आपल्या विभागीय मदत कक्ष तज्ञाशी संपर्क करावा.');</script>";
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

            btnSave.Enabled = false;
            txtMutNo.Enabled = true;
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
}