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


public partial class rptSameNamesDifferentKhataOnSameSurvey28A : System.Web.UI.Page
{
    clscommonfunedit objedit ;
     DataSet dsPins = new DataSet();
     clscommonfun objcls;
    StringBuilder sb = new StringBuilder();
    clscommonfunedit objclscommfunedit ;
   
    int i = 1;
    string fullname = string.Empty;
    int count = 0;

    protected void page_Init(object sender, EventArgs e)
    {

        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objedit = new clscommonfunedit((clsUser)Session["User"]);
        dsPins = new DataSet();
        objcls = new clscommonfun((clsUser)Session["User"]);
        sb = new StringBuilder();
        objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
       
        // objclscommonfun = new clscommonfun((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            dsPins = objedit.funReturnDataSet(Session["DataBaseName"].ToString(), "select names,string_agg(distinct khata_no,', ')as kno,string_agg(distinct survey1,', ') as sno from (select  khata_no,string_agg(distinct replace(replace(replace(replace(fname,' ',''),'	',''),'.',''),'-','')||' '||replace(replace(replace(replace(mname,' ',''),'	',''),'.',''),'-','')||' '||replace(replace(replace(replace(lname,' ',''),'	',''),'.',''),'-','')||' '||replace(replace(replace(replace(topan_name,' ',''),'	',''),'.',''),'-',''), ', ' order by replace(replace(replace(replace(fname,' ',''),'	',''),'.',''),'-','')||' '||replace(replace(replace(replace(mname,' ',''),'	',''),'.',''),'-','')||' '||replace(replace(replace(replace(lname,' ',''),'	',''),'.',''),'-','')||' '||replace(replace(replace(replace(topan_name,' ',''),'	',''),'.',''),'-','')) as names,string_agg(distinct rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/'),', ') as survey1 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata   where  ccode='" + (string)Session["ccode"] + "' and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from   " + Convert.ToString(Session["SchemaName"]) + ".form7_khata  where  ccode='" + (string)Session["ccode"] + "'   and khata_no='500001' ) and (ccode,khata_no) not in (select ccode,khata_no from   " + Convert.ToString(Session["SchemaName"]) + ".form7_khata  where  ccode='" + (string)Session["ccode"] + "'   and marked='Y' ) group by  khata_no ) as a group by names having count(*)>1");

            sb.Append("<body>");                      

            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

            #region [----tr start---]
            sb.Append("<tr>");
            sb.Append("<td width='33%' valign='top'><font size='2' face='Sakal Marathi'></font></td>");
            sb.Append("<td width='33%' valign='top'>");
            sb.Append("<p align='center'><font size='2' face='Sakal Marathi'><b></b></font></td>");
            sb.Append("<td width='34%' valign='top'>");
            sb.Append("<p align='right'><font size='2' face='Sakal Marathi'>अहवाल दिनांक: " + DateTime.Now.ToShortDateString() + "</font></td>");
            sb.Append("</tr>");
            #endregion

            #region [---------tr start---------]
            sb.Append("<tr>");
            sb.Append("<td width='100%' valign='top' colspan='3'>");
            sb.Append("<p align='center'><font size='2' face='Sakal Marathi'><b>अहवाल क्र. २८अ <br>");
            sb.Append("</tr>");
            #endregion

            #region [----tr start---]
            sb.Append("<tr>");
            sb.Append("<td width='100%' valign='top' colspan='3'>");
            sb.Append("<p align='center'><font size='2' face='Sakal Marathi'><b> समान नावांची एकापेक्षा जास्त असलेली खाती <br>");
            sb.Append("</tr>");
            #endregion

            #region [----tr start---]
            sb.Append("<tr>");
            sb.Append("<td width='33%' valign='top'><font size='2' face='Sakal Marathi'>गाव: ");
            sb.Append(Session["villagename"].ToString() + "</font></td>");
            sb.Append("<td width='33%' valign='top'>");
            sb.Append("<p align='center'><font size='2' face='Sakal Marathi'>तालुका: ");
            sb.Append(Session["TalukaName"].ToString() + "</font></td>");
            sb.Append("<td width='34%' valign='top'>");
            sb.Append("<p align='center'><font size='2' face='Sakal Marathi'>जिल्हा: ");
            sb.Append(Session["DistrictName"].ToString() + "</font></td>");
            sb.Append("</tr>");
            #endregion

           

            #region [----tr start---]
            sb.Append("<tr>");
            sb.Append("<td width='100%' valign='top' colspan='3'>");
            sb.Append("</td>");
            sb.Append("</tr>");
            #endregion

            
            sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'  >");
            sb.Append("<tr width='100%' >");
        
            sb.Append("<tr width='100%'  >");
            sb.Append("<td width='10%'><font size='2' face='Sakal Marathi  ' > <b>अनु. क्रं.</b></font> </td >");
            sb.Append("<td width='35%' align='left'> <font size='2' face='Sakal Marathi  '> &nbsp;<b> खातेदाराचे नाव / नावे</b></font></td>");
            sb.Append("<td width='25%' align='left'> <font size='2' face='Sakal Marathi  '> &nbsp;<b> खाता क्रमांक </b></font></td>");
            sb.Append("<td width='30%' align='left'> <font size='2' face='Sakal Marathi  '> &nbsp;<b> गट / सर्वे क्रमांक </b></font></td>");

            sb.Append("</tr >");

            if (dsPins.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsPins.Tables[0].Rows)
                {
                    sb.Append("<tr width='100%'  >");
                    sb.Append("<td width='10%' ><font size='2' face='Sakal Marathi  ' >&nbsp;" + i + "</font></td>");
                    sb.Append("<td width='35%'  align='left' > <font size='2' face='Sakal Marathi  ' >");
                    sb.Append("&nbsp;" + Convert.ToString(dr["names"]) + "");
                    sb.Append("</font></td >");
                    sb.Append("<td width='25%'  align='left' > <font size='2' face='Sakal Marathi  ' >");
                    sb.Append("&nbsp;" + Convert.ToString(dr["kno"]) + "");
                    sb.Append("</font></td >");
                    sb.Append("<td width='30%'  align='left' > <font size='2' face='Sakal Marathi  ' >");
                    sb.Append("&nbsp;" + Convert.ToString(dr["sno"]) + "");
                    sb.Append("</font></td >");
                    sb.Append("</font></td >");

                    i++;
                }

            }
            else
            {
                sb.Append("<tr>");
                sb.Append("<td colspan='5' style='width: 100%;background-color: #ffff33;text-align: center;'><b>माहिती उपलब्ध नाही .");
                sb.Append("</tr>");
            }
            sb.Append("</tr >");
            sb.Append("</table>");

            sb.Append("</body>");
            Response.Write(sb.ToString());
            sb.Append("<table>");
            Response.Write("</br>");
            Response.Write("<tr>");
            Response.Write("<td> <font face='Sakal Marathi'>  </b>.</font>");
            Response.Write("</td>");
            Response.Write("</tr>");

            sb.Append("</table>");
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }
}