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
public partial class repo_PgRptNotKhatedar : System.Web.UI.Page
{

    #region [-- Local Variables --]
    clscommonfunedit objedit ;
    #endregion

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        
        objedit = new clscommonfunedit((clsUser)Session["User"]);
    }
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
      
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = " खातेदार नसलेले सर्वे क्रमांक ";
                pnl2.Visible = true;

                DataSet dsNotKhatedar = new DataSet();
                //string form7count = "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,rtrim(((CASE WHEN k.pin<>'' THEN cast(k.pin as text)|| '/' WHEN k.pin='' THEN '' END)  ||(CASE WHEN k.pin1<>'' THEN cast(k.pin1 as text)|| '/' WHEN k.pin1='' THEN '' END)  ||(CASE WHEN k.pin2<>'' THEN cast(k.pin2 as text)|| '/' WHEN k.pin2='' THEN '' END)  ||(CASE WHEN k.pin3<>'' THEN cast(k.pin3 as text)|| '/' WHEN k.pin3='' THEN '' END)  ||(CASE WHEN k.pin4<>'' THEN cast(k.pin4 as text)|| '/' WHEN k.pin4='' THEN '' END)  ||(CASE WHEN k.pin5<>'' THEN cast(k.pin5 as text)|| '/' WHEN k.pin5='' THEN '' END)  ||(CASE WHEN k.pin6<>'' THEN cast(k.pin6 as text)|| '/' WHEN k.pin6='' THEN '' END)  ||(CASE WHEN k.pin7<>'' THEN cast(k.pin7 as text)|| '/' WHEN k.pin7='' THEN '' END)  ||(CASE WHEN k.pin8<>'' THEN cast(k.pin8 as text)|| '/' WHEN k.pin8='' THEN '' END)),'/')AS pincase";
                // dsNotKhatedar = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 as k", form7count, "k.ccode='" + Convert.ToString(Session["ccode"]) + "'and tenure_code=1 and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form1c where ccode ='" + Convert.ToString(Session["ccode"]) + "')", "numeric_pin::int ");

                dsNotKhatedar = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pincase from " + Convert.ToString(Session["SchemaName"]) + ".form7 where ccode='" + Convert.ToString(Session["ccode"]) + "' and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "') order by pincase");

                if (dsNotKhatedar.Tables[0].Rows.Count > 0)
                {

                    StringBuilder html = new StringBuilder();
                    html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                    html.Append("<center>");
                    html.Append("<head><strong>खातेदार नसलेले सर्वे क्रमांक</strong></head>");
                    html.Append("</center>");
                    html.Append("<title>खातेदार नसलेले सर्वे क्रमांक</title>");

                    html.Append("<center>");
                    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                    html.Append("<tr>");
                    html.Append("<td colspan='3' style='width: 15%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:left;'><strong>");
                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 40px;'>  जिल्हा: </span></strong>");
                    html.Append(Convert.ToString(Session["DistrictName"]));
                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 250px;'>  तालुका: </span></strong>");
                    html.Append(Convert.ToString(Session["TalukaName"]));
                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 350px;'>  गाव: </span></strong>");
                    html.Append(Convert.ToString(Session["villagename"]));
                    html.Append("</td>");
                    html.Append("</tr>");

                    html.Append("</table>");
                    html.Append("</center>");
                    //Table start.

                    //Building the Header row.
                    html.Append("<center>");
                    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    html.Append("<tr>");

                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>अनुक्रमांक</strong>");
                    html.Append("</td>");

                    html.Append("<td  style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>सर्वे क्रमांक </strong> ");
                    html.Append("</td>");


                    html.Append("</tr>");

                    //Building the Data rows.
                    int j = 0;
                    foreach (DataRow drow in dsNotKhatedar.Tables[0].Rows)
                    {

                        j = j + 1;
                        html.Append("<tr>");
                        html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(j);
                        html.Append("</td>");
                        html.Append("<td  style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["pincase"]);
                        html.Append("</td>");
                        html.Append("</tr>");

                    }


                    //Table end.            
                    html.Append("</table>");
                    html.Append("</center>");
                    html.Append("<center>");
                    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    html.Append("<tr>");
                    html.Append("<td colspan='2' style='width: 15%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:left;'>");
                    html.Append("<b>टीप :</b> सदर ७/१२ वर एडिट ,री-एडिट ,अतिरिक्त अहवाल ५ दुरुस्ती, अहवाल ५ दुरुस्ती, कलम-१५५ चा खाता दुरुस्ती फेरफार, खाता एकत्रीकरण करत असताना राहून गेलेलया दुरुस्त्या  अथवा अन्य कारणामुळे खातेदारांची माहिती अपूर्ण असल्याचे निदर्शनास येते .काहीवेळेला सदर ७/१२ चा सर्व्हे क्रमांक बदलला जातो अथवा ७/१२ बंद करून नवीन पोट हिस्सा तयार होतो .अश्या व अन्य कारणास्तव झालेल्या दुरुस्तीमुळे मुळ ७/१२ वरील खाते नवीन ७/१२ वर जाते - याबाबतीत मूळ ७/१२ नको असू शकतो व अशा ७/१२ वरील खातेदाराची माहिती अपूर्ण असू शकते .");

                    html.Append("<BR><BR><b>अशा ७/१२ वर करावयाची कारवाई :- </b>");
                    html.Append("<BR>१)  जर आपणास हा ७/१२ चालू आहे हे ज्ञात असल्यास  वा असे कोणी निदर्शनास आणून दिल्यास व  हस्तलिखित ७/१२ प्रमाणे याची पडताळणी करून या ७/१२ वर खातेदार उपलब्ध करावयाचे असल्यास आपण 'कलम १५५ - खाता दुरुस्ती फेरफार' घेऊन  ही दुरुस्ती पूर्ण करू शकता.");
                    html.Append("<BR>२) जर हा ७/१२ चालूं नसल्यास आपण  सदर ७/१२ योग्य ती कारवाई करून मग बंद करावा.");

                    
                    //html.Append("<td> <font face='Sakal Marathi'> अहवाल ४च्या दुरुस्तीसाठी दुरुस्ती पर्याय क्रमांक \n ४)<b> अहवाल ४ मध्ये चूकीच्या पद्धतीने दर्शवलेल्या एकूण क्षेत्राची दुरुस्ती या पर्यायाचा वापर करावा </b> </font>");
                    //html.Append("</td>");
                    html.Append("</td>");
                    //html.Append("<tr>");
                    //html.Append("<td colspan='2' style='width: 15%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:left;'><strong>");
                    //html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 10px;'>\n\n दुरुस्तीच्या सूचना -१)जर आपणास हा ७/१२ चालू आहे हे ज्ञात असल्यास ,असे कोणी निदर्शनास आणून दिल्यास व आपणास हस्तलिखित ७/१२ प्रमाणे ह्या  ७/१२ वर खातेदार उपलब्ध करावयाचे असल्यास आपण कलम १५५ अथवा अन्य आदेशाच्या फेरफाराने ही दुरुस्ती पूर्ण करू शकता .२)जर हा ७/१२ चालूं नसल्यास आपण  ' ७/१२ अस्तित्वाची खात्री करणे ' या पर्यायामधून ७/१२ आस्तित्वात नसल्याचे मार्क करू शकता. </span></strong>");
                    //html.AppendLine("sdgfgfdgdfgdf");
                    //html.Append("</td>");
                    //html.Append("</tr>");
                    html.Append("</tr>");
                    html.Append("</table>");
                    html.Append("</center>");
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