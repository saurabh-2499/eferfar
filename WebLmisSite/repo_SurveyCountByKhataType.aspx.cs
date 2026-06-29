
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

public partial class rptIncorrectTenure : System.Web.UI.Page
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
                    lblKhataTypeWiseSurveyCount.Text = getKhataTypeWiseSurveyCount();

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

    public string getKhataTypeWiseSurveyCount()
    {
        int CurrentMonth = Convert.ToInt32(DateTime.Now.ToString("MM"));
        int CurrentYear = Convert.ToInt32(DateTime.Now.Year.ToString());
        StringBuilder sb = new StringBuilder();
        DateTime dt = new DateTime(2000, CurrentMonth, 1);
        string sMonthName = dt.ToString("MMMM", CultureInfo.CreateSpecificCulture("mr"));
        DataSet dsSurveyCount = new DataSet();
        DataSet dsKhataCount = new DataSet();
        sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr>");
        sb.Append("<td style='width: 50%; text-align: right; height: 83px;'  colspan='8'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>अहवाल&nbsp;दिनांक&nbsp;:&nbsp;" + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></span></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'> खाता प्रकार निहाय सर्व्हे  क्रमांकांची संख्या </span></strong></td>");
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
        sb.Append("<td style='width: 60%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;खाते प्रकार-संख्या</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 35%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;एकूण सर्व्हे क्रमांक</B>");
        sb.Append("</td>");


        sb.Append("</tr>");
        sb.Append("</thead>");
        sb.Append("<tbody>");

        dsSurveyCount = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select   b.khata_type,khata_description,count(a.pin||a.pin1||a.pin2||a.pin3||a.pin4||a.pin5||a.pin6||a.pin7||a.pin8) as survey_count from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata a,  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail b," + Convert.ToString(Session["SchemaName"]) + ".m_khata_type c WHERE a.khata_no<>'500001' and a.ccode=b.ccode and a.khata_no=b.khata_no and b.khata_type=c.khata_type and a.ccode='" + Session["ccode"].ToString().Trim() + "'  group by b.khata_type,khata_description order by b.khata_type");
        dsKhataCount = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select   b.khata_type,khata_description, count(khata_no) as khata_no_count from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail b," + Convert.ToString(Session["SchemaName"]) + ".m_khata_type c WHERE   b.khata_type=c.khata_type and b.ccode='" + Session["ccode"].ToString().Trim() + "'  group by b.khata_type,khata_description order by b.khata_type");

        if (dsSurveyCount.Tables[0].Rows.Count > 0)
        {

            int sr = 1;

            
                DataSet ds = new DataSet();

                DataTable dt1 = new DataTable();
                dt1.Columns.Add(new DataColumn("khata_type", typeof(string)));
                dt1.Columns.Add(new DataColumn("khata_description", typeof(string)));
                dt1.Columns.Add(new DataColumn("khata_no_count", typeof(int)));
                dt1.Columns.Add(new DataColumn("survey_count", typeof(int)));
                foreach (DataRow dr in dsSurveyCount.Tables[0].Rows)
                {
                foreach (DataRow dr1 in dsKhataCount.Tables[0].Select("khata_type='" + dr["khata_type"] + "'"))
                {
                    
                   
                   DataRow drow = dt1.NewRow();
                    drow["khata_type"] = dr["khata_type"].ToString().Trim();
                    drow["khata_description"] = dr["khata_description"].ToString().Trim();
                    drow["khata_no_count"] = Convert.ToInt32(dr1["khata_no_count"]);
                    drow["survey_count"] = Convert.ToInt32(dr["survey_count"]);
                    
                   dt1.Rows.Add(drow);
                   dt1.AcceptChanges();
                   
                }
              
                }
                ds.Tables.Add(dt1);
                  
            foreach (DataRow drow in ds.Tables[0].Rows)
            {

                sb.Append("<tr>");
                sb.Append("<td style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sr);
                sb.Append("</td>");

                sb.Append("<td  style='width: 60%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(drow["khata_description"]) + " ( " + Convert.ToString(drow["khata_no_count"]) + " )");
                sb.Append("</td>");

                sb.Append("<td  style='width:35%; height: 30px;font-family: Times New Roman;text-align: center;'>&nbsp;" + Convert.ToString(drow["survey_count"]));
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