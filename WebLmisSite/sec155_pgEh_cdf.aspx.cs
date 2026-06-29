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
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Net;
using System.Globalization;
using System.Web.Caching;


public partial class pgEh : System.Web.UI.Page
{
    string page_name = "sec155_pgEh_cdf";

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
        obj = new NIC.WebLMISLibrary.clsCommonFunction((clsUser)Session["User"]);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                if (Convert.ToString(Session["ccode"]).Trim() != string.Empty)
                {

                    int village_trans_cnt = 0;
                    string max_vill_trans_cnt = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cdm", " max(edit_trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and lock_flag='Lock' ", "");

                    if (max_vill_trans_cnt == "")
                    {
                        village_trans_cnt = 1;
                    }
                    else
                    {
                        village_trans_cnt = Convert.ToInt32(max_vill_trans_cnt) + 1;
                    }
                    Session["village_trans_cnt"] = village_trans_cnt;
                    
                    
                    
                    int max_trans_cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cdm", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and lock_flag<>'Lock' ", "");
                    if (max_trans_cnt >0)
                    {
                        drpMutNo.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('पुढील सर्व्हे / गट क्रमांकावर १५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफार घेण्यासाठी या पुर्वी तहसिलदारांच्या दुरुस्त्या मान्येतेचा जे परशिष्ट - क तयार केले आहे, त्यासाठी युजर क्रिएशन या अज्ञावली द्वारे तहसिलदारांची मान्यता घेवुन  ई-फेरफार अज्ञावलीद्वारे  फेरफार क्रमांक तयार करणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    DataTable dtMutNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), (string)Session["SchemaName"] + ".edit_mut_new_cdm", "distinct mut_no_old,mut_name_old", "ccode='" + Convert.ToString(Session["ccode"]) + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag='' and  report_status=''", "mut_no_old");
                    if (dtMutNo != null && dtMutNo.Rows.Count > 0)
                    {
                        drpMutNo.DataSource = dtMutNo.DefaultView;
                        drpMutNo.DataValueField = Convert.ToString(dtMutNo.Columns["mut_no_old"]);
                        drpMutNo.DataTextField = Convert.ToString(dtMutNo.Columns["mut_no_old"]);
                        drpMutNo.DataBind();
                        drpMutNo.Items.Insert(0, "--- निवडा---");
                        drpMutNo.Enabled = true;
                       // Session["mut_name"] = Convert.ToString(dtMutNo.Rows[0]["mut_name"]);
                    }
                    else
                    {
                        drpMutNo.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('फेरफाराचा अंमल ७/१२ वर योग्यरीत्या न झाल्याची दुरुस्ती करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }

                }
                else
                {
                    string popupscript = "<script language='javascript'>alert('गाव निवडा.');</Script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupscript);
                }
                Session["page_heading"] = "मंडळ आधिकारी यांनी प्रमाणीत केलेले परंतू योग्यरीत्या अंमल झाला नाही असे फेरफार क्रमांक";
               // Cache[Page.Request.FilePath + "page_heading"] = "१५५ च्या आदेशाच्या दुरुस्तीची माहिती भरणे";
                Cache[Page.Request.FilePath + "page_heading"] = "मंडळ आधिकारी यांनी प्रमाणीत केलेले परंतू योग्यरीत्या अंमल झाला नाही असे फेरफार क्रमांक";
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
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            Session["index"] = e.NewSelectedIndex;
            Session["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumnpin")).Text;
            Session["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            Session["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            Session["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            Session["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            Session["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            Session["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            Session["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            Session["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;
            Session["survey"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblSurvey")).Text;
           // Session["village_trans_cnt"] =  ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblTransNo")).Text;
            Session["mut_name"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblMutName")).Text;
            Session["mut_type"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblMutType")).Text;

            # region[--Odu chk--]




            DataTable dtodu_pending = obj.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi a, " + (string)Session["SchemaName"] + ".mutregister b, " + (string)Session["SchemaName"] + ".mr_sign_data_pending_ferfar c ", "distinct a.mut_no", "((a.ccode = b.ccode and a.ccode = c.ccode and  a.mut_no = b.mut_no and a.mut_no=c.mut_no and a.pin=c.pin and a.pin1=c.pin1 and a.pin2=c.pin2 and a.pin3=c.pin3 and a.pin4=c.pin4 and a.pin5=c.pin5 and a.pin6=c.pin6 and a.pin7=c.pin7 and a.pin8=c.pin8 and or_code4 =0 and a.ccode = '" + Convert.ToString(Session["ccode"]) + "' and ((or_code3=66 and a.remark='Itar-M') or or_code3<>66) and mut_status_code != 2) or (a.ccode = b.ccode and a.ccode = c.ccode and a.mut_no = b.mut_no  and or_code4 =0 and a.ccode = '" + Convert.ToString(Session["ccode"]) + "' and  (or_code3=69  or or_code3=70))) and a.pin='" + Convert.ToString(Session["pin"]) + "' and a.pin1='" + Convert.ToString(Session["pin1"]) + "' and a.pin2='" + Convert.ToString(Session["pin2"]) + "' and  a.pin3='" + Convert.ToString(Session["pin3"]) + "' and a.pin4='" + Convert.ToString(Session["pin4"]) + "'  and a.pin5='" + Convert.ToString(Session["pin5"]) + "' and a.pin6='" + Convert.ToString(Session["pin6"]) + "' and a.pin7='" + Convert.ToString(Session["pin7"]) + "' and a.pin8='" + Convert.ToString(Session["pin8"]) + "' ", "a.mut_no");
            if (dtodu_pending.Rows.Count > 0)
            {
                if (dtodu_pending.Rows.Count == 1)
                {
                    string popupScript122 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ओ.डी.यु.[ODU] मधील फेरफार क्रमांक " + dtodu_pending.Rows[0]["mut_no"] + " प्रलंबित आहे. तो प्रमाणित करुन १५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफाराचे  काम करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript122);
                    return;
                }
                else
                {
                    string mutno = string.Empty;
                    for (int i = 0; i < dtodu_pending.Rows.Count; i++)
                    {
                        mutno = dtodu_pending.Rows[i]["mut_no"] + ", ";
                    }
                    mutno = mutno.ToString().TrimEnd(',');

                    string popupScript123 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ओ.डी.यु.[ODU] मधील फेरफार क्रमांक " + mutno + "  प्रलंबित आहेत. ते प्रमाणित करुन १५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफाराचे  काम करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript123);
                    return;
                }
            }
            # endregion[--Odu chk--]

            # region[--eferfar chk--]
            ////DataTable dt_eferfar_pending = obj.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi m," + (string)Session["SchemaName"] + ".mut_kharedi_audit a," + (string)Session["SchemaName"] + ".mutregister r," + (string)Session["SchemaName"] + ".m_village_census mv", "distinct r.mut_no", "m.ccode ='" + Convert.ToString(Session["ccode"]) + "' and m.pin='" + Convert.ToString(Session["pin"]) + "' and m.pin1='" + Convert.ToString(Session["pin1"]) + "' and m.pin2='" + Convert.ToString(Session["pin2"]) + "' and  m.pin3='" + Convert.ToString(Session["pin3"]) + "' and m.pin4='" + Convert.ToString(Session["pin4"]) + "'  and m.pin5='" + Convert.ToString(Session["pin5"]) + "' and m.pin6='" + Convert.ToString(Session["pin6"]) + "' and m.pin7='" + Convert.ToString(Session["pin7"]) + "' and m.pin8='" + Convert.ToString(Session["pin8"]) + "' and m.ccode =a.ccode and m.ccode=r.ccode and a.ccode=r.ccode and m.ccode=mv.ccode and mv.ccode=r.ccode and mv.ccode=a.ccode  and app_name ='eMutation' and m.mut_no= a.mut_no  and m.mut_no=r.mut_no and a.mut_no=r.mut_no and a.pin=m.pin and  a.pin1=m.pin1 and  a.pin2=m.pin2 and  a.pin3=m.pin3 and a.pin4=m.pin4 and  a.pin5=m.pin5 and  a.pin6=m.pin6 and a.pin7=m.pin7 and  a.pin8=m.pin8 and r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  and  r.mut_no > mv.pending_mut_no_cnt ", "r.mut_no");

            ////if (dt_eferfar_pending.Rows.Count > 0)
            ////{
            ////    if (dt_eferfar_pending.Rows.Count == 1)
            ////    {
            ////        string popupScript122 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ई- फेरफार मधील फेरफार क्रमांक " + dt_eferfar_pending.Rows[0]["mut_no"] + " प्रलंबित आहे. तो प्रमाणित करुन १५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफाराचे  काम करा.');</script>";
            ////        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript122);
            ////        return;
            ////    }
            ////    else
            ////    {
            ////        string mutno = string.Empty;
            ////        for (int i = 0; i < dt_eferfar_pending.Rows.Count; i++)
            ////        {
            ////            mutno = dt_eferfar_pending.Rows[i]["mut_no"] + ", ";
            ////        }
            ////        mutno = mutno.ToString().TrimEnd(',');

            ////        string popupScript123 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ई- फेरफार मधील फेरफार क्रमांक " + mutno + "  प्रलंबित आहेत. ते प्रमाणित करुन १५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफाराचे  काम करा.');</script>";
            ////        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript123);
            ////        return;
            ////    }
            ////}

            # endregion[[--edit chk--]

            #region[--Digital Sign Chk--]

            int rorsign_cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".ror_bulk_sign_data", "count(*)", "census_code='" + Convert.ToString(Session["ccode"]) + "' and pin='" + (string)Session["pin"] + "' and pin1='" + (string)Session["pin1"] + "' and pin2='" + (string)Session["pin2"] + "' and pin3='" + (string)Session["pin3"] + "' and pin4='" + (string)Session["pin4"] + "' and pin5='" + (string)Session["pin5"] + "' and pin6='" + (string)Session["pin6"] + "' and pin7='" + (string)Session["pin7"] + "' and pin8='" + (string)Session["pin8"] + "'", "");

            if (rorsign_cnt == 0)
            {

                string popupScript122 = "<script language='javascript'>alert('सदर सर्व्हेचे डाटा साइनिंग चे काम राहिले असल्यामुळे, प्रथम ई - फेरफार या अज्ञावली मध्ये या सर्वेचे डिजिटल साइनिंग चे काम पुर्ण करुन १५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफाराचे  काम करा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript122);
                return;
            }

            #endregion[--Digital Sign Chk--]

            # region[--ODC chk--]
            // ODC Checks
            //report5		I--SW Processing--dcu_holder_detail     ७/१२ व खाता रजिस्टर मधील खात्यावरील नावांचा फ़रक
            //report7		U--Khata type--dcu_holder_detail	खाता रजिस्टर मध्ये चुकीचे निवडलेले खाता प्रकार
            //report15        D--Same name  delete --dcu_form7_khata 	एकाच खात्यातील समान (एकसारखी असलेली) नावे काढणे
            //report16	T--USR no change --dcu_form7_khata 	खात्यातील नावांची क्रमवारी बदलने.


            string popupScript = string.Empty;

            int odc_f7k_pending_r15 = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form7_khata", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "'  and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and flag='D' and report_name='report15'", "");
            if (odc_f7k_pending_r15 > 0)
            {
                popupScript = "\" एकाच खात्यातील समान (एकसारखी असलेली) नावे काढणे \" या पर्यायातील दुरुस्त्या मंडळ अधिकारी यांच्या मान्यतेसाठी प्रलंबित आहे.\\n";
            }

            int odc_f7k_pending_r16 = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_form7_khata", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "'  and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and flag='T' and report_name='report16'", "");
            if (odc_f7k_pending_r16 > 0)
            {
                popupScript = popupScript + "\" खात्यातील नावांची क्रमवारी बदलने \"  या पर्यायातील दुरुस्त्या मंडळ अधिकारी यांच्या मान्यतेसाठी प्रलंबित आहे.\\n";
            }




            DataTable dt_khata_survey = new DataTable();
            dt_khata_survey.Columns.Add("khata_no");
            DataSet ds_khata = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_khata", "distinct khata_no", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "'  and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
            if (ds_khata != null && ds_khata.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow drk in ds_khata.Tables[0].Rows)
                {
                    DataRow drkno = dt_khata_survey.NewRow();
                    drkno["khata_no"] = Convert.ToString(drk["khata_no"]);
                    dt_khata_survey.Rows.Add(drkno);
                    dt_khata_survey.AcceptChanges();
                }

                for (int i = 0; i < dt_khata_survey.Rows.Count; i++)
                {
                    int odc_hd_pending_r5 = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_holder_detail", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and khata_no='" + dt_khata_survey.Rows[i]["khata_no"].ToString() + "' and flag='I' and report_name='report5'  ", "");
                    if (odc_hd_pending_r5 > 0)
                    {
                        popupScript = popupScript + "\" ७/१२ व खाता रजिस्टर मधील खात्यावरील नावांचा फरक ( अहवाल - ५ ) \" या दुरुस्त्या खाता क्रमांक " + dt_khata_survey.Rows[i]["khata_no"].ToString() + " वर मंडळ अधिकारी यांच्या मान्यतेसाठी प्रलंबित आहे.\\n";
                    }

                }


                for (int i = 0; i < dt_khata_survey.Rows.Count; i++)
                {
                    int odc_hd_pending_r7 = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".dcu_holder_detail", "count(*)", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and khata_no='" + dt_khata_survey.Rows[i]["khata_no"].ToString() + "' and flag='U' and report_name='report7'", "");
                    if (odc_hd_pending_r7 > 0)
                    {
                        popupScript = popupScript + "\" खाता रजिस्टर मध्ये चुकीचे निवडलेले खाता प्रकार ( अहवाल - ७) \"  ही दुरुस्ती  खाता क्रमांक " + dt_khata_survey.Rows[i]["khata_no"].ToString() + "  वर मंडळ अधिकारी यांच्या मान्यतेसाठी प्रलंबित आहे.\\n";

                    }

                }



            }

            if (popupScript != string.Empty)
            {

                string popupScript122 = "या सर्व्हे क्रमांकावर ओ.डी.सी.[ODC] मधील,\\n " + popupScript + " या दुरुस्त्या १५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफाराचे  \\'भोगवटादाराची माहिती\\' या पर्याया द्वारे दुरुस्त करा. त्या सर्व नोंदी संबंधीत ७/१२ १५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफाराचे  दुरुस्त करण्यसाठी घेतल्याने या पुढे ओ.डी.सी.[ODC] मधील मंडळ अधिकारी यांची मान्यता देण्यासाठी उपलब्ध राहणार नाहीत याची नोंद घ्यावी.";
                Session["popupScript122"] = popupScript122;

            }




            #endregion[--ODC chk--]







            //if (RadioButtonList1.SelectedIndex == 1)
            //{
            //    string date = System.DateTime.Today.Year.ToString();
            //    Session["date_12_view"] = date;
            //}
            //else
            //{
            //    Session["date_12_view"] = "";

            //}

            Session["date_12_view"] = "";



            Session["reportType"] = "HTML";
            Session["report_Type"] = "EDIT";
            Application["view"] = "2";
            //if (txtsurvey.Text != "")
            //{

            int khata = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "count(*)", "khata_no like '%TKN%' and pin='" + Convert.ToString(Session["pin"]) + "'  and  pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and  pin4='" + Convert.ToString(Session["pin4"]) + "' and  pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and  pin7='" + Convert.ToString(Session["pin7"]) + "' and  pin8='" + Convert.ToString(Session["pin8"]) + "' and ccode='" + Session["ccode"] + "'", "");

                if (khata == 0)
                {
                    //lblMsg.Visible = false;
                    //lblMsg.Text = "";
                    Response.Redirect("repo_pg712_cdf.aspx", false);

                }
                else
                {
                    //lblMsg.Visible = true;
                    //lblMsg.Text = "या सर्व्हे क्रमांकावर TKN खाता क्रमांक आहे. TKN दुरुस्ती करण्यासाठी  लिंक  https://10.187.203.134/odbatool  किंवा  https://10.187.203.134/odc येथे ग्राम महसूल अधिकारी लॉगीन वापरावे.";
                    string popupScript122 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर TKN खाता क्रमांक आहे. TKN दुरुस्ती करण्यासाठी ODC आज्ञावली मध्ये अहवाल १५ ची दुरुस्ती करावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript122);
                }
            //}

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



        //  ClientScript.RegisterStartupScript(this.GetType(), "७/१२ पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_PgHtml712.aspx"));
       
        // DataTable dt = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".eh_mut", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey", "ccode='" + Convert.ToString("") + "'  and mut_no = '" + drpMutNo.SelectedItem.Text + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
    }
    protected void drpMutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (drpMutNo.SelectedIndex != 0)
            {
                Session["mut_no"] = drpMutNo.SelectedItem.Value.ToString();
                ////DataTable dtSurveyNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), "rcis_uni.mut155", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey,mut_type_old,mut_name_old,correction_deal_co", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no_old = '" + drpMutNo.SelectedItem.Text + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                DataTable dtSurveyNo = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), (string)Session["SchemaName"] + ".edit_mut_new_cdm", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey,mut_no_old,mut_type_old,mut_name_old,correction_deal_co", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no_old = '" + drpMutNo.SelectedItem.Text + "' and entry_flag='revert' and lock_flag='' and certify_flag='' and approve_flag=''", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                if (dtSurveyNo != null && dtSurveyNo.Rows.Count > 0)
                {
                    gdvSurveySearch.DataSource = dtSurveyNo.DefaultView;
                    gdvSurveySearch.DataBind();
                    lblSurveyNo.Visible = false;
                    ////lblmuttypeDisp.Visible = true;
                    ////lblmuttypeDisp.Text = drpMutNo.SelectedItem.Text.ToString();

                }
                else
                {
                    lblSurveyNo.Visible = false;
                    string poupscript = "<script language='javascript'>alert(' सर्व्हे क्रमांकाची माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PoupScript", poupscript);
                }
            }
            else
            {
                string poupScript = "<script language='javascript'>alert('फेरफार क्रमांक निवडा.');</Script>";
                ClientScript.RegisterStartupScript(GetType(), "PoupScript", poupScript);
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
    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
        
    }
    protected void lnkselectSurvey_Click(object sender, EventArgs e)
    {
        try
        {

            //ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_LocalNameAdd').style.display = 'block';", true);
            //pnlLocalNameAdd.Visible = true;
            //Response.Redirect("pgCIR.aspx", false);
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
    protected void lnkselect_Click(object sender, EventArgs e)
    {
        try
        {
            ClientScript.RegisterStartupScript(this.GetType(), "७/१२ पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_PgHtml712.aspx"));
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
    protected void btnAgriLocalNameSave_Click(object sender, EventArgs e)
    {
        Response.Redirect("sec155_pgEdit712_cdf.aspx", false);
    }
    protected void Button1_Click1(object sender, EventArgs e)
    {
        Response.Redirect("sec155_pgEh_Rejection.aspx", false);
    }
    protected void txtAgriLocalName_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtBoundryId_TextChanged(object sender, EventArgs e)
    {

    }
    protected void lnkselect_Click1(object sender, EventArgs e)
    {

    }
    protected void lnkselectVI_Click(object sender, EventArgs e)
    {
        try
        {
            Session["MutationDetail"] = drpMutNo.SelectedItem.Value ;
            ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('{0}');</script>", "repo_Report_6D.aspx"));
            return;
            //ClientScript.RegisterStartupScript(this.GetType(), "७/१२ पाहणे", String.Format("<script>window.open('{0}');</script>", "PgReport6D.aspx"));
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