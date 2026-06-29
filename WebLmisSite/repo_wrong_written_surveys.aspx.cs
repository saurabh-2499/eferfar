using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;

public partial class repo_wrong_written_surveys : System.Web.UI.Page
{
    clscommonfunedit objclscommfunedit;
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        StringBuilder html = new StringBuilder();
        int cnt = objclscommfunedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 ", "count(ccode||' '||pin||' '||pin1||' '||pin2||' '||pin3||' '||pin4||' '||pin5||' '||pin6||' '||pin7||' '||pin8)", "ccode='" + Convert.ToString(Session["ccode"]) + "' ", "");

        // DataSet ds= objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tblsrodocno_mutno_audit ", "timestatus,mut_no ,documentnumber , docyear", "ccode='" + Convert.ToString(Session["ccode"]) + "' and operation='I' and uniquedocnumber in (select distinct uniquedocnumber from " + Convert.ToString(Session["SchemaName"]) + ".tblsrodocno_mutno where ccode='" + Convert.ToString(Session["ccode"]) + "') and (uniquedocnumber) not in (select distinct loginid||'-'||documentnumber||'-'||docyear from " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry where censuscode='" + Convert.ToString(Session["ccode"]) + "') and mut_no not in (select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "') and  (uniquedocnumber) not in (select distinct ref_no1||'-'||ref_no2||'-'||to_char(ref_date2,'YYYY') from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and  ref_no1||'-'||ref_no2||'-'||to_char(ref_date2,'YYYY') is not null)", "");
        DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 as a join "+Convert.ToString(Session["SchemaName"])+".m_village_census as b on a.ccode=b.ccode", "b.village_name,a.ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "a.ccode='"+Convert.ToString(Session["ccode"])+"' and pin !~ E'^\\\\d'", "");

        html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
       
      
        html.Append("<center>");
        html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

        html.Append("<tr>");
        html.Append("<td colspan='7' style='width: 100%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:left;'><strong>");
        html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 20px;'>  जिल्हा: </span></strong>");
        html.Append(Convert.ToString(Session["DistrictName"]));
        html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 400px;'>  तालुका: </span></strong>");
        html.Append(Convert.ToString(Session["TalukaName"]));
        html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 500px;'>  गाव: </span></strong>");
        html.Append(Convert.ToString(Session["villagename"]) + " Total Survay No."+cnt);
        html.Append("</td>");
        html.Append("</tr>");

        html.Append("</table>");
        html.Append("</center>");

        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
           
            html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
            html.Append("<tr>");
            html.Append("<td colspan='11' style='width: 100%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>अक्षरी सर्व्हे /गट क्रमांक (" + Math.Round(Convert.ToDecimal((ds.Tables[0].Rows.Count*100)/cnt),2) + "%)</strong>");
            html.Append("</td>");
            html.Append("</tr>");
            html.Append("<tr>");
            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>अनुक्रमांक</strong>");
            html.Append("</td>");

            html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>गाव</strong>");
            html.Append("</td>");

            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>पिन</strong> ");
            html.Append("</td>");
                    
            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>पिन१</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>पिन२</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>पिन३</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>पिन४</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>पिन५</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>पिन६</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>पिन७</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>पिन८</strong> ");
            html.Append("</td>");
            


           
            html.Append("</tr>");

            //Building the Data rows.
            int j = 0;
            foreach (DataRow drow in ds.Tables[0].Rows)
            {
                j = j + 1;
                html.Append("<tr>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(j);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["ccode"]);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["pin"]);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["pin1"]);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["pin2"]);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["pin3"]);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["pin4"]);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["pin5"]);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["pin6"]);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["pin7"]);
                html.Append("</td>");
                html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["pin8"]);
                html.Append("</td>");
                html.Append("</tr>");
            }


            //Table end.
            html.Append("</table>");

            html.Append("</br>");
        }
        else
        {
            html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
            html.Append("<tr>");
            html.Append("<td colspan='11' style='width: 100%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>सदर गावामध्ये अक्षरी ७/१२ उपलब्ध नाही.</strong>");
            html.Append("</td>");
            html.Append("</tr>");
            html.Append("</table>");

            html.Append("</br>");
        }

        //ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 as a join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as b on a.ccode=b.ccode", "b.village_name,a.ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "' and ((pin||pin1||pin2||pin3||pin4||pin5||pin6||pin7||pin8) ~~ '% %' or (pin||pin1||pin2||pin3||pin4||pin5||pin6||pin7||pin8) ~~ '%    %')", "");

        //if (ds != null && ds.Tables[0].Rows.Count > 0)
        //{       
           
           

         

        //    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

        //    html.Append("<tr>");
        //    html.Append("<td colspan='11' style='width: 100%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>स्पेस असलेले सर्व्हे /गट क्रमांक (" + Math.Round(Convert.ToDecimal((ds.Tables[0].Rows.Count * 100) / cnt), 2) + "%)</strong>");
        //    html.Append("</td>");
        //    html.Append("</tr>");
        //    html.Append("<tr>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>अनुक्रमांक</strong>");
        //    html.Append("</td>");
        //    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>गाव</strong>");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन१</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन२</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन३</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन४</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन५</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन६</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन७</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन८</strong> ");
        //    html.Append("</td>");




        //    html.Append("</tr>");

        //    //Building the Data rows.
        //    int j = 0;
        //    foreach (DataRow drow in ds.Tables[0].Rows)
        //    {
        //        j = j + 1;
        //        html.Append("<tr>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(j);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["ccode"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin1"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin2"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin3"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin4"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin5"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin6"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin7"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin8"]);
        //        html.Append("</td>");
        //        html.Append("</tr>");
        //    }


        //    //Table end.
        //    html.Append("</table>");

        //    html.Append("</br>");
        //}


        //ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 as a join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as b on a.ccode=b.ccode", "b.village_name,a.ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "' and ((pin||pin1||pin2||pin3||pin4||pin5||pin6||pin7||pin8) ~ E'[$&+,:;=?@#|\\'<>^*.()%!-]')", "");

        //if (ds != null && ds.Tables[0].Rows.Count > 0)
        //{

           
           

        //    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
        //    html.Append("<tr>");
        //    html.Append("<td colspan='11' style='width: 100%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>सांकेतिक चिन्हे असलेले सर्व्हे /गट क्रमांक (" + Math.Round(Convert.ToDecimal((ds.Tables[0].Rows.Count * 100) / cnt), 2) + "%)</strong>");
        //    html.Append("</td>");
        //    html.Append("</tr>");
        //    html.Append("<tr>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>अनुक्रमांक</strong>");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>गाव</strong>");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन१</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन२</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन३</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन४</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन५</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन६</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन७</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन८</strong> ");
        //    html.Append("</td>");




        //    html.Append("</tr>");

        //    //Building the Data rows.
        //    int j = 0;
        //    foreach (DataRow drow in ds.Tables[0].Rows)
        //    {
        //        j = j + 1;
        //        html.Append("<tr>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(j);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["ccode"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin1"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin2"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin3"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin4"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin5"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin6"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin7"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin8"]);
        //        html.Append("</td>");
        //        html.Append("</tr>");
        //    }


        //    //Table end.
        //    html.Append("</table>");

        //    html.Append("</Br>");
        //}

        //ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 as a join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as b on a.ccode=b.ccode", "b.village_name,a.ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "' and (length(SUBSTRING(pin,'[\u0900-\u097F ]*'))>5 or length(SUBSTRING(pin1,'[\u0900-\u097F ]*'))>5 or length(SUBSTRING(pin2,'[\u0900-\u097F ]*'))>5 or length(SUBSTRING(pin3,'[\u0900-\u097F ]*'))>5 or length(SUBSTRING(pin4,'[\u0900-\u097F ]*'))>5 or length(SUBSTRING(pin5,'[\u0900-\u097F]*'))>5 or length(SUBSTRING(pin6,'[\u0900-\u097F ]*'))>5 or length(SUBSTRING(pin7,'[\u0900-\u097F ]*'))>5 or length(SUBSTRING(pin7,'[\u0900-\u097F ]*'))>5) ", "");

        //if (ds != null && ds.Tables[0].Rows.Count > 0)
        //{

         
        //    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
        //    html.Append("<tr>");

        //    html.Append("<tr>");
        //    html.Append("<td colspan='11' style='width: 100%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>शब्ध असलेले सर्व्हे /गट क्रमांक (" + Math.Round(Convert.ToDecimal((ds.Tables[0].Rows.Count * 100) / cnt), 2) + "%)</strong>");
        //    html.Append("</td>");
        //    html.Append("</tr>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>अनुक्रमांक</strong>");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>गाव</strong>");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन१</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन२</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन३</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन४</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन५</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन६</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन७</strong> ");
        //    html.Append("</td>");

        //    html.Append("<td  style='width: 9%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
        //    html.Append("<strong>पिन८</strong> ");
        //    html.Append("</td>");




        //    html.Append("</tr>");

        //    //Building the Data rows.
        //    int j = 0;
        //    foreach (DataRow drow in ds.Tables[0].Rows)
        //    {
        //        j = j + 1;
        //        html.Append("<tr>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(j);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["ccode"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin1"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin2"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin3"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin4"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin5"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin6"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin7"]);
        //        html.Append("</td>");
        //        html.Append("<td  style='width: 9%;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //        html.Append(drow["pin8"]);
        //        html.Append("</td>");
        //        html.Append("</tr>");
        //    }


        //    //Table end.
        //    html.Append("</table>");


        //}

        Response.Write(html.ToString());

        //Response.Clear();
        //Response.Buffer = true;
        //Response.AddHeader("content-disposition", "attachment;filename=" + Convert.ToString(Session["villagename"]) + ".xls");
        //Response.Charset = "";
        //Response.ContentType = "application/vnd.ms-excel";
        //Response.Output.Write(html.ToString());
        //Response.Flush();
        //Response.End();

    }
}