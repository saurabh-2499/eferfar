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
        try
        {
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
            sb.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;१०० किंवा १०० पेक्षा जास्त खातेदार असलेल्या सर्व्हे क्रमांकांची यादी</b></td><br /> </font></tr>");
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

            //   DataTable dt = obj.funReturnDataTable(Session["DataBaseName"].ToString(), "rcis_uni.tbl_155", "distinct survey,tahsildar_remark,to_char(approve_date::date,'dd/MM/yyyy')as approve_date ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type=999 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155 where ccode='" + Convert.ToString(Session["ccode"]) + "')", "approve_date,survey");

            //DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], " select * from (SELECT village_name, f.ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,rtrim(pin||'/'|| pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/')  as survey   ,count(*) as cnt FROM " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f , " + Convert.ToString(Session["SchemaName"]) + ".m_village_census m where f.ccode=m.ccode group by village_name,f.ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ) tmp where cnt>=100 order by cnt desc ");

            //DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], " select * from (SELECT  f.ccode,rtrim(pin||'/'|| pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/')  as survey   ,count(*) as cnt FROM " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f  where ccode='" + Convert.ToString(Session["ccode"]) + "'  group by f.ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ) tmp where cnt>=100 order by cnt desc ");

            DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], " select * from (SELECT  f.ccode,rtrim(f.pin||'/'|| f.pin1||'/'||f.pin2||'/'||f.pin3||'/'||f.pin4||'/'||f.pin5||'/'||f.pin6||'/'||f.pin7||'/'||f.pin8,'/')  as survey   ,count(*) as cnt ,sum(total_area_h)  area ,sum(potkharaba) as potkharab , case when khand_no = '2' then 'आर चौ. मी.' else 'हेक्टर आर चौ. मी.' end as unit FROM " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f , " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 where f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.ccode  = f7.ccode and f.pin=f7.pin  and f.pin1=f7.pin1 and f.pin2=f7.pin2 and f.pin3=f7.pin3 and f.pin4=f7.pin4 and f.pin5=f7.pin5 and f.pin6=f7.pin6 and f.pin7=f7.pin7 and f.pin8=f7.pin8 and  f.marked <>'Y'  group by f.ccode, f.pin, f.pin1, f.pin2, f.pin3,f.pin4, f.pin5, f.pin6, f.pin7, f.pin8 ,khand_no ) tmp where cnt>=100 order by cnt desc ");

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {


                DataTable dt = ds.Tables[0];

                if (dt != null && dt.Rows.Count > 0)
                {

                    sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
                    sb.Append("<td width='5%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;&nbsp;अनुक्रमांक</b> </font></td>");
                 ////   sb.Append("<td width='20%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;गाव</b> </font></td>");
                    sb.Append("<td width='35%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;सर्व्हे क्रमांक</b> </font></td>");
                    sb.Append("<td width='15%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;खातेदारांची एकूण संख्या</b></font></td>");
                    sb.Append("<td width='15%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;क्षेत्र</b> </font></td>");
                    sb.Append("<td width='15%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp; पोटखराब क्षेत्र</b></font></td>");
                    sb.Append("<td width='15%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;एकक</b> </font></td>");
                  
                    sb.Append("</tr>");
                    sb.Append("<br/>");


                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        int id = i + 1;
                        sb.Append("<tr width='100%' valign='top' align='left'><font size='2' > </font>");
                        sb.Append("<td width='5%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + id + "</font></td>");
                        //// sb.Append("<td width='20%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["village_name"] + "</font></td>");
                        sb.Append("<td width='35%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["survey"] + "</font></td>");
                        sb.Append("<td width='15%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["cnt"] + "</font></td>");
                        sb.Append("<td width='15%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["area"] + "</font></td>");
                        sb.Append("<td width='15%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["potkharab"] + "</font></td>");
                        sb.Append("<td width='15%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["unit"] + "</font></td>");

                        sb.Append("</tr>");
                    }
                    sb.Append("<br/>");

                    //  sb.Append("</tbody>");
                    sb.Append("</table>");
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('१०० किंवा १०० पेक्षा जास्त खातेदार असलेल्या सर्व्हे क्रमांकांची यादी उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }


                lblreport.Text = sb.ToString();
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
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


    protected void btnExportToExcel_Click(object sender, ImageClickEventArgs e)
    {
        if (lblreport.Text != "")
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=ReportROR_With100andMoreOwners.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            Response.Output.Write(lblreport.Text);
            Response.Flush();
            Response.End();
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('Please generate report and then try again..');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}