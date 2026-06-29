using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;

public partial class pgTenureChanges : System.Web.UI.Page
{
    clscommonfun con ;
    clsCommonFunction obj ;


    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         con = new clscommonfun((clsUser)Session["User"]);
         obj = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Cache[Page.Request.FilePath + "page_heading"] = "चुकीने नोंदविलेल्या भोगवटदार वर्ग-१ चा उपप्रकार अथवा इतर आधिकारातील तपशील निरंक करणे";

            string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                Session["imaginary_mutno"] = "100000";
            }
            else
            {
                Session["imaginary_mutno"] = "5000000";
            }
            

             Session["tenure_code"] = 1;
             Session["tenure_name"] = "भोगवटादार वर्ग - १";

            string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";

            bind();

            //DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,tenure_code, tenure_sub_code, tenure_sub_code1,'' as new_tenure_code,'' as new_tenure_sub_code, '' as new_tenure_sub_code1,'' as is_khata_selected," + pincase, " ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code = 1 and tenure_sub_code != 0 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_subtenurechange where ccode='" + Convert.ToString(Session["ccode"]) + "'  )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            //if (ds_survey != null && ds_survey.Tables[0].Rows.Count > 0)
            //{
            //    this.BindGrid(ds_survey, gdvSurvey, 0);
            //    Session["ds"] = ds_survey;
            //    btnCan.Enabled = true;
            //}
            //else
            //{
            //    btnCan.Enabled = false;
            //    string popupScript = "<script language='javascript'>alert('उपभूधारणा प्रकार बदलण्यासाठी माहिती उपलब्ध नाही.');</script>";
            //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            //    return;
            //}


           
        }
    }
    protected void gdvSurvey_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void gdvSurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            foreach (GridViewRow gvr in gdvSurvey.Rows)
            {
                CheckBox CheckBox1 = (CheckBox)gvr.FindControl("CheckBox1");
                Label lblSurvey_no = (Label)gvr.FindControl("lblSurvey_no");
                if (CheckBox1.Checked == true)
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "Y";
                    }

                }
                else
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "";
                    }
                }
                ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
            }

            gdvSurvey.PageIndex = e.NewPageIndex;
            //dgvVillageSelection.DataSource = ((DataSet)Session["ds"]).Tables[0];
            // dgvVillageSelection.DataBind();
            this.BindGrid(((DataSet)Session["ds"]), gdvSurvey, e.NewPageIndex);


        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    
    private void BindGrid(DataSet ds_survey, GridView gdvSurvey, int pageindex)
    {
        try
        {
            if (ds_survey.Tables[0].Rows.Count > 0)
            {
                int pagesize = gdvSurvey.PageSize;
                pageindex = pageindex + 1;
                gdvSurvey.DataSource = ds_survey.Tables[0];
                gdvSurvey.DataBind();
                int i = 0;
                foreach (DataRow dr in ds_survey.Tables[0].Rows)
                {
                    if ((pageindex == 1 && i < pagesize) || (i > pagesize * (pageindex - 1) && i <= (pageindex) * pagesize))
                    {
                        if (Convert.ToString(dr["is_khata_selected"]).Trim() != string.Empty)
                        {
                            CheckBox CheckBox1 = (CheckBox)gdvSurvey.Rows[(i % 20)].FindControl("CheckBox1");
                            //Label is_khata_selected = (Label)dgvVillageSelection.Rows[i].FindControl("is_khata_selected");
                            if (Convert.ToString(dr["is_khata_selected"]) == "Y")
                                CheckBox1.Checked = true;
                            else
                                CheckBox1.Checked = false;
                        }
                    }
                    i++;
                }
                gdvSurvey.Visible = true;
                //Session["ds"] = ds;
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    
   

   
    protected void btnTenureSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
                DataRow[] _dr = ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y'");
                foreach (GridViewRow gvr in gdvSurvey.Rows)
                {
                    CheckBox CheckBox1 = (CheckBox)gvr.FindControl("CheckBox1");
                    Label lblSurvey_no = (Label)gvr.FindControl("lblSurvey_no");
                    if (CheckBox1.Checked == true)
                    {
                        DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                        foreach (DataRow drnew in dr)
                        {
                            drnew["is_khata_selected"] = "Y";
                        }
                    }
                    ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
                }

                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
                using (DbConnection connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (DbTransaction transaction = connection.BeginTransaction())
                    {
                        DbCommand dbCmd;
                        using (dbCmd = connection.CreateCommand())
                        {
                            try
                            {

                                string save = string.Empty;
                                foreach (DataRow dr in ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y'"))
                                {
                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_subtenurechange", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,old_tenure_code,old_tenure_sub_code,old_tenure_name,old_tenure_sub_name,new_tenure_sub_name,section", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "' ,'" + Convert.ToString(dr["pin1"]) + "' ,'" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToInt32(dr["tenure_code"]) + "' , '" + Convert.ToInt32(dr["tenure_sub_code"]) + "', 'भोगवटादार वर्ग -1','" + Convert.ToString(dr["old_sub_tenure_name"]) + "','" + Convert.ToString(dr["new_sub_tenure_name"]) + "',1", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    save = "Yes";
                                }

                                if(save != string.Empty)
                                {
                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    transaction.Commit();
                                    btnSubTenureSave.Enabled = false;
                                    gdvSurvey.DataSource = null;
                                    gdvSurvey.DataBind();
                                    btnCan.Enabled = false;
                                    save = string.Empty;
                                    bind();
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                }


                                
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                ExceptionHandling excpt = new ExceptionHandling();
                                if (Session["LoginID"] != null)
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                                else
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                        }

                    }
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
           
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {

    }
    protected void btnback_Click(object sender, EventArgs e)
    {
       
      
    }

    protected void btnCan_Click(object sender, EventArgs e)
    {
        btnSubTenureSave.Enabled = false;
        btnOtherRightSave.Enabled = false;
        btnCan.Enabled = false;
        gdvSurvey.DataSource = null;
        gdvSurvey.DataBind();
    }

    protected void bind()
    {
        string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";

       // DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,tenure_code, tenure_sub_code, tenure_sub_code1,'' as new_tenure_code,'' as new_tenure_sub_code, '' as new_tenure_sub_code1 ,'भोगवटादार वर्ग -१'  as old_tenure_name,case when tenure_sub_code = 1 then 'आदिवाशी खातेदार ची वर्ग १ ची जमीन' else 'मुंबई कुळवहिवाट व शेतजमीन अधिनियम १९४८ चे कलम ६३अ -१ च्या तरतुदीप्रमाणे खरेदी केलेल्या जमिनी' end as old_sub_tenure_name ,'' as is_khata_selected," + pincase, " ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code = 1 and tenure_sub_code != 0 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_subtenurechange where ccode='" + Convert.ToString(Session["ccode"]) + "'  )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,tenure_code, tenure_sub_code, tenure_sub_code1,'' as new_tenure_code,'' as new_tenure_sub_code, '' as new_tenure_sub_code1 ,'भोगवटादार वर्ग -१'  as old_tenure_name,case when tenure_sub_code = 1 then 'आदिवाशी खातेदार ची वर्ग १ ची जमीन' else 'मुंबई कुळवहिवाट व शेतजमीन अधिनियम १९४८ चे कलम ६३अ -१ च्या तरतुदीप्रमाणे खरेदी केलेल्या जमिनी' end as old_sub_tenure_name, case when tenure_sub_code = 1 then 'म. ज. म. अधिनियम १९६६ च्या कलम ३६ व ३६ अ ला अधीन' else 'कुळकायदा कलम ६३अ -१ च्या तरतुदीस अधीन खरेदी- विक्रीस  प्रतिबंध' end as new_sub_tenure_name  ,'' as is_khata_selected," + pincase, " ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code = 1 and tenure_sub_code != 0 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_subtenurechange where ccode='" + Convert.ToString(Session["ccode"]) + "'  )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        if (ds_survey != null && ds_survey.Tables[0].Rows.Count > 0)
        {
            this.BindGrid(ds_survey, gdvSurvey, 0);
            Session["ds"] = ds_survey;
            btnCan.Enabled = true;
            btnSubTenureSave.Enabled = true;
            btnOtherRightSave.Enabled = true;
            
        }
        else
        {
            btnSubTenureSave.Enabled = false;
            btnOtherRightSave.Enabled = false;
            btnCan.Enabled = false;
            string popupScript = "<script language='javascript'>alert('चुकीने नोंदविलेल्या भोगवटदार वर्ग-१ चा उपप्रकार अथवा इतर आधिकारातील तपशील निरंक करण्यासाठी माहिती उपलब्ध नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void btnOtherRightSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
                DataRow[] _dr = ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y'");
                foreach (GridViewRow gvr in gdvSurvey.Rows)
                {
                    CheckBox CheckBox1 = (CheckBox)gvr.FindControl("CheckBox1");
                    Label lblSurvey_no = (Label)gvr.FindControl("lblSurvey_no");
                    if (CheckBox1.Checked == true)
                    {
                        DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                        foreach (DataRow drnew in dr)
                        {
                            drnew["is_khata_selected"] = "Y";
                        }
                    }
                    ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
                }

                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
                using (DbConnection connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (DbTransaction transaction = connection.BeginTransaction())
                    {
                        DbCommand dbCmd;
                        using (dbCmd = connection.CreateCommand())
                        {
                            try
                            {

                                string save = string.Empty;
                                foreach (DataRow dr in ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y'"))
                                {
                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_subtenurechange", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,old_tenure_code,old_tenure_sub_code,old_tenure_name,old_tenure_sub_name,new_tenure_sub_name,section", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "' ,'" + Convert.ToString(dr["pin1"]) + "' ,'" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToInt32(dr["tenure_code"]) + "' , '" + Convert.ToInt32(dr["tenure_sub_code"]) + "', 'भोगवटादार वर्ग -1','-','" + Convert.ToString(dr["new_sub_tenure_name"]) + "', 2", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    save = "Yes";
                                }

                                if (save != string.Empty)
                                {
                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    transaction.Commit();
                                    btnSubTenureSave.Enabled = false;
                                    btnOtherRightSave.Enabled = false;
                                    gdvSurvey.DataSource = null;
                                    gdvSurvey.DataBind();
                                    btnCan.Enabled = false;
                                    save = string.Empty;
                                    bind();
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                }



                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                ExceptionHandling excpt = new ExceptionHandling();
                                if (Session["LoginID"] != null)
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                                else
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                        }

                    }
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}