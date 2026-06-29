// Starts source code documentation on : 26/05/2020 by Archana
// Summary : For correcting mutation numbers in front of records of survey  numbers in 7 sections like owner, other right and history mutation numbers a mutation devloped as कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती with mutation type 103.
// This form is used to do CIR entry for correction of mutation numbers in all 3 sections (i.e owner, other right and history mutation numbers)
// For owner section : Corrections in front of khatedars name are identified with Section value as 1. 
// For correction of mutation number in owner section , the keyfields used are ccode, survey number(pin,pin1,..,pin8),khata number, fname,mname,lname,topan_name etc.
// For other right section : Corrections in front of information in other right section are identified with Section value as 2. 
// for corrections of mutation number in other right section, the keyfields used are ccode, survey number(pin,pin1,..,pin8),mutation number etc
// For history mutation numbers section : 
//  Here, there are to options as 1. Deleting mutation numbers from history mutation numbers 
//                                2. Adding mutation numbers in history mutation numbers 
// for corrections of mutation number in history mutation numbers section, the keyfields used are ccode, survey number(pin,pin1,..,pin8),mutation number etc
// Section = 3 for adding new history mut-no and Section=4 for removing history mut-no.
// table used tbl_mutno_change
// workflow : Its survey number wise. first user have to select survey number. after selection of survey number user can select section in which  they have to do work of mutation number change.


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

public partial class pgFerfarNoChange : System.Web.UI.Page
{
    // Objects of classlibrary are declared.
    clscommonfun con ;
    clsCommonFunction obj ;

    // Start on 26/05/2020
    // This is page_Init event of form. 
    protected void page_Init(object sender, EventArgs e)
    {
        // All the information can used earlier kept in  catche insted of retriving from databbase are define.
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        // For logged in user, as per the desiganation the declared class libarary objects are instantiated here.
         con = new clscommonfun((clsUser)Session["User"]);
         obj = new clsCommonFunction((clsUser)Session["User"]);

    }
    // End on 26/05/2020
    // End of page_Init event of form


