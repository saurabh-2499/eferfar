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
using NIC.WebLMISLibrary;
using System.Text;
public partial class PgRptAnevariAndAreaDifference : System.Web.UI.Page
{

    #region [-- Local Variables --]

    clsCommonFunction objclsCommFun ;
        #endregion


    protected void Page_PreInit(Object sender, EventArgs e)
    {
        if (Convert.ToString(Session["user_type"]) == "T")
        {
            this.MasterPageFile = "~/InnerMaster.master";
        }
        else if (Convert.ToString(Session["user_type"]) == "C")
        {
            this.MasterPageFile = "~/circlemaster.master";
        }

        else if (Convert.ToString(Session["user_type"]) == "DBA")
        {
            this.MasterPageFile = "~/Copy of InnerMaster.master";
        }
        objclsCommFun = new clsCommonFunction((clsUser)Session["User"]);
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "७/१२ वरील आणेवारी नुसार क्षेत्रात फरक आसलेली खाती";


                DataSet dsbhudharna = new DataSet();


                string form7count = "k.ccode,k.khata_no,k.fname||' '||k.mname||' '||k.lname||' '||k.topan_name as name, k.anne,k.pai,k.total_area_h,b.total_area_h as form7area,rtrim(((CASE WHEN k.pin<>'' THEN cast(k.pin as text)|| '/' WHEN k.pin='' THEN '' END)  ||(CASE WHEN k.pin1<>'' THEN cast(k.pin1 as text)|| '/' WHEN k.pin1='' THEN '' END)||(CASE WHEN k.pin2<>'' THEN cast(k.pin2 as text)|| '/' WHEN k.pin2='' THEN '' END)  ||(CASE WHEN k.pin3<>'' THEN cast(k.pin3 as text)|| '/' WHEN k.pin3='' THEN '' END)  ||(CASE WHEN k.pin4<>'' THEN cast(k.pin4 as text)|| '/' WHEN k.pin4='' THEN '' END)  ||(CASE WHEN k.pin5<>'' THEN cast(k.pin5 as text)|| '/' WHEN k.pin5='' THEN '' END)||(CASE WHEN k.pin6<>'' THEN cast(k.pin6 as text)|| '/' WHEN k.pin6='' THEN '' END)  ||(CASE WHEN k.pin7<>'' THEN cast(k.pin7 as text)|| '/' WHEN k.pin7='' THEN '' END)||(CASE WHEN k.pin8<>'' THEN cast(k.pin8 as text)|| '/' WHEN k.pin8='' THEN '' END)),'/')AS pincase";
                dsbhudharna = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata k join " + Convert.ToString(Session["SchemaName"]) + ".form7_area b on  k.ccode = b.ccode and k.pin = b.pin and k.pin1 = b.pin1 and k.pin2 = b.pin2 and k.pin3 = b.pin3 and k.pin4 = b.pin4 and k.pin5 = b.pin5 and k.pin6 = b.pin6 and k.pin7 = b.pin7 and k.pin8 = b.pin8", form7count, "k.ccode='" + Convert.ToString(Session["ccode"]) + "' and ( k.anne >0 or k.pai >0 ) and k. total_area_h <> (b.total_area_h * (k.anne*12 + k.pai) / 192) and k.marked<>'Y'", "k.pin,k.pin1,k.pin2,k.pin3,k.pin4,k.pin5,k.pin6,k.pin7,k.pin8,k.khata_no::integer");

               if (dsbhudharna.Tables[0].Rows.Count > 0)
                {
                    StringBuilder html = new StringBuilder();
                    html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                    html.Append("<center>");
                    html.Append("<head><strong>७/१२ वरील आणेवारी नुसार क्षेत्रात फरक आसलेली खाती</strong></head>");
                    html.Append("</center>");
                    html.Append("<title>७/१२ वरील आणेवारी नुसार क्षेत्रात फरक आसलेली खाती</title>");
                    html.Append("<center>");
                    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    html.Append("<tr>");
                    html.Append("<td colspan='3' style='width: 15%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:left;'><strong>");
                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 40px;'>  जिल्हा: </span></strong>");
                    html.Append(Convert.ToString(Session["DistrictName"]));
     
                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 470px;'>  तालुका: </span></strong>");
                    html.Append(Convert.ToString(Session["TalukaName"]));
                
                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 520px;'>  गाव: </span></strong>");
                    html.Append(Convert.ToString(Session["villagename"]));
                    html.Append("</td>");
                    html.Append("</td>");
                    html.Append("</tr>");
                    html.Append("</table>");
                    html.Append("</center>");


                    //Table start.

                    //Building the Header row.
                    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    html.Append("<tr>");

                   
                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>सर्व्हे/गट नंबर</strong> ");
                    html.Append("</td>");

                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("खाता क्रमांक</strong>");
                    html.Append("</td>");

                    html.Append("<td  style='width: 30%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>नाव</strong> ");
                    html.Append("</td>");

                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>७/१२ एकूण क्षेत्र</strong> ");
                    html.Append("</td>");

                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>खातेदाराच्या नवे क्षेत्र </strong> ");
                    html.Append("</td>");

                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>आणे</strong> ");
                    html.Append("</td>");
                    html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>पै</strong> ");
                    html.Append("</td>");

                    html.Append("</tr>");

                    //Building the Data rows.
                    int j = 0;
                    foreach (DataRow drow in dsbhudharna.Tables[0].Rows)
                    {

                        j = j + 1;
                        html.Append("<tr>");
                       

                        html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["pincase"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["khata_no"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 30%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["name"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["form7area"]);
                        html.Append("</td>");                      

                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["total_area_h"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["anne"]);
                        html.Append("</td>");
                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["pai"]);
                        html.Append("</td>");

                        html.Append("</tr>");

                    }
                    //Table end.
                    html.Append("</table>");

                    //Append the HTML string to Label.
                    Label1.Controls.Add(new Literal { Text = html.ToString() });
                    
                }
                else
                {
                    pnl2.Visible = false;
                    Page.ClientScript.RegisterStartupScript(GetType(), "msgbox", "alert('माहिती उपलब्ध नाही.');", true);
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
}