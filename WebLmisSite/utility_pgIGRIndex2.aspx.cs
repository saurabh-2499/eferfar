using System;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using System.IO;
using System.Diagnostics;
using Npgsql;

public partial class pgIGRIndex2 : System.Web.UI.Page
{
   
    clsCommonFunction objclscomfun;
    protected override void OnPreInit(EventArgs e)
    {
        if (Convert.ToString(Session["user_type"]) == "MCI")
        {
            this.MasterPageFile = "~/mpWeb.master";
        }
        else if (Convert.ToString(Session["user_type"]) == "T")
        {
            this.MasterPageFile = "~/InnerMaster.master";
        }
        else if (Convert.ToString(Session["user_type"]) == "C")
        {
            this.MasterPageFile = "~/circlemaster.master";
        }
        else if (Convert.ToString(Session["user_type"]) == "DBA")
        {
            this.MasterPageFile = "~/Copy of InnerMaster.master";
        }
        base.OnPreInit(e);
         objclscomfun = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {

                Cache[Page.Request.FilePath + "page_heading"] = "Index -II";
                Page.Title = "Index -II";

                this.setsroddl();
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

        //DataSet ds = objServiceSoapClient.GetIndex2Details(999, 30, 2017, "LR", "53ffd735920dc6f5077494943551a68b"); ;
        //byte [] i2ByteData = objServiceSoapClient.GetPdf(999, 30, 2017, "LR", "53ffd735920dc6f5077494943551a68b");

        //// Check resulted data is pdf file or not.
        //Stream stream = new MemoryStream(i2ByteData);
        //StreamReader dr = new StreamReader(stream);
        //string resultdata = dr.ReadToEnd();

        //if (resultdata.StartsWith("%PDF"))  // condition to check is stream is pdf or error message
        //{
        //    Response.Clear();
        //    Response.ContentType = "application/pdf";
        //    //' show pdf html
        //    Response.AddHeader("content-disposition", "inline; filename=RoR.pdf");
        //    //'Name
        //    Response.AddHeader("content-length", i2ByteData.Length.ToString());
        //    //' Length 
        //    Response.BinaryWrite(i2ByteData);

        //    //Session["error"] = "";
        //    Response.End();
        //}                                  // If resulted data not a pdf file then error message .
        //else
        //{

        //    string caseSwitch = Encoding.ASCII.GetString(i2ByteData);         // Convert Error massgae  which is in byte[] into string
        //    Response.Write(caseSwitch);  // show error message.         

        //}

        
    }
    void setsroddl()
    {
        objclscomfun.funSetDropDownListLinkageDB(ref ddlsroname, "rcis_uni.sromaster", "srocode,sromname", "jdrcode in (  select jdrcode  from rcis_uni.m_district_census where  district_code  ='" + Session["DistCode"].ToString()+ "' )", "srocode");
       // objclscomfun.funSetDropDownListLinkageDB(ref ddlsroname, "rcis_uni.sromaster", "srocode,sromname", "jdrcode<>0", "srocode");
    }

    protected void btnShowIndex2_Click(object sender, EventArgs e)
    {
        try
        {
            Session["Index2_sroyear"] = txtDocYear.Text;
            Session["Index2_srodocno"] = txtDocNo.Text;
            this.OpenNewWindow(1, "utility_PgIndexII_PDF.aspx");
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void ddlsroname_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
           
           Session["Index2_srocode"]  = ddlsroname.SelectedValue.ToString();
          
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
      
        try
        {
            this.setsroddl();
            txtDocNo.Text = string.Empty;
            txtDocYear.Text = string.Empty;
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    public void OpenNewWindow(int filecnt, string filename)
    {

        //Page.ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('{0}');</script>", url));
        //Response.Write("<script type='text/javascript'>window.open('rptDeclration_CrossCheck.aspx','_blank');window.open('rpt_summary.aspx','_blank');window.open('rpt_summary_26.aspx','_blank');</script>");
        //Response.Redirect("<script type='text/javascript'>window.open('rptDeclration_CrossCheck.aspx','_blank');window.open('rpt_summary.aspx','_blank');window.open('rpt_summary_26.aspx','_blank');</script>");
        Page.ClientScript.RegisterStartupScript(this.GetType(), "Popup_File" + filecnt, "window.open('" + filename + "','_blank');", true);
        //Page.ClientScript.RegisterStartupScript(this.GetType(), "Popup_File2", "window.open('rpt_summary.aspx','_blank');", true);
        //Page.ClientScript.RegisterStartupScript(this.GetType(), "Popup_File3", "window.open('rpt_summary_26.aspx','_blank');", true);

    }
}