    // Start on 26/05/2020
    // This is the page load event of form
    protected void Page_Load(object sender, EventArgs e)
    {
        // Try catch block :
        // Here note that Exception occurs in try block and handled in catch block:
        // If a statement in try block raised an exception, then the rest of the try block doesn't execute and controle goes in catch block.
        try
        {   // Checked whether the form is postback or not.
           
            if (!Page.IsPostBack)
            {
                // If page is render for the first time then title of the form is set in cache as आदेशाने फेरफार क्रमांक बदलणे.
                Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने फेरफार क्रमांक बदलणे";

                // Retrived the imaganary mutation number information of selected village  by fetching value of field imaginary_mut_no_check of m_village_census_check table and set the imaganary mutation numbers in session varible Session["imaginary_mutno"].
                string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

                // Checked whether the value of imaginary_mut_no_flag is boolean true and if so assigned imaganary muataion numbers value as 100000 in session varible Session["imaginary_mutno"].
                if (Convert.ToBoolean(imaginary_mut_no_flag))
                {
                    Session["imaginary_mutno"] = "100000";
                }
                else // Checked whether the value of imaginary_mut_no_flag is boolean false and if so assigned imaganary muataion numbers value as 5000000 in session varible Session["imaginary_mutno"].
                {
                    Session["imaginary_mutno"] = "5000000";
                }
            }
        }
        catch (Exception ex)
        {
            // Here , the object of ExceptionHandling class is instantiated 
            ExceptionHandling excpt = new ExceptionHandling();
            // The session state variable UserName is not null is checked
            if (Session["UserName"] != null)
                // Error session state is  formed  , if UserName session state variable is  not null
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                //  Error session state is  formed  , if UserName session state variable is  null
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            // Formed , Error session state is popuped as alert message.
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    // End on 26/05/2020
    // End of page load event of form.
    
    
    // start on 26/05/2020
    // This the Click event of survey number search button i.e btnSearchSurveyNo button
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
        // Try catch block :
        // Here note that Exception occurs in try block and handled in catch block:
        // If a statement in try block raised an exception, then the rest of the try block doesn't execute and controle goes in catch block.
        try
        {
            // The survey number selected for mutation number changed is checked whether it is in ahwal -1 or not.
            // If found the survey number is in ahwal- 1 , then value of session variables Session["allow_big_ah1_cnt"] is set as boolean true.
            // For every survey number, on  selection this session varibles Session["allow_big_ah1_cnt"] is set as boolean false.
            Session["allow_big_ah1_cnt"] = false;
            // The labels of displaying survey number as text is made visible false.
            lblSurveyDisp.Visible = false;
            // The value of selected survey number is set as empty string
            lblSurvey.Text = string.Empty;
            // Focus of controle is set on gridview of survey number searched.
            gdvSurveySearch.Focus();
            // following line is of no use
            txtsurvey.Text = txtsurvey.Text;

            // Checked whether survey number is entred for search in textbox txtsurvey of survey number search.
            if (txtsurvey.Text != "")
            {           
                // Call the userdefine function  bindsurvey() 
                bindsurve();
            }
        }
        catch (Exception ex)
        {
            // Here , the object of ExceptionHandling class is instantiated 
            ExceptionHandling excpt = new ExceptionHandling();
            // The session state variable UserName is not null is checked
            if (Session["UserName"] != null)
                // Error session state is  formed  , if UserName session state variable is  not null
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                //  Error session state is  formed  , if UserName session state variable is  null
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            // Formed , Error session state is popuped as alert message.
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

        }
    }
    // End on 26/05/2020
    // This is end of  the Click event of survey number search button i.e btnSearchSurveyNo button


    // starts on 26/05/2020
    // This is the Click event of survey number having textual characters in first part of survey (i.e. pin ) search button. ( i.e BtnCharSurveyNoSearch button)
    protected void BtnCharSurveyNoSearch_Click(object sender, EventArgs e)
    {
        // Try catch block :
        // Here note that Exception occurs in try block and handled in catch block:
        // If a statement in try block raised an exception, then the rest of the try block doesn't execute and controle goes in catch block.
        try
        {
            // The survey number selected for mutation number changed is checked whether it is in ahwal -1 or not.
            // If found the survey number is in ahwal- 1 , then value of session variables Session["allow_big_ah1_cnt"] is set as boolean true.
            // For every survey number, on  selection this session varibles Session["allow_big_ah1_cnt"] is set as boolean false.
            Session["allow_big_ah1_cnt"] = false;

            // Focus of controle is set on gridview of survey number searched.
            gdvSurveySearch.Focus();
            // following line is of no use
            txtsurvey.Text = txtsurvey.Text;
            // Checked whether survey number is entred for search in textbox txtsurvey of survey number search.
            if (txtsurvey.Text != "")
            {
                // Both the buttons of survey number search are made enabled.
                btnSearchSurveyNo.Enabled = true;
                BtnCharSurveyNoSearch.Enabled = true;
                // All the three buttons of mutation number change in three sections are disabled.
                btnOwnerMutNoCorrection.Enabled = false;
                btnOtherRightsMutNoCorrection.Enabled = false;
                btnHistoryMutNoCorrection.Enabled = false;

                // Dataset ds1 is instantiated.
                DataSet ds1 = new DataSet();
                // bindsurve_character();
                // Panel and the gridview of survey number search is made visible.
                gdvSurveySearch.Visible = true;
                pnlSurveySearch.Visible = true;
                // Searched survey numbers are bind to the gridview of survey number search.
                ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  (pin  like '%" + txtsurvey.Text + "%' or (numeric_pin > 0 and numeric_pin::text != pin)) ", "numeric_pin,pin");
            }
        }
        catch (Exception ex)
        {
            // Here , the object of ExceptionHandling class is instantiated 
            ExceptionHandling excpt = new ExceptionHandling();
            // The session state variable UserName is not null is checked
            if (Session["UserName"] != null)
                // Error session state is  formed  , if UserName session state variable is  not null
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                //  Error session state is  formed  , if UserName session state variable is  null
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            // Formed , Error session state is popuped as alert message.
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

        }
    }
    // End on 26/05/2020
    // This the Click event of survey number having textual characters in first part of survey (i.e. pin ) search button. ( i.e BtnCharSurveyNoSearch button)
    
    // start on 26/o5/2020
    // This is the SelectedIndexChanging event of gridview gdvSurveySearch. 
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            // survey number selected for mutation number change is kept in session varibles like Session["pin"], Session["pin1"],..., Session["pin8"] for further use in code processing. 
            // On this event  survey number of selected rows of gridview assigned to lable is find and asigned to respective sessions.
            // For pin : Value of lblColumn of gridview is find and assiged  to Session["pin"] and so on for all 8 subdivisons of survey number.
            Session["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
            Session["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            Session["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            Session["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            Session["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            Session["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            Session["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            Session["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            Session["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;

            // Conactenated survey number is stored in string varible pins by concatenating Session["pin"] to Session["pin8"] value with delimeter / (forward slash).
            string pins = Session["pin"] + "/" + Session["pin1"] + "/" + Session["pin2"] + "/" + Session["pin3"] + "/" + Session["pin4"] + "/" + Session["pin5"] + "/" + Session["pin6"] + "/" + Session["pin7"] + "/" + Session["pin8"];
            // Conactenated survey number in string varible pins is trimed for delimeter character / (formward slash) to remove unwanted extar slash.
            pins = pins.Trim('/');

            // Datatable dt_survey_list is instantiated. This datatable is used to store  selected survey number. 
            DataTable dt_survey_list = new DataTable();
            // Call the userdefine function createTbl() to create the columns of datatable dt_survey_list.
            this.createTbl(ref dt_survey_list, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", 9);
            // drpins as object of datarow is defined to  form and add new row of datatble dt_survey_list.
            DataRow drpins = dt_survey_list.NewRow();
            // Values of survey numbers main part and 8 subdivisons stored in session are assigned to respective columns of drpins datarow.
            drpins["pin"] = Convert.ToString(Session["pin"]);
            drpins["pin1"] = Convert.ToString(Session["pin1"]);
            drpins["pin2"] = Convert.ToString(Session["pin2"]);
            drpins["pin3"] = Convert.ToString(Session["pin3"]);
            drpins["pin4"] = Convert.ToString(Session["pin4"]);
            drpins["pin5"] = Convert.ToString(Session["pin5"]);
            drpins["pin6"] = Convert.ToString(Session["pin6"]);
            drpins["pin7"] = Convert.ToString(Session["pin7"]);
            drpins["pin8"] = Convert.ToString(Session["pin8"]);
            // Formed datarow drpins added to datatable dt_survey_list
            dt_survey_list.Rows.Add(drpins);

            // This is the region of checking whether is any mutation pending on this selected survey number .
            #region[---Pending mutation checks---]

            // string varible wrongEffects_pending_mutations is defined. 
            // Whether the status of any mutation number marked for CDM and pending on this survey number is retrived in string varible wrongEffects_pending_mutations.
            // For this given call to the function funCheckMutationOnSurvey_WithWrongEffects() of clsCommonFunction with parameters as censuscode of village  and datatable of selected survey number. 
            string wrongEffects_pending_mutations = obj.funCheckMutationOnSurvey_WithWrongEffects(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]));

            // checked whether the value of string varible wrongEffects_pending_mutations is not equal "0".
            // Its value equal to 0 means , no any muataion number marked for cdm is not  pending on selected survey number.
            // Its value not equal to 0 means, one or more mutation numbers are  marked for cdm are pending on selected survey number.
            if (wrongEffects_pending_mutations != "0")
            {
                // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                btnOwnerMutNoCorrection.Enabled = false;
                btnOtherRightsMutNoCorrection.Enabled = false;
                btnHistoryMutNoCorrection.Enabled = false;

                // Alert message is popped up and return controle to stop the execution.
                string popupScript = "alert('सदर सर्व्हे क्रमांकावर मंडळ अधिकारी यांचे मार्फत यापूर्वीचा फेरफार (" + wrongEffects_pending_mutations + ") योग्यरित्या प्रमाणित न झाल्याचा शेरा नमूद असल्यामुळे या सर्व्हे क्रमांकावर फेरफार तो पर्यंत घेता येणार नाही जोपर्यंत या सर्व्हे क्रमांकावर ग्राम महसूल अधिकारी यांचे द्वारा दुरुस्तीची कारवाई केली जात नाही. दुरुस्तीची कारवाई पूर्ण झाले नंतर सदर सर्व्हे क्रमांक फेरफार घेण्यासाठी उपलब्ध होईल याची कृपया नोंद घ्यावी.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                return;
            }

            // String varible ODU_pending_mutations is defined.
            // Retrived whether any muation taken from ODU module is pending on selected survey number or not .
            // For this given call to userefine function funCheckMutationOnSurvey_ODU of classlibaray clsCommonfunction with passing parameter as census code of village and datable of selected survey number. 
            string ODU_pending_mutations = obj.funCheckMutationOnSurvey_ODU(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            // Checked whether the value of string variable ODU_pending_mutations is not "0".
            // If the value of string variable ODU_pending_mutations is "0" it means mutation taken from ODU module is not pending on any survey number.
            if (ODU_pending_mutations != "0")
            {
                // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                btnOwnerMutNoCorrection.Enabled = false;
                btnOtherRightsMutNoCorrection.Enabled = false;
                btnHistoryMutNoCorrection.Enabled = false;
                // Alert message is popped up and return controle to stop the execution.
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + ODU_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                return;
            }

            # region[--eferfar chk--]
            // int eferfar_pending = objclscommonfunedit.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi m," + (string)Session["SchemaName"] + ".mut_kharedi_audit a," + (string)Session["SchemaName"] + ".mutregister r " , "distinct r.mut_no", "m.ccode ='" + Convert.ToString(Session["ccode"]) + "' and m.pin='" + Convert.ToString(ViewState["pin"]) + "' and m.pin1='" + Convert.ToString(ViewState["pin1"]) + "' and m.pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  m.pin3='" + Convert.ToString(ViewState["pin3"]) + "' and m.pin4='" + Convert.ToString(ViewState["pin4"]) + "'  and m.pin5='" + Convert.ToString(ViewState["pin5"]) + "' and m.pin6='" + Convert.ToString(ViewState["pin6"]) + "' and m.pin7='" + Convert.ToString(ViewState["pin7"]) + "' and m.pin8='" + Convert.ToString(ViewState["pin8"]) + "' and m.ccode =a.ccode and m.ccode=r.ccode and a.ccode=r.ccode and app_name ='eMutation' and m.mut_no= a.mut_no  and m.mut_no=r.mut_no and a.mut_no=r.mut_no and a.pin=m.pin and  a.pin1=m.pin1 and  a.pin2=m.pin2 and  a.pin3=m.pin3 and a.pin4=m.pin4 and  a.pin5=m.pin5 and  a.pin6=m.pin6 and a.pin7=m.pin7 and  a.pin8=m.pin8 and r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  ", "");
            // DataTable dt_eferfar_pending = objclsCommFunction.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi m," + (string)Session["SchemaName"] + ".mut_kharedi_audit a," + (string)Session["SchemaName"] + ".mutregister r ", "distinct r.mut_no", "m.ccode ='" + Convert.ToString(Session["ccode"]) + "' and m.pin='" + Convert.ToString(ViewState["pin"]) + "' and m.pin1='" + Convert.ToString(ViewState["pin1"]) + "' and m.pin2='" + Convert.ToString(ViewState["pin2"]) + "' and  m.pin3='" + Convert.ToString(ViewState["pin3"]) + "' and m.pin4='" + Convert.ToString(ViewState["pin4"]) + "'  and m.pin5='" + Convert.ToString(ViewState["pin5"]) + "' and m.pin6='" + Convert.ToString(ViewState["pin6"]) + "' and m.pin7='" + Convert.ToString(ViewState["pin7"]) + "' and m.pin8='" + Convert.ToString(ViewState["pin8"]) + "' and m.ccode =a.ccode and m.ccode=r.ccode and a.ccode=r.ccode and app_name ='eMutation' and m.mut_no= a.mut_no  and m.mut_no=r.mut_no and a.mut_no=r.mut_no and a.pin=m.pin and  a.pin1=m.pin1 and  a.pin2=m.pin2 and  a.pin3=m.pin3 and a.pin4=m.pin4 and  a.pin5=m.pin5 and  a.pin6=m.pin6 and a.pin7=m.pin7 and  a.pin8=m.pin8 and r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  ", "r.mut_no");
            
            // This region is used to check whether any mutation from eferfar is pending on selected  survey number.
            // For this function funReturnDataTable of classlibarary clsCommonfunction is called with condition of census code, selected survey number ,  r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  and  r.mut_no > mv.pending_mut_no_cnt  


            ////---- Commented below line to remove mut_kharedi_audit on 08/01/2024
            ////DataTable dt_eferfar_pending = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi m," + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_audit a," + Convert.ToString(Session["SchemaName"]) + ".mutregister r," + Convert.ToString(Session["SchemaName"]) + ".m_village_census mv", "distinct r.mut_no", "m.ccode ='" + Convert.ToString(Session["ccode"]) + "' and m.pin='" + Convert.ToString(Session["pin"]) + "' and m.pin1='" + Convert.ToString(Session["pin1"]) + "' and m.pin2='" + Convert.ToString(Session["pin2"]) + "' and  m.pin3='" + Convert.ToString(Session["pin3"]) + "' and m.pin4='" + Convert.ToString(Session["pin4"]) + "'  and m.pin5='" + Convert.ToString(Session["pin5"]) + "' and m.pin6='" + Convert.ToString(Session["pin6"]) + "' and m.pin7='" + Convert.ToString(Session["pin7"]) + "' and m.pin8='" + Convert.ToString(Session["pin8"]) + "' and m.ccode =a.ccode and m.ccode=r.ccode and a.ccode=r.ccode and m.ccode=mv.ccode and mv.ccode=r.ccode and mv.ccode=a.ccode  and app_name ='eMutation' and m.mut_no= a.mut_no  and m.mut_no=r.mut_no and a.mut_no=r.mut_no and a.pin=m.pin and  a.pin1=m.pin1 and  a.pin2=m.pin2 and  a.pin3=m.pin3 and a.pin4=m.pin4 and  a.pin5=m.pin5 and  a.pin6=m.pin6 and a.pin7=m.pin7 and  a.pin8=m.pin8 and r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  and  r.mut_no > mv.pending_mut_no_cnt ", "r.mut_no");
            DataTable dt_eferfar_pending = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi m," + Convert.ToString(Session["SchemaName"]) + ".mutregister r," + Convert.ToString(Session["SchemaName"]) + ".m_village_census mv", "distinct r.mut_no", "m.ccode ='" + Convert.ToString(Session["ccode"]) + "' and m.pin='" + Convert.ToString(Session["pin"]) + "' and m.pin1='" + Convert.ToString(Session["pin1"]) + "' and m.pin2='" + Convert.ToString(Session["pin2"]) + "' and  m.pin3='" + Convert.ToString(Session["pin3"]) + "' and m.pin4='" + Convert.ToString(Session["pin4"]) + "'  and m.pin5='" + Convert.ToString(Session["pin5"]) + "' and m.pin6='" + Convert.ToString(Session["pin6"]) + "' and m.pin7='" + Convert.ToString(Session["pin7"]) + "' and m.pin8='" + Convert.ToString(Session["pin8"]) + "'  and m.ccode=r.ccode  and m.ccode=mv.ccode and mv.ccode=r.ccode  and m.mut_no=r.mut_no  and r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  and  r.mut_no > mv.pending_mut_no_cnt ", "r.mut_no");

            // Checked  whether datatble dt_eferfar_pending contains records or not
            if (dt_eferfar_pending.Rows.Count > 0)
            {
                // Checked whether datatable dt_eferfar_pending contains single row of records
                if (dt_eferfar_pending.Rows.Count == 1)
                {
                    // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                    btnOwnerMutNoCorrection.Enabled = false;
                    btnOtherRightsMutNoCorrection.Enabled = false;
                    btnHistoryMutNoCorrection.Enabled = false;
                    // Alert message is popped up and return controle to stop the execution.
                    string popupScript122 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ई- फेरफार मधील फेरफार क्रमांक " + dt_eferfar_pending.Rows[0]["mut_no"] + " प्रलंबित आहे. तो प्रमाणित करुन खाता दुरुस्ती  फेरफार   मध्ये काम करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript122);
                    return;
                }
                else
                {
                    // Defined variable mutno of string datatype and initiated with empty string.
                    string mutno = string.Empty;
                    // For loop is iterated for the records in datatable dt_eferfar_pending
                    for (int i = 0; i < dt_eferfar_pending.Rows.Count; i++)
                    {
                        // pending mutation numbers are concatenated with comma followed by space (, ) delimeter .
                        mutno = mutno + dt_eferfar_pending.Rows[i]["mut_no"] + ", ";
                    }
                    // List of pending mutation number is is trimed to remove exta comma.
                    mutno = mutno.ToString().TrimEnd(',');
                    // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                    btnOwnerMutNoCorrection.Enabled = false;
                    btnOtherRightsMutNoCorrection.Enabled = false;
                    btnHistoryMutNoCorrection.Enabled = false;
                    // Alert message is popped up and return controle to stop the execution.
                    string popupScript123 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ई- फेरफार मधील फेरफार क्रमांक " + mutno + "  प्रलंबित आहेत. ते प्रमाणित करुन खाता दुरुस्ती  फेरफार   मध्ये काम करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript123);
                    return;
                }
            }
           
            # endregion[[--eferfar chk--]


            //string Edit_pending_mutations = obj.funCheckMutationOnSurvey_Edit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            //if (Edit_pending_mutations != "0")
            //{
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + Edit_pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                
            //}


            // Checked whether any kalam 155 mutation initated and pending  except current muatation entry of ferfar number change on selected survey number.
            // For this string varible _155_pending_mutations defined and retrived  value by calling funCheckMutationOnSurvey_155 of class libarary clsCommomFunction with parameter  as census code of village , datatable of selected survey number  and mutation type of ferfar number change  i.e. 103.
            string _155_pending_mutations = obj.funCheckMutationOnSurvey_155(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"],"103");

            // Checked whether the value of _155_pending_mutations is not equal to "0"
            // The value of _155_pending_mutations equal to "0" means no mutation of kalam 155 pending on selected survey number.
            // The value of _155_pending_mutations not equal to "0" means mutation of kalam 155 pending on selected survey number.
            if (_155_pending_mutations != "0")
            {
                // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                btnOwnerMutNoCorrection.Enabled = false;
                btnOtherRightsMutNoCorrection.Enabled = false;
                btnHistoryMutNoCorrection.Enabled = false;
                // Alert message is popped up and return controle to stop the execution.
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + _155_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                return;

            }
            // Cheked whether the mutation of ReEdit is pending on selected survey number.
            // string varaible ReEdit_pending_mutations is defined and retived result in it by calling funCheckMutationOnSurvey_ReEdit of classlibarary clsCommonFunction with parameters like census code and datatable of  selected survey number.
            string ReEdit_pending_mutations = obj.funCheckMutationOnSurvey_ReEdit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            if (ReEdit_pending_mutations != "0")
            {
                // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                btnOwnerMutNoCorrection.Enabled = false;
                btnOtherRightsMutNoCorrection.Enabled = false;
                btnHistoryMutNoCorrection.Enabled = false;
                // Alert message is popped up and return controle to stop the execution.
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + ReEdit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                return;
            }

            // Checked whether selected survey number is pending for correction of ahwal 42.
            // Ahwal 42 means data in owner or other right section contains single quot (') ;
            // checked whether the result value is boolean true for ahwal 42 discripancy for data of owner  , other rights secion or not.
            if (Convert.ToBoolean(obj.funReturnsingleValue(Convert.ToString(Session["DataBaseName"]), "select  ( case when sum(a.count+b.count+c.count+d.count) >0 then true else false end) as is_signle_quote_exists  from (select count(*)  from     " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where   ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') ) a,(select count(*)  from     " + Convert.ToString(Session["SchemaName"]) + ".form7_orights where ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and  tenant_name like  E'%\\'%'   )b,(select count(*)  from     " + Convert.ToString(Session["SchemaName"]) + ".form7  where  ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and ( local_name like  E'%\\'%'  or boundry_id like  E'%\\'%'    or khand_no like  E'%\\'%' ) )c,(select count(*) from     " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + (string)Session["ccode"] + "'   and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') and khata_no in(select  khata_no from     " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "'))d;")))
            {
                // Alert message is popped up and return controle to stop the execution.
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांक ODC : अहवाल क्र.४२  मध्ये प्रतिबंधित (Block) असल्यामुळे नवीन नोंद घेता येणार नाही याची नोंद घ्यावी.ODC मधिल सातबारावरील एकेरी अवतरण चिन्ह(Single Quote) माहिती(अहवाल क्र.४२) ची दुरुस्ती करावी. त्यानंतर फेरफार घेता येइल याची नोंद घ्यावी.');", true);
                return;
            }
            
            // Form the datset ds to check ahwal 35 discripancy for data of owner , other right secion or not.
            // Ahwal 35 means data in owner or other right section contains double dash (--) ;
            DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "SELECT ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,  tenant_name as old, Replace(tenant_name,'--','-') as new, 'इतर अधिकार' as _type FROM " + Convert.ToString(Session["SchemaName"]) + ".form7_orights where ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and tenant_name like '%--%' union  SELECT ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, fname||' '||mname||' '||lname||' '||topan_name as old, Replace(fname||' '||mname||' '||lname||' '||topan_name,'--','') as new, 'भोगवटादार' as _type  FROM " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and  (fname like '%--%' or mname like '%--%' or lname like '%--%' or lname like '%--%' or topan_name like '%--%')");
            // checkd whether dataset ds is not null and it contains records or not.
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                // Alert message is popped up and return controle to stop the execution.
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील नावांमध्ये अथवा इतर अधिकार मध्ये -- असल्यामुळे नवीन नोंद घेता येणार नाही याची नोंद घ्यावी. ई-फेरफार मधिल नावांमधील अथवा इतर अधिकार मधील -- असलेल्या नोंदी दुरुस्त करणे या पर्यायाचा उपयोग करुन दुरुस्ती करावी. त्यानंतर फेरफार घेता येइल याची नोंद घ्यावी.');", true);
                return;
            }

            // start : Hv to ask about this function to  digvijay
            string pending_mutations = obj.funCheckMutationOnSurvey(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
          //  string restricted_types = obj.funCheckSurveyType_aadesh(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            if (pending_mutations.Contains("X"))
            {
                int x = 0;
                if (x == 0)
                {
                    string mutation_list = "";
                    string[] arr;
                    arr = new string[pending_mutations.Split('#').Length];
                    arr = pending_mutations.Split('#');

                    for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                    {
                        mutation_list += arr[i];
                    }
                    mutation_list.TrimEnd(',');
                    // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                    btnOwnerMutNoCorrection.Enabled = false;
                    btnOtherRightsMutNoCorrection.Enabled = false;
                    btnHistoryMutNoCorrection.Enabled = false;
                    // Alert message is popped up and return controle to stop the execution.
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                    return;
                }
            }
            else if (pending_mutations.Contains("W"))
            {
                string mutation_list = "";
                string[] arr;
                arr = new string[pending_mutations.Split('#').Length];

                arr = pending_mutations.Split('#');
                for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                {
                    mutation_list += arr[i]; ;
                }
                mutation_list.TrimEnd(',');
                pending_mutations = pending_mutations.TrimEnd('W');
                pending_mutations = pending_mutations.TrimEnd('#');
                pending_mutations = pending_mutations.TrimEnd(',');
                if (Convert.ToInt32(Session["sub_mut_type"]) == 2 || Convert.ToInt32(Session["sub_mut_type"]) == 3 || Convert.ToInt32(Session["sub_mut_type"]) == 4 || Convert.ToInt32(Session["sub_mut_type"]) == 5 || Convert.ToInt32(Session["sub_mut_type"]) == 7 || Convert.ToInt32(Session["sub_mut_type"]) == 10 || Convert.ToInt32(Session["sub_mut_type"]) == 11 || Convert.ToInt32(Session["sub_mut_type"]) == 15 || Convert.ToInt32(Session["sub_mut_type"]) == 16 || Convert.ToInt32(Session["sub_mut_type"]) == 18 || Convert.ToInt32(Session["sub_mut_type"]) == 19 || Convert.ToInt32(Session["sub_mut_type"]) == 21 || Convert.ToInt32(Session["sub_mut_type"]) == 22 || Convert.ToInt32(Session["sub_mut_type"]) == 24 || Convert.ToInt32(Session["sub_mut_type"]) == 25 || Convert.ToInt32(Session["sub_mut_type"]) == 28 || Convert.ToInt32(Session["sub_mut_type"]) == 30 || Convert.ToInt32(Session["sub_mut_type"]) == 32 || Convert.ToInt32(Session["sub_mut_type"]) == 33 || Convert.ToInt32(Session["sub_mut_type"]) == 34 || Convert.ToInt32(Session["sub_mut_type"]) == 35 || Convert.ToInt32(Session["sub_mut_type"]) == 36 || Convert.ToInt32(Session["sub_mut_type"]) == 37 || Convert.ToInt32(Session["sub_mut_type"]) == 39)
                {
                    // Alert message is popped up .
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                }

                if (Convert.ToInt32(Session["sub_mut_type"]) == 6 || Convert.ToInt32(Session["sub_mut_type"]) == 29)
                {
                    // Alert message is popped up.
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                }
                if (Convert.ToInt32(Session["sub_mut_type"]) == 1 || Convert.ToInt32(Session["sub_mut_type"]) == 12 || Convert.ToInt32(Session["sub_mut_type"]) == 13 || Convert.ToInt32(Session["sub_mut_type"]) == 31)
                {
                    // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                    btnOwnerMutNoCorrection.Enabled = false;
                    btnOtherRightsMutNoCorrection.Enabled = false;
                    btnHistoryMutNoCorrection.Enabled = false;
                    // Alert message is popped up and return controle to stop the execution.
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे  खरेदी, बक्षीसपत्राने / देणगीने , वाटपाने / वाटणीपत्राने ,आदलाबदलीने या फेरफारा प्रकाराची नवीन नोंद सामान्य फेरफार प्रकारातुन घेता येणार नाही. सदर सर्वे क्रमांकावर या फेरफारा प्रकाराची नवीन नोंद स्टँडर्ड  टेम्पलट मधुन घेता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
                else if (Convert.ToInt32(Session["sub_mut_type"]) != 2 && Convert.ToInt32(Session["sub_mut_type"]) != 3 && Convert.ToInt32(Session["sub_mut_type"]) != 4 && Convert.ToInt32(Session["sub_mut_type"]) != 5 && Convert.ToInt32(Session["sub_mut_type"]) != 6 && Convert.ToInt32(Session["sub_mut_type"]) != 7 && Convert.ToInt32(Session["sub_mut_type"]) != 10 && Convert.ToInt32(Session["sub_mut_type"]) != 11 && Convert.ToInt32(Session["sub_mut_type"]) != 15 && Convert.ToInt32(Session["sub_mut_type"]) != 16 && Convert.ToInt32(Session["sub_mut_type"]) != 18 && Convert.ToInt32(Session["sub_mut_type"]) != 19 && Convert.ToInt32(Session["sub_mut_type"]) != 21 && Convert.ToInt32(Session["sub_mut_type"]) != 22 && Convert.ToInt32(Session["sub_mut_type"]) != 24 && Convert.ToInt32(Session["sub_mut_type"]) != 25 && Convert.ToInt32(Session["sub_mut_type"]) != 28 && Convert.ToInt32(Session["sub_mut_type"]) != 29 && Convert.ToInt32(Session["sub_mut_type"]) != 30 && Convert.ToInt32(Session["sub_mut_type"]) != 32 && Convert.ToInt32(Session["sub_mut_type"]) != 33 && Convert.ToInt32(Session["sub_mut_type"]) != 34 && Convert.ToInt32(Session["sub_mut_type"]) != 35 && Convert.ToInt32(Session["sub_mut_type"]) != 36 && Convert.ToInt32(Session["sub_mut_type"]) != 37 && Convert.ToInt32(Session["sub_mut_type"]) != 39)
                {
                    // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                    btnOwnerMutNoCorrection.Enabled = false;
                    btnOtherRightsMutNoCorrection.Enabled = false;
                    btnHistoryMutNoCorrection.Enabled = false;
                    // Alert message is popped up and return controle to stop the execution.
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                    return;
                }

            }
            else if (pending_mutations != "0")
            {
                if (Convert.ToString(Session["sub_mut_type"]) != string.Empty && Convert.ToInt32(Session["sub_mut_type"]) != 2 && Convert.ToInt32(Session["sub_mut_type"]) != 3 && Convert.ToInt32(Session["sub_mut_type"]) != 4 && Convert.ToInt32(Session["sub_mut_type"]) != 7 && Convert.ToInt32(Session["sub_mut_type"]) != 16 && Convert.ToInt32(Session["sub_mut_type"]) != 21 && Convert.ToInt32(Session["sub_mut_type"]) != 22 && Convert.ToInt32(Session["sub_mut_type"]) != 24 && Convert.ToInt32(Session["sub_mut_type"]) != 30 && Convert.ToInt32(Session["sub_mut_type"]) != 35 && Convert.ToInt32(Session["sub_mut_type"]) != 36 && Convert.ToInt32(Session["sub_mut_type"]) != 37 && Convert.ToInt32(Session["sub_mut_type"]) != 39)
                {
                    if (Convert.ToInt32(Session["sub_mut_type"]) == 8 || Convert.ToInt32(Session["sub_mut_type"]) == 1 || Convert.ToInt32(Session["sub_mut_type"]) == 2 || Convert.ToInt32(Session["sub_mut_type"]) == 3 || Convert.ToInt32(Session["sub_mut_type"]) == 4 || Convert.ToInt32(Session["sub_mut_type"]) == 5 || Convert.ToInt32(Session["sub_mut_type"]) == 9 || Convert.ToInt32(Session["sub_mut_type"]) == 10 || Convert.ToInt32(Session["sub_mut_type"]) == 11 || Convert.ToInt32(Session["sub_mut_type"]) == 12 || Convert.ToInt32(Session["sub_mut_type"]) == 13 || Convert.ToInt32(Session["sub_mut_type"]) == 14 || Convert.ToInt32(Session["sub_mut_type"]) == 15 || Convert.ToInt32(Session["sub_mut_type"]) == 31 || Convert.ToInt32(Session["sub_mut_type"]) == 32)
                    {
                        // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                        btnOwnerMutNoCorrection.Enabled = false;
                        btnOtherRightsMutNoCorrection.Enabled = false;
                        btnHistoryMutNoCorrection.Enabled = false;
                        // Alert message is popped up .
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                        return;
                    }
                    else if (Convert.ToInt32(Session["sub_mut_type"]) == 6 || Convert.ToInt32(Session["sub_mut_type"]) == 102 || Convert.ToInt32(Session["sub_mut_type"]) == 29)
                    {
                        // Alert message is popped up .
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                    }
                    else
                    {
                        // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                        btnOwnerMutNoCorrection.Enabled = false;
                        btnOtherRightsMutNoCorrection.Enabled = false;
                        btnHistoryMutNoCorrection.Enabled = false;
                        // Alert message is popped up and return controle to stop the execution.
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                        return;
                    }
                }
                else
                {
                    // Alert message is popped up
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व  योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                }
            }
            // End : Hv to ask about this function to  digvijay
            //if (restricted_types == "Bogvatdar2Land")
            //{
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे हा भोगवटदार वर्ग - २ असून सदर सर्वे वर फेरफार घेण्यासाठी जिल्हा कलेक्टर किंवा त्यांचे प्रतिनिधी यांची पुर्व परवानगी असणे आवश्यक आहे याची नोंद घ्यावी.');", true);
            //}
            //else if (restricted_types == "1cBlocked")
            //{
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे हा प्रतिबंधित सत्ताप्रकारामधील असून सदर सर्वे वर फेरफार घेता येणार नाही.');", true);
            //    return;
            //}
            //else 
            //if (restricted_types == "GovernmentLand")
            //{
            //    //btnArea.Visible = true;
            //    //btnArea.Enabled = false;
            //    //btnOwner.Visible = true;
            //    //btnOwner.Enabled = false;
            //    btnOwnerMutNoCorrection.Enabled = false;
            //    btnOtherRightsMutNoCorrection.Enabled = false;
            //    btnHistoryMutNoCorrection.Enabled = false;
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.');", true);
            //    return;
            //}




            //ViewState["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
            //ViewState["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            //ViewState["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            //ViewState["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            //ViewState["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            //ViewState["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            //ViewState["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            //ViewState["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            //ViewState["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;







            #endregion[---Pending mutation checks ---]

            #region [---Check Survey---]


            // This region is used to identify  whether the selected survey number have any follwing ahwal discripancy or not.
            //  Datatable dt_survey_list is made clear
            dt_survey_list.Clear();
            // start : not in use here
            if ((DataSet)ViewState["DS_Survey_Delete"] != null && ((DataSet)ViewState["DS_Survey_Delete"]).Tables[0].Rows.Count > 0)
                dt_survey_list = ((DataSet)(ViewState["DS_Survey_Delete"])).Tables[0];
                // end : not in use
            else
            {
                // Formed the datatable dt_survey_list of selected survey number
                this.createTbl(ref dt_survey_list, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", 9);
                DataRow dr = dt_survey_list.NewRow();
                dr["pin"] = Session["pin"];
                dr["pin1"] = Session["pin1"];
                dr["pin2"] = Session["pin2"];
                dr["pin3"] = Session["pin3"];
                dr["pin4"] = Session["pin4"];
                dr["pin5"] = Session["pin5"];
                dr["pin6"] = Session["pin6"];
                dr["pin7"] = Session["pin7"];
                dr["pin8"] = Session["pin8"];
                dt_survey_list.Rows.Add(dr);
            }

            // Datatable dt_survey_list is kept in ViewState["dtCheckSurvey"] 
            ViewState["dtCheckSurvey"] = dt_survey_list;

            // Datatable dtchk is instantiated
            DataTable dtchk = new DataTable();
            // variables for ahwal descripancy checked are defined and intialized to default values.
            // Integer variables with 0 and string variables with empty string. 
            int flag_1_3_10 = 0, flag_all_dup = 0, flag_pk_dup = 0, flag_DI = 0, flag_Othr_Rpt = 0;

            string rpt_othr = string.Empty, rpt_names = string.Empty, DBATool = string.Empty;

            // checked whether the selected survey number has correct unit or not.
            // retrived the information in string variable str.
            string str = obj.funCheckUnit(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]));

            //  Checked whether str is not empty string . It  means it has unit area mismatch discripancy.
            if (str != "")
            {
                // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                btnOwnerMutNoCorrection.Enabled = false;
                btnOtherRightsMutNoCorrection.Enabled = false;
                btnHistoryMutNoCorrection.Enabled = false;
                // Alert message is popped up and return controle to stop the execution.
                string popupScript = "alert('" + str + "');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                return;
            }

            // str = obj.funCheckArea(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]));

            //if (str != "")
            //{
            //    string popupScript = "alert('" + str + "');";
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            //    return;
            //}


            // checked whether selected survey number have ahwal descripancies or not
            dtchk = obj.funCheckSurvey(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_check_survey", (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]), 0, " ");

            //
            if (Convert.ToString(Session["gvnamuna1"]) == "true")
            {
                for (int i = 0; i < dtchk.Rows.Count; i++)
                {
                    dtchk.Rows[i]["report1"] = "false";
                }
            }
            Session["dt_chk_survey_chk"] = dtchk;
            if (dtchk.Rows.Count > 0)
            {
                //string popupScript = "<script language='javascript'> window.open('rpt_survey_chk.aspx');</script>";
                //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                foreach (DataRow dr in dtchk.Rows)
                {
                    pnlPopup.Visible = true;

                    if (Convert.ToString(dr["report1"]) == "True")
                    {

                        int allow_big_ah1_cnt = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_allowbigsurvey_ah1", "count(*)", "ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and  approval_flag=true", "");
                        if (allow_big_ah1_cnt > 0)
                        {
                            Session["allow_big_ah1_cnt"] = true;
                        }
                        else
                        {
                            rpt_names = "अहवाल - १";
                            hfRptName.Value = rpt_names;
                            string errormsg = obj.funReturnMessageValue(hfRptName.Value);
                            lblpopup.Text = errormsg;

                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('  या ७/१२ वरील गाव नमुना ७ चे क्षेत्र व खातेदार यांचे एकूण क्षेत्र यामध्ये खूपच तफावत आहे - कदाचीत नमुना ७ चे क्षेत्र हे योग्य भरले आहे (क्षेत्र व एकक) परंतु खातेदाराचे क्षेत्र हे चौरस मीटर मध्ये नमूद आहे. यामुळे सदर ७/१२ इ-फेरफार मध्ये फेरफारा साठी घेण्या अगोदर अहवाल-१ दुरुस्तीचा १५५ कलम खाली फेरफार घेऊन योग्य त्या क्षेत्राच्या दुरुस्त्या पूर्ण कराव्यात.');", true);
                            return;
                        }
                        //this.mpe.Show();
                    }


                    if (Convert.ToString(dr["report5"]) == "True" || Convert.ToString(dr["report7"]) == "True" || Convert.ToString(dr["report10"]) == "True")
                    {
                        flag_1_3_10 = 1;
                        if (Convert.ToString(dr["report5"]) == "True") rpt_names = "अहवाल - ५,";
                        if (Convert.ToString(dr["report7"]) == "True") rpt_names = "अहवाल - ७,";
                        if (Convert.ToString(dr["report10"]) == "True") rpt_names = "अहवाल - १०,";
                        hfRptName.Value = rpt_names.Trim(',');
                        string errormsg = obj.funReturnMessageValue(hfRptName.Value);
                        // lblpopup.Text = errormsg;
                        // this.mpe.Show();

                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);

                        // clearall();
                        return;
                    }



                    if (Convert.ToString(dr["f7_all_duplicate"]) == "True" || Convert.ToString(dr["f7a_all_duplicate"]) == "True" || Convert.ToString(dr

["f7k_all_duplicate"]) == "True" || Convert.ToString(dr["hd_all_duplicate"]) == "True" || Convert.ToString(dr["f8a_all_duplicate"]) == "True" ||

Convert.ToString(dr["f7_orights_all_duplicate"]) == "True" || Convert.ToString(dr["f7_mut_no_all_duplicate"]) == "True")
                    {
                        flag_all_dup = 1;
                        DBATool = System.Configuration.ConfigurationManager.AppSettings["AllDup"];

                        string errormsg = obj.funReturnMessageValue("AllDup");
                        // lblpopup.Text = errormsg;
                        // this.mpe.Show();

                        // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                        btnOwnerMutNoCorrection.Enabled = false;
                        btnOtherRightsMutNoCorrection.Enabled = false;
                        btnHistoryMutNoCorrection.Enabled = false;

                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        //clearall();
                        return;
                    }

                    if (Convert.ToString(dr["f7_pk_duplicate"]) == "True" || Convert.ToString(dr["f7a_pk_duplicate"]) == "True" || Convert.ToString(dr

["f7k_pk_duplicate"]) == "True" || Convert.ToString(dr["hd_pk_duplicate"]) == "True" || Convert.ToString(dr["f8a_pk_duplicate"]) == "True" ||

Convert.ToString(dr["f7_orights_pk_duplicate"]) == "True" || Convert.ToString(dr["f7_mut_no_pk_duplicate"]) == "True")
                    {
                        flag_pk_dup = 1;
                        DBATool = System.Configuration.ConfigurationManager.AppSettings["PKDup"];

                        string errormsg = obj.funReturnMessageValue("PKDup");
                        // lblpopup.Text = errormsg;
                        // this.mpe.Show();

                        // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                        btnOwnerMutNoCorrection.Enabled = false;
                        btnOtherRightsMutNoCorrection.Enabled = false;
                        btnHistoryMutNoCorrection.Enabled = false;

                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        // clearall();
                        return;
                    }

                    if (Convert.ToString(dr["f7_data_integrity"]) == "True" || Convert.ToString(dr["f7a_data_integrity"]) == "True" || Convert.ToString(dr

["f7k_data_integrity"]) == "True")
                    {
                        flag_DI = 1;
                        DBATool = System.Configuration.ConfigurationManager.AppSettings["DI"];

                        string errormsg = obj.funReturnMessageValue("DI");
                        // lblpopup.Text = errormsg;
                        //this.mpe.Show();
                        // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                        btnOwnerMutNoCorrection.Enabled = false;
                        btnOtherRightsMutNoCorrection.Enabled = false;
                        btnHistoryMutNoCorrection.Enabled = false;
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        //clearall();
                        return;
                    }

                    hfDBATool.Value = DBATool.Trim(',');

                    if (Convert.ToString(dr["report2"]) == "True" || Convert.ToString(dr["report4"]) == "True" || Convert.ToString(dr["report5"]) == "True" ||

Convert.ToString(dr["report6"]) == "True" || Convert.ToString(dr["report7"]) == "True" || Convert.ToString(dr["report8"]) == "True" || Convert.ToString(dr

["report9"]) == "True" || Convert.ToString(dr["report11"]) == "True" || Convert.ToString(dr["report12"]) == "True" || Convert.ToString(dr["report13"]) == "True"

|| Convert.ToString(dr["report14"]) == "True")
                    {
                        //flag_Othr_Rpt = 1;
                        flag_Othr_Rpt = 2;
                        if (Convert.ToString(dr["report2"]) == "True") rpt_othr = "अहवाल - २,";

                        if (Convert.ToString(dr["report6"]) == "True") rpt_othr = "अहवाल - ६,";
                        if (Convert.ToString(dr["report8"]) == "True") rpt_othr = "अहवाल - ८,";
                        if (Convert.ToString(dr["report9"]) == "True") rpt_othr = "अहवाल - ९,";
                        if (Convert.ToString(dr["report11"]) == "True") rpt_othr = "अहवाल - ११,";
                        if (Convert.ToString(dr["report12"]) == "True") rpt_othr = "अहवाल - १२,";
                        if (Convert.ToString(dr["report13"]) == "True") rpt_othr = "अहवाल - १३,";
                        if (Convert.ToString(dr["report14"]) == "True") rpt_othr = "अहवाल - १४,";
                        hfOther.Value = rpt_othr.Trim(',');

                        string errormsg = obj.funReturnMessageValue(hfOther.Value);
                        //lblpopup.Text = errormsg;
                        //this.mpe.Show();
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        //clearall();
                        // return;
                    }
                    if (Convert.ToString(dr["report5"]) == "True" || Convert.ToString(dr["report7"]) == "True")
                    {
                        flag_Othr_Rpt = 1;



                        if (Convert.ToString(dr["report5"]) == "True") rpt_othr = "अहवाल - ५,";

                        if (Convert.ToString(dr["report7"]) == "True") rpt_othr = "अहवाल - ७,";

                        hfOther.Value = rpt_othr.Trim(',');

                        string errormsg = obj.funReturnMessageValue(hfOther.Value);
                        // lblpopup.Text = errormsg;
                        // this.mpe.Show();

                        // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made disabled.
                        btnOwnerMutNoCorrection.Enabled = false;
                        btnOtherRightsMutNoCorrection.Enabled = false;
                        btnHistoryMutNoCorrection.Enabled = false;
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        //  clearall();
                        return;
                    }
                }
            }

            // Checked whether the selected survey number has no any ahwal descripancy
            // If all the variables value is 0 then it means survey number does not have any descripancy.
            if (flag_1_3_10 == 0 && flag_all_dup == 0 && flag_pk_dup == 0 && flag_DI == 0 || flag_Othr_Rpt == 2)
            {
                //btnform1.Visible = true;
                //btnform1.Enabled = true;
                //btnArea.Visible = true;
                //btnArea.Enabled = true;
                //btnOwner.Visible = true;
                //btnOwner.Enabled = true;

                // Datasource of survey number selection is made null and bind to gridview as survey number is get selcted for further processing of CIR entry.
                gdvSurveySearch.DataSource = null;
                gdvSurveySearch.DataBind();

                // Survey number is concatenated with forward slash ('/') delimeter.
                string survey = "" + Convert.ToString(Session["pin"]) + "/" + Convert.ToString(Session["pin1"]) + "/" + Convert.ToString(Session["pin2"]) + "/" + Convert.ToString(Session["pin3"]) + "/" + Convert.ToString(Session["pin4"]) + "/" + Convert.ToString(Session["pin5"]) + "/" + Convert.ToString(Session["pin6"]) + "/" + Convert.ToString(Session["pin7"]) + "/" + Convert.ToString(Session["pin8"]) + "";
                // concatenated survey number is trimmed to remove unwanted extra forward slash.
                survey = survey.Trim('/');
                // Labels of displaying selcted survey number made visible true. 
                lblSurvey.Visible = true;
                lblSurveyDisp.Visible = true;
                // Selectd survey number is assigned to displaying label
                lblSurvey.Text = survey;
            }
            else
            {
                // clearall();

                // survey number set in textbox,session and viewstate are made null 

                txtsurvey.Text = "";
                ViewState["pin"] = null;
                ViewState["pin1"] = null;
                ViewState["pin2"] = null;
                ViewState["pin3"] = null;
                ViewState["pin4"] = null;
                ViewState["pin5"] = null;
                ViewState["pin6"] = null;
                ViewState["pin7"] = null;
                ViewState["pin8"] = null;

                Session["pin"] = null;
                Session["pin1"] = null;
                Session["pin2"] = null;
                Session["pin3"] = null;
                Session["pin4"] = null;
                Session["pin5"] = null;
                Session["pin6"] = null;
                Session["pin7"] = null;
                Session["pin8"] = null;
            }

            if (rpt_othr != "" && flag_Othr_Rpt != 2)
            {

                // clearall();

                // survey number set in textebox,session and viewstate are made null 

                ViewState["pin"] = null;
                ViewState["pin1"] = null;
                ViewState["pin2"] = null;
                ViewState["pin3"] = null;
                ViewState["pin4"] = null;
                ViewState["pin5"] = null;
                ViewState["pin6"] = null;
                ViewState["pin7"] = null;
                ViewState["pin8"] = null;

                Session["pin"] = null;
                Session["pin1"] = null;
                Session["pin2"] = null;
                Session["pin3"] = null;
                Session["pin4"] = null;
                Session["pin5"] = null;
                Session["pin6"] = null;
                Session["pin7"] = null;
                Session["pin8"] = null;
            }

            #endregion



            // Labels of displaying selcted survey number made visible true. 

            lblSurveyDisp.Visible = true;
            lblSurvey.Text = pins;

            // All the three buttons of doing work of mutation number changing in three sections(i.e owner , other right and history mutation numbers) are made enabled.
            btnOwnerMutNoCorrection.Enabled = true;
            btnOtherRightsMutNoCorrection.Enabled = true;
            btnHistoryMutNoCorrection.Enabled = true;

            // Datasource of survey number selection is made null and bind to gridview as survey number is get selcted for further processing of CIR entry.
            gdvSurveySearch.Visible = false;
            pnlSurveySearch.Visible = false;

            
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

    // This is user define function of binding searched survey numbers to gridview 
    public void bindsurve()
    {
        try
        {
            // Dataset ds1 is instantiated
            DataSet ds1 = new DataSet();
            // panel and Gridview of searched survey numbers are made visible.
            gdvSurveySearch.Visible = true;
            pnlSurveySearch.Visible = true;
            // Searched survey number , along with its subdivisions are retrived from form7 table
            ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + txtsurvey.Text + "'", "");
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

    // This is the click event of btnOwnerMutNoCorrection button
    // This button is used to correct the mutation number in front of owners name.
    public void btnOwnerMutNoCorrection_Click(object sender, EventArgs e)
    {
        try
        {
            // Panel of owner section is popuped up 
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOwnerMutNo').style.display = 'block';", true);
            // All the panels other than owner section ,buttons , textboxes are made visible false.
            // Panel of owner section are made visible.
            pnlSurveySelection.Visible = false;
            pnlOptions.Visible = false;
            pnlchklOtherRightsMutNo.Visible = false;
            pnlchklHistoryMutNo.Visible = false;
            chklOwnerMutNo.Enabled = true;
            pnlchklOwnerMutNo.Visible = true;
            btnSearchSurveyNo.Enabled = false;
            BtnCharSurveyNoSearch.Enabled = false;
            btnOwnerMutNoCorrection.Enabled = false;
            btnOtherRightsMutNoCorrection.Enabled = false;
            btnHistoryMutNoCorrection.Enabled = false;
            txtsurvey.Enabled = false;


            // Datatable dt_ownerMutNo is instantiated
            DataTable dt_ownerMutNo = new DataTable();
            // Formed the datatable dt_ownerMutNo of distinct muatation number of owner section.
            // For this mutation number retrived from form7_khata table for survey number. 
            dt_ownerMutNo = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_khata", "distinct mut_no", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "' and  pin4 ='" + Convert.ToString(Session["pin4"]) + "' and  pin5 ='" + Convert.ToString(Session["pin5"]) + "' and  pin6 ='" + Convert.ToString(Session["pin6"]) + "' and  pin7 ='" + Convert.ToString(Session["pin7"]) + "' and  pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "mut_no");
            // Checked dt_ownerMutNo is not null and it contains records
            if (dt_ownerMutNo != null && dt_ownerMutNo.Rows.Count > 0)
            {
                // Panel of owner section is made visible.
                pnlchklOwnerMutNo.Visible = true;
                // Records of chckboxlist items are cleared.
                // chklOwnerMutNo is used to show muataion number of owner section.
                chklOwnerMutNo.Items.Clear();

                // For loop is iterated for all the records of datatable dt_ownerMutNo.
                for (int cnt = 0; cnt < dt_ownerMutNo.Rows.Count; cnt++)
                {
                    // Mutation numbers are bind to checkboxlist chklOwnerMutNo.
                    chklOwnerMutNo.Items.Add(dt_ownerMutNo.Rows[cnt][0].ToString());  //+ "  " + ds.Tables[0].Rows[cnt][1].ToString());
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
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
       

    } 
    protected void btnOtherRightsMutNoCorrection_Click(object sender, EventArgs e)
    {
            try
            {
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOtherRightsMutNo').style.display = 'block';", true);
                pnlSurveySelection.Visible = false;
                pnlOptions.Visible = false;
                pnlchklHistoryMutNo.Visible = false;
                pnlchklOwnerMutNo.Visible = false;

                chklOtherRightsMutNo.Enabled = true;
                pnlchklOtherRightsMutNo.Visible = true;
                btnSearchSurveyNo.Enabled = false;
                BtnCharSurveyNoSearch.Enabled = false;
                btnOwnerMutNoCorrection.Enabled = false;
                btnOtherRightsMutNoCorrection.Enabled = false;
                btnHistoryMutNoCorrection.Enabled = false;
                txtsurvey.Enabled = false;
                DataTable dt_otherRightsMutNo = new DataTable();
                dt_otherRightsMutNo = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_orights", "distinct mut_no", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "' and  pin4 ='" + Convert.ToString(Session["pin4"]) + "' and  pin5 ='" + Convert.ToString(Session["pin5"]) + "' and  pin6 ='" + Convert.ToString(Session["pin6"]) + "' and  pin7 ='" + Convert.ToString(Session["pin7"]) + "' and  pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "mut_no");
                if (dt_otherRightsMutNo != null && dt_otherRightsMutNo.Rows.Count > 0)
                {
                  pnlchklOtherRightsMutNo.Visible = true;

                  chklOtherRightsMutNo.Items.Clear();

                    for (int cnt = 0; cnt < dt_otherRightsMutNo.Rows.Count; cnt++)
                    {
                        chklOtherRightsMutNo.Items.Add(dt_otherRightsMutNo.Rows[cnt][0].ToString());  //+ "  " + ds.Tables[0].Rows[cnt][1].ToString());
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
                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
    }
    protected void btnHistoryMutNoCorrection_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklHistoryMutNo').style.display = 'block';", true);
            pnlSurveySelection.Visible = false;
            pnlOptions.Visible = false;
            pnlchklOtherRightsMutNo.Visible = false;
            pnlchklOwnerMutNo.Visible = false;
            chklHistoryMutNo.Enabled = true;
           
            btnSearchSurveyNo.Enabled = false;
            BtnCharSurveyNoSearch.Enabled = false;
            btnOwnerMutNoCorrection.Enabled = false;
            btnOtherRightsMutNoCorrection.Enabled = false;
            btnHistoryMutNoCorrection.Enabled = false;
            txtsurvey.Enabled = false;

            DataTable dt_HistoryMutNo = new DataTable();
            dt_HistoryMutNo = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_mut_no", "distinct mutation_no", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + Convert.ToString(Session["pin"]) + "' and  pin1 ='" + Convert.ToString(Session["pin1"]) + "' and  pin2 ='" + Convert.ToString(Session["pin2"]) + "' and  pin3 ='" + Convert.ToString(Session["pin3"]) + "' and  pin4 ='" + Convert.ToString(Session["pin4"]) + "' and  pin5 ='" + Convert.ToString(Session["pin5"]) + "' and  pin6 ='" + Convert.ToString(Session["pin6"]) + "' and  pin7 ='" + Convert.ToString(Session["pin7"]) + "' and  pin8 ='" + Convert.ToString(Session["pin8"]) + "'", "mutation_no");
            if (dt_HistoryMutNo != null && dt_HistoryMutNo.Rows.Count > 0)
            {
                pnlchklHistoryMutNo.Visible = true;
                chklHistoryMutNo.Visible = true;
                chklHistoryMutNo.Enabled = true;
                chklHistoryMutNo.Items.Clear();
                Session["dt_HistoryMutNo"] = dt_HistoryMutNo;
                for (int cnt = 0; cnt < dt_HistoryMutNo.Rows.Count; cnt++)
                {
                    chklHistoryMutNo.Items.Add(dt_HistoryMutNo.Rows[cnt][0].ToString());  //+ "  " + ds.Tables[0].Rows[cnt][1].ToString());
                }
                
            }
            else
            {
                pnlchklHistoryMutNo.Visible = true;
                chklHistoryMutNo.Visible = true;
                chklHistoryMutNo.Enabled = true;
                chklHistoryMutNo.Items.Clear();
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

    //protected void txtsurvey_TextChanged(object sender, EventArgs e)
    //{
    //    //try
    //    //{
    //    //    if (txtsurvey.Text.Trim() != "")
    //    //    {
    //    //        btnSearchSurveyNo.Enabled = true;
    //    //        BtnCharSurveyNoSearch.Enabled = true;
    //    //        btnOwnerMutNoCorrection.Enabled = false;
    //    //        btnOtherRightsMutNoCorrection.Enabled = false;
    //    //        btnHistoryMutNoCorrection.Enabled = false;
    //    //    }
    //    //}
    //    //catch (Exception ex)
    //    //{
    //    //    ExceptionHandling excpt = new ExceptionHandling();
    //    //    if (Session["UserName"] != null)
    //    //        Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //    //    else
    //    //        Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //    //    string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
    //    //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //    //}
    //}

    // This is SelectedIndexChanged  event of checkboxlist chklOwnerMutNo
    protected void chklOwnerMutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            // Panel of owner section is made visible and popped up .
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOwnerMutNo').style.display = 'block';", true);
            pnlchklOwnerMutNo.Visible = true;

            //  Declare string varible  result .
            //  Gets the object of checkboxlist chklOwnerMutNo in it.
            string result = Request.Form["__EVENTTARGET"];
            // Declare string array checkedBox.
            // Split the value in result with $
            string[] checkedBox = result.Split('$');

            // Declared int varible index 
            // Retrived the index of checked records of checkedBox in it.
            int index = int.Parse(checkedBox[checkedBox.Length - 1]);

            // Checked  whether mutation number is selected 
            if (chklOwnerMutNo.Items[index].Selected)
            {
                // Datatable dtOwner is formed of mut_no,khata_no,conactenated owner name,fname,mname,lname,topan_name
                DataTable dtOwner = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_khata", "(fname||' '|| mname||' '||lname ||' '|| topan_name)  fullname,mut_no,khata_no,fname,mname,lname,topan_name", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + chklOwnerMutNo.Items[index].Text + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' group by mut_no,khata_no,fname,mname,lname,topan_name", "khata_no::int,fname,mname,lname,topan_name,mut_no");

                // Checked  whether datatable dtOwner is not null and it contains records
                if (dtOwner != null && dtOwner.Rows.Count > 0)
                {
                    // Checked whether the Session["dtOwner"] is not null.
                    // Its value is set when previously owners muation number is selectd for change
                    if ((DataTable)Session["dtOwner"] != null)
                    {
                        // Session["dtOwner"] merge in dtOwner datatable
                        dtOwner.Merge((DataTable)Session["dtOwner"]);
                    }
                    // datatable is assigned to Session["dtOwner"]
                    Session["dtOwner"] = dtOwner;
                    // distinct records of dtOwner datatable is bind to gridview.
                    gdvOwner.DataSource = dtOwner.DefaultView.ToTable(true, "fullname", "mut_no", "khata_no", "fname", "mname", "lname", "topan_name");
                    gdvOwner.DataBind();

                    //btnAdd.Enabled = true;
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
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }

    // This is the click event of button btnbackOwnerMutNo.
    protected void btnbackOwnerMutNo_Click(object sender, EventArgs e)
    {
        try
        {
           // The panels of survey selection and options are made visible  
            pnlOptions.Visible = true;
            pnlSurveySelection.Visible = true;
            // All the three buttons of owner , other right and history ferfar section.
            btnOwnerMutNoCorrection.Enabled = true;
            btnOtherRightsMutNoCorrection.Enabled = true;
            btnHistoryMutNoCorrection.Enabled = true;
            // Textbox of entring survey number is made enabled.
            txtsurvey.Enabled = true;
            // Values set/assigned  to variables , controles in owner section are made null.
            gdvOwner.DataSource = null;
            gdvOwner.DataBind();
            gdvOwnerChange.DataSource = null;
            gdvOwnerChange.DataBind();
            Session["dtOwner"] = null;
            Session["OwnerNew"] = null;
            pnlchklOwnerMutNo.Visible = false;
            // Buttons in owner section are made disabled.
            btnAdd.Enabled = false;
            btnSave.Enabled = false;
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
    protected void btnGo_Click(object sender, EventArgs e)
    {

    }

    //  This is the CheckedChanged event of chkselect  
    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
        
            CheckBox chkselect = (CheckBox)sender;
            if (chkselect.Checked == true)
            {
                btnAdd.Enabled = true;
            }

    }
    protected void gdvOwner_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            int index = e.RowIndex;
            DataTable dt_addkhata_delete = new DataTable();
            DataTable dt_khata_delete = (DataTable)Session["dtOwner"];
            dt_addkhata_delete = dt_khata_delete.Clone();
            DataRow dr_delete = dt_addkhata_delete.NewRow();

            dr_delete["mut_no"] = ((Label)gdvOwner.Rows[index].FindControl("lblmutno")).Text;
            dt_addkhata_delete.Rows.Add(dr_delete);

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
                            foreach (DataRow dr_ in dt_khata_delete.Select("mut_no='" + dr_delete["mut_no"] + "'"))
                            {
                                dt_khata_delete.Rows.Remove(dr_);
                                // con.funDeleteRecord(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7_khata", "ccode = '" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "'  and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8 ='" + Convert.ToString(Session["pin8"]) + "' and mut_no='" + dr_delete["mut_no"] + "'", ref dbCommand);

                            }
                            dbTransaction.Commit();
                            gdvOwner.DataSource = dt_khata_delete;
                            gdvOwner.DataBind();
                            Session["dtOwner"] = dt_khata_delete;
                            if(dt_khata_delete.Rows.Count == 0 )
                            {
                                btnAdd.Enabled = false;
                            }
                            else
                            {
                                btnAdd.Enabled = true;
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
                }
                connection.Close();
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
    protected void chkeffect_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOwnerMutNo').style.display = 'block';", true);


            CheckBox chkeffect = (CheckBox)sender;
            if (chkeffect.Checked == true)
            {
                for (int i = 0; i < gdvOwner.Rows.Count; i++)
                    ((CheckBox)gdvOwner.Rows[i].FindControl("chkselect")).Checked = true;
                btnAdd.Enabled = true;
            }
            else
            {
                for (int i = 0; i < gdvOwner.Rows.Count; i++)
                    ((CheckBox)gdvOwner.Rows[i].FindControl("chkselect")).Checked = false;

                gdvOwnerChange.DataSource = null;
                gdvOwnerChange.DataBind();
                Session["OwnerNew"] = null;
                btnAdd.Enabled = false;
                btnSave.Enabled = false;
               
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

    // This is the click event of the button btnAdd.
    // On this button, information selected of owner section is added to gridview for saving. 
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
             // panel of owner section is popped up.
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOwnerMutNo').style.display = 'block';", true);

            // Checked whether gridview gdvOwner has records.
            if (gdvOwner.Rows.Count > 0)
            {
                // Datatble dtOwnerNew is defined. 
                // Create its structure same as datatable in Session["dtOwner"] 
                DataTable dtOwnerNew = ((DataTable)Session["dtOwner"]).Clone();
                // Add column mut_no_new to datatable dtOwnerNew
                dtOwnerNew.Columns.Add("mut_no_new");

                // For loop is iterated for the records of gridview gdvOwner.
                for (int i = 0; i < gdvOwner.Rows.Count; i++)
                {
                    // Checked whether record of current row is checked or not.
                    // If it is checked then information in it is stored in dtOwnerNew.
                    if (((CheckBox)gdvOwner.Rows[i].FindControl("chkSelect")).Checked == true)
                    {
                        DataRow dr = dtOwnerNew.NewRow();
                        dr["fullname"] = ((Label)gdvOwner.Rows[i].FindControl("lblName")).Text;
                        dr["fname"] = ((Label)gdvOwner.Rows[i].FindControl("lblFname")).Text;
                        dr["mname"] = ((Label)gdvOwner.Rows[i].FindControl("lblMname")).Text;
                        dr["lname"] = ((Label)gdvOwner.Rows[i].FindControl("lblLname")).Text;
                        dr["topan_name"] = ((Label)gdvOwner.Rows[i].FindControl("lblTopanName")).Text;
                        dr["khata_no"] = ((Label)gdvOwner.Rows[i].FindControl("lblkhataNo")).Text;
                        dr["mut_no"] = ((Label)gdvOwner.Rows[i].FindControl("lblMutNo")).Text;
                        dr["mut_no_new"] = ((Label)gdvOwner.Rows[i].FindControl("lblMutNo")).Text;
                        dtOwnerNew.Rows.Add(dr);
                    }

                }
                // Checked whether the datatable dtOwnerNew is not null and it contains records.
                if (dtOwnerNew != null && dtOwnerNew.Rows.Count > 0)
                {
                    // Datatable dtOwnerNew is bind to gridview gdvOwnerChange gridview.
                    gdvOwnerChange.DataSource = dtOwnerNew.DefaultView;
                    gdvOwnerChange.DataBind();
                    // dtOwnerNew is assigned to Session["OwnerNew"]
                    Session["OwnerNew"] = dtOwnerNew;
                    // Button of saving information is enabled.
                    btnSave.Enabled = true;
                }
                else
                {
                    // alert message is popped up .
                    string popupScript = "<script language='javascript'>alert('समावेश करण्यासाठी नावे निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
            else
            {
                // Button of saving information is disabled.
                btnSave.Enabled = false;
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

    // This is the click event of the btnSave button.
    // To save the records of mutation number changed in owner section.
    protected void btnSave_Click(object sender, EventArgs e)
    {
        // Try catch block :
        // Here note that Exception occurs in try block and handled in catch block:
        // If a statement in try block raised an exception, then the rest of the try block doesn't execute and controle goes in catch block.
        try
        {
            // Button of saving information is disabled.
            btnSave.Enabled = false;
            // Panel of owner section is popped up.
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOwnerMutNo').style.display = 'block';", true);

            // Connection string is formed
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;


            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                // Connection open
                connection.Open();
                // dbtransactions object declared
                DbTransaction dbTransaction;
                // Transaction begins
                using (dbTransaction = connection.BeginTransaction())
                {
                    // dbCommond object is declared
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        //Gets within which db transaction this db commaond executes 
                        dbCommand.Transaction = dbTransaction;
                        // Specifies the command type is stored procedure.
                        dbCommand.CommandType = CommandType.StoredProcedure;

                        try
                        {
                            // Session["OwnerNew"] is assigned to Datatable dt .
                            DataTable dt = (DataTable)Session["OwnerNew"];
                            // For loop is iterated for the records in datatable dt.
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                // checked wheter the chnaged new muatation number is less than imaganary muatation number(i.e whether it is 100000 0r 5000000) define for village. 
                                if (Convert.ToInt32(((TextBox)gdvOwnerChange.Rows[i].FindControl("grd2textMutNoNew")).Text) < Convert.ToInt32(Session["imaginary_mutno"]))
                                {
                                    // int cnt varible is defined to take count of  selected records is present in processing table of tbl_mutnochange.
                                    int cnt = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "count(*)", "ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and khata_no='" + Convert.ToString(dt.Rows[i]["khata_no"]) + "' and  fname='" + Convert.ToString(dt.Rows[i]["fname"]) + "' and mname='" + Convert.ToString(dt.Rows[i]["mname"]) + "' and lname='" + Convert.ToString(dt.Rows[i]["lname"]) + "' and topan_name='" + Convert.ToString(dt.Rows[i]["topan_name"]) + "' and old_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "'", "");
                                    // If found record count is zero then record is inserted in processing table tbl_mutnochange and tbl_155.
                                    if (cnt == 0)
                                    {
                                        obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", " ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no,fname, mname, lname, topan_name, fullname, section, old_mut_no,new_mut_no", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["khata_no"]) + "' ,'" + Convert.ToString(dt.Rows[i]["fname"]) + "' ,'" + Convert.ToString(dt.Rows[i]["mname"]) + "' ,'" + Convert.ToString(dt.Rows[i]["lname"]) + "' ,'" + Convert.ToString(dt.Rows[i]["topan_name"]) + "','" + Convert.ToString(dt.Rows[i]["fullname"]) + "',1,'" + Convert.ToString(dt.Rows[i]["mut_no"]) + "','" + Convert.ToString(((TextBox)gdvOwnerChange.Rows[i].FindControl("grd2textMutNoNew")).Text) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no,fname, mname, lname, topan_name, fullname, section, old_mut_no,new_mut_no,mut_type,mut_name,time", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["khata_no"]) + "' ,'" + Convert.ToString(dt.Rows[i]["fname"]) + "' ,'" + Convert.ToString(dt.Rows[i]["mname"]) + "' ,'" + Convert.ToString(dt.Rows[i]["lname"]) + "' ,'" + Convert.ToString(dt.Rows[i]["topan_name"]) + "','" + Convert.ToString(dt.Rows[i]["fullname"]) + "',1,'" + Convert.ToString(dt.Rows[i]["mut_no"]) + "','" + Convert.ToString(((TextBox)gdvOwnerChange.Rows[i].FindControl("grd2textMutNoNew")).Text) + "',103,'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    }
                                    else
                                    {
                                        // If found record in processing table tbl_mutnochange and tbl_155 new changed muation number updated in processing table tbl_mutnochange and tbl_155 for selected record.
                                        obj.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "new_mut_no ='" + Convert.ToString(((TextBox)gdvOwnerChange.Rows[i].FindControl("grd2textMutNoNew")).Text) + "'", "ccode='" + (string)Session["ccode"] + "'  and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and khata_no='" + Convert.ToString(dt.Rows[i]["khata_no"]) + "' and  fname='" + Convert.ToString(dt.Rows[i]["fname"]) + "' and mname='" + Convert.ToString(dt.Rows[i]["mname"]) + "' and lname='" + Convert.ToString(dt.Rows[i]["lname"]) + "' and topan_name='" + Convert.ToString(dt.Rows[i]["topan_name"]) + "' and old_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                        obj.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "new_mut_no ='" + Convert.ToString(((TextBox)gdvOwnerChange.Rows[i].FindControl("grd2textMutNoNew")).Text) + "',time=now()", "ccode='" + (string)Session["ccode"] + "'  and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and khata_no='" + Convert.ToString(dt.Rows[i]["khata_no"]) + "' and  fname='" + Convert.ToString(dt.Rows[i]["fname"]) + "' and mname='" + Convert.ToString(dt.Rows[i]["mname"]) + "' and lname='" + Convert.ToString(dt.Rows[i]["lname"]) + "' and topan_name='" + Convert.ToString(dt.Rows[i]["topan_name"]) + "' and old_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                    }
                                }
                                else
                                {
                                    // Button of saving information is made enabled.
                                    btnSave.Enabled = true;
                                    // Alert message is popped up and controle returns to stop execution.
                                    string popupScript = "<script language='javascript'>alert('नविन फेरफार क्रमांक  हा " + Convert.ToInt32(Session["imaginary_mutno"]) + "  पेक्षा लहान क्रमांक टाका .');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                                }

                            }
                            // Checked whether the selected survey number is of big area along with ahawal -1 descripancy. 
                            if (Convert.ToBoolean(Session["allow_big_ah1_cnt"]) == true)
                            {
                                // Record is deleted from tbl_allowbigsurvey_ah1 to revoke the permission given to survey number.

                                obj.funDeleteRecordSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_allowbigsurvey_ah1", "ccode='" + (string)Session["ccode"] + "' and pin= '" + Convert.ToString(Session["pin"]) + "' and pin1= '" + Convert.ToString(Session["pin1"]) + "' and pin2= '" + Convert.ToString(Session["pin2"]) + "' and pin3= '" + Convert.ToString(Session["pin3"]) + "' and pin4= '" + Convert.ToString(Session["pin4"]) + "' and pin5= '" + Convert.ToString(Session["pin5"]) + "' and pin6= '" + Convert.ToString(Session["pin6"]) + "' and pin7= '" + Convert.ToString(Session["pin7"]) + "' and pin8= '" + Convert.ToString(Session["pin8"]) + "' and approval_flag = true ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            // transaction commited to save records in database.
                            dbTransaction.Commit();
                            // alert message is popped up about information save.
                            string popupScript1 = "<script language='javascript'>alert('माहिती साठवली.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                            // Datasource of gdvOwner gridview is made null and bind to it.
                            gdvOwner.DataSource = null;
                            gdvOwner.DataBind();
                            // Datasource of gdvOwnerChange gridview is made null and bind to it.
                            gdvOwnerChange.DataSource = null;
                            gdvOwnerChange.DataBind();
                            // Session varibles value made null
                            Session["dtOwner"] = null;
                            Session["OwnerNew"] = null;
                            // Controles in owner section panel are made disabled.
                            btnAdd.Enabled = false;
                            chklOwnerMutNo.Enabled = false;

                        }
                        catch (Exception ex)
                        {
                            // Here , the object of ExceptionHandling class is instantiated 
                            ExceptionHandling excpt = new ExceptionHandling();
                            // The session state variable UserName is not null is checked
                            if (Session["UserName"] != null)
                                // Error session state is  formed  , if UserName session state variable is  not null
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                //  Error session state is  formed  , if UserName session state variable is  null
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
                            // Formed , Error session state is popuped as alert message.
                            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            // Button of saving information is made enabled.
                            btnSave.Enabled = true;
                        }
                    }
                }
                // Connection closed.
                connection.Close();
            }
        }
        catch (Exception ex)
        {
             // Here , the object of ExceptionHandling class is instantiated 
            ExceptionHandling excpt = new ExceptionHandling();
            // The session state variable UserName is not null is checked
            if (Session["UserName"] != null)
                // Error session state is  formed  , if UserName session state variable is  not null
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                //  Error session state is  formed  , if UserName session state variable is  null
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            // Alert message is popped up.
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void chklOtherRightsMutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOtherRightsMutNo').style.display = 'block';", true);
            pnlchklOtherRightsMutNo.Visible = true;
            string result = Request.Form["__EVENTTARGET"];
            string[] checkedBox = result.Split('$');
            int index = int.Parse(checkedBox[checkedBox.Length - 1]);
            if (chklOtherRightsMutNo.Items[index].Selected)
            {
                DataTable dtOtherRights = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_orights", "distinct tenant_name,mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + chklOtherRightsMutNo.Items[index].Text + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' group by mut_no,tenant_name", "mut_no,tenant_name");
                if (dtOtherRights != null && dtOtherRights.Rows.Count > 0)
                {
                    if ((DataTable)Session["dtOtherRights"] != null)
                    {
                        dtOtherRights.Merge((DataTable)Session["dtOtherRights"]);
                    }
                    Session["dtOtherRights"] = dtOtherRights;
                    gdvOtherRights.DataSource = dtOtherRights.DefaultView.ToTable(true, "tenant_name", "mut_no");
                    gdvOtherRights.DataBind();
                   // btnAddOtherRights.Enabled = true;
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
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void gdvOtherRights_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            int index = e.RowIndex;

            DataTable dt_other_right_delete = (DataTable)Session["dtOtherRights"];
           // dt_addkhata_delete = dt_khata_delete.Clone();
          //  DataRow dr_delete = dt_addkhata_delete.NewRow();

            string mut_no = ((Label)gdvOtherRights.Rows[index].FindControl("lblMutNoOtherRights")).Text;
            //dt_addkhata_delete.Rows.Add(dr_delete);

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
                            foreach (DataRow dr_ in dt_other_right_delete.Select("mut_no='" + mut_no + "'"))
                            {
                                dt_other_right_delete.Rows.Remove(dr_);
                            }
                            dbTransaction.Commit();
                            gdvOtherRights.DataSource = dt_other_right_delete;
                            gdvOtherRights.DataBind();
                            Session["dtOtherRights"] = dt_other_right_delete;
                            if (dt_other_right_delete.Rows.Count == 0)
                            {
                                btnAddOtherRights.Enabled = false;
                            }
                            else
                            {
                                btnAddOtherRights.Enabled = true;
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
                }
                connection.Close();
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
    protected void btnAddOtherRights_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOtherRightsMutNo').style.display = 'block';", true);
            if (gdvOtherRights.Rows.Count > 0)
            {
                DataTable dtOtherRightsNew = ((DataTable)Session["dtOtherRights"]).Clone();
                dtOtherRightsNew.Columns.Add("mut_no_new");
                for (int i = 0; i < gdvOtherRights.Rows.Count; i++)
                {
                    if (((CheckBox)gdvOtherRights.Rows[i].FindControl("chkSelectotherrights")).Checked == true)
                    {
                        DataRow dr = dtOtherRightsNew.NewRow();
                        dr["tenant_name"] = ((Label)gdvOtherRights.Rows[i].FindControl("lblTapshil")).Text;
                        dr["mut_no"] = ((Label)gdvOtherRights.Rows[i].FindControl("lblMutNoOtherRights")).Text;
                        dr["mut_no_new"] = ((Label)gdvOtherRights.Rows[i].FindControl("lblMutNoOtherRights")).Text;
                        dtOtherRightsNew.Rows.Add(dr);
                    }

                }
                if (dtOtherRightsNew != null && dtOtherRightsNew.Rows.Count > 0)
                {
                    gdvOtherRightsChanges.DataSource = dtOtherRightsNew.DefaultView;
                    gdvOtherRightsChanges.DataBind();
                    Session["OtherRightsNew"] = dtOtherRightsNew;
                    btnSaveOtherRights.Enabled = true;
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('समावेश करण्यासाठी इतर अधिकारातील तपशील निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
            else
            {
                btnSaveOtherRights.Enabled = false;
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
    protected void chkselectotherrights_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkselect = (CheckBox)sender;
        if (chkselect.Checked == true)
        {
             btnAddOtherRights.Enabled = true;
        }
    }
    protected void chkeffectotherrights_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOtherRightsMutNo').style.display = 'block';", true);


            CheckBox chkeffect = (CheckBox)sender;
            if (chkeffect.Checked == true)
            {

                for (int i = 0; i < gdvOtherRights.Rows.Count; i++)
                    ((CheckBox)gdvOtherRights.Rows[i].FindControl("chkselectotherrights")).Checked = true;
                btnAddOtherRights.Enabled = true;
            }
            else
            {
                for (int i = 0; i < gdvOtherRights.Rows.Count; i++)
                    ((CheckBox)gdvOtherRights.Rows[i].FindControl("chkselectotherrights")).Checked = false;

                gdvOtherRightsChanges.DataSource = null;
                gdvOtherRightsChanges.DataBind();
                Session["OtherRightsNew"] = null;
                btnAddOtherRights.Enabled = false;
                btnSaveOtherRights.Enabled = false;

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
    protected void btnSaveOtherRights_Click(object sender, EventArgs e)
    {
        try
        {
            btnSaveOtherRights.Enabled = false;
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOtherRightsMutNo').style.display = 'block';", true);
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
                            DataTable dt = (DataTable)Session["OtherRightsNew"];
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                if (Convert.ToInt32(((TextBox)gdvOtherRightsChanges.Rows[i].FindControl("txtMutNoOtherRightsNew")).Text) < Convert.ToInt32(Session["imaginary_mutno"]))
                                {
                                    int cnt = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "count(*)", "ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and fullname='" + Convert.ToString(dt.Rows[i]["tenant_name"]) + "'  and old_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "'", "");
                                    if (cnt == 0)
                                    {
                                        obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", " ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,fullname, section, old_mut_no,new_mut_no", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["tenant_name"]) + "',2,'" + Convert.ToString(dt.Rows[i]["mut_no"]) + "','" + Convert.ToString(((TextBox)gdvOtherRightsChanges.Rows[i].FindControl("txtMutNoOtherRightsNew")).Text) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,fullname, section, old_mut_no,new_mut_no,mut_type,mut_name,time", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(dt.Rows[i]["tenant_name"]) + "',2,'" + Convert.ToString(dt.Rows[i]["mut_no"]) + "','" + Convert.ToString(((TextBox)gdvOtherRightsChanges.Rows[i].FindControl("txtMutNoOtherRightsNew")).Text) + "',103,'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    }
                                    else
                                    {
                                        obj.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "new_mut_no ='" + Convert.ToString(((TextBox)gdvOtherRightsChanges.Rows[i].FindControl("txtMutNoOtherRightsNew")).Text) + "'", "ccode='" + (string)Session["ccode"] + "'  and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and fullname='" + Convert.ToString(dt.Rows[i]["tenant_name"]) + "'  and old_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                        obj.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "new_mut_no ='" + Convert.ToString(((TextBox)gdvOtherRightsChanges.Rows[i].FindControl("txtMutNoOtherRightsNew")).Text) + "',time=now()", "ccode='" + (string)Session["ccode"] + "'  and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and fullname='" + Convert.ToString(dt.Rows[i]["tenant_name"]) + "'  and old_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                    }

                                }
                                else
                                {
                                    btnSaveOtherRights.Enabled = true;
                                    string popupScript = "<script language='javascript'>alert('नविन फेरफार क्रमांक  हा " + Convert.ToInt32(Session["imaginary_mutno"]) + "  पेक्षा लहान क्रमांक टाका .');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                                }

                            }
                            if (Convert.ToBoolean(Session["allow_big_ah1_cnt"]) == true)
                            {
                                obj.funDeleteRecordSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_allowbigsurvey_ah1", "ccode='" + (string)Session["ccode"] + "' and pin= '" + Convert.ToString(Session["pin"]) + "' and pin1= '" + Convert.ToString(Session["pin1"]) + "' and pin2= '" + Convert.ToString(Session["pin2"]) + "' and pin3= '" + Convert.ToString(Session["pin3"]) + "' and pin4= '" + Convert.ToString(Session["pin4"]) + "' and pin5= '" + Convert.ToString(Session["pin5"]) + "' and pin6= '" + Convert.ToString(Session["pin6"]) + "' and pin7= '" + Convert.ToString(Session["pin7"]) + "' and pin8= '" + Convert.ToString(Session["pin8"]) + "' and approval_flag = true ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }

                            dbTransaction.Commit();
                            string popupScript1 = "<script language='javascript'>alert('माहिती साठवली.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);


                            gdvOtherRights.DataSource = null;
                            gdvOtherRights.DataBind();
                            gdvOtherRightsChanges.DataSource = null;
                            gdvOtherRightsChanges.DataBind();
                            Session["dtOtherRights"] = null;
                            Session["OtherRightsNew"] = null;
                            btnAddOtherRights.Enabled = false;
                            chklOtherRightsMutNo.Enabled = false;

                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                           // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
                            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                }
                connection.Close();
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
    protected void btnbackOtherRights_Click(object sender, EventArgs e)
    {
        try
        {
          
            pnlchklOtherRightsMutNo.Visible = false;
            pnlOptions.Visible = true;
            pnlSurveySelection.Visible = true;
            btnOwnerMutNoCorrection.Enabled = true;
            btnOtherRightsMutNoCorrection.Enabled = true;
            btnHistoryMutNoCorrection.Enabled = true;
            txtsurvey.Enabled = true;
            gdvOtherRights.DataSource = null;
            gdvOtherRights.DataBind();
            gdvOtherRightsChanges.DataSource = null;
            gdvOtherRightsChanges.DataBind();
            Session["dtOtherRights"] = null;
            Session["OtherRightsNew"] = null;
            btnAddOtherRights.Enabled = false;
            btnSaveOtherRights.Enabled = false;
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
    protected void chklHistoryMutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklHistoryMutNo').style.display = 'block';", true);
            pnlchklHistoryMutNo.Visible = true;
            string result = Request.Form["__EVENTTARGET"];
            string[] checkedBox = result.Split('$');
            int index = int.Parse(checkedBox[checkedBox.Length - 1]);
            DataTable dtHistoryDelete = new DataTable();
            if (chklHistoryMutNo.Items[index].Selected)
            {
                btnSaveDelete.Enabled = true;
                if ((DataTable)Session["dtHistoryDelete"] == null)
                {
                    dtHistoryDelete.Columns.Add("mut_no");
                }
                else
                {
                    dtHistoryDelete.Merge((DataTable)Session["dtHistoryDelete"]);
                }

                DataRow dr = dtHistoryDelete.NewRow();
                dr["mut_no"] = chklHistoryMutNo.Items[index].Value;
                dtHistoryDelete.Rows.Add(dr);
                Session["dtHistoryDelete"] = dtHistoryDelete;
                }
            else
            {
                if (chklHistoryMutNo.Items[index].Selected == false)
                {
                    if ((DataTable)Session["dtHistoryDelete"] != null)
                    {
                        dtHistoryDelete = (DataTable)Session["dtHistoryDelete"];

                        foreach (DataRow dr in dtHistoryDelete.Select("mut_no='" + chklHistoryMutNo.Items[index].Value + "'"))
                        {
                            dtHistoryDelete.Rows.Remove(dr);
                        }
                        Session["dtHistoryDelete"] = dtHistoryDelete;
                    }
                    if (dtHistoryDelete.Rows.Count == 0)
                    {
                        btnSaveDelete.Enabled = false;
                    }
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
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnAddHistroy_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtHistoryNewMutNO = new DataTable();
            if (Session["dtHistoryNewMutNO"] == null)
            {
                dtHistoryNewMutNO.Columns.Add("mut_no_new");
            }
            else
            {
                dtHistoryNewMutNO = (DataTable)Session["dtHistoryNewMutNO"];
            }

            if (Convert.ToInt32(txtHistoryMutNoNew.Text) < Convert.ToInt32(Session["imaginary_mutno"]))
            {

                DataRow dr = dtHistoryNewMutNO.NewRow();
                dr["mut_no_new"] = txtHistoryMutNoNew.Text;
                dtHistoryNewMutNO.Rows.Add(dr);
                Session["dtHistoryNewMutNO"] = dtHistoryNewMutNO;

                if (dtHistoryNewMutNO != null)
                {
                    pnlgdvHistory.Visible = true;
                    gdvHistory.Visible = true;
                    gdvHistory.DataSource = dtHistoryNewMutNO.DefaultView.ToTable(true, "mut_no_new");
                    gdvHistory.DataBind();
                    Session["dtHistoryNewMutNO"] = dtHistoryNewMutNO.DefaultView.ToTable(true, "mut_no_new");
                    btnSaveAdd.Enabled = true;
                    txtHistoryMutNoNew.Text = string.Empty;
                }
            }
            else
            {
                btnAddHistroy.Enabled = true;
                string popupScript = "<script language='javascript'>alert('नविन फेरफार क्रमांक  हा " + Convert.ToInt32(Session["imaginary_mutno"]) + "  पेक्षा लहान क्रमांक टाका .');</script>";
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
            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }


    }
    protected void txtHistoryMutNoNew_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtHistoryMutNoNew.Text.Trim() != "")
            {
                btnAddHistroy.Enabled = true;
               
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
    protected void gdvHistory_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            int index = e.RowIndex;

            DataTable dt_History_add_delete = (DataTable)Session["dtHistoryNewMutNO"];
            // dt_addkhata_delete = dt_khata_delete.Clone();
            //  DataRow dr_delete = dt_addkhata_delete.NewRow();

            string mut_no_new = ((Label)gdvHistory.Rows[index].FindControl("lblMutNoHistory")).Text;
            //dt_addkhata_delete.Rows.Add(dr_delete);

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
                            foreach (DataRow dr_ in dt_History_add_delete.Select("mut_no_new='" + mut_no_new + "'"))
                            {
                                dt_History_add_delete.Rows.Remove(dr_);
                            }
                            dbTransaction.Commit();
                            gdvHistory.DataSource = dt_History_add_delete;
                            gdvHistory.DataBind();
                            Session["dtHistoryNewMutNO"] = dt_History_add_delete;
                            if (dt_History_add_delete.Rows.Count == 0)
                            {
                                btnSaveAdd.Enabled = false;
                            }
                            else
                            {
                                btnSaveAdd.Enabled = true;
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
                }
                connection.Close();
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
    protected void btnSaveDelete_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["dtHistoryDelete"] != null && ((DataTable)Session["dtHistoryDelete"]).Rows.Count > 0)
            {
                btnSaveDelete.Enabled = false;
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklHistoryMutNo').style.display = 'block';", true);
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
                            try
                            {
                                DataTable dt = (DataTable)Session["dtHistoryDelete"];
                                DataTable dt_rebind = (DataTable)Session["dt_HistoryMutNo"];
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    int cnt = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "count(*)", "ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'  and old_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "' and section=3", "");
                                    //Convert.ToString(((Label)gdvHistory.Rows[i].FindControl("lblMutNoHistory")).Text)
                                    if (cnt == 0)
                                    {
                                        obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,section,old_mut_no", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "',3,'" + Convert.ToString(dt.Rows[i]["mut_no"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,section,old_mut_no,mut_type,mut_name,time", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "',3,'" + Convert.ToString(dt.Rows[i]["mut_no"]) + "',103,'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    }
                                    else
                                    {
                                        obj.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "old_mut_no ='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "'", "ccode='" + (string)Session["ccode"] + "'  and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and old_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "' and section=3", ref dbCommand, Convert.ToString(Session["UserName"]));
                                        obj.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "old_mut_no ='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "',time=now()", "ccode='" + (string)Session["ccode"] + "'  and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and old_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no"]) + "' and section=3", ref dbCommand, Convert.ToString(Session["UserName"]));
                                    }
                                }
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    foreach (DataRow dr in dt_rebind.Select("mutation_no='" + dt.Rows[i]["mut_no"] + "'"))
                                    {
                                        dt_rebind.Rows.Remove(dr);
                                    }
                                }
                                chklHistoryMutNo.Items.Clear();
                                for (int i = 0; i < dt_rebind.Rows.Count; i++ )
                                {
                                    chklHistoryMutNo.Items.Add(dt_rebind.Rows[i][0].ToString());
                                }

                                Session["dt_HistoryMutNo"] = dt_rebind;

                                //int count = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "count(*)", "ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and mut_type='103' and  mut_name='कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती'", "");
                                //if (count == 0)
                                //{
                                //    obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_type,mut_name", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "',103,'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                //    obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,section,old_mut_no,mut_type,mut_name,time", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "',3,'" + Convert.ToString(dt.Rows[i]["mut_no"]) + "',103,'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                //}


                                if (Convert.ToBoolean(Session["allow_big_ah1_cnt"]) == true)
                                {
                                    obj.funDeleteRecordSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_allowbigsurvey_ah1", "ccode='" + (string)Session["ccode"] + "' and pin= '" + Convert.ToString(Session["pin"]) + "' and pin1= '" + Convert.ToString(Session["pin1"]) + "' and pin2= '" + Convert.ToString(Session["pin2"]) + "' and pin3= '" + Convert.ToString(Session["pin3"]) + "' and pin4= '" + Convert.ToString(Session["pin4"]) + "' and pin5= '" + Convert.ToString(Session["pin5"]) + "' and pin6= '" + Convert.ToString(Session["pin6"]) + "' and pin7= '" + Convert.ToString(Session["pin7"]) + "' and pin8= '" + Convert.ToString(Session["pin8"]) + "' and approval_flag = true ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }
                                dbTransaction.Commit();
                                string popupScript = "<script language='javascript'>alert('माहिती साठवली.');</script>";

                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);


                                

                                
                                   //   //+ "  " + ds.Tables[0].Rows[cnt][1].ToString());
                               


                              //  gdvHistory.DataSource = null;
                                //gdvHistory.DataBind();
                                Session["dtHistoryDelete"] = null;
                              //  Session["dtHistoryNewMutNO"] = null;
                                btnSaveDelete.Enabled = false;
                               // btnAddHistroy.Enabled = false;
                               // chklHistoryMutNo.Enabled = false;
                               // btnSaveAdd.Enabled = false;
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
                    }
                    connection.Close();
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('इतर फेरफार क्रमांकातील फेरफार क्रमांक कमी करण्यासाठी निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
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
    protected void btnSaveAdd_Click(object sender, EventArgs e)
    {
        try
        {
            btnSave.Enabled = false;
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklHistoryMutNo').style.display = 'block';", true);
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
                        try
                        {
                            DataTable dt = (DataTable)Session["dtHistoryNewMutNO"];
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                int cnt = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "count(*)", "ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'  and new_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no_new"]) + "' and section=4", "");
                                //Convert.ToString(((Label)gdvHistory.Rows[i].FindControl("lblMutNoHistory")).Text)
                                if (cnt == 0)
                                {
                                    obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,section,new_mut_no", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "',4,'" + Convert.ToString(dt.Rows[i]["mut_no_new"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,section,new_mut_no,mut_type,mut_name,time", "'" + (string)Session["ccode"] + "', '" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "',4,'" + Convert.ToString(dt.Rows[i]["mut_no_new"]) + "',103,'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }
                                else
                                {
                                    obj.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_mutnochange", "new_mut_no ='" + Convert.ToString(dt.Rows[i]["mut_no_new"]) + "'", "ccode='" + (string)Session["ccode"] + "'  and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and new_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no_new"]) + "' and section=4", ref dbCommand, Convert.ToString(Session["UserName"]));
                                    obj.funUpdateMutTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_155", "new_mut_no ='" + Convert.ToString(dt.Rows[i]["mut_no_new"]) + "',time=now()", "ccode='" + (string)Session["ccode"] + "'  and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and new_mut_no='" + Convert.ToString(dt.Rows[i]["mut_no_new"]) + "' and section=4", ref dbCommand, Convert.ToString(Session["UserName"]));
                                }
                            }

                            if (Convert.ToBoolean(Session["allow_big_ah1_cnt"]) == true)
                            {
                                obj.funDeleteRecordSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_allowbigsurvey_ah1", "ccode='" + (string)Session["ccode"] + "' and pin= '" + Convert.ToString(Session["pin"]) + "' and pin1= '" + Convert.ToString(Session["pin1"]) + "' and pin2= '" + Convert.ToString(Session["pin2"]) + "' and pin3= '" + Convert.ToString(Session["pin3"]) + "' and pin4= '" + Convert.ToString(Session["pin4"]) + "' and pin5= '" + Convert.ToString(Session["pin5"]) + "' and pin6= '" + Convert.ToString(Session["pin6"]) + "' and pin7= '" + Convert.ToString(Session["pin7"]) + "' and pin8= '" + Convert.ToString(Session["pin8"]) + "' and approval_flag = true ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            dbTransaction.Commit();
                            string popupScript = "<script language='javascript'>alert('माहिती साठवली.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            gdvHistory.DataSource = null;
                            gdvHistory.DataBind();
                            Session["dtHistoryAdd"] = null;
                            Session["dtHistoryNewMutNO"] = null;
                            btnSaveDelete.Enabled = false;
                            btnAddHistroy.Enabled = false;
                            btnSaveAdd.Enabled = false;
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
                }
                connection.Close();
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
    protected void btnbackHistory_Click(object sender, EventArgs e)
    {
        try
        {

            pnlchklHistoryMutNo.Visible = false;
            pnlchklHistoryMutNoScroll.Visible = false;
            chklHistoryMutNo.Visible = false;
            pnlgdvHistory.Visible = false;
            pnlSurveySelection.Visible = true;
            pnlOptions.Visible = true;
            btnOwnerMutNoCorrection.Enabled = true;
            btnOtherRightsMutNoCorrection.Enabled = true;
            btnHistoryMutNoCorrection.Enabled = true;
            txtsurvey.Enabled = true;
            gdvHistory.DataSource = null;
            gdvHistory.DataBind();
            Session["dtHistoryNewMutNO"] = null;
            Session["dtHistoryDelete"] = null;
            btnAddHistroy.Enabled = false;
            btnSaveDelete.Enabled = false;
         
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
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Session["allow_big_ah1_cnt"] = false;
        btnSearchSurveyNo.Enabled = true;
        BtnCharSurveyNoSearch.Enabled = true;
        btnOwnerMutNoCorrection.Enabled = false;
        btnOtherRightsMutNoCorrection.Enabled = false;
        btnHistoryMutNoCorrection.Enabled = false;
        btnCancel.Enabled = true;
    }


    private void createTbl(ref DataTable TableName, string colName, int Number_cols)
    {
        try
        {
            //[-- this function is to create table --]
            string[] strSplitArr = colName.Split(',');
            TableName.Columns.Clear();
            for (int i = 0; i < Number_cols; i++)
                TableName.Columns.Add(strSplitArr[i]);
            TableName.AcceptChanges();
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