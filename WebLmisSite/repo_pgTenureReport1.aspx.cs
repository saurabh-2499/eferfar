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


public partial class pgTenureReport1 : System.Web.UI.Page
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
            DataSet dstenure10 = new DataSet();

            DataSet dstenure11 = new DataSet();
            DataSet dstenure12 = new DataSet();

            string selectcol0 = "distinct  rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as survey_no,c.total_area_h ";
            dstenure10 = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 a, " + Convert.ToString(Session["SchemaName"]) + ".form7_area c", selectcol0, "a.tenure_code='1' and a.tenure_sub_code='0'  and  a.ccode=c.ccode and a.ccode=c.ccode and  a.pin=c.pin and a.pin1=c.pin1 and a.pin2=c.pin2 and a.pin3=c.pin3 and a.pin4=c.pin4 and a.pin5=c.pin5 and a.pin6=c.pin6 and a.pin7=c.pin7 and a.pin8=c.pin8 and a.ccode='" + Convert.ToString(Session["ccode"]) + "'", "survey_no");


            string selectcol = "distinct  rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as survey_no,c.total_area_h ";
            dstenure11 = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 a, " + Convert.ToString(Session["SchemaName"]) + ".form7_area c", selectcol, "a.tenure_code='1' and a.tenure_sub_code='1'  and  a.ccode=c.ccode and a.pin=c.pin and a.pin1=c.pin1 and a.pin2=c.pin2 and a.pin3=c.pin3 and a.pin4=c.pin4 and a.pin5=c.pin5 and a.pin6=c.pin6 and a.pin7=c.pin7 and a.pin8=c.pin8 and a.ccode='" + Convert.ToString(Session["ccode"]) + "'", "survey_no");


            string selectcol1 = "distinct  rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as survey_no,c.total_area_h ";
            dstenure12 = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 a, " + Convert.ToString(Session["SchemaName"]) + ".form7_area c", selectcol1, "a.tenure_code='1' and a.tenure_sub_code='2'  and  a.ccode=c.ccode and a.pin=c.pin and a.pin1=c.pin1 and a.pin2=c.pin2 and a.pin3=c.pin3 and a.pin4=c.pin4 and a.pin5=c.pin5 and a.pin6=c.pin6 and a.pin7=c.pin7 and a.pin8=c.pin8 and a.ccode='" + Convert.ToString(Session["ccode"]) + "'", "survey_no");

            StringBuilder html = new StringBuilder();


            if (dstenure10.Tables[0].Rows.Count > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong> भूधारणा प्रकार १ अहवाल  </strong></head>");
                html.Append("</center>");
                html.Append("<title> भूधारणा प्रकार १ अहवाल </title>");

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
                foreach (DataRow drow in dstenure10.Tables[0].Rows)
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
           


          
            if (dstenure11.Tables[0].Rows.Count > 0)
            {

                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<center>");
                html.Append("<head><strong>  आदिवाशी खातेदार ची वर्ग १ ची जमीन   </strong></head>");
                html.Append("</center>");
                html.Append("<title> आदिवाशी खातेदार ची वर्ग १ ची जमीन  </title>");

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
                foreach (DataRow drow in dstenure11.Tables[0].Rows)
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
           

                if (dstenure12.Tables[0].Rows.Count > 0)
                {


                    html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                    html.Append("<center>");
                    html.Append("<head><strong> मुंबई कुळवहिवाट व शेतजमीन अधिनियम १९४८ चे कलम ६३अ -१ च्या तरतुदीप्रमाणे खरेदी केलेल्या जमिनी   </strong></head>");
                    html.Append("</center>");
                    html.Append("<title> मुंबई कुळवहिवाट व शेतजमीन अधिनियम १९४८ चे कलम ६३अ -१ च्या तरतुदीप्रमाणे खरेदी केलेल्या जमिनी </title>");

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
                    foreach (DataRow drow in dstenure12.Tables[0].Rows)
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

                }
              


                Label1.Controls.Add(new Literal { Text = html.ToString() });

            
           
        }
      
     


    }
}