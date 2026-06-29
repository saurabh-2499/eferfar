using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using NIC.WebLMISLibrary;
using System.Text.RegularExpressions;
using System.Drawing;
using Npgsql;
using System.IO;
using System.Net;
using System.Data.Common;

public partial class pgViewRegDocuments : System.Web.UI.Page
{
    clscommonfunedit objedit ;
    DataSet dsdocdetails = new DataSet();
    StreamReader reader = null;
    static WebClient client = null;
    
   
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

         objedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "सूची II (इंडेक्स II) व स्कॅन दस्त पाहणे";
                Page.Title = "सूची II (इंडेक्स II) व स्कॅन दस्त पाहणे";
                if (Convert.ToString(Session["user_type"]) == "MCI" || Convert.ToString(Session["user_type"]) == "DBA")
                {
                    objedit.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlvillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census", "ccode,village_name", "ccode<>''", "village_name");
                    ddlvillage.Visible = true;
                    lblVillageName.Visible = true;
                } 
                else if (Convert.ToString(Session["user_type"]) == "T" || Convert.ToString(Session["user_type"]) == "C")
                {
                    if (Convert.ToString(Session["ccode"]) == null || Convert.ToString(Session["ccode"]) == string.Empty)
                    {
                        string popupScript = "alert('कृपया गाव निवडा....!!!!!');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        return;
                    }
                    else
                    {
                        ddlvillage.Visible = false;
                        lblVillageName.Visible = false;
                        BinDocGrid();
                        //new changes by sonali 
                        PanelDocEntry.Visible = true;
                        lblsroname.Visible = true;
                        lbldocno.Visible = true;
                        lbldocyear.Visible = true;
                        ddlsrolist.Visible = true;
                        txtdocyear.Visible = true;
                        txtdocno.Visible = true;
                        //DataSet dssrodetails = objedit.funReturnds("rcis_uni.sromaster a,rcis_uni.m_district_census b", "sromname,srocode", "a.jdrcode=b.jdrcode and district_code='" + Session["DataBaseName"] + "'", "sromname");

                        objedit.funSetDropDownList1("", ref ddlsrolist, "rcis_uni.sromaster a,rcis_uni.m_district_census b", "srocode,sromname", "a.jdrcode=b.jdrcode and district_code='" + Session["DataBaseName"] + "'", "sromname");
                        //if(dssrodetails!=null && dssrodetails.Tables[0].Rows.Count>0)
                        //{
                        //    ddlsrolist.DataSource = dssrodetails;
                        //    ddlsrolist.DataTextField = "sromname";
                        //    ddlsrolist.DataValueField = "srocode";
                        //    ddlsrolist.DataBind();
                        //}
                       
                       
             
                    }
                }                
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
   
