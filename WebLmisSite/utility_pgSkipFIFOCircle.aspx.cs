using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;

public partial class pgSkipFIFOCircle : System.Web.UI.Page
{

    StringBuilder sb = new StringBuilder();   
    clscommonfun objclsCommFun;
    clsCommonFunction objclsCommFunction;
    clscommonfunedit objclscommonfunedit;
  
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(0));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();       
        objclsCommFun = new clscommonfun((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objclsCommFunction = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            try { 
            objclsCommFun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlVillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as v join " + Convert.ToString(Session["SchemaName"])+".m_officermast as o on v.ccode=o.ccode", "distinct v.ccode,v.village_name", "o.username='"+Convert.ToString(Session["UserName"])+"'", "village_name");
            objclsCommFun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlFIFOSkipReason, Convert.ToString(Session["SchemaName"]) + ".m_fifo_skip_remark", "distinct remark_code,remark", "", "");

           
            Cache[Page.Request.FilePath + "page_heading"] = "फेरफार FIFO मधून वगळण्यासाठी विनंती करणे";
            Page.Title = "फेरफार FIFO मधून वगळण्यासाठी विनंती करणे";
            }
            catch (Exception ex)
            {
                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                if (Session["UserName"] != null)
                    error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
                else
                    error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
                string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
    }



    protected void ddlVillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        { 
          if (ddlVillage.SelectedIndex > 0)
        {
            bindGrid();
            DataSet dsmasterdata = objclscommonfunedit.FillGridViewCircle_FIFOSkip((string)Session["DatabaseName"], (string)Session["SchemaName"], Convert.ToString(Session["UserName"]), ddlVillage.SelectedValue, null);

            if (dsmasterdata != null && dsmasterdata.Tables[0].Rows.Count > 0)
            {
                DataView temp = dsmasterdata.Tables[0].DefaultView;
                temp.Sort = "mut_no";
                ddlferfar.DataSource = temp; 
                ddlferfar.DataTextField = "mut_no";
                ddlferfar.DataValueField = "mut_no";
                ddlferfar.DataBind();
                ddlferfar.Items.Insert(0, "--निवडा--");
            }
            else
            {

                ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript'>alert('सदर गावामध्ये प्रमाणित करण्यासाठी फेरफार उपलब्ध नाहीत.');</script>");
            }
        }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }   
  
    protected void tbnSave_Click1(object sender, EventArgs e)
    {
        try { 
        if (ddlferfar.SelectedIndex > 0 && ddlFIFOSkipReason.SelectedIndex > 0 && ddlVillage.SelectedIndex > 0 && txtRemark.Text != "")
        {
            objclsCommFunction.funInsertValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_mutation_certification_skip", " ccode, mut_no, fifo_skip_code, circle_remark, application_date", "'" + ddlVillage.SelectedValue + "'," + ddlferfar.SelectedValue + "," + ddlFIFOSkipReason.SelectedValue + ",'" + txtRemark.Text + "',now()", Convert.ToString(Session["UserName"]));
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript' >alert('माहिती साठवली.');</script>");
            bindGrid();
            ddlferfar.SelectedIndex = 0;
            ddlVillage.SelectedIndex = 0;
            ddlFIFOSkipReason.SelectedIndex = 0;
            txtRemark.Text = "";
           
        }
        else
        {
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript' >alert('योग्य माहिती भरा.');</script>");
        }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

   private void bindGrid()
    {
        try { 
        DataSet dsmasterdata = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_mutation_certification_skip as a join " + (string)Session["SchemaName"] + ".mutregister as b on a.ccode=b.ccode and a.mut_no=b.mut_no  join " + (string)Session["SchemaName"] + ".m_fifo_skip_remark as c on a.fifo_skip_code=c.remark_code", "distinct a.mut_no,c.remark,a.circle_remark,a.decision1,a.decision", "a.ccode='" + Convert.ToString(ddlVillage.SelectedValue) + "' and b.mut_status_code=1", "a.mut_no");

            if (dsmasterdata != null && dsmasterdata.Tables[0].Rows.Count > 0)
            {
                gdvCertify.DataSource = dsmasterdata;
                gdvCertify.DataBind();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", "<script language='javascript'>alert('माहिती उपलब्ध नाही');</script>");
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
   protected void gdvCertify_RowDataBound(object sender, GridViewRowEventArgs e)
   {
       try { 
       if (e.Row.RowType == DataControlRowType.DataRow)
       {
           string descision = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "decision1"));
           if(descision!="")
           {
               if(Convert.ToBoolean(descision))
               {
                   e.Row.BackColor = System.Drawing.Color.LightGreen;
               }
               else
               {
                   e.Row.BackColor = System.Drawing.Color.Crimson;
               }
           }
       }
       }
       catch (Exception ex)
       {
           ExceptionHandling excpt = new ExceptionHandling(); string error = "";
           if (Session["UserName"] != null)
               error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
           else
               error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
           string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
           ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
       }
   }
}