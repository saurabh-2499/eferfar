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

public partial class template_pgAssessmentChange : System.Web.UI.Page
{
    clscommonfun con ;
    clsCommonFunc func ;
    clsCommonFunction obj ;
    ExceptionHandling excpt = new ExceptionHandling(); string error = "";
    string survey = "";
    string survey1 = "";

    //page init event - here we are initialising all class library objects by using object of User class
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         con = new clscommonfun((clsUser)Session["User"]);
         func = new clsCommonFunc((clsUser)Session["User"]);
         obj = new clsCommonFunction((clsUser)Session["User"]);
    }


    // This is page load event where we are  executing some code which need to be executed on first time or every page load  
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //if the page is first time loading then create a new id and assign it to Session["pageid"] also assign its value to viewstate, name of viewstate is value of 
            //Session["pageid"] (This logic is written for restrict user from openning multiple web forms at same time)
            if (!IsPostBack)
            {
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
            }
            else
            {
                //when value of Session["pageid"] is not matching with the value of viewstate means user opens anather window
                //then redirect control to pgvillageselection page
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
                //value of Session["MutationDetail"] if found null then redirect control to pgvillageselection
                if (Session["MutationDetail"] == null)
                {
                    Response.Redirect("utility_pgVillageSelection.aspx",false);
                    return;
                }
               
                //assign session["dt"] to null
                Session["dt"] = null;
                //assign session["cnt"] to 0
                Session["cnt"] = "0";
                //assign running mutation number to viewstate["mut_no"] value
                ViewState["mut_no"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                //assign running mutation type to viewstate["mut_type"] value
                ViewState["mut_type"] = Convert.ToString(Session["MutationDetail"]).Split('#')[1];
                //assign page name to page_heading cache variable
                Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने बिनशेती आकारणी दुरुस्ती";

                BindGrid();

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

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            //value of Session["MutationDetail"] if found null then redirect control to pgvillageselection
            if (Session["MutationDetail"] == null)
            {
                Response.Redirect("utility_pgVillageSelection.aspx", false);
                return;
            }

            //if aadesh details entered by user then proceed for mutation save
            if (txtAdeshNo.Text != "" && txtDate.Text != "" && txtdeal.Text != "")
            {
                //fetch connection string from webconfig by using district code (Session["DataBaseName"])
                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
                using (DbConnection connection = new NpgsqlConnection(_connectionString))
                {
                    //open connection
                    connection.Open();
                    //declare a dbTransaction
                    DbTransaction dbTransaction;
                    //initialise the transaction by using Dbconnection
                    using (dbTransaction = connection.BeginTransaction())
                    {
                        //Declare new dbCommand
                        DbCommand dbCommand;
                        //initialise the dbCommand by using connection.CreateCommand()
                        using (dbCommand = connection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;
                            dbCommand.CommandType = CommandType.Text;
                            try
                            {
                                //Assign value of Session["dt"] to datatable dt and assign Session["dt"] to null
                                DataTable dt = (DataTable)Session["dt"];
                                Session["dt"] = null;
                             
                              

                                //reset gdvSurveySearch grid view
                                gdvSurveySearch.DataSource = null;
                                gdvSurveySearch.DataBind();
                                Panel1.Visible = false;
                                Panel2.Visible = false;
                                Panel3.Visible = false;

                                //Set lock (Inclusive) on m_village_census_check table
                                obj.funReturnstring_forUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", Convert.ToString(Session["ccode"]), ref dbCommand);
                                //fetch mutation number from m_village_census
                                int mut=obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "mut_no+1", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                //assign mutation number to ViewState
                                ViewState["mut_no"] = mut;

                                //delete html712 from OPGDSP folder (move htmls from main 712 folder to history folder)
                                clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), dt);
                                //insert into mutregister table
                                obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode,mut_no,mut_type,mut_date,mut_info_date,mut_status_code,mut_name,talathi_id", "'" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + "," + Convert.ToString(ViewState["mut_type"]) + ",'" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(Session["MutationDetail"]).Split('#')[3]) + "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(Session["MutationDetail"]).Split('#')[4]) + "',1,'" + Convert.ToString(Session["MutationDetail"]).Split('#')[2] + "','" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                //update current mutation number in m_village_census
                                obj.funUpdateValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no=" + Convert.ToString(ViewState["mut_no"]), "ccode='" + Session["ccode"] + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                Session["MutationDetail"] = null;
                                //loop on all selected survey numbers
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    // insert ccode,mut_no and survey number into mut_kharedi table 
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_no,or_code4", "'" + Session["ccode"] + "','" + dt.Rows[i]["pin"] + "','" + dt.Rows[i]["pin1"] + "','" + dt.Rows[i]["pin2"] + "','" + dt.Rows[i]["pin3"] + "','" + dt.Rows[i]["pin4"] + "','" + dt.Rows[i]["pin5"] + "','" + dt.Rows[i]["pin6"] + "','" + dt.Rows[i]["pin7"] + "','" + dt.Rows[i]["pin8"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'1'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                   //insert form7_area record into edit_form7_area 
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_area_assessment", "", " select * from " + (string)Session["SchemaName"] + ".form7_area where ccode='" + Session["ccode"] + "' and pin='" + dt.Rows[i]["pin"] + "' and pin1='" + dt.Rows[i]["pin1"] + "' and pin2='" + dt.Rows[i]["pin2"] + "' and pin3='" + dt.Rows[i]["pin3"] + "' and pin4='" + dt.Rows[i]["pin4"] + "' and pin5='" + dt.Rows[i]["pin5"] + "' and pin6='" + dt.Rows[i]["pin6"] + "' and pin7='" + dt.Rows[i]["pin7"] + "' and pin8='" + dt.Rows[i]["pin8"] + "'", ref dbCommand);
                                    //insert form7_khata record into edit_form7_khata 
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata_assessment", "", " select * from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Session["ccode"] + "' and pin='" + dt.Rows[i]["pin"] + "' and pin1='" + dt.Rows[i]["pin1"] + "' and pin2='" + dt.Rows[i]["pin2"] + "' and pin3='" + dt.Rows[i]["pin3"] + "' and pin4='" + dt.Rows[i]["pin4"] + "' and pin5='" + dt.Rows[i]["pin5"] + "' and pin6='" + dt.Rows[i]["pin6"] + "' and pin7='" + dt.Rows[i]["pin7"] + "' and pin8='" + dt.Rows[i]["pin8"] + "'", ref dbCommand);
                                    //update mut_gen_flag and mut_no of tbl_manual_areaunit
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_na_assessment_change", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,total_area_h,assessment_old, assessment_new, rate, entry_date", "'" + Session["ccode"] + "','" + dt.Rows[i]["pin"] + "','" + dt.Rows[i]["pin1"] + "','" + dt.Rows[i]["pin2"] + "','" + dt.Rows[i]["pin3"] + "','" + dt.Rows[i]["pin4"] + "','" + dt.Rows[i]["pin5"] + "','" + dt.Rows[i]["pin6"] + "','" + dt.Rows[i]["pin7"] + "','" + dt.Rows[i]["pin8"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(dt.Rows[i]["total_area_h"]) + "','" + Convert.ToString(dt.Rows[i]["assessment_old"]) + "','" + Convert.ToString(dt.Rows[i]["assessment_new"]) + "','" + Convert.ToString(dt.Rows[i]["rate"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                  
                                }
                                if (dt.Rows.Count == 0)
                                {
                                    //if no survey found rollback the transaction
                                    dbTransaction.Rollback();
                                    return;
                                }
                                //insert ccode,mut_no and deal into mut_deal table
                                obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode,mut_no,deal_text,deal_text_original", "'" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + txtdeal.Text + "','" + Convert.ToString(ViewState["deal_text_original"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                //Release lock and set mut_no_flag to 1
                                obj.setMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T", ref dbCommand);
                                 //commit running transaction   
                                dbTransaction.Commit();
                                btnSave.Enabled = false;
                                btndeal.Enabled = false;
                                string Script = "alert('माहिती साठवली आहे.फेरफार क्रमांक :" + Convert.ToString(ViewState["mut_no"]) + "');";
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", Script, true);
                                if (Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid"] != null)
                                    Cache.Remove(Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid");
                                //reset all textboxes values
                                txtdeal.Text = "";                              
                               
                                txtAdeshNo.Text = "";
                                txtDate.Text = "";                               
                            }
                            catch (Exception ex)
                            {
                                dbTransaction.Rollback();
                                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                                if (Session["UserName"] != null)
                                    error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                else
                                    error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                string popupScript = "alert('" + error + "');";
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            }
                        }
                    }
                    connection.Close();
                }
            }
            else
            {
                string popupScript = "alert('व्यवहारासंबंधी माहिती भरा.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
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




    //btndeal_Click click event which generates mutation deal
    protected void btndeal_Click(object sender, EventArgs e)
    {
        //if all aadesh details enterd by user then proceed for deal generation
        if ( txtAdeshNo.Text != "" && txtDate.Text != "" && gdvSurveySearch.Rows.Count != 0)
        {
            //declare datatable dt
            DataTable dt;
            //add columns in dt table 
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
            dt.Columns.Add("total_area_h");
            dt.Columns.Add("assessment_old");
            dt.Columns.Add("assessment_new");
            dt.Columns.Add("rate");
            string rows = "";
            int cnt = 1;
            string varg = "";
            //loop on grid rows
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
                    dr["total_area_h"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblTotalAreaH")).Text;
                    dr["rate"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblRate")).Text == "५ पैसे" ? "5" : "10";
                    varg = ((Label)gdvSurveySearch.Rows[i].FindControl("lblRate")).Text == "५ पैसे" ? "१" : "२";      
                    dr["assessment_new"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblAssessment")).Text;
                    dr["assessment_old"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblAssessmentOld")).Text;                   
                    dt.Rows.Add(dr);
                    //logic to cretae concatenated survey number from splited pins
                    survey1 = ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn")).Text + "/";
                    for (int j = 1; j < 9; j++)
                    {
                        if (((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn" + j)).Text != "")
                        {
                            survey1 += ((Label)gdvSurveySearch.Rows[i].FindControl("lblColumn" + j)).Text + "/";
                        }
                        else
                        {
                            break;
                        }
                    }
                    survey += survey1.TrimEnd('/') + ",";
                    rows += " <tr><td>" + cnt + "</td><td>" + survey1.TrimEnd('/') + "</td><td>आर.चौ.मी</td><td>" + Convert.ToString(dr["total_area_h"]) + "</td><td>" + Convert.ToString(dr["assessment_old"]) + "</td><td>" + Convert.ToString(dr["assessment_new"]) + ".00" + "</td></tr>";
                    cnt++;
                }
            }
            string deal_text_original = "";
            //lblselectedsurvey.Text = ("," + (lblselectedsurvey.Text + survey.TrimEnd(',')) + ",").TrimStart(',');
            survey = survey.TrimEnd(',');
            Session["dt"] = dt.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "total_area_h", "assessment_old", "assessment_new", "rate");
            string deal_text = "<div >";

            deal_text += "नोंदीचा प्रकार : अचूक अकृषिक सारा आकारणी (ग्रामीण) <br/>" +

            "फेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "<br/>"+

            "माहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4] + "<br/>"+

            "महसूल व वन विभागाकडील शासन निर्णय कर. एनएए-३८०२/प्र.क्र. २१/ल-५/दि.४ सप्टेंबर,२००३ व जमाबंदी आयुक्त कार्यालय आदेश क्र:" + Convert.ToString(txtAdeshNo.Text) + " दि." + Convert.ToString(txtDate.Text) + " नुसार राज्यातील बिगर नागरी क्षेत्रातील वर्ग १ व वर्ग २ गावाच्या जमिनीच्या अकृषिक आकारणीचे दर शासनाने सुधारीत केल्याप्रमाणे प्रत्येक तालुक्याच्या नायब तहसिदार, ई-फेरफार यांनी ई-फेरफार आज्ञावलीमध्ये अदययावत केले आहेत. त्यास अनुसरून " + Convert.ToString(Session["villagename"]) + " हे गाव वर्ग " + varg + " मध्ये  समाविष्ट असलेने गावातील अचूक अकृषिक आकारणी नसणाऱ्या  ७/१२ करिता  प्रति चौ. मी. दराप्रमाणे प्रमाणे क्षेत्र निहाय आकारणी दुरुस्त करण्यात येत आहे.";

            deal_text_original = deal_text;
//            deal_text += "<center>अकृषीक क्षेत्र रुपांतराचा तक्ता- <br/>" +
//"गावाचे नाव-" + Convert.ToString(Session["villagename"])+
//"<table border=" + 1 + "><tr><td rowspan=2>अ.क्र.</td><td rowspan=2>स.नं./ग.नं.</td><td colspan=" + 2 + ">अकृषीक क्षेत्र</td><td colspan=" + 2 + "> आकारणी</td></tr>" +
//"<tr><td>एकक</td><td>क्षेत्र</td><td>सध्याची</td><td>नवीन</td></tr>" +
//rows + " </table></center><div>";



//            deal_text_original += "<center>अकृषीक आकारणी रुपांतराचा तक्ता- <br/>" +
//"गावाचे नाव-" + Convert.ToString(Session["villagename"]) +
//"<table border=" + 1 + "><tr><td rowspan=2>अ.क्र.</td><td rowspan=2>स.नं./ग.नं.</td><td colspan=" + 2 + ">अकृषीक क्षेत्र</td><td colspan=" + 2 + "> आकारणी</td></tr>" +
//"<tr><td>एकक</td><td>क्षेत्र</td><td>सध्याची</td><td>नवीन</td></tr>" +
//rows + " </table></center><div>";


            txtdeal.Text = deal_text;
            ViewState["deal_text_original"] = deal_text_original;
            btnSave.Enabled = true;
        }
        else
        {
            btnSave.Enabled = false;
            txtdeal.Text = "";

        }

    }
    //protected void btnFromTO_Click(object sender, EventArgs e)
    //{
    //    con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7a.na_area_h", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and f7a.jirayat_area_sqm=0 and f7.khand_no='2' and na_area_h>0 ", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8");

    //}
 
    protected void BindGrid()
    {
        //fetch all na records from form7_area and form7 table (condition: f7.khand_no='2' and na_area_h>0). jirayat_area_sqm=0 condition user for ensure one survey
        //is taken in area correction mutation in ones in his lifetime. 
        con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".m_paise_village as mp on f7a.ccode=mp.ccode ", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7a.na_area_h,na_assessment,case when flag='5p' then '५ पैसे' else '१० पैसे' end as na_rate,ROUND(case when flag='5p' then na_area_h*100*0.05 else na_area_h*100*0.1 end) as na_assessment_new", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and na_area_h>0 and (f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_area_assessment where ccode='" + Convert.ToString(Session["ccode"]) + "')", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8");
        //if gdvSurveySearch have rows gretter than 0 then visible panel1 else show appropriate message to user      
        if (gdvSurveySearch.Rows.Count > 0)
        {
            Panel1.Visible = true;
            gdvSurveySearch.Visible = true;
            lblGridTitle.Visible = true;
        }
        else
        {
            string popupScript = "alert('सदर गावामध्ये NA ७/१२ किंवा ५पैसे /१०पैसे गावांची माहिती उपलब्ध नाही');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            gdvSurveySearch.Visible = false;
            Panel1.Visible = false;
            lblGridTitle.Visible = false;
        }
    }
}