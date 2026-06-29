using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Data.Common;
using System.Text.RegularExpressions;
using NIC.WebLMISLibrary;
using Npgsql;
using System.Net.Security;
using System.Text;
using System.Linq;
using System.Collections.Generic;

public partial class repo_other_rights_details_new : System.Web.UI.Page
{
   clsCommonFunctions objCommonFun ;
    clsCommonFunction obj;
    clsForms objForms ;
    clsReport objReport ;
    rpt8a dsNotice = new rpt8a();
    DataTable tabel1 = new DataTable();
    DataTable dt = new DataTable();
    DataTable dtPin;
   // DataRow Drow;
    DataSet ds, ds2, ds1;
    string[] namearr = new string[3];
//    ReportDocument report = new ReportDocument();
    decimal zp = 0, gp = 0;
    StringBuilder sb = new StringBuilder();
    string khata_no = "", sCond = "", ReportLocation;
    int z = 0,a=0,i;
    string khata_no1 = "",name="";
    decimal total = 0, asses = 0;
    DataRow drtemp, drtemp1;
    DataRow[] drArray;
    DataTable dtData = new DataTable();   
    //string pins = "";
    //int a = 0;

    protected void page_Init(object sender, EventArgs e)
    {
       
        if ((string)Session["user_type"] == "C")
        {
            if (this.Page.Master.ToString() != "ASP.circlemaster_master")
                this.Page.MasterPageFile = "~/circlemaster.master";
        }

         objCommonFun = new clsCommonFunctions((clsUser)Session["User"]);
         objForms = new clsForms((clsUser)Session["User"]);
         objReport = new clsReport((clsUser)Session["User"]);
         obj = new clsCommonFunction((clsUser)Session["User"]);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                hf3.Value = Convert.ToString(Session["ccode"]);
                Label3.Text = "कृपया माहितीच्या तक्त्याच्या (Grid View) पृष्ठक्रमांकावर क्लिक करून Excel फाईल डाउनलोड करावी , प्रत्येक Excel फाईलमध्ये ५०० नोंदी असतील याची नोंद घ्यावी.";
                Label2.Text = "गावातील सर्व सर्वेंची इतर अधिकाराची माहिती दिसेल याची नोंद घ्यावी";
                pnl2.Visible = true;
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
                obj.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlVillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as v," + Convert.ToString(Session["SchemaName"]) + ".m_officermast as o", "distinct v.ccode,v.village_name", "v.ccode=o.ccode and o.username='" + (string)Session["UserName"] + "'", "village_name");
                //sajada 29-01-2026
                gvOtherrightsSurvey.VirtualItemCount = GetTotalCount();
                BindGridView();
            }
            else
            {
                if (Convert.ToString(Session["pageid"]) != Convert.ToString(ViewState[Convert.ToString(Session["pageid"])]))
                {
                    try
                    {
                        Session["ccode"] = "";
                        if (Convert.ToString(Session["user_type"]) == "T")
                        {
                            Response.Redirect("utility_pgVillageSelection.aspx", true);
                        }
                        else
                        {
                            Response.Redirect("dashboard_pgEntryverify.aspx", true);
                        }
                    }
                    catch (Exception ex) { }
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
    protected void ddlVillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        clscommonfunedit objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
        string imaginary_mut_no_flag = objclscommfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + ddlVillage.SelectedValue + "'", "");

        if (Convert.ToBoolean(imaginary_mut_no_flag))
        {
            Session["imaginary_mutno"] = "100000";
        }
        else
        {
            Session["imaginary_mutno"] = "500000";
        }
        Session["ccode"] = ddlVillage.SelectedValue;
        hf3.Value = ddlVillage.SelectedValue;
        Session["villagename"] = ddlVillage.SelectedItem.Text;
        BindGridView();
    }

