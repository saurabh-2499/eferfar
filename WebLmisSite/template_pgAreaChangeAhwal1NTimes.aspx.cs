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
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Reflection;

public partial class pgAreaChangeAhwal1NTimes : System.Web.UI.Page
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
                if (Session["MutationDetail"] == null)
                {
                    Response.Redirect("utility_pgVillageSelection.aspx", false);
                    return;
                }
                pnlnew.Visible = true;
                Session["DatabaseName"] = (string)Session["DataBaseName"];
                Session["SchemaName"] = (string)Session["SchemaName"];
                ViewState["UserName"] = (string)Session["UserName"];
                Session["dt"] = null;

                Session["cnt"] = "0";
                ViewState["mut_no"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                ViewState["mut_type"] = Convert.ToString(Session["MutationDetail"]).Split('#')[1];

                if (Convert.ToString(ViewState["mut_type"]) != "64")
                {
                    Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने क्षेत्र दुरुस्ती (एकक बदलामुळे)";
                }
                else
                {
                    Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने गा.न. ७ पेक्षा भिन्न एकका नुसार नमूद असलेल्या खातेदारांच्या क्षेत्राची दुरुस्ती";

                }

                if(Convert.ToInt32(Convert.ToString(ViewState["mut_type"]))==64)
                {
                   
                    //con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8 join " + Convert.ToString(Session["Schemaname"]) + ".form7_khata as f7k on f7a.ccode=f7k.ccode and f7a.pin=f7k.pin and f7a.pin1=f7k.pin1 and f7a.pin2=f7k.pin2 and f7a.pin3=f7k.pin3 and f7a.pin4=f7k.pin4 and f7a.pin5=f7k.pin5 and f7a.pin6=f7k.pin6 and f7a.pin7=f7k.pin7 and f7a.pin8=f7k.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,sum(f7k.total_area_h+f7k.potkharaba) as total_area_h", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "'  and f7.khand_no<>'2' and na_area_h=0 group by f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8");

                    //DataSet ds = con.funReturnDataSet((string)Session["DatabaseName"], "select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,area,unit,total_area as total_area_h,total_area/100=area as chk1,total_area/10000=area as chk2 from (select f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7a.total_area_h as area,(case when khand_no='2' then 'आर.चौ.मी' else 'हे.आर.चौ.मी' end) as unit,sum(f7k.total_area_h+f7k.potkharaba) as total_area from " + Convert.ToString(Session["Schemaname"]) + ".form7_area as f7a join " + Convert.ToString(Session["Schemaname"]) + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8 join " + Convert.ToString(Session["Schemaname"]) + ".form7_khata as f7k on f7a.ccode=f7k.ccode and f7a.pin=f7k.pin and f7a.pin1=f7k.pin1 and f7a.pin2=f7k.pin2 and f7a.pin3=f7k.pin3 and f7a.pin4=f7k.pin4 and f7a.pin5=f7k.pin5 and f7a.pin6=f7k.pin6 and f7a.pin7=f7k.pin7 and f7a.pin8=f7k.pin8 where f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and f7k.marked<>'Y' group by f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7a.total_area_h,f7.khand_no order by f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) as tmp where total_area/100=area or total_area/10000=area");

                    DataSet ds = con.funReturnDataSet((string)Session["DatabaseName"], "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,area,unit,case when total_area1/100=area then total_area1 else total_area2 end as total_area_h,total_area1/100=area as chk1,total_area2/10000=area as chk2 from (select f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,(f7a.net_culti_area_h+f7a.na_area_h)  as area,(case when khand_no='2' then 'आर.चौ.मी' else 'हे.आर.चौ.मी' end) as unit,sum(case when (f7a.net_culti_area_h+f7a.na_area_h)>=(f7k.total_area_h+f7k.potkharaba) then (f7k.total_area_h+f7k.potkharaba)*100 else (f7k.total_area_h+f7k.potkharaba) end) as total_area1,sum(case when (f7a.net_culti_area_h+f7a.na_area_h)>=f7k.total_area_h+f7k.potkharaba then (f7k.total_area_h+f7k.potkharaba)*10000 else (f7k.total_area_h+f7k.potkharaba) end) as total_area2 from " + Convert.ToString(Session["Schemaname"]) + ".form7_area as f7a join " + Convert.ToString(Session["Schemaname"]) + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8 join " + Convert.ToString(Session["Schemaname"]) + ".form7_khata as f7k on f7a.ccode=f7k.ccode and f7a.pin=f7k.pin and f7a.pin1=f7k.pin1 and f7a.pin2=f7k.pin2 and f7a.pin3=f7k.pin3 and f7a.pin4=f7k.pin4 and f7a.pin5=f7k.pin5 and f7a.pin6=f7k.pin6 and f7a.pin7=f7k.pin7 and f7a.pin8=f7k.pin8 where f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and f7k.marked<>'Y' group by f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7a.net_culti_area_h,f7a.na_area_h,f7.khand_no order by f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8) as tmp where (total_area1/100=area or total_area2/10000=area) and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8 from " + Convert.ToString(Session["Schemaname"]) + ".form7_area as f7a join " + Convert.ToString(Session["Schemaname"]) + ".form7_khata as f7k on f7a.ccode=f7k.ccode and f7a.pin=f7k.pin and f7a.pin1=f7k.pin1 and f7a.pin2=f7k.pin2 and f7a.pin3=f7k.pin3 and f7a.pin4=f7k.pin4 and f7a.pin5=f7k.pin5 and f7a.pin6=f7k.pin6 and f7a.pin7=f7k.pin7 and f7a.pin8=f7k.pin8 where f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and f7k.marked<>'Y' and f7k.khata_no<>'500001' and (f7k.total_area_h+f7k.potkharaba)>(f7a.net_culti_area_h+f7a.na_area_h)*10)");



                    gdvSurveySearch.DataSource = ds.Tables[0].DefaultView;
                    gdvSurveySearch.DataBind();


                    if (gdvSurveySearch.Rows.Count > 0)
                    {
                        Panel1.Visible = true;
                        gdvSurveySearch.Visible = true;
                        lblGridTitle.Visible = true;
                    }
                    else
                    {
                        string popupScript = "alert('सदर गावामध्ये क्षेत्र दुरुस्ती साठी ७/१२ उपलब्ध नाहीत');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        gdvSurveySearch.Visible = false;
                        Panel1.Visible = false;
                        lblGridTitle.Visible = false;
                    }
                }

               // con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_area as f7a join " + (string)Session["SchemaName"] + ".form7 as f7 on f7a.ccode=f7.ccode and f7a.pin=f7.pin and f7a.pin1=f7.pin1 and f7a.pin2=f7.pin2 and f7a.pin3=f7.pin3 and f7a.pin4=f7.pin4 and f7a.pin5=f7.pin5 and f7a.pin6=f7.pin6 and f7a.pin7=f7.pin7 and f7a.pin8=f7.pin8", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7a.total_area_h", "f7a.ccode='" + Convert.ToString(Session["ccode"]) + "' and f7a.jirayat_area_sqm=0 and f7.khand_no<>'2' and na_area_h=0", "f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8");

                //if (gdvSurveySearch.Rows.Count > 0)
                //{
                //    gdvSurveySearch.Visible = true;
                //    Panel1.Visible = true;
                //    lblGridTitle.Visible = true;
                //}
                //else
                //{
                //    string popupScript = "alert('सदर गावामध्ये लागवडीयोग्य ७/१२ उपलब्ध नाहीत');";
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

                                //Set lock
                                obj.funReturnstring_forUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", Convert.ToString(Session["ccode"]), ref dbCommand);

                                int mut = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "max(mut_no)+1", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                ViewState["mut_no"] = mut;

                                obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode,mut_no,mut_type,mut_date,mut_info_date,mut_status_code,mut_name,talathi_id", "'" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + "," + Convert.ToString(ViewState["mut_type"]) + ",'" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(Session["MutationDetail"]).Split('#')[3]) + "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(Session["MutationDetail"]).Split('#')[4]) + "',1,'" + Convert.ToString(Session["MutationDetail"]).Split('#')[2] + "','" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                obj.funUpdateValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no=" + Convert.ToString(ViewState["mut_no"]), "ccode='" + Session["ccode"] + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                Session["MutationDetail"] = null;
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_no,ref_no2", "'" + Session["ccode"] + "','" + dt.Rows[i]["pin"] + "','" + dt.Rows[i]["pin1"] + "','" + dt.Rows[i]["pin2"] + "','" + dt.Rows[i]["pin3"] + "','" + dt.Rows[i]["pin4"] + "','" + dt.Rows[i]["pin5"] + "','" + dt.Rows[i]["pin6"] + "','" + dt.Rows[i]["pin7"] + "','" + dt.Rows[i]["pin8"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + dt.Rows[i]["selectedOption"] + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_form7_area", "", " select *," + Convert.ToString(ViewState["mut_no"]) + ",0,'eferfar','','' from " + (string)Session["SchemaName"] + ".form7_area where ccode='" + Session["ccode"] + "' and pin='" + dt.Rows[i]["pin"] + "' and pin1='" + dt.Rows[i]["pin1"] + "' and pin2='" + dt.Rows[i]["pin2"] + "' and pin3='" + dt.Rows[i]["pin3"] + "' and pin4='" + dt.Rows[i]["pin4"] + "' and pin5='" + dt.Rows[i]["pin5"] + "' and pin6='" + dt.Rows[i]["pin6"] + "' and pin7='" + dt.Rows[i]["pin7"] + "' and pin8='" + dt.Rows[i]["pin8"] + "'", ref dbCommand);
                                    obj.funInserSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_form7_khata", "", " select *," + Convert.ToString(ViewState["mut_no"]) + ",0,'eferfar','','' from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Session["ccode"] + "' and pin='" + dt.Rows[i]["pin"] + "' and pin1='" + dt.Rows[i]["pin1"] + "' and pin2='" + dt.Rows[i]["pin2"] + "' and pin3='" + dt.Rows[i]["pin3"] + "' and pin4='" + dt.Rows[i]["pin4"] + "' and pin5='" + dt.Rows[i]["pin5"] + "' and pin6='" + dt.Rows[i]["pin6"] + "' and pin7='" + dt.Rows[i]["pin7"] + "' and pin8='" + dt.Rows[i]["pin8"] + "'", ref dbCommand);
                                    obj.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_manual_areaunit", "mut_gen_flg='true',mut_no=" + Convert.ToString(ViewState["mut_no"]), "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + dt.Rows[i]["pin"] + "'  and pin1='" + dt.Rows[i]["pin1"] + "' and pin2='" + dt.Rows[i]["pin2"] + "' and pin3='" + dt.Rows[i]["pin3"] + "' and pin4='" + dt.Rows[i]["pin4"] + "' and pin5='" + dt.Rows[i]["pin5"] + "' and pin6='" + dt.Rows[i]["pin6"] + "' and pin7='" + dt.Rows[i]["pin7"] + "' and pin8='" + dt.Rows[i]["pin8"] + "' and mut_gen_flg='false' and mut_no=0 ", ref dbCommand);
                             
                                }
                                if (dt.Rows.Count == 0)
                                {
                                    dbTransaction.Rollback();
                                    return;
                                }

                                //delete html712
                                clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), dt);
             


                                obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode,mut_no,deal_text,deal_text_original", "'" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + txtdeal.Text + "','" + Convert.ToString(ViewState["deal_text_original"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                //Release lock and set mut_no_flag to 1
                                obj.setMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T", ref dbCommand);
                             

                                dbTransaction.Commit();
                                btnSave.Enabled = false;
                                btndeal.Enabled = false;
                                string Script = "alert('माहिती साठवली आहे.फेरफार क्रमांक :" + Convert.ToString(ViewState["mut_no"]) + "');";
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", Script, true);
                                if (Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid"] != null)
                                    Cache.Remove(Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid");
                                txtdeal.Text = "";
                                gdvSurveySearch.DataSource = null;
                                gdvSurveySearch.DataBind();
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
            dt.Columns.Add("unit");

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
                    dr["unit"] = ((Label)gdvSurveySearch.Rows[i].FindControl("lblunit")).Text;

                    string new_area = "";
                    string old_area = ((Label)gdvSurveySearch.Rows[i].FindControl("lblTotalAreaH")).Text;
                    string unit = "";
                    //if (((CheckBox)gdvSurveySearch.Rows[i].FindControl("cb1")).Checked == true)
                    //{
                    //    dr["selectedOption"] = "*100";

                    //    new_area = Convert.ToString(Math.Round(Convert.ToDecimal(old_area) * 100, 4));
                    //}
                    //else
                    if (((CheckBox)gdvSurveySearch.Rows[i].FindControl("cb2")).Checked == true)
                    {
                        dr["selectedOption"] = "/100";
                        new_area = Convert.ToString(Math.Round(Convert.ToDecimal(old_area) / 100, 4));

                    }
                    else
                        //        if (((CheckBox)gdvSurveySearch.Rows[i].FindControl("cb3")).Checked == true)
                        //{
                        //    dr["selectedOption"] = "*10000";
                        //    new_area = Convert.ToString(Math.Round(Convert.ToDecimal(old_area) * 10000, 4));

                        //}
                        //else 
                        if (((CheckBox)gdvSurveySearch.Rows[i].FindControl("cb4")).Checked == true)
                        {
                            dr["selectedOption"] = "/10000";
                            new_area = Convert.ToString(Math.Round(Convert.ToDecimal(old_area) / 10000, 4));

                        }
                        else
                        {
                            dr["selectedOption"] = "";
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

                    rows += " <tr><td>" + cnt + "</td><td>" + survey1.TrimEnd('/') + "</td><td>" + Convert.ToString(dr["unit"]) + "</td><td>" + old_area + "</td><td>" + Convert.ToString(dr["unit"]) + "</td><td>" + new_area + "</td></tr>";
                    cnt++;

                }
            }
            string deal_text_original = "";
            //lblselectedsurvey.Text = ("," + (lblselectedsurvey.Text + survey.TrimEnd(',')) + ",").TrimStart(',');
            survey = survey.TrimEnd(',');
            Session["dt"] = dt.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "selectedOption");

            string deal_text = "<div >";

            string deal_text_original_tmp = deal_text + "";

            deal_text += "फेरफार प्रकार - नमुना ७ प्रमाणे खातेदारांचे क्षेत्र रुपांतरीत करणे<br/>"
             + "फेरफार चा दिनांक -" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(Session["MutationDetail"]).Split('#')[3]) + "<br/>"           
              + "आदेश क्र:" + Convert.ToString(txtAdeshNo.Text) + "<br/>"
                + "आदेश दिनांक: " + Convert.ToString(txtDate.Text) + "<br/>"
            + "तहसिलदार कार्यालय " + Convert.ToString(Session["TalukaName"]) + "<br/>";

            deal_text_original = "फेरफार प्रकार - नमुना ७ प्रमाणे खातेदारांचे क्षेत्र रुपांतरीत करणे<br/>"
             + "फेरफार चा दिनांक -" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(Session["MutationDetail"]).Split('#')[3]) + "<br/>"
              + "आदेश क्र:" + Convert.ToString(txtAdeshNo.Text) + "<br/>"
                + "आदेश दिनांक: " + Convert.ToString(txtDate.Text) + "<br/>"
            + "तहसिलदार कार्यालय " + Convert.ToString(Session["TalukaName"]) + "<br/>";

            deal_text += "<p>संगणकीकृत  अधिकार अभिलेखन अचूक पद्धतीने तयार करण्यासाठी बिनशेती क्षेत्राचे एकक आर.चौ.मी. व शेती क्षेत्राचे एकक हे.आर.चौ.मी. करून त्याप्रमाणे क्षेत्र रूपांतर करण्याचा निर्णय शासनाने घेतला आहे. तथापि डेटा एन्ट्री करताना झालेल्या त्रुटी दूर करण्यासाठी खालील प्रमाणे क्षेत्र दुरुस्तीची नोंद घेण्यात येत आहे. <p/>"

            + "<center>कृषीक/अकृषिक क्षेत्र रुपांतराचा तक्ता- <br/>" +
            "गावाचे नाव-" + Convert.ToString(Session["villagename"]) +
            "<table border=" + 1 + "><tr><td>अ.क्र.</td><td>स.नं./ग.नं.</td><td colspan=" + 2 + ">सध्याचे ७/१२ चे एकक व खातेदारांचे क्षेत्र</td><td colspan=" + 2 + ">७/१२ चे एकक व रूपांतरीत खातेदारांचे क्षेत्र</td></tr>" +
                        "<tr><td colspan=" + 2 + "></td><td>एकक</td><td>क्षेत्र</td><td>एकक</td><td>क्षेत्र</td></tr>" +
                       rows + " </table></center><div>";

            deal_text_original += "<p>संगणकीकृत  अधिकार अभिलेखन अचूक पद्धतीने तयार करण्यासाठी बिनशेती क्षेत्राचे एकक आर.चौ.मी. व शेती क्षेत्राचे एकक हे.आर.चौ.मी. करून त्याप्रमाणे क्षेत्र रूपांतर करण्याचा निर्णय शासनाने घेतला आहे. तथापि डेटा एन्ट्री करताना झालेल्या त्रुटी दूर करण्यासाठी खालील प्रमाणे क्षेत्र दुरुस्तीची नोंद घेण्यात येत आहे. <p/>"

           + "<center>कृषीक क्षेत्र रुपांतराचा तक्ता- <br/>" +
           "गावाचे नाव-" + Convert.ToString(Session["villagename"]) +
            "<table border=" + 1 + "><tr><td>अ.क्र.</td><td>स.नं./ग.नं.</td><td colspan=" + 2 + ">सध्याचे ७/१२ चे एकक व खातेदारांचे क्षेत्र</td><td colspan=" + 2 + ">७/१२ चे एकक व रूपांतरीत खातेदारांचे क्षेत्र</td></tr>" +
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