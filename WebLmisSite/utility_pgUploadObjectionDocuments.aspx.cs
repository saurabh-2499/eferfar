using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data;

public partial class utility_pgUploadObjectionDocuments : System.Web.UI.Page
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
            Cache[Page.Request.FilePath + "page_heading"] = "फेरफाराच्या हरकती संबंधी दस्तऐवज अपलोड करणे";

            if (Convert.ToString(Session["user_type"]) == "DBA")
            {
                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlvillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census", "ccode,village_name", "ccode<>''", "village_name");
                lblVillage.Visible = true;
                ddlvillage.Visible = true;
                fu1.Visible = false;
                btnUpload.Visible = false;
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
        obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlmut_no, Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct mut_no,mut_no", " ccode='" + Convert.ToString(Session["ccode"]) + "' and isobjection=true and mut_status_code='1' ", "mut_no::int");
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

        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Objection Documents\\" + Convert.ToString(ViewState["mut_no"]) + "\\";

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

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        if (ddlmut_no.SelectedIndex > 0 && Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) > 0)
        {
            if (fu1.HasFile)  //fileupload control contains a file  
            {
                try
                {

                    if (fu1.FileName.Split('.')[1].ToUpper() == "PNG" || fu1.FileName.Split('.')[1].ToUpper() == "JPEG" || fu1.FileName.Split('.')[1].ToUpper() == "PDF" || fu1.FileName.Split('.')[1].ToUpper() == "JPG")
                    { 
                        if (!IsFIleExist(CreateDirectory() + fu1.FileName))
                        {
                            if (Math.Round(Convert.ToDecimal(fu1.PostedFile.ContentLength / 1024), 0) <= 300)
                            {
                                fu1.SaveAs(CreateDirectory() + fu1.FileName);          // file path where you want to upload  
                                lblmsg.ForeColor = System.Drawing.Color.Green;
                                obj.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_objectionDocuments", "dist_code, taluka_code, ccode, mut_no, file_name, document_date ,sevarthid,user_type", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + fu1.FileName + "',now(),'" + Convert.ToString(Session["UserName"]) + "','" + Convert.ToString(Session["user_type"]).ToUpper()+"'");
                                lblmsg.Text = "File Uploaded Sucessfully !! ";// +Math.Round(Convert.ToDecimal(fu1.PostedFile.ContentLength / 1024), 0).ToString() + " kb";     // get the size of the uploaded file  

                                bindgrid();
                            }
                            else
                            {
                                lblmsg.ForeColor = System.Drawing.Color.Red;
                                lblmsg.Text = "File size should be less than 300KB";
                            }

                        }
                        else
                        {
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            lblmsg.Text = "File already exist.";
                        }
                    }
                    else
                    {
                        lblmsg.ForeColor = System.Drawing.Color.Red;
                        lblmsg.Text = "Upload only supports png,jpeg,jpg and pdf files";
                    }
                }
                catch (Exception ex)
                {
                    lblmsg.ForeColor = System.Drawing.Color.Red;
                    lblmsg.Text = "File Not Uploaded!!" + ex.Message.ToString();
                }
            }
            else
            {
                lblmsg.ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = "Please Select File and Upload Again";
            }
        }
        else
        {
            lblmsg.ForeColor = System.Drawing.Color.Red;
            lblmsg.Text = "Please Select mutation number before upload file";
        }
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

        //31-07-2025 if mut_no is present in objection_details but not in objection_documents then  talathi allow to upload docs 
        if ((string)Session["user_type"] == "T")
          {
            //  string noticedate = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "select count(notice_date) from (select ntc.notice_date,mut.mut_no from " + Convert.ToString(Session["SchemaName"]) + ".notice_names ntc  join " + Convert.ToString(Session["SchemaName"]) + ".mutregister mut on ntc.ccode=mut.ccode and ntc.mut_no=mut.mut_no  where ntc.ccode='" + Convert.ToString(Session["ccode"]) + "' and ntc.mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + "  and isobjection=true and mut_status_code='1')  ");
              //31-07-2025 if mut_no is present in objection_details but not in objection_documents then  talathi allow to upload docs 

              string objdate = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "select count(*) from (select ccode,mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and isobjection=true and (ccode,mut_no) not in (select ccode,mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_objectionDocuments where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and user_type='T')) as a  ");

              if (objdate != "0")
              {
                  btnUpload.Enabled=true;
                  fu1.Enabled = true;
              }
              else
              {
                  btnUpload.Enabled = false;
                  fu1.Enabled = false;
              }
          }
        else
          {
              btnUpload.Enabled = true;
              fu1.Enabled = true;
          }
    }

    void bindgrid()
    {
        DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_objectionDocuments", "dist_code, taluka_code, ccode, mut_no, file_name, document_date,sevarthid,case when user_type='C' then 'मंडळ अधिकारी' else case when user_type='T' then 'ग्राम महसूल अधिकारी' else '' end end as usertype", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])), "");

        grd1.DataSource = ds;
        grd1.DataBind();

        if (ds != null && ds.Tables[0].Select("sevarthid='"+Convert.ToString(Session["UserName"])+"'").Length>=5 )
        {
            fu1.Enabled = false;
            btnUpload.Enabled = false;
            lblmsg.ForeColor = System.Drawing.Color.Red;
            lblmsg.Text = "You can only upload 5 files for one mutation";
        }
        else
        {
           
                fu1.Enabled = true;
                btnUpload.Enabled = true;
           
        }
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
        lblmsg.ForeColor = System.Drawing.Color.Red;
        lblmsg.Text = "You can not delete this file.";
        return;
        if (Convert.ToString(Session["user_type"]) != "DBA")
        {

            String fileName = ((Label)grd1.Rows[grd1.SelectedIndex].FindControl("lblfilename")).Text;

            int cnt1 = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_checklist", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " ", "");
            if (cnt1 == 0)
            {


                int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_objectionDocuments", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'", "");
                if (cnt > 0)
                {
                    obj.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_objectionDocuments", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'");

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