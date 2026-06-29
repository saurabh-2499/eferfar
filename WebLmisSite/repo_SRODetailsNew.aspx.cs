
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

public partial class repo_SRODetailsNew : System.Web.UI.Page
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
                    lblsroDetails.Text = getSRODetails();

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

    public string getSRODetails()
    {
        int CurrentMonth = Convert.ToInt32(DateTime.Now.ToString("MM"));
        int CurrentYear = Convert.ToInt32(DateTime.Now.Year.ToString());
        StringBuilder sb = new StringBuilder();
        DateTime dt = new DateTime(2000, CurrentMonth, 1);
        string sMonthName = dt.ToString("MMMM", CultureInfo.CreateSpecificCulture("mr"));
        DataSet dsSRODetails_seller = new DataSet();
        DataSet dsSRODetails_purchaser = new DataSet();
        sb.Append("<table cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr>");
        sb.Append("<td style='width: 50%; text-align: right; height: 83px;'  colspan='8'>");
        sb.Append("<span style='font-family: Sakal Marathi'><strong>अहवाल&nbsp;दिनांक&nbsp;:&nbsp;" + DateTime.Now.ToString("dd/MM/yyyy") + "</strong></span></td>");
        sb.Append("</tr>");
        sb.Append("<tr>");
        sb.Append("<td style='height: 29px; text-align: center;' colspan='8'>");
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'>दुय्यम निबंधक यांचे कडून प्राप्त नोंदणीकृत दस्त प्राप्त झालेल्या नोंदींचा अहवाल</span></strong></td>");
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
        sb.Append("<td style='width: 10%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;दस्त नोंदणी कार्यालय</B>");
        sb.Append("</td>");

        sb.Append("<td style='width: 10%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;दस्त क्रमांक -वर्ष-दस्त नोंदणी दिनांक</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 5%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;फेरफार क्रमांक</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 20%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp; देणाऱ्याची माहिती</br> सर्व्हे क्रमांक-खाते क्रमांक-नाव-विक्री क्षेत्र</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 10%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;देणाऱ्याचा मोबाईल क्रमांक</B> ");
        sb.Append("</td>");
        sb.Append("<td style='width: 20%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;घेणाऱ्याची माहिती</br>&nbsp;&nbsp;&nbsp; सर्व्हे क्रमांक-खाते क्रमांक-नाव-विक्री क्षेत्र</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 10%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;घेणाऱ्याचा मोबाईल क्रमांक</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 5%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;व्यवहाराची एकूण रक्कम</B>");
        sb.Append("</td>");
        sb.Append("</tr>");
        sb.Append("</thead>");
        sb.Append("<tbody>");
        
        string[] splitString = Session["documentnumber"].ToString().Trim().Split('-');
        string srocode = splitString[0];
        string documentnumber = splitString[1];
        string docyear = splitString[2];
        dsSRODetails_seller = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select srocode,mutationno,seller_type,docno_year,entrydate, mobilenumber_seller ,replace (string_agg( rtrim((surveyno||'-'||khata_no||'-'||seller_name||'-'||vikri_area_seller) ,'/') ,'$$ ') ,'$$',' ,') as Survey_no_Khata_no_seller_name ,amount from(select srocode,a.mutationno,case when b.partytype='P' then 'Purchaser' else 'Seller' END as seller_type,a.documentnumber||'-'||a.docyear as docno_year,entrydate::date,a.surveyno,b.khata_no,replace (string_agg(distinct rtrim((firstname||' '||middlename||' '||surname) ,'/') ,'$$ ') ,'$$',' ,') as seller_name,vikri_area as vikri_area_seller,mobilenumber as mobilenumber_seller,a.amount from " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry a, " + Convert.ToString(Session["SchemaName"]) + ".tblpartydetails b where a.censuscode=b.censuscode and a.documentnumber=b.documentnumber  and a.uniquedocnumber=b.uniquedocnumber and a.docyear=b.docyear  and b.partytype in ('S') and a.censuscode='" + Session["ccode"].ToString().Trim() + "' and a.documentnumber=" + Convert.ToInt32(documentnumber) + " and a.loginid='" + srocode + "' and a.docyear=" + Convert.ToInt32(docyear) + " group by srocode,a.mutationno,b.partytype,a.documentnumber,a.docyear ,entrydate,vikri_area,a.surveyno,b.khata_no,mobilenumber,a.amount)cc group by srocode,mutationno,seller_type,docno_year,entrydate, mobilenumber_seller,amount");
        dsSRODetails_purchaser = objclscommonfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select srocode,mutationno,seller_type,docno_year,entrydate, mobilenumber_purchaser ,replace (string_agg( rtrim((surveyno||'-'||khata_no||'-'||seller_name||'-'||vikri_area_purchaser) ,'/') ,'$$ ') ,'$$',' ,') as Survey_no_Khata_no_purchaser_name from(select srocode,a.mutationno,case when b.partytype='P' then 'Purchaser' else 'Seller' END as seller_type,a.documentnumber||'-'||a.docyear as docno_year,entrydate::date,a.surveyno,b.khata_no,replace (string_agg(distinct rtrim((firstname||' '||middlename||' '||surname) ,'/') ,'$$ ') ,'$$',' ,') as seller_name,vikri_area as vikri_area_purchaser, mobilenumber as mobilenumber_purchaser from " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry a, " + Convert.ToString(Session["SchemaName"]) + ".tblpartydetails b where a.censuscode=b.censuscode and a.documentnumber=b.documentnumber  and a.uniquedocnumber=b.uniquedocnumber and a.docyear=b.docyear  and b.partytype in ('P') and a.censuscode='" + Session["ccode"].ToString().Trim() + "' and a.documentnumber=" + Convert.ToInt32(documentnumber) + " and a.loginid='" + srocode + "' and a.docyear=" + Convert.ToInt32(docyear) + " group by srocode,a.mutationno,b.partytype,a.documentnumber,a.docyear ,entrydate,vikri_area,a.surveyno,b.khata_no,mobilenumber_purchaser) cc group by srocode,mutationno,seller_type,docno_year,entrydate, mobilenumber_purchaser");
        DataSet dssro = objclscommonfunedit.funReturnDataSet("select sromname,srocode from rcis_uni.sromaster");
        
        if (dsSRODetails_seller.Tables[0].Rows.Count > 0)
        {

            int sr = 1;
            DataSet ds = new DataSet();

            DataTable dt1 = new DataTable();
            dt1.Columns.Add(new DataColumn("srocode", typeof(string)));
            dt1.Columns.Add(new DataColumn("docno_year", typeof(string)));
            dt1.Columns.Add(new DataColumn("mutationno", typeof(string)));
            dt1.Columns.Add(new DataColumn("entrydate", typeof(string)));
            dt1.Columns.Add(new DataColumn("Survey_no_Khata_no_seller_name", typeof(string)));
            dt1.Columns.Add(new DataColumn("mobilenumber_seller", typeof(string)));
            dt1.Columns.Add(new DataColumn("mobilenumber_purchaser", typeof(string)));
            dt1.Columns.Add(new DataColumn("Survey_no_Khata_no_purchaser_name", typeof(string)));
            dt1.Columns.Add(new DataColumn("amount", typeof(string)));

            foreach (DataRow dr in dsSRODetails_seller.Tables[0].Rows)
            {
                foreach (DataRow dr1 in dsSRODetails_purchaser.Tables[0].Select("srocode='" + dr["srocode"] + "' and docno_year='" + dr["docno_year"] + "'"))
                {


                    DataRow drow = dt1.NewRow();
                    drow["srocode"] = dr["srocode"].ToString().Trim();
                    drow["docno_year"] = dr["docno_year"].ToString().Trim();
                    drow["mutationno"] = dr["mutationno"].ToString().Trim();
                    drow["entrydate"] = dr["entrydate"].ToString().Trim();

                    drow["mobilenumber_seller"] = dr["mobilenumber_seller"].ToString().Trim();
                    drow["mobilenumber_purchaser"] = dr1["mobilenumber_purchaser"].ToString().Trim();
                    drow["Survey_no_Khata_no_seller_name"] = dr["Survey_no_Khata_no_seller_name"].ToString().Trim();
                    drow["Survey_no_Khata_no_purchaser_name"] = dr1["Survey_no_Khata_no_purchaser_name"].ToString().Trim();
                    drow["amount"] = dr["amount"].ToString().Trim();

                    dt1.Rows.Add(drow);
                    dt1.AcceptChanges();
                }
            }
            ds.Tables.Add(dt1);
            foreach (DataRow drow in ds.Tables[0].Rows)
            {
                string sro_name = string.Empty;
                foreach (DataRow drsro in dssro.Tables[0].Select("srocode='" + drow["srocode"].ToString() + "'"))
                {
                    sro_name = drsro["sromname"].ToString();
                }

                String doc_registration_date = "";
                string ferfarno = string.Empty;
                if (drow["entrydate"].ToString() == "" || drow["mutationno"].ToString() == "")
                {
                    doc_registration_date = "";
                    ferfarno = "-";
                }
                else
                {
                    DateTime date = System.Convert.ToDateTime(drow["entrydate"]);

                    doc_registration_date = date.ToString("dd-MM-yyyy");
                    ferfarno = drow["mutationno"].ToString();
                }
                sb.Append("<tr>");
                sb.Append("<td style='width:5%; height: 10px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sr);
                sb.Append("</td>");
                sb.Append("<td  style='width:10%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sro_name);
                sb.Append("</td>");
                sb.Append("<td  style='width: 10%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(drow["docno_year"]) + "-" + doc_registration_date);
                sb.Append("</td>");
                sb.Append("<td  style='width:5%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + ferfarno);
                sb.Append("</td>");

                sb.Append("<td  style='width:20%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(drow["Survey_no_Khata_no_seller_name"]));
                sb.Append("</td>");
                sb.Append("<td  style='width:10%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(drow["mobilenumber_seller"]));
                sb.Append("</td>");
                sb.Append("<td  style='width:20%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(drow["Survey_no_Khata_no_purchaser_name"]));
                sb.Append("</td>");

                sb.Append("<td  style='width:10%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(drow["mobilenumber_purchaser"]));
                sb.Append("</td>");
                sb.Append("<td  style='width:5%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(drow["amount"]));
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