    private void BinDocGrid()
    {
        dsdocdetails = objedit.funBindRegDocDetails(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), ref grdviewDoc);
      // dsdocdetails = objedit.funBindRegDcoDetails(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), "271900040236370000", ref grdviewDoc);
       if (dsdocdetails != null && dsdocdetails.Tables[0].Rows.Count > 0)
       {
           Session["dsdocdetails"] = dsdocdetails;
           lblmsg.Visible = false;
           grdviewDoc.Visible = true;
       }
       else
       {
           grdviewDoc.Visible = false;
           lblmsg.Text = "सदर गावामध्ये दस्ताची माहिती उपलब्ध नाही....!!!!";
           lblmsg.Visible = true;
         
       }
    }
    protected void grdviewDoc_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            grdviewDoc.PageIndex = e.NewPageIndex;
            grdviewDoc.DataSource = ((DataSet)Session["dsdocdetails"]).Tables[0];
            grdviewDoc.DataBind();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void grdviewDoc_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Index2" || e.CommandName == "ScanDocument")
            {
                GridViewRow grdrw = grdviewDoc.Rows[Convert.ToInt32(e.CommandArgument)];
               
                Label lblSroCode = (Label)grdrw.FindControl("lblsrocode");
                Label lbldocno = (Label)grdrw.FindControl("lbldocno");
                Label docyear = (Label)grdrw.FindControl("lbldocyear");

                //For  Live
                Session["Index2_sroyear"] = docyear.Text;
                Session["Index2_srodocno"] = lbldocno.Text;
                Session["Index2_srocode"] = lblSroCode.Text;
             
                //For  Local Testing
                //Session["Index2_sroyear"] = "2017";
                //Session["Index2_srodocno"] = "58";
                //Session["Index2_srocode"] = "999";


            }
            if (e.CommandName == "Index2")
            {
                this.OpenNewWindow(1, "utility_PgIndexII_PDF.aspx");
            }
            else if (e.CommandName == "ScanDocument")
            {
                Session["ScnaDocInputVal"] = Convert.ToString(Session["Index2_srocode"]) + "-" + Convert.ToString(Session["Index2_srodocno"]) + "-" + Convert.ToString(Session["Index2_sroyear"]);
                this.OpenNewWindow(1, "ScanDocFile.aspx");
               // string urlAddress = System.Configuration.ConfigurationManager.AppSettings["ScanDocUrl"].ToString() + "/DownloadScanDoc?usercode=" + Convert.ToString(Session["ScnaDocInputVal"]) + "";
               // //String variable used to downlaod data from Given URL,Here i've used path from my local,
               // //You can use path from some IP as well
               // //string strFileUrlToDownload = "http://localhost/PDF/My_Service.txt";
               // string drive = System.Configuration.ConfigurationManager.AppSettings["drive"].ToString();
               // string path = drive + ("\\MAHARASHTRA");
               // string fileName = Convert.ToString(Session["ScnaDocInputVal"]);
               // DownloadFile(urlAddress, path, fileName);
               // string f1 = @"" + path + "\\" + fileName + ".tiff";

               // FileInfo f2 = new FileInfo(f1);
               // System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
               // Response.Clear();
               // Response.AddHeader("content-disposition", "attachment; filename=" + f2.Name);
               // Response.AddHeader("content-length", f2.Length.ToString());
               // Response.ContentType = "Application/Org.TIFF";
               // Response.WriteFile(f2.FullName);
               // Response.End();               
               //HttpContext.Current.ApplicationInstance.CompleteRequest();
               // Response.Flush();
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    public void DownloadFile(string urlAddress, string path, string fileName)
    {
        try
        {
            client = new WebClient();
            //DownlaodFile method directely downlaod file on you given specific path ,Here i've saved in E: Drive
            // client.DownloadFile(urlAddress, @"" + path + "\\" +  fileName + ".tiff");
            client.DownloadFile(urlAddress, @"" + path + "\\" + fileName + ".tiff");
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }
    public void OpenNewWindow(int filecnt, string filename)
    {
     // Page.ClientScript.RegisterStartupScript(this.GetType(), "Popup_File" + filecnt, "window.open('" + filename + "','_blank');", true);
        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Popup_File" + filecnt, "window.open('" + filename + "','_blank');", true);
        
    }
    protected void ddlvillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Session["ccode"] = ddlvillage.SelectedValue.ToString();
            BinDocGrid();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void btnIndex2_Click(object sender, EventArgs e)
    {
        if(txtdocno.Text!="" && txtdocno.Text!=null)
        {
            Session["Index2_srodocno"] = txtdocno.Text;
        }
        if (txtdocyear.Text != "" && txtdocyear.Text != null)
        {
            Session["Index2_sroyear"] = txtdocyear.Text;
        }
        if (ddlsrolist.SelectedValue != "" && ddlsrolist.SelectedValue != null)
        {
            Session["Index2_srocode"] = ddlsrolist.SelectedValue;
        }
        if (txtdocno.Text != "" && txtdocno.Text != null && txtdocyear.Text != "" && txtdocyear.Text != null && ddlsrolist.SelectedValue != "" && ddlsrolist.SelectedValue != null)
        {
            this.OpenNewWindow(1, "utility_PgIndexII_PDF.aspx");
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया दु. निबंधक, दस्त क्रमांक आणि दस्त वर्ष निवडा');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }
    protected void btnscandoc_Click(object sender, EventArgs e)
    {
        if (txtdocno.Text != "" && txtdocno.Text != null)
        {
            Session["Index2_srodocno"] = txtdocno.Text;
        }
        if (txtdocyear.Text != "" && txtdocyear.Text != null)
        {
            Session["Index2_sroyear"] = txtdocyear.Text;
        }
        if (ddlsrolist.SelectedValue != "" && ddlsrolist.SelectedValue != null)
        {
            Session["Index2_srocode"] = ddlsrolist.SelectedValue;
        }
        if (txtdocno.Text != "" && txtdocno.Text != null && txtdocyear.Text != "" && txtdocyear.Text != null && ddlsrolist.SelectedValue != "" && ddlsrolist.SelectedValue != null)
        {
            Session["ScnaDocInputVal"] = Convert.ToString(Session["Index2_srocode"]) + "-" + Convert.ToString(Session["Index2_srodocno"]) + "-" + Convert.ToString(Session["Index2_sroyear"]);
            this.OpenNewWindow(1, "ScanDocFile.aspx");
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया दु. निबंधक, दस्त क्रमांक आणि दस्त वर्ष निवडा');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
        
    }
    protected void ddlsrolist_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session["Index2_srocode"] = ddlsrolist.SelectedValue;
    }

}