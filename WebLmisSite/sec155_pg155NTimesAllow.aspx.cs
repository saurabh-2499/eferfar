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
using LandRecordMasterLibrary;
using System.ComponentModel;
using System.Reflection;
using System.Data.Common;
using Npgsql;

public partial class pg155NTimesAllow : System.Web.UI.Page
{
    clsInputEntry objclsInputEntry;
    clscommonfunedit objclscommonfunedit;
    clscommonfun objclsCommFun;
    NIC.WebLMISLibrary.clsCommonFunction objclsCommFunction;

    void Page_PreInit(object sender, EventArgs e)
    {

        if ((string)Session["user_type"] == "C")
        {
            if (this.Page.Master.ToString() != "ASP.circlemaster_master")
                this.Page.MasterPageFile = "~/circlemaster.master";
        }
    }

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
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
        // Session["DatabaseName"] = "mulshi";
        Session["DatabaseName"] = (string)Session["DataBaseName"];
        Session["SchemaName"] = (string)Session["SchemaName"];
        string userName = (string)Session["UserName"];



        //if (!objclsCommFunction.validateTextBox_IsSpecialChar(ref txtpin1) || !objclsCommFunction.validateTextBox_IsSpecialChar(ref txtpin2) || !objclsCommFunction.validateTextBox_IsSpecialChar(ref txtpin3) || !objclsCommFunction.validateTextBox_IsSpecialChar(ref txtpin4) || !objclsCommFunction.validateTextBox_IsSpecialChar(ref txtpin5) || !objclsCommFunction.validateTextBox_IsSpecialChar(ref txtpin6) || !objclsCommFunction.validateTextBox_IsSpecialChar(ref txtpin7) || !objclsCommFunction.validateTextBox_IsSpecialChar(ref txtpin8) || !objclsCommFunction.validateTextBox_IsSpecialChar(ref txtsurvey) || !objclsCommFunction.validateTextBox_IsSpecialChar(ref txtsurvey))
        //{

        //    string popupScript = "<script language='javascript'>alert('कृपया, योग्य माहिती भरा.');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //    return;
        //}

