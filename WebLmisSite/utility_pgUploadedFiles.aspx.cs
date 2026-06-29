using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;

public partial class utility_pgUploadedFiles : System.Web.UI.Page
{
    clsCommonFunction obj;

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ////base.OnPreInit(e);

        //  Page.Theme = Session["theme"].ToString();

        //base.OnPreInit(e);
        if ((string)Session["user_type"] == "C")
        {
            if (this.Page.Master.ToString() != "ASP.circlemaster_master")
                this.Page.MasterPageFile = "~/circlemaster.master";
        }

         if ((string)Session["user_type"] == "DBA")
        {
            if (this.Page.Master.ToString() != "ASP.copy_of_innermaster_master")
                this.Page.MasterPageFile = " ~/Copy of InnerMaster.master";
        }      


        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Response.Cache.SetNoStore();
    }

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        obj = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Cache[Page.Request.FilePath + "page_heading"] = "फेरफारा संबंधी अपलोडेड दस्तऐवज पाहणे";

            if (Convert.ToString(Session["user_type"]) == "DBA")
            {
                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlvillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census", "ccode,village_name", "ccode<>''", "village_name");
                lblVillage.Visible = true;
                ddlvillage.Visible = true;
               
            }
            else
            {
                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlvillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as a join " + Convert.ToString(Session["SchemaName"]) + ".m_officermast as b on a.ccode=b.ccode", "a.ccode,a.village_name", "b.username='" + Convert.ToString(Session["UserName"]) + "'", "village_name");
           
            }
            
            if (Convert.ToString(Session["SchemaName"]) != "")
            {
                BindDocdropdown();
                }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> alert('कृपया, गाव निवडा.');</script>", "utility_pgDocument.aspx"));
                return;
            }
            
        }
    }
    private void BindDocdropdown()
    {
        obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlmut_no, Convert.ToString(Session["SchemaName"]) + ".mutregister AS mr join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mr.ccode=mv.ccode join " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi as mk on mr.ccode=mk.ccode and mr.mut_no=mk.mut_no", "distinct mr.mut_no,mr.mut_no", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' and mr.mut_status_code=0 and mr.mut_no>mv.pending_mut_no_cnt and mk.or_code4 not in (0,1) and mr.mut_no not in ( SELECT  mut_no  FROM " + Convert.ToString(Session["SchemaName"]) + ".tbl_155_order_mutattions where ccode='" + Convert.ToString(Session["ccode"]) + "' )", "mr.mut_no::int");
        ViewState["mut_no"] = 0; 
    }

    protected void ddlvillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Session["ccode"] = ddlvillage.SelectedValue.ToString();
            BindDocdropdown();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "alert('" + error + "');";
            ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> " + popupScript + "</script>", "utility_pgDocument.aspx"));
               
        }
    }

    public string CreateDirectory()
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + Convert.ToString(ViewState["mut_no"]) + "\\";

        if (!Directory.Exists(startPath.ToLower()))
            Directory.CreateDirectory(startPath);
        return startPath;
    }

    public bool IsFIleExist(string path)
    {
        if (File.Exists(path.ToLower()))
            return true;
        else
            return false;
    }

 
    protected void ddlmut_no_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblmsg.Text = "";
        grd1.DataSource = null;
        grd1.DataBind();

        if (ddlmut_no.SelectedIndex > 0)
        {
            ViewState["mut_no"] = Convert.ToInt32(ddlmut_no.SelectedValue);
            bindgrid();
        }
        else
        {
            ViewState["mut_no"] = 0;
        }
    }

    void bindgrid()
    {
        DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name, timestatus,sevarthid", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])), "");

        grd1.DataSource = ds;
        grd1.DataBind();

       
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        int rno = 0;

        int rowcount = grd1.Rows.Count;

        while (rowcount > 0)
        {
            if (((CheckBox)grd1.Rows[rno].FindControl("CheckBox1")).Checked)
            {
                Session["docpath"] = CreateDirectory() + ((Label)grd1.Rows[rno].FindControl("lblfilename")).Text;
            }
            rno++;
            rowcount--;
        }


        ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));

    }
    protected void grd1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Convert.ToString(Session["user_type"]) != "DBA")
        {

            String fileName = ((Label)grd1.Rows[grd1.SelectedIndex].FindControl("lblfilename")).Text;

            int cnt1 = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_checklist", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " ", "");
            if (cnt1 == 0)
            {


                int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'", "");
                if (cnt > 0)
                {
                    obj.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'");

                    if (File.Exists(CreateDirectory() + fileName))
                        File.Delete(CreateDirectory() + fileName);

                    bindgrid();
                }
                else
                {
                    lblmsg.ForeColor = System.Drawing.Color.Red;
                    lblmsg.Text = "This file is not uploaded by you, so you can not delete this file.";
                }
            }
            else
            {
                lblmsg.ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = "Circle officer already initiated certification process of this mutation so you can not delete this file.";
            }
        }
        else
        {
            lblmsg.ForeColor = System.Drawing.Color.Red;
            lblmsg.Text = "This file is not uploaded by you, so you can not delete this file.";
        }
    }
}