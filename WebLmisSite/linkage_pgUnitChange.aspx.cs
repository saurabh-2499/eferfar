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

public partial class pgUnitChange : System.Web.UI.Page
{
    clscommonfun con ;
    clsCommonFunc func ;
    clsCommonFunction obj ;
    ExceptionHandling excpt = new ExceptionHandling(); string error = "";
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
         func = new clsCommonFunc((clsUser)Session["User"]);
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
                if (Session["MutationDetail"] == null)
                {
                    Response.Redirect("utility_pgVillageSelection.aspx",false);
                    return;
                }

                Session["DatabaseName"] = (string)Session["DataBaseName"];
                Session["SchemaName"] = (string)Session["SchemaName"];
                ViewState["UserName"] = (string)Session["UserName"];
                Session["dt"] = null;

                Session["cnt"] = "0";
                ViewState["mut_no"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                ViewState["mut_type"] = Convert.ToString(Session["MutationDetail"]).Split('#')[1];

                Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने एकक बदलणे";

                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7 as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,(case when f7a.khand_no='2' Then 'आर.चौ.मी.' else 'हे.आर.चौ.मी.' end) as unit,(case when f7a.khand_no<>'2' Then 'आर.चौ.मी.' else 'हे.आर.चौ.मी.' end) as newunit", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' ", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8");

                if (gdvSurveySearch.Rows.Count > 0)
                {
                    gdvSurveySearch.Visible = true;                    
                    lblGridTitle.Visible = true;
                }
                else
                {
                    string popupScript = "alert('सदर गावामध्ये ७/१२ उपलब्ध नाहीत');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    gdvSurveySearch.Visible = false;
                    Panel1.Visible = false;
                    lblGridTitle.Visible = false;
                }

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
            if (Session["MutationDetail"] == null)
            {
                Response.Redirect("utility_pgVillageSelection.aspx", false);
                return;
            }

            if (txtAdeshName.Text != "" && txtAdeshNo.Text != "" && txtDate.Text != "" && txtdeal.Text != "")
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
                            dbCommand.CommandType = CommandType.Text;
                            try
                            {
                                DataTable dt = (DataTable)Session["dt"];
                                Session["dt"] = null;

                                string wrongEffects_pending_mutations = obj.funCheckMutationOnSurvey_WithWrongEffects(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]));
                                if (wrongEffects_pending_mutations != "0")
                                {
                                    string popupScript = "alert('सदर सर्व्हे क्रमांकावर मंडळ अधिकारी यांचे मार्फत यापूर्वीचा फेरफार (" + wrongEffects_pending_mutations + ") योग्यरित्या प्रमाणित न झाल्याचा शेरा नमूद असल्यामुळे या सर्व्हे क्रमांकावर फेरफार तो पर्यंत घेता येणार नाही जोपर्यंत या सर्व्हे क्रमांकावर ग्राम महसूल अधिकारी यांचे द्वारा दुरुस्तीची कारवाई केली जात नाही. दुरुस्तीची कारवाई पूर्ण झाले नंतर सदर सर्व्हे क्रमांक फेरफार घेण्यासाठी उपलब्ध होईल याची कृपया नोंद घ्यावी.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                    return;
                                } 
                              
                                string pending_mutations = obj.funCheckMutationOnSurvey_ODU(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]), ref dbCommand);
                                if (pending_mutations != "0")
                                {
                                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                    return;
                                }
                                pending_mutations = "";
                                pending_mutations = obj.funCheckMutationOnSurvey_Edit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]), ref dbCommand);
                                if (pending_mutations != "0")
                                {
                                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                    return;
                                }
                                pending_mutations = "";
                                pending_mutations = obj.funCheckMutationOnSurvey_ReEdit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]), ref dbCommand);
                                if (pending_mutations != "0")
                                {
                                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                    return;
                                }
                                pending_mutations = "";

                                gdvSurveySearch.DataSource = null;
                                gdvSurveySearch.DataBind();
                                Panel1.Visible = false;
                                Panel2.Visible = false;
                                Panel3.Visible = false;
                              
                                obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode,mut_no,mut_type,mut_date,mut_info_date,mut_status_code,mut_name,talathi_id", "'" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + "," + Convert.ToString(ViewState["mut_type"]) + ",'" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(Session["MutationDetail"]).Split('#')[3]) + "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(Session["MutationDetail"]).Split('#')[4]) + "',1,'" + Convert.ToString(Session["MutationDetail"]).Split('#')[2] + "','" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                obj.funUpdateValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no=" + Convert.ToString(ViewState["mut_no"]), "ccode='" + Session["ccode"] + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                Session["MutationDetail"] = null;

                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_no,ref_no2", "'" + Session["ccode"] + "','" + dt.Rows[i]["pin"] + "','" + dt.Rows[i]["pin1"] + "','" + dt.Rows[i]["pin2"] + "','" + dt.Rows[i]["pin3"] + "','" + dt.Rows[i]["pin4"] + "','" + dt.Rows[i]["pin5"] + "','" + dt.Rows[i]["pin6"] + "','" + dt.Rows[i]["pin7"] + "','" + dt.Rows[i]["pin8"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + dt.Rows[i]["selectedOption"] + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                 
                                }
                                if (dt.Rows.Count == 0)
                                {
                                    dbTransaction.Rollback();
                                    return;
                                }

                                obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode,mut_no,deal_text,deal_text_original", "'" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + txtdeal.Text + "','" + Convert.ToString(ViewState["deal_text_original"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                             

                                dbTransaction.Commit();
                                btnSave.Enabled = false;
                                btndeal.Enabled = false;
                                string Script = "alert('माहिती साठवली आहे.फेरफार क्रमांक :" + Convert.ToString(ViewState["mut_no"]) + "');";
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", Script, true);
                                if (Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid"] != null)
                                    Cache.Remove(Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid");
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





    protected void btndeal_Click(object sender, EventArgs e)
    {

        if (txtAdeshName.Text != "" && txtAdeshNo.Text != "" && txtDate.Text != "" && gdvSurveySearch.Rows.Count != 0)
        {
            DataTable dt;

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
                    if (((CheckBox)gdvSurveySearch.Rows[i].FindControl("lblUnit")).Checked == true)
                    {                       
                       if (((Label)gdvSurveySearch.Rows[i].FindControl("lblUnit")).Text=="हे.आर.चौ.मी.")
                       {
                           dr["selectedOption"] = "2";
                       }
                       else
                       {
                           dr["selectedOption"] = "1";
                       }                  

                    }
                   
                    dt.Rows.Add(dr);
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
}