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


public partial class pgTenureReport2 : System.Web.UI.Page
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
           
            DataSet dstenure21 = new DataSet();
            DataSet dstenure22 = new DataSet();

            string selectcol21 = "distinct rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as survey_no,c.total_area_h,b.form1c_code ";
            dstenure21 = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 a, " + Convert.ToString(Session["SchemaName"]) + ".form1c b, " + Convert.ToString(Session["SchemaName"]) + ".form7_area c", selectcol21, "a.tenure_code='2' and  a.ccode=c.ccode and  a.ccode=b.ccode  and a.pin=c.pin and a.pin1=c.pin1 and a.pin2=c.pin2 and a.pin3=c.pin3 and a.pin4=c.pin4 and a.pin5=c.pin5 and a.pin6=c.pin6 and a.pin7=c.pin7 and a.pin8=c.pin8 and a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.ccode='" + Convert.ToString(Session["ccode"]) + "' group by b.form1c_code,survey_no,c.total_area_h", "b.form1c_code");

            StringBuilder html = new StringBuilder();


            if (dstenure21.Tables[0].Rows.Count > 0)
            {
                //भूधारणा प्रकार 2 -
                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> भूधारणा प्रकार 2 अहवाल - मुंबई कुळ्वाहिवाट व शेत जमीन अधिनियम १९४८ चे कलम ३२ ग अन्वये विक्री झालेल्या जमिनी  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > भूधारणा प्रकार 2 अहवाल - मुंबई कुळ्वाहिवाट व शेत जमीन अधिनियम १९४८ चे कलम ३२ ग अन्वये विक्री झालेल्या जमिनी   </title>");

                html.Append("<center>");
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr>");
                html.Append("<td colspan='7' style='width: 100%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:left;'><strong>");
                html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 20px;'>  जिल्हा: </span></strong>");
                html.Append(Convert.ToString(Session["DistrictName"]));
                html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 400px;'>  तालुका: </span></strong>");
                html.Append(Convert.ToString(Session["TalukaName"]));
                html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 500px;'>  गाव: </span></strong>");
                html.Append(Convert.ToString(Session["villagename"]));
                html.Append("</td>");
                html.Append("</tr>");

                html.Append("</table>");
                html.Append("</center>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='1'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }


            if (dstenure21.Tables[0].Select("form1c_code='2'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> वेगवेगळ्या इनाम व वतन जमिनी (देवस्तान जमिनी वगळून)  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > वेगवेगळ्या इनाम व वतन जमिनी (देवस्तान जमिनी वगळून) </title>");

                html.Append("<br/>");
               

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='2'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

            if (dstenure21.Tables[0].Select("form1c_code='3'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> महाराष्ट्र जमिन  महसुल अधिनियम, १९६६ अंतर्गत विविध योजने अंतर्गत प्रदान/ अतिक्रमण नियमानुकूल केलेल्या जमिनी (भूमिहीन, शेतमजुर, स्वातंत्र्य सैनिक इ.)  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > महाराष्ट्र जमिन  महसुल अधिनियम, १९६६ अंतर्गत विविध योजने अंतर्गत प्रदान/ अतिक्रमण नियमानुकूल केलेल्या जमिनी (भूमिहीन, शेतमजुर, स्वातंत्र्य सैनिक इ.) </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='3'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

            if (dstenure21.Tables[0].Select("form1c_code='4'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> महाराष्ट्र जमिन  महसुल अधिनियम, १९६६ अंतर्गत विविध योजने अंतर्गत प्रदान/ आतिक्रमण नियमांनुकूल केलेल्या जमिनी (गृह निर्माण संस्था, औद्यागिक आस्थापना, शैक्षणिक संस्था, विशेष वसाहत प्रकल्प इ.) </strong></head>");
                html.Append("</center>");
                html.Append("<title> >  महाराष्ट्र जमिन  महसुल अधिनियम, १९६६ अंतर्गत विविध योजने अंतर्गत प्रदान/ आतिक्रमण नियमांनुकूल केलेल्या जमिनी (गृह निर्माण संस्था, औद्यागिक आस्थापना, शैक्षणिक संस्था, विशेष वसाहत प्रकल्प इ.) </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='4'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

            if (dstenure21.Tables[0].Select("form1c_code='5'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> महाराष्ट्र शेत जमिन कमाल धारणा अधिनियम, १९६१ अंतर्गत वाटप केलेल्या जमिनी </strong></head>");
                html.Append("</center>");
                html.Append("<title> >  महाराष्ट्र शेत जमिन कमाल धारणा अधिनियम, १९६१ अंतर्गत वाटप केलेल्या जमिनी  </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='5'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

            if (dstenure21.Tables[0].Select("form1c_code='6'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> महानगरपालिका, नगरपालिका व विविध प्राधिकारण यांच्या विकास आराखड्यात समाविष्ट असलेल्या जमिनी अथवा ग्रामपंचायतीकडे गुरचरण अथवा इतर प्रयोजनासाठी वर्ग केलेल्या जमिनी  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > महानगरपालिका, नगरपालिका व विविध प्राधिकारण यांच्या विकास आराखड्यात समाविष्ट असलेल्या जमिनी अथवा ग्रामपंचायतीकडे गुरचरण अथवा इतर प्रयोजनासाठी वर्ग केलेल्या जमिनी </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='6'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

            if (dstenure21.Tables[0].Select("form1c_code='7'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> देवस्थान इनाम जमिनी  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > देवस्थान इनाम जमिनी  </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='7'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

            if (dstenure21.Tables[0].Select("form1c_code='8'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> आदिवासी खातेदारांचा जमिनी, महाराष्ट्र जमिनी  महसुल अधिनियम, १९६६ च्या कलम ३६ अ प्रमाणे  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > आदिवासी खातेदारांचा जमिनी, महाराष्ट्र जमिनी  महसुल अधिनियम, १९६६ च्या कलम ३६ अ प्रमाणे   </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='8'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

            if (dstenure21.Tables[0].Select("form1c_code='9'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> महाराष्ट्र पुनर्वसन अधिनियम, १९९९ च्या कलम १६ अन्वये प्रदान केलेल्या जमिनी  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > महाराष्ट्र पुनर्वसन अधिनियम, १९९९ च्या कलम १६ अन्वये प्रदान केलेल्या जमिनी  </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='9'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

            if (dstenure21.Tables[0].Select("form1c_code='10'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> भाडेपट्याने दिलेल्या शासकीय जमिनी  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > भाडेपट्याने दिलेल्या शासकीय जमिनी   </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='10'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

            if (dstenure21.Tables[0].Select("form1c_code='11'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> भूदान व ग्रामदान अंतर्गत दिलेल्या जमिनी  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > भूदान व ग्रामदान अंतर्गत दिलेल्या जमिनी  </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='11'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }


            if (dstenure21.Tables[0].Select("form1c_code='12'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong>  महाराष्ट्र खाजगी वने(संपादन) अधिनियम, १९६१ अन्वये चौकशीसाठी प्रलंबित असलेल्या जमिनी </strong></head>");
                html.Append("</center>");
                html.Append("<title> >  महाराष्ट्र खाजगी वने(संपादन) अधिनियम, १९६१ अन्वये चौकशीसाठी प्रलंबित असलेल्या जमिनी  </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='12'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }


            if (dstenure21.Tables[0].Select("form1c_code='13'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> भूमिधारी हक्कान्वये </strong></head>");
                html.Append("</center>");
                html.Append("<title> > भूमिधारी हक्कान्वये   </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='13'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family:Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }


            if (dstenure21.Tables[0].Select("form1c_code='14'").Length > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> महाराष्ट्र शेतजमीन (जमिन धरणेची कमाल मर्यादा) अधिनियम, १९६१ अंतर्गत कमाल मर्यादेपेक्षा अधिक धारण करण्यास सूट दिलेल्या जमिनी  </strong></head>");
                html.Append("</center>");
                html.Append("<title> > महाराष्ट्र शेतजमीन (जमिन धरणेची कमाल मर्यादा) अधिनियम, १९६१ अंतर्गत कमाल मर्यादेपेक्षा अधिक धारण करण्यास सूट दिलेल्या जमिनी  </title>");

                html.Append("<br/>");

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>अनुक्रमांक</strong>");
                html.Append("</td>");


                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong>सर्व्हे क्रमांक </strong> ");
                html.Append("</td>");



                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                html.Append("<strong> एकूण क्षेत्र </strong> ");
                html.Append("</td>");



                html.Append("</tr>");

                //Building the Data rows.
                int j = 0;
                foreach (DataRow drow in dstenure21.Tables[0].Select("form1c_code='14'"))
                {

                    j = j + 1;
                    html.Append("<tr>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(j);
                    html.Append("</td>");

                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["survey_no"]);
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Times New Roman;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append(drow["total_area_h"]);
                    html.Append("</td>");
                    html.Append("</tr>");

                }


                //Table end.
                html.Append("</table>");

                html.Append("<br/>");
                html.Append("<br/>");
            }

                Label1.Controls.Add(new Literal { Text = html.ToString() });

            
           
        }
      
     


    }
}