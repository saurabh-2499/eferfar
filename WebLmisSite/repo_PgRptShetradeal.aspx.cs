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
                Cache[Page.Request.FilePath + "page_heading"] = "सदर ७/१२ वरील घेण्यात आलेले आणि प्रमाणित झालेल्या व्यवहारांचा तपशील अहवाल";
               
               
            
                string pincase=string.Empty;
                if (Convert.ToString(Session["pin"]) != string.Empty)
                {
                    pincase = Convert.ToString(Session["pin"]);
                }

                if (Convert.ToString(Session["pin1"]) != string.Empty)
                {
                    pincase +=  "/";
                    pincase += Convert.ToString(Session["pin1"]);
                }
                if (Convert.ToString(Session["pin2"]) != string.Empty)
                {
                    pincase += "/";
                    pincase += Convert.ToString(Session["pin2"]);
                }
                if (Convert.ToString(Session["pin3"]) != string.Empty)
                {
                    pincase += "/";
                    pincase += Convert.ToString(Session["pin3"]);
                }
                if (Convert.ToString(Session["pin4"]) != string.Empty)
                {
                    pincase += "/";
                    pincase += Convert.ToString(Session["pin4"]);
                }
                if (Convert.ToString(Session["pin5"]) != string.Empty)
                {
                    pincase += "/";
                    pincase += Convert.ToString(Session["pin5"]);
                }
                if (Convert.ToString(Session["pin6"]) != string.Empty)
                {
                    pincase += "/";
                    pincase += Convert.ToString(Session["pin6"]);
                }
                if (Convert.ToString(Session["pin7"]) != string.Empty)
                {
                    pincase += "/";
                    pincase += Convert.ToString(Session["pin7"]);
                }
                if (Convert.ToString(Session["pin8"]) != string.Empty)
                {
                    pincase += "/";
                    pincase += Convert.ToString(Session["pin8"]);
                }
               
                DataSet dsbhudharna = new DataSet();
                string form7count = "distinct k.mut_no,k.pin,k.pin1,k.pin2,k.pin3,k.pin4,k.pin5,k.pin6,k.pin7,k.pin8,rtrim(((CASE WHEN k.pin<>'' THEN cast(k.pin as text)|| '/' WHEN k.pin='' THEN '' END)  ||(CASE WHEN k.pin1<>'' THEN cast(k.pin1 as text)|| '/' WHEN k.pin1='' THEN '' END)||(CASE WHEN k.pin2<>'' THEN cast(k.pin2 as text)|| '/' WHEN k.pin2='' THEN '' END)  ||(CASE WHEN k.pin3<>'' THEN cast(k.pin3 as text)|| '/' WHEN k.pin3='' THEN '' END)  ||(CASE WHEN k.pin4<>'' THEN cast(k.pin4 as text)|| '/' WHEN k.pin4='' THEN '' END)  ||(CASE WHEN k.pin5<>'' THEN cast(k.pin5 as text)|| '/' WHEN k.pin5='' THEN '' END)||(CASE WHEN k.pin6<>'' THEN cast(k.pin6 as text)|| '/' WHEN k.pin6='' THEN '' END)  ||(CASE WHEN k.pin7<>'' THEN cast(k.pin7 as text)|| '/' WHEN k.pin7='' THEN '' END)||(CASE WHEN k.pin8<>'' THEN cast(k.pin8 as text)|| '/' WHEN k.pin8='' THEN '' END)),'/')AS pincase,deal_text,mut_name";
                dsbhudharna = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".Mut_deal as k   join " + Convert.ToString(Session["SchemaName"]) + ".mutregister as mr on k.ccode=mr.ccode and k.mut_no=mr.mut_no   join " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi as mk on k.ccode=mk.ccode and k.mut_no=mk.mut_no and k.pin=mk.pin and k.pin1=mk.pin1 and k.pin2=mk.pin2 and k.pin3=mk.pin3 and k.pin4=mk.pin4 and k.pin5=mk.pin5 and k.pin6=mk.pin6 and k.pin7=mk.pin7 and k.pin8=mk.pin8", form7count, "k.ccode='" + Convert.ToString(Session["ccode"]) + "'and k.pin='" + Convert.ToString(Session["pin"]).Split('#')[0] + "' and k.pin1='" + Convert.ToString(Session["pin1"]).Split('#')[0] + "' and k.pin2='" + Convert.ToString(Session["pin2"]).Split('#')[0] + "' and k.pin3='" + Convert.ToString(Session["pin3"]).Split('#')[0] + "' and k.pin4='" + Convert.ToString(Session["pin4"]).Split('#')[0] + "' and k.pin5='" + Convert.ToString(Session["pin5"]).Split('#')[0] + "' and k.pin6='" + Convert.ToString(Session["pin6"]).Split('#')[0] + "' and k.pin7='" + Convert.ToString(Session["pin7"]).Split('#')[0] + "' and k.pin8='" + Convert.ToString(Session["pin8"]).Split('#')[0] + "' and mk.or_code4=2 and  (mr.mut_name='खरेदी' or mr.mut_name='बक्षीसपत्राने / देणगीने' or mr.mut_name='आदलाबदलीने'  or mr.mut_name='वाटपाने / वाटणीपत्राने'  or mr.mut_name='हक्कसोड पत्र / रिलीज डिड'  )", "");

                if (dsbhudharna.Tables[0].Rows.Count > 0)
                {
                    StringBuilder html = new StringBuilder();
                    html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                    html.Append("<center>");
                    html.Append("<head><strong>सदर ७/१२ वरील घेण्यात आलेले आणि प्रमाणित झालेल्या व्यवहारांचा तपशील अहवाल</strong></head>");
                    html.Append("</center>");
                    html.Append("<title>सदर ७/१२ वरील घेण्यात आलेले आणि प्रमाणित झालेल्या व्यवहारांचा तपशील अहवाल</title>");
                    html.Append("<center>");
                    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    html.Append("<tr>");
                    html.Append("<td colspan='3' style='width: 15%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:left;'><strong>");
                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 40px;'>  जिल्हा: </span></strong>");
                    html.Append(Convert.ToString(Session["DistrictName"]));
                
                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 140px;'>  तालुका: </span></strong>");
                    html.Append(Convert.ToString(Session["TalukaName"]));
           
                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 230px;'>  गाव: </span></strong>");
                    html.Append(Convert.ToString(Session["villagename"]));
                

                    html.Append("<strong><span style='font-family: Sakal Marathi;padding-left: 250px;'>  सर्वे क्रमांक : </span></strong>");
                    html.Append(pincase);

                    html.Append("</td>");
                    html.Append("</tr>");
  

                    html.Append("</table>");
                    html.Append("</center>");


                    //Table start.

                    //Building the Header row.
                    html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    html.Append("<tr>");

                    html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>फेरफार क्रमांक  </strong> ");
                    html.Append("</td>");
                

                    html.Append("<td  style='width: 13%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>फेरफाराचा प्रकार   </strong> ");
                    html.Append("</td>");

                    html.Append("<td  style='width: 70%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("<strong>व्यवहाराचा तपशील </strong> ");
                    html.Append("</td>");

                    html.Append("</tr>");

                    //Building the Data rows.
                
                    foreach (DataRow drow in dsbhudharna.Tables[0].Rows)
                    {

                        html.Append("<tr>");
                      
                        html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["mut_no"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 13%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["mut_name"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 70%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(drow["deal_text"]).Replace("@", "\n").Replace("#", "\n");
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