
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

public partial class pg_circlesherablankmutno : System.Web.UI.Page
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
                string str = this.funCircleRemark_and_Deal_Blank_mutno(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["DistrictName"]), Convert.ToString(Session["TalukaName"]), Convert.ToString(Session["villagename"]));
                lblhtmlstring.Text = str.ToString();
              //  Response.Write(objedit.FunGetReportDataForDSPStatus_DSD(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), string.Empty, Convert.ToString(Session["DistrictName"]), Convert.ToString(Session["TalukaName"])));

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


    public string funCircleRemark_and_Deal_Blank_mutno(string _database, string _schema, string _ccode, string _district_name, string _taluka_name, string _village_name)
    {
        DataSet ds_circle_remark_blank = new DataSet();
        DataSet ds_mut_deal_blank = new DataSet();
        ds_circle_remark_blank = objclscommonfunedit.funReturnDataSet(_database, "select distinct a.ccode,string_agg(a.mut_no::text, ', ') as mut_no from   " + _schema + ".mutregister a," + _schema + ".m_village_census  b  where a.ccode='" + _ccode + "' and  a.ccode=b.ccode and    a.mut_no > b.pending_mut_no_cnt and (circle_remark='' or  circle_remark is null) and a.mut_status_code <> 1 and mut_type not in (100,101)  group by a.ccode  ;");
        ds_mut_deal_blank = objclscommonfunedit.funReturnDataSet(_database, "select  distinct a.ccode,string_agg(a.mut_no::text, ', ') as mut_no from   " + _schema + ".mutregister a," + _schema + ".m_village_census  b ," + _schema + ".mut_deal c where a.ccode='" + _ccode + "' and  a.mut_status_code <> 1  and mut_type not in (100,101,115,117,120) and  a.ccode=b.ccode and a.ccode=c.ccode and b.ccode=c.ccode and a.mut_no=c.mut_no   and    a.mut_no > b.pending_mut_no_cnt and (deal_text='' or deal_text is null) group by a.ccode");


        System.Text.StringBuilder sb = new StringBuilder();

        sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr>");
        sb.Append("<td style='width: 50%; text-align: right; height: 83px;'  colspan='8'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>अहवाल&nbsp;दिनांक&nbsp;:&nbsp;" + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></span></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'> फेरफार तपशील  आणि मंडळ अधिकारी शेरा उपलब्ध नसलेले फेरफार क्रमांक </span></strong></td>");
        sb.Append("</tr>");
        sb.Append("<hr/>");
        sb.Append("<tr>");


        sb.Append("<td style='width:33%; height: 29px;text-align: left;'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>गाव  : " + _village_name + "</strong></span></td>");

        sb.Append("<td style='width:33%; height: 29px;text-align: centre;'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>तालुका : " + _taluka_name + "</strong></span></td>");

        sb.Append("<td style='width:33%; height: 29px;text-align: right;'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>जिल्हा : " + _district_name + "</strong></span></td>");
        sb.Append("</tr>");

        sb.Append("</table>");
        sb.Append("<table id='a' border='1' cellpading='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
        sb.Append("<thead>");
        sb.Append("<tr>");
        sb.Append("<td   style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: left;'><B> &nbsp;अ.क्र.</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 60%;height: 30px;font-family: Sakal Marathi;text-align: left;'><B> &nbsp;फेरफार तपशील  उपलब्ध नसलेले फेरफार क्रमांक</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 35%;height: 30px;font-family: Sakal Marathi;text-align: left;'><B> &nbsp;मंडळ अधिकारी शेरा उपलब्ध नसलेले फेरफार क्रमांक</B>");
        sb.Append("</td>");


        sb.Append("</tr>");
        sb.Append("</thead>");
        sb.Append("<tbody>");

        if (ds_circle_remark_blank.Tables[0].Rows.Count > 0 || ds_mut_deal_blank.Tables[0].Rows.Count > 0)
        {
            int sr = 1;
            sb.Append("<tr>");
            sb.Append("<td style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + sr);
            sb.Append("</td>");
            string circle_remark_blank_mut_no = string.Empty;
              string deal_blank_mut_no =string.Empty;
            if (ds_circle_remark_blank.Tables[0].Rows.Count > 0)
            {
                    circle_remark_blank_mut_no = ds_circle_remark_blank.Tables[0].Rows[0]["mut_no"].ToString();
            }
            else
            {
                circle_remark_blank_mut_no = "-";
            }
            if(ds_mut_deal_blank.Tables[0].Rows.Count > 0)
            {
                deal_blank_mut_no = ds_mut_deal_blank.Tables[0].Rows[0]["mut_no"].ToString();
            }
            else
            {
                 deal_blank_mut_no = "-";
            }
          
            sb.Append("<td  style='width:35%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + deal_blank_mut_no);
            sb.Append("</td>");
            sb.Append("<td  style='width: 60%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + circle_remark_blank_mut_no);
            sb.Append("</td>");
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



        sb.Append("</tbody>");
        sb.Append("</table>");
        return sb.ToString();
    }
       
}