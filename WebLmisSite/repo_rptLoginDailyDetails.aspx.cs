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

public partial class rptLoginDailyDetails : System.Web.UI.Page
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
            page_name = " rptLoginDailyDetails";

            dsPins = objedit.funReturnDataSet("select distinct d.district_name,d.taluka_name,d.user_id,to_char(d.login_time,'dd/MM/yyyy HH24:MI:SS') as login_time,to_char(d.logout_time,'dd/MM/yyyy HH24:MI:SS') as logout_time,d.app_name,b.fullname,m.marathi_desg_name,b.desg from rcis_uni.login_details d,rcis_uni.fpusers1 b,rcis_uni.m_desg m where distcode='" + Session["DistCode"] + "' and b.taluka_code='" + Session["TalukaCode"] + "'  and b.servarthid=d.user_id and m.desg=b.desg and  d.login_time:: date = current_date order by d.taluka_name, b.desg,d.user_id,login_time");
           // dsPins = objedit.funReturnDataSet("select  distinct b.servarthid ,c.taluka_name,b.fullname,b.desg,m.marathi_desg_name from rcis_uni.fpusers1 b,rcis_uni.m_desg m  , rcis_uni.m_taluka_census c where b.user_status='L' and b.district_code='" + Session["DistCode"] + "' and b.taluka_code='" + Session["TalukaCode"] + "' and b.desg=m.desg and servarthid in (select distinct user_id  from rcis_uni.login_details where login_time :: date =  current_date and distcode='" + Session["DistCode"] + "' and b.taluka_code='" + Session["TalukaCode"] + "'  ) and b.district_code = c.district_code and b.taluka_code = c.taluka_code order by c.taluka_name, b.desg");
           
            sb.Append("<body>");

            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' >");
            sb.Append("<thead>");
            sb.Append("<tr>");
            sb.Append("<td width='100%' valign='top' align='center'><font size='5' face='Sakal Marathi  ' color= purple><b>दैनंदिन हजेरी पत्रक</b></font></td>");
            sb.Append("</tr>");
            sb.Append("</thead>");
            sb.Append("</table>");
            sb.Append("</br >");




            sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'  >");
            sb.Append("<tr width='100%' >");
           // sb.Append("<td width='20%' align='left'> <font size='3' face='Sakal Marathi' >&nbsp;<b>गाव :-  </b>" + Session["villagename"] + "</font></td>");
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
            sb.Append("<td width='10%'><font size='3' face='Sakal Marathi  ' > <b>अनु. क्रं.</b></font> </td >");
            sb.Append("<td width='15%' align='left'> <font size='3' face='Sakal Marathi  '> &nbsp;<b> सेवार्थआयडी </b></font></td>");
            sb.Append("<td width='15%' align='left'> <font size='3' face='Sakal Marathi  '> &nbsp;<b> वापरकर्त्याचे नाव </b></font></td>");
            sb.Append("<td width='15%' align='left'> <font size='3' face='Sakal Marathi  '> &nbsp;<b> पदनाम  </b></font></td>");
            sb.Append("<td width='15%' align='left'> <font size='3' face='Sakal Marathi  '> &nbsp;<b> आज्ञावलीचे नाव  </b></font></td>");
            sb.Append("<td width='15%' align='left'> <font size='3' face='Sakal Marathi  '> &nbsp;<b> लॉगिन इन टाईम   </b></font></td>");
            sb.Append("<td width='15%' align='left'> <font size='3' face='Sakal Marathi  '> &nbsp;<b> लॉगिन आऊट टाईम  </b></font></td>");
            sb.Append("</tr >");

            if (dsPins.Tables[0].Rows.Count > 0)
            {
                Session["user_id"] = string.Empty;
                string logintime = string.Empty;
                string logouttime = string.Empty;
                foreach (DataRow dr in dsPins.Tables[0].Rows)
                {
                    sb.Append("<tr width='100%'  >");
                  
                    if (Convert.ToString(Session["user_id"])=="")
                    {
                        Session["user_id"] = Convert.ToString(dr["user_id"]);
                        foreach (DataRow dr1 in dsPins.Tables[0].Select("user_id='" + Convert.ToString(Session["user_id"]) + "'"))
                        {
                            logintime += Convert.ToString(dr1["login_time"]) + "\n";
                            if (Convert.ToString(dr1["login_time"])==string.Empty)
                            {
                                logouttime += "No  Data  Found" + "<br/>";
                            }
                            else
                            {
                                logouttime += Convert.ToString(dr1["logout_time"]) +  "<br/>";
                            }
                           
                        }
                            sb.Append("<td width='10%' ><font size='3' face='Sakal Marathi  ' >&nbsp;" + i + "</font></td>");
                            sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                            sb.Append("&nbsp;" + Convert.ToString(dr["user_id"]) + "");
                            sb.Append("</font></td >");
                            sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                            sb.Append("&nbsp;" + Convert.ToString(dr["fullname"]) + "");
                            sb.Append("</font></td >");
                            sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                            sb.Append("&nbsp;" + Convert.ToString(dr["marathi_desg_name"]) + "");
                            sb.Append("</font></td >");
                            sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                            sb.Append("&nbsp;" + Convert.ToString(dr["app_name"]) + "");
                            sb.Append("</font></td >");
                            sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                            sb.Append("&nbsp;" + logintime + "");
                            sb.Append("</font></td >");
                            sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                            sb.Append("&nbsp;" + logouttime + "");
                            sb.Append("</font></td >");

                            i++;
                    }

                    if (Convert.ToString(Session["user_id"]) != Convert.ToString(dr["user_id"]))
                    {
                        logintime = String.Empty;
                        logouttime = String.Empty;
                        foreach (DataRow dr1 in dsPins.Tables[0].Select("user_id='" + Convert.ToString(dr["user_id"]) + "'"))
                        {
                            logintime += Convert.ToString(dr1["login_time"]) + "\n";
                            if (Convert.ToString(dr1["logout_time"])==string.Empty)
                            {
                                logouttime += "No  Data  Found" + "<br/>";
                            }
                            else
                            {
                               
                                logouttime += Convert.ToString(dr1["logout_time"]) +"<br/>";
                            }
                            
                        }
                        Session["user_id"] = Convert.ToString(dr["user_id"]);

                        sb.Append("<td width='10%' ><font size='3' face='Sakal Marathi  ' >&nbsp;" + i + "</font></td>");
                        sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                        sb.Append("&nbsp;" + Convert.ToString(dr["user_id"]) + "");
                        sb.Append("</font></td >");
                        sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                        sb.Append("&nbsp;" + Convert.ToString(dr["fullname"]) + "");
                        sb.Append("</font></td >");
                        sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                        sb.Append("&nbsp;" + Convert.ToString(dr["marathi_desg_name"]) + "");
                        sb.Append("</font></td >");
                        sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                        sb.Append("&nbsp;" + Convert.ToString(dr["app_name"]) + "");
                        sb.Append("</font></td >");
                        sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                        sb.Append("&nbsp;" + logintime + "");
                        sb.Append("</font></td >");
                        sb.Append("<td width='15%'  align='left' > <font size='3' face='Sakal Marathi  ' >");
                        sb.Append("&nbsp;" + logouttime + "");
                        sb.Append("</font></td >");

                       
                     
                        i++;
                    }
                    
                }
            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='width: 100%;background-color: #ffff33;text-align: center;'><b>माहिती उपलब्ध नाही .");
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