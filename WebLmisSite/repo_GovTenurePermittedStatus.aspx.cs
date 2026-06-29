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
            sb.Append("<tr width='100%' valign='top' align='center'><td><font size='3' face='Sakal Marathi Normal'><b>&nbsp;भूधारणा सरकार असलेल्या सर्व्हे क्रमांकावर फेरफार घेण्यासाठी तहसीलदारांनी परवानगी दिलेल्या सर्व्हे क्रमांकांची यादी व स्थिती</b></td><br /> </font></tr>");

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

            DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], "select distinct order_no, rtrim(pin||'/'||pin1||'/'|| pin2||'/'|| pin3||'/'|| pin4||'/'|| pin5||'/'|| pin6||'/'|| pin7||'/'|| pin8,'/') as surevy , mut_no FROM " + Convert.ToString(Session["SchemaName"]) + ".tbl_tah_permission  where ccode='" + Convert.ToString(Session["ccode"]) + "' and  approval_flag = true and certify_status=false order by order_no ");

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {


                DataTable dt = ds.Tables[0];

                if (dt != null && dt.Rows.Count > 0)
                {

                    sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
                    sb.Append("<td width='5%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;&nbsp;अनुक्रमांक</b> </font></td>");               
                    sb.Append("<td width='25%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;आदेश क्रमांक</b> </font></td>");
                    sb.Append("<td width='45%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;सर्व्हे क्रमांक</b></font></td>");
                    sb.Append("<td width='25%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;फेरफार क्रमांक</b> </font></td>");
                   
                    sb.Append("</tr>");
                    sb.Append("<br/>");


                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        int id = i + 1;
                        sb.Append("<tr width='100%' valign='top' align='left'><font size='2' > </font>");
                        sb.Append("<td width='5%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + id + "</font></td>");
                        sb.Append("<td width='25%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["order_no"] + "</font></td>");
                        sb.Append("<td width='45%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["surevy"] + "</font></td>");
                        if (Convert.ToInt32(dt.Rows[i]["mut_no"]) == 0)
                        {
                            sb.Append("<td width='25%' valign='top' align='left'><font size='2' ><b> &nbsp; फेरफार क्रमांक तयार केलेला नाही.</font></td>");
                        }
                        else
                        {
                            sb.Append("<td width='25%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dt.Rows[i]["mut_no"] + "</font></td>");
                        }
                     

                        sb.Append("</tr>");
                    }
                    sb.Append("<br/>");

                    //  sb.Append("</tbody>");

                   

                    sb.Append("</table>");

                    sb.Append("<br/>");

                    sb.Append("<tr width='100%' valign='top' align='Left'><td><font size='3' face='Sakal Marathi Normal'><b>&nbsp;वरील सर्व्हे क्रमांकावर फेरफार घेवुन तो मंजुर अथवा नामंजुर झाल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा फेरफार घेण्यासाठी तहसीलदारांच्या परवानगीसाठी युजर क्रियेशन आज्ञावली मध्ये उपलब्ध होइल याची नोंद घ्यावी.</b></td><br /> </font></tr>");

                    sb.Append("<br/>");
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('भूधारणा सरकार असलेल्या सर्व्हे क्रमांकावर फेरफार घेण्यासाठी तहसीलदारांच्या परवानगी असलेल्या सर्व्हे क्रमांकांची माहिती उपलब्ध नाही.');</script>";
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