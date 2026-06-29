using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Text.RegularExpressions;
using NIC.WebLMISLibrary;
using System.Data.Common;
using System.Data;
using System.Net;
using System.Configuration;
using Npgsql;
using System.Globalization;
using System.Web.Caching;
using System.ComponentModel;
using System.Reflection;

public partial class repo_waras_ferfar_register : System.Web.UI.Page
{
    clsCommonFunctions objCommonFun;
    clsCommonFunction obj;
    clsForms objForms;
    clsReport objReport;

    #region [-- Local Variables --]
    clsCommonFunction objclsCommFun;
    clscommonfunedit objclscommfunedit;
    #endregion
    void Page_PreInit(object sender, EventArgs e)
    {
        if ((string)Session["user_type"] == "T")
        {
            if (this.Page.Master.ToString() != "ASP.master_InnerMaster")
                this.Page.MasterPageFile = "~/InnerMaster.master";
        }

        else if ((string)Session["user_type"] == "C")
        {
            if (this.Page.Master.ToString() != "ASP.circlemaster_master")
                this.Page.MasterPageFile = "~/circlemaster.master";
        }
        objCommonFun = new clsCommonFunctions((clsUser)Session["User"]);
        objForms = new clsForms((clsUser)Session["User"]);
        objReport = new clsReport((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
        objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            if (!IsPostBack)
            {
                if (Convert.ToString(Session["ccode"]) != string.Empty)
                {


                    if ((string)Session["user_type"] == "T" || (string)Session["user_type"] == "C")
                    {
                     
                        //DataSet dsmutinfo = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select waras_vfvi_no ,mut_name from " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister where   ccode='" + Session["ccode"].ToString().Trim() + "' and mut_no=0");
                        DataSet dsmutinfo = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct waras_vfvi_no ,mut_name from " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister where   ccode='" + Session["ccode"].ToString().Trim() + "' order by waras_vfvi_no");
                        if(dsmutinfo!=null && dsmutinfo.Tables[0].Rows.Count>0)
                        {
                            dgmutdetails.DataSource = dsmutinfo;
                            dgmutdetails.DataBind();
                        }
                       
                    }

                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया, कामाची सुरुवात करण्यापूर्वी गावाची निवड करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    Response.Redirect("dashboard_pgEntryverify.aspx");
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
    protected void dgmutdetails_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            Session["waras_vfvi_no"] = ((Label)dgmutdetails.Rows[e.NewSelectedIndex].FindControl("lblwaras_vfvi_no")).Text;
            Session["mut_name"] = ((Label)dgmutdetails.Rows[e.NewSelectedIndex].FindControl("lblmutname")).Text;


           // Response.Write("<script>window.open ('repo_pgWarasrVFVI_register.aspx','_blank');</script>");

              
            ClientScript.RegisterStartupScript(this.GetType(), "वारस फेरफार रजिस्टर पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_pgWarasrVFVI_register.aspx"));
           //Response.Redirect("repo_pgWarasrVFVI_register.aspx");
           // Page.ClientScript.RegisterStartupScript(this.GetType(), "OpenWindow", "window.open('repo_pgWarasrVFVI_register.aspx','_newtab','left=100,top=20,width=1000,height=590');", true);
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["waras_vfvi_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    
}