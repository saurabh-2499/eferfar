using System;
using System.Data;
using System.Data.Common;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using NIC.WebLMISLibrary;

public partial class rptMissingFerfar : System.Web.UI.Page
{
    clscommonfunedit objedit ;
     DataSet dsPins = new DataSet();
     string page_name;
    StringBuilder sb = new StringBuilder();
   
    int i = 1;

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
   
   // static string pincase = " rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')as survey";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Session["Dbname"] = Session["DataBaseName"].ToString();
            Session["Schname"] = Session["SchemaName"].ToString();
            page_name = " rptMissingFerfar";
            int pending_mut_no_cnt;
            DataSet pendingmut_nods = new DataSet();
            pendingmut_nods = objedit.funReturnDataSet(Session["Dbname"].ToString(), "SELECT  pending_mut_no_cnt  from " + Session["Schname"] + ".m_village_census where ccode ='" + Session["ccode"] + "'  ");
            pending_mut_no_cnt =Convert.ToInt32( pendingmut_nods.Tables[0].Rows[0][0]);
           // pending_mut_no_cnt = objedit.funReturnSingleValueInt(Session["Dbname"].ToString(), "m_village_census", "pending_mut_no_cnt", "ccode ='"+Session["ccode"]+"'","''");

            dsPins = objedit.funReturnDataSet(Session["Dbname"].ToString(), "SELECT a.mut_no from generate_series(1, " + pending_mut_no_cnt + ") as a(mut_no), generate_series(1, 1) where mut_no not in (select distinct mut_no from " + Session["Schname"] + ".mutregister   where ccode='" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + "  union   select distinct mut_no from " + Session["Schname"] + ".mut_kharedi where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + "  union select distinct mut_no from " + Session["Schname"] + ".form7 where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + " union select distinct mut_no from " + Session["Schname"] + ".form7_area where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + " union select distinct mut_no from " + Session["Schname"] + ".form7_khata where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + " union select distinct mut_no from " + Session["Schname"] + ".form7_orights where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + " union  select distinct mut_no from " + Session["Schname"] + ".form7_mut_no where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + " union select distinct mutation_no as old_mut_no from " + Session["Schname"] + ".form7_mut_no where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + " union select distinct old_mut_no from " + Session["Schname"] + ".form7 where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + " union select distinct old_mut_no from " + Session["Schname"] + ".form7_area where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + " union select distinct old_mut_no from " + Session["Schname"] + ".form7_khata where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + "  union select distinct old_mut_no from " + Session["Schname"] + ".form7_orights where ccode = '" + Session["ccode"] + "' and  mut_no < " + pending_mut_no_cnt + ")");
           

            sb.Append("<body>");

            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' >");
            sb.Append("<thead>");
            sb.Append("<tr>");
            sb.Append("<td width='100%' valign='top' align='center'><font size='5' face='Sakal Marathi  ' color= purple><b>ओ.डी.यु आज्ञावलीद्वारे  हस्तलिखित फेरफार रजिस्टर नुसार फेरफार  घेण्यासाठी उपलब्ध असलेल्या फेरफार क्रमांकाची यादी </b></font></td>");
            sb.Append("</tr>");
            sb.Append("</thead>");
            sb.Append("</table>");
            sb.Append("</br >");




            sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'  >");
            sb.Append("<tr width='100%' >");
            sb.Append("<td width='20%' align='left'> <font size='3' face='Sakal Marathi' >&nbsp;<b>गाव :-  </b>" + Convert.ToString(Session["villagename"]) + "</font></td>");
            sb.Append("<td width='20%' align='left'> <font size='3' face='Sakal Marathi  '>&nbsp;<b>तालुका :-  </b> " + Convert.ToString(Session["TalukaName"]) + "</font></td>");
            sb.Append("<td width='20%' align='left'> <font size='3' face='Sakal Marathi  '>&nbsp;<b>जिल्हा :-  </b> " + Convert.ToString(Session["DistrictName"]) + "</font></td>");
            sb.Append("<td width='40%' align='left' > <font size='3' face='Sakal Marathi  '>&nbsp;<b>अहवाल दिनांक:- </b> " + System.DateTime.Now.Date.ToString("dd/MM/yyyy") + "</font></td>");
            sb.Append("</tr >");
            
            sb.Append("<tr width='100%' >");
            sb.Append("<td width='100%'   colspan='4' align='left'><center> <font size='4' face='Sakal Marathi  '  >&nbsp;</b></font></center> </td>");
            sb.Append("</tr >");


            sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'  >");
            sb.Append("<tr width='100%' >");
        
            sb.Append("<tr width='100%'  >");
            sb.Append("<td width='30%'><font size='3' face='Sakal Marathi  ' > <b>अनु. क्रं.</b></font> </td >");
            sb.Append("<td width='70%' align='left'> <font size='3' face='Sakal Marathi  '> &nbsp;<b> फेरफार क्रमांक  </b></font></td>");
         
            sb.Append("</tr >");

            if (dsPins!=null && dsPins.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsPins.Tables[0].Rows)
                {
                    sb.Append("<tr width='100%'  >");
                    sb.Append("<td width='30%' ><font size='3' face='Sakal Marathi  ' >&nbsp;" + i + "</font></td>");
                    sb.Append("<td width='70%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                    sb.Append("&nbsp;" + Convert.ToString(dr["mut_no"]) + "");
                    sb.Append("</font></td >");
                 
                
                                      i++;
                }

            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td colspan='3' style='width: 100%;background-color: #ffff33;text-align: center;'><b>माहिती उपलब्ध नाही .");
                sb.Append("</tr>");
            }
            sb.Append("</tr >");
            sb.Append("</table>");
            sb.Append("</table>");
            sb.Append("</body>");
            Response.Write(sb.ToString());
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, page_name, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupscript = "alert('" + Convert.ToString(Session["Error"]) + "')";
        }



    }
}