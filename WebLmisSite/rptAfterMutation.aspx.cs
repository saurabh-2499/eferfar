using System;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using ClassLibrary1;
using System.IO;
using System.Net;
using System.Data;
using System.Text;

public partial class rptAfterMutation : System.Web.UI.Page
{
    clscommonfunedit objedit;
    
    string htmlstring=string.Empty;
    StringBuilder sb = new StringBuilder();

    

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
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Convert.ToString(Session["ccode"]) != string.Empty)
                {
                    htmlstring = getData();
                    lblBill.Text = htmlstring.ToString();
                    
                    
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया, कामाची सुरुवात करण्यापूर्वी गावाची निवड करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    Response.Redirect("pgVillageSelection.aspx");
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

    public string getData()
    {
        DataSet ds_dsp_status = new DataSet();
        string dsp_status = string.Empty;
        System.Text.StringBuilder sb = new StringBuilder();
         
        sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr>");
        sb.Append("<td style='width: 50%; height: 83px;'  colspan='4'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>वर्ष: " + DateTime.Now.Year + "</strong> </span>");
        sb.Append("</td>");

        sb.Append("<td style='width: 50%; text-align: center; height: 83px;'  colspan='8'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>अहवाल&nbsp;दिनांक&nbsp;:&nbsp;" + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></span></td>");
        sb.Append("</tr>");
        //
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'>फेरफार पश्चात ७/१२ अभिलेख डिजिटल स्वाक्षांकित करण्यास पात्र  सर्व्हे क्रमांकाचा अहवाल</span></strong></td>");
        sb.Append("</tr>");


        sb.Append("<hr/>");
        sb.Append("<tr>");

        sb.Append("<td style='width: 33%; height: 29px;'  colspan='4'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>तालुका : " + Convert.ToString(Session["TalukaName"]) + "</strong></span></td>");

        sb.Append("<td style='width: 33%; height: 29px;text-align: center;' colspan='4'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>जिल्हा : " + Convert.ToString(Session["DistrictName"]) + "</strong></span></td>");


        sb.Append("<td style='width: 33%; height: 29px;text-align: center;' colspan='4'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>गाव : " + Convert.ToString(Session["villagename"]) + "</strong></span></td>");
        sb.Append("</tr>");
        sb.Append("</table>");

        sb.Append("<table id='a' border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF' >");


        sb.Append("<thead>");
        sb.Append("<tr>");
        sb.Append("<td style='width:5%; height: 10px;'><B> &nbsp;अनु क्रं .</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 15%; height: 30px;'><B> &nbsp;फेरफार क्रमांक </B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 15%; height: 30px;'><B> &nbsp;सर्व्हे क्रमांक</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 15%; height: 30px;'><B> &nbsp;फेरफार प्रकार</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 15%; height: 30px;'><B> &nbsp;फेरफार दिनांक</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 15%; height: 30px;'><B> &nbsp;फेरफार प्रमाणिकरण दिनांक</B>");
      
        sb.Append("</tr>");
        sb.Append("</thead>");
        sb.Append("<tbody>");
        DataSet dsDSPSignSurvey = new DataSet();
        dsDSPSignSurvey = objedit.funReturnAllMutatedUnsignedSurvey_nov2020(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString(), Session["ccode"].ToString());
        if (dsDSPSignSurvey.Tables[0].Rows.Count > 0)
        {
            int sr = 1;
            foreach (DataRow dr in dsDSPSignSurvey.Tables[0].Rows)
            {

                sb.Append("<tr>");
                sb.Append("<td style='width:5%; height: 10px;'>&nbsp;" + sr);
                sb.Append("</td>");

                sb.Append("<td style='width: 15%; height: 30px;'>&nbsp;" + dr["mut_no"]);
                sb.Append("</td>");
                sb.Append("<td style='width: 15%; height: 30px;'>&nbsp;" + dr["survey_number"]);
                sb.Append("</td>");
                sb.Append("<td style='width: 15%; height: 30px;'>&nbsp;" + dr["mut_name"]);
                sb.Append("</td>");
                DateTime mut_date =Convert.ToDateTime(dr["mut_date"]);
                sb.Append("<td style='width: 15%; height: 30px;'>&nbsp;" +mut_date.ToString("yyyy-MM-dd"));
                sb.Append("</td>");
                DateTime cert_date = Convert.ToDateTime(dr["cert_date"]);
                sb.Append("<td style='width: 15%; height: 30px;'>&nbsp;" + cert_date.ToString("yyyy-MM-dd"));
                sb.Append("</td>");
                sb.Append("</tr>");
                sr++;
               
            }

        }
        else
        {
            sb.Append("<tr>");
            sb.Append("<td colspan ='6' style='  height: 29px;'><center> सदर गावामध्ये अशी माहिती उपलब्ध नाही. </center> ");
            sb.Append("</td>");
            sb.Append("</tr>");
        }
        sb.Append("</tbody>");
        sb.Append("</table>");

        return sb.ToString();
    }
}