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
public partial class PgRptBilkSign : System.Web.UI.Page
{

    #region [-- Local Variables --]

    clsCommonFunction objclsCommFun;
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
                Cache[Page.Request.FilePath + "page_heading"] = "एकाच खात्यावरील वेगवेगळ्या ७/१२ वर असलेल्या खातेदारांची वेगवेगळी संख्या  ";


                DataSet dskhata = new DataSet();
                string form7count = "khata_no ,rtrim(((CASE WHEN k.pin<>'' THEN cast(k.pin as text)|| '/' WHEN k.pin='' THEN '' END)  ||(CASE WHEN k.pin1<>'' THEN cast(k.pin1 as text)|| '/' WHEN k.pin1='' THEN '' END)  ||(CASE WHEN k.pin2<>'' THEN cast(k.pin2 as text)|| '/' WHEN k.pin2='' THEN '' END)  ||(CASE WHEN k.pin3<>'' THEN cast(k.pin3 as text)|| '/' WHEN k.pin3='' THEN '' END)  ||(CASE WHEN k.pin4<>'' THEN cast(k.pin4 as text)|| '/' WHEN k.pin4='' THEN '' END)  ||(CASE WHEN k.pin5<>'' THEN cast(k.pin5 as text)|| '/' WHEN k.pin5='' THEN '' END)  ||(CASE WHEN k.pin6<>'' THEN cast(k.pin6 as text)|| '/' WHEN k.pin6='' THEN '' END)  ||(CASE WHEN k.pin7<>'' THEN cast(k.pin7 as text)|| '/' WHEN k.pin7='' THEN '' END)  ||(CASE WHEN k.pin8<>'' THEN cast(k.pin8 as text)|| '/' WHEN k.pin8='' THEN '' END)),'/')AS pincase,count(*)";
                dskhata = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata as k", form7count, "k.ccode='" + Convert.ToString(Session["ccode"]) + "'and k.khata_no<>'' and k.khata_no not like '%TKN%' and k.khata_no<>'500001' and k.marked<>'Y' group by k.pin, k.pin1, k.pin2, k.pin3, k.pin4, k.pin5, k.pin6,k.pin7, k.pin8,k.khata_no", "k.khata_no ::int");


                StringBuilder html = new StringBuilder();
                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<head>");
                html.Append("<title></title>");

                html.Append("<center>");
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr>");
                html.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle;'><strong>");

                html.Append("<strong><span style='font-family: Sakal Marathi'>  गाव:</span></strong>");
                html.Append(Convert.ToString(Session["villagename"]));
                html.Append("</td>");
                html.Append("</tr>");

                html.Append("</table>");
                html.Append("</center>");
                //Table start.
              
                //Building the Header row.
                html.Append("<table border='1' cellpadding='0' cellspacing='0'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("खाते क्रमांक</strong>");
                html.Append("</td>");

                html.Append("<td  style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("सर्वे क्रमांक </strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 30%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("एकूण संख्या </strong>");
                html.Append("</td>");

                html.Append("<td  style='width: 75%;'>");
                html.Append("");
                html.Append("</td>");

                html.Append("</tr>");

                //Building the Data rows.
                for (int i = 0; i < dskhata.Tables[0].Rows.Count - 1; i++)
                {
                    string nextValue, curValue, preValue="";
                    DataRow row = dskhata.Tables[0].Rows[i];
                    DataRow nextRow = dskhata.Tables[0].Rows[i + 1];
                    if (i != 0)
                    {
                        DataRow preRow = dskhata.Tables[0].Rows[i - 1];
                        preValue = preRow["khata_no"].ToString();
                    }                  

                   
                    nextValue = nextRow["khata_no"].ToString();           
                    curValue = row["khata_no"].ToString();
                    if (curValue == nextValue || curValue==preValue)
                    {
                        html.Append("<tr>");
                        html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(row["khata_no"]);
                        html.Append("</td>");
                        html.Append("<td  style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(row["pincase"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 30%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(row["count"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 75%;'>");
                        html.Append("");
                        html.Append("</td>");
                        html.Append("</tr>");
                        if(curValue != nextValue)
                        {
                            html.Append("<tr>");
                            html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                            html.Append("<br/>");
                            html.Append("</td>");
                            html.Append("<td  style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");                            
                            html.Append("</td>");
                            html.Append("<td  style='width: 30%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");                           
                            html.Append("</td>");
                            html.Append("<td  style='width: 75%;'>");                           
                            html.Append("</td>");
                            html.Append("</tr>");
                        }
                    }
                    else
                    {
                        //html.Append("<tr>");
                        //html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        //html.Append(row["khata_no"]);
                        //html.Append("</td>");
                        //html.Append("<td  style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        //html.Append(row["pincase"]);
                        //html.Append("</td>");

                        //html.Append("<td  style='width: 30%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        //html.Append(row["count"]);
                        //html.Append("</td>");

                        //html.Append("<td  style='width: 75%;'>");
                        //html.Append("");
                        //html.Append("</td>");
                        //html.Append("</tr>");
                    }

                 

                   
                }
             
                       



                //Table end.
                html.Append("</table>");

                //Append the HTML string to Label.
                Label1.Controls.Add(new Literal { Text = html.ToString() });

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