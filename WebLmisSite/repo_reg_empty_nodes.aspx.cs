using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;
using System.Text;

public partial class repo_reg_empty_nodes : System.Web.UI.Page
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
      // DataSet ds= objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tblsrodocno_mutno_audit ", "timestatus,mut_no ,documentnumber , docyear", "ccode='" + Convert.ToString(Session["ccode"]) + "' and operation='I' and uniquedocnumber in (select distinct uniquedocnumber from " + Convert.ToString(Session["SchemaName"]) + ".tblsrodocno_mutno where ccode='" + Convert.ToString(Session["ccode"]) + "') and (uniquedocnumber) not in (select distinct loginid||'-'||documentnumber||'-'||docyear from " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry where censuscode='" + Convert.ToString(Session["ccode"]) + "') and mut_no not in (select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "') and  (uniquedocnumber) not in (select distinct ref_no1||'-'||ref_no2||'-'||to_char(ref_date2,'YYYY') from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and  ref_no1||'-'||ref_no2||'-'||to_char(ref_date2,'YYYY') is not null)", "");
        DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tblsrodocno_mutno_audit ", "timestatus,mut_no ,documentnumber , docyear", "ccode='" + Convert.ToString(Session["ccode"]) + "' and operation='I' and uniquedocnumber in (select distinct uniquedocnumber from " + Convert.ToString(Session["SchemaName"]) + ".tblsrodocno_mutno where ccode='" + Convert.ToString(Session["ccode"]) + "') and (uniquedocnumber) not in (select distinct loginid||'-'||documentnumber||'-'||docyear from " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry where censuscode='" + Convert.ToString(Session["ccode"]) + "') and mut_no not in (select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "') and  (uniquedocnumber)  in (select distinct ref_no1||'-'||ref_no2||'-'||to_char(ref_date2,'YYYY') from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and  ref_no1||'-'||ref_no2||'-'||to_char(ref_date2,'YYYY') is not null)", "");
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {

            html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
            html.Append("<center>");
            html.Append("<head><strong>दुय्यम निबंधकाकडे नोंदणीकृत झालेल्या दस्तांना दिलेले परंतु प्रत्यक्षात तयार न झालेले फेरफार क्र.(Blank Mutations) </strong></head>");
            html.Append("</center>");
            html.Append("<title> </title>");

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

            html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>फेरफार क्र.</strong> ");
            html.Append("</td>");


            html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>दस्त क्रमांक   </strong> ");
            html.Append("</td>");


            html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
            html.Append("<strong>दस्त वर्ष  </strong> ");
            html.Append("</td>");
            html.Append("</tr>");

            //Building the Data rows.
            int j = 0;
            foreach (DataRow drow in ds.Tables[0].Rows)
            {
                j = j + 1;
                html.Append("<tr>");
                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(j);
                html.Append("</td>");
                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["mut_no"]);
                html.Append("</td>");
                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["documentnumber"]);
                html.Append("</td>");
                html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append(drow["docyear"]);
                html.Append("</td>");
                html.Append("</tr>");
            }


            //Table end.
            html.Append("</table>");
        }


                 ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tblsrodocno_mutno_audit ", "timestatus,mut_no ,documentnumber , docyear", "ccode='" + Convert.ToString(Session["ccode"]) + "' and operation='I' and uniquedocnumber in (select distinct uniquedocnumber from " + Convert.ToString(Session["SchemaName"]) + ".tblsrodocno_mutno where ccode='" + Convert.ToString(Session["ccode"]) + "') and (uniquedocnumber) not in (select distinct loginid||'-'||documentnumber||'-'||docyear from " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry where censuscode='" + Convert.ToString(Session["ccode"]) + "') and mut_no not in (select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "') and  (uniquedocnumber) not in (select distinct ref_no1||'-'||ref_no2||'-'||to_char(ref_date2,'YYYY') from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and  ref_no1||'-'||ref_no2||'-'||to_char(ref_date2,'YYYY') is not null)", "");
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    
                    html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                    html.Append("<center>");
                    html.Append("<head><strong>प्रोसेस होऊ न शकलेले दस्त क्रमांक व त्यांचे फेरफार क्रमांक </strong></head>");
                    html.Append("</center>");
                    html.Append("<title> </title>");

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

                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                    html.Append("<strong>फेरफार क्र.</strong> ");
                    html.Append("</td>");


                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                    html.Append("<strong>दस्त क्रमांक   </strong> ");
                    html.Append("</td>");


                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:center;border-right: #000000 thin solid;'>");
                    html.Append("<strong>दस्त वर्ष  </strong> ");
                    html.Append("</td>");
                    html.Append("</tr>");

                    //Building the Data rows.
                   int k = 0;
                    foreach (DataRow drow in ds.Tables[0].Rows)
                    {
                        k= k + 1;
                        html.Append("<tr>");
                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(k);
                        html.Append("</td>");
                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["mut_no"]);
                        html.Append("</td>");
                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["documentnumber"]);
                        html.Append("</td>");
                        html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["docyear"]);
                        html.Append("</td>");
                        html.Append("</tr>");
                    }


                    //Table end.
                    html.Append("</table>");
                Label5.Controls.Add(new Literal { Text = html.ToString() });

            }
            else
            {
                Label5.Text="Record is not Available...!!!";
            }
        
    
    }
}