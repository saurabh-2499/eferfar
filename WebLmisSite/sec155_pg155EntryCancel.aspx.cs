using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Text.RegularExpressions;
using NIC.WebLMISLibrary;
using System.Data.Common;
using System.Data;
using System.Net;
using System.Configuration;
using Npgsql;
using System.Globalization;
using LandRecordMasterLibrary;
public partial class pg155EntryCancel : System.Web.UI.Page
{
    string page_name = "pg155EntryCancel";

    clsInputEntry objclsInputEntry;
    clscommonfunedit objclscommonfunedit;
    clscommonfun objclsCommFun;
    NIC.WebLMISLibrary.clsCommonFunction objclsCommFunction;

    void Page_PreInit(object sender, EventArgs e)
    {
        // base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objclsInputEntry = new clsInputEntry((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objclsCommFun = new clscommonfun((clsUser)Session["User"]);
        objclsCommFunction = new NIC.WebLMISLibrary.clsCommonFunction((clsUser)Session["User"]);
    }

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
              

                Cache[Page.Request.FilePath + "page_heading"] = "कलम १५५  फेरफाराची माहिती रद्द करणे";
                if (Convert.ToString(Session["ccode"]) != string.Empty)
                {
                   // binddl();

                    //14-02-2025
                    //objclsCommFun.funSetDropDownList(Convert.ToString(Session["DataBaseName"]),ref drpMutType, Convert.ToString(Session["SchemaName"]) + ".m_mutname", "mut_type,mut_name", "mut_type in (103,108,109,110,112,113,114,115,119,120)", "mut_type");
                    objclsCommFun.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref drpMutType, Convert.ToString(Session["SchemaName"]) + ".m_mutname", "mut_type,mut_name", "mut_type in (103,108,109,110,112,113,114,115,119,120,122)", "mut_type");



                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('गाव निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }
    }
    protected void drpMutType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(drpMutType.SelectedIndex > 0)
        {
            Session["dt"] = null;
            lblselctedMutTypeDisp.Visible=true;
            lblSelectedMutType.Visible = true;
            lblSelectedMutType.Text = drpMutType.SelectedItem.Text.ToString();

            string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS survey";

            string newpincase = "rtrim(((CASE WHEN newpin<>'' THEN cast(newpin as text)|| '/' WHEN newpin='' THEN '' END)  ||";
            newpincase += "(CASE WHEN newpin1<>'' THEN cast(newpin1 as text)|| '/' WHEN newpin1='' THEN '' END)  ||";
            newpincase += "(CASE WHEN newpin2<>'' THEN cast(newpin2 as text)|| '/' WHEN newpin2='' THEN '' END)  ||";
            newpincase += "(CASE WHEN newpin3<>'' THEN cast(newpin3 as text)|| '/' WHEN newpin3='' THEN '' END)  ||";
            newpincase += "(CASE WHEN newpin4<>'' THEN cast(newpin4 as text)|| '/' WHEN newpin4='' THEN '' END)  ||";
            newpincase += "(CASE WHEN newpin5<>'' THEN cast(newpin5 as text)|| '/' WHEN newpin5='' THEN '' END)  ||";
            newpincase += "(CASE WHEN newpin6<>'' THEN cast(newpin6 as text)|| '/' WHEN newpin6='' THEN '' END)  ||";
            newpincase += "(CASE WHEN newpin7<>'' THEN cast(newpin7 as text)|| '/' WHEN newpin7='' THEN '' END)  ||";
            newpincase += "(CASE WHEN newpin8<>'' THEN cast(newpin8 as text)|| '/' WHEN newpin8='' THEN '' END)),'/')AS survey";

            DataTable dt = new DataTable();
            DataTable dt_f7 = new DataTable();
            DataTable dt_f7k = new DataTable();
            Session["dt"] = null;
            Session["mut_type"] = drpMutType.SelectedItem.Value;
            switch ( drpMutType.SelectedItem.Value)
            {


                #region[103]
                case "103" :
                    dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_mutnochange", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".tbl_mutnochange";
                        Session["cond"] = " and approval_flag  = false";
                        
                        
                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;

                #endregion

                #region[108]
                case "108":
                    dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_newsurvey", "distinct newpin as pin ,newpin1 as pin1,newpin2  as pin2,newpin3  as pin3,newpin4  as pin4,newpin5  as pin5,newpin6  as pin6,newpin7  as pin7,newpin8  as pin8," + newpincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false ", "newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".tbl_newsurvey";
                        Session["cond"] = " and approval_flag  = false";
                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;

                #endregion

                #region [122]
                //14-02-2025
                case "122":
                    dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_newsurvey_order", "distinct newpin as pin ,newpin1 as pin1,newpin2  as pin2,newpin3  as pin3,newpin4  as pin4,newpin5  as pin5,newpin6  as pin6,newpin7  as pin7,newpin8  as pin8," + newpincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false ", "newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".tbl_newsurvey_order";
                        Session["cond"] = " and approval_flag  = false";
                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;

#endregion

                #region[118]

                ////case "118":
                ////    //dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_closesurveyopennewsurvey", "distinct newpin as pin ,newpin1 as pin1,newpin2  as pin2,newpin3  as pin3,newpin4  as pin4,newpin5  as pin5,newpin6  as pin6,newpin7  as pin7,newpin8  as pin8," + newpincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false ", "newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8");
                ////    dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_closesurveyopennewsurvey", "DISTINCT newpin as pin, newpin1 as pin1, newpin2 as pin2, newpin3 as pin3, newpin4 as pin4, newpin5 as pin5, newpin6 as pin6, newpin7 as pin7, newpin8 as pin8, rtrim(((CASE WHEN newpin<>'' THEN cast(newpin as text)|| '/' WHEN newpin='' THEN '' END)  ||(CASE WHEN newpin1<>'' THEN cast(newpin1 as text)|| '/' WHEN newpin1='' THEN '' END)  ||(CASE WHEN newpin2<>'' THEN cast(newpin2 as text)|| '/' WHEN newpin2='' THEN '' END)  ||(CASE WHEN newpin3<>'' THEN cast(newpin3 as text)|| '/' WHEN newpin3='' THEN '' END)  ||(CASE WHEN newpin4<>'' THEN cast(newpin4 as text)|| '/' WHEN newpin4='' THEN '' END)  ||(CASE WHEN newpin5<>'' THEN cast(newpin5 as text)|| '/' WHEN newpin5='' THEN '' END)  ||(CASE WHEN newpin6<>'' THEN cast(newpin6 as text)|| '/' WHEN newpin6='' THEN '' END)  ||(CASE WHEN newpin7<>'' THEN cast(newpin7 as text)|| '/' WHEN newpin7='' THEN '' END)  ||(CASE WHEN newpin8<>'' THEN cast(newpin8 as text)|| '/' WHEN newpin8='' THEN '' END)),'/')AS survey ", "ccode='" + Convert.ToString(Session["ccode"]) + "' AND approval_flag = false union SELECT DISTINCT oldpin as pin, oldpin1 as pin1, oldpin2 as pin2, oldpin3 as pin3, oldpin4 as pin4, oldpin5 as pin5, oldpin6 as pin6, oldpin7 as pin7, oldpin8 as pin8, rtrim(((CASE WHEN newpin<>'' THEN cast(newpin as text)|| '/' WHEN newpin='' THEN '' END)  ||(CASE WHEN newpin1<>'' THEN cast(newpin1 as text)|| '/' WHEN newpin1='' THEN '' END)  ||(CASE WHEN newpin2<>'' THEN cast(newpin2 as text)|| '/' WHEN newpin2='' THEN '' END)  ||(CASE WHEN newpin3<>'' THEN cast(newpin3 as text)|| '/' WHEN newpin3='' THEN '' END)  ||(CASE WHEN newpin4<>'' THEN cast(newpin4 as text)|| '/' WHEN newpin4='' THEN '' END)  ||(CASE WHEN newpin5<>'' THEN cast(newpin5 as text)|| '/' WHEN newpin5='' THEN '' END)  ||(CASE WHEN newpin6<>'' THEN cast(newpin6 as text)|| '/' WHEN newpin6='' THEN '' END)  ||(CASE WHEN newpin7<>'' THEN cast(newpin7 as text)|| '/' WHEN newpin7='' THEN '' END)  ||(CASE WHEN newpin8<>'' THEN cast(newpin8 as text)|| '/' WHEN newpin8='' THEN '' END)),'/')AS survey FROM " + Convert.ToString(Session["SchemaName"]) + ".tbl_closesurveyopennewsurvey WHERE ccode = '" + Convert.ToString(Session["ccode"]) + "' AND approval_flag = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                ////    if (dt != null && dt.Rows.Count > 0)
                ////    {
                ////        drpSurveyNo.DataSource = dt.DefaultView;
                ////        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                ////        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                ////        drpSurveyNo.DataBind();
                ////        drpSurveyNo.Items.Insert(0, "---निवडा---");
                ////        drpSurveyNo.Enabled = true;
                ////        drpMutType.Enabled = false;
                ////        Session["dt"] = dt;
                ////        Session["table_name"] = ".tbl_closesurveyopennewsurvey";
                ////        Session["cond"] = " and approval_flag  = false";
                ////    }
                ////    else
                ////    {
                ////        btnBack.Enabled = false;
                ////        btnSave.Enabled = false;
                ////        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                ////        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                ////        return;
                ////    }
                ////    break;

                #endregion

                #region[109]

                case "109":
                    dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_tenurechange", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".tbl_tenurechange";
                        Session["cond"] = " and approval_flag  = false";
                        
                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;

                #endregion

                #region[110]

                case "110":
                    dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and tah_approval_status  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".tbl_change_orcode";
                        Session["cond"] = " and tah_approval_status  = false";

                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;
                #endregion

                #region[112]

                case "112":
                    dt_f7 = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_ah1_corr", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    dt_f7k = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_ah1_corr_f7k", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                   dt_f7.Merge(dt_f7k);

                   dt = dt_f7.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8","survey");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".tbl_ah1_corr";
                        Session["table_name1"] = ".tbl_ah1_corr_f7k";
                        Session["cond"] = " and approval_flag  = false";
                     }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;

                #endregion

                #region[113]

                case "113":
                     dt_f7 = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                     dt_f7k = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                     dt_f7.Merge(dt_f7k);

                    dt = dt_f7.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "survey");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".tbl_area_corr";
                        Session["table_name1"] = ".tbl_area_corr_f7k";
                        Session["cond"] = " and approval_flag  = false";
                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;

