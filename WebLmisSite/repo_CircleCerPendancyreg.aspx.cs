
using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Data;
using System.IO;
using System.Data.Common;
using ClassLibrary1;
using Npgsql;
using NIC.WebLMISLibrary;
using System.Net;
using System.Text;
using System.Web.UI.WebControls;

public partial class repo_CircleCerPendancyreg : System.Web.UI.Page
{

    clsInputEntry objclsInputEntry;
    clscommonfunedit objclscommonfunedit;
    clscommonfun objclsCommFun;
    NIC.WebLMISLibrary.clsCommonFunction objclsCommFunction;
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclsCommFunction = new clsCommonFunction((clsUser)Session["User"]);

        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Convert.ToString(Session["ccode"]) != string.Empty)
                {
                    lblCircleCerPendancy.Text = getTenure1WithSubTenure();
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया, कामाची सुरुवात करण्यापूर्वी गावाची निवड करा.');</script>";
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
        }
    }

    public string getTenure1WithSubTenure()
    {
        int CurrentMonth = Convert.ToInt32(DateTime.Now.ToString("MM"));
        int CurrentYear = Convert.ToInt32(DateTime.Now.Year.ToString());
        StringBuilder sb = new StringBuilder();
        DateTime dt = new DateTime(2000, CurrentMonth, 1);
        string sMonthName = dt.ToString("MMMM", CultureInfo.CreateSpecificCulture("mr"));
        DataSet dsCircleCerPendancy = new DataSet();
        sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr>");
        sb.Append("<td style='width: 50%; text-align: right; height: 83px;'  colspan='8'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>अहवाल&nbsp;दिनांक&nbsp;:&nbsp;" + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></span></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'> मं.अ. प्रमाणीकरण Pendancy Periodwise अहवाल-नोंदणीकृत नोंदी </span></strong></td>");
        sb.Append("</tr>");
        sb.Append("<hr/>");
        sb.Append("<tr>");


        sb.Append("<td style='width:33%; height: 29px;text-align: left;'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>गाव  : " + Convert.ToString(Session["villagename"]) + "</strong></span></td>");

        sb.Append("<td style='width:33%; height: 29px;text-align: centre;'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>तालुका : " + Convert.ToString(Session["TalukaName"]) + "</strong></span></td>");

        sb.Append("<td style='width:33%; height: 29px;text-align: right;'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>जिल्हा : " + Convert.ToString(Session["DistrictName"]) + "</strong></span></td>");
        sb.Append("</tr>");

        sb.Append("</table>");
        sb.Append("<table id='a' border='1' cellpading='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
        sb.Append("<thead>");
        sb.Append("<tr>");
        sb.Append("<td   style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;अ.क्र.</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 10%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;फेरफार क्रमांक</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 35%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;फेरफाराचा प्रकार</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;फेरफाराचा दिनांक</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;नोटीसा काढलेचा दिनांक </B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 30%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;प्रमाणीकरणाचा प्रलंबित कालावधी  </B>");
        sb.Append("</td>");

        sb.Append("</tr>");
        sb.Append("</thead>");
        sb.Append("<tbody>");

        // dsCircleCerPendancy = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select  distinct  rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as survey_no,a.tenure_code,a.tenure_sub_code,tenure_name,tenure_sub_name from " + Convert.ToString(Session["SchemaName"]) + ".form7 a," + Convert.ToString(Session["SchemaName"]) + ".m_tenure b," + Convert.ToString(Session["SchemaName"]) + ".m_tenure_sub c where a.tenure_code=b.tenure_code and  a.tenure_code=c.tenure_code and   b.tenure_code=c.tenure_code  and a.tenure_sub_code=c.tenure_sub_code  and  ccode='" + Convert.ToString(Session["ccode"]) + "'  and  a.tenure_code=1 and a.tenure_sub_code<>0 and tenure_sub_name<>'' order by a.tenure_code ");
        //dsCircleCerPendancy = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "(select distinct village_name,ccode,	mut_no,mut_type,mut_name,mut_date,notice_issue_date,case when days>180 then '६  महिने ' else case when (days<=180 and days>150) then '५ -६  महिने'  else case when (days<=150 and days>120) then '४ -५  महिने' else case when (days<=120 and days>90) then '३- ४ महिने' else case when (days<=90 and days>60) then '२-३ महिने'  else case when (days<=60 and days>30) then '१-२ महिने' else case when (days<=30 and days>15) then '१५ -३० दिवस' else case when (days<=15 and days>7) then '७-१५ दिवस' else ' १-७ दिवस' end end end end end end end end as pendency from (select distinct  village_name,a.ccode, a.mut_no,a.mut_type,a.mut_name,a.mut_date,a.notice_issue_date,abs( current_date-a.notice_issue_date) as days from " + Convert.ToString(Session["SchemaName"]) + ".mutregister a ," + Convert.ToString(Session["SchemaName"]) + ".m_village_census  b where a.ccode='" + Convert.ToString(Session["ccode"]) + "' and    a.mut_no > pending_mut_no_cnt and a.ccode=b.ccode  and a.mut_type not in('100','101') and (a.ccode,a.mut_no) not in (select censuscode,mutationno from " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry where mutationno is not null) and mut_status_code =1  and  (abs( current_date-notice_issue_date)>15 or mut_type in (6,9,19,51,53,57,58,60,63,64,102,103,108,109,110,111,112,113,114,118,119))  group by village_name,a.ccode, a.mut_no,a.mut_type,a.mut_name,a.mut_date,a.notice_issue_date) tmp)order by village_name,mut_no; ");
        dsCircleCerPendancy = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "(select village_name,	ccode,	mut_no,mut_type,mut_name,mut_date,notice_issue_date,case when days>180 then '६ महिने वरील' else case when (days<=180 and days>150) then '५ -६  महिने'  else case when (days<=150 and days>120) then '४ -५  महिने' else case when (days<=120 and days>90) then '३- ४ महिने' else case when (days<=90 and days>60) then '२-३ महिने'  else case when (days<=60 and days>30) then '१-२ महिने' else case when (days<=30 and days>15) then '१५ -३० दिवस' else case when (days<=15 and days>7) then '७-१५ दिवस' else ' १-७ दिवस' end end end end end end end end as pendency from (select distinct  village_name,c.ccode, c.mut_no,c.mut_type,mut_name,mut_date,notice_issue_date,abs( current_date-c.notice_issue_date)-15 as days from " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry a ," + Convert.ToString(Session["SchemaName"]) + ".m_village_census b ," + Convert.ToString(Session["SchemaName"]) + ".mutregister c where a.censuscode='" + Convert.ToString(Session["ccode"]) + "' and  mutationno is not null  and a.censuscode=b.ccode  and a.censuscode=c.ccode  and a.mutationno=c.mut_no and  (abs( current_date-c.notice_issue_date)>15) and mut_status_code =1 and  c.mut_no > pending_mut_no_cnt   group by  village_name,c.ccode, c.mut_no,c.mut_type,c.mut_name,mut_date,notice_issue_date,c.notice_issue_date) tmp) order by village_name,mut_no;");

        if (dsCircleCerPendancy.Tables[0].Rows.Count > 0)
        {

            int sr = 1;

            foreach (DataRow dr in dsCircleCerPendancy.Tables[0].Rows)
            {
                sb.Append("<tr>");
                sb.Append("<td style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sr);
                sb.Append("</td>");

                sb.Append("<td  style='width: 10%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["mut_no"]));
                sb.Append("</td>");
                sb.Append("<td  style='width:35%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["mut_name"]));
                sb.Append("</td>");
                string mut_date = string.Empty;
               
                if (Convert.ToString(dr["mut_date"]) != "")
                {
                    mut_date = Convert.ToDateTime(dr["mut_date"]).ToString("dd/MM/yyyy"); ;
                }
                else
                {
                    mut_date = "-";
                }
                string notice_issue_date = string.Empty;
                
                if (Convert.ToString(dr["notice_issue_date"]) != "")
                {
                    notice_issue_date = Convert.ToDateTime(dr["notice_issue_date"]).ToString("dd/MM/yyyy"); ;
                }
                else
                {
                    notice_issue_date = "-";
                }
                 sb.Append("<td  style='width: 15%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + mut_date);
                sb.Append("</td>");
                sb.Append("<td  style='width:15%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + notice_issue_date);
                sb.Append("</td>");
                sb.Append("<td  style='width:30%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["pendency"]));
                sb.Append("</td>");
                sr++;

            }

            sb.Append("</tbody>");
            sb.Append("</table>");

        }
        else
        {
            sb.Append("<tr>");
            sb.Append("<td colspan ='11' style='height: 29px;font-family: Sakal Marathi;width: 90%;'><center>  माहिती उपलब्ध नाही. </center> ");
            sb.Append("</td>");
            sb.Append("</tr>");
        }
        sb.Append("</tbody>");
        sb.Append("</table>");

        return sb.ToString();
    }
}