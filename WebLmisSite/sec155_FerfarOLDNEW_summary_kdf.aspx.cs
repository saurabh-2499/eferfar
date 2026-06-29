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

    protected void page_Init(object sender, EventArgs e)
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ShowReport();
        }
    }
    public void ShowReport()
    {
        try
        {
            //RDLC REPORT CODING
            string ccode = Convert.ToString(Session["ccode"]);
            string gaov = Convert.ToString(Session["VillageName"]);
            string muttype = Convert.ToString(Session["sub_mut_name"]);
          //  string mutno = Convert.ToString(Session["mut_no"]);
            string surveyno = Convert.ToString(Session["pin"]);
            string mutdate = string.Empty;
            string mutno = string.Empty;
            string transnumber = string.Empty; 

            string tahsildarname = string.Empty;
            string circlename=string.Empty;
            string talathiname = string.Empty;
            string adeshNo = string.Empty;
            string adeshDate = string.Empty;
            string tahname = string.Empty;
            string mutdeal = string.Empty;
            string mut_name = string.Empty;
            string talathi = string.Empty;
            string talathi_sevarth = string.Empty;
            string circle = string.Empty;
            string circle_sevarth = string.Empty;
          // mutdate = con.ConvertDateToddMMyyyyFormat(System.DateTime.Now.Date.ToString("dd/MM/yyyy"));
          
           // string date = con.funReturnSingleValue((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_audit", "timestatus :: date", "ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no= '"+ +"'  ", "edit_trans_no");

          // mutdate = con.ConvertDateToddMMyyyyFormat(System.DateTime.Now.Date.ToString("dd/MM/yyyy"));
          // mutdate = con.funReturnSingleValue((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_audit")
           
            //20-11-2023 display talathi and circle who have entered and certied the parshisht entry 
            //till date 20-11-2023 display talathi and circle current  live status
          /*  DataSet dssevarth = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_officermast", "trim(username) as username,user_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            if (dssevarth != null || dssevarth.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dssevarth.Tables[0].Rows)
                {
                    if (Convert.ToString(dr["user_type"]) == "1")
                    {
                        talathiname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='T' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                        talathi = talathiname.Split('-')[0];
                        talathi_sevarth = talathiname.Split('-')[1].Split('(')[1].Split(')')[0];
                    }
                    else if (Convert.ToString(dr["user_type"]) == "2")
                    {
                        circlename = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='C' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                        circle = circlename.Split('-')[0];
                        circle_sevarth = circlename.Split('-')[1].Split('(')[1].Split(')')[0];
                    }

                }
            }*/

           


            //string tahsildar_sevarthid = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "distinct tahsildar_sevarthid", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
            //tahsildarname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname||' - '||servarthid", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='TAH' and user_status='L'", "");
            //tahname = tahsildarname.Split('-')[0].ToString();
            DataSet ds_old = new DataSet();

            #region[--for ahwal--]
            string flagreport = Convert.ToString(Request.QueryString["report"]);

            if (flagreport == "mutno")
            {
               //// ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,mut_no, edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old, deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new, deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add, deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add, deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson, deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new,localname_code,deal_text_localname_old,deal_text_localname_new, deal_text_code, deal_text_old, deal_text_new, report_status,row_number() over (ORDER BY ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 )as id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_mut_no='" + Convert.ToInt32(Session["mut_no"]) + "' and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".mut_deal WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no=" + Convert.ToInt32(Session["mut_no"]) + " and deal_text_old<>'' ) ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
                ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,mut_no, edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old, deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new, deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add, deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add, deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson, deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new,localname_code,deal_text_localname_old,deal_text_localname_new, deal_text_code, deal_text_old, deal_text_new, report_status,row_number() over (ORDER BY ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 )as id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
                mutno = Convert.ToString(ds_old.Tables[0].Rows[0]["edit_mut_no"]);
                transnumber =Convert.ToString( ds_old.Tables[0].Rows[0]["edit_trans_no"]);

                Session["village_trans_cnt"] = transnumber;

                DataSet ds_old_md = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "distinct  string_agg( distinct rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8  ,'/'),',') as surveyno,mut_no,deal_text,deal_text_original_old", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'  and deal_text_original_old<>'' group by mut_no,deal_text,deal_text_original_old ", "");
                if (ds_old_md != null && ds_old_md.Tables.Count > 0 && ds_old_md.Tables[0].Rows.Count > 0)
                {
                    mutno = Convert.ToString(ds_old_md.Tables[0].Rows[0]["mut_no"]);
                    if (Convert.ToString(ds_old_md.Tables[0].Rows[0]["deal_text_original_old"]) == string.Empty)
                    {
                        adeshNo = string.Empty;
                        adeshDate = string.Empty;
                    }
                    else
                    {
                        adeshNo = Convert.ToString(ds_old_md.Tables[0].Rows[0]["deal_text_original_old"]).Split('#')[0];
                        adeshDate = Convert.ToString(ds_old_md.Tables[0].Rows[0]["deal_text_original_old"]).Split('#')[1];
                    }
                }
                else
                {
                    adeshNo = string.Empty;
                    adeshDate = string.Empty;
                }


                  //20-11-2023 onwords display talathi

                string tal = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct  talathi_id ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(mutno) + "' ", "");
                talathiname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", " servarthid='" + Convert.ToString(tal).Trim() + "'", "");
                talathi = talathiname.Split('-')[0];
                talathi_sevarth = talathiname.Split('-')[1].Split('(')[1].Split(')')[0];

                string cir = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct   circle_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(mutno) + "' ", "");
                if (Convert.ToString(cir) != string.Empty)
                {
                    circlename = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", " servarthid='" + Convert.ToString(cir).Trim() + "'", "");
                    circle = circlename.Split('-')[0];
                    circle_sevarth = circlename.Split('-')[1].Split('(')[1].Split(')')[0];
                }
                else
                {
                    circle = string.Empty;
                    circle_sevarth = string.Empty;
                }

            }
            else if (flagreport == "transno")
            {
                //by tranaction number
                int i = Convert.ToInt32(Session["transno"]);
              //  ds_old = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", " distinct trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,deal_text_original_old,deal_text_original_new,row_number() over (ORDER BY ccode)as id,deal_text_old", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  deal_text_old='" + i + "' and mut_no=0", "");
               //// ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,mut_no, edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old, deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new, deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add, deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add, deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson, deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new,localname_code,deal_text_localname_old,deal_text_localname_new, deal_text_code, deal_text_old, deal_text_new, report_status,row_number() over (ORDER BY ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 )as id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_trans_no='" + i + "' and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".mut_deal WHERE ccode='" + Convert.ToString(Session["ccode"]) + "' and  deal_text_old='" + i + "' and deal_text_old<>'') ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
                ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,mut_no, edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old, deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new, deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add, deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add, deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson, deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new,localname_code,deal_text_localname_old,deal_text_localname_new, deal_text_code, deal_text_old, deal_text_new, report_status,row_number() over (ORDER BY ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 )as id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_trans_no='" + i + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");

                if (Convert.ToString(ds_old.Tables[0].Rows[0]["edit_mut_no"]) == "0")
                {
                    mutno = "";
                }
                else
                {
                    mutno = Convert.ToString(ds_old.Tables[0].Rows[0]["edit_mut_no"]);

                    DataSet ds_old_md = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "distinct  string_agg( distinct rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8  ,'/'),',') as surveyno,mut_no,deal_text,deal_text_original_old", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(mutno) + "'  and deal_text_original_old<>'' group by mut_no,deal_text,deal_text_original_old ", "");
                    if (ds_old_md != null && ds_old_md.Tables.Count > 0 && ds_old_md.Tables[0].Rows.Count > 0)
                    {
                        mutno = Convert.ToString(ds_old_md.Tables[0].Rows[0]["mut_no"]);
                        if (Convert.ToString(ds_old_md.Tables[0].Rows[0]["deal_text_original_old"]) == string.Empty)
                        {
                            adeshNo = string.Empty;
                            adeshDate = string.Empty;
                        }
                        else
                        {
                            adeshNo = Convert.ToString(ds_old_md.Tables[0].Rows[0]["deal_text_original_old"]).Split('#')[0];
                            adeshDate = Convert.ToString(ds_old_md.Tables[0].Rows[0]["deal_text_original_old"]).Split('#')[1];
                        }
                    }
                    else
                    {
                        adeshNo = string.Empty;
                        adeshDate = string.Empty;
                    }

                }          
                transnumber = Convert.ToString(ds_old.Tables[0].Rows[0]["edit_trans_no"]);

                Session["village_trans_cnt"] = transnumber;

                string tal = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd_audit", "distinct  login_id ", "ccode='" + Convert.ToString(Session["ccode"]) + "'   and edit_trans_no='"+ Convert.ToInt32(transnumber)+"'  and operation='I'  ", "");
                talathiname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", " servarthid='" + Convert.ToString(tal) + "'", "");
                talathi = talathiname.Split('-')[0];
                talathi_sevarth = talathiname.Split('-')[1].Split('(')[1].Split(')')[0];

                // Condition checked added on 05/06/2024
                if (Convert.ToString(mutno) != string.Empty)
                {
                    string cir = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct   circle_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(mutno) + "' ", "");
                    if (Convert.ToString(cir) != string.Empty)
                    {
                        circlename = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname|| ' - ( '||servarthid ||' )'", " servarthid='" + Convert.ToString(cir) + "'", "");
                        circle = circlename.Split('-')[0];
                        circle_sevarth = circlename.Split('-')[1].Split('(')[1].Split(')')[0];
                    }
                    else
                    {
                        circle = string.Empty;
                        circle_sevarth = string.Empty;
                    }
                }
                else
                {
                    circle = string.Empty;
                    circle_sevarth = string.Empty;
                }
            }
            #endregion
            else
            {
                if (Session["user_type"].ToString() == "C")
                {                  
                // ds_old = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,deal_text_original_old,deal_text_original_new,row_number() over (ORDER BY ccode)as id,deal_text_old", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Session["mut_no"].ToString() + "'", "");
                   //// ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,mut_no, edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old, deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new, deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add, deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add, deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson, deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new,localname_code,deal_text_localname_old,deal_text_localname_new, deal_text_code, deal_text_old, deal_text_new, report_status,row_number() over (ORDER BY ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 )as id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_mut_no='" + Convert.ToInt32(Session["mut_no"]) + "' and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".mut_deal WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no=" + Convert.ToInt32(Session["mut_no"]) + "  and deal_text_old<>'') ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
                    ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,mut_no, edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old, deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new, deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add, deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add, deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson, deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new,localname_code,deal_text_localname_old,deal_text_localname_new, deal_text_code, deal_text_old, deal_text_new, report_status,row_number() over (ORDER BY ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 )as id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
                  
                    mutno = Convert.ToString(ds_old.Tables[0].Rows[0]["edit_mut_no"]);
                    transnumber = Convert.ToString(ds_old.Tables[0].Rows[0]["edit_trans_no"]);

                    Session["village_trans_cnt"] = transnumber;
                }
                else if (Session["user_type"].ToString() == "T")
                {
                    int village_trans_cnt = 0;
                    //cmt on 26/12/2016
                    string max_trans_cnt = objclscommonfun.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", " max(edit_trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and lock_flag<>'Lock' and edit_mut_no=0 ", "");
                   //// string max_trans_cnt = objclscommonfun.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", " max(edit_trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and lock_flag='Lock' ", "");
                  //  string max_trans_cnt = objclsCommFun.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", " max(edit_trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and lock_flag='Lock' ", "");
                    if (max_trans_cnt == "")
                    {
                        village_trans_cnt = 1;
                    }
                    else
                    {
                       
                        village_trans_cnt = Convert.ToInt32(max_trans_cnt);
                    }
                    Session["village_trans_cnt"] = village_trans_cnt;
                 

                  // ds_old = objclscommonfun.funReturnDataSet((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,deal_text_original_old,deal_text_original_new,row_number() over (ORDER BY ccode)as id,deal_text_old", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  deal_text_old='" + Convert.ToInt32(Session["village_trans_cnt"]) + "' and mut_no=0", "");
                   //// ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,mut_no, edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old, deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new, deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add, deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add, deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson, deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new,localname_code,deal_text_localname_old,deal_text_localname_new, deal_text_code, deal_text_old, deal_text_new, report_status,row_number() over (ORDER BY ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 )as id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_trans_no='" + Convert.ToInt32(Session["village_trans_cnt"]) + "'  and edit_mut_no=0 and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".mut_deal WHERE ccode='" + Convert.ToString(Session["ccode"]) + "' and  deal_text_old='" + Convert.ToInt32(Session["village_trans_cnt"]) + "' and deal_text_old<>'' ) ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
                    ds_old = objclscommonfun.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "trim(trailing '/' from( pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8)) as surveyno,mut_no, edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old, deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new, deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add, deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add, deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson, deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new,localname_code,deal_text_localname_old,deal_text_localname_new, deal_text_code, deal_text_old, deal_text_new, report_status,row_number() over (ORDER BY ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 )as id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_trans_no='" + Convert.ToInt32(Session["village_trans_cnt"]) + "'  and edit_mut_no=0 ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
                    transnumber = Convert.ToString(Session["village_trans_cnt"]);
                    mutno = "";
                }



               
            }


            string tahsildar_sevarthid = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "distinct tahsildar_sevarthid", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_trans_no='" + Convert.ToInt32(Session["village_trans_cnt"]) + "'", "");

            tahsildarname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname||' - '||servarthid", "servarthid='" + Convert.ToString(tahsildar_sevarthid) + "' ", "");
            tahname = tahsildarname.Split('-')[0].ToString();


            //
           // mutdate = con.funReturnSingleValue((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_audit", " distinct timestatus :: date", "edit_trans_no='" + transnumber + "' and report_status='Generated' and lock_flag<>'Lock' and edit_mut_audit_no=0 ", "");
            mutdate = con.funReturnSingleValue((string)Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_kd_audit", " distinct to_char (max(timestatus :: date),'dd/MM/YYYY') as mut_date", "edit_trans_no='" + transnumber + "' and report_status='Generated' and lock_flag<>'Lock' and edit_mut_audit_no=0 ", "");
            if (ds_old != null && ds_old.Tables.Count > 0 && ds_old.Tables[0].Rows.Count > 0)
            {

                //foreach (DataRow dr in ds_old.Tables[0].Rows)
                //{
                //    DataRow drtemp = ds.Tables["dtSummary"].NewRow();
                //    drtemp["id"] = dr["id"];
                //    drtemp["surveyno"] = dr["surveyno"];
                //    drtemp["deal_text_original_old"] = dr["deal_text_original_old"];
                //    drtemp["deal_text_original_new"] = dr["deal_text_original_new"];
                //    ds.Tables["dtSummary"].Rows.Add(drtemp);
                //}
                foreach (DataRow dr in ds_old.Tables[0].Rows)
                {
                    bool flag = false;
                    //if (Convert.ToString(dr["deal_code_area"]).Trim() != "")
                    //{
                    //    flag = true;
                    //    DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                    //    drtemp["id"] = dr["id"];
                    //    drtemp["surveyno"] = dr["surveyno"];
                    //    drtemp["deal_code_text"] = "क्षेत्र";
                    //    drtemp["deal_text_original_old"] = dr["deal_text_area_old"].ToString().Replace("\n", "<br>");
                    //    drtemp["deal_text_original_new"] = dr["deal_text_area_new"].ToString().Replace("\n", "<br>");
                    //    dstext.Tables["dtSummary"].Rows.Add(drtemp);
                    //}
                    //if (Convert.ToString(dr["deal_code_tenure"]).Trim() != "")
                    //{
                    //    DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                    //    if (flag)
                    //    {
                    //        drtemp["id"] = "";
                    //        drtemp["surveyno"] = "";
                    //    }
                    //    else
                    //    {
                    //        flag = true;
                    //        drtemp["id"] = dr["id"];
                    //        drtemp["surveyno"] = dr["surveyno"];
                    //    }
                    //    drtemp["deal_code_text"] = "भूधारणा";
                    //    drtemp["deal_text_original_old"] = dr["deal_text_tenure_old"].ToString().Replace("\n", "<br>");
                    //    drtemp["deal_text_original_new"] = dr["deal_text_tenure_new"].ToString().Replace("\n", "<br>");
                    //    dstext.Tables["dtSummary"].Rows.Add(drtemp);
                    //}
                    if (Convert.ToString(dr["deal_code_owner"]).Trim() != "")
                    {
                        DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                        if (flag)
                        {
                            drtemp["id"] = "";
                            drtemp["surveyno"] = "";
                        }
                        else
                        {
                            flag = true;
                            drtemp["id"] = dr["id"];
                            drtemp["surveyno"] = dr["surveyno"];
                        }
                        drtemp["deal_code_text"] = "भोगवटादाराची माहिती";
                        drtemp["deal_text_original_old"] = dr["deal_text_owner_old"].ToString().Replace("\n", "<br>");
                        drtemp["deal_text_original_new"] = dr["deal_text_owner_new"].ToString().Replace("\n", "<br>");
                        dstext.Tables["dtSummary"].Rows.Add(drtemp);

                    }

                    mut_name = "खाता दुरुस्ती";
                    mutdeal = "शासनाने अधिकार अभिलेखाचे संगणकीकरण करून ई-फेरफार आज्ञावली राज्यामध्ये लागु करण्याचा निर्णय घेतला आहे. हस्तलिखित अधिकार अभिलेखाची डेटा एंट्री संगणकामध्ये करण्यात आली आहे,  तथापी काही हस्तलिखित अधिकार अभिलेख व संगणकीकृत अधिकार अभिलेख तंतोतंत जुळविण्यासाठी काही दुरुस्त्या करणे आवश्यक आहे . त्यासाठी RE-Edit Module ची सुविधा देण्यात आली होती, तथापी त्यानंतरही काही त्रुटी  शिल्लक  राहिल्याचे  महसुल अधिकारी / कर्मचाऱ्यांच्या तपासणीत आढळून आल्याने तसेच या त्रूटी दुर करण्यासाठी \" " + Convert.ToString(gaov) + " \"    चे ग्राम महसूल अधिकारी  " + talathiname + "  यांनी आवश्यक दुरुस्त्यांचा अहवाल ऑनलाईन पद्धतीने माझ्याकडे सादर केला आहे आणि महाराष्ट्र जमीन  महसुल अधिनियम १९६६ चे कलम १५५ अन्वये दुरुस्त्या करणे आवश्यक असल्याची माझी खात्री झाली असल्याने मी   " + tahsildarname + "  तहसिलदार   " + Convert.ToString(Session["TalukaName"]) + " , मला महाराष्ट्र जमीन महसुल अधिनियम १९६६ चे कलम १५५ प्रमाणे प्राप्त अधिकारान्वये या गावातील या आदेशामध्ये नमूद केल्याप्रमाणे खात्या वरील दुरुस्त्या करण्यास मान्यता देत आहे. त्याप्रमाणे फेरफार घेऊन संगणकीकृत ७/१२ मध्ये \" " + mut_name + " \" करण्यात यावी. या आदेशाने हस्तलिखित अधिकार अभिलेखामध्ये कोणतीही दुरूस्ती करण्यात येऊ नये.";
                    ////if (Convert.ToString(dr["deal_code_orights_add"]).Trim() != "")
                    ////{
                    ////    DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                    ////    if (flag)
                    ////    {
                    ////        drtemp["id"] = "";
                    ////        drtemp["surveyno"] = "";
                    ////    }
                    ////    else
                    ////    {
                    ////        flag = true;
                    ////        drtemp["id"] = dr["id"];
                    ////        drtemp["surveyno"] = dr["surveyno"];
                    ////    }
                    ////    drtemp["deal_code_text"] = "इतर अधिकार";
                    ////    drtemp["deal_text_original_old"] = dr["deal_text_orights_add_old"].ToString().Replace("\n", "<br>");
                    ////    drtemp["deal_text_original_new"] = dr["deal_text_orights_add_new"].ToString().Replace("\n", "<br>");
                    ////    dstext.Tables["dtSummary"].Rows.Add(drtemp);
                    ////}
                    ////if (Convert.ToString(dr["deal_code_orights_lesson"]).Trim() != "")
                    ////{
                    ////    DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                    ////    if (flag)
                    ////    {
                    ////        drtemp["id"] = "";
                    ////        drtemp["surveyno"] = "";
                    ////    }
                    ////    else
                    ////    {
                    ////        flag = true;
                    ////        drtemp["id"] = dr["id"];
                    ////        drtemp["surveyno"] = dr["surveyno"];
                    ////    }
                    ////    drtemp["deal_code_text"] = "इतर अधिकार";
                    ////    drtemp["deal_text_original_old"] = dr["deal_text_orights_lesson_old"].ToString().Replace("\n", "<br>");
                    ////    drtemp["deal_text_original_new"] = dr["deal_text_orights_lesson_new"].ToString().Replace("\n", "<br>");
                    ////    dstext.Tables["dtSummary"].Rows.Add(drtemp);

                    ////}
                    ////if (Convert.ToString(dr["deal_code_kul_add"]).Trim() != "")
                    ////{
                    ////    DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                    ////    if (flag)
                    ////    {
                    ////        drtemp["id"] = "";
                    ////        drtemp["surveyno"] = "";
                    ////    }
                    ////    else
                    ////    {
                    ////        flag = true;
                    ////        drtemp["id"] = dr["id"];
                    ////        drtemp["surveyno"] = dr["surveyno"];
                    ////    }
                    ////    drtemp["deal_code_text"] = "कुळ";
                    ////    drtemp["deal_text_original_old"] = dr["deal_text_kul_add_old"].ToString().Replace("\n", "<br>");
                    ////    drtemp["deal_text_original_new"] = dr["deal_text_kul_add_new"].ToString().Replace("\n", "<br>");
                    ////    dstext.Tables["dtSummary"].Rows.Add(drtemp);
                    ////}
                    ////if (Convert.ToString(dr["deal_code_kul_lesson"]).Trim() != "")
                    ////{
                    ////    DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                    ////    if (flag)
                    ////    {
                    ////        drtemp["id"] = "";
                    ////        drtemp["surveyno"] = "";
                    ////    }
                    ////    else
                    ////    {
                    ////        flag = true;
                    ////        drtemp["id"] = dr["id"];
                    ////        drtemp["surveyno"] = dr["surveyno"];
                    ////    }
                    ////    drtemp["deal_code_text"] = "कुळ";
                    ////    drtemp["deal_text_original_old"] = dr["deal_text_kul_lesson_old"].ToString().Replace("\n", "<br>");
                    ////    drtemp["deal_text_original_new"] = dr["deal_text_kul_lesson_new"].ToString().Replace("\n", "<br>");
                    ////    dstext.Tables["dtSummary"].Rows.Add(drtemp);
                    ////}
                    ////if (Convert.ToString(dr["deal_code_itarferfar"]).Trim() != "")
                    ////{
                    ////    DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                    ////    if (flag)
                    ////    {
                    ////        drtemp["id"] = "";
                    ////        drtemp["surveyno"] = "";
                    ////    }
                    ////    else
                    ////    {
                    ////        flag = true;
                    ////        drtemp["id"] = dr["id"];
                    ////        drtemp["surveyno"] = dr["surveyno"];
                    ////    }
                    ////    drtemp["deal_code_text"] = "इतर फेरफार क्रमांक";
                    ////    drtemp["deal_text_original_old"] = dr["deal_text_itarferfar_old"].ToString().Replace("\n", "<br>");
                    ////    drtemp["deal_text_original_new"] = dr["deal_text_itarferfar_new"].ToString().Replace("\n", "<br>");
                    ////    dstext.Tables["dtSummary"].Rows.Add(drtemp);
                    ////}

                    ////if (Convert.ToString(dr["localname_code"]).Trim() != "")
                    ////{
                    ////    DataRow drtemp = dstext.Tables["dtSummary"].NewRow();
                    ////    if (flag)
                    ////    {
                    ////        drtemp["id"] = "";
                    ////        drtemp["surveyno"] = "";
                    ////    }
                    ////    else
                    ////    {
                    ////        flag = true;
                    ////        drtemp["id"] = dr["id"];
                    ////        drtemp["surveyno"] = dr["surveyno"];
                    ////    }
                    ////    drtemp["deal_code_text"] = "शेतीचे स्थानिक नाव";
                    ////    drtemp["deal_text_original_old"] = dr["deal_text_localname_old"].ToString().Replace("\n", "<br>");
                    ////    drtemp["deal_text_original_new"] = dr["deal_text_localname_new"].ToString().Replace("\n", "<br>");
                    ////    dstext.Tables["dtSummary"].Rows.Add(drtemp);
                    ////}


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
                reportParams1.Add(new ReportParameter("mutdate", mutdate.Split(' ')[0]));
                reportParams1.Add(new ReportParameter("tahsildarname", tahsildarname));
                reportParams1.Add(new ReportParameter("transno", transnumber));
                reportParams1.Add(new ReportParameter("mut_name", mut_name));
                reportParams1.Add(new ReportParameter("mutdeal", mutdeal));
                reportParams1.Add(new ReportParameter("tahname", tahname));

                reportParams1.Add(new ReportParameter("circlename", circlename));
                reportParams1.Add(new ReportParameter("circle_sevarth", circle_sevarth));
                reportParams1.Add(new ReportParameter("circle", circle));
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
                string popupScript = "<script language='javascript'>alert('\"तहसिलदारांचा दुरुस्त्या मान्येतेचा आदेश व परिशिष्ट अ\" तयार करण्यासाठी माहिती उपलब्ध नाही.\\nयापुर्वी \"तहसिलदारांचा दुरुस्त्या मान्येतेचा आदेश व परिशिष्ट अ\" तयार केले असल्यास, \"एडिट अहवाल\" या पर्यायातील \"आदेश व परिशिष्ट अ\" या पर्यायाद्वारे ते पहाता येतील याची नोंद घ्यावी.');</script>";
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
  
}