                #endregion

                #region[114]

                case "114":
                    dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_unitchange", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".tbl_unitchange";
                        Session["cond"] = " and approval_flag  = false";

                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;

                #endregion

                case "119":
                    dt_f7 = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_na_cancel", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    dt_f7k = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_na_cancel_f7k", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    dt_f7.Merge(dt_f7k);

                    dt = dt_f7.DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "survey");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".tbl_na_cancel";
                        Session["table_name1"] = ".tbl_na_cancel_f7k";
                        Session["cond"] = " and approval_flag  = false";
                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;

                case "120":
                    dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approve_flag_tah  <> 'True'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".edit_mut_new_cd";
                        Session["table_name1"] = ".edit_mut_deal_new_cd";
                        Session["cond"] = " and approve_flag_tah  <> 'True'";

                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;


                case "115":
                   // dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and descripancy_status = '' and report_status =''  and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status =''  and approval_flag  = false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        drpSurveyNo.DataSource = dt.DefaultView;
                        drpSurveyNo.DataValueField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataTextField = Convert.ToString(dt.Columns["survey"]);
                        drpSurveyNo.DataBind();
                        drpSurveyNo.Items.Insert(0, "---निवडा---");
                        drpSurveyNo.Enabled = true;
                        drpMutType.Enabled = false;
                        Session["dt"] = dt;
                        Session["table_name"] = ".edit_mut_kd";
                        Session["table_name1"] = ".edit_mut_deal_kd";
                        Session["cond"] = " and approval_flag  = false";

                    }
                    else
                    {
                        btnBack.Enabled = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                    break;



            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('फेरफार प्रकार निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }

    }
    protected void drpSurveyNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(drpSurveyNo.SelectedIndex > 0)
        {
            Session["survey"] = Convert.ToString(drpSurveyNo.SelectedItem.Text);

           // foreach(DataRow dr in  ((DataTable)Session["dt"]).Select("survey="+ Convert.ToString(drpSurveyNo.SelectedItem) +""))
                foreach (DataRow dr in ((DataTable)Session["dt"]).Select("survey='" + Convert.ToString(Session["survey"]) + "'"))
            {
                Session["pin"] = Convert.ToString(dr["pin"]);
                Session["pin1"] = Convert.ToString(dr["pin1"]);
                Session["pin2"] = Convert.ToString(dr["pin2"]);
                Session["pin3"] = Convert.ToString(dr["pin3"]);
                Session["pin4"] = Convert.ToString(dr["pin4"]);
                Session["pin5"] = Convert.ToString(dr["pin5"]);
                Session["pin6"] = Convert.ToString(dr["pin6"]);
                Session["pin7"] = Convert.ToString(dr["pin7"]);
                Session["pin8"] = Convert.ToString(dr["pin8"]);
                Session["survey"] = Convert.ToString(dr["survey"]);
                btnSave.Enabled = true;
                btnBack.Enabled = true;

                lblSelectedSurveyNoDisp.Visible = true;
                lblSelectedSurveyNo.Visible = true;
                lblSelectedSurveyNo.Text = Convert.ToString(drpSurveyNo.SelectedItem.Value);
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('फेरफार प्रकार निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (Request.Form["confirm_value"] != "notOk")
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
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
                        dbCommand.CommandType = CommandType.Text;
                        try
                        {
                            btnSave.Enabled = false;

                            if (Convert.ToString(Session["mut_type"]) == "108" || Convert.ToString(Session["mut_type"]) == "122")
                            {
                                //if (Convert.ToString(Session["mut_type"]) == "108")
                                //{
                                    objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + Convert.ToString(Session["table_name"]), "ccode='" + Convert.ToString(Session["ccode"]) + "' and  newpin ='" + Convert.ToString(Session["pin"]) + "' and  newpin1 ='" + Convert.ToString(Session["pin1"]) + "' and  newpin2 ='" + Convert.ToString(Session["pin2"]) + "' and  newpin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  newpin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  newpin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  newpin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  newpin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  newpin8 ='" + Convert.ToString(Session["pin8"]) + "'  " + Convert.ToString(Session["cond"]) + "", Convert.ToString(Session["UserName"]), ref dbCommand);
                                //}
                                //else if (Convert.ToString(Session["mut_type"]) == "122")
                                //{
                                //     objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + Convert.ToString(Session["table_name"]), "ccode='" + Convert.ToString(Session["ccode"]) + "' and  newpin ='" + Convert.ToString(Session["pin"]) + "' and  newpin1 ='" + Convert.ToString(Session["pin1"]) + "' and  newpin2 ='" + Convert.ToString(Session["pin2"]) + "' and  newpin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  newpin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  newpin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  newpin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  newpin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  newpin8 ='" + Convert.ToString(Session["pin8"]) + "'  " + Convert.ToString(Session["cond"]) + "", Convert.ToString(Session["UserName"]), ref dbCommand);
                                //}
                            }
                            else
                            {
                                objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + Convert.ToString(Session["table_name"]), "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "'  " + Convert.ToString(Session["cond"]) + "", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and mut_type='" + Convert.ToString(Session["mut_type"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            if (Convert.ToString(Session["table_name1"]) != string.Empty)
                            {
                                objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + Convert.ToString(Session["table_name1"]), "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            

                           
                            if (Convert.ToString(Session["mut_type"]) == "115")
                            {
                                DataTable dtSurveyKhataNo = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_mut_no =0 and  khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no = 0)", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                if (dtSurveyKhataNo != null && dtSurveyKhataNo.Rows.Count > 0)
                                {
                                    for (int i = 0; i < dtSurveyKhataNo.Rows.Count; i++)
                                    {
                                        int trans_no = objclsCommFun.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "edit_trans_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' ", "");

                                        int trans_no_Parshisht_Gen = objclsCommFun.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_trans_no ='" + Convert.ToString(trans_no) + "' and  report_status='Generated' and approval_flag=true", "");

                                        if (trans_no_Parshisht_Gen > 0)
                                        {
                                            int trans_no_Parshisht_MutNo = objclsCommFun.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "count(edit_mut_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_trans_no ='" + Convert.ToString(trans_no) + "' and  report_status='Generated' and approval_flag=true and edit_mut_no <> 0 ", "");

                                            int mut_no_creation = objclsCommFun.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "count(distinct edit_mut_no )", "ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no = '" + trans_no + "' and edit_mut_no <>0", "");
                                            if (mut_no_creation > 0)
                                            {
                                                int mut_no = objclsCommFun.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "distinct edit_mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  edit_trans_no = " + trans_no + " and edit_mut_no <>0", "");
                                                int count = objclsCommFun.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "'  and mut_no =" + mut_no + " and or_code4=1", "");

                                                if (count > 0)
                                                {
                                                    string popupScript1 = "<script language='javascript'>alert('परशिष्ठ क्रमांक " + trans_no + " साठी  जो  फेरफार क्रमांक  ( " + mut_no + " )तयार केला आहे त्यातील सर्व सर्व्हे क्रमांक प्रमाणित करणे आवश्यक आहे . त्यानंतरच  सदर सर्व्हे क्रमांकाचे काम आपणास रद्द करता येईल याची नोंद घ्यावी.');</script>";
                                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                                                    return;
                                                }
                                            }
                                            else
                                            {
                                                string popupScript1 = "<script language='javascript'>alert('परशिष्ठ क्रमांक " + trans_no + " साठी फेरफार क्रमांक तयार करुन त्यातील सर्व सर्व्हे क्रमांक प्रमाणित करणे आवश्यक आहे . त्यानंतरच  सदर सर्व्हे क्रमांकाचे काम आपणास रद्द करता येईल याची नोंद घ्यावी.');</script>";
                                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                                                return;

                                            }
                                        }
                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' and edit_mut_no = 0", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' and edit_mut_no = 0", Convert.ToString(Session["UserName"]), ref dbCommand);

                                        objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_form7_khata_kd_his", " ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, marked, topan_name, nave_area,  nave_assessment, nave_anne, nave_pai, khata_type, potkharaba,old_mut_no, edit_mut_no, edit_trans_no, edit_appname, edit_flag, edit_status", " ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, marked, topan_name, nave_area,  nave_assessment, nave_anne, nave_pai, khata_type, potkharaba,old_mut_no, edit_mut_no, edit_trans_no, edit_appname, edit_flag, edit_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' and edit_mut_no = 0", (string)Session["SchemaName"] + ".edit_form7_khata_kd", ref dbCommand);
                                        objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_holder_detail_kd_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin,usrno, name_of_holder, fname, mname, lname, category_code, caste_code,caste_sub_code, khata_no, khata_type, gender, caste, epic_code,resident_non, major_minor, literate_non, dateofbirth, closed_khata,topan_name, marked, old_mut_no, edit_mut_no, edit_trans_no, edit_appname,edit_flag, edit_status", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin,usrno, name_of_holder, fname, mname, lname, category_code, caste_code,caste_sub_code, khata_no, khata_type, gender, caste, epic_code,resident_non, major_minor, literate_non, dateofbirth, closed_khata,topan_name, marked, old_mut_no, edit_mut_no, edit_trans_no, edit_appname,edit_flag, edit_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' and edit_mut_no = 0)", (string)Session["SchemaName"] + ".edit_holder_detail_kd", ref dbCommand);

                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_holder_detail_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' and edit_mut_no = 0)", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' and edit_mut_no = 0", Convert.ToString(Session["UserName"]), ref dbCommand);

                                        objclsCommFun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_holder_detail_kd_audit", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' and edit_mut_no = 0)", ref dbCommand);
                                        objclsCommFun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd_audit", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' and edit_mut_no = 0", ref dbCommand);
                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dtSurveyKhataNo.Rows[i]["pin8"]) + "' and mut_type='" + Convert.ToString(Session["mut_type"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    }
                                }
                                else
                                {
                                    DataTable dtSurvey = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_mut_no =0   and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and report_status='' and approval_flag=false", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                    if (dtSurvey != null && dtSurvey.Rows.Count > 0)
                                    {
                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no = 0", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_deal_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no = 0", Convert.ToString(Session["UserName"]), ref dbCommand);

                                        objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_form7_khata_kd_his", " ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, marked, topan_name, nave_area,  nave_assessment, nave_anne, nave_pai, khata_type, potkharaba,old_mut_no, edit_mut_no, edit_trans_no, edit_appname, edit_flag, edit_status", " ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, marked, topan_name, nave_area,  nave_assessment, nave_anne, nave_pai, khata_type, potkharaba,old_mut_no, edit_mut_no, edit_trans_no, edit_appname, edit_flag, edit_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no = 0", (string)Session["SchemaName"] + ".edit_form7_khata_kd", ref dbCommand);
                                        objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_holder_detail_kd_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin,usrno, name_of_holder, fname, mname, lname, category_code, caste_code,caste_sub_code, khata_no, khata_type, gender, caste, epic_code,resident_non, major_minor, literate_non, dateofbirth, closed_khata,topan_name, marked, old_mut_no, edit_mut_no, edit_trans_no, edit_appname,edit_flag, edit_status", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin,usrno, name_of_holder, fname, mname, lname, category_code, caste_code,caste_sub_code, khata_no, khata_type, gender, caste, epic_code,resident_non, major_minor, literate_non, dateofbirth, closed_khata,topan_name, marked, old_mut_no, edit_mut_no, edit_trans_no, edit_appname,edit_flag, edit_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no = 0)", (string)Session["SchemaName"] + ".edit_holder_detail_kd", ref dbCommand);

                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_holder_detail_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no = 0)", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no = 0", Convert.ToString(Session["UserName"]), ref dbCommand);

										// 21-04-2023 writen on n times alllow option (not needed here )
                                       // objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and (edit_mut_no = 0 OR edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0))", Convert.ToString(Session["UserName"]), ref dbCommand);
                                       // objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_holder_detail_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no = 0 OR edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0))", Convert.ToString(Session["UserName"]), ref dbCommand);

                                        objclsCommFun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_holder_detail_kd_audit", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no = 0)", ref dbCommand);
                                        objclsCommFun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd_audit", "ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_mut_no = 0", ref dbCommand);
                                        objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "'  and  pin4 ='" + Convert.ToString(Session["pin4"]) + "'  and  pin5 ='" + Convert.ToString(Session["pin5"]) + "'  and  pin6 ='" + Convert.ToString(Session["pin6"]) + "'  and  pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  pin8 ='" + Convert.ToString(Session["pin8"]) + "' and mut_type='" + Convert.ToString(Session["mut_type"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    }
                                }
                            }

                           

                            dbTransaction.Commit();
                            Session["pin"] = string.Empty;
                            Session["pin1"] = string.Empty;
                            Session["pin2"] = string.Empty;
                            Session["pin3"] = string.Empty;
                            Session["pin4"] = string.Empty;
                            Session["pin5"] = string.Empty;
                            Session["pin6"] = string.Empty;
                            Session["pin7"] = string.Empty;
                            Session["pin8"] = string.Empty;
                            Session["survey"] = string.Empty;
                            Session["dt"] = null;

                            lblSelectedSurveyNoDisp.Visible = false;
                            lblSelectedSurveyNo.Visible = false;
                            drpMutType.Enabled = true;
                            drpMutType.SelectedIndex = 0;
                            lblselctedMutTypeDisp.Visible = false;
                            lblSelectedMutType.Visible = false;
                            lblSelectedSurveyNoDisp.Visible = false;
                            lblSelectedSurveyNo.Visible = false;
                            drpSurveyNo.SelectedIndex = 0;
                            drpSurveyNo.Enabled = false;
                            Session["table_name"] = string.Empty;
                            Session["table_name1"] = string.Empty;
                            Session["mut_type"] = string.Empty;
                            Session["cond"] = string.Empty;
                            string popupScript = "<script language='javascript'>alert(' माहिती साठवली.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;

                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
                        }
                    }
                }
                connection.Close();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('कृपया योग्य फेरफार प्रकार - सर्व्हे क्रमांक  निवडुन साठवा करा.');", true);
            return;
        }

    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        drpMutType.Enabled = true;
        drpMutType.SelectedIndex = 0;
        lblselctedMutTypeDisp.Visible = false;
        lblSelectedMutType.Visible = false;
        lblSelectedSurveyNoDisp.Visible = false;
        lblSelectedSurveyNo.Visible = false;
        drpSurveyNo.SelectedIndex = 0;
        drpSurveyNo.Enabled = false;
        Session["table_name"] = string.Empty;
        Session["table_name1"] = string.Empty;
        Session["dt"] = null;
        Session["mut_type"] = string.Empty;
        Session["cond"] = string.Empty;
        btnSave.Enabled = false;
    }
}