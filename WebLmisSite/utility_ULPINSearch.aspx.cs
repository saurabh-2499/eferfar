using System;
using System.Data;
using System.Data.Common;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using Npgsql;
using NpgsqlTypes;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Text.RegularExpressions;

public partial class utility_ULPINSearch : System.Web.UI.Page
{
    clscommonfun con;
    clsCommonFunction obj;
    StringBuilder sb = new StringBuilder();

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        obj = new clsCommonFunction((clsUser)Session["User"]);
        con = new clscommonfun((clsUser)Session["User"]);
    }

    protected void Page_Load(object sender, EventArgs e)
     {
        try
        {
            if (!Page.IsPostBack)
            {
                if (Convert.ToString(Session["ccode"]) != string.Empty)
                {
                    lblreport.Text = string.Empty;
                    txtMutNo.Text = string.Empty;
                    txtMutNo.Enabled = true;
                    txtULPIN.Text = string.Empty;
                    txtULPIN.Enabled = true;
                    
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('गाव निवडा.');</script>";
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
            return;
        }
    }
    protected void btnMutNoSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Convert.ToString(txtMutNo.Text.Trim()) != string.Empty && (Regex.Match(txtMutNo.Text, "^[0-9]*$").Success)) || (Convert.ToString(txtULPIN.Text.Trim()) != string.Empty && (Regex.Match(txtULPIN.Text, "^[0-9]*$").Success)))
                {
                  
                    lblreport.Text = string.Empty;
                    DataTable dtDetails = new DataTable();

                    if (Convert.ToString(txtMutNo.Text.Trim()) != string.Empty)
                    {
                        dtDetails = obj.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tblulpin a, " + (string)Session["SchemaName"] + ".m_mutname m ", "distinct open_mut_no  as mut_no,mut_name,rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8 ,'/') as SurveyNo , ulpin,parent_ulpin ,'चालु' as ulpin_status ", "district_code ='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and open_mut_no='" + txtMutNo.Text.Trim().ToString() + "' and m.mut_type=a.open_mut_type union ( select distinct close_mut_no as mut_no,mut_name,rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8 ,'/') as SurveyNo, ulpin,parent_ulpin ,'बंद' as ulpin_status from " + (string)Session["SchemaName"] + ".tblulpin_inactive a , " + (string)Session["SchemaName"] + ".m_mutname m  where district_code ='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'  and close_mut_no='" + txtMutNo.Text.Trim().ToString() + "' and m.mut_type=a.close_mut_type )", "mut_no,SurveyNo,ulpin_status");
                    }
                    else   if (Convert.ToString(txtULPIN.Text.Trim()) != string.Empty)
                    {
                        dtDetails = obj.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tblulpin a, " + (string)Session["SchemaName"] + ".m_mutname m ", "distinct open_mut_no  as mut_no,mut_name,rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8 ,'/') as SurveyNo , ulpin,parent_ulpin ,'चालु' as ulpin_status ", "district_code ='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and ulpin='" + txtULPIN.Text.Trim().ToString() + "' and m.mut_type=a.open_mut_type union ( select distinct close_mut_no as mut_no,mut_name,rtrim(pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8 ,'/') as SurveyNo, ulpin,parent_ulpin ,'बंद' as ulpin_status from " + (string)Session["SchemaName"] + ".tblulpin_inactive a , " + (string)Session["SchemaName"] + ".m_mutname m  where district_code ='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'  and ulpin='" + txtULPIN.Text.Trim().ToString() + "' and m.mut_type=a.close_mut_type )", "mut_no,SurveyNo,ulpin_status");
                    }

                    if(dtDetails != null && dtDetails.Rows.Count >0)
                    {
                        Session["dtDetails"] = dtDetails;
                        htmlcall(sender, e);
                    }
                    else
                    {
                        lblreport.Text = string.Empty;
                        string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांकासाठी  सर्व्हे क्रमांक - ULPIN ची माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
                else
                {
                    lblreport.Text = string.Empty;
                    string popupScript = "<script language='javascript'>alert('योग्य फेरफार क्रमांक टाका.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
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
            return;
        }
    }



    protected void htmlcall(object sender, EventArgs e)
    {
        try
        {
            sb.Append("  <head>");
            sb.Append("<style type='text/css'>");
            sb.Append(".clsbody");
            sb.Append("{");
            sb.Append("font-family: 'Sakal Marathi';");
            sb.Append("}");
            sb.Append(" </style>");
            sb.Append("<meta http-equiv='content-type' content='text/html; charset=utf-8' />");
            sb.Append("  </head>");

            sb.Append("<body class='dontprint'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%' >");

            sb.Append("<thead>");
            sb.Append("<tr width='100%' valign='top' align='center'><td><font size='3' face='Sakal Marathi Normal'><b>&nbsp;फेरफार क्रमांकाचा सर्व्हे क्रमांक निहाय ULPIN अहवाल</b></td><br /> </font></tr>");

            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
            sb.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");

            sb.Append("<td width='33%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal' ><b>&nbsp;गाव :- &nbsp;</b>" + Convert.ToString(Session["villagename"]) + "</font></td>");
            sb.Append("<td width='33%' valign='top'>");
            sb.Append("<p align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;तालुका :- </b> &nbsp;" + Convert.ToString(Session["DistrictName"]) + "</font></td>");
            sb.Append("<td width='34%' valign='top'>");
            sb.Append("<p align='center'><font size='2' face='Sakal Marathi Normal'><b>जिल्हा :- </b> &nbsp;" + Convert.ToString(Session["TalukaName"]) + "</font></td>"); //TalukaName
            sb.Append("<br/>");
            sb.Append("</tr>");
            sb.Append("</table>");



            sb.Append("</thead>");
            sb.Append("<tbody>");

            //   DataTable dt = obj.funReturnDataTable(Session["DataBaseName"].ToString(), "rcis_uni.tbl_155", "distinct survey,tahsildar_remark,to_char(approve_date::date,'dd/MM/yyyy')as approve_date ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type=999 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155 where ccode='" + Convert.ToString(Session["ccode"]) + "')", "approve_date,survey");

            //DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], " select * from (SELECT village_name, f.ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,rtrim(pin||'/'|| pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/')  as survey   ,count(*) as cnt FROM " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f , " + Convert.ToString(Session["SchemaName"]) + ".m_village_census m where f.ccode=m.ccode group by village_name,f.ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ) tmp where cnt>=100 order by cnt desc ");

            //DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], " select * from (SELECT  f.ccode,rtrim(pin||'/'|| pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8,'/')  as survey   ,count(*) as cnt FROM " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f  where ccode='" + Convert.ToString(Session["ccode"]) + "'  group by f.ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ) tmp where cnt>=100 order by cnt desc ");


            //  DataTable dtMutNo = obj.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tblulpin", "distinct open_mut_no  as mut_no", "district_code ='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and open_mut_no>0  union ( select distinct close_mut_no as mut_no from " + (string)Session["SchemaName"] + ".tblulpin_inactive where district_code ='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'  and close_mut_no >0 )", "mut_no");

            // if (dtMutNo != null && dtMutNo.Rows.Count > 0)
            //  {


            DataTable dtDetails = (DataTable)Session["dtDetails"];
            // DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], "select distinct order_no, rtrim(pin||'/'||pin1||'/'|| pin2||'/'|| pin3||'/'|| pin4||'/'|| pin5||'/'|| pin6||'/'|| pin7||'/'|| pin8,'/') as surevy , mut_no FROM " + Convert.ToString(Session["SchemaName"]) + ".tbl_tah_permission  where ccode='" + Convert.ToString(Session["ccode"]) + "' and  approval_flag = true and certify_status=false order by order_no ");

            if (dtDetails != null && dtDetails.Rows.Count > 0)
            {

                sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");                
                sb.Append("<td width='5%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;फेरफार क्रमांक</b> </font></td>");
                sb.Append("<td width='25%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;फेरफार प्रकार</b></font></td>");
                sb.Append("<td width='20%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;सर्व्हे क्रमांक</b> </font></td>");
                sb.Append("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;&nbsp;ULPIN</b> </font></td>");
                sb.Append("<td width='5%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;सर्व्हे क्रमांक / ULPIN स्थिती</b> </font></td>");
                sb.Append("<td width='30%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;Parent ULPIN</b></font></td>");
                sb.Append("<td width='5%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;Parent ULPIN स्थिती</b></font></td>");


                sb.Append("</tr>");
                sb.Append("<br/>");

                int id = 0;
                for (int i = 0; i < dtDetails.Rows.Count; i++)
                {

                    sb.Append("<tr width='100%' valign='top' align='left'><font size='2' > </font>");
                    if (i == 0 || Convert.ToInt64(dtDetails.Rows[i - 1]["mut_no"]) != Convert.ToInt64(dtDetails.Rows[i]["mut_no"]))
                    {
                        sb.Append("<td width='5%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dtDetails.Rows[i]["mut_no"] + "</font></td>");
                        sb.Append("<td width='25%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dtDetails.Rows[i]["mut_name"] + "</font></td>");
                    }
                    else
                    {
                        sb.Append("<td width='5%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;</font></td>");
                        sb.Append("<td width='25%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;</font></td>");
                    }


                    sb.Append("<td width='20%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dtDetails.Rows[i]["SurveyNo"] + "</font></td>");
                    sb.Append("<td width='10%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dtDetails.Rows[i]["ulpin"] + "</font></td>");
                    sb.Append("<td width='5%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp;" + dtDetails.Rows[i]["ulpin_status"] + "</font></td>");
                    sb.Append("<td width='30%' valign='top' align='left'><font size='2' ><b></b>" + dtDetails.Rows[i]["parent_ulpin"] + "</font></td>");
                    if (Convert.ToString(dtDetails.Rows[i]["parent_ulpin"]) != string.Empty)
                    {
                        sb.Append("<td width='5%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp; बंद </font></td>");
                    }
                    else
                    {
                        sb.Append("<td width='5%' valign='top' align='left'><font size='2' ><b>&nbsp;</b>&nbsp; </font></td>");
                    }

                    sb.Append("</tr>");
                }
                sb.Append("<br/>");

                //  sb.Append("</tbody>");



                sb.Append("</table>");

                sb.Append("<br/>");

                //  sb.Append("<tr width='100%' valign='top' align='Left'><td><font size='3' face='Sakal Marathi Normal'><b>&nbsp;वरील सर्व्हे क्रमांकावर फेरफार घेवुन तो मंजुर अथवा नामंजुर झाल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा फेरफार घेण्यासाठी तहसीलदारांच्या परवानगीसाठी युजर क्रियेशन आज्ञावली मध्ये उपलब्ध होइल याची नोंद घ्यावी.</b></td><br /> </font></tr>");

                sb.Append("<br/>");




                lblreport.Text = sb.ToString();
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('फेरफार क्रमांकाचा सर्व्हे क्रमांक निहाय ULPIN ची माहिती उपलब्ध नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            //}
            //else
            //{
            //    string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक निहाय  सर्व्हे क्रमांक - ULPIN ची यादी व स्थिती अहवाल ची माहिती उपलब्ध नाही.');</script>";
            //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            //    return;
            //}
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
            return;
        }
    }
    protected void txtULPIN_TextChanged(object sender, EventArgs e)
    {
        txtMutNo.Text = string.Empty;
    }
    protected void txtMutNo_TextChanged(object sender, EventArgs e)
    {
        txtULPIN.Text = string.Empty;
    }
}