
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

public partial class repo_potkharaba_area_not_match : System.Web.UI.Page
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
                   
                    lblPotkharaAreaNotMatched.Text = getPotkharaAreaNotMatched();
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

    public string getPotkharaAreaNotMatched()
    {
        int CurrentMonth = Convert.ToInt32(DateTime.Now.ToString("MM"));
        int CurrentYear = Convert.ToInt32(DateTime.Now.Year.ToString());
        StringBuilder sb = new StringBuilder();
        DateTime dt = new DateTime(2000, CurrentMonth, 1);
        string sMonthName = dt.ToString("MMMM", CultureInfo.CreateSpecificCulture("mr"));
        DataSet ds = new DataSet();
        sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr>");
        sb.Append("<td style='width: 50%; text-align: right; height: 83px;'  colspan='8'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>अहवाल&nbsp;दिनांक&nbsp;:&nbsp;" + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></span></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'>७/१२ वरील पोटखराब क्षेत्र खातेदारां समोर नमूद नसलेल्या सर्व्हे क्रमांकांची यादी </span></strong></td>");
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
        sb.Append("<td   style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;सर्व्हे क्रमांक</B>");
        sb.Append("</td>");
        sb.Append("<td colspan='2' style='width: 30%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp; सातबारावरील क्षेत्र</B>");
        sb.Append("</td>");
        sb.Append("<td  colspan='2' style='width: 30%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;खातेदाराचे क्षेत्र</B>");
        sb.Append("</td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td  style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;</B>"); sb.Append("</td>");
        sb.Append("<td  style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;लागवड योग्य</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp; पोटखराबा</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;लागवड योग्य</B>"); sb.Append("</td>");
        sb.Append("<td  style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp; पोटखराबा</B>"); sb.Append("</td>");
        sb.Append("</tr>");
        sb.Append("</thead>");
        sb.Append("<tbody>");
        ds = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "(select f7_total_area_h,f7a_total_area_h,f7_total_potkharaba,f7a_potkharaba ,survey from (select a.ccode,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,replace (string_agg(distinct rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END) ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END) ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') ,'$$ ') ,'$$',' ,') as  survey,sum(a.total_area_h) as f7_total_area_h,sum(a.potkharaba) as f7_total_potkharaba,sum(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h) as f7a_total_area_h ,sum(potkharaba_a_h+potkharaba_b_h) as f7a_potkharaba from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata a , " + Convert.ToString(Session["SchemaName"]) + ".form7_area b where a.ccode=b.ccode and a.pin=b.pin and a.pin1 =b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and na_area_h=0.0000 and a.ccode='" + Session["ccode"].ToString().Trim() + "' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Session["ccode"].ToString().Trim() + "' and khata_no='500001')   group by a.ccode,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) a where f7_total_area_h=f7a_total_area_h and f7_total_potkharaba<>f7a_potkharaba   order by ccode ) union (select f7_total_area_h,f7a_total_area_h,f7_total_potkharaba,f7a_potkharaba ,survey from (select a.ccode,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,replace (string_agg(distinct rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END) ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END) ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') ,'$$ ') ,'$$',' ,') as  survey,sum(a.total_area_h) as f7_total_area_h,sum(a.potkharaba) as f7_total_potkharaba,sum(na_area_h) as f7a_total_area_h ,sum(potkharaba_a_h+potkharaba_b_h) as f7a_potkharaba from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata a , " + Convert.ToString(Session["SchemaName"]) + ".form7_area b where a.ccode=b.ccode and a.pin=b.pin and a.pin1 =b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and na_area_h<>0.0000 and a.ccode='" + Session["ccode"].ToString().Trim() + "'  and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Session["ccode"].ToString().Trim() + "' and khata_no='500001')   group by a.ccode,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) a where f7_total_area_h=f7a_total_area_h and f7_total_potkharaba<>f7a_potkharaba   order by ccode) ");


        if (ds.Tables[0].Rows.Count > 0)
        {

            int sr = 1;

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                sb.Append("<tr>");
                sb.Append("<td style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sr);
                sb.Append("</td>");

                sb.Append("<td  style='width: 15%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["survey"]));
                sb.Append("</td>");
                sb.Append("<td  style='width:15%; height: 30px;font-family: Times New Roman;text-align: center;'>&nbsp;" + Convert.ToString(dr["f7a_total_area_h"]));
                sb.Append("</td>");

                sb.Append("<td  style='width:15%; height: 30px;font-family: Times New Roman;text-align: center;'>&nbsp;" + Convert.ToString(dr["f7a_potkharaba"]));
                sb.Append("</td>");
                sb.Append("<td  style='width:15%; height: 30px;font-family: Times New Roman;text-align: center;'>&nbsp;" + Convert.ToString(dr["f7_total_area_h"]));
                sb.Append("</td>");

                sb.Append("<td  style='width:15%; height: 30px;font-family: Times New Roman;text-align: center;'>&nbsp;" + Convert.ToString(dr["f7_total_potkharaba"]));
                sb.Append("</td>");
              
                sb.Append("</tr>");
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