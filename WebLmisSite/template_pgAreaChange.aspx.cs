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

public partial class pgAreaChange : System.Web.UI.Page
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
                Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने NA क्षेत्र दुरुस्ती (एकक बदलामुळे)";

              //  con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7a.na_area_h", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and f7a.jirayat_area_sqm=0 and f7.khand_no='2' and na_area_h>0", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8");

                //if (gdvSurveySearch.Rows.Count > 0)
                //{
                //    gdvSurveySearch.Visible = true;                    
                //    lblGridTitle.Visible = true;
                //}
                //else
                //{
                //    string popupScript = "alert('सदर गावामध्ये NA ७/१२ उपलब्ध नाहीत');";
                //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                //    gdvSurveySearch.Visible = false;
                //    Panel1.Visible = false;
                //    lblGridTitle.Visible = false;
                //}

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
            if (txtAdeshName.Text != "" && txtAdeshNo.Text != "" && txtDate.Text != "" && txtdeal.Text != "")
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

                                //if selected survey having a mutation or mutations which are wrongly certified mutations (pending in CDK) then stop mutation from save
                                string wrongEffects_pending_mutations = obj.funCheckMutationOnSurvey_WithWrongEffects(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]));
                                if (wrongEffects_pending_mutations != "0")
                                {
                                    string popupScript = "alert('सदर सर्व्हे क्रमांकावर मंडळ अधिकारी यांचे मार्फत यापूर्वीचा फेरफार (" + wrongEffects_pending_mutations + ") योग्यरित्या प्रमाणित न झाल्याचा शेरा नमूद असल्यामुळे या सर्व्हे क्रमांकावर फेरफार तो पर्यंत घेता येणार नाही जोपर्यंत या सर्व्हे क्रमांकावर ग्राम महसूल अधिकारी यांचे द्वारा दुरुस्तीची कारवाई केली जात नाही. दुरुस्तीची कारवाई पूर्ण झाले नंतर सदर सर्व्हे क्रमांक फेरफार घेण्यासाठी उपलब्ध होईल याची कृपया नोंद घ्यावी.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                                    return;
                                } 
                              //check of ODU pending mutations
                                string pending_mutations = obj.funCheckMutationOnSurvey_ODU(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]), ref dbCommand);
                                if (pending_mutations != "0")
                                {
                                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                    return;
                                }
                                pending_mutations = "";
                                //check of edit pending mutations
                                pending_mutations = obj.funCheckMutationOnSurvey_Edit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]), ref dbCommand);
                                if (pending_mutations != "0")
                                {
                                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                    return;
                                }
                                pending_mutations = "";
                                //check of re-edit pending mutations
                                pending_mutations = obj.funCheckMutationOnSurvey_ReEdit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]), ref dbCommand);
                                if (pending_mutations != "0")
                                {
                                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                    return;
                                }
                                pending_mutations = "";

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
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_no,ref_no2", "'" + Session["ccode"] + "','" + dt.Rows[i]["pin"] + "','" + dt.Rows[i]["pin1"] + "','" + dt.Rows[i]["pin2"] + "','" + dt.Rows[i]["pin3"] + "','" + dt.Rows[i]["pin4"] + "','" + dt.Rows[i]["pin5"] + "','" + dt.Rows[i]["pin6"] + "','" + dt.Rows[i]["pin7"] + "','" + dt.Rows[i]["pin8"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + dt.Rows[i]["selectedOption"] + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                   //insert form7_area record into edit_form7_area 
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_form7_area", "", " select *," + Convert.ToString(ViewState["mut_no"]) + ",0,'eferfar','','' from " + (string)Session["SchemaName"] + ".form7_area where ccode='" + Session["ccode"] + "' and pin='" + dt.Rows[i]["pin"] + "' and pin1='" + dt.Rows[i]["pin1"] + "' and pin2='" + dt.Rows[i]["pin2"] + "' and pin3='" + dt.Rows[i]["pin3"] + "' and pin4='" + dt.Rows[i]["pin4"] + "' and pin5='" + dt.Rows[i]["pin5"] + "' and pin6='" + dt.Rows[i]["pin6"] + "' and pin7='" + dt.Rows[i]["pin7"] + "' and pin8='" + dt.Rows[i]["pin8"] + "'", ref dbCommand);
                                    //insert form7_khata record into edit_form7_khata 
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_form7_khata", "", " select *," + Convert.ToString(ViewState["mut_no"]) + ",0,'eferfar','','' from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Session["ccode"] + "' and pin='" + dt.Rows[i]["pin"] + "' and pin1='" + dt.Rows[i]["pin1"] + "' and pin2='" + dt.Rows[i]["pin2"] + "' and pin3='" + dt.Rows[i]["pin3"] + "' and pin4='" + dt.Rows[i]["pin4"] + "' and pin5='" + dt.Rows[i]["pin5"] + "' and pin6='" + dt.Rows[i]["pin6"] + "' and pin7='" + dt.Rows[i]["pin7"] + "' and pin8='" + dt.Rows[i]["pin8"] + "'", ref dbCommand);
                                    //update mut_gen_flag and mut_no of tbl_manual_areaunit
                                    obj.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_manual_areaunit","mut_gen_flg='true',mut_no="+Convert.ToString(ViewState["mut_no"]),"ccode='"+Convert.ToString(Session["ccode"])+"' and pin='" + dt.Rows[i]["pin"] + "'  and pin1='" + dt.Rows[i]["pin1"] + "' and pin2='" + dt.Rows[i]["pin2"] + "' and pin3='" + dt.Rows[i]["pin3"] + "' and pin4='" + dt.Rows[i]["pin4"] + "' and pin5='" + dt.Rows[i]["pin5"] + "' and pin6='" + dt.Rows[i]["pin6"] + "' and pin7='" + dt.Rows[i]["pin7"] + "' and pin8='" + dt.Rows[i]["pin8"] + "' and mut_gen_flg='false' and mut_no=0 ",ref dbCommand);
                             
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
                                txtAdeshName.Text = "";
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
        if (txtAdeshName.Text != "" && txtAdeshNo.Text != "" && txtDate.Text != "" && gdvSurveySearch.Rows.Count != 0)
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
            dt.Columns.Add("selectedOption");

            string rows = "";
            int cnt = 1;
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

                    string new_area = "";
                    string old_area = ((Label)gdvSurveySearch.Rows[i].FindControl("lblTotalAreaH")).Text;
                    string unit = "";
                    //if check box cb1 of gridview is checkedd then set selectedOption field of data table to "*100"
                    if (((CheckBox)gdvSurveySearch.Rows[i].FindControl("cb1")).Checked == true)
                    {
                        dr["selectedOption"] = "*100";

                        new_area = Convert.ToString(Math.Round(Convert.ToDecimal(old_area) * 100, 4));
                    }
                    //if check box cb1 of gridview is checkedd then set selectedOption field of data table to "/100"
                    else if (((CheckBox)gdvSurveySearch.Rows[i].FindControl("cb2")).Checked == true)
                    {
                        dr["selectedOption"] = "/100";
                        new_area = Convert.ToString(Math.Round(Convert.ToDecimal(old_area) / 100, 4));

                    }
                    else
                    { // else set selectedOption field to blank
                        dr["selectedOption"] = "";
                    }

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

                    rows += " <tr><td>" + cnt + "</td><td>" + survey1.TrimEnd('/') + "</td><td>आर.चौ.मी</td><td>" + old_area + "</td><td>आर.चौ.मी</td><td>" + new_area + "</td></tr>";
                    cnt++;

                }
            }
            string deal_text_original = "";
            //lblselectedsurvey.Text = ("," + (lblselectedsurvey.Text + survey.TrimEnd(',')) + ",").TrimStart(',');
            survey = survey.TrimEnd(',');
            Session["dt"] = dt.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "selectedOption");
            string deal_text = "<div >";
            //create a deal text from entered text and gridview data
           string deal_text_original_tmp = deal_text + " 1) महसुल व वन विभाग क्र.सीएलआर-2001/प्र.क्र. 4/भाग-1/ल- 1 सेल दि.13/11/2002.<br/>"
