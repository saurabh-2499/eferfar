using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Data.Common;
using Npgsql;

public partial class pgUpload : System.Web.UI.Page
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
            
            ViewState["mut_no"] = 0;
            // and mr.waras_vfvi_no>mv.waras_pending_mut_no_cnt

            if (Convert.ToString(Session["ccode"]).Trim() == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('गाव निवडा');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            if ((string)Session["user_type"] == "T")
            {
                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlmut_no, Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles AS mr ", "distinct mr.waras_vfvi_no,mr.waras_vfvi_no, mr.mut_no ", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' ", "mr.waras_vfvi_no::int");
              //  btnCODocSeen.Visible = false;
            //    btnSave.Visible = true;
                Cache[Page.Request.FilePath + "page_heading"] = "गाव नमुना ६ क - वारस नोंदवही अपलोड केलेले दस्तऐवज पहाणे";
            }
            else if ((string)Session["user_type"] == "C")
            {
                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlmut_no, Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles AS mr", "distinct mr.waras_vfvi_no,mr.waras_vfvi_no, mr.mut_no", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' ", "mr.waras_vfvi_no::int");

                //btnCODocSeen.Visible = true;
                //btnSave.Visible = false;
                Cache[Page.Request.FilePath + "page_heading"] = "गाव नमुना ६ क - वारस नोंदवही अपलोड केलेले दस्तऐवज पहाणे";
            }

           
        }
    }

    public string CreateDirectory()
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\6C Case Files\\" + Convert.ToString(ViewState["mut_no"]) + "\\";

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

        lblmutcnt.Visible = false;
        lblmutnm.Visible = false;
        if (ddlmut_no.SelectedIndex > 0)
        {
            ViewState["mut_no"] = Convert.ToInt32(ddlmut_no.SelectedValue);

            // below we check whether mut_no which having non zero value means mut_no<>'0'
            int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "distinct mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and mut_no<>'0'", "");
            if (cnt > 0)
            {
                //          btnUpload.Enabled = true;
                lblmutcnt.Text = cnt.ToString();
                lblmutcnt.Visible = true;
                lblmutnm.Visible = true;
            }
          

            bindgrid();//function call to fill gridview
        }
        else
        {
            ViewState["mut_no"] = 0;
        }
    }

    void bindgrid()
    {
        if (Convert.ToString(ViewState["mut_no"]) != string.Empty)
        {
            DataSet ds = new DataSet();
            if ((string)Session["user_type"] == "T")
            {
                 ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles as mr","mr.dist_code, mr.taluka_code, mr.ccode, mr.waras_vfvi_no, file_name, mr.file_time, mr.talathi_sevarthid", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' and mr.waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + "", "");
            }
            else
                if ((string)Session["user_type"] == "C")
                {
                     //ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name, file_time,talathi_sevarthid,waras_vfvi_no,'' as check", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and  talathi_remark<>''", "");
                    ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles as mr"," mr.dist_code, mr.taluka_code, mr.ccode, mr.waras_vfvi_no, file_name, mr.file_time, mr.talathi_sevarthid", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' and mr.waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + "", "");
                }

            if (ds.Tables[0].Rows.Count > 0)
            {
                grd1.DataSource = ds;
                grd1.DataBind();

                Session["6k_warasfiles"] = ds;
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही...');</script>";
                   ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                   return;
            }
        }
    }
    
    protected void grd1_SelectedIndexChanged(object sender, EventArgs e)
    {
      
        //code to get selected file path and attach to path session
        String fileName = ((Label)grd1.Rows[grd1.SelectedIndex].FindControl("lblfilename")).Text;


        Session["viewdocpath"] = CreateDirectory() + fileName;
        ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=800,width=800,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgviewdoc.aspx"));
        
       


       
    }
     
    
    
    
}