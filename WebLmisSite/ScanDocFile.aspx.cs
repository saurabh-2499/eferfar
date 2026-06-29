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
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using RegisterDocService;


public partial class ScanDocFile : System.Web.UI.Page
{
    StreamReader reader = null;
    static WebClient client = null;
    RegisterDocService.ServiceSoapClient objServiceSoapClient = new ServiceSoapClient();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                //string s = System.Configuration.ConfigurationManager.AppSettings["ScanDocUrl"].ToString();
                //Response.Redirect("" + System.Configuration.ConfigurationManager.AppSettings["ScanDocUrl"].ToString() + "/DownloadScanDoc?usercode=" + Convert.ToString(Session["ScnaDocInputVal"]) + "",false);

                //String variable used to downlaod File from Given URL
                //string urlAddress = "http://iica.in/images/Web%20advt.%20for%20Head%20of%20Centre.pdf";

               // Session["ScnaDocInputVal"] = "145-4818-2024";
                // Session["ScnaDocInputVal"] = "29-266-2022";
               // Session["ScnaDocInputVal"] = "93-22-2023";
               //Session["ScnaDocInputVal"] = "147-634-2024";

               // string urlAddress = System.Configuration.ConfigurationManager.AppSettings["ScanDocUrl"].ToString() + "/DownloadScanDoc?usercode=" + Convert.ToString(Session["ScnaDocInputVal"]) + "";

                string urlAddress = System.Configuration.ConfigurationManager.AppSettings["ScanDocUrl"].ToString() + "/DownloadScanDoc?usercode=" + Convert.ToString(Session["ScnaDocInputVal"]) + "&Username=NIC&Password=e20926d7a470db054829b984100439ff";

                //string f1 = @"C:\Users\Admin\Downloads\74-4139-2023";
                //FileInfo f2 = new FileInfo(f1);
                //byte[] bytes = System.IO.File.ReadAllBytes(f2.FullName);
                //int i = bytes.Length;
               // string result = System.Text.Encoding.UTF8.GetString(bytes);
                //String variable used to downlaod data from Given URL,Here i've used path from my local,
                //You can use path from some IP as well
                //string strFileUrlToDownload = "http://localhost/PDF/My_Service.txt";
               // string drive = System.Configuration.ConfigurationManager.AppSettings["drive"].ToString();
               // string path = drive + ("\\scandoc");

                string fileName = Convert.ToString(Session["ScnaDocInputVal"]);
             //  byte[] buffer = DownloadFile(urlAddress, "", fileName);

                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                System.Net.ServicePointManager.Expect100Continue = false;
                System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)(768 | 3072);
                 byte[] buffer = objServiceSoapClient.DownloadScanDoc(fileName, "NIC", "e20926d7a470db054829b984100439ff");

               string result = Convert.ToBase64String(buffer);
               buffer = Convert.FromBase64String(result);
               if (buffer.Length < 500)
               {
                   string utfString = System.Text.Encoding.UTF8.GetString(buffer);
                   Console.WriteLine(utfString);
               }
               else
               {
                   //Byte[] jpegBytes;

                   //using (MemoryStream inStream = new MemoryStream(buffer))
                   //using (MemoryStream outStream = new MemoryStream())
                   //{
                   //    System.Drawing.Bitmap.FromStream(inStream).Save(outStream, System.Drawing.p);
                   //    jpegBytes = outStream.ToArray();
                   //}
                   // string f1 = @"" + path + "\\" + fileName + ".tiff";

                   // FileInfo f2 = new FileInfo(f1);
                   Response.Clear();
                   Response.ContentType = "image/tif";
                  // Response.AddHeader("content-length", buffer.Length.ToString());
                   Response.AddHeader("Content-Disposition", "inline;filename=" + Convert.ToString(Session["ScnaDocInputVal"]) + ".tif");
                   Response.BinaryWrite(buffer);
                   Response.Buffer = true;
              
                   // Response.ContentType = "Application/octet-stream";
                   // Response.WriteFile(Convert.ToString(Session["ScnaDocInputVal"]));
                   //Response.Flush();
                   // System.IO.File.Delete(f1);
                   Response.End();
               }


            }
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.Message;
            //System.IO.File.Delete(Session["file"].ToString());
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, string.Empty, string.Empty);
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

 
   
    public byte[] DownloadFile(string urlAddress, string path, string fileName)
    {
        using (var client = new System.Net.WebClient())
        {

            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            System.Net.ServicePointManager.Expect100Continue = false;
            System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)(768 | 3072);
            //DownlaodFile method directely downlaod file on you given specific path ,Here i've saved in E: Drive
          
            //client.DownloadFile(urlAddress, @"" + path + "\\" + fileName + ".tiff"); 
            //client.Headers.Add(System.Net.HttpRequestHeader.Cookie, "security=true");
            //ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(CertificateValidationCallBack);
            //System.Net.ServicePointManager.Expect100Continue = false;
            return client.DownloadData(urlAddress);
        }
    }

    public bool CertificateValidationCallBack(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
    {
        return true;
    }


    public static void DownloadData(string strFileUrlToDownload)
    {
        byte[] myDataBuffer = client.DownloadData((new Uri(strFileUrlToDownload)));

        MemoryStream storeStream = new MemoryStream();

        storeStream.SetLength(myDataBuffer.Length);
        storeStream.Write(myDataBuffer, 0, (int)storeStream.Length);

        storeStream.Flush();

        //TO save into certain file must exist on Local
        SaveMemoryStream(storeStream, "C:\\TestFile.txt");

        //The below Getstring method to get data in raw format and manipulate it as per requirement
        string download = Encoding.ASCII.GetString(myDataBuffer);

        Console.WriteLine(download);
        Console.ReadLine();
    }
    public static void SaveMemoryStream(MemoryStream ms, string FileName)
    {
        FileStream outStream = File.OpenWrite(FileName);
        ms.WriteTo(outStream);
        outStream.Flush();
        outStream.Close();
    }
}