+ "2) महसुल व वनविभाग क्र.शासन निर्णय क्र.राभूअ2013/प्र.क्र.32/ल-1दि.23/01/2013<br/>";

            deal_text += "तहसिलदार कार्यालय " + Convert.ToString(Session["TalukaName"]) + "<br/>"
            + "क्र/अकृषीक क्षेत्र रुपांतर/<br/>"
              + " आदेश क्र:" + Convert.ToString(txtAdeshNo.Text) + "<br/>"
                + "    दिनांक: " + Convert.ToString(txtDate.Text) + "<br/>"
            + "<p>आदेश<p/>";

            deal_text_original = deal_text_original_tmp + "तहसिलदार कार्यालय " + Convert.ToString(Session["TalukaName"]) + "<br/>"
            + "क्र/अकृषीक क्षेत्र रुपांतर/<br/>"
              + " आदेश क्र:" + Convert.ToString(txtAdeshNo.Text) + "<br/>"
                + "    दिनांक: " + Convert.ToString(txtDate.Text) + "<br/>"
            + "<p>आदेश<p/><p>केंद्र शासनाच्या डिजीटल इंडिया लँड रेकॉर्ड मॉडर्नायजेशन प्रोग्रॅम ( DILRMP ) अंतर्गत ई-फेरफार<br/>"
            + " आज्ञावली गाव नमुना नंबर 7/12 व 8अ ची माहिती संगणकीकृत करताना शासनाने दिनांक 13/01/2002<br/>"
            + "चे परिपत्रकान्वये राज्यभरात अधिकार अभिलेख एक सारख्या पध्दतीने (Standard &amp; Uniform ) लिहीण्यासाठी<br/>"
            + "मार्गदर्शक सुचना देण्यात आल्या आहेत.<p/><br/>";

