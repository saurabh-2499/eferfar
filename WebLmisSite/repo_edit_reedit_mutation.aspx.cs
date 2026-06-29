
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

public partial class rptBill : System.Web.UI.Page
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
                    string htmlstring = "";
                    
                    Session["htmlstring"] = htmlstring;
                    lblmutinfo.Text = getEditReEditMutation();
                    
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

    public string getEditReEditMutation()
    {
        int CurrentMonth = Convert.ToInt32(DateTime.Now.ToString("MM"));
        int CurrentYear = Convert.ToInt32(DateTime.Now.Year.ToString());
        StringBuilder sb = new StringBuilder();
        DateTime dt = new DateTime(2000, CurrentMonth, 1);
        string sMonthName = dt.ToString("MMMM", CultureInfo.CreateSpecificCulture("mr"));
        DataSet dsmutinfo = new DataSet(); 
        sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr>");
        sb.Append("<td style='width: 50%; text-align: right; height: 83px;'  colspan='8'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>अहवाल&nbsp;दिनांक&nbsp;:&nbsp;" + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></span></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'> एडिट आणि रि-एडिट मॉड्युल मध्ये घेतलेल्या फेरफार क्रमांकाची यादी  </span></strong></td>");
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
        sb.Append("<td style='width: 15%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;फेरफार क्रमांक व फेरफाराचे नाव</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 80%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;सर्व्हे क्रमांक</B>");
        sb.Append("</td>");
        
        
        sb.Append("</tr>");
        sb.Append("</thead>");
        sb.Append("<tbody>");
        
        //dsmutinfo = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select a.ccode,a.mut_no,mut_type,mut_name,replace (string_agg( rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END) ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END) ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') ,'$$ ') ,'$$',' ,') as  survey from " + Convert.ToString(Session["SchemaName"]) + ".mutregister a," + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi b where a.ccode=b.ccode and a.mut_no=b.mut_no and  a.mut_type in (100,101) and a.ccode='" + Session["ccode"].ToString().Trim() + "' group by  a.ccode,a.mut_no,mut_type,mut_name");
        dsmutinfo = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select a.ccode,a.mut_no,mut_type,mut_name, CASE WHEN mut_type=100 THEN 'दुरुस्ती चा आदेश (Edit Module)' ELSE 'दुरुस्ती चा आदेश (Re-Edit Module)' END  , replace (string_agg( rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END) ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END) ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') ,'$$ ') ,'$$',' ,') as  survey from " + Convert.ToString(Session["SchemaName"]) + ".mutregister a," + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi b where a.ccode=b.ccode and a.mut_no=b.mut_no and  a.mut_type in (100,101) and a.ccode='" + Session["ccode"].ToString().Trim() + "' group by  a.ccode,a.mut_no,mut_type,mut_name order by mut_no,survey");
        

        DataSet ds_bobpayment = new DataSet();
        if (dsmutinfo.Tables[0].Rows.Count > 0)
        {

            int sr = 1;

            foreach (DataRow dr in dsmutinfo.Tables[0].Rows)
            {
                sb.Append("<tr>");
                sb.Append("<td style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sr);
                sb.Append("</td>");

                sb.Append("<td  style='width: 10%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["mut_no"]) + "-" + Convert.ToString(dr["case"]));
                sb.Append("</td>");

                sb.Append("<td  style='width:80%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["survey"]));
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