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
public partial class utility_pg6CDupCor : System.Web.UI.Page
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
                if (Convert.ToString(Session["ccode"]) == string.Empty)
                {
                    string popupScript = "<script language='javascript'>alert('कृपया गाव निवडणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }

                lblVillage.Text = Convert.ToString(Session["villagename"]);
                Cache[Page.Request.FilePath + "page_heading"] = "डुप्लिकेट वारस नोंदवही दुरुस्ती करणे";

                dup6c();

                //DataTable dtdup = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct max(ref_date2),waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no");
                //if (dtdup != null && dtdup.Rows.Count == 0)
                //{
                //    btn6CDupCorrection.Enabled = false;
                //    string popupScript = "<script language='javascript'>alert('सदर गावात डुप्लिकेट वारस नोंदवही उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                //    return;
                //}
                //else
                //{
                //    DataTable dtdupMinMax = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "min(waras_vfvi_no) mindup,max(waras_vfvi_no) maxdup from ( select  max(ref_date2),waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no  ) a");
                //    int dupMin = Convert.ToInt32(dtdupMinMax.Rows[0]["mindup"]);
                //    int dupMax = Convert.ToInt32(dtdupMinMax.Rows[0]["maxdup"]);
                //    String dup6CRange = "  " + dupMin + "  ते  " + dupMax + "";
                //    lbldup6C.Text = dup6CRange;
                //    Session["dupMin"] = dupMin;

                //    lbldup6cCount.Text = Convert.ToString(dtdup.Rows.Count);

                    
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
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);

        }
    }

    protected void btn6CDupCorrection_Click(object sender, EventArgs e)
    {
        try
        {
            //  DataTable dtdup = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct to_char(max(ref_date2::date),'MM/dd/yyyy') ref_date2,waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no");
            
            DataTable dtdup = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no");
            if (dtdup != null && dtdup.Rows.Count > 0)
            {
                DataTable dtTot6c = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct waras_vfvi_no,ref_date2,mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' ", "waras_vfvi_no");
                if (dtTot6c != null && dtTot6c.Rows.Count > 0)
                {
                    int Total6c = dtTot6c.Rows.Count;

                    DataTable dtdupMinMax = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "min(waras_vfvi_no) mindup,max(waras_vfvi_no) maxdup from ( select  max(ref_date2),waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no  ) a");
                    int dtdupMin = Convert.ToInt32(dtdupMinMax.Rows[0]["mindup"]);
                    int dtdupMax = Convert.ToInt32(dtdupMinMax.Rows[0]["maxdup"]);

                    DataTable dtDupTot6cPro = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister r," + (string)Session["SchemaName"] + ".m_vfvi_waras m", "distinct waras_vfvi_no,ref_date2,mut_no", "r.ccode='" + Convert.ToString(Session["ccode"]) + "' and r.ccode=m.ccode and  r.waras_vfvi_no > m.waras_pending_mut_no_cnt", "waras_vfvi_no");
                    int lastOff6c = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "min(waras_vfvi_no )-1", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

                    int Start6CReplace = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "max(waras_vfvi_no )+1 nextwaras_vfvi_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

                    lblSelectddup6Cdisp.Visible = true;
                    lblSelectddup6C.Visible = true;
                    lblReplace6Cdisp.Visible = true;
                    lblReplace6C.Visible = true;
                    btndup6cInfo.Visible = true;

                    

                    btn6CView.Visible = true;

                    lblSelectddup6C.Text = Convert.ToString(dtdupMin);
                    lblReplace6C.Text = Convert.ToString(Start6CReplace);


                    Session["lastOff6c"] = lastOff6c;
                    Session["Start6CReplace"] = Start6CReplace;

                }
                else
                {
                    btn6CDupCorrection.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('सदर गावात डुप्लिकेट वारस नोंदवही उपलब्ध नाही याची नोंद घ्यावी.');</script>";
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
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);

        }
    }


    protected void btnCorrection_Click(object sender, EventArgs e)
    {

    }
    protected void btndup6cInfo_Click(object sender, EventArgs e)
    {
        try
        {
            


            btn6CDupCorrection.Enabled = false;
            DataTable dtMr_refdate = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct mut_no,ref_date1 ,to_char(ref_date1 ,'dd/MM/yyyy' ) ref_date_deal , to_char(ref_date1 ,'dd-MM-yyyy' ) ref_date_deal1,'1' status,'' deal_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0 ", "mut_no,ref_date1 desc limit 1 ");   // and ref_date2='" + (dtdup.Rows[i]["ref_date2"]) + "'
            if (dtMr_refdate != null && dtMr_refdate.Rows.Count > 0)
            {

                if(Convert.ToString(dtMr_refdate.Rows[0]["ref_date1"]) == string.Empty )
                {
                    dtMr_refdate = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct mut_no,ref_date2 ,to_char(ref_date2 ,'dd/MM/yyyy' ) ref_date_deal, to_char(ref_date1 ,'dd-MM-yyyy' ) ref_date_deal1,'2' status,'' deal_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0  and ref_date1 isnull", "mut_no,ref_date2 desc limit 1 ");   // and ref_date2='" + (dtdup.Rows[i]["ref_date2"]) + "'

                    if(dtMr_refdate != null && dtMr_refdate.Rows.Count == 0)
                    {
                        btn6CDupCorrection.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची मृत्यू दिनांक उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }

                Session["dtMr_refdate"] = dtMr_refdate;
               

            }
            else
            {
                btn6CDupCorrection.Enabled = false;
                string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची मृत्यू दिनांक उपलब्ध नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;

            }


            if (dtMr_refdate != null && dtMr_refdate.Rows.Count > 0)
            {
                DataTable dtMr = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0 and  to_char(ref_date1,'dd/MM/yyyy')='" + dtMr_refdate.Rows[0]["ref_date_deal"] + "'", "mut_no,ref_date1  limit 1 ");   // and ref_date2='" + (dtdup.Rows[i]["ref_date2"]) + "'
                if (dtMr != null )
                {
                    
                    if ( dtMr.Rows.Count == 0)
                    {
                        dtMr = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0 and  to_char(ref_date2,'dd/MM/yyyy')='" + dtMr_refdate.Rows[0]["ref_date_deal"] + "'", "mut_no,ref_date2  limit 1 ");   // and ref_date2='" + (dtdup.Rows[i]["ref_date2"]) + "'
                    }

                    DataTable dtMKD = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", "distinct *,'1' status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0  and deal_text like '% " + dtMr_refdate.Rows[0]["ref_date_deal"] + "%' and mut_no=0", "");   // and ref_date2='" + (dtdup.Rows[i]["ref_date2"]) + "'
                    if (dtMKD != null )
                    {
                        if (dtMKD.Rows.Count == 0)
                        {
                            dtMKD = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", "distinct *,'2' status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0  and deal_text like '% " + dtMr_refdate.Rows[0]["ref_date_deal1"] + "%' and mut_no=0", "");   // and ref_date2='" + (dtdup.Rows[i]["ref_date2"]) + "'
                            dtMr_refdate.Rows[0]["deal_status"] = "1";
                            Session["dtMr_refdate"] = dtMr_refdate;


                        }
                        

                         if (dtMKD != null && dtMKD.Rows.Count > 0)
                         {

                             DataTable dtMKS_khata = new DataTable();
                             for (int j = 0; j < dtMKD.Rows.Count; j++)
                             {
                                 if (Convert.ToString(dtMKD.Rows[j]["pin"]) == string.Empty)
                                 {

                                     string deal = dtMKD.Rows[j]["deal_text_old"].ToString().Split('#')[2].Trim();
                                     DataTable dtMKS_survey = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller s," + (string)Session["SchemaName"] + ".waras_vfvi_mut_deal d", "distinct s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,seller_khata_no, fname", "s.ccode='" + Convert.ToString(Session["ccode"]) + "' and s.waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and s.mut_no = 0  and s.ccode=d.ccode and s.waras_vfvi_no=d.waras_vfvi_no and s.mut_no=d.mut_no  and deal_text like '% " + dtMr_refdate.Rows[0]["ref_date_deal"] + "%'    and  trim(deal_text)  LIKE '%' || LOWER(fname) || '%' ", "seller_khata_no");   // and ref_date2='" + (dtdup.Rows[i]["ref_date2"]) + "'   and trim(deal_text) like '% '" + Convert.ToString(dtMKD.Rows[j]["deal_text"]) + "' %'
                                     dtMKD.Rows[j]["pin"] = dtMKS_survey.Rows[0]["pin"];
                                     dtMKD.Rows[j]["pin1"] = dtMKS_survey.Rows[0]["pin1"];
                                     dtMKD.Rows[j]["pin2"] = dtMKS_survey.Rows[0]["pin2"];
                                     dtMKD.Rows[j]["pin3"] = dtMKS_survey.Rows[0]["pin3"];
                                     dtMKD.Rows[j]["pin4"] = dtMKS_survey.Rows[0]["pin4"];
                                     dtMKD.Rows[j]["pin5"] = dtMKS_survey.Rows[0]["pin5"];
                                     dtMKD.Rows[j]["pin6"] = dtMKS_survey.Rows[0]["pin6"];
                                     dtMKD.Rows[j]["pin7"] = dtMKS_survey.Rows[0]["pin7"];
                                     dtMKD.Rows[j]["pin8"] = dtMKS_survey.Rows[0]["pin8"];

                                   //  dtMKS_khata = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", "distinct seller_khata_no,fname", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0  ", "seller_khata_no limit 1");   // and ref_date2='" + (dtdup.Rows[i]["ref_date2"]) + "'

                                 }

                             dtMKS_khata = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", "distinct seller_khata_no,fname", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and pin='" + Convert.ToString(dtMKD.Rows[j]["pin"]) + "' and pin1='" + Convert.ToString(dtMKD.Rows[j]["pin1"]) + "' and pin2='" + Convert.ToString(dtMKD.Rows[j]["pin2"]) + "' and pin3='" + Convert.ToString(dtMKD.Rows[j]["pin3"]) + "' and pin4='" + Convert.ToString(dtMKD.Rows[j]["pin4"]) + "' and pin5='" + Convert.ToString(dtMKD.Rows[j]["pin5"]) + "' and pin6='" + Convert.ToString(dtMKD.Rows[j]["pin6"]) + "' and pin7='" + Convert.ToString(dtMKD.Rows[j]["pin7"]) + "' and pin8='" + Convert.ToString(dtMKD.Rows[j]["pin8"]) + "'", "seller_khata_no");   // and ref_date2='" + (dtdup.Rows[i]["ref_date2"]) + "'

                            if (dtMKS_khata != null && dtMKS_khata.Rows.Count > 0)
                            {
                                DataTable dtMKS = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and fname='" + Convert.ToString(dtMKS_khata.Rows[0]["fname"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

                                if (dtMKS != null && dtMKS.Rows.Count > 0)
                                {
                                    DataTable dtMKB = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller where ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no='" + Convert.ToString(Session["dupMin"]) + "'  and  fname='" + Convert.ToString(dtMKS_khata.Rows[0]["fname"]) + "' )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                    if (dtMKB != null && dtMKB.Rows.Count > 0)
                                    {
                                        DataTable dtMk = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller where ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no='" + Convert.ToString(Session["dupMin"]) + "'  and  fname='" + Convert.ToString(dtMKS_khata.Rows[0]["fname"]) + "' )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

                                        if (dtMk != null && dtMk.Rows.Count > 0)
                                        {
                                            string deadeceased = Convert.ToString(dtMKS_khata.Rows[0]["fname"]);

                                            Session["deadeceased"] = deadeceased;
                                            
                                            string survey_numbers = obj.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", "string_agg( distinct rtrim(  pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/'),', '  ) survey_numbers", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and  fname='" + Convert.ToString(dtMKS_khata.Rows[0]["fname"]) + "'", "");
                                            string khata_numbers = obj.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", "string_agg( distinct seller_khata_no,', ') khata_numbers", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and  fname='" + Convert.ToString(dtMKS_khata.Rows[0]["fname"]) + "'", "");
                                            DataTable dtWarasdar = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", "distinct (fname ||' '|| mname ||' '||lname ||' '||topan_name ) warasdar ,buyer_relation , buyer_age,usrno", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller where ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no='" + Convert.ToString(Session["dupMin"]) + "'  and  fname='" + Convert.ToString(dtMKS_khata.Rows[0]["fname"]) + "' )", "usrno");

                                            if (dtWarasdar != null && dtWarasdar.Rows.Count > 0)
                                            {
                                                grdWarasNames.DataSource = dtWarasdar.DefaultView;
                                                grdWarasNames.DataBind();
                                                panelgrdWarasNames.Visible = true;
                                            }

                                            lbldeceasedDisp.Visible = true;
                                            lbldeceased.Visible = true;

                                            lblTotalKhataNoDisp.Visible = true;
                                            lblTotalKhataNo.Visible = true;

                                            lblTotalSurveyNoDisp.Visible = true;
                                            lblTotalSurveyNo.Visible = true;

                                            lblWarasDisp.Visible = true;

                                            lbldeceased.Text = Convert.ToString(deadeceased);
                                            lblTotalKhataNo.Text = Convert.ToString(khata_numbers);
                                            lblTotalSurveyNo.Text = Convert.ToString(survey_numbers);

                                            btnDup6CReplaceSave.Visible = true;
                                            btnDup6CReplaceSave.Enabled = true;


                                            Session["dtMr"] = dtMr;
                                            Session["dtMk"] = dtMk;
                                            Session["dtMKS"] = dtMKS;
                                            Session["dtMKB"] = dtMKB;
                                            Session["dtMKD"] = dtMKD;

                                        }
                                        else
                                        {
                                            btn6CDupCorrection.Enabled = false;
                                            string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची परिणाम होणारे एकूण गट क्रमांक/ सर्वे क्रमांकांची माहिती उपलब्ध नाही.');</script>";
                                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                            return;

                                        }

                                    }
                                    else
                                    {
                                        btn6CDupCorrection.Enabled = false;
                                        string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची वारसदारांची माहिती उपलब्ध नाही.');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                        return;

                                    }

                                }
                                else
                                {
                                    btn6CDupCorrection.Enabled = false;
                                    string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची मयत खातेदाराची माहिती उपलब्ध नाही.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                                }
                            }
                            else
                            {
                                btn6CDupCorrection.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची मयत खातेदाराची परिणाम होणारे एकूण खाता क्रमांकांची माहिती उपलब्ध नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                    }
                    else
                    {

                        btn6CDupCorrection.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;

                    }
                    }
                   
                }
                else
                {
                    btn6CDupCorrection.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची मृत्यू दिनांक उपलब्ध नाही.');</script>";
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
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);

        }
    }

        
    
    
    protected void btnDup6CReplaceSave_Click(object sender, EventArgs e)
    {
        try
        {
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
                            DataTable dtMr = new DataTable();
                            DataTable dtMk = new DataTable();
                            DataTable dtMKS = new DataTable();
                            DataTable dtMKB = new DataTable();
                            DataTable dtMKD = new DataTable();
                            DataTable dtMr_refdate = new DataTable();
                            

                            if (Session["dtMr"] != null)
                            {
                                 dtMr = (DataTable)Session["dtMr"];
                            }
                            else
                            {
                                btn6CDupCorrection.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची मृत्यू दिनांक उपलब्ध नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                            

                            if (Session["dtMk"] != null)
                            {
                                 dtMk = (DataTable)Session["dtMk"];
                            }
                            else
                            {
                                btn6CDupCorrection.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची परिणाम होणारे एकूण गट क्रमांक/ सर्वे क्रमांकांची माहिती उपलब्ध नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }

                            if (Session["dtMKS"] != null)
                            {
                                 dtMKS = (DataTable)Session["dtMKS"];
                            }
                            else
                            {
                                btn6CDupCorrection.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची मृत्यू दिनांक उपलब्ध नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }

                            if (Session["dtMKB"] != null)
                            {
                                 dtMKB = (DataTable)Session["dtMKB"];
                            }
                            else
                            {
                                btn6CDupCorrection.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची वारसदारांची माहिती उपलब्ध नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }

                            if (Session["dtMKD"] != null)
                            {
                                 dtMKD = (DataTable)Session["dtMKD"];
                            }
                            else
                            {
                                btn6CDupCorrection.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची माहिती उपलब्ध नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }


                            

                            if (Session["dtMr_refdate"] != null)
                            {
                                dtMr_refdate = (DataTable)(Session["dtMr_refdate"]);
                            }


                            if (dtMr.Rows.Count > 0 && dtMk.Rows.Count > 0 && dtMKS.Rows.Count > 0 && dtMKB.Rows.Count > 0 && dtMKD.Rows.Count > 0)
                            {



                                if (Convert.ToInt32(dtMr_refdate.Rows[0]["status"]) == 1)
                                {
                                    con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".dup_waras_vfvi_mutregister", "ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date, notice_issue_date,notice_inti_date, notice_period, notice_board_date, notice_code, certi_inti_date, talathi_id, mut_status_code, circle_id, circle_remark,sdo_id, sdo_remark, table_name, ref_no1, ref_no2, ref_date1, ref_date2, amount, notice_last_date, gen_type, gen_subtype, from_date, muktiar, mutcheck, mutation_result, isobjection, waras_vfvi_no", " distinct ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date, notice_issue_date,notice_inti_date, notice_period, notice_board_date, notice_code, certi_inti_date, talathi_id, mut_status_code, circle_id, circle_remark,sdo_id, sdo_remark, table_name, ref_no1, ref_no2, ref_date1, ref_date2, amount, notice_last_date, gen_type, gen_subtype, from_date, muktiar, mutcheck, mutation_result, isobjection, waras_vfvi_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0 and  to_char(ref_date1,'dd/MM/yyyy')='" + dtMr_refdate.Rows[0]["ref_date_deal"] + "'", (string)Session["SchemaName"] + ".waras_vfvi_mutregister", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "waras_vfvi_no=  " + Convert.ToString(Session["Start6CReplace"]) + ",  mut_status_code = 1 ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0 and  to_char(ref_date1,'dd/MM/yyyy')='" + dtMr_refdate.Rows[0]["ref_date_deal"] + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    
                                }
                                else if (Convert.ToInt32(dtMr_refdate.Rows[0]["status"]) == 2)
                                {
                                    con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".dup_waras_vfvi_mutregister", "ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date, notice_issue_date,notice_inti_date, notice_period, notice_board_date, notice_code, certi_inti_date, talathi_id, mut_status_code, circle_id, circle_remark,sdo_id, sdo_remark, table_name, ref_no1, ref_no2, ref_date1, ref_date2, amount, notice_last_date, gen_type, gen_subtype, from_date, muktiar, mutcheck, mutation_result, isobjection, waras_vfvi_no", " distinct ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date, notice_issue_date,notice_inti_date, notice_period, notice_board_date, notice_code, certi_inti_date, talathi_id, mut_status_code, circle_id, circle_remark,sdo_id, sdo_remark, table_name, ref_no1, ref_no2, ref_date1, ref_date2, amount, notice_last_date, gen_type, gen_subtype, from_date, muktiar, mutcheck, mutation_result, isobjection, waras_vfvi_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0 and  to_char(ref_date2,'dd/MM/yyyy')='" + dtMr_refdate.Rows[0]["ref_date_deal"] + "'", (string)Session["SchemaName"] + ".waras_vfvi_mutregister", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "waras_vfvi_no=  " + Convert.ToString(Session["Start6CReplace"]) + ",  mut_status_code = 1 ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0 and  to_char(ref_date2,'dd/MM/yyyy')='" + dtMr_refdate.Rows[0]["ref_date_deal"] + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    
                                }

                                con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".dup_waras_vfvi_mut_kharedi", "ccode, mut_no, ref_no1, ref_date1, ref_no2, ref_date2, amount,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, table_name,or_code1, or_code2, or_code3, or_code4, remark, other_rights,waras_vfvi_no", " distinct ccode, mut_no, ref_no1, ref_date1, ref_no2, ref_date2, amount,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, table_name,or_code1, or_code2, or_code3, or_code4, remark, other_rights,waras_vfvi_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller where ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no='" + Convert.ToString(Session["dupMin"]) + "'  and  fname='" + Convert.ToString(Session["deadeceased"]) + "' )", (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi", Convert.ToString(Session["UserName"]), ref dbCommand);
                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi", "waras_vfvi_no=  " + Convert.ToString(Session["Start6CReplace"]) + ",or_code1=0, or_code4=0 ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller where ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no='" + Convert.ToString(Session["dupMin"]) + "'  and  fname='" + Convert.ToString(Session["deadeceased"]) + "' )", Convert.ToString(Session["UserName"]), ref dbCommand);
                                

                                con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".dup_waras_vfvi_mut_kharedi_buyer", "ccode,mut_no, buyer_fname, buyer_mname, buyer_lname, buyer_topan_name, buyer_area_culti, buyer_area_pot, buyer_area_pot2, judi, buyer_khata_no,buyer_userno, buyer_khata_type, buyer_age, buyer_relation, buyer_apk, buyer_true, byuer_doc_type1,byuer_doc_type2, address, fname, mname, lname, topan_name, usrno, buyer_doc_type1, buyer_doc_type2, khata_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,buyer_area_tot, buyer_anne, buyer_pai, buyer_name, tenure_code, tenure_sub_code, tenure_sub_code1,vahivatdar, jirayat_area_h,bagayat_area_h,tari_area_h, varkas_area_h,itar_area_h, na_area_h, na_assessment, waras_vfvi_no", " distinct ccode,mut_no, buyer_fname, buyer_mname, buyer_lname, buyer_topan_name, buyer_area_culti, buyer_area_pot, buyer_area_pot2, judi, buyer_khata_no,buyer_userno, buyer_khata_type, buyer_age, buyer_relation, buyer_apk, buyer_true, byuer_doc_type1,byuer_doc_type2, address, fname, mname, lname, topan_name, usrno, buyer_doc_type1, buyer_doc_type2, khata_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,buyer_area_tot, buyer_anne, buyer_pai, buyer_name, tenure_code, tenure_sub_code, tenure_sub_code1,vahivatdar, jirayat_area_h,bagayat_area_h,tari_area_h, varkas_area_h,itar_area_h, na_area_h, na_assessment, waras_vfvi_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller where ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no='" + Convert.ToString(Session["dupMin"]) + "'  and  fname='" + Convert.ToString(Session["deadeceased"]) + "' )", (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", Convert.ToString(Session["UserName"]), ref dbCommand);
                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", "waras_vfvi_no=  " + Convert.ToString(Session["Start6CReplace"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller where ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no='" + Convert.ToString(Session["dupMin"]) + "'  and  fname='" + Convert.ToString(Session["deadeceased"]) + "' )", Convert.ToString(Session["UserName"]), ref dbCommand);
                                

                                con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".dup_waras_vfvi_mut_kharedi_seller", "ccode, mut_no, seller_name, seller_khata_no, seller_area_h, seller_usrno,fname, mname, lname, topan_name, pin, pin1, pin2, pin3, pin4,pin5, pin6, pin7, pin8, seller_area_culti, seller_area_pot, seller_area_pot2,judi,seller_anne,seller_pai,remark,usrno, seller_area_tot,anne,pai,tenure_code,tenure_sub_code,tenure_sub_code1,vahivatdar,jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,na_area_h,na_assessment,waras_vfvi_no", "distinct ccode, mut_no, seller_name, seller_khata_no, seller_area_h, seller_usrno,fname, mname, lname, topan_name, pin, pin1, pin2, pin3, pin4,pin5, pin6, pin7, pin8, seller_area_culti, seller_area_pot, seller_area_pot2,judi,seller_anne,seller_pai,remark,usrno, seller_area_tot,anne,pai,tenure_code,tenure_sub_code,tenure_sub_code1,vahivatdar,jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,na_area_h,na_assessment,waras_vfvi_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and fname='" + Convert.ToString(Session["deadeceased"]) + "'", (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", Convert.ToString(Session["UserName"]), ref dbCommand);
                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", "waras_vfvi_no=  " + Convert.ToString(Session["Start6CReplace"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0   and fname='" + Convert.ToString(Session["deadeceased"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                


                                if (Convert.ToString(dtMr_refdate.Rows[0]["deal_status"]) == string.Empty)
                                {


                                    con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".dup_waras_vfvi_mut_deal", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, deal_text, deal_text_old, deal_text_new, deal_text_original,deal_text_original_old, deal_text_original_new, waras_vfvi_no, waras_deal_text", "distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, deal_text, deal_text_old, deal_text_new, deal_text_original,deal_text_original_old, deal_text_original_new, waras_vfvi_no, waras_deal_text", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0  and deal_text like '% " + dtMr_refdate.Rows[0]["ref_date_deal"] + "%' and mut_no=0", (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", "waras_vfvi_no=  " + Convert.ToString(Session["Start6CReplace"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0  and deal_text like '% " + dtMr_refdate.Rows[0]["ref_date_deal"] + "%' and mut_no=0", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    
                                }
                                else if (Convert.ToString(dtMr_refdate.Rows[0]["deal_status"]) == "1")
                                {
                                    con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".dup_waras_vfvi_mut_deal", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, deal_text, deal_text_old, deal_text_new, deal_text_original,deal_text_original_old, deal_text_original_new, waras_vfvi_no, waras_deal_text", "distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, deal_text, deal_text_old, deal_text_new, deal_text_original,deal_text_original_old, deal_text_original_new, waras_vfvi_no, waras_deal_text", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0  and deal_text like '% " + dtMr_refdate.Rows[0]["ref_date_deal1"] + "%' and mut_no=0", (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", "waras_vfvi_no=  " + Convert.ToString(Session["Start6CReplace"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0  and deal_text like '% " + dtMr_refdate.Rows[0]["ref_date_deal1"] + "%' and mut_no=0", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    
                                }



                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_vfvi_waras", "waras_mut_no=  " + Convert.ToString(Session["Start6CReplace"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                int cnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_vfvi_waras", " distinct count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_pending_mut_no_cnt=0", "");
                                if(cnt==1)
                                {
                                    con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_vfvi_waras", "waras_pending_mut_no_cnt=  " + Convert.ToString(Session["lastOff6c"]) + " ,waras_mut_no_flag=true ", "ccode='" + Convert.ToString(Session["ccode"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }

                                 //DateTime dtmutdate = objclscommonfun.ConvertDateToMMddyyyyFormat(txtdate_mut.Text);
                                // string dtmutdate = objclscommonfun.ConvertDateToddMMyyyyFormat(txtdate_mut.Text);
                               // string dtmutdate = con.ConvertDateToddMMyyyyFormat(dtMr.Rows[0]["mut_date"].ToString());
                                // dtmutdate = dtmutdate.Split(' ')[0];
                            

                                //txtdate_mut.Text = Convert.ToDateTime(strcircle.Split('#')[1]).ToString("dd/MM/yyyy");

                                 ////string dtmutdate = Convert.ToDateTime(dtMr.Rows[0]["mut_date"]).ToString("dd/MM/yyyy");


                                 //DataTable dt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_6c_casefiles", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0 and to_char(file_time::date,'dd/MM/YYYY')='" + dtmutdate + "'", "");

                                 //if (dt.Rows.Count > 0)
                                 //{


                                 //    con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".dup_tbl_6c_casefiles", "dist_code, taluka_code, ccode, mut_no, waras_vfvi_no, file_name,file_time, talathi_sevarthid, talathi_remark, circle_sevarthid,circle_remark, document_seen_status, document_seen_date, document_upload_role,document_upload_decl, document_upload_decl_date, document_status", "distinct dist_code, taluka_code, ccode, mut_no, waras_vfvi_no, file_name,file_time, talathi_sevarthid, talathi_remark, circle_sevarthid,circle_remark, document_seen_status, document_seen_date, document_upload_role,document_upload_decl, document_upload_decl_date, document_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0 and to_char(file_time::date,'dd/MM/YYYY')='" + dtmutdate + "' ", (string)Session["SchemaName"] + ".tbl_6c_casefiles", Convert.ToString(Session["UserName"]), ref dbCommand);
                                 //    con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".dup_waras_vfvi_mut_deal", "waras_vfvi_no=  " + Convert.ToString(Session["Start6CReplace"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=  " + Convert.ToString(Session["dupMin"]) + " and mut_no = 0  and to_char(file_time::date,'dd/MM/YYYY')='" + dtmutdate + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                 //}


                                con.funInserSingleValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".dup_waras_vfvino_mapping", "ccode, old_waras_vfvi_no, new_waras_vfvi_no, replace_date, talathi_id,mut_type, mut_name, mut_no", "'" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(Session["dupMin"]) + "," + Convert.ToString(Session["Start6CReplace"]) + ",now(),'" + Convert.ToString(Session["UserName"]) + "', '" + Convert.ToString(dtMr.Rows[0]["mut_type"]) + "', '" + Convert.ToString(dtMr.Rows[0]["mut_name"]) + "','" + Convert.ToString(dtMr.Rows[0]["mut_no"]) + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                               
                                
                               dbTransaction.Commit();

                                 btn6CView1.Visible = true;
                                 btnDup6CReplaceSave.Enabled = false;

                              

                                string popupScript = "<script language='javascript'>alert('माहिती साठवली .');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                Session["waras_vfvi_no"] = Convert.ToString(Session["dupMin"]);
                                ClientScript.RegisterStartupScript(this.GetType(), "वारस फेरफार रजिस्टर पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_pgWarasrVFVI_register.aspx"));

                                Session["waras_vfvi_no"] = Convert.ToString(Session["Start6CReplace"]);
                                ClientScript.RegisterStartupScript(this.GetType(), "वारस फेरफार रजिस्टर पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_pgWarasrVFVI_register.aspx"));
                                                            

                             

                                
                                EnableDisbale();
                                dup6c();


                            }
                            else
                            {
                                btn6CDupCorrection.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('सदर डुप्लिकेट वारस नोंदवहीची योग्य माहिती उपलब्ध नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }




                          
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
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
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);

        }
    
    }

    protected void btn6CView_Click(object sender, EventArgs e)
    {
        try
        {
            Session["waras_vfvi_no"] = Convert.ToString(Session["dupMin"]);
           // Session["mut_name"] = "वारस";

            ClientScript.RegisterStartupScript(this.GetType(), "वारस फेरफार रजिस्टर पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_pgWarasrVFVI_register.aspx"));
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
   
    protected void btn6CView1_Click(object sender, EventArgs e)
    {
        try
        {
            Session["waras_vfvi_no"] = Convert.ToString(Session["Start6CReplace"]);

             
           // Session["mut_name"] = "वारस";

            ClientScript.RegisterStartupScript(this.GetType(), "वारस फेरफार रजिस्टर पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_pgWarasrVFVI_register.aspx"));
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

    public void dup6c()
    {
        try
        {
            obj.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no =0");
            obj.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no =0 ");
            obj.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no =0 ");
            obj.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no =0 ");
            obj.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  waras_vfvi_no =0 ");


            DataTable dtdup = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct max(ref_date2),waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no");
            if (dtdup != null && dtdup.Rows.Count == 0)
            {
                btn6CDupCorrection.Enabled = false;
                lbldup6C.Text = "0";
                lbldup6cCount.Text = "0";
                string popupScript = "<script language='javascript'>alert('सदर गावात डुप्लिकेट वारस नोंदवही उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            else
            {

                if (dtdup != null && dtdup.Rows.Count > 0)
                {
                    for (int i = 0; i < dtdup.Rows.Count; i++)
                    {
                        DataTable dupcnt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct * ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no = '" + dtdup.Rows[i]["waras_vfvi_no"] + "' ", "waras_vfvi_no");

                        if (dupcnt != null && dupcnt.Rows.Count > 1)
                        {
                            int reject_status = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi", "Count(distinct waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no = '" + dtdup.Rows[i]["waras_vfvi_no"] + "'  and or_code1=4 and or_code4=2 ", "");

                            if (reject_status == 0)
                            {

                                DataTable dtdupMinMax = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "min(waras_vfvi_no) mindup,max(waras_vfvi_no) maxdup from ( select  max(ref_date2),waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no  ) a");
                                int dupMin = Convert.ToInt32(dtdupMinMax.Rows[0]["mindup"]);
                                int dupMax = Convert.ToInt32(dtdupMinMax.Rows[0]["maxdup"]);
                                String dup6CRange = "  " + dupMin + "  ते  " + dupMax + "";
                                lbldup6C.Text = dup6CRange;
                                Session["dupMin"] = dupMin;

                                lbldup6cCount.Text = Convert.ToString(dtdup.Rows.Count);
                                btn6CDupCorrection.Enabled = true;
                            }
                            else
                            {
                                btn6CDupCorrection.Enabled = false;
                            }


                        }
                        else
                        {
                            DataRow dr_delete = dtdup.Rows[i];
                            dr_delete.Delete();
                            dtdup.AcceptChanges();

                            if (dtdup != null && dtdup.Rows.Count > 0)
                            {
                                for (int j = 0; j < dtdup.Rows.Count; j++)
                                {
                                    dupcnt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct * ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no = '" + dtdup.Rows[j]["waras_vfvi_no"] + "' ", "waras_vfvi_no");
                                    if (dupcnt != null && dupcnt.Rows.Count > 1)
                                    {
                                        DataTable dtdupMinMax = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "min(waras_vfvi_no) mindup,max(waras_vfvi_no) maxdup from ( select  max(ref_date2),waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no  ) a");
                                        int dupMin = Convert.ToInt32(dtdupMinMax.Rows[0]["mindup"]);
                                        int dupMax = Convert.ToInt32(dtdupMinMax.Rows[0]["maxdup"]);
                                        String dup6CRange = "  " + dupMin + "  ते  " + dupMax + "";
                                        lbldup6C.Text = dup6CRange;
                                        Session["dupMin"] = dupMin;

                                        lbldup6cCount.Text = Convert.ToString(dtdup.Rows.Count);
                                        btn6CDupCorrection.Enabled = true;

                                    }
                                    else
                                    {
                                        btn6CDupCorrection.Enabled = false;
                                    }

                                }
                            }
                            else
                            {
                                btn6CDupCorrection.Enabled = false;
                            }




                        }

                    }
                }
                else
                {

                    //DataTable dtdupMinMax = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "min(waras_vfvi_no) mindup,max(waras_vfvi_no) maxdup from ( select  max(ref_date2),waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no  ) a");
                    //int dupMin = Convert.ToInt32(dtdupMinMax.Rows[0]["mindup"]);
                    //int dupMax = Convert.ToInt32(dtdupMinMax.Rows[0]["maxdup"]);
                    //String dup6CRange = "  " + dupMin + "  ते  " + dupMax + "";
                    //lbldup6C.Text = dup6CRange;
                    //Session["dupMin"] = dupMin;

                    //lbldup6cCount.Text = Convert.ToString(dtdup.Rows.Count);
                    //btn6CDupCorrection.Enabled = true;
                }


            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

    public void EnableDisbale()
    {
        try
        {
            Session["dtMr_refdate"] = null;
            Session["deadeceased"] = null;
            Session["dtMr"] = null;
            Session["dtMk"] = null;
            Session["dtMKS"] = null;
            Session["dtMKB"] = null;
            Session["dtMKD"] = null;
            Session["Start6CReplace"] = null;
            Session["dupMin"] = null;
            Session["lastOff6c"] = null;
            grdWarasNames.DataSource = null;
            grdWarasNames.DataBind();
            panelgrdWarasNames.Visible = false;
            lbldeceasedDisp.Visible = false;
            lbldeceased.Visible = false;
            lblTotalKhataNoDisp.Visible = false;
            lblTotalKhataNo.Visible = false;
            lblTotalSurveyNoDisp.Visible = false;
            lblTotalSurveyNo.Visible = false;
            lblWarasDisp.Visible = false;
            lbldeceased.Text = String.Empty;
            lblTotalKhataNo.Text = String.Empty;
            lblTotalSurveyNo.Text = String.Empty;
            lblSelectddup6C.Text = String.Empty;
            lblReplace6C.Text = String.Empty;

            lblSelectddup6Cdisp.Visible = false;
            lblSelectddup6C.Visible = false;
            lblReplace6Cdisp.Visible = false;
            lblReplace6C.Visible = false;
            btndup6cInfo.Visible = false;
            btn6CView.Visible = false;
            btnDup6CReplaceSave.Visible = false;
            btnDup6CReplaceSave.Enabled = false;
            btn6CView1.Visible = false;
            btn6CView1.Enabled = false;
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

        
    }

    protected void btnBacktoOptions_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("utility_pgris.aspx", false);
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