deal_text+= "<p>ई-फेरफार आज्ञावलीमध्ये शेती क्षेत्राचा गा.न.नं. 7/12 असल्यास त्यामध्ये क्षेत्र हे आर.चौ.<br/>"
+ "मी. एककामध्ये नमुद करण्याचे व अकृषीक क्षेत्राचा असल्यास त्याचे एकक आर चौ.मी.ठेवण्याचे निश्चित केले आहे.<br/>"
+ "मात्र हस्तलिखित गाव नमुना नंबर 7/12 मध्ये विविध जिल्हयातील विविध गावामध्ये बिगरशेती क्षेत्रासाठी हेक्टर<br/>"
+ "आर,चौ. मी.,चौ. फूट, चौ. यार्ड, एकर गुंठे , गुंठे, आर, आर चौ. मी. अशी वेगवेगळी एकके वापरून क्षेत्र लिहीलेले<br/>"
+ "आहेत. ऑनलाईन पध्दतीने हस्तांतरण दस्ताची नोंदणी व त्याबाबतचे फेरफार अचुक होण्यासाठी बिगरशेती क्षेत्राचे<br/>"
+ "रुपांतर करून सर्व अकृषीक क्षेत्राचे गा.न.नं. 7/12 मध्ये आर चौरस मीटरमध्ये क्षेत्र लिहीणे आवश्यक असल्याने मी<br/>"
+ "तहसिलदार " + Convert.ToString(txtAdeshName.Text) + " मौजे " + Convert.ToString(Session["villagename"]) + " तालुका " + Convert.ToString(Session["TalukaName"]) + " या गावातील खालीलप्रमाणे अकृषीक क्षेत्राचे रुपांतरण करून<br/>"
+ "7/12 वर नमुद करण्याचे आदेश देत आहे.<p/>"

+ "<center>अकृषीक क्षेत्र रुपांतराचा तक्ता- <br/>" +
"गावाचे नाव-" + Convert.ToString(Session["villagename"])+
"<table border=" + 1 + "><tr><td>अ.क्र.</td><td>स.नं./ग.नं.</td><td colspan=" + 2 + ">सध्याचे अकृषीक क्षेत्र</td><td colspan=" + 2 + ">रूपांतरीत अकृषीक क्षेत्र</td></tr>" +
            "<tr><td colspan=" + 2 + "></td><td>एकक</td><td>क्षेत्र</td><td>एकक</td><td>क्षेत्र</td></tr>" +
           rows + " </table></center><div>";

