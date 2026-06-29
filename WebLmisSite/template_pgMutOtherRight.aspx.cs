using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;
using System.Data.Common;
using Npgsql;

public partial class pgMutOtherRight : System.Web.UI.Page
{
    clscommonfun con;
    clsCommonFunc func;
    clsCommonFunction obj;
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
        if(!IsPostBack)
        {
            int a = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "");

            tblTotalNoOfSurveys.Text = "गावातील एकूण सर्व्हे : " + a;

            ViewState["total_cnt"] = a;
            txtLimit.Attributes.Add("onkeypress", "IsDigit(this,event)");
            txtSurvey.Attributes.Add("onkeypress", "IsDigit(this,event)");
            txtTo.Attributes.Add("onkeypress", "IsDigit(this,event)");

            Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने इतर अधिकारातील समान नोंद";
            Page.Title = "आदेशाने इतर अधिकारातील समान नोंद";
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        ViewState["mut_no"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
        ViewState["mut_type"] = Convert.ToString(Session["MutationDetail"]).Split('#')[1];
        DataTable dt = new DataTable();
        this.createTable(ref dt, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        int cnt = 0;
        for (int i = 0; i < grdSelected.Rows.Count; i++)
        {         
                DataRow Drow = dt.NewRow();
                Drow["pin"] = ((Label)grdSelected.Rows[i].FindControl("Label1")).Text;
                Drow["pin1"] = ((Label)grdSelected.Rows[i].FindControl("Label2")).Text;
                Drow["pin2"] = ((Label)grdSelected.Rows[i].FindControl("Label3")).Text;
                Drow["pin3"] = ((Label)grdSelected.Rows[i].FindControl("Label4")).Text;
                Drow["pin4"] = ((Label)grdSelected.Rows[i].FindControl("Label5")).Text;
                Drow["pin5"] = ((Label)grdSelected.Rows[i].FindControl("Label6")).Text;
                Drow["pin6"] = ((Label)grdSelected.Rows[i].FindControl("Label7")).Text;
                Drow["pin7"] = ((Label)grdSelected.Rows[i].FindControl("Label8")).Text;
                Drow["pin8"] = ((Label)grdSelected.Rows[i].FindControl("Label9")).Text;

                dt.Rows.Add(Drow);
                cnt++;            
                  
         }

        int tenure_code = 0, tenure_sub_code = 0;

        if(ddlOtherRights.SelectedIndex==0)
        {
            string popupScript = "alert(' कृपया, योग्य पर्याय निवाडा.')";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            return;           
        }
        else
        {
            tenure_code = Convert.ToInt16(ddlOtherRights.SelectedValue);
        }

       int cnt1= obj.funReturnSingleValueIntQuery(Convert.ToString(Session["DataBaseName"]),  Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub","count(*)","other_rights_code=" + tenure_code);
       if (ddlOtherRightsSub.SelectedIndex == 0 && cnt1!=0)
        {
            string popupScript = "alert(' कृपया, योग्य पर्याय निवाडा.')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            return;

        }
       else
       {
           if (ddlOtherRightsSub.SelectedIndex != 0)
           tenure_sub_code = Convert.ToInt16(ddlOtherRightsSub.SelectedValue);
       }



        try
        {
            if (Session["MutationDetail"] == null)
            {
                Response.Redirect("utility_pgVillageSelection.aspx", false);
                return;
            }

            if (txtAdeshNo.Text != "" && txtDate.Text != "" && txtdeal.Text != "")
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
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_no", "'" + Session["ccode"] + "','" + dt.Rows[i]["pin"] + "','" + dt.Rows[i]["pin1"] + "','" + dt.Rows[i]["pin2"] + "','" + dt.Rows[i]["pin3"] + "','" + dt.Rows[i]["pin4"] + "','" + dt.Rows[i]["pin5"] + "','" + dt.Rows[i]["pin6"] + "','" + dt.Rows[i]["pin7"] + "','" + dt.Rows[i]["pin8"] + "'," + Convert.ToString(ViewState["mut_no"]) + "", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_no,tenure_code,tenure_sub_code,buyer_name", "'" + Session["ccode"] + "','" + dt.Rows[i]["pin"] + "','" + dt.Rows[i]["pin1"] + "','" + dt.Rows[i]["pin2"] + "','" + dt.Rows[i]["pin3"] + "','" + dt.Rows[i]["pin4"] + "','" + dt.Rows[i]["pin5"] + "','" + dt.Rows[i]["pin6"] + "','" + dt.Rows[i]["pin7"] + "','" + dt.Rows[i]["pin8"] + "'," + Convert.ToString(ViewState["mut_no"]) + "," + tenure_code + "," + tenure_sub_code+",'"+txtOtherRightText.Text+"'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                 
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
                                btnAdd.Visible = false;
                                btndeal.Visible = false;
                                btnSave.Visible = false;
                                grdSelected.Visible = false;
                                gdvSurveySearch.Visible = false;
                                
                                txtAdeshNo.Text = "";
                                txtDate.Text = "";
                                obj.funUpdateValueLinkage("rcis_uni.mut_track", "end_time=now()", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and  end_time is null");
                                           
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

    public void bindgrid()
    {
        if (txtTo.Text == "")
        {
            if (txtLimit.Text == "" && txtSurvey.Text == "0")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7 ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin !~ E'^[+-]?[0-9]+(\\\\.[0-9]*)?([Ee][+-]?[0-9]+)?\\$'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  ");

            }
            else if (txtLimit.Text != "" && txtSurvey.Text == "0")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7 ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin !~ E'^[+-]?[0-9]+(\\\\.[0-9]*)?([Ee][+-]?[0-9]+)?\\$'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 limit " + txtLimit.Text);

            }
            else if (txtLimit.Text == "" && txtSurvey.Text == "")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            }
            else if (txtLimit.Text == "" && txtSurvey.Text != "")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin like '" + txtSurvey.Text + "%'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");

            }
            else if (txtLimit.Text != "" && txtSurvey.Text == "")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 limit " + txtLimit.Text);

            }
            else
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7 ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin like '" + txtSurvey.Text + "%'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 limit " + txtLimit.Text);

            }
        }
        else
        {
            if (txtLimit.Text == "" && txtSurvey.Text == "0")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7 ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin !~ E'^[+-]?[0-9]+(\\\\.[0-9]*)?([Ee][+-]?[0-9]+)?\\$'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  ");

            }
            else if (txtLimit.Text != "" && txtSurvey.Text == "0")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7 ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin !~ E'^[+-]?[0-9]+(\\\\.[0-9]*)?([Ee][+-]?[0-9]+)?\\$'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 limit " + txtLimit.Text);

            }
            else if (txtLimit.Text == "" && txtSurvey.Text == "")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            }
            else if (txtLimit.Text == "" && txtSurvey.Text != "")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin between '" + txtSurvey.Text + "' and '"+txtTo.Text+"'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");

            }
            else if (txtLimit.Text != "" && txtSurvey.Text == "")
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 limit " + txtLimit.Text);

            }
            else
            {
                con.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7 ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin between '" + txtSurvey.Text + "' and '" + txtTo.Text + "'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 limit " + txtLimit.Text);

            }
        }

    }
    protected void btnSelect_Click(object sender, EventArgs e)
    {
        bindgrid();
        btnSave.Enabled = true;
        btnAdd.Enabled = true;
    }

    private void createTable(ref DataTable TableName, string colName)
    {
        //[-- this function is to create table --]
        string[] strSplitArr = colName.Split(',');
        int count = strSplitArr.Length;
        TableName.Columns.Clear();
        for (int i = 0; i < count; i++)
            TableName.Columns.Add(strSplitArr[i]);
        TableName.AcceptChanges();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable tabel1 = new DataTable();
            DataTable dt = new DataTable();
            int count = 0;
            this.createTable(ref tabel1, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,Index");
            this.fillgridCheckedPins(ref gdvSurveySearch, ref tabel1, ref count);
            if (count == 0)
            {
                string popupScript = "alert('कृपया सर्व्हे (पिन) नंबर निवडा')";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                return;
            }
            if (Session["tblSurveypin1"] == null)
            {
                Session["tblSurveypin1"] = tabel1;
                grdSelected.DataSource = tabel1;
                grdSelected.DataBind();
                

            }
            else
            {
                dt = (DataTable)Session["tblSurveypin1"];
                tabel1.Merge(dt);
                Session["tblSurveypin1"] = tabel1.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "Index");
                grdSelected.DataSource = tabel1.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "Index");
                grdSelected.DataBind();
              
            }
            con.funSetDropDownList((string)Session["DatabaseName"], ref ddlOtherRights, (string)Session["SchemaName"] + ".m_other_rights", "other_rights_code, other_rights_name", "", "other_rights_name");
            ddlOtherRights.Visible = true;
            ddlOtherRightsSub.Visible = true;
            btnAdd.Enabled = false;
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }


    private void fillgridCheckedPins(ref GridView gridName, ref DataTable dt, ref int cnt)
    {
        //[-- this function is to bind the checked pins to dgvpin grid --]
        foreach (GridViewRow gvrow in gridName.Rows)
        {
            int index_val = gvrow.RowIndex;
            CheckBox chbox = (CheckBox)gvrow.FindControl("chkselect");
            if (chbox.Checked == true)
            {
                DataRow Drow = dt.NewRow();
                Drow["pin"] = ((Label)gvrow.FindControl("lblColumn")).Text;
                Drow["pin1"] = ((Label)gvrow.FindControl("lblColumn1")).Text;
                Drow["pin2"] = ((Label)gvrow.FindControl("lblColumn2")).Text;
                Drow["pin3"] = ((Label)gvrow.FindControl("lblColumn3")).Text;
                Drow["pin4"] = ((Label)gvrow.FindControl("lblColumn4")).Text;
                Drow["pin5"] = ((Label)gvrow.FindControl("lblColumn5")).Text;
                Drow["pin6"] = ((Label)gvrow.FindControl("lblColumn6")).Text;
                Drow["pin7"] = ((Label)gvrow.FindControl("lblColumn7")).Text;
                Drow["pin8"] = ((Label)gvrow.FindControl("lblColumn8")).Text;
                Drow["Index"] = index_val;
                dt.Rows.Add(Drow);
                cnt++;


            }
        }
    }

    
    protected void grdSelected_RowDeleting1(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            Label Index = (Label)grdSelected.Rows[e.RowIndex].FindControl("Index");         

            //[-- delete survey pins from dgvpin grid --]
            DataTable NewOtherTable = ((DataTable)Session["tblSurveypin1"]);
            DataRow Drow = NewOtherTable.Rows[e.RowIndex];
            NewOtherTable.Rows.Remove(Drow);
            //[-- tblSurveypin1 contains the selected survey pins dtls --]
            Session["tblSurveypin1"] = (DataTable)NewOtherTable;
            grdSelected.DataSource = NewOtherTable;
            grdSelected.DataBind();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void ddlOtherRights_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddlOtherRights.SelectedIndex!=0)
        {
            con.funSetDropDownList((string)Session["DatabaseName"], ref ddlOtherRightsSub, (string)Session["SchemaName"] + ".m_other_rights_sub", "other_rights_sub_code, other_rights_sub_name", "other_rights_code='" + ddlOtherRights.SelectedValue + "'", "other_rights_sub_name");
       
        }
        else
        {
            ddlOtherRightsSub.DataSource = null;
            ddlOtherRightsSub.DataBind();
        }
    }
    protected void btndeal_Click(object sender, EventArgs e)
    {
        if (txtAdeshNo.Text != "" && txtDate.Text != "" && gdvSurveySearch.Rows.Count != 0)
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
          

            string rows = "";
            int cnt = 1;
            for (int i = 0; i < grdSelected.Rows.Count; i++)
            {
              
               
                    DataRow dr = dt.NewRow();
                    dr["pin"] = ((Label)grdSelected.Rows[i].FindControl("Label1")).Text;
                    dr["pin1"] = ((Label)grdSelected.Rows[i].FindControl("Label2")).Text;
                    dr["pin2"] = ((Label)grdSelected.Rows[i].FindControl("Label3")).Text;
                    dr["pin3"] = ((Label)grdSelected.Rows[i].FindControl("Label4")).Text;
                    dr["pin4"] = ((Label)grdSelected.Rows[i].FindControl("Label5")).Text;
                    dr["pin5"] = ((Label)grdSelected.Rows[i].FindControl("Label6")).Text;
                    dr["pin6"] = ((Label)grdSelected.Rows[i].FindControl("Label7")).Text;
                    dr["pin7"] = ((Label)grdSelected.Rows[i].FindControl("Label8")).Text;
                    dr["pin8"] = ((Label)grdSelected.Rows[i].FindControl("Label9")).Text;

                   
                    dt.Rows.Add(dr);
                    survey1 = ((Label)grdSelected.Rows[i].FindControl("Label1")).Text + "/";
                    for (int j = 2; j <= 9; j++)
                    {
                        if (((Label)grdSelected.Rows[i].FindControl("Label" + j)).Text != "")
                        {
                            survey1 += ((Label)grdSelected.Rows[i].FindControl("Label" + j)).Text + "/";
                        }
                        else
                        {
                            break;
                        }

                    }
                    survey += survey1.TrimEnd('/') + ",";

                  cnt++;

               
            }
            string deal_text_original = "";
            //lblselectedsurvey.Text = ("," + (lblselectedsurvey.Text + survey.TrimEnd(',')) + ",").TrimStart(',');
            survey = survey.TrimEnd(',');
            Session["dt"] = dt.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8");
            string deal_text = "";

            deal_text = "नोदीचा प्रकार : " + Convert.ToString(Session["MutationDetail"]).Split('#')[2] + "\nफेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\nमाहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4];


            deal_text += "\nतहसिलदार कार्यालय " + Convert.ToString(Session["TalukaName"]) + "\n"

              + "आदेश क्र:" + Convert.ToString(txtAdeshNo.Text) + "\n"
                + "दिनांक: " + Convert.ToString(txtDate.Text) + "\n"
            + "आदेश :-"
              + "इतर अधिकारातील नोंद : " + txtOtherRightText.Text + "\n";
            deal_text_original = deal_text + "\n";

            txtdeal.Text = deal_text_original;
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