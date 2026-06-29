using iTextSharp.text;
using iTextSharp.text.pdf;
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
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Common;
using Microsoft.Practices.ObjectBuilder;
using System.Data.SqlClient;
using System.Data.Common;
using System.Security.Cryptography.X509Certificates;
//using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.Serialization;
using NIC.WebLMISLibrary;
using System.IO;
using System.Net;
using iTextSharp.text.pdf.parser;
using System.Threading;

public partial class utility_sign_doc_pdf : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           // Thread.Sleep(10000);
            showPdf();
        }
        
    }
    void showPdf()
    {
        try
        {
            if (Convert.ToString(Session["IsSigned"]) == "True")
            {
 
                    byte[] pdfData =(byte[])(Session["pdfData"]);
                    string filepath = Convert.ToString(Session["path"]);
                    File.WriteAllBytes(Convert.ToString(Session["path"]), pdfData);

                    WebClient client = new WebClient();
                    Byte[] buffer = client.DownloadData(filepath);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-length", buffer.Length.ToString());
                    Response.BinaryWrite(buffer);
                    Response.Flush();
                    Response.Close();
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
    //protected void btnsign_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        showPdf();
    //    }
    //    catch (Exception ex)
    //    {
    //        ExceptionHandling excpt = new ExceptionHandling(); string error = "";
    //        if (Session["UserName"] != null)
    //            error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //        else
    //            error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //        string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
    //        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

    //    }
    //}
}