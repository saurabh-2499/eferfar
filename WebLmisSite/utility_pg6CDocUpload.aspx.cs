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
    protected void Page_Load(object sender, EventArgs e){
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
                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlmut_no, Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister AS mr join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mr.ccode=mv.ccode join " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi as mk on mr.ccode=mk.ccode and mr.waras_vfvi_no=mk.waras_vfvi_no", "distinct mr.waras_vfvi_no,mr.waras_vfvi_no", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' and mr.mut_status_code=1  and mk.or_code4 in (0,1) and  mr.mut_no =0  and mr.waras_vfvi_no not in ( select waras_vfvi_no from  " + Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles WHERE ccode='" + Convert.ToString(Session["ccode"]) + "' and  talathi_remark<>'' and  document_upload_decl<> false  )  ", "mr.waras_vfvi_no::int");
                btnCODocSeen.Visible = false;
                btnSave.Visible = true;
                Cache[Page.Request.FilePath + "page_heading"] = "गाव नमुना ६ क - वारस नोंदवही संबंधी वारसाचा स्थानिक चौकशी अहवाल व संबंधित इतर दस्तऐवज अपलोड करणे/पहाणे";
            }
            else if ((string)Session["user_type"] == "C")
            {
                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlmut_no, Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister AS mr join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mr.ccode=mv.ccode join " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi as mk on mr.ccode=mk.ccode and mr.waras_vfvi_no=mk.waras_vfvi_no", "distinct mr.waras_vfvi_no,mr.waras_vfvi_no", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' and mr.mut_status_code=1  and mk.or_code4 in (0,1) and  mr.mut_no =0  and mr.waras_vfvi_no  in ( select waras_vfvi_no from  " + Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles WHERE ccode='" + Convert.ToString(Session["ccode"]) + "' and  talathi_remark<>'' and  document_upload_decl<> false and circle_remark='' and document_seen_status=false  )  ", "mr.waras_vfvi_no::int");

                btnCODocSeen.Visible = true;
                btnSave.Visible = false;
                Cache[Page.Request.FilePath + "page_heading"] = "गाव नमुना ६ क - वारस नोंदवही संबंधी दस्तऐवज अपलोड करणे/पहाणे";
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
                            if (Math.Round(Convert.ToDecimal(fu1.PostedFile.ContentLength / 1024), 0) <= 500)
                            {
                                fu1.SaveAs(CreateDirectory() + fu1.FileName);          // file path where you want to upload 


                                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
                                using (DbConnection connection = new NpgsqlConnection(_connectionString))
                                {
                                    connection.Open();
                                    DbTransaction dbTransaction;
                                    using (dbTransaction = connection.BeginTransaction())
                                    {
                                        DbCommand dbCommand;
                                        using (dbCommand = connection.CreateCommand())
                                        {
                                            dbCommand.Transaction = dbTransaction;
                                            dbCommand.CommandType = CommandType.StoredProcedure;
                                            //-----
                                            try
                                            {
                                                
                                             //   lblmsg.ForeColor = System.Drawing.Color.Green;
                                                obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, waras_vfvi_no, file_name, file_time,talathi_sevarthid,document_upload_role,document_status", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + fu1.FileName + "',now(),'" + Convert.ToString(Session["UserName"]) + "','" + (string)Session["user_type"] + "',1", Convert.ToString(Session["UserName"]), ref dbCommand);
                                             //   lblmsg.Text = "File Uploaded Sucessfully !! ";// +Math.Round(Convert.ToDecimal(fu1.PostedFile.ContentLength / 1024), 0).ToString() + " kb";     // get the size of the uploaded file  

                                                string popupScript = "<script language='javascript'>alert('File Uploaded Sucessfully..!!');</script>";
                                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                                dbTransaction.Commit();
                                                btnSave.Enabled = true;
                                                bindgrid();
                                            }
                                            catch (Exception ex)
                                            {
                                                ExceptionHandling excpt = new ExceptionHandling();
                                                if (Session["UserName"] != null)
                                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                                else
                                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                                // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
                                                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                            }
                                        }
                                    }
                                    connection.Close();
                                }


                            }
                            else
                            {
                                //lblmsg.ForeColor = System.Drawing.Color.Red;
                                //lblmsg.Text = "File size should be less than 300KB";

                                string popupScript = "<script language='javascript'>alert('File size should be less than 500KB');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }

                        }
                        else
                        {
                            //lblmsg.ForeColor = System.Drawing.Color.Red;
                            //lblmsg.Text = "File already exist.";

                            string popupScript = "<script language='javascript'>alert('File already exist.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                    }
                    else
                    {
                        //lblmsg.ForeColor = System.Drawing.Color.Red;
                        //lblmsg.Text = "Upload only supports png,jpeg,jpg and pdf files";

                        string popupScript = "<script language='javascript'>alert('Upload only supports png,jpeg,jpg and pdf files.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    //lblmsg.ForeColor = System.Drawing.Color.Red;
                    //lblmsg.Text = "File Not Uploaded!!" + ex.Message.ToString();

                    string popupScript = "<script language='javascript'>alert('File Not Uploaded.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
            else
            {
                //lblmsg.ForeColor = System.Drawing.Color.Red;
                //lblmsg.Text = "Please Select File and Upload Again";

                string popupScript = "<script language='javascript'>alert('Please Select File and Upload Again.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
        else
        {
            //lblmsg.ForeColor = System.Drawing.Color.Red;
            //lblmsg.Text = "Please Select mutation number before upload file";

            string popupScript = "<script language='javascript'>alert('Please Select mutation number before upload file.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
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

             int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "distinct count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and document_status=0 ", "");
            if (cnt > 0)
            {

                bindgrid();
                btnUpload.Enabled = true;
            }
            else
            {
                btnUpload.Enabled = false;
                string popupScript = "<script language='javascript'>alert('ग्राम महसूल अधिकारी यांनी गाव नमुना ६ क - वारस नोंदवही संबंधी मृत्यू दाखल्याची सत्यप्रत व इतर दस्तऐवज अपलोड करणे आवश्यक आहे. त्यानंतरच वारस पंचानाम्याचे कागदपत्राचे दस्तऐवज अपलोड करता येइल याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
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
                 ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name, file_time,talathi_sevarthid,waras_vfvi_no,'' as check", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and document_status=1 ", "");
            }
            else
                if ((string)Session["user_type"] == "C")
                {
                     //ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name, file_time,talathi_sevarthid,waras_vfvi_no,'' as check", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and  talathi_remark<>''", "");
                    ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name, file_time,talathi_sevarthid,waras_vfvi_no,'' as check", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + "", "");
                }

            grd1.DataSource = ds;
            grd1.DataBind();

            Session["ds"] = ds;

            if (ds != null && ds.Tables[0].Select("talathi_sevarthid='" + Convert.ToString(Session["UserName"]) + "'").Length >= 10)
            {
                fu1.Enabled = false;
                btnUpload.Enabled = false;
                //lblmsg.ForeColor = System.Drawing.Color.Red;
                //lblmsg.Text = "You can only upload 5 files for one mutation";

                string popupScript = "<script language='javascript'>alert('You can only upload 10 files for one mutation.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            else
            {
                btnSave.Enabled = true;
                fu1.Enabled = true;
                btnUpload.Enabled = true;

            }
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

                if ((string)Session["user_type"] == "C")
                {
                    chkConfirmdocumentSeen.Enabled = true;
                    chkConfirmdocumentSeen.Visible = true;
                    lblchkConfirm712Seen.Visible = true;
                }
                else if ((string)Session["user_type"] == "T")
                {
                    chkConfirmdocumentSeen.Enabled = false;
                    chkConfirmdocumentSeen.Visible = false;
                    lblchkConfirm712Seen.Visible = false;
                }

                ((DataSet)Session["ds"]).Tables[0].Rows[rno]["check"] = "Y";
            }
            rno++;
            rowcount--;
        }


        ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));

    }
    protected void grd1_SelectedIndexChanged(object sender, EventArgs e)
    {


        String fileName = ((Label)grd1.Rows[grd1.SelectedIndex].FindControl("lblfilename")).Text;

        int cnt1 = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_checklist", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " ", "");
        if (cnt1 == 0)
        {


            int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and talathi_sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'", "");
            if (cnt > 0)
            {
                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
                using (DbConnection connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    DbTransaction dbTransaction;
                    using (dbTransaction = connection.BeginTransaction())
                    {
                        DbCommand dbCommand;
                        using (dbCommand = connection.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction;
                            dbCommand.CommandType = CommandType.StoredProcedure;
                            //-----
                            try
                            {


                                obj.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and talathi_sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                dbTransaction.Commit();
                            }
                            catch (Exception ex)
                            {
                                ExceptionHandling excpt = new ExceptionHandling();
                                if (Session["UserName"] != null)
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                else
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
                                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                        }
                    }
                    connection.Close();
                }


                if (File.Exists(CreateDirectory() + fileName))
                    File.Delete(CreateDirectory() + fileName);

                bindgrid();
            }
            else
            {
                //lblmsg.ForeColor = System.Drawing.Color.Red;
                //lblmsg.Text = "This file is not uploaded by you, so you can not delete this file.";

                string popupScript = "<script language='javascript'>alert('This file is not uploaded by you, so you can not delete this file.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
        else
        {
            //lblmsg.ForeColor = System.Drawing.Color.Red;
            //lblmsg.Text = "Circle officer already initiated certification process of this mutation so you can not delete this file.";

            string popupScript = "<script language='javascript'>alert('Circle officer already initiated certification process of this mutation so you can not delete this file.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {

        if (ddlmut_no.SelectedIndex > 0)
        {
            ViewState["mut_no"] = Convert.ToInt32(ddlmut_no.SelectedValue);

            int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "distinct count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and document_status=0 ", "");
            if (cnt > 0)
            {

             
                btnUpload.Enabled = true;
            }
            else
            {
                btnUpload.Enabled = false;
                string popupScript = "<script language='javascript'>alert('ग्राम महसूल अधिकारी यांनी गाव नमुना ६ क - वारस नोंदवही संबंधी मृत्यू दाखल्याची सत्यप्रत व इतर दस्तऐवज अपलोड करणे आवश्यक आहे. त्यानंतरच वारस पंचानाम्याचे कागदपत्राचे दस्तऐवज अपलोड करता येइल याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }


            int cnt1 = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "distinct count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and document_status=1 ", "");
            if (cnt1 > 0)
            {


                btnUpload.Enabled = true;
            }
            else
            {
                btnUpload.Enabled = true;
                string popupScript = "<script language='javascript'>alert('ग्राम महसूल अधिकारी यांनी गाव नमुना ६ क - वारस नोंदवही संबंधी वारसाचा स्थानिक चौकशी अहवाल व संबंधित इतर दस्तऐवज अपलोड करणे आवश्यक आहे. त्यानंतरच काम संपल्याची घोषणा करणे करता येइल याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }

        if(Convert.ToString(txtTalathiRemark.Text.Trim()) == string.Empty)
        {
            string popupScript = "<script language='javascript'>alert('ग्राम महसूल अधिकारी शेरा भरणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }



        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
        using (DbConnection connection = new NpgsqlConnection(_connectionString))
        {
            connection.Open();
            DbTransaction dbTransaction;
            using (dbTransaction = connection.BeginTransaction())
            {
                DbCommand dbCommand;
                using (dbCommand = connection.CreateCommand())
                {
                    dbCommand.Transaction = dbTransaction;
                    dbCommand.CommandType = CommandType.StoredProcedure;
                    //-----
                    try
                    {
                        if (ViewState["mut_no"] != null && Convert.ToString(ViewState["mut_no"]) != string.Empty)
                        {

                            int file_upload_cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + "  and  file_name <> '' ", "");
                            if (file_upload_cnt > 0)
                            {
                              
                                obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", " talathi_remark ='" + Convert.ToString(txtTalathiRemark.Text.Trim()) + "' , document_upload_decl= true,document_upload_decl_date=now()", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + " and talathi_sevarthid='" + Convert.ToString(Session["UserName"]) + "'  and mut_no=0  ", ref dbCommand, (string)Session["UserName"]);
                              
                               dbTransaction.Commit();
                                txtTalathiRemark.Text = string.Empty; 
                                ViewState["mut_no"] = string.Empty;
                                grd1.DataSource = null;
                                grd1.DataBind();
                                // bindgrid();
                                // and mr.waras_vfvi_no>mv.waras_pending_mut_no_cnt
                                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlmut_no, Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister AS mr join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mr.ccode=mv.ccode join " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi as mk on mr.ccode=mk.ccode and mr.waras_vfvi_no=mk.waras_vfvi_no", "distinct mr.waras_vfvi_no,mr.waras_vfvi_no", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' and mr.mut_status_code=1  and mk.or_code4 in (0,1) and  mr.mut_no =0  and mr.waras_vfvi_no  in ( select waras_vfvi_no from  " + Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles WHERE ccode='" + Convert.ToString(Session["ccode"]) + "' and  talathi_remark ='' and  document_upload_decl= false  )  ", "mr.waras_vfvi_no::int");



                                string popupScript = "<script language='javascript'>alert('काम संपल्याची घोषणा करण्यात आली आहे.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('गाव नमुना ६ क - वारस नोंदवही संबंधी दस्तऐवज अपलोड करणे आवश्यक आहे.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                        else
                        {
                            string popupScript = "<script language='javascript'>alert('वारस नोंदवही क्रमांक निवडणे आवश्यक आहे.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        ExceptionHandling excpt = new ExceptionHandling();
                        if (Session["UserName"] != null)
                            Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        else
                            Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
                        string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                
                }
            }
            connection.Close();
        }
    }
    protected void chkConfirmdocumentSeen_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkConfirmdocumentSeen.Checked == true)
            {

                for (int i = 0; i < ((DataSet)Session["ds"]).Tables[0].Rows.Count; i++)
                //  for (int i = 0; i < grd1.Rows.Count; i++)
                {

                    //  CheckBox chk = (CheckBox)grd1.Rows[i].FindControl("chkselect");
                    //  if (chk.Checked == false)
                    if (((DataSet)Session["ds"]).Tables[0].Rows[i]["check"].ToString() != "Y")
                    {
                        chkConfirmdocumentSeen.Checked = false;
                        btnCODocSeen.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('सदर वारस नोंदवही क्रमांकासाठी फेरफारा संबंधी अपलोड केलेले सर्व दस्तऐवज बघणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
                txtTalathiRemark.Enabled = true;
                txtTalathiRemark.Visible = true;
                btnCODocSeen.Enabled = true;


            }
            else
            {
                txtTalathiRemark.Enabled = false;
                txtTalathiRemark.Visible = false;
                btnCODocSeen.Enabled = false;
                string popupScript = "<script language='javascript'>alert('सदर वारस नोंदवही क्रमांकासाठी फेरफारा संबंधी अपलोड केलेले सर्व दस्तऐवज बघणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

        }

        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnCODocSeen_Click(object sender, EventArgs e)
    {
        if (Convert.ToString(txtTalathiRemark.Text.Trim()) == string.Empty)
        {
            string popupScript = "<script language='javascript'>alert('शेरा भरणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }

        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
        using (DbConnection connection = new NpgsqlConnection(_connectionString))
        {
            connection.Open();
            DbTransaction dbTransaction;
            using (dbTransaction = connection.BeginTransaction())
            {
                DbCommand dbCommand;
                using (dbCommand = connection.CreateCommand())
                {
                    dbCommand.Transaction = dbTransaction;
                    dbCommand.CommandType = CommandType.StoredProcedure;
                    //-----
                    try
                    {
                        if (ViewState["mut_no"] != null && Convert.ToString(ViewState["mut_no"]) != string.Empty && Convert.ToInt32(ViewState["mut_no"]) != 0)
                        {

                            int file_upload_cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + "  and  file_name <> '' ", "");
                            if (file_upload_cnt > 0)
                            {
                               
                                    obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", " circle_remark ='" + Convert.ToString(txtTalathiRemark.Text.Trim()) + "' , document_seen_status= true,document_seen_date=now() , circle_sevarthid='" + Convert.ToString(Session["UserName"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no=" + Convert.ToInt64(Convert.ToString(ViewState["mut_no"])) + "   and mut_no=0  ", ref dbCommand, (string)Session["UserName"]);
                           
                                dbTransaction.Commit();
                                txtTalathiRemark.Text = string.Empty;
                                ViewState["mut_no"] = string.Empty;
                                grd1.DataSource = null;
                                grd1.DataBind();
                                // bindgrid();
                                // and mr.waras_vfvi_no>mv.waras_pending_mut_no_cnt
                                obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlmut_no, Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister AS mr join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mr.ccode=mv.ccode join " + Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_kharedi as mk on mr.ccode=mk.ccode and mr.waras_vfvi_no=mk.waras_vfvi_no", "distinct mr.waras_vfvi_no,mr.waras_vfvi_no", "mr.ccode='" + Convert.ToString(Session["ccode"]) + "' and mr.mut_status_code=1  and mk.or_code4 in (0,1) and  mr.mut_no =0  and mr.waras_vfvi_no  in ( select waras_vfvi_no from  " + Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles WHERE ccode='" + Convert.ToString(Session["ccode"]) + "' and  talathi_remark ='' and  document_upload_decl= false and circle_remark='' and document_seen_status=false   )  ", "mr.waras_vfvi_no::int");


                                btnCODocSeen.Enabled = false;
                                chkConfirmdocumentSeen.Checked = false;
                                string popupScript = "<script language='javascript'>alert('माहिती साठवली.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('गाव नमुना ६ क - वारस नोंदवही संबंधी दस्तऐवज ग्राम महसूल अधिकारी यांनी अपलोड करणे आवश्यक आहे.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                        else
                        {
                            string popupScript = "<script language='javascript'>alert('वारस नोंदवही क्रमांक निवडणे आवश्यक आहे.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }

                    }
                    catch (Exception ex)
                    {
                        ExceptionHandling excpt = new ExceptionHandling();
                        if (Session["UserName"] != null)
                            Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        else
                            Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
                        string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }

                }
            }
            connection.Close();
        }
    }
}