deal_text_original += "<p>ई-फेरफार आज्ञावलीमध्ये शेती क्षेत्राचा गा.न.नं. 7/12 असल्यास त्यामध्ये क्षेत्र हे आर.चौ.<br/>"
+ "मी. एककामध्ये नमुद करण्याचे व अकृषीक क्षेत्राचा असल्यास त्याचे एकक आर चौ.मी.ठेवण्याचे निश्चित केले आहे.<br/>"
+ "मात्र हस्तलिखित गाव नमुना नंबर 7/12 मध्ये विविध जिल्हयातील विविध गावामध्ये बिगरशेती क्षेत्रासाठी हेक्टर<br/>"
+ "आर,चौ. मी.,चौ. फूट, चौ. यार्ड, एकर गुंठे , गुंठे, आर, आर चौ. मी. अशी वेगवेगळी एकके वापरून क्षेत्र लिहीलेले<br/>"
+ "आहेत. ऑनलाईन पध्दतीने हस्तांतरण दस्ताची नोंदणी व त्याबाबतचे फेरफार अचुक होण्यासाठी बिगरशेती क्षेत्राचे<br/>"
+ "रुपांतर करून सर्व अकृषीक क्षेत्राचे गा.न.नं. 7/12 मध्ये आर चौरस मीटरमध्ये क्षेत्र लिहीणे आवश्यक असल्याने मी<br/>"
+ "तहसिलदार " + Convert.ToString(txtAdeshName.Text) + " मौजे " + Convert.ToString(Session["villagename"]) + " तालुका " + Convert.ToString(Session["TalukaName"]) + " या गावातील खालीलप्रमाणे अकृषीक क्षेत्राचे रुपांतरण करून<br/>"
+ "7/12 वर नमुद करण्याचे आदेश देत आहे.<p/>"

+ "<center>अकृषीक क्षेत्र रुपांतराचा तक्ता- <br/>" +
"गावाचे नाव-" + Convert.ToString(Session["villagename"]) +
"<table border=" + 1 + "><tr><td>अ.क्र.</td><td>स.नं./ग.नं.</td><td colspan=" + 2 + ">सध्याचे अकृषीक क्षेत्र</td><td colspan=" + 2 + ">रूपांतरीत अकृषीक क्षेत्र</td></tr>" +
"<tr><td colspan=" + 2 + "></td><td>एकक</td><td>क्षेत्र</td><td>एकक</td><td>क्षेत्र</td></tr>" +
rows + " </table></center><div>";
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
    protected void tbnMarkedAsWrongArea_Click(object sender, EventArgs e)
    {

        //fetch na records from form7_area and form7 table (condition: f7.khand_no='2' and na_area_h>0). jirayat_area_sqm=0 condition user for ensure one survey
        //is taken in area correction mutation in ones in his lifetime. only select surveys which are present in tbl_manual_areaunit table.tbl_manual_areaunit is used to mark survey number for area correction
        con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7a.na_area_h", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and f7a.jirayat_area_sqm=0 and f7.khand_no='2' and na_area_h>0 and (f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + (string)Session["SchemaName"] + ".tbl_manual_areaunit where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=0 and mut_gen_flg=false)", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8");
        //if gdvSurveySearch have rows gretter than 0 then visible panel1 else show appropriate message to user
        if (gdvSurveySearch.Rows.Count > 0)
        {
            gdvSurveySearch.Visible = true;
            lblGridTitle.Visible = true;
            Panel1.Visible = true;
        }
        else
        {
            string popupScript = "alert('७/१२ उपलब्ध नाहीत');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            gdvSurveySearch.Visible = false;
            Panel1.Visible = false;
            lblGridTitle.Visible = false;
        }
    }
    protected void tbnAll_Click(object sender, EventArgs e)
    {
        //fetch all na records from form7_area and form7 table (condition: f7.khand_no='2' and na_area_h>0). jirayat_area_sqm=0 condition user for ensure one survey
        //is taken in area correction mutation in ones in his lifetime. 
        con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7a.na_area_h", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and f7a.jirayat_area_sqm=0 and f7.khand_no='2' and na_area_h>0", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8");
        //if gdvSurveySearch have rows gretter than 0 then visible panel1 else show appropriate message to user      
        if (gdvSurveySearch.Rows.Count > 0)
        {
            Panel1.Visible = true;
            gdvSurveySearch.Visible = true;
            lblGridTitle.Visible = true;
        }
        else
        {
            string popupScript = "alert('सदर गावामध्ये NA ७/१२ उपलब्ध नाहीत');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            gdvSurveySearch.Visible = false;
            Panel1.Visible = false;
            lblGridTitle.Visible = false;
        }
    }
}