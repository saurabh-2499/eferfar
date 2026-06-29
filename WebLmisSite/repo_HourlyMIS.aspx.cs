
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

public partial class repo_HourlyMIS : System.Web.UI.Page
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
        sb.Append("&nbsp;<strong><span style='font-size: 14pt;font-family: Sakal Marathi;'>DILRMP कामकाजाचे प्रगती अहवाल (Work Status) </span></strong></td>");
        sb.Append("</tr>");
        sb.Append("<hr/>");
        //sb.Append("<tr>");


        sb.Append("</table>");
        sb.Append("<table id='a' border='1' cellpading='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
        sb.Append("<thead>");
        sb.Append("<tr>");
        sb.Append("<td   style='width:3%; height: 10px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;अ.क्र.</B>");
        sb.Append("</td>");
        sb.Append("<td   style='width:7%; height: 10px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;जिल्हा </B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;तालुका </B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;फेरफार नोंदी </B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;प्रमाणित नोंदी</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;SRO दस्त </B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;नोटीस तयार करणे</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;नोटीस दिनांक भरणे</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;वितरित DDM अभिलेख </B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;DSD सर्वे संख्या -फेरफार</B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;DSD सर्वे संख्या -पिकपाहणी </B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;पिकपाहणी अदयावतीकरण </B>");
        sb.Append("</td>");
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;बँक पोर्टल </B>");
        sb.Append("</td>");       
        sb.Append("<td style='width: 7%;height: 30px;font-family: Sakal Marathi;text-align: center;'><B> &nbsp;भुलेख वापरकर्ता </B>");
        sb.Append("</td>");
        sb.Append("</tr>");
        sb.Append("</thead>");
        sb.Append("<tbody>");

        dsCircleCerPendancy = objclscommonfunedit.funReturnDataSet_mis("SELECT district_name,taluka_name, today_entry,today_certify, today_document, today_notice_inii, today_notice_issue, today_ddm_document,today_dsd_after_mutation,today_dsd_after_crop,today_crop_ocu,today_bank_portal,today_pde_import  FROM rcis_uni.dashboard_mutationsummaryhourly_mis_tahsil as a,rcis_uni.m_district_census as b ,rcis_uni.m_taluka_census as c where a.districtcode=b.district_code and a.districtcode=c.district_code and a.talukacode=c.taluka_code order by district_name,taluka_name;");
        DataTable dt1 = dsCircleCerPendancy.Tables[0];
        string todaydate = Convert.ToDateTime(System.DateTime.Now).ToString("MM/dd/yyyy"); ;
        string yestrdaydate = DateTime.Today.AddDays(-1).ToString("MM/dd/yyyy"); ;

        DataSet dsmcounter = objclscommonfunedit.funReturnDataSet_counter("select sum(a.count_712+a.count_8a+a.count_pc) as bhulekhcont  from (select max(mb_date),max(count_712)-min(count_712) as count_712,max(count_8a)-min(count_8a) as count_8a,max(count_pc)-min(count_pc) as count_pc from counters where mb_date in ('"+yestrdaydate+"','" + todaydate + "'))as a");
       int bhulekhcont = 0;
       if (dsmcounter.Tables[0].Rows.Count > 0 && dsmcounter.Tables[0].Rows[0]["bhulekhcont"].ToString()!="")
       {
           bhulekhcont = Convert.ToInt32(dsmcounter.Tables[0].Rows[0]["bhulekhcont"].ToString());
       }
        if (dsCircleCerPendancy.Tables[0].Rows.Count > 0)
        {
            string district_name = "";
            int sr = 1;

            #region Sum of all field
            // Response.Write(Convert.ToInt32(dt1.Compute("sum(total_disc_survey)", "report_no not in(2,3,4,6,14,23,29,31,32,38,42,43,44,101)")) + "</td>");
            sb.Append("<tr bgcolor='yellow'>");
            sb.Append("<td width='7%'  colspan='3' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; bgcolor:green;border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>");
            // Response.Write("तालुक्यातील एकूण सर्व्हे / गट क्रं :- " + dtv.Compute("sum( total_survey)", "") + "</td>");
            sb.Append("एकूण राज्याचे काम  :-  </td>");


            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_entry)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_certify)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_document)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_notice_inii)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_notice_issue)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_ddm_document)", "")));

            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_dsd_after_mutation)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_dsd_after_crop)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_crop_ocu)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_bank_portal)", "")));
            sb.Append("</td>");
            
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + bhulekhcont);
            sb.Append("</td>");
                 
            #endregion

            foreach (DataRow dr in dsCircleCerPendancy.Tables[0].Rows)
            {

                if (district_name == "")
                {
                    #region district_name is blank
                    district_name = Convert.ToString(dr["district_name"]);

                    sb.Append("<tr>");
                    sb.Append("<td style='width:3%; height: 10px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sr);
                    sb.Append("</td>");

                    sb.Append("<td  style='width: 7%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["district_name"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["taluka_name"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width: 7%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["today_entry"]));                  
                    
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_certify"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_document"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_notice_inii"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_notice_issue"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_ddm_document"]));

                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_dsd_after_mutation"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_dsd_after_crop"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_crop_ocu"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_bank_portal"]));
                    sb.Append("</td>");
                   
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp; -" );
                    sb.Append("</td>");

                    #endregion

                }
                else if (district_name == Convert.ToString(dr["district_name"]))
                {
                    #region same district_name
                    district_name = Convert.ToString(dr["district_name"]);

                    sb.Append("<tr>");
                    sb.Append("<td style='width:3%; height: 10px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sr);
                    sb.Append("</td>");

                    sb.Append("<td  style='width: 7%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["district_name"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["taluka_name"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width: 7%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["today_entry"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_certify"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_document"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_notice_inii"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_notice_issue"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_ddm_document"]));

                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_dsd_after_mutation"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_dsd_after_crop"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_crop_ocu"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_bank_portal"]));
                    sb.Append("</td>");
                  
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;-");
                    sb.Append("</td>");

                    #endregion
                }
                else
                {
                    #region after district complete Total
                    sb.Append("<tr bgcolor='green'>");
                    sb.Append("<td width='7%'  colspan='3' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>");
                    sb.Append("एकूण जिल्हयानिहाय काम :-  </td>");


                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_entry)", "district_name='"+district_name+"'")));
                    sb.Append("</td>");
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_certify)", "district_name='" + district_name + "'")));
                    sb.Append("</td>");
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_document)", "district_name='" + district_name + "'")));
                    sb.Append("</td>");
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_notice_inii)", "district_name='" + district_name + "'")));
                    sb.Append("</td>");
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_notice_issue)", "district_name='" + district_name + "'")));
                    sb.Append("</td>");
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_ddm_document)", "district_name='" + district_name + "'")));

                    sb.Append("</td>");
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_dsd_after_mutation)", "district_name='" + district_name + "'")));
                    sb.Append("</td>");
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_dsd_after_crop)", "district_name='" + district_name + "'")));
                    sb.Append("</td>");
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_crop_ocu)", "district_name='" + district_name + "'")));
                    sb.Append("</td>");
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_bank_portal)", "district_name='" + district_name + "'")));
                    sb.Append("</td>");
                    
                    sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp; -" );
                    sb.Append("</td>");
                    #endregion
                    #region Next District
                    district_name = Convert.ToString(dr["district_name"]);

                    sb.Append("<tr>");
                    sb.Append("<td style='width:3%; height: 10px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + sr);
                    sb.Append("</td>");

                    sb.Append("<td  style='width: 7%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["district_name"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["taluka_name"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width: 7%; height: 30px;font-family: Sakal Marathi;text-align: left;'>&nbsp;" + Convert.ToString(dr["today_entry"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_certify"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_document"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_notice_inii"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_notice_issue"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_ddm_document"]));

                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_dsd_after_mutation"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_dsd_after_crop"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_crop_ocu"]));
                    sb.Append("</td>");
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp;" + Convert.ToString(dr["today_bank_portal"]));
                    sb.Append("</td>");
                   
                    sb.Append("<td  style='width:7%; height: 30px;font-family: Sakal Marathi;text-align: center;'>&nbsp; -" );
                    sb.Append("</td>");
                    #endregion

                }

                sr++;
            }
            #region after district complete Total
            sb.Append("<tr bgcolor='green'>");
            sb.Append("<td width='7%'  colspan='3' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>");
            sb.Append("एकूण जिल्हयानिहाय काम :-  </td>");


            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_entry)", "district_name='" + district_name + "'")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_certify)", "district_name='" + district_name + "'")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_document)", "district_name='" + district_name + "'")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_notice_inii)", "district_name='" + district_name + "'")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_notice_issue)", "district_name='" + district_name + "'")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_ddm_document)", "district_name='" + district_name + "'")));

            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_dsd_after_mutation)", "district_name='" + district_name + "'")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_dsd_after_crop)", "district_name='" + district_name + "'")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_crop_ocu)", "district_name='" + district_name + "'")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_bank_portal)", "district_name='" + district_name + "'")));
            sb.Append("</td>");
           
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp; -" );
            sb.Append("</td>");
            #endregion
            #region Sum of all field
            // Response.Write(Convert.ToInt32(dt1.Compute("sum(total_disc_survey)", "report_no not in(2,3,4,6,14,23,29,31,32,38,42,43,44,101)")) + "</td>");
            sb.Append("<tr bgcolor='yellow'>");
            sb.Append("<td width='7%'  colspan='3' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; bgcolor:green;border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>");
            // Response.Write("तालुक्यातील एकूण सर्व्हे / गट क्रं :- " + dtv.Compute("sum( total_survey)", "") + "</td>");
            sb.Append("एकूण राज्याचे काम  :-  </td>");


            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_entry)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_certify)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_document)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_notice_inii)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_notice_issue)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_ddm_document)", "")));

            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_dsd_after_mutation)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_dsd_after_crop)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_crop_ocu)", "")));
            sb.Append("</td>");
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + Convert.ToInt32(dt1.Compute("sum(today_bank_portal)", "")));
            sb.Append("</td>");
          
            sb.Append("<td width='7%' style='font-family: Sakal Marathi;border-top: #000000 thin solid; font-weight: bold; border-bottom: #000000 thin solid;height: 23px; text-align: center; font-size: 10pt;vertical-align:top;'>&nbsp;" + bhulekhcont);
            sb.Append("</td>");
                  
            #endregion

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