using System;
using System.Data;
using System.Data.Common;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using Npgsql;
using System.ComponentModel;
using System.Reflection;

public partial class utility_generic_otherrights : System.Web.UI.Page
{
    #region [-- Global Variables --]

    clsCommonFunction obj;
    clsCommonFunction objCommFun;
    ClsVarsInformation objMutdetail;
    ClsSellerDetail objSellerDetail;
    clscommonfunedit objclscommfunedit;

    clsDateTime objdatetime = new clsDateTime();
    DataSet ds;
    string Mut_number;
    DataBaseHandler dbHandler;
    DbCommand dbCmd;

    #endregion

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        obj = new clsCommonFunction((clsUser)Session["User"]);
        objCommFun = new clsCommonFunction((clsUser)Session["User"]);
        objMutdetail = new ClsVarsInformation((clsUser)Session["User"]);
        objSellerDetail = new ClsSellerDetail((clsUser)Session["User"]);
        objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
    }

    #region [-- Page Load Event --]

    protected void Page_Load(object sender, EventArgs e)
     {
        try
        {
            if (!IsPostBack)
            {
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
             //   bindddlmutno();
            }
            else
            {
                if (Convert.ToString(Session["pageid"]) != Convert.ToString(ViewState[Convert.ToString(Session["pageid"])]))
                {
                    try
                    {
                        Session["ccode"] = "";
                        Response.Redirect("utility_pgVillageSelection.aspx", true);
                    }
                    catch (Exception ex) { }
                    return;
                }
            }

             
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

    #endregion

    public void bindddlmutno()
    {
        

        try
        {
            if (ddlmutno.SelectedValue == "--फेरफार क्रमांक निवडा--" || ddlmutno.SelectedValue=="")
            {
               // DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select mut_no,mut_name from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where  mut_type in (1,2,3,6,7,12,13,15,16,18,25,28,31,33,34,51,52,53,54,57,59,60,61,62,63,65,66,67,68) and ccode='" + Convert.ToString(Session["ccode"]) + "' and notice_issue_date is null and mut_no in (select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and or_code4 in (0,1)) order by mut_no");
                DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select mut_no,mut_name from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where  mut_type in (1,12,13,15,18,25,28,31,33,34,52,53,54,60,61,62,63,65,66,67,68) and ccode='" + Convert.ToString(Session["ccode"]) + "' and notice_issue_date is null and mut_no in (select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and or_code4 in (0,1)) order by mut_no");
              
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    ddlmutno.DataSource = ds;
                    ddlmutno.DataTextField = "mut_no";
                    ddlmutno.DataValueField = "mut_no";
                    ddlmutno.DataBind();
                    ddlmutno.Items.Insert(0, "--फेरफार क्रमांक निवडा--");
                    ddlmutno.Enabled = true;
                    ddlmutno.Visible = true;
                    lblmutno.Visible = true;
                }
            }
            else
            {
                if (Convert.ToBoolean(ViewState["ismarkor"]) == true && Convert.ToBoolean(ViewState["isaddor"]) == false)
                {
                    Session["dsalldatamark"] = null;
                   // cleargrid();

                    DataSet dspin = new DataSet();
                    dspin = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlmutno.SelectedValue) + "'  and or_code4 in (0,1) order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

                    if (dspin != null && dspin.Tables[0].Rows.Count > 0)
                    {
                        grdsurveymark.DataSource = dspin;
                        grdsurveymark.DataBind();
                        Session["dsalldatamark"] = dspin;
                        grdsurveymark.Visible = true;
                        btnaddsurvey.Visible = true;
                        btnaddsurvey.Enabled = true;
                    }
                    //pnlotherrigthtinfomark.Visible = true;
                    pnlotherrigthtinfomark.Visible = false;
                }
                else if (Convert.ToBoolean(ViewState["ismarkor"]) == false && Convert.ToBoolean(ViewState["isaddor"]) == true)
                {
                    Session["dsalldatamark"] = null;
                    cleargrid();
                    pnlotherrigthtinfomark.Visible = false;
                    bindotherright();
                }
            }
        }
        catch(Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    public void bindddlmut_no()
    {
        try
        {
            DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select mut_no,mut_name from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and notice_issue_date is null and mut_no in (select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "') order by mut_no");
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {

                ddlmutno.Visible = false;
                lblmutno.Visible = false;
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void ddlmutno_SelectedIndexChanged(object sender, EventArgs e)
    {
       
        if (Convert.ToBoolean(ViewState["isaddor"]) == true)
        {
            btnaddedsurvey.Text = "Show Already Added Survey";
        }
        else
        {
            btnaddedsurvey.Text = "Show Already Marked Survey";
        }
        Session["dsalldata"] = null;
        ViewState["dt_checked_records"] = null;
        ViewState["dt_checked_surveyfinal"] = null;
        ViewState["finalsurvey"] = null;

        ddlmutno.Visible = false;
        lblmutno.Visible = false;
        lblotherright.Visible = false;
        lblotherrightsub.Visible = false;
        ddlotherright.Visible = false;
        ddlotherright.ClearSelection();
        ddlotherrightsub.Items.Clear();
        ddlotherrightsub.Visible = false;
        lblotherrightsubdetails.Visible = false;
        txtotherrightsubdetails.Visible = false;
        btnaddedsurvey.Visible = false;
        lblotherrightsubdetails.Visible = false;
        txtotherrightsubdetails.Visible = false;
        lblfinaldata.Text = "";
        lblfinaldata.Visible = false;
        if (chkagree.Checked == true)
            chkagree.Checked = false;
        chkagree.Visible = false;
        pnldeal.Visible = true;
        txtdeal.Text = "";
        txtdeal.Visible = false;
        txtdealnew.Text = "";
        txtdealnew.Visible = false;
        btnsave.Visible = false;
        btnsavefinal.Visible = false;
        grdpin.DataSource = null;
        grdpin.DataBind();
        grdpin.Visible = false;
        btnaddsurvey.Visible = false;
        grdselected.DataSource = null;
        grdselected.DataBind();
        grdselected.Visible = false;
        txtotherrightsubdetails.Text = "";
        showalreadyaddedsurvey();
        grdform7oright.Visible = false;
        grdmarkfinal.Visible = false;
        grdsurveymark.Visible = false;
     
        
    }
    public void showalreadyaddedsurvey()
    {
        if (Convert.ToBoolean(ViewState["isaddor"]) == true)
        {
            //DataSet alreadyaddedpin = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct * from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a left join  " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlmutno.SelectedValue) + "' and type='Entry' order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            DataSet alreadyaddedpin = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select * from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a left join  " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlmutno.SelectedValue) + "' and type='Entry' order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            grdalreadyaddedsurvey.DataSource = alreadyaddedpin;
            grdalreadyaddedsurvey.DataBind();
            grdalreadyaddedsurvey.Visible = true;
            ModalPopupExtenderaddedSurvey.Show();
            ViewState["alreadyaddedpin"] = alreadyaddedpin;
            btnaddedsurvey.Text = "Show Already Added Survey";            
            grdalreadymarkedsurvey.Visible = false;
            Label2.Visible = true; Label3.Visible = false;
        }
        else
        {
            //DataSet alreadymarkedpin = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct * from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a left join  " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlmutno.SelectedValue) + "' and type='Mark' order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            DataSet alreadymarkedpin = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select * from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a left join  " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlmutno.SelectedValue) + "' and type='Mark' order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            grdalreadymarkedsurvey.DataSource = alreadymarkedpin;
            grdalreadymarkedsurvey.DataBind();
             grdalreadymarkedsurvey.Visible = true;           
            ModalPopupExtenderaddedSurvey.Show();
            ViewState["alreadymarkedpin"] = alreadymarkedpin;
            btnaddedsurvey.Text = "Show Already Marked Survey";            
            grdalreadyaddedsurvey.Visible = false;
            Label2.Visible = false; Label3.Visible = true;
            
        }
        pnladdedsurevy.Visible = true;
        btnclose.Visible = true;            
    }
    public void bindotherrightsub()
    {
        DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct other_rights_code ,other_rights_sub_code,other_rights_sub_name from " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub where other_rights_code='" + ddlotherright.SelectedValue.ToString() + "' order by other_rights_sub_name");
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            ddlotherrightsub.DataSource = ds;
            ddlotherrightsub.DataTextField = "other_rights_sub_name";
            ddlotherrightsub.DataValueField = "other_rights_sub_code";
            ddlotherrightsub.DataBind();
            ddlotherrightsub.Items.Insert(0, "--इतर अधिकार प्रकार निवडा--");
            ddlotherrightsub.Enabled = true;
            ddlotherrightsub.Visible = true;
            lblotherrightsub.Visible = true;            
        }
        else
        {
            ddlotherrightsub.DataSource = null;
            ddlotherrightsub.DataBind();
            lblotherrightsub.Visible = true;
             ddlotherrightsub.Visible = true;
            ddlotherrightsub.Enabled = false;
            ddlotherrightsub.Items.Clear();
        }
        lblotherrightsubdetails.Visible = true;
        txtotherrightsubdetails.Visible = true;
        txtotherrightsubdetails.Text = "";
        DataSet dspin = new DataSet();
        dspin=(DataSet)Session["dsalldata"];
        //if (Session["dsalldata"])
        //if(dspin==null || ds.Tables[0].Rows.Count==0)
        //{
        //    dspin = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlmutno.SelectedValue) + "' order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");            
            
        //}
        //else
        //{
        //    dspin = (DataSet)Session["dsalldata"];
        //}

        if (dspin != null && dspin.Tables[0].Rows.Count > 0)
        {
            grdpin.DataSource = dspin;
            grdpin.DataBind();
            Session["dsalldata"] = dspin;
            grdpin.Visible = true;
          
        }
        else
        {
            dspin = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlmutno.SelectedValue) + "' order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            Session["dsalldata"] = dspin;
            grdpin.DataSource = dspin;
            grdpin.DataBind();
            grdpin.Visible = true;
        }
    }
    protected void ddlmotherright_SelectedIndexChanged(object sender, EventArgs e)
    {

        bindotherrightsub();
    }
    
    private void createTbl(ref DataTable TableName, string colName, int Number_cols)
    {

        string[] strSplitArr = colName.Split(',');
        TableName.Columns.Clear();
        for (int i = 0; i < Number_cols; i++)
           TableName.Columns.Add(strSplitArr[i]);
        TableName.AcceptChanges();

    }
    public void mergeaddedmarkedsurvey()
    {
               DataSet ds = new DataSet();
               int other_right_sub_code = 0;
          
            if (ddlotherrightsub.SelectedValue != "")
            { other_right_sub_code = Convert.ToInt32(ddlotherrightsub.SelectedValue); }

            //if (ViewState["dt_checked_records"] != null)
            //{
                DataTable dt1 = (DataTable)ViewState["dt_checked_surveyfinal"];
                DataTable dt = (DataTable)ViewState["dt_checked_records"];
                if (dt1 != null && dt1.Rows.Count > 0 && dt != null && dt.Rows.Count > 0)
                {
                    dt.Merge(dt1);
                    dt.AcceptChanges();

                    ViewState["finalsurvey"] = dt.DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "other_rights_code", "other_rights_sub_code", "tenant_name", "mut_no", "usrno", "old_mut_no", "other_rights_name", "other_rights_sub_name", "other_right_details", "type", "mut_no_orights" });

                }
                else if (dt != null)
               {

                    ViewState["finalsurvey"] = dt.DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "other_rights_code", "other_rights_sub_code", "tenant_name", "mut_no", "usrno", "old_mut_no", "other_rights_name", "other_rights_sub_name", "other_right_details", "type", "mut_no_orights" });

                }
                else if (dt1 != null)
                {
                    ViewState["finalsurvey"] = dt1.DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "other_rights_code", "other_rights_sub_code", "tenant_name", "mut_no", "usrno", "old_mut_no", "other_rights_name", "other_rights_sub_name", "other_right_details", "type", "mut_no_orights" });

                }

                    btnsave.Enabled = true;
                    btnsave.Visible = true;                           //}
      }
    protected void btnsave_Click(object sender, EventArgs e)
    {     
            int count = grdselected.Rows.Count;            
            int other_right_sub_code = 0;
            DataTable dt1 = (DataTable)ViewState["dt_checked_surveyfinal"];
            if (ddlotherrightsub.SelectedValue != "")
            { other_right_sub_code = Convert.ToInt32(ddlotherrightsub.SelectedValue); }

                DataTable dt = (DataTable)ViewState["finalsurvey"];
                if (dt != null && dt.Rows.Count > 0)
                {

                    foreach (DataRow dr in dt.Rows)
                    {
                        // objclscommfunedit.funInserSingleRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,  pin8, other_rights_code, other_rights_sub_code, other_rights_deal_final,other_rights_deal,type", "'" + Convert.ToString(Session["ccode"]) + "','" + ddlmutno.SelectedValue.ToString().Trim() + "','" + dr["pin"] + "','" + dr["pin1"] + "','" + dr["pin2"] + "','" + dr["pin3"] + "','" + dr["pin4"] + "','" + dr["pin5"] + "','" + dr["pin6"] + "','" + dr["pin7"] + "','" + dr["pin8"] + "'," + dr["other_rights_code"] + "," + dr["other_rights_sub_code"] + ",'" + txtdeal.Text + "','" + dr["other_right_details"] + "','Entry'");
                        objclscommfunedit.funInserSingleRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,  pin8, other_rights_code, other_rights_sub_code, tenant_name,usrno,old_mut_no,mut_no_orights,type,other_rights_description,entry_date", "'" + Convert.ToString(Session["ccode"]) + "','" + ddlmutno.SelectedValue.ToString().Trim() + "','" + dr["pin"] + "','" + dr["pin1"] + "','" + dr["pin2"] + "','" + dr["pin3"] + "','" + dr["pin4"] + "','" + dr["pin5"] + "','" + dr["pin6"] + "','" + dr["pin7"] + "','" + dr["pin8"] + "'," + dr["other_rights_code"] + "," + dr["other_rights_sub_code"] + ",'" + dr["tenant_name"] + "','" + dr["usrno"] + "','" + dr["old_mut_no"] + "','" + dr["mut_no_orights"] + "','" + dr["type"] + "','" + dr["other_right_details"].ToString() + "',Now()");
                    }
                    objclscommfunedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mr_sign_data", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "'");
                    ViewState["dt_checked_records"] = null;
                    grdmarkfinal.DataSource = null;
                    grdmarkfinal.DataBind();
                    btnsave.Enabled = false;
                    grdfinalsurveydetails.DataSource = dt1;
                    grdfinalsurveydetails.DataBind();
                    grdfinalsurveydetails.Visible = true;
                    btnsave.Enabled = false;
                    btnsave.Visible = false;
                    txtotherrightsubdetails.Text = "";

                    if (Session["dsalldata"] == null)
                    {
                        grdpin.Visible = false;
                    }
                    else
                    {
                        grdpin.DataSource = (DataSet)Session["dsalldata"];
                        grdpin.DataBind();
                        grdpin.Visible = true;
                    }
              }

            //if (count > 0 )
            //{

            //    DataTable dt = (DataTable)ViewState["finalsurvey"];
            //    if (dt != null && dt.Rows.Count > 0)
            //    {
                    
            //        foreach (   DataRow dr in dt.Rows)
            //        {
            //           // objclscommfunedit.funInserSingleRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,  pin8, other_rights_code, other_rights_sub_code, other_rights_deal_final,other_rights_deal,type", "'" + Convert.ToString(Session["ccode"]) + "','" + ddlmutno.SelectedValue.ToString().Trim() + "','" + dr["pin"] + "','" + dr["pin1"] + "','" + dr["pin2"] + "','" + dr["pin3"] + "','" + dr["pin4"] + "','" + dr["pin5"] + "','" + dr["pin6"] + "','" + dr["pin7"] + "','" + dr["pin8"] + "'," + dr["other_rights_code"] + "," + dr["other_rights_sub_code"] + ",'" + txtdeal.Text + "','" + dr["other_right_details"] + "','Entry'");
            //            objclscommfunedit.funInserSingleRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,  pin8, other_rights_code, other_rights_sub_code, tenant_name,usrno,old_mut_no,mut_no_orights,type,other_rights_description,entry_date", "'" + Convert.ToString(Session["ccode"]) + "','" + ddlmutno.SelectedValue.ToString().Trim() + "','" + dr["pin"] + "','" + dr["pin1"] + "','" + dr["pin2"] + "','" + dr["pin3"] + "','" + dr["pin4"] + "','" + dr["pin5"] + "','" + dr["pin6"] + "','" + dr["pin7"] + "','" + dr["pin8"] + "'," + dr["other_rights_code"] + "," + dr["other_rights_sub_code"] + ",'" + dr["tenant_name"] + "','" + dr["usrno"] + "','" + dr["old_mut_no"] + "','" + dr["mut_no_orights"] + "','" + dr["type"] + "','" + dr["other_right_details"].ToString() + "',Now()");
            //        }
            //        objclscommfunedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mr_sign_data", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "'");
            //        ViewState["dt_checked_records"] = null;
            //        grdselected.DataSource = (DataTable)ViewState["dt_checked_records"]; grdselected.DataBind();
            //        grdselected.Visible = false;
            //       // ShowMessage("माहिती साठवली आहे...");
                                
            //        btnsave.Enabled = false;
            //        btnsave.Visible = false; 
            //        txtotherrightsubdetails.Text = "";
            //        grdpin.Visible = false;
                    
            //    }
            //    grdfinalsurveydetails.DataSource = dt;
            //    grdfinalsurveydetails.DataBind();
            //    grdfinalsurveydetails.Visible = true;
            //}
            //else
            //{
            //    int rowcount = grdpin.Rows.Count;
            //    int rno = 0;
            //    //if (rowcount > 0)
            //    //{
            //    //    CheckBox chk = (CheckBox)grdpin.Rows[rno].FindControl("checkAll");
            //    //    foreach (GridViewRow row1 in grdpin.Rows)
            //    //    {
            //    //        CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chkonerecord");
            //    //        if (ChkBoxRows.Checked == true)
            //    //        {
            //    //            ViewState["rowIndex"] = rno;
            //    //            String lblpin = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin")).Text;
            //    //            String lblpin1 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin1")).Text;
            //    //            String lblpin2 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin2")).Text;
            //    //            String lblpin3 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin3")).Text;
            //    //            String lblpin4 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin4")).Text;
            //    //            String lblpin5 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin5")).Text;
            //    //            String lblpin6 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin6")).Text;
            //    //            String lblpin7 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin7")).Text;
            //    //            String lblpin8 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8")).Text;

            //    //            objclscommfunedit.funInserSingleRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,  pin8, other_rights_code, other_rights_sub_code, other_rights_description,type,entry_date", "'" + Convert.ToString(Session["ccode"]) + "','" + ddlmutno.SelectedValue.ToString().Trim() + "','" + lblpin + "','" + lblpin1 + "','" + lblpin2 + "','" + lblpin3 + "','" + lblpin4 + "','" + lblpin5 + "','" + lblpin6 + "','" + lblpin7 + "','" + lblpin8 + "'," + ddlotherright.SelectedValue + "," + other_right_sub_code + ",'" + txtotherrightsubdetails.Text + "','Entry',Now()");
            //    //        }
            //    //        rno++;
            //    //    }
            //    //}
            //    foreach (DataRow dr in dt1.Rows)
            //    {
            //        objclscommfunedit.funInserSingleRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,  pin8, other_rights_code, other_rights_sub_code, tenant_name,usrno,old_mut_no,mut_no_orights,type,other_rights_description,entry_date", "'" + Convert.ToString(Session["ccode"]) + "','" + ddlmutno.SelectedValue.ToString().Trim() + "','" + dr["pin"] + "','" + dr["pin1"] + "','" + dr["pin2"] + "','" + dr["pin3"] + "','" + dr["pin4"] + "','" + dr["pin5"] + "','" + dr["pin6"] + "','" + dr["pin7"] + "','" + dr["pin8"] + "'," + dr["other_rights_code"] + "," + dr["other_rights_sub_code"] + ",'" + dr["tenant_name"] + "','" + dr["usrno"] + "','" + dr["old_mut_no"] + "','" + dr["mut_no_orights"] + "','" + dr["type"] + "','" + dr["other_right_details"] + "',Now()");
            //    }
            //    objclscommfunedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mr_sign_data", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "'");
               
            //    ViewState["dt_checked_records"] = null;
            //    grdselected.DataSource = (DataTable)ViewState["dt_checked_records"]; grdselected.DataBind();
            //    grdselected.Visible = false;

            //    grdmarkfinal.DataSource = null;
            //    grdmarkfinal.DataBind();
            
            //    btnsave.Enabled = false;
            //    grdfinalsurveydetails.DataSource = dt1;
            //    grdfinalsurveydetails.DataBind();
            //    grdfinalsurveydetails.Visible = true;
            //}
            ViewState["dt_checked_surveyfinal"] = null;
            cleargridview();

        DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,  pin8, a.other_rights_code, a.other_rights_sub_code, other_rights_name, other_rights_sub_name,tenant_name,usrno,old_mut_no,mut_no_orights,type,other_rights_description from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic  a left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code   where  ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' order by mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,  pin8");
        if(ds!=null && ds.Tables[0].Rows.Count>0)
        {
       
            System.Text.StringBuilder html = new System.Text.StringBuilder();
            html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

            html.Append("<tr>");
            html.Append("<td  style='width:1%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>अनुक्रमांक</strong>");
            html.Append("</td>");
             
            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>पिन</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>पिन१</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>पिन२</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>पिन३</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>पिन४</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>पिन५</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>पिन६</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>पिन७</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>पिन८</strong> ");
            html.Append("</td>");
          
            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>इतर अधिकार प्रकार</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>इतर अधिकार उपप्रकार</strong> ");
            html.Append("</td>");

            html.Append("<td  style='width: 12%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
            html.Append("<strong>इतर अधिकाराचा तपशील</strong> ");
            html.Append("</td>");

            html.Append("</tr>");
             
            int rno = 1;           
            foreach(DataRow dr in ds.Tables[0].Rows)
            {
              if(dr["type"].ToString()=="Entry")
              {
                  html.Append("<tr style='width: 3%;font-family: Sakal Marathi;text-align:center;vertical-align:center;background-color: #92F32C'>");
              }
                else
              {
                  html.Append("<tr style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;background-color: #F0FF33;'>");
              }
               
                html.Append("<td style='width: 1%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>"+rno+"</strong>");
                html.Append("</td>");
                rno++;                 

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>"+dr["pin"].ToString()+"</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["pin1"].ToString() + "</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["pin2"].ToString() + "</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["pin3"].ToString() + "</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["pin4"].ToString() + "</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["pin5"].ToString() + "</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["pin6"].ToString() + "</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["pin7"].ToString() + "</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["pin8"].ToString() + "</strong> ");
                html.Append("</td>");
              
                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["other_rights_name"].ToString() + "</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 8%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["other_rights_sub_name"].ToString() + "</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 12%;font-family: Sakal Marathi;text-align:center;vertical-align:center;'>");
                html.Append("<strong>" + dr["other_rights_description"].ToString() + "</strong> ");
                html.Append("</td>");
                html.Append("</tr>");               
            }
            html.Append("</table>");

            lblfinaldata.Text = html.ToString();
            lblfinaldata.Visible = true;
            chkagree.Visible = true;
            btnaddsurvey.Visible = false;
        }
    }
    protected void ShowMessage(string Message)
    {
        if (!string.IsNullOrEmpty(Message))
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('" + Message + " ...................!')", true);
    }
    protected void grdselected_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdselected.PageIndex = e.NewPageIndex;
        grdselected.DataSource = (DataTable)ViewState["dt_checked_records"];
        grdselected.DataBind();
    }
    protected void grdpin_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdpin.PageIndex = e.NewPageIndex;
        grdpin.DataSource = (DataSet)Session["dsalldata"];
        grdpin.DataBind();
    }
    protected void btnaddsurvey_Click(object sender, EventArgs e)
    {
        //if (txtotherrightsubdetails.Text == "")
        //{
        //    ShowMessage("कृपया इतर अधिकार प्रकार तपशील भरा...");
        //}
        //else
        //{
        //    int rowcount = grdpin.Rows.Count;
        //    int checkedcount = 0;
        //    int rno = 0;
        //    DataTable dt_checked_records = new DataTable();
        //    DataSet dsalldata = (DataSet)Session["dsalldata"];
        //    if (ViewState["dt_checked_records"] != null)
        //    {
        //        dt_checked_records = ViewState["dt_checked_records"] as DataTable;
        //    }
        //    else
        //    {
        //        //this.createTbl(ref dt_checked_records, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_right,other_right_sub,other_right_details,other_right_code,other_right_sub_code", 14);
        //        this.createTbl(ref dt_checked_records, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no,usrno,old_mut_no,other_rights_name,other_rights_sub_name,other_right_details,type,mut_no_orights", 20);
        //     }
        //    int i = 0;
            
        //    CheckBox chk = (CheckBox)grdpin.Rows[rno].FindControl("checkAll");
        //     foreach (GridViewRow row1 in grdpin.Rows)
        //    {
        //        CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chkonerecord");
        //        if (ChkBoxRows.Checked == true)
        //        {
        //            checkedcount++;
        //            ViewState["rowIndex"] = rno;
        //            String lblpin = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin")).Text;
        //            String lblpin1 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin1")).Text;
        //            String lblpin2 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin2")).Text;
        //            String lblpin3 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin3")).Text;
        //            String lblpin4 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin4")).Text;
        //            String lblpin5 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin5")).Text;
        //            String lblpin6 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin6")).Text;
        //            String lblpin7 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin7")).Text;
        //            String lblpin8 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8")).Text;                   
        //            ChkBoxRows.Checked = true;
        //            DataRow row = dt_checked_records.NewRow();
        //            row["pin"] = lblpin.ToString(); row["pin1"] = lblpin1.ToString(); row["pin2"] = lblpin2.ToString();
        //            row["pin3"] = lblpin3.ToString(); row["pin4"] = lblpin4.ToString(); row["pin5"] = lblpin5.ToString();
        //            row["pin6"] = lblpin6.ToString(); row["pin7"] = lblpin7.ToString(); row["pin8"] = lblpin8.ToString();
        //            //row["tenant_name"] = txtotherrightsubdetails.Text;
        //            //row["tenant_name"] = "";
        //            row["other_rights_name"] = ddlotherright.SelectedItem.Text;
        //            string other_right_sub_value = string.Empty;
        //            int other_right_sub_code = 0;
        //            if (ddlotherrightsub.SelectedValue != "" && ddlotherrightsub.SelectedValue != "--इतर अधिकार प्रकार निवडा--")
        //            {
        //                other_right_sub_value = Convert.ToString(ddlotherrightsub.SelectedItem.Text);
        //                 other_right_sub_code = Convert.ToInt32(ddlotherrightsub.SelectedValue);
        //            }
        //            else if(ddlotherrightsub.SelectedValue == "--इतर अधिकार प्रकार निवडा--")
        //            {
        //                ShowMessage("कृपया इतर अधिकार प्रकार निवडा");
        //                return;
        //            }

        //            row["other_rights_sub_name"] = other_right_sub_value;
        //            row["other_right_details"] = txtotherrightsubdetails.Text;
        //            row["other_rights_code"] = ddlotherright.SelectedValue;
        //            row["other_rights_sub_code"] = other_right_sub_code;
        //            row["type"] = "Entry";
        //            row["usrno"] = 0;
        //            row["old_mut_no"] = 0; row["mut_no"] = 0;
        //            row["mut_no_orights"] =0;
        //            dt_checked_records.Rows.Add(row);
        //            dsalldata.Tables[0].Rows.RemoveAt(i);
        //            ViewState["dt_checked_records"] = dt_checked_records;
        //            Session["dsalldata"] = dsalldata;
        //        }
        //        else
        //        {
        //            i++;
        //        }
        //        rno++;
                 
        //    }
        //    if (checkedcount == 0)
        //    {
        //        ShowMessage("Please select record");
        //    }
        //    else
        //    {
        //        grdpin.DataSource = dsalldata;
        //        grdpin.DataBind();
        //        grdselected.DataSource = (DataTable)ViewState["dt_checked_records"];
        //        grdselected.DataBind();                
        //        grdselected.Visible = true;
        //        btnsave.Visible = true;
        //        btnsave.Enabled = true;                
        //        btnaddedsurvey.Visible = false;

        //    }

        //    mergeaddedmarkedsurvey();
        //}
        if (txtotherrightsubdetails.Text == "")
        {
            ShowMessage("कृपया इतर अधिकार प्रकार तपशील भरा...");
        }
        else
        {
            grdpin.DataSource = (DataSet)Session["dsalldata"];
            grdpin.DataBind();
            DataTable dt = (DataTable)ViewState["dt_checked_records"];
            if (dt != null && dt.Rows.Count > 0)
            {
                dt.DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "other_rights_code", "other_rights_sub_code", "tenant_name", "mut_no", "usrno", "old_mut_no", "other_rights_name", "other_rights_sub_name", "other_right_details", "type", "mut_no_orights" });
            }
            ViewState["dt_checked_records"] = dt;
            grdselected.DataSource = (DataTable)ViewState["dt_checked_records"];
            grdselected.DataBind();
            grdselected.Visible = true;
            btnsave.Visible = true;
            btnsave.Enabled = true;
            btnaddedsurvey.Visible = false;
            btnaddedsurvey.Visible = false;
            mergeaddedmarkedsurvey();
        }
    }   

    protected void ddlmut_no_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdpin.DataSource = null;
        grdpin.DataBind();
        grdpin.Visible = false;
        pnlotherrigthtinfofill.Visible = false;
        Session["dsalldatamark"] = null;
        cleargrid();
        DataSet dspin = new DataSet();        
        dspin = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlmutno.SelectedValue) + "' order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");       
        if (dspin != null && dspin.Tables[0].Rows.Count > 0)
        {
            grdsurveymark.DataSource = dspin;
            grdsurveymark.DataBind();
            Session["dsalldatamark"] = dspin;
            grdsurveymark.Visible = true;
            btnaddsurvey.Visible = true;
            btnaddsurvey.Enabled = true;
        }
    }
    protected void chkonerecord_CheckedChanged(object sender, EventArgs e)
    {

        //if (txtotherrightsubdetails.Text == "")
        //{
        //    ShowMessage("कृपया इतर अधिकार प्रकार तपशील भरा...");
        //}
        //else
        //{
            int rowcount = grdpin.Rows.Count;
            int checkedcount = 0;
            int rno = 0;
            DataTable dt_checked_records = new DataTable();
            DataSet dsalldata = (DataSet)Session["dsalldata"];
            if (ViewState["dt_checked_records"] != null)
            {
                dt_checked_records = ViewState["dt_checked_records"] as DataTable;
            }
            else
            {
                //this.createTbl(ref dt_checked_records, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_right,other_right_sub,other_right_details,other_right_code,other_right_sub_code", 14);
                this.createTbl(ref dt_checked_records, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no,usrno,old_mut_no,other_rights_name,other_rights_sub_name,other_right_details,type,mut_no_orights", 20);
            }
            int i = 0;
            foreach (GridViewRow row1 in grdpin.Rows)
            {
                CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chkonerecord");
                if (ChkBoxRows.Checked == true)
                {
                    checkedcount++;
                    ViewState["rowIndex"] = rno;
                    String lblpin = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin")).Text;
                    String lblpin1 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin1")).Text;
                    String lblpin2 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin2")).Text;
                    String lblpin3 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin3")).Text;
                    String lblpin4 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin4")).Text;
                    String lblpin5 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin5")).Text;
                    String lblpin6 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin6")).Text;
                    String lblpin7 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin7")).Text;
                    String lblpin8 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8")).Text;


                    int count = objclscommfunedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and  pin='" + lblpin + "' and pin1='" + lblpin1 + "' and pin2='" + lblpin2 + "' and  pin3='" + lblpin3 + "' and  pin4='" + lblpin4 + "' and  pin5='" + lblpin5 + "' and  pin6='" + lblpin6 + "' and  pin7='" + lblpin7 + "' and   pin8='" + lblpin8 + "' and type='Entry' and other_rights_description='" + txtotherrightsubdetails.Text + "'", "");
                    if (count > 0)
                    {
                        ShowMessage("Survey Number already added");
                        ChkBoxRows.Checked = false;
                    } 
                    else                     
                   {
                    btnaddsurvey.Visible = true;
                    btnaddsurvey.Enabled = true;                
                    ChkBoxRows.Checked = true;
                   
                    DataRow row = dt_checked_records.NewRow();
                    row["pin"] = lblpin.ToString(); row["pin1"] = lblpin1.ToString(); row["pin2"] = lblpin2.ToString();
                    row["pin3"] = lblpin3.ToString(); row["pin4"] = lblpin4.ToString(); row["pin5"] = lblpin5.ToString();
                    row["pin6"] = lblpin6.ToString(); row["pin7"] = lblpin7.ToString(); row["pin8"] = lblpin8.ToString();
                    //row["tenant_name"] = txtotherrightsubdetails.Text;
                    //row["tenant_name"] = "";
                    row["other_rights_name"] = ddlotherright.SelectedItem.Text;
                    string other_right_sub_value = string.Empty;
                    int other_right_sub_code = 0;
                    if (ddlotherrightsub.SelectedValue != "" && ddlotherrightsub.SelectedValue != "--इतर अधिकार प्रकार निवडा--")
                    {
                        other_right_sub_value = Convert.ToString(ddlotherrightsub.SelectedItem.Text);
                        other_right_sub_code = Convert.ToInt32(ddlotherrightsub.SelectedValue);
                    }
                    else if (ddlotherrightsub.SelectedValue == "--इतर अधिकार प्रकार निवडा--")
                    {
                        ShowMessage("कृपया इतर अधिकार प्रकार निवडा");
                        return;
                    }
                    row["other_rights_sub_name"] = other_right_sub_value;
                    row["other_right_details"] = txtotherrightsubdetails.Text;
                    row["other_rights_code"] = ddlotherright.SelectedValue;
                    row["other_rights_sub_code"] = other_right_sub_code;
                    row["type"] = "Entry";
                    row["usrno"] = 0;
                    row["old_mut_no"] = 0; row["mut_no"] = 0;
                    row["mut_no_orights"] = 0;
                    dt_checked_records.Rows.Add(row);
                    //dsalldata.Tables[0].Rows.RemoveAt(i);
                    ViewState["dt_checked_records"] = dt_checked_records.DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "other_rights_code", "other_rights_sub_code", "tenant_name", "mut_no", "usrno", "old_mut_no", "other_rights_name", "other_rights_sub_name", "other_right_details", "type", "mut_no_orights" });
                        
                    foreach (DataRow drchecked in dt_checked_records.Rows)
                    {
                        foreach (DataRow drall in dsalldata.Tables[0].Select("pin='" + drchecked["pin"] + "' and  pin1='" + drchecked["pin1"] + "' and pin2='" + drchecked["pin2"] + "' and pin3='" + drchecked["pin3"] + "' and pin4='" + drchecked["pin4"] + "' and pin5='" + drchecked["pin5"] + "' and pin6='" + drchecked["pin6"] + "' and pin7='" + drchecked["pin7"] + "' and pin8='" + drchecked["pin8"] + "'"))
                        {
                            dsalldata.Tables[0].Rows.Remove(drall);
                            dsalldata.AcceptChanges();
                        }
                    }

                    Session["dsalldata"] = dsalldata;
                   }
                }
                else
                {
                    i++;
                }
                rno++;

            }
            if (checkedcount == 0)
            {
                ShowMessage("Please select record");
            }
            else
            {
                //grdpin.DataSource = dsalldata;
                //grdpin.DataBind();
                //grdselected.DataSource = (DataTable)ViewState["dt_checked_records"];
                //grdselected.DataBind();
                //grdselected.Visible = true;
                //btnsave.Visible = true;
                //btnsave.Enabled = true;
                //btnaddedsurvey.Visible = false;
            }

           // mergeaddedmarkedsurvey();
       // }


        //int rno = 0;
        //foreach (GridViewRow row1 in grdpin.Rows)
        //{
        //    CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chkonerecord");
        //    if (ChkBoxRows.Checked == true)
        //    {
        //        ViewState["rowIndex"] = rno;
        //        String lblpin = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin")).Text;
        //        String lblpin1 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin1")).Text;
        //        String lblpin2 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin2")).Text;
        //        String lblpin3 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin3")).Text;
        //        String lblpin4 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin4")).Text;
        //        String lblpin5 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin5")).Text;
        //        String lblpin6 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin6")).Text;
        //        String lblpin7 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin7")).Text;
        //        String lblpin8 = ((Label)grdpin.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8")).Text;
                
        //        //int count = objclscommfunedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and  pin='" + lblpin + "' and pin1='" + lblpin1 + "' and pin2='" + lblpin2 + "' and  pin3='" + lblpin3 + "' and  pin4='" + lblpin4 + "' and  pin5='" + lblpin5 + "' and  pin6='" + lblpin6 + "' and  pin7='" + lblpin7 + "' and   pin8='" + lblpin8 + "' and type='Entry'", "");
        //        int count = objclscommfunedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and  pin='" + lblpin + "' and pin1='" + lblpin1 + "' and pin2='" + lblpin2 + "' and  pin3='" + lblpin3 + "' and  pin4='" + lblpin4 + "' and  pin5='" + lblpin5 + "' and  pin6='" + lblpin6 + "' and  pin7='" + lblpin7 + "' and   pin8='" + lblpin8 + "' and type='Entry' and other_rights_description='"+txtotherrightsubdetails.Text+"'", "");
        //        if(count>0)
        //        {
        //            ShowMessage("Survey Number already added");
        //            ChkBoxRows.Checked = false;
        //        } 
        //        else
        //        {
        //            btnaddsurvey.Visible = true;
        //            btnaddsurvey.Enabled = true;
        //        }
        //    }
        //    rno++;

        //    //end
        //}
        
    }
    protected void chkonerecordfinal_CheckedChanged(object sender, EventArgs e)
     {
        int rno = 0;
        int rowcount = grdsurveymark.Rows.Count;

        DataTable dt_checked_surveyfinal = new DataTable();

        DataTable dt = (DataTable)ViewState["dt_checked_survey"];
       
        if (ViewState["dt_checked_surveyfinal"] != null)
        {
            dt_checked_surveyfinal = ViewState["dt_checked_surveyfinal"] as DataTable;
        }
        else
        {
            this.createTbl(ref dt_checked_surveyfinal, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no,usrno,old_mut_no,other_rights_name,other_rights_sub_name,other_right_details,type,mut_no_orights", 20);
        }
        foreach (GridViewRow item in grdform7oright.Rows)
        {
            CheckBox ChkBoxRows = (CheckBox)item.FindControl("chkonerecordfinal");
           // if ((item.Cells[0].FindControl("chkonerecordfinal") as CheckBox).Checked)
            if (ChkBoxRows.Checked == true)
            {
                DataRow drow = dt_checked_surveyfinal.NewRow();
                ViewState["rowIndex"] = rno;
                //string lblpinmark = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpinmarknew")).Text;
                //string lblpinmark1 = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin1marknew")).Text;
                //string lblpinmark2 = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin2marknew")).Text;
                // string lblpinmark3 = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin3marknew")).Text;
                //string lblpinmark4 = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin4marknew")).Text;
                //string lblpinmark5 = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin5marknew")).Text;
                //string lblpinmark6 = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin6marknew")).Text;
                //string lblpinmark7 = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin7marknew")).Text;
                //string lblpinmark8 = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8marknew")).Text;
                //string lblother_rights_code = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblother_rights_code")).Text;
                //string lblother_rights_sub_code = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblother_rights_sub_code")).Text; //((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["other_rights_sub_code"])].FindControl("lblother_rights_sub_code")).Text;
                //string lblmut_no = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblmut_no")).Text;
                //string lbllblold_mut_no = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblold_mut_no")).Text;
                //string lbltenant_name = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lbltenant_name")).Text;
                //string lblusrno = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblusrno")).Text;


                drow["pin"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpinmarknew")).Text;
                drow["pin1"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin1marknew")).Text;
                drow["pin2"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin2marknew")).Text;
                drow["pin3"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin3marknew")).Text;
                drow["pin4"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin4marknew")).Text;
                drow["pin5"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin5marknew")).Text;
                drow["pin6"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin6marknew")).Text;
                drow["pin7"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin7marknew")).Text;
                drow["pin8"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8marknew")).Text;
                drow["other_rights_code"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblother_rights_code")).Text;
                drow["other_rights_sub_code"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblother_rights_sub_code")).Text;
                drow["mut_no_orights"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblmut_no")).Text;
                drow["mut_no"] = 0;
                drow["old_mut_no"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblold_mut_no")).Text;
                drow["tenant_name"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lbltenant_name")).Text;
                drow["usrno"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblusrno")).Text;
                drow["other_rights_name"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblother_rights_name")).Text;
                drow["other_rights_sub_name"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblother_rights_sub_name")).Text;
                drow["other_right_details"] = ((Label)grdform7oright.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lbltenant_name")).Text;

                drow["type"] = "Mark";
               
                dt_checked_surveyfinal.Rows.Add(drow);
            }
            rno++;
        }
        ViewState["dt_checked_surveyfinal"] = dt_checked_surveyfinal;

        foreach (DataRow drchecked in dt_checked_surveyfinal.Rows)
        {
            //foreach (DataRow drall in dt.Select("pin='" + drchecked["pin"] + "' and  pin1='" + drchecked["pin1"] + "' and pin2='" + drchecked["pin2"] + "' and pin3='" + drchecked["pin3"] + "' and pin4='" + drchecked["pin4"] + "' and pin5='" + drchecked["pin5"] + "' and pin6='" + drchecked["pin6"] + "' and pin7='" + drchecked["pin7"] + "' and pin8='" + drchecked["pin8"] + "' and other_rights_code='" + drchecked["other_rights_code"] + "' and other_rights_sub_code='" + drchecked["other_rights_sub_code"] + "'  and other_right_details='" + drchecked["other_right_details"] + "'  and mut_no='" + drchecked["mut_no"] + "' and mut_no_orights='" + drchecked["mut_no_orights"] + "' and usrno='" + drchecked["usrno"] + "'"))
            foreach (DataRow drall in dt.Select("pin='" + drchecked["pin"] + "' and  pin1='" + drchecked["pin1"] + "' and pin2='" + drchecked["pin2"] + "' and pin3='" + drchecked["pin3"] + "' and pin4='" + drchecked["pin4"] + "' and pin5='" + drchecked["pin5"] + "' and pin6='" + drchecked["pin6"] + "' and pin7='" + drchecked["pin7"] + "' and pin8='" + drchecked["pin8"] + "' and other_rights_code='" + drchecked["other_rights_code"] + "' and other_rights_sub_code='" + drchecked["other_rights_sub_code"] + "'  and other_right_details='" + drchecked["other_right_details"] + "'  and mut_no_orights='" + drchecked["mut_no_orights"] + "' and usrno='" + drchecked["usrno"] + "'"))
            {
                dt.Rows.Remove(drall);
                dt.AcceptChanges();
            }
        }
        ViewState["dt_checked_survey"] = dt;
      
        //dt.DefaultView.Sort = "mut_no_orights ASC";
        //dt = dt.DefaultView.ToTable();
        grdform7oright.DataSource = dt;
        grdform7oright.DataBind();       
        grdmarkfinal.DataSource = dt_checked_surveyfinal;
     
        grdmarkfinal.DataBind();
        grdmarkfinal.Visible = true;
        if (dt_checked_surveyfinal.Rows.Count>0)
        {
            btnsave.Visible = true;
            btnsave.Enabled = true;
        }
        
        mergeaddedmarkedsurvey();
    }
    protected void btnsavemark_Click(object sender, EventArgs e)
    {
        DataTable dt = (DataTable)ViewState["dt_checked_surveyfinal"];
         if (dt != null && dt.Rows.Count > 0)
         {

             foreach (DataRow dr in dt.Rows)
             {
                 objclscommfunedit.funInserSingleRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,  pin8, other_rights_code, other_rights_sub_code, type,tenant_name,usrno,old_mut_no,mut_no_orights", "'" + Convert.ToString(Session["ccode"]) + "','" + ddlmutno.SelectedValue.ToString().Trim() + "','" + dr["pin"] + "','" + dr["pin1"] + "','" + dr["pin2"] + "','" + dr["pin3"] + "','" + dr["pin4"] + "','" + dr["pin5"] + "','" + dr["pin6"] + "','" + dr["pin7"] + "','" + dr["pin8"] + "'," + dr["other_rights_code"] + "," + dr["other_rights_sub_code"] + ",'Mark','" + dr["tenant_name"] + "','" + dr["usrno"] + "','" + dr["old_mut_no"] + "','" + dr["mut_no_orights"] + "'");
             }
             ShowMessage("माहिती साठवली आहे...");
         }
          
         cleargrid();
         cleargridview();
    }
    protected void grdmarkfinal_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        
    }
    protected void grdmarkfinal_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int index = Convert.ToInt32(e.RowIndex);
        DataTable dt = ViewState["dt_checked_surveyfinal"] as DataTable;
        DataTable dt1 = (DataTable)ViewState["dt_checked_survey"];
        dt1.Rows.Add(dt.Rows[index].ItemArray);        
        dt.Rows[index].Delete();
       
        //dt_checked_survey
        dt1.AcceptChanges();
        dt.AcceptChanges();
        ViewState["dt_checked_survey"] = dt1;
       
      //  ViewState["dt_checked_survey"] = dt1.DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "other_rights_code", "other_rights_sub_code", "tenant_name", "mut_no", "usrno" });
        ViewState["dt_checked_surveyfinal"] = dt;

        //dt1.DefaultView.Sort = "mut_no_orights ASC";
        //dt1 = dt1.DefaultView.ToTable();

        grdform7oright.DataSource = dt1;
        grdform7oright.DataBind();
        grdmarkfinal.DataSource = (DataTable)ViewState["dt_checked_surveyfinal"]; grdmarkfinal.DataBind();  
        if(dt!=null && dt.Rows.Count>0)
        {
            btnsave.Visible = true;
            btnsave.Enabled = true;
        }
        else
        {
            btnsave.Visible = false;
            btnsave.Enabled = false;
        }
    }
    public void cleargrid()
    {
        grdform7oright.DataSource = (DataTable)ViewState["dt_checked_survey"]; grdform7oright.DataBind(); grdform7oright.Visible = false;
        grdmarkfinal.DataSource = (DataTable)ViewState["dt_checked_surveyfinal"]; grdmarkfinal.DataBind(); grdmarkfinal.Visible = false;
    }   
    public void cleargridview()
    {
        grdform7oright.DataSource = null; grdform7oright.DataBind(); grdform7oright.Visible = false;
        grdmarkfinal.DataSource = null; grdmarkfinal.DataBind(); grdmarkfinal.Visible = false;       
       
        grdalreadyaddedsurvey.DataSource = null; grdmarkfinal.DataBind(); grdmarkfinal.Visible = false;
        grdalreadymarkedsurvey.DataSource = null; grdmarkfinal.DataBind(); grdmarkfinal.Visible = false;
        grdpin.DataSource = null; grdmarkfinal.DataBind(); grdmarkfinal.Visible = false;
        grdselected.DataSource = null; grdmarkfinal.DataBind(); grdmarkfinal.Visible = false;
        grdsurveymark.DataSource = null; grdmarkfinal.DataBind(); grdmarkfinal.Visible = false;
        grdmarkfinal.DataSource = null; grdmarkfinal.DataBind(); grdmarkfinal.Visible = false;
        grdform7oright.DataSource = null; grdmarkfinal.DataBind(); grdmarkfinal.Visible = false;
    }
    protected void btnAdOtherRights_Click(object sender, EventArgs e)
    {
        Boolean isaddor = true; Boolean ismarkor = false;
        ViewState["isaddor"] = isaddor; ViewState["ismarkor"] = ismarkor;
        pnlotherrigthtinfofill.Visible = true;
        pnlotherrigthtinfomark.Visible = false;        
        btnAdOtherRights.CssClass = "nav-link active";
        btnMarkOtherRights.CssClass = "nav-link";
        btnaddsurvey.Visible = false;


        if (ddlmutno.SelectedValue == "--फेरफार क्रमांक निवडा--" || ddlmutno.SelectedValue =="")
        {

            ddlotherrightsub.Visible = false;
            lblotherrightsub.Visible = false;
            ddlotherright.Visible = false;
            lblotherright.Visible = false;
            grdpin.Visible = false;
            lblotherrightsubdetails.Visible = false;
            txtotherrightsubdetails.Visible = false;
        }
        else if  (ddlmutno.SelectedValue != "--फेरफार क्रमांक निवडा--" || ddlmutno.SelectedValue !="" )
        {

            if (ddlotherright.SelectedValue != "--इतर अधिकार निवडा--")
            {
                ddlotherrightsub.Visible = true;
                lblotherrightsub.Visible = true;
                ddlotherright.Visible = true;
                lblotherright.Visible = true;
                lblotherrightsubdetails.Visible = true;
                txtotherrightsubdetails.Visible = true;
                grdpin.Visible = true;
            }
            else
            {
                grdpin.Visible = false;
            }
        }
     
        pnlmutno.Visible = true;
        btnsave.Visible = false; btnsavefinal.Visible = false;
        grdselected.DataSource = null;
        grdselected.DataBind();
        grdselected.Visible = false;

        lblfinaldata.Text = "";
        lblfinaldata.Visible = false;
        chkagree.Checked = false;
        chkagree.Visible = false;
        txtdeal.Text = "";
        txtdeal.Visible = false;
        txtdealnew.Text = "";
        txtdealnew.Visible = false;
      //  clear();
        if (ViewState["dt_checked_records"] != null)
        {
            grdselected.DataSource = (DataTable)ViewState["dt_checked_records"];
            grdselected.DataBind();
            grdselected.Visible = true;
            btnsave.Visible = true;
            //if(chkonerecord.checked)
        }
        else
        {
            bindddlmutno();
        }
        btnaddedsurvey.Text = "Show Already Added Survey";

     }
    protected void btnMarkOtherRights_Click(object sender, EventArgs e)
    {
        btnAdOtherRights.CssClass = "nav-link";
        btnMarkOtherRights.CssClass = "nav-link active";     
        Boolean isaddor = false; Boolean ismarkor = true;
        ViewState["isaddor"] = isaddor; ViewState["ismarkor"] = ismarkor;
        if (ViewState["dt_checked_surveyfinal"] != null)
        {
          
            lblotherright.Visible = false; ddlotherright.Visible = false;
            lblotherrightsub.Visible = false; ddlotherrightsub.Visible = false;
            txtotherrightsubdetails.Visible = false;
            lblotherrightsubdetails.Visible = false;
            grdpin.Visible = false;
            btnsave.Visible = false;
            grdmarkfinal.DataSource = (DataTable)ViewState["dt_checked_surveyfinal"];
            grdmarkfinal.DataBind();
            grdmarkfinal.Visible = true;
            pnlotherrigthtinfomark.Visible = true;

            if(ViewState["dt_checked_survey"]!=null)
            {
                grdform7oright.DataSource = (DataTable)ViewState["dt_checked_survey"];
                grdform7oright.DataBind();
                grdform7oright.Visible = true;
            }
        }
        else
        {
            cleargrid();
            Session["dsalldatamark"] = null;
            grdsurveymark.DataSource = (DataSet)Session["dsalldatamark"];
            grdsurveymark.DataBind();
            grdsurveymark.Visible = false;
            bindddlmutno();

            lblotherright.Visible = false;
            ddlotherright.Visible = false;
            pnlotherrigthtinfofill.Visible = false;
            pnlotherrigthtinfomark.Visible = true;
            ddlmutno.Visible = true;
            lblmutno.Visible = true;
            pnlmutno.Visible = true;
            lblotherrightsubdetails.Visible = false;
            txtotherrightsubdetails.Visible = false;
            lblotherrightsub.Visible = false;
            ddlotherrightsub.Visible = false;
            btnsave.Visible = false; btnsavefinal.Visible = false;
            lblfinaldata.Visible = false;
            lblfinaldata.Text = "";
            chkagree.Visible = false;
            chkagree.Checked = false;
            txtdeal.Text = "";
            txtdeal.Visible = false;
            txtdealnew.Text = "";
            txtdealnew.Visible = false;
        }
        btnaddedsurvey.Text = "Show Already Marked Survey";
        btnaddedsurvey.Visible = true;
    }
    protected void grdalreadyaddedsurvey_RowDeleting(object sender, GridViewDeleteEventArgs e)
    { 
        int index = Convert.ToInt32(e.RowIndex);
        GridViewRow row = (GridViewRow)grdalreadyaddedsurvey.Rows[e.RowIndex];
        string lblpinadded = ((Label)row.FindControl("lblpinadded")).Text; string lblpinadded1 = ((Label)row.FindControl("lblpin1added")).Text;
        string lblpinadded2 = ((Label)row.FindControl("lblpin2added")).Text; string lblpinadded3 = ((Label)row.FindControl("lblpin3added")).Text;
        string lblpinadded4 = ((Label)row.FindControl("lblpin4added")).Text; string lblpinadded5 = ((Label)row.FindControl("lblpin5added")).Text;
        string lblpinadded6 = ((Label)row.FindControl("lblpin6added")).Text; string lblpinadded7 = ((Label)row.FindControl("lblpin7added")).Text;
        string lblpinadded8 = ((Label)row.FindControl("lblpin8added")).Text; string lblother_rights_codeadded = ((Label)row.FindControl("lblother_rights_codeadded")).Text;
        string lblother_rights_sub_codeadded = ((Label)row.FindControl("lblother_rights_sub_codeadded")).Text; string lblold_mut_noadded = ((Label)row.FindControl("lblold_mut_noadded")).Text;
        string lblmut_noadded = ((Label)row.FindControl("lblmut_noadded")).Text;
       string usrno = ((Label)row.FindControl("lblusrnoadded")).Text; string other_rights_description = ((Label)row.FindControl("lbltenant_nameadded")).Text;
       objclscommfunedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and pin='" + lblpinadded.ToString() + "' and  pin1='" + lblpinadded1.ToString() + "' and   pin2='" + lblpinadded2.ToString() + "' and   pin3='" + lblpinadded3.ToString() + "' and   pin4='" + lblpinadded4.ToString() + "' and   pin5='" + lblpinadded5.ToString() + "' and   pin6='" + lblpinadded6.ToString() + "' and  pin7='" + lblpinadded7.ToString() + "' and  pin8='" + lblpinadded8.ToString() + "' and   other_rights_code='" + lblother_rights_codeadded.ToString() + "' and   other_rights_sub_code='" + lblother_rights_sub_codeadded.ToString() + "' and type='Entry' and other_rights_description='" + other_rights_description + "' and usrno=" + usrno + "");
       // DataSet ds = ViewState["alreadyaddedpin"] as DataSet;
         DataTable dt1 = (DataTable)ViewState["dt_checked_survey"];
      //  ds.Tables[0].Rows[index].Delete();
         DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select * from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a  left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and  type='Entry'");
        ViewState["alreadyaddedpin"] = ds;
        grdalreadyaddedsurvey.DataSource = ds; grdalreadyaddedsurvey.DataBind();
        ModalPopupExtenderaddedSurvey.Show();
    }
    protected void grdalreadyaddedsurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdalreadyaddedsurvey.PageIndex = e.NewPageIndex;
            grdalreadyaddedsurvey.DataSource = (DataSet)ViewState["alreadyaddedpin"];
            grdalreadyaddedsurvey.DataBind();
            grdalreadyaddedsurvey.Visible = true;
            ModalPopupExtenderaddedSurvey.Show();
    }
    protected void grdalreadyaddedsurvey_RowCommand(object sender, GridViewCommandEventArgs e)
    {
    }
    protected void btnclose_Click(object sender, EventArgs e)
    {
        ModalPopupExtenderaddedSurvey.Hide();
        btnaddedsurvey.Visible = true;
        ddlmutno.Visible = true;
        lblmutno.Visible = true;
        //lblotherright.Visible=true;
        //ddlotherright.Visible=true;
        
        if (Convert.ToBoolean(ViewState["ismarkor"]) == true && Convert.ToBoolean(ViewState["isaddor"]) == false)
        {
            Session["dsalldatamark"] = null;
            cleargrid();
            DataSet dspin = new DataSet();
            dspin = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(ddlmutno.SelectedValue) + "' order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

            if (dspin != null && dspin.Tables[0].Rows.Count > 0)
            {
                grdsurveymark.DataSource = dspin;
                grdsurveymark.DataBind();
                Session["dsalldatamark"] = dspin;
                grdsurveymark.Visible = true;
                btnaddsurvey.Visible = true;
                btnaddsurvey.Enabled = true;
            }
            pnlotherrigthtinfomark.Visible = true;
            pnlotherrigthtinfofill.Visible = false;
            lblotherright.Visible = false;
            ddlotherright.Visible = false;
            lblotherrightsubdetails.Visible = false;
            txtotherrightsubdetails.Visible = false;
        }
        else if (Convert.ToBoolean(ViewState["isaddor"]) == true && Convert.ToBoolean(ViewState["ismarkor"]) == false)
        {
            pnlotherrigthtinfofill.Visible = true;
           
            grdselected.DataSource = null;
            grdselected.DataBind();
            //grdpin.Visible = false;
            grdselected.Visible = false;
            ddlotherrightsub.DataSource = null;
            ddlotherrightsub.DataBind();
            //txtdeal.Text = "";
            btnsave.Enabled = false;
            btnaddsurvey.Enabled = false;
             
            if (ddlmutno.SelectedValue == "")
            {
              
            }
            else if (ddlmutno.SelectedValue != "--फेरफार क्रमांक निवडा--" || ddlmutno.SelectedValue != "")
            {
                if (ddlotherright.SelectedValue == "" && grdpin.Rows.Count==0)
                {
                    bindotherright();
                }
                else
                //ddlotherrightsub.Visible = true;
                //lblotherrightsub.Visible = true;
                ddlotherright.Visible = true;
                lblotherright.Visible = true;
            }            
            pnlotherrigthtinfomark.Visible = false;
            pnlotherrigthtinfofill.Visible = true;
            lblotherright.Visible = true;
            ddlotherright.Visible = true;
            //lblotherrightsubdetails.Visible = true;
            //txtotherrightsubdetails.Visible = true;           
        }
        pnlmutno.Visible = true;
        pnladdedsurevy.Visible = true;
    }
    public void bindotherright()
    {
        DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct other_rights_code,other_rights_name from " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights  where other_rights_name<>'' order by other_rights_name");
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            ddlotherright.DataSource = ds;
            ddlotherright.DataTextField = "other_rights_name";
            ddlotherright.DataValueField = "other_rights_code";
            ddlotherright.DataBind();
            ddlotherright.Items.Insert(0, "--इतर अधिकार निवडा--");
            ddlotherright.Enabled = true;
            ddlotherright.Visible = true;
            lblotherright.Visible = true;
            lblotherrightsubdetails.Visible = true;
            txtotherrightsubdetails.Visible = true;
        }
        else
        {
            ddlotherright.DataSource = null;
            ddlotherright.DataBind();
        }
    }
    protected void btnaddedsurvey_Click(object sender, EventArgs e)
    {
        ModalPopupExtenderaddedSurvey.Show();
        showalreadyaddedsurvey();
        pnlmutno.Visible = false;
        btnaddsurvey.Visible = false;
      //  grdalreadyaddedsurvey.Visible = false;
        pnlotherrigthtinfomark.Visible = false;
        grdpin.Visible = false;
        btnsave.Visible = false;
        btnsavefinal.Visible = false;
    }
    protected void grdalreadymarkedsurvey_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int index = Convert.ToInt32(e.RowIndex);
        GridViewRow row = (GridViewRow)grdalreadymarkedsurvey.Rows[e.RowIndex];

        string lblpinadded = ((Label)row.FindControl("lblpinmarked")).Text; string lblpinadded1 = ((Label)row.FindControl("lblpin1marked")).Text;
        string lblpinadded2 = ((Label)row.FindControl("lblpin2marked")).Text; string lblpinadded3 = ((Label)row.FindControl("lblpin3marked")).Text;
        string lblpinadded4 = ((Label)row.FindControl("lblpin4marked")).Text; string lblpinadded5 = ((Label)row.FindControl("lblpin5marked")).Text;
        string lblpinadded6 = ((Label)row.FindControl("lblpin6marked")).Text; string lblpinadded7 = ((Label)row.FindControl("lblpin7marked")).Text;
        string lblpinadded8 = ((Label)row.FindControl("lblpin8marked")).Text; string lblother_rights_codeadded = ((Label)row.FindControl("lblother_rights_codemarked")).Text;
        string lblother_rights_sub_codeadded = ((Label)row.FindControl("lblother_rights_sub_codemarked")).Text; string lblold_mut_noadded = ((Label)row.FindControl("lblold_mut_nomarked")).Text;
        string lbltenant_nameadded = ((Label)row.FindControl("lbltenant_namemarked")).Text; string lblusrnoadded = ((Label)row.FindControl("lblusrnomarked")).Text;
         
        objclscommfunedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and pin='" + lblpinadded.ToString() + "' and  pin1='" + lblpinadded1.ToString() + "' and   pin2='" + lblpinadded2.ToString() + "' and   pin3='" + lblpinadded3.ToString() + "' and   pin4='" + lblpinadded4.ToString() + "' and   pin5='" + lblpinadded5.ToString() + "' and   pin6='" + lblpinadded6.ToString() + "' and  pin7='" + lblpinadded7.ToString() + "' and  pin8='" + lblpinadded8.ToString() + "' and   other_rights_code='" + lblother_rights_codeadded.ToString() + "' and   other_rights_sub_code='" + lblother_rights_sub_codeadded.ToString() + "' and type='Mark' and other_rights_description='" + lbltenant_nameadded + "' and   usrno=" + lblusrnoadded + "");       
        DataTable dt1 = (DataTable)ViewState["dt_checked_survey"];
       
        DataSet ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select * from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a  left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and  type='Mark'");
        ViewState["alreadyaddedpin"] = ds;
        ViewState["alreadymarkedpin"] = ds;
        grdalreadymarkedsurvey.DataSource = ds; grdalreadymarkedsurvey.DataBind();
        ModalPopupExtenderaddedSurvey.Show();
    }
    protected void chkonerecordmark_CheckedChanged(object sender, EventArgs e)
    {

        int rno = 0;
        foreach (GridViewRow row1 in grdsurveymark.Rows)
        {
            CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chkonerecordmark");
            if (ChkBoxRows.Checked == true)
            {
                ViewState["rowIndex"] = rno;
                String lblpinmark = ((Label)grdsurveymark.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpinmark")).Text;
                String lblpinmark1 = ((Label)grdsurveymark.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin1mark")).Text;
                String lblpinmark2 = ((Label)grdsurveymark.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin2mark")).Text;
                String lblpinmark3 = ((Label)grdsurveymark.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin3mark")).Text;
                String lblpinmark4 = ((Label)grdsurveymark.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin4mark")).Text;
                String lblpinmark5 = ((Label)grdsurveymark.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin5mark")).Text;
                String lblpinmark6 = ((Label)grdsurveymark.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin6mark")).Text;
                String lblpinmark7 = ((Label)grdsurveymark.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin7mark")).Text;
                String lblpinmark8 = ((Label)grdsurveymark.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblpin8mark")).Text;

                int count = objclscommfunedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and  pin='" + lblpinmark + "' and pin1='" + lblpinmark1 + "' and pin2='" + lblpinmark2 + "' and  pin3='" + lblpinmark3 + "' and  pin4='" + lblpinmark4 + "' and  pin5='" + lblpinmark5 + "' and  pin6='" + lblpinmark6 + "' and  pin7='" + lblpinmark7 + "' and   pin8='" + lblpinmark8 + "' and type='Mark'", "");
                if (count > 0)
                {
                    ShowMessage("Survey Number already Marked");
                    ChkBoxRows.Checked = false;
                }
                else
                {
                    int rowcount = grdsurveymark.Rows.Count;
                    ViewState["dt_checked_survey"] = null;
                    DataTable dt_checked_survey = new DataTable();

                    if (ViewState["dt_checked_survey"] != null)
                    {
                        dt_checked_survey = ViewState["dt_checked_survey"] as DataTable;
                    }
                    else
                    {
                        this.createTbl(ref dt_checked_survey, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no,usrno,old_mut_no,other_rights_name,other_rights_sub_name,other_right_details,type,mut_no_orights", 20);
                    }

                    DataSet dsorights = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,a.other_rights_code,other_rights_name,a.other_rights_sub_code,other_rights_sub_name,tenant_name,usrno,old_mut_no from " + Convert.ToString(Session["SchemaName"]) + ".form7_orights a left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin='" + lblpinmark + "'  and pin1='" + lblpinmark1 + "'  and pin2='" + lblpinmark2 + "'  and pin3='" + lblpinmark3 + "'  and pin4='" + lblpinmark4 + "'  and pin5='" + lblpinmark5 + "'  and pin6='" + lblpinmark6 + "'  and pin7='" + lblpinmark7 + "'  and pin8='" + lblpinmark8 + "'   and marked<>'Y' order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    if (dsorights != null && dsorights.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr1 in dsorights.Tables[0].Rows)
                        {
                            DataRow dr = dt_checked_survey.NewRow();
                            dr["pin"] = lblpinmark; dr["pin1"] = lblpinmark1; dr["pin2"] = lblpinmark2; dr["pin3"] = lblpinmark3; dr["pin4"] = lblpinmark4; dr["pin5"] = lblpinmark5; dr["pin6"] = lblpinmark6; dr["pin7"] = lblpinmark7; dr["pin8"] = lblpinmark8;
                            dr["other_rights_code"] = dr1["other_rights_code"]; dr["other_rights_sub_code"] = dr1["other_rights_sub_code"]; dr["other_rights_name"] = dr1["other_rights_name"]; dr["other_rights_sub_name"] = dr1["other_rights_sub_name"];
                            // dr["tenant_name"] = dr1["tenant_name"]; dr["mut_no_orights"] = dr1["mut_no"]; dr["usrno"] = dr1["usrno"]; dr["old_mut_no"] = dr1["old_mut_no"]; dr["type"] = "Mark"; dr["mut_no"] = 0;
                            dr["other_right_details"] = dr1["tenant_name"]; dr["mut_no_orights"] = dr1["mut_no"]; dr["usrno"] = dr1["usrno"]; dr["old_mut_no"] = dr1["old_mut_no"]; dr["type"] = "Mark"; dr["mut_no"] = 0;

                            dt_checked_survey.Rows.Add(dr);
                        }
                    }

                    ViewState["dt_checked_survey"] = dt_checked_survey;
                    DataSet dsalldatamark = (DataSet)Session["dsalldatamark"];
                    foreach (DataRow drchecked in dt_checked_survey.Rows)
                    {
                        foreach (DataRow drall in dsalldatamark.Tables[0].Select("pin='" + drchecked["pin"] + "' and  pin1='" + drchecked["pin1"] + "' and pin2='" + drchecked["pin2"] + "' and pin3='" + drchecked["pin3"] + "' and pin4='" + drchecked["pin4"] + "' and pin5='" + drchecked["pin5"] + "' and pin6='" + drchecked["pin6"] + "' and pin7='" + drchecked["pin7"] + "' and pin8='" + drchecked["pin8"] + "'"))
                        {
                            dsalldatamark.Tables[0].Rows.Remove(drall);
                            dsalldatamark.AcceptChanges();
                        }
                    }

                    Session["dsalldatamark"] = dsalldatamark;
                    grdsurveymark.DataSource = dsalldatamark;
                    grdsurveymark.DataBind();

                    grdform7oright.DataSource = dt_checked_survey;
                    grdform7oright.PageIndex = 0;
                    grdform7oright.DataBind();
                    grdform7oright.Visible = true;
                }
            }
            rno++;
        }
        mergeaddedmarkedsurvey();
    }
    public void finaldeal()
        {
        string pincase = "distinct rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')";
        string dealtextoriginal = string.Empty;
        //int mut_type =Convert.ToInt32(objclscommfunedit.funReturnSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "mut_type", "ccode='" + Session["ccode"].ToString() + "' and mut_no=" + ddlmutno.SelectedValue.ToString().Trim() + "", ""));

        
       dealtextoriginal = objclscommfunedit.funReturnsingleValue(Convert.ToString(Session["DataBaseName"]), "select distinct regexp_replace(deal_text, '\r|\n', '', 'g') from  " + Convert.ToString(Session["SchemaName"]) + ".mut_deal where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "'");

   //    string addedsurvey = objclscommfunedit.funReturnsingleValue(Convert.ToString(Session["DataBaseName"]), "select distinct string_agg(" + pincase + ",', '),pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,a.other_rights_code,other_rights_name,a.other_rights_sub_code,other_rights_sub_name,tenant_name,usrno,old_mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join  " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and type='Entry'     order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
       DataSet dsaddedsurvey = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct string_agg(" + pincase + ",', ') as survey_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,a.other_rights_code,other_rights_name,a.other_rights_sub_code,other_rights_sub_name,other_rights_description,usrno,old_mut_no,type from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join  " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,a.other_rights_code,other_rights_name,a.other_rights_sub_code,other_rights_sub_name,other_rights_description,usrno,old_mut_no,type order by type,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
      // DataSet dsmarkedsurvey = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct string_agg(" + pincase + ",', '),pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,a.other_rights_code,other_rights_name,a.other_rights_sub_code,other_rights_sub_name,tenant_name,usrno,old_mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join  " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and type='Mark'     order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

     //  string markedsurvey = objclscommfunedit.funReturnsingleValue(Convert.ToString(Session["DataBaseName"]), "select distinct string_agg(" + pincase + ",', '),pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,a.other_rights_code,other_rights_name,a.other_rights_sub_code,other_rights_sub_name,tenant_name,usrno,old_mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mut_other_rights_generic a left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights b on a.other_rights_code=b.other_rights_code left join  " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub c on  a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + ddlmutno.SelectedValue.ToString().Trim() + "' and type='Mark'     order by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
     //   string final_deal = dealtextoriginal + "\n" + "इतर अधिकारातील समाविष्ट केलेली माहिती :" + addedsurvey + "\n" + "इतर अधिकारातील कंस केलेली माहिती :" + markedsurvey;

 
       // txtdeal.Text = final_deal;
       string final_dealadd = string.Empty; string final_dealmark = string.Empty;
        string final_deal1 = string.Empty;
        if(dsaddedsurvey!=null && dsaddedsurvey.Tables[0].Rows.Count>0)
        {
            foreach(DataRow dr in dsaddedsurvey.Tables[0].Rows)
            {
                if (Convert.ToString(dr["type"]) == "Entry")
                {
                  //  if (Convert.ToString(dr["other_rights_sub_name"]) != "")

                    final_dealadd += "\n" + "सर्व्हे क्रमांक: " + dr["survey_no"].ToString() + ", इतर अधिकार प्रकार : " + Convert.ToString(dr["other_rights_name"]) + " ,इतर अधिकार उपप्रकार : " + Convert.ToString(dr["other_rights_sub_name"]) + " ,इतर अधिकाराचा तपशील : " + Convert.ToString(dr["other_rights_description"]);
                    
                }
                else if (Convert.ToString(dr["type"]) == "Mark")
                {
                  //  if (Convert.ToString(dr["other_rights_sub_name"]) != "")

                    final_dealmark += "\n" + "सर्व्हे क्रमांक: " + dr["survey_no"].ToString() + ", इतर अधिकार प्रकार : " + Convert.ToString(dr["other_rights_name"]) + " ,इतर अधिकार उपप्रकार: " + Convert.ToString(dr["other_rights_sub_name"]) + " ,इतर अधिकाराचा तपशील : " + Convert.ToString(dr["other_rights_description"]); ;
                   
                }
            }

           // final_deal1 =  dealtextoriginal + "\n" + "<b>" + "इतर अधिकारातील समाविष्ट केलेली माहिती :" + "</b>" + final_dealadd + "\n" + "इतर अधिकारातील कंस केलेली माहिती :" + final_dealmark;
            if (final_dealadd != "" && final_dealmark != "")
            {
                final_deal1 = "इतर अधिकारातील समाविष्ट केलेली माहिती :" + final_dealadd + "\n" + "इतर अधिकारातील कंस केलेली माहिती :" + final_dealmark;
            }
            else if (final_dealadd != "" && final_dealmark == "")
            {
                final_deal1 = "इतर अधिकारातील समाविष्ट केलेली माहिती :" + final_dealadd;
            }
            else
            {
                final_deal1= "इतर अधिकारातील कंस केलेली माहिती :" + final_dealmark;
            }

        }
       
        txtdeal.Text = dealtextoriginal;
        txtdeal.Visible = true; txtdealnew.Visible = true;
        txtdealnew.Text = final_deal1;
        ViewState["dealfinal"] = dealtextoriginal + "\n" + final_deal1;
    }
    protected void btnpreview_Click(object sender, EventArgs e)
    {

    }
    protected void chkagree_CheckedChanged(object sender, EventArgs e)
    {
        if (chkagree.Checked == true)
        {
            pnldeal.Visible = true;
            finaldeal();
            btnsavefinal.Visible = true;
            btnsavefinal.Enabled = true;
            grdsurveymark.Visible = false;
            //grdform7oright.Visible = false;
            //grdmarkfinal.Visible = false;
        }
        else
        {
            pnldeal.Visible = false;
            chkagree.Checked = false;
        }
    }
    protected void btnsavefinal_Click(object sender, EventArgs e)
    {       
        objclscommfunedit.funUpdateValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), "" + Convert.ToString(Session["SchemaName"]) + ".mut_deal", "deal_text='" + ViewState["dealfinal"].ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='"+ddlmutno.SelectedValue.ToString()+"'");
     
        //update mut_deal
        btnsavefinal.Visible = false;
        lblfinaldata.Text = ""; lblfinaldata.Visible = false;
        ddlmutno.ClearSelection();
        ddlotherright.ClearSelection(); ddlotherright.Visible = false; ddlotherright.Items.Clear(); lblotherright.Visible = false;
        ddlotherrightsub.Items.Clear(); ddlotherright.Visible = false; ddlotherrightsub.ClearSelection(); lblotherrightsub.Visible = false; ddlotherrightsub.Visible = false;
        lblotherrightsubdetails.Visible = false; txtotherrightsubdetails.Visible = false;

        txtdeal.Text = ""; txtdeal.Visible = false;
        txtdealnew.Text = ""; txtdealnew.Visible = false;
        chkagree.Checked = false;
        chkagree.Visible = false;
        btnsave.Visible = false;
        grdpin.Visible = false;
        grdpin.DataSource = null;
        grdpin.DataBind();

        grdsurveymark.Visible = false;
        grdform7oright.Visible = false;
        grdmarkfinal.Visible = false;
        grdselected.Visible = false;
        ShowMessage("माहिती साठवली आहे...");
        btnaddedsurvey.Visible = false;
    }
    protected void grdmarkfinal_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdmarkfinal.PageIndex = e.NewPageIndex;
        grdmarkfinal.DataSource = (DataTable)ViewState["dt_checked_surveyfinal"];
        grdmarkfinal.DataBind();
    }
    protected void grdform7oright_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdform7oright.PageIndex = e.NewPageIndex;
        grdform7oright.DataSource = (DataTable)ViewState["dt_checked_survey"];         
        grdform7oright.DataBind();
    }

    protected void grdsurveymark_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdsurveymark.DataSource = (DataSet)Session["dsalldatamark"];
        grdsurveymark.DataBind();        
        grdsurveymark.Visible = true;
    }
    protected void grdalreadymarkedsurvey_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
 
    protected void grdalreadymarkedsurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdalreadymarkedsurvey.PageIndex = e.NewPageIndex;
        grdalreadymarkedsurvey.DataSource = (DataSet)ViewState["alreadymarkedpin"];
        grdalreadymarkedsurvey.DataBind();
        grdalreadymarkedsurvey.Visible = true;
        ModalPopupExtenderaddedSurvey.Show();
    }
}