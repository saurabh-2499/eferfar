
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;
using Npgsql;
using System.Data.Common;
using System.IO.Compression;
using NIC.WebLMISLibrary;
using System.Drawing;
using System.Text;
using System.Web.Caching;
public partial class PDE_frm_khatedar_profile : System.Web.UI.Page
{
    PdeWebService.PdeEferfarWebserviceSoapClient pdeservice = new PdeWebService.PdeEferfarWebserviceSoapClient();
    protected void Page_Load(object sender, EventArgs e)
    {
        Cache[Page.Request.FilePath + "page_heading"] = "ई-हक्क प्रणालीमध्ये भरलेल्या खातेदारांची माहिती";
        if (!IsPostBack)
        {
            BindGrid();
        }
    }

    private void BindGrid()
    {
        string dist_code = Session["DistCode"].ToString().Trim();
            string tal_code = Session["TalukaCode"].ToString().Trim();
            string vil_code = Session["ccode"].ToString().Trim();
            try
            {
               
                DataSet ds = pdeservice.getKhatedarDetails(dist_code, tal_code, vil_code);

                gdvPDEKhatedarInfo.DataSource = ds;
                gdvPDEKhatedarInfo.DataBind();
                if (ds == null || ds.Tables[0].Rows.Count == 0)
                {
                    string popupscript = "alert('खातेदारांची माहिती उपलब्ध नाही.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                }
            }
            catch (Exception x)
            {
                string popupscript = "alert('PDE Service Error: " + x.Message.Replace("'", " ") + "' )";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);

                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                if (Session["UserName"] != null)
                    error = excpt.Setex(x, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                else
                    error = excpt.Setex(x, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                return;
            }
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
         int rno = 0;
         int rowcount = gdvPDEKhatedarInfo.Rows.Count;
            while (rowcount > 0)
            {
                CheckBox chk = (CheckBox)gdvPDEKhatedarInfo.Rows[rno].FindControl("CheckBox1");
                if (chk.Checked == true)
                {                  
                    ViewState["rowIndex"] = rno;
                    Button btn = (Button)gdvPDEKhatedarInfo.Rows[rno].FindControl("btnSave");
                    btn.Enabled = true;
                    LinkButton btn1 = (LinkButton)gdvPDEKhatedarInfo.Rows[rno].FindControl("btnDocuments");
                    btn1.Enabled = true;                    
                }
                else
                {
                    Button btn = (Button)gdvPDEKhatedarInfo.Rows[rno].FindControl("btnSave");
                    btn.Enabled = false;
                    LinkButton btn1 = (LinkButton)gdvPDEKhatedarInfo.Rows[rno].FindControl("btnDocuments");
                    btn1.Enabled = false;
                }
                rno++;
                rowcount--;
            }
    }

    protected void Save_Click(object sender, EventArgs e)
    {

    }

    protected void gdvCertify_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ViewAttachments")
        {
            string mimeType = string.Empty;       
           


            int i = Convert.ToInt32(e.CommandArgument);

            GridViewRow row = gdvPDEKhatedarInfo.Rows[i];

            Session["app_id"] = ((Label)row.FindControl("lblid")).Text;
           

            string dist_code = Session["DistCode"].ToString().Trim();
            string tal_code = Session["TalukaCode"].ToString().Trim();
            string vil_code = Session["ccode"].ToString().Trim();
            //   string id = lstViewApplns.SelectedValue.ToString();
             DataSet dsAllEntries = pdeservice.GetApplicationsByVillage(dist_code, tal_code, vil_code, "", "", "", "");
            if (dsAllEntries == null || dsAllEntries.Tables.Count == 0 || dsAllEntries.Tables[0].Rows.Count == 0)
            {
                string popupScript1 = "alert('PDE Service : माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                return;
            }

            if (dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'").Count() == 0)
            {
                string popupScript1 = "alert('सदर अर्जाची माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                return;
            }
           
            DataSet files = pdeservice.GetAttachedFilesDS(dist_code, tal_code, vil_code, Convert.ToString(Session["app_id"]), "", "", "", "", "");

            Session["files"] = files;

            if (files == null)
            {
                string popupScript1 = "alert('र्माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
               
                return;
            }
            // ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('frm_attachments.aspx');"));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "window.open('utility_frm_attachments.aspx'); ", true);





        }
        if (e.CommandName == "Save")
        {
            string popupScript1 = "alert('माहिती साठवली आहे.');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
            BindGrid();
        }
    }

}