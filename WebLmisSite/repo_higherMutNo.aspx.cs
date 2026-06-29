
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

using System.Web.UI.HtmlControls;
using System.Text;
public partial class repo_higherMutNoaspx : System.Web.UI.Page
{
    clscommonfun con;
    clsCommonFunction obj;
    StringBuilder sb = new StringBuilder();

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
            sb.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;गावातील चालू फेरफार क्रमांकापेक्षा मोठ्या फेरफार क्रमांकांची यादी</b></td><br /> </font></tr>");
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

             DataSet ds = con.funReturnDataSet((string)Session["DataBaseName"], "select distinct * from (  (select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt +1 as pending_mut_no_cnt ,'' as new_mut_no ,'' as remark,'' as mut_no,'' is_selected from  " + (string)Session["SchemaName"] + ".form7 t ," + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from   " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t  where t.ccode='" + Convert.ToString(Session["ccode"]) + "'   )  order by t.mut_no   )   union  (select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt +1 as pending_mut_no_cnt ,'' as new_mut_no ,'' as remark,'' as mut_no,'' is_selected from  " + (string)Session["SchemaName"] + ".form7_area t ," + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from  " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t  where t.ccode='" + Convert.ToString(Session["ccode"]) + "'   )  order by t.mut_no   )   union  (select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt +1 as pending_mut_no_cnt ,'' as new_mut_no ,'' as remark,'' as mut_no,'' is_selected from  " + (string)Session["SchemaName"] + ".form7_khata t ," + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from   " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t  where t.ccode='" + Convert.ToString(Session["ccode"]) + "'   )  order by t.mut_no   )   union (select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt+1 as pending_mut_no_cnt,'' as new_mut_no ,'' as remark,'' as mut_no ,'' is_selected  from  " + (string)Session["SchemaName"] + ".form7_orights t , " + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from   " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  )  order by t.mut_no  )     union (select  distinct t.mutation_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt+1  as pending_mut_no_cnt,'' as new_mut_no ,'' as remark,'' as mut_no ,'' is_selected from  " + (string)Session["SchemaName"] + ".form7_mut_no t , " + (string)Session["SchemaName"] + ".m_village_census  m where  t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from   " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  )  order by  t.mutation_no   ) ) AS a order by a.big_mut_no");
             if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
             {
                 DataTable dtBigMutNO = ds.Tables[0].DefaultView.ToTable(true, "big_mut_no");
                 DataTable dt_higher_mutNOSurveyNO = new DataTable();

                 dt_higher_mutNOSurveyNO.Columns.Add("HigherMutNO");
                 dt_higher_mutNOSurveyNO.Columns.Add("SurveyNo");



                 if (dtBigMutNO != null && dtBigMutNO.Rows.Count > 0)
                 {
                     for (int i = 0; i < dtBigMutNO.Rows.Count; i++)
                     {
                        //// DataTable dt_SurveyNos = obj.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,'form7' as table_name,'भूधारणा/शेतीचे स्थानिक नाव/सीमा व भूमापन चिन्हे' as section_name, 1 as section," + pincase, "ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + "    union (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,'form7_area' as table_name,'क्षेत्र' as section_name, 2 as section," + pincase + " from " + (string)Session["SchemaName"] + ".form7_area where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + ") union (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,'form7_khata' as table_name,'भोगवटादार' as section_name, 3 as section ," + pincase + " from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + ") union (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,'form7_orights' as table_name,'कुळ/इतर अधिकार' as section_name, 4 as section ," + pincase + " from " + (string)Session["SchemaName"] + ".form7_orights where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + ") union (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,'form7_mut_no' as table_name,'इतर फेरफार क्रमांक' as section_name, 5 as section ," + pincase + " from " + (string)Session["SchemaName"] + ".form7_mut_no where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + ")", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ");
                         DataTable dt_SurveyNos = obj.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 , " + pincase, "ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + "    union (select  distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ," + pincase + " from " + (string)Session["SchemaName"] + ".form7_area where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + ") union (select  distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ," + pincase + " from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + ") union (select  distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ," + pincase + " from " + (string)Session["SchemaName"] + ".form7_orights where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + ") union (select  distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ," + pincase + " from " + (string)Session["SchemaName"] + ".form7_mut_no where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToInt32(dtBigMutNO.Rows[i]["big_mut_no"]) + ")", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");
                         if (dt_SurveyNos != null && dt_SurveyNos.Rows.Count > 0)
                         {
                             DataRow dr = dt_higher_mutNOSurveyNO.NewRow();
                             dr["HigherMutNO"] = dtBigMutNO.Rows[i]["big_mut_no"].ToString();
                             for (int j = 0; j < dt_SurveyNos.Rows.Count; j++)
                             {
                               
                                 dr["SurveyNo"] = dr["SurveyNo"] +  dt_SurveyNos.Rows[j]["pins"].ToString() + ", ";
                               

                             }
                             dr["SurveyNo"] = dr["SurveyNo"].ToString().Trim(' ').Trim(',');
                             dt_higher_mutNOSurveyNO.Rows.Add(dr);
                         }
                     }
                 }



                 if (dt_higher_mutNOSurveyNO != null && dt_higher_mutNOSurveyNO.Rows.Count > 0)
                 {

                     sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                     sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
                     sb.Append("<td width='5%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;&nbsp;अनुक्रमांक</b> </font></td>");
                     sb.Append("<td width='20%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;मोठे फेरफार क्रमांक </b> </font></td>");
                     sb.Append("<td width='75%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp; सर्व्हे क्रमांक</b> </font></td>");

                     sb.Append("</tr>");
                     sb.Append("<br/>");


                     for (int i = 0; i < dt_higher_mutNOSurveyNO.Rows.Count; i++)
                     {

                         int id = i + 1;
                         sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
                         sb.Append("<td width='5%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + id + "</font></td>");
                         sb.Append("<td width='20%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + dt_higher_mutNOSurveyNO.Rows[i]["HigherMutNO"] + "</font></td>");
                         sb.Append("<td width='75%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + dt_higher_mutNOSurveyNO.Rows[i]["SurveyNo"] + "</font></td>");

                         sb.Append("</tr>");
                     }
                     sb.Append("<br/>");

                     //  sb.Append("</tbody>");
                     sb.Append("</table>");
                 }
                 else
                 {
                     string popupScript = "<script language='javascript'>alert('गावातील चालू फेरफार क्रमांकापेक्षा मोठ्या फेरफार क्रमांकांची माहिती उपलब्ध नाही.');</script>";
                     ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                     return;
                 }


                 lblreport.Text = sb.ToString();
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


   







}