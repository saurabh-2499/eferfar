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

public partial class pgclose712Opennew712 : System.Web.UI.Page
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
                Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे";

              //  Session["ccode"] = "272500070310840000";

                string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                if (Convert.ToBoolean(imaginary_mut_no_flag))
                {
                    Session["imaginary_mutno"] = "100000";
                }
                else
                {
                    Session["imaginary_mutno"] = "5000000";
                }

                int close712_tokan = tokan();
                lblParshishtDisp.Visible = true;
                lblParshisht.Visible = true;
                lblParshisht.Text = Convert.ToString(close712_tokan);
                int close712_status = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                if (close712_status == 0)
                {
                    btnSavedColseSave.Enabled = false;
                    btnDeclSave.Enabled = false;
                    btnOpen712.Enabled = false;
                    btnSavedOpenSurvey.Enabled = false;
                    btnDeclOpen.Enabled = false;
                }
                else
                {
                    close712_status = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no ='" + close712_tokan + "'", "");
                    if (close712_status == 0)
                    {
                        btnSavedColseSave.Enabled = false;
                        btnDeclSave.Enabled = false;
                        btnOpen712.Enabled = false;
                        btnSavedOpenSurvey.Enabled = false;
                        btnDeclOpen.Enabled = false;
                    }
                    else
                    {
                        close712_status = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and close_decl=true and open_decl= true and trans_no ='" + close712_tokan + "' ", "");
                        if (close712_status > 0)
                        {
                            btnClose712.Enabled = false;
                            btnDeclSave.Enabled = false;
                            btnOpen712.Enabled = false;
                            btnDeclOpen.Enabled = false;
                            string popupScript = "<script language='javascript'>alert('आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा केल्याची माहिती साठवली आहे. यानंतर युजर क्रियशन अज्ञावली मधुन तहसिलदारांची मान्यता घ्यावी.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                        else
                        {
                            close712_status = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and close_decl=true and open_decl= false and trans_no ='" + close712_tokan + "' ", "");
                            if (close712_status > 0)
                            {
                                btnClose712.Enabled = false;
                                btnSavedColseSave.Enabled = true;
                                btnDeclSave.Enabled = false;
                                btnOpen712.Enabled = true;
                                btnSavedOpenSurvey.Enabled = true;
                                btnDeclOpen.Enabled = true;
                                areadispaly();
                            }
                            else
                            {
                                btnSavedColseSave.Enabled = true;
                                btnOpen712.Enabled = false;
                                btnSavedOpenSurvey.Enabled = false;
                                btnDeclOpen.Enabled = false;
                            }
                        }
                    }
                }
                if (rbtnSelectChoise.SelectedValue == "0")
                {
                    pnlCreate.Visible = true;
                    pnlRevertBack.Visible = false;
                }
                else
                {
                    pnlCreate.Visible = false;
                    pnlRevertBack.Visible = true;
                }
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
    protected void btnClose712_Click(object sender, EventArgs e)
    {
        rbtnSelectChoise.Visible = false;

        int close712_tokan = tokan();
        
        int close712_status = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and close_decl=false   and  open_decl=false ", "");
        int close712_cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and trans_no ='" + close712_tokan + "' ", "");
        if (close712_status > 0 || close712_cnt == 0)
        {
            btnClose712.Visible = false;
            btnSavedColseSave.Visible = false;
            btnDeclSave.Visible = false;
            btnOpen712.Visible = false;
            btnSavedOpenSurvey.Visible = false;
            btnDeclOpen.Visible = false;
            lblParshisht.Visible = false;
            lblParshishtDisp.Visible = false;
            btnClose712.Enabled = false;
            btnBacktoOptions1.Visible = true;
            Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
            lblheading_pg.Visible = false;
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOwnerMutNo').style.display = 'block';", true);
            pnlSurveySelection.Visible = true;
            pnlSurveySelection.Visible = true;
            btnSearchSurveyNo.Visible = true;
            lblSurveyDisp.Visible = true;
            txtsurvey.Visible = true;
            lblSurveyCloseOption.Visible = true;
            btnBackToClose712Panel.Visible = false;
        }
        else
        {
            btnDeclSave.Enabled = false;
            btnClose712.Enabled = false;
            btnClose712.Enabled = false;
            btnOpen712.Enabled = true;
            string popupScript = "<script language='javascript'>alert('आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा साठविण्यात आली आहे. यानंतर आदेशातील नवीन पोट हिस्सा तयार करावेत.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void btnOpen712_Click(object sender, EventArgs e)
    {

    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
        try
        {


            lblSurveyCloseDisp.Visible = false;
            lblSurveyClose.Text = string.Empty;
            gdvSurveySearch.Focus();
            txtsurvey.Text = txtsurvey.Text;
            if (txtsurvey.Text != "")
            {
                bindsurve();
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
    protected void BtnCharSurveyNoSearch_Click(object sender, EventArgs e)
    {
        try
        {
            gdvSurveySearch.Focus();
            txtsurvey.Text = txtsurvey.Text;

            if (txtsurvey.Text != "")
            {
                btnSearchSurveyNo.Enabled = true;
                DataSet ds1 = new DataSet();
                gdvSurveySearch.Visible = true;

                pnlSurveySelection.Visible = true;
                ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  (pin  like '%" + txtsurvey.Text + "%' ) and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "' and khata_no ='500001') and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select oldpin as pin ,oldpin1 as pin1  ,oldpin2 as pin2 ,oldpin3 as pin3,oldpin4 as pin4 ,oldpin5 as pin5 ,oldpin6 as pin6,oldpin7 as pin7 ,oldpin8 as pin8 from  " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey where ccode ='" + Convert.ToString(Session["ccode"]) + "') ", "numeric_pin,pin");
                if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
                {
                    int count = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin = '" + txtsurvey.Text + "'", "numeric_pin,pin");
                    if (count == 0)
                    {
                        string popupScript = "<script language='javascript'>alert('गावात हा सर्व्हे क्रमांक उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    count = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  oldpin  = '" + txtsurvey.Text + "'   ", "oldpin");
                    if (count > 0)
                    {
                        string popupScript = "<script language='javascript'>alert('गावातील हा सर्व्हे क्रमांक ७/१२ बंद करण्यासाठी उपलब्ध नाही. हा सर्व्हे क्रमांक यापुर्वीच ७/१२ बंद करण्यासाठी निवडला आहे.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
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
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        btnSearchSurveyNo.Enabled = true;
        btnBacktoOptions1.Visible = true;
    }
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            Session["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
            Session["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            Session["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            Session["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            Session["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            Session["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            Session["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            Session["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            Session["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;
            string pins = Session["pin"] + "/" + Session["pin1"] + "/" + Session["pin2"] + "/" + Session["pin3"] + "/" + Session["pin4"] + "/" + Session["pin5"] + "/" + Session["pin6"] + "/" + Session["pin7"] + "/" + Session["pin8"];
            pins = pins.Trim('/');


            # region[--survey in Ah-1 allready--]

            string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + (string)Session["ccode"] + "'", "");
            string imaginary_mut_no = "100000";
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                imaginary_mut_no = "100000";
            }
            else
            {
                imaginary_mut_no = "5000000";
            }
            int rpt1_flag = 0;
            DataSet f7_area = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area a," + Convert.ToString(Session["SchemaName"]) + ".form7 b", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h", "a.ccode='" + (string)Session["ccode"] + "' and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(Session["pin"]) + "' and a.pin1='" + Convert.ToString(Session["pin1"]) + "' and a.pin2='" + Convert.ToString(Session["pin2"]) + "' and a.pin3='" + Convert.ToString(Session["pin3"]) + "' and a.pin4='" + Convert.ToString(Session["pin4"]) + "' and a.pin5='" + Convert.ToString(Session["pin5"]) + "' and a.pin6='" + Convert.ToString(Session["pin6"]) + "' and a.pin7='" + Convert.ToString(Session["pin7"]) + "' and a.pin8='" + Convert.ToString(Session["pin8"]) + "' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + (string)Session["ccode"] + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
            DataSet f7_khata = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + (string)Session["ccode"] + "' and a.marked<>'Y' and a.pin='" + Convert.ToString(Session["pin"]) + "' and a.pin1='" + Convert.ToString(Session["pin1"]) + "' and a.pin2='" + Convert.ToString(Session["pin2"]) + "' and a.pin3='" + Convert.ToString(Session["pin3"]) + "' and a.pin4='" + Convert.ToString(Session["pin4"]) + "' and a.pin5='" + Convert.ToString(Session["pin5"]) + "' and a.pin6='" + Convert.ToString(Session["pin6"]) + "' and a.pin7='" + Convert.ToString(Session["pin7"]) + "' and a.pin8='" + Convert.ToString(Session["pin8"]) + "' and  mut_no <=" + imaginary_mut_no + " and a.marked<>'Y'  and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + (string)Session["ccode"] + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");

            if (f7_area == null || f7_khata == null || f7_area.Tables[0].Rows.Count == 0 || f7_khata.Tables[0].Rows.Count == 0)
            {

                if (f7_area == null && f7_khata == null)
                {
                    rpt1_flag = 0;
                }
                else if (f7_area != null && f7_khata != null && f7_area.Tables[0].Rows.Count == 0 && f7_khata.Tables[0].Rows.Count == 0)
                {
                    rpt1_flag = 0;
                }
                else
                {
                    rpt1_flag = 1;
                }
            }
            else
            {
                for (int i = 0; i < f7_area.Tables[0].Rows.Count; i++)
                {
                    #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
                    if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
                    {
                        if ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) != Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"])) && ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]))))
                        {
                            rpt1_flag = 1;
                        }
                    }
                    #endregion

                    #region [---CASE 2 : Potkharaba is non zero in form7_khata and non zero in form7_area]
                    if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) != "0.0000")
                    {
                        if ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])))
                        {
                            rpt1_flag = 1;
                        }
                    }
                    #endregion
                }

            }
            if (rpt1_flag == 1)
            {
                Session["rnot_ah1"] = "true";
                gdvSurveySearch.DataSource = null;
                gdvSurveySearch.DataBind();
                string popupScript = "<script language='javascript'>alert('सदर सर्व्हे / गट हा अहवाल - १ मध्ये आहे. आदेशाने अहवाल १ ची दुरुस्ती करणे  ह्या फेरफाराने दुरुस्ती करावी. ');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

        

        #endregion[-----End of survey in Ah-1 allready-----]     
        
        

            #region[---Pending mutation checks---]

            DataTable dt_survey_list = new DataTable();
            this.createTbl(ref dt_survey_list, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", 9);
            DataRow drpins = dt_survey_list.NewRow();
            drpins["pin"] = Convert.ToString(Session["pin"]);
            drpins["pin1"] = Convert.ToString(Session["pin1"]);
            drpins["pin2"] = Convert.ToString(Session["pin2"]);
            drpins["pin3"] = Convert.ToString(Session["pin3"]);
            drpins["pin4"] = Convert.ToString(Session["pin4"]);
            drpins["pin5"] = Convert.ToString(Session["pin5"]);
            drpins["pin6"] = Convert.ToString(Session["pin6"]);
            drpins["pin7"] = Convert.ToString(Session["pin7"]);
            drpins["pin8"] = Convert.ToString(Session["pin8"]);
            dt_survey_list.Rows.Add(drpins);


            string wrongEffects_pending_mutations = obj.funCheckMutationOnSurvey_WithWrongEffects(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]));
            if (wrongEffects_pending_mutations != "0")
            {
                //string popupScript = "<script language='javascript'>alert('सदर सर्व्हे क्रमांकावर मंडळ अधिकारी यांचे मार्फत यापूर्वीचा फेरफार (" + wrongEffects_pending_mutations + ") योग्यरित्या प्रमाणित न झाल्याचा शेरा नमूद असल्यामुळे या सर्व्हे क्रमांकावर फेरफार तो पर्यंत घेता येणार नाही जोपर्यंत या सर्व्हे क्रमांकावर ग्राम महसूल अधिकारी यांचे द्वारा दुरुस्तीची कारवाई केली जात नाही. दुरुस्तीची कारवाई पूर्ण झाले नंतर सदर सर्व्हे क्रमांक फेरफार घेण्यासाठी उपलब्ध होईल याची कृपया नोंद घ्यावी.');</script>";
                //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);


                string popupScript = "alert('सदर सर्व्हे क्रमांकावर मंडळ अधिकारी यांचे मार्फत यापूर्वीचा फेरफार (" + wrongEffects_pending_mutations + ") योग्यरित्या प्रमाणित न झाल्याचा शेरा नमूद असल्यामुळे या सर्व्हे क्रमांकावर फेरफार तो पर्यंत घेता येणार नाही जोपर्यंत या सर्व्हे क्रमांकावर ग्राम महसूल अधिकारी यांचे द्वारा दुरुस्तीची कारवाई केली जात नाही. दुरुस्तीची कारवाई पूर्ण झाले नंतर सदर सर्व्हे क्रमांक फेरफार घेण्यासाठी उपलब्ध होईल याची कृपया नोंद घ्यावी.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                return;
            }
            string ODU_pending_mutations = obj.funCheckMutationOnSurvey_ODU(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            if (ODU_pending_mutations != "0")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + ODU_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                return;
            }
            //string Edit_pending_mutations = obj.funCheckMutationOnSurvey_Edit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            //if (Edit_pending_mutations != "0")
            //{
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + Edit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
            //    return;
            //}


            string _155_pending_mutations = obj.funCheckMutationOnSurvey_155(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"], "118");
            if (_155_pending_mutations != "0")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + _155_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + Edit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true); 
                return;
            } 
            string ReEdit_pending_mutations = obj.funCheckMutationOnSurvey_ReEdit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            if (ReEdit_pending_mutations != "0")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + ReEdit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                return;
            }
            string pending_mutations = obj.funCheckMutationOnSurvey(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
           //// string restricted_types = obj.funCheckSurveyType(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            if (pending_mutations.Contains("X"))
            {
                int x = 0;
                if (x == 0)
                {
                    string mutation_list = "";
                    string[] arr;
                    arr = new string[pending_mutations.Split('#').Length];
                    arr = pending_mutations.Split('#');

                    for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                    {
                        mutation_list += arr[i];
                    }
                    mutation_list.TrimEnd(',');
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                    return;
                }
            }
            else if (pending_mutations.Contains("W"))
            {
                string mutation_list = "";
                string[] arr;
                arr = new string[pending_mutations.Split('#').Length];

                arr = pending_mutations.Split('#');
                for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                {
                    mutation_list += arr[i]; ;
                }
                mutation_list.TrimEnd(',');
                pending_mutations = pending_mutations.TrimEnd('W');
                pending_mutations = pending_mutations.TrimEnd('#');
                pending_mutations = pending_mutations.TrimEnd(',');
                if (Convert.ToInt32(Session["sub_mut_type"]) == 2 || Convert.ToInt32(Session["sub_mut_type"]) == 3 || Convert.ToInt32(Session["sub_mut_type"]) == 4 || Convert.ToInt32(Session["sub_mut_type"]) == 5 || Convert.ToInt32(Session["sub_mut_type"]) == 7 || Convert.ToInt32(Session["sub_mut_type"]) == 10 || Convert.ToInt32(Session["sub_mut_type"]) == 11 || Convert.ToInt32(Session["sub_mut_type"]) == 15 || Convert.ToInt32(Session["sub_mut_type"]) == 16 || Convert.ToInt32(Session["sub_mut_type"]) == 18 || Convert.ToInt32(Session["sub_mut_type"]) == 19 || Convert.ToInt32(Session["sub_mut_type"]) == 21 || Convert.ToInt32(Session["sub_mut_type"]) == 22 || Convert.ToInt32(Session["sub_mut_type"]) == 24 || Convert.ToInt32(Session["sub_mut_type"]) == 25 || Convert.ToInt32(Session["sub_mut_type"]) == 28 || Convert.ToInt32(Session["sub_mut_type"]) == 30 || Convert.ToInt32(Session["sub_mut_type"]) == 32 || Convert.ToInt32(Session["sub_mut_type"]) == 33 || Convert.ToInt32(Session["sub_mut_type"]) == 34 || Convert.ToInt32(Session["sub_mut_type"]) == 35 || Convert.ToInt32(Session["sub_mut_type"]) == 36 || Convert.ToInt32(Session["sub_mut_type"]) == 37 || Convert.ToInt32(Session["sub_mut_type"]) == 39)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                    return;
                }

                if (Convert.ToInt32(Session["sub_mut_type"]) == 6 || Convert.ToInt32(Session["sub_mut_type"]) == 29)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                }
                if (Convert.ToInt32(Session["sub_mut_type"]) == 1 || Convert.ToInt32(Session["sub_mut_type"]) == 12 || Convert.ToInt32(Session["sub_mut_type"]) == 13 || Convert.ToInt32(Session["sub_mut_type"]) == 31)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे  खरेदी, बक्षीसपत्राने / देणगीने , वाटपाने / वाटणीपत्राने ,आदलाबदलीने या फेरफारा प्रकाराची नवीन नोंद सामान्य फेरफार प्रकारातुन घेता येणार नाही. सदर सर्वे क्रमांकावर या फेरफारा प्रकाराची नवीन नोंद स्टँडर्ड  टेम्पलट मधुन घेता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
                else if (Convert.ToInt32(Session["sub_mut_type"]) != 2 && Convert.ToInt32(Session["sub_mut_type"]) != 3 && Convert.ToInt32(Session["sub_mut_type"]) != 4 && Convert.ToInt32(Session["sub_mut_type"]) != 5 && Convert.ToInt32(Session["sub_mut_type"]) != 6 && Convert.ToInt32(Session["sub_mut_type"]) != 7 && Convert.ToInt32(Session["sub_mut_type"]) != 10 && Convert.ToInt32(Session["sub_mut_type"]) != 11 && Convert.ToInt32(Session["sub_mut_type"]) != 15 && Convert.ToInt32(Session["sub_mut_type"]) != 16 && Convert.ToInt32(Session["sub_mut_type"]) != 18 && Convert.ToInt32(Session["sub_mut_type"]) != 19 && Convert.ToInt32(Session["sub_mut_type"]) != 21 && Convert.ToInt32(Session["sub_mut_type"]) != 22 && Convert.ToInt32(Session["sub_mut_type"]) != 24 && Convert.ToInt32(Session["sub_mut_type"]) != 25 && Convert.ToInt32(Session["sub_mut_type"]) != 28 && Convert.ToInt32(Session["sub_mut_type"]) != 29 && Convert.ToInt32(Session["sub_mut_type"]) != 30 && Convert.ToInt32(Session["sub_mut_type"]) != 32 && Convert.ToInt32(Session["sub_mut_type"]) != 33 && Convert.ToInt32(Session["sub_mut_type"]) != 34 && Convert.ToInt32(Session["sub_mut_type"]) != 35 && Convert.ToInt32(Session["sub_mut_type"]) != 36 && Convert.ToInt32(Session["sub_mut_type"]) != 37 && Convert.ToInt32(Session["sub_mut_type"]) != 39)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                    return;
                }

            }
            else if (pending_mutations != "0")
            {
                if (Convert.ToString(Session["sub_mut_type"]) != string.Empty && Convert.ToInt32(Session["sub_mut_type"]) != 2 && Convert.ToInt32(Session["sub_mut_type"]) != 3 && Convert.ToInt32(Session["sub_mut_type"]) != 4 && Convert.ToInt32(Session["sub_mut_type"]) != 7 && Convert.ToInt32(Session["sub_mut_type"]) != 16 && Convert.ToInt32(Session["sub_mut_type"]) != 21 && Convert.ToInt32(Session["sub_mut_type"]) != 22 && Convert.ToInt32(Session["sub_mut_type"]) != 24 && Convert.ToInt32(Session["sub_mut_type"]) != 30 && Convert.ToInt32(Session["sub_mut_type"]) != 35 && Convert.ToInt32(Session["sub_mut_type"]) != 36 && Convert.ToInt32(Session["sub_mut_type"]) != 37 && Convert.ToInt32(Session["sub_mut_type"]) != 39)
                {
                    if (Convert.ToInt32(Session["sub_mut_type"]) == 8 || Convert.ToInt32(Session["sub_mut_type"]) == 1 || Convert.ToInt32(Session["sub_mut_type"]) == 2 || Convert.ToInt32(Session["sub_mut_type"]) == 3 || Convert.ToInt32(Session["sub_mut_type"]) == 4 || Convert.ToInt32(Session["sub_mut_type"]) == 5 || Convert.ToInt32(Session["sub_mut_type"]) == 9 || Convert.ToInt32(Session["sub_mut_type"]) == 10 || Convert.ToInt32(Session["sub_mut_type"]) == 11 || Convert.ToInt32(Session["sub_mut_type"]) == 12 || Convert.ToInt32(Session["sub_mut_type"]) == 13 || Convert.ToInt32(Session["sub_mut_type"]) == 14 || Convert.ToInt32(Session["sub_mut_type"]) == 15 || Convert.ToInt32(Session["sub_mut_type"]) == 31 || Convert.ToInt32(Session["sub_mut_type"]) == 32)
                    {
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                        return;
                    }
                    else if (Convert.ToInt32(Session["sub_mut_type"]) == 6 || Convert.ToInt32(Session["sub_mut_type"]) == 102 || Convert.ToInt32(Session["sub_mut_type"]) == 29)
                    {
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                        return;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                        return;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व  योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                    return;
                }
            }

            ////if (restricted_types == "GovernmentLand")
            ////{
            ////    //btnArea.Visible = true;
            ////    //btnArea.Enabled = false;
            ////    //btnOwner.Visible = true;
            ////    //btnOwner.Enabled = false;

            ////    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.');", true);
            ////    return;
            ////}












            #endregion[---Pending mutation checks ---]



            lblSurveyCloseDisp.Visible = true;
            lblSurveyClose.Visible = true;
            lblSurveyClose.Text = pins;


            gdvSurveySearch.Visible = false;

            txtsurvey.Visible = false;
            btnSearchSurveyNo.Visible = false;

            txtsurvey.Enabled = false;
            btnSearchSurveyNo.Enabled = false;
            btnBacktoOptions1.Visible = false;

            string CloseTenure = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".Form7 f ," + (string)Session["SchemaName"] + ".m_tenure m", "m.tenure_name ||'#'|| m.tenure_code", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.pin='" + Convert.ToString(Session["pin"]) + "' and f.pin1='" + Convert.ToString(Session["pin1"]) + "'  and f.pin2='" + Convert.ToString(Session["pin2"]) + "' and f.pin3='" + Convert.ToString(Session["pin3"]) + "' and f.pin4='" + Convert.ToString(Session["pin4"]) + "' and f.pin5='" + Convert.ToString(Session["pin5"]) + "' and f.pin6='" + Convert.ToString(Session["pin6"]) + "' and f.pin7='" + Convert.ToString(Session["pin7"]) + "' and f.pin8='" + Convert.ToString(Session["pin8"]) + "' and f.tenure_code=m.tenure_code", "");
            Session["CloseTenurecode"] = CloseTenure.Split('#')[1];
            string CloseUnit = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".Form7 f", "(Case WHEN khand_no = '2' then 'आर.चौ.मी' else 'हे.आर.चौ.मी' end)", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.pin='" + Convert.ToString(Session["pin"]) + "' and f.pin1='" + Convert.ToString(Session["pin1"]) + "'  and f.pin2='" + Convert.ToString(Session["pin2"]) + "' and f.pin3='" + Convert.ToString(Session["pin3"]) + "' and f.pin4='" + Convert.ToString(Session["pin4"]) + "' and f.pin5='" + Convert.ToString(Session["pin5"]) + "' and f.pin6='" + Convert.ToString(Session["pin6"]) + "' and f.pin7='" + Convert.ToString(Session["pin7"]) + "' and f.pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
            int CloseUnitCode = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".Form7 f", "(Case WHEN khand_no = '2' then khand_no else '1' end)", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.pin='" + Convert.ToString(Session["pin"]) + "' and f.pin1='" + Convert.ToString(Session["pin1"]) + "'  and f.pin2='" + Convert.ToString(Session["pin2"]) + "' and f.pin3='" + Convert.ToString(Session["pin3"]) + "' and f.pin4='" + Convert.ToString(Session["pin4"]) + "' and f.pin5='" + Convert.ToString(Session["pin5"]) + "' and f.pin6='" + Convert.ToString(Session["pin6"]) + "' and f.pin7='" + Convert.ToString(Session["pin7"]) + "' and f.pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
            Session["CloseUnitCode"] = CloseUnitCode;
            string CloseAreaType = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".Form7_area f", "(Case WHEN na_area_h > '0' then 'एन. ए. क्षेत्र' else 'लागवडी योग्य क्षेत्र' end)", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.pin='" + Convert.ToString(Session["pin"]) + "' and f.pin1='" + Convert.ToString(Session["pin1"]) + "'  and f.pin2='" + Convert.ToString(Session["pin2"]) + "' and f.pin3='" + Convert.ToString(Session["pin3"]) + "' and f.pin4='" + Convert.ToString(Session["pin4"]) + "' and f.pin5='" + Convert.ToString(Session["pin5"]) + "' and f.pin6='" + Convert.ToString(Session["pin6"]) + "' and f.pin7='" + Convert.ToString(Session["pin7"]) + "' and f.pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
            string CloseArea = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".Form7_area f", "(Case WHEN na_area_h > '0' then na_area_h else net_culti_area_h  end)", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.pin='" + Convert.ToString(Session["pin"]) + "' and f.pin1='" + Convert.ToString(Session["pin1"]) + "'  and f.pin2='" + Convert.ToString(Session["pin2"]) + "' and f.pin3='" + Convert.ToString(Session["pin3"]) + "' and f.pin4='" + Convert.ToString(Session["pin4"]) + "' and f.pin5='" + Convert.ToString(Session["pin5"]) + "' and f.pin6='" + Convert.ToString(Session["pin6"]) + "' and f.pin7='" + Convert.ToString(Session["pin7"]) + "' and f.pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
            string CloseAssessment = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".Form7_area f", "(Case WHEN na_area_h > '0' then na_assessment else assessment  end)", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.pin='" + Convert.ToString(Session["pin"]) + "' and f.pin1='" + Convert.ToString(Session["pin1"]) + "'  and f.pin2='" + Convert.ToString(Session["pin2"]) + "' and f.pin3='" + Convert.ToString(Session["pin3"]) + "' and f.pin4='" + Convert.ToString(Session["pin4"]) + "' and f.pin5='" + Convert.ToString(Session["pin5"]) + "' and f.pin6='" + Convert.ToString(Session["pin6"]) + "' and f.pin7='" + Convert.ToString(Session["pin7"]) + "' and f.pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
            string ClosePotkharabaArea = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".Form7_area f", "potkharaba_a_h + potkharaba_b_h", "f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.pin='" + Convert.ToString(Session["pin"]) + "' and f.pin1='" + Convert.ToString(Session["pin1"]) + "'  and f.pin2='" + Convert.ToString(Session["pin2"]) + "' and f.pin3='" + Convert.ToString(Session["pin3"]) + "' and f.pin4='" + Convert.ToString(Session["pin4"]) + "' and f.pin5='" + Convert.ToString(Session["pin5"]) + "' and f.pin6='" + Convert.ToString(Session["pin6"]) + "' and f.pin7='" + Convert.ToString(Session["pin7"]) + "' and f.pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
            

            int close712_tokan = tokan();
            lblParshishtNoDisp.Visible = true;
            lblParshishtNo.Visible = true;
            lblParshishtNo.Text = Convert.ToString(close712_tokan);
            lblSurveyDisp.Visible = false;
            btnClose712.Visible = false;
            btnOpen712.Visible = false;

            lblTenureCloseDisp.Visible = true;
            lblTenureClose.Visible = true;
            lblUnitCloseDisp.Visible = true;
            lblUnitClose.Visible = true;
            lblAreaTypeCloseDisp.Visible = true;
            lblAreaTypeClose.Visible = true;
            lblCultiAreaCloseDisp.Visible = true;
            lblCultiAreaClose.Visible = true;
            lblCultiAssesmentCloseDisp.Visible = true;
            lblCultiAssesmentClose.Visible = true;
            lblPotkharabaCloseDisp.Visible = true;
            lblPotkharabaClose.Visible = true;


            lblTenureClose.Text = CloseTenure.Split('#')[0];
            lblUnitClose.Text = CloseUnit;
            lblCultiAreaClose.Text = CloseArea;
            lblCultiAssesmentClose.Text = CloseAssessment;
            lblAreaTypeClose.Text = CloseAreaType;
            lblPotkharabaClose.Text = ClosePotkharabaArea;


            Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
            lblheading_pg.Visible = false;

            btnSaveClose712.Visible = true;

            btnBacktoOptions.Visible = true;

            txtsurvey.Text = string.Empty;
            gdvSurveySearch.DataSource = null;
            gdvSurveySearch.DataBind();

            btnSaveClose712.Visible = true;
            btnSaveClose712.Enabled = true;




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

    public void bindsurve()
    {
        try
        {
            DataSet ds1 = new DataSet();
            gdvSurveySearch.Visible = true;
            pnlSurveySelection.Visible = true;
            ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + txtsurvey.Text + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "' and khata_no ='500001')  and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (  select oldpin as pin ,oldpin1 as pin1  ,oldpin2 as pin2 ,oldpin3 as pin3,oldpin4 as pin4 ,oldpin5 as pin5 ,oldpin6 as pin6,oldpin7 as pin7 ,oldpin8 as pin8 from  " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey where ccode ='" + Convert.ToString(Session["ccode"]) + "') ", "");
            if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
            {
                int count = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin  = '" + txtsurvey.Text + "' ", "");
                if (count == 0)
                {
                    string popupScript = "<script language='javascript'>alert('गावात हा सर्व्हे क्रमांक उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
                count = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and oldpin like '" + txtsurvey.Text + "'", "");
                if (count > 0)
                {
                    string popupScript = "<script language='javascript'>alert('गावातील हा सर्व्हे क्रमांक ७/१२ बंद करण्यासाठी उपलब्ध नाही. हा सर्व्हे क्रमांक यापुर्वीच ७/१२ बंद करण्यासाठी निवडलेला आहे.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
                count = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin  = '" + txtsurvey.Text + "' and  pin ='" + txtsurvey.Text + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "' and khata_no ='500001') ", "");
                if (count > 0)
                {
                    string popupScript = "<script language='javascript'>alert('गावातील निवडलेला सदर सर्व्हे क्रमांक हा बंद आहे.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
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
    protected void btnSaveClose712_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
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
                            try
                            {
                                
                                int close712_tokan = tokan();

                                if (Convert.ToString(lblAreaTypeClose.Text) == "लागवडी योग्य क्षेत्र")
                                {
                                    con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,oldtenure_code,oldtenure,oldunit_code,oldunit,oldculti_area,oldassessment, potkharaba,oldarea_type_code,oldarea_type,trans_no, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + lblSurveyClose.Text + "'," + Convert.ToInt32(Session["CloseTenurecode"]) + ",'" + lblTenureClose.Text + "'," + Convert.ToInt32(Session["CloseUnitCode"]) + ",'" + lblUnitClose.Text + "','" + lblCultiAreaClose.Text + "' , '" + lblCultiAssesmentClose.Text + "','" + lblPotkharabaClose.Text + "','1' , '" + lblAreaTypeClose.Text + "' , '" + close712_tokan + "','" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }
                                else
                                {
                                    con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,oldtenure_code,oldtenure,oldunit_code,oldunit,oldna_area_h, oldna_assessment,oldarea_type_code,oldarea_type,trans_no, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + lblSurveyClose.Text + "'," + Convert.ToInt32(Session["CloseTenurecode"]) + ",'" + lblTenureClose.Text + "'," + Convert.ToInt32(Session["CloseUnitCode"]) + ",'" + lblUnitClose.Text + "','" + lblCultiAreaClose.Text + "' , '" + lblCultiAssesmentClose.Text + "','2', '" + lblAreaTypeClose.Text + "' ,'" + close712_tokan + "','" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }

                                con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_type,mut_name,time", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "',118,'आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे',now()", Convert.ToString(Session["UserName"]), ref dbCommand);

                                dbTransaction.Commit();
                                btnSavedColseSave.Enabled = true;
                                btnDeclSave.Enabled = true;
                                string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे. ७/१२ बंद करण्यासाठी पुढील सर्व्हे क्रमांक निवडता येईल याची नोंद घ्यावी.');</script>";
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

            btnSaveClose712.Enabled = false;
            btnBacktoOptions.Visible = true;
            btnBacktoOptions1.Visible = true;
            lblSurveyDisp.Visible = true;
            lblTenureCloseDisp.Visible = false;
            lblTenureClose.Visible = false;
            lblUnitCloseDisp.Visible = false;
            lblUnitClose.Visible = false;
            lblAreaTypeCloseDisp.Visible = false;
            lblAreaTypeClose.Visible = false;
            lblCultiAreaCloseDisp.Visible = false;
            lblCultiAreaClose.Visible = false;
            lblCultiAssesmentCloseDisp.Visible = false;
            lblCultiAssesmentClose.Visible = false;
            lblPotkharabaCloseDisp.Visible = false;
            lblPotkharabaClose.Visible = false;
            lblTenureClose.Text = string.Empty;
            lblUnitClose.Text = string.Empty;
            lblCultiAreaClose.Text = string.Empty;
            lblCultiAssesmentClose.Text = string.Empty;
            lblAreaTypeClose.Text = string.Empty;
            lblPotkharabaClose.Text = string.Empty;
            Session["pin"] = string.Empty;
            Session["pin1"] = string.Empty;
            Session["pin2"] = string.Empty;
            Session["pin3"] = string.Empty;
            Session["pin4"] = string.Empty;
            Session["pin5"] = string.Empty;
            Session["pin6"] = string.Empty;
            Session["pin7"] = string.Empty;
            Session["pin8"] = string.Empty;
            Session["CloseTenurecode"] = string.Empty;
            Session["CloseUnitCode"] = string.Empty;
            Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
            lblheading_pg.Visible = false;
            btnSaveClose712.Visible = false;
            btnBacktoOptions.Visible = false;
            pnlSurveySelection.Visible = true;
            lblSurveyCloseDisp.Visible = false;
            lblSurveyClose.Visible = false;
            lblSurveyClose.Text = string.Empty;
            gdvSurveySearch.Visible = true;
            txtsurvey.Visible = true;
            btnSearchSurveyNo.Visible = true;
            txtsurvey.Enabled = true;
            btnSearchSurveyNo.Enabled = true;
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


    protected void btnClose712NextSurvey_Click(object sender, EventArgs e)
    {

    }
    protected void btnBacktoOptions_Click(object sender, EventArgs e)
    {
        lblSurveyDisp.Visible = true;

        lblParshishtNoDisp.Visible = false;
        lblParshishtNo.Visible = false;


        lblTenureCloseDisp.Visible = false;
        lblTenureClose.Visible = false;
        lblUnitCloseDisp.Visible = false;
        lblUnitClose.Visible = false;
        lblAreaTypeCloseDisp.Visible = false;
        lblAreaTypeClose.Visible = false;
        lblCultiAreaCloseDisp.Visible = false;
        lblCultiAreaClose.Visible = false;
        lblCultiAssesmentCloseDisp.Visible = false;
        lblCultiAssesmentClose.Visible = false;
        lblPotkharabaCloseDisp.Visible = false;
        lblPotkharabaClose.Visible = false;


        lblTenureClose.Text = string.Empty;
        lblUnitClose.Text = string.Empty;
        lblCultiAreaClose.Text = string.Empty;
        lblCultiAssesmentClose.Text = string.Empty;
        lblAreaTypeClose.Text = string.Empty;
        lblPotkharabaClose.Text = string.Empty;

        Session["pin"] = string.Empty;
        Session["pin1"] = string.Empty;
        Session["pin2"] = string.Empty;
        Session["pin3"] = string.Empty;
        Session["pin4"] = string.Empty;
        Session["pin5"] = string.Empty;
        Session["pin6"] = string.Empty;
        Session["pin7"] = string.Empty;
        Session["pin8"] = string.Empty;

        Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
        lblheading_pg.Visible = true;
        btnSaveClose712.Visible = false;
        btnBacktoOptions.Visible = false;

        btnClose712.Enabled = true;
        btnClose712.Visible = true;
        btnOpen712.Visible = true;
        pnlSurveySelection.Visible = false;
        pnlOptions.Visible = true;

        lblSurveyCloseDisp.Visible = false;
        lblSurveyClose.Visible = false;
        lblSurveyClose.Text = string.Empty;

        gdvSurveySearch.Visible = true;

        txtsurvey.Visible = true;
        btnSearchSurveyNo.Visible = true;
        // BtnCharSurveyNoSearch.Visible = true;

        txtsurvey.Enabled = true;
        btnSearchSurveyNo.Enabled = true;

        rbtnSelectChoise.Visible = true;

        // BtnCharSurveyNoSearch.Enabled = true;
    }
    protected void gdvClosesurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            //foreach (GridViewRow gvr in gdvClosesurvey.Rows)
            //{
            //    CheckBox chkSelect = (CheckBox)gvr.FindControl("chkSelect");
            //    Label lblSurvey_no = (Label)gvr.FindControl("lblKhataNo");
            //    if (chkSelect.Checked == true)
            //    {

            //        DataRow[] dr = ((DataTable)Session["dt"]).Select("survey = '" + Convert.ToString(lblSurvey_no.Text) + "'");
            //        foreach (DataRow drnew in dr)
            //        {
            //            drnew["is_khata_selected"] = "Y";
            //        }

            //    }
            //    else
            //    {
            //        DataRow[] dr = ((DataTable)Session["dt"]).Select("survey = '" + Convert.ToString(lblSurvey_no.Text) + "'");
            //        foreach (DataRow drnew in dr)
            //        {
            //            drnew["is_khata_selected"] = "";
            //        }
            //    }
            //    ((DataTable)Session["dt"]).AcceptChanges();
            //}

            gdvClosesurvey.PageIndex = e.NewPageIndex;
            //dgvVillageSelection.DataSource = ((DataSet)Session["ds"]).Tables[0];
            // dgvVillageSelection.DataBind();


            this.BindGrid(((DataTable)Session["ClosedSurveySaved"]), gdvClosesurvey, e.NewPageIndex);


        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnOpen712_Click1(object sender, EventArgs e)
    {
        try
        {
            rbtnSelectChoise.Visible = false;
            int close712_status = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and close_decl=true   and  open_decl=false ", "");
            if (close712_status > 0)
            {

                txtNewSurvey.Text = string.Empty;
                txtNewSurvey.Enabled = true;
                btnClose712.Visible = false;
                btnSavedColseSave.Visible = false;
                btnDeclSave.Visible = false;
                btnOpen712.Visible = false;
                btnSavedOpenSurvey.Visible = false;
                btnDeclOpen.Visible = false;
                lblParshishtDisp.Visible = false;
                lblParshisht.Visible = false;

                btnBackNewSurvey.Visible = true;
                btnBackNewSurvey.Enabled = true;
                lblNewSurveyOpen.Visible = true;
                lblNewSurveyParshisht.Visible = true;
                lblNewSurveyParshishtDisp.Visible = true;

                Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
                lblheading_pg.Visible = false;

                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_NewSurvey').style.display = 'block';", true);
                panelNewSurvey.Visible = true;
                areadispaly();
            }
            else
            {
                btnOpen712.Visible = false;
                btnSavedOpenSurvey.Visible = false;
                btnDeclOpen.Visible = false;
                string popupScript = "<script language='javascript'>alert('आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा करणे आवश्यक आहे. यानंतर आदेशातील नवीन पोट हिस्सा तयार करावेत.');</script>";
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
    protected void btnSavedColse712_Click(object sender, EventArgs e)
    {
        btnSearchSurveyNo.Visible = false;
        btnBacktoOptions1.Visible = false;
        lblSurveyDisp.Visible = false;
        txtsurvey.Visible = false;
        lblSurveyCloseOption.Visible = false;
        btnBackToClose712Panel.Visible = true;
        lblParshishtNo.Visible = false;
        lblParshishtNoDisp.Visible = false;
        int close712_tokan = tokan();
        DataTable dt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", " distinct oldpin, oldpin1, oldpin2, oldpin3,oldpin4, oldpin5, oldpin6, oldpin7, oldpin8, oldsurvey, oldtenure, oldunit, oldculti_area, oldassessment, potkharaba, oldna_area_h,oldna_assessment,oldarea_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and trans_no='" + close712_tokan + "' and   open_decl=false and  open_decl=false and mut_no =0", "");
        if (dt != null && dt.Rows.Count > 0)
        {
            gdvClosesurvey.DataSource = dt.DefaultView;
            gdvClosesurvey.DataBind();
            pnlgdvSavedClosesurvey.Visible = true;
            lblSavedclose712Disp.Visible = true;
        }
        lblSaved712TransNoDisp.Visible = true;
        lblSaved712TransNo.Visible = true;
        lblSaved712TransNo.Text = Convert.ToString(close712_tokan);
        Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
        lblheading_pg.Visible = false;
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_pnlgdvClosesurvey').style.display = 'block';", true);
        pnlgdvSavedClosesurvey.Visible = true;
    }
    protected void btnBackToClose712Panel_Click(object sender, EventArgs e)
    {
        btnBackToClose712Panel.Visible = false;
        btnClose712.Visible = true;
        btnSavedColseSave.Visible = true;
        btnDeclSave.Visible = true;
        btnOpen712.Visible = true;
        btnSavedOpenSurvey.Visible = true;
        btnDeclOpen.Visible = true;
        btnBackToClose712Panel.Visible = false;
        pnlgdvSavedClosesurvey.Visible = false;
        gdvClosesurvey.DataSource = null;
        gdvClosesurvey.DataBind();
        btnBacktoOptions1.Visible = true;
        pnlOptions.Visible = true;

        rbtnSelectChoise.Visible = true;
    }
    protected void btnBacktoOptions1_Click(object sender, EventArgs e)
    {
        lblSurveyDisp.Visible = true;
        lblParshishtNoDisp.Visible = false;
        lblParshishtNo.Visible = false;
        lblTenureCloseDisp.Visible = false;
        lblTenureClose.Visible = false;
        lblUnitCloseDisp.Visible = false;
        lblUnitClose.Visible = false;
        lblAreaTypeCloseDisp.Visible = false;
        lblAreaTypeClose.Visible = false;
        lblCultiAreaCloseDisp.Visible = false;
        lblCultiAreaClose.Visible = false;
        lblCultiAssesmentCloseDisp.Visible = false;
        lblCultiAssesmentClose.Visible = false;
        lblPotkharabaCloseDisp.Visible = false;
        lblPotkharabaClose.Visible = false;
        lblTenureClose.Text = string.Empty;
        lblUnitClose.Text = string.Empty;
        lblCultiAreaClose.Text = string.Empty;
        lblCultiAssesmentClose.Text = string.Empty;
        lblAreaTypeClose.Text = string.Empty;
        lblPotkharabaClose.Text = string.Empty;
        Session["pin"] = string.Empty;
        Session["pin1"] = string.Empty;
        Session["pin2"] = string.Empty;
        Session["pin3"] = string.Empty;
        Session["pin4"] = string.Empty;
        Session["pin5"] = string.Empty;
        Session["pin6"] = string.Empty;
        Session["pin7"] = string.Empty;
        Session["pin8"] = string.Empty;
        Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
        lblheading_pg.Visible = true;
        btnSaveClose712.Visible = false;
        btnBacktoOptions.Visible = false;
        btnClose712.Enabled = true;
        btnClose712.Visible = true;
        btnSavedColseSave.Visible = true;
        btnDeclSave.Visible = true;
        btnOpen712.Visible = true;
        btnSavedOpenSurvey.Visible = true;
        btnDeclOpen.Visible = true;
        lblParshisht.Visible = true;
        lblParshishtDisp.Visible = true;
        pnlSurveySelection.Visible = false;
        pnlOptions.Visible = true;
        lblSurveyCloseDisp.Visible = false;
        lblSurveyClose.Visible = false;
        lblSurveyClose.Text = string.Empty;
        gdvSurveySearch.Visible = true;
        txtsurvey.Visible = true;
        btnSearchSurveyNo.Visible = true;
        txtsurvey.Enabled = true;
        btnSearchSurveyNo.Enabled = true;
    }
    protected void btnDeclClose712_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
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
                            try
                            {
                                int close712_tokan = tokan();
                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "close_decl= true ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no ='" + close712_tokan + "'  and close_decl= false and  open_decl=false ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                dbTransaction.Commit();
                                btnSearchSurveyNo.Enabled = false;
                                txtsurvey.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा साठविण्यात आली आहे. यानंतर आदेशातील नवीन पोट हिस्सा तयार करावेत.');</script>";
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
    protected void btnDeclSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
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
                            try
                            {

                                rbtnSelectChoise.Visible = false;
                                int close712_tokan = tokan();



                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "close_decl= true ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no ='" + close712_tokan + "'  and close_decl= false and  open_decl=false ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                dbTransaction.Commit();
                                btnClose712.Enabled = false;
                                btnDeclSave.Enabled = false;
                                btnSavedColseSave.Enabled = true;
                                btnOpen712.Enabled = true;
                                btnDeclOpen.Enabled = true;
                                btnSavedOpenSurvey.Enabled = true;
                                string popupScript = "<script language='javascript'>alert('आदेशातील सर्व सर्व्हे क्रमांक बंद करण्यासाठी साठविल्याची घोषणा साठविण्यात आली आहे. यानंतर आदेशातील नवीन पोट हिस्सा तयार करावेत.');</script>";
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
    protected void btnSavedColseSave_Click(object sender, EventArgs e)
    {
        rbtnSelectChoise.Visible = false;
        rbtnSelectChoise.Visible = false;
        btnClose712.Visible = false;
        btnSaveClose712.Visible = false;
        btnSavedColseSave.Visible = false;
        btnDeclSave.Visible = false;
        btnOpen712.Visible = false;
        btnSavedOpenSurvey.Visible = false;
        btnDeclOpen.Visible = false;
        lblParshisht.Visible = false;
        lblParshishtDisp.Visible = false;
        btnSearchSurveyNo.Visible = false;
        btnBacktoOptions1.Visible = false;
        lblSurveyDisp.Visible = false;
        txtsurvey.Visible = false;
        lblSurveyCloseOption.Visible = false;
        btnBackToClose712Panel.Visible = true;
        lblParshishtNo.Visible = false;
        lblParshishtNoDisp.Visible = false;

        int close712_tokan = tokan();

        int close712_decl = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  close_decl=true and  trans_no = '" + close712_tokan + "' ", "");
        if (close712_decl > 0)
        {
            gdvClosesurvey.Columns[9].Visible = false;
        }
        else
        {
            gdvClosesurvey.Columns[9].Visible = true;
        }
        closeSurveySaved();
        lblSaved712TransNoDisp.Visible = true;
        lblSaved712TransNo.Visible = true;
        lblSaved712TransNo.Text = Convert.ToString(close712_tokan);
        Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
        lblheading_pg.Visible = false;
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_pnlgdvClosesurvey').style.display = 'block';", true);
        pnlgdvSavedClosesurvey.Visible = true;
    }
    protected void btnSavedOpenSurvey_Click(object sender, EventArgs e)
    {
        rbtnSelectChoise.Visible = false;
        btnClose712.Visible = false;
        btnSaveClose712.Visible = false;
        btnSavedColseSave.Visible = false;
        btnDeclSave.Visible = false;
        btnOpen712.Visible = false;
        btnSavedOpenSurvey.Visible = false;
        btnDeclOpen.Visible = false;
        lblParshisht.Visible = false;
        lblParshishtDisp.Visible = false;

        btnSearchSurveyNo.Visible = false;
        btnBacktoOptions1.Visible = false;
        lblSurveyDisp.Visible = false;
        txtsurvey.Visible = false;
        lblSurveyCloseOption.Visible = false;
        btnBackToClose712Panel.Visible = true;
        lblParshishtNo.Visible = false;
        lblParshishtNoDisp.Visible = false;
        int close712_tokan = tokan();
        int open712_decl = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no='" + close712_tokan + "'  and  open_decl=true  ", "");
        if (open712_decl > 0)
        {
            gdvNewSurveySaved.Columns[9].Visible = false;
        }
        else
        {
            gdvNewSurveySaved.Columns[9].Visible = true;
        }

        openSurveySaved();
        lblParshishtOpenDisp.Visible = true;
        lblParshishtOpen.Visible = true;
        lblParshishtOpen.Text = Convert.ToString(close712_tokan);
        Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
        lblheading_pg.Visible = false;
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_pnlgdvOpensurvey').style.display = 'block';", true);
        pnlgdvOpensurvey.Visible = true;
    }
    protected void btnGo_Click(object sender, EventArgs e)
    {
        if (txtNewSurvey.Text.ToString().Trim() != string.Empty)
        {
            txtNewSurvey.Enabled = false;
            txtpin1.Enabled = false;
            txtpin2.Enabled = false;
            txtpin3.Enabled = false;
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
        }
        else
        {
            string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक  भरणे  आवश्यक आहे.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
        int cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode = '" + (string)Session["ccode"] + "'and pin='" + txtNewSurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "' ", "");
        if (cnt > 0)
        {
            txtNewSurvey.Text = string.Empty;
            txtpin1.Text = string.Empty;
            txtpin2.Text = string.Empty;
            txtpin3.Text = string.Empty;
            txtpin4.Text = string.Empty;
            txtpin5.Text = string.Empty;
            txtpin6.Text = string.Empty;
            txtpin7.Text = string.Empty;
            txtpin8.Text = string.Empty;
            txtNewSurvey.Enabled = true;
            btnCancel.Enabled = true;
            string popupScript2 = "<script language='javascript'>alert('हा सर्व्हे क्रमांक अस्तितवात आहे. कृपया दुसरा सर्व्हे क्रमांक भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
        else
        {

            if (Convert.ToBoolean(obj.funReturnsingleValue((string)Session["DataBaseName"], "select  ( case when sum(a.count+b.count+c.count+d.count) >0 then true else false end) as is_survey_exists from (select count(*) from  " + (string)Session["SchemaName"] + ".form7_area where ccode='" + (string)Session["ccode"] + "' and  pin='" + txtNewSurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "') a,(select count(*) from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + (string)Session["ccode"] + "' and  pin='" + txtNewSurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "') b,(select count(*) from " + (string)Session["SchemaName"] + ".form7_orights where ccode='" + (string)Session["ccode"] + "' and  pin='" + txtNewSurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "') c,(select count(*) from " + (string)Session["SchemaName"] + ".form7_mut_no where ccode='" + (string)Session["ccode"] + "' and  pin='" + txtNewSurvey.Text.ToString().Trim() + "' and pin1='" + txtpin1.Text.ToString().Trim() + "' and  pin2='" + txtpin2.Text.ToString().Trim() + "' and pin3='" + txtpin3.Text.ToString().Trim() + "' and pin4='" + txtpin4.Text.ToString().Trim() + "' and pin5='" + txtpin5.Text.ToString().Trim() + "' and pin6='" + txtpin6.Text.ToString().Trim() + "'  and pin7='" + txtpin7.Text.ToString().Trim() + "' and pin8 ='" + txtpin8.Text.ToString().Trim() + "') d;")))
            {
                txtNewSurvey.Text = string.Empty;
                txtpin1.Text = string.Empty;
                txtpin2.Text = string.Empty;
                txtpin3.Text = string.Empty;
                txtpin4.Text = string.Empty;
                txtpin5.Text = string.Empty;
                txtpin6.Text = string.Empty;
                txtpin7.Text = string.Empty;
                txtpin8.Text = string.Empty;
                txtNewSurvey.Enabled = true;
                btnCancel.Enabled = true;
                string popupScript2 = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक हा रिव्हर्स इन्टिग्रीटीमध्ये आहे.  ई - फेरफार अज्ञावली मधिल समस्या निराकरण  - नवीन ७/१२ पूर्वतयारी या पर्यायाचा उपयोग करावा. त्यानंतरच सदर सर्व्हे क्रमांक, नविन ७/१२ तयार करण्यासाठी उपलब्ध होइल याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }

            cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_newsurvey", "count(*)", "ccode = '" + (string)Session["ccode"] + "' and newpin='" + txtNewSurvey.Text.ToString().Trim() + "' and newpin1='" + txtpin1.Text.ToString().Trim() + "' and  newpin2='" + txtpin2.Text.ToString().Trim() + "' and newpin3='" + txtpin3.Text.ToString().Trim() + "' and newpin4='" + txtpin4.Text.ToString().Trim() + "' and newpin5='" + txtpin5.Text.ToString().Trim() + "' and newpin6='" + txtpin6.Text.ToString().Trim() + "'  and newpin7='" + txtpin7.Text.ToString().Trim() + "' and newpin8 ='" + txtpin8.Text.ToString().Trim() + "' ", "");
            if (cnt > 0)
            {
                txtNewSurvey.Text = string.Empty;
                txtpin1.Text = string.Empty;
                txtpin2.Text = string.Empty;
                txtpin3.Text = string.Empty;
                txtpin4.Text = string.Empty;
                txtpin5.Text = string.Empty;
                txtpin6.Text = string.Empty;
                txtpin7.Text = string.Empty;
                txtpin8.Text = string.Empty;
                txtNewSurvey.Enabled = true;
                btnCancel.Enabled = true;
                string popupScript2 = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक, \"आदेशाने हस्तलिखीत नविन ७/१२ तयार करणे\" या फेरफाराद्वारे नविन ७/१२ तयार करण्यासाठी यापुर्वीच साठविण्यात आलेला आहे. त्यामुळे सदर सर्व्हे क्रमांक आपणास येथे नविन ७/१२ तयार करण्यासाठी साठविता येणार नाही याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            else
            {
                cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "count(*)", "ccode = '" + (string)Session["ccode"] + "' and newpin='" + txtNewSurvey.Text.ToString().Trim() + "' and newpin1='" + txtpin1.Text.ToString().Trim() + "' and  newpin2='" + txtpin2.Text.ToString().Trim() + "' and newpin3='" + txtpin3.Text.ToString().Trim() + "' and newpin4='" + txtpin4.Text.ToString().Trim() + "' and newpin5='" + txtpin5.Text.ToString().Trim() + "' and newpin6='" + txtpin6.Text.ToString().Trim() + "'  and newpin7='" + txtpin7.Text.ToString().Trim() + "' and newpin8 ='" + txtpin8.Text.ToString().Trim() + "' ", "");
                if (cnt > 0)
                {
                    txtNewSurvey.Text = string.Empty;
                    txtpin1.Text = string.Empty;
                    txtpin2.Text = string.Empty;
                    txtpin3.Text = string.Empty;
                    txtpin4.Text = string.Empty;
                    txtpin5.Text = string.Empty;
                    txtpin6.Text = string.Empty;
                    txtpin7.Text = string.Empty;
                    txtpin8.Text = string.Empty;
                    txtNewSurvey.Enabled = true;
                    btnCancel.Enabled = true;
                    string popupScript2 = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक, \"आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे\" या फेरफाराद्वारे नविन ७/१२ तयार करण्यासाठी यापुर्वीच साठविण्यात आलेला आहे.त्यामुळे सदर सर्व्हे क्रमांक आपणास येथे नविन ७/१२ तयार करण्यासाठी साठविता येणार नाही याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                    return;
                }
                else
                {
                    cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_newsurvey_order", "count(*)", "ccode = '" + (string)Session["ccode"] + "' and newpin='" + txtNewSurvey.Text.ToString().Trim() + "' and newpin1='" + txtpin1.Text.ToString().Trim() + "' and  newpin2='" + txtpin2.Text.ToString().Trim() + "' and newpin3='" + txtpin3.Text.ToString().Trim() + "' and newpin4='" + txtpin4.Text.ToString().Trim() + "' and newpin5='" + txtpin5.Text.ToString().Trim() + "' and newpin6='" + txtpin6.Text.ToString().Trim() + "'  and newpin7='" + txtpin7.Text.ToString().Trim() + "' and newpin8 ='" + txtpin8.Text.ToString().Trim() + "' ", "");
                    if (cnt > 0)
                    {
                        txtNewSurvey.Text = string.Empty;
                        txtpin1.Text = string.Empty;
                        txtpin2.Text = string.Empty;
                        txtpin3.Text = string.Empty;
                        txtpin4.Text = string.Empty;
                        txtpin5.Text = string.Empty;
                        txtpin6.Text = string.Empty;
                        txtpin7.Text = string.Empty;
                        txtpin8.Text = string.Empty;
                        txtNewSurvey.Enabled = true;
                        btnCancel.Enabled = true;
                        string popupScript2 = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक, \"आदेशाने नविन ७/१२ तयार करणे\" या फेरफाराद्वारे नविन ७/१२ तयार करण्यासाठी यापुर्वीच साठविण्यात आलेला आहे.त्यामुळे सदर सर्व्हे क्रमांक आपणास येथे नविन ७/१२ तयार करण्यासाठी साठविता येणार नाही याची नोंद घ्यावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                        return;
                    }
                    else
                    {
                        btnCancel.Enabled = true;
                        string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक नविन ७/१२ तयार करण्यासाठी उपलब्ध आहे.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                        drpTenure.Enabled = true;
                        btnGo.Enabled = false;
                    }
                }

                ////cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "count(*)", "ccode = '" + (string)Session["ccode"] + "'and newpin='" + txtNewSurvey.Text.ToString().Trim() + "' and newpin1='" + txtpin1.Text.ToString().Trim() + "' and  newpin2='" + txtpin2.Text.ToString().Trim() + "' and newpin3='" + txtpin3.Text.ToString().Trim() + "' and newpin4='" + txtpin4.Text.ToString().Trim() + "' and newpin5='" + txtpin5.Text.ToString().Trim() + "' and newpin6='" + txtpin6.Text.ToString().Trim() + "'  and newpin7='" + txtpin7.Text.ToString().Trim() + "' and newpin8 ='" + txtpin8.Text.ToString().Trim() + "' ", "");
                ////if (cnt > 0)
                ////{
                ////    txtNewSurvey.Text = string.Empty;
                ////    txtpin1.Text = string.Empty;
                ////    txtpin2.Text = string.Empty;
                ////    txtpin3.Text = string.Empty;
                ////    txtpin4.Text = string.Empty;
                ////    txtpin5.Text = string.Empty;
                ////    txtpin6.Text = string.Empty;
                ////    txtpin7.Text = string.Empty;
                ////    txtpin8.Text = string.Empty;
                ////    txtNewSurvey.Enabled = true;
                ////    btnCancel.Enabled = true;
                ////    string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक नविन ७/१२ तयार करण्यासाठी यापुर्वीच साठविण्यात आलेला आहे .');</script>";
                ////    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                ////    return;
                ////}
                ////else
                ////{
                ////    string popupScript2 = "<script language='javascript'>alert('सर्व्हे क्रमांक नविन ७/१२ तयार करण्यासाठी उपलब्ध आहे.');</script>";
                ////    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                ////    drpTenure.Enabled = true;
                ////    btnGo.Enabled = false;
                ////}
            }
        }
    }
    protected void drpTenure_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTenure.SelectedItem.Text != "--निवडा--")
        {
            drpAreaUnit.Enabled = true;
            txtsurvey.Enabled = false;
            txtpin1.Enabled = false;
            txtpin2.Enabled = false;
            txtpin3.Enabled = false;
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
        }
        else
        {
            string popupScript2 = "<script language='javascript'>alert('भूधारणा निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
        }
    }
    protected void drpAreaUnit_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAreaUnit.SelectedItem.Text != "--निवडा--")
        {
            if (Convert.ToInt32(drpAreaUnit.SelectedItem.Value) == 1)
            {
                drpAreaType.SelectedIndex = 1;
                txtCultiArea.Enabled = true;
                txtPotkharaba.Enabled = true;
                txtAssesment.Enabled = true;
                txtNA.Enabled = false;
                txtNAAssesment.Enabled = false;
            }
            else if (Convert.ToInt32(drpAreaUnit.SelectedItem.Value) == 2)
            {
                drpAreaType.SelectedIndex = 2;
                txtNA.Enabled = true;
                txtNAAssesment.Enabled = true;
                txtCultiArea.Enabled = false;
                txtPotkharaba.Enabled = false;
                txtAssesment.Enabled = false;
            }
        }
        else
        {
            string popupScript2 = "<script language='javascript'>alert('क्षेत्राचे एकक निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
        }
    }
    protected void drpAreaType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAreaType.SelectedItem.Text != "--निवडा--")
        {
            if (Convert.ToInt32(drpAreaType.SelectedItem.Value) == 1)
            {
                txtCultiArea.Enabled = true;
                txtPotkharaba.Enabled = true;
                txtAssesment.Enabled = true;
                txtNA.Enabled = false;
                txtNAAssesment.Enabled = false;
            }
            else if (Convert.ToInt32(drpAreaType.SelectedItem.Value) == 2)
            {
                txtNA.Enabled = true;
                txtNAAssesment.Enabled = true;
                txtCultiArea.Enabled = false;
                txtPotkharaba.Enabled = false;
                txtAssesment.Enabled = false;
            }
        }
        else
        {
            string popupScript2 = "<script language='javascript'>alert('क्षेत्राचा प्रकार निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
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
                    try
                    {

                        if (drpTenure.SelectedItem.Text == "--निवडा--")
                        {
                            string popupScript2 = "<script language='javascript'>alert('भूधारणा निवडा.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                            return;
                        }

                        if (drpAreaUnit.SelectedItem.Text == "--निवडा--")
                        {
                            string popupScript2 = "<script language='javascript'>alert('क्षेत्राचे एकक निवडा.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                            return;
                        }

                        if (drpAreaType.SelectedItem.Text == "--निवडा--")
                        {
                            string popupScript2 = "<script language='javascript'>alert('क्षेत्राचा प्रकार निवडा.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                            return;
                        }
                       
                     




                        string survey = "" + Convert.ToString(txtNewSurvey.Text).Trim() + "/" + Convert.ToString(txtpin1.Text).Trim() + "/" + Convert.ToString(txtpin2.Text).Trim() + "/" + Convert.ToString(txtpin3.Text).Trim() + "/" + Convert.ToString(txtpin4.Text).Trim() + "/" + Convert.ToString(txtpin5.Text).Trim() + "/" + Convert.ToString(txtpin6.Text).Trim() + "/" + Convert.ToString(txtpin7.Text).Trim() + "/" + Convert.ToString(txtpin8.Text).Trim() + "";
                        survey = survey.Trim('/');

                        int Open712_tokan = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "(Case when max(trans_no) isnull then 0 else max(trans_no) end)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  open_decl=true ", "");
                        if (Open712_tokan == 0)
                        {
                            Open712_tokan = 1;
                        }
                        else
                        {
                            Open712_tokan += 1;
                        }
                        if (Convert.ToUInt32(drpAreaType.SelectedItem.Value) == 1)
                        {
                            obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey", " ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey,newtenure_code,newtenure,newunit_code, newunit,newarea_type_code,newarea_type, newculti_area, newassessment, newpotkharaba, trans_no, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(txtNewSurvey.Text).Trim() + "','" + Convert.ToString(txtpin1.Text).Trim() + "','" + Convert.ToString(txtpin2.Text).Trim() + "','" + Convert.ToString(txtpin3.Text).Trim() + "','" + Convert.ToString(txtpin4.Text).Trim() + "','" + Convert.ToString(txtpin5.Text).Trim() + "','" + Convert.ToString(txtpin6.Text).Trim() + "','" + Convert.ToString(txtpin7.Text).Trim() + "','" + Convert.ToString(txtpin8.Text).Trim() + "','" + survey + "','" + drpTenure.SelectedItem.Value + "', '" + drpTenure.SelectedItem.Text + "','" + drpAreaUnit.SelectedItem.Value + "' ,'" + drpAreaUnit.SelectedItem.Text + "','" + drpAreaType.SelectedItem.Value + "' ,'" + drpAreaType.SelectedItem.Text + "','" + txtCultiArea.Text + "' , '" + txtAssesment.Text + "','" + txtPotkharaba.Text + "', '" + Open712_tokan + "','" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                        }
                        else
                        {
                            obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey", " ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey,newtenure_code,newtenure, newunit_code,newunit,newarea_type_code,newarea_type, newna_area_h, newna_assessment, trans_no, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(txtNewSurvey.Text).Trim() + "','" + Convert.ToString(txtpin1.Text).Trim() + "','" + Convert.ToString(txtpin2.Text).Trim() + "','" + Convert.ToString(txtpin3.Text).Trim() + "','" + Convert.ToString(txtpin4.Text).Trim() + "','" + Convert.ToString(txtpin5.Text).Trim() + "','" + Convert.ToString(txtpin6.Text).Trim() + "','" + Convert.ToString(txtpin7.Text).Trim() + "','" + Convert.ToString(txtpin8.Text).Trim() + "','" + survey + "','" + drpTenure.SelectedItem.Value + "' ,'" + drpTenure.SelectedItem.Text + "' ,'" + drpAreaUnit.SelectedItem.Value + "' ,'" + drpAreaUnit.SelectedItem.Text + "','" + drpAreaType.SelectedItem.Value + "' ,'" + drpAreaType.SelectedItem.Text + "','" + txtNA.Text + "','" + txtNAAssesment.Text + "', '" + Open712_tokan + "','" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                        }
                        con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_type,mut_name,time", "'" + (string)Session["ccode"] + "','" + Convert.ToString(txtNewSurvey.Text).Trim() + "','" + Convert.ToString(txtpin1.Text).Trim() + "','" + Convert.ToString(txtpin2.Text).Trim() + "','" + Convert.ToString(txtpin3.Text).Trim() + "','" + Convert.ToString(txtpin4.Text).Trim() + "','" + Convert.ToString(txtpin5.Text).Trim() + "','" + Convert.ToString(txtpin6.Text).Trim() + "','" + Convert.ToString(txtpin7.Text).Trim() + "','" + Convert.ToString(txtpin8.Text).Trim() + "',118,'आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                        dbTransaction.Commit();
                        areadispaly();

                        btnSave.Enabled = false;
                        txtNewSurvey.Text = string.Empty;
                        txtpin1.Text = string.Empty;
                        txtpin2.Text = string.Empty;
                        txtpin3.Text = string.Empty;
                        txtpin4.Text = string.Empty;
                        txtpin5.Text = string.Empty;
                        txtpin6.Text = string.Empty;
                        txtpin7.Text = string.Empty;
                        txtpin8.Text = string.Empty;

                        if (Convert.ToString(Session["Area_zero"]) == string.Empty)
                        {
                            txtNewSurvey.Enabled = true;
                        }
                        else
                        {  txtNewSurvey.Enabled = false;
                            Session["Area_zero"] = string.Empty;
                        }
                        txtpin1.Enabled = false;
                        txtpin2.Enabled = false;
                        txtpin3.Enabled = false;
                        txtpin4.Enabled = false;
                        txtpin5.Enabled = false;
                        txtpin6.Enabled = false;
                        txtpin7.Enabled = false;
                        txtpin8.Enabled = false;

                        btnGo.Enabled = false;
                        drpTenure.SelectedIndex = 0;
                        drpAreaUnit.SelectedIndex = 0;
                        drpAreaType.SelectedIndex = 0;
                        drpTenure.Enabled = false;
                        drpAreaUnit.Enabled = false;
                        drpAreaType.Enabled = false;

                        txtCultiArea.Text = "0.0000";
                        txtPotkharaba.Text = "0.0000";
                        txtAssesment.Text = "0.00";
                        txtNA.Text = "0.0000";
                        txtNAAssesment.Text = "0.00";
                        txtCultiArea.Enabled = false;
                        txtPotkharaba.Enabled = false;
                        txtAssesment.Enabled = false;
                        txtNA.Enabled = false;
                        txtNAAssesment.Enabled = false;

                        string popupScript = "<script language='javascript'>alert('माहिती साठवली.');</script>";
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
    protected void txtCultiArea_TextChanged(object sender, EventArgs e)
    {
        if (Convert.ToDouble(txtCultiArea.Text) != 0.000)
        {
            decimal new_area = 0;
            
            if (drpAreaUnit.SelectedItem.Value == "1")
            {
                new_area = (Convert.ToDecimal(txtCultiArea.Text) + Convert.ToDecimal(txtPotkharaba.Text)) ;

                if (Convert.ToString(LblavailableAreaH.Text) != string.Empty && new_area > Convert.ToDecimal(LblavailableAreaH.Text))
                {
                    btnSave.Enabled = false;
                    string popupScript2 = "<script language='javascript'>alert('नवीन ७/१२ तयार करण्यास एकूण उपलब्ध क्षेत्र  " + Convert.ToDecimal(LblavailableAreaH.Text) + " हे.आर.चौ.मी आहे. योग्य क्षेत्र भरा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                    return;
                }
                btnSave.Enabled = true;
            }

            if (drpAreaUnit.SelectedItem.Value == "2")
            {
                new_area = (Convert.ToDecimal(txtCultiArea.Text) + Convert.ToDecimal(txtPotkharaba.Text)) * 100;
                if (Convert.ToString(LblavailableAreaR.Text) != string.Empty && new_area > Convert.ToDecimal(LblavailableAreaR.Text))
                {
                    btnSave.Enabled = false;
                    string popupScript2 = "<script language='javascript'>alert('नवीन ७/१२ तयार करण्यास एकूण उपलब्ध क्षेत्र  " + Convert.ToDecimal(LblavailableAreaH.Text) + " हे.आर.चौ.मी आहे. योग्य क्षेत्र भरा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                    return;
                }
                btnSave.Enabled = true;
            }
        }
    }
    protected void txtNA_TextChanged(object sender, EventArgs e)
    {
        if (Convert.ToDouble(txtNA.Text) != 0.000)
        {
            decimal new_area = 0;
            if (drpAreaUnit.SelectedItem.Value == "2")
            {
                new_area = Convert.ToDecimal(txtNA.Text);
            }
            else
            {
                new_area = Convert.ToDecimal(txtNA.Text) * 100;
            }


            if (LblavailableAreaR.Text != string.Empty)
            {
            if (new_area > Convert.ToDecimal(LblavailableAreaR.Text))
            {
                btnSave.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('नवीन ७/१२ तयार करण्यास एकूण उपलब्ध क्षेत्र  " + Convert.ToDecimal(LblavailableAreaR.Text) + " आर.चौ.मी आहे. योग्य क्षेत्र भरा. ');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            }
            btnSave.Enabled = true;
        }
    }
    protected void txtAssesment_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtPotkharaba_TextChanged(object sender, EventArgs e)
    {
        if (Convert.ToDouble(txtPotkharaba.Text) != 0.000)
        {
            decimal new_area = (Convert.ToDecimal(txtCultiArea.Text) + Convert.ToDecimal(txtPotkharaba.Text)) * 100;
            if (new_area > Convert.ToDecimal(LblavailableAreaR.Text))
            {
                btnSave.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('नवीन ७/१२ तयार करण्यास एकूण उपलब्ध क्षेत्र  " + Convert.ToDecimal(LblavailableAreaH.Text) + " हे.आर.चौ.मी आहे. योग्य क्षेत्र भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            btnSave.Enabled = true;
        }
    }
    protected void txtpin1_TextChanged(object sender, EventArgs e)
    {
        if (txtpin1.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin1))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            txtpin2.Enabled = true;
            btnGo.Enabled = true;
        }
        else
        {
            txtpin2.Enabled = false;
            txtpin3.Enabled = false;
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin2_TextChanged(object sender, EventArgs e)
    {
        if (txtpin2.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin2))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            txtpin3.Enabled = true;
            btnGo.Enabled = true;
        }
        else
        {
            txtpin3.Enabled = false;
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin3_TextChanged(object sender, EventArgs e)
    {
        if (txtpin3.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin3))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            txtpin4.Enabled = true;
            btnGo.Enabled = true;
        }
        else
        {
            txtpin4.Enabled = false;
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin4_TextChanged(object sender, EventArgs e)
    {
        if (txtpin4.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin4))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            txtpin5.Enabled = true;
            btnGo.Enabled = true;
        }
        else
        {
            txtpin5.Enabled = false;
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin5_TextChanged(object sender, EventArgs e)
    {
        if (txtpin5.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin5))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            txtpin6.Enabled = true;
            btnGo.Enabled = true;
        }
        else
        {
            txtpin6.Enabled = false;
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin6_TextChanged(object sender, EventArgs e)
    {
        if (txtpin6.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin6))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            txtpin7.Enabled = true;
            btnGo.Enabled = true;
        }
        else
        {
            txtpin7.Enabled = false;
            txtpin8.Enabled = false;
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin7_TextChanged(object sender, EventArgs e)
    {
        if (txtpin7.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtpin7))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            txtpin8.Enabled = true;
            btnGo.Enabled = true;
        }
        else
        {
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void txtpin8_TextChanged(object sender, EventArgs e)
    {
        if (txtpin8.Text.ToString().Trim() != string.Empty)
        {
            if (!obj.validateTextBox_IsSpecialCharPin8(ref txtpin8))
            {
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक, अक्षरे किंवा / भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }
            btnGo.Enabled = true;
        }
        else
        {
            btnGo.Enabled = false;
            string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे.फक्त अंक, अक्षरे किंवा / भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }

    protected void btnBackNewSurvey_Click(object sender, EventArgs e)
    {
        btnClose712.Visible = true;
        btnSavedColseSave.Visible = true;
        btnDeclSave.Visible = true;
        btnOpen712.Visible = true;
        btnSavedOpenSurvey.Visible = true;
        btnDeclOpen.Visible = true;

        btnBackToClose712Panel.Visible = false;
        panelNewSurvey.Visible = false;
        pnlgdvSavedClosesurvey.Visible = false;
        btnBacktoOptions1.Visible = true;
        pnlOptions.Visible = true;

        btnSave.Enabled = false;
        txtsurvey.Text = string.Empty;
        txtpin1.Text = string.Empty;
        txtpin2.Text = string.Empty;
        txtpin3.Text = string.Empty;
        txtpin4.Text = string.Empty;
        txtpin5.Text = string.Empty;
        txtpin6.Text = string.Empty;
        txtpin7.Text = string.Empty;
        txtpin8.Text = string.Empty;

        txtsurvey.Enabled = true;
        txtpin1.Enabled = false;
        txtpin2.Enabled = false;
        txtpin3.Enabled = false;
        txtpin4.Enabled = false;
        txtpin5.Enabled = false;
        txtpin6.Enabled = false;
        txtpin7.Enabled = false;
        txtpin8.Enabled = false;

        btnGo.Enabled = false;
        drpTenure.SelectedIndex = 0;
        drpAreaUnit.SelectedIndex = 0;
        drpAreaType.SelectedIndex = 0;
        drpTenure.Enabled = false;
        drpAreaUnit.Enabled = false;
        drpAreaType.Enabled = false;

        txtCultiArea.Text = "0.0000";
        txtPotkharaba.Text = "0.0000";
        txtAssesment.Text = "0.00";
        txtNA.Text = "0.0000";
        txtNAAssesment.Text = "0.00";
        txtCultiArea.Enabled = false;
        txtPotkharaba.Enabled = false;
        txtAssesment.Enabled = false;
        txtNA.Enabled = false;
        txtNAAssesment.Enabled = false;

        rbtnSelectChoise.Visible = true;
    }


    protected void txtNewSurvey_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtNewSurvey.Text.ToString().Trim() != string.Empty)
            {
                if (!obj.validateTextBox_IsSpecialCharLocalNameBoundryId(ref txtNewSurvey))
                {
                    btnGo.Enabled = false;
                    string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                    return;
                }

                txtpin1.Enabled = true;
                btnGo.Enabled = true;
            }
            else
            {
                txtpin1.Enabled = false;
                txtpin2.Enabled = false;
                txtpin3.Enabled = false;
                txtpin4.Enabled = false;
                txtpin5.Enabled = false;
                txtpin6.Enabled = false;
                txtpin7.Enabled = false;
                txtpin8.Enabled = false;
                btnGo.Enabled = false;
                string popupScript2 = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक भरणे आवश्यक आहे. फक्त अंक किंवा अक्षरे भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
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

    protected void areadispaly()
    {
        int close712_tokan = tokan();
        lblNewSurveyParshisht.Text = Convert.ToString(close712_tokan);

        Decimal totalareaH = 0, totalPotkharabaH = 0, totalareaR = 0, totalPotkharabaR = 0;
        DataTable dtAreaH = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "sum(case when  oldunit_code=1 then oldculti_area  else  oldculti_area/100     end ) as oldculti_area ,      sum(case when  oldunit_code=1 then potkharaba   else  potkharaba/100    end ) as potkharaba ,sum(case when  oldunit_code=1 then oldna_area_h   else  oldna_area_h/100     end ) as oldna_area_h ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no='" + close712_tokan + "'", "");
        if (dtAreaH != null && dtAreaH.Rows.Count > 0)
        {
            lblTotalOldAreaHectorDisp.Visible = true;
            lblTotalOldAreaHector.Visible = true;

            totalareaH = Convert.ToDecimal(dtAreaH.Rows[0]["oldculti_area"]) + Convert.ToDecimal(dtAreaH.Rows[0]["oldna_area_h"]) + Convert.ToDecimal(dtAreaH.Rows[0]["potkharaba"]);
            totalareaH = decimal.Round(totalareaH, 4);
            lblTotalOldAreaHector.Text = Convert.ToString(totalareaH);

        }
        DataTable dtAreaR = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "sum(case when  oldunit_code=1 then (oldculti_area*100 )  else  oldculti_area  end ) as oldculti_area ,sum(case when  oldunit_code=1 then potkharaba*100 else  potkharaba end ) as potkharaba ,sum(case when  oldunit_code=1 then oldna_area_h*100  else oldna_area_h end ) as oldna_area_h ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no='" + close712_tokan + "'", "");
        if (dtAreaR != null && dtAreaR.Rows.Count > 0)
        {
            lblTotalOldAreaRDisp.Visible = true;
            lblTotalOldAreaR.Visible = true;

            totalareaR = Convert.ToDecimal(dtAreaR.Rows[0]["oldculti_area"]) + Convert.ToDecimal(dtAreaR.Rows[0]["oldna_area_h"]) + Convert.ToDecimal(dtAreaR.Rows[0]["potkharaba"]);
            totalareaR = decimal.Round(totalareaR, 4);
            lblTotalOldAreaR.Text = Convert.ToString(totalareaR);

        }

        int cnt_new712 = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", " (Case when count(*) isnull then 0 else count(*) end)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  newsurvey <>'' and  oldsurvey = '' and open_decl= false", "");
        if (cnt_new712 == 0)
        {
            LblavailableAreaHDisp.Visible = true;
            LblavailableAreaH.Visible = true;
            LblavailableAreaH.Text = Convert.ToString(totalareaH);


            LblavailableAreaRDisp.Visible = true;
            LblavailableAreaR.Visible = true;

            LblavailableAreaR.Text = Convert.ToString(totalareaR);
        }
        else
        {
            DataTable newsurveydt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", " distinct ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey,newunit_code, newunit,newculti_area, newassessment, newpotkharaba, newna_area_h, newna_assessment, newarea_type_code, newarea_type ", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and trans_no='" + close712_tokan + "' and newsurvey <>'' and oldsurvey ='' and  open_decl=false  and mut_no =0", "");
            if (newsurveydt != null && newsurveydt.Rows.Count > 0)
            {
                decimal savedNewAreaHtoR = 0, savedNewAreaH = 0;
                for (int i = 0; i < newsurveydt.Rows.Count; i++)
                {
                    if (Convert.ToString(newsurveydt.Rows[i]["newunit_code"]) == "1")
                    {
                        savedNewAreaHtoR += Convert.ToDecimal(newsurveydt.Rows[i]["newculti_area"]) * 100;
                        savedNewAreaHtoR += Convert.ToDecimal(newsurveydt.Rows[i]["newpotkharaba"]) * 100;

                        savedNewAreaH += Convert.ToDecimal(newsurveydt.Rows[i]["newculti_area"]);
                        savedNewAreaH += Convert.ToDecimal(newsurveydt.Rows[i]["newpotkharaba"]);

                    }
                    if (Convert.ToString(newsurveydt.Rows[i]["newunit_code"]) == "2")
                    {
                        savedNewAreaHtoR += Convert.ToDecimal(newsurveydt.Rows[i]["newna_area_h"]);
                        savedNewAreaH += Convert.ToDecimal(newsurveydt.Rows[i]["newna_area_h"]) / 100;
                    }

                }
                savedNewAreaH = Convert.ToDecimal(lblTotalOldAreaHector.Text) - Convert.ToDecimal(savedNewAreaH);

                if (savedNewAreaH >= 0)
                {
                    LblavailableAreaH.Text = Convert.ToString(savedNewAreaH);
                    LblavailableAreaHDisp.Visible = true;
                    LblavailableAreaH.Visible = true;
                    if (savedNewAreaH == 0)
                    {
                        txtNewSurvey.Enabled = false;
                        btnOpen712.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('आदेशातील सर्व नवीन सर्व्हे क्रमांक तयार करण्यात आले आहेत. यानंतर आदेशातील सर्व नवीन सर्व्हे क्रमांक  तयार करण्यासाठी साठविल्याची घोषणा करणे आवश्यक आहे.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        Session["Area_zero"] = "YES";
                    }
                }
                else
                {
                    LblavailableAreaH.Text = string.Empty;
                    LblavailableAreaHDisp.Visible = false;
                    LblavailableAreaH.Visible = false;
                }
                savedNewAreaHtoR = Convert.ToDecimal(lblTotalOldAreaR.Text) - Convert.ToDecimal(savedNewAreaHtoR);
                if (savedNewAreaHtoR >= 0)
                {
                    LblavailableAreaR.Text = Convert.ToString(savedNewAreaHtoR);
                    LblavailableAreaR.Visible = true;
                    LblavailableAreaRDisp.Visible = true;
                    if (savedNewAreaHtoR == 0)
                    {
                        txtNewSurvey.Enabled = false;
                        btnOpen712.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('आदेशातील सर्व नवीन सर्व्हे क्रमांक तयार करण्यात आले आहेत. यानंतर  आदेशातील सर्व नवीन सर्व्हे क्रमांक  तयार करण्यासाठी साठविल्याची घोषणा करणे आवश्यक आहे.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        Session["Area_zero"] = "YES";
                    }
                }
                else
                {
                    LblavailableAreaR.Text = string.Empty;
                    LblavailableAreaR.Visible = false;
                    LblavailableAreaRDisp.Visible = false;
                }
            }
        }
    }

    protected void btnOpenSurveySavedBack_Click(object sender, EventArgs e)
    {
        btnOpenSurveySavedBack.Visible = false;
        btnClose712.Visible = true;
        btnSavedColseSave.Visible = true;
        btnDeclSave.Visible = true;
        btnOpen712.Visible = true;
        btnSavedOpenSurvey.Visible = true;
        btnDeclOpen.Visible = true;
        btnBackToClose712Panel.Visible = false;
        pnlgdvSavedClosesurvey.Visible = false;
        btnBacktoOptions1.Visible = true;
        pnlOptions.Visible = true;
        gdvNewSurveySaved.DataSource = null;
        gdvNewSurveySaved.DataBind();
        pnlgdvOpensurvey.Visible = false;

        rbtnSelectChoise.Visible = true;
    }
    protected void gdvNewSurveySaved_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        try
        {
            gdvNewSurveySaved.PageIndex = e.NewPageIndex;
            this.BindGrid(((DataTable)Session["OpenSurveySaved"]), gdvNewSurveySaved, e.NewPageIndex);
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

    protected void gdvNewSurveySaved_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {

    }
    protected void btnDeclOpen_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
                rbtnSelectChoise.Visible = false;
                txtNewSurvey.Text = string.Empty;
                txtNewSurvey.Enabled = true;
                btnClose712.Visible = false;
                btnSavedColseSave.Visible = false;
                btnDeclSave.Visible = false;
                btnOpen712.Visible = false;
                btnSavedOpenSurvey.Visible = false;
                btnDeclOpen.Visible = false;
                lblParshishtDisp.Visible = false;
                lblParshisht.Visible = false;

                btnBackOpenDecl.Enabled = true;
                btnBackOpenDecl.Visible = true;

                lblOpenSurveyDeclPershisht.Visible = true;
                lblOpenSurveyDeclPershishtDisp.Visible = true;
                lblOfficerDisp.Visible = true;
                
                int close712_tokan = tokan();

                lblOpenSurveyDeclPershisht.Text = Convert.ToString(close712_tokan);

                areaVerify();
               
                if (Convert.ToString(Session["status"]) == "Ok")
                {
                    btnDeclOpen.Enabled = false;
                    lblTalathiRemark.Visible = true;
                    lblReson.Visible = true;

                    Label lblheading_pg = (Label)(Page).Master.FindControl("lblheading_pg");
                    lblheading_pg.Visible = false;

                    lblNew712decl.Visible = true;

                    ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_pnlOpensurveyDecl').style.display = 'block';", true);
                    pnlOpensurveyDecl.Visible = true;
                }

                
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
    protected void drpAadeshType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAadeshType.SelectedIndex==0)
        {
            lblSelectedAadeshtype.Text = string.Empty;
            string popupScript = "<script language='javascript'>alert('आदेशाचा प्रकार निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
        lblSelectedAadeshtype.Text = drpAadeshType.SelectedItem.Text;
        lblSelectedAadeshtype.Visible = true;
        txtTalathiRemark.Enabled = true;
        

    }
    protected void txtTalathiRemark_TextChanged(object sender, EventArgs e)
    {
        if (txtTalathiRemark.Text.Trim() != string.Empty)
        {
            btnSaveOpenDecl.Enabled = true;
        }
        else
        {
            btnSaveOpenDecl.Enabled = false;
        }
    }
    protected void btnBackOpenDecl_Click(object sender, EventArgs e)
    {
        btnOpenSurveySavedBack.Visible = false;
        btnClose712.Visible = true;
        btnSavedColseSave.Visible = true;
        btnDeclSave.Visible = true;
        btnOpen712.Visible = true;
        btnSavedOpenSurvey.Visible = true;
        btnDeclOpen.Visible = true;
        btnBackToClose712Panel.Visible = false;
        pnlgdvSavedClosesurvey.Visible = false;
        btnBacktoOptions1.Visible = true;
        pnlOptions.Visible = true;
        gdvNewSurveySaved.DataSource = null;
        gdvNewSurveySaved.DataBind();
        pnlgdvOpensurvey.Visible = false;

        btnBackOpenDecl.Enabled = false;
        btnBackOpenDecl.Visible = false;

        lblOpenSurveyDeclPershisht.Visible = false;
        lblOpenSurveyDeclPershishtDisp.Visible = false;
        lblOfficerDisp.Visible = false;
        pnlOpensurveyDecl.Visible = false;

        rbtnSelectChoise.Visible = true;
    }
    protected void btnSaveOpenDecl_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
                if (Convert.ToString(Session["status"]) == "not Ok")
                {

                }

                //drpAadeshType.SelectedItem.Text.ToString() + '#' + txtTalathiRemark.Text.Trim() +'#'+ drpOfficersTypes.Text.ToString()+ '#'+ txtOrderdate.Text.ToString()+ "

                if (Convert.ToInt32(drpAadeshType.SelectedIndex) == 0)
                {
                    string popupScript = "<script language='javascript'>alert('आदेशाचा प्रकार निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;

                }

                if (Convert.ToInt32(drpOfficersTypes.SelectedIndex) == 0)
                {
                    string popupScript = "<script language='javascript'>alert('सक्षम अधिकारी निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;

                }

                if (Convert.ToString(txtTalathiRemark.Text) == string.Empty)
                {
                    string popupScript = "<script language='javascript'>alert('ग्राम महसूल अधिकारी शेरा निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;

                }

                if (Convert.ToString(txtOrderdate.Text) == string.Empty)
                {
                    string popupScript = "<script language='javascript'>alert('आदेश दिनांक निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;

                }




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
                            try
                            {
                                int close712_tokan = tokan();
                                // con.funUpdateValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey", "open_decl=true,close_decl=true, talathi_remark='" + drpAadeshType.SelectedItem.Text.ToString() + '#' + txtTalathiRemark.Text.Trim() + "' ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no = '" + close712_tokan + "'  and open_decl=false and mut_no = 0 ", Convert.ToString(Session["UserName"]), ref dbCommand);


                                int cnt_Govtenure = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey", "sum(count) from  ( select count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no = '" + close712_tokan + "'  and open_decl=false and mut_no = 0 and  oldtenure_code  in (3,4) union ( select count(*) from " + Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey  where  ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no = '" + close712_tokan + "'  and open_decl=false and mut_no = 0 and  newtenure_code  in (3,4)) )AS x", "");

                                if (cnt_Govtenure > 0)
                                {

                                    con.funUpdateValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey", "open_decl=true,close_decl=true, talathi_remark='" + drpAadeshType.SelectedItem.Text.ToString() + '#' + txtTalathiRemark.Text.Trim() + '#' + drpOfficersTypes.SelectedItem.Text.ToString() + '#' + txtOrderdate.Text.ToString() + "' ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no = '" + close712_tokan + "'  and open_decl=false and mut_no = 0 ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }
                                else
                                {
                                    con.funUpdateValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey", "open_decl=true,close_decl=true, talathi_remark='" + drpAadeshType.SelectedItem.Text.ToString() + '#' + txtTalathiRemark.Text.Trim() + '#' + drpOfficersTypes.SelectedItem.Text.ToString() + '#' + txtOrderdate.Text.ToString() + "',approval_flag=True,approve_date = now() ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no = '" + close712_tokan + "'  and open_decl=false and mut_no = 0 ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }
                                dbTransaction.Commit();
                                txtTalathiRemark.Text = string.Empty;
                                drpAadeshType.SelectedIndex = 0;
                                btnSaveOpenDecl.Enabled = false;
                                txtTalathiRemark.Enabled = false;
                                drpAadeshType.Enabled = false;
                                lblSelectedAadeshtype.Text = string.Empty;
                                txtOrderdate.Text = string.Empty;
                                txtOrderdate.Enabled = false;
                                drpOfficersTypes.SelectedIndex = 0;
                                drpOfficersTypes.Enabled = false;
                                  string popupScript  =string.Empty;
                                if (cnt_Govtenure > 0)
                                {
                                    popupScript = "<script language='javascript'>alert('आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा केल्याची माहिती साठवली आहे. यानंतर युजर क्रियशन अज्ञावली मधुन तहसिलदारांची मान्यता घ्यावी.');</script>";
                                }
                                else
                                {
                                     popupScript = "<script language='javascript'>alert('आदेशातील सर्व नवीन पोट हिस्सा तयार करण्यासाठी साठविल्याची घोषणा केल्याची माहिती साठवली आहे. यानंतर फेरफार घेवुन नविन ७/१२ तयार करावेत.');</script>";
                                }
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
    protected void gdvClosesurvey_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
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
                            try
                            {

                                int i = e.RowIndex + gdvClosesurvey.PageIndex * gdvClosesurvey.PageSize;
                                 DataTable dt = (DataTable)Session["ClosedSurveySaved"];
                                 int j = obj.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "ccode='" + Convert.ToString(Session["ccode"]) + "' and oldsurvey='" + Convert.ToString(dt.Rows[i]["oldsurvey"]) + "'  and mut_no = 0  and close_decl=false ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                 j = obj.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt.Rows[i]["oldpin"]) + "' and pin1='" + Convert.ToString(dt.Rows[i]["oldpin1"]) + "' and pin2='" + Convert.ToString(dt.Rows[i]["oldpin2"]) + "' and pin3='" + Convert.ToString(dt.Rows[i]["oldpin3"]) + "' and pin4='" + Convert.ToString(dt.Rows[i]["oldpin4"]) + "'  and pin5='" + Convert.ToString(dt.Rows[i]["oldpin5"]) + "' and pin6='" + Convert.ToString(dt.Rows[i]["oldpin6"]) + "' and  pin7='" + Convert.ToString(dt.Rows[i]["oldpin7"]) + "'  and pin8='" + Convert.ToString(dt.Rows[i]["oldpin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                 dbTransaction.Commit();
                                 closeSurveySaved();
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



    protected void closeSurveySaved()
    {
        int close712_tokan = tokan();

        DataTable dt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", " distinct oldpin, oldpin1, oldpin2, oldpin3,oldpin4, oldpin5, oldpin6, oldpin7, oldpin8, oldsurvey, oldtenure, oldunit, oldculti_area, oldassessment, potkharaba, oldna_area_h,oldna_assessment,oldarea_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and trans_no='" + close712_tokan + "' and  mut_no =0 and oldsurvey <>'' ", "");
        if (dt != null && dt.Rows.Count > 0)
        {
            gdvClosesurvey.DataSource = dt.DefaultView;
            gdvClosesurvey.DataBind();

            pnlgdvSavedClosesurvey.Visible = true;
            lblSavedclose712Disp.Visible = true;

            Session["ClosedSurveySaved"] = dt;

        }
        else
        {
            gdvClosesurvey.DataSource = dt.DefaultView;
            gdvClosesurvey.DataBind();
            string popupScript2 = "<script language='javascript'>alert('आदेशाने ७/१२ बंद करण्यासाठी साठविण्यात आलेले नाहीत.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }

    protected void openSurveySaved()
    {
        int close712_tokan = tokan();
        btnOpenSurveySavedBack.Enabled = true;
        btnOpenSurveySavedBack.Visible = true;
        DataTable dt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey, newtenure_code, newtenure, newunit_code, newunit,newculti_area, newassessment, newpotkharaba, newna_area_h, newna_assessment,  newarea_type_code, newarea_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and trans_no='" + close712_tokan + "' and      mut_no =0 and  newsurvey <>''", "");
        if (dt != null && dt.Rows.Count > 0)
        {
            gdvNewSurveySaved.DataSource = dt.DefaultView;
            gdvNewSurveySaved.DataBind();
            Session["OpenSurveySaved"] = dt;
            pnlgdvOpensurvey.Visible = true;
            lblSavedOpen712Disp.Visible = true;
        }
        else
        {
            string popupScript2 = "<script language='javascript'>alert('आदेशाने नवीन पोट हिस्सा तयार करण्यासाठी साठविण्यात आलेले नाहीत.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
            return;
        }
    }
    protected void gdvNewSurveySaved_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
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
                            try
                            {
                                int i = e.RowIndex + gdvNewSurveySaved.PageIndex * gdvNewSurveySaved.PageSize;


                                DataTable dt = (DataTable)Session["OpenSurveySaved"];
                                int j = obj.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "ccode='" + Convert.ToString(Session["ccode"]) + "' and newsurvey='" + Convert.ToString(dt.Rows[i]["newsurvey"]) + "'  and mut_no = 0  and open_decl=false ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                j = obj.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dt.Rows[i]["newpin"]) + "' and pin1='" + Convert.ToString(dt.Rows[i]["newpin1"]) + "' and pin2='" + Convert.ToString(dt.Rows[i]["newpin2"]) + "' and pin3='" + Convert.ToString(dt.Rows[i]["newpin3"]) + "' and pin4='" + Convert.ToString(dt.Rows[i]["newpin4"]) + "' and pin5='" + Convert.ToString(dt.Rows[i]["newpin5"]) + "' and pin6='" + Convert.ToString(dt.Rows[i]["newpin6"]) + "' and pin7='" + Convert.ToString(dt.Rows[i]["newpin7"]) + "'  and pin8='" + Convert.ToString(dt.Rows[i]["newpin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                dbTransaction.Commit();
                                openSurveySaved();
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


    protected void areaVerify()
    {
        int close712_tokan = tokan();
        Decimal totalareaH = 0,  totalareaR = 0;

        DataTable dtAreaH = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "sum(case when  oldunit_code=1 then oldculti_area  else  oldculti_area/100     end ) as oldculti_area ,      sum(case when  oldunit_code=1 then potkharaba   else  potkharaba/100    end ) as potkharaba ,sum(case when  oldunit_code=1 then oldna_area_h   else  oldna_area_h/100     end ) as oldna_area_h ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no='" + close712_tokan + "'", "");
        if (dtAreaH != null && dtAreaH.Rows.Count > 0)
        {
            totalareaH = Convert.ToDecimal(dtAreaH.Rows[0]["oldculti_area"]) + Convert.ToDecimal(dtAreaH.Rows[0]["oldna_area_h"]) + Convert.ToDecimal(dtAreaH.Rows[0]["potkharaba"]);
            totalareaH = decimal.Round(totalareaH, 4);
        }
        DataTable dtAreaR = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "sum(case when  oldunit_code=1 then (oldculti_area*100 )  else  oldculti_area  end ) as oldculti_area ,sum(case when  oldunit_code=1 then potkharaba*100 else  potkharaba end ) as potkharaba ,sum(case when  oldunit_code=1 then oldna_area_h*100  else oldna_area_h end ) as oldna_area_h ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no='" + close712_tokan + "'", "");
        if (dtAreaR != null && dtAreaR.Rows.Count > 0)
        {
            totalareaR = Convert.ToDecimal(dtAreaR.Rows[0]["oldculti_area"]) + Convert.ToDecimal(dtAreaR.Rows[0]["oldna_area_h"]) + Convert.ToDecimal(dtAreaR.Rows[0]["potkharaba"]);
            totalareaR = decimal.Round(totalareaR, 4);
        }
        int cnt_new712 = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", " (Case when count(*) isnull then 0 else count(*) end)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  newsurvey <>'' and  oldsurvey = ''", "");
        if (cnt_new712 == 0)
        {
            string popupScript = "<script language='javascript'>alert('आदेशातील सर्व नवीन सर्व्हे क्रमांक तयार करणे आवश्यक आहे. त्यानंतर आदेशातील सर्व नवीन सर्व्हे क्रमांक तयार करण्यासाठी साठविल्याची घोषणा करता यईल याची नोंद घ्यावी.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
        else
        {
            DataTable newsurveydt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", " distinct ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey,newunit_code, newunit,newculti_area, newassessment, newpotkharaba, newna_area_h, newna_assessment, newarea_type_code, newarea_type ", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and trans_no='" + close712_tokan + "' and newsurvey <>'' and oldsurvey ='' and  open_decl=false  and mut_no =0", "");
            if (newsurveydt != null && newsurveydt.Rows.Count > 0)
            {
                decimal savedNewAreaHtoR = 0, savedNewAreaH = 0;
                for (int i = 0; i < newsurveydt.Rows.Count; i++)
                {
                    if (Convert.ToString(newsurveydt.Rows[i]["newunit_code"]) == "1")
                    {
                        savedNewAreaHtoR += Convert.ToDecimal(newsurveydt.Rows[i]["newculti_area"]) * 100;
                        savedNewAreaHtoR += Convert.ToDecimal(newsurveydt.Rows[i]["newpotkharaba"]) * 100;

                        savedNewAreaH += Convert.ToDecimal(newsurveydt.Rows[i]["newculti_area"]);
                        savedNewAreaH += Convert.ToDecimal(newsurveydt.Rows[i]["newpotkharaba"]);

                    }
                    if (Convert.ToString(newsurveydt.Rows[i]["newunit_code"]) == "2")
                    {


                        savedNewAreaHtoR += Convert.ToDecimal(newsurveydt.Rows[i]["newna_area_h"]);
                        savedNewAreaH += Convert.ToDecimal(newsurveydt.Rows[i]["newna_area_h"]) / 100;
                    }

                }
                savedNewAreaH = decimal.Round(savedNewAreaH, 4);
                if (Convert.ToDecimal(savedNewAreaH) == Convert.ToDecimal(totalareaH))
                {
                
                        Session["status"] = "Ok";
                }
                else
                {
                    Session["status"] = string.Empty;
                    string popupScript = "<script language='javascript'>alert('आदेशातील बंद केलेले ७/१२ व नवीन सर्व्हे क्रमांक यांच्या क्षेत्रामध्ये तफावत आहे. आदेशातील सर्व नवीन सर्व्हे क्रमांक तयार करणे आवश्यक आहे. त्यानंतरच आदेशातील सर्व नवीन सर्व्हे क्रमांक तयार करण्यासाठी साठविल्याची घोषणा करता येईल याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
                savedNewAreaHtoR = decimal.Round(savedNewAreaHtoR, 4);
                if ( Convert.ToDecimal(savedNewAreaHtoR) == Convert.ToDecimal(totalareaR ))
                {
                    Session["status"] = "Ok";
                        
                }
                else
                {
                    decimal diff = 0;
                    if (Convert.ToDecimal(savedNewAreaHtoR) > Convert.ToDecimal(totalareaR))
                    {
                         diff = Convert.ToDecimal(savedNewAreaHtoR) - Convert.ToDecimal(totalareaR);
                    }
                    else if ( Convert.ToDecimal(totalareaR)   > Convert.ToDecimal(savedNewAreaHtoR) )
                    {
                       diff = Convert.ToDecimal(totalareaR) - Convert.ToDecimal(savedNewAreaHtoR);
                    }

                    if (diff <= 0.01M)
                    {
                        Session["status"] = "Ok";
                    }
                    else
                    {
                        Session["status"] = string.Empty;
                        string popupScript = "<script language='javascript'>alert('आदेशातील बंद केलेले ७/१२ व नवीन सर्व्हे क्रमांक यांच्या क्षेत्रामध्ये तफावत आहे. आदेशातील सर्व नवीन सर्व्हे क्रमांक तयार करणे आवश्यक आहे. त्यानंतरच आदेशातील सर्व नवीन सर्व्हे क्रमांक तयार करण्यासाठी साठविल्याची घोषणा करता येईल याची नोंद घ्यावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                }
                
            }
        }
    }

    protected int tokan()
    {
        int close712_tokan = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "(Case when max(trans_no) isnull then 0 else max(trans_no) end)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  open_decl=true and approval_flag=true ", "");
        if (close712_tokan == 0)
        {
            close712_tokan = 1;
            return close712_tokan;
        }
        else
        {
            close712_tokan += 1;
            return close712_tokan;
        }
    }


    private void createTbl(ref DataTable TableName, string colName, int Number_cols)
    {
        try
        {
            //[-- this function is to create table --]
            string[] strSplitArr = colName.Split(',');
            TableName.Columns.Clear();
            for (int i = 0; i < Number_cols; i++)
                TableName.Columns.Add(strSplitArr[i]);
            TableName.AcceptChanges();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            // ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);

        }
    }


    private void BindGrid(DataTable ds, GridView gdvForm7Khata, int pageindex)
    {
        try
        {
            if (ds.Rows.Count > 0)
            {
                int pagesize = gdvForm7Khata.PageSize;
                pageindex = pageindex + 1;
                gdvForm7Khata.DataSource = ds;
                gdvForm7Khata.DataBind();
                int i = 0;
                //foreach (DataRow dr in ds.Rows)
                //{
                //    if ((pageindex == 1 && i < pagesize) || (i > pagesize * (pageindex - 1) && i <= (pageindex) * pagesize))
                //    {
                //        if (Convert.ToString(dr["is_khata_selected"]).Trim() != string.Empty)
                //        {
                //            CheckBox chkSelect = (CheckBox)gdvForm7Khata.Rows[(i % 10)].FindControl("chkSelect");
                //            //Label is_khata_selected = (Label)dgvVillageSelection.Rows[i].FindControl("is_khata_selected");
                //            if (Convert.ToString(dr["is_khata_selected"]) == "Y")
                //                chkSelect.Checked = true;
                //            else
                //                chkSelect.Checked = false;
                //        }
                //    }
                //    i++;
                //}
                gdvForm7Khata.Visible = true;
                Session["ds"] = ds;
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void drpOfficersTypes_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpOfficersTypes.SelectedIndex == 0)
        {
            lblSelectedAadeshtype.Text = string.Empty;
            string popupScript = "<script language='javascript'>alert('सक्षम अधिकारी निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }

        lblselectedOfficer.Text = drpOfficersTypes.SelectedItem.Text;
        lblselectedOfficer.Visible = true;
       
    }
    protected void rbtnSelectChoise_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (rbtnSelectChoise.SelectedValue == "0")
            {
                pnlCreate.Visible = true;
                pnlRevertBack.Visible = false;
            }
            else
            {
                pnlCreate.Visible = false;
                pnlRevertBack.Visible = true;

                bindMutNo();

                //DataTable dtMutno = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister ", " distinct mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  mut_type =118 and mut_status_code=0 and certi_inti_date is not null  and mut_no not in  ( select distinct old_mut_no from  " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey_revert  WHERE ccode='" + Convert.ToString(Session["ccode"]) + "'   )", "mut_no");
                //if (dtMutno != null && dtMutno.Rows.Count > 0)
                //{
                //    ddlMutNO.DataSource = dtMutno.DefaultView;
                //    ddlMutNO.DataTextField = dtMutno.Columns["mut_no"].ToString();
                //    ddlMutNO.DataValueField = dtMutno.Columns["mut_no"].ToString();
                //    ddlMutNO.DataBind();

                //    ddlMutNO.Items.Insert(0, "--निवडा--");
                //    ddlMutNO.SelectedIndex = 0;
                //}
            }

            reset();
        }
        catch (Exception ex)
        {
            
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }


    }
    protected void gridMutationDetails_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {

    }
    protected void ddlMutNO_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddlMutNO.SelectedIndex>0)
        {

          

            lblSelectedMutNo.Text = ddlMutNO.SelectedItem.Text.ToString();


            


           

            ////int revertClosedSurvey = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  close_decl=true and  mut_no = '" + ddlMutNO.SelectedItem.Text.ToString() + "' ", "");
            ////if (revertClosedSurvey > 0)
            ////{
            ////    gdvClosesurvey.Columns[9].Visible = false;
            ////}


            DataTable dtrevertClosedSurvey = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", " distinct oldpin pin, oldpin1 pin1, oldpin2 pin2, oldpin3 pin3,oldpin4 pin4, oldpin5 pin5, oldpin6 pin6, oldpin7 pin7, oldpin8 pin8, oldsurvey survey, oldtenure tenure,oldtenure_code tenure_code, oldunit unit, oldunit_code unit_code, oldculti_area culti_area, oldassessment assessment, potkharaba, oldna_area_h na_area_h,oldna_assessment na_assessment,oldarea_type area_type,oldarea_type_code area_type_code,'बंद' status ,'चालु' newstatus", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no = '" + ddlMutNO.SelectedItem.Text.ToString() + "' and oldsurvey <>'' ", "");
            if (dtrevertClosedSurvey != null && dtrevertClosedSurvey.Rows.Count > 0)
            {
                DataTable dtrevertOpenSurvey = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", " distinct newpin pin, newpin1 pin1, newpin2 pin2, newpin3 pin3, newpin4 pin4, newpin5 pin5, newpin6 pin6,newpin7 pin7, newpin8 pin8, newsurvey survey, newtenure tenure,newtenure_code tenure_code, newunit unit, newunit_code unit_code,newculti_area culti_area, newassessment assessment, newpotkharaba potkharaba, newna_area_h na_area_h, newna_assessment na_assessment, newarea_type area_type , newarea_type_code area_type_code,'चालु' status,'बंद' newstatus", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no = '" + ddlMutNO.SelectedItem.Text.ToString() + "' and  newsurvey <>''", "");
                 if(dtrevertOpenSurvey != null && dtrevertOpenSurvey.Rows.Count > 0)
                 {
                     dtrevertClosedSurvey.Merge(dtrevertOpenSurvey);
                 }

                 for (int i = 0; i < dtrevertClosedSurvey.Rows.Count;i++)
                 {
                     int otherMutCert = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi ", " Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(dtrevertClosedSurvey.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dtrevertClosedSurvey.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dtrevertClosedSurvey.Rows[i]["pin2"]) + "' and   pin3='" + Convert.ToString(dtrevertClosedSurvey.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dtrevertClosedSurvey.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dtrevertClosedSurvey.Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dtrevertClosedSurvey.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dtrevertClosedSurvey.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dtrevertClosedSurvey.Rows[i]["pin8"]) + "' and  mut_no > '" + ddlMutNO.SelectedItem.Text.ToString() + "' and or_code4 =2 and or_code1<>'4'  ", "");

                     if (otherMutCert > 0)
                     {
                         string popupScript2 = "<script language='javascript'>alert(' सर्व्हे  क्रमांक  " + Convert.ToString(dtrevertClosedSurvey.Rows[i]["survey"]) + "  वर, फेरफार क्रमांक  " + ddlMutNO.SelectedItem.Text.ToString() + " नंतर  पुढील फेरफार  प्रमाणित केले असल्याने सदर फेरफार प्रकार घेता येणार नाही याची नोंद घ्यावी.');</script>";
                         ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                         return;
                     }
                 }


                     gdvRevertClosedSurvey.DataSource = dtrevertClosedSurvey.DefaultView;
                gdvRevertClosedSurvey.DataBind();





                pnlgdvRevertClosedSurvey.Visible = true;
                lblSavedclose712Disp.Visible = true;
                lblgdvRevertClosedOpenSurvey.Visible = true;

                Session["RevertClosedSurveySaved"] = dtrevertClosedSurvey;

                DataTable dtOrderReason = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_gen ", " distinct gen_type,gen_name", "gen_type=1 and mut_type=6", "gen_type");
                if (dtOrderReason != null && dtOrderReason.Rows.Count > 0)
                {

                    ddlRevertMutationReason.DataSource = dtOrderReason.DefaultView;
                    ddlRevertMutationReason.DataTextField = dtOrderReason.Columns["gen_name"].ToString();
                    ddlRevertMutationReason.DataValueField = dtOrderReason.Columns["gen_type"].ToString();
                    ddlRevertMutationReason.DataBind();
                    ddlRevertMutationReason.Items.Insert(0, "---निवडा---");
                    ddlRevertMutationReason.Enabled = true;
                }

            }
            else
            {
                gdvRevertClosedSurvey.DataSource = dtrevertClosedSurvey.DefaultView;
                gdvRevertClosedSurvey.DataBind();
                string popupScript2 = "<script language='javascript'>alert('आदेशाने ७/१२ बंद करण्यासाठी साठविण्यात आलेले नाहीत.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript2);
                return;
            }



        }
    }
    protected void gdvRevertClosedSurvey_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {

    }
    protected void gdvRevertClosedSurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        try
        {
            gdvRevertClosedSurvey.PageIndex = e.NewPageIndex;
            this.BindGrid(((DataTable)Session["RevertClosedSurveySaved"]), gdvRevertClosedSurvey, e.NewPageIndex);
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void gdvRevertClosedSurvey_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }



    protected void btnUpload_Click(object sender, EventArgs e)
    {


        

            if (txtRevertOrderNo.Text == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('आदेश क्रमांक निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }


            if (fu1.HasFile)  //fileupload control contains a file  
            {
                try
                {

                    if (fu1.FileName.Split('.')[1].ToUpper() == "PDF")
                    {
                        if (!IsFIleExist(CreateDirectory() + fu1.FileName))
                        {
                            if (Math.Round(Convert.ToDecimal(fu1.PostedFile.ContentLength / 1024), 0) <= 300)
                            {
                                fu1.SaveAs(CreateDirectory() + fu1.FileName);          // file path where you want to upload 


                                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DistCode"])].ConnectionString.ToString();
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
                                                // " + Convert.ToString(Session["UserName"]) + "'
                                                //   lblmsg.ForeColor = System.Drawing.Color.Green;
                                                con.funInserSingleValueSevarthID(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["SchemaName"]) + ".tbl_order_revert_files", "dist_code, taluka_code, ccode,trans_no, old_mut_no, file_name, file_time,maker_sevarthid,document_upload_role,order_no", "'" + Convert.ToString(Session["DistCode"]) + "','" + Convert.ToString(Session["TalukaCode"]) + "','" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(lblParshisht.Text) + ",'" + Convert.ToString(ddlMutNO.SelectedItem.Text) + "','" + fu1.FileName + "',now(),'" + Convert.ToString(Session["username"]) + "','1', '"+Convert.ToString(txtRevertOrderNo.Text)+ "'", Convert.ToString(Session["username"]), ref dbCommand);
                                                //   lblmsg.Text = "File Uploaded Sucessfully !! ";// +Math.Round(Convert.ToDecimal(fu1.PostedFile.ContentLength / 1024), 0).ToString() + " kb";     // get the size of the uploaded file  

                                                string popupScript = "<script language='javascript'>alert('File Uploaded Sucessfully..!!');</script>";
                                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                                dbTransaction.Commit();
                                                bindgrid();
                                                btnRevertDeal.Enabled = true;
                                            }
                                            catch (Exception ex)
                                            {
                                                string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
                                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                                return;
                                            }
                                        }
                                    }
                                    connection.Close();
                                }


                            }
                            else
                            {
                                //lblmsg.ForeColor = System.Drawing.Color.Red;
                                //lblmsg.Text = "File size should be less than 300KB";

                                string popupScript = "<script language='javascript'>alert('File size should be less than 300KB');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }

                        }
                        else
                        {
                            //lblmsg.ForeColor = System.Drawing.Color.Red;
                            //lblmsg.Text = "File already exist.";

                            string popupScript = "<script language='javascript'>alert('File already exist.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                    }
                    else
                    {
                        //lblmsg.ForeColor = System.Drawing.Color.Red;
                        //lblmsg.Text = "Upload only supports png,jpeg,jpg and pdf files";

                        string popupScript = "<script language='javascript'>alert('Upload only supports png,jpeg,jpg and pdf files.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    //lblmsg.ForeColor = System.Drawing.Color.Red;
                    //lblmsg.Text = "File Not Uploaded!!" + ex.Message.ToString();

                    string popupScript = "<script language='javascript'>alert('File Not Uploaded " + ex.Message + "');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
            else
            {
                //lblmsg.ForeColor = System.Drawing.Color.Red;
                //lblmsg.Text = "Please Select File and Upload Again";

                string popupScript = "<script language='javascript'>alert('Please Select File and Upload Again.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
       
    


    public string CreateDirectory()
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];

        // string drive = "C:";
        string startPath;

        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Order Revert  Documents\\" + Convert.ToString(lblParshisht.Text) + "\\" + Convert.ToString(ddlMutNO.SelectedItem.Text) + "\\";

        if (!Directory.Exists(startPath.ToLower()))
            Directory.CreateDirectory(startPath);
        return startPath;
    }

    public bool IsFIleExist(string path)
    {
        if (File.Exists(path.ToLower()))
            return true;
        else
            return false;
    }


    void bindgrid()
    {
        if (Convert.ToString(lblParshisht.Text) != string.Empty)
        {

            DataSet ds = con.funReturnDataSet(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["SchemaName"]) + ".tbl_order_revert_files", "dist_code, taluka_code, ccode, trans_no,old_mut_no, file_name, file_time,maker_sevarthid,order_no,'' as check", "ccode='" + Convert.ToString(Session["ccode"]) + "' and old_mut_no='" + Convert.ToString(ddlMutNO.SelectedItem.Text) + "' and order_no='" + txtRevertOrderNo.Text.ToString() + "'", "");

            grd1.DataSource = ds;
            grd1.DataBind();

            Session["ds"] = ds;

            if (ds != null && ds.Tables[0].Select("maker_sevarthid='" + Convert.ToString(Session["UserName"]) + "'").Length >= 10)
            {
                fu1.Enabled = false;
                btnUpload.Enabled = false;
                //lblmsg.ForeColor = System.Drawing.Color.Red;
                //lblmsg.Text = "You can only upload 5 files for one mutation";

                string popupScript = "<script language='javascript'>alert('You can only upload 10 files for one mutation.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            else
            {

                fu1.Enabled = true;
                btnUpload.Enabled = true;

            }
        }
    }
    protected void grd1_SelectedIndexChanged(object sender, EventArgs e)
    {

        String fileName = ((Label)grd1.Rows[grd1.SelectedIndex].FindControl("lblfilename")).Text;
        String lblmutno = ((Label)grd1.Rows[grd1.SelectedIndex].FindControl("lblmutno")).Text;

        //int cnt1 = con.funReturnSingleValueInt(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["SchemaName"]) + ".mut_checklist", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and ntf_id=" + Convert.ToInt64(lblNtfId.Text.ToString()) + " ", "");
        //if (cnt1 == 0)
        //{


        int cnt = con.funReturnSingleValueInt(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["SchemaName"]) + ".tbl_order_revert_files", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and order_no='" + Convert.ToString(lblmutno) + "' and maker_sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'", "");
        if (cnt > 0)
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DistCode"])].ConnectionString.ToString();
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
                            con.funDeleteRecordSevarthID(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["SchemaName"]) + ".tbl_order_revert_files", "ccode='" + Convert.ToString(Session["ccode"]) + "' and order_no='" + Convert.ToString(lblmutno) + "'  and maker_sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            dbTransaction.Commit();
                        }
                        catch (Exception ex)
                        {

                            string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                }
                connection.Close();
            }


            if (File.Exists(CreateDirectory() + fileName))
                File.Delete(CreateDirectory() + fileName);

            bindgrid();
        }
        else
        {
            string errormsg = "This file is not uploaded by you, so you can not delete this file.";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Popup", "alert('" + errormsg + "');", true);
            return;




        }
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        
            int rno = 0;

            int rowcount = grd1.Rows.Count;

            while (rowcount > 0)
            {
                if (((CheckBox)grd1.Rows[rno].FindControl("CheckBox1")).Checked)
                {
                    Session["docpath"] = CreateDirectory() + ((Label)grd1.Rows[rno].FindControl("lblfilename")).Text;



                    ((DataSet)Session["ds"]).Tables[0].Rows[rno]["check"] = "Y";
                }
                rno++;
                rowcount--;
            }


            ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));

      
    }
    protected void btnRevertDeal_Click(object sender, EventArgs e)
    {
        //string mutDate = con.ConvertDateToddMMyyyyFormat();
        

        btnRevertFerfarCreation.Enabled = true;
        txtRevertAddDeal.Enabled = true;
        txtRevertTalathiRemark.Enabled = true;
        string mutDate = obj.funReturnDateDMY();

        txtRevertDeal.Text = "नोंदीचा प्रकार : आदेशाने नवीन पोटहिस्से बंद करून आदेशाने नवीन पोटहिस्से तयार करणे\n" + "फेरफाराचा दिनांक : " + Convert.ToString(mutDate) + "\n" + "माहिती मिळालेचा दिनांक : " + Convert.ToString(mutDate) + "\n";
      txtRevertDeal.Text += "सक्षम अधिकारी " + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Text) + " ";
      txtRevertDeal.Text += "यांनी त्यांचे कडील आदेश क्रमांक  : " + txtRevertOrderNo.Text.ToString().Trim() + "/" + System.DateTime.Now.Year + " आदेश दिनांक : " + (txtRevertOrderDate.Text.ToString()) + " अन्वये आदेश दिल्याने, त्याप्रमाणे  " + ddlMutNO.SelectedItem.Text.ToString() + " या फेरफाराने यापूर्वी तयार केलेले नवीन पोटहिस्से बंद करून, बंद केलेले मूळ ७/१२ पुन्हा चालू करण्याचे आदेश झाले असल्याने\n";

      DataTable dt = (DataTable)Session["RevertClosedSurveySaved"];
        for(int i=0; i < dt.Rows.Count; i++)
        {
            if (Convert.ToString(dt.Rows[i]["unit"]) == "हे.आर.चौ.मी")
            {
              //  txtRevertDeal.Text += "सर्व्हे क्रमांक: " + Convert.ToString(dt.Rows[i]["survey"]) + "\t लागवडीयोग्य क्षेत्र: " + Convert.ToString(dt.Rows[i]["culti_area"]) + "\t एकक:" + Convert.ToString(dt.Rows[i]["unit"]) + "\t पोटखराब क्षेत्र:" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "\t स्थितीबदल:" + Convert.ToString(dt.Rows[i]["newstatus"]) + "\n";
                txtRevertDeal.Text += "सर्व्हे क्रमांक: " + Convert.ToString(dt.Rows[i]["survey"]) + "\t लागवडीयोग्य क्षेत्र: " + Convert.ToString(dt.Rows[i]["culti_area"]) + "\t एकक:" + Convert.ToString(dt.Rows[i]["unit"]) + "\t पोटखराब क्षेत्र:" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "\t" + Convert.ToString(dt.Rows[i]["newstatus"]) + " करणे\n";
            }
            else
            {
              //  txtRevertDeal.Text += "सर्व्हे क्रमांक: " + Convert.ToString(dt.Rows[i]["survey"]) + "\t एन.ए. क्षेत्र: " + Convert.ToString(dt.Rows[i]["na_area_h"]) + "\t एकक:" + Convert.ToString(dt.Rows[i]["unit"]) + "\t स्थितीबदल:" + Convert.ToString(dt.Rows[i]["newstatus"]) +  "\n";
                txtRevertDeal.Text += "सर्व्हे क्रमांक: " + Convert.ToString(dt.Rows[i]["survey"]) + "\t एन.ए. क्षेत्र: " + Convert.ToString(dt.Rows[i]["na_area_h"]) + "\t एकक:" + Convert.ToString(dt.Rows[i]["unit"]) + "\t" + Convert.ToString(dt.Rows[i]["newstatus"]) + " करणे\n";
            }
        }

        txtRevertDeal.Text += "साठी वरील आदेशा प्रमाणे फेरफार नोंद घेतली.\n";
    }
    protected void btnRevertCancel_Click(object sender, EventArgs e)
    {
        try
        {
            reset();
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void btnRevertFerfarCreation_Click(object sender, EventArgs e)
    {


        if (Convert.ToInt32(ddlRevertMutationReason.SelectedIndex) == 0)
        {
            string popupScript = "<script language='javascript'>alert('फेरफाराचे कारण निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;

        }

        if (Convert.ToInt32(ddlRevertOrderOfficer.SelectedIndex) == 0)
        {
            string popupScript = "<script language='javascript'>alert('सक्षम अधिकारी निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;

        }

        if (Convert.ToString(txtRevertTalathiRemark.Text) == string.Empty)
        {
            string popupScript = "<script language='javascript'>alert('ग्राम महसूल अधिकारी शेरा भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;

        }

        if (Convert.ToString(txtRevertOrderDate.Text) == string.Empty)
        {
            string popupScript = "<script language='javascript'>alert('आदेश दिनांक निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;

        }


        if (Convert.ToString(txtRevertOrderNo.Text) == string.Empty)
        {
            string popupScript = "<script language='javascript'>alert('आदेश क्रमांक भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;

        }




        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);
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
                        //Set lock
                        con.funReturnstring_forUpdate((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", (string)Session["ccode"], ref dbCommand);

                        string orderdate = con.ConvertDateToddMMyyyyFormat(txtRevertOrderDate.Text.Trim());


                        int mut_no = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_village_census", "mut_no +1 ", "ccode='" + Session["ccode"] + "'", "");

                        DataTable dt = (DataTable)Session["RevertClosedSurveySaved"];
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (Convert.ToString(dt.Rows[i]["newstatus"]) == "बंद")
                            {
                                if (Convert.ToString(dt.Rows[i]["unit"]) == "हे.आर.चौ.मी")
                                {
                                    //con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey_revert", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,oldtenure_code,oldtenure,oldunit_code,oldunit,oldculti_area,oldassessment, potkharaba,oldarea_type_code,oldarea_type,old_mut_no, mut_no, mut_type,mut_name, mut_reason, mut_reason_code, order_no, order_date, order_officer, order_officer_code, mut_deal, mut_deal_original, mut_deal_add, talathi_remark, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["survey"]) + "','" + Convert.ToString(dt.Rows[i]["tenure_code"]) + "', '" + Convert.ToString(dt.Rows[i]["tenure"]) + "','" + Convert.ToString(dt.Rows[i]["unit_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["unit"]) + "','" + Convert.ToString(dt.Rows[i]["culti_area"]) + "' , '" + Convert.ToString(dt.Rows[i]["assessment"]) + "','" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "','" + Convert.ToString(dt.Rows[i]["area_type_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["area_type"]) + "' , '" + Convert.ToString(lblSelectedMutNo.Text) + "','" + Convert.ToString(mut_no) + "','133','आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Text) + "','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Value) + "','" + Convert.ToString(txtRevertOrderNo.Text.ToString().Trim()) + "','" + Convert.ToString(txtRevertOrderDate.Text) + "','" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Text) + "', '" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Value) + "', ' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "' , '" + Convert.ToString(txtRevertDeal.Text.Trim()) + "','" + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "', '" + Convert.ToString(txtRevertTalathiRemark.Text.Trim()) + "', '" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey_revert", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,oldtenure_code,oldtenure,oldunit_code,oldunit,oldculti_area,oldassessment, potkharaba,oldarea_type_code,oldarea_type,old_mut_no, mut_no, mut_type,mut_name, mut_reason, mut_reason_code, order_no, order_date, order_officer, order_officer_code, mut_deal, mut_deal_original, mut_deal_add, talathi_remark, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["survey"]) + "','" + Convert.ToString(dt.Rows[i]["tenure_code"]) + "', '" + Convert.ToString(dt.Rows[i]["tenure"]) + "','" + Convert.ToString(dt.Rows[i]["unit_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["unit"]) + "','" + Convert.ToString(dt.Rows[i]["culti_area"]) + "' , '" + Convert.ToString(dt.Rows[i]["assessment"]) + "','" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "','" + Convert.ToString(dt.Rows[i]["area_type_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["area_type"]) + "' , '" + Convert.ToString(lblSelectedMutNo.Text) + "','" + Convert.ToString(mut_no) + "','133','आदेशाने नवीन पोटहिस्से बंद करून आदेशाने नवीन पोटहिस्से तयार करणे','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Text) + "','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Value) + "','" + Convert.ToString(txtRevertOrderNo.Text.ToString().Trim()) + "','" + orderdate + "','" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Text) + "', '" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Value) + "', ' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "' , '" + Convert.ToString(txtRevertDeal.Text.Trim()) + "','" + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "', '" + Convert.ToString(txtRevertTalathiRemark.Text.Trim()) + "', '" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }
                                else
                                {
                                   // con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey_revert", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,oldtenure_code,oldtenure,oldunit_code,oldunit,oldna_area_h, oldna_assessment,oldarea_type_code,oldarea_type,old_mut_no, mut_no, mut_type,mut_name, mut_reason, mut_reason_code, order_no, order_date, order_officer, order_officer_code, mut_deal, mut_deal_original, mut_deal_add, talathi_remark, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["survey"]) + "','" + Convert.ToString(dt.Rows[i]["tenure_code"]) + "', '" + Convert.ToString(dt.Rows[i]["tenure"]) + "','" + Convert.ToString(dt.Rows[i]["unit_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["unit"]) + "','" + Convert.ToString(dt.Rows[i]["na_area_h"]) + "','" + Convert.ToString(dt.Rows[i]["na_assessment"]) + "' , '" + Convert.ToString(dt.Rows[i]["area_type_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["area_type"]) + "' , '" + Convert.ToString(lblSelectedMutNo.Text) + "','" + Convert.ToString(mut_no) + "','133','आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Text) + "','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Value) + "','" + Convert.ToString(txtRevertOrderNo.Text.ToString().Trim()) + "','" + Convert.ToString(txtRevertOrderDate.Text) + "','" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Text) + "', '" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Value) + "', ' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "' , '" + Convert.ToString(txtRevertDeal.Text.Trim()) + "','" + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "', '" + Convert.ToString(txtRevertTalathiRemark.Text.Trim()) + "','" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey_revert", "ccode,oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,oldsurvey,oldtenure_code,oldtenure,oldunit_code,oldunit,oldna_area_h, oldna_assessment,oldarea_type_code,oldarea_type,old_mut_no, mut_no, mut_type,mut_name, mut_reason, mut_reason_code, order_no, order_date, order_officer, order_officer_code, mut_deal, mut_deal_original, mut_deal_add, talathi_remark, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["survey"]) + "','" + Convert.ToString(dt.Rows[i]["tenure_code"]) + "', '" + Convert.ToString(dt.Rows[i]["tenure"]) + "','" + Convert.ToString(dt.Rows[i]["unit_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["unit"]) + "','" + Convert.ToString(dt.Rows[i]["na_area_h"]) + "','" + Convert.ToString(dt.Rows[i]["na_assessment"]) + "' , '" + Convert.ToString(dt.Rows[i]["area_type_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["area_type"]) + "' , '" + Convert.ToString(lblSelectedMutNo.Text) + "','" + Convert.ToString(mut_no) + "','133','आदेशाने नवीन पोटहिस्से बंद करून आदेशाने नवीन पोटहिस्से तयार करणे','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Text) + "','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Value) + "','" + Convert.ToString(txtRevertOrderNo.Text.ToString().Trim()) + "','" + orderdate + "','" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Text) + "', '" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Value) + "', ' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "' , '" + Convert.ToString(txtRevertDeal.Text.Trim()) + "','" + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "', '" + Convert.ToString(txtRevertTalathiRemark.Text.Trim()) + "','" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }
                                    con.funInserSingleValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3,or_code4", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(mut_no) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "',63,1", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    con.funInserSingleValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,deal_text", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(mut_no) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "', ' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            else if (Convert.ToString(dt.Rows[i]["newstatus"]) == "चालु")
                            {
                                if (Convert.ToString(dt.Rows[i]["unit"]) == "हे.आर.चौ.मी")
                                {
                                    //obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey_revert", " ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey,newtenure_code,newtenure,newunit_code, newunit, newculti_area, newassessment, newpotkharaba,newarea_type_code,newarea_type,old_mut_no, mut_no, mut_type,mut_name, mut_reason, mut_reason_code, order_no, order_date, order_officer, order_officer_code, mut_deal, mut_deal_original, mut_deal_add, talathi_remark,  talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["survey"]) + "','" + Convert.ToString(dt.Rows[i]["tenure_code"]) + "', '" + Convert.ToString(dt.Rows[i]["tenure"]) + "','" + Convert.ToString(dt.Rows[i]["unit_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["unit"]) + "','" + Convert.ToString(dt.Rows[i]["culti_area"]) + "' , '" + Convert.ToString(dt.Rows[i]["assessment"]) + "','" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "','" + Convert.ToString(dt.Rows[i]["area_type_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["area_type"]) + "'  , '" + Convert.ToString(lblSelectedMutNo.Text) + "','" + Convert.ToString(mut_no) + "','133','आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Text) + "','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Value) + "','" + Convert.ToString(txtRevertOrderNo.Text.ToString().Trim()) + "','" + Convert.ToString(txtRevertOrderDate.Text) + "','" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Text) + "', '" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Value) + "', ' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "' , '" + Convert.ToString(txtRevertDeal.Text.Trim()) + "','" + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "', '" + Convert.ToString(txtRevertTalathiRemark.Text.Trim()) + "', '" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey_revert", " ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey,newtenure_code,newtenure,newunit_code, newunit, newculti_area, newassessment, newpotkharaba,newarea_type_code,newarea_type,old_mut_no, mut_no, mut_type,mut_name, mut_reason, mut_reason_code, order_no, order_date, order_officer, order_officer_code, mut_deal, mut_deal_original, mut_deal_add, talathi_remark,  talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["survey"]) + "','" + Convert.ToString(dt.Rows[i]["tenure_code"]) + "', '" + Convert.ToString(dt.Rows[i]["tenure"]) + "','" + Convert.ToString(dt.Rows[i]["unit_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["unit"]) + "','" + Convert.ToString(dt.Rows[i]["culti_area"]) + "' , '" + Convert.ToString(dt.Rows[i]["assessment"]) + "','" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "','" + Convert.ToString(dt.Rows[i]["area_type_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["area_type"]) + "'  , '" + Convert.ToString(lblSelectedMutNo.Text) + "','" + Convert.ToString(mut_no) + "','133','आदेशाने नवीन पोटहिस्से बंद करून आदेशाने नवीन पोटहिस्से तयार करणे','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Text) + "','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Value) + "','" + Convert.ToString(txtRevertOrderNo.Text.ToString().Trim()) + "','" + orderdate + "','" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Text) + "', '" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Value) + "', ' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "' , '" + Convert.ToString(txtRevertDeal.Text.Trim()) + "','" + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "', '" + Convert.ToString(txtRevertTalathiRemark.Text.Trim()) + "', '" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }
                                else
                                {
                                    //obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey_revert", " ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey,newtenure_code,newtenure, newunit_code,newunit, newna_area_h, newna_assessment,newarea_type_code,newarea_type,old_mut_no, mut_no, mut_type,mut_name, mut_reason, mut_reason_code, order_no, order_date, order_officer, order_officer_code, mut_deal, mut_deal_original, mut_deal_add, talathi_remark, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["survey"]) + "','" + Convert.ToString(dt.Rows[i]["tenure_code"]) + "', '" + Convert.ToString(dt.Rows[i]["tenure"]) + "','" + Convert.ToString(dt.Rows[i]["unit_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["unit"]) + "','" + Convert.ToString(dt.Rows[i]["na_area_h"]) + "','" + Convert.ToString(dt.Rows[i]["na_assessment"]) + "','" + Convert.ToString(dt.Rows[i]["area_type_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["area_type"]) + "' , '" + Convert.ToString(lblSelectedMutNo.Text) + "','" + Convert.ToString(mut_no) + "','133','आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Text) + "','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Value) + "','" + Convert.ToString(txtRevertOrderNo.Text.ToString().Trim()) + "','" + Convert.ToString(txtRevertOrderDate.Text) + "','" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Text) + "', '" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Value) + "', ' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "' , '" + Convert.ToString(txtRevertDeal.Text.Trim()) + "','" + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "', '" + Convert.ToString(txtRevertTalathiRemark.Text.Trim()) + "','" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_closesurveyopennewsurvey_revert", " ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey,newtenure_code,newtenure, newunit_code,newunit, newna_area_h, newna_assessment,newarea_type_code,newarea_type,old_mut_no, mut_no, mut_type,mut_name, mut_reason, mut_reason_code, order_no, order_date, order_officer, order_officer_code, mut_deal, mut_deal_original, mut_deal_add, talathi_remark, talathi_sevarthid,save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["survey"]) + "','" + Convert.ToString(dt.Rows[i]["tenure_code"]) + "', '" + Convert.ToString(dt.Rows[i]["tenure"]) + "','" + Convert.ToString(dt.Rows[i]["unit_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["unit"]) + "','" + Convert.ToString(dt.Rows[i]["na_area_h"]) + "','" + Convert.ToString(dt.Rows[i]["na_assessment"]) + "','" + Convert.ToString(dt.Rows[i]["area_type_code"]) + "' ,'" + Convert.ToString(dt.Rows[i]["area_type"]) + "' , '" + Convert.ToString(lblSelectedMutNo.Text) + "','" + Convert.ToString(mut_no) + "','133','आदेशाने नवीन पोटहिस्से बंद करून आदेशाने नवीन पोटहिस्से तयार करणे','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Text) + "','" + Convert.ToString(ddlRevertMutationReason.SelectedItem.Value) + "','" + Convert.ToString(txtRevertOrderNo.Text.ToString().Trim()) + "','" + orderdate + "','" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Text) + "', '" + Convert.ToString(ddlRevertOrderOfficer.SelectedItem.Value) + "', ' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "' , '" + Convert.ToString(txtRevertDeal.Text.Trim()) + "','" + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "', '" + Convert.ToString(txtRevertTalathiRemark.Text.Trim()) + "','" + Convert.ToString(Session["UserName"]) + "',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }


                                DataSet ds_names_brackted_with_close712 = con.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_khata", "*", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt.Rows[i]["pin"]) + "' and  pin1='" + Convert.ToString(dt.Rows[i]["pin1"]) + "'  and  pin2='" + Convert.ToString(dt.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt.Rows[i]["pin3"]) + "' and  pin4='" + Convert.ToString(dt.Rows[i]["pin4"]) + "' and  pin5='" + Convert.ToString(dt.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt.Rows[i]["pin6"]) + "'and  pin7='" + Convert.ToString(dt.Rows[i]["pin7"]) + "'  and  pin8='" + Convert.ToString(dt.Rows[i]["pin8"]) + "'  and khata_no<>'500001' and mut_no in ( select mut_no from " + (string)Session["SchemaName"] + ".form7_khata where ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + Convert.ToString(dt.Rows[i]["pin"]) + "' and  pin1='" + Convert.ToString(dt.Rows[i]["pin1"]) + "'  and  pin2='" + Convert.ToString(dt.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt.Rows[i]["pin3"]) + "' and  pin4='" + Convert.ToString(dt.Rows[i]["pin4"]) + "' and  pin5='" + Convert.ToString(dt.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt.Rows[i]["pin6"]) + "'and  pin7='" + Convert.ToString(dt.Rows[i]["pin7"]) + "'  and  pin8='" + Convert.ToString(dt.Rows[i]["pin8"]) + "'  and khata_no ='500001')", "");
                                if (ds_names_brackted_with_close712 != null && ds_names_brackted_with_close712.Tables.Count > 0 && ds_names_brackted_with_close712.Tables[0].Rows.Count > 0)
                                {

                                    con.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "mut_no=" + Convert.ToString(mut_no) + " and ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(dt.Rows[i]["pin"]) + "' and  pin1='" + Convert.ToString(dt.Rows[i]["pin1"]) + "'  and  pin2='" + Convert.ToString(dt.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt.Rows[i]["pin3"]) + "' and  pin4='" + Convert.ToString(dt.Rows[i]["pin4"]) + "' and  pin5='" + Convert.ToString(dt.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt.Rows[i]["pin6"]) + "'and  pin7='" + Convert.ToString(dt.Rows[i]["pin7"]) + "'  and  pin8='" + Convert.ToString(dt.Rows[i]["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    con.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "mut_no=" + Convert.ToString(mut_no) + " and ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(dt.Rows[i]["pin"]) + "' and  pin1='" + Convert.ToString(dt.Rows[i]["pin1"]) + "'  and  pin2='" + Convert.ToString(dt.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt.Rows[i]["pin3"]) + "' and  pin4='" + Convert.ToString(dt.Rows[i]["pin4"]) + "' and  pin5='" + Convert.ToString(dt.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt.Rows[i]["pin6"]) + "'and  pin7='" + Convert.ToString(dt.Rows[i]["pin7"]) + "'  and  pin8='" + Convert.ToString(dt.Rows[i]["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    con.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_deal", "mut_no=" + Convert.ToString(mut_no) + " and ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(dt.Rows[i]["pin"]) + "' and  pin1='" + Convert.ToString(dt.Rows[i]["pin1"]) + "'  and  pin2='" + Convert.ToString(dt.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt.Rows[i]["pin3"]) + "' and  pin4='" + Convert.ToString(dt.Rows[i]["pin4"]) + "' and  pin5='" + Convert.ToString(dt.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt.Rows[i]["pin6"]) + "'and  pin7='" + Convert.ToString(dt.Rows[i]["pin7"]) + "'  and  pin8='" + Convert.ToString(dt.Rows[i]["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        for (int j = 0; j < ds_names_brackted_with_close712.Tables[0].Rows.Count; j++)
                                        {
                                            con.funInserSingleValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ,fname,mname, lname, topan_name, khata_no,buyer_doc_type1", "'" + (string)Session["ccode"] + "'," + Convert.ToString(mut_no) + ",'" + Convert.ToString(dt.Rows[i]["pin"]) + "', '" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin3"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin4"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin5"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin6"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "','" + ds_names_brackted_with_close712.Tables[0].Rows[j]["fname"].ToString() + "','" + ds_names_brackted_with_close712.Tables[0].Rows[j]["mname"].ToString() + "','" + ds_names_brackted_with_close712.Tables[0].Rows[j]["lname"].ToString() + "','" + ds_names_brackted_with_close712.Tables[0].Rows[j]["topan_name"].ToString() + "','" + ds_names_brackted_with_close712.Tables[0].Rows[j]["khata_no"].ToString() + "',75", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        }


                                        con.funInserSingleValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3,or_code4", "'" + (string)Session["ccode"] + "'," + Convert.ToString(mut_no) + ",'" + Convert.ToString(dt.Rows[i]["pin"]) + "', '" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin3"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin4"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin5"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin6"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "',75,0", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        con.funInserSingleValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,deal_text,deal_text_original", "'" + (string)Session["ccode"] + "'," + Convert.ToString(mut_no) + ",'" + Convert.ToString(dt.Rows[i]["pin"]) + "', '" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin3"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin4"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin5"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin6"]) + "' ,'" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "',' " + Convert.ToString(txtRevertDeal.Text.Trim()) + Convert.ToString(txtRevertAddDeal.Text.Trim()) + "','" + Convert.ToString(txtRevertDeal.Text.Trim()) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                      

                                    //obj.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".preview_comments", "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,entry_verify", "'" + Session["ccode"] + "'," + Convert.ToString(mut_no) + ",'" + Convert.ToString(ViewState["pin"]) + "', '" + Convert.ToString(ViewState["pin1"]) + "','" + Convert.ToString(ViewState["pin2"]) + "' ,'" + Convert.ToString(ViewState["pin3"]) + "' ,'" + Convert.ToString(ViewState["pin4"]) + "' ,'" + Convert.ToString(ViewState["pin5"]) + "' ,'" + Convert.ToString(ViewState["pin6"]) + "' ,'" + Convert.ToString(ViewState["pin7"]) + "','" + Convert.ToString(ViewState["pin8"]) + "','Yes'", ref dbCommand);

                                }
                            }

                            con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_type,mut_name,time", "'" + (string)Session["ccode"] + "','" + Convert.ToString(dt.Rows[i]["pin"]) + "','" + Convert.ToString(dt.Rows[i]["pin1"]) + "','" + Convert.ToString(dt.Rows[i]["pin2"]) + "','" + Convert.ToString(dt.Rows[i]["pin3"]) + "','" + Convert.ToString(dt.Rows[i]["pin4"]) + "','" + Convert.ToString(dt.Rows[i]["pin5"]) + "','" + Convert.ToString(dt.Rows[i]["pin6"]) + "','" + Convert.ToString(dt.Rows[i]["pin7"]) + "','" + Convert.ToString(dt.Rows[i]["pin8"]) + "',133,'आदेशाने नवीन पोटहिस्से बंद करून आदेशाने नवीन पोटहिस्से तयार करणे',now()", Convert.ToString(Session["UserName"]), ref dbCommand);

                        }

                    
                        con.funInserSingleValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + (string)Session["ccode"] + "'," + Convert.ToString(mut_no) + ",now(),'आदेशाने नवीन पोटहिस्से बंद करून आदेशाने नवीन पोटहिस्से तयार करणे','133','1','" + (string)Session["UserName"] + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", Convert.ToString(Session["UserName"]), ref dbCommand);
                      

                        con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no='" + Convert.ToInt32(mut_no) + "'", "ccode = '" + Session["ccode"].ToString() + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                       
                       
                           //// con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "descripancy_status='OK', mut_no=" + Convert.ToInt32(dtnewSurveyMutationEntry.Rows[0]["mut_no"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and oldsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(lblParshistSelected.Text) + "' and mut_no = 0  and descripancy_status<>'OK'", Convert.ToString(Session["UserName"]), ref dbCommand);
                        





                        //Release lock and set mut_no_flag to 1
                        con.setMutationFlag((string)Session["DataBaseName"], (string)Session["SchemaName"], (string)Session["ccode"], "T", ref dbCommand);


                        

                        dbTransaction.Commit();
                        btnRevertFerfarCreation.Enabled = false;

                        bindMutNo();
                        reset();

                        string popupScript = "<script language='javascript'>alert('माहिती साठवली. फेरफार क्रमांक  "+ mut_no+"');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    catch (NpgsqlException x)
                    {
                        if (x.Code == "55P03")
                        {
                            string popupscript = "alert('* सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.' )";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);

                        }
                        else
                        {
                            string popupscript = "alert('" + x.Message.Replace("'", " ") + "' )";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                        }

                        dbTransaction.Rollback();
                        ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                        if (Session["UserName"] != null)
                            error = excpt.Setex(x, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                        else
                            error = excpt.Setex(x, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);


                    }
                    catch (Exception ex)
                    {

                        //string popupScript = "<script language='javascript'>alert('In edit() : " + ex.Message.Replace("'", " ") + " ');</script>";
                        //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        dbTransaction.Rollback();
                        ExceptionHandling excpt = new ExceptionHandling();
                        if (Session["UserName"] != null)
                            Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        else
                            Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        //string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                        //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
                    }
                }
            }
            connection.Close();
        }
    }


    public void reset()
    {
        try
        {
            if (ddlMutNO.SelectedIndex > 0)
            {
                ddlMutNO.SelectedIndex = 0;
            }
            gdvRevertClosedSurvey.DataSource = null;
            gdvRevertClosedSurvey.DataBind();

            if (ddlRevertMutationReason.SelectedIndex > 0)
            {
                ddlRevertMutationReason.SelectedIndex = 0;
            }

            if (ddlRevertOrderOfficer.SelectedIndex > 0)
            {
                ddlRevertOrderOfficer.SelectedIndex = 0;
            }

            txtRevertOrderNo.Text = string.Empty;
            txtRevertOrderNo.Text = string.Empty;
            txtRevertOrderDate.Text = string.Empty;
            lblSelectedMutNo.Text = string.Empty;

            grd1.DataSource = null;
            grd1.DataBind();
            txtRevertDeal.Text = string.Empty;
            txtRevertAddDeal.Text = string.Empty;
            txtRevertTalathiRemark.Text = string.Empty;

            btnRevertDeal.Enabled = false;
            btnRevertCancel.Enabled = false;
            btnRevertFerfarCreation.Enabled = false;
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }

    }



    protected void ddlRevertMutationReason_SelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
            if (ddlRevertMutationReason.SelectedIndex > 0)
            {
                DataTable dtOrderRevertOfficer = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_gensub ", " distinct gen_subtype,gen_subname", "mut_type=6 and gen_type=1", "gen_subtype");
                if (dtOrderRevertOfficer != null && dtOrderRevertOfficer.Rows.Count > 0)
                {
                    ddlRevertOrderOfficer.DataSource = dtOrderRevertOfficer.DefaultView;
                    ddlRevertOrderOfficer.DataTextField = dtOrderRevertOfficer.Columns["gen_subname"].ToString();
                    ddlRevertOrderOfficer.DataValueField = dtOrderRevertOfficer.Columns["gen_subtype"].ToString();
                    ddlRevertOrderOfficer.DataBind();
                    ddlRevertOrderOfficer.Items.Insert(0, "---निवडा---");

                    ddlRevertOrderOfficer.Enabled = true;
                }
            }

         }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void ddlRevertOrderOfficer_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlRevertOrderOfficer.SelectedIndex > 0)
            {
                txtRevertOrderNo.Enabled = true;
            }

        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void txtRevertOrderNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            btnUpload.Enabled = true;
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }

    public void bindMutNo()
    {
        //02-04-2025
       // DataTable dtMutno = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister ", " distinct mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  mut_type =118 and mut_status_code <>1   and mut_no not in  ( select distinct old_mut_no from  " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey_revert  WHERE ccode='" + Convert.ToString(Session["ccode"]) + "'   )", "mut_no"); //and certi_inti_date is not null
        DataTable dtMutno = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister ", " distinct mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  mut_type =118 and mut_status_code <>1   and mut_no not in  ( select distinct old_mut_no from  " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey_revert  WHERE ccode='" + Convert.ToString(Session["ccode"]) + "' ) union select distinct old_mut_no from " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey_revert  WHERE ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no in (SELECT DISTINCT mr.mut_no  FROM " + (string)Session["SchemaName"] + ".mutregister mr ," + (string)Session["SchemaName"] + ".mut_kharedi mk WHERE mr.ccode=mk.ccode and mr.mut_no=mk.mut_no and mr.ccode ='" + Convert.ToString(Session["ccode"]) + "' AND mut_type = 133   AND mut_status_code <> 1 and  or_code1 = 4 AND or_code4 = 2 )", "mut_no");
        if (dtMutno != null && dtMutno.Rows.Count > 0)
        {
            ddlMutNO.DataSource = dtMutno.DefaultView;
            ddlMutNO.DataTextField = dtMutno.Columns["mut_no"].ToString();
            ddlMutNO.DataValueField = dtMutno.Columns["mut_no"].ToString();
            ddlMutNO.DataBind();

            ddlMutNO.Items.Insert(0, "--निवडा--");
            ddlMutNO.SelectedIndex = 0;
        }
    }

}