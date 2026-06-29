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
using System.ComponentModel;
using System.Reflection;
using System.Drawing;
using NIC.WebLMISLibrary;

public partial class Report8a : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       
       // Label1.Text = Convert.ToString(Cache[Convert.ToString(Session["ccode"]) + "8A"]);
        try
        {
            //Bitmap finalImage = HtmlToImageConverter.CreateImage(Convert.ToString(Cache[Convert.ToString(Session["ccode"]) + "8A"]),false);
            //finalImage.Save(Page.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Jpeg);
            //Page.Response.ContentType = "image/jpeg";
            Response.Write(Convert.ToString(Cache[Convert.ToString(Session["ccode"]) + "8A"]));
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
