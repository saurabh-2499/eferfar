using System;
using System.Data;
using System.Data.Common;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using Npgsql;
using NpgsqlTypes;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Text;


public partial class repo_surveyNoReservedByTah : System.Web.UI.Page
{
    clscommonfun con;
    clsCommonFunction obj;
    StringBuilder sb = new StringBuilder();


    //void Page_PreInit(object sender, EventArgs e)
    //{
    //    if (!Page.IsPostBack)
    //    {

    //        if ((string)Session["user_type"] == "C")
    //        {
    //            if (this.Page.Master.ToString() != "ASP.circlemaster_master")
    //                this.Page.MasterPageFile = "~/circlemaster.master";
    //        }

    //        else if (Convert.ToString(Session["user_type"]) == "T")
    //        {
    //            if (this.Page.Master.ToString() != "ASP.InnerMaster")
    //                this.MasterPageFile = "~/InnerMaster.master";
    //        }
    //    }
    //}
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        obj = new clsCommonFunction((clsUser)Session["User"]);
        con = new clscommonfun((clsUser)Session["User"]);
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                if (Convert.ToString(Session["ccode"]) != string.Empty)
                {
                    htmlcall(sender, e);
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('गाव निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }


            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }


    }

    protected void htmlcall(object sender, EventArgs e)
    {
        try { 
        sb.Append("  <head>");
        sb.Append("<style type='text/css'>");
        sb.Append(".clsbody");
        sb.Append("{");
        sb.Append("font-family: 'Sakal Marathi';");
        sb.Append("}");
        sb.Append(" </style>");
        sb.Append("<meta http-equiv='content-type' content='text/html; charset=utf-8' />");
        sb.Append("  </head>");

        sb.Append("<body class='dontprint'>");
        sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%' >");

        sb.Append("<thead>");
        sb.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;गावातील चालू फेरफार क्रमांकापेक्षा कायम केलेल्या मोठ्या फेरफार क्रमांकांची यादी</b></td><br /> </font></tr>");
        sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");

        sb.Append("<td width='33%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal' ><b>&nbsp;गाव :- &nbsp;</b>" + Convert.ToString(Session["villagename"]) + "</font></td>");
        sb.Append("<td width='33%' valign='top'>");
        sb.Append("<p align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;तालुका :- </b> &nbsp;" + Convert.ToString(Session["DistrictName"]) + "</font></td>");
        sb.Append("<td width='34%' valign='top'>");
        sb.Append("<p align='center'><font size='2' face='Sakal Marathi Normal'><b>जिल्हा :- </b> &nbsp;" + Convert.ToString(Session["TalukaName"]) + "</font></td>"); //TalukaName
        sb.Append("<br/>");
        sb.Append("</tr>");
        sb.Append("</table>");
        sb.Append("</thead>");
        sb.Append("<tbody>");
        string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') AS pins";

        DataTable dt = obj.funReturnDataTable(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".tbl_confirmedhighermutno", "distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey_no, big_mut_no, mut_no,section_name,circle_sevarthid,  to_char(certify_date::date,'dd/MM/yyyy')as certify_date, " + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "'", "mut_no,big_mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");

        if (dt != null && dt.Rows.Count > 0)
        {

            sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
            sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
            sb.Append("<td width='5%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;&nbsp;अनुक्रमांक</b> </font></td>");
            sb.Append("<td width='20%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp; फेरफार क्रमांक </b> </font></td>");
            sb.Append("<td width='20%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;मोठे फेरफार क्रमांक </b> </font></td>");
            sb.Append("<td width='30%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp; सर्व्हे क्रमांक</b> </font></td>");
            sb.Append("<td width='20%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;७/१२ वरील खालील भागांमध्ये </b> </font></td>");
            sb.Append("<td width='5%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp; दिनांक </b> </font></td>");
           
            sb.Append("</tr>");
            sb.Append("<br/>");


            for (int i = 0; i < dt.Rows.Count;i++)
            {

                int id = i + 1;
                sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
                sb.Append("<td width='5%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + id + "</font></td>");
                sb.Append("<td width='20%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["mut_no"] + "</font></td>");
                sb.Append("<td width='20%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["big_mut_no"] + "</font></td>");
                sb.Append("<td width='30%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["pins"] + "</font></td>");
                sb.Append("<td width='20%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["section_name"] + "</font></td>");
                sb.Append("<td width='5%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["certify_date"] + "</font></td>");

                sb.Append("</tr>");
            }
            sb.Append("<br/>");

          //  sb.Append("</tbody>");
            sb.Append("</table>");
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('गावातील चालू फेरफार क्रमांकापेक्षा कायम केलेल्या मोठ्या फेरफार क्रमांकांची माहिती उपलब्ध नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }


       lblreport.Text = sb.ToString();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }


}