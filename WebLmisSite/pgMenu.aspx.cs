using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using System.IO;

public partial class pgMenu : System.Web.UI.Page
{
    #region [---Global Data---]
    clscommonfun objclsCommFun ;
    clsCommonFunction objCommFun;
    clscommonfunedit objclscommonfunedit;
    DataSet ds_module = new DataSet();
    DataSet ds_module1 = new DataSet();
    DataSet ds_ques_type = new DataSet();
    DataSet ds_fill_question_grid = new DataSet();
    DataSet ds_faq = new DataSet();
    string user_type = "";
   
    #endregion


    protected void Page_PreInit(Object sender, EventArgs e)
    {
        if (Convert.ToString(Session["user_type"]) == "T")
        {
            this.MasterPageFile = "~/InnerMaster.master";
        }
        else if (Convert.ToString(Session["user_type"]) == "C")
        {
            this.MasterPageFile = "~/circlemaster.master";
        }

        else if (Convert.ToString(Session["user_type"]) == "MCI")
        {
            this.MasterPageFile = "~/mpWeb.master";
        }

         objclsCommFun = new clscommonfun((clsUser)Session["User"]);
         objCommFun = new clsCommonFunction((clsUser)Session["User"]);
         objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);

    }

    protected void page_Init(object sender, EventArgs e)
    {

        //base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Response.Cache.SetNoStore();
    }
    protected void Page_Load(object sender, EventArgs e)
    {


        if (!objCommFun.validateTextBox_IsSpecialChar( ref txtAnswer) || !objCommFun.validateTextBox_IsSpecialChar( ref txtpin1) || !objCommFun.validateTextBox_IsSpecialChar( ref txtpin2) || !objCommFun.validateTextBox_IsSpecialChar( ref txtpin3) || !objCommFun.validateTextBox_IsSpecialChar( ref txtpin4) || !objCommFun.validateTextBox_IsSpecialChar( ref txtpin5) || !objCommFun.validateTextBox_IsSpecialChar( ref txtpin6) || !objCommFun.validateTextBox_IsSpecialChar( ref txtpin7) || !objCommFun.validateTextBox_IsSpecialChar( ref txtpin8) || !objCommFun.validateTextBox_IsSpecialChar( ref txtQuestion) || !objCommFun.validateTextBox_IsSpecialChar( ref txtsurvey) || !objCommFun.validateTextBox_IsSpecialChar( ref TextMutxt))
        {

            string popupScript = "<script language='javascript'>alert('कृपया, योग्य माहिती भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }


        if (!IsPostBack)
        {

            Session["DatabaseName"] = (string)Session["DataBaseName"];
            Session["SchemaName"] = (string)Session["SchemaName"];

            user_type = (string)Session["user_type"];

            ViewState["district_code"] = Convert.ToString(Session["DistCode"]);
            ViewState["username"] = Convert.ToString(Session["UserName"]);
            string userName = (string)Session["UserName"];
            ViewState["user_desg"] = Convert.ToString(Session["user_type"]);
            if (Convert.ToString(Session["talukacode"]) != "")
            {
                ViewState["talukacode"] = Convert.ToString(Session["talukacode"]);
                ViewState["taluka_name"] = Convert.ToString(Session["TalukaName"]);
            }
            Cache[Page.Request.FilePath+"page_heading"] = "ई फेरफार प्रश्नमंच";

            //Mutation type Fill:
            objCommFun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref dlledittype, Convert.ToString(Session["SchemaName"]) + ".m_mutname as m", "distinct m.mut_type,m.mut_name", "mut_type in (1,2,3,4,5,6,7,8,12,13,31)", "mut_type");

            //Village Fill
            if (Convert.ToString(ViewState["user_desg"]) != "MCI")
            {
                objclsCommFun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlVillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as v," + Convert.ToString(Session["SchemaName"]) + ".m_officermast as o", "distinct v.ccode,v.village_name", "v.ccode=o.ccode and o.username='" + userName + "'", "village_name");
            }
            else
            {

                objclsCommFun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlVillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as v", "distinct v.ccode,v.village_name", "", "village_name ASC");
            }

            Clear();

            //app name
            FillAppName();
            pnlModule.Visible = false;
            div_ques.Visible = false;
            pnlAnswerGrid.Visible = false;
            pnlFAQ.Visible = false;
            pnlNonAnswer.Visible = false;
            div_Answer.Visible = false;

        }
    }
    protected void ddlappname_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlappname.SelectedIndex > 0)
        {
            int appid = Convert.ToInt32(ddlappname.SelectedItem.Value);
            FillModuleName(appid);

        }

    }
    protected void ddlmodule_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddlmodule.SelectedIndex > 0)
        {
            int moduleid = Convert.ToInt32(ddlmodule.SelectedItem.Value);
            FillsubModuleName(moduleid);
        }

    }
    protected void ddlsubmodule_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlsubmodule.SelectedIndex > 0)
        {
            div_ques.Visible = true;
        }
    }
    protected void ddlVillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        // ddlVillage.Enabled = false;
        lblMsg.Visible = false;
        lblMsg.Text = "";
    }
    protected void dlledittype_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
       // Label11.Visible = false;
      //  Labelsurvy.Visible = false;

      //  Labelsurvy.Text = "";
        Session["Word"] = "";
        Session["date_12_view"] = "";
        try
        {
            if (txtsurvey.Text != "")
            {
                gdvSurveySearch.Focus();
                txtsurvey.Text = txtsurvey.Text;
                if (txtsurvey.Text != "")
                    bindsurve();
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया सर्वे क्रमांकभरा');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }


    protected void UploadButton_Click(object sender, EventArgs e)
    {
        if (FileUpload1.HasFile)
        {
            FilebtnClick(FileUpload1, UploadButton, StatusLabel, 1);
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया Browse वर क्लिक करून फाइल निवडा');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void UploadButton2_Click(object sender, EventArgs e)
    {

        if (FileUpload2.HasFile)
        {
            FilebtnClick(FileUpload2, UploadButton2, StatusLabel2, 2);
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया Browse वर क्लिक करून फाइल निवडा');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void UploadButton3_Click(object sender, EventArgs e)
    {

        if (FileUpload3.HasFile)
        {
            FilebtnClick(FileUpload3, UploadButton3, StatusLabel3, 3);
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया Browse वर क्लिक करून फाइल निवडा');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void UploadButton4_Click(object sender, EventArgs e)
    {

        if (FileUpload4.HasFile)
        {
            FilebtnClick(FileUpload4, UploadButton4, StatusLabel4, 4);
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया Browse वर क्लिक करून फाइल निवडा');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void UploadButton5_Click(object sender, EventArgs e)
    {

        if (FileUpload5.HasFile)
        {
            FilebtnClick(FileUpload5, UploadButton5, StatusLabel5, 5);
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया Browse वर क्लिक करून फाइल निवडा');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        if (CheckBox1.Checked == true)
        {
            FileUpload1.Enabled = true;
            UploadButton.Enabled = true;
        }
        else
        {
            FileUpload1.Enabled = false;
            UploadButton.Enabled = false;
        }

    }
    protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
    {
        if (CheckBox2.Checked == true)
        {
            FileUpload2.Enabled = true;
            UploadButton2.Enabled = true;
        }
        else
        {
            FileUpload2.Enabled = false;
            UploadButton2.Enabled = false;
        }
    }

    protected void CheckBox3_CheckedChanged(object sender, EventArgs e)
    {

        if (CheckBox3.Checked == true)
        {
            FileUpload3.Enabled = true;
            UploadButton3.Enabled = true;
        }
        else
        {
            FileUpload3.Enabled = false;
            UploadButton3.Enabled = false;
        }
    }
    protected void CheckBox4_CheckedChanged(object sender, EventArgs e)
    {

        if (CheckBox4.Checked == true)
        {
            FileUpload4.Enabled = true;
            UploadButton4.Enabled = true;
        }
        else
        {
            FileUpload4.Enabled = false;
            UploadButton4.Enabled = false;
        }

    }
    protected void CheckBox5_CheckedChanged(object sender, EventArgs e)
    {

        if (CheckBox5.Checked == true)
        {
            FileUpload5.Enabled = true;
            UploadButton5.Enabled = true;
        }
        else
        {
            FileUpload5.Enabled = false;
            UploadButton5.Enabled = false;
        }
    }


    public void bindsurve()
    {
        DataSet ds1 = new DataSet();
        //ds1 = objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_khata", "distinct numeric_pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + ddlVillage.SelectedValue + "' and khata_no<>'500001' and marked<>'Y' and trim(fname)<>'हा ७/१२ रद्द झाला आहे' and (numeric_pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select numeric_pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7 where ccode ='" + ddlVillage.SelectedValue + "' and numeric_pin = '" + txtsurvey.Text + "')", "");
        // 19 Dec 2013
        ds1 = objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + ddlVillage.SelectedValue + "' and  pin ='" + txtsurvey.Text + "'", "");
        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0)
        {
            Lblmsg2.Visible = false;
            pnlInfo.Visible = true;

        }
        else
        {
            txtsurvey.Text = "";
            Lblmsg2.Visible = true;
            Lblmsg2.Text = "सर्वे क्रमांक उपलब्ध नाही";
            pnlInfo.Visible = false;
            gdvSurveySearch.DataSource = null;
            gdvSurveySearch.DataBind();
        }
    }
    private void FillsubModuleName(int moduleid)
    {
        ds_module = objclsCommFun.funReturnDataSet("rcis_uni.m_sub_module", "sub_module_id,sub_module_name", "appname_id=" + Convert.ToInt32(ddlappname.SelectedItem.Value) + " and module_id=" + moduleid + "", "appname_id,module_id");
        if (ds_module.Tables[0].Rows.Count > 0)
        {
            ddlsubmodule.Enabled = true;
            ddlsubmodule.DataSource = ds_module.Tables[0].DefaultView;
            ddlsubmodule.DataValueField = ds_module.Tables[0].Columns[0].ColumnName;
            ddlsubmodule.DataTextField = ds_module.Tables[0].Columns[1].ColumnName;
            ddlsubmodule.DataBind();
            ddlsubmodule.Items.Insert(0, "--निवडा--");
            ddlsubmodule.SelectedIndex = 0;
        }
        else
        {
            div_ques.Visible = true;
            ddlsubmodule.Enabled = false;
            ddlsubmodule.Items.Insert(0, "--निवडा--");
            ddlsubmodule.SelectedIndex = 0;
        }

    }
    void FillModuleName(int appid)
    {
        ds_module = objclsCommFun.funReturnDataSet("rcis_uni.m_module", "module_code,module_name", "appname_id=" + appid + "", "module_code");
        if (ds_module.Tables[0].Rows.Count > 0)
        {
            ddlmodule.Enabled = true;
            ddlmodule.DataSource = ds_module.Tables[0].DefaultView;
            ddlmodule.DataValueField = ds_module.Tables[0].Columns[0].ColumnName;
            ddlmodule.DataTextField = ds_module.Tables[0].Columns[1].ColumnName;
            ddlmodule.DataBind();
            ddlmodule.Items.Insert(0, "--निवडा--");
            ddlmodule.SelectedIndex = 0;
        }
        else
        {
            div_ques.Visible = true;
            ddlmodule.Enabled = false;

            ddlmodule.Items.Insert(0, "--निवडा--");
            ddlmodule.SelectedIndex = 0;
            ddlsubmodule.Enabled = false;

            ddlsubmodule.Items.Insert(0, "--निवडा--");
            ddlsubmodule.SelectedIndex = 0;

        }

    }
    void Clear()
    {
        gdvSurveySearch.DataSource = null;
        gdvSurveySearch.DataBind();

        if (Convert.ToString(Session["user_type"]) == "T")
        {
            ddlVillage.SelectedValue = Convert.ToString(Session["ccode"]);
        }
        else
        {
            ddlVillage.SelectedIndex = -1;

        }
        dlledittype.SelectedIndex = -1;
        ddlVillage.Enabled = true;
        ddlappname.SelectedIndex = -1;
        ddlmodule.SelectedIndex = -1;
        ddlsubmodule.SelectedIndex = -1;

        TextMutxt.Text = "";
        txtpin1.Text = "";
        txtpin2.Text = "";
        txtpin3.Text = "";
        txtpin4.Text = "";
        txtpin5.Text = "";
        txtpin6.Text = "";
        txtpin7.Text = "";
        txtpin8.Text = "";
        txtsurvey.Text = "";
        //   txtTapshil.Text = "";
        StatusLabel.Text = "Upload status:";
        pnlInfo.Visible = false;
        Label11.Visible = false;
        Labelsurvy.Visible = false;
        Lblmsg2.Visible = false;
        lblMsg.Visible = false;
        lblMsg.Text = "";

        CheckBox1.Checked = false;
        CheckBox2.Checked = false;
        CheckBox3.Checked = false;
        CheckBox4.Checked = false;
        CheckBox5.Checked = false;

        FileUpload1.Enabled = false;
        FileUpload2.Enabled = false;
        FileUpload3.Enabled = false;
        FileUpload4.Enabled = false;
        FileUpload5.Enabled = false;
        UploadButton.Enabled = false;
        UploadButton2.Enabled = false;
        UploadButton3.Enabled = false;
        UploadButton4.Enabled = false;

        UploadButton5.Enabled = false;

        StatusLabel.Text = "Upload status:";
        StatusLabel2.Text = "Upload status:";
        StatusLabel3.Text = "Upload status:";
        StatusLabel4.Text = "Upload status:";
        StatusLabel5.Text = "Upload status:";
        //clear the list
        lstboxsurvey.Items.Clear();

    }
    void FillAppName()
    {
        ds_module = objclsCommFun.funReturnDataSet("rcis_uni.m_appname", "app_id,app_name", "app_name<>''", "app_id");
        if (ds_module.Tables[0].Rows.Count > 0)
        {
            ddlmodule.Enabled = false;
            ddlsubmodule.Enabled = false;

            ddlappname.DataSource = ds_module.Tables[0].DefaultView;
            ddlappname.DataValueField = ds_module.Tables[0].Columns[0].ColumnName;
            ddlappname.DataTextField = ds_module.Tables[0].Columns[1].ColumnName;
            ddlappname.DataBind();
            ddlappname.Items.Insert(0, "--निवडा--");
            ddlappname.SelectedIndex = 0;
        }

        ddlmodule.SelectedIndex = 0;
        ddlsubmodule.SelectedIndex = 0;
    }
    public void FilebtnClick(FileUpload filecontrol, Button uploadbtn, Label statuslbl, int i)
    {
        if (filecontrol.HasFile)
        {
            try
            {


                string ccode = Convert.ToString(ddlVillage.SelectedValue).Substring(8, 10);

                int id = Convert.ToInt32(objclsCommFun.funReturnSingleValue("rcis_uni.bugrptinfo", "(case when max(sr_id) is null then  0   else max(sr_id) end)+1 as maxid", "", ""));
                string filename = Path.GetFileName(filecontrol.FileName);
                String fileExtension = System.IO.Path.GetExtension(filename).ToLower();

                string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
                string path = drive + "\\ERROR_REPORT\\" + Convert.ToString(Session["DistCode"]) + "\\" + Convert.ToString(Session["TalukaCode"]);
                Directory.CreateDirectory(path);

                HttpPostedFile file = filecontrol.PostedFile;
                int iFileSize =file.ContentLength;


                if (iFileSize < (1048576 * 2))  // 2MB
                {


                    if (fileExtension == ".jpg" || fileExtension == ".jpeg")
                    {
                        string filename2 = "ERPT-" + ccode + "-" + Convert.ToString(TextMutxt.Text) + "-" + id + "#" + i + ".jpg";
                        ViewState["filename" + i + ""] = Convert.ToString(filename2);
                        filecontrol.SaveAs(path + "\\" + filename2);
                        statuslbl.Text = "Upload status: " + filename + " uploaded!";
                    }
                    else if (fileExtension == ".png")
                    {
                        string filename2 = "ERPT-" + ccode + "-" + Convert.ToString(TextMutxt.Text) + "-" + id + "#" + i + ".png";
                        ViewState["filename" + i + ""] = Convert.ToString(filename2);
                        filecontrol.SaveAs(path + "\\" + filename2);
                        statuslbl.Text = "Upload status: " + filename + " uploaded!";
                    }
                    else if (fileExtension == ".pdf")
                    {
                        string filename2 = "ERPT-" + ccode + "-" + Convert.ToString(TextMutxt.Text) + "-" + id + "#" + i + ".pdf";
                        ViewState["filename" + i + ""] = Convert.ToString(filename2);
                        filecontrol.SaveAs(path + "\\" + filename2);
                        statuslbl.Text = "Upload status: " + filename + " uploaded!";
                    }
                    else
                    {
                        string popupScript = "<script language='javascript'>alert('Please upload file in .jpg/.jpeg/.png/.pdf  file format Only');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया  फाईल maximum 2MB पर्यंत अपलोड करू शकता ');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }

            }
            catch (Exception ex)
            {
                statuslbl.Text = "Upload status: The file could not be uploaded. The following error occured: " + ex.Message;
            }
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (txtQuestion.Text != "")
        {
            if (ddlVillage.SelectedIndex > 0)
            {

                try
                {

                    string i = Convert.ToString(ddlappname.SelectedItem.Value);
                    string villgename = ddlVillage.SelectedItem.Text;
                    int mutno = 0;
                    if (TextMutxt.Text != "")
                    {
                        mutno = Convert.ToInt32(TextMutxt.Text);
                    }
                    int modulecode = 0;
                    int submodulecode = 0;
                    if (ddlmodule.SelectedIndex == 0)
                    {
                        modulecode = 0;
                    }
                    else
                    {
                        modulecode = Convert.ToInt16(ddlmodule.SelectedItem.Value);
                    }
                    if (ddlsubmodule.SelectedIndex == 0)
                    {
                        submodulecode = 0;
                    }
                    else
                    {
                        submodulecode = Convert.ToInt16(ddlsubmodule.SelectedItem.Value);
                    }
                    string muttype = "";
                    int mutcode = 0;
                    if (dlledittype.SelectedIndex == 0)
                    {
                        mutcode = 0;
                        muttype = "";
                    }
                    else
                    {
                        mutcode = Convert.ToInt16(dlledittype.SelectedValue);
                        muttype = dlledittype.SelectedItem.Text;
                    }

                    if (txtsurvey.Text == "")
                    {
                        txtsurvey.Text = "0";
                    }

                    objclsCommFun.funInserSingleRecord("rcis_uni.bugrptinfo", "ccode,district_code,taluka_code,user_id,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,qstn_txt,filename1,filename2,filename3,filename4,filename5,qstn_date,mut_type,mut_name,qstn_type,app_id,module_id,sub_module_id,village_name,mut_no,surveyno", "'" + ddlVillage.SelectedValue + "','" + Convert.ToString(Session["DistCode"]) + "','" + Convert.ToString(Session["talukacode"]) + "','" + Convert.ToString(Session["UserName"]) + "'," + txtsurvey.Text + ",'" + txtsurvey.Text + "','" + txtpin1.Text + "','" + txtpin2.Text + "','" + txtpin3.Text + "','" + txtpin4.Text + "','" + txtpin5.Text + "','" + txtpin6.Text + "','" + txtpin7.Text + "','" + txtpin8.Text + "','" + txtQuestion.Text + "','" + Convert.ToString(ViewState["filename1"]) + "','" + Convert.ToString(ViewState["filename2"]) + "','" + Convert.ToString(ViewState["filename3"]) + "','" + Convert.ToString(ViewState["filename4"]) + "','" + Convert.ToString(ViewState["filename5"]) + "',now()," + mutcode + ",'" + muttype + "',''," + Convert.ToString(ddlappname.SelectedItem.Value) + "," + modulecode + "," + submodulecode + ",'" + villgename + "'," + mutno + ",'" + Labelsurvy.Text + "'");
                    txtQuestion.Text = "";
                    div_ques.Visible = false;
                    pnlModule.Visible = false;
                    Clear();
                    string popupscript = "<script language='javascript'>alert('आज्ञावलीतील अडचणीची माहिती साठवली आहे')</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupscript);
                }
                catch (Exception ex)
                {
                    string popupScript = "<script language='javascript'>alert('आज्ञावलीतील अडचणीची माहिती साठवण्यात त्रुटी आहे  ');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया गाव निवडा ');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया आज्ञावलीतील अडचणीची माहिती भरा');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void clear(string op)
    {
        switch (op)
        {
            case "Question":
                pnlAnswerGrid.Visible = false;
                div_Answer.Visible = false;
                pnlFAQ.Visible = false;
                pnlNonAnswer.Visible = false;
                div_ques.Visible = false;
                pnlModule.Visible = true;

                break;

            case "Answer":
                div_ques.Visible = false;
                div_Answer.Visible = false;
                pnlFAQ.Visible = false;
                pnlNonAnswer.Visible = false;
                div_ques.Visible = false;
                pnlModule.Visible = false;
                // div_pnlQuestion.Visible = false;
                break;

            case "FAQ":
                div_ques.Visible = false;
                div_Answer.Visible = false;
                pnlAnswerGrid.Visible = false;
                pnlFAQ.Visible = false;
                pnlNonAnswer.Visible = false;
                div_ques.Visible = false;
                pnlModule.Visible = false;
                //  pnlQuestionType.Visible = false;
                break;
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        div_ques.Visible = false;
        txtQuestion.Text = "";
        Clear();
    }
    protected void lnkQuestion_Click(object sender, EventArgs e)
    {
        Clear();
        pnlModule.Visible = true;
        div_ques.Visible = false;

        pnlAnswerGrid.Visible = false;
        pnlFAQ.Visible = false;
        pnlNonAnswer.Visible = false;
        div_Answer.Visible = false;
        hfoperation.Value = "Question";
        this.clear(hfoperation.Value);
    }
    protected void lnkFindAnswer_Click(object sender, EventArgs e)
    {
        int Srno = 1;
        hfoperation.Value = "Answer";
        this.clear(hfoperation.Value);

        try
        {

            ds_fill_question_grid = objclsCommFun.funReturnDataSet("rcis_uni.bugrptinfo", "'' as SrNo,qstn_txt as question, sr_id,village_name", "user_id='" + Convert.ToString(ViewState["username"]) + "' and district_code='" + Convert.ToString(ViewState["district_code"]) + "' and taluka_code='" + Convert.ToString(ViewState["talukacode"]) + "'   and ans_txt<>'0' and ans_txt<>'' and status='Solved'", "qstn_date DESC");

            if (ds_fill_question_grid.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds_fill_question_grid.Tables[0].Rows)
                {
                    dr["SrNo"] = Srno++;
                }
                pnlAnswerGrid.Visible = true;
                grdQuestion.PageIndex = 0;
                grdQuestion.DataSource = ds_fill_question_grid;
                ViewState["ds_FindAnswer"] = ds_fill_question_grid;
                grdQuestion.DataBind();
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('अद्याप प्रश्नांची उत्तरे दिली नाहीत ');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('Kindly select the module  : " + ex.Message.Replace("'", " ") + " ');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void lnkAllFAQ_Click(object sender, EventArgs e)
    {

        hfoperation.Value = "FAQ";
        this.clear(hfoperation.Value);
        try
        {
            int Srno = 1;

            ds_faq = objclsCommFun.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_district_census b", "'' as SrNo,a.qstn_txt,a.ans_txt,a.qstn_date::date as qdate,a.ans_date::date as adate,a.village_name", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["talukacode"]) + "'  and  a.ans_txt<>'' and a.ans_txt<>'0' and status='Solved'", "qdate DESC");

            if (ds_faq.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds_faq.Tables[0].Rows)
                {
                    dr["SrNo"] = Srno++;
                }
                pnlFAQ.Visible = true;
                grdFAQ.PageIndex = 0;
                grdFAQ.DataSource = ds_faq;
                ViewState["ds_faq"] = ds_faq;
                grdFAQ.DataBind();
            }
            else
            {
                pnlFAQ.Visible = false;
                string popupScript = "<script language='javascript'>alert('No Data Found........ ');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('Kindly select the module  : " + ex.Message.Replace("'", " ") + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void grdQuestion_SelectedIndexChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow row in grdQuestion.Rows)
        {
            if (row.RowIndex == grdQuestion.SelectedIndex)
            {
                row.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                row.BackColor = System.Drawing.Color.Transparent;
            }
        }
    }
    protected void grdQuestion_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdQuestion.PageIndex = e.NewPageIndex;
        grdQuestion.DataSource = (DataSet)ViewState["ds_FindAnswer"];
        grdQuestion.DataBind();
    }
    protected void grdQuestion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataSet ds_answer = new DataSet();
        if (e.CommandName == "Answer")
        {
            int index = Convert.ToInt32(e.CommandArgument.ToString());

            Label lblQuestion = (Label)grdQuestion.Rows[index].FindControl("lblQuestion");
            Label lblsrid = (Label)grdQuestion.Rows[index].FindControl("lblsr_id");
            ds_answer = objclsCommFun.funReturnDataSet("rcis_uni.bugrptinfo", "ans_txt", "sr_id=" + Convert.ToInt32(lblsrid.Text) + " and qstn_txt='" + lblQuestion.Text + "' and user_id='" + Convert.ToString(ViewState["username"]) + "'", "");
            if (ds_answer.Tables[0].Rows.Count > 0)
            {
                div_Answer.Visible = true;
                txtAnswer.Text = Convert.ToString(ds_answer.Tables[0].Rows[0]["ans_txt"]);
            }
        }
    }
    protected void grdFAQ_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdFAQ.PageIndex = e.NewPageIndex;
        grdFAQ.DataSource = (DataSet)ViewState["ds_faq"];
        grdFAQ.DataBind();
    }
    protected void grdFAQ_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        grdFAQ.PageIndex = 0;
    }
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            ViewState["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
            ViewState["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            ViewState["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            ViewState["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            ViewState["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            ViewState["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            ViewState["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            ViewState["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            ViewState["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;

            if (Session["Word"].ToString() != "YES")
            {

                txtpin1.Text = (string)ViewState["pin1"];
                txtpin2.Text = (string)ViewState["pin2"];
                txtpin3.Text = (string)ViewState["pin3"];
                txtpin4.Text = (string)ViewState["pin4"];
                txtpin5.Text = (string)ViewState["pin5"];
                txtpin6.Text = (string)ViewState["pin6"];
                txtpin7.Text = (string)ViewState["pin7"];
                txtpin8.Text = (string)ViewState["pin8"];
            }
            else
            {
                txtsurvey.Text = (string)ViewState["pin"];
                txtpin1.Text = (string)ViewState["pin1"];
                txtpin2.Text = (string)ViewState["pin2"];
                txtpin3.Text = (string)ViewState["pin3"];
                txtpin4.Text = (string)ViewState["pin4"];
                txtpin5.Text = (string)ViewState["pin5"];
                txtpin6.Text = (string)ViewState["pin6"];
                txtpin7.Text = (string)ViewState["pin7"];
                txtpin8.Text = (string)ViewState["pin8"];
                Session["Word"] = "X";
            }

            Label11.Visible = true;
            Labelsurvy.Visible = true;
         
           string survey = txtsurvey.Text + "/" + txtpin1.Text + "/" + txtpin2.Text + "/" + txtpin3.Text + "/" + txtpin4.Text + "/" + txtpin5.Text + "/" + txtpin6.Text + "/" + txtpin7.Text + "/" + txtpin8.Text;
           survey = survey.TrimEnd('/');

            bool flag=false;
            for (int i = 0; i < lstboxsurvey.Items.Count; i++)
            {
                if(lstboxsurvey.Items[i].Text==survey)
                {
                    flag=true;
                    break;
                }
                else
                {
                     flag=false;
                }
             }

            if (flag == false)
            {
                lstboxsurvey.Items.Add(survey);
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('या अगोदर  हा सर्वे क्रमांक निवडलेला आहे .');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
           Labelsurvy.Text = "";

            for (int i = 0; i < lstboxsurvey.Items.Count; i++)
            {
                if (i == 0)
                {
                    Labelsurvy.Text = lstboxsurvey.Items[i].Text;
                }
                else
                {
                    Labelsurvy.Text = Labelsurvy.Text + "," + lstboxsurvey.Items[i].Text;
                }

            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        Label11.Visible = false;
        Labelsurvy.Visible = false;
        try
        {
            Session["Word"] = "YES";
            // txtsurvey.Text = "";
            txtpin1.Text = "";
            txtpin2.Text = "";
            txtpin3.Text = "";
            txtpin4.Text = "";
            txtpin5.Text = "";
            txtpin6.Text = "";
            txtpin7.Text = "";
            txtpin8.Text = "";

            gdvSurveySearch.Focus();
            txtsurvey.Text = txtsurvey.Text;
            if (txtsurvey.Text != "")
            {
                DataSet ds1 = new DataSet();
                // bindsurve_character();
                ds1 = objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + ddlVillage.SelectedValue + "' and  (pin  like '%" + txtsurvey.Text + "%' or (numeric_pin > 0 and numeric_pin::text != pin)) ", "numeric_pin,pin");
            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void lnlnotans_Click(object sender, EventArgs e)
    {
        hfoperation.Value = "FAQ";
        this.clear(hfoperation.Value);
        try
        {
            int Srno = 1;

            ds_faq = objclsCommFun.funReturnDataSet("rcis_uni.bugrptinfo a", "'' as SrNo, a.qstn_txt,a.ans_txt,a.qstn_date::date as qdate,a.village_name,user_type,remark,(CASE WHEN user_type='DBA' THEN datebydba::date   WHEN  user_type='DDE' THEN datebydba::date WHEN  user_type='SCO' THEN datebydde::date  WHEN  user_type='NIC' THEN datebysco::date  END) as bydate", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["talukacode"]) + "' and user_id='" + Convert.ToString(Session["UserName"]) + "' and status='Pending'", "qdate DESC");

            if (ds_faq.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds_faq.Tables[0].Rows)
                {
                    dr["SrNo"] = Srno++;
                }
                pnlNonAnswer.Visible = true;
                gvnonanswer.PageIndex = 0;
                gvnonanswer.DataSource = ds_faq;
                ViewState["ds_nonanswer"] = ds_faq;
                gvnonanswer.DataBind();
            }
            else
            {
                gvnonanswer.Visible = false;
                string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही ....... ');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('Kindly select the module  : " + ex.Message.Replace("'", " ") + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void gvnonanswer_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        gvnonanswer.PageIndex = 0;
    }
    protected void gvnonanswer_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvnonanswer.PageIndex = e.NewPageIndex;
        gvnonanswer.DataSource = (DataSet)ViewState["ds_nonanswer"];
        gvnonanswer.DataBind();
    }
    protected void lstboxsurvey_SelectedIndexChanged(object sender, EventArgs e)
    {
       

        //for (int i = 0; i < lstboxsurvey.Items.Count; i++)
        //{
        //    if (i == 0)
        //    {
        //        Labelsurvy.Text = lstboxsurvey.Items[i].Text;
        //    }
        //    else
        //    {
        //        Labelsurvy.Text = Labelsurvy.Text + "," + lstboxsurvey.Items[i].Text;
        //    }

        //}

        try
        {
            //seema14           
            lstboxsurvey.Attributes.Add("onclick", "return confirm_delete();");
            if (HiddenField1.Value.Equals("true"))
            {
                string i1 = lstboxsurvey.SelectedItem.Text;
                lstboxsurvey.Items.Remove(i1);
                for (int i = 0; i < lstboxsurvey.Items.Count; i++)
                {
                    if (i == 0)
                    {
                        Labelsurvy.Text = lstboxsurvey.Items[i].Text;
                    }
                    else
                    {
                        Labelsurvy.Text = Labelsurvy.Text + "," + lstboxsurvey.Items[i].Text;
                    }

                }

            }
            
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";


            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }


    }
}