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
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using ClassLibrary1;
using System.Web.Caching;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System.Net;
using Microsoft.Reporting.WebForms;
using iTextSharp.text;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Text;
using SendMessage;

public partial class PgOtp : System.Web.UI.Page
{
    string url = "";
    string message = "";
    clsCommonFunction objclsForms;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
      
        objclsForms = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

                if ((Convert.ToString(Session["mobileno"])).Substring(2).Length == 10)
                this.SendMessage(Convert.ToString(Session["mobileno"]).Substring(2));
                else
                {
                    lnkResendOtp.Enabled = false;
                    txtotp.Enabled = false;
                    btnverify_otp.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('कृपया आपला योग्य  भ्रमणध्वनी क्रमांक अदयावत करून अभिलेख वितरण प्रणालीत प्रवेश करता येईल याची नोंद घ्यावी....!!!!');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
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

    private void SendMessage(string mobile_number)
    {
        try
        {
            //generate random number and stored it in session variable
            ViewState["OTP"] = Convert.ToString(this.GetRandomNumber(1000, 9999));
            System.Threading.Thread.Sleep(100);
            ViewState["ref_id"] = Convert.ToString(this.GetRandomNumber(10000, 99999));

            Label5.Text = "भ्रमणध्वनीला प्राप्त संदेशातील संकेतांक ( OTP ) भरा. (Reference ID : " + Convert.ToString(ViewState["ref_id"]) + ")";
            //form message text to be sent on users mobile number.
            message = "Hello , Your eferfar login OTP is :  " + Convert.ToString(ViewState["OTP"]) + " with reference id :" + Convert.ToString(ViewState["ref_id"]);
            //crerate webservice object
            SendMessage.Service1SoapClient objsendmsg = new Service1SoapClient();
            //call smswebservice() methode to send message.
            string retenstr = objsendmsg.smswebservice(mobile_number, message, "27", this.GetIP4Address());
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
   
    private int GetRandomNumber(int min, int max)
    {
        Random random = new Random();
        return random.Next(min, max);
    }
    #region "--------Get IP-------"

    public string GetIP4Address()
    {

        string IP4Address = String.Empty;

        foreach (IPAddress IPA in Dns.GetHostAddresses(Request.ServerVariables["REMOTE_ADDR"].ToString()))
        {
            if (IPA.AddressFamily.ToString() == "InterNetwork")
            {
                IP4Address = IPA.ToString();
                break;
            }
        }

        if (IP4Address != String.Empty)
        {
            return IP4Address;
        }

        foreach (IPAddress IPA in Dns.GetHostAddresses(Dns.GetHostName()))
        {
            if (IPA.AddressFamily.ToString() == "InterNetwork")
            {
                IP4Address = IPA.ToString();
                break;
            }
        }

        return IP4Address;
    }
    #endregion
    protected void btnverify_otp_Click(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToString(ViewState["OTP"]) == txtotp.Text.Trim())
            {
                if (Convert.ToString(Session["user_type"]) == "T")
                {
                    Response.Redirect("utility_pgVillageSelection.aspx", false);

                }
                else if (Convert.ToString(Session["user_type"]) == "DBA")
                {
                    Response.Redirect("utility_DbaDeatils.aspx", false);
                }
                else if (Convert.ToString(Session["user_type"]) == "MCI")
                    Response.Redirect("linkage_pgLREntry.aspx", false);
                else
                {
                    if (Convert.ToString(Session["user_type"]) == "C")
                    {
                        Session["talathi_publickey_old"] = "";
                        Session["mut_name"] = "";
                        Session["SaltStr"] = "";
                        Session["SaltStrNew"] = "";
                        Response.Redirect("dashboard_pgEntryverify.aspx", false);

                    }
                    else
                    {
                        Response.Redirect("Logout.aspx", false);
                    }
                }
                if (Cache["Current_date"] == null)
                {
                    Cache.Insert("Current_date", objclsForms.funReturnDateDMY(), null, DateTime.Now.AddHours(1), Cache.NoSlidingExpiration);
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('You have entered invalid OTP. Please Login again');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                Response.Redirect("Logout.aspx", false);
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
        }
    }
    protected void lnkResendOtp_Click(object sender, EventArgs e)
    {
        try
        {
            this.SendMessage(Convert.ToString(Session["mobileno"]).Substring(2));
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
}