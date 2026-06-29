using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using NIC.WebLMISLibrary;
using Npgsql;
using System.Data.Common;
using System.ComponentModel;
using System.Reflection;

public partial class pgSurveyExchange : System.Web.UI.Page
{
    clsCommonFunction objFun ;
    clsSurveyExchange objSurveyExchange ;    
    clscommonfunedit objedit ;

    clsValidInput objvalidip = new clsValidInput();

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         objFun = new clsCommonFunction((clsUser)Session["User"]);
         objSurveyExchange = new clsSurveyExchange((clsUser)Session["User"]);
         objedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try {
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
        if (!IsPostBack)
        {
            if (Session["DataBaseName"] != null)

                if (Session["SchemaName"] != null)

                    if (Session["ccode"] != null)
                    {
                        hfVillageName.Value = Convert.ToString(Session["villagename"]);                  
                    }
            if (Session["MutationDetail"] != null)
            {
                hfMut_No.Value = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                hdfMutType.Value = Convert.ToString(Session["MutationDetail"]).Split('#')[1];
            }

            lblmutype.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[2];
            lblMutNo.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
        }
        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void btnprev_Click(object sender, EventArgs e)
    {
        Response.Redirect("utility_pgselectMutation.aspx");
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        pnlShowDeal.Visible = false;
        grdSurvey1.DataSource = null;
        grdSurvey1.DataBind();
        grdSurvey2.DataSource = null;
        grdSurvey2.DataBind();        
        btnsave.Enabled = false;
        btnsave_btm.Enabled = false;
        btnReport6.Enabled = false;
        btnreport6d.Enabled = false;
        txtdeal.Text = "";
        txtSurvey1.Text = "";
        txtSurvey2.Text = "";
    }
    protected void btnreport6d_Click(object sender, EventArgs e)
    {
        OpenNewWindow("repo_Report_6D.aspx");
    }

    public void OpenNewWindow(string url)
    {
        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", String.Format("window.open('{0}')", url), true);
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        //string userExist = objedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
        //if (Convert.ToUInt32(userExist) == 0)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);
        //    return;
        //}
        try { 
        DataTable dt = new DataTable();
        createTable(ref dt, "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        int rno = 0;
        int r1 = 0;
        int rowcount = grdSurvey1.Rows.Count;
        CheckBox chk;
        while (rowcount > 0)
        {
            chk = (CheckBox)grdSurvey1.Rows[rno].FindControl("CheckBox1");
            if (chk.Checked == true)
            {
                DataRow dr = dt.NewRow();
                dr["ccode"] = Convert.ToString(Session["ccode"]);
                dr["pin"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin")).Text;
                dr["pin1"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin1")).Text;
                dr["pin2"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin2")).Text;
                dr["pin3"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin3")).Text;
                dr["pin4"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin4")).Text;
                dr["pin5"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin5")).Text;
                dr["pin6"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin6")).Text;
                dr["pin7"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin7")).Text;
                dr["pin8"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin8")).Text;
                dt.Rows.Add(dr);
                break;
            }
            rno++;
            rowcount--;
            chk = null;
        }

        rno = 0;
        r1 = 0;
        rowcount = grdSurvey2.Rows.Count;
        CheckBox chk1;
        while (rowcount > 0)
        {
            chk1 = (CheckBox)grdSurvey2.Rows[rno].FindControl("CheckBox1");
            if (chk1.Checked == true)
            {
                DataRow dr = dt.NewRow();
                dr["ccode"] = Convert.ToString(Session["ccode"]);
                dr["pin"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin")).Text;
                dr["pin1"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin1")).Text;
                dr["pin2"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin2")).Text;
                dr["pin3"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin3")).Text;
                dr["pin4"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin4")).Text;
                dr["pin5"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin5")).Text;
                dr["pin6"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin6")).Text;
                dr["pin7"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin7")).Text;
                dr["pin8"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin8")).Text;
                dt.Rows.Add(dr);
                break;
            }
            rno++;
            rowcount--;
            chk = null;
        }
        if (txtdeal.Text.Trim().Replace("	", "") != "")
        {
            try
            {
                if (dt.Rows.Count != 2)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = "सर्वे नंबर निवडा ";
                    return;
                }

                #region [---Check Survey---]

                int flag_1_3_10 = 0, flag_all_dup = 0, flag_pk_dup = 0, flag_DI = 0, flag_Othr_Rpt = 0;

                string rpt_othr = string.Empty, rpt_names = string.Empty, DBATool = string.Empty;

                string wrongEffects_pending_mutations = objFun.funCheckMutationOnSurvey_WithWrongEffects(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]));
                if (wrongEffects_pending_mutations != "0")
                {
                    string popupScript = "alert('सदर सर्व्हे क्रमांकावर मंडळ अधिकारी यांचे मार्फत यापूर्वीचा फेरफार (" + wrongEffects_pending_mutations + ") योग्यरित्या प्रमाणित न झाल्याचा शेरा नमूद असल्यामुळे या सर्व्हे क्रमांकावर फेरफार तो पर्यंत घेता येणार नाही जोपर्यंत या सर्व्हे क्रमांकावर ग्राम महसूल अधिकारी यांचे द्वारा दुरुस्तीची कारवाई केली जात नाही. दुरुस्तीची कारवाई पूर्ण झाले नंतर सदर सर्व्हे क्रमांक फेरफार घेण्यासाठी उपलब्ध होईल याची कृपया नोंद घ्यावी.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    grdSurvey1.DataSource = null;
                    grdSurvey1.DataBind();
                    grdSurvey2.DataSource = null;
                    grdSurvey2.DataBind();
                    return;
                } 

                string ODU_pending_mutations = objFun.funCheckMutationOnSurvey_ODU(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]));
                if (ODU_pending_mutations != "0")
                {
                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + ODU_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    grdSurvey1.DataSource = null;
                    grdSurvey1.DataBind();
                    grdSurvey2.DataSource = null;
                    grdSurvey2.DataBind();
                    return;
                }
                string Edit_pending_mutations = objFun.funCheckMutationOnSurvey_Edit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]));
                if (Edit_pending_mutations != "0")
                {
                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + Edit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    grdSurvey1.DataSource = null;
                    grdSurvey1.DataBind();
                    grdSurvey2.DataSource = null;
                    grdSurvey2.DataBind();
                    return;
                }
                string ReEdit_pending_mutations = objFun.funCheckMutationOnSurvey_ReEdit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]));
                if (ReEdit_pending_mutations != "0")
                {
                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + ReEdit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    grdSurvey1.DataSource = null;
                    grdSurvey1.DataBind();
                    grdSurvey2.DataSource = null;
                    grdSurvey2.DataBind();
                    return;
                }

                string restricted_types = objFun.funCheckSurveyType(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dt, Convert.ToString(Session["ccode"]));

                if (restricted_types == "1cBlocked")
                {
                    string popupScript = "alert('सदर सर्वे हा निर्बंधित सत्ताप्रकारातील असून सदर सर्वे वर फेरफार घेण्याआधी तत्सम अधिकाऱ्याची परवानगी घ्यावी अथवा M.L.R.C. प्रमाणे योग्य ती कार्यवाही करावी.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    return;

                }

                string str = objFun.funCheckUnit(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", dt, Convert.ToString(Session["ccode"]));

                if (str != "")
                {
                    string popupScript = "alert('" + str + "');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    return;
                }

                str = objFun.funCheckArea(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", dt, Convert.ToString(Session["ccode"]), Convert.ToInt64(Session["imaginary_mutno"]));

                if (str != "")
                {
                    string popupScript = "alert('" + str + "');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    return;
                }

                str = objFun.funCheckAhwal1NTimes(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", dt, Convert.ToString(Session["ccode"]));

                if (str != "")
                {
                    string popupScript = "alert('" + str + "');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                    return;
                }

                dt = objFun.funCheckSurvey(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_check_survey", dt, Convert.ToString(Session["ccode"]), Convert.ToInt32(hfMut_No.Value), hdfMutType.Value);

                Session["dt_chk_survey"] = dt;
                if (dt.Rows.Count > 0)
                {
                    //string popupScript = " window.open('rpt_survey_chk.aspx')";
                    //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                    foreach (DataRow dr in dt.Rows)
                    {
                        if (Convert.ToString(dr["report1"]) == "True" )
                        {
                            
                            if (Convert.ToString(dr["report1"]) == "True") rpt_names = "अहवाल - १,";
                           
                            hfRptName.Value = rpt_names.Trim(',');
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('  या ७/१२ वरील गाव नमुना ७ चे क्षेत्र व खातेदार यांचे एकूण क्षेत्र यामध्ये खूपच तफावत आहे - कदाचीत नमुना ७ चे क्षेत्र हे योग्य भरले आहे (क्षेत्र व एकक) परंतु खातेदाराचे क्षेत्र हे चौरस मीटर मध्ये नमूद आहे. यामुळे सदर ७/१२ इ-फेरफार मध्ये फेरफारा साठी घेण्या अगोदर अहवाल-१ दुरुस्तीचा १५५ कलम खाली फेरफार घेऊन योग्य त्या क्षेत्राच्या दुरुस्त्या पूर्ण कराव्यात.');", true);
                            return;

                        }
                        if (  Convert.ToString(dr["report5"]) == "True" || Convert.ToString(dr["report7"]) == "True" || Convert.ToString(dr["report10"]) == "True")
                        {
                            flag_1_3_10 = 1;                            
                            if (Convert.ToString(dr["report5"]) == "True") rpt_names = "अहवाल - ५ ,";
                            if (Convert.ToString(dr["report7"]) == "True") rpt_names = "अहवाल - ७ ,";
                            if (Convert.ToString(dr["report10"]) == "True") rpt_names = "अहवाल - १०,";
                            hfRptName.Value = rpt_names.Trim(',');
                        }

                        if (Convert.ToString(dr["f7_all_duplicate"]) == "True" || Convert.ToString(dr["f7a_all_duplicate"]) == "True" || Convert.ToString(dr

    ["f7k_all_duplicate"]) == "True" || Convert.ToString(dr["hd_all_duplicate"]) == "True" || Convert.ToString(dr["f8a_all_duplicate"]) == "True" ||

    Convert.ToString(dr["f7_orights_all_duplicate"]) == "True" || Convert.ToString(dr["f7_mut_no_all_duplicate"]) == "True")
                        {
                            flag_all_dup = 1;
                            DBATool = System.Configuration.ConfigurationManager.AppSettings["AllDup"];
                        }

                        if (Convert.ToString(dr["f7_pk_duplicate"]) == "True" || Convert.ToString(dr["f7a_pk_duplicate"]) == "True" || Convert.ToString(dr

    ["f7k_pk_duplicate"]) == "True" || Convert.ToString(dr["hd_pk_duplicate"]) == "True" || Convert.ToString(dr["f8a_pk_duplicate"]) == "True" ||

    Convert.ToString(dr["f7_orights_pk_duplicate"]) == "True" || Convert.ToString(dr["f7_mut_no_pk_duplicate"]) == "True")
                        {
                            flag_pk_dup = 1;
                            DBATool = System.Configuration.ConfigurationManager.AppSettings["PKDup"];
                        }

                        if (Convert.ToString(dr["f7_data_integrity"]) == "True" || Convert.ToString(dr["f7a_data_integrity"]) == "True" || Convert.ToString(dr

    ["f7k_data_integrity"]) == "True")
                        {
                            flag_DI = 1;
                            DBATool = System.Configuration.ConfigurationManager.AppSettings["DI"];
                        }

                        hfDBATool.Value = DBATool.Trim(',');

                        if (Convert.ToString(dr["report2"]) == "True" || Convert.ToString(dr["report4"]) == "True" || Convert.ToString(dr["report5"]) == "True" ||

    Convert.ToString(dr["report6"]) == "True" || Convert.ToString(dr["report7"]) == "True" || Convert.ToString(dr["report8"]) == "True" || Convert.ToString(dr

    ["report9"]) == "True" || Convert.ToString(dr["report11"]) == "True" || Convert.ToString(dr["report12"]) == "True" || Convert.ToString(dr["report13"]) == "True"

    || Convert.ToString(dr["report14"]) == "True")
                        {
                            flag_Othr_Rpt = 1;
                            if (Convert.ToString(dr["report2"]) == "True") rpt_othr = "अहवाल - २,";
                            if (Convert.ToString(dr["report4"]) == "True") rpt_othr = "अहवाल - ४,";
                            if (Convert.ToString(dr["report5"]) == "True") rpt_othr = "अहवाल - ५,";
                            if (Convert.ToString(dr["report6"]) == "True") rpt_othr = "अहवाल - ६,";
                            if (Convert.ToString(dr["report7"]) == "True") rpt_othr = "अहवाल - ७,";
                            if (Convert.ToString(dr["report8"]) == "True") rpt_othr = "अहवाल - ८,";
                            if (Convert.ToString(dr["report9"]) == "True") rpt_othr = "अहवाल - ९,";
                            if (Convert.ToString(dr["report11"]) == "True") rpt_othr = "अहवाल - ११,";
                            if (Convert.ToString(dr["report12"]) == "True") rpt_othr = "अहवाल - १२,";
                            if (Convert.ToString(dr["report13"]) == "True") rpt_othr = "अहवाल - १३,";
                            if (Convert.ToString(dr["report14"]) == "True") rpt_othr = "अहवाल - १४,";
                            hfOther.Value = rpt_othr.Trim(',');
                        }
                    }
                }

                #endregion

                //if (true)
                //{
                //if (flag_1_3_10 == 0 && flag_all_dup == 0 && flag_pk_dup == 0 && flag_DI == 0)
                //{
                    //--By Ar on 17/11/2014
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

                                    //  if (hfOperation.Value == "N")
                                    // {
                                    DataTable dtExchangeSurvey_table = new DataTable();
                                    ExchangeSurvey_table(ref dtExchangeSurvey_table);
                                    //Set lock
                                    objFun.funReturnstring_forUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", Convert.ToString(Session["ccode"]), ref dbCommand);
                                
                                    bool status = objSurveyExchange.funInsertSurveyExchange(Convert.ToString(Session["DataBaseName"]).ToString(), Convert.ToString(Session["SchemaName"]).ToString(), dt, dtExchangeSurvey_table, Convert.ToString(Session["UserName"]), ref lblMessage, ref dbCommand);

                                    //delete html712
                                    clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), dt);
                              
                                    if (status)
                                    {

                                        objFun.updateMutationNO(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(hfMut_No.Value), Convert.ToString(Session["UserName"]), ref dbCommand);
                                        //Release lock and set mut_no_flag to 1
                                        objFun.setMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T", ref dbCommand);
                                       
                                        grdSurvey1.DataSource = null;
                                        grdSurvey1.DataBind();
                                        grdSurvey2.DataSource = null;
                                        grdSurvey2.DataBind();
                                        txtdeal.Text = "";
                                        lblDealdetails.Text = "";
                                        txtSurvey1.Text = "";
                                        txtSurvey2.Text = "";
                                        btnsave.Enabled = false;
                                        btnsave_btm.Enabled = false;
                                        btnShow1.Enabled = false;
                                        btnShow2.Enabled = false;
                                        dbCommand.Transaction.Commit();
                                    }
                                    else
                                    {
                                        dbCommand.Transaction.Rollback();
                                        return;
                                    }
                                    btnreport6d.Enabled = true;
                                    btnReport6.Enabled = true;
                                    btnprev.Enabled = true;
                                    btnCancel.Enabled = false;
                                    btnCancel_btm.Enabled = false;
                                    btn_show.Enabled = false;
                                    txtdeal.Enabled = false;
                                    lblMessage.Visible = true;                                   
                                    if (Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid"] != null)
                                        Cache.Remove(Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid");
                                }
                                catch (NpgsqlException x)
                                {
                                    if (x.Code == "55P03")
                                    {
                                        string popupscript = "alert('* सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.' )";
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                                    }
                                    else
                                    {
                                        string popupscript = "alert('" + x.Message.Replace("'", " ") + "' )";
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                                    }
                                    dbTransaction.Rollback();
                                    ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                                    if (Session["UserName"] != null)
                                        error = excpt.Setex(x, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                                    else
                                        error = excpt.Setex(x, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                                }

                                catch (Exception ex)
                                {
                                    dbCommand.Transaction.Rollback();
                                    ExceptionHandling excpt = new ExceptionHandling();  string error="";
                                    if (Session["UserName"] != null)
                                         error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                    else
                                         error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                    lblMessage.Visible = true;
                                    lblMessage.Text = ex.Message; //"Select Survey Numbers related to Owner selected : "+ ex.Message;
                                    return;
                                }
                            }
                        }
                        connection.Close();

                        //--By Ar on 17/11/2014
                    }
            //    }
            //    else
            //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", "ECT();", true);

            //    if (rpt_othr != "")
            //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", "ECT_Other();", true);

            }

            catch (Exception ex)
            {
                ExceptionHandling excpt = new ExceptionHandling();  string error="";
                if (Session["UserName"] != null)
                     error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                else
                     error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));

                lblMessage.Visible = true;
                lblMessage.Text = "समस्या : माहिती साठवली नाही."; //"Select Survey Numbers related to Owner selected : "+ ex.Message;
                return;
            }
        }
        else
        {
            lblMessage.Visible = true;
            lblMessage.Text = "व्यवहाराचा तपशील तयार करा.";
        }

        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }

    private void ExchangeSurvey_table(ref DataTable dtboja)
    {

        try
        { 
        if (!objvalidip.IsValidInput("not special char", txtdeal.Text))
        {
            lblMessage.Visible = true;
            lblMessage.Text = "माहिती बरोबर भरा.";
            return;
        }
        else
        {


            string[] array = Convert.ToString(Session["Owner_name"]).Split('#');
            // strKhataOwner = strkhatano + "#" + strfname + "#" + strmname + "#" + strlname + "#" + strtopanname + "#";

            string[] arrmut_data = Convert.ToString(Session["MutationDetail"]).Split('#');
            // Mutpgdata = Convert.ToString(dlleditno.SelectedItem) + "#" + Convert.ToInt32(dlledittype.SelectedValue) + "#" + Convert.ToString(dlledittype.SelectedItem) + "#" + dtTranmut_info_date.ToString("MM-dd-yyyy") + "#" + dtTranMUTDATE.ToString("MM-dd-yyyy") + "#" + Convert.ToString(hfOperation.Value) + "#";

            createTable(ref dtboja, "ccode,mut_no,mut_type,Mut_name,ref_no1,ref_no2,ref_date1,ref_date2,mut_date,mut_info_date,fnameB,address,khata_no,seller_khata_no,fname,mname,lname,topan_name,tenure_code,tenure_sub_code,information,information_old,information_new,information_original,buyer_name,user_name");
            DataRow dr = dtboja.NewRow();

            dr["ccode"] = Convert.ToString(Session["ccode"]);
            dr["mut_no"] = hfMut_No.Value;
            dr["mut_type"] = arrmut_data[1];
            dr["mut_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[2];
            dr["ref_no1"] = "''";
            dr["ref_no2"] = "''";
            dr["ref_date1"] = "";
            dr["ref_date2"] = "";
            DateTime date = Convert.ToDateTime(arrmut_data[3].ToString());
          
            dr["mut_date"] = date.ToShortDateString();
            DateTime date2 = Convert.ToDateTime(arrmut_data[4].ToString());
         
            dr["mut_info_date"] = date2.ToShortDateString();
            dr["tenure_code"] = 54;
            //-------Change by Prashant--------------------

            string deal = lblDealdetails.Text.Replace('\n', '#')+ txtdeal.Text.Replace('\n', '#');
            dr["information"] = deal.Replace('\n', '#');
            dr["information_old"] = lblDealdetails.Text.Replace('\n', '#') + txtdeal.Text.Replace('\n', '#');
            Cache[Convert.ToString(Session["ccode"]) + Convert.ToString(Session["mut_no"]) + "TextDeal"] = lblDealdetails.Text.Replace('\n', '#') + txtdeal.Text.Replace('\n', '#');
           //-------------------end P-------------------------
            dr["information_original"] = Convert.ToString(Cache[Convert.ToString(Session["ccode"]) + Convert.ToString(Session["mut_no"]) + "TextDeal"]);

            dr["user_name"] = (string)Session["UserName"];
            dtboja.Rows.Add(dr);
            dtboja.AcceptChanges();
        }
        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }

    private void createTable(ref DataTable TableName, string colName)
    {
        //[-- this function is to create table --]
        string[] strSplitArr = colName.Split(',');
        int count = strSplitArr.Length;
        TableName.Columns.Clear();
        for (int i = 0; i < count; i++)
            TableName.Columns.Add(strSplitArr[i]);
        TableName.AcceptChanges();
    }
    protected void btn_show_Click(object sender, EventArgs e)
    {
        try
        {

           

        pnlShowDeal.Visible = true;
            //----------------Change by Prashant----------------
       // txtdeal.Text = "सर्व्हे / गट क्रमांक अदलाबदली \n";
        lblDealdetails.Text = "";
        txtdeal.Text = "";
        lblDealdetails.Text = "सर्व्हे / गट क्रमांक अदलाबदली \n "+"<br/>फेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "<br/>माहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4]+"\n";
            //-----------------end P----------------------
        Boolean survey1 = false, survey2 = false;
        DataTable dt = new DataTable();
        createTable(ref dt, "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        int rno = 0;
        int r1 = 0;
        int rowcount = grdSurvey1.Rows.Count;
        CheckBox chk;
        while (rowcount > 0)
        {
            chk = (CheckBox)grdSurvey1.Rows[rno].FindControl("CheckBox1");
            if (chk.Checked == true)
            {
                survey1 = true;
                DataRow dr = dt.NewRow();
                dr["ccode"] = Convert.ToString(Session["ccode"]);
                dr["pin"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin")).Text;
                dr["pin1"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin1")).Text;
                dr["pin2"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin2")).Text;
                dr["pin3"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin3")).Text;
                dr["pin4"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin4")).Text;
                dr["pin5"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin5")).Text;
                dr["pin6"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin6")).Text;
                dr["pin7"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin7")).Text;
                dr["pin8"] = ((Label)grdSurvey1.Rows[rno].FindControl("lblpin8")).Text;
                dt.Rows.Add(dr);
                break;
            }
            rno++;
            rowcount--;
            chk = null;
        }

        rno = 0;
        r1 = 0;
        rowcount = grdSurvey2.Rows.Count;
        CheckBox chk1;
        while (rowcount > 0)
        {
            chk1 = (CheckBox)grdSurvey2.Rows[rno].FindControl("CheckBox1");
            if (chk1.Checked == true)
            {
                survey2 = true;
                DataRow dr = dt.NewRow();
                dr["ccode"] = Convert.ToString(Session["ccode"]);
                dr["pin"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin")).Text;
                dr["pin1"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin1")).Text;
                dr["pin2"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin2")).Text;
                dr["pin3"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin3")).Text;
                dr["pin4"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin4")).Text;
                dr["pin5"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin5")).Text;
                dr["pin6"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin6")).Text;
                dr["pin7"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin7")).Text;
                dr["pin8"] = ((Label)grdSurvey2.Rows[rno].FindControl("lblpin8")).Text;
                dt.Rows.Add(dr);
                break;
            }
            rno++;
            rowcount--;
            chk = null;
        }

        if (!survey1 || !survey2)
        {
            string popupScript = "alert('सर्व्हे / गट क्रमांक अदलाबदली साठी सर्वे क्रमांक निवडा.')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            return;
        }

        txtdeal.Text = "उपविभागिय अधिकारी "+txtTahsildar.Text+" यांच्याकडील आदेश क्र "+txtAdeshNo.Text+" अन्वये बाजुस नमुद केलेल्या गट नं/स.नं ची अदला बदल केलेने मुळ भोगवटदारांच्या नावात कोणताही बदल न करता गट नं/स.नं अदला बदलीने दुरुस्त केले.";

        //int i = 1;
        //foreach(DataRow dr in dt.Rows)
        //{
        //    string survey = "";
        //    if(i==1)
        //    {
        //        for (int j = 1; j <= 8;j++)
        //        {
        //            if(Convert.ToString(dr[j+1])!="")
        //            {
        //                survey = survey + Convert.ToString(dr[j])+"/";
        //            }
        //            else
        //            {
        //                survey = survey + Convert.ToString(dr[j]);
        //            }
                    
        //        }
        //            txtdeal.Text = txtdeal.Text + "\nपहिला सर्व्हे : "+survey+"\n";
        //    }
        //    else
        //    {
        //        for (int j = 1; j <= 8; j++)
        //        {
        //            if (Convert.ToString(dr[j + 1]) != "")
        //            {
        //                survey = survey + Convert.ToString(dr[j]) + "/";
        //            }
        //            else
        //            {
        //                survey = survey + Convert.ToString(dr[j]);
        //            }

        //        }
        //        txtdeal.Text = txtdeal.Text + "दुसरा सर्व्हे : " + survey;
        //    }
        //    i++;
        //}

       // bool status = objSurveyExchange.funInsertSurveyExchangePreview(Convert.ToString(Session["DataBaseName"]).ToString(), Convert.ToString(Session["SchemaName"]).ToString(), dt, dtExchangeSurvey_table, Convert.ToString(Session["UserName"]), ref lblMessage);
                                  
        btnsave.Enabled = true;
        btnsave_btm.Enabled = true;
        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void btnShow1_Click(object sender, EventArgs e)
    {
        try
        {
            // query changed by yogesh
            DataSet ds = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 as a  , " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as b", "distinct   a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", "a.ccode  ='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and b.khata_no <>'500001'  and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and  a.marked<>'Y' and  a.pin ='" + txtSurvey1.Text + "'", "a.pin");
        if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
        {
            grdSurvey1.DataSource = null;
            grdSurvey1.DataBind();
            string popupScript = "alert('हा सर्व्हे क्रमांक उपलब्ध नाही.');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

        }
        else
        {
            grdSurvey1.DataSource = ds;
            grdSurvey1.DataBind();
        }
        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void btnShow2_Click(object sender, EventArgs e)
    {
        try
        {
            // query changed by yogesh
            DataSet ds = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7 as a  , " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as b", "distinct   a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", "a.ccode  ='" + Convert.ToString(Session["ccode"]) + "' and a.ccode=b.ccode and b.khata_no <>'500001'  and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and  a.marked<>'Y' and  a.pin ='" + txtSurvey2.Text + "'", "a.pin");
        if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
        {
            grdSurvey2.DataSource = null;
            grdSurvey2.DataBind();
            string popupScript = "alert('हा सर्व्हे क्रमांक उपलब्ध नाही.');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
        else
        {
            grdSurvey2.DataSource = ds;
            grdSurvey2.DataBind();
        }
        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }

    }
}