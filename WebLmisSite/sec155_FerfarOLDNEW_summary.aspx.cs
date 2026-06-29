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
using System.Collections.Generic;
using Microsoft.Reporting;
using Microsoft.Reporting.WebForms;

public partial class FerfarOLDNEW_summary : System.Web.UI.Page
{
    clscommonfun con ;
    clsCommonFunction objclscommonfun ;
    clsCommonFunc objFunC;
    string page_name = "आदेश व परिशिष्ट क";
    dsEdit dstext = new dsEdit();

    #region[---- page_Init ----]
    protected void page_Init(object sender, EventArgs e)
    {

        try
        {
            base.OnPreInit(e);
            HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
            HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            HttpContext.Current.Response.Cache.SetNoStore();

            con = new clscommonfun((clsUser)Session["User"]);
            objclscommonfun = new clsCommonFunction((clsUser)Session["User"]);
            objFunC = new clsCommonFunc((clsUser)Session["User"]);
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

    #endregion

    #region[---- Page_Load ----]

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                ShowReport();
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

    #endregion

    #region[----Show-Report----]
    public void ShowReport()
    {
        try
        {
            //RDLC REPORT CODING
            string ccode = Convert.ToString(Session["ccode"]);
            string gaov = Convert.ToString(Session["villagename"]);
            string muttype = Convert.ToString(Session["sub_mut_name"]);
            string surveyno = Convert.ToString(Session["pin"]);
            string mutdate = string.Empty;
            string mutno = string.Empty;
            string transnumber = string.Empty; 

            string tahsildarname = string.Empty;
            string tahname = string.Empty;
            string circlename=string.Empty;
            string talathiname = string.Empty;
            string adeshNo = string.Empty;
            string adeshDate = string.Empty;
            string mutdeal = string.Empty;
            string talathi = string.Empty;
            string talathi_sevarth = string.Empty;
            string circle = string.Empty;
            string circle_sevarth = string.Empty;
                                  

            DataSet dssevarth = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_officermast", "trim(username) as username,user_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            if (dssevarth != null || dssevarth.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dssevarth.Tables[0].Rows)
                {
                    if (Convert.ToString(dr["user_type"]) == "1")
                    {
                        //26-08-2024 onwords display talathi
                        string tal = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct  trim(talathi_id) ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(Session["mut_no"]) + "' ", "");
                        if (tal != string.Empty)
                        {
                           // talathiname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='T' and  servarthid='" + Convert.ToString(tal) + "' and user_status='L'", "");
                            talathiname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", "servarthid='" + Convert.ToString(tal) + "'", "");
                            talathi = talathiname.Split('-')[0];
                            talathi_sevarth = talathiname.Split('-')[1].Split('(')[1].Split(')')[0];
                        }
                    }
                    else if (Convert.ToString(dr["user_type"]) == "2")
                    {
                        //26-08-2024 onwords display CO
                        string cir = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct   trim(circle_id)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(Session["mut_no"]) + "' ", "");
                        if (cir != string.Empty)
                        {
                           // circlename = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='C' and  servarthid='" + Convert.ToString(cir) + "' and user_status='L'", "");
                            circlename = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", " servarthid='" + Convert.ToString(cir) + "'", "");
                            circle = circlename.Split('-')[0];
                            circle_sevarth = circlename.Split('-')[1].Split('(')[1].Split(')')[0];
                        }
                    }

                }
            }
            

            //26-08-2024 onwords display tahasildar
            string tahsildar_sevarthid = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".tbl_ah1_corr", "distinct tahsildar_sevarthid", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "");
            if (tahsildar_sevarthid == string.Empty)
            {
                 tahsildar_sevarthid = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".tbl_ah1_corr_f7k", "distinct tahsildar_sevarthid", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "");
            }
            if (tahsildar_sevarthid != string.Empty)
            {
               // tahsildarname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid||' )'", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='TAH' and user_status='L' and  servarthid='" + Convert.ToString(tahsildar_sevarthid) + "' ", "");
                tahsildarname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid||' )'", " servarthid='" + Convert.ToString(tahsildar_sevarthid) + "' ", "");
                if (tahsildarname != string.Empty)
                {
                    tahname = tahsildarname.Split('-')[0].ToString();
                }
            }

            DataSet ds_old = new DataSet();

            #region[--for ahwal--]

            string flagreport = Convert.ToString(Request.QueryString["report"]);
           // ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,mut_no,deal_text,deal_text_original_old", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'  and deal_text<>''  ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
            ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "distinct  string_agg( distinct rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8  ,'/'),',') as surveyno,mut_no,deal_text,deal_text_original_old", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'  and deal_text<>'' group by mut_no,deal_text,deal_text_original_old ", "");
                mutno = Convert.ToString(ds_old.Tables[0].Rows[0]["mut_no"]);
                //select distinct   string_agg(rtrim(pin||''/''||pin1||''/''||pin2||''/''||pin3||''/''||pin4||''/''||pin5||''/''||pin6||''/''||pin7||''/''||pin8  ,''/''),'','') as pins
                if (Convert.ToString(ds_old.Tables[0].Rows[0]["deal_text_original_old"]) == string.Empty)
                {
                    adeshNo = string.Empty;
                    adeshDate = string.Empty;
                }
                else
                {
                    adeshNo = Convert.ToString(ds_old.Tables[0].Rows[0]["deal_text_original_old"]).Split('#')[0];
                    adeshDate = Convert.ToString(ds_old.Tables[0].Rows[0]["deal_text_original_old"]).Split('#')[1];
                }

            #endregion
           
                mutdate = con.funReturnSingleValue((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "mut_date||'#'||mut_type||'#'||mut_name " ,"ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToInt32(Session["mut_no"]) + "' ", "");

                string m_type = mutdate.Split('#')[1];
                string mut_name = mutdate.Split('#')[2];
                string Deal_VI = string.Empty;
                DataSet tbl_newsurvey_details = new DataSet();
                DataTable Finaldt = new DataTable();
                DataSet dsf7k = new DataSet();
                DataSet dsf7a = new DataSet();
                DataSet dsAh = new DataSet();
                string tashiladar_name = string.Empty;

                string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN  pin2='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";

                            #region[---- switch cases (mut type wise) ----]

                            switch (m_type)
                {
                    #region[---- Mut type 103 : कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती ----]
                    
                    case "103" :
                    #region[--Deal Formation --]
                            
                            
                             tbl_newsurvey_details = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_mutnochange", "* , " + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " and section=1", "");
                            DataSet tbl_newsurvey_details1 = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_mutnochange", "*," + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " and section=2", "");
                            DataSet tbl_newsurvey_details2 = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_mutnochange", "*," + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " and section=3", "");
                            DataSet tbl_newsurvey_details3 = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_mutnochange", "*," + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " and section=4", "");

                          
                            if (tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                            {
                                tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                            }
                            else
                            {
                                if (tbl_newsurvey_details1.Tables[0].Rows.Count > 0)
                                {
                                    tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details1.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                }
                                else
                                {
                                    if (tbl_newsurvey_details2.Tables[0].Rows.Count > 0)
                                    {
                                        tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details2.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                    }
                                    else
                                    {
                                        if (tbl_newsurvey_details3.Tables[0].Rows.Count > 0)
                                        {
                                            tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details3.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                        }

                                    }

                                }


                            }

                            
                            if (tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                            {
                                Deal_VI += "भोगवटादाराचे नावासमोरील फेरफार क्रमांक बदलने : \n";

                                for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                                {
                                    Deal_VI += "खाता क्रमांक : " + tbl_newsurvey_details.Tables[0].Rows[i]["khata_no"] + " , खातेदाराचे नाव : " + tbl_newsurvey_details.Tables[0].Rows[i]["fullname"] + " , जुना फेरफार क्रमांक :" + tbl_newsurvey_details.Tables[0].Rows[i]["old_mut_no"] + " ,  नवीन फेरफार क्रमांक : " + tbl_newsurvey_details.Tables[0].Rows[i]["new_mut_no"] + " , स.क्र./ग.क्र. : " + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + "\n";
                                }
                            }
                            if (tbl_newsurvey_details1.Tables[0].Rows.Count > 0)
                            {
                                Deal_VI += " \n इतर अधिकारातील तपशिलासमोरील फेरफार क्रमांक : \n";
                                for (int i = 0; i < tbl_newsurvey_details1.Tables[0].Rows.Count; i++)
                                {

                                    Deal_VI += "तपशील : " + tbl_newsurvey_details1.Tables[0].Rows[i]["fullname"] + " , जुना फेरफार क्रमांक :" + tbl_newsurvey_details1.Tables[0].Rows[i]["old_mut_no"] + " ,  नवीन फेरफार क्रमांक : " + tbl_newsurvey_details1.Tables[0].Rows[i]["new_mut_no"] + " , स.क्र./ग.क्र. : " + tbl_newsurvey_details1.Tables[0].Rows[i]["pins"] + "\n";
                                }
                            }
                            if (tbl_newsurvey_details2.Tables[0].Rows.Count > 0)
                            {
                                Deal_VI += "\n इतर फेरफार क्रमांकातील फेरफार क्रमांक कमी करणे : \n ";
                                for (int i = 0; i < tbl_newsurvey_details2.Tables[0].Rows.Count; i++)
                                {

                                    Deal_VI += "स.क्र./ग.क्र. :" + tbl_newsurvey_details2.Tables[0].Rows[i]["pins"] + " , जुना फेरफार क्रमांक : " + tbl_newsurvey_details2.Tables[0].Rows[i]["old_mut_no"] + "\n";
                                }
                            }
                            if (tbl_newsurvey_details3.Tables[0].Rows.Count > 0)
                            {
                                Deal_VI += " \n इतर फेरफार क्रमांकात नविन फेरफार क्रमांक समावेश करणे : \n";
                                for (int i = 0; i < tbl_newsurvey_details3.Tables[0].Rows.Count; i++)
                                {

                                    Deal_VI += "स.क्र./ग.क्र. :" + tbl_newsurvey_details3.Tables[0].Rows[i]["pins"] + " ,  नवीन फेरफार क्रमांक : " + tbl_newsurvey_details3.Tables[0].Rows[i]["new_mut_no"] + "\n";
                                }
                            }





                        
                        /*
                           reportParams1.Add(new ReportParameter("ccode", ccode));
                reportParams1.Add(new ReportParameter("gaov", gaov));
                reportParams1.Add(new ReportParameter("taluka", Convert.ToString(Session["TalukaName"])));
                reportParams1.Add(new ReportParameter("jilha", Convert.ToString(Session["DistrictName"])));
                reportParams1.Add(new ReportParameter("mutno", mutno));
                reportParams1.Add(new ReportParameter("mut_name", mut_name));
                reportParams1.Add(new ReportParameter("mutdeal", mutdeal));
                reportParams1.Add(new ReportParameter("mutdate", mutdate.Split(' ')[0]));
                reportParams1.Add(new ReportParameter("tahsildarname", tahsildarname));
                reportParams1.Add(new ReportParameter("tahname", tahname));
                reportParams1.Add(new ReportParameter("transno", transnumber));
                


                reportParams1.Add(new ReportParameter("circlename", circlename));
                reportParams1.Add(new ReportParameter("talathiname", talathiname));

                reportParams1.Add(new ReportParameter("pageno", pageno));
               reportParams1.Add(new ReportParameter("adeshno", adeshNo));
                reportParams1.Add(new ReportParameter("adeshdate", adeshDate));
                         */

                            mut_name = "फेरफार क्रमांकाची दुरुस्ती";
                            mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + " चे ग्राम महसूल अधिकारी " + talathiname + " यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + "  तहसिलदार   " + Convert.ToString(Session["TalukaName"]) + ", मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे खालील दुरुस्त्या करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";

                           
                            #endregion[--End Deal Formation--]
                    
                    break;

                    #endregion

                    #region[---- Mut type 108 : कलम १५५ च्या आदेशाने नवीन ७/१२ तयार करणे ----]
                    case "108":
                            tbl_newsurvey_details = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_newsurvey", "*", "ccode = '" + (string)Session["ccode"] + "' and mut_no='" + Convert.ToInt32(Session["mut_no"]) + "' ", "");

                               // string tashiladar_name = string.Empty;
                                tashiladar_name = objclscommonfun.funReturnSingleValueLink((string)Session["DatabaseName"], "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                if (tashiladar_name == string.Empty)
                                {
                                    tashiladar_name = objclscommonfun.funReturnSingleValueLink((string)Session["DatabaseName"], "rcis_uni.fpusers1", "fullname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                }
                                string allsurvey_new = "";
                                string survey_new = "";
                                if (tbl_newsurvey_details != null)
                                {
                                    for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                                    {
                                        survey_new = tbl_newsurvey_details.Tables[0].Rows[i]["newpin"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin1"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin2"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin3"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin4"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin5"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin5"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin6"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin7"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin8"];

                                        survey_new = survey_new.TrimEnd('/') + ", ";

                                        allsurvey_new += survey_new;
                                    }
                                }
                                allsurvey_new = allsurvey_new.TrimEnd(',');
                                // newpincase +" ,ccode, talathi_sevarthid,newpin, newpin1,newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8,tenure_code, unit, area_type, culti_area, assessment,potkharaba,na_area_h, na_assessment
                                //   0               1       2               3       4       5       6       7           8       9           10      11      12         13   14          15              16      17          18          19 
                                //--------------

                                string tenure = string.Empty;
                                if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["tenure_code"]) == "1")
                                {
                                    tenure = "भोगवटादार वर्ग -1";

                                }
                                if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["tenure_code"]) == "2")
                                {
                                    tenure = "भोगवटादार वर्ग - 2";

                                }
                                if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["tenure_code"]) =="3")
                                {
                                    tenure = "सरकार";

                                }
                                if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["tenure_code"]) == "4")
                                {
                                    tenure = "सरकारी पट्टेदार";

                                }

                                String unit = string.Empty;
                                if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["unit"]) == "1")
                                {
                                    unit = "हे.आर.चौ.मी";

                                }
                                if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["unit"]) == "2")
                                {
                                    unit = "आर.चौ.मी";

                                }

                              //  lblDealDetails.Text = "नोंदीचा प्रकार : " + Convert.ToString(Session["sub_mut_name"]).Trim() + "&nbsp;&nbsp;&nbsp; " + "फेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "&nbsp;&nbsp;&nbsp; " + "माहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4];
                               // Deal_VI += "\n अचूक संगणकीकृत ७/१२ व खाते तयार करण्यासाठी तहसीलदार " + Convert.ToString(Session["TalukaName"]) +"";
                               // Deal_VI += " यांनी महाराष्ट्र जमीन  महसुल अधिनियम १९६६ च्या कलम १५५ प्रमाणे दिलेल्या आदेश क्रमांक : कलम १५५ दुरुस्ती/हस्तलिखित नवीन ७/१२ तयार करणे/" + Session["adhesh_no"].ToString() + "/" + System.DateTime.Now.Year + " दिनांक :" + Session["adhesh_date"].ToString() + " प्रमाणे या गावातील खाली नमूद केलेल्या स.क्र./ग.क्र. चे हस्तलिखित दप्तरातील जे ७/१२ संगणकीकृत करण्यात आले नव्हते त्याची डेटा एन्ट्री करून आवश्यक ७/१२ संगणकीकृत करण्यात आले आहेत. ";
                                Deal_VI += "सदर गावातील  खाली नमूद केलेल्या स.क्र./ग.क्र. चे हस्तलिखित दप्तरातील जे ७/१२ संगणकीकृत करण्यात आले नव्हते त्याची डेटा एन्ट्री करून आवश्यक ७/१२ संगणकीकृत करायचे आहेत. ";
                                if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["area_type"]) == "1")
                                {
                                    Deal_VI += "\nस.क्र./ग.क्र. : " + allsurvey_new + " लागवडीयोग्य क्षेत्र : " + tbl_newsurvey_details.Tables[0].Rows[0]["culti_area"] + " आकारणी :" + tbl_newsurvey_details.Tables[0].Rows[0]["assessment"] + " पोटखराबा क्षेत्र : " + tbl_newsurvey_details.Tables[0].Rows[0]["potkharaba"] + " एकक : " + unit + " भूधारणा  : " + tenure;
                                }
                                else
                                {
                                    Deal_VI += "\nस.क्र./ग.क्र. : " + allsurvey_new + " एन. ए. क्षेत्र : " + tbl_newsurvey_details.Tables[0].Rows[0]["na_area_h"] + " आकारणी : " + tbl_newsurvey_details.Tables[0].Rows[0]["na_assessment"] + " एकक : " + unit + " भूधारणा : " + tenure;
                                }

                                mut_name = "नविन ७/१२";
                                mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी  शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + " चे ग्राम महसूल अधिकारी " + talathiname + " यांनी हस्तलिखीत मध्ये तयार असलेल्या परंतू अद्याप संगणिकृत न झालेल्या ७/१२ ची डाटा एंट्री करण्यास अनुमती देण्याचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + " , मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे नविन ७/१२ तयार करणे, आदेश क्रमांक : " + adeshNo + " आदेश दिनांक " + adeshDate + " सक्षम आधिकारी :  जिल्हाधिकारी/उपविभागीय अधिकारी/तहसिलदार प्रमाणे फेरफार घेऊन खाली नमुद केलेले स.क्र. / ग.क्र. चे नविन ७/१२ तयार करण्यास अनुमती देणे आहे. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                    break;

                    #endregion

                    #region[---- Mut type 122 : आदेशाने नवीन ७/१२ तयार करणे ----]

                    case "122":
                    tbl_newsurvey_details = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_newsurvey_order", "*", "ccode = '" + (string)Session["ccode"] + "' and mut_no='" + Convert.ToInt32(Session["mut_no"]) + "' ", "");

                    // string tashiladar_name = string.Empty;
                    tashiladar_name = objclscommonfun.funReturnSingleValueLink((string)Session["DatabaseName"], "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                    if (tashiladar_name == string.Empty)
                    {
                        tashiladar_name = objclscommonfun.funReturnSingleValueLink((string)Session["DatabaseName"], "rcis_uni.fpusers1", "fullname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                    }
                     allsurvey_new = "";
                     survey_new = "";
                    if (tbl_newsurvey_details != null)
                    {
                        for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                        {
                            survey_new = tbl_newsurvey_details.Tables[0].Rows[i]["newpin"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin1"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin2"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin3"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin4"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin5"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin5"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin6"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin7"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin8"];

                            survey_new = survey_new.TrimEnd('/') + ", ";

                            allsurvey_new += survey_new;
                        }
                    }
                    allsurvey_new = allsurvey_new.TrimEnd(',');
                    // newpincase +" ,ccode, talathi_sevarthid,newpin, newpin1,newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8,tenure_code, unit, area_type, culti_area, assessment,potkharaba,na_area_h, na_assessment
                    //   0               1       2               3       4       5       6       7           8       9           10      11      12         13   14          15              16      17          18          19 
                    //--------------

                     tenure = string.Empty;
                    if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["tenure_code"]) == "1")
                    {
                        tenure = "भोगवटादार वर्ग -1";

                    }
                    if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["tenure_code"]) == "2")
                    {
                        tenure = "भोगवटादार वर्ग - 2";

                    }
                    if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["tenure_code"]) == "3")
                    {
                        tenure = "सरकार";

                    }
                    if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["tenure_code"]) == "4")
                    {
                        tenure = "सरकारी पट्टेदार";

                    }

                     unit = string.Empty;
                    if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["unit"]) == "1")
                    {
                        unit = "हे.आर.चौ.मी";

                    }
                    if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["unit"]) == "2")
                    {
                        unit = "आर.चौ.मी";

                    }

                    //  lblDealDetails.Text = "नोंदीचा प्रकार : " + Convert.ToString(Session["sub_mut_name"]).Trim() + "&nbsp;&nbsp;&nbsp; " + "फेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "&nbsp;&nbsp;&nbsp; " + "माहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4];
                    // Deal_VI += "\n अचूक संगणकीकृत ७/१२ व खाते तयार करण्यासाठी तहसीलदार " + Convert.ToString(Session["TalukaName"]) +"";
                    // Deal_VI += " यांनी महाराष्ट्र जमीन  महसुल अधिनियम १९६६ च्या कलम १५५ प्रमाणे दिलेल्या आदेश क्रमांक : कलम १५५ दुरुस्ती/हस्तलिखित नवीन ७/१२ तयार करणे/" + Session["adhesh_no"].ToString() + "/" + System.DateTime.Now.Year + " दिनांक :" + Session["adhesh_date"].ToString() + " प्रमाणे या गावातील खाली नमूद केलेल्या स.क्र./ग.क्र. चे हस्तलिखित दप्तरातील जे ७/१२ संगणकीकृत करण्यात आले नव्हते त्याची डेटा एन्ट्री करून आवश्यक ७/१२ संगणकीकृत करण्यात आले आहेत. ";
                    Deal_VI += "सदर गावातील  खाली नमूद केलेल्या स.क्र./ग.क्र. चे आवश्यक नवीन ७/१२ संगणकीकृत करायचे आहेत. ";
                    if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["area_type"]) == "1")
                    {
                        Deal_VI += "\nस.क्र./ग.क्र. : " + allsurvey_new + " लागवडीयोग्य क्षेत्र : " + tbl_newsurvey_details.Tables[0].Rows[0]["culti_area"] + " आकारणी :" + tbl_newsurvey_details.Tables[0].Rows[0]["assessment"] + " पोटखराबा क्षेत्र : " + tbl_newsurvey_details.Tables[0].Rows[0]["potkharaba"] + " एकक : " + unit + " भूधारणा  : " + tenure;
                    }
                    else
                    {
                        Deal_VI += "\nस.क्र./ग.क्र. : " + allsurvey_new + " एन. ए. क्षेत्र : " + tbl_newsurvey_details.Tables[0].Rows[0]["na_area_h"] + " आकारणी : " + tbl_newsurvey_details.Tables[0].Rows[0]["na_assessment"] + " एकक : " + unit + " भूधारणा : " + tenure;
                    }

                    mut_name = "नविन ७/१२";
                    mutdeal = "" + Convert.ToString(gaov) + " चे ग्राम महसूल अधिकारी " + talathiname + " यांनी आवश्यक नवीन ७/१२ संगणकीकृत करण्यास अनुमती देण्याचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६  अन्वये नवीन ७/१२ संगणकीकृत करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + " , मला महाराष्ट्र जमीन महसुल अधिनियम १९६६  प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे नविन ७/१२ तयार करणे, आदेश क्रमांक : " + adeshNo + " आदेश दिनांक " + adeshDate + " सक्षम आधिकारी :  जिल्हाधिकारी/उपविभागीय अधिकारी/तहसिलदार प्रमाणे फेरफार घेऊन खाली नमुद केलेले स.क्र. / ग.क्र. चे नविन ७/१२ तयार करण्यास अनुमती देणे आहे. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                    break;

                    #endregion

                    #region[---- Mut type 109 : कलम १५५ च्या आदेशाने चुकीची भूधारणा दुरुस्त करणे ----]

                    case "109":
                     #region[--Deal Formation --]
                            tbl_newsurvey_details = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_tenurechange", "* , " + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                            DataSet tbl_mutdeal = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "*", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                            string aadeshkarmank = string.Empty;
                            string aadeshdate = string.Empty;
                            tashiladar_name = string.Empty;
                       
                            if (tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                            {
                                tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                            }
                            if (tashiladar_name == string.Empty)
                            {
                                tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "fullname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                            }
                            Deal_VI = string.Empty;
                            Deal_VI += " सदर गावातील खाली नमूद केलेल्या स.क्र./ग.क्र. मध्ये चुकीच्या भूधारणा पद्धती निवडण्यात आल्या होत्या असे निदर्शनास आल्याने या स.क्र./ग.क्र. साठी योग्य भूधारणा देण्याबाबत च्या आदेशाने खालील प्रमाणे नमूद ग.क्र./ स.क्र. च्या भूधारणा दुरुस्त करायच्या आहेत.\n";
                            for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                            {
                                Deal_VI += "स.क्र./ग.क्र. :" + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + " , सध्याची भूधारणा पद्धती : " + tbl_newsurvey_details.Tables[0].Rows[i]["old_tenure_name"] + " , बदलून कायम केलेली भूधारणा पद्धती :" + tbl_newsurvey_details.Tables[0].Rows[i]["new_tenure_name"] + "\n";
                            }
                            mut_name = "चुकीची भूधारणा दुरुस्ती";
                            mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + "    चे ग्राम महसूल अधिकारी  " + talathiname + " यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + ", मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे चुकीची भूधारणा दुरुस्त्या करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                            #endregion[--End Deal Formation--]
                    break;

                    #endregion

                    #region[---- Mut type 127 : आदेशाने सरकार भूधारणा असलेल्या परंतु निरंक उपभूधारणा असलेल्या सर्व्हे क्रमांकांची दुरुस्ती ----]

                    case "127":
                    #region[--Deal Formation --]
                    tbl_newsurvey_details = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_tenurechange_order", "* , " + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "  and approval_flag=true", "");
                    ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".tbl_tenurechange_order", "distinct  string_agg( distinct rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8  ,'/'),',') as surveyno", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "  and approval_flag=true ", "");
                    if (tbl_newsurvey_details != null && tbl_newsurvey_details.Tables.Count > 0 && tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                    {
                        tbl_mutdeal = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "*", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                        aadeshkarmank = string.Empty;
                        aadeshdate = string.Empty;
                        tashiladar_name = string.Empty;
                        if (tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                        {
                            tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                        }
                        if (tashiladar_name == string.Empty)
                        {
                            tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "fullname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                        }
                        Deal_VI = string.Empty;
                        Deal_VI += "सदर गावातील खाली नमूद केलेल्या स.क्र./ग.क्र. मध्ये सरकार भूधारणा प्रकाराचे उपभूधारणा/उप-उपभूधारणा प्रकार निवडण्यात आले नाहीत असे निदर्शनास आल्याने या स.क्र./ग.क्र. साठी सरकार भूधारणेचा योग्य उपभूधारणा/उप-उपभूधारणा प्रकार निवडण्याबाबत च्या आदेशाने खालील प्रमाणे नमूद ग.क्र./ स.क्र. च्या सरकार भूधारणेचा उपभूधारणा/उप-उपभूधारणा प्रकार दुरुस्त करायच्या आहेत.\n";
                        for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[i]["new_tenure_sub1_name"]) != string.Empty)
                            {
                                Deal_VI += "स.क्र./ग.क्र. :" + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + " , भूधारणा पद्धती : " + tbl_newsurvey_details.Tables[0].Rows[i]["old_tenure_name"] + " , सध्याची उपभूधारणा पद्धती : निरंक, सध्याची उप-उपभूधारणा पद्धती : निरंक, बदलून कायम केलेली उपभूधारणा पद्धती :" + tbl_newsurvey_details.Tables[0].Rows[i]["new_tenure_sub_name"] + ", बदलून कायम केलेली उप-उपभूधारणा पद्धती :" + tbl_newsurvey_details.Tables[0].Rows[i]["new_tenure_sub1_name"] + "\n";
                            }
                            else
                            {
                                Deal_VI += "स.क्र./ग.क्र. :" + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + " , भूधारणा पद्धती : " + tbl_newsurvey_details.Tables[0].Rows[i]["old_tenure_name"] + " , सध्याची उपभूधारणा पद्धती : निरंक, सध्याची उप-उपभूधारणा पद्धती : निरंक, बदलून कायम केलेली उपभूधारणा पद्धती :" + tbl_newsurvey_details.Tables[0].Rows[i]["new_tenure_sub_name"] + "\n";
                            }
                        }
                        mut_name = "आदेशाने सरकार भूधारणा असलेल्या परंतु निरंक उपभूधारणा असलेल्या सर्व्हे क्रमांकांची दुरुस्ती";
                        mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + "    चे ग्राम महसूल अधिकारी  " + talathiname + " यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + ", मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे आदेशाने सरकार भूधारणा असलेल्या  परंतु निरंक उपभूधारणा असलेल्या प्रकारांची दुरुस्त्या करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                    #endregion[--End Deal Formation--]
                    }
                    break;

                    #endregion

                    #region[---- Mut type 125 : गावातील चालू फेरफार क्रमांका पेक्षा मोठ्या फेरफार क्रमांकाना  कायम करणे ----]

                    case "125":
                           tbl_newsurvey_details = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_bigmutnochange", "*" , "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " ", "");
                          if (tbl_newsurvey_details != null && tbl_newsurvey_details.Tables.Count > 0 && tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                          {
                               tbl_mutdeal = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "*", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                              // aadeshkarmank = string.Empty;
                              // aadeshdate = string.Empty;

                                aadeshkarmank = Convert.ToString(ds_old.Tables[0].Rows[0]["deal_text_original_old"]).Split('#')[0];
                                aadeshdate = Convert.ToString(ds_old.Tables[0].Rows[0]["deal_text_original_old"]).Split('#')[1];
                               tashiladar_name = string.Empty;
                              if (tbl_newsurvey_details != null && tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                              {
                                  tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                  if (tashiladar_name == string.Empty)
                                  {
                                      tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "fullname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                  }
                              }
                              Deal_VI = string.Empty;
                              Deal_VI += "सदर गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करणे बाबत तहसीलदार " + Convert.ToString(Session["TalukaName"]) + " यांचे  आदेश क्रमांक  : कलम १५५  गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करणे बाबत/" + aadeshkarmank + "/" + System.DateTime.Now.Year + "  दिनांक : " + aadeshdate + " अन्वये मान्यता दिली आहे म्हणून फेरफार नोंद घेतली. \n";

                              for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                              {
                                  Deal_VI += "\n फेरफार क्रमांक :" + tbl_newsurvey_details.Tables[0].Rows[i]["big_mut_no"] + " \t शेरा :" + tbl_newsurvey_details.Tables[0].Rows[i]["mut_no_remark"] + "  \n";
                              }

                              mut_name = "गावातील चालू फेरफार क्रमांका पेक्षा मोठ्या फेरफार क्रमांकाना कायम करणे";
                              mutdeal = "सदर गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करणे बाबत शासन निर्णय दि . १७/०३/२०१२  अन्वये निर्देश दिले आहेत . त्याप्रमाणे ७/१२ सांगाकीकृत करताना गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करणेसाठी  खाली नमूद केलेल्या  मोठे असलेले फेरफार क्रमांक ग्राम महसूल अधिकारी यांनी सादर केलेल्या ऑनलाईन विनंतीची खात्री करून  मी " + tashiladar_name + " तहसिलदार " +  Convert.ToString(Session["TalukaName"]) + " यांचे  आदेश क्रमांक  : कलम १५५  गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करणे बाबत/" + aadeshkarmank + "/" + System.DateTime.Now.Year + "  दिनांक : " + aadeshdate + " अन्वये मान्यता दिली आहे म्हणून फेरफार नोंद घेतली. \n";
                          }


                            break;

                    #endregion

                    #region[---- Mut type 124 : भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे ----]

                    case "124":
                   
                            #region[--Deal Formation --]
                             pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";
                            tbl_newsurvey_details = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_form1c_change", "* , " + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " and approval_flag = true  ", "");
                             tbl_mutdeal = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "*", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                           //  aadeshkarmank = string.Empty;
                           //  aadeshdate = string.Empty;

                       
                           

                           
                             tashiladar_name = string.Empty;
                            if (tbl_newsurvey_details != null && tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                            {
                                tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                if (tashiladar_name == string.Empty)
                                {
                                    tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "fullname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                }
                            }
                            Deal_VI = string.Empty;
                            Deal_VI += "भूधारणा वर्ग -२ असलेल्या  ७/१२ वर नियंत्रित सत्ता प्रकार योग्यरीत्या नमूद करणेबाबत व त्याचे योग्य ती शर्तीची नोंद ७/१२ चे इतर हक्कात नमूद करणे बाबत शासन निर्णय दि . १७/०३/२०१२  अन्वये निर्देश दिले आहेत . त्याप्रमाणे ७/१२ सांगाकीकृत करताना भोगवटादार वर्ग २ मधील खाली नमूद केलेल्या सर्वे नंबर / गट नंबर साठी   ग्राम महसूल अधिकारी  यांनी सादर केलेल्या ऑनलाईन विनंतीची खात्री करून तहसीलदार " + Convert.ToString(Session["TalukaName"]) + " यांचे  आदेश क्रमांक  : कलम १५५  भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे च्या आदेश नुसार भोगवटदार वर्ग-२ चा नियंत्रित सत्ता प्रकाराचे वर्गीकरण करण्यास व योग्य ती शर्तीची नोंद ७/१२ चे इतर हक्कात नमूद करणे बाबत/" + adeshNo + "/" + System.DateTime.Now.Year + "  दिनांक : " + adeshDate + " अन्वये मान्यता दिली आहे. \n";

                            for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                            {
                                Deal_VI += "\n स.क्र./ग.क्र. :" + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + " \t भूधारणा पद्धती :भोगवटदार वर्ग - २ \t  नियंत्रित सत्ता प्रकार :  " + tbl_newsurvey_details.Tables[0].Rows[i]["discription"] + " \t ७/१२ वरील इतर आधिकारामध्ये दिसणारा तपशील : " + tbl_newsurvey_details.Tables[0].Rows[i]["tenure_sub_name"] + "\n";
                            }

                            mut_name = "भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे";
                            mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + "    चे ग्राम महसूल अधिकारी  " + talathiname + " यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + ", मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे हस्तलिखित अभिलेखांवरून खात्री करून ऑनलाईन ७/१२ मध्ये निवडलेली भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये  \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                            #endregion[--End Deal Formation--]
                    break;

                    #endregion

                    #region[---- Mut type 121 : चुकीने नोंदविलेल्या  भोगवटदार वर्ग - १ चा उपप्रकार निरंक करणे ----]

                    case "121":
                        #region[--Deal Formation --]
                          
                             tbl_newsurvey_details = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_subtenurechange", "* , " + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                             tbl_mutdeal = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "*", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                             aadeshkarmank = string.Empty;
                             aadeshdate = string.Empty;
                             tashiladar_name = string.Empty;

                             if (tbl_mutdeal != null &&  tbl_mutdeal.Tables.Count>0 && tbl_mutdeal.Tables[0].Rows.Count>0)
                             {
                                 aadeshkarmank = tbl_mutdeal.Tables[0].Rows[0]["deal_text_original_old"].ToString().Split('#')[0];
                                 aadeshdate = tbl_mutdeal.Tables[0].Rows[0]["deal_text_original_old"].ToString().Split('#')[1];
                             }


                             if (tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                             {
                                 tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                             }
                            if (tashiladar_name == string.Empty)
                            {
                                tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "fullname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                            }
                             Deal_VI = string.Empty;
                           // Deal_VI += "शासन निर्णया प्रमाणे ७/१२ चे संगणकीकरण करताना अचूक संगणकीकृत ७/१२ व खाते तयार करण्यासाठी तालुका :- " + Convert.ToString(Session["TalukaName"]) + " तहसीलदार (" + tashiladar_name + ") यांनी  महाराष्ट्र जमीन  महसुल अधिनियम १९६६ च्या कलम १५५ प्रमाणे दिलेल्या आदेश क्रमांक क.१५५/ चुकीच्या भूधारणाची दुरुस्ती /" + aadeshkarmank + "/" + System.DateTime.Now.Year + "  दिनांक :- " + aadeshdate + " प्रमाणे या गावातील खाली नमूद केलेल्या स.नं./ग.नं. मध्ये चुकीच्या भूधारना पद्धती निवडण्यात आल्या होत्या असे निदर्शनास आलेने या स.नं. / ग. नं साठी योग्य भूधारना देण्याबाबत च्या आदेशाने खालील प्रमाणे नमूद ग.नं/ स. नं. च्या भूधारना दुरुस्त करणेत आल्या आहेत .   \n";
                           // Deal_VI = "नोंदीचा प्रकार : " + Convert.ToString(Session["sub_mut_name"]).Trim() + "\n &nbsp;" + "फेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\n &nbsp;माहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4] + "\n\n";
                           // Deal_VI += "अचूक संगणकीकृत ७/१२ व खाते तयार करण्यासाठी तहसीलदार " + Convert.ToString(Session["TalukaName"]) + "  यांनी महाराष्ट्र जमीन  महसुल अधिनियम १९६६ च्या कलम १५५ प्रमाणे दिलेल्या आदेश क्रमांक :  कलम १५५ दुरुस्ती/चुकीने नोंदविलेल्या भोगवटदार वर्ग-१ चा उपप्रकार निरंक करणे/" + aadeshkarmank + "/" + System.DateTime.Now.Year + "  दिनांक : " + aadeshdate + " प्रमाणे या गावातील खाली नमूद केलेल्या स.क्र./ग.क्र. मध्ये चुकीने भोगवटदार वर्ग-१ चा उपप्रकार निवडण्यात आला होता असे निदर्शनास आल्याने या स.क्र./ग.क्र. साठी चुकीने नोंदविलेल्या भोगवटदार वर्ग-१ चा उपप्रकार निरंक करण्याबाबत च्या आदेशाने खालील प्रमाणे नमूद ग.क्र./ स.क्र. च्या भूधारणा भोगवटदार वर्ग-१ चा उपप्रकार निरंक करण्यात आला आहे.\n";
                            Deal_VI += "प्रत्येक ७/१२ वर नमूद भूधारणा योग्यरीत्या नमूद कारणेबाबत व त्याचे उपप्रकाराची योग्य ती शर्तीची नोंद ७/१२ चे इतर हक्कात नमूद करणे बाबत शासन निर्णय दि . १७/०३/२०१२  अन्वये निर्देश दिले आहेत . त्याप्रमाणे ७/१२ सांगाकीकृत करताना भोगवटादार वर्ग १ मधील खाली नमूद केलेल्या सर्वे नंबर / गट नंबर साठी चुकीचा भूधारणा उपप्रकार निवडला असल्याचे निदर्शनास आलेवरून ग्राम महसूल अधिकारी  यांनी सादर केलेल्या ऑनलाईन विनंतीची खात्री करून तहसीलदार " + Convert.ToString(Session["TalukaName"]) + " यांचे आदेश क्रमांक  : कलम १५५ दुरुस्ती/चुकीने नोंदविलेल्या भोगवटदार वर्ग-१ चा उपप्रकार निरंक करणे/" + aadeshkarmank + "/" + System.DateTime.Now.Year + "  दिनांक : " + aadeshdate + " अन्वये मान्यता दिली आहे म्हणून फेरफार नोंद घेतली.\n"; 
                            for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                            {
                                string subtenure = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub", "tenure_sub_name", "tenure_code=1 and tenure_sub_code=" + tbl_newsurvey_details.Tables[0].Rows[i]["old_tenure_sub_code"] + "", "");
                                //Deal_VI += "स.क्र./ग.क्र. :" + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + " , सध्याची भूधारणा पद्धती : " + tbl_newsurvey_details.Tables[0].Rows[i]["old_tenure_name"] + " , बदलून कायम केलेली भूधारणा पद्धती :" + tbl_newsurvey_details.Tables[0].Rows[i]["new_tenure_name"] + "\n";
                               // Deal_VI += "स.क्र./ग.क्र. :" + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + "\n";
                                Deal_VI += "स.क्र./ग.क्र. :" + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + " \nभूधारणा पद्धती :भोगवटदार वर्ग - १  \nनिरंक करण्याचा भोगवटदार वर्ग-१ चा उपप्रकार :  " + subtenure + "\n";
                            }
                           // Deal_VI += " या प्रमाणे दुरुस्ती करणे बाबत चा आदेश पाहून दुरुस्तीची नोंद घेतली.  \n";
                            #endregion[--End Deal Formation--]

                            mut_name = "उपभूधारणा निरंक";
                            mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + " चे ग्राम महसूल अधिकारी  " + talathiname + " यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + "  तहसिलदार   " + Convert.ToString(Session["TalukaName"]) + ", मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे भोगवटदार वर्ग - १ चा उपप्रकार निरंक करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                        
                            break;

                    #endregion

                    #region[---- Mut type 110 : कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे ----]
                        
                    case "110":                                        

                            DataSet ds = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode", "ccode,  pins,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins,mut_no, old_or_code, old_or_subcode, new_or_code, new_or_subcode, '' as old_orname, '' as old_orsubname, '' as new_orname, '' as  new_orsubname, '' as  selected,tah_id,tah_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  new_mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] +" and tah_approval_status=true  and  tal_work_done=true  and tah_approval_date  is not  null", "pins");
                            DataSet ds_mor = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_other_rights", "*", "other_rights_code<>0", "");
                            DataSet ds_mors = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub", "*", "other_rights_code<>0", "");
                            this.FunCreateDTForGrid(ds.Tables[0], ds_mor.Tables[0], ds_mors.Tables[0]);
                         //   DataSet  ds = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode", "* , " + pincase, "ccode = '" + (string)Session["ccode"] + "' and  new_mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                             tbl_mutdeal = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "*", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                             aadeshkarmank = string.Empty;
                             aadeshdate = string.Empty;
                            tashiladar_name = string.Empty;

                        if (ds.Tables[0].Rows.Count > 0)
                            {
                                tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + ds.Tables[0].Rows[0]["tah_id"] + "'", "");
                            }

                             if (tbl_mutdeal != null &&  tbl_mutdeal.Tables.Count>0 && tbl_mutdeal.Tables[0].Rows.Count>0)
                             {
                                 aadeshkarmank = tbl_mutdeal.Tables[0].Rows[0]["deal_text_original_old"].ToString().Split('#')[0];
                                 aadeshdate = tbl_mutdeal.Tables[0].Rows[0]["deal_text_original_old"].ToString().Split('#')[1];
                             }


                             Deal_VI += "\n शासन निर्णया प्रमाणे ७/१२ चे संगणकीकरण करताना अचूक संगणकीकृत ७/१२ व खाते तयार करण्यासाठी तहसीलदार तालुका  " + Convert.ToString(Session["TalukaName"]) + " तहसीलदार (" + tashiladar_name + ") यांनी महाराष्ट्र जमीन  महसुल अधिनियम १९६६ च्या कलम १५५ प्रमाणे दिलेल्या आदेश क्रमांक/१५५/" + aadeshkarmank + "/" + System.DateTime.Now.Year + "  दिनांक :- " + aadeshdate + " प्रमाणे या गावातील खाली नमूद केलेल्या स.नं./ग.नं. मध्ये इतर हक्कामध्ये घेणेत आलेल्या फेरफार नोंदी चे प्रकार / उप प्रकार अयोग्य निवडले असल्याचे दिसून आलेने ते योग्य प्रकार / उप प्रकार घेण्यासाठी आदेश झालेने दुरुस्ती मान्यता दिली आहे .    \n";
                             Deal_VI += "\n ";
        foreach (DataRow dr in ((DataTable)Session["_dt"]).Rows)
        {
            if (Convert.ToString(dr["old_orsubname"]) == "")
            {
                if (Convert.ToString(dr["new_orsubname"]) == "")
                {
                    Deal_VI += "स.नं/ग.नं :- " + Convert.ToString(dr["pins"]) + " फेरफार क्रमांक  " + Convert.ToString(dr["mut_no"]) + ",  सध्याचा प्रकार-उपप्रकार : - " + Convert.ToString(dr["old_orname"]) + "  बदलून कायम केलेला प्रकार-उपप्रकार : -   " + Convert.ToString(dr["new_orname"]) +  "   \n";
                }                                                                                                                                                                                                                    
                else                                                                                                                                                                                                                 
                {                                                                                                                                                                                                                    
                    Deal_VI += "स.नं/ग.नं :- " + Convert.ToString(dr["pins"]) + " फेरफार क्रमांक  " + Convert.ToString(dr["mut_no"]) + ",  सध्याचा प्रकार-उपप्रकार : - " + Convert.ToString(dr["old_orname"]) + "  बदलून कायम केलेला प्रकार-उपप्रकार : -   " + Convert.ToString(dr["new_orname"]) + "-" + Convert.ToString(dr["new_orsubname"]) + "   \n";
                }
            }
            else
            {
                if (Convert.ToString(dr["new_orsubname"]) == "")
                {

                    Deal_VI += " स.नं/ग.नं :- " + Convert.ToString(dr["pins"]) + "  फेरफार क्रमांक  " + Convert.ToString(dr["mut_no"]) + ",  सध्याचा प्रकार-उपप्रकार : -  " + Convert.ToString(dr["old_orname"]) + "-" + Convert.ToString(dr["old_orsubname"]) + "  बदलून कायम केलेला प्रकार-उपप्रकार : -  " + Convert.ToString(dr["new_orname"]) + "   \n";
                }                                                                                                                                                                                                                                                                     
                else                                                                                                                                                                                                                                                                  
                {                                                                                                                                                                                                                                                                     
                    Deal_VI += " स.नं/ग.नं :- " + Convert.ToString(dr["pins"]) + "  फेरफार क्रमांक  " + Convert.ToString(dr["mut_no"]) + ",  सध्याचा प्रकार-उपप्रकार : -  " + Convert.ToString(dr["old_orname"]) + "-" + Convert.ToString(dr["old_orsubname"]) + "  बदलून कायम केलेला प्रकार-उपप्रकार : -  " + Convert.ToString(dr["new_orname"]) + "-" + Convert.ToString(dr["new_orsubname"]) + "   \n";
                }
            }
        }
      //  Deal_VI += "\n  या प्रमाणे दुरुस्ती करणे बाबत चा आदेश पाहून दुरुस्तीची नोंद घेतली.  \n";

                         mut_name = "कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे";
                         mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + "    चे ग्राम महसूल अधिकारी  " + talathiname + " यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + ", मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे हस्तलिखित अभिलेखांवरून खात्री करून ऑनलाईन ७/१२ मध्ये निवडलेलाइतर अधिकाराचा प्रकार व उपप्रकार बदलणे करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये  \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";

        break;

                    #endregion

                    #region[---- Mut type 112 : कलम १५५ च्या आदेशाने अहवाल १ ची दुरुस्ती करणे ----]

                    case "112":
                   #region[--Deal Formation --]                           
                                                    
                          //  DataTable Finaldt = new DataTable();
                            Finaldt.Columns.Add("survey");
                            Finaldt.Columns.Add("f7a");
                            Finaldt.Columns.Add("f7k");
                            Finaldt.Columns.Add("pin");
                            Finaldt.Columns.Add("pin1");
                            Finaldt.Columns.Add("pin2");
                            Finaldt.Columns.Add("pin3");
                            Finaldt.Columns.Add("pin4");
                            Finaldt.Columns.Add("pin5");
                            Finaldt.Columns.Add("pin6");
                            Finaldt.Columns.Add("pin7");
                            Finaldt.Columns.Add("pin8");
                          //  DataSet dsf7k = new DataSet();
                          //  DataSet dsf7a = new DataSet();
                            Deal_VI = string.Empty;
                            dsAh = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_ah1_corr", " distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "  union (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase + " from " + Convert.ToString(Session["SchemaName"]) + ".tbl_ah1_corr_f7k where ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + ") ", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");
                            if (dsAh != null && dsAh.Tables.Count > 0 && dsAh.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < dsAh.Tables[0].Rows.Count; i++)
                                {
                                    DataRow dr = Finaldt.NewRow();
                                    dr["survey"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pins"]);
                                    dr["pin"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]);
                                    dr["pin1"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]);
                                    dr["pin2"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]);
                                    dr["pin3"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]);
                                    dr["pin4"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]);
                                    dr["pin5"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]);
                                    dr["pin6"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]);
                                    dr["pin7"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]);
                                    dr["pin8"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]);

                                    String f7a = string.Empty;
                                    dsf7a = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_ah1_corr", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]) + "'", "");
                                    if (dsf7a != null && dsf7a.Tables.Count > 0 && dsf7a.Tables[0].Rows.Count > 0)
                                    {
                                        // f7a = "जिरायत = '" + dsf7a.Tables[0].Rows[i]["jirayat_area_h_new"] + "'\t बागायत= '" + dsf7a.Tables[0].Rows[i]["bagayat_area_h_new"] + "'\t तरी= '" + dsf7a.Tables[0].Rows[i]["tari_area_h_new"] + "'\t वरकस= '" + dsf7a.Tables[0].Rows[i]["varkas_area_h_new"] + "'\t इतर= '" + dsf7a.Tables[0].Rows[i]["itar_area_h_new"] + "'\t एकुण लागवड योग्य = '" + dsf7a.Tables[0].Rows[i]["net_culti_area_h_new"] + "'\t आकारणी= '" + dsf7a.Tables[0].Rows[i]["assessment_new"] + "'\t  जुडी = '" + dsf7a.Tables[0].Rows[i]["judi_new"] + "'\t पो.ख. वर्ग-१= '" + dsf7a.Tables[0].Rows[i]["potkharaba_a_h_new"] + "'\t पो.ख. वर्ग-२= '" + dsf7a.Tables[0].Rows[i]["potkharaba_b_h_new"] + "'\t एन. ए .क्षेत्र= '" + dsf7a.Tables[0].Rows[i]["na_area_h_new"] + "'\t एन. ए .आकारणी= '" + dsf7a.Tables[0].Rows[i]["na_assessment_new"] + "'";
                                        f7a = "जिरायत = " + dsf7a.Tables[0].Rows[0]["jirayat_area_h_new"] + "\t बागायत= " + dsf7a.Tables[0].Rows[0]["bagayat_area_h_new"] + "\t तरी= " + dsf7a.Tables[0].Rows[0]["tari_area_h_new"] + "\t वरकस= " + dsf7a.Tables[0].Rows[0]["varkas_area_h_new"] + "\t इतर= " + dsf7a.Tables[0].Rows[0]["itar_area_h_new"] + "\n एकुण लागवड योग्य = " + dsf7a.Tables[0].Rows[0]["net_culti_area_h_new"] + "\t आकारणी= " + dsf7a.Tables[0].Rows[0]["assessment_new"] + "\t  जुडी = " + dsf7a.Tables[0].Rows[0]["judi_new"] + "\t पो.ख. वर्ग-१= " + dsf7a.Tables[0].Rows[0]["potkharaba_a_h_new"] + "\n पो.ख. वर्ग-२= " + dsf7a.Tables[0].Rows[0]["potkharaba_b_h_new"] + "\t एन. ए .क्षेत्र= " + dsf7a.Tables[0].Rows[0]["na_area_h_new"] + "\t एन. ए .आकारणी= " + dsf7a.Tables[0].Rows[0]["na_assessment_new"] + "";
                                    }
                                    else
                                    {
                                        f7a = string.Empty;
                                    }
                                    dr[1] = f7a;
                                    dsf7k = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_ah1_corr_f7k", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]) + "' and marked<>'Y'", "");
                                    string f7k = string.Empty;
                                    if (dsf7k != null && dsf7k.Tables.Count > 0 && dsf7k.Tables[0].Rows.Count > 0)
                                    {
                                        for (int j = 0; j < dsf7k.Tables[0].Rows.Count; j++)
                                        {
                                            // f7k =  f7k + "खाता.क्र.='" + dsf7k.Tables[0].Rows[j]["khata_no"] + "'\tनाव='" + dsf7k.Tables[0].Rows[j]["fname"] + "' '" + dsf7k.Tables[0].Rows[j]["mname"] + "' " + dsf7k.Tables[0].Rows[j]["lname"] + "' " + dsf7k.Tables[0].Rows[j]["topan_name"] + "'\tक्षेत्र='" + dsf7k.Tables[0].Rows[j]["total_area_h_new"] + "'\tआकारणी='" + dsf7k.Tables[0].Rows[j]["assessment_new"] + "'\tपोट.ख.क्षेत्र=='" + dsf7k.Tables[0].Rows[j]["potkharaba_new"] + "'\n ";
                                            f7k = f7k + "खाता.क्र.=" + dsf7k.Tables[0].Rows[j]["khata_no"] + "\t नाव=" + dsf7k.Tables[0].Rows[j]["fname"] + " " + dsf7k.Tables[0].Rows[j]["mname"] + " " + dsf7k.Tables[0].Rows[j]["lname"] + " " + dsf7k.Tables[0].Rows[j]["topan_name"] + "\tक्षेत्र=" + dsf7k.Tables[0].Rows[j]["total_area_h_new"] + "\tआकारणी=" + dsf7k.Tables[0].Rows[j]["assessment_new"] + "\tपोट.ख.क्षेत्र=" + dsf7k.Tables[0].Rows[j]["potkharaba_new"] + " \n ";
                                        }
                                    }
                                    else
                                    {
                                        f7k = string.Empty;
                                    }
                                    dr[2] = f7k;
                                    Finaldt.Rows.Add(dr);
                                }
                                if (Finaldt != null && Finaldt.Rows.Count > 0)
                                {
                                    Session["dt"] = Finaldt;
                                }
                               
                              //   string tashiladar_name = string.Empty;
                                ////string talathi_name = string.Empty;
                                ////string co_name = string.Empty;
                                ////if (dsf7a.Tables[0].Rows.Count > 0)
                                ////{
                                ////    tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                ////    talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                ////    co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                ////}
                                ////else
                                ////{
                                ////    if (dsf7k.Tables[0].Rows.Count > 0)
                                ////    {
                                ////        tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7k.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                ////        talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                ////        co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                ////    }
                                ////}
                                ////if (talathi_name.Trim() == string.Empty && co_name.Trim() == string.Empty)
                                ////{

                                ////    DataSet dssevarth = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_officermast", "trim(username) as username,user_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                ////    if (dssevarth != null || dssevarth.Tables[0].Rows.Count > 0)
                                ////    {
                                ////        foreach (DataRow dr in dssevarth.Tables[0].Rows)
                                ////        {
                                ////            if (Convert.ToString(dr["user_type"]) == "1")
                                ////            {
                                ////                talathi_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='T' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                ////            }
                                ////            else if (Convert.ToString(dr["user_type"]) == "2")
                                ////            {
                                ////                co_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='C' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                ////            }

                                ////        }
                                ////    }

                                ////}
                                ////else if (talathi_name.Trim() == string.Empty)
                                ////{

                                ////    DataSet dssevarth = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_officermast", "trim(username) as username,user_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                ////    if (dssevarth != null || dssevarth.Tables[0].Rows.Count > 0)
                                ////    {
                                ////        foreach (DataRow dr in dssevarth.Tables[0].Rows)
                                ////        {
                                ////            if (Convert.ToString(dr["user_type"]) == "1")
                                ////            {
                                ////                talathi_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='T' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                ////            }
                                ////            else if (Convert.ToString(dr["user_type"]) == "2")
                                ////            {
                                ////                co_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='C' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                ////            }

                                ////        }
                                ////    }

                                ////}
                                ////else if (co_name.Trim() == string.Empty)
                                ////{
                                ////    DataSet dssevarth = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_officermast", "trim(username) as username,user_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                ////    if (dssevarth != null || dssevarth.Tables[0].Rows.Count > 0)
                                ////    {
                                ////        foreach (DataRow dr in dssevarth.Tables[0].Rows)
                                ////        {
                                ////            if (Convert.ToString(dr["user_type"]) == "1")
                                ////            {
                                ////                talathi_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='T' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                ////            }
                                ////            else if (Convert.ToString(dr["user_type"]) == "2")
                                ////            {
                                ////                co_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='C' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                ////            }

                                ////        }
                                ////    }
                                ////}

                               // Deal_VI = "नोंदीचा प्रकार : " + Convert.ToString(Session["sub_mut_name"]).Trim() + "\n &nbsp;" + "फेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\n &nbsp; माहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4] + "\n\n";

                                string talathi_name = string.Empty;
                                string co_name = string.Empty;
                                tashiladar_name = string.Empty;
                                if (dsf7a.Tables[0].Rows.Count > 0)
                                {
                                    tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid||' )'", "servarthid='" + dsf7a.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                    tahsildarname = tashiladar_name;
                                    talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                    co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                }
                                else
                                {
                                    if (dsf7k.Tables[0].Rows.Count > 0)
                                    {
                                        tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid||' )'", "servarthid='" + dsf7k.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");

                                        tahsildarname = tashiladar_name;
                                        talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                        co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                    }
                                }
                                
                                
                                Deal_VI += "सदर गावातील खाली नमूद केलेल्या संगणकीकृत स.क्र./ग.क्र. चे ७/१२ मध्ये गाव न.न ७ वरील एकूण क्षेत्र व भोगवटादाराचे नावासमोरील क्षेत्राची बेरीज जुळत नाही असे ७/१२ ( अहवाल एक ) दुरुस्त करणे आवश्यक आहे.\n";

                                for (int i = 0; i < Finaldt.Rows.Count; i++)
                                {
                                   // Deal_VI += " स.नं/ग.नं :- " + Convert.ToString(Finaldt.Rows[i]["survey"]) + "\n गाव नमुना ७ वरील क्षेत्र :-\n " + Convert.ToString(Finaldt.Rows[i]["f7a"]) + "\n"

                                    Deal_VI += " स.क्र./ग.क्र. : " + Convert.ToString(Finaldt.Rows[i]["survey"]) + "\n ";
                                    if(Convert.ToString(Finaldt.Rows[i]["f7a"]) != string.Empty)
                                    {
                                     Deal_VI += "  गाव नमुना ७ वरील क्षेत्र :\n " + Convert.ToString(Finaldt.Rows[i]["f7a"]) + "\n";
                                    }
                                    if(Convert.ToString(Finaldt.Rows[i]["f7k"]) != string.Empty)
                                    {
                                    Deal_VI += " भोगवटादाराचे नावासमोरील क्षेत्र :\n " + Convert.ToString(Finaldt.Rows[i]["f7k"]) + "\n";
                                    }
                                }
                            }

                                mut_name = "अहवाल १ ची दुरुस्ती";
                                mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + " चे ग्राम महसूल अधिकारी  " + talathiname + " यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + ", मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे खालील प्रमाणे अहवाल १ च्या दुरुस्त्या करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये  \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                            #endregion[--End Deal Formation--]
                    break;

                    #endregion

                    #region[---- Mut type 113 : आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती करणे ----]

                    case "113":
                            #region[--Deal Formation --]
                            Finaldt.Columns.Add("survey");
                            Finaldt.Columns.Add("f7a");
                            Finaldt.Columns.Add("f7k");
                            Finaldt.Columns.Add("pin");
                            Finaldt.Columns.Add("pin1");
                            Finaldt.Columns.Add("pin2");
                            Finaldt.Columns.Add("pin3");
                            Finaldt.Columns.Add("pin4");
                            Finaldt.Columns.Add("pin5");
                            Finaldt.Columns.Add("pin6");
                            Finaldt.Columns.Add("pin7");
                            Finaldt.Columns.Add("pin8");
                           
                            Deal_VI = string.Empty;
                            dsAh = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", " distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "  union (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase + " from " + Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k where ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + ") ", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");
                            if (dsAh != null && dsAh.Tables.Count > 0 && dsAh.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < dsAh.Tables[0].Rows.Count; i++)
                                {
                                    DataRow dr = Finaldt.NewRow();
                                    dr["survey"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pins"]);
                                    dr["pin"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]);
                                    dr["pin1"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]);
                                    dr["pin2"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]);
                                    dr["pin3"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]);
                                    dr["pin4"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]);
                                    dr["pin5"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]);
                                    dr["pin6"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]);
                                    dr["pin7"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]);
                                    dr["pin8"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]);

                                    String f7a = string.Empty;
                                    dsf7a = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]) + "'", "");
                                    if (dsf7a != null && dsf7a.Tables.Count > 0 && dsf7a.Tables[0].Rows.Count > 0)
                                    {
                                        f7a = "जिरायत = " + dsf7a.Tables[0].Rows[0]["jirayat_area_h_new"] + "\t बागायत= " + dsf7a.Tables[0].Rows[0]["bagayat_area_h_new"] + "\t तरी= " + dsf7a.Tables[0].Rows[0]["tari_area_h_new"] + "\t वरकस= " + dsf7a.Tables[0].Rows[0]["varkas_area_h_new"] + "\t इतर= " + dsf7a.Tables[0].Rows[0]["itar_area_h_new"] + "\n एकुण लागवड योग्य = " + dsf7a.Tables[0].Rows[0]["net_culti_area_h_new"] + "\t आकारणी= " + dsf7a.Tables[0].Rows[0]["assessment_new"] + "\t  जुडी = " + dsf7a.Tables[0].Rows[0]["judi_new"] + "\t पो.ख. वर्ग-१= " + dsf7a.Tables[0].Rows[0]["potkharaba_a_h_new"] + "\n पो.ख. वर्ग-२= " + dsf7a.Tables[0].Rows[0]["potkharaba_b_h_new"] + "\t एन. ए .क्षेत्र= " + dsf7a.Tables[0].Rows[0]["na_area_h_new"] + "\t एन. ए .आकारणी= " + dsf7a.Tables[0].Rows[0]["na_assessment_new"] + "";
                                    }
                                    else
                                    {
                                        f7a = string.Empty;
                                    }
                                    dr[1] = f7a;
                                    dsf7k = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]) + "' and marked<>'Y'", "");
                                    string f7k = string.Empty;
                                    if (dsf7k != null && dsf7k.Tables.Count > 0 && dsf7k.Tables[0].Rows.Count > 0)
                                    {
                                        for (int j = 0; j < dsf7k.Tables[0].Rows.Count; j++)
                                        {
                                            f7k = f7k + "खाता.क्र.=" + dsf7k.Tables[0].Rows[j]["khata_no"] + "\t नाव=" + dsf7k.Tables[0].Rows[j]["fname"] + " " + dsf7k.Tables[0].Rows[j]["mname"] + " " + dsf7k.Tables[0].Rows[j]["lname"] + " " + dsf7k.Tables[0].Rows[j]["topan_name"] + "\tक्षेत्र=" + dsf7k.Tables[0].Rows[j]["total_area_h_new"] + "\tआकारणी=" + dsf7k.Tables[0].Rows[j]["assessment_new"] + "\tपोट.ख.क्षेत्र=" + dsf7k.Tables[0].Rows[j]["potkharaba_new"] + " \n ";
                                        }
                                    }
                                    else
                                    {
                                        f7k = string.Empty;
                                    }
                                    dr[2] = f7k;
                                    Finaldt.Rows.Add(dr);
                                }
                                if (Finaldt != null && Finaldt.Rows.Count > 0)
                                {
                                    Session["dt"] = Finaldt;
                                }
                               
                                string talathi_name = string.Empty;
                                string co_name = string.Empty;
                                tashiladar_name = string.Empty;

                                if (dsf7a.Tables[0].Rows.Count > 0)
                                {
                                    tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid||' )'", "servarthid='" + dsf7a.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                    tahsildarname = tashiladar_name;
                                    talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                    co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                }
                                else
                                {
                                    if (dsf7k.Tables[0].Rows.Count > 0)
                                    {
                                        tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid||' )'", "servarthid='" + dsf7k.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");

                                        tahsildarname = tashiladar_name;
                                        talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                        co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                    }
                                }
                                 Deal_VI += "सदर गावातील खाली नमूद केलेल्या संगणकीकृत स.क्र./ग.क्र. चे ७/१२ मध्ये गाव न.नं. ७ वरील एकूण क्षेत्र व भोगवटादाराच्या नावासमोरील क्षेत्राची दुरुस्ती करायची आहे . \n"; 

                                for (int i = 0; i < Finaldt.Rows.Count; i++)
                                {
                                    Deal_VI += " स.क्र./ग.क्र. : " + Convert.ToString(Finaldt.Rows[i]["survey"]) + "\n गाव नमुना ७ वरील क्षेत्र :\n " + Convert.ToString(Finaldt.Rows[i]["f7a"]) + "\n भोगवटादाराचे नावासमोरील क्षेत्र :\n " + Convert.ToString(Finaldt.Rows[i]["f7k"]) + "\n";
                                }
                            }

                            mut_name = "क्षेत्र दुरुस्ती";
                            mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे . त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी  शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + " चे ग्राम महसूल अधिकारी  " + talathiname + " यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी   " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + ", मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे खालील प्रमाणे ७/१२ मधील क्षेत्र दुरूस्ती करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";


                            
                            #endregion[--End Deal Formation--]
                    break;

                    #endregion

                    #region[---- Mut type 114 : आदेशाने ७/१२ वरील क्षेत्राचे एकक  दुरुस्ती  करणे ----]

                    case "114":
                    
                    Deal_VI += "सदर गावातील खाली नमूद केलेल्या स.क्र./ ग.क्र. च्या सातबारा मध्ये चुकलेले क्षेत्राचे एकक दुरुस्त करायचे आहे. \n";

                            tbl_newsurvey_details = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_unitchange", "* , " + pincase, "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " ", "");
                            if (tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                            {
                                tashiladar_name = string.Empty;

                                if (tbl_newsurvey_details.Tables[0].Rows.Count > 0)
                                {
                                    tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                }
                                if (tashiladar_name == string.Empty)
                                {
                                    tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "fullname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                }

                                for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                                {
                                    Deal_VI += "स.क्र./ग.क्र. : " + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + " , एकूण क्षेत्र :" + tbl_newsurvey_details.Tables[0].Rows[i]["total_area"] + " , चुकलेले एकक  :" + tbl_newsurvey_details.Tables[0].Rows[i]["old_unit_text"] + " ,  दुरुस्त करायचे एकक  : " + tbl_newsurvey_details.Tables[0].Rows[i]["new_unit_text"] + " \n";
                                }
                            }
                            mut_name = "एकक दुरुस्ती";
                            mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + " चे ग्राम महसूल अधिकारी  " + talathiname + " यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + ", मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे खालील ७/१२ मधील एकक दुरूस्ती करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                    break;

                    #endregion

                    #region[---- Mut type 119 : बिनशेती आदेश रद्द ----]

                    case "119":
                            Deal_VI = string.Empty;
                            Finaldt.Columns.Add("survey");
                            Finaldt.Columns.Add("f7a");
                            Finaldt.Columns.Add("f7k");
                            Finaldt.Columns.Add("pin");
                            Finaldt.Columns.Add("pin1");
                            Finaldt.Columns.Add("pin2");
                            Finaldt.Columns.Add("pin3");
                            Finaldt.Columns.Add("pin4");
                            Finaldt.Columns.Add("pin5");
                            Finaldt.Columns.Add("pin6");
                            Finaldt.Columns.Add("pin7");
                            Finaldt.Columns.Add("pin8");

                            dsAh = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_na_cancel", " distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "  union (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase + " from " + Convert.ToString(Session["SchemaName"]) + ".tbl_na_cancel_f7k where ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + ") ", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");
                            if (dsAh != null && dsAh.Tables.Count > 0 && dsAh.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < dsAh.Tables[0].Rows.Count; i++)
                                {
                                    DataRow dr = Finaldt.NewRow();
                                    dr["survey"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pins"]);
                                    dr["pin"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]);
                                    dr["pin1"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]);
                                    dr["pin2"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]);
                                    dr["pin3"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]);
                                    dr["pin4"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]);
                                    dr["pin5"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]);
                                    dr["pin6"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]);
                                    dr["pin7"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]);
                                    dr["pin8"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]);

                                    String f7a = string.Empty;
                                    dsf7a = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_na_cancel", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]) + "'", "");
                                    if (dsf7a != null && dsf7a.Tables.Count > 0 && dsf7a.Tables[0].Rows.Count > 0)
                                    {
                                        // f7a = "जिरायत = '" + dsf7a.Tables[0].Rows[i]["jirayat_area_h_new"] + "'\t बागायत= '" + dsf7a.Tables[0].Rows[i]["bagayat_area_h_new"] + "'\t तरी= '" + dsf7a.Tables[0].Rows[i]["tari_area_h_new"] + "'\t वरकस= '" + dsf7a.Tables[0].Rows[i]["varkas_area_h_new"] + "'\t इतर= '" + dsf7a.Tables[0].Rows[i]["itar_area_h_new"] + "'\t एकुण लागवड योग्य = '" + dsf7a.Tables[0].Rows[i]["net_culti_area_h_new"] + "'\t आकारणी= '" + dsf7a.Tables[0].Rows[i]["assessment_new"] + "'\t  जुडी = '" + dsf7a.Tables[0].Rows[i]["judi_new"] + "'\t पो.ख. वर्ग-१= '" + dsf7a.Tables[0].Rows[i]["potkharaba_a_h_new"] + "'\t पो.ख. वर्ग-२= '" + dsf7a.Tables[0].Rows[i]["potkharaba_b_h_new"] + "'\t एन. ए .क्षेत्र= '" + dsf7a.Tables[0].Rows[i]["na_area_h_new"] + "'\t एन. ए .आकारणी= '" + dsf7a.Tables[0].Rows[i]["na_assessment_new"] + "'";
                                        f7a = "जिरायत = " + dsf7a.Tables[0].Rows[0]["jirayat_area_h_new"] + "\t बागायत= " + dsf7a.Tables[0].Rows[0]["bagayat_area_h_new"] + "\t तरी= " + dsf7a.Tables[0].Rows[0]["tari_area_h_new"] + "\t वरकस= " + dsf7a.Tables[0].Rows[0]["varkas_area_h_new"] + "\t इतर= " + dsf7a.Tables[0].Rows[0]["itar_area_h_new"] + "\n एकुण लागवड योग्य = " + dsf7a.Tables[0].Rows[0]["net_culti_area_h_new"] + "\t आकारणी= " + dsf7a.Tables[0].Rows[0]["assessment_new"] + "\t  जुडी = " + dsf7a.Tables[0].Rows[0]["judi_new"] + "\t पो.ख. वर्ग-१= " + dsf7a.Tables[0].Rows[0]["potkharaba_a_h_new"] + "\n पो.ख. वर्ग-२= " + dsf7a.Tables[0].Rows[0]["potkharaba_b_h_new"] + "\t एन. ए .क्षेत्र= " + dsf7a.Tables[0].Rows[0]["na_area_h_new"] + "\t एन. ए .आकारणी= " + dsf7a.Tables[0].Rows[0]["na_assessment_new"] + "";
                                    }
                                    else
                                    {
                                        f7a = string.Empty;
                                    }
                                    dr[1] = f7a;
                                    dsf7k = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_na_cancel_f7k", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]) + "' and marked<>'Y'", "");
                                    string f7k = string.Empty;
                                    if (dsf7k != null && dsf7k.Tables.Count > 0 && dsf7k.Tables[0].Rows.Count > 0)
                                    {
                                        for (int j = 0; j < dsf7k.Tables[0].Rows.Count; j++)
                                        {
                                            // f7k =  f7k + "खाता.क्र.='" + dsf7k.Tables[0].Rows[j]["khata_no"] + "'\tनाव='" + dsf7k.Tables[0].Rows[j]["fname"] + "' '" + dsf7k.Tables[0].Rows[j]["mname"] + "' " + dsf7k.Tables[0].Rows[j]["lname"] + "' " + dsf7k.Tables[0].Rows[j]["topan_name"] + "'\tक्षेत्र='" + dsf7k.Tables[0].Rows[j]["total_area_h_new"] + "'\tआकारणी='" + dsf7k.Tables[0].Rows[j]["assessment_new"] + "'\tपोट.ख.क्षेत्र=='" + dsf7k.Tables[0].Rows[j]["potkharaba_new"] + "'\n ";
                                            f7k = f7k + "खाता.क्र.=" + dsf7k.Tables[0].Rows[j]["khata_no"] + "\t नाव=" + dsf7k.Tables[0].Rows[j]["fname"] + " " + dsf7k.Tables[0].Rows[j]["mname"] + " " + dsf7k.Tables[0].Rows[j]["lname"] + " " + dsf7k.Tables[0].Rows[j]["topan_name"] + "\tक्षेत्र=" + dsf7k.Tables[0].Rows[j]["total_area_h_new"] + "\tआकारणी=" + dsf7k.Tables[0].Rows[j]["assessment_new"] + "\tपोट.ख.क्षेत्र=" + dsf7k.Tables[0].Rows[j]["potkharaba_new"] + " \n ";
                                        }
                                    }
                                    else
                                    {
                                        f7k = string.Empty;
                                    }
                                    dr[2] = f7k;
                                    Finaldt.Rows.Add(dr);
                                }
                                if (Finaldt != null && Finaldt.Rows.Count > 0)
                                {
                                    Session["dt"] = Finaldt;
                                }
                                //if (Convert.ToString(aadeshdetails) != string.Empty)
                                //{
                                //    string[] tokens = aadeshdetails.Split('#');
                                //    aadeshkarmank = tokens[0].ToString();
                                //    aadeshdate = tokens[1].ToString();
                                //}
                                //string tashiladar_name = string.Empty;

                                string talathi_name = string.Empty;
                                string co_name = string.Empty;
                                tashiladar_name = string.Empty;
                                if (dsf7a.Tables[0].Rows.Count > 0)
                                {
                                    //  tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                    tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid||' )'", "servarthid='" + dsf7a.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                    tahsildarname = tashiladar_name;
                                    talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                    co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                }
                                else
                                {
                                    if (dsf7k.Tables[0].Rows.Count > 0)
                                    {
                                        //tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7k.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                        tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid||' )'", "servarthid='" + dsf7k.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");

                                        tahsildarname = tashiladar_name;
                                        talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                        co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                    }
                                }


                                // Deal_VI += "महाराष्ट्र जमीन महसुल अधिनियम १९६६ च्या तरतुदी प्रमाणे भूमी अभिलेख विभागाच्या अधिकाऱ्यांच्या कडील आदेश क्रमांक : क्षेत्र दुरुस्ती/ " + aadeshkarmank + "/" + System.DateTime.Now.Year + "  दिनांक : " + aadeshdate + " प्रमाणे या गावातील खाली नमूद केलेल्या संगणकीकृत स.क्र./ग.क्र. चे ७/१२ मध्ये गाव न.नं. ७ वरील एकूण क्षेत्र व भोगवटादाराचे नावासमोरील बिनशेती आदेश रद्द करणेचे साठी आदेश झाले आहेत. त्या आदेशाप्रमाणे फेरफार नोंद घेणेबाबत तहसीलदार " + Convert.ToString(Session["TalukaName"]) + " यांनी लेखी आदेश क्र. : बिनशेती आदेश रद्द/ &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; / दिनांक . " + aadeshdate + " अन्वये बिनशेती आदेश रद्द साठी फेरफार नोंद घेतली . अथवा तहसीलदार " + Convert.ToString(Session["TalukaName"]) + " यांनी त्यांचे कडील आदेशाने गाव नमुना ७ वरील मुळ क्षेत्र व भोगवटादाराचे नावासमोरील क्षेत्र दुरुस्त करणेचा आदेश पारित केला आहे त्याप्रमाणे खाली नमूद स.क्र./ ग.क्र. चे सातबारा मध्ये बिनशेती आदेश रद्द करणे साठी नोंद केली .\n";
                                Deal_VI += " गावातील खाली नमूद केलेल्या संगणकीकृत स.क्र./ग.क्र. चे ७/१२ मध्ये गाव न.नं. ७ वरील एकूण क्षेत्र व भोगवटादाराचे नावासमोरील बिनशेती आदेश रद्द करणेचे साठी आदेश झाले आहेत.\n";

                                for (int i = 0; i < Finaldt.Rows.Count; i++)
                                {
                                    Deal_VI += " स.क्र./ग.क्र. : " + Convert.ToString(Finaldt.Rows[i]["survey"]) + "\n गाव नमुना ७ वरील क्षेत्र :\n " + Convert.ToString(Finaldt.Rows[i]["f7a"]) + "\n भोगवटादाराचे नावासमोरील क्षेत्र :\n " + Convert.ToString(Finaldt.Rows[i]["f7k"]) + "\n";
                                    // Deal_VI += "खाता क्रमांक :-" + tbl_newsurvey_details.Tables[0].Rows[i]["khata_no"] + " , खातेदाराचे नाव :- " + tbl_newsurvey_details.Tables[0].Rows[i]["fullname"] + " , जुना फेरफार क्रमांक :-" + tbl_newsurvey_details.Tables[0].Rows[i]["old_mut_no"] + " ,  नवीन फेरफार क्रमांक :- " + tbl_newsurvey_details.Tables[0].Rows[i]["new_mut_no"] + " , स.नं/ग.नं :- " + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + "\n";
                                }
                            }
                    break;

                    #endregion

                    #region[---- Mut type 120 : चुक दुरुस्ती फेरफार ----]

                    case "120":
                    ////dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approve_flag_tah  <> 'True'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    ////if (dt != null && dt.Rows.Count > 0)
                    ////{
                    ////    drpSurveyNo.DataSource = dt.DefaultView;
                    ////    drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                    ////    drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                    ////    drpSurveyNo.DataBind();
                    ////    drpSurveyNo.Items.Insert(0, "---निवडा---");
                    ////    drpSurveyNo.Enabled = true;
                    ////    drpMutType.Enabled = false;
                    ////    Session["dt"] = dt;
                    ////    Session["table_name"] = ".edit_mut_new_cd";
                    ////    Session["table_name1"] = ".edit_mut_deal_new_cd";
                    ////    Session["cond"] = " and approve_flag_tah  <> 'True'";

                    ////}
                    ////else
                    ////{
                    ////    btnBack.Enabled = false;
                    ////    btnSave.Enabled = false;
                    ////    string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                    ////    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    ////    return;
                    ////}
                    break;

                    #endregion

                    #region[---- Mut type 118 : आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे ----]

                    case "118":
                    tbl_newsurvey_details = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "*", "ccode = '" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "  ", "");

                               
                                tashiladar_name = objclscommonfun.funReturnSingleValueLink((string)Session["DatabaseName"], "rcis_uni.fpusers1", "marathiname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                if (tashiladar_name == string.Empty)
                                {
                                    tashiladar_name = objclscommonfun.funReturnSingleValueLink((string)Session["DatabaseName"], "rcis_uni.fpusers1", "fullname", "servarthid='" + tbl_newsurvey_details.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                }
                                 allsurvey_new = "";
                                 survey_new = "";
                                if (tbl_newsurvey_details != null)
                                {
                                    for (int i = 0; i < tbl_newsurvey_details.Tables[0].Rows.Count; i++)
                                    {
                                        survey_new = tbl_newsurvey_details.Tables[0].Rows[i]["newpin"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin1"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin2"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin3"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin4"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin5"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin5"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin6"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin7"] + "/" + tbl_newsurvey_details.Tables[0].Rows[i]["newpin8"];

                                        survey_new = survey_new.TrimEnd('/') + ", ";

                                        allsurvey_new += survey_new;
                                    }
                                }
                                allsurvey_new = allsurvey_new.TrimEnd(',');
                                // newpincase +" ,ccode, talathi_sevarthid,newpin, newpin1,newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8,tenure_code, unit, area_type, culti_area, assessment,potkharaba,na_area_h, na_assessment
                                //   0               1       2               3       4       5       6       7           8       9           10      11      12         13   14          15              16      17          18          19 
                                //--------------

                                 tenure = Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["newtenure"]);


                                 unit = Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["newunit"]);


                                Deal_VI += " खालील स.क्र./ ग.क्र. मधील क्षेत्र रुपांतरीत झाले असलेले  त्या प्रमाणे मूळ ७/१२ बंद करून नवीन पोट हिस्से तयार आवश्यक आहे . ";
                                
                                //if (Convert.ToString(tbl_newsurvey_details.Tables[0].Rows[0]["newarea_type_code"]) == "1")
                                //{
                                //    Deal_VI += "\nस.नं/ग.नं " + allsurvey_new + " लागवडीयोग्य क्षेत्र " + tbl_newsurvey_details.Tables[0].Rows[0]["newculti_area"] + " आकारणी " + tbl_newsurvey_details.Tables[0].Rows[0]["newassessment"] + " पोटखराबा क्षेत्र " + tbl_newsurvey_details.Tables[0].Rows[0]["newpotkharaba"] + " एकक " + unit + " भूधारणा " + tenure;
                                //}
                                //else
                                //{
                                //    Deal_VI += "\nस.नं/ग.नं " + allsurvey_new + " एन. ए. क्षेत्र  " + tbl_newsurvey_details.Tables[0].Rows[0]["newna_area_h"] + " आकारणी " + tbl_newsurvey_details.Tables[0].Rows[0]["newna_assessment"] + " एकक " + unit + " भूधारणा " + tenure;
                                //}
                                //Deal_VI += "या प्रमाणे दुरुस्ती करणे बाबत चा आदेश पाहून हस्तलिखित मध्ये अस्तित्वात असलेले ७/१२ संगणकीकृत करणेसाठी दुरुस्तीची नोंद घेतली .\n";
                                Deal_VI += "जुना ७/१२ बंद करून नवीन ७/१२ तयार करण्यास मान्यता दिलेली यादी :\n";
                                Deal_VI += "जुना ७/१२ :\n";
                                int close712_tokan = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "(Case when max(trans_no) isnull then 0 else max(trans_no) end)", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " ", "");
                                DataTable dt = objclscommonfun.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", " oldsurvey, oldtenure,oldunit,oldunit_code, oldculti_area, oldassessment,  potkharaba, oldna_area_h, oldna_assessment,oldarea_type", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no='" + close712_tokan + "'  and oldsurvey<>'' and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " ", "oldsurvey");
                                if(dt != null && dt.Rows.Count>0)
                                {
                                    for (int i= 0 ; i < dt.Rows.Count; i++)
                                    {
                                        if (Convert.ToInt32(dt.Rows[i]["oldunit_code"]) == 1)
                                        {
                                            Deal_VI += "सर्व्हे क्रमांक : " + Convert.ToString(dt.Rows[i]["oldsurvey"]) + "\t लागवडीयोग्य क्षेत्र : " + Convert.ToString(dt.Rows[i]["oldculti_area"]) + "\t एकक:" + Convert.ToString(dt.Rows[i]["oldunit"]) + "\t पोटखराब  क्षेत्र:" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "\n";
                                        }
                                        else
                                        {
                                            Deal_VI += "सर्व्हे क्रमांक : " + Convert.ToString(dt.Rows[i]["oldsurvey"]) + "\t एन.ए. क्षेत्र   : " + Convert.ToString(dt.Rows[i]["oldna_area_h"]) + "\t एकक:" + Convert.ToString(dt.Rows[i]["oldunit"]) + "\n";
                                        }

                                    }
                                }
                                Deal_VI += "नवीन ७/१२ :\n";
                                dt = objclscommonfun.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "newsurvey,newtenure,newunit,newunit_code,newculti_area,newassessment,newpotkharaba,newna_area_h,newna_assessment", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no='" + close712_tokan + "'  and newsurvey<>''  and mut_no <>0", "newsurvey");
                                DataTable dt1 = objclscommonfun.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "newsurvey,newtenure,newunit,newunit_code,newculti_area,newassessment,newpotkharaba,newna_area_h,newna_assessment", "ccode='" + Convert.ToString(Session["ccode"]) + "' and trans_no='" + close712_tokan + "' and newsurvey<>'' and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " ", "newsurvey");
                                if(dt1!=null && dt1.Rows.Count >0)
                                {
                                    dt.Merge(dt1);
                                }
                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    for (int i = 0; i < dt.Rows.Count; i++)
                                    {
                                        if (Convert.ToInt32(dt.Rows[i]["newunit_code"]) == 1)
                                        {
                                            Deal_VI += "सर्व्हे क्रमांक : " + Convert.ToString(dt.Rows[i]["newsurvey"]) + "\t लागवडीयोग्य क्षेत्र : " + Convert.ToString(dt.Rows[i]["newculti_area"]) + "\t एकक:" + Convert.ToString(dt.Rows[i]["newunit"]) + "\t पोटखराब  क्षेत्र:" + Convert.ToString(dt.Rows[i]["newpotkharaba"]) + "\n";
                                        }
                                        else
                                        {
                                            Deal_VI += "सर्व्हे क्रमांक : " + Convert.ToString(dt.Rows[i]["newsurvey"]) + "\t एन.ए. क्षेत्र   : " + Convert.ToString(dt.Rows[i]["newna_area_h"]) + "\t एकक:" + Convert.ToString(dt.Rows[i]["newunit"]) + "\n";
                                        }
                                    }
                                }

                                mut_name = "७/१२ बंद करुन नविन पोट हिस्सा ";
                                mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे, तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे. त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी शिल्लक राहिल्याचे महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी " + Convert.ToString(gaov) + " चे ग्राम महसूल अधिकारी  " + talathiname + " यांनी हस्तलिखीत मध्ये तयार असलेल्या परंतू अद्याप संगणिकृत न झालेल्या ७/१२ ची डाटा एंट्री करण्यास अनुमती देण्याचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन  महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी " + tashiladar_name + " तहसिलदार " + Convert.ToString(Session["TalukaName"]) + " , मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केले आहे. त्याप्रमाणे फेरफार घेऊन खाली नमुद केलेले स.क्र. / ग.क्र. चे जुने ७/१२ बंद करुन नविन पोट हिस्सा तयार करण्यास करण्यास अनुमती देणे आहे. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                    break;

                    #endregion

                }

                            #endregion


            
                       if (ds_old != null && ds_old.Tables.Count > 0 && ds_old.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds_old.Tables[0].Rows)
                {
                
                      DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                
                      drtemp["id"] = 1;
                      drtemp["surveyno"] = dr["surveyno"];
                      //drtemp["deal_text_original_new"] = dr["deal_text"].ToString().Replace("\n", "<br>");
                      drtemp["deal_text_original_new"] = Deal_VI.ToString().Replace("\n", "<br>");
                      dstext.Tables["dtSummary"].Rows.Add(drtemp);
                 }


                
                ReportViewer1.LocalReport.Refresh();
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("ReportSummary.rdlc");
                ReportViewer1.LocalReport.DataSources.Clear();

                string pageno = Convert.ToString(ReportViewer1.LocalReport.GetTotalPages());
                List<ReportParameter> reportParams1 = new List<ReportParameter>();

                reportParams1.Add(new ReportParameter("ccode", ccode));
                reportParams1.Add(new ReportParameter("gaov", gaov));
                reportParams1.Add(new ReportParameter("taluka", Convert.ToString(Session["TalukaName"])));
                reportParams1.Add(new ReportParameter("jilha", Convert.ToString(Session["DistrictName"])));
                reportParams1.Add(new ReportParameter("mutno", mutno));
                reportParams1.Add(new ReportParameter("mut_name", mut_name));
                reportParams1.Add(new ReportParameter("mutdeal", mutdeal));
                reportParams1.Add(new ReportParameter("mutdate", mutdate.Split(' ')[0]));
                reportParams1.Add(new ReportParameter("tahsildarname", tahsildarname));
                reportParams1.Add(new ReportParameter("tahname", tahname));
                reportParams1.Add(new ReportParameter("transno", transnumber));
                reportParams1.Add(new ReportParameter("circlename", circlename));
                reportParams1.Add(new ReportParameter("circle_sevarth", circle_sevarth));
                reportParams1.Add(new ReportParameter("circle", circle));
                //
                reportParams1.Add(new ReportParameter("talathiname", talathiname));
                reportParams1.Add(new ReportParameter("talathi_sevarth", talathi_sevarth));
                reportParams1.Add(new ReportParameter("talathi", talathi));
                reportParams1.Add(new ReportParameter("pageno", pageno));
                reportParams1.Add(new ReportParameter("adeshno", adeshNo));
                reportParams1.Add(new ReportParameter("adeshdate", adeshDate));

                ReportViewer1.LocalReport.SetParameters(reportParams1);
                ReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsEdit", dstext.Tables["dtSummary"]));

                ReportViewer1.DataBind();
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('\"तहसिलदारांचा दुरुस्त्या मान्येतेचा आदेश व परिशिष्ट क\" तयार करण्यासाठी माहिती उपलब्ध नाही.\\nयापुर्वी \"तहसिलदारांचा दुरुस्त्या मान्येतेचा आदेश व परिशिष्ट क\" तयार केले असल्यास, \"तहसीलदार यांच्या आदेशाचे फेरफार \" या पर्यायातील \"आदेश व परिशिष्ट क पाहणे\" या पर्यायाद्वारे ते पहाता येतील याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

         
           
        }
        catch(Exception ex)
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
    #endregion

    #region[----FunCreateDTForGrid----]

    private DataTable FunCreateDTForGrid(DataTable _dt, DataTable _dt_mor, DataTable _dt_mors)
    {
        //other_rights_code other_rights_sub_code
        //'' as old_orname, '' as old_orsubname, '' as new_orname, '' as  new_orsubname
        //(c)string d1 = (datatable1().AsEnumerable().FirstOrDefault(p => p["id"].ToString() == "1")["Name"].ToString());
        string old_orname = string.Empty;
        string old_orsubname = string.Empty;
        string new_orname = string.Empty;
        string new_orsubname = string.Empty;
        foreach (DataRow dr in _dt.Rows)
        {

            //old_orname = (_dt_mor.AsEnumerable().FirstOrDefault(p => p["other_rights_code"].ToString() == dr["old_or_code"].ToString())["other_rights_name"].ToString());
            //old_orsubname = (_dt_mors.AsEnumerable().FirstOrDefault(p => p["other_rights_code"].ToString() == dr["old_or_code"].ToString() && p["other_rights_sub_code"].ToString() == dr["old_or_subcode"].ToString())["other_rights_subname"].ToString());

            //new_orname = (_dt_mor.AsEnumerable().FirstOrDefault(p => p["other_rights_code"].ToString() == dr["new_or_code"].ToString())["other_rights_name"].ToString());
            //new_orsubname = (_dt_mors.AsEnumerable().FirstOrDefault(p => p["other_rights_code"].ToString() == dr["new_or_code"].ToString() && p["other_rights_sub_code"].ToString() == dr["new_or_subcode"].ToString())["other_rights_subname"].ToString());

            DataRow[] result = _dt_mor.Select("other_rights_code=" + dr["old_or_code"].ToString() + "");
            foreach (DataRow row in result)
            {
                dr["old_orname"] = row["other_rights_name"];
            }
            DataRow[] result1 = _dt_mors.Select("other_rights_code=" + dr["old_or_code"].ToString() + " and  other_rights_sub_code=" + dr["old_or_subcode"].ToString() + "");
            foreach (DataRow row in result1)
            {
                dr["old_orsubname"] = row["other_rights_sub_name"];
            }
            DataRow[] result2 = _dt_mor.Select("other_rights_code=" + dr["new_or_code"].ToString() + "");
            foreach (DataRow row in result2)
            {
                dr["new_orname"] = row["other_rights_name"];
            }
            DataRow[] result3 = _dt_mors.Select("other_rights_code=" + dr["new_or_code"].ToString() + " and  other_rights_sub_code=" + dr["new_or_subcode"].ToString() + "");
            foreach (DataRow row in result3)
            {
                dr["new_orsubname"] = row["other_rights_sub_name"];
            }

        }
        _dt.AcceptChanges();
        Session["_dt"] = _dt;
        return _dt;
    }

    #endregion

}