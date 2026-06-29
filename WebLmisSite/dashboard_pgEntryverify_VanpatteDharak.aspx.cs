//1. //1. 22/01/2016 select distinct pin to pin8 from mut_kharedi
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
using System.Data.Common;
using Npgsql;
using NpgsqlTypes;
using Microsoft.VisualBasic;
using System.Linq;
using System.Drawing;
using System.Net;
using System.Collections.Generic;
using System.Web.Caching;
using System.ComponentModel;
using System.Reflection;
 
using System.IO;
 
public partial class dashboard_pgEntryverify_VanpatteDharak : System.Web.UI.Page
{

    clsCommonFunction obj;
    clscommonfunedit objclscommonfunedit;
    clscommonfun clsfn;
    DataTable NewPurTable = new DataTable("tblVanpatte");
    string databasname = "";

    clsCommonFunction objclscommonfun;

    clsMutationLr objclsmut;

    DataTable tblTempvanpatte = new DataTable();

    clsvanapattevaras objvanpatte;
    protected void page_Init(object sender, EventArgs e)
    {

        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objvanpatte = new clsvanapattevaras((clsUser)Session["User"]);
        objclscommonfun = new clsCommonFunction((clsUser)Session["User"]);
        // objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objclsmut = new clsMutationLr((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
        clsfn = new clscommonfun((clsUser)Session["User"]);
    }