        if (!IsPostBack)
        {
            Cache[Page.Request.FilePath + "page_heading"] = "सर्व्हे क्रमांक कलम १५५ आदेशाच्या फेरफारासाठी दुबार उपलब्ध करणे";
            //objclsCommFun.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlVillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as v," + Convert.ToString(Session["SchemaName"]) + ".m_officermast as o", "distinct v.ccode,v.village_name", "v.ccode=o.ccode and o.username='" + userName + "'", "village_name");
            string str = ConfigurationManager.ConnectionStrings["Linkage Connection String1"].ConnectionString;
            ViewState["Parent_DatabaseName"] = str.Split('=')[2].Split(';')[0];
            Session["DatabaseName"] = Session["DataBaseName"].ToString();
            Session["SchemaName"] = Session["SchemaName"].ToString();
        }
    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
        lblMsg.Visible = false;
        lblMsg.Text = "";
        Session["date_12_view"] = "";
        try
        {
            gdvSurveySearch.Focus();
            txtsurvey.Text = txtsurvey.Text;
            if (txtsurvey.Text != "")
            {
                        bindsurve();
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
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        Session["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
        Session["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
        Session["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
        Session["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
        Session["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
        Session["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
        Session["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
        Session["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
        Session["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;

        txtsurvey.Text = (string)Session["pin"];

        string survey = Session["pin"] + "/" + Session["pin1"] + "/" + Session["pin2"] + "/" + Session["pin3"] + "/" + Session["pin4"] + "/" + Session["pin5"] + "/" + Session["pin6"] + "/" + Session["pin7"] + "/" + Session["pin8"];
        survey = survey.Trim('/');
        LblSurveyNO.Text = survey;
        gdvSurveySearch.DataSource = null;
        gdvSurveySearch.DataBind();


    }
    protected void btnShow712New_Click(object sender, EventArgs e)
    {
        int count = 0 , countold = 0 , countnew=0;
        string status = string.Empty;

        #region[--कलम १५५ च्या आदेशाने अहवाल १ ची दुरुस्ती करणे--]
        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_ah1_corr", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_ah1_corr", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_ah1_corr", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");

                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने अहवाल १ ची दुरुस्ती करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {

                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने अहवाल १ ची दुरुस्ती करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }
     
       count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_ah1_corr_f7k", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_ah1_corr_f7k", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_ah1_corr_f7k", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");

                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने अहवाल १ ची दुरुस्ती करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {

                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने अहवाल १ ची दुरुस्ती करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[--आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती करणे --]
        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_area_corr", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_area_corr", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_area_corr", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");

                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने ७/१२ वरील क्षेत्र दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {


                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने ७/१२ वरील क्षेत्र दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }

        }


        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_area_corr_f7k", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_area_corr_f7k", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_area_corr_f7k", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");

                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने ७/१२ वरील क्षेत्र दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {


                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने ७/१२ वरील क्षेत्र दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }


        #endregion

        #region[--कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे --]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_change_orcode", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_change_orcode", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  co_approval_status = false", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_change_orcode", "new_mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                    if (count == 0)
                    {
                        status = "OK";
                    }
                    else
                    {
                        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                        if (count > 0)
                        {
                            status = "OK";
                        }
                        else
                        {
                            status = "Not OK";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                            return;
                        }
                    }
                }
                else
                {

                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[--कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती--]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_mutnochange", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_mutnochange", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {
                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_mutnochange", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    // 07-01-2025 
                    // if (count == 1)
                     if (count > 0)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने फेरफार क्रमांक बदलने\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {

                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने फेरफार क्रमांक बदलने\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[Commented code tbl_nameaddinkhata--]
        //count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_nameaddinkhata", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        //if (count == 0)
        //{
        //    status = "OK";
        //}
        //else
        //{
        //    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_nameaddinkhata", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
        //    if (count == 0)
        //    {
        //        status = "OK";
        //    }
        //    else
        //    {
        //        int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_nameaddinkhata", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
        //        if (mut_no != 0)
        //        {
        //            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
        //            if (count == 1)
        //            {
        //                status = "OK";
        //            }
        //            else
        //            {
        //                status = "Not OK";
        //                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ आदेशाने खात्यात दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
        //                return;
        //            }
        //        }
        //        else
        //        {

        //            status = "Not OK";
        //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ आदेशाने खात्यात दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
        //            return;
        //        }
        //    }
        //}

        #endregion

        #region [--कलम १५५ च्या आदेशाने चुकीची भूधारणा दुरुस्त करणे--]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenurechange", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenurechange", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {
                 int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenurechange", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                 if (mut_no != 0)
                 {
                     count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                     if (count == 1)
                     {
                         status = "OK";
                     }
                     else
                     {
                         status = "Not OK";
                         ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने चुकीची भूधारणा दुरुस्त करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                         return;
                     }
                 }
                 else
                 {
                     status = "Not OK";
                     ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने चुकीची भूधारणा दुरुस्त करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                     return;
                 }
            }
        }

        #endregion

        #region[--कलम १५५ च्या आदेशाने चुकीची उपभूधारणा दुरुस्त करणे--]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {
                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने चुकीची उपभूधारणा दुरुस्त करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {
                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने चुकीची उपभूधारणा दुरुस्त करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[--कलम १५५ च्या आदेशाने चुकीची उपभूधारणा दुरुस्त करणे--]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {
                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने चुकीची उपभूधारणा दुरुस्त करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {
                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"कलम १५५ च्या आदेशाने चुकीची उपभूधारणा दुरुस्त करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[-- 155 आदेशाने ७/१२ वरील क्षेत्राचे एकक दुरुस्ती करणे--]
        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_unitchange", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_unitchange", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {
                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_unitchange", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने ७/१२ वरील क्षेत्राचे एकक बदलणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {
                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने ७/१२ वरील क्षेत्राचे एकक बदलणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[--आदेशाने खाता दुरुस्ती--]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_kd", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_kd", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {
                //int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_kd", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_kd", "edit_mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");

                if (mut_no != 0)
                {

                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                    if (count == 0)
                    {
                        status = "OK";
                    }
                    else
                    {
                        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                        //if (count == 1)
                        if (count > 0)
                        {
                            status = "OK";
                        }
                        else
                        {
                            status = "Not OK";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने खाता दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                            return;
                        }
                    }
                }
                else
                {
                    status = "OK";                
                   ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने खाता दुरुस्ती\" हा फेरफार प्रलंबित नाही याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[--१५५ च्या आदेशाने मंजुर फेरफारांची चुक दुरुस्ती फेरफार--]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cdm", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cdm", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  certify_flag=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cdm", "edit_mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    //if (count == 1)
                    if (count > 0)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने चुक दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {
                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने चुक दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[--चुक दुरुस्ती फेरफार--]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cd", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cd", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  certify_flag=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cd", "edit_mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    //if (count == 1)
                    if (count > 0)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"ग्राम महसूल अधिकारी प्रस्तावित आदेशाने चुक दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {
                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"ग्राम महसूल अधिकारी प्रस्तावित आदेशाने चुक दुरुस्ती\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[--आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे--]

        countold = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and oldpin ='" + Convert.ToString(Session["pin"]) + "'  and oldpin1 ='" + Convert.ToString(Session["pin1"]) + "' and oldpin2 ='" + Convert.ToString(Session["pin2"]) + "' and oldpin3 ='" + Convert.ToString(Session["pin3"]) + "' and oldpin4 ='" + Convert.ToString(Session["pin4"]) + "' and oldpin5 ='" + Convert.ToString(Session["pin5"]) + "' and oldpin6 ='" + Convert.ToString(Session["pin6"]) + "' and oldpin7 ='" + Convert.ToString(Session["pin7"]) + "'  and oldpin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        countnew = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and newpin ='" + Convert.ToString(Session["pin"]) + "'  and newpin1 ='" + Convert.ToString(Session["pin1"]) + "' and newpin2 ='" + Convert.ToString(Session["pin2"]) + "' and newpin3 ='" + Convert.ToString(Session["pin3"]) + "' and newpin4 ='" + Convert.ToString(Session["pin4"]) + "' and newpin5 ='" + Convert.ToString(Session["pin5"]) + "' and newpin6 ='" + Convert.ToString(Session["pin6"]) + "' and newpin7 ='" + Convert.ToString(Session["pin7"]) + "'  and newpin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (countold == 0 && countnew == 0)
        {
            status = "OK";
        }
        else
        {
            if (countold > 0)
            {
                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and oldpin ='" + Convert.ToString(Session["pin"]) + "'  and oldpin1 ='" + Convert.ToString(Session["pin1"]) + "' and oldpin2 ='" + Convert.ToString(Session["pin2"]) + "' and oldpin3 ='" + Convert.ToString(Session["pin3"]) + "' and oldpin4 ='" + Convert.ToString(Session["pin4"]) + "' and  oldpin5 ='" + Convert.ToString(Session["pin5"]) + "' and  oldpin6 ='" + Convert.ToString(Session["pin6"]) + "' and  oldpin7 ='" + Convert.ToString(Session["pin7"]) + "'  and  oldpin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    Session["mutation_no"] = mut_no;
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and or_code4 in( '2','5') and or_code1 = '4' ", "");
                    if (count > 0)
                    {
                        status = "OK";
                        Session["allow"] = "YES";
                    }
                    else
                    {
                        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "' and  or_code4 in( '2','5')  ", "");
                        if (count > 0)
                        {
                            status = "OK";
                            Session["allow"] = "NO";
                        }
                        else
                        {
                            status = "Not OK";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे\" हा फेरफार प्रलंबित आहे याची नोंद घ्यावी.');", true);
                            return;
                        }
                    }
                }
                else
                {
                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे\" हा फेरफार प्रलंबित आहे याची नोंद घ्यावी.');", true);
                    return;
                }
            }
            else if (countnew > 0)
            {
                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  newpin ='" + Convert.ToString(Session["pin"]) + "'  and  newpin1 ='" + Convert.ToString(Session["pin1"]) + "' and  newpin2 ='" + Convert.ToString(Session["pin2"]) + "' and  newpin3 ='" + Convert.ToString(Session["pin3"]) + "' and  newpin4 ='" + Convert.ToString(Session["pin4"]) + "' and   newpin5 ='" + Convert.ToString(Session["pin5"]) + "' and   newpin6 ='" + Convert.ToString(Session["pin6"]) + "' and   newpin7 ='" + Convert.ToString(Session["pin7"]) + "'  and   newpin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    Session["mutation_no"] = mut_no;
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and  or_code4 in( '2','5') and or_code1 = '4' ", "");
                    if (count > 0)
                    {
                        status = "OK";
                        Session["allow"] = "YES";
                    }
                    else
                    {
                        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and  or_code4 in ( '2','5')  ", "");
                        if (count > 0)
                        {
                            status = "OK";
                            Session["allow"] = "NO";
                        }
                        else
                        {
                            status = "Not OK";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे\" हा फेरफार प्रलंबित आहे याची नोंद घ्यावी.');", true);
                            return;
                        }
                    }
                }
                else
                {
                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे\" हा फेरफार प्रलंबित आहे याची नोंद घ्यावी.');", true);
                    return;
                }

            }
        }


        #endregion

        #region[-- बिनशेती आदेश रद्द -- ]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_na_cancel", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_na_cancel", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_na_cancel", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");

                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"बिनशेती आदेश रद्द\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {

                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"बिनशेती आदेश रद्द\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_na_cancel_f7k", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_na_cancel_f7k", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_na_cancel_f7k", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");

                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"बिनशेती आदेश रद्द\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {

                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"बिनशेती आदेश रद्द\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[--चुकीने नोंदविलेल्या भोगवटदार वर्ग - १ चा उपप्रकार निरंक करणे--]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_subtenurechange", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_subtenurechange", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_subtenurechange", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"चुकीने नोंदविलेल्या  भोगवटदार वर्ग - १ चा उपप्रकार निरंक करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {
                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"चुकीने नोंदविलेल्या  भोगवटदार वर्ग - १ चा उपप्रकार निरंक करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        #region[--भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे --]

        count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_form1c_change", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "");
        if (count == 0)
        {
            status = "OK";
        }
        else
        {
            count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_form1c_change", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  circle_remark=''", "");
            if (count == 0)
            {
                status = "OK";
            }
            else
            {

                int mut_no = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_form1c_change", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' ", "");
                if (mut_no != 0)
                {
                    count = objclsCommFun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + mut_no + "'  and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and  ((or_code4 in( '2','5') ) or (or_code4 in( '2','5') and or_code1 = '4')) ", "");
                    if (count == 1)
                    {
                        status = "OK";
                    }
                    else
                    {
                        status = "Not OK";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                        return;
                    }
                }
                else
                {
                    status = "Not OK";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील \"भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे\" हा फेरफार प्रलंबित आहे.तो फेरफार प्रमाणित केल्यानंतरच सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
            }
        }

        #endregion

        
        if ( status == "OK")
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
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        //-----
                        try
                        {
                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"]+".tbl_ah1_corr_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h_old,bagayat_area_h_old, tari_area_h_old, varkas_area_h_old, itar_area_h_old,total_area_h_old, net_culti_area_h_old, assessment_old, judi_old,potkharaba_a_h_old, potkharaba_b_h_old, total_potkharaba_h_old,na_area_h_old, na_assessment_old, na_mut_no_old, marked_old,jirayat_area_h_new, bagayat_area_h_new, tari_area_h_new, varkas_area_h_new,itar_area_h_new, total_area_h_new, net_culti_area_h_new, assessment_new,judi_new, potkharaba_a_h_new, potkharaba_b_h_new, total_potkharaba_h_new,na_area_h_new, na_assessment_new, na_mut_no_new, marked_new,section, old_mut_no, new_mut_no, mut_no, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h_old,bagayat_area_h_old, tari_area_h_old, varkas_area_h_old, itar_area_h_old,total_area_h_old, net_culti_area_h_old, assessment_old, judi_old,potkharaba_a_h_old, potkharaba_b_h_old, total_potkharaba_h_old,na_area_h_old, na_assessment_old, na_mut_no_old, marked_old,jirayat_area_h_new, bagayat_area_h_new, tari_area_h_new, varkas_area_h_new,itar_area_h_new, total_area_h_new, net_culti_area_h_new, assessment_new,judi_new, potkharaba_a_h_new, potkharaba_b_h_new, total_potkharaba_h_new,na_area_h_new, na_assessment_new, na_mut_no_new, marked_new,section, old_mut_no, new_mut_no, mut_no, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"]+".tbl_ah1_corr", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_ah1_corr", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_ah1_corr_f7k_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name, usrno,marked, total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new, section, old_mut_no, new_mut_no,mut_no, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid,approval_flag, approve_date, tahsildar_remark, circle_sevarthid,certify_date, circle_remark", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name, usrno,marked, total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new, section, old_mut_no, new_mut_no,mut_no, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid,approval_flag, approve_date, tahsildar_remark, circle_sevarthid,certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_ah1_corr_f7k", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_ah1_corr_f7k", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_area_corr_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h_old,bagayat_area_h_old, tari_area_h_old, varkas_area_h_old, itar_area_h_old,total_area_h_old, net_culti_area_h_old, assessment_old, judi_old, potkharaba_a_h_old, potkharaba_b_h_old, total_potkharaba_h_old,na_area_h_old, na_assessment_old, na_mut_no_old, marked_old, jirayat_area_h_new, bagayat_area_h_new, tari_area_h_new, varkas_area_h_new,itar_area_h_new, total_area_h_new, net_culti_area_h_new, assessment_new,judi_new, potkharaba_a_h_new, potkharaba_b_h_new, total_potkharaba_h_new,na_area_h_new, na_assessment_new, na_mut_no_new, marked_new,section, old_mut_no, new_mut_no, mut_no, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h_old,bagayat_area_h_old, tari_area_h_old, varkas_area_h_old, itar_area_h_old,total_area_h_old, net_culti_area_h_old, assessment_old, judi_old, potkharaba_a_h_old, potkharaba_b_h_old, total_potkharaba_h_old,na_area_h_old, na_assessment_old, na_mut_no_old, marked_old, jirayat_area_h_new, bagayat_area_h_new, tari_area_h_new, varkas_area_h_new,itar_area_h_new, total_area_h_new, net_culti_area_h_new, assessment_new,judi_new, potkharaba_a_h_new, potkharaba_b_h_new, total_potkharaba_h_new,na_area_h_new, na_assessment_new, na_mut_no_new, marked_new,section, old_mut_no, new_mut_no, mut_no, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_area_corr", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_area_corr", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_area_corr_f7k_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name, usrno,marked, total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new, section, old_mut_no, new_mut_no,mut_no, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid,approval_flag, approve_date, tahsildar_remark, circle_sevarthid,certify_date, circle_remark", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name, usrno,marked, total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new, section, old_mut_no, new_mut_no,mut_no, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid,approval_flag, approve_date, tahsildar_remark, circle_sevarthid,certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_area_corr_f7k", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_area_corr_f7k", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_change_orcode_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins,mut_no, old_or_code, old_or_subcode, new_or_code, new_or_subcode,old_tenant_name, new_tenant_name, change_reason, tal_work_done,talathi_id, circle_id, tah_id, new_mut_no, tah_approval_status,tah_revert, tah_approval_date, co_approval_status, co_revert,co_approval_date", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins,mut_no, old_or_code, old_or_subcode, new_or_code, new_or_subcode,old_tenant_name, new_tenant_name, change_reason, tal_work_done,talathi_id, circle_id, tah_id, new_mut_no, tah_approval_status,tah_revert, tah_approval_date, co_approval_status, co_revert,co_approval_date", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_change_orcode", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_change_orcode", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_mutnochange_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no,fname, mname, lname, topan_name, fullname, section, old_mut_no,new_mut_no, mut_no, talathi_sevarthid, descripancy_status, save_date,tahsildar_sevarthid, approval_flag, approve_date, tahsildar_remark,circle_sevarthid, certify_date, circle_remark", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no,fname, mname, lname, topan_name, fullname, section, old_mut_no,new_mut_no, mut_no, talathi_sevarthid, descripancy_status, save_date,tahsildar_sevarthid, approval_flag, approve_date, tahsildar_remark,circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_mutnochange", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_mutnochange", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_tenurechange_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no,fname, mname, lname, topan_name, fullname, section, old_tenure_code,old_tenure_sub_code, old_tenure_sub_code1, new_tenure_code, new_tenure_sub_code,new_tenure_sub_code1, old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name,new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name, old_mut_no,new_mut_no, mut_no, form1c_code, year, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no,fname, mname, lname, topan_name, fullname, section, old_tenure_code,old_tenure_sub_code, old_tenure_sub_code1, new_tenure_code, new_tenure_sub_code,new_tenure_sub_code1, old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name,new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name, old_mut_no,new_mut_no, mut_no, form1c_code, year, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_tenurechange", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenurechange", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order_his", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey,section, old_tenure_code, old_tenure_sub_code, old_tenure_sub_code1,new_tenure_code, new_tenure_sub_code, new_tenure_sub_code1, old_tenure_name,old_tenure_sub_name,old_tenure_sub1_name, new_tenure_name,new_tenure_sub_name,new_tenure_sub1_name,old_mut_no,new_mut_no,mut_no,form1c_code,discription, year, talathi_sevarthid,descripancy_status,save_date,tahsildar_sevarthid,approval_flag,approve_date,tahsildar_remark,circle_sevarthid,certify_date,circle_remark", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey,section, old_tenure_code, old_tenure_sub_code, old_tenure_sub_code1,new_tenure_code, new_tenure_sub_code, new_tenure_sub_code1, old_tenure_name,old_tenure_sub_name,old_tenure_sub1_name, new_tenure_name,new_tenure_sub_name,new_tenure_sub1_name,old_mut_no,new_mut_no,mut_no,form1c_code,discription, year, talathi_sevarthid,descripancy_status,save_date,tahsildar_sevarthid,approval_flag,approve_date,tahsildar_remark,circle_sevarthid,certify_date,circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  mut_type =131  and pin ='" + Convert.ToString(Session["pin"]) + "' and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            
                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order_his", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey,section, old_tenure_code, old_tenure_sub_code, old_tenure_sub_code1,new_tenure_code, new_tenure_sub_code, new_tenure_sub_code1, old_tenure_name,old_tenure_sub_name,old_tenure_sub1_name, new_tenure_name,new_tenure_sub_name,new_tenure_sub1_name,old_mut_no,new_mut_no,mut_no,form1c_code,discription, year, talathi_sevarthid,descripancy_status,save_date,tahsildar_sevarthid,approval_flag,approve_date,tahsildar_remark,circle_sevarthid,certify_date,circle_remark", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey,section, old_tenure_code, old_tenure_sub_code, old_tenure_sub_code1,new_tenure_code, new_tenure_sub_code, new_tenure_sub_code1, old_tenure_name,old_tenure_sub_name,old_tenure_sub1_name, new_tenure_name,new_tenure_sub_name,new_tenure_sub1_name,old_mut_no,new_mut_no,mut_no,form1c_code,discription, year, talathi_sevarthid,descripancy_status,save_date,tahsildar_sevarthid,approval_flag,approve_date,tahsildar_remark,circle_sevarthid,certify_date,circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_unitchange_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, old_unit,new_unit, old_unit_text, new_unit_text, total_area, mut_no, talathi_sevarthid,descripancy_status, save_date, tahsildar_sevarthid, approval_flag,approve_date, tahsildar_remark, circle_sevarthid, certify_date,circle_remark", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, old_unit,new_unit, old_unit_text, new_unit_text, total_area, mut_no, talathi_sevarthid,descripancy_status, save_date, tahsildar_sevarthid, approval_flag,approve_date, tahsildar_remark, circle_sevarthid, certify_date,circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_unitchange", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_unitchange", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  mut_type =118     and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select DISTINCT newpin as pin, newpin1 as pin1, newpin2 as pin2, newpin3 as pin3, newpin4 as pin4, newpin5 as pin5, newpin6 as pin6, newpin7 as pin7, newpin8 as pin8 from " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey where ccode = '" + Convert.ToString(Session["ccode"]) + "' union select DISTINCT oldpin as pin, oldpin1 as pin1, oldpin2 as pin2, oldpin3 as pin3, oldpin4 as pin4, oldpin5 as pin5, oldpin6 as pin6, oldpin7 as pin7, oldpin8 from " + (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey  where  ccode = '" + Convert.ToString(Session["ccode"]) + "' )  ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  mut_type =103     and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select DISTINCT pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_mutnochange where ccode = '" + Convert.ToString(Session["ccode"]) + "')   ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  mut_type =115     and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select DISTINCT pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".edit_mut_kd where ccode = '" + Convert.ToString(Session["ccode"]) + "')   ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  mut_type =120     and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select DISTINCT pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".edit_mut_new_cd where ccode = '" + Convert.ToString(Session["ccode"]) + "')   ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and  mut_type =131     and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select DISTINCT pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order where ccode = '" + Convert.ToString(Session["ccode"]) + "')   ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            
                            //21-04-2023
                          //  DataSet dssurveyf7khd = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0))", "");
                            // 24-05-2023
                           // DataSet dssurveyf7khd = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "')","");
                            //26-05-2023

                            DataSet dssurveyf7khd = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd", " distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "') union (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd where  ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "')", "");
                            
                            if (dssurveyf7khd != null && dssurveyf7khd.Tables.Count > 0 && dssurveyf7khd.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < dssurveyf7khd.Tables[0].Rows.Count; i++)
                                {
                                    //05-08-2024

                                    ////objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_kd_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, lock_flag, approve_flag, report_status,correction_deal, mut_no, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, lock_flag, approve_flag, report_status,correction_deal, mut_no, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "'  and pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "' and pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "' and pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "' and pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "' and pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_kd", ref dbCommand);
                                    ////objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "'  and pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "' and pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "' and pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "' and pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "' and pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    
                                    ////objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_form7_khata_kd_his", " ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, marked, topan_name, nave_area,  nave_assessment, nave_anne, nave_pai, khata_type, potkharaba,old_mut_no, edit_mut_no, edit_trans_no, edit_appname, edit_flag, edit_status", " ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, marked, topan_name, nave_area,  nave_assessment, nave_anne, nave_pai, khata_type, potkharaba,old_mut_no, edit_mut_no, edit_trans_no, edit_appname, edit_flag, edit_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "' and edit_mut_no in (select mut_no from " + (string)Session["SchemaName"] + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0 )", (string)Session["SchemaName"] + ".edit_form7_khata_kd", ref dbCommand);
                                    ////objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_holder_detail_kd_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin,usrno, name_of_holder, fname, mname, lname, category_code, caste_code,caste_sub_code, khata_no, khata_type, gender, caste, epic_code,resident_non, major_minor, literate_non, dateofbirth, closed_khata,topan_name, marked, old_mut_no, edit_mut_no, edit_trans_no, edit_appname,edit_flag, edit_status", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin,usrno, name_of_holder, fname, mname, lname, category_code, caste_code,caste_sub_code, khata_no, khata_type, gender, caste, epic_code,resident_non, major_minor, literate_non, dateofbirth, closed_khata,topan_name, marked, old_mut_no, edit_mut_no, edit_trans_no, edit_appname,edit_flag, edit_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "' and edit_mut_no  in (select mut_no from " + (string)Session["SchemaName"] + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0 ))", (string)Session["SchemaName"] + ".edit_holder_detail_kd", ref dbCommand);

                                    ////objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "' and  edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0)", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    ////objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_holder_detail_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "' and  edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0))", Convert.ToString(Session["UserName"]), ref dbCommand);

                                    ////objclsCommFun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd_audit", "ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0)", ref dbCommand);
                                    ////objclsCommFun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_holder_detail_kd_audit", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "' and edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0))", ref dbCommand);

                                    objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_holder_detail_kd_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin,usrno, name_of_holder, fname, mname, lname, category_code, caste_code,caste_sub_code, khata_no, khata_type, gender, caste, epic_code,resident_non, major_minor, literate_non, dateofbirth, closed_khata,topan_name, marked, old_mut_no, edit_mut_no, edit_trans_no, edit_appname,edit_flag, edit_status", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin,usrno, name_of_holder, fname, mname, lname, category_code, caste_code,caste_sub_code, khata_no, khata_type, gender, caste, epic_code,resident_non, major_minor, literate_non, dateofbirth, closed_khata,topan_name, marked, old_mut_no, edit_mut_no, edit_trans_no, edit_appname,edit_flag, edit_status", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct f.khata_no from " + (string)Session["SchemaName"] + ".edit_mut_kd e, " + (string)Session["SchemaName"] + ".edit_form7_khata_kd f where e.ccode='" + Convert.ToString(Session["ccode"]) + "' and e.ccode=f.ccode and e.pin=f.pin and  e.pin1=f.pin1 and e.pin2=f.pin2 and e.pin3=f.pin3 and e.pin4=f.pin4 and e.pin5=f.pin5 and e.pin6=f.pin6 and e.pin7=f.pin7 and e.pin8=f.pin8  and   e.pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  e.pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  e.pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  e.pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  e.pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  e.pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  e.pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  e.pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  e.pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "'  and  e.edit_mut_no in (select mut_no from " + (string)Session["SchemaName"] + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0)) ", (string)Session["SchemaName"] + ".edit_holder_detail_kd", ref dbCommand);

                                    objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_form7_khata_kd_his", " ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, marked, topan_name, nave_area,  nave_assessment, nave_anne, nave_pai, khata_type, potkharaba,old_mut_no, edit_mut_no, edit_trans_no, edit_appname, edit_flag, edit_status", " f.ccode, f.numeric_pin, f.pin, f.pin1, f.pin2, f.pin3, f.pin4, f.pin5, f.pin6,f.pin7, f.pin8, f.khata_no, f.fname, f.mname, f.lname, f.usrno, f.total_area_h, f.assessment, f.anne, f.pai, f.mut_no, f.marked, f.topan_name, f.nave_area,  f.nave_assessment, f.nave_anne, f.nave_pai, f.khata_type, f.potkharaba,f.old_mut_no, f.edit_mut_no, f.edit_trans_no, f.edit_appname, f.edit_flag, f.edit_status", "e.ccode='" + Convert.ToString(Session["ccode"]) + "' and e.ccode=f.ccode and e.pin=f.pin and  e.pin1=f.pin1 and e.pin2=f.pin2 and e.pin3=f.pin3 and e.pin4=f.pin4 and e.pin5=f.pin5 and e.pin6=f.pin6 and e.pin7=f.pin7 and e.pin8=f.pin8  and e.pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  e.pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  e.pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  e.pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  e.pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  e.pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  e.pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  e.pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  e.pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "' and e.edit_mut_no in (select mut_no from " + (string)Session["SchemaName"] + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0 )", (string)Session["SchemaName"] + ".edit_mut_kd e," + (string)Session["SchemaName"] + ".edit_form7_khata_kd f", ref dbCommand);

                                    objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_holder_detail_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct khata_no from  " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct f.khata_no from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd e, " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd f where e.ccode='" + Convert.ToString(Session["ccode"]) + "' and e.ccode=f.ccode and e.pin=f.pin and  e.pin1=f.pin1 and e.pin2=f.pin2 and e.pin3=f.pin3 and e.pin4=f.pin4 and e.pin5=f.pin5 and e.pin6=f.pin6 and e.pin7=f.pin7 and e.pin8=f.pin8  and  e.pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  e.pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  e.pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  e.pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  e.pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  e.pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  e.pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  e.pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  e.pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "' and   e.edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0)))", Convert.ToString(Session["UserName"]), ref dbCommand);

                                    objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd", "(ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8) in( select distinct f.ccode, f.pin, f.pin1, f.pin2, f.pin3, f.pin4, f.pin5, f.pin6,f.pin7, f.pin8 from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd e, " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd f where  e.ccode='" + Convert.ToString(Session["ccode"]) + "' and e.ccode=f.ccode and e.pin=f.pin and  e.pin1=f.pin1 and e.pin2=f.pin2 and e.pin3=f.pin3 and e.pin4=f.pin4 and e.pin5=f.pin5 and e.pin6=f.pin6 and e.pin7=f.pin7 and e.pin8=f.pin8   and  e.pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  e.pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  e.pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  e.pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  e.pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  e.pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  e.pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  e.pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  e.pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "' and  e.edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0))", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                                        
                                    objclsCommFun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_holder_detail_kd_audit", "ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no in ( select distinct f.khata_no from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd e, " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd f where e.ccode='" + Convert.ToString(Session["ccode"]) + "' and e.ccode=f.ccode and e.pin=f.pin and  e.pin1=f.pin1 and e.pin2=f.pin2 and e.pin3=f.pin3 and e.pin4=f.pin4 and e.pin5=f.pin5 and e.pin6=f.pin6 and e.pin7=f.pin7 and e.pin8=f.pin8  and e.pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  e.pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  e.pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  e.pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  e.pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  e.pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  e.pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  e.pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  e.pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "'   and  e.edit_mut_no in (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0))", ref dbCommand);
                                   
                                    objclsCommFun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd_audit", "ccode='" + Convert.ToString(Session["ccode"]) + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct e.pin,e.pin1,e.pin2,e.pin3,e.pin4,e.pin5,e.pin6,e.pin7,e.pin8   from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd e, " + Convert.ToString(Session["SchemaName"]) + ".edit_form7_khata_kd f where e.ccode='" + Convert.ToString(Session["ccode"]) + "' and e.ccode=f.ccode and e.pin=f.pin and  e.pin1=f.pin1 and e.pin2=f.pin2 and e.pin3=f.pin3 and e.pin4=f.pin4 and e.pin5=f.pin5 and e.pin6=f.pin6 and e.pin7=f.pin7 and e.pin8=f.pin8  and e.pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  e.pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  e.pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  e.pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  e.pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  e.pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  e.pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  e.pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  e.pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "'   and  e.edit_mut_no in  (select mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister  where ccode ='" + Convert.ToString(Session["ccode"]) + "' and mut_type=115 and mut_status_code=0))", ref dbCommand); 
                                                               
                                    objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "' and  pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and  pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and  pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "'  and  pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "'  and  pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "'  and  pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "'  and  pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and  pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "' and mut_type=115", Convert.ToString(Session["UserName"]), ref dbCommand);

                                    objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_kd_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, lock_flag, approve_flag, report_status,correction_deal, mut_no, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, lock_flag, approve_flag, report_status,correction_deal, mut_no, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "'  and pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "' and pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "' and pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "' and pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "' and pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_kd", ref dbCommand);
                                    objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "'  and pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "' and pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "' and pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "' and pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "' and pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                    objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_deal_kd_rejected", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old,deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new,deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add,deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add,deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson,deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar, deal_text_itarferfar_old, deal_text_itarferfar_new, deal_text_code,deal_text_old, deal_text_new, report_status, areaunit_code, deal_text_areaunit_old,deal_text_areaunit_new, localname_code, deal_text_localname_old,deal_text_localname_new", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old,deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new,deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add,deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add,deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson,deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar, deal_text_itarferfar_old, deal_text_itarferfar_new, deal_text_code,deal_text_old, deal_text_new, report_status, areaunit_code, deal_text_areaunit_old,deal_text_areaunit_new, localname_code, deal_text_localname_old,deal_text_localname_new", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "'  and pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "' and pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "' and pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "' and pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "' and pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_deal_kd", ref dbCommand);
                                    objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_deal_kd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin"]) + "'  and pin1 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin1"]) + "' and pin2 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin2"]) + "' and pin3 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin3"]) + "' and pin4 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin4"]) + "' and pin5 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin5"]) + "' and pin6 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin6"]) + "' and pin7 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin7"]) + "'  and pin8 ='" + Convert.ToString(dssurveyf7khd.Tables[0].Rows[i]["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    
                                }
                            }



                            //objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_new_cdm_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,mut_no_old, mut_type_old,entry_co_sevarthid, lock_flag, lock_date, tal_sevarthid, decl_flag,decl_date, decl_tal_sevarthid, certify_flag, certify_date, certify_co_sevarthid,approve_flag_tah, approve_date, tah_sevarthid, report_status,       correction_deal, correction_deal_tal, correction_deal_co, attempt,dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,mut_no_old, mut_type_old,entry_co_sevarthid, lock_flag, lock_date, tal_sevarthid, decl_flag,decl_date, decl_tal_sevarthid, certify_flag, certify_date, certify_co_sevarthid,approve_flag_tah, approve_date, tah_sevarthid, report_status,       correction_deal, correction_deal_tal, correction_deal_co, attempt,dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_new_cdm", ref dbCommand);
                            //objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cdm", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            // 16-07-2025 
                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_new_cdm_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no,mut_type, mut_name,mut_no_old, mut_type_old, mut_name_old, entry_flag, entry_date,entry_co_sevarthid, lock_flag, lock_date, tal_sevarthid, decl_flag,decl_date, decl_tal_sevarthid, certify_flag, certify_date, certify_co_sevarthid,approve_flag_tah, approve_date, tah_sevarthid, report_status,correction_deal, correction_deal_tal, correction_deal_co, attempt, dis_tah_sevarthid,dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,mut_no_old, mut_type_old, mut_name_old, entry_flag, entry_date,entry_co_sevarthid, lock_flag, lock_date, tal_sevarthid, decl_flag,decl_date, decl_tal_sevarthid, certify_flag, certify_date, certify_co_sevarthid,approve_flag_tah, approve_date, tah_sevarthid, report_status,correction_deal, correction_deal_tal, correction_deal_co, attempt, dis_tah_sevarthid,dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_new_cdm", ref dbCommand);                            
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cdm", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_deal_new_rejected_cdm", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old,deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new, deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add,deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add,deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson,deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new, deal_text_code,deal_text_old, deal_text_new, report_status, areaunit_code, deal_text_areaunit_old,deal_text_areaunit_new, localname_code, deal_text_localname_old,deal_text_localname_new", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old,deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new,deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add,deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add,deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson,deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new, deal_text_code,deal_text_old, deal_text_new, report_status, areaunit_code, deal_text_areaunit_old,deal_text_areaunit_new, localname_code, deal_text_localname_old,deal_text_localname_new", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_deal_new_cdm", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_deal_new_cdm", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                             //13-02-2025
                            //objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_new_cd_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date,tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag,certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date,tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag,certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_new_cdm", ref dbCommand);
                            //objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_new_cd_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date,tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag,certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date,tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag,certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_new_cd", ref dbCommand);
                            //objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            // 16-07-2025
                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_new_cd_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date,tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag,certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, survey, edit_mut_no, edit_trans_no, edit_appname,confirm_flag, marked_flag, approve_flag, mut_no, mut_type, mut_name,entry_flag, entry_date, entry_co_sevarthid, lock_flag, lock_date,tal_sevarthid, decl_flag, decl_date, decl_tal_sevarthid, certify_flag,certify_date, certify_co_sevarthid, approve_flag_tah, approve_date, tah_sevarthid, report_status, correction_deal, correction_deal_tal, attempt, dis_tah_sevarthid, dis_approve_flag_tah, dis_approve_remark,dis_approve_date", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_new_cd", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_new_cd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".edit_mut_deal_new_rejected_cd", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old,deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new,deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add,deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add,deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson,deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new, deal_text_code,deal_text_old, deal_text_new, report_status, areaunit_code, deal_text_areaunit_old,deal_text_areaunit_new, localname_code, deal_text_localname_old,deal_text_localname_new", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,edit_mut_no, edit_trans_no, deal_code_area, deal_text_area_old,deal_text_area_new, deal_code_tenure, deal_text_tenure_old, deal_text_tenure_new,deal_code_owner, deal_text_owner_old, deal_text_owner_new, deal_code_orights_add,deal_text_orights_add_old, deal_text_orights_add_new, deal_code_orights_lesson,deal_text_orights_lesson_old, deal_text_orights_lesson_new, deal_code_kul_add,deal_text_kul_add_old, deal_text_kul_add_new, deal_code_kul_lesson,deal_text_kul_lesson_old, deal_text_kul_lesson_new, deal_code_itarferfar,deal_text_itarferfar_old, deal_text_itarferfar_new, deal_text_code,deal_text_old, deal_text_new, report_status, areaunit_code, deal_text_areaunit_old,deal_text_areaunit_new, localname_code, deal_text_localname_old,deal_text_localname_new", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".edit_mut_deal_new_cd", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".edit_mut_deal_new_cd", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                    
                            ////if (Convert.ToString(Session["mutation_no"]) != string.Empty && Convert.ToInt32(Session["mutation_no"]) != 0 && Convert.ToString(Session["allow"])  != string.Empty && Convert.ToString(Session["allow"]) == "YES")
                            ////{

                            ////    objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey_his", "ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey, oldpin, oldpin1, oldpin2, oldpin3,oldpin4, oldpin5, oldpin6, oldpin7, oldpin8, oldsurvey, oldtenure_code, oldtenure, oldunit_code, oldunit, oldculti_area, oldassessment, potkharaba, oldna_area_h, oldna_assessment, oldarea_type_code, oldarea_type, newtenure_code, newtenure, newunit_code, newunit, newculti_area, newassessment, newpotkharaba, newna_area_h, newna_assessment,newarea_type_code, newarea_type, mut_no, trans_no, close_decl,open_decl, talathi_sevarthid, talathi_remark, descripancy_status, save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6,newpin7, newpin8, newsurvey, oldpin, oldpin1, oldpin2, oldpin3,oldpin4, oldpin5, oldpin6, oldpin7, oldpin8, oldsurvey, oldtenure_code, oldtenure, oldunit_code, oldunit, oldculti_area, oldassessment, potkharaba, oldna_area_h, oldna_assessment, oldarea_type_code, oldarea_type, newtenure_code, newtenure, newunit_code, newunit,newculti_area, newassessment, newpotkharaba, newna_area_h, newna_assessment,newarea_type_code, newarea_type, mut_no, trans_no, close_decl,open_decl, talathi_sevarthid, talathi_remark, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no ='" + Convert.ToString(Session["mutation_no"]) + "'", (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", ref dbCommand);
                            ////    objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no ='" + Convert.ToString(Session["mutation_no"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            ////}
                            
                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_na_cancel_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h_old,bagayat_area_h_old, tari_area_h_old, varkas_area_h_old, itar_area_h_old,  total_area_h_old, net_culti_area_h_old, assessment_old, judi_old,  potkharaba_a_h_old, potkharaba_b_h_old, total_potkharaba_h_old, na_area_h_old, na_assessment_old, na_mut_no_old, marked_old, jirayat_area_h_new, bagayat_area_h_new, tari_area_h_new, varkas_area_h_new, itar_area_h_new, total_area_h_new, net_culti_area_h_new, assessment_new, judi_new, potkharaba_a_h_new, potkharaba_b_h_new, total_potkharaba_h_new,na_area_h_new, na_assessment_new, na_mut_no_new, marked_new,section, old_mut_no, new_mut_no, mut_no, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid, approval_flag, approve_date, tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h_old,bagayat_area_h_old, tari_area_h_old, varkas_area_h_old, itar_area_h_old,  total_area_h_old, net_culti_area_h_old, assessment_old, judi_old,  potkharaba_a_h_old, potkharaba_b_h_old, total_potkharaba_h_old, na_area_h_old, na_assessment_old, na_mut_no_old, marked_old, jirayat_area_h_new, bagayat_area_h_new, tari_area_h_new, varkas_area_h_new, itar_area_h_new, total_area_h_new, net_culti_area_h_new, assessment_new, judi_new, potkharaba_a_h_new, potkharaba_b_h_new, total_potkharaba_h_new,na_area_h_new, na_assessment_new, na_mut_no_new, marked_new,section, old_mut_no, new_mut_no, mut_no, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid, approval_flag, approve_date, tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_na_cancel", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_na_cancel", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_na_cancel_f7k_his", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name, usrno, marked, total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new, section, old_mut_no, new_mut_no, mut_no, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid, approval_flag, approve_date, tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name, usrno, marked, total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new, section, old_mut_no, new_mut_no, mut_no, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid, approval_flag, approve_date, tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_na_cancel_f7k", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_na_cancel_f7k", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_subtenurechange_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no,fname, mname, lname, topan_name, fullname, section, old_tenure_code, old_tenure_sub_code, old_tenure_sub_code1, new_tenure_code, new_tenure_sub_code,  new_tenure_sub_code1, old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name, old_mut_no, new_mut_no, mut_no, form1c_code, year, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,  tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no,fname, mname, lname, topan_name, fullname, section, old_tenure_code, old_tenure_sub_code, old_tenure_sub_code1, new_tenure_code, new_tenure_sub_code,  new_tenure_sub_code1, old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name, old_mut_no, new_mut_no, mut_no, form1c_code, year, talathi_sevarthid, descripancy_status,save_date, tahsildar_sevarthid, approval_flag, approve_date,  tahsildar_remark, circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_subtenurechange", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_subtenurechange", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                            objclsCommFun.funPopulateValue((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_form1c_change_his", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey, section, old_tenure_code, old_tenure_sub_code, old_tenure_sub_code1,new_tenure_code, new_tenure_sub_code, new_tenure_sub_code1, old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name, mut_no, form1c_code, year, code_no, discription, tenure_sub_name, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid, approval_flag, approve_date, tahsildar_remark,  circle_sevarthid, certify_date, circle_remark", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey, section, old_tenure_code, old_tenure_sub_code, old_tenure_sub_code1,new_tenure_code, new_tenure_sub_code, new_tenure_sub_code1, old_tenure_name, old_tenure_sub_name, old_tenure_sub1_name, new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name, mut_no, form1c_code, year, code_no, discription, tenure_sub_name, talathi_sevarthid, descripancy_status, save_date, tahsildar_sevarthid, approval_flag, approve_date, tahsildar_remark,  circle_sevarthid, certify_date, circle_remark", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", (string)Session["SchemaName"] + ".tbl_form1c_change", ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthIDImg((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_form1c_change", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin ='" + Convert.ToString(Session["pin"]) + "'  and pin1 ='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3 ='" + Convert.ToString(Session["pin3"]) + "' and pin4 ='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "'  and pin8 ='" + Convert.ToString(Session["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            
                            Session["mutation_no"] = string.Empty;
                            Session["allow"] = string.Empty;
                            dbTransaction.Commit();

                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांक पुन्हा कलम १५५ चा फेरफार घेण्यास उपलब्ध करण्यात आला आहे याची नोंद घ्यावी.');", true);
                            return;
                         }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            //string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                            // ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
                        }
                    }
                }

                connection.Close();

            }
        
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Response.Redirect("utility_pgVillageSelection.aspx", false);
    }
    protected void ddlVillage_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    public void bindsurve()
    {
        DataSet ds1 = new DataSet();
        //ds1 = objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7_khata", "distinct numeric_pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + ddlVillage.SelectedValue + "' and khata_no<>'500001' and marked<>'Y' and trim(fname)<>'हा ७/१२ रद्द झाला आहे' and (numeric_pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select numeric_pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7 where ccode ='" + ddlVillage.SelectedValue + "' and numeric_pin = '" + txtsurvey.Text + "')", "");
        // 19 Dec 2013
        ds1 = objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + txtsurvey.Text + "'", "");
    }
}