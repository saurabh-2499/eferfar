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

public partial class pgSysUserMenu : System.Web.UI.Page
{

    #region [---Global Data---]
    clsCommonFunction objclscommon ;
    clscommonfun objclsCommFun ;
   
    DataSet ds_module = new DataSet();
    DataSet ds_module1 = new DataSet();
    DataSet ds_ques = new DataSet();
    DataSet ds_faq = new DataSet();
    #endregion

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         objclscommon = new clsCommonFunction((clsUser)Session["User"]);
         objclsCommFun = new clscommonfun((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ViewState["district_code"] = Convert.ToString(Session["DistCode"]);
            ViewState["username"] = Convert.ToString(Session["username"]);
            ViewState["user_type"] = (string)Session["user_type"];


            if (Convert.ToString(Session["TalukaCode"]) != "")
            {
                ViewState["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                ViewState["taluka_name"] = Convert.ToString(Session["TalukaName"]);
            }
            Cache[Page.Request.FilePath+"page_heading"] = "ई-फ़ेरफ़ार प्रश्नावलीला उत्तर देणे";
            //for online module fill

            pnlQuestionGrid.Visible = false;
            pnlModule.Visible = false;
            pnlforword.Visible = false;
            PnlSelect.Visible = false;
            FillAppName();
            FillsubModuleName();
            FillModuleName();
            ViewState["showpopup"] = "false";
           // lnkQuestion_Click(sender, e);


            
        }

        if (Convert.ToString(ViewState["showpopup"]) == "true")
        {
            Modalpopup.Show();
            pnlAddEdit.Visible = true;
        }
        else
        {
            Modalpopup.Hide();
            pnlAddEdit.Visible = false;

        }


    }
    protected void lnkQuestion_Click(object sender, EventArgs e)
    {
        try
        {
            pnlNonAnswer.Visible = false;
            pnlFAQ.Visible = false;
            pnlQuestionGrid.Visible = true;
            grdQuestion.Visible = false;
            // FillQuestType(rbtnqgridtype);
            // pnlAnswer.Visible = false;

            FillQuestion();

            pnlModule.Visible = false;
            pnlMiddle.Visible = false;
            pnlforword.Visible = false;
            PnlSelect.Visible = false;
            mainpnl.Visible = true;
            pnlFAQ.Visible = false;

        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('Kindly select the module from the radio buttons : " + ex.Message.Replace("'", " ") + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }


    void FillAppName()
    {
        ds_module = objclsCommFun.funReturnDataSet("rcis_uni.m_appname", "app_id,app_name", "", "");
        if (ds_module.Tables[0].Rows.Count > 0)
        {

            ddlappname.DataSource = ds_module.Tables[0].DefaultView;
            ddlappname.DataValueField = ds_module.Tables[0].Columns[0].ColumnName;
            ddlappname.DataTextField = ds_module.Tables[0].Columns[1].ColumnName;
            ddlappname.DataBind();
            ddlappname.Items.Insert(0, "--निवडा--");
            ddlappname.SelectedIndex = 0;
        }
    }
    private void FillsubModuleName()
    {
        ds_module = objclsCommFun.funReturnDataSet("rcis_uni.m_sub_module", "sub_module_id,sub_module_name", "", "");
        if (ds_module.Tables[0].Rows.Count > 0)
        {

            ddlsubmodule.DataSource = ds_module.Tables[0].DefaultView;
            ddlsubmodule.DataValueField = ds_module.Tables[0].Columns[0].ColumnName;
            ddlsubmodule.DataTextField = ds_module.Tables[0].Columns[1].ColumnName;
            ddlsubmodule.DataBind();
            ddlsubmodule.Items.Insert(0, "--निवडा--");
            ddlsubmodule.SelectedIndex = 0;
        }
    }
    void FillModuleName()
    {
        ds_module = objclsCommFun.funReturnDataSet("rcis_uni.m_module", "module_code,module_name", "", "");
        if (ds_module.Tables[0].Rows.Count > 0)
        {

            ddlmodule.DataSource = ds_module.Tables[0].DefaultView;
            ddlmodule.DataValueField = ds_module.Tables[0].Columns[0].ColumnName;
            ddlmodule.DataTextField = ds_module.Tables[0].Columns[1].ColumnName;
            ddlmodule.DataBind();
            ddlmodule.Items.Insert(0, "--निवडा--");
            ddlmodule.SelectedIndex = 0;
        }

    }
    void FillQuestType(RadioButtonList rbtnname)
    {
        ds_module = objclsCommFun.funReturnDataSet("rcis_uni.m_faq_type", "serial,faq_type", "", "");
        if (ds_module.Tables[0].Rows.Count > 0)
        {
            if (ds_module.Tables[0].Rows.Count > 0)
            {
                Hashtable mod = new Hashtable();
                foreach (DataRow dr in ds_module.Tables[0].Rows)
                {
                    mod.Add(Convert.ToString(dr["serial"]), Convert.ToString(dr["faq_type"]));

                }

                rbtnname.DataSource = mod;
                rbtnname.DataValueField = "Key";
                rbtnname.DataTextField = "Value";
                rbtnname.DataBind();
            }

        }

    }
    protected void grdQuestion_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            pnlModule.Visible = true;
            pnlMiddle.Visible = false;
            pnlforword.Visible = false;
            PnlSelect.Visible = false;
            btnAnswer.Enabled = false;
            btnForword.Enabled = false;
            btnRevert.Enabled = false;

            Lbtnfile1.Visible = false;
            Lbtnfile2.Visible = false;
            Lbtnfile3.Visible = false;
            Lbtnfile4.Visible = false;
            Lbtnfile5.Visible = false;

            DataSet ds = new DataSet();
            grdQuestion.PageIndex = 0;

            int index = Convert.ToInt32(e.NewSelectedIndex.ToString());
            ViewState["index"] = index;
            Label lblQuestion = (Label)grdQuestion.Rows[index].FindControl("lblQuestion");
            Label lblsrid = (Label)grdQuestion.Rows[index].FindControl("lblsr_id");
            ViewState["question"] = lblQuestion.Text;
            foreach (GridViewRow row in grdQuestion.Rows)
            {
                if (row.RowIndex == index)
                {
                    row.BackColor = System.Drawing.Color.MistyRose;
                }
                else
                {
                    row.BackColor = System.Drawing.Color.Transparent;
                }
            }

            // ds = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo e", "mut_name,mut_no,rtrim(((CASE WHEN e.pin<>'' THEN cast(e.pin as text)|| '/' WHEN e.pin='' THEN '' END) ||(CASE WHEN e.pin1<>'' THEN cast(e.pin1 as text)|| '/' WHEN e.pin1='' THEN '' END)||(CASE WHEN e.pin2<>'' THEN cast(e.pin2 as text)|| '/' WHEN e.pin2='' THEN '' END) ||(CASE WHEN e.pin3<>'' THEN cast(e.pin3 as text)|| '/' WHEN e.pin3='' THEN '' END)  ||(CASE WHEN e.pin4<>'' THEN cast(e.pin4 as text)|| '/' WHEN e.pin4='' THEN '' END) || (CASE WHEN e.pin5<>'' THEN cast(e.pin5 as text)|| '/' WHEN e.pin5='' THEN '' END)  ||  (CASE WHEN e.pin6<>'' THEN cast(e.pin6 as text)|| '/' WHEN e.pin6='' THEN '' END) || (CASE WHEN e.pin7<>'' THEN cast(e.pin7 as text)|| '/' WHEN e.pin7='' THEN '' END) || (CASE WHEN e.pin8<>'' THEN cast(e.pin8 as text)|| '/' WHEN e.pin8='' THEN '' END)),'/')AS pincase,filename1,filename2,filename3,filename4,filename5,app_id,module_id,sub_module_id", "sr_id=" + Convert.ToInt32(lblsrid.Text) + " and qstn_txt='" + lblQuestion.Text + "' ", "");

            if (Convert.ToString(ViewState["user_type"]) == "DBA")
            {

                ds = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo e", "mut_name,mut_no,rtrim(((CASE WHEN e.pin<>'' THEN cast(e.pin as text)|| '/' WHEN e.pin='' THEN '' END) ||(CASE WHEN e.pin1<>'' THEN cast(e.pin1 as text)|| '/' WHEN e.pin1='' THEN '' END)||(CASE WHEN e.pin2<>'' THEN cast(e.pin2 as text)|| '/' WHEN e.pin2='' THEN '' END) ||(CASE WHEN e.pin3<>'' THEN cast(e.pin3 as text)|| '/' WHEN e.pin3='' THEN '' END)  ||(CASE WHEN e.pin4<>'' THEN cast(e.pin4 as text)|| '/' WHEN e.pin4='' THEN '' END) || (CASE WHEN e.pin5<>'' THEN cast(e.pin5 as text)|| '/' WHEN e.pin5='' THEN '' END)  ||  (CASE WHEN e.pin6<>'' THEN cast(e.pin6 as text)|| '/' WHEN e.pin6='' THEN '' END) || (CASE WHEN e.pin7<>'' THEN cast(e.pin7 as text)|| '/' WHEN e.pin7='' THEN '' END) || (CASE WHEN e.pin8<>'' THEN cast(e.pin8 as text)|| '/' WHEN e.pin8='' THEN '' END)),'/')AS pincase,filename1,filename2,filename3,filename4,filename5,app_id,module_id,sub_module_id,district_code,taluka_code ,surveyno", "sr_id=" + Convert.ToInt32(lblsrid.Text) + " and qstn_txt='" + lblQuestion.Text + "' ", "");
                pnl.Visible = false;
            }
            else if (Convert.ToString(ViewState["user_type"]) == "DDE")
            {
                ds = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo e,rcis_uni.m_faq_type b", "mut_name,mut_no,rtrim(((CASE WHEN e.pin<>'' THEN cast(e.pin as text)|| '/' WHEN e.pin='' THEN '' END) ||(CASE WHEN e.pin1<>'' THEN cast(e.pin1 as text)|| '/' WHEN e.pin1='' THEN '' END)||(CASE WHEN e.pin2<>'' THEN cast(e.pin2 as text)|| '/' WHEN e.pin2='' THEN '' END) ||(CASE WHEN e.pin3<>'' THEN cast(e.pin3 as text)|| '/' WHEN e.pin3='' THEN '' END)  ||(CASE WHEN e.pin4<>'' THEN cast(e.pin4 as text)|| '/' WHEN e.pin4='' THEN '' END) || (CASE WHEN e.pin5<>'' THEN cast(e.pin5 as text)|| '/' WHEN e.pin5='' THEN '' END)  ||  (CASE WHEN e.pin6<>'' THEN cast(e.pin6 as text)|| '/' WHEN e.pin6='' THEN '' END) || (CASE WHEN e.pin7<>'' THEN cast(e.pin7 as text)|| '/' WHEN e.pin7='' THEN '' END) || (CASE WHEN e.pin8<>'' THEN cast(e.pin8 as text)|| '/' WHEN e.pin8='' THEN '' END)),'/')AS pincase,filename1,filename2,filename3,filename4,filename5,app_id,module_id,sub_module_id,dba_remark as remark,b.faq_type,district_code,taluka_code,surveyno", "sr_id=" + Convert.ToInt32(lblsrid.Text) + " and qstn_txt='" + lblQuestion.Text + "' and e.qstn_type=b.serial::text  ", "");
                pnl.Visible = true;
            }
            else if (Convert.ToString(ViewState["user_type"]) == "SCO")
            {
                ds = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo e,rcis_uni.m_faq_type b", "mut_name,mut_no,rtrim(((CASE WHEN e.pin<>'' THEN cast(e.pin as text)|| '/' WHEN e.pin='' THEN '' END) ||(CASE WHEN e.pin1<>'' THEN cast(e.pin1 as text)|| '/' WHEN e.pin1='' THEN '' END)||(CASE WHEN e.pin2<>'' THEN cast(e.pin2 as text)|| '/' WHEN e.pin2='' THEN '' END) ||(CASE WHEN e.pin3<>'' THEN cast(e.pin3 as text)|| '/' WHEN e.pin3='' THEN '' END)  ||(CASE WHEN e.pin4<>'' THEN cast(e.pin4 as text)|| '/' WHEN e.pin4='' THEN '' END) || (CASE WHEN e.pin5<>'' THEN cast(e.pin5 as text)|| '/' WHEN e.pin5='' THEN '' END)  ||  (CASE WHEN e.pin6<>'' THEN cast(e.pin6 as text)|| '/' WHEN e.pin6='' THEN '' END) || (CASE WHEN e.pin7<>'' THEN cast(e.pin7 as text)|| '/' WHEN e.pin7='' THEN '' END) || (CASE WHEN e.pin8<>'' THEN cast(e.pin8 as text)|| '/' WHEN e.pin8='' THEN '' END)),'/')AS pincase,filename1,filename2,filename3,filename4,filename5,app_id,module_id,sub_module_id,dde_remark as remark,b.faq_type,district_code,taluka_code,surveyno", "sr_id=" + Convert.ToInt32(lblsrid.Text) + " and qstn_txt='" + lblQuestion.Text + "' and e.qstn_type=b.serial::text ", "");
                pnl.Visible = true;
            }
            else if (Convert.ToString(ViewState["user_type"]) == "NIC")
            {
                ds = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo e,rcis_uni.m_faq_type b", "mut_name,mut_no,rtrim(((CASE WHEN e.pin<>'' THEN cast(e.pin as text)|| '/' WHEN e.pin='' THEN '' END) ||(CASE WHEN e.pin1<>'' THEN cast(e.pin1 as text)|| '/' WHEN e.pin1='' THEN '' END)||(CASE WHEN e.pin2<>'' THEN cast(e.pin2 as text)|| '/' WHEN e.pin2='' THEN '' END) ||(CASE WHEN e.pin3<>'' THEN cast(e.pin3 as text)|| '/' WHEN e.pin3='' THEN '' END)  ||(CASE WHEN e.pin4<>'' THEN cast(e.pin4 as text)|| '/' WHEN e.pin4='' THEN '' END) || (CASE WHEN e.pin5<>'' THEN cast(e.pin5 as text)|| '/' WHEN e.pin5='' THEN '' END)  ||  (CASE WHEN e.pin6<>'' THEN cast(e.pin6 as text)|| '/' WHEN e.pin6='' THEN '' END) || (CASE WHEN e.pin7<>'' THEN cast(e.pin7 as text)|| '/' WHEN e.pin7='' THEN '' END) || (CASE WHEN e.pin8<>'' THEN cast(e.pin8 as text)|| '/' WHEN e.pin8='' THEN '' END)),'/')AS pincase,filename1,filename2,filename3,filename4,filename5,app_id,module_id,sub_module_id,sco_remark  as remark,b.faq_type,district_code,taluka_code,surveyno", "sr_id=" + Convert.ToInt32(lblsrid.Text) + " and qstn_txt='" + lblQuestion.Text + "' and e.qstn_type=b.serial::text ", "");
                pnl.Visible = true;
            }

            if (ds != null || ds.Tables[0].Rows.Count > 0)
            {
                if ((ds.Tables[0].Rows[0]["filename1"]) == "" && (ds.Tables[0].Rows[0]["filename2"]) == "" && (ds.Tables[0].Rows[0]["filename3"]) == "" && (ds.Tables[0].Rows[0]["filename4"]) == "" && (ds.Tables[0].Rows[0]["filename5"]) == "")
                {
                    Label1.Text = "प्रश्नासोबत  Screenshot जोडलेल्या नाही ";
                }
                else
                {
                    Label1.Text = "प्रश्नासोबत जोडलेल्या Screenshot पाहण्यासाठी खालील लिंकवर  क्लिक करा :";
                    Hashtable filelist = new Hashtable();


                    if ((ds.Tables[0].Rows[0]["filename1"]) != "")
                    {
                        Lbtnfile1.Enabled = true;
                        Lbtnfile1.Visible = true;
                        Lbtnfile1.Text = Convert.ToString(ds.Tables[0].Rows[0]["filename1"]);
                        filelist.Add(1, Lbtnfile1.Text);
                    }
                    if ((ds.Tables[0].Rows[0]["filename2"]) != "")
                    {
                        Lbtnfile2.Enabled = true;
                        Lbtnfile2.Visible = true;
                        Lbtnfile2.Text = Convert.ToString(ds.Tables[0].Rows[0]["filename2"]);
                        filelist.Add(2, Lbtnfile2.Text);
                    }
                    if ((ds.Tables[0].Rows[0]["filename3"]) != "")
                    {
                        Lbtnfile3.Enabled = true;
                        Lbtnfile3.Visible = true;
                        Lbtnfile3.Text = Convert.ToString(ds.Tables[0].Rows[0]["filename3"]);
                        filelist.Add(3, Lbtnfile3.Text);
                    }
                    if ((ds.Tables[0].Rows[0]["filename4"]) != "")
                    {
                        Lbtnfile4.Enabled = true;
                        Lbtnfile4.Visible = true;
                        Lbtnfile4.Text = Convert.ToString(ds.Tables[0].Rows[0]["filename4"]);
                        filelist.Add(4, Lbtnfile4.Text);

                    }
                    if ((ds.Tables[0].Rows[0]["filename5"]) != "")
                    {
                        Lbtnfile5.Enabled = true;
                        Lbtnfile5.Visible = true;
                        Lbtnfile5.Text = Convert.ToString(ds.Tables[0].Rows[0]["filename5"]);
                        filelist.Add(5, Lbtnfile5.Text);
                    }
                    ViewState["filelist"] = filelist;
                }

                ddlappname.SelectedIndex = Convert.ToInt32(ds.Tables[0].Rows[0]["app_id"]);
                ddlmodule.SelectedIndex = Convert.ToInt32(ds.Tables[0].Rows[0]["module_id"]);
                ddlsubmodule.SelectedIndex = Convert.ToInt32(ds.Tables[0].Rows[0]["sub_module_id"]);
                txtmuttype.Text = Convert.ToString(ds.Tables[0].Rows[0]["mut_name"]);
                TextMutxt.Text = Convert.ToString(ds.Tables[0].Rows[0]["mut_no"]);
                //multiple survey 4 april 2016
                txtsurvey.Text = Convert.ToString(ds.Tables[0].Rows[0]["surveyno"]);
                // txtsurvey.Text = Convert.ToString(ds.Tables[0].Rows[0]["pincase"]);
                //txtgrdremark.Text = Convert.ToString(ds.Tables[0].Rows[0]["remark"]);
                //txtfaqtype.Text = Convert.ToString(ds.Tables[0].Rows[0]["faq_type"]);

                string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
                string path = drive + "\\ERROR_REPORT\\";
                path += Convert.ToString(ds.Tables[0].Rows[0]["district_code"]) + "\\" + Convert.ToString(ds.Tables[0].Rows[0]["taluka_code"]) + "\\";
                Session["path"] = path;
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
    protected void clear(string op)
    {
        switch (op)
        {
            case "Question":
                pnlFAQ.Visible = false;
                break;

            case "FAQ":
                pnlQuestionGrid.Visible = false;
                // pnlAnswer.Visible = false;
                break;
        }
    }

    public void FillQuestion()
    {
        int Srno = 1;
        hfOperation.Value = "Question";
        this.clear(hfOperation.Value);
        string userttype = Convert.ToString(ViewState["user_type"]);
        if (Convert.ToString(ViewState["user_type"]) == "DBA")
        {
            // ds_ques = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_faq_type b ", "'' as SrNo,qstn_txt as question,sr_id,village_name,qstn_date::date as qdate,'' as taluka_name,''as  district_name ", " a.district_code='" + Convert.ToString(ViewState["district_code"]) + "' and taluka_code='" + Convert.ToString(ViewState["taluka_code"]) + "'  and (ans_txt='0' or ans_txt='') and user_type='DBA' and a.qstn_type=b.serial::text and b.serial=" + rbtnqgridtype.SelectedValue + "", "qstn_date DESC");
            ds_ques = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a ", "'' as SrNo,qstn_txt as question,sr_id,village_name,qstn_date::date as qdate,'' as taluka_name,''as  district_name ", " a.district_code='" + Convert.ToString(ViewState["district_code"]) + "' and taluka_code='" + Convert.ToString(ViewState["taluka_code"]) + "'  and (ans_txt='0' or ans_txt='') and user_type='DBA' ", "qstn_date DESC");
        }
        else if (Convert.ToString(ViewState["user_type"]) == "DDE")
        {
            // ds_ques = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_faq_type b, rcis_uni.m_taluka_census c ,rcis_uni.m_district_census d ", "'' as SrNo,qstn_txt as question,sr_id,village_name,qstn_date::date as qdate,taluka_name,''as  district_name ", "a.district_code='" + Convert.ToString(ViewState["district_code"]) + "'  and (ans_txt='0' or ans_txt='') and user_type='DDE' and a.qstn_type=b.serial::text and b.serial=" + rbtnqgridtype.SelectedValue + " and a.taluka_code=c.taluka_code and a.district_code=c.district_code and d.district_code=c.district_code", "qstn_date DESC");
            ds_ques = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_faq_type b, rcis_uni.m_taluka_census c ,rcis_uni.m_district_census d ", "'' as SrNo,qstn_txt as question,sr_id,village_name,qstn_date::date as qdate,taluka_name,''as  district_name ", "a.district_code='" + Convert.ToString(ViewState["district_code"]) + "'  and (ans_txt='0' or ans_txt='') and user_type='DDE' and a.qstn_type=b.serial::text  and a.taluka_code=c.taluka_code and a.district_code=c.district_code and d.district_code=c.district_code", "qstn_date DESC");
        }
        else if (Convert.ToString(ViewState["user_type"]) == "SCO")
        {
            //ds_ques = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_faq_type b,rcis_uni.m_taluka_census c ,rcis_uni.m_district_census d  ", "'' as SrNo,qstn_txt as question,sr_id,village_name,qstn_date::date as qdate,district_name,taluka_name", " (ans_txt='0' or ans_txt='') and user_type='SCO' and a.qstn_type=b.serial::text and b.serial=" + rbtnqgridtype.SelectedValue + " and a.taluka_code=c.taluka_code and a.district_code=d.district_code and a.district_code=c.district_code ", "qstn_date DESC");
            ds_ques = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_faq_type b,rcis_uni.m_taluka_census c ,rcis_uni.m_district_census d  ", "'' as SrNo,qstn_txt as question,sr_id,village_name,qstn_date::date as qdate,district_name,taluka_name", " (ans_txt='0' or ans_txt='') and user_type='SCO' and a.qstn_type=b.serial::text  and a.taluka_code=c.taluka_code and a.district_code=d.district_code and a.district_code=c.district_code ", "qstn_date DESC");
        }
        else if (Convert.ToString(ViewState["user_type"]) == "NIC")
        {
            ds_ques = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_faq_type b, rcis_uni.m_taluka_census c ,rcis_uni.m_district_census d ", "'' as SrNo,qstn_txt as question,sr_id,village_name,qstn_date::date as qdate,district_name,taluka_name", " (ans_txt='0' or ans_txt='') and user_type='NIC' and a.qstn_type=b.serial::text  and a.taluka_code=c.taluka_code and a.district_code=d.district_code and a.district_code=c.district_code ", "qstn_date DESC");
            //  ds_ques = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_faq_type b, rcis_uni.m_taluka_census c ,rcis_uni.m_district_census d ", "'' as SrNo,qstn_txt as question,sr_id,village_name,qstn_date::date as qdate,district_name,taluka_name", " (ans_txt='0' or ans_txt='') and user_type='NIC' and a.qstn_type=b.serial::text and b.serial=" + rbtnqgridtype.SelectedValue + " and a.taluka_code=c.taluka_code and a.district_code=d.district_code and a.district_code=c.district_code ", "qstn_date DESC");
        }

        if (ds_ques.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow dr in ds_ques.Tables[0].Rows)
            {
                dr["SrNo"] = Srno++;
            }
            pnlQuestionGrid.Visible = true;
            grdQuestion.Visible = true;
            grdQuestion.PageIndex = 0;
            grdQuestion.DataSource = ds_ques;
            ViewState["ds_ques"] = ds_ques;
            grdQuestion.DataBind();
        }
        else
        {
            pnlQuestionGrid.Visible = false;
            string popupScript = "<script language='javascript'>alert('सर्व प्रश्नांची उत्तरं दिली आहेत!');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }

    protected void lnkAllFAQ_Click(object sender, EventArgs e)
    {
        mainpnl.Visible = false;
        pnlNonAnswer.Visible = false;
 
        pnlQuestionGrid.Visible = false;
        mainpnl.Visible = false;
        pnlFAQ.Visible = true;
        grdFAQ.Visible = false;
        hfOperation.Value = "FAQ";
        this.clear(hfOperation.Value);
        FillQuestType(rbtqtype);

    }
    protected void grdQuestion_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdQuestion.PageIndex = e.NewPageIndex;
        grdQuestion.DataSource = (DataSet)ViewState["ds_ques"];
        grdQuestion.DataBind();
    }
    protected void Lbtnfile1_Click(object sender, EventArgs e)
    {
        string filename = Lbtnfile1.Text;
        ShowFile(filename);
    }
    protected void Lbtnfile2_Click(object sender, EventArgs e)
    {
        string filename = Lbtnfile2.Text;
        ShowFile(filename);
    }
    protected void Lbtnfile3_Click(object sender, EventArgs e)
    {
        string filename = Lbtnfile3.Text;
        ShowFile(filename);
    }
    protected void Lbtnfile4_Click(object sender, EventArgs e)
    {
        string filename = Lbtnfile4.Text;
        ShowFile(filename);
    }
    protected void Lbtnfile5_Click(object sender, EventArgs e)
    {
        string filename = Lbtnfile5.Text;
        ShowFile(filename);
    }
    public void ShowFile(string filename)
    {
        string path = (string)Session["path"];
        path += filename;
        System.IO.FileInfo file = new System.IO.FileInfo(path);
        String fileExtension = System.IO.Path.GetExtension(filename).ToLower();
        if (file.Exists)
        {
            Response.Clear();
            Response.ClearContent();

            Response.AddHeader("Content-Disposition", "attachment;filename=" + file.FullName);
            if (fileExtension == ".jpg" || fileExtension == ".jpeg")
            {
                Response.ContentType = "image/jpeg";
            }
            else if (fileExtension == ".png")
            {
                Response.ContentType = "image/png";
            }
            else if (fileExtension == ".pdf")
            {
                Response.ContentType = "application/pdf";
            }
            Response.ContentType = "application/pdf";// '"application/msword" '"application/msword";
            Response.WriteFile(file.FullName);
            Response.Flush();
            Response.End();
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('निवडलेली  फाइल उपलबद्ध नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {

        try
        {
            Label lbid = (Label)grdQuestion.Rows[Convert.ToInt32(ViewState["index"])].FindControl("lblsr_id");
            int id = Convert.ToInt32(lbid.Text);

            grdQuestion.Rows[Convert.ToInt32(ViewState["index"])].BackColor = System.Drawing.Color.Transparent;

            if (txtAnswer.Text != "")
            {
                if (Convert.ToString(ViewState["CommandName"]) == "Answer")
                {

                    if (Convert.ToString(ViewState["user_type"]) == "DBA")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "status='Solved',qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "', ans_txt= '" + txtAnswer.Text + "',dba_ans='" + txtAnswer.Text + "',ans_date=now(),dba_ans_date=now(),solvedby='" + Convert.ToString(ViewState["username"]) + "'", "sr_id=" + id + "");
                    }
                    else if (Convert.ToString(ViewState["user_type"]) == "DDE")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "status='Solved',qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "',ans_txt= '" + txtAnswer.Text + "',dde_ans='" + txtAnswer.Text + "',ans_date=now(),dde_ans_date=now(),solvedby='" + Convert.ToString(ViewState["username"]) + "'", "sr_id=" + id + "");
                    }
                    else if (Convert.ToString(ViewState["user_type"]) == "SCO")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "status='Solved',qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "',ans_txt= '" + txtAnswer.Text + "',sco_ans='" + txtAnswer.Text + "',ans_date=now(),sco_ans_date=now(),solvedby='" + Convert.ToString(ViewState["username"]) + "'", "sr_id=" + id + "");
                    }
                    else if (Convert.ToString(ViewState["user_type"]) == "NIC")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "status='Solved',qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "',ans_txt= '" + txtAnswer.Text + "',nic_ans='" + txtAnswer.Text + "',ans_date=now(),nic_ans_date=now(),solvedby='" + Convert.ToString(ViewState["username"]) + "'", "sr_id=" + id + "");
                    }
                    txtAnswer.Text = "";
                    pnlModule.Visible = false;
                    pnlforword.Visible = false;
                    PnlSelect.Visible = false;
                    pnlMiddle.Visible = false;
                    //file delete functionality,....
                    Hashtable h = (Hashtable)ViewState["filelist"];
                    int i = h.Count;

                    foreach (object J in h.Values)
                    {
                        string path = (string)Session["path"];
                        path += Convert.ToString(J);
                        System.IO.FileInfo file = new System.IO.FileInfo(path);
                        if (file.Exists)
                        {
                            file.Delete();
                        }

                    }

                    string popupscript = "<script language='javascript'>alert('उत्तर यशस्वीरीत्या साठवले आहे!')</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupscript);
                    FillQuestion();
                }
            }
            else if (Textremark.Text != "")
            {

                if (Convert.ToString(ViewState["CommandName"]) == "Forword")
                {

                    if (Convert.ToString(ViewState["user_type"]) == "DBA")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "datebydba=now(),qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "',user_type='" + ddllist.SelectedItem.Text + "',dba_remark='" + Textremark.Text + "',remark='" + Textremark.Text + "'", "sr_id=" + id + "");
                    }
                    else if (Convert.ToString(ViewState["user_type"]) == "DDE")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "datebydde=now(),qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "',user_type='" + ddllist.SelectedItem.Text + "',dde_remark='" + Textremark.Text + "',remark='" + Textremark.Text + "'", "sr_id=" + id + "");
                    }
                    else if (Convert.ToString(ViewState["user_type"]) == "SCO")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "datebysco=now(),qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "',user_type='" + ddllist.SelectedItem.Text + "',sco_remark='" + Textremark.Text + "',remark='" + Textremark.Text + "'", "sr_id=" + id + "");
                    }

                    Textremark.Text = "";
                    pnlModule.Visible = false;
                    pnlforword.Visible = false;
                    PnlSelect.Visible = false;
                    pnlMiddle.Visible = false;
                    string popupscript = "<script language='javascript'>alert('प्रश्न पुढे " + ddllist.SelectedItem.Text + " कडे  पाठवला आहे !')</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupscript);
                    FillQuestion();
                }
                else if (Convert.ToString(ViewState["CommandName"]) == "Revert")
                {
                    if (Convert.ToString(ViewState["user_type"]) == "DDE")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "datebydde=now(),qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "',user_type='" + ddllist.SelectedItem.Text + "',dde_remark='" + Textremark.Text + "',remark='" + Textremark.Text + "'", "sr_id=" + id + "");
                    }
                    else if (Convert.ToString(ViewState["user_type"]) == "SCO")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "datebysco=now(),qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "',user_type='" + ddllist.SelectedItem.Text + "',sco_remark='" + Textremark.Text + "',remark='" + Textremark.Text + "'", "sr_id=" + id + "");
                    }
                    else if (Convert.ToString(ViewState["user_type"]) == "NIC")
                    {
                        objclsCommFun.funUpdateValue("rcis_uni.bugrptinfo", "datebynic=now(),qstn_type='" + Convert.ToString(ViewState["qstn_type"]) + "',user_type='" + ddllist.SelectedItem.Text + "',nic_remark='" + Textremark.Text + "',remark='" + Textremark.Text + "'", "sr_id=" + id + "");
                    }

                    Textremark.Text = "";
                    pnlModule.Visible = false;
                    pnlforword.Visible = false;
                    PnlSelect.Visible = false;
                    string popupscript = "<script language='javascript'>alert('प्रश्न मागे " + ddllist.SelectedItem.Text + " कडे पाठवला आहे !')</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupscript);
                    FillQuestion();
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('योग्य माहिती  भरा !');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert('आज्ञावलीतील अडचणीची माहिती साठवण्यात त्रुटी आहे  ');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnCancel_Click1(object sender, EventArgs e)
    {
        FillQuestion();
        pnlMiddle.Visible = false;
        PnlSelect.Visible = false;
        pnlforword.Visible = false;
        pnlModule.Visible = false;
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

    protected void btnAnswer_Click(object sender, EventArgs e)
    {
        SetFocus(txtAnswer);
        ViewState["CommandName"] = "Answer";
        pnlMiddle.Visible = true;
        PnlSelect.Visible = true;
        pnlforword.Visible = false;
    }
    protected void btnForword_Click(object sender, EventArgs e)
    {
        ViewState["CommandName"] = "Forword";
        ddllist.Enabled = false;
        if (Convert.ToString(ViewState["user_type"]) == "DBA")
        {
            ddllist.SelectedItem.Text = "DDE";
        }
        else if (Convert.ToString(ViewState["user_type"]) == "DDE")
        {
            ddllist.SelectedItem.Text = "SCO";
        }
        else if (Convert.ToString(ViewState["user_type"]) == "SCO")
        {
            ddllist.SelectedItem.Text = "NIC";
        }

        pnlMiddle.Visible = true;
        PnlSelect.Visible = false;
        pnlforword.Visible = true;
    }
    protected void btnRevert_Click(object sender, EventArgs e)
    {
        ViewState["CommandName"] = "Revert";
        ddllist.Enabled = false;
        if (Convert.ToString(ViewState["user_type"]) == "DDE")
        {
            ddllist.SelectedItem.Text = "DBA";
        }
        else if (Convert.ToString(ViewState["user_type"]) == "SCO")
        {
            ddllist.SelectedItem.Text = "DDE";
        }
        else if (Convert.ToString(ViewState["user_type"]) == "NIC")
        {
            ddllist.SelectedItem.Text = "SCO";
        }
        pnlMiddle.Visible = true;
        PnlSelect.Visible = false;
        pnlforword.Visible = true;
    }
    protected void rbtnquestiontype_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtnquestiontype.SelectedIndex > -1)
        {
            ViewState["qstn_type"] = rbtnquestiontype.SelectedValue;
            Modalpopup.Show();
            pnlAddEdit.Visible = true;
            lblmsg.Visible = false;
            if (Convert.ToInt16(rbtnquestiontype.SelectedValue) == 1)
            {
                lblmsg.Visible = true;
                lblmsg.Text = "या प्रकारचे प्रश्न डी.बी.ए. ने  सोडविणे  अनिवार्य आहे";
                btnyes.Enabled = true;
                btnNo.Enabled = false;
            }
            else
            {
                btnyes.Enabled = true;
                btnNo.Enabled = true;
            }

        }
    }
    protected void btnyes_Click(object sender, EventArgs e)
    {
        if (rbtnquestiontype.SelectedIndex > -1)
        {
            btnAnswer.Enabled = true;
            btnForword.Enabled = false;
            btnRevert.Enabled = false;
            Modalpopup.Hide();
            pnlAddEdit.Visible = false;

            ViewState["showpopup"] = "false";

        }
        else
        {

            //string popupscript = "<script language='javascript'>alert('कृपया प्रश्नाचा प्रकार निवडा ')</script>";
            // ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupscript);
            lblmsg.Visible = true;
            lblmsg.Text = "कृपया प्रश्नाचा प्रकार निवडा ";
            Modalpopup.Show();
            pnlAddEdit.Visible = true;
            ViewState["showpopup"] = "true";
        }
    }
    protected void btnNo_Click(object sender, EventArgs e)
    {
        if (rbtnquestiontype.SelectedIndex > -1)
        {
            Modalpopup.Hide();
            pnlAddEdit.Visible = false;
            ViewState["showpopup"] = "false";

            if (Convert.ToString(ViewState["user_type"]) == "DBA")
            {
                btnAnswer.Enabled = false;
                btnForword.Enabled = true;
                btnRevert.Enabled = false;
            }
            else if (Convert.ToString(ViewState["user_type"]) == "NIC")
            {
                btnAnswer.Enabled = false;
                btnForword.Enabled = false;
                btnRevert.Enabled = true;
            }
            else
            {
                btnAnswer.Enabled = false;
                btnForword.Enabled = true;
                btnRevert.Enabled = true;
            }
        }
        else
        {

            //  string popupscript = "<script language='javascript'>alert('कृपया प्रश्नाचा प्रकार निवडा ')</script>";
            //  ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupscript);
            lblmsg.Visible = true;
            lblmsg.Text = "कृपया प्रश्नाचा प्रकार निवडा ";
            Modalpopup.Show();
            pnlAddEdit.Visible = true;
            ViewState["showpopup"] = "true";
        }
    }
    protected void btn_Click(object sender, EventArgs e)
    {

        pnlMiddle.Visible = false;
        pnlforword.Visible = false;
        PnlSelect.Visible = false;
        btnAnswer.Enabled = false;
        btnForword.Enabled = false;
        btnRevert.Enabled = false;
        lblmsg.Visible = false;

        btnyes.Enabled = false;
        btnNo.Enabled = false;
        pnlAddEdit.Visible = true;
        Modalpopup.Show();
        ViewState["showpopup"] = "true";
        FillQuestType(rbtnquestiontype);
        //if (Convert.ToString(ViewState["qstn_type"]) == null || Convert.ToString(ViewState["qstn_type"]) != "")
        //{
        //    rbtnquestiontype.SelectedValue = Convert.ToString(ViewState["qstn_type"]);

        //}
        //else
        //{
        //    rbtnquestiontype.SelectedIndex = -1;
        //}
    }
    protected void btncanclepop_Click(object sender, EventArgs e)
    {
        rbtnquestiontype.SelectedIndex = -1;
        Modalpopup.Hide();
        pnlAddEdit.Visible = false;
        ViewState["showpopup"] = "false";
    }
    protected void rbtqtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            int Srno = 1;
            grdFAQ.Visible = false;
            //ansby column added on 5 th april
            // ds_faq = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_district_census b", "'' as SrNo,b.district_name,(case when a.taluka_code=null then '' else (select c.taluka_name from rcis_uni.m_taluka_census c where a.taluka_code=c.taluka_code and a.district_code=c.district_code limit 1) END ) as taluka_name,a.qstn_txt,a.ans_txt,a.qstn_date::date as qdate,a.ans_date::date as adate,a.village_name,a.qstn_type", "a.district_code=b.district_code   and a.ans_txt<>'' and a.ans_txt<>'0' and status='Solved'", "qdate DESC");
            ds_faq = objclscommon.funReturnDataSet("rcis_uni.bugrptinfo a,rcis_uni.m_faq_type b", "'' as SrNo,a.qstn_txt,a.ans_txt,a.qstn_date::date as qdate,a.ans_date::date as adate,a.village_name,b.faq_type as qtype,solvedby||' ( '||user_type||' )' as ansby", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and a.ans_txt<>'' and a.ans_txt<>'0' and status='Solved' and a.qstn_type=b.serial::text and b.serial=" + rbtqtype.SelectedValue + " ", "qdate DESC");
            if (ds_faq.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds_faq.Tables[0].Rows)
                {
                    dr["SrNo"] = Srno++;
                }
                pnlFAQ.Visible = true;
                grdFAQ.Visible = true;
                grdFAQ.PageIndex = 0;
                grdFAQ.DataSource = ds_faq;
                ViewState["ds_faq"] = ds_faq;
                grdFAQ.DataBind();
            }
            else
            {
                pnlFAQ.Visible = false;
                string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
        catch (Exception ex)
        {
            string popupScript = "<script language='javascript'>alert(' : " + ex.Message.Replace("'", " ") + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void rbtnqgridtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillQuestion();
        pnlModule.Visible = true;
        pnlMiddle.Visible = false;
        pnlforword.Visible = false;
        PnlSelect.Visible = false;
        mainpnl.Visible = true;
        pnlFAQ.Visible = false;
    }



    protected void lnlnotans_Click(object sender, EventArgs e)
    {
        //hfoperation.Value = "FAQ";
        //this.clear(hfoperation.Value);
        try
        {
            int Srno = 1;

            mainpnl.Visible = false;
            pnlNonAnswer.Visible = true;
            pnlFAQ.Visible = false;
            pnlQuestionGrid.Visible = false;
            //unsolved question  by DBA and forworded to next level
         //   ds_faq = objclsCommFun.funReturnDataSet("rcis_uni.bugrptinfo a", "'' as SrNo, a.qstn_txt,a.ans_txt,a.qstn_date::date as qdate,a.village_name,user_type,remark,datebydba", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["talukacode"]) + "'  and status='Pending' and user_type<>'DBA'", "qdate DESC");
            ds_faq = objclsCommFun.funReturnDataSet("rcis_uni.bugrptinfo a", "'' as SrNo, a.qstn_txt,a.ans_txt,a.qstn_date::date as qdate,a.village_name,user_type,remark,datebydba::date as bydate", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["talukacode"]) + "'  and status='Pending' and user_type<>'DBA'", "qdate DESC");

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
            string popupScript = "<script language='javascript'>alert(' " + ex.Message.Replace("'", " ") + "');</script>";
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
}