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
using System.Text.RegularExpressions;

public partial class KhataSurveyWorkDeclaration : System.Web.UI.Page
{
    clscommonfun con;
    clsCommonFunction obj ;
    string page_name = "PgTranNoCreation";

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
                //string userExist = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
                //if (Convert.ToUInt32(userExist) == 0)
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);
                //}
                Session["page_heading"] = "खाता दुरुस्तीचे काम संपल्याची घोषणा करणे";

                int gen_cnt = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_kd", "Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status<>'' and lock_flag=''", "");

                if (gen_cnt > 0)
                {
                    string popupScript = "<script language='javascript'>alert('\"खाता दुरुस्तीचे काम संपल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.\"');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }

                int max_trans_no_lock = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_kd", "case when max(edit_trans_no::int) <> 0 then max(edit_trans_no::int) else 0 end", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status<>'' and lock_flag<>''", "");
                int max_trans_no_unlock = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_kd", "case when max(edit_trans_no::int) <> 0 then max(edit_trans_no::int) else 0 end", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  report_status<>'' and lock_flag='' ", "");
                if(max_trans_no_unlock ==0)
                {
                    max_trans_no_unlock = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_kd", "case when max(edit_trans_no::int) <> 0 then max(edit_trans_no::int) else 0 end", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  report_status='' and lock_flag='' ", "");
                    if(max_trans_no_unlock ==0 )
                    {

                    }
                    else if (max_trans_no_unlock >= max_trans_no_lock)
                    {
                       
                    }
                    else
                    {
                        string popupScript = "<script language='javascript'>alert('\"खाता दुरुस्तीचे काम संपल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.\"');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
                else if (max_trans_no_unlock >= max_trans_no_lock)
                {
                    string popupScript = "<script language='javascript'>alert('\"खाता दुरुस्तीचे काम संपल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.\"');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }


                
              

               




                DataTable dt = obj.funReturnDataTable(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_kd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status =''  and edit_mut_no=0  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Session["SchemaName"].ToString() + ".edit_mut_deal_kd  where ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_mut_no=0 )", "");
                if (dt != null && dt.Rows.Count > 0  )
                {
                    string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";
                    //DataTable dtKhataSurvey = obj.funReturnDataTable(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7_khata_kd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no, " + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_mut_no=0 and khata_no in (select distinct khata_no  from " + Session["SchemaName"].ToString() + ".edit_form7_khata_kd  where ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_mut_no =0 and edit_flag<>'31' ) and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Session["SchemaName"].ToString() + ".edit_mut_deal_kd  where ccode='" + Convert.ToString(Session["ccode"]) + "'   and edit_mut_no=0 and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Session["SchemaName"].ToString() + ".edit_mut_kd  where ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='' and edit_mut_no=0 )   ) and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in ( select   distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Session["SchemaName"].ToString() + ".form7_khata  where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no ='500001' )", "khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    DataTable dtKhataSurvey = obj.funReturnDataTable(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7_khata_kd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no, " + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_mut_no=0 and edit_flag<>'31' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Session["SchemaName"].ToString() + ".form7_khata  where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001' )  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Session["SchemaName"].ToString() + ".edit_mut_deal_kd  where ccode='" + Convert.ToString(Session["ccode"]) + "' )", "khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    if (dtKhataSurvey != null && dtKhataSurvey.Rows.Count > 0)
                    {
                        gdvKhataSurvey.DataSource = dtKhataSurvey.DefaultView;
                        gdvKhataSurvey.DataBind();
                        lblMessage.Visible = true;
                    }
                    else
                    {
                        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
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
                                    //-----
                                    try
                                    {
                                        lblMessage.Visible = false;
                                        obj.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_kd", "descripancy_status ='NO'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status =''  and edit_mut_no=0 and descripancy_status =''", ref dbCommand, Convert.ToString(Session["UserName"]));
                                        dbTransaction.Commit();
                                        string popupScript = "<script language='javascript'>alert('खाता दुरुस्तीचे काम संपल्याची घोषणा झाली आहे. यानंतर परिशिष्ट-क तयार करावे.');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                        return;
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
                    string popupScript = "<script language='javascript'>alert('\"खाता दुरुस्तीचे काम संपल्याची घोषणा करण्यासाठी माहिती उपलब्ध नाही.\"');</script>";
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