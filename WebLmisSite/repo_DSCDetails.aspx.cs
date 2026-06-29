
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


public partial class repo_DSCDetails : System.Web.UI.Page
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
                    lbldscdetails.Text = getDSCDetails();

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

    public string getDSCDetails()
    {
        int CurrentMonth = Convert.ToInt32(DateTime.Now.ToString("MM"));
        int CurrentYear = Convert.ToInt32(DateTime.Now.Year.ToString());
        StringBuilder sb = new StringBuilder();
        DateTime dt = new DateTime(2000, CurrentMonth, 1);
        string sMonthName = dt.ToString("MMMM", CultureInfo.CreateSpecificCulture("mr"));
        DataSet dsdscdetails = new DataSet();
        sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr>");
        sb.Append("<td style='width: 50%; text-align: right; height: 83px;'  colspan='8'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>अहवाल&nbsp;दिनांक&nbsp;:&nbsp;" + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></span></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'> डीजिटल स्वाक्षरी प्रमाणपत्र (DSC Token) वापर समाप्त (Expiry) चा अहवाल </span></strong></td>");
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
        sb.Append("<td style='width: 30%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;सेवार्थ आयडी</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 30%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;टोकन संपण्याची दिनांक</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 35%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;DSC टोकन कंपनीचे नाव</B>");
        sb.Append("</td>");


        sb.Append("</tr>");
        sb.Append("</thead>");
        sb.Append("<tbody>");

        string user_type = Session["user_type"].ToString();
        if (user_type=="T")
        {
            dsdscdetails = objclscommonfunedit.funReturnDataSet("SELECT sevarth_id,   token_validity::date,  token_srno, dsc_provider_name, dsc_serial_no  FROM rcis_uni.dsc_tokenmaster where sevarth_id='"+Session["UserName"].ToString()+"'; ");
        }
        else if (user_type=="DBA")
        {

            dsdscdetails = objclscommonfunedit.funReturnDataSet("SELECT distinct sevarth_id, token_srno, dsc_provider_name, dsc_serial_no,desg  FROM rcis_uni.dsc_tokenmaster as a, rcis_uni.fpusers1 as b where  a.sevarth_id =b.servarthid and desg in ('T','C','DBA') and user_status='L' and  district_code ='" + Session["district_code"].ToString() + "' and taluka_code= '" + Session["taluka_code"].ToString() + "'");
        }

        if (dsdscdetails.Tables[0].Rows.Count > 0)
        {

            int sr = 1;

            foreach (DataRow dr in dsdscdetails.Tables[0].Rows)
            {
                sb.Append("<tr>");
                sb.Append("<td style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sr);
                sb.Append("</td>");

                sb.Append("<td  style='width: 30%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["sevarth_id"]));
                sb.Append("</td>");

                String DSC_expiry_date = "";
                string dsc_copany_name = "";
                if (dr["token_validity"].ToString() == "" || dr["dsc_provider_name"].ToString() == "")
                {
                    DSC_expiry_date = "-";
                    dsc_copany_name = "-";
                    
                }
                else if (dr["token_validity"].ToString() != "" || dr["dsc_provider_name"].ToString() != "")
                {
                    DateTime date = System.Convert.ToDateTime(dr["token_validity"]);

                    DSC_expiry_date = date.ToString("dd-MM-yyyy");
                    dsc_copany_name = dr["dsc_provider_name"].ToString();
                    
                }
                sb.Append("<td  style='width:30%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + DSC_expiry_date);
                sb.Append("</td>");
                sb.Append("<td  style='width:35%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + dsc_copany_name);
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