    private void BindGridView()
    {
        //sajada 29-01-2026
        int pageSize = gvOtherrightsSurvey.PageSize; 
        int pageIndex = gvOtherrightsSurvey.PageIndex;
        int offset = pageIndex * pageSize;

        string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as pins";

        //sajada 29-01-2026
       // DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=256000; select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase + ",mut_no,f7othr.other_rights_code,mothrsub.other_rights_sub_code,mothr.other_rights_name,mothrsub.other_rights_sub_name,f7othr.tenant_name from " + Convert.ToString(Session["SchemaName"]) + ".form7_orights f7othr left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights mothr on f7othr.other_rights_code=mothr.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub mothrsub on f7othr.other_rights_sub_code=mothrsub.other_rights_sub_code and f7othr.other_rights_code=mothrsub.other_rights_code WHERE ccode='" + hf3.Value + "' and marked<>'Y' Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights_code,other_rights_sub_code;reset work_mem;");
        DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]),"select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase + ",mut_no," +"f7othr.other_rights_code,mothrsub.other_rights_sub_code," + "mothr.other_rights_name,mothrsub.other_rights_sub_name,f7othr.tenant_name " + "from " + Convert.ToString(Session["SchemaName"]) + ".form7_orights f7othr " + "left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights mothr " + "on f7othr.other_rights_code=mothr.other_rights_code " + "left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub mothrsub " + "on f7othr.other_rights_sub_code=mothrsub.other_rights_sub_code " + "and f7othr.other_rights_code=mothrsub.other_rights_code " + "WHERE ccode='" + hf3.Value + "' and marked<>'Y' " + "Order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights_code,other_rights_sub_code " + "LIMIT " + pageSize.ToString() + " OFFSET " + offset.ToString() + ";");
        DataTable dt = (DataTable)ds.Tables[0];
      if (dt.Rows.Count > 0)
        {
            gvOtherrightsSurvey.Visible = true;
            gvOtherrightsSurvey.DataSource = dt;
            gvOtherrightsSurvey.DataBind();
            ViewState["dtOtherRightsSurveyDetails"] = dt;
            createHtml8A(ds);
            lblallsurveyBind.Text = createHtml8A(ds);
      }
      else
      {
          string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
          ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
      }
    }
    public string createHtml8A(DataSet ds)
    {
        try
        {
            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return string.Empty;

            string year = Convert.ToString(Session["Year"]);
            string villageName = Convert.ToString(Session["villagename"]);
            DataView dv = ds.Tables[0].DefaultView;
            dv.Sort = "pins";

            DataTable dt1 = dv.ToTable(true, "pins",  "mut_no", "other_rights_name","other_rights_sub_name","tenant_name" );

            ViewState["dt1"] = dt1;

            StringBuilder sb = new StringBuilder();

            sb.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
            sb.Append("<head>");
            sb.Append("<title></title>");

            sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

            sb.Append("<tr>");
            sb.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle;'><strong>");

            sb.Append("<strong><span style='font-family: Sakal Marathi'>  गाव:</span></strong>");
            sb.Append(Convert.ToString(Session["villagename"]));
            sb.Append("</td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle;'><strong>");

            sb.Append("गावातील सर्व सर्वेंची इतर अधिकाराची माहिती");

            sb.Append("</td>");
            sb.Append("</tr>");

            sb.Append("</table>");

            sb.Append("</head>");

            sb.Append("<body>");

            sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

            sb.Append("<thead >");

            sb.Append("<tr>").ToString();
            //sb.Append("<td style='width: 10%; font-family: Sakal Marathi; text-align: center;vertical-align:top; border-right: #000000 thin solid;{ mso-number-format:\"\\@\"; }'><strong>").ToString();
            //<style>td { mso-number-format:\"\\@\"; }</style>
            sb.Append("<td style='width: 10%; font-family: Sakal Marathi; text-align: center;vertical-align:top; border-right: #000000 thin solid;'><strong>").ToString();
            // sb.Append("<style>td { mso-number-format:\"\\@\"; }</style><strong>").ToString();
            sb.Append("सर्व्हे क्रमांक</strong>").ToString();
            sb.Append("</td>").ToString();

            sb.Append("<td style='width: 10%; font-family: Sakal Marathi; text-align: center;vertical-align:top; border-right: #000000 thin solid;'><strong>").ToString();
            sb.Append("फेरफार क्रमांक</strong>").ToString();
            sb.Append("</td>").ToString();

            sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'><strong>");
            sb.Append("इतर अधिकार प्रकार</strong>");
            sb.Append("</td>");

            sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'><strong>");
            sb.Append("इतर अधिकार उपप्रकार</strong>");
            sb.Append("</td>");

            sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'><strong>");
            sb.Append("तपशील</strong>");
            sb.Append("</td>");

            sb.Append("</tr>");

            sb.Append("</thead>");

            sb.Append("<tbody>");
            // Data rows
            foreach (DataRow dr in dt1.Rows)
            {
                sb.Append("<tr>").ToString();
                sb.Append("<td style='width: 10%;font-family: Sakal Marathi; text-align: center;vertical-align:top;border-right: #000000 thin solid;'>").ToString();
                sb.Append(Convert.ToString(dr["pins"]));
                sb.Append("</td>").ToString();

                sb.Append("<td style='width: 10%;font-family: Sakal Marathi; text-align: center;vertical-align:top;border-right: #000000 thin solid;'>").ToString();
                sb.Append(Convert.ToString(dr["mut_no"]));
                sb.Append("</td>").ToString();

                sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                sb.Append(dr["other_rights_name"]);
                sb.Append("</td>");

                sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                sb.Append(dr["other_rights_sub_name"]);
                sb.Append("</td>");

                sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                sb.Append(dr["tenant_name"]);
                sb.Append("</td>");

                sb.Append("</tr>");
            }

            sb.Append("</table>");
            sb.Append("</body></html>");


                return Convert.ToString(sb);

        }
        catch (Exception ex)
        {
            return string.Empty;
        }
    }
    //sajada 29-01-2026
    protected void btnSetPageSize_Click(object sender, EventArgs e)
    {
        int newPageSize;
        if (int.TryParse(txtPageSize.Text.Trim(), out newPageSize) && newPageSize > 0)
        {
            gvOtherrightsSurvey.PageSize = newPageSize;
            gvOtherrightsSurvey.PageIndex = 0; // reset to first page
            gvOtherrightsSurvey.VirtualItemCount = GetTotalCount(); // total rows in DB
            BindGridView();
        }
        else
        {
            // invalid input, do nothing or show JS alert
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter a valid number greater than 0.');", true);
        }
    }


    //sajada 29-01-2026
    private int GetTotalCount()
    {
        string countQuery =
            "select count(*) from " + Convert.ToString(Session["SchemaName"]) +
            ".form7_orights where ccode='" + hf3.Value + "' and marked<>'Y'";

        DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), countQuery);
        return Convert.ToInt32(ds.Tables[0].Rows[0][0]);
    }

    protected void gvOtherrightsSurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvOtherrightsSurvey.PageIndex = e.NewPageIndex;
        BindGridView();
    }
    protected void btnExportToExcel_Click(object sender, ImageClickEventArgs e)
    {
        ExportAllColumnsToExcel();
    }
    private void ExportAllColumnsToExcel()
    {
        DataTable dt1 = ViewState["dt1"] as DataTable;

        if (dt1 == null || dt1.Rows.Count == 0)
            return;
        dt1.Columns["pins"].ColumnName = "सर्व्हे क्रमांक";
        dt1.Columns["mut_no"].ColumnName = "फेरफार क्रमांक";
        dt1.Columns["other_rights_name"].ColumnName = "इतर अधिकार प्रकार";
        dt1.Columns["other_rights_sub_name"].ColumnName = "इतर अधिकार उपप्रकार";
        dt1.Columns["tenant_name"].ColumnName = "तपशील";

        int pageIndex = gvOtherrightsSurvey.PageIndex;
        int pageSize = gvOtherrightsSurvey.PageSize;

        DataTable pageTable = dt1.Clone(); 

        int startRow = pageIndex * pageSize;
        int endRow = Math.Min(startRow + pageSize, dt1.Rows.Count);

        for (int i = startRow; i < endRow; i++)
        {
            pageTable.ImportRow(dt1.Rows[i]);
        }

        GridView tempGrid = new GridView();
        tempGrid.AutoGenerateColumns = true;  
        tempGrid.AllowPaging = false;
        tempGrid.DataSource = pageTable;
        tempGrid.DataBind();

        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);

        hw.Write("<table border='1' width='100%' cellspacing='0' cellpadding='5'>");

        hw.Write("<tr>");
        hw.Write("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle;'><strong>");
        hw.Write("<strong><span style='font-family: Sakal Marathi'>  गाव:</span></strong>");
        hw.Write(Convert.ToString(Session["villagename"]));
        hw.Write("</td>");
        hw.Write("</tr>");

        hw.Write("<tr>");
        hw.Write("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle;'><strong>");
        hw.Write("गावातील पेजनीहाय सर्वेंची इतर अधिकाराची माहिती");
        hw.Write("</td>");
      
        //hw.Write("<td style='text-align:center;'>");
        //hw.Write("<strong> Export Date : " + DateTime.Now.ToString("dd-MM-yyyy") + "</strong>");
        //hw.Write("</td>");
        hw.Write("</tr>");     
        hw.Write("</table>");

        tempGrid.RenderControl(hw);

        Response.Clear();
        Response.Buffer = true;
        Response.Charset = "UTF-8";
        Response.ContentEncoding = Encoding.UTF8;
        Response.BinaryWrite(Encoding.UTF8.GetPreamble());
        string villageName = Session["villagename"].ToString();
        Response.ContentType = "application/vnd.ms-excel";
        string fileName = string.Format("गाव_{0}_सर्वेंची इतर अधिकाराची माहिती.xls", villageName);
        string encodedFileName = HttpUtility.UrlPathEncode(fileName);
        Response.AddHeader("Content-Disposition", "attachment; filename*=UTF-8''" + encodedFileName);
      //  Response.AddHeader("Content-Disposition", "attachment; filename=OtherRightsReport.xls");
        Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
        Response.Write("<head><style>td { mso-number-format:\"\\@\"; }</style></head><body>");
        Response.Write(sw.ToString());
        Response.Flush();
        Response.End();

    }
    public override void VerifyRenderingInServerForm(Control control)
       {
           // Required for exporting GridView
       }

    protected void btnAllExportToExcel_Click(object sender, ImageClickEventArgs e)
    {

        if (lblallsurveyBind.Text != "")
        {
            HttpResponse Response = HttpContext.Current.Response;
            Response.Clear();
            Response.ContentType = "application/vnd.ms-excel";
            string villageName = Session["villagename"].ToString();
            string fileName = string.Format("गाव_{0}_सर्व सर्वेंची इतर अधिकाराची माहिती.xls", villageName);
            string encodedFileName = HttpUtility.UrlPathEncode(fileName);
            Response.AddHeader("Content-Disposition", "attachment; filename*=UTF-8''" + encodedFileName);
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head><style>td { mso-number-format:\"\\@\"; }</style></head><body>");

            using (var sw = new System.IO.StringWriter())
            using (var hw = new HtmlTextWriter(sw))
            {
                lblallsurveyBind.RenderControl(hw);
                Response.Write(sw.ToString());
            }

            Response.Output.Write(lblallsurveyBind.Text);
            Response.Flush();
            Response.End();


        }
        else
        {
            string popupScript = "<script language='javascript'>alert('Please generate report and then try again..');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}