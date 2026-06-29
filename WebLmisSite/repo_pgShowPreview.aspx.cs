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
using System.Collections.Generic;
using System.Web.Caching;
using System.Linq;

public partial class repo_pgShowPreview : System.Web.UI.Page
{
    clscommonfunedit objedit;
    DataSet dsdocdetails = new DataSet();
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

    protected void Page_Changed(object sender, EventArgs e)
    {
        int pageIndex = int.Parse((sender as LinkButton).CommandArgument);
        BinDocGrid(pageIndex);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "नामंजूर फेरफारांचे पूर्वावलोकन पाहणे";
                Page.Title = "नामंजूर फेरफारांचे पूर्वावलोकन पाहणे";
                if (Convert.ToString(Session["user_type"]) == "DBA")
                {
                    objedit.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlvillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census", "ccode,village_name", "ccode<>'' and ccode in (select distinct ccode from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where or_code1='4' and ref_no2='No' and (ccode,mut_no) in (select distinct ccode,mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tblpreview))", "village_name");
                    ddlvillage.Visible = true;
                    lblVillageName.Visible = true;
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

    private void PopulatePager(int recordCount, int currentPage)
    {
        double dblPageCount = (double)((decimal)recordCount / 10);
        int pageCount = (int)Math.Ceiling(dblPageCount);
        List<ListItem> pages = new List<ListItem>();
        if (pageCount > 0)
        {
            pages.Add(new ListItem("First", "1", currentPage > 1));
            for (int i = 1; i <= pageCount; i++)
            {
                pages.Add(new ListItem(i.ToString(), i.ToString(), i != currentPage));
            }
            pages.Add(new ListItem("Last", pageCount.ToString(), currentPage < pageCount));
        }
        rptPager.DataSource = pages;
        rptPager.DataBind();
    }

    private void BinDocGrid(int page_no)
    {
        DataSet dsdocdetails;

        if (Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "preview_Grid"] == null || Convert.ToString(Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "preview_Grid"]) == "")
        {

          
           
            dsdocdetails = objedit.funBindPreviewDetails(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]));
            // = objclscommonfunedit.FillGridViewCircle_count((string)Session["DatabaseName"], (string)Session["SchemaName"], ddlVillage.SelectedValue, ds_wadi);
            Cache.Add(Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "preview_Grid", dsdocdetails, null, Cache.NoAbsoluteExpiration, TimeSpan.FromMinutes(5), CacheItemPriority.Normal, null);
        }
        else
        {
            dsdocdetails = (DataSet)Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "preview_Grid"];
        }

        DataTable tempdt = dsdocdetails.Tables[0].Clone();
        foreach (DataRow dr in dsdocdetails.Tables[0].Select().Skip((page_no - 1) * 10).Take(10))
        {
            DataRow dr1 = tempdt.NewRow();
            dr1 = dr;
            tempdt.ImportRow(dr1);
        }       

      
      
        if (dsdocdetails != null && dsdocdetails.Tables[0].Rows.Count > 0)
        {
           // Session["dsdocdetails"] = dsdocdetails;
            lblmsg.Visible = false;
            grdviewDoc.Visible = true;
            grdviewDoc.DataSource = tempdt;
            grdviewDoc.DataBind();
            this.PopulatePager(dsdocdetails.Tables[0].Rows.Count, page_no);


        }
        else
        {
            grdviewDoc.Visible = false;
            lblmsg.Text = "सदर गावामध्ये पूर्वावलोकनाची माहिती उपलब्ध नाही....!!!!";
            lblmsg.Visible = true;

        }

        
    }

    protected void grdviewDoc_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Preview")
            {
                GridViewRow grdrw = grdviewDoc.Rows[Convert.ToInt32(e.CommandArgument)];

                int mut_no = Convert.ToInt32(((Label)grdrw.FindControl("lblmut_no")).Text);
                string pins = "";
                for (int i = 0; i < 9; i++)
                {
                    if (i == 0)
                    {
                        pins = ((Label)grdrw.FindControl("lblpin")).Text;
                    }
                    else
                    {
                        if (((Label)grdrw.FindControl("lblpin" + i)).Text != "")
                        {
                            pins +="#"+ ((Label)grdrw.FindControl("lblpin" + i)).Text;
                        }
                    }
                }

                string path_preview = "";
                path_preview = CreateDirectory_preview(Convert.ToString(Session["DistCode"]).Trim(), Session["TalukaCode"].ToString(), Convert.ToString(Session["ccode"]), mut_no);

                string sourceFile = path_preview +"\\" + pins.Trim().Replace("   ", "").Replace(" ", "") + "#.html";
                Session["preview_file_path"] = sourceFile;

                string popupScript = "window.open('view_preview.aspx')";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
                
            }
            else if (e.CommandName == "6")
            {
                GridViewRow grdrw = grdviewDoc.Rows[Convert.ToInt32(e.CommandArgument)];

                int mut_no = Convert.ToInt32(((Label)grdrw.FindControl("lblmut_no")).Text);
                Session["MutationDetail"] = mut_no;

                string popupScript = "window.open('CopyofReport_6D.aspx')";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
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

    public string CreateDirectory_preview(string district_code, string taluka_code, string ccode, int mut_no)
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath = @drive + "\\ROR_Preview\\" + Session["DistCode"].ToString().Trim() + "\\" + taluka_code + "\\" + ccode + "\\" + mut_no;

        if (!Directory.Exists(startPath.ToLower()))
        {
            Directory.CreateDirectory(startPath);
        }

        return startPath;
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
            BinDocGrid(1);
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



}