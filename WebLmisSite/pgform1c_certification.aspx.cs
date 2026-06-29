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

public partial class pgform1c_certification : System.Web.UI.Page
{
    clscommonfun con ;
    clsCommonFunction obj ;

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
            if (Convert.ToString(Session["ccode"])=="")
            {
                string popupScript = "<script language='javascript'>alert('कृपया, गाव निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }

            Session["DatabaseName"] = (string)Session["DataBaseName"];
            Session["SchemaName"] = (string)Session["SchemaName"];
            ViewState["UserName"] = (string)Session["UserName"];
            //con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7","pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8","ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code='2'","pin");
            con.funSetGridList((string)Session["DataBaseName"], ref grddcu1c, (string)Session["SchemaName"] + ".dcu_form1c as a join " + (string)Session["SchemaName"] + ".m_tenure_restriction as b on a.form1c_code=b.code_no", "trim(trailing '/' from(a.pin||'/'||a.pin1||'/'||a.pin2||'/'||a.pin3||'/'||a.pin4||'/'||a.pin5||'/'||a.pin6||'/'||a.pin7||'/'||a.pin8)) as survey,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,b.discription,a.deal", "a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.report_name='report18' and a.flag='f'", "pin limit 50");
        }
    }
    string year()
    {
        if (System.DateTime.Now.Month < 8)
        {
            return (System.DateTime.Now.Year - 1) + "-" + System.DateTime.Now.Year.ToString();
        }
        else
        {
            return System.DateTime.Now.Year.ToString() + "-" + Convert.ToString(System.DateTime.Now.Year + 1);
        }
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        DataSet ds=new DataSet();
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
                    dbCommand.CommandType = CommandType.Text;
                    try
                    {
                        for (int i = 0; i < grddcu1c.Rows.Count; i++)
                        {
                            CheckBox chk = (CheckBox)grddcu1c.Rows[i].FindControl("chkselect");
                            string pin = ((Label)grddcu1c.Rows[i].FindControl("lblColumn")).Text;
                            string pin1 = ((Label)grddcu1c.Rows[i].FindControl("lblColumn1")).Text;
                            string pin2 = ((Label)grddcu1c.Rows[i].FindControl("lblColumn2")).Text;
                            string pin3 = ((Label)grddcu1c.Rows[i].FindControl("lblColumn3")).Text;
                            string pin4 = ((Label)grddcu1c.Rows[i].FindControl("lblColumn4")).Text;
                            string pin5 = ((Label)grddcu1c.Rows[i].FindControl("lblColumn5")).Text;
                            string pin6 = ((Label)grddcu1c.Rows[i].FindControl("lblColumn6")).Text;
                            string pin7 = ((Label)grddcu1c.Rows[i].FindControl("lblColumn7")).Text;
                            string pin8 = ((Label)grddcu1c.Rows[i].FindControl("lblColumn8")).Text;
                            if (chk.Checked == true)
                            {
                                //con.funUpdateValue((string)Session["DataBaseName"],(string)Session["SchemaName"] + ".dcu_form1c","flag='t'","ccode='"+Convert.ToString(Session["ccode"])+"' and pin='"+Convert.ToString((Label)grddcu1c.Rows[i].FindControl("lblColumn")).Text)+"' and pin1='"+Convert.ToString(((Label)grddcu1c.Rows[i].FindControl("lblColumn2")).Text)+"' and pin2='"+Convert.ToString(((Label)grddcu1c.Rows[i].FindControl("lblColumn2")).Text)+"' and pin3='"+Convert.ToString(((Label)grddcu1c.Rows[i].FindControl("lblColumn3")).Text)+"' and pin4='"+Convert.ToString(((Label)grddcu1c.Rows[i].FindControl("lblColumn4")).Text)+"' and pin5='"+Convert.ToString(((Label)grddcu1c.Rows[i].FindControl("lblColumn5")).Text)+"' and pin6='"+Convert.ToString(((Label)grddcu1c.Rows[i].FindControl("lblColumn6")).Text)+"' and pin7='"+Convert.ToString(((Label)grddcu1c.Rows[i].FindControl("lblColumn7")).Text)+"' and pin8='"+Convert.ToString(((Label)grddcu1c.Rows[i].FindControl("lblColumn8")).Text)+"'");

                                con.funUpdateValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "flag='t'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'", ref dbCommand);
                                ds = con.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,aadeshnodate,adhikaridate,form1c_code,use,deal", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'", "pin");
                                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                                {
                                    //obj.funInsertValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form1c", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,aadeshnodate,adhikaridate,form1c_code,use,deal", "(select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,aadeshnodate,adhikaridate,form1c_code,use,deal from " + (string)Session["SchemaName"] + ".dcu_form1c where ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "')", Convert.ToString(Session["UserName"]));
                                    obj.funDeleteRecordSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form1c", "ccode='" + Session["ccode"] + "' and pin='" + ds.Tables[0].Rows[j]["pin"] + "' and pin1='" + ds.Tables[0].Rows[j]["pin1"] + "' and pin2='" + ds.Tables[0].Rows[j]["pin2"] + "' and pin3='" + ds.Tables[0].Rows[j]["pin3"] + "' and pin4='" + ds.Tables[0].Rows[j]["pin4"] + "' and pin5='" + ds.Tables[0].Rows[j]["pin5"] + "' and pin6='" + ds.Tables[0].Rows[j]["pin6"] + "' and pin7='" + ds.Tables[0].Rows[j]["pin7"] + "' and pin8='" + ds.Tables[0].Rows[j]["pin8"] + "'", Convert.ToString(Session["username"]), ref dbCommand);

                                    obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".ror_bulk_sign_data", "census_code='" + Session["ccode"] + "' and pin='" + ds.Tables[0].Rows[j]["pin"] + "' and pin1='" + ds.Tables[0].Rows[j]["pin1"] + "' and pin2='" + ds.Tables[0].Rows[j]["pin2"] + "' and pin3='" + ds.Tables[0].Rows[j]["pin3"] + "' and pin4='" + ds.Tables[0].Rows[j]["pin4"] + "' and pin5='" + ds.Tables[0].Rows[j]["pin5"] + "' and pin6='" + ds.Tables[0].Rows[j]["pin6"] + "' and pin7='" + ds.Tables[0].Rows[j]["pin7"] + "' and pin8='" + ds.Tables[0].Rows[j]["pin8"] + "'", ref dbCommand);
                                    obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".ror_sign_tables", "ccode='" + Session["ccode"] + "' and pin='" + ds.Tables[0].Rows[j]["pin"] + "' and pin1='" + ds.Tables[0].Rows[j]["pin1"] + "' and pin2='" + ds.Tables[0].Rows[j]["pin2"] + "' and pin3='" + ds.Tables[0].Rows[j]["pin3"] + "' and pin4='" + ds.Tables[0].Rows[j]["pin4"] + "' and pin5='" + ds.Tables[0].Rows[j]["pin5"] + "' and pin6='" + ds.Tables[0].Rows[j]["pin6"] + "' and pin7='" + ds.Tables[0].Rows[j]["pin7"] + "' and pin8='" + ds.Tables[0].Rows[j]["pin8"] + "'", ref dbCommand);
                                   
                                    obj.funInsertValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form1c", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,aadeshnodate,adhikaridate,form1c_code,use,deal,year", "'" + ds.Tables[0].Rows[j]["ccode"] + "','" + ds.Tables[0].Rows[j]["pin"] + "','" + ds.Tables[0].Rows[j]["pin1"] + "','" + ds.Tables[0].Rows[j]["pin2"] + "','" + ds.Tables[0].Rows[j]["pin3"] + "','" + ds.Tables[0].Rows[j]["pin4"] + "','" + ds.Tables[0].Rows[j]["pin5"] + "','" + ds.Tables[0].Rows[j]["pin6"] + "','" + ds.Tables[0].Rows[j]["pin7"] + "','" + ds.Tables[0].Rows[j]["pin8"] + "','" + ds.Tables[0].Rows[j]["aadeshnodate"] + "','" + ds.Tables[0].Rows[j]["adhikaridate"] + "','" + ds.Tables[0].Rows[j]["form1c_code"] + "','" + ds.Tables[0].Rows[j]["use"] + "','" + ds.Tables[0].Rows[j]["deal"] + "','" + year() + "'", Convert.ToString(Session["UserName"]));
                                }
                                clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), ds.Tables[0]);
                            }
                        }
                        dbTransaction.Commit();
                        btnsave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                    catch (Exception ex)
                    {
                        ExceptionHandling excpt = new ExceptionHandling();  string error="";
                        if (Session["UserName"] != null)
                             error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        else
                              error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                }
            }
            connection.Close();
        }
    }
}