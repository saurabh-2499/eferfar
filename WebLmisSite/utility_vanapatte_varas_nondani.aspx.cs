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
using System.Text.RegularExpressions;

public partial class utility_vapatte_varas_nondani : System.Web.UI.Page
{
    clsCommonFunction obj;
    clscommonfunedit objclscommonfunedit;
    clscommonfun clsfn;
    DataTable NewPurTable = new DataTable("tblVanpatte");

    DataTable tblTempvanpatte = new DataTable();
    clsvanapattevaras objvanpatte;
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
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        clsfn = new clscommonfun((clsUser)Session["User"]);
        objvanpatte = new clsvanapattevaras((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        lblmessage.Visible = false;
        if (!IsPostBack)
        {
            lblmsg.ForeColor = System.Drawing.Color.Maroon;
            lblmsg.Text = " इतर अधिकारातील वनपट्टे धारकांच्या नावास मान्यता घेणे.";
            if (Session["DataBaseName"] != null)
                Session["DatabaseName"] = Convert.ToString(Session["DataBaseName"]);
            if (Session["SchemaName"] != null)
                Session["SchemaName"] = Convert.ToString(Session["SchemaName"]);
            if (Session["ccode"] != null)
                Session["ccode"] = Convert.ToString(Session["ccode"]);
            if (Session["UserOprationType"] != null)
                ViewState["loginId"] = Convert.ToString(Session["UserOprationType"]).Split('#')[0];
            Session["ccode"] = Convert.ToString(Session["ccode"]);
            // DataSet ds = obj.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "distinct numeric_pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + (string)Session["ccode"] + "' and khata_no<>'500001' and marked<>'Y' and trim(fname)<>'हा ७/१२ रद्द झाला आहे' and (numeric_pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select numeric_pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7 where ccode ='" + (string)Session["ccode"] + "' and  marked<>'Y')", "");

            //obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlsurveyno, (string)Session["SchemaName"] + ".form7_khata", "distinct pin", "ccode='" + (string)Session["ccode"] + "'", "pin", "Pin", "Pin");
            // obj.funSetDropDownListSameTextValue(Convert.ToString(Session["DataBaseName"]), ref ddlsurveyno, (string)Session["SchemaName"] + ".form7_khata", "Distinct pin as pin", "ccode='" + (string)Session["ccode"] + "'", "pin");
            //   obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlothrrights, (string)Session["SchemaName"] + ".m_other_rights", "distinct  other_rights_code,other_rights_name", "", "other_rights_name", "other_rights_name", "other_rights_code");

            //DataSet ds1 = obj.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_other_rights ", "distinct  other_rights_code,other_rights_name ", "", "other_rights_name","","");

            Session["tblsummary"] = "";

        }


    }


    public void grd1__SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
    }
    public void grd1_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void grd1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    public void bindsurve()
    {
        DataSet ds1 = new DataSet();




        if (txtsurvey.Text == "")
        {

            lblmessage.Text = "कृपया सर्व्हे क्रमांक भरा व पुन्हा प्रयत्न करा.";
            txtsurvey.Focus();
            return;

        }
        if (ddlmut_no.SelectedItem.Text == "--निवडा--" || ddlmut_no.SelectedItem.Text.ToString().Contains("--निवडा--"))
        {
            lblmessage.Text = "कृपया फेरफार क्रमांक निवडा  व पुन्हा प्रयत्न करा.";
            ddlmut_no.Focus();
            return;
        }
        objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + txtsurvey.Text.ToString() + "'", "");
        ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + txtsurvey.Text + "'", "");

        gdvSurveySearch.Visible = true;
        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
        {
            // lblMsg.Visible = true;
            // lblMsg.Text = "सर्व्हे क्रमांक उपलब्ध नाही.";
        }
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {



        //LinkButton btnNew = (LinkButton)GridWarasfinal.FooterRow.FindControl("LinkButton7");
        //if (btnNew.Text == "साठवा")
        //{
        //    lblmessage.Text = "कृपया वनपट्टेधारक वारसांची माहिती योग्य भरा व नंतर साठवा या बटन वर क्लीक करा ...";
        //    lblmessage.Visible = true;
        //    return;
        //}
        if (ViewState["tblvanpatte_final"] != null)
        {
            tblTempvanpatte = ((DataTable)ViewState["tblvanpatte_final"]);
        }

        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
        try
        {
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (DbTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand dbCmd4;
                        using (dbCmd4 = connection.CreateCommand()) 
                        {
                            dbCmd4.Transaction = transaction;
                            dbCmd4.CommandType = CommandType.Text;
                            int mflag = 0;
                            int i4 = 0;
                            string strSurvey = string.Empty;
                            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);


                            string application_code = "";
                            int Application_id = 0;
                            if (Session["ccode"] != null || Session["ccode"] != "")
                            {
                                //  Application_id = objclscommonfunedit.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications ", " MAX(app_Serial) ", "   ccode='" + Session["ccode"] + "'", "");




                                int cnt = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications ", " count(*) ", "   ccode='" + Session["ccode"] + "'", "");

                                if (cnt > 0)
                                {
                                    Application_id = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications ", " MAX(COALESCE(app_serial,0,-1)) ", "   ccode='" + Session["ccode"] + "'", "");
                                }



                                Application_id = Application_id + 1;


                                string lgdcode = (string)obj.funReturnSingleValue("rcis_uni.eferfar_lgd_mapper", "lgd_code", "district_code='" + Convert.ToString(Session["DatabaseName"]) + "'   and ccode='" + (String)Session["ccode"] + "'", "lgd_code");
                                application_code = lgdcode + Convert.ToString(Application_id);

                                Session["vanpatteApp_serial"] = Application_id;
                            }
                            else
                            {
                                lblmessage.Text = "Plaese Select Village";
                                lblmessage.ForeColor = System.Drawing.Color.Red;
                                // lblmessage.Text = "File size should be less than 300KB";
                                lblmessage.Visible = true;
                                return;

                            }
                            // Save File And Insert into Vanapatte CAse files Table



                            chkconfirm.Visible = false;
                            btnsave.Visible = true;
                            btnsave.Enabled = true;
                            int rno = 0;

                            lblmessage.Visible = false;



                            if (fileupload.HasFile)  //fileupload control contains a file  
                            {
                                try
                                {

                                    //   string apllication_id = get_applicationcode();

                                    Session["Vanpatte_appid"] = application_code;

                                    if (fileupload.FileName.Split('.')[1].ToUpper() == "PNG" || fileupload.FileName.Split('.')[1].ToUpper() == "JPEG" || fileupload.FileName.Split('.')[1].ToUpper() == "PDF" || fileupload.FileName.Split('.')[1].ToUpper() == "JPG")
                                    {
                                        //if (!IsFIleExist(CreateDirectory() + fileupload.FileName))
                                        if (IsFIleExist(CreateDirectory() + Convert.ToString(application_code) + "." + fileupload.FileName.Split('.')[1]))
                                        {

                                            File.Move(CreateDirectory() + Convert.ToString(application_code) + "." + fileupload.FileName.Split('.')[1], CreateDirectory() + Convert.ToString(application_code) + "_OLD_" + Convert.ToString(System.DateTime.Now).Replace("/","").Replace("-","").Replace(":","") + "." + fileupload.FileName.Split('.')[1]);
                                           
                                        }

                                            if (Math.Round(Convert.ToDecimal(fileupload.PostedFile.ContentLength / 1024), 0) <= 500)
                                            {
                                                fileupload.SaveAs(CreateDirectory() + Convert.ToString(application_code) + "." + fileupload.FileName.Split('.')[1]);          // file path where you want to upload  
                                                lblmessage.ForeColor = System.Drawing.Color.Green;
                                                objclscommonfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles_vanpattedharak", "dist_code, taluka_code, ccode, application_id, file_name, timestatus,sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(application_code) + ",'" + Convert.ToString(application_code) + "." + fileupload.FileName.Split('.')[1] + "',now(),'" + Convert.ToString(Session["UserName"]) + "'", ref dbCmd4);
                                                lblmessage.Text = "File Uploaded Sucessfully !! ";// +Math.Round(Convert.ToDecimal(fileupload.PostedFile.ContentLength / 1024), 0).ToString() + " kb";     // get the size of the uploaded file  
                                                lblmessage.Visible = true;
                                                fileupload.Enabled = false;
                                                btnupload_file.Enabled = false;
                                                // bindgrid();
                                            }
                                            else
                                            {
                                                lblmessage.ForeColor = System.Drawing.Color.Red;
                                                lblmessage.Text = "File size should be less than 500KB";
                                                lblmessage.Visible = true;
                                                dbCmd4.Transaction.Rollback();
                                                return;

                                                // btnsave.Visible = false;
                                            }

                                       
                                    }
                                    else
                                    {
                                        lblmessage.ForeColor = System.Drawing.Color.Red;
                                        lblmessage.Text = "Upload only supports png,jpeg,jpg and pdf files";
                                        lblmessage.Visible = true;
                                        fileupload.Enabled = true;
                                        btnupload_file.Enabled = false;
                                        fileupload.Focus();
                                        dbCmd4.Transaction.Rollback();
                                        return;
                                        // btnsave.Visible = false;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    lblmessage.ForeColor = System.Drawing.Color.Red;
                                    lblmessage.Text = "File Not Uploaded!!" + ex.Message.ToString();
                                    lblmessage.Visible = true;
                                    dbCmd4.Transaction.Rollback();
                                    return;
                                    // btnsave.Visible = false;
                                }
                            }
                            else
                            {
                                lblmessage.ForeColor = System.Drawing.Color.Red;
                                lblmessage.Text = "Please Select File and Upload Again";
                                lblmessage.Visible = true;
                                dbCmd4.Transaction.Rollback();
                                return;
                                //  btnsave.Visible = false;
                            }





                            /// Insert VAnapattedharakData 

                            if (tblTempvanpatte != null || tblTempvanpatte.Rows.Count > 0)
                            {

                                int i = objvanpatte.funInsertVanpatte_dt((string)Session["DatabaseName"], (string)Session["SchemaName"], "Oright_forestlease_holder", tblTempvanpatte, Convert.ToString(application_code), ref dbCmd4);

                                string colname = "dist_code, taluka_code, ccode,app_Serial, mut_no, application_id, application_date, sevarthid";
                                string colvalue = " '" + (string)Session["DistCode"] + "' , '" + Convert.ToString(Session["TalukaCode"]) + "' , '" + Convert.ToString(Session["ccode"]) + "', '" + Session["vanpatteApp_serial"] + "', '" + Convert.ToString(Session["vanpatte_mut_no"]) + "' , '" + Convert.ToString(application_code) + "','now()' , '" + Convert.ToString(Session["UserName"]) + "' ";
                                // int k = objvanpatte.funInsertVanpatte_application(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]), "tbl_vanpattedharak_applications", colname, colvalue);
                                objclscommonfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_vanpattedharak_applications", colname, colvalue, ref dbCmd4);


                                if (i != 0)
                                {
                                    DataTable dt = new DataTable();

                                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                                    sb.Append("<script type = 'text/javascript'>");
                                    sb.Append("window.onload=function(){");
                                    sb.Append("alert('");
                                    sb.Append("सर्व माहिती यशस्वीरित्या साठवली आहे...");
                                    sb.Append("')};");
                                    sb.Append("</script>");
                                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());

                                    lblmessage.Text = "सर्व माहिती यशस्वीरित्या साठवली आहे...";
                                    ddlmut_no.SelectedIndex = 0;
                                    Gridsummary.DataSource = null;
                                    Gridsummary.DataBind();
                                    Gridsummary.Visible = false;
                                  //  btnsavegroup.Visible = false;
                                    btnsavegroup.Visible = false;
                                    ddlsubsurvey.SelectedIndex = 0;
                                    ddlsubsurvey.Enabled = false;
                                    ddlmut_no.Enabled = false;

                                    lblmessage.Visible = true;
                                    grvVars.DataSource = null;
                                    grvVars.DataBind();
                                    grvVars.Visible = false;
                                    GridWarasfinal.DataSource = dt;
                                    dbCmd4.Transaction.Commit();
                                    GridWarasfinal.DataBind();
                                    GridWarasfinal.Visible = false;
                                    gdvSurveySearch.DataSource = dt;
                                    gdvSurveySearch.DataBind();
                                    gdvSurveySearch.Visible = false;
                                    btnsave.Enabled = false;
                                    btnsave.Visible = false;
                                    txtsurvey.Text = "";
                                    lbl_selected_survey.Text = "";
                                    lbl_selected_survey.Visible = false;
                                    btnupload_file.Visible = false;
                                    lblDocuments.Visible = false;
                                    fileupload.Visible = false;
                                    ViewState["tblTempvanpatte"] = null;
                                    ViewState["tblvanpatte_final"] = null;
                                    
                                    Session["Vanpatte_appid"] = null;
                                    Session["vanpatteApp_serial"] = null;
                                    chkconfirm.Visible = false;
                                    // Button1.Visible = true;
                                }
                                else
                                {
                                    dbCmd4.Transaction.Rollback();
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        string popupScript = "<script language='javascript'>alert('updateRecord : " + ex.Message.Replace("'", " ") + " ');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                }
                connection.Close();
            }
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('updateRecord : " + ex.Message.Replace("'", " ") + " ');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }



    }

    protected void CreateTable(char type, DataTable dt1)
    {
        //dt.Columns.Clear();
        //dt.Columns.Add("usrno");
        //dt.Columns.Add("PartyNo");
        //dt.Columns.Add("fname");
        //dt.Columns.Add("mname");
        //dt.Columns.Add("lname");
        //dt.Columns.Add("topan_name");
        //dt.Columns.Add("buyer_age");
        //dt.Columns.Add("buyer_relation");
        //dt.Columns.Add("buyer_relation_class");
        //dt.Columns.Add("buyer_relation_status");
        //dt.Columns.Add("buyer_relation_status_code");
        //dt.Columns.Add("buyer_relation_death_date");
        //dt.Columns.Add("buyer_apk");
        //dt.Columns.Add("waraspname");



        dt1.Columns.Add("oldmutation_no");
        dt1.Columns.Add("mutation_no");
        dt1.Columns.Add("tenantname");
        dt1.Columns.Add("khata_no");
        dt1.Columns.Add("Conc_survey_no");

        dt1.Columns.Add("ccode");
        dt1.Columns.Add("pin");
        dt1.Columns.Add("pin1");

        dt1.Columns.Add("pin2");
        dt1.Columns.Add("pin3");
        dt1.Columns.Add("pin4");
        dt1.Columns.Add("pin5");
        dt1.Columns.Add("pin6");
        dt1.Columns.Add("pin7");
        dt1.Columns.Add("pin8");



        dt1.Columns.Add("waras_fname");
        dt1.Columns.Add("waras_mname");
        dt1.Columns.Add("waras_lname");
        dt1.Columns.Add("waras_topanname");
        dt1.Columns.Add("groupid");
        dt1.Columns.Add("usrno");



        if (type == 'P')
            Session["tblvanpatte"] = dt1;



    }
    private void FillgridDetails(char type)
    {
        //  lblMessage.Text = "";
        //customer.Fetch();

        if (type == 'P')
        {
            DataTable dtPurchaser = (DataTable)Session["tblvanpatte"];
            if (dtPurchaser != null && dtPurchaser.Rows.Count > 0)
            {
                GridWarasfinal.DataSource = dtPurchaser;
                GridWarasfinal.DataBind();
            }
            else
            {
                dtPurchaser.Rows.Add(dtPurchaser.NewRow());
                GridWarasfinal.DataSource = dtPurchaser;
                GridWarasfinal.DataBind();
                if (dtPurchaser.Rows.Count == 1) dtPurchaser.Rows.RemoveAt(0);
            }
        }


    }
    protected void edit_drp_selected_index_changed(object sender, EventArgs e)
    {

        //  DropDownList wardrp_mut_type = (DropDownList)GridWarasfinal.FooterRow.FindControl("Footer_drp_mut_type");

        btnsave.Enabled = true;

    }

    public string get_applicationcode()
    {
        string application_code = "";
        int Application_id = 0;
        if (Session["ccode"] != null || Session["ccode"] != "")
        {
            //  Application_id = objclscommonfunedit.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications ", " MAX(app_Serial) ", "   ccode='" + Session["ccode"] + "'", "");




            int cnt = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications ", " count(*) ", "   ccode='" + Session["ccode"] + "'", "");

            if (cnt > 0)
            {
                Application_id = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications ", " MAX(COALESCE(app_serial,0,-1)) ", "   ccode='" + Session["ccode"] + "'", "");
            }



            Application_id = Application_id + 1;


            string lgdcode = (string)obj.funReturnSingleValue("rcis_uni.eferfar_lgd_mapper", "lgd_code", "district_code='" + Convert.ToString(Session["DatabaseName"]) + "'   and ccode='" + (String)Session["ccode"] + "'", "lgd_code");
            application_code = lgdcode + Convert.ToString(Application_id);

            Session["vanpatteApp_serial"] = Application_id;
        }
        else
        {
            lblmessage.Text = "Plaese Select Village";

        }

        return application_code;

    }

    protected void btnupload_file_click(object sender, EventArgs e)
    {
        //fileupload 

        //   FileUpload fu1=(FileUpload)  grdVanpattedhark_nond.SelectedRow.FindControl("fileupload");







    }




    public string CreateDirectory()
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        //startPath = drive + @"Vanpattedharak\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Vanapatte_dharak Case Files\\" + Convert.ToString(Session["Vanpatte_appid"]) + "\\";
        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Vanapatte_dharak Case Files\\" + Convert.ToString(Session["Vanpatte_appid"]) + "\\";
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


    protected void chkwaras_no_CheckedChanged(object sender, EventArgs e)
    {
        GridWarasfinal.Visible = true;
        GridWarasfinal.Enabled = true;
        Gridsummary.Enabled = true;
        Gridsummary.Visible = true;
        string waras_fname = "";
        string waras_mname = "";
        string waras_lname = "";
        string waras_topanname = "";
        int rno = 0;
        DataTable dt1 = new DataTable();
        dt1.Columns.Add("oldmutation_no");
        dt1.Columns.Add("mutation_no");
        dt1.Columns.Add("tenantname");
        dt1.Columns.Add("khata_no");
        dt1.Columns.Add("Conc_survey_no");

        dt1.Columns.Add("ccode");
        dt1.Columns.Add("pin");
        dt1.Columns.Add("pin1");

        dt1.Columns.Add("pin2");
        dt1.Columns.Add("pin3");
        dt1.Columns.Add("pin4");
        dt1.Columns.Add("pin5");
        dt1.Columns.Add("pin6");
        dt1.Columns.Add("pin7");
        dt1.Columns.Add("pin8");
        dt1.Columns.Add("waras_fname");
        dt1.Columns.Add("waras_mname");
        dt1.Columns.Add("waras_lname");
        dt1.Columns.Add("waras_topanname");
        dt1.Columns.Add("Mut_type");
        dt1.Columns.Add("Mut_type_name");
        dt1.Columns.Add("orights_area");

        dt1.Columns.Add("groupid");
        dt1.Columns.Add("usrno");
        
        DataRow drow = dt1.NewRow();

        drow["ccode"] = "";
        drow["waras_fname"] = "";
        drow["waras_mname"] = "";
        drow["waras_lname"] = "";
        drow["waras_topanname"] = "";
        drow["pin"] = "";
        drow["pin1"] = "";
        drow["pin2"] = "";
        drow["pin3"] = "";
        drow["pin4"] = "";
        drow["pin5"] = "";
        drow["pin6"] = "";
        drow["pin7"] = "";
        drow["pin8"] = "";
        drow["mutation_no"] = "";
        drow["tenantname"] = "";
        drow["khata_no"] = "";
        drow["Conc_survey_no"] = "";
        drow["Mut_type"] = "";
        drow["Mut_type_name"] = "";
        drow["orights_area"] = "";
        drow["groupid"]="";
       drow["usrno"]="";
        dt1.Rows.Add(drow);
        int rowcount = GridWarasfinal.Rows.Count;

        if (rowcount <= 0)
        {
            GridWarasfinal.DataSource = dt1;
            GridWarasfinal.DataBind();

        }






        foreach (GridViewRow row1 in grvVars.Rows)
        {

            CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chkwaras_no");
            if (ChkBoxRows.Checked == true)
            {

                string conc_surveys = Session["conc_surveyNo"].ToString(), pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "";

                try
                {
                    string[] pins = conc_surveys.Split('/');
                    int i = 0;
                    foreach (string ss in pins)
                    {
                        if (i == 0)
                        {
                            pin = ss;
                        }
                        if (i == 1)
                        {
                            pin1 = ss;
                        }
                        if (i == 2)
                        {
                            pin2 = ss;
                        }
                        if (i == 3)
                        {
                            pin3 = ss;

                        }
                        if (i == 4)
                        {
                            pin4 = ss;
                        }
                        if (i == 5)
                        {
                            pin5 = ss;
                        }
                        if (i == 6)
                        {
                            pin6 = ss;
                        }
                        if (i == 7)
                        {
                            pin7 = ss;
                        }
                        if (i == 8)
                        {
                            pin8 = ss;
                        }
                        i++;
                    }


                    Session["vanpatte_pin"] = pin;
                    Session["vanpatte_pin1"] = pin1;
                    Session["vanpatte_pin2"] = pin2;
                    Session["vanpatte_pin3"] = pin3;
                    Session["vanpatte_pin4"] = pin4;
                    Session["vanpatte_pin5"] = pin5;
                    Session["vanpatte_pin6"] = pin6;
                    Session["vanpatte_pin7"] = pin7;
                    Session["vanpatte_pin8"] = pin8;

                }
                catch (Exception ex)
                { }




                ViewState["rowIndex"] = rno;
                ChkBoxRows.Checked = true;

                String mut_no = ((Label)grvVars.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblmutNo1")).Text;
                Session["vanpatte_mut_no"] = mut_no;
                string tenantname = ((Label)grvVars.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("Labeltenant_name")).Text;
                Session["tenantname"] = tenantname;
                String oright_khataNo = ((Label)grvVars.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblmutNo1")).Text;
                //string[] str = tenantname.Split(' ');
                //if (str.Length > 0)
                //{
                //    waras_fname = str[0];
                //    waras_mname= str[1];
                //    waras_lname = str[2];
                //}

                TextBox txtNewFirstNames = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewFirstNameS");
                TextBox txtmnames = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtMiddleNameS");
                TextBox txtlastnamws = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewSurNameS");
                TextBox txtWarasTopanmae = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewTopanname");
                //   TextBox texArea = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtArea");




                txtNewFirstNames.Visible = true;
                txtmnames.Visible = true;
                txtlastnamws.Visible = true;
                txtWarasTopanmae.Visible = true;
                // texArea.Visible = true;
                //Label lblccode = (Label)GridWarasfinal.FooterRow.FindControl("lblccode");
                //lblccode.Text = (string)Session["ccode"]; lblccode.Visible = true;

                // txtNewAno.Visible = true;
                Label lblsurveyNo = (Label)GridWarasfinal.FooterRow.FindControl("lblsurveyNo");
                lblsurveyNo.Visible = true; lblsurveyNo.Text = conc_surveys;
                Label lblmutation_no = (Label)GridWarasfinal.FooterRow.FindControl("lblmutation_no");
                lblmutation_no.Text = (string)Session["vanpatte_mut_no"];
                lblmutation_no.Visible = true;

                Label lbloldmutation_no = (Label)GridWarasfinal.FooterRow.FindControl("lbloldmutation_no");

                Label lblMutation_type = (Label)GridWarasfinal.FooterRow.FindControl("footer_lbp_mut_type");

                lblMutation_type.Text = "वनपट्टेधारक";
                lblMutation_type.Visible = true;

                //drow["Mut_type"] = "110";
                //drow["Mut_type_name"] = "वनपट्टेधारक ";
                //lbn_Mut_Type.Text = "वनपट्टेधारक ";
                //lbn_Mut_Type.Visible = true;





                lbloldmutation_no.Text = (string)Session["vanpatte_mut_no"];
                lbloldmutation_no.Visible = true;
                Label lbloright_khata_no = (Label)GridWarasfinal.FooterRow.FindControl("lbloright_khata_no");
                lbloright_khata_no.Text = "";
                lbloright_khata_no.Visible = true;
                Label lblpin = (Label)GridWarasfinal.FooterRow.FindControl("lblpin");


                lblpin.Text = (String)Session["vanpatte_pin"];
                lblpin.Visible = true;

                Label lblpin1 = (Label)GridWarasfinal.FooterRow.FindControl("lblpin1");
                lblpin1.Text = (String)Session["vanpatte_pin1"];
                lblpin1.Visible = true;
                Label lblpin2 = (Label)GridWarasfinal.FooterRow.FindControl("lblpin2");
                lblpin2.Text = (String)Session["vanpatte_pin2"];
                lblpin2.Visible = true;
                Label lblpin3 = (Label)GridWarasfinal.FooterRow.FindControl("lblpin3");
                lblpin3.Text = (String)Session["vanpatte_pin3"];
                lblpin3.Visible = true;
                Label Labelpin4 = (Label)GridWarasfinal.FooterRow.FindControl("Labelpin4");
                Labelpin4.Text = (String)Session["vanpatte_pin4"];
                Labelpin4.Visible = true;
                Label Labelpin5 = (Label)GridWarasfinal.FooterRow.FindControl("Labelpin5");
                Labelpin5.Text = (String)Session["vanpatte_pin5"];
                Labelpin5.Visible = true;

                Label Labelpin6 = (Label)GridWarasfinal.FooterRow.FindControl("Labelpin6");
                Labelpin6.Text = (String)Session["vanpatte_pin6"];
                Labelpin6.Visible = true;
                Label Labelpin7 = (Label)GridWarasfinal.FooterRow.FindControl("Labelpin7");
                Labelpin7.Text = (String)Session["vanpatte_pin7"];
                Labelpin7.Visible = true;
                Label Labelpin8 = (Label)GridWarasfinal.FooterRow.FindControl("Labelpin8");
                Labelpin8.Text = (String)Session["vanpatte_pin8"];
                Labelpin8.Visible = true;
                Label Labeltenantname = (Label)GridWarasfinal.FooterRow.FindControl("Labeltenantname");
                Labeltenantname.Text = tenantname;
                Labeltenantname.Visible = true;
                //TextBox txtArea = (TextBox)GridWarasfinal.FooterRow.FindControl("txtArea");



                LinkButton btnsavecmd = (LinkButton)GridWarasfinal.FooterRow.FindControl("LinkButton7");
                btnsavecmd.Text = "साठवा";

                //if (GridWarasfinal.Rows.Count == 1)
                //{

                //    if (Convert.ToInt32(ViewState["rowIndex"]) == 0)
                //    {
                //        LinkButton btnupdatelink = ((LinkButton)GridWarasfinal.Rows[Convert.ToInt32(ViewState["rowIndex"]) ].FindControl("LinkButton8"));
                //        btnupdatelink.Visible = false;
                //    }
                //    else
                //    {
                //        LinkButton btnupdatelink = ((LinkButton)GridWarasfinal.Rows[Convert.ToInt32(ViewState["rowIndex"]) - 1].FindControl("LinkButton8"));
                //        btnupdatelink.Visible = false;
                //    }
                   
                //}
                //else
                //{
                //    LinkButton btnupdatelink = ((LinkButton)GridWarasfinal.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("LinkButton8"));
                //    btnupdatelink.Visible = false;
                //}
               



                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append("<script type = 'text/javascript'>");
                sb.Append("window.onload=function(){");
                sb.Append("alert('");
                sb.Append("सदर निवडलेल्या ग्रुपमधील सर्व वनपट्टेधारकांचे नाव भरा :  \r\n१. एकापेक्षा जास्त वनपट्टे धारकांचे नाव भरण्यासाठी नवीन या बटन वर क्लिक करा.   \r\n २. सर्व माहिती भरून झाल्यावर \"वनपट्टे धारकांचा ग्रुप तयार करा\"  या बटन वर क्लिक करा ");
                sb.Append("')};");
                sb.Append("</script>");
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());


                lblmsg1.Text = "सदर निवडलेल्या ग्रुपमधील सर्व वनपट्टेधारकांचे नाव भरा : १. एकापेक्षा जास्त वनपट्टे धारकांचे नाव भरण्यासाठी नवीन या बटन वर क्लिक करा.  <br/> २. सर्व माहिती भरून झाल्यावर \"वनपट्टे धारकांचा ग्रुप तयार करा\"  या बटन वर क्लिक करा ";
                lblmsg1.Visible = true;
                lblmsg1.ForeColor = System.Drawing.Color.Red;
                lblmidmsg.Visible = false;

            }
            rno++;
        }




        //  GridWarasfinal.DataSource = dt1;
        //  GridWarasfinal.DataBind();

        //DataSet other_rights = new DataSet();
        //if (Session["dataset_otherrights"] != null)
        //{
        //    other_rights = (DataSet)Session["dataset_otherrights"];

        //    DataTable dt = new DataTable();

        //}
    }

    protected void chksurvey_no_CheckedChanged(object sender, EventArgs e)
    {

        int rno = 0;

        grvVars.DataSource = "";
        grvVars.Visible = true;
        grvVars.Enabled = true;
        btnsave.Visible = false;
        chkconfirm.Visible = false;
        fileupload.Visible = false;
        lblDocuments.Visible = false;

        foreach (GridViewRow row1 in gdvSurveySearch.Rows)
        {
            CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chksurvey_no");
            if (ChkBoxRows.Checked == true)
            {
                ViewState["rowIndex"] = rno;
                ChkBoxRows.Checked = true;
                // DataRow drpins = dt_survey_list.NewRow();
                String pin = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin")).Text;
                String pin1 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin1")).Text;
                String pin2 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin2")).Text;
                String pin3 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin3")).Text;
                String pin4 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin4")).Text;
                String pin5 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin5")).Text;
                String pin6 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin6")).Text;
                String pin7 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin7")).Text;
                String pin8 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8")).Text;
                String tenant = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8")).Text;

                String surveyNo = "";
                string condition = "";

                condition += "a.other_rights_code ='25' ";
                if (Session["ccode"].ToString() != null)
                {
                    condition += " and ccode='" + Session["ccode"].ToString() + "' ";
                }
                if (pin != "" && pin != null)
                {
                    condition += " and pin='" + pin + "'";
                    surveyNo = pin;

                }
                if (pin1 != "" && pin != null)
                {
                    condition += "  and pin1='" + pin1 + "'";
                    surveyNo += "/" + pin1;
                }
                if (pin2 != "" && pin != null)
                {
                    condition += " and pin2='" + pin2 + "'";
                    surveyNo += "/" + pin2;
                }
                if (pin3 != "" && pin != null)
                {
                    condition += " and pin3='" + pin3 + "'";
                    surveyNo += "/" + pin3;
                }
                if (pin4 != "" && pin4 != null)
                {
                    condition += " and pin4='" + pin4 + "'";
                    surveyNo += "/" + pin4;
                }
                if (pin5 != "" && pin5 != null)
                {
                    condition += " and pin5='" + pin5 + "'"; surveyNo += "/" + pin5;

                }
                if (pin6 != "" && pin6 != null)
                {
                    condition += " and pin6='" + pin6 + "'"; surveyNo += "/" + pin6;
                }

                if (pin7 != "" && pin7 != null)
                {
                    condition += " and pin7='" + pin7 + "'"; surveyNo += "/" + pin7;
                }
                if (pin8 != "" && pin8 != null)
                {
                    condition += " and pin8='" + pin8 + "'"; surveyNo += "/" + pin8;
                }
                condition += " and a.marked <> 'Y' ";
                Session["vanpatte_pin"] = pin;
                Session["vanpatte_pin1"] = pin1;
                Session["vanpatte_pin2"] = pin2;
                Session["vanpatte_pin3"] = pin3;
                Session["vanpatte_pin4"] = pin4;
                Session["vanpatte_pin5"] = pin5;
                Session["vanpatte_pin6"] = pin6;
                Session["vanpatte_pin7"] = pin7;
                Session["vanpatte_pin8"] = pin8;
                Session["conc_surveyNo"] = surveyNo;

                DataSet ds1 = new DataSet();
                objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grvVars, (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code   and a.other_rights_sub_code=c.other_rights_sub_code ", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", condition, "");
                ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code ", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", condition, "");

                DataTable warasTab = new DataTable();
                Session["dataset_otherrights"] = ds1;

                if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
                {
                    // lblMsg.Visible = true;
                    // lblMsg.Text = "सर्व्हे क्रमांक उपलब्ध नाही.";
                }

            }
            rno++;
        }
    }

    string condition = "";
    //protected void chksurvey_no_CheckedChanged(object sender, EventArgs e)
    //{


    //}




    protected void chkconfirm_checkedchanged(object sender, EventArgs e)
    {

        if (chkconfirm.Checked)
        {
            foreach (GridViewRow gr in Gridsummary.Rows)
            {
                Label area = (Label)gr.FindControl("lblarea");
                TextBox Txtare = (TextBox)gr.FindControl("waras_itemtxtArea");
                if (area.Text.ToString().Trim() == "" && Txtare.Text.ToString().Trim() == "")
                {


                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.Append("<script type = 'text/javascript'>");
                    sb.Append("window.onload=function(){");
                    sb.Append("alert('");
                    sb.Append("कृपया वनपट्टेधारकांची क्षेत्राची माहिती बरोबर भरा...");
                    sb.Append("')};");
                    sb.Append("</script>");
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());

                    chkconfirm.Checked = false;
                    //lblmessage.Text = "कृपया वनपट्टेधारकांची क्षेत्राची माहिती बरोबर भरा.";
                    //lblmessage.Visible = true;
                    //Txtare.Visible = true;
                    Txtare.Focus();
                    return;

                }
               
            }
            lblDocuments.Visible = true;
            lblDocuments.Enabled = true;

            //btnsavegroup.Visible = true;
            //btnsavegroup.Enabled = true;
            fileupload.Visible = true;
            fileupload.Enabled = true;
            // btnupload_file.Visible = true;
            //btnupload_file.Enabled = true;
            GridWarasfinal.Enabled = false;
            //  gdvSurveySearch.Enabled = false;
            grvVars.Enabled = false;
            //  Button1.Visible = false;
            btnsave.Visible = true;
            btnsave.Enabled = true;
            lblmidmsg.Visible = false;
            lblmsg1.Visible = false;


            Gridsummary.Enabled = false;
           
        }
        else
        {
            lblDocuments.Visible = false;
            lblDocuments.Enabled = false;

            fileupload.Visible = false;
            fileupload.Enabled = false;
            btnupload_file.Visible = false;
            btnupload_file.Enabled = false;
            GridWarasfinal.Enabled = true;
            Gridsummary.Enabled = true;
            //  gdvSurveySearch.Enabled = false;
            grvVars.Enabled = true;
            //Button1.Visible = true;
            btnsave.Visible = false;
            btnsave.Enabled = false;
        }



    }
    protected void ddlmut_no_selectedIndexChanged(object sender, EventArgs e)
    {
        //grvVars.Visible = false;
        //grvVars.Enabled = true;
        ////  GridWarasfinal.Visible = false;
        //lbl_selected_survey.Text = "निवडलेला सर्व्हे क्र : " + txtsurvey.Text.ToString();
        //lbl_selected_survey.Visible = true;
        //chkconfirm.Checked = false;
        //grid_approved.Visible = false;
        //grid_approved.DataSource = null;
        //grid_approved.DataBind();

        //bindsurve();

        string cond = "";

        //16-03-2026
        cond += "a.other_rights_code in ('25') ";
        if (Session["ccode"].ToString() != null)
        {
            if (cond == "")
            {
                cond += " a.ccode='" + Session["ccode"].ToString() + "' ";
            }
            else
            {
                cond += " and a.ccode='" + Session["ccode"].ToString() + "' ";
            }
        }
        cond += " and mut_no='" + ddlmut_no.SelectedItem.Value.ToString() + "' ";
        cond += " and a.pin='" + txtsurvey.Text.ToString() + "' ";
        cond += "  and (ccode,mut_no::text,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenant_name) not in ((select distinct  ccode,mutation_no::text,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenantname from  " + (string)Session["SchemaName"] + ".oright_forestlease_holder  where ccode = '" + Session["ccode"].ToString() + "' and sdoflag='A')) ";
        grvVars.DataSource = "";
        grvVars.Visible = true;
        grvVars.Enabled = true;
        btnsave.Visible = false;
        chkconfirm.Visible = false;
        fileupload.Visible = false;
        lblDocuments.Visible = false;
        DataSet ds1 = new DataSet();
        objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grvVars, (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code   and a.other_rights_sub_code=c.other_rights_sub_code  ", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", cond, "");
        ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code  ", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", cond, "");

        DataTable warasTab = new DataTable();
        Session["dataset_otherrights"] = ds1;

        //16-03-2026
       // ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code ", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", cond, "");


    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
        grvVars.Visible = false;
        grvVars.Enabled = true;
        //  GridWarasfinal.Visible = false;
        lbl_selected_survey.Text = "निवडलेला सर्व्हे क्र : " + txtsurvey.Text.ToString();
        lbl_selected_survey.Visible = true;
        chkconfirm.Checked = false;
        grid_approved.Visible = false;
        grid_approved.DataSource = null;
        grid_approved.DataBind();

        bindsurve();
    }
    protected void gdvSurveySearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {



        try
        {
            gdvSurveySearch.PageIndex = e.NewPageIndex;
            bindsurve();
        }
        catch (Exception ex)
        { }

    }
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        Session["rno"] = e.NewSelectedIndex;
        int rno;
        rno = e.NewSelectedIndex;
    }



    protected void OnSelectedIndexChanged(object sender, EventArgs e)
    {
        Session["selected_row"] = gdvSurveySearch.SelectedRow;
        int slected_r = gdvSurveySearch.SelectedIndex;
        Label pin = (Label)gdvSurveySearch.SelectedRow.FindControl("pin");
        Label pin2 = (Label)gdvSurveySearch.SelectedRow.FindControl("pin2");
        Label pin3 = (Label)gdvSurveySearch.SelectedRow.FindControl("pin3");
        Label pin4 = (Label)gdvSurveySearch.SelectedRow.FindControl("pin4");
        Label pin5 = (Label)gdvSurveySearch.SelectedRow.FindControl("pin5");
        Label pin6 = (Label)gdvSurveySearch.SelectedRow.FindControl("pin6");


    }
    protected void grvVars_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {

    }
    protected void grvVars_RowEditing(object sender, GridViewEditEventArgs e)
    {

    }
    protected void grvVars_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void grvVars_RowDataBound(object sender, GridViewRowEventArgs e)
    {



    }
    protected void grvVars_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void grvVars_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {

    }
    protected void GridWarasfinal_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        return;
    }
    protected void GridWarasfinal_RowEditing(object sender, GridViewEditEventArgs e)
    {

       
       

    }
    protected void GridWarasfinal_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        //DataSet ds = new DataSet();

        //DataTable dt = (DataTable)ViewState["tblTempvanpatte"];
        //ds.Tables.Add(dt);

        //GridWarasfinal.EditIndex = Convert.ToInt32(e.CommandArgument);



        //GridWarasfinal.DataSource = ds;
        //GridWarasfinal.DataBind();


        DataTable dttemp = (DataTable)ViewState["tblTempvanpatte"];

        int rowIndex = Convert.ToInt32(e.RowIndex);
        GridViewRow row = GridWarasfinal.Rows[rowIndex];

        TextBox lblfname = (TextBox)row.FindControl("txtfname"); lblfname.Visible = false;
        TextBox lblmname = (TextBox)row.FindControl("waras_footertxtmname");
        TextBox txtlname1 = (TextBox)row.FindControl("txtlnameedit");
        TextBox lbltopanname = (TextBox)row.FindControl("txttopnaname");




        dttemp.Rows[rowIndex].SetField("waras_fname" /*columnName*/, lblfname.Text.ToString());
        dttemp.Rows[rowIndex].SetField("waras_mname" /*columnName*/, lblmname.Text.ToString());
        dttemp.Rows[rowIndex].SetField("waras_lname" /*columnName*/, txtlname1.Text.ToString());
        dttemp.Rows[rowIndex].SetField("waras_topanname" /*columnName*/, lbltopanname.Text.ToString());

        dttemp.AcceptChanges();
        //Label lblfname1 = (Label)row.FindControl("lbfname");
        //  lblfname1.Text = lblfname.Text.ToString();
        //  lblfname1.Visible = true;
        //Label lblmname1 = (Label)row.FindControl("lbmname");
        //lblmname1.Text = lblmname.Text.ToString();
        //lblmname1.Visible = true;
        //Label txtlname11 = (Label)row.FindControl("lblname"); txtlname11.Visible = true;
        //txtlname11.Text = txtlname1.Text.ToString();
        //Label lbltopanname1 = (Label)row.FindControl("lbtname"); lbltopanname1.Visible = true;
        //lbltopanname1.Text = lbltopanname.Text.ToString();
        lblfname.Visible = false;
        lblmname.Visible = false;
        txtlname1.Visible = false;
        lbltopanname.Visible = false;

        GridWarasfinal.DataSource = null;

        ViewState["tblTempvanpatte"] = dttemp;



        GridWarasfinal.DataSource = dttemp;
       // LinkButton updatelink = (LinkButton)row.FindControl("LinkButton5");
       // updatelink.Visible = false;

        GridWarasfinal.EditIndex = -1;
        GridWarasfinal.DataBind();
      
       
    }
    protected DataTable CreateTable()
    {

        //tblTempName.Columns.Add("partytype");
        if (tblTempvanpatte.Columns.Count == 0)
        {
            tblTempvanpatte.Columns.Add("appplication_no");
            tblTempvanpatte.Columns.Add("oldmutation_no");
            tblTempvanpatte.Columns.Add("mutation_no");
            tblTempvanpatte.Columns.Add("tenantname");
           
            tblTempvanpatte.Columns.Add("Conc_survey_no");
            tblTempvanpatte.Columns.Add("ccode");
            tblTempvanpatte.Columns.Add("pin");
            tblTempvanpatte.Columns.Add("pin1");
            tblTempvanpatte.Columns.Add("mut_type");
            tblTempvanpatte.Columns.Add("mut_type_subtype");
            tblTempvanpatte.Columns.Add("pin2");
            tblTempvanpatte.Columns.Add("pin3");
            tblTempvanpatte.Columns.Add("pin4");
            tblTempvanpatte.Columns.Add("pin5");
            tblTempvanpatte.Columns.Add("pin6");
            tblTempvanpatte.Columns.Add("pin7");
            tblTempvanpatte.Columns.Add("pin8");
            tblTempvanpatte.Columns.Add("waras_fname");
            tblTempvanpatte.Columns.Add("waras_mname");
            tblTempvanpatte.Columns.Add("waras_lname");
            tblTempvanpatte.Columns.Add("waras_topanname");
            tblTempvanpatte.Columns.Add("Mut_type");
            tblTempvanpatte.Columns.Add("Mut_type_name");
            tblTempvanpatte.Columns.Add("orights_area");
            tblTempvanpatte.Columns.Add("groupid");
            tblTempvanpatte.Columns.Add("usrno");
             tblTempvanpatte.Columns.Add("khata_no");

        }
        return tblTempvanpatte;

    }
    protected void GridWarasfinal_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        string lgdcode = (string)obj.funReturnSingleValue("rcis_uni.eferfar_lgd_mapper", "lgd_code", "district_code='" + Convert.ToString(Session["DatabaseName"]) + "'   and ccode='" + (String)Session["ccode"] + "'", "lgd_code");
        String appplication_no = "";




        if (e.CommandName.Equals("New"))
        {

            TextBox txtNewFirstName = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewFirstNameS");
            TextBox txtmname = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtMiddleNameS");
            TextBox txtlastnamw = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewSurNameS");
            TextBox txttopannamw = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewTopanname");
            // DropDownList drp = ((DropDownList)GridWarasfinal.FooterRow.FindControl("Footer_drp_mut_type"));
            LinkButton btnNew = (LinkButton)GridWarasfinal.FooterRow.FindControl("LinkButton7");

            Label lbn_Mut_Type = (Label)GridWarasfinal.FooterRow.FindControl("footer_lbp_mut_type");
            //  TextBox txtArea = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtArea");
            string str_area = ""; Double Area = 0.0;
            LinkButton btngroup = (LinkButton)GridWarasfinal.FooterRow.FindControl("btnsavegroup");



            if (btnNew.Text == "साठवा")
            {

               // chkconfirm.Visible = true;
                chkconfirm.Enabled = true;
              //  btngroup.Visible = true;
               // btngroup.Enabled = true;
                btnsavegroup.Visible = true;
                btnsavegroup.Enabled = true;

                if (txtNewFirstName.Text == "" || txtmname.Text == "" || txtlastnamw.Text == "")
                {
                    lblmessage.Text = "कृपया वनपट्टेधारकांची नावाची माहिती बरोबर भरा.";
                    lblmessage.Visible = true;
                    return;
                }
                string strtxtNewFirstName = Regex.IsMatch(txtNewFirstName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewFirstName.Text.Replace("'", "''");
                string strtxtNewMiddleName = Regex.IsMatch(txtmname.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtmname.Text.Replace("'", "''");
                string strtxtNewSurName = Regex.IsMatch(txtlastnamw.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtlastnamw.Text.Replace("'", "''");
                string strtxtNewtopanName = Regex.IsMatch(txttopannamw.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txttopannamw.Text.Replace("'", "''");
                // string strtxtNewArea = Regex.IsMatch(txtArea.Text, @"^\d{0,1,2,.}$") ? txtArea.Text.Replace("'", "''") : "Error";
                //  string strtxtNewArea = Regex.IsMatch(txtArea.Text, @"^[0-9०-९,.\s]{1,12}$") ? txtArea.Text.Replace("'", "''") : "Error";
                // ^(0|[1-9]\d*)                    //Regex.IsMatch(txtArea.Text, @"^[0-9०-९,.\s]{1,12}$") ? "Error" : txtArea.Text.Replace("'", "''");
                //if (txtArea.Text != "")
                //{
                //     Area = Convert.ToDouble( Regex.IsMatch(txtArea.Text, @"^[0-9०-९,.\s]{1,6}$") ? "Error" : txtArea.Text.Replace("'", "''"));

                //}

                if (strtxtNewFirstName.Contains("Error"))
                {


                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.Append("<script type = 'text/javascript'>");
                    sb.Append("window.onload=function(){");
                    sb.Append("alert('");
                    sb.Append("कृपया पहिले नावाची माहिती बरोबर भरा..");
                    sb.Append("')};");
                    sb.Append("</script>");
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());

                  //  lblmessage.Text = "कृपया पहिले नावाची माहिती बरोबर भरा..";
                    //lblmessage.Visible = true;
                    txtNewFirstName.Focus();
                    return;
                }

                if (strtxtNewMiddleName.Contains("Error"))
                {

                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.Append("<script type = 'text/javascript'>");
                    sb.Append("window.onload=function(){");
                    sb.Append("alert('");
                    sb.Append("कृपया मधले नावाची माहिती बरोबर भरा.. ");
                    sb.Append("')};");
                    sb.Append("</script>");
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());


                    //lblmessage.Text = "कृपया मधले नावाची माहिती बरोबर भरा..";
                    //lblmessage.Visible = true;
                    txtmname.Focus();
                    return;
                }
                if (strtxtNewSurName.Contains("Error"))
                {

                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.Append("<script type = 'text/javascript'>");
                    sb.Append("window.onload=function(){");
                    sb.Append("alert('");
                    sb.Append("कृपया आडनावाची माहिती बरोबर भरा.. ");
                    sb.Append("')};");
                    sb.Append("</script>");
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());


                    //lblmessage.Text = "कृपया आडनावाची माहिती बरोबर भरा..";
                    //lblmessage.Visible = true;
                    txtlastnamw.Focus();
                    return;
                }

                if (strtxtNewtopanName.Contains("Error"))
                {
                    lblmessage.Text = "कृपया टोपण नावाची माहिती बरोबर भरा..";
                    lblmessage.Visible = true;
                    txttopannamw.Focus();
                    return;
                }
                //if (strtxtNewArea.Contains("Error"))
                //{
                //    lblmessage.Text = "कृपया क्षेत्र माहिती बरोबर भरा..";
                //    lblmessage.Visible = true;
                //    txtArea.Focus();
                //    return;
                //}


                if (((DataTable)ViewState["tblTempvanpatte"]) == null)
                    CreateTable();
                else
                    tblTempvanpatte = ((DataTable)ViewState["tblTempvanpatte"]);

                string pin = ((Label)GridWarasfinal.FooterRow.FindControl("lblpin")).Text;
                string pin1 = ((Label)GridWarasfinal.FooterRow.FindControl("lblpin1")).Text;
                string pin2 = ((Label)GridWarasfinal.FooterRow.FindControl("lblpin2")).Text;
                string pin3 = ((Label)GridWarasfinal.FooterRow.FindControl("lblpin3")).Text;
                string pin4 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin4")).Text;
                string pin5 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin5")).Text;
                string pin6 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin6")).Text;
                string pin7 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin7")).Text;
                string pin8 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin8")).Text;

                pin = (string)Session["vanpatte_pin"];
                pin1 = (string)Session["vanpatte_pin1"];
                pin2 = (string)Session["vanpatte_pin2"];
                pin3 = (string)Session["vanpatte_pin3"];
                pin4 = (string)Session["vanpatte_pin4"];
                pin5 = (string)Session["vanpatte_pin5"];
                pin6 = (string)Session["vanpatte_pin6"];
                pin7 = (string)Session["vanpatte_pin7"];
                pin8 = (string)Session["vanpatte_pin8"];




                // String arr = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "  total_area_h ", " ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                // Double form7_area = Convert.ToDouble(arr);
                // string orrare = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".oright_forestlease_holder", "  COALESCE( sum(orights_area) ,0) ", " ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                // Double orightsArea = Convert.ToDouble(orrare);
                //Double temp_area = 0;
                // foreach (DataRow temp in NewPurTable.Rows)
                // {
                //     temp_area = temp_area + Convert.ToDouble(temp["orights_area"]);
                // }


                // if (form7_area < (orightsArea + temp_area + Convert.ToDouble(strtxtNewArea.ToString())))
                // {
                //     lblmessage.Text = "कृपया क्षेत्राची माहिती बरोबर भरा ... ";
                //     lblmessage.Visible = true;
                //     txtArea.Focus();
                //     return;
                // }
                // mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", "Mutation_no", " application_id='" + Vanpatte_appl_id + "' and b.ccode = '" + history.Ccode + "' and  replace(b.waras_fname||b.waras_mname||b.waras_lname||b.waras_topanname,' ','') Ilike  '%'||replace('" + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + "' ,' ','') ||'%' and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");


                DataRow drow = tblTempvanpatte.NewRow();

                drow["appplication_no"] = appplication_no;
                drow["ccode"] = (String)Session["ccode"];
                drow["waras_fname"] = strtxtNewFirstName;
                drow["waras_mname"] = strtxtNewMiddleName;
                drow["waras_lname"] = strtxtNewSurName;
                drow["waras_topanname"] = strtxtNewtopanName;
                drow["pin"] = pin;
                drow["pin1"] = pin1;
                drow["pin2"] = pin2;
                drow["pin3"] = pin3;
                drow["pin4"] = pin4;
                drow["pin5"] = pin5;
                drow["pin6"] = pin6;
                drow["pin7"] = pin7;
                drow["pin8"] = pin8;
                drow["mutation_no"] = ((Label)GridWarasfinal.FooterRow.FindControl("lblmutation_no")).Text;
                drow["tenantname"] = ((Label)GridWarasfinal.FooterRow.FindControl("Labeltenantname")).Text;
                drow["khata_no"] = ((Label)GridWarasfinal.FooterRow.FindControl("lbloright_khata_no")).Text;
                drow["Conc_survey_no"] = ((Label)GridWarasfinal.FooterRow.FindControl("lblsurveyNo")).Text;
                //   drow["orights_area"] = strtxtNewArea.ToString();


                drow["Mut_type"] = "72";
                drow["Mut_type_name"] = "वनपट्टेधारक";
                lbn_Mut_Type.Text = "वनपट्टेधारक";
                lbn_Mut_Type.Visible = true;

                //   drp.Visible = false;
                btnsave.Enabled = true;

                tblTempvanpatte.Rows.Add(drow);

                //Session["tblRORParty"] = (DataTable)NewRORParty;
                ViewState["tblTempvanpatte"] = (DataTable)tblTempvanpatte;
                GridWarasfinal.DataSource = tblTempvanpatte;
                GridWarasfinal.DataBind();

              //  btnsavegroup.Visible = true;
              //  btnsavegroup.Enabled = true;

                txtNewFirstName.Visible = false;
                txtmname.Visible = false;
                txtlastnamw.Visible = false;
                txttopannamw.Visible = false;
                //  txtArea.Visible = false;
                btnNew.Text = "नविन";
                //  drp.Visible = false;
                btnsave.Enabled = true;
                //    btnedit.Visible = true;
               // btngroup.Visible = true;
            }




            else
            {

                btnsave.Enabled = false;

                //     Label newccode =(Label)GridWarasfinal.FooterRow.FindControl("lblccode");
                TextBox txtNewFirstNamenewbtn = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewFirstNameS");
                TextBox txtmnamenewbtn = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtMiddleNameS");
                TextBox txtlastnamwnewbtn = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewSurNameS");
                TextBox txttopannamwnewbtn = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewTopanname");
                //  TextBox txtnewArea = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtArea");


                Label lbl_newpin = ((Label)GridWarasfinal.FooterRow.FindControl("lblpin"));
                Label lbl_newpin1 = ((Label)GridWarasfinal.FooterRow.FindControl("lblpin1"));
                Label lbl_newpin2 = ((Label)GridWarasfinal.FooterRow.FindControl("lblpin2"));
                Label lbl_newpin3 = ((Label)GridWarasfinal.FooterRow.FindControl("lblpin3"));
                Label lbl_newpin4 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin4"));
                Label lbl_newpin5 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin5"));
                Label lbl_newpin6 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin6"));
                Label lbl_newpin7 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin7"));
                Label lbl_newpin8 = ((Label)GridWarasfinal.FooterRow.FindControl("Labelpin8"));
                Label lblmutation_no = ((Label)GridWarasfinal.FooterRow.FindControl("lblmutation_no"));
                Label lbl_TenanatName = ((Label)GridWarasfinal.FooterRow.FindControl("Labeltenantname"));

                Label lbl_new_sno = ((Label)GridWarasfinal.FooterRow.FindControl("lblsurveyNo"));

                Label lbl_mut_type = ((Label)GridWarasfinal.FooterRow.FindControl("footer_lbp_mut_type"));
                //     DropDownList drp_mut_type = (DropDownList)GridWarasfinal.FooterRow.FindControl("Footer_drp_mut_type");

                //  obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref drp_mut_type, (string)Session["SchemaName"] + ".m_other_rights", "distinct  other_rights_code,other_rights_name", "", "other_rights_name", "other_rights_name", "other_rights_code");
                //  drp_mut_type.Visible = true;
                // drow["Mut_type"] = "110";
                //   drow["Mut_type_name"] = "वनपट्टेधारक ";
                // newccode.Visible = true;
                txtNewFirstNamenewbtn.Visible = true;
                txtmnamenewbtn.Visible = true;
                txtlastnamwnewbtn.Visible = true;
                txttopannamwnewbtn.Visible = true;
                // txtArea.Visible = true;
                lbl_newpin.Visible = true;
                lbl_newpin1.Visible = true;
                lbl_newpin2.Visible = true;
                lbl_newpin3.Visible = true;
                lbl_newpin4.Visible = true;
                lbl_newpin5.Visible = true;
                lbl_newpin6.Visible = true;
                lbl_newpin7.Visible = true;
                lbl_newpin8.Visible = true;
                lblmutation_no.Visible = true;
                lbl_TenanatName.Visible = true;
                lbl_new_sno.Visible = true;
                lbl_mut_type.Visible = true;
                //txtnewArea.Visible = true;
                lbl_new_sno.Text = Session["conc_surveyNo"].ToString();


                //  lbn_Mut_Type.Text = "वनपट्टेधारक ";
                // lbn_Mut_Type.Visible = true;
                lbl_mut_type.Text = "वनपट्टेधारक "; ;
                lbl_newpin.Text = (String)Session["vanpatte_pin"];
                lbl_newpin1.Text = (String)Session["vanpatte_pin1"];
                lbl_newpin2.Text = (String)Session["vanpatte_pin2"];
                lbl_newpin3.Text = (String)Session["vanpatte_pin3"];
                lbl_newpin4.Text = (String)Session["vanpatte_pin4"];
                lbl_newpin5.Text = (String)Session["vanpatte_pin5"];
                lbl_newpin6.Text = (String)Session["vanpatte_pin6"];
                lbl_newpin7.Text = (String)Session["vanpatte_pin7"];
                lbl_newpin8.Text = (String)Session["vanpatte_pin8"];
                lblmutation_no.Text = (string)Session["vanpatte_mut_no"];
                lbl_TenanatName.Text = (string)Session["tenantname"];
                //  lbl_new_sno.Visible = true;

                int maxCount = grvVars.Rows.Count;
                maxCount = maxCount + 1;
                // txtNewAno.Visible = true;

                btnNew.Text = "साठवा";
            }


        }
        else if (e.CommandName.Equals("update"))
        {
           
        }
        else if (e.CommandName.Equals("cancel"))
        {
            DataTable dttemp = (DataTable)ViewState["tblTempvanpatte"];
             
            GridWarasfinal.DataSource = dttemp;
            

            GridWarasfinal.EditIndex = -1;
            GridWarasfinal.DataBind();
        }
        else if (e.CommandName.Equals("Cancel"))
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            TextBox txtNewFirstNamenewbtn = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewFirstNameS");
            txtNewFirstNamenewbtn.Visible = false;
            TextBox txtmnamenewbtn = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtMiddleNameS");
            txtmnamenewbtn.Visible = false;
            TextBox txtlastnamwnewbtn = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewSurNameS"); txtlastnamwnewbtn.Visible = false;
            TextBox txttopannamwnewbtn = (TextBox)GridWarasfinal.FooterRow.FindControl("waras_footertxtNewTopanname"); txttopannamwnewbtn.Visible = false;

            DataTable dt3 = (DataTable)ViewState["tblTempvanpatte"];



            if (((DataTable)ViewState["tblTempvanpatte"]) == null)
                CreateTable();
            else
                tblTempvanpatte = ((DataTable)ViewState["tblTempvanpatte"]);

            if (tblTempvanpatte.Rows.Count > 0)
            {
                tblTempvanpatte.Rows[rowIndex].Delete();
            }

            GridWarasfinal.DataSource = tblTempvanpatte;
            GridWarasfinal.DataBind();

        }
        else if (e.CommandName.Equals("Edit"))
        {

            //if (GridWarasfinal.Rows.Count == 0)
            //{


            //    System.Text.StringBuilder sb = new System.Text.StringBuilder();
            //    sb.Append("<script type = 'text/javascript'>");
            //    sb.Append("window.onload=function(){");
            //    sb.Append("alert('");
            //    sb.Append("कृपया  नवीन या बटनावर क्लिक करा ... ");
            //    sb.Append("')};");
            //    sb.Append("</script>");
            //    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());


            //    //   lblmsg.Text = "कृपया  नवीन या बटनावर क्लिक करा ... ";


            //    GridWarasfinal.DataSource = (DataTable)ViewState["tblTempvanpatte"];
            //    GridWarasfinal.DataBind();
            //    return;
            //}

            //else
            //{

            //    int rowIndex = Convert.ToInt32(e.CommandArgument);
            //    GridViewRow row = GridWarasfinal.Rows[rowIndex];



            //    LinkButton btnedit = (LinkButton)row.FindControl("LinkButton8");
            //    if (btnedit.Text == "संपादन")
            //    {

            //        //TextBox txtNewFirstNamenewbtn = (TextBox)row.FindControl("TextBoxnewtenantname");
            //        // txtNewFirstNamenewbtn.Visible = false;
            //        // TextBox txtmnamenewbtn = (TextBox)row.FindControl("txtmutation_no");
            //        // txtmnamenewbtn.Visible = false;


            //        Label TextBoxnewtenantname = (Label)row.FindControl("TextBoxnewtenantname"); TextBoxnewtenantname.Visible = false;
            //        Label lblfname = (Label)row.FindControl("lblfname"); lblfname.Visible = false;
            //        Label lblmname = (Label)row.FindControl("lblmname"); lblmname.Visible = false;
            //        Label txtlname1 = (Label)row.FindControl("lbllastameb"); txtlname1.Visible = false;
            //        Label lbltopanname = (Label)row.FindControl("lbltopanname"); lbltopanname.Visible = false;


            //        TextBox txtlastnamwnewbtn = (TextBox)row.FindControl("TextBoxtenantname12"); txtlastnamwnewbtn.Visible = true;
            //        txtlastnamwnewbtn.Enabled = false;
            //        TextBox txttopannamwnewbtn = (TextBox)row.FindControl("waras_footertxtNewFirstNameS12"); txttopannamwnewbtn.Visible = true; txttopannamwnewbtn.Enabled = true;


            //        TextBox txtmname = (TextBox)row.FindControl("waras_footertxtMiddleNameS"); txtmname.Visible = true; txtmname.Enabled = true;
            //        TextBox txtlname = (TextBox)row.FindControl("txtlname"); txtlname.Visible = true; txtlname.Enabled = true;

            //        TextBox txtltxttopnaname = (TextBox)row.FindControl("waras_footertxtNewTopanname12"); txtltxttopnaname.Visible = true; txtltxttopnaname.Enabled = true;

            //       //  btnedit.Text = "साठवा";
            //        //btnedit.Visible = false;




            //    }
            //    else
            //    {


            //    }


            //}
        }
        else
        {




        }
    }

    public void bindapprovedapplicationgrid(string ccode, string sdoflag)
    {
        DataSet ds1 = new DataSet();

        string cols = " distinct a.application_id,a.approved_by,a.application_date,a.sdoflagdate,a.sevarthid,a.ccode,b.village_name,CASE a.sdoflag WHEN 'A' THEN 'Approved'  WHEN 'R' THEN 'Rejected'  WHEN '' THEN 'Pending' END SDO_flag ,CASE a.sdoflag WHEN 'R' THEN remark  ELSE 'Approved'  END remark , tenantname";
        string tablenm = (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications as a left join " + (string)Session["SchemaName"] + ".m_village_census b on a.ccode=b.ccode left join " + (string)Session["SchemaName"] + ".oright_forestlease_holder c on a.application_id=c.application_id and a.ccode=c.ccode";
        String cond = " a.ccode='" + ccode + "' and a.sdoflag='" + sdoflag + "' and a.sevarthid='" + Convert.ToString(Session["UserName"]) + "' and c.inserted_from='' ";
        // objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grdVanpattedhark_nond, (string)Session["SchemaName"] + ".Oright_forestlease_holder", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8","", " ");
        objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grid_approved, tablenm, cols, cond, " application_id ");
        //   and sevarthid='" + Convert.ToString(Session["UserName"])+ "'
        //  ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "", "");

        // grd.Visible = true;
        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
        {
            // lblMsg.Visible = true;
            // lblMsg.Text = "सर्व्हे क्रमांक उपलब्ध नाही.";
        }
        if (sdoflag == "R")
        {
            btnviewapprovedapplication.Text = "मंजूर झालेले अर्ज पहा";
            btnviewapprovedapplication.Visible = true;
        }
        else if (sdoflag == "A")
        {
            grid_approved.Visible = true;
            btnviewapprovedapplication.Text = "नामंजूर झालेले अर्ज पहा";
        }
    }
    protected void btnviewapprovedapplication_click(object sender, EventArgs e)
    {
        if ((String)Session["ccode"] == "" || (String)Session["ccode"] == null)
        {


            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("<script type = 'text/javascript'>");
            sb.Append("window.onload=function(){");
            sb.Append("alert('");
            sb.Append("कृपया कामाची सुरवात करण्यापूर्वी  गाव निवडा  ");
            sb.Append("')};");
            sb.Append("</script>");
            ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());
           // lblmsg.Text = "कृपया कामाची सुरवात करण्यापूर्वी  गाव निवडा ";
            return;
        }

        if (btnviewapprovedapplication.Text == "मंजूर झालेले अर्ज पहा")
        {
            GridWarasfinal.Visible = false;
            grvVars.Visible = false;

            gdvSurveySearch.Visible = false;
            bindapprovedapplicationgrid((String)Session["ccode"], "A");

            btnviewapprovedapplication.Text = "नामंजूर झालेले अर्ज पहा";

        }
        else
        {
            btnviewapprovedapplication.Text = "मंजूर झालेले अर्ज पहा";

            GridWarasfinal.Visible = false;
            grvVars.Visible = false;
            gdvSurveySearch.Visible = false;
            //bindapplicationgrid((String)Session["ccode"], "");
            bindapprovedapplicationgrid((String)Session["ccode"], "R");
        }


    }
    public void bindapplicationgrid(string ccode, string sdoflag)
    {
        DataSet ds1 = new DataSet();

        string cols = " distinct application_id,application_date,sdoflagdate,sevarthid,a.ccode,b.village_name, CASE sdoflag WHEN 'A' THEN 'Approved'  WHEN 'R' THEN 'Rejected'  WHEN '' THEN 'Pending' END SDO_flag ";
        string tablenm = (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications as a left join " + (string)Session["SchemaName"] + ".m_village_census b on a.ccode=b.ccode";
        String cond = " a.ccode='" + ccode + "' and sdoflag='" + sdoflag + "' and sevarthid='" + Convert.ToString(Session["UserName"]) + "' ";

        // objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grdVanpattedhark_nond, (string)Session["SchemaName"] + ".Oright_forestlease_holder", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8","", " ");
        objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grid_approved, tablenm, cols, cond, "");
        //  ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "", "");

        // grd.Visible = true;
        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
        {
            // lblMsg.Visible = true;
            // lblMsg.Text = "सर्व्हे क्रमांक उपलब्ध नाही.";
        }
        // vanpatte_applications.Visible = true;
        if (sdoflag == "")
        {
            btnviewapprovedapplication.Text = "मंजूर झालेले अर्ज पहा";
            btnviewapprovedapplication.Visible = true;

        }
    }
    protected void grvVars_SelectedIndexChanged(object sender, EventArgs e)
    {




    }
    protected void grvVars_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {


        grvVars.DataSource = "";
        grvVars.Visible = true;
        grvVars.Enabled = true;
        btnsave.Visible = false;
        chkconfirm.Visible = false;
        fileupload.Visible = false;
        lblDocuments.Visible = false;
        string cond = "";


        cond += "a.other_rights_code ='25' ";
        if (Session["ccode"].ToString() != null)
        {
            cond += " and ccode='" + Session["ccode"].ToString() + "' ";
        }
        cond += " and mut_no='" + ddlmut_no.SelectedItem.Value.ToString() + "' ";
        cond += " and pin='" + txtsurvey.Text.ToString() + "' ";
        grvVars.DataSource = "";
        grvVars.Visible = true;
        grvVars.Enabled = true;
        btnsave.Visible = false;
        chkconfirm.Visible = false;
        fileupload.Visible = false;
        lblDocuments.Visible = false;
        DataSet ds1 = new DataSet();
        objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grvVars, (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code   and a.other_rights_sub_code=c.other_rights_sub_code ", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", cond, "");


        grvVars.PageIndex = e.NewPageIndex;

        //try{
        //int rno = 0;

        //grvVars.DataSource = "";
        //grvVars.Visible = true;
        //grvVars.Enabled = true;
        //btnsave.Visible = false;
        //chkconfirm.Visible = false;
        //fileupload.Visible = false;
        //lblDocuments.Visible = false;
        //string condition = "";
        //foreach (GridViewRow row1 in gdvSurveySearch.Rows)
        //{
        //    CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chksurvey_no");
        //    if (ChkBoxRows.Checked == true)
        //    {
        //        ViewState["rowIndex"] = rno;
        //        ChkBoxRows.Checked = true;
        //        // DataRow drpins = dt_survey_list.NewRow();
        //        String pin = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin")).Text;
        //        String pin1 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin1")).Text;
        //        String pin2 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin2")).Text;
        //        String pin3 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin3")).Text;
        //        String pin4 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin4")).Text;
        //        String pin5 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin5")).Text;
        //        String pin6 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin6")).Text;
        //        String pin7 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin7")).Text;
        //        String pin8 = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8")).Text;
        //        String tenant = ((Label)gdvSurveySearch.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8")).Text;

        //        String surveyNo = "";
        //        condition = "";

        //        condition += "a.other_rights_code ='25' ";
        //        if (Session["ccode"].ToString() != null)
        //        {
        //            condition += " and ccode='" + Session["ccode"].ToString() + "' ";
        //        }
        //            if(pin!=""&&pin!=null)
        //            {
        //            condition+=" and pin='"+pin+"'";
        //            surveyNo = pin;

        //            }
        //            if (pin1 != "" && pin != null)
        //            {
        //                condition += "  and pin1='" + pin1 + "'";
        //                surveyNo += "/"+pin1;
        //            }
        //            if (pin2 != "" && pin != null)
        //            {
        //                condition += " and pin2='" + pin2 + "'";
        //                surveyNo += "/" + pin2;
        //            }
        //            if (pin3 != "" && pin != null)
        //            {
        //                condition += " and pin3='" + pin3 + "'";
        //                surveyNo += "/" + pin3;
        //            }
        //            if (pin4 != "" && pin4 != null)
        //            {
        //                condition += " and pin4='" + pin4 + "'";
        //                surveyNo += "/" + pin4;
        //            }
        //            if (pin5 != "" && pin5 != null)
        //            {
        //                condition += " and pin5='" + pin5 + "'"; surveyNo += "/" + pin5;

        //            }
        //            if (pin6 != "" && pin6 != null)
        //            {
        //                condition += " and pin6='" + pin6 + "'"; surveyNo += "/" + pin6;
        //            }

        //            if (pin7 != "" && pin7 != null)
        //            {
        //                condition += " and pin7='" + pin7 + "'"; surveyNo += "/" + pin7;
        //            }
        //            if (pin8 != "" && pin8 != null)
        //            {
        //                condition += " and pin8='" + pin8 + "'"; surveyNo += "/" + pin8;
        //            }
        //    }
        //    rno++;
        //}



        //           // DataSet ds1 = new DataSet();
        //            objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grvVars, (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code   and a.other_rights_sub_code=c.other_rights_sub_code ", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", condition, "");
        //           // ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code ", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", condition, "");

        //          //  DataTable warasTab = new DataTable();
        //         //   Session["dataset_otherrights"] = ds1;


        //  //  objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grvVars, (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", condition, "");

        //    grvVars.PageIndex = e.NewPageIndex;
        //    // DataSet ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_orights a left join " + (string)Session["SchemaName"] + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + (string)Session["SchemaName"] + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code", "a.other_rights_code othr_right_Code,a.other_rights_sub_code as other_rights_sub_code,a.mut_no as mut_no,a.tenant_name as tenant_name,b.other_rights_name ,other_rights_sub_name ", condition, "");

        //}
        //catch (Exception ex)
        //{ }
    }
    protected void txtsurvey_textChanged(object sender, EventArgs e)
    {
        //ddlmut_no.Items.Clear();
        //ddlmut_no.Enabled = true;
        //objvanpatte.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref ddlmut_no, "distinct mut_no,mut_no", "form7_orights", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + txtsurvey.Text.ToString() + "' ", " mut_no");
        ddlsubsurvey.Enabled = true;

        if (txtsurvey.Text.ToString().Trim() == "")
        {

            return;

        }

        grvVars.Visible = false;
        grvVars.Enabled = true;
        //  GridWarasfinal.Visible = false;
        lbl_selected_survey.Text = "निवडलेला सर्व्हे क्र : " + txtsurvey.Text.ToString();
        lbl_selected_survey.Visible = true;
        chkconfirm.Checked = false;
        grid_approved.Visible = false;
        grid_approved.DataSource = null;
        grid_approved.DataBind();
        ddlmut_no.Items.Clear();
        ddlmut_no.Enabled = false;
        grvVars.DataSource = null;
        grvVars.DataBind();
        ddlsubsurvey.Items.Clear();
        ddlsubsurvey.Enabled = true;
        btnviewapprovedapplication.Text = "मंजूर झालेले अर्ज पहा";

        string colname = "distinct  case when pin8 <>'' then   pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8 when  pin7<>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7 when pin6<>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6 when pin5 <>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5   when pin4<>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4 when pin3<>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3 when pin2<> '' then pin||'/'||pin1||'/'||pin2 when    pin1<>'' then pin||'/'||pin1 else pin end as suevey_no, case when pin8 <>'' then   pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7||'/'||pin8 when  pin7<>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6||'/'||pin7 when pin6<>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5||'/'||pin6 when pin5 <>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4||'/'||pin5   when pin4<>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3||'/'||pin4 when pin3<>'' then pin||'/'||pin1||'/'||pin2||'/'||pin3 when pin2<> '' then pin||'/'||pin1||'/'||pin2 when    pin1<>'' then pin||'/'||pin1 else pin end suevey_no ";
        objvanpatte.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref ddlsubsurvey, colname, "form7", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + txtsurvey.Text.ToString() + "' ", " suevey_no ");

    }
    protected void ddlsubsurvey_SelectedIndexChanged(object sender, EventArgs e)
    {

        String pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "";
        string[] pins = (ddlsubsurvey.SelectedItem.ToString()).Split('/');

        int k = 0;
        foreach (String temp in pins)
        {
            if (k == 0)
            {
                pin = temp;
            }
            if (k == 1)
            {
                pin1 = temp;
            }
            if (k == 2)
            {
                pin2 = temp;
            }
            if (k == 3)
            {
                pin3 = temp;
            }
            if (k == 4)
            {
                pin4 = temp;
            }
            if (k == 5)
            {
                pin5 = temp;
            }
            if (k == 6)
            {
                pin6 = temp;
            }
            if (k == 7)
            {
                pin7 = temp;
            }
            if (k == 8)
            {
                pin8 = temp;
            }
            k++;
        }
        ddlmut_no.Enabled = true;
        grvVars.DataSource = null;
        grvVars.DataBind();
        ddlmut_no.Items.Clear();
        ddlmut_no.Enabled = true;
        objvanpatte.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref ddlmut_no, "distinct mut_no,mut_no", "form7_orights", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin2='" + pin2 + "'  and pin1='" + pin1 + "'  and pin3='" + pin3 + "' and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "'  and pin7='" + pin7 + "'  and pin8='" + pin8 + "'  ", " mut_no");
        Session["conc_surveyNo"] = ddlsubsurvey.SelectedItem.ToString();

    }

    protected void btnsavegroup_click(object sender, EventArgs e)
    {


        LinkButton btnNew = (LinkButton)GridWarasfinal.FooterRow.FindControl("LinkButton7");
        if (btnNew.Text == "साठवा")
        {

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("<script type = 'text/javascript'>");
            sb.Append("window.onload=function(){");
            sb.Append("alert('");
            sb.Append("कृपया वनपट्टेधारक वारसांची माहिती योग्य भरा व नंतर साठवा या बटन वर क्लीक करा ...  ");
            sb.Append("')};");
            sb.Append("</script>");
            ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());
          //  lblmessage.Text = "कृपया वनपट्टेधारक वारसांची माहिती योग्य भरा व नंतर साठवा या बटन वर क्लीक करा ...";
            lblmessage.Visible = true;
            return;
        }


        DataTable summarytable = new DataTable();
        if (GridWarasfinal.Rows.Count <= 0)
        {
            return;

        }
        else
        {

            if (Session["tblsummary"] != null && Session["tblsummary"] != "")
            {
                summarytable = (DataTable)Session["tblsummary"];
            }
            else
            {
                summarytable.Columns.Add("srno");
                summarytable.Columns.Add("mutation_no");
                summarytable.Columns.Add("group_no");
                summarytable.Columns.Add("tenantname");
                summarytable.Columns.Add("waras_fname");
                summarytable.Columns.Add("orights_area");
                summarytable.Columns.Add("usrno");
                summarytable.Columns.Add("groupid");
                summarytable.Columns.Add("khata_no");
                summarytable.Columns.Add("Conc_survey_no");
                summarytable.Columns.Add("ccode");
                summarytable.Columns.Add("pin");
                summarytable.Columns.Add("pin1");
                summarytable.Columns.Add("mut_type");
                summarytable.Columns.Add("mut_type_subtype");
                summarytable.Columns.Add("pin2");
                summarytable.Columns.Add("pin3");
                summarytable.Columns.Add("pin4");
                summarytable.Columns.Add("pin5");
                summarytable.Columns.Add("pin6");
                summarytable.Columns.Add("pin7");
                summarytable.Columns.Add("pin8");

            }


            String tempName = "", temtenantname = "", mut_no = "" ,survey_no="";
            int groupno = 0, i = 0;

           


            int group_no = 0;
            int maxval = 0;
            int maxkhata = 0;

            int khata_no = 0;// = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", " MAX(COALESCE(khata_no,0::text)) ", "   ccode='" + Session["ccode"] + "'", "");

          
            khata_no = khata_no + 1;
            if (summarytable.Rows.Count > 0)
            {
                //var tmp=  dt.AsEnumerable().Max(r =>Convert.ToInt32( r["group_no"]));


                //int max = Convert.ToInt32(dt.AsEnumerable().Max(row => row["column_Name"]));
                foreach (DataRow grow in summarytable.Rows)
                {
                    int temp = 0;

                    
                      
                    if (grow["khata_no"] != null && grow["khata_no"] != "" && grow["khata_no"] != string.Empty)
                        temp = Convert.ToInt32(grow["khata_no"]);
                    else
                        temp = 0;
                    if (maxkhata < temp)
                    {
                        maxkhata = temp;
                    }
                }
                khata_no = maxkhata + 1;
                DataRow[] tmp = summarytable.Select("ccode='" + Session["ccode"] + "' and pin='" + (String)Session["vanpatte_pin"] + "' and pin1='" + (String)Session["vanpatte_pin1"] + "' and pin2='" + (String)Session["vanpatte_pin2"] + "' and pin3='" + (String)Session["vanpatte_pin3"] + "' and pin4='" + (String)Session["vanpatte_pin4"] + "' and pin5='" + (String)Session["vanpatte_pin5"] + "' and pin6='" + (String)Session["vanpatte_pin6"] + "' and pin7='" + (String)Session["vanpatte_pin7"] + "' ");
                    
                
                foreach(DataRow grow in tmp)
                {
                    int  temp=0;
                 if (grow["group_no"] != null && grow["group_no"] != "" && grow["group_no"] != string.Empty)
                        temp = Convert.ToInt32(grow["group_no"]);
                    else
                        temp = 0;
                    if (maxval < temp)
                    {
                        maxval = temp;
                    }
                }
                
               
                group_no = maxval + 1;
            }
            else
            {

                //  Application_id = objclscommonfunedit.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications ", " MAX(app_Serial) ", "   ccode='" + Session["ccode"] + "'", "");


                int cnt = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", " count(*) ", "   ccode='" + Session["ccode"] + "'", "");
                string tempgroupno = "";
                if (cnt > 0)
                {

                    tempgroupno = objclscommonfunedit.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder", "MAX(COALESCE(group_no,0))", "ccode='" + Session["ccode"] + "' and pin='" + (String)Session["vanpatte_pin"] + "' and pin1='" + (String)Session["vanpatte_pin1"] + "' and pin2='" + (String)Session["vanpatte_pin2"] + "' and pin3='" + (String)Session["vanpatte_pin3"] + "' and pin4='" + (String)Session["vanpatte_pin4"] + "' and pin5='" + (String)Session["vanpatte_pin5"] + "' and pin6='" + (String)Session["vanpatte_pin6"] + "' and pin7='" + (String)Session["vanpatte_pin7"] + "'   ", "");

                    //khata_no = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", " MAX(COALESCE(khata_no,0::text)) ", "   ccode='" + Session["ccode"] + "'", "");
                }
                if (tempgroupno != "" && tempgroupno != string.Empty)
                {
                    group_no = Convert.ToInt32(tempgroupno) + 1;
                }
                string tempkhata = objclscommonfunedit.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder", "MAX(COALESCE(khata_no,0::text))", "ccode='" + Session["ccode"] + "' ", "");

                if (tempkhata != "" && tempkhata != string.Empty)
                {

                    khata_no = Convert.ToInt32(tempkhata) + 1;
                }
            
            }

            DataTable vanpatte =   ((DataTable)ViewState["tblTempvanpatte"]);

            DataTable vanpattefinal = ((DataTable)ViewState["tblvanpatte_final"]);
            foreach (GridViewRow Gr in GridWarasfinal.Rows)
            {

                if (i > 0)
                {
                    tempName += " <br/>";
                }
                i++;
                Label waras_fname = (Label)Gr.FindControl("lblfname");
                Label waras_mname = (Label)Gr.FindControl("lblmname");
                Label waras_lname = (Label)Gr.FindControl("lbllastameb");
                Label lbltopanname = (Label)Gr.FindControl("lbltopanname");
                Label tenantname = (Label)Gr.FindControl("TextBoxnewtenantname");
                Label mutation_no = (Label)Gr.FindControl("txtNewmutation_no");
                 Label Survey_no = (Label)Gr.FindControl("txtNewsurveyNo");

                tempName += i.ToString() + ". " + waras_fname.Text.ToString() + " " + waras_mname.Text.ToString() + " " + waras_lname.Text.ToString() + " " + lbltopanname.Text.ToString();
                temtenantname = tenantname.Text.ToString();
                mut_no = mutation_no.Text.ToString();
                if (survey_no != "")
                {
                    //if ((survey_no.Split('.'))[1] != Survey_no.Text.ToString())
                  if ((survey_no!= Survey_no.Text.ToString()))
                    {
                        //survey_no += i.ToString() + "." + Survey_no.Text.ToString();
                        survey_no +=  Survey_no.Text.ToString();
                    }
                }
                else
                {
                    //survey_no += i.ToString() + "." + Survey_no.Text.ToString();
                    survey_no +=  Survey_no.Text.ToString();
                }
                
               

                foreach (DataRow fr in vanpatte.Rows)
                {
                    if (fr["waras_fname"].ToString().Trim() == waras_fname.Text.Trim().ToString() && fr["waras_mname"].ToString().Trim() == waras_mname.Text.Trim().ToString() && fr["waras_lname"].ToString().Trim() == waras_lname.Text.Trim().ToString())
                    {
                        
                        fr.SetField("groupid", group_no);
                        fr.SetField("usrno", i);
                        fr.SetField("khata_no", khata_no);
                        vanpatte.AcceptChanges();
                    }
                }

                
            }

            if (ViewState["tblvanpatte_final"] == null)
            {
                vanpattefinal = new DataTable();
                vanpattefinal.Columns.Add("appplication_no");
                vanpattefinal.Columns.Add("oldmutation_no");
                vanpattefinal.Columns.Add("mutation_no");
                vanpattefinal.Columns.Add("tenantname");
                vanpattefinal.Columns.Add("Conc_survey_no");
                vanpattefinal.Columns.Add("ccode");
                vanpattefinal.Columns.Add("pin");
                vanpattefinal.Columns.Add("pin1");
                vanpattefinal.Columns.Add("Mut_type");
                vanpattefinal.Columns.Add("mut_type_subtype");
                vanpattefinal.Columns.Add("pin2");
                vanpattefinal.Columns.Add("pin3");
                vanpattefinal.Columns.Add("pin4");
                vanpattefinal.Columns.Add("pin5");
                vanpattefinal.Columns.Add("pin6");
                vanpattefinal.Columns.Add("pin7");
                vanpattefinal.Columns.Add("pin8");
                vanpattefinal.Columns.Add("waras_fname");
                vanpattefinal.Columns.Add("waras_mname");
                vanpattefinal.Columns.Add("waras_lname");
                vanpattefinal.Columns.Add("waras_topanname");
                vanpattefinal.Columns.Add("Mut_type_name");
                vanpattefinal.Columns.Add("orights_area");
                vanpattefinal.Columns.Add("groupid");
                vanpattefinal.Columns.Add("usrno");
                vanpattefinal.Columns.Add("khata_no");


            }
            else
            {
              vanpattefinal=(DataTable)  ViewState["tblvanpatte_final"];
            }
             
                foreach (DataRow old in vanpatte.Rows)
                { 
                DataRow newdata=vanpattefinal.NewRow();
                newdata["appplication_no"] = old["appplication_no"];
                newdata["oldmutation_no"] = old["oldmutation_no"];
                newdata["mutation_no"] = old["mutation_no"];
                newdata["tenantname"] = old["tenantname"];
                newdata["Conc_survey_no"] = old["Conc_survey_no"];
                newdata["ccode"] = old["ccode"];
                newdata["pin"] = old["pin"];
                newdata["pin1"] = old["pin1"];
                newdata["Mut_type"] = old["Mut_type"];
                newdata["mut_type_subtype"] = old["mut_type_subtype"];
                newdata["pin2"] = old["pin2"];
                newdata["pin3"] = old["pin3"];
                newdata["pin4"] = old["pin4"];
                newdata["pin5"] = old["pin5"];
                newdata["pin6"] = old["pin6"];
                newdata["pin7"] = old["pin7"];
                newdata["pin8"] = old["pin8"];
                newdata["waras_fname"] = old["waras_fname"];
                newdata["waras_mname"] = old["waras_mname"];
                newdata["waras_lname"] = old["waras_lname"];
                newdata["waras_topanname"] = old["waras_topanname"];
                newdata["Mut_type_name"] = old["Mut_type_name"];
                newdata["orights_area"] = old["orights_area"];
                newdata["groupid"] = old["groupid"];
                newdata["usrno"] = old["usrno"];
                newdata["khata_no"] = old["khata_no"];
                vanpattefinal.Rows.Add(newdata);
                
            }

               

            
            DataRow warass = summarytable.NewRow();
            warass["srno"] = summarytable.Rows.Count + 1;
            warass["mutation_no"] = mut_no;
            warass["group_no"] = group_no;
            warass["tenantname"] = temtenantname;
            warass["waras_fname"] = tempName;
            warass["orights_area"] = "";
            warass["usrno"] = "";
            warass["Conc_survey_no"] = survey_no;
            warass["khata_no"] = khata_no;
            warass["pin"] = (String)Session["vanpatte_pin"];
            warass["pin1"] = (String)Session["vanpatte_pin1"];
            warass["pin2"] = (String)Session["vanpatte_pin2"];
            warass["pin3"] = (String)Session["vanpatte_pin3"];
            warass["pin4"] = (String)Session["vanpatte_pin4"];
            warass["pin5"] = (String)Session["vanpatte_pin5"];
            warass["pin6"] = (String)Session["vanpatte_pin6"];
            warass["pin7"] = (String)Session["vanpatte_pin7"];
            warass["pin8"] = (String)Session["vanpatte_pin8"];
            warass["ccode"] = (String)Session["ccode"];
            summarytable.Rows.Add(warass);
            lblmsg1.Visible = false;

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("<script type = 'text/javascript'>");
            sb.Append("window.onload=function(){");
            sb.Append("alert('");
            sb.Append("सदर निवडलेल्या सर्व्हे वरील आणखी वनपट्टे धारकांचे ग्रुप तयार करायचे असतील तर वरील टेबल मधील नोंदीची निवड करून वनपट्टेधारकांची माहिती भरा  ");
            sb.Append("')};");
            sb.Append("</script>");
            ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());
           // lblmidmsg.Text = "सदर निवडलेल्या सर्व्हे वरील आणखी वनपट्टे धारकांचे ग्रुप तयार करायचे असतील तर वरील टेबल मधील नोंदीची निवड करून वनपट्टेधारकांची माहिती भरा ";
           // lblmidmsg.Visible = true;
            lblmidmsg.ForeColor = System.Drawing.Color.Maroon;
            GridWarasfinal.DataSource = null;
            GridWarasfinal.DataBind();
            chkconfirm.Visible = true;
            Gridsummary.DataSource = summarytable;
            Gridsummary.DataBind();
            Gridsummary.Visible = true;
            AreaGrid.Visible = true;
            Session["tblsummary"] = summarytable;
             ViewState["tblTempvanpatte"]=null;
             ViewState["tblvanpatte_final"] = vanpattefinal;
             txtsurvey.Enabled = true;
             ddlsubsurvey.Enabled = true;
             ddlmut_no.Enabled = true;
        }


    }
    protected void Gridsummary_DataBinding(object sender, EventArgs e)
    {
        int i = 0;
        DataTable summarytable = new DataTable();
        if (Session["tblsummary"] != null && Session["tblsummary"] != "")
        {
            summarytable = (DataTable)Session["tblsummary"];

        }

        foreach (GridViewRow gr in Gridsummary.Rows)
        {
            Label area = (Label)gr.FindControl("lblarea");
            TextBox Txtare = (TextBox)gr.FindControl("txtArea");
            if (area.Text == "")
            {
                
                Txtare.Visible = true;
                Txtare.Enabled = true;
                area.Visible = false;
            }
            else
            {
                Txtare.Visible = false;
               
                area.Visible = true;
            }

        }
    }
    protected void Gridsummary_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int i = Convert.ToInt32(e.CommandArgument);
        GridViewRow row = Gridsummary.Rows[i];
        Label lbl1 = (Label)row.FindControl("lblarea");
        TextBox txtarea = (TextBox)row.FindControl("waras_itemtxtArea");
        DropDownList ddlunit = (DropDownList)row.FindControl("ddlunit1");
        Decimal userarea = 0;
        
        lbl1.Text = txtarea.Text.ToString();

        ImageButton imgbtn = (ImageButton)row.FindControl("btnReg");

         LinkButton lnkdelete = (LinkButton)row.FindControl("LinkButton6");
        if (e.CommandName == "New")
        {


            if (imgbtn.AlternateText == "साठवा")
            {
                DataTable dt = (DataTable)Session["tblsummary"];
                DataRow dro = dt.Rows[i];
               
                Session["tblsummary"] = dt;
                txtarea.Visible = false;
                lbl1.Visible = true;
                imgbtn.AlternateText = "संपादन";



                 //string strtxtNewArea = Regex.IsMatch(txtArea.Text, @"^\d{0,1,2,.}$") ? txtArea.Text.Replace("'", "''") : "Error";
                string strtxtNewArea = Regex.IsMatch(txtarea.Text, @"^[0-9०-९,.\s]{1,12}$") ? txtarea.Text.Replace("'", "''") : "Error";
                // ^(0|[1-9]\d*)                    //Regex.IsMatch(txtArea.Text, @"^[0-9०-९,.\s]{1,12}$") ? "Error" : txtArea.Text.Replace("'", "''");
                //if (txtArea.Text != "")
                //{
                //     Area = Convert.ToDouble( Regex.IsMatch(txtArea.Text, @"^[0-9०-९,.\s]{1,6}$") ? "Error" : txtArea.Text.Replace("'", "''"));

                //}


                if (strtxtNewArea.Contains("Error"))
                {

                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.Append("<script type = 'text/javascript'>");
                    sb.Append("window.onload=function(){");
                    sb.Append("alert('");
                    sb.Append("कृपया क्षेत्राची माहिती बरोबर भरा ..");
                    sb.Append("')};");
                    sb.Append("</script>");
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());
                    lblmessage.Text = "कृपया क्षेत्र माहिती बरोबर भरा..";
                    lblmessage.Visible = true;
                    txtarea.Focus();
                    return;
                }

              

               //string[] arr1= strtxtNewArea.Split('.');
               //if (arr1.Length > 2)
               //{
               //    System.Text.StringBuilder sb = new System.Text.StringBuilder();
               //    sb.Append("<script type = 'text/javascript'>");
               //    sb.Append("window.onload=function(){");
               //    sb.Append("alert('");
               //    sb.Append("कृपया क्षेत्राची माहिती आर.चौ.मी.एकक मध्ये भरा ..");
               //    sb.Append("')};");
               //    sb.Append("</script>");
               //    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());
               //    lblmessage.Text = "कृपया क्षेत्र माहिती आर.चौ.मी. किंवा  चौ.मी.  एकक मध्ये भरा..";
               //    lblmessage.Visible = true;
               //    txtarea.Focus();
               //    return;
               //}

               if (ddlunit.SelectedValue.ToString() == "1")
               {
                   userarea =  Math.Round(((Convert.ToDecimal(txtarea.Text.ToString())) * Convert.ToDecimal(0.0001)), 4);
               }
               else if (ddlunit.SelectedValue.ToString() == "2")
               {
                   userarea = Math.Round(((Convert.ToDecimal(txtarea.Text.ToString())) * Convert.ToDecimal(0.404686)), 4);
                   
               }
               else if (ddlunit.SelectedValue.ToString() == "3") 
               {
                   string temparea = txtarea.Text.ToString();
                   if (temparea.Contains('.'))
                   {

                       if (temparea.LastIndexOf('.') == temparea.IndexOf('.'))
                       {
                            userarea = Math.Round(Convert.ToDecimal(temparea), 4);
                       }
                       else
                       {
                          temparea= temparea.Remove(temparea.LastIndexOf('.'), 1);
                          userarea = Math.Round(Convert.ToDecimal(temparea), 4);
                           

                       }
                   }

               }
                tblTempvanpatte = ((DataTable)ViewState["tblvanpatte_final"]);

                foreach (DataRow drow in tblTempvanpatte.Rows)
                {
                    if (drow["groupid"].ToString() == dro["group_no"].ToString() && drow["khata_no"].ToString() == dro["khata_no"].ToString())
                    {

                        String arr = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "  total_area_h ", " ccode='" + Session["ccode"] + "' and pin='" + Convert.ToString(dro["pin"]) + "' and pin1='" + Convert.ToString(dro["pin1"]) + "' and pin2='" + Convert.ToString(dro["pin2"]) + "' and pin3='" + Convert.ToString(dro["pin3"]) + "' and pin4='" + Convert.ToString(dro["pin4"]) + "' and pin5='" + Convert.ToString(dro["pin5"]) + "' and pin6='" + Convert.ToString(dro["pin6"]) + "' and pin7='" + Convert.ToString(dro["pin7"]) + "' and pin8='" + Convert.ToString(dro["pin8"]) + "'  ", "");
                        Decimal form7_area = Convert.ToDecimal(arr);
                        string orrare = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".oright_forestlease_holder", "  COALESCE( sum(orights_area) ,0) ", " ccode='" + Session["ccode"] + "' and pin='" + Convert.ToString(dro["pin"]) + "' and pin1='" + Convert.ToString(dro["pin1"]) + "' and pin2='" + Convert.ToString(dro["pin2"]) + "' and pin3='" + Convert.ToString(dro["pin3"]) + "' and pin4='" + Convert.ToString(dro["pin4"]) + "' and pin5='" + Convert.ToString(dro["pin5"]) + "' and pin6='" + Convert.ToString(dro["pin6"]) + "' and pin7='" + Convert.ToString(dro["pin7"]) + "' and pin8='" + Convert.ToString(dro["pin8"]) + "'  ", "");
                        Decimal orightsArea = Math.Round(Convert.ToDecimal(orrare),4);
                        Decimal temp_area =0;
                        foreach (DataRow temp in dt.Rows)
                        {
                            Decimal dataarea = 0;
                            if (temp["orights_area"] == "")
                            {
                                dataarea = 0;
                            }
                            else
                            {
                                dataarea =Math.Round(Convert.ToDecimal( temp["orights_area"]),4);
                            }
                            temp_area = Math.Round(temp_area + dataarea,4);
                        }


                        if (form7_area < (orightsArea + temp_area + userarea))
                        {

                            System.Text.StringBuilder sb = new System.Text.StringBuilder();
                            sb.Append("<script type = 'text/javascript'>");
                            sb.Append("window.onload=function(){");
                            sb.Append("alert('");
                            sb.Append("कृपया क्षेत्राची माहिती बरोबर भरा ..");
                            sb.Append("')};");
                            sb.Append("</script>");
                            ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());
                             
                            txtarea.Focus();
                            return;
                        }

                        dro["orights_area"] = userarea.ToString();
                        dt.AcceptChanges();

                        drow.SetField("orights_area",  userarea.ToString());

                    }
                     
                }
                tblTempvanpatte.AcceptChanges();
                ViewState["tblvanpatte_final"] = tblTempvanpatte;
            }
            else if (imgbtn.AlternateText == "संपादन")
            {
                txtarea.Visible = true;
                lbl1.Visible = false;
                imgbtn.AlternateText = "साठवा";
            }
            



        }
        else if (e.CommandName == "Cancel")
        {
            DataTable dt = (DataTable)Session["tblsummary"];
            dt.Rows.RemoveAt(i);
            dt.AcceptChanges();
            Gridsummary.DataSource = dt;
            Gridsummary.DataBind();
            Session["tblsummary"] = dt;

        }
     }
    protected void Gridsummary_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int i = 0;
    }
    protected void Gridsummary_RowEditing(object sender, GridViewEditEventArgs e)
    {
        int i = 0;
    }
    protected void Gridsummary_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int i = 0;
    }
    protected void Gridsummary_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {

    }
    protected void Gridsummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView data = (DataRowView)e.Row.DataItem;
            TextBox txtType = (TextBox)e.Row.FindControl("txtArea");

            Label lblarea = (Label)e.Row.FindControl("lblarea");
            TextBox waras_itemtxtArea = (TextBox)e.Row.FindControl("waras_itemtxtArea");
            if (lblarea.Text == "")
            {
            
                waras_itemtxtArea.Visible = true; lblarea.Visible = false;
            }
            else
            {
                lblarea.Visible = true;
                waras_itemtxtArea.Visible = false;
            }
          
            //LinkButton8
            LinkButton lnkbtn = (LinkButton)e.Row.FindControl("LinkButton8");
            lnkbtn.Visible = false;


        }
    }
    protected void LinkButton5_Click(object sender, EventArgs e)
    {

    }
}