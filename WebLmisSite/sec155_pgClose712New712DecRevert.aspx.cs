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
public partial class pgClose712New712DecRevert : System.Web.UI.Page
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
            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी केलेली घोषणा रद्द करणे";

                string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                if (Convert.ToBoolean(imaginary_mut_no_flag))
                {
                    Session["imaginary_mutno"] = "100000";
                }
                else
                {
                    Session["imaginary_mutno"] = "5000000";
                }

                drpbind();

                //int close712_status = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "count(distinct trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and (close_decl=true or open_decl=true)  and mut_no = 0 and trans_no not in ( select distinct trans_no from "+(string)Session["SchemaName"]+".tbl_closesurveyopennewsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no <> 0 )", "");
                //if (close712_status > 0)
                //{
                //    btnDeclOpen.Enabled = true;
                //    btnDeclSave.Enabled = true;
                //    obj.funSetDropDownList((string)Session["DataBaseName"], ref drpParshishtNo, (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "distinct trans_no,trans_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and (close_decl=true or open_decl=true)  and mut_no =0 and trans_no not in ( select distinct trans_no from " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no <> 0 )", "trans_no");
                //}
                //else
                //{
                //    btnDeclOpen.Enabled = false;
                //    btnDeclSave.Enabled = false;
                //    string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा रद्द करण्यासाठी माहिती नाही.');</script>";
                //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                //    return;
                //}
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
    protected void drpParshishtNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(drpParshishtNo.SelectedIndex > 0)
        {
            Session["trans_no"] = drpParshishtNo.SelectedItem.Value;
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी केलेली घोषणा रद्द करण्यासाठी परिशिष्ट क्रमांक निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
        
    }
    protected void btnDeclSave_Click(object sender, EventArgs e)
    {
        if (drpParshishtNo.SelectedIndex > 0)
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
                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "close_decl=false , open_decl=false", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =0  and trans_no =" + Convert.ToInt32(drpParshishtNo.SelectedItem.Value) + "", Convert.ToString(Session["UserName"]), ref dbCommand);
                                dbTransaction.Commit();
                                drpbind();
                                string popupScript = "<script language='javascript'>alert(' माहीती साठवली');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                drpParshishtNo.SelectedIndex = 0;
                                Session["trans_no"] = string.Empty;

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
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी केलेली घोषणा रद्द करण्यासाठी परिशिष्ट क्रमांक निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void btnDeclOpen_Click(object sender, EventArgs e)
    {
        if (drpParshishtNo.SelectedIndex > 0)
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
                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "open_decl=false", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =0  and trans_no =" + Convert.ToInt32(drpParshishtNo.SelectedItem.Value) + "", Convert.ToString(Session["UserName"]), ref dbCommand);
                                dbTransaction.Commit();
                                drpbind();
                                drpParshishtNo.SelectedIndex = 0;
                                Session["trans_no"] = string.Empty;
                                string popupScript = "<script language='javascript'>alert(' माहीती साठवली');</script>";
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
                    connection.Close();
                }
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी केलेली घोषणा रद्द करण्यासाठी परिशिष्ट क्रमांक निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }

    protected void drpbind()
    {
        int close712_status = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "count(distinct trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and (close_decl=true or open_decl=true)  and mut_no = 0 and trans_no not in ( select distinct trans_no from " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no <> 0 )", "");
        if (close712_status > 0)
        {
            btnDeclOpen.Enabled = true;
            btnDeclSave.Enabled = true;
            obj.funSetDropDownList((string)Session["DataBaseName"], ref drpParshishtNo, (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "distinct max(trans_no),max(trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and (close_decl=true or open_decl=true)  and mut_no =0 and trans_no not in ( select distinct trans_no from " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no <> 0 )", "");
        }
        else
        {
            btnDeclOpen.Enabled = false;
            btnDeclSave.Enabled = false;
            string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी केलेली घोषणा रद्द करण्यासाठी माहिती उपलब्ध नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }


    
}