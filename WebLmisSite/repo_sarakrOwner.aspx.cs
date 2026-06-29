using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Text.RegularExpressions;
using NIC.WebLMISLibrary;
using System.Data.Common;
using System.Data;
using System.Net;
using System.Configuration;
using Npgsql;
using System.Globalization;
using Npgsql;
using Microsoft.Reporting;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;

using System.Text;

public partial class repo_sarakrOwner : System.Web.UI.Page
{

    clsCommonFunction objclsCommFun;


    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        //objclsCommFun = new clsCommonFunction((clsUser)Session["User"]);
        objclsCommFun = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        // clsCommonFunction objclsCommFun = new clsCommonFunction();

        if (!Page.IsPostBack)
        {

            DataSet dsarea = new DataSet();

            //string selectcol = "distinct rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')  as survey_no,c.total_area_h ";


            /* 
             string selectcol = "distinct rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')  as survey_no,,  case when na_area_h > 0 then na_area_h else jirayat_area_h + bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h +potkharaba_b_h  end total_area_h  ";
             dsarea = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 a, " + Convert.ToString(Session["SchemaName"]) + ".form7_area c", selectcol, "a.tenure_code='3' and  a.ccode=c.ccode and a.pin=c.pin and a.pin1=c.pin1 and a.pin2=c.pin2 and a.pin3=c.pin3 and a.pin4=c.pin4 and a.pin5=c.pin5 and a.pin6=c.pin6 and a.pin7=c.pin7 and a.pin8=c.pin8 and a.ccode='" + Convert.ToString(Session["ccode"]) + "'", "survey_no");
 */


           // string selectcol = "distinct rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')  as survey_no,,  case when na_area_h > 0 then na_area_h else jirayat_area_h + bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h +potkharaba_b_h  end total_area_h  ";
          //  dsarea = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 as f7 join rcis_uni.eferfar_lgd_mapper as lgd on f7.ccode=lgd.ccode join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mvc on f7.ccode=mvc.ccode join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as f7k on f7.ccode=f7k.ccode and f7.pin=f7k.pin  and f7.pin1=f7k.pin1  and f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and f7.pin4=f7k.pin4  and f7.pin5=f7k.pin5  and f7.pin6=f7k.pin6  and f7.pin7=f7k.pin7  and f7.pin8=f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area as f7a on f7.ccode=f7a.ccode and f7.pin=f7a.pin  and f7.pin1=f7a.pin1  and f7.pin2=f7a.pin2  and f7.pin3=f7a.pin3  and f7.pin4=f7a.pin4  and f7.pin5=f7a.pin5  and f7.pin6=f7a.pin6 and f7.pin7=f7a.pin7  and f7.pin8=f7a.pin8 join (select distinct ccode,khata_no,khata_type  from  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail", "select mvc.village_name,f7.ccode,lgd.lgd_code,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/') as pins,(na_area_h+jirayat_area_h+tari_area_h+bagayat_area_h+itar_area_h) as area,potkharaba_a_h+potkharaba_b_h as potkharaba,(na_area_h+jirayat_area_h+tari_area_h+bagayat_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h) as total_area,case when f7.khand_no='2' then 'आर चौ.मी.' else 'हेक्टर आर चौ.मी.' end unit,tenure_name,f7k.khata_no,kt.khata_description,f7k.fname,f7k.mname,f7k.lname,f7k.topan_name,f7k.total_area_h as khata_area,f7k.potkharaba as khata_potkharaba,f7k.total_area_h+f7k.potkharaba as total_khata_area", ") as hd on f7k.ccode=hd.ccode and f7k.khata_no=hd.khata_no join " + Convert.ToString(Session["SchemaName"]) + ".m_khata_type as kt on hd.khata_type=kt.khata_type join " + Convert.ToString(Session["SchemaName"]) + ".m_tenure as mt on f7.tenure_code=mt.tenure_code  where f7.ccode='272500070311500000' and (f7.tenure_code=3 or hd.khata_type in (7,8,9,10,11) or f7k.fname||f7k.mname||f7k.lname like '%सरकार%' or f7k.fname||f7k.mname||f7k.lname like '%महाराष्ट्र%शासन%' or f7k.fname||f7k.mname||f7k.lname like '%गव्हर्नमेंट%') and f7k.marked<>'Y' and (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from mhrorpun_hav.form7_khata where ccode='272500070311500000' and khata_no='500001')", "survey_no");

            dsarea = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 as f7 join rcis_uni.eferfar_lgd_mapper as lgd on f7.ccode=lgd.ccode join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mvc on f7.ccode=mvc.ccode join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as f7k on  f7.ccode=f7k.ccode and f7.pin=f7k.pin  and f7.pin1=f7k.pin1  and f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and f7.pin4=f7k.pin4  and f7.pin5=f7k.pin5  and f7.pin6=f7k.pin6  and f7.pin7=f7k.pin7  and f7.pin8=f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area as f7a on f7.ccode=f7a.ccode and f7.pin=f7a.pin  and f7.pin1=f7a.pin1  and f7.pin2=f7a.pin2  and f7.pin3=f7a.pin3  and f7.pin4=f7a.pin4  and f7.pin5=f7a.pin5  and f7.pin6=f7a.pin6 and f7.pin7=f7a.pin7  and f7.pin8=f7a.pin8 join (select distinct ccode,khata_no,khata_type  from  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail ", "mvc.village_name,f7.ccode,lgd.lgd_code,rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/') as pins,(na_area_h+jirayat_area_h+tari_area_h+bagayat_area_h+itar_area_h) as area,potkharaba_a_h+potkharaba_b_h as potkharaba,(na_area_h+jirayat_area_h+tari_area_h+bagayat_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h) as total_area,case when f7.khand_no='2' then 'आर चौ.मी.' else 'हेक्टर आर चौ.मी.' end unit,tenure_name,f7k.khata_no,kt.khata_description,f7k.fname||' '||f7k.mname||' '||f7k.lname||' '||f7k.topan_name  ownername,f7k.total_area_h as khata_area,f7k.potkharaba as khata_potkharaba,f7k.total_area_h+f7k.potkharaba as total_khata_area", " ccode='" + Convert.ToString(Session["ccode"]) + "') as hd on f7k.ccode=hd.ccode and f7k.khata_no=hd.khata_no join " + Convert.ToString(Session["SchemaName"]) + ".m_khata_type as kt on hd.khata_type=kt.khata_type join " + Convert.ToString(Session["SchemaName"]) + ".m_tenure as mt on f7.tenure_code=mt.tenure_code where f7.ccode='" + Convert.ToString(Session["ccode"]) + "' and (f7.tenure_code=3 or hd.khata_type in (7,8) or (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and (fname||mname||lname like '% सरकार %' or fname||mname||lname like '% शासन %' or fname||mname||lname like '% गव्हर्नमेंट %') and marked<>'Y')) and f7k.marked<>'Y' and (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8,f7k.khata_no");

            // string selectcol = "(case when na_area_h > 0 then  'NA 7/12' else 'Agriculture 7/12'  end) as Type,(case when khand_no = '2' then  'आर. चौ. मी.' else 'हेक्टर' end) as Unit, (CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END) as survey_no,net_culti_area_h,(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h) as total_area_h,na_area_h,'3' as category";
            // dsarea = objclsCommFun.funReturnDataSet(Convert.ToString(Session["SchemaName"]) + ".form7_area a, " + Convert.ToString(Session["SchemaName"]) + ".form7 c", selectcol, "na_area_h > 50 and  a.pin=c.pin and a.pin1=c.pin1 and a.pin2=c.pin2 and a.pin3=c.pin3 and a.pin4=c.pin4 and a.pin5=c.pin5 and a.pin6=c.pin6 and a.pin7=c.pin7 and a.pin8=c.pin8 and c.khand_no = '2' and a.ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

            // string selectcol = "(case when na_area_h > 0 then  'NA 7/12' else 'Agriculture 7/12'  end) as Type,(case when khand_no = '2' then  'आर. चौ. मी.' else 'हेक्टर' end) as Unit , category, survey_no, net_culti_area_h, total_area_h, na_area_h";
            // dsarea = objclsCommFun.funReturnDataSet(Convert.ToString(Session["SchemaName"]) + ".form7_area a, " + Convert.ToString(Session["SchemaName"]) + ".form7 c", selectcol, "a.districtcode='" + Convert.ToString(Session["DistCode"]) + "'  and a.talukacode='" + Convert.ToString(Session["TalukaCode"]) + "' and category='1' and a.ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

            //Session["DistCode"]  Session["TalukaCode"]
            if (dsarea.Tables[0].Rows.Count > 0)
            {
                StringBuilder html = new StringBuilder();
                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> सरकारी जमिनींचा अहवाल </strong></head>");
                html.Append("</center>");
                html.Append("<title>सरकारी जमिनींचाअहवाल </title>");

                html.Append("<center>");
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr>");
                html.Append("<td colspan='7' style='width: 100%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:left;'><strong>");
                html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 20px;'>  जिल्हा: </span></strong>");
                html.Append(Convert.ToString(Session["DistrictName"]));
                html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 400px;'>  तालुका: </span></strong>");
                html.Append(Convert.ToString(Session["TalukaName"]));
                html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 500px;'>  गाव: </span></strong>");
                html.Append(Convert.ToString(Session["villagename"]) + " ( " +  dsarea.Tables[0].Rows[0]["lgd_code"] + " )" );
                html.Append("</td>");
                html.Append("</tr>");

                html.Append("</table>");
                html.Append("</center>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक</strong> ");
                html.Append("</td>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>भूधारणा प्रकार</strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> ७ चे एकूण क्षेत्र</strong> ");
                html.Append("</td>");


                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>एकक</strong> ");
                html.Append("</td>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>खाता क्रमांक</strong> ");
                html.Append("</td>");


                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>खाता प्रकार</strong> ");
                html.Append("</td>");

                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>खातेदार</strong> ");
                html.Append("</td>");


                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>खातेदाराचे क्षेत्र</strong> ");
                html.Append("</td>");




                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dsarea.Tables[0].Rows)
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["pins"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["tenure_name"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 10%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area"]);
                    html.Append("</td>");

                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["unit"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["khata_no"]);
                    html.Append("</td>");



                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:left;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["khata_description"]);
                    html.Append("</td>");

                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:left;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["ownername"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 10%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_khata_area"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                Label1.Controls.Add(new Literal { Text = html.ToString() });

            }
            else
            {
                Label1.Text = "Record is not Available...!!!";
            }
        }
    }
}