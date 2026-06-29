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
using System.ComponentModel;
using System.Reflection;

public partial class pg1c_mutation : System.Web.UI.Page
{
    clscommonfun con ;
    clsCommonFunction obj ;
    ExceptionHandling excpt = new ExceptionHandling();  string error="";
    string survey = "";
    string survey1 = "";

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
            if (!IsPostBack)
            {
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
            }
            else
            {
                if (Convert.ToString(Session["pageid"]) != Convert.ToString(ViewState[Convert.ToString(Session["pageid"])]))
                {
                    try
                    {
                        Session["ccode"] = "";
                        Response.Redirect("utility_pgVillageSelection.aspx", true);
                    }
                    catch (Exception ex) { }
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                pnlnew.Visible = true;
                Session["DatabaseName"] = (string)Session["DataBaseName"];
                Session["SchemaName"] = (string)Session["SchemaName"];
                ViewState["UserName"] = (string)Session["UserName"];
                Session["dt"] = null;

                Session["ccode"] = Convert.ToString(Session["ccode"]);
                Session["cnt"] = "0";
                //lblFerfar.Text = Session["MutationDetail"].ToString().Split('#')[0];

                // select distinct mut_no from mhrorpun_mul.mut_kharedi where ccode='272500060310660000' and or_code3='75' and or_code4=0 order by mut_no

                //con.funSetDropDownList((string)Session["DatabaseName"], ref drpmutNo, (string)Session["SchemaName"] + ".mut_kharedi", "distinct mut_no,mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and or_code3='75' and or_code4=0", "mut_no");// why it is bind....got it

                Cache[Page.Request.FilePath+"page_heading"] = "नियंत्रित सत्ता प्रकाराची नोंद";
                Session["prev_mutno"] = "";

                pnl1ctype.Visible = false;
                //con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7","pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8","ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code='2'","pin");

                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and tenure_code='2'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

                if (gdvSurveySearch.Rows.Count > 0)
                {
                    gdvSurveySearch.Visible = true;
                    Panel1.Visible = true;
                    btnsavesurvey.Visible = true;
                    lblheading.Visible = true;
                }
                else
                {
                    gdvSurveySearch.Visible = false;
                    Panel1.Visible = false;
                    btnsavesurvey.Visible = false;
                    lblheading.Visible = false;
                }





            }

        }
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
        try
        {
            //lblselectedsurvey.Visible = false;
            //lblsurveydisplay.Visible = false;
            gdvSurveySearch.Visible = true;
            DataSet ds = con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch1, (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + txtsurvey.Text + "'", "");
            Session["ds"] = ds;
        }
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }


    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            //lblselectedsurvey.Visible = false;
            // lblsurveydisplay.Visible = false;
            DataSet ds_text = con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch1, (string)Session["SchemaName"] + ".form7", "distinct numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  (pin  like '%" + txtsurvey.Text + "%' or (numeric_pin > 0 and numeric_pin::text != pin)) ", "numeric_pin,pin");
        }
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void gdvSurveySearch_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            pnl1ctype.Visible = true;
            Panel2.Visible = true;
            btnSave.Visible = true;
            ViewState["pin"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
            ViewState["pin1"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            ViewState["pin2"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            ViewState["pin3"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            ViewState["pin4"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            ViewState["pin5"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            ViewState["pin6"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            ViewState["pin7"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            ViewState["pin8"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;

            string cnt = obj.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + ViewState["pin"] + "' and pin1='" + ViewState["pin1"] + "' and pin2='" + ViewState["pin2"] + "' and pin3='" + ViewState["pin3"] + "' and pin4='" + ViewState["pin4"] + "' and pin5='" + ViewState["pin5"] + "' and pin6='" + ViewState["pin6"] + "' and pin7='" + ViewState["pin7"] + "' and pin8='" + ViewState["pin8"] + "' and report_name='report18'", "");
            string cnt1 = obj.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form1c", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + ViewState["pin"] + "' and pin1='" + ViewState["pin1"] + "' and pin2='" + ViewState["pin2"] + "' and pin3='" + ViewState["pin3"] + "' and pin4='" + ViewState["pin4"] + "' and pin5='" + ViewState["pin5"] + "' and pin6='" + ViewState["pin6"] + "' and pin7='" + ViewState["pin7"] + "' and pin8='" + ViewState["pin8"] + "'", "");
            if (Int64.Parse(cnt) == 0 && Int64.Parse(cnt1) == 0)
            {
                DataTable dt = (DataTable)Session["dt"];
                if (dt == null)
                {
                    dt = new DataTable();
                    dt.Columns.Add("pin");
                    dt.Columns.Add("pin1");
                    dt.Columns.Add("pin2");
                    dt.Columns.Add("pin3");
                    dt.Columns.Add("pin4");
                    dt.Columns.Add("pin5");
                    dt.Columns.Add("pin6");
                    dt.Columns.Add("pin7");
                    dt.Columns.Add("pin8");
                }

                DataRow dr = dt.NewRow();
                dr["pin"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
                dr["pin1"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
                dr["pin2"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
                dr["pin3"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
                dr["pin4"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
                dr["pin5"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
                dr["pin6"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
                dr["pin7"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
                dr["pin8"] = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;
                dt.Rows.Add(dr);
                //Session["dt"] = dt;
                Session["dt"] = dt.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8");
                survey1 = ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text + "/" + ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text + "/" + ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text + "/" + ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text + "/" + ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text + "/" + ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text + "/" + ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text + "/" + ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text + "/" + ((Label)gdvSurveySearch1.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;
                survey += survey1.TrimEnd('/') + ",";
                lblselectedsurvey.Text = string.Empty;
                for (int i = 0; i < ((DataTable)Session["dt"]).Rows.Count; i++)
                {
                    DataRow dr1 = ((DataTable)Session["dt"]).Rows[i];
                    lblselectedsurvey.Text += (dr1["pin"] + "/" + dr1["pin1"] + "/" + dr1["pin2"] + "/" + dr1["pin3"] + "/" + dr1["pin4"] + "/" + dr1["pin5"] + "/" + dr1["pin6"] + "/" + dr1["pin7"] + "/" + dr1["pin8"]).TrimEnd('/') + ",";
                }
                //lblselectedsurvey.Text = ("," + (lblselectedsurvey.Text + survey.TrimEnd(',')) + ",").TrimStart(',');
                con.funSetDropDownList((string)Session["DatabaseName"], ref dd1ctype, (string)Session["SchemaName"] + ".m_tenure_restriction", "code_no,discription", "tenure_code=2 and code_no <> 0 and tenure_code<>1 ", "code_no");
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('ह्या सर्वे क्रमांकावर नियंत्रित सत्ता प्रकाराची नोंद घेतलेली आहे.');</script>";

                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }



            #region[---mutation 1c code---]

            //int f7_count = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(ViewState["pin"]) + "' and  pin1='" + Convert.ToString(ViewState["pin1"]) + "'  and  pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  pin3='" + Convert.ToString(ViewState["pin3"]) + "' and  pin4='" + Convert.ToString(ViewState["pin4"]) + "' and  pin5='" + Convert.ToString(ViewState["pin5"]) + "' and  pin6='" + Convert.ToString(ViewState["pin6"]) + "'and  pin7='" + Convert.ToString(ViewState["pin7"]) + "'  and  pin8='" + Convert.ToString(ViewState["pin8"]) + "' and tenure_code <>'2'", "");
            //int c_count= con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"]+".form1c","count(*)","ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(ViewState["pin"]) + "' and  pin1='" + Convert.ToString(ViewState["pin1"]) + "'  and  pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  pin3='" + Convert.ToString(ViewState["pin3"]) + "' and  pin4='" + Convert.ToString(ViewState["pin4"]) + "' and  pin5='" + Convert.ToString(ViewState["pin5"]) + "' and  pin6='" + Convert.ToString(ViewState["pin6"]) + "'and  pin7='" + Convert.ToString(ViewState["pin7"]) + "'  and  pin8='" + Convert.ToString(ViewState["pin8"]) + "'","");
            // bool flag =false;
            // string pincase = " " + Convert.ToString(ViewState["pin"]) + "/" + Convert.ToString(ViewState["pin1"]) + "/" + Convert.ToString(ViewState["pin2"]) + "/" + Convert.ToString(ViewState["pin3"]) + "/" + Convert.ToString(ViewState["pin4"]) + "/" + Convert.ToString(ViewState["pin5"]) + "/" + Convert.ToString(ViewState["pin6"]) + "/" + Convert.ToString(ViewState["pin7"]) + "/" + Convert.ToString(ViewState["pin8"]) + "";
            //pincase = pincase.Trim('/');
            //Session["pincase"] = pincase;
            // if(f7_count==0)
            // {
            //     if(c_count>0)
            //     {
            //         flag=true;
            //         string popupScript = "<script language='javascript'>alert(' या ७/१२ नियंत्रित सत्ता प्रकाराची नोंद आहे ');</script>";
            //         ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            //     }
            //     else
            //     {
            //         flag=true;
            //     }
            // }
            // else{
            //     flag=false;
            //      string popupScript = "<script language='javascript'>alert(' हा ७/१२ भोगवटदार वर्ग -२ चा नाही   ');</script>";
            //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            // }
            // if(flag==true)
            // {
            //     Panel2.Visible = true;

            //     gdvSurveySearch.Visible = false;
            //     lbl1ctype.Visible = true;
            //     dd1ctype.Visible = true;
            //     lbldisplaytext.Visible = true;
            //     txtdisplaytext.Visible = true;
            //     btnSave.Visible = true;


            // }
            #endregion
        }
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }



    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {

            if (txtAdeshName.Text != "" && txtAdeshNo.Text != "" && txtDate.Text != "")
            {
                //string deal_text = "फेरफाराचा प्रकार :" + Convert.ToString(Session["MutationDetail"].ToString().Split('#')[2]) + "\nफेरफाराचा दिनांक :" + Convert.ToString(Session["MutationDetail"].ToString().Split('#')[3]) + "\nमाहिती मिळाल्याचा दिनांक :" + Convert.ToString(Session["MutationDetail"].ToString().Split('#')[4]) + "\n\n";
                string deal_text = " मा. " + Convert.ToString(txtAdeshName.Text) + " यांचे कडील आदेश क्र:" + Convert.ToString(txtAdeshNo.Text) + " दिनांक: " + Convert.ToString(txtDate.Text) + " अन्वये  स.नं./ग.नं." + Convert.ToString(Session["pincase"]) + " वर नियंत्रित सत्ता प्रकार-" + Convert.ToString(Session["1c_name"]) + "ची नोंद घेतली.सदर स.नं./ग.नं. हे इथून पुढे सक्षम प्राधिकाऱ्याच्या परवानगी शिवाय हस्तांतरणास प्रतिबंधित असतील  ";
                txtdeal.Text = deal_text;
                Session["deal"] = deal_text;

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
                                DataTable dt = (DataTable)Session["dt"];
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "ccode='" + Session["ccode"] + "' and pin='" + dt.Rows[i]["pin"] + "' and pin1='" + dt.Rows[i]["pin1"] + "' and pin2='" + dt.Rows[i]["pin2"] + "' and pin3='" + dt.Rows[i]["pin3"] + "' and pin4='" + dt.Rows[i]["pin4"] + "' and pin5='" + dt.Rows[i]["pin5"] + "' and pin6='" + dt.Rows[i]["pin6"] + "' and pin7='" + dt.Rows[i]["pin7"] + "' and pin8='" + dt.Rows[i]["pin8"] + "'", ref dbCommand);
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,form1c_code,use,aadeshnodate,pradhikari,adhikaridate,deal,report_name", "'" + Session["ccode"] + "','" + dt.Rows[i]["pin"] + "','" + dt.Rows[i]["pin1"] + "','" + dt.Rows[i]["pin2"] + "','" + dt.Rows[i]["pin3"] + "','" + dt.Rows[i]["pin4"] + "','" + dt.Rows[i]["pin5"] + "','" + dt.Rows[i]["pin6"] + "','" + dt.Rows[i]["pin7"] + "','" + dt.Rows[i]["pin8"] + "','" + Convert.ToString(Session["1c_type"]) + "','" + Convert.ToString(txtdisplaytext.Text) + "','" + Convert.ToString(txtAdeshNo.Text) + "','" + Convert.ToString(txtAdeshName.Text) + "','" + Convert.ToString(txtDate.Text) + "','" + Convert.ToString(txtdeal.Text) + "','report18'", ref dbCommand);
                                }



                                //obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form1c", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,form1c_code,use,aadeshnodate,pradhikari,adhikaridate,deal", "'" + Session["ccode"] + "','" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "','" + Convert.ToString(Session["1c_type"]) + "','" + Convert.ToString(txtdisplaytext.Text) + "','" + Convert.ToString(txtAdeshNo.Text) + "','" + Convert.ToString(txtAdeshName.Text) + "','" + Convert.ToString(txtDate.Text) + "','" + Convert.ToString(txtdeal.Text) + "'", ref dbCommand);
                                dbTransaction.Commit();
                                btnSave.Enabled = false;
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
            else
            {
                string popupScript = "<script language='javascript'>alert('व्यवहारासंबंधी माहिती भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }
    protected void chkbrk_CheckedChanged(object sender, EventArgs e)
    {

    }
    protected void ckhbracket_CheckedChanged(object sender, EventArgs e)
    {
        //CheckBox ckhbracket = (CheckBox)sender;
        //if (ckhbracket.Checked == true)
        //{
        //    for (int i = 0; i < gdvBhogvatdar.Rows.Count; i++)
        //        ((CheckBox)gdvBhogvatdar.Rows[i].FindControl("chkbrk")).Checked = true;
        //}
        //else
        //{
        //    for (int i = 0; i < gdvBhogvatdar.Rows.Count; i++)
        //        ((CheckBox)gdvBhogvatdar.Rows[i].FindControl("chkbrk")).Checked = false;
        //}
    }

    protected void dd1ctype_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session["1c_type"] = dd1ctype.SelectedItem.Value.ToString();
        Session["1c_name"] = dd1ctype.SelectedItem.Text.ToString();

    }
    protected void btndeal_Click(object sender, EventArgs e)
    {

    }

    protected void btnsavesurvey_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = (DataTable)Session["dt"];
            if (dt == null)
            {
                dt = new DataTable();
                dt.Columns.Add("pin");
                dt.Columns.Add("pin1");
                dt.Columns.Add("pin2");
                dt.Columns.Add("pin3");
                dt.Columns.Add("pin4");
                dt.Columns.Add("pin5");
                dt.Columns.Add("pin6");
                dt.Columns.Add("pin7");
                dt.Columns.Add("pin8");
            }

            for (int i = 0; i < gdvSurveySearch.Rows.Count; i++)
            {
                CheckBox chk = (CheckBox)gdvSurveySearch.Rows[i].FindControl("chkselect");
                if (chk.Checked == true)
                {
                    DataRow dr = dt.NewRow();
                    dr["pin"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn")).Text;
                    dr["pin1"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn1")).Text;
                    dr["pin2"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn2")).Text;
                    dr["pin3"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn3")).Text;
                    dr["pin4"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn4")).Text;
                    dr["pin5"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn5")).Text;
                    dr["pin6"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn6")).Text;
                    dr["pin7"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn7")).Text;
                    dr["pin8"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn8")).Text;
                    dt.Rows.Add(dr);
                    survey1 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn")).Text + "/" + ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn1")).Text + "/" + ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn2")).Text + "/" + ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn3")).Text + "/" + ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn4")).Text + "/" + ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn5")).Text + "/" + ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn6")).Text + "/" + ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn7")).Text + "/" + ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn8")).Text;
                    survey += survey1.TrimEnd('/') + ",";

                }
            }
            //lblselectedsurvey.Text = ("," + (lblselectedsurvey.Text + survey.TrimEnd(',')) + ",").TrimStart(',');
            Session["pincase"] = survey.TrimEnd(',');
            Session["dt"] = dt.DefaultView.ToTable(true, "pin","pin1","pin2","pin3","pin4","pin5","pin6","pin7","pin8");
            lblselectedsurvey.Text = string.Empty;
            for (int i = 0; i < ((DataTable)Session["dt"]).Rows.Count;i++)
            {     
                DataRow dr=((DataTable)Session["dt"]).Rows[i];
                lblselectedsurvey.Text += (dr["pin"] + "/" + dr["pin1"] + "/" + dr["pin2"] + "/" + dr["pin3"] + "/" + dr["pin4"] + "/" + dr["pin5"] + "/" + dr["pin6"] + "/" + dr["pin7"] + "/" + dr["pin8"]).TrimEnd('/') + ",";
            }
                pnl1ctype.Visible = true;
            Panel2.Visible = true;
            btnSave.Visible = true;
            con.funSetDropDownList((string)Session["DatabaseName"], ref dd1ctype, (string)Session["SchemaName"] + ".m_tenure_restriction", "code_no,discription", "code_no <> 0 and tenure_code<>1", "code_no");
        }
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

    protected void btneditnond_Click(object sender, EventArgs e)
    {
        try
        {
            grdeditpins.Columns[1].Visible = true;
            grdeditpins.Columns[0].Visible = false;
            pnlnew.Visible = false;
            pnledit.Visible = true;
            //con.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Session["ccode"] + "' and flag='f'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            con.funSetGridList((string)Session["DatabaseName"], ref grdeditpins, (string)Session["SchemaName"] + ".dcu_form1c", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Session["ccode"] + "' and flag='f' ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

            if (gdvSurveySearch.Rows.Count > 0)
            {
                gdvSurveySearch.Visible = true;
            }
        }
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void grdeditpins_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            Session["pin"] = ((Label)grdeditpins.Rows[e.NewSelectedIndex].FindControl("lblpin")).Text;
            Session["pin1"] = ((Label)grdeditpins.Rows[e.NewSelectedIndex].FindControl("lblpin1")).Text;
            Session["pin2"] = ((Label)grdeditpins.Rows[e.NewSelectedIndex].FindControl("lblpin2")).Text;
            Session["pin3"] = ((Label)grdeditpins.Rows[e.NewSelectedIndex].FindControl("lblpin3")).Text;
            Session["pin4"] = ((Label)grdeditpins.Rows[e.NewSelectedIndex].FindControl("lblpin4")).Text;
            Session["pin5"] = ((Label)grdeditpins.Rows[e.NewSelectedIndex].FindControl("lblpin5")).Text;
            Session["pin6"] = ((Label)grdeditpins.Rows[e.NewSelectedIndex].FindControl("lblpin6")).Text;
            Session["pin7"] = ((Label)grdeditpins.Rows[e.NewSelectedIndex].FindControl("lblpin7")).Text;
            Session["pin8"] = ((Label)grdeditpins.Rows[e.NewSelectedIndex].FindControl("lblpin8")).Text;

            DataSet dcu_form1c = obj.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "aadeshnodate,adhikaridate,pradhikari,deal,form1c_code", "ccode='" + Session["ccode"] + "' and flag='f' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            if (dcu_form1c.Tables.Count > 0 && dcu_form1c.Tables[0].Rows.Count > 0)
            {
                con.funSetDropDownList((string)Session["DatabaseName"], ref ddl1ctypeedit, (string)Session["SchemaName"] + ".m_tenure_restriction", "code_no,discription", "code_no <> 0  and tenure_code<>1", "code_no");
                ddl1ctypeedit.SelectedIndex = Convert.ToInt32(dcu_form1c.Tables[0].Rows[0]["form1c_code"]);
                pnleditdata.Visible = true;
                txtofficeredit.Text = Convert.ToString(dcu_form1c.Tables[0].Rows[0]["pradhikari"]);
                txtorderno.Text = Convert.ToString(dcu_form1c.Tables[0].Rows[0]["aadeshnodate"]);
                txtorderdateedit.Text = Convert.ToString(dcu_form1c.Tables[0].Rows[0]["adhikaridate"]);
            }
        }
        catch (Exception ex)
        {

            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";

            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            string deal_text = " मा. " + Convert.ToString(txtAdeshName.Text) + " यांचे कडील आदेश क्र:" + Convert.ToString(txtAdeshNo.Text) + " दिनांक: " + Convert.ToString(txtDate.Text) + " अन्वये  स.नं./ग.नं." + Convert.ToString(Session["pincase"]) + " वर नियंत्रित सत्ता प्रकार-" + Convert.ToString(Session["1c_name"]) + "ची नोंद घेतली.सदर स.नं./ग.नं. हे इथून पुढे सक्षम प्राधिकाऱ्याच्या परवानगी शिवाय हस्तांतरणास प्रतिबंधित असतील  ";

            con.funUpdateValue1((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "aadeshnodate='" + txtorderno.Text + "',adhikaridate='" + txtorderdateedit.Text + "',pradhikari='" + txtofficeredit.Text + "',form1c_code='" + ddl1ctypeedit.SelectedItem.Value.ToString() + "',deal='" + deal_text + "',report_name='report18',flag='f'", "ccode='" + Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'");
            pnleditdata.Visible = false;
            string popupScript = "<script language='javascript'>alert('दुरुस्त केलेली माहिती साठवली आहे');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
        catch (Exception ex)
        {
            if (Session["UserName"] != null)
                  error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";

        }
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        grdeditpins.Columns[1].Visible = false;
        grdeditpins.Columns[0].Visible = true;
        pnlnew.Visible = false;
        pnledit.Visible = true;
              
        //con.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Session["ccode"] + "' and flag='f'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        con.funSetGridList((string)Session["DatabaseName"], ref grdeditpins, (string)Session["SchemaName"] + ".dcu_form1c", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Session["ccode"] + "' and flag='f'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

        if (gdvSurveySearch.Rows.Count > 0)
        {
            gdvSurveySearch.Visible = true;
        }

    }



    protected void grdeditpins_RowDeleting1(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            Session["pin"] = ((Label)grdeditpins.Rows[e.RowIndex].FindControl("lblpin")).Text;
            Session["pin1"] = ((Label)grdeditpins.Rows[e.RowIndex].FindControl("lblpin1")).Text;
            Session["pin2"] = ((Label)grdeditpins.Rows[e.RowIndex].FindControl("lblpin2")).Text;
            Session["pin3"] = ((Label)grdeditpins.Rows[e.RowIndex].FindControl("lblpin3")).Text;
            Session["pin4"] = ((Label)grdeditpins.Rows[e.RowIndex].FindControl("lblpin4")).Text;
            Session["pin5"] = ((Label)grdeditpins.Rows[e.RowIndex].FindControl("lblpin5")).Text;
            Session["pin6"] = ((Label)grdeditpins.Rows[e.RowIndex].FindControl("lblpin6")).Text;
            Session["pin7"] = ((Label)grdeditpins.Rows[e.RowIndex].FindControl("lblpin7")).Text;
            Session["pin8"] = ((Label)grdeditpins.Rows[e.RowIndex].FindControl("lblpin8")).Text;

            obj.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "ccode='" + Session["ccode"] + "'and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'");

            // int tempint = con.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form1c", "ccode='" + Session["ccode"] + "'and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'");
            con.funSetGridList((string)Session["DatabaseName"], ref grdeditpins, (string)Session["SchemaName"] + ".dcu_form1c", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Session["ccode"] + "' and flag='f'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

            if (gdvSurveySearch.Rows.Count > 0)
            {
                gdvSurveySearch.Visible = true;
            }
        }
        catch (Exception ex)
        {
            if (Session["UserName"] != null)
                  error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";

        }

    }

   
}