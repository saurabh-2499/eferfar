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
using Index2Service;

using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

public partial class PgIndexII_PDF : System.Web.UI.Page
{
    Index2Service.ServiceSoapClient objServiceSoapClient = new ServiceSoapClient();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            //string popupScript1 = "<script language='javascript'>alert('Igr Service started');</script>";
            //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
            //DataSet ds = objServiceSoapClient.GetIndex2Details(999, 30, 2017, "LR", "53ffd735920dc6f5077494943551a68b"); 
           // byte[] i2ByteData = objServiceSoapClient.GetPdf(999, 30, 2017, "LR", "53ffd735920dc6f5077494943551a68b");

            //System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            System.Net.ServicePointManager.Expect100Continue = false;
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

          //  byte[] i2ByteData = objServiceSoapClient.GetPdf(4, 12, 2023, "NIC", "e20926d7a470db054829b984100439ff");
           // byte[] i2ByteData = objServiceSoapClient.GetPdf(4, 12, 2023, "NIC", "53ffd735920dc6f5077494943551a68b");
          //  byte[] i2ByteData = objServiceSoapClient.GetPdf(91, 2638, 2024, "NIC", "e20926d7a470db054829b984100439ff");
          //  byte[] i2ByteData = objServiceSoapClient.GetPdf(247, 1544, 2025, "NIC", "e20926d7a470db054829b984100439ff");

           byte[] i2ByteData = objServiceSoapClient.GetPdf(Convert.ToInt32(Session["Index2_srocode"]), Convert.ToInt32(Session["Index2_srodocno"]), Convert.ToInt32(Session["Index2_sroyear"]), "NIC", "e20926d7a470db054829b984100439ff");
            //string popupScript = "<script language='javascript'>alert('Igr Service Ended');</script>";
           // ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            // Check resulted data is pdf file or not.
            Stream stream = new MemoryStream(i2ByteData);
            StreamReader dr = new StreamReader(stream);
            string resultdata = dr.ReadToEnd();

            if (resultdata.StartsWith("%PDF"))  // condition to check is stream is pdf or error message
            {
                Response.Clear();
                Response.ContentType = "application/pdf";
                //' show pdf html
                Response.AddHeader("content-disposition", "inline; filename=RoR.pdf");
                //'Name
                Response.AddHeader("content-length", i2ByteData.Length.ToString());
                //' Length 
                Response.BinaryWrite(i2ByteData);

                //Session["error"] = "";
                Response.End();
            }                                  // If resulted data not a pdf file then error message .
            else
            {

                string caseSwitch = Encoding.ASCII.GetString(i2ByteData);         // Convert Error massgae  which is in byte[] into string
                Response.Write(caseSwitch);  // show error message.         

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
    }
}