    protected void btn_view712_click(object sender, EventArgs e)
    {

        //try
        //{

        //    if (RadioButtonList1.SelectedItem.Value == "1")
        //    {
        //        Session["date_12_view"] = "";
        //    }
        //    else
        //    {
        //        string date = System.DateTime.Today.Year.ToString();
        //        Session["date_12_view"] = date;
        //    }


        //    Session["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
        //    Session["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
        //    Session["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
        //    Session["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
        //    Session["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
        //    Session["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
        //    Session["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
        //    Session["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
        //    Session["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;

        //    txtsurvey.Text = (string)Session["pin"];
        //    txtpin1.Text = (string)Session["pin1"];
        //    txtpin2.Text = (string)Session["pin2"];
        //    txtpin3.Text = (string)Session["pin3"];
        //    txtpin4.Text = (string)Session["pin4"];
        //    txtpin5.Text = (string)Session["pin6"];
        //    txtpin7.Text = (string)Session["pin7"];
        //    txtpin8.Text = (string)Session["pin8"];



        //    Session["ccode"] = ddlVillage.SelectedValue;
        //    Session["ccode"] = ddlVillage.SelectedValue;
        //    Session["vname"] = ddlVillage.SelectedItem.Text;
        //    Session["ccode"] = ddlVillage.SelectedValue;
        //    Session["CircleClick"] = "";
        //    // Session["DataBaseName"] = (string)Session["DatabaseName"];
        //    //Session["SchemaName"] = (string)Session["SchemaName"];
        //    Session["reportType"] = "HTML";
        //    // Application["view"] = "2";

        //    int khata = objclscommonfunedit.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "count(*)", "khata_no like '%TKN%' and pin='" + txtsurvey.Text + "'  and  pin1='" + txtpin1.Text + "' and  pin2='" + txtpin2.Text + "' and  pin3='" + txtpin3.Text + "' and  pin4='" + txtpin4.Text + "' and  pin5='" + txtpin5.Text + "' and  pin6='" + txtpin6.Text + "' and  pin7='" + txtpin7.Text + "' and  pin8='" + txtpin8.Text + "' and ccode='" + Session["ccode"] + "'", "");

        //    if (khata == 0)
        //    {
        //        lblMsg.Visible = false;
        //        lblMsg.Text = "";


        //        //Response.Write("<script language='javascript'>window.open('Show712_1.aspx'); </Script>");
        //        ClientScript.RegisterStartupScript(this.GetType(), "७/१२ पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_PgHtml712.aspx"));
        //    }
        //    else
        //    {
        //        lblMsg.Visible = true;
        //        lblMsg.Text = "या सर्व्हे क्रमांकावर TKN खाता क्रमांक आहे. TKN दुरुस्ती करण्यासाठी ODC आज्ञावली मध्ये अहवाल १५ ची दुरुस्ती करावी.";
        //        string popupScript122 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर TKN खाता क्रमांक आहे. TKN दुरुस्ती करण्यासाठी ODC आज्ञावली मध्ये अहवाल १५ ची दुरुस्ती करावी.');</script>";
        //        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript122);


        //    }



        //    //   int khata = objclscommonfunedit.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "count(*)", "khata_no like '%TKN%' and pin='" + txtsurvey.Text + "'  and  pin1='" + txtpin1.Text + "' and  pin2='" + txtpin2.Text + "' and  pin3='" + txtpin3.Text + "' and  pin4='" + txtpin4.Text + "' and  pin5='" + txtpin5.Text + "' and  pin6='" + txtpin6.Text + "' and  pin7='" + txtpin7.Text + "' and  pin8='" + txtpin8.Text + "' ccode='" + ddlVillage.SelectedValue + "'", "");





        //}
        //catch (Exception ex)
        //{
        //    ExceptionHandling excpt = new ExceptionHandling(); string error = "";
        //    if (Session["UserName"] != null)
        //        error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
        //    else
        //        error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
        //    string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //}
    
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {

           // clsfn.funSetDropDownList((string)Session["DatabaseName"], ref ddlVillage, (string)Session["SchemaName"] + ".m_village_census", " ccode,village_name ", "district_code='" + (string)Session["DatabaseName"] + "'", " village_name ");

            clsfn.funSetDropDownList((string)Session["DatabaseName"], ref ddlVillage, (string)Session["SchemaName"] + ".m_village_census as a," + (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications as b ", " distinct a.ccode,a.village_name ", " a.ccode=b.ccode and b.sdoflag='' and district_code='" + (string)Session["DatabaseName"] + "'", " village_name ");

            Label1.ForeColor = System.Drawing.Color.Blue;
          //
           // bindgrid(); 
        }


       
       // Label1.Text = "वन पट्टेधारक वारस नोंद दस्तावेज बघणे  मंजुरी देणे ";
        Label1.ForeColor = Color.Magenta;
        Label1.Text = "वनपट्टे धारकाचे वनपट्टा दस्तावेज हस्तलिखित वनपट्टा प्रमाणपत्र तपासून मंजुरी देणे";
        lblmsg.Text = "  ";
         Label1.Visible = true;
    }

    public void ddltaluka_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnrejectapplication.Visible = false;
        btnsanctionapplication.Visible = false;
        DataTable dt = new DataTable();
       // btnviewapprovedapplication.Visible = true;
        vanpatte_applications.DataSource = dt;
        vanpatte_applications.DataBind();
        grid_approved.Visible = false;
        grid_approved.DataSource = dt;
        grid_approved.DataBind();
        grdVanpattedhark_nond.DataSource = dt;
        grdVanpattedhark_nond.DataBind();

        if (ddlVillage.SelectedIndex != 0)
        {
            Session["ccode"] = ddlVillage.SelectedValue.Trim();
            //  this.bindservey(1);
            bindapplicationgrid( (String)Session["ccode"], "");
            radio_rejected.Checked = true;
            rad_rejected.Checked = false;
            radio_approved.Checked = false;
        }
    }
    protected void aaplnno_CheckedChanged(object semder, EventArgs e)
    {
        try
        {
            int rno = 0;



            foreach (GridViewRow row1 in vanpatte_applications.Rows)
            {
                CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chkappln_no");
                if (ChkBoxRows.Checked == true)
                {
                    ViewState["rowIndex"] = rno;
                    ChkBoxRows.Checked = true;
                    // DataRow drpins = dt_survey_list.NewRow();
                    String Application_no = ((Label)vanpatte_applications.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("txtNewapplidappln")).Text;

                    String c_code = ((Label)vanpatte_applications.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblNewccode")).Text;
                    bindgrid(Application_no);
                    Session["Vanpatte_appid"] = Application_no;
                    Session["ccode"] = c_code;

                    chkdocview.Checked = false;
                    chkdocview.Visible = false;
                    btnrejectapplication.Visible = false;
                    btnsanctionapplication.Visible = false;
                    btnviewdoc.Visible = false;
                    lblDocuments.Visible = false;
                    fileupload.Visible = false;
                    fileupload.Enabled = true;
                    btnupload_file.Visible = false;
                    btnupload_file.Enabled = true;
                }
                rno++;
            }

        }
        catch (Exception ex)
        { 
        
        
        }

    }
    protected void vanpatte_applications_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {


            //foreach (GridViewRow row1 in vanpatte_applications.Rows)
            //{

            //    CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chkwaras_no");
            //    if (ChkBoxRows.Checked == true)
            //    {


            //    }
            //}
            //Session["pin"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblpin")).Text;
            //Session["pin1"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblNewpin1")).Text;
        }
        catch (Exception ex)
        { 
        
        }


    }


    protected void vanpatte_applications_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            vanpatte_applications.PageIndex = e.NewPageIndex;
            bindapplicationgrid(  (String)Session["ccode"], "");
        
        }
        catch (Exception ex)
        { }
        
    }
    protected void grdVanpattedhark_nond_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            Session["pin"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblpin")).Text;
            Session["pin1"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblNewpin1")).Text;
            Session["pin2"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblNewpin2")).Text;
            Session["pin3"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblNewpin3")).Text;
            Session["pin4"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblnewpin4")).Text;
            Session["pin5"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblnewpin5")).Text;
            Session["pin6"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblnewpin6")).Text;
            Session["pin7"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblnewpin7")).Text;
            Session["pin8"] = ((Label)grdVanpattedhark_nond.Rows[e.NewSelectedIndex].FindControl("lblnewpin8")).Text;

            String ccode = ((Label)grdVanpattedhark_nond.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lblNewccode")).Text;
            String Villgenm = ((Label)grdVanpattedhark_nond.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("txtNewvillage_name")).Text;
            Session["ccode"] = ccode;
            Session["vname"] = Villgenm;
        
            Session["CircleClick"] = "";
            // Session["DataBaseName"] = (string)Session["DatabaseName"];
            //Session["SchemaName"] = (string)Session["SchemaName"];
            Session["reportType"] = "HTML";
            // Application["view"] = "2";

            int khata = objclscommonfunedit.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "count(*)", "khata_no like '%TKN%' and pin='" + Convert.ToString(Session["pin"]) + "'  and  pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and  pin4='" + Convert.ToString(Session["pin4"]) + "' and  pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and  pin7='" + Convert.ToString(Session["pin7"]) + "' and  pin8='" + Convert.ToString(Session["pin8"]) + "' and ccode='" + Session["ccode"] + "'", "");

            if (khata == 0)
            {
               // lblMsg.Visible = false;
               // lblMsg.Text = "";


                //Response.Write("<script language='javascript'>window.open('Show712_1.aspx'); </Script>");
                ClientScript.RegisterStartupScript(this.GetType(), "७/१२ पाहणे", String.Format("<script>window.open('{0}');</script>", "repo_PgHtml712.aspx"));
            }
            else
            {
                //lblmsg.Visible = true;
                //lblmsg.Text = "या सर्व्हे क्रमांकावर TKN खाता क्रमांक आहे. TKN दुरुस्ती करण्यासाठी ODC आज्ञावली मध्ये अहवाल १५ ची दुरुस्ती करावी.";
                //string popupScript122 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर TKN खाता क्रमांक आहे. TKN दुरुस्ती करण्यासाठी ODC आज्ञावली मध्ये अहवाल १५ ची दुरुस्ती करावी.');</script>";
                //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript122);


            }



            //   int khata = objclscommonfunedit.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "count(*)", "khata_no like '%TKN%' and pin='" + txtsurvey.Text + "'  and  pin1='" + txtpin1.Text + "' and  pin2='" + txtpin2.Text + "' and  pin3='" + txtpin3.Text + "' and  pin4='" + txtpin4.Text + "' and  pin5='" + txtpin5.Text + "' and  pin6='" + txtpin6.Text + "' and  pin7='" + txtpin7.Text + "' and  pin8='" + txtpin8.Text + "' ccode='" + ddlVillage.SelectedValue + "'", "");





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


    protected void grdVanpattedhark_nond_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {



        try
        {
            grdVanpattedhark_nond.PageIndex = e.NewPageIndex;
           // bindgrid(); 
        }
        catch (Exception ex)
        { }

    }

    protected void chkdocview_checkedchanged(object semder, EventArgs e)
    {

        if (chkdocview.Checked)
        {
            String condtn = "ccode='" + Convert.ToString(Session["ccode"]) + "' and application_date < (select application_date from " + Convert.ToString(Session["SchemaName"]) + ".tbl_vanpattedharak_applications where application_id='" + Convert.ToString(Session["Vanpatte_appid"]) + "')  and sdoflag ='' ";
            int PendingCount = clsfn.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_vanpattedharak_applications ", " Count(*) as pendancy  ", condtn, "pendancy");
            //funReturnSingleValueInt(string databaseName, string TableName, string ColValue, string Condition, string Orderby)

            if (PendingCount != 0)
            {
                lblmsg.ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = "सदर गावामध्ये या वनपट्टेधारक अर्जापूर्वी दाखल झालेल्या वनपट्टेधारक अर्जावर काम करणे प्रलंबित आहे...";
                lblmsg.Visible = true;
                chkdocview.Checked = false;
                return;
            }

            btnrejectapplication.Enabled = true;
            btnsanctionapplication.Enabled = true;
        }
        else
        {
            btnrejectapplication.Enabled = false;
            btnsanctionapplication.Enabled = false;
        }
        


    }
    protected void itembtnsanctionapplicationclick(object sender, EventArgs e)
    {
        if (Session["Vanpatte_appid"] != null && Session["Vanpatte_appid"] != "")
        {




            String condtn = "ccode='" + Convert.ToString(Session["ccode"]) + "' and application_date < (select application_date from " + Convert.ToString(Session["SchemaName"]) + ".tbl_vanpattedharak_applications where application_id='" + Convert.ToString(Session["Vanpatte_appid"]) + "')  and sdoflag ='' ";
            int PendingCount = clsfn.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_vanpattedharak_applications ", " Count(*) as pendancy  ", condtn, "pendancy");
            //funReturnSingleValueInt(string databaseName, string TableName, string ColValue, string Condition, string Orderby)

            if (PendingCount != 0)
            {
                lblmsg.ForeColor = System.Drawing.Color.Red;
                lblmsg.Text = "सदर गावामध्ये या  पूर्वी दाखल झालेल्या वनपट्टेधारक अर्जावर काम करणे प्रलंबित आहे...";
                lblmsg.Visible = true;
                return;
            }




            int rno = 0;
            String approved = "";
            int rowcount = vanpatte_applications.Rows.Count;

            while (rowcount > 0)
            {
                if (((CheckBox)vanpatte_applications.Rows[rno].FindControl("chkappln_no")).Checked)
                {
                    approved = ((Label)vanpatte_applications.Rows[rno].FindControl("Item_lblsdoflag")).Text;
                    if (approved == "Approved" || approved.Contains("Approved"))
                    {

                        lblmsg.Text = "सदर अर्ज क्र. यापूर्वीच मंजूर केलेला आहे कृपया वेगळा अर्ज क्र निवडा ";
                        lblmsg.ForeColor = System.Drawing.Color.Red;
                        lblmsg.Visible = true;
                        return;

                    }
                }
                rno++;
                rowcount--;
            }


            try 
            {
                 
                string vanpatte = (string)Session["Vanpatte_appid"];
                //int k = objvanpatte.setvanpatteapplicationFlag((string)Session["DatabaseName"], (string)Session["SchemaName"], (string)Session["ccode"], "A#  ", vanpatte);

                string k = objvanpatte.setvanpatteapplicationFlag((string)Session["DatabaseName"], (string)Session["SchemaName"], "sdoflag='A',sdoflagdate=now() , approved_by='" + Convert.ToString(Session["UserName"]) + "',remark='दस्तावेज प्रमाणे अर्ज म्हणून मंजूर ' ", "tbl_vanpattedharak_applications", "application_id='" + vanpatte + "' and ccode='" + (string)Session["ccode"] + "'");
                k = objvanpatte.setvanpatteapplicationFlag((string)Session["DatabaseName"], (string)Session["SchemaName"], "sdoflag='A',sdoflagdate=now() , approved_by='" + Convert.ToString(Session["UserName"]) + "' ", "oright_forestlease_holder", "application_id='" + vanpatte + "' and ccode='" + (string)Session["ccode"] + "'");
             
                
                if (k != "False" || k != null)
                {
                    lblmsg.ForeColor = System.Drawing.Color.Green;
                    lblmsg.Text = "Record Updated Successfully.....!";
                    bindapplicationgrid(  (String)Session["ccode"], "");
                    lblmsg.Visible = true;
                    Session["Vanpatte_appid"] = null;
                    grdVanpattedhark_nond.DataSource = null;
                    grdVanpattedhark_nond.DataBind();
                    btnrejectapplication.Enabled = false;
                    btnsanctionapplication.Visible = false;
                    chkdocview.Visible = false;
                    chkdocview.Checked = false;
                    btnviewdoc.Visible = false;
                    lblDocuments.Visible = false;
                    fileupload.Visible = false;
                    fileupload.Enabled = true;
                    btnupload_file.Visible = false;
                    btnupload_file.Enabled = true;
                    
                }
            }
            catch(Exception  ex)
            {}
           

        }
        else
         {
             lblmsg.ForeColor = System.Drawing.Color.Red;
             lblmsg.Text = "कृपया अर्ज क्रमांक निवडा...";
             lblmsg.Visible = true;
        }




    }
      //  bindapplicationgrid();


    protected void btnsavereject_click(object sender, EventArgs e)
    {
        //if (txtrejectnote.Text == "")
        //{

        //    lblmsg.Text = "कृपया अर्ज नामंजूर करण्यासाठी तपशील नोंदवा ";
        //    txtrejectnote.Focus();
        //    return;
        //}

        if (Session["Vanpatte_appid"] != null && Session["Vanpatte_appid"] != "")
        {

            try
            {

                string vanpatte = (string)Session["Vanpatte_appid"];

              //  int k = objvanpatte.setvanpatteapplicationFlag((string)Session["DatabaseName"], (string)Session["SchemaName"], (string)Session["ccode"], "R#" + txtrejectnote.Text, vanpatte);

                string k = objvanpatte.setvanpatteapplicationFlag((string)Session["DatabaseName"], (string)Session["SchemaName"], "sdoflag='R',sdoflagdate=now() , approved_by='" + Convert.ToString(Session["UserName"]) + "', remark='दस्तावेज प्रमाणे अर्ज नाही म्हणून नामंजूर'", "tbl_vanpattedharak_applications", "application_id='" + vanpatte + "' and ccode='" + (string)Session["ccode"] + "'");
                
                k = objvanpatte.setvanpatteapplicationFlag((string)Session["DatabaseName"], (string)Session["SchemaName"], "sdoflag='R',sdoflagdate=now() , approved_by='" + Convert.ToString(Session["UserName"]) + "' ", "oright_forestlease_holder", "application_id='" + vanpatte + "' and ccode='" + (string)Session["ccode"] + "'");
                if (k != "False" || k != null)
                {
                    lblmsg.ForeColor = System.Drawing.Color.Green;
                    lblmsg.Text = "Record Updated Successfully.....!";
                    bindapplicationgrid((String)Session["ccode"], "");

                    Session["Vanpatte_appid"] = null;
                    grdVanpattedhark_nond.DataSource = null;
                    grdVanpattedhark_nond.DataBind();
                    btnrejectapplication.Enabled = false;
                    btnsanctionapplication.Visible = false;
                    chkdocview.Visible = false;
                    btnviewdoc.Visible = false;

                    lblDocuments.Visible = false;
                    fileupload.Visible = false;
                    fileupload.Enabled = true;
                    btnupload_file.Visible = false;
                    btnupload_file.Enabled = true;
                  //  btnsavereject.Visible=false;
                  //  lblrejectappln.Visible=false;
                   // txtrejectnote.Visible=false;
                }
            }
            catch (Exception ex)
            { }


        }
        else
        {
            lblmsg.ForeColor = System.Drawing.Color.Red;
            lblmsg.Text = "कृपया अर्ज क्रमांक निवडा...";
        }

    }
     protected void btnrejectapplication_click(object sender, EventArgs e)
    {



        //btnsavereject.Visible = true;
        //lblrejectappln.Visible = true;
        //txtrejectnote.Visible = true;
        //txtrejectnote.Focus();   


    }

    protected void btnsanctionapplication_click(object sender, EventArgs e)
    { 
    
    }
  protected void  itembtnviewdoc_click(object sender,EventArgs e)
   {
       int rno = 0;

       //int rowcount = grdVanpattedhark_nond.Rows.Count;
       //String filenaame = "";
       //string str = "";
       //while (rowcount > 0)
       //{
       //    if (((CheckBox)grdVanpattedhark_nond.Rows[rno].FindControl("chksurvey_no")).Checked)
       //    {
       //        str = "checked";
       //      filenaame=  ((Label)grdVanpattedhark_nond.Rows[rno].FindControl("lblfilenm")).Text;
       //    }
       //    rno++;
       //    rowcount--;
       //}

       String filenaame = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles_vanpattedharak", "  file_name ", " ccode='" + Session["ccode"] + "' and application_id='" + Convert.ToString(Session["Vanpatte_appid"]) + "'", "");
        
       Session["docpath"] = CreateDirectory() + filenaame;

      

       ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));

   }
    protected void chksurvey_no_CheckedChanged(object sender, EventArgs e)
    {

        int rno = 0;
        foreach (GridViewRow row1 in grdVanpattedhark_nond.Rows)
        {
            CheckBox ChkBoxRows = (CheckBox)row1.FindControl("chksurvey_no");
            if (ChkBoxRows.Checked == true)
            {
                ViewState["rowIndex"] = rno;
                                
                   LinkButton lnkbtn = ((LinkButton)grdVanpattedhark_nond.Rows[Convert.ToInt32(ViewState["rowIndex"])].FindControl("lnkselect"));
                   lnkbtn.Enabled = true;
                      
                   chkdocview.Visible = true;
                   btnviewdoc.Visible = true;
                   btnviewdoc.Enabled = true;
                   btnrejectapplication.Visible = true;
                   btnsanctionapplication.Visible = true;
                   btnrejectapplication.Enabled = false;
                   btnsanctionapplication.Enabled = false;
                   lblDocuments.Visible = true;
                   fileupload.Visible = true;
                   btnupload_file.Visible = true;
                   lblDocuments.Visible = true;
                   fileupload.Visible = true;
                   fileupload.Enabled = true;
                   btnupload_file.Visible = true;
                   btnupload_file.Enabled = true;




            }
            rno++;
        }
    }

    protected void btnviewapprovedapplication_click(object sender, EventArgs e)
    {
        //if (btnviewapprovedapplication.Text == "मंजूर झालेले अर्ज पहा")
        //{
           

          //  btnviewapprovedapplication.Text = "";

        //}
        //else 
        //{
        //    vanpatte_applications.Visible = false;
        //    grid_approved.Visible = false;
        //    bindapplicationgrid( (String)Session["ccode"], "");

        //}
        
    
    }

    protected void radio_arj_checkchanged(object sender, EventArgs e)
    {
        
            //vanpatte_applications.Visible = false;
            //grid_approved.Visible = false;
            //bindapplicationgrid((String)Session["ccode"], "");
        if (ddlVillage.SelectedIndex == 0)
        {
            lblmsg.Enabled = true;
            lblmsg.Visible = true;
            lblmsg.ForeColor = System.Drawing.Color.Red;
            lblmsg.Text = "कृपया गाव निवडा.......";
            ddlVillage.Focus();
            return;
        }

        if (radio_rejected.Checked)
        {
            Session["ccode"] = ddlVillage.SelectedValue.Trim();
            //  this.bindservey(1);
            bindapplicationgrid(ddlVillage.SelectedValue.Trim(), "");
            grid_approved.Visible = false;
            vanpatte_applications.Visible = true;
        }
        else if (radio_approved.Checked)
        {
            vanpatte_applications.Visible = false;
            grid_approved.Visible = false;
            bindapprovedapplicationgrid(ddlVillage.SelectedValue.Trim(), "A");
            grid_approved.Visible = true;
            vanpatte_applications.Visible = false;
        }
        else if (rad_rejected.Checked)
        {
            vanpatte_applications.Visible = false;
            grid_approved.Visible = false;
            bindapprovedapplicationgrid(ddlVillage.SelectedValue.Trim(), "R");
            grid_approved.Visible = true;
            vanpatte_applications.Visible = false;
        }



        grdVanpattedhark_nond.DataSource = null;
        grdVanpattedhark_nond.DataBind();
       


    }

    public void bindapprovedapplicationgrid(string ccode, string sdoflag)
    {
        DataSet ds1 = new DataSet();

        string cols = " distinct application_id,approved_by,application_date,sdoflagdate,sevarthid,a.ccode,b.village_name, CASE sdoflag WHEN 'A' THEN 'Approved'  WHEN 'R' THEN 'Rejected'  WHEN '' THEN 'Pending' END SDO_flag ,CASE sdoflag WHEN 'R' THEN remark  ELSE 'Approved'  END remark";
        string tablenm = (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications as a left join " + (string)Session["SchemaName"] + ".m_village_census b on a.ccode=b.ccode";

        // objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grdVanpattedhark_nond, (string)Session["SchemaName"] + ".Oright_forestlease_holder", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8","", " ");
        objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grid_approved, tablenm, cols, "a.ccode='" + ccode + "' and sdoflag='" + sdoflag + "'", "");
        //  ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "", "");

        // grd.Visible = true;
        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
        {
            // lblMsg.Visible = true;
            // lblMsg.Text = "सर्व्हे क्रमांक उपलब्ध नाही.";
        }
        //if (sdoflag == "")
        //{
        //    btnviewapprovedapplication.Text = "मंजूर झालेले अर्ज पहा";
        //    btnviewapprovedapplication.Visible = true;
        //}
        //else
        //{
        //    grid_approved.Visible = true;
        //    btnviewapprovedapplication.Text = "प्रलंबित अर्ज";
        //}
    }
    public void bindapplicationgrid( string ccode, string sdoflag)
    {
        DataSet ds1 = new DataSet();

        string cols = " distinct application_id,application_date,sdoflagdate,sevarthid,a.ccode,b.village_name, CASE sdoflag WHEN 'A' THEN 'Approved'  WHEN 'R' THEN 'Rejected'  WHEN '' THEN 'Pending' END SDO_flag ";
        string tablenm = (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications as a left join " + (string)Session["SchemaName"] + ".m_village_census b on a.ccode=b.ccode";

        // objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grdVanpattedhark_nond, (string)Session["SchemaName"] + ".Oright_forestlease_holder", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8","", " ");
        objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref vanpatte_applications, tablenm, cols, "a.ccode='" + ccode + "' and sdoflag='" + sdoflag + "'", "");
        //  ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "", "");

        // grd.Visible = true;
        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
        {
            // lblMsg.Visible = true;
            // lblMsg.Text = "सर्व्हे क्रमांक उपलब्ध नाही.";
        }
        vanpatte_applications.Visible = true;
        if (sdoflag == "")
        {
           // btnviewapprovedapplication.Text = "मंजूर झालेले अर्ज पहा";
          //  btnviewapprovedapplication.Visible = true;
        
        }
    }
    public void bindgrid(string lblapplidappln)
    {
          DataSet ds1 = new DataSet();

          string cols = " distinct COALESCE(waras_fname, '') ||' '|| COALESCE(waras_mname, '') ||' '|| COALESCE(waras_lname, '') as fullname, a.ccode,Mut_type,Conc_survey_no,mutation_no,oldmutation_no,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenantname,waras_fname,waras_mname,waras_lname,waras_topanname,b.other_rights_name as Mut_type_name, c.village_name as village_name ";
          string tablenm = (string)Session["SchemaName"] + ".Oright_forestlease_holder as a left join " + (string)Session["SchemaName"] + ".m_other_rights as b on b.other_rights_code= a.mut_type    left join " + (string)Session["SchemaName"] + ".m_village_census as c on a.ccode=c.ccode   ";

       // objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grdVanpattedhark_nond, (string)Session["SchemaName"] + ".Oright_forestlease_holder", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8","", " ");
        objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grdVanpattedhark_nond, tablenm, cols, " a.application_id='" + lblapplidappln + "'", " mutation_no");
      //  ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "", "");
        grdVanpattedhark_nond.Visible = true;
        grdVanpattedhark_nond.Enabled = true;
       // grd.Visible = true;
        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
        {
            // lblMsg.Visible = true;
            // lblMsg.Text = "सर्व्हे क्रमांक उपलब्ध नाही.";
        }
    }
    public string CreateDirectory()
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;
         
        //startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Vanapatte_dharak Case Files\\" + Convert.ToString(Session["Mut_no_Vanpatte"]) + "\\";

       // startPath = drive + @"Vanpattedharak\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Vanapatte_dharak Case Files\\" + Convert.ToString(Session["Vanpatte_appid"]) + "\\";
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



    protected void btnupload_file_Click(object sender, EventArgs e)
    {
      
        
        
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






                               if (fileupload.HasFile)  //fileupload control contains a file  
                               {
                                   try
                                   {

                                       string application_code = Session["Vanpatte_appid"].ToString();

                                       // Session["Vanpatte_appid"] = application_code;

                                       if (fileupload.FileName.Split('.')[1].ToUpper() == "PNG" || fileupload.FileName.Split('.')[1].ToUpper() == "JPEG" || fileupload.FileName.Split('.')[1].ToUpper() == "PDF" || fileupload.FileName.Split('.')[1].ToUpper() == "JPG")
                                       {
                                           //if (!IsFIleExist(CreateDirectory() + fileupload.FileName))
                                           if (!IsFIleExist(CreateDirectory() + Convert.ToString(application_code) + "_SDO." + fileupload.FileName.Split('.')[1]))
                                           {




                                               if (Math.Round(Convert.ToDecimal(fileupload.PostedFile.ContentLength / 1024), 0) <= 300)
                                               {
                                                   fileupload.SaveAs(CreateDirectory() + Convert.ToString(application_code) + "." + fileupload.FileName.Split('.')[1]);          // file path where you want to upload  
                                                   // lblmessage.ForeColor = System.Drawing.Color.Green;
                                                   objclscommonfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles_vanpattedharak", "dist_code, taluka_code, ccode, application_id, file_name, timestatus,sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(application_code) + ",'" + Convert.ToString(application_code) + "_SDO." + fileupload.FileName.Split('.')[1] + "',now(),'" + Convert.ToString(Session["UserName"]) + "'", ref dbCmd4);
                                                   lblmsg.Text = "File Uploaded Sucessfully !! ";// +Math.Round(Convert.ToDecimal(fileupload.PostedFile.ContentLength / 1024), 0).ToString() + " kb";     // get the size of the uploaded file  
                                                   lblmsg.Visible = true;
                                                   fileupload.Enabled = false;
                                                   btnupload_file.Enabled = false;
                                                   //btnsanctionapplication.Enabled = true;
                                                   btnsanctionapplication.Visible = true;
                                                   chkdocview.Visible = true;
                                                   chkdocview.Enabled = true;
                                                   // bindgrid();
                                               }
                                               else
                                               {
                                                   lblmsg.ForeColor = System.Drawing.Color.Red;
                                                   lblmsg.Text = "File size should be less than 300KB";
                                                   lblmsg.Visible = true;
                                                   dbCmd4.Transaction.Rollback();
                                                   return;

                                                   // btnsave.Visible = false;
                                               }

                                           }
                                           else
                                           {
                                               lblmsg.ForeColor = System.Drawing.Color.Red;
                                               lblmsg.Text = "File already exist.";
                                               lblmsg.Visible = true;
                                               dbCmd4.Transaction.Rollback();
                                               return;
                                               //btnsave.Visible = false;
                                           }
                                       }
                                       else
                                       {
                                           lblmsg.ForeColor = System.Drawing.Color.Red;
                                           lblmsg.Text = "Upload only supports png,jpeg,jpg and pdf files";
                                           lblmsg.Visible = true;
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
                                       lblmsg.ForeColor = System.Drawing.Color.Red;
                                       lblmsg.Text = "File Not Uploaded!!" + ex.Message.ToString();
                                       lblmsg.Visible = true;
                                       dbCmd4.Transaction.Rollback();
                                       return;
                                       // btnsave.Visible = false;
                                   }
                               }
                               else
                               {
                                   lblmsg.ForeColor = System.Drawing.Color.Red;
                                   lblmsg.Text = "Please Select File and Upload Again";
                                   lblmsg.Visible = true;
                                   dbCmd4.Transaction.Rollback();
                                   return;
                                   //  btnsave.Visible = false;
                               }
                           }
                       }
                       catch (Exception ex)
                       {
                           lblmsg.ForeColor = System.Drawing.Color.Red;
                           lblmsg.Text = "File Not Uploaded!!" + ex.Message.ToString();
                           lblmsg.Visible = true;
                         //  dbCmd4.Transaction.Rollback();
                           return;
                           // btnsave.Visible = false;
                       }
                   }
                     
               }
           }
           catch (Exception ex)
           { 
           }
        

    }
}