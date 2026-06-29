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
using System.Data.Common;
using Npgsql;
using System.Text;

public partial class pgDeleteDoc : System.Web.UI.Page
{
    string  usertype, login_id;
    clsCommonFunction objcls ;
    clscommonfunedit objclsedit ;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         objcls = new clsCommonFunction((clsUser)Session["User"]);
         objclsedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            if (!Page.IsPostBack)
            {
                usertype = Session["user_type"].ToString();
                login_id = Session["UserName"].ToString();
                hfDistrictCode.Value = Convert.ToString(Session["DistCode"]);
                hfDatabaseName.Value = Convert.ToString(Session["DataBaseName"]);
                hfTalukaCode.Value = Convert.ToString(Session["TalukaCode"]).Trim();
                hfschemaname.Value = Convert.ToString(Session["SchemaName"]);
                if (Session["ccode"] != null)
                    hfvillageccode.Value = Convert.ToString(Session["ccode"]);
                DataSet dsdelDoc = null;
                if (usertype == "MCI")
                {
                    dsdelDoc = objcls.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry_audit", "distinct documentnumber,docyear,surveyno", "operation='D'", "documentnumber");
                    if (dsdelDoc != null && dsdelDoc.Tables[0].Rows.Count > 0)
                    {
                        rptDeleteDoc(dsdelDoc);
                    }
                    else
                    {
                        Response.Write("<p align='center'><font size='2' face='Sakal Marathi'><b>माहिती उपलब्ध नाही.<br></p>");          
                    }
                }
                else
                {
                    dsdelDoc = objcls.funReturnDataSet(hfDatabaseName.Value, hfschemaname.Value + ".tblinputentry_audit", "distinct documentnumber,docyear,surveyno", "operation='D' and censuscode='" + hfvillageccode.Value + "'", "documentnumber");
                    if (dsdelDoc != null && dsdelDoc.Tables[0].Rows.Count > 0)
                    {
                        rptDeleteDoc(dsdelDoc);
                    }
                    else
                    {
                        Response.Write("<p align='center'><font size='2' face='Sakal Marathi'><b>माहिती उपलब्ध नाही.<br></p>");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                  error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }

    public void rptDeleteDoc(DataSet dsdel)
    {
        try
        {
            Response.Write("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");            
            Response.Write("<tr>");
            Response.Write("<td width='100%' valign='top' colspan='3'>");
            Response.Write("<p align='center'><font size='2' face='Sakal Marathi'><b>सहदुय्यम निबंधकाकडून देणाऱ्यांचे चुकीच्या नावाने आलेले दस्तांचा अहवाल.<br>");
            Response.Write("</tr>");
            Response.Write("<tr>");         
            Response.Write("<td width='33%' valign='top'>");
            Response.Write("<p align='center'><font size='2' face='Sakal Marathi'>दस्त क्रं.</font></td>");
            Response.Write("<td width='33%' valign='top'>");
            Response.Write("<p align='center'><font size='2' face='Sakal Marathi'>दस्त वर्ष</font></td>");
            Response.Write("<td width='33%' valign='top'>");
            Response.Write("<p align='center'><font size='2' face='Sakal Marathi'>सर्वे क्रं.</font></td>");        
            Response.Write("</tr>");
           
            foreach (DataRow drdel in dsdel.Tables[0].Rows)
            {
                Response.Write("<tr>");
                Response.Write("<td width='33%' valign='top'>");
                Response.Write("<p align='center'><font size='2' face='Sakal Marathi'>" + Convert.ToString(drdel["documentnumber"]) + "</font></td>");
                Response.Write("<td width='33%' valign='top'>");
                Response.Write("<p align='center'><font size='2' face='Sakal Marathi'>" + Convert.ToString(drdel["docyear"]) + "</font></td>");
                Response.Write("<td width='33%' valign='top'>");
                Response.Write("<p align='center'><font size='2' face='Sakal Marathi'>" + Convert.ToString(drdel["surveyno"]) + "</font></td>");
                Response.Write("</tr>"); 
            }
          
            Response.Write("</table>");
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                  error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
        finally
        {

        }

    }
}