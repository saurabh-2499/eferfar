
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

//new
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;
using Npgsql;

using System.Data.Common;
using System.IO.Compression;
using NIC.WebLMISLibrary;
using System.Drawing;
using System.Text;
using System.Web.Caching;



public partial class frm_PdeEntries : System.Web.UI.Page
{
    clsCommonFunction cls;
    clscommonfun con;
    clsLoginChecking objFrom1A;
    clsCommonFunctionBoja objCommFun;
    DataSet dsapplns = new DataSet();
    DataSet dsappl = new DataSet();
    string dsViewappl;
    int index;
    ListViewItem item;
    ListViewItem item1;
    Int64 Id;
    string muttype = "", mut_name = "";
    string _connectionString;
    int b;
    int a;
    DataSet files;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        cls = new clsCommonFunction((clsUser)Session["User"]);
        objFrom1A = new clsLoginChecking((clsUser)Session["User"]);
        objCommFun = new clsCommonFunctionBoja((clsUser)Session["User"]);
        con = new clscommonfun((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            DataSet ds = null;
            string str = System.Configuration.ConfigurationManager.AppSettings["ipcheck"];
            if (Convert.ToBoolean(str))
            {
                ds = objFrom1A.getLoginDetails(Convert.ToString(Request.QueryString["page"]));
            }
            else
            {
                ds = objFrom1A.getLoginDetails(Context.Session.SessionID.ToString());
            }
            if (ds != null && ds.Tables.Count > 0)
            {
                Session["DistCode"] = ds.Tables[0].Rows[0]["distcode"].ToString().Trim();

                Session["DataBaseName"] = ds.Tables[0].Rows[0]["distcode"].ToString().Trim();
                Session["SchemaName"] = ds.Tables[0].Rows[0]["sch_name"].ToString();
                Session["UserName"] = ds.Tables[0].Rows[0]["user_id"].ToString().Trim();
                Session["newsession_id"] = ds.Tables[0].Rows[0]["session_id"].ToString().Trim();
                Session["TalukaName"] = ds.Tables[0].Rows[0]["taluka_name"].ToString().Trim();
                Session["DistrictName"] = ds.Tables[0].Rows[0]["district_name"].ToString().Trim();
                Session["TalukaCode"] = ds.Tables[0].Rows[0]["talukacode"].ToString().Trim();



                int mut_no = cls.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            next_statement:
                int cnt = cls.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + mut_no + 1, "");
                if (cnt == 0)
                {
                    cls.updateMutationNo(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), mut_no - 1);
                }
                else
                {
                    mut_no = mut_no + 1;
                    goto next_statement;
                }

                //Session["LoggedInTime"] = ds.Tables[0].Rows[0]["login_time"].ToString().Trim();//Dt.:29-09-2014
                //  Session["LoginTime"] = System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss");
                //  //Session["token_pk"] = ds.Tables[0].Rows[0]["token_publickey"].ToString().Trim();

                //  Session["pk"] = ds.Tables[0].Rows[0]["user_id"].ToString().Trim();
                //  Session["Re-Entry"] = "";
                // // usertype = ds.Tables[0].Rows[0]["usretype"].ToString().Trim().Split('#')[0];
                ////  Session["user_type"] = usertype;
                //  string fullname = ds.Tables[0].Rows[0]["usretype"].ToString().Trim().Split('#')[1];
                //  Session["fullname"] = fullname;
                //  string guid = Guid.NewGuid().ToString();
                //  Session[Convert.ToString(Session["newsession_id"])] = guid;
                //  Response.Cookies.Add(new HttpCookie(Convert.ToString(Session["newsession_id"]), guid));
                //  ViewState["key"] = ds.Tables[0].Rows[0]["pageurl"].ToString();

                //  #region [---04-09-2014---]
                //  Session["pk"] = "";
                //  Session["IsSigned"] = "";
                //  Session["talathi_publickey"] = "";
                //  #endregion
            }

            //     ddlDistrict.Items.Clear();
            //     DataSet ds = new DataSet();
            //     //cls.funSetDropDownList("", ref ddldist, "public.m_district_census", "district_code,district_name", "", "");



            // DataTable dt = new DataTable();
            // dt = cls.funReturnData("pdedb_lr", "rcis_uni.m_district_census", "district_code,district_name", "", "");
            //// dt = cls.funReturnData("mhror_pde", "public.m_taluka_census", "taluka_code,taluka_name", "", "");
            // ddlDistrict.DataSource = dt;
            // ddlDistrict.DataBind();
            // ddlDistrict.DataTextField = "district_name";
            // ddlDistrict.DataValueField = "district_code";
            // ddlDistrict.DataBind();
            // ddlDistrict.Items.Insert(0, new ListItem("---Select---", "0"));
            string s = "";
            btnImport_Click(s, e);
        }
        //lblfuuname.Text = Session["Fullname"].ToString();
        //lblsr_no.Text = Session["user_reg_id"].ToString();

    }

    protected void btnLrpde_Click(object sender, EventArgs e)
    {

    }


    protected void btnImport_Click(object sender, EventArgs e)
    {
        try
        {


            // DataSet dsnew;// = (DataSet)Session["dsNew"];
            string dist_code = Session["DistCode"].ToString().Trim();
            string tal_code = Session["TalukaCode"].ToString().Trim();
            string vil_code = Session["ccode"].ToString().Trim();
            try
            {
                PdeWebService.PdeEferfarWebserviceSoapClient pdeservice = new PdeWebService.PdeEferfarWebserviceSoapClient();
                dsapplns = pdeservice.GetApplicationsByVillage(dist_code, tal_code, vil_code, "", "", "", "");
            }
            catch (Exception x)
            {
                string popupscript = "alert('PDE Service Error: " + x.Message.Replace("'", " ") + "' )";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);

                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                if (Session["UserName"] != null)
                    error = excpt.Setex(x, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                else
                    error = excpt.Setex(x, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                return;
            }

            if (dsapplns == null || dsapplns.Tables.Count == 0 || dsapplns.Tables[0].Rows.Count == 0)
            {
                string popupScript1 = "alert('PDE Service : माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                return;
            }
            else
            {

                lstViewApplns.DataSource = dsapplns;
                lstViewApplns.DataBind();





                //for ( int i = 0 ; i < dsapplns.Tables[0].Rows.Count ;i++)
                //{
                //    Label mut_name = (Label)lstViewApplns.ro.FindControl.("mut_name");
                //}




                //if (mut_name.Text == "कलम १५५ नावात दुरूस्ती" || mut_name.Text = "कलम १५५ क्षेत्र दुरूस्ती" || mut_name.Text == "कलम १५५ ७/१२ मधील इतर भागात दुरूस्ती")
                //{


                //}
            }
            btnImport.Visible = false;
        }
        catch (Exception x)
        {
            string popupscript = "alert('" + x.Message.Replace("'", " ") + "' )";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);

            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(x, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
            else
                error = excpt.Setex(x, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
        }
    }

    protected void lstViewApplns_SelectedIndexChanged(object sender, ListViewSelectEventArgs e)
    {




    }

    protected void lstViewApplns_SelectedIndexChanging(object sender, ListViewSelectEventArgs e)
    {
        //index = lstViewApplns.SelectedIndex;
        string dist_code = Session["DistCode"].ToString().Trim();
        string tal_code = Session["TalukaCode"].ToString().Trim();
        string vil_code = Session["ccode"].ToString().Trim();

        muttype = Convert.ToString(Session["muttype"]);
        //index = lstViewApplns.SelectedIndex;
        ViewState["SelectedKey"] = lstViewApplns.SelectedValue;
        //string s = lstViewApplns.Items[index].DataItem.ToString();

        // item = lstViewApplns.Items[lstViewApplns.SelectedIndex];
        Id = Int64.Parse(lstViewApplns.DataKeys[e.NewSelectedIndex].Value.ToString());
        string strid = Convert.ToString(Id);
        Session["application_id"] = Id;
        ListViewItem item = (ListViewItem)lstViewApplns.Items[e.NewSelectedIndex];
        ListViewItem item1 = lstViewApplns.Items[index];
        ViewState["SelectedKey"] = lstViewApplns.SelectedValue;
        // Label lblname = (Label)item.FindControl("applicant_name");
        // string name = lblname.Text;
        PdeWebService.PdeEferfarWebserviceSoapClient pdeservice = new PdeWebService.PdeEferfarWebserviceSoapClient();
        dsappl = pdeservice.GetMutationByTokenID(dist_code, tal_code, vil_code, strid, muttype, "", "", "", "");
        if (dsappl == null || dsappl.Tables.Count == 0 || dsappl.Tables[0].Rows.Count == 0)
        {
            string popupScript1 = "alert('सदर अर्जाची माहिती उपलब्ध नाही.');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
            return;
        }
        Session["mutentry"] = dsappl;

    }

    protected void lstViewApplns_SelectedIndexChanged(object sender, EventArgs e)
    {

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

    private void lstViewApplns_DrawItem(object sender, System.Windows.Forms.DrawItemEventArgs e)
    {
        e.DrawBackground();
        Graphics g = e.Graphics;

        g.FillRectangle(new SolidBrush(Color.Silver), e.Bounds);

        // Print text

        e.DrawFocusRectangle();
    }

    protected void lstViewApplns_ItemCommand(object sender, ListViewCommandEventArgs e)
    {



        foreach (ListViewItem item in lstViewApplns.Items)
        {
            string mut_name = ((Label)item.FindControl("lbl_mutname")).Text;

            ////if (mut_name != "हस्तलिखित व संगणीकृत सातबारा मध्ये तफावत दुरुस्तीसाठी करावयाचा अर्ज")
            ////{
            ////    Button btnSave = (Button)item.FindControl("btnSaveMUtation");
            ////    btnSave.Enabled = false;
            ////}


            if (mut_name == "कलम १५५ नावात दुरूस्ती" || mut_name == "कलम १५५ क्षेत्र दुरूस्ती" || mut_name == "कलम १५५ ७/१२ मधील इतर भागात दुरूस्ती")
            {
                Button btnPushEntry = (Button)item.FindControl("btnPushEntry");
                btnPushEntry.Enabled = false;

                Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                btnSave.Enabled = true;


            }
            else
            {
                Button btnPushEntry = (Button)item.FindControl("btnPushEntry");
                btnPushEntry.Enabled = true;

                Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                btnSave.Enabled = false;
            }

            var ctrl = (HtmlContainerControl)item.FindControl("area");
            //ctrl.Attributes["style"] = "background-color:transparent; ";
            ctrl.Attributes["style"] = "";
        }

        var ctrl1 = (HtmlContainerControl)e.Item.FindControl("area");
        ctrl1.Attributes["style"] = "background-color:  #f4d03f  ; ";



        PdeWebService.PdeEferfarWebserviceSoapClient pdeservice = new PdeWebService.PdeEferfarWebserviceSoapClient();
        if (e.CommandName == "SaveMutationEntry")
        {
            try
            {



                a = lstViewApplns.Items.Count;
                ListViewItem item = e.Item;
                lstViewApplns.Focus();
                item.Focus();

                int i = Convert.ToInt32(e.CommandArgument);
                string dist_code = Session["DistCode"].ToString().Trim();
                string tal_code = Session["TalukaCode"].ToString().Trim();
                string vil_code = Session["ccode"].ToString().Trim();


                string mut_name = ((Label)e.Item.FindControl("lbl_mutname")).Text;

                string app_id = lstViewApplns.DataKeys[item.DataItemIndex]["application_id"].ToString();
                ViewState["appid"] = app_id;


                /* if (mut_name == "हस्तलिखित व संगणीकृत सातबारा मध्ये तफावत दुरुस्तीसाठी करावयाचा अर्ज")*/
                if ((mut_name == "कलम १५५ नावात दुरूस्ती") || (mut_name == "कलम १५५ क्षेत्र दुरूस्ती") || (mut_name == "कलम १५५ ७/१२ मधील इतर भागात दुरूस्ती"))
                {

                    Session["app_id"] = lstViewApplns.DataKeys[item.DataItemIndex]["application_id"].ToString();
                    DataSet dsAllEntries = pdeservice.GetApplicationsByVillage(dist_code, tal_code, vil_code, "", "", "", "");
                    foreach (DataRow dr in dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'"))
                    {
                        muttype = Convert.ToString(dr["mut_type"]);
                        mut_name = Convert.ToString(dr["mut_name"]);
                    }

                    /*  Session["MutationDetail"] = Convert.ToString(ViewState["mut_no"]) + "#" + muttype;*/

                    Session["mut_type"] = muttype;

                    dsappl = pdeservice.GetMutationByTokenID(dist_code, tal_code, vil_code, Convert.ToString(Session["app_id"]), Convert.ToString(Session["mut_type"]), "", "", "", "");
                    if (muttype == "" || mut_name == "" || dsappl == null || dsappl.Tables.Count < 2 || dsappl.Tables[0].Rows.Count == 0)
                    {
                        string popupScript1 = "alert('PDE Service : सदर अर्जाची माहिती उपलब्ध नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }

                    if (mut_name == "कलम १५५ नावात दुरूस्ती")
                    {
                        Session["name_corr_pde"] = (DataTable)dsappl.Tables[3];
                    }
                    else if (mut_name == "कलम १५५ क्षेत्र दुरूस्ती")
                    {
                        Session["area_corr_pde"] = (DataTable)dsappl.Tables[3];
                    }
                    else if (mut_name == "कलम १५५ ७/१२ मधील इतर भागात दुरूस्ती")
                    {
                        Session["other_corr_pde"] = (DataTable)dsappl.Tables[3];



                    }

                    Session["app_id"] = ((DataTable)dsappl.Tables[3]).Rows[0]["application_id"];

                    //----


                    DataTable dtpin = new DataTable();
                    this.createTable(ref dtpin, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no");
                    foreach (DataRow gvrow in dsappl.Tables[2].Rows)
                    {
                        DataRow Drow = dtpin.NewRow();
                        Drow["pin"] = Convert.ToString(gvrow["pin"]);
                        Drow["pin1"] = Convert.ToString(gvrow["pin1"]);
                        Drow["pin2"] = Convert.ToString(gvrow["pin2"]);
                        Drow["pin3"] = Convert.ToString(gvrow["pin3"]);
                        Drow["pin4"] = Convert.ToString(gvrow["pin4"]);
                        Drow["pin5"] = Convert.ToString(gvrow["pin5"]);
                        Drow["pin6"] = Convert.ToString(gvrow["pin6"]);
                        Drow["pin7"] = Convert.ToString(gvrow["pin7"]);
                        Drow["pin8"] = Convert.ToString(gvrow["pin8"]);
                        Drow["khata_no"] = Convert.ToString(gvrow["khata_no"]);

                        Session["pde_pin"] = Convert.ToString(gvrow["pin"]);
                        Session["pde_pin1"] = Convert.ToString(gvrow["pin1"]);
                        Session["pde_pin2"] = Convert.ToString(gvrow["pin2"]);
                        Session["pde_pin3"] = Convert.ToString(gvrow["pin3"]);
                        Session["pde_pin4"] = Convert.ToString(gvrow["pin4"]);
                        Session["pde_pin5"] = Convert.ToString(gvrow["pin5"]);
                        Session["pde_pin6"] = Convert.ToString(gvrow["pin6"]);
                        Session["pde_pin7"] = Convert.ToString(gvrow["pin7"]);
                        Session["pde_pin8"] = Convert.ToString(gvrow["pin8"]);

                        dtpin.Rows.Add(Drow);
                    }

                    string restricted_types = cls.funCheckSurveyType(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dtpin, Convert.ToString(Session["ccode"]));

                    if (restricted_types == "GovernmentLand")
                    {
                        //string popupScript = "alert('सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.');";
                        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        string popupScript1 = "alert('सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);

                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }

                    //DataSet s = pdeservice.GetAttachedFilesDS(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), dsappl.Tables[0].Rows[0]["mut_type"].ToString(), "", "", "", "");
                    //if (s != null && s.Tables[0].Rows.Count > 0)
                    //{
                    //    foreach (DataRow dr in s.Tables[0].Rows)
                    //    {
                    //        byte[] pdfData = (byte[])(dr["file"]);

                    //        File.WriteAllBytes(CreateDirectory(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"])) + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "_" + Convert.ToString(dr["कागदपत्राचे नाव"]), pdfData);
                    //    }
                    //}

                    /*    if (Convert.ToString(Session["mut_type"]) == "5" || Convert.ToString(Session["mut_type"]) == "25" || Convert.ToString(Session["mut_type"]) == "28" || Convert.ToString(Session["mut_type"]) == "33" || Convert.ToString(Session["mut_type"]) == "71")
                        {*/


                    string pending_mutations = cls.funCheckMutationOnSurvey(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), dtpin, Convert.ToString(Session["ccode"]));

                    if (pending_mutations.Contains("X"))
                    {
                        string mutation_list = "";
                        string[] arr;
                        arr = new string[pending_mutations.Split('#').Length];
                        arr = pending_mutations.Split('#');

                        for (int k = 0; k < pending_mutations.Split('#').Length - 1; k++)
                        {
                            mutation_list += arr[k];
                        }
                        mutation_list.TrimEnd(' ');
                        mutation_list.TrimEnd(',');

                        string popupScript = "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;

                        // cls.funInsertValueSevarthID(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_pending_mut_no_on_document", "loginid, documentnumber, docyear, pending_mut_no, ccode, uniquedocnumber", "'" + sro_code + "','" + hfdocno.Value.Trim() + "','" + hfdocyear.Value + "','" + mut_no + "','" + hfvillageccode.Value.ToString() + "','" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                        return;


                    }

                    else if (pending_mutations != "0")
                    {

                        foreach (DataRow dr in dtpin.Rows)
                        {

                            //// string pending = cls.funCheckMutationOnSurveyKharedi(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), Convert.ToString(Session["ccode"]), Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]), Convert.ToString(dr["khata_no"]), "");
                            string pending = cls.funCheckMutationOnSurveyBojaAndWaras_new(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), Convert.ToString(Session["ccode"]), Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]), Convert.ToString(dr["khata_no"]), "");

                            if (pending != "")
                            {
                                {
                                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + pending + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                                    Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                    btnSave.Enabled = false;
                                    Button btnPush = (Button)item.FindControl("btnPushEntry");
                                    btnPush.Enabled = false;

                                    return;

                                }

                            }
                        }
                    }

                    DataTable dtchk = new DataTable();
                    int flag_1_3_10 = 0, flag_all_dup = 0, flag_pk_dup = 0, flag_DI = 0, flag_Othr_Rpt = 0;

                    string rpt_othr = string.Empty, rpt_names = string.Empty, DBATool = string.Empty;

                    DataTable dtc = cls.funCheckSurvey(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_check_survey", dtpin, Convert.ToString(Session["ccode"]), Convert.ToInt32(ViewState["mut_no"]), muttype);
                    Session["dt_chk_survey"] = dtc;
                    if (dtc.Rows.Count > 0)
                    {

                        foreach (DataRow dr in dtc.Rows)
                        {
                            if (Convert.ToString(dr["report1"]) == "True")
                            {
                                if (Convert.ToString(dr["report1"]) == "True") rpt_names = "अहवाल - १,";
                                hfRptName.Value = rpt_names.Trim(',');

                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", "javascript:ECT();", true);

                            }
                            if (Convert.ToString(dr["report10"]) == "True")
                            {
                                flag_1_3_10 = 1;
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
                                if (Convert.ToString(dr["report4"]) == "True") { rpt_othr = "अहवाल - ४,"; }
                                if (Convert.ToString(dr["report5"]) == "True") { rpt_othr = "अहवाल - ५,"; flag_1_3_10 = 1; hfRptName.Value = rpt_othr.Trim(','); }
                                if (Convert.ToString(dr["report6"]) == "True") rpt_othr = "अहवाल - ६,";
                                if (Convert.ToString(dr["report7"]) == "True")
                                { rpt_othr = "अहवाल - ७,"; flag_1_3_10 = 1; hfRptName.Value = rpt_othr.Trim(','); }
                                if (Convert.ToString(dr["report8"]) == "True") rpt_othr = "अहवाल - ८,";
                                if (Convert.ToString(dr["report9"]) == "True") rpt_othr = "अहवाल - ९,";
                                if (Convert.ToString(dr["report11"]) == "True") rpt_othr = "अहवाल - ११,";
                                if (Convert.ToString(dr["report12"]) == "True") rpt_othr = "अहवाल - १२,";
                                if (Convert.ToString(dr["report13"]) == "True") rpt_othr = "अहवाल - १३,";
                                if (Convert.ToString(dr["report14"]) == "True") rpt_othr = "अहवाल - १४,";
                                hfOther.Value = rpt_othr.Trim(',');
                            }
                            if (flag_1_3_10 != 0 || flag_all_dup != 0 || flag_pk_dup != 0 || flag_DI != 0)
                            {
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "ECT(); ", true);

                                if (rpt_othr != "")
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "ECT_Other(); ", true);
                                Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                btnSave.Enabled = false;
                                Button btnPush = (Button)item.FindControl("btnPushEntry");
                                btnPush.Enabled = false;
                                return;
                            }
                        }
                    }


                    if (mut_name == "कलम १५५ नावात दुरूस्ती")
                    {
                        Response.Redirect("repo_View712_kdf", false);
                    }
                    else if (mut_name == "कलम १५५ क्षेत्र दुरूस्ती")
                    {
                        Response.Redirect("sec155_pgAreaCorrections.aspx", false);
                    }
                    else if (mut_name == "कलम १५५ ७/१२ मधील इतर भागात दुरूस्ती")
                    {
                        Response.Redirect("repo_View712_cd", false);
                    }




                    //-----


                    ViewState["isFinal"] = true;
                    ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup3').style.display = 'Block';", true);
                }
                else
                {

                    if (Convert.ToString(ViewState["mut_no"]) == "")
                    {
                        string popupScript1 = "alert('कृपया, गाव निवडा.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }
                    if (lstViewApplns.Items.Count == 0)
                    {
                        string popupScript1 = "alert('PDE Service : माहिती उपलब्ध नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }
                    Session["app_id"] = lstViewApplns.DataKeys[item.DataItemIndex]["application_id"].ToString();
                    DataSet dsAllEntries = pdeservice.GetApplicationsByVillage(dist_code, tal_code, vil_code, "", "", "", "");
                    if (dsAllEntries == null || dsAllEntries.Tables.Count == 0 || dsAllEntries.Tables[0].Rows.Count == 0)
                    {
                        string popupScript1 = "alert('PDE Service : माहिती उपलब्ध नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }

                    if (dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'").Count() == 0)
                    {
                        string popupScript1 = "alert('PDE Service : सदर अर्जाची माहिती उपलब्ध नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }

                    foreach (DataRow dr in dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'"))
                    {
                        muttype = Convert.ToString(dr["mut_type"]);
                        mut_name = Convert.ToString(dr["mut_name"]);
                    }

                    if (muttype == "" || mut_name == "")
                    {
                        string popupScript1 = "alert('PDE Service : सदर अर्जाची माहिती उपलब्ध नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }


                    Session["mut_type"] = muttype;
                    //27/04/2025    
                    // if (txtDeal.Text == "" && Convert.ToString(Session["mut_type"]) != "5")
                    if (txtDeal.Text == "" && Convert.ToString(Session["mut_type"]) != "5" && Convert.ToString(Session["mut_type"]) != "25")
                    {
                        if (Convert.ToString(Session["mut_type"]) == "2" || Convert.ToString(Session["mut_type"]) == "3" || Convert.ToString(Session["mut_type"]) == "4" || Convert.ToString(Session["mut_type"]) == "39")
                        {
                            DataSet ds_mutregister = cls.funReturnDataSet(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".pde_mutregister", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), "");

                            // string mut_name = cls.funReturnSingleValue(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".m_mutname", "mut_name", "mut_type=" + muttype + " limit 1", "");
                            txtDeal.Text = " नोंदीचा प्रकार : " + mut_name + " \n फेरफाराचा दिनांक : " + System.DateTime.Now.ToShortDateString() + "\n माहिती मिळालेचा दिनांक : " + Convert.ToDateTime(ds_mutregister.Tables[0].Rows[0]["mut_info_date"]).ToString("dd/MM/yyyy") + "\n";

                            string deal_text = cls.funReturnSingleValue(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".pde_mut_deal", "distinct deal_text", "ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]) + " limit 1", "");

                            txtDeal.Text += deal_text;
                        }
                        else
                        {

                            DataSet ds_mutregister = cls.funReturnDataSet(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".pde_mutregister", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), "");
                            DataSet ds_mut_kharedi = cls.funReturnDataSet(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".pde_mut_kharedi", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), "");
                            DataSet ds_mut_kharedi_seller = cls.funReturnDataSet(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".pde_mut_kharedi_seller", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), "");
                            DataSet ds_mut_kharedi_buyer = cls.funReturnDataSet(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".pde_mut_kharedi_buyer", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), "");
                            DataSet ds_mutothers = cls.funReturnDataSet(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".pde_mut_others", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), "");


                            if (ds_mutregister == null || ds_mutregister.Tables.Count == 0 || ds_mutregister.Tables[0].Rows.Count == 0 || ds_mut_kharedi == null || ds_mut_kharedi.Tables.Count == 0 || ds_mut_kharedi.Tables[0].Rows.Count == 0 || ds_mut_kharedi_seller == null || ds_mut_kharedi_seller.Tables.Count == 0 || ds_mut_kharedi_seller.Tables[0].Rows.Count == 0 || ds_mutothers == null || ds_mutothers.Tables[0].Rows.Count == 0)
                            {
                                string popupScript1 = "alert('PDE Service : सदर अर्जाची माहिती उपलब्ध नाही.');";
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                                Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                btnSave.Enabled = false;
                                Button btnPush = (Button)item.FindControl("btnPushEntry");
                                btnPush.Enabled = false;
                                return;
                            }

                            string pins = string.Empty;
                            string all_survey_pins = string.Empty;
                            DataTable dt_view = ds_mut_kharedi.Tables[0].DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8" });
                            if (dt_view.Rows.Count > 0)
                            {
                                for (int x = 0; x < dt_view.Rows.Count; x++)
                                {
                                    pins = (dt_view.Rows[x]["pin"] + "/" + dt_view.Rows[x]["pin1"] + "/" + dt_view.Rows[x]["pin2"] + "/" + dt_view.Rows[x]["pin3"] + "/" + dt_view.Rows[x]["pin4"] + "/" + dt_view.Rows[x]["pin5"] + "/" + dt_view.Rows[x]["pin6"] + "/" + dt_view.Rows[x]["pin7"] + "/" + dt_view.Rows[x]["pin8"]).TrimEnd('/');
                                    all_survey_pins += pins + ",";
                                }
                            }
                            else
                            {
                                Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                btnSave.Enabled = false;
                                Button btnReject = (Button)item.FindControl("btnRejectEntry");
                                btnReject.Enabled = false;
                                Button btnPush = (Button)item.FindControl("btnPushEntry");
                                btnPush.Enabled = false;
                                string popupScript1 = "alert('सर्व्ह क्रमांक उपलब्ध नाही.');";
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                                return;
                            }

                            string old_mut_date = "", applicant_name = "", ref_date1 = "", old_mut_no = "";
                            int waras_order_no = 0;

                            if (Convert.ToString(ds_mutregister.Tables[0].Rows[0]["ref_date1"]) != "")
                            {
                                ref_date1 = Convert.ToString(ds_mutregister.Tables[0].Rows[0]["ref_date1"]).Split(' ')[0];
                            }
                            old_mut_date = Convert.ToString(ds_mutothers.Tables[0].Rows[0]["old_mut_date"]);
                            applicant_name = Convert.ToString(ds_mutothers.Tables[0].Rows[0]["applicant_fullname"]);
                            old_mut_no = Convert.ToString(ds_mutothers.Tables[0].Rows[0]["old_mut_no"]);
                            waras_order_no = Convert.ToInt32(ds_mutothers.Tables[0].Rows[0]["waras_order_no"]);

                            DataView dtvars = new DataView(ds_mut_kharedi_seller.Tables[0].Copy());
                            DataTable dtvars_ = dtvars.ToTable(true, "fname", "mname", "lname", "topan_name");
                            int count = dtvars_.Rows.Count;
                            int y = 1, z = 0;
                            string name = "";
                            while (count > 0)
                            {
                                name += dtvars_.Rows[z]["fname"].ToString() + " " + dtvars_.Rows[z]["mname"].ToString() + " " + dtvars_.Rows[z]["lname"].ToString() + " " + dtvars_.Rows[z]["topan_name"].ToString() + "  ";
                                z++;
                                count--;
                                y++;
                            }


                            dtvars = new DataView(ds_mut_kharedi_buyer.Tables[0].Copy());
                            dtvars_ = dtvars.ToTable(true, "fname", "mname", "lname", "topan_name", "buyer_relation", "buyer_age");
                            count = dtvars_.Rows.Count;
                            y = 1;
                            z = 0;
                            string waras_name = "";
                            while (count > 0)
                            {
                                waras_name += "\n   " + y + ") " + dtvars_.Rows[z]["fname"].ToString() + " " + dtvars_.Rows[z]["mname"].ToString() + " " + dtvars_.Rows[z]["lname"].ToString() + " " + dtvars_.Rows[z]["topan_name"].ToString() + "  नाते : " + dtvars_.Rows[z]["buyer_relation"].ToString() + " , वय :" + dtvars_.Rows[z]["buyer_age"].ToString() + "  ";
                                z++;
                                count--;
                                y++;
                            }

                            //string mut_name = cls.funReturnSingleValue(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".m_mutname", "mut_name", "mut_type=" + muttype + " limit 1", "");
                            txtDeal.Text = " नोंदीचा प्रकार : " + mut_name + " \n फेरफाराचा दिनांक : " + System.DateTime.Now.ToShortDateString() + "\n माहिती मिळालेचा दिनांक : " + Convert.ToDateTime(ds_mutregister.Tables[0].Rows[0]["mut_info_date"]).ToString("dd/MM/yyyy") + "\n";


                            ////if (muttype == "25")//Maytache nav kami karne
                            ////{
                            ////    txtDeal.Text += " श्री." + applicant_name + " यांनी अर्ज दिला की, जमिन मिळकत गट नंबर / सर्वे नंबर  " + all_survey_pins.TrimEnd(',') + " साठी पूर्वी मंजूर फेरफार क्रमांक " + old_mut_no + " प्रमाणे वारस नोंद झालेली आहे. त्यामधील खातेदार  ";
                            ////    txtDeal.Text += name + " रा. " + Convert.ToString(Session["villagename"]) + " यांचा दिनांक " + ref_date1 + " रोजी मृत्यू झाल्याने ७/१२ सदरी असलेले त्यांचे नाव कमी करून मिळावे. अर्ज, मृत्युनोंद दाखला पाहून मयताचे नाव कमी केले असे.\n" + "वरील कागदपत्रे दप्तरी दाखल असे.";
                            ////}
                            ////else 

                            if (muttype == "28")//Ekum nond kami
                            {
                                txtDeal.Text += "गट नंबर / सर्वे नंबर " + all_survey_pins.TrimEnd(',') + " वर दाखल केलेल्या जमिनीस फ़ेरफ़ार क्रमांक " + old_mut_no + " दिनांक :" + old_mut_date + " प्रमाणे ७/१२ सदरी दाखल असलेली ए.कु.मॅ हि संज्ञा कमी करुन यांचे नाव दाखल करणेबाबत श्री." + applicant_name + " यांनी ए.कु.मॅ संज्ञा नोंद केलेल्या फ़ेरफ़ारा क्रमांक " + old_mut_no + " ची नक्कल स्कीमचा उतारा दिलेवरुन नॊंद ए.कु.मॅ कमी करुन फ़ेरफ़ार नंबर " + Convert.ToString(ViewState["mut_no"]) + " मधील  सर्व वारसांची नावे दाखल केली. वरीलप्रमाणे कागदपत्रे द्प्तरी दाखल असे.";
                            }
                            else if (muttype == "33")//APAK nond kami
                            {
                                txtDeal.Text += "श्री." + applicant_name + " यांनी अर्ज दिला की, जमीन मिळकत स.न./ग.न  " + all_survey_pins.TrimEnd(',') + " चे  ७/१२ सदरी " + name + " करिता अ.पा.क.म्हणून असलेली नोंद कमी करून मिळावी. असा विनंती अर्ज दिला आहे. \nवरीलप्रमाणे कागदपत्रे द्प्तरी दाखल असे.";
                            }
                            else if (muttype == "55")//waras by order
                            {
                                txtDeal.Text += "\n कोर्ट आदेशाचा तपशील  : आदेश क्रमांक " + Convert.ToString(ds_mutregister.Tables[0].Rows[0]["ref_no1"]) + " आदेश दिनांक " + ref_date1 + " \n श्री. " + applicant_name + " यांनी अर्ज दिला की गट नंबर/ सर्वे नंबर," + all_survey_pins.TrimEnd(',') + " वरील खातेदार कै. " + name + " हे/ह्या दिनांक " + old_mut_date + " रोजी मयत झाले / झाल्या असुन त्यांना वारस खालीलप्रमाणे ";
                                txtDeal.Text += waras_name + "\n मयतास वरील वारसाशिवाय अन्य कोणीही वारस नसलेबाबात प्रतिज्ञाप्रत्र, मृत्यु नोंदीचा दाखला जबाब, पोलिस पाटील / नगरपालिका दाखला दिलेवरून व वारस ठराव क्रमांक " + waras_order_no + " प्रमाणे नावे दाखल केली असे.";

                            }
                            else if (muttype == "7")//Boja kami karne
                            {

                                DataSet dstempseller = new DataSet();
                                DataSet dstemp2 = new DataSet();

                                DataSet ds1 = objCommFun.FillDocumentInfo(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(ds_mut_kharedi.Tables[0].Rows[0]["or_code1"]), "", ref dstempseller, ref dstemp2);
                                if (ds1.Tables[0].Rows.Count == 0 || dstempseller.Tables[0].Rows.Count == 0 || dstemp2.Tables[0].Rows.Count == 0)
                                {

                                    //change is for offline boja kami karane 26-12-2024
                                    DataRow dr1 = ds_mut_kharedi_seller.Tables[0].Rows[0]; // pde_mut_kharedi_seller        
                                    DataRow dr2 = ds_mutregister.Tables[0].Rows[0];               //pde_mutregister
                                    txtDeal.Text += "\nखातेदार:" + name + " यांनी बाजूस दाखल केलेल्या जमिनीवर " + Convert.ToString(dr1["remark"]) + " यांचेकडून दिनांक " + ref_date1 + " रोजी घेतलेले कर्ज रक्कम रु. " + Convert.ToString(dr2["amount"]) + " पुर्ण व्याजासह परतफेड केले असून ७/१२ वर दाखल असलेला बोजा कमी करणेबाबत बँक / पतसंस्था / सेवा सोसायटी यांचेकडील पत्र/ दाखला जा. क्रमांक " + old_mut_no + " दिनांक " + old_mut_date + " दिलेवरुन ७/१२ वर दाखल असलेला बोजा कमी केला. वरीलप्रमाणे कागदपञे दप्तरी दाखल असे.";

                                    //string popupScript = "alert('सदर बोजा हा ऑनलाईन प्रणालीतून घेतला नसल्याकारणाने हा बोजा या पर्यामधून कमी होणार नाही, तरी सदर बोजा हा सामान्य फेरफार (बोजा कमी करणे) या पर्यायांमधून कमी करावा.');";
                                    //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                                    //return;
                                }
                                else
                                {
                                    DataRow dr = dstempseller.Tables[0].Rows[0];
                                    DataRow dr1 = ds1.Tables[0].Rows[0];
                                    DataRow dr2 = dstemp2.Tables[0].Rows[0];
                                    ViewState["Tapshil"] = "";
                                    // string details = "नोंदीचा प्रकार : बोजा फेरफार \n खाता क्रमांक: " + Convert.ToString(dr["khata_no"]) + "\n खातेदाराच नाव : " + Convert.ToString(dr["fname"]) + " " + Convert.ToString(dr["mname"]) + " " + Convert.ToString(dr["lname"]) + " " + Convert.ToString(dr["topan_name"]) + "\n";
                                    // details += " बँक/संस्थेचे नाव : " + Convert.ToString(dr1["fname"]) + "\n बँक/संस्थेचा पत्ता : " + Convert.ToString(dr1["address"]) + "\n सदर नोंद बँक/संस्था याकडील जा. क्र : " + Convert.ToString(dr1["usrno"]) + "\n र.रु : " + Convert.ToString(dr2["amount"]);


                                    txtDeal.Text += "\nखातेदार:" + name + " यांनी बाजूस दाखल केलेल्या जमिनीवर " + Convert.ToString(dr1["fname"]) + " यांचेकडून दिनांक " + ref_date1 + " रोजी घेतलेले कर्ज रक्कम रु. " + Convert.ToString(dr2["amount"]) + " पुर्ण व्याजासह परतफेड केले असून ७/१२ वर दाखल असलेला बोजा कमी करणेबाबत बँक / पतसंस्था / सेवा सोसायटी यांचेकडील पत्र/ दाखला जा. क्रमांक " + old_mut_no + " दिनांक " + old_mut_date + " दिलेवरुन ७/१२ वर दाखल असलेला बोजा कमी केला. वरीलप्रमाणे कागदपञे दप्तरी दाखल असे.";
                                }
                            }
                        }

                        Button btnSave1 = (Button)item.FindControl("btnSaveMUtation");
                        btnSave1.Enabled = true;


                        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup2').style.display = 'Block';", true);
                        return;

                    }

                    string check = string.Empty;

                    //27/04/2025
                    // if (Convert.ToString(Session["mut_type"]) != "5")
                    if (Convert.ToString(Session["mut_type"]) != "5" && Convert.ToString(Session["mut_type"]) != "25")
                    {
                        check = cls.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".preview_comments", " distinct entry_verify ", "mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and ccode = '" + Convert.ToString(Session["ccode"]) + "'", "");
                    }
                    else
                    {
                        check = "Yes";
                    }

                    if (check == "Yes")
                    {

                        dsappl = pdeservice.GetMutationByTokenID(dist_code, tal_code, vil_code, Convert.ToString(Session["app_id"]), Convert.ToString(Session["mut_type"]), "", "", "", "");
                        if (dsappl == null || dsappl.Tables.Count < 2 || dsappl.Tables[0].Rows.Count == 0)
                        {
                            string popupScript1 = "alert('PDE Service : सदर अर्जाची माहिती उपलब्ध नाही.');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                            Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                            btnSave.Enabled = false;
                            Button btnPush = (Button)item.FindControl("btnPushEntry");
                            btnPush.Enabled = false;
                            return;
                        }
                        Session["mutentry"] = dsappl;



                        // string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["Eferfar Connection String"].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
                        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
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
                                        //Set lock
                                        cls.funReturnstring_forUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", Convert.ToString(Session["ccode"]), ref dbCommand);
                                        int mut_no = cls.funReturnSingleValueIntQuery(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".m_village_census", "mut_no+1", "ccode='" + Session["ccode"].ToString().Trim() + "'");
                                        if (cls.funReturnSingleValueIntQuery(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".mutregister ", "count(*)", "ccode='" + Session["ccode"].ToString().Trim() + "' and mut_no=" + mut_no) > 0)
                                        {
                                            cls.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no=" + mut_no, "ccode='" + Convert.ToString(Session["ccode"]) + "'", Convert.ToString(Session["UserName"]));
                                            mut_no++;
                                        }

                                        ViewState["mut_no"] = mut_no;
                                        Session["MutationDetail"] = Convert.ToString(ViewState["mut_no"]) + "#" + muttype;


                                        int cnt = cls.funReturnSingleValueIntQuery((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mutregister", "count(*)", "token_id='" + dsappl.Tables[0].Rows[0]["application_id"].ToString() + "' and mut_no<>0");
                                        if (cnt == 0)
                                        {

                                            // 27/04/2025
                                            //if (Convert.ToString(Session["mut_type"]) == "5")
                                            if (Convert.ToString(Session["mut_type"]) == "5" || Convert.ToString(Session["mut_type"]) == "25")
                                            {

                                                // DataSet dsvill_details = cls.funReturnDataSet(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".m_vfvi_waras as a left join " + Session["SchemaName"].ToString().Trim() + ".waras_vfvi_mutregister as b on a.ccode=b.ccode ", "a.ccode,a.village_name,max(b.waras_vfvi_no) as  waras_vfvi_no,a.waras_mut_no_flag", "a.ccode='" + Convert.ToString(Session["ccode"]) + "'group by a.ccode,a.village_name,a.waras_mut_no_flag", "");

                                                DataSet dsvill_details = cls.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_vfvi_waras", "waras_mut_no_flag,waras_pending_mut_no_cnt", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "village_name");

                                                if (dsvill_details != null && dsvill_details.Tables[0].Rows.Count > 0)
                                                {
                                                    if (Convert.ToBoolean(dsvill_details.Tables[0].Rows[0]["waras_mut_no_flag"]) == false)
                                                    {
                                                        string popupscript = "alert('शेवटचा वारस नोंदवही क्रमांक अद्यावत करणे आवश्यक आहे. यासाठी मेनु मधिल वारस नोंद ->गाव नमुना ६ क - वारस नोंदवही क्रमांक भरणे या पर्यायाचा उपयोग करावा.' )";
                                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);

                                                        Response.Redirect("utility_pgLastWarasNondNoUpdate.aspx", false);

                                                        return;
                                                    }
                                                }



                                                DataTable dtdup = cls.funReturnDataTable((string)Session["DataBaseName"], Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister", "distinct waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no");
                                                if (dtdup != null && dtdup.Rows.Count > 0)
                                                {
                                                    for (int j = 0; j < dtdup.Rows.Count; j++)
                                                    {
                                                        DataTable dupcnt = cls.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct * ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no = '" + dtdup.Rows[j]["waras_vfvi_no"] + "'", "waras_vfvi_no");
                                                        if (dupcnt != null && dupcnt.Rows.Count > 1)
                                                        {

                                                            int reject_status = cls.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi", "Count(distinct waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no = '" + dtdup.Rows[i]["waras_vfvi_no"] + "'  and or_code1=4 and or_code4=2 ", "");

                                                            if (reject_status == 0)
                                                            {
                                                                string popupscript = "alert('सदर गावात डुप्लिकेट वारस नोंदवही क्रमांक दुरुस्ती करणे आवश्यक आहे. यासाठी मेनु मधिल समस्या निराकरण ->डुप्लिकेट वारस नोंदवही दुरुस्ती या पर्यायाचा उपयोग करावा. डुप्लिकेट वारस नोंदवही क्रमांक दुरुस्ती पूर्ण झाल्यानंतर आपणास नवीन गाव नमुना ६ क - वारस नोंदवहीची माहिती भरता येईल याची नोंद घ्यावी.')";
                                                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                                                                return;
                                                            }
                                                        }
                                                    }
                                                }






                                                ViewState["mut_no"] = cls.funReturnSingleValueInt(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".m_vfvi_waras", "case when waras_mut_no<=waras_pending_mut_no_cnt then waras_pending_mut_no_cnt + 1  else waras_mut_no +1  end", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

                                                // ViewState["mut_no"] = dsvill_details.Tables[0].Rows[0]["waras_vfvi_no"];

                                                Session["MutationDetail"] = Convert.ToString(ViewState["mut_no"]) + "#" + muttype;


                                                if (dsappl.Tables[0].Rows[0]["application_date"].ToString() == "")
                                                {
                                                    Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                                    btnSave.Enabled = false;
                                                    Button btnReject = (Button)item.FindControl("btnRejectEntry");
                                                    btnReject.Enabled = false;
                                                    Button btnPush = (Button)item.FindControl("btnPushEntry");
                                                    btnPush.Enabled = false;
                                                    string popupScript1 = "alert('माहिती मिळाल्याची दिनांक उपलब्ध नाही.');";
                                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                                                    dbTransaction.Rollback();
                                                    return;
                                                }
                                                if (dsappl.Tables[0].Rows[0]["mayatdate"].ToString() == "")
                                                {
                                                    Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                                    btnSave.Enabled = false;
                                                    Button btnReject = (Button)item.FindControl("btnRejectEntry");
                                                    btnReject.Enabled = false;
                                                    Button btnPush = (Button)item.FindControl("btnPushEntry");
                                                    btnPush.Enabled = false;
                                                    string popupScript1 = "alert('मृत्यू दिनांक उपलब्ध नाही.');";
                                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                                                    dbTransaction.Rollback();
                                                    return;
                                                }
                                                if (dsappl.Tables[2].Rows[0]["mayat_fullname"].ToString() == "")
                                                {
                                                    Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                                    btnSave.Enabled = false;
                                                    Button btnReject = (Button)item.FindControl("btnRejectEntry");
                                                    btnReject.Enabled = false;
                                                    Button btnPush = (Button)item.FindControl("btnPushEntry");
                                                    btnPush.Enabled = false;
                                                    string popupScript1 = "alert('मृत्यू दिनांक उपलब्ध नाही.');";
                                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);

                                                    dbTransaction.Rollback();
                                                    return;
                                                }

                                                string pins = string.Empty;
                                                string all_survey_pins = string.Empty;
                                                DataTable dt_view = dsappl.Tables[1].DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8" });
                                                if (dt_view.Rows.Count > 0)
                                                {
                                                    for (int x = 0; x < dt_view.Rows.Count; x++)
                                                    {
                                                        pins = (dt_view.Rows[x]["pin"] + "/" + dt_view.Rows[x]["pin1"] + "/" + dt_view.Rows[x]["pin2"] + "/" + dt_view.Rows[x]["pin3"] + "/" + dt_view.Rows[x]["pin4"] + "/" + dt_view.Rows[x]["pin5"] + "/" + dt_view.Rows[x]["pin6"] + "/" + dt_view.Rows[x]["pin7"] + "/" + dt_view.Rows[x]["pin8"]).TrimEnd('/');
                                                        all_survey_pins += pins + ",";
                                                    }
                                                }
                                                else
                                                {
                                                    Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                                    btnSave.Enabled = false;
                                                    Button btnReject = (Button)item.FindControl("btnRejectEntry");
                                                    btnReject.Enabled = false;
                                                    Button btnPush = (Button)item.FindControl("btnPushEntry");
                                                    btnPush.Enabled = false;
                                                    string popupScript1 = "alert('सर्व्ह क्रमांक उपलब्ध नाही.');";
                                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                                                    dbTransaction.Rollback();
                                                    return;
                                                }


                                                DataView dtvars = new DataView(dsappl.Tables[3].Copy());
                                                DataTable dtvars_ = dtvars.ToTable(true, "waras_fname", "waras_mname", "waras_lname", "waras_topanname", "relationwith_mayat1", "waras_ageyears", "waras_mayat_flag", "waras_mayat_date");
                                                int count = dtvars_.Rows.Count;
                                                int y = 1, z = 0;
                                                string name = "";
                                                while (count > 0)
                                                {
                                                    if (Convert.ToBoolean(dtvars_.Rows[z]["waras_mayat_flag"]) == true)
                                                    {

                                                        name += "\n   " + y + ") " + dtvars_.Rows[z]["waras_fname"].ToString() + " " + dtvars_.Rows[z]["waras_mname"].ToString() + "  " + dtvars_.Rows[z]["waras_lname"].ToString() + "  " + dtvars_.Rows[z]["waras_topanname"].ToString() + "    वारसदाराची स्थिती :मयत,  मृत्यु दिनांक :" + Convert.ToDateTime(dtvars_.Rows[z]["waras_mayat_date"]).ToString("dd/MM/yyyy") + " , नाते : " + dtvars_.Rows[z]["relationwith_mayat1"].ToString() + " , वय :" + dtvars_.Rows[z]["waras_ageyears"].ToString() + "  ";
                                                    }
                                                    else
                                                    {
                                                        name += "\n   " + y + ") " + dtvars_.Rows[z]["waras_fname"].ToString() + " " + dtvars_.Rows[z]["waras_mname"].ToString() + " " + dtvars_.Rows[z]["waras_lname"].ToString() + "  " + dtvars_.Rows[z]["waras_topanname"].ToString() + "    वारसदाराची स्थिती :हयात,  नाते : " + dtvars_.Rows[z]["relationwith_mayat1"].ToString() + " , वय :" + dtvars_.Rows[z]["waras_ageyears"].ToString() + "  ";
                                                    }
                                                    z++;
                                                    count--;
                                                    y++;
                                                }

                                                if (txtDeal.Text == "")
                                                {

                                                    ////string deal_text = " नोंदीचा प्रकार : वारस \n फेरफाराचा दिनांक : " + System.DateTime.Now.ToShortDateString() + "\n माहिती मिळालेचा दिनांक : " + Convert.ToDateTime(dsappl.Tables[0].Rows[0]["application_date"]).ToString("dd/MM/yyyy");
                                                    ////deal_text += "\n श्री. " + Convert.ToString(dsappl.Tables[0].Rows[0]["Applicant_fullname"]) + " यांनी अर्ज दिला की गट नंबर/ सर्वे नंबर " + all_survey_pins.TrimEnd(',') + " वरील खातेदार कै. " + dsappl.Tables[2].Rows[0]["mayat_fullname"].ToString() + " हे/ह्या दिनांक " + Convert.ToDateTime(dsappl.Tables[0].Rows[0]["mayatdate"]).ToString("dd/MM/yyyy") + " रोजी मयत झाले / झाल्या असुन त्यांना वारस खालीलप्रमाणे ";
                                                    //////---------------end by P -----------------
                                                    ////deal_text += name + "\n मयतास वरील वारसाशिवाय अन्य कोणीही वारस नसलेबाबात प्रतिज्ञाप्रत्र, मृत्यु नोंदीचा दाखला जबाब, पोलिस पाटील / नगरपालिका दाखला दिलेवरून व वारस ठराव क्रमांक ------------ प्रमाणे नावे दाखल केली असे.";
                                                    string deal_text = string.Empty;
                                                    if (Convert.ToString(Session["mut_type"]) == "5")
                                                    {

                                                        deal_text = " नोंदीचा प्रकार : वारस \n वारस नोंदवही दिनांक : " + System.DateTime.Now.ToShortDateString() + "\n"; // माहिती मिळालेचा दिनांक : " + Convert.ToDateTime(dsappl.Tables[0].Rows[0]["application_date"]).ToString("dd/MM/yyyy")
                                                        deal_text += "\n श्री. " + Convert.ToString(dsappl.Tables[0].Rows[0]["Applicant_fullname"]) + " यांनी अर्ज दिला की गट नंबर/ सर्वे नंबर " + all_survey_pins.TrimEnd(',') + " वरील खातेदार कै. " + dsappl.Tables[2].Rows[0]["mayat_fullname"].ToString() + " हे/ह्या दिनांक " + Convert.ToDateTime(dsappl.Tables[0].Rows[0]["mayatdate"]).ToString("dd/MM/yyyy") + " रोजी मयत झाले / झाल्या असुन त्यांना वारस खालीलप्रमाणे ";
                                                        //---------------end by P -----------------
                                                        deal_text += name + "\n मयतास वरील वारसाशिवाय अन्य कोणीही वारस नसलेबाबात प्रतिज्ञाप्रत्र, मृत्यु नोंदीचा दाखला जबाब, पोलिस पाटील / नगरपालिका दाखला दिलेवरून व वारस ठराव क्रमांक " + Convert.ToString(ViewState["mut_no"]) + " प्रमाणे नावे दाखल केली असे. ";

                                                        Session["mutation_deal"] = "\n श्री. " + Convert.ToString(dsappl.Tables[0].Rows[0]["Applicant_fullname"]) + " यांनी अर्ज दिला की गट नंबर/ सर्वे नंबर " + all_survey_pins.TrimEnd(',') + " वरील खातेदार कै. " + dsappl.Tables[2].Rows[0]["mayat_fullname"].ToString() + " हे/ह्या दिनांक " + Convert.ToDateTime(dsappl.Tables[0].Rows[0]["mayatdate"]).ToString("dd/MM/yyyy") + " रोजी मयत झाले / झाल्या असुन त्यांना वारस खालीलप्रमाणे " + name + "\n मयतास वरील वारसाशिवाय अन्य कोणीही वारस नसलेबाबात प्रतिज्ञाप्रत्र, मृत्यु नोंदीचा दाखला जबाब, पोलिस पाटील / नगरपालिका दाखला दिलेवरून व वारस ठराव क्रमांक " + Convert.ToString(ViewState["mut_no"]) + " प्रमाणे नावे दाखल केली असे. ";

                                                    }
                                                    else if (Convert.ToString(Session["mut_type"]) == "25")
                                                    {
                                                        deal_text = " नोंदीचा प्रकार : मयताचे नाव कमी करणे \n वारस नोंदवही दिनांक : " + System.DateTime.Now.ToShortDateString() + "\n"; // माहिती मिळालेचा दिनांक : " + Convert.ToDateTime(dsappl.Tables[0].Rows[0]["application_date"]).ToString("dd/MM/yyyy")
                                                        deal_text += "\n श्री. " + Convert.ToString(dsappl.Tables[0].Rows[0]["Applicant_fullname"]) + " यांनी अर्ज दिला की गट नंबर/ सर्वे नंबर " + all_survey_pins.TrimEnd(',') + " वरील खातेदार कै. " + dsappl.Tables[2].Rows[0]["mayat_fullname"].ToString() + " हे/ह्या दिनांक " + Convert.ToDateTime(dsappl.Tables[0].Rows[0]["mayatdate"]).ToString("dd/MM/yyyy") + " रोजी मयत झाले / झाल्या आहेत तथापि त्यांना असलेल्या सर्व वारसांची नावे यापुर्वीच सर्व गट नं/स.नं वर दाखल झालेली असल्याने मयताचे नाव ७/१२ वरुन कमी केले. त्यांना वारस खालीलप्रमाणे ";
                                                        //---------------end by P -----------------
                                                        // deal_text += name + "\n मयतास वरील वारसाशिवाय अन्य कोणीही वारस नसलेबाबात प्रतिज्ञाप्रत्र, मृत्यु नोंदीचा दाखला जबाब, पोलिस पाटील / नगरपालिका दाखला दिलेवरून व वारस ठराव क्रमांक " + Convert.ToString(ViewState["mut_no"]) + " प्रमाणे नावे दाखल केली असे. ";
                                                        deal_text += name + "\n ";

                                                        // Session["mutation_deal"] = "\n श्री. " + Convert.ToString(dsappl.Tables[0].Rows[0]["Applicant_fullname"]) + " यांनी अर्ज दिला की गट नंबर/ सर्वे नंबर " + all_survey_pins.TrimEnd(',') + " वरील खातेदार कै. " + dsappl.Tables[2].Rows[0]["mayat_fullname"].ToString() + " हे/ह्या दिनांक " + Convert.ToDateTime(dsappl.Tables[0].Rows[0]["mayatdate"]).ToString("dd/MM/yyyy") + " रोजी मयत झाले / झाल्या असुन त्यांना वारस खालीलप्रमाणे " + name + "\n मयतास वरील वारसाशिवाय अन्य कोणीही वारस नसलेबाबात प्रतिज्ञाप्रत्र, मृत्यु नोंदीचा दाखला जबाब, पोलिस पाटील / नगरपालिका दाखला दिलेवरून व वारस ठराव क्रमांक " + Convert.ToString(ViewState["mut_no"]) + " प्रमाणे नावे दाखल केली असे. ";
                                                        Session["mutation_deal"] = "\n श्री. " + Convert.ToString(dsappl.Tables[0].Rows[0]["Applicant_fullname"]) + " यांनी अर्ज दिला की गट नंबर/ सर्वे नंबर " + all_survey_pins.TrimEnd(',') + " वरील खातेदार कै. " + dsappl.Tables[2].Rows[0]["mayat_fullname"].ToString() + " हे/ह्या दिनांक " + Convert.ToDateTime(dsappl.Tables[0].Rows[0]["mayatdate"]).ToString("dd/MM/yyyy") + " रोजी मयत झाले / झाल्या असुन त्यांना वारस खालीलप्रमाणे " + name + "\n  ";


                                                    }
                                                    txtDeal.Text = deal_text;
                                                    Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                                    btnSave.Enabled = true;


                                                    //30/04/2025
                                                    // if (Convert.ToString(Session["mut_type"]) == "5")
                                                    if (Convert.ToString(Session["mut_type"]) == "5" || Convert.ToString(Session["mut_type"]) == "25")
                                                    {
                                                        lblDeal.Text = "वारसनोंदवहीचा तपशील :";
                                                    }
                                                    else
                                                    {
                                                        lblDeal.Text = " फेरफाराचा तपशील :";
                                                    }

                                                    ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup2').style.display = 'Block';", true);
                                                    return;
                                                }
                                                else
                                                {



                                                    cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "waras_vfvi_no,ccode, mut_type, mut_name, mut_info_date ,ref_date2,mut_status_code,ref_no2,mut_date,talathi_id", "'" + Convert.ToString(ViewState["mut_no"]) + "', '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " ', " + dsappl.Tables[0].Rows[0]["mut_type"].ToString() + " , '" + dsappl.Tables[0].Rows[0]["mut_name"].ToString() + "', '" + dsappl.Tables[0].Rows[0]["application_date"].ToString() + "', '" + dsappl.Tables[0].Rows[0]["mayatdate"].ToString() + "',1,'revised_flow',now(),'" + Convert.ToString(Session["UserName"]) + "'", ref dbCommand);

                                                    for (int j = 0; j < dsappl.Tables["ds_mutkhr"].Rows.Count; j++)
                                                    {
                                                        cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi", "waras_vfvi_no, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,or_code3", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[1].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin"].ToString() + "' , '" + dsappl.Tables[1].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin8"].ToString() + "',64", ref dbCommand);

                                                    }
                                                    for (int j = 0; j < dsappl.Tables["ds_mutkhr_seller"].Rows.Count; j++)
                                                    {
                                                        cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", "waras_vfvi_no, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, fname, seller_name,seller_usrno", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[2].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin"].ToString() + "' , '" + dsappl.Tables[2].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin8"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["khata_no"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["mayat_fullname"].ToString() + "','YES',64", ref dbCommand);

                                                    }

                                                    for (int j = 0; j < dsappl.Tables["ds_mutkhr_buyer"].Rows.Count; j++)
                                                    {
                                                        //buyer_mname,buyer_lname

                                                        if (Convert.ToBoolean(dsappl.Tables["ds_mutkhr_buyer"].Rows[j]["waras_mayat_flag"]) == true)
                                                        {
                                                            cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", "waras_vfvi_no,ccode,buyer_relation, fname,mname,lname,topan_name,buyer_age,usrno , pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, buyer_doc_type1,buyer_mname,buyer_lname,buyer_topan_name", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[3].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["relationwith_mayat1"].ToString() + "','" + dsappl.Tables[3].Rows[j]["waras_fname"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["waras_mname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_lname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_topanname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_ageyears"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["usrno"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["pin"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin8"].ToString() + "',64, 'मयत','2', '" + Convert.ToDateTime(dsappl.Tables[3].Rows[j]["waras_mayat_date"]).ToString("dd/MM/yyyy") + "'", ref dbCommand);
                                                        }
                                                        else
                                                        {
                                                            cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", "waras_vfvi_no,ccode,buyer_relation, fname,mname,lname,topan_name,buyer_age,usrno , pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, buyer_doc_type1,buyer_mname,buyer_lname", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[3].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["relationwith_mayat1"].ToString() + "','" + dsappl.Tables[3].Rows[j]["waras_fname"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["waras_mname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_lname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_topanname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_ageyears"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["usrno"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["pin"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin8"].ToString() + "',64,'हयात','1'", ref dbCommand);
                                                        }


                                                    }


                                                    ////for (int j = 0; j < dsappl.Tables["ds_mutkhr_buyer"].Rows.Count; j++)
                                                    ////{
                                                    ////    cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", "waras_vfvi_no,ccode,buyer_relation, fname,mname,lname,topan_name,buyer_age,usrno , pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, buyer_doc_type1", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[3].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["relationwith_mayat1"].ToString() + "','" + dsappl.Tables[3].Rows[j]["waras_fname"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["waras_mname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_lname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_topanname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_ageyears"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["usrno"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["pin"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin8"].ToString() + "',64", ref dbCommand);

                                                    ////}

                                                    for (int j = 0; j < 1; j++)
                                                    {
                                                        cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", "waras_vfvi_no, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,deal_text,waras_deal_text", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[1].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin"].ToString() + "' , '" + dsappl.Tables[1].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin8"].ToString() + "', '" + Convert.ToString(Session["mutation_deal"]) + "','" + txtDeal.Text + "' ", ref dbCommand);
                                                    }
                                                    cls.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_vfvi_waras", "waras_mut_no=" + Convert.ToString(ViewState["mut_no"]), "ccode='" + Convert.ToString(Session["ccode"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                                    //// obj.updateWarasVFVINO(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(hdfMutno.Value), Convert.ToString(Session["UserName"]), ref dbCommand);

                                                    cls.funUpdateValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mutregister", "notice_period=" + Convert.ToString(ViewState["mut_no"]) + ", notice_inti_date=now()", "ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id='" + dsappl.Tables[0].Rows[0]["application_id"].ToString() + "'", ref dbCommand);

                                                }

                                            }
                                            else
                                            {
                                                cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister", "", "select distinct ccode, " + Convert.ToString(ViewState["mut_no"]) + ", current_date, mut_type, mut_name, mut_info_date, notice_issue_date, notice_inti_date, notice_period, notice_board_date, notice_code, certi_inti_date, '" + Convert.ToString(Session["UserName"]) + "', 1, circle_id, circle_remark, sdo_id, sdo_remark, table_name, ref_no1, ref_no2, ref_date1, ref_date2, amount, notice_last_date, gen_type, gen_subtype, from_date, muktiar, mutcheck, mutation_result, isobjection from " + (string)Session["SchemaName"] + ".pde_mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), ref dbCommand);
                                                cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "", "select distinct ccode, " + Convert.ToString(ViewState["mut_no"]) + ", ref_no1, ref_date1, ref_no2, ref_date2, amount, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, table_name, or_code1, or_code2, or_code3, 1, remark, other_rights from " + (string)Session["SchemaName"] + ".pde_mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), ref dbCommand);
                                                cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi_seller", "", "select distinct ccode, " + Convert.ToString(ViewState["mut_no"]) + ", seller_name, seller_khata_no, seller_area_h, seller_usrno, fname, mname, lname, topan_name, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_area_culti, seller_area_pot, seller_area_pot2, judi, seller_anne, seller_pai, remark, usrno, seller_area_tot, anne, pai, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment from " + (string)Session["SchemaName"] + ".pde_mut_kharedi_seller where ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), ref dbCommand);
                                                cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "", "select distinct ccode, " + Convert.ToString(ViewState["mut_no"]) + ", buyer_fname, buyer_mname, buyer_lname, buyer_topan_name, buyer_area_culti, buyer_area_pot, buyer_area_pot2, judi, buyer_khata_no, buyer_userno, buyer_khata_type, buyer_age, buyer_relation, buyer_apk, buyer_true, byuer_doc_type1, byuer_doc_type2, address, fname, mname, lname, topan_name, usrno, buyer_doc_type1, buyer_doc_type2, khata_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, buyer_area_tot, buyer_anne, buyer_pai, buyer_name, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment from " + (string)Session["SchemaName"] + ".pde_mut_kharedi_buyer where ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Convert.ToString(Session["app_id"]), ref dbCommand);
                                                //if (Convert.ToString(Session["mut_type"]) == "2" || Convert.ToString(Session["mut_type"]) == "3" || Convert.ToString(Session["mut_type"]) == "39")
                                                //{
                                                //    cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_deal", "", "select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, " + Convert.ToString(ViewState["mut_no"]) + ", "+txtDeal.Text+", deal_text_old, deal_text_new, deal_text_original, deal_text_original_old, deal_text_original_new from " + (string)Session["SchemaName"] + ".pde_mut_deal where ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Session["app_id"], ref dbCommand);
                                                //}
                                                //else
                                                //{
                                                cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode,mut_no,deal_text", "'" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + txtDeal.Text + "'", ref dbCommand);
                                                //}
                                                cls.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no=" + Convert.ToString(ViewState["mut_no"]), "ccode='" + Convert.ToString(Session["ccode"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                cls.funUpdateValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mutregister", "mut_no=" + Convert.ToString(ViewState["mut_no"]), "ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id='" + Convert.ToString(Session["app_id"]) + "'", ref dbCommand);

                                            }
                                            //Release lock and set mut_no_flag to 1
                                            cls.setMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T", ref dbCommand);


                                            dbTransaction.Commit();

                                            Button btnSave1 = (Button)item.FindControl("btnSaveMUtation");
                                            btnSave1.Enabled = false;

                                            Button btnReject1 = (Button)item.FindControl("btnRejectEntry");
                                            btnReject1.Enabled = false;

                                            Button btnPush1 = (Button)item.FindControl("btnPushEntry");
                                            btnPush1.Enabled = false;



                                            try
                                            {
                                                //27/04/2025
                                                //if (Convert.ToString(Session["mut_type"]) != "5" )
                                                if (Convert.ToString(Session["mut_type"]) != "5" && Convert.ToString(Session["mut_type"]) != "25")
                                                {
                                                    pdeservice.SetApplicationStatusMutno(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), dsappl.Tables[0].Rows[0]["mut_type"].ToString(), "", "", "", "", Convert.ToInt32(ViewState["mut_no"]), "", "");
                                                }
                                                //27/04/2025
                                                //else if (Convert.ToString(Session["mut_type"]) == "5"  )
                                                else if (Convert.ToString(Session["mut_type"]) == "5" || Convert.ToString(Session["mut_type"]) == "25")
                                                {
                                                    //// need to call new function
                                                    pdeservice.SetApplicationStatusWarasTharavNo(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), dsappl.Tables[0].Rows[0]["mut_type"].ToString(), "", "", "", "", Convert.ToInt32(ViewState["mut_no"]), "", "");
                                                }

                                                DataSet s = pdeservice.GetAttachedFilesDS(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), dsappl.Tables[0].Rows[0]["mut_type"].ToString(), "", "", "", "");
                                                if (s != null && s.Tables[0].Rows.Count > 0)
                                                {
                                                    foreach (DataRow dr in s.Tables[0].Rows)
                                                    {

                                                        byte[] pdfData = (byte[])(dr["file"]);
                                                        //27/04/2025
                                                        //if (Convert.ToString(Session["mut_type"]) != "5")
                                                        if (Convert.ToString(Session["mut_type"]) != "5" && Convert.ToString(Session["mut_type"]) != "25")
                                                        {
                                                            File.WriteAllBytes(CreateDirectory(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["mut_no"])) + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]), pdfData);
                                                            cls.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name, timestatus,sevarthid,desg", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "','T'");
                                                            //cls.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name,timestatus,sevarthid,desg", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "','T'", Convert.ToString(Session["UserName"]), ref dbCommand); //timestatus now(),
                                                        }
                                                        //27/04/2025
                                                        //else if (Convert.ToString(Session["mut_type"]) == "5" )
                                                        else if (Convert.ToString(Session["mut_type"]) == "5" || Convert.ToString(Session["mut_type"]) == "25")
                                                        {
                                                            File.WriteAllBytes(CreateDirectory_6C(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["mut_no"])) + Convert.ToString(ViewState["mut_no"]) + "_" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]), pdfData);
                                                            //cls.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, waras_vfvi_no, file_name, file_time,talathi_sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(ViewState["mut_no"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "_" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "'");   -----------------28-11-2024
                                                            // cls.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, waras_vfvi_no, file_name, file_time,talathi_sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(ViewState["mut_no"]) + "_" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "'");
                                                            cls.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, waras_vfvi_no, file_name, file_time,talathi_sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(ViewState["mut_no"]) + "_" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                                        }
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                string popupScript1 = "alert('" + Convert.ToString(ex.Message.Replace('"', ' ')) + "');";
                                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);

                                            }

                                            if (Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid"] != null)
                                                Cache.Remove(Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid");

                                            string ccode = cls.funReturnsingleValue(Convert.ToString(Session["DataBaseName"]), "select string_agg('\'''||ccode||'\''',',') from " + Convert.ToString(Session["SchemaName"]) + ".m_officermast where username='" + Convert.ToString(Session["UserName"]) + "'");
                                            DataSet ds_pde = pdeservice.GetPendancyByVillage(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["TalukaCode"]), ccode);
                                            if (ds_pde != null && ds_pde.Tables[0].Rows.Count > 0)
                                            {
                                                Cache.Remove(Convert.ToString(Session["UserName"]) + "PDEPendancy");
                                                Cache.Add(Convert.ToString(Session["UserName"]) + "PDEPendancy", ds_pde, null, DateTime.Now.AddHours(1), Cache.NoSlidingExpiration, CacheItemPriority.Normal, null);

                                            }

                                            //27/04/2025
                                            // if (Convert.ToString(Session["mut_type"]) != "5")
                                            if (Convert.ToString(Session["mut_type"]) != "5" && Convert.ToString(Session["mut_type"]) != "25")
                                            {
                                                string popupScript11 = "alert('फेरफार साठवला. फेरफार क्रमांक : " + Convert.ToString(ViewState["mut_no"]) + "');";
                                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript11, true);
                                            }
                                            //27/04/2025
                                            // else if (Convert.ToString(Session["mut_type"]) == "5" )
                                            else if (Convert.ToString(Session["mut_type"]) == "5")
                                            {
                                                string popupScript11 = "alert('वारस नोंदवहीची माहिती साठवली. वारस नोंदवही क्रमांक : " + Convert.ToString(ViewState["mut_no"]) + "');";
                                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript11, true);
                                            }
                                            //27/04/2025
                                            // else if (Convert.ToString(Session["mut_type"]) == "5" )
                                            else if (Convert.ToString(Session["mut_type"]) == "25")
                                            {
                                                string popupScript11 = "alert('मयताचे नाव कमी करणे नोंदवहीची माहिती साठवली. नोंदवही क्रमांक : " + Convert.ToString(ViewState["mut_no"]) + "');";
                                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript11, true);
                                            }


                                        }
                                        else
                                        {
                                            string popupScript1 = "alert('फेरफार यापुर्वीच साठवला आहे.');";
                                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);

                                            try
                                            {
                                                pdeservice.SetApplicationStatusMutno(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), dsappl.Tables[0].Rows[0]["mut_type"].ToString(), "", "", "", "", Convert.ToInt32(ViewState["mut_no"]), "", "");


                                                DataSet s = pdeservice.GetAttachedFilesDS(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), dsappl.Tables[0].Rows[0]["mut_type"].ToString(), "", "", "", "");
                                                if (s != null && s.Tables[0].Rows.Count > 0)
                                                {
                                                    foreach (DataRow dr in s.Tables[0].Rows)
                                                    {
                                                        byte[] pdfData = (byte[])(dr["file"]);
                                                        //27/04/2025
                                                        // if (Convert.ToString(Session["mut_type"]) != "5")
                                                        if (Convert.ToString(Session["mut_type"]) != "5" && Convert.ToString(Session["mut_type"]) != "25")
                                                        {
                                                            string startPath = CreateDirectory(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["mut_no"]));
                                                            if (!Directory.Exists(startPath) || Directory.GetFiles(startPath).Length == 0)
                                                            {

                                                                File.WriteAllBytes(CreateDirectory(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["mut_no"])) + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]), pdfData);
                                                                cls.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name, timestatus,sevarthid,desg", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "','T'");
                                                                //cls.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name,timestatus,sevarthid,desg", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "','T'", Convert.ToString(Session["UserName"]), ref dbCommand); //timestatus now(),
                                                                //funInserSingleValueSevarthID
                                                            }
                                                        }
                                                        //27/04/2025
                                                        // else if (Convert.ToString(Session["mut_type"]) == "5")
                                                        else if (Convert.ToString(Session["mut_type"]) == "5" || Convert.ToString(Session["mut_type"]) == "25")
                                                        {
                                                            string startPath = CreateDirectory_6C(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["mut_no"]));
                                                            if (!Directory.Exists(startPath) || Directory.GetFiles(startPath).Length == 0)
                                                            {

                                                                File.WriteAllBytes(CreateDirectory_6C(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["mut_no"])) + Convert.ToString(ViewState["mut_no"]) + "_" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]), pdfData);
                                                                //  cls.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, waras_vfvi_no, file_name, file_time,talathi_sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" +  Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "'");
                                                                // cls.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, waras_vfvi_no, file_name, file_time,talathi_sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "'");  ------------------------------28-11-2024
                                                                //    cls.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, waras_vfvi_no, file_name, file_time,talathi_sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(ViewState["mut_no"]) + "_" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "'");
                                                                cls.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_6c_casefiles", "dist_code, taluka_code, ccode, waras_vfvi_no, file_name, file_time,talathi_sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "'," + Convert.ToString(ViewState["mut_no"]) + ",'" + Convert.ToString(ViewState["mut_no"]) + "_" + Convert.ToString(dr["कागदपत्राचे नाव"]) + "_" + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                            }
                                                        }

                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                string popupScript2 = "alert('" + Convert.ToString(ex.Message.Replace('"', ' ')) + "');";
                                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript2, true);

                                            }
                                            Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                            btnSave.Enabled = false;
                                            Button btnPush = (Button)item.FindControl("btnPushEntry");
                                            btnPush.Enabled = false;
                                        }

                                        btnImport_Click("", e);
                                        // }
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
                                        dbTransaction.Rollback();
                                        string popupScript1 = "alert('" + Convert.ToString(ex.Message) + "');";
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                                    }
                                }
                            }
                            connection.Close();
                        }
                    }
                    else
                    {

                        OpenNewWindow1("repo_rpt_Check_Mutation.aspx");
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                string popupScript1 = "alert('" + Convert.ToString(ex.Message) + "');";

                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);


            }
        }
        else if (e.CommandName == "RejectEntry")
        {
            int i = Convert.ToInt32(e.CommandArgument);
            string dist_code = Session["DistCode"].ToString().Trim();
            string tal_code = Session["TalukaCode"].ToString().Trim();
            string vil_code = Session["ccode"].ToString().Trim();

            ListViewItem item = e.Item;
            lstViewApplns.Focus();
            item.Focus();
            string app_id = lstViewApplns.DataKeys[item.DataItemIndex]["application_id"].ToString();
            ViewState["appid"] = app_id;

            DataSet set = pdeservice.GetStatusMaster();
            if (set != null && set.Tables.Count > 1 && set.Tables[1].Rows.Count > 0)
            {

                ddl0.DataSource = set.Tables[1].DefaultView;
                ddl0.DataValueField = set.Tables[1].Columns[1].ColumnName;
                ddl0.DataTextField = set.Tables[1].Columns[2].ColumnName;
                ddl0.DataBind();
                ddl0.Items.Insert(0, "--निवडा--");
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup').style.display = 'Block';", true);
            }
            else
            {
                string popupScript1 = "alert('PDE Service: Status Master / Rejection Master Not Found');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
            }


        }
        else if (e.CommandName == "InsertEntry")
        {

            try
            {
                txtDeal.Text = "";
                a = lstViewApplns.Items.Count;
                ListViewItem item = e.Item;

                lstViewApplns.Focus();
                item.Focus();
                int i = Convert.ToInt32(e.CommandArgument);

                string app_id = lstViewApplns.DataKeys[item.DataItemIndex]["application_id"].ToString();
                string app_id_0 = lstViewApplns.DataKeys[0]["application_id"].ToString();
                ViewState["appid"] = app_id;

                if (item.DataItemIndex != 0)
                {
                    string popupScript1 = "alert('सदर अर्जाची प्रक्रिया पूर्ण करण्यापूर्वी FIFO प्रमाणे अर्ज क्रमांक (" + app_id_0 + ") ची प्रक्रिया पूर्ण करा.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                    return;
                }


                string mut_name = ((Label)e.Item.FindControl("lbl_mutname")).Text;

                if (mut_name == "खातेदाराची माहिती भरणे")
                {
                    PdeWebService.PdeEferfarWebserviceSoapClient pdeservice1 = new PdeWebService.PdeEferfarWebserviceSoapClient();

                    pdeservice1.SetApplicationStatus7Corr(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["appid"]), "", "", "", "", "F", txtRemark_Initial.Text, "", "", "");

                    Button btnPush = (Button)item.FindControl("btnPushEntry");
                    btnPush.Enabled = false;

                    Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                    btnSave.Enabled = false;

                    Button btnReject = (Button)item.FindControl("btnRejectEntry");
                    btnReject.Enabled = false;
                    string popupScript1 = "alert('माहिती साठवली.');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                }

                else if (mut_name == "हस्तलिखित व संगणीकृत सातबारा मध्ये तफावत दुरुस्तीसाठी करावयाचा अर्ज")
                {

                    ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup3').style.display = 'Block';", true);


                }
                else
                {


                    string dist_code = Session["DistCode"].ToString().Trim();
                    string tal_code = Session["TalukaCode"].ToString().Trim();
                    string vil_code = Session["ccode"].ToString().Trim();


                    ViewState["mut_no"] = cls.funReturnSingleValueIntQuery(Session["DistCode"].ToString().Trim(), Session["SchemaName"].ToString().Trim() + ".m_village_census", "mut_no+1", "ccode='" + Session["ccode"].ToString().Trim() + "'");


                    if (Convert.ToString(ViewState["mut_no"]) == "")
                    {
                        string popupScript1 = "alert('कृपया, गाव निवडा.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }
                    if (lstViewApplns.Items.Count == 0)
                    {
                        string popupScript1 = "alert('PDE Service : माहिती उपलब्ध नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }

                    Session["app_id"] = lstViewApplns.DataKeys[item.DataItemIndex]["application_id"].ToString();

                    DataSet dsAllEntries = pdeservice.GetApplicationsByVillage(dist_code, tal_code, vil_code, "", "", "", "");
                    if (dsAllEntries == null || dsAllEntries.Tables.Count == 0 || dsAllEntries.Tables[0].Rows.Count == 0)
                    {
                        string popupScript1 = "alert('PDE Service : माहिती उपलब्ध नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }
                    if (dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'").Count() == 0)
                    {
                        string popupScript1 = "alert('PDE Service : सदर अर्जाची माहिती उपलब्ध नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }


                    foreach (DataRow dr in dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'"))
                    {
                        muttype = Convert.ToString(dr["mut_type"]);
                        mut_name = Convert.ToString(dr["mut_name"]); ;
                    }
                    Session["MutationDetail"] = Convert.ToString(ViewState["mut_no"]) + "#" + muttype;

                    Session["mut_type"] = muttype;

                    dsappl = pdeservice.GetMutationByTokenID(dist_code, tal_code, vil_code, Convert.ToString(Session["app_id"]), Convert.ToString(Session["mut_type"]), "", "", "", "");
                    if (muttype == "" || mut_name == "" || dsappl == null || dsappl.Tables.Count < 2 || dsappl.Tables[0].Rows.Count == 0)
                    {
                        string popupScript1 = "alert('PDE Service : सदर अर्जाची माहिती उपलब्ध नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }
                    int cnt = cls.funReturnSingleValueIntQuery((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mutregister", "count(*)", "ccode='" + Session["ccode"].ToString().Trim() + "' and token_id='" + Session["app_id"].ToString() + "' and mut_no<>0");
                    if (cnt > 0)
                    {
                        string popupScript1 = "alert('PDE Service : सदर अर्जाचा (" + Convert.ToString(Session["app_id"]) + ") फेरफार यापूर्वीच तयार झाला आहे.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        Button btnReject = (Button)item.FindControl("btnRejectEntry");
                        btnReject.Enabled = false;

                        try
                        {
                            pdeservice.SetApplicationStatusMutno(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), dsappl.Tables[0].Rows[0]["mut_type"].ToString(), "", "", "", "", Convert.ToInt32(ViewState["mut_no"]), "", "");

                        }
                        catch (Exception ex)
                        {
                            string popupScript2 = "alert('" + Convert.ToString(ex.Message.Replace('"', ' ')) + "');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript2, true);

                        }
                        btnImport_Click("", e);
                        return;
                    }




                    //Session["mut_type"] = ((Label)item.FindControl("lbl_muttype")).Text;



                    Session["mutentry"] = dsappl;

                    cls.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".preview_comments", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]));

                    DataTable dtpin = new DataTable();
                    this.createTable(ref dtpin, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no");
                    foreach (DataRow gvrow in dsappl.Tables[2].Rows)
                    {
                        DataRow Drow = dtpin.NewRow();
                        Drow["pin"] = Convert.ToString(gvrow["pin"]);
                        Drow["pin1"] = Convert.ToString(gvrow["pin1"]);
                        Drow["pin2"] = Convert.ToString(gvrow["pin2"]);
                        Drow["pin3"] = Convert.ToString(gvrow["pin3"]);
                        Drow["pin4"] = Convert.ToString(gvrow["pin4"]);
                        Drow["pin5"] = Convert.ToString(gvrow["pin5"]);
                        Drow["pin6"] = Convert.ToString(gvrow["pin6"]);
                        Drow["pin7"] = Convert.ToString(gvrow["pin7"]);
                        Drow["pin8"] = Convert.ToString(gvrow["pin8"]);
                        Drow["khata_no"] = Convert.ToString(gvrow["khata_no"]);
                        dtpin.Rows.Add(Drow);
                    }

                    string restricted_types = cls.funCheckSurveyType(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dtpin, Convert.ToString(Session["ccode"]));

                    if (restricted_types == "GovernmentLand")
                    {
                        //string popupScript = "alert('सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.');";
                        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        string popupScript1 = "alert('सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.');";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);

                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                        btnSave.Enabled = false;
                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                        btnPush.Enabled = false;
                        return;
                    }

                    //DataSet s = pdeservice.GetAttachedFilesDS(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), dsappl.Tables[0].Rows[0]["mut_type"].ToString(), "", "", "", "");
                    //if (s != null && s.Tables[0].Rows.Count > 0)
                    //{
                    //    foreach (DataRow dr in s.Tables[0].Rows)
                    //    {
                    //        byte[] pdfData = (byte[])(dr["file"]);

                    //        File.WriteAllBytes(CreateDirectory(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"])) + Convert.ToString(dr["अपलोडेड फाईलचे नाव"]) + "_" + Convert.ToString(dr["कागदपत्राचे नाव"]), pdfData);
                    //    }
                    //}

                    if (Convert.ToString(Session["mut_type"]) == "5" || Convert.ToString(Session["mut_type"]) == "25" || Convert.ToString(Session["mut_type"]) == "28" || Convert.ToString(Session["mut_type"]) == "33" || Convert.ToString(Session["mut_type"]) == "71")
                    {

                        string pending_mutations = cls.funCheckMutationOnSurvey(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), dtpin, Convert.ToString(Session["ccode"]));

                        if (pending_mutations.Contains("X"))
                        {
                            string mutation_list = "";
                            string[] arr;
                            arr = new string[pending_mutations.Split('#').Length];
                            arr = pending_mutations.Split('#');

                            for (int k = 0; k < pending_mutations.Split('#').Length - 1; k++)
                            {
                                mutation_list += arr[k];
                            }
                            mutation_list.TrimEnd(' ');
                            mutation_list.TrimEnd(',');

                            string popupScript = "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                            Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                            btnSave.Enabled = false;
                            Button btnPush = (Button)item.FindControl("btnPushEntry");
                            btnPush.Enabled = false;

                            //  cls.funInsertValueSevarthID(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_pending_mut_no_on_document", "loginid, documentnumber, docyear, pending_mut_no, ccode, uniquedocnumber", "'" + sro_code + "','" + hfdocno.Value.Trim() + "','" + hfdocyear.Value + "','" + Regex.Replace(pending_mutations, "[^0-9]+", String.Empty) + "','" + Convert.ToString(Session["ccode"]) + "','" + hfUniqueDocNumber.Value + "'", Convert.ToString(Session["UserName"]));

                            return;


                        }

                        else if (pending_mutations != "0")
                        {

                            foreach (DataRow dr in dtpin.Rows)
                            {
                                //
                                // string pending = cls.funCheckMutationOnSurveyKharedi(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), Convert.ToString(Session["ccode"]), Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]), Convert.ToString(dr["khata_no"]), "");
                                string pending = cls.funCheckMutationOnSurveyBojaAndWaras_new(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), Convert.ToString(Session["ccode"]), Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]), Convert.ToString(dr["khata_no"]), "");

                                if (pending != "")
                                {
                                    {
                                        string popupScript = "alert('सदर सर्वे क्रमांकावर " + pending + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                                        Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                        btnSave.Enabled = false;
                                        Button btnPush = (Button)item.FindControl("btnPushEntry");
                                        btnPush.Enabled = false;

                                        return;

                                    }

                                }
                            }
                        }

                        DataTable dtchk = new DataTable();
                        int flag_1_3_10 = 0, flag_all_dup = 0, flag_pk_dup = 0, flag_DI = 0, flag_Othr_Rpt = 0;

                        string rpt_othr = string.Empty, rpt_names = string.Empty, DBATool = string.Empty;

                        DataTable dtc = cls.funCheckSurvey(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_check_survey", dtpin, Convert.ToString(Session["ccode"]), Convert.ToInt32(ViewState["mut_no"]), muttype);
                        Session["dt_chk_survey"] = dtc;
                        if (dtc.Rows.Count > 0)
                        {

                            foreach (DataRow dr in dtc.Rows)
                            {
                                if (Convert.ToString(dr["report1"]) == "True")
                                {
                                    if (Convert.ToString(dr["report1"]) == "True") rpt_names = "अहवाल - १,";
                                    hfRptName.Value = rpt_names.Trim(',');

                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", "javascript:ECT();", true);

                                }
                                if (Convert.ToString(dr["report10"]) == "True")
                                {
                                    flag_1_3_10 = 1;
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
                                    if (Convert.ToString(dr["report4"]) == "True") { rpt_othr = "अहवाल - ४,"; }
                                    if (Convert.ToString(dr["report5"]) == "True") { rpt_othr = "अहवाल - ५,"; flag_1_3_10 = 1; hfRptName.Value = rpt_othr.Trim(','); }
                                    if (Convert.ToString(dr["report6"]) == "True") rpt_othr = "अहवाल - ६,";
                                    if (Convert.ToString(dr["report7"]) == "True")
                                    { rpt_othr = "अहवाल - ७,"; flag_1_3_10 = 1; hfRptName.Value = rpt_othr.Trim(','); }
                                    if (Convert.ToString(dr["report8"]) == "True") rpt_othr = "अहवाल - ८,";
                                    if (Convert.ToString(dr["report9"]) == "True") rpt_othr = "अहवाल - ९,";
                                    if (Convert.ToString(dr["report11"]) == "True") rpt_othr = "अहवाल - ११,";
                                    if (Convert.ToString(dr["report12"]) == "True") rpt_othr = "अहवाल - १२,";
                                    if (Convert.ToString(dr["report13"]) == "True") rpt_othr = "अहवाल - १३,";
                                    if (Convert.ToString(dr["report14"]) == "True") rpt_othr = "अहवाल - १४,";
                                    hfOther.Value = rpt_othr.Trim(',');
                                }
                                if (flag_1_3_10 != 0 || flag_all_dup != 0 || flag_pk_dup != 0 || flag_DI != 0)
                                {
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "ECT(); ", true);

                                    if (rpt_othr != "")
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "ECT_Other(); ", true);
                                    Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                    btnSave.Enabled = false;
                                    Button btnPush = (Button)item.FindControl("btnPushEntry");
                                    btnPush.Enabled = false;
                                    return;
                                }
                            }
                        }
                    }

                    //27/04/2025
                    //if (Convert.ToString(Session["mut_type"]) == "5" )
                    if (Convert.ToString(Session["mut_type"]) == "5" || Convert.ToString(Session["mut_type"]) == "25")
                    {
                        // string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["Eferfar Connection String"].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
                        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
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
                                        int cnt1 = cls.funReturnSingleValueIntQuery((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mutregister", "count(*)", "token_id='" + dsappl.Tables[0].Rows[0]["application_id"].ToString() + "' and mut_no<>0");
                                        if (cnt1 == 0)
                                        {
                                            cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mutregister", "token_id='" + dsappl.Tables[0].Rows[0]["application_id"].ToString() + "' and ccode='" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '", ref dbCommand);
                                            cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mut_kharedi", "token_id='" + dsappl.Tables[0].Rows[0]["application_id"].ToString() + "' and ccode='" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '", ref dbCommand);
                                            cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mut_kharedi_seller", "token_id='" + dsappl.Tables[0].Rows[0]["application_id"].ToString() + "' and ccode='" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '", ref dbCommand);
                                            cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mut_kharedi_buyer", "token_id='" + dsappl.Tables[0].Rows[0]["application_id"].ToString() + "' and ccode='" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '", ref dbCommand);

                                            ////cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mutregister", "mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' and ccode= '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '", ref dbCommand);
                                            ////cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi", "mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' and ccode= '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '", ref dbCommand);
                                            ////cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_seller", "mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' and ccode= '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '", ref dbCommand);
                                            ////cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_buyer", "mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' and ccode= '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '", ref dbCommand);



                                            cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mutregister", "token_id, ccode, mut_type, mut_name, mut_info_date ,ref_date2", "'" + dsappl.Tables[0].Rows[0]["application_id"].ToString() + "', '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " ', " + dsappl.Tables[0].Rows[0]["mut_type"].ToString() + " , '" + dsappl.Tables[0].Rows[0]["mut_name"].ToString() + "', '" + dsappl.Tables[0].Rows[0]["application_date"].ToString() + "', '" + dsappl.Tables[0].Rows[0]["mayatdate"].ToString() + "'", ref dbCommand);
                                            //// cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mutregister", "mut_no,ccode, mut_type, mut_name, mut_info_date ,ref_date2,mut_status_code,ref_no2", "'" + Convert.ToString(ViewState["mut_no"]) + "', '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " ', " + dsappl.Tables[0].Rows[0]["mut_type"].ToString() + " , '" + dsappl.Tables[0].Rows[0]["mut_name"].ToString() + "', '" + dsappl.Tables[0].Rows[0]["application_date"].ToString() + "', '" + dsappl.Tables[0].Rows[0]["mayatdate"].ToString() + "',1,'revised_flow'", ref dbCommand);

                                            for (int j = 0; j < dsappl.Tables["ds_mutkhr"].Rows.Count; j++)
                                            {
                                                cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mut_kharedi", "token_id, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "'" + dsappl.Tables[1].Rows[j]["waras_id"].ToString() + "','" + dsappl.Tables[1].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin"].ToString() + "' , '" + dsappl.Tables[1].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin8"].ToString() + "'", ref dbCommand);
                                                ////   cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi", "mut_no, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,or_code3", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[1].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin"].ToString() + "' , '" + dsappl.Tables[1].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[1].Rows[j]["pin8"].ToString() + "',64", ref dbCommand);

                                            }
                                            for (int j = 0; j < dsappl.Tables["ds_mutkhr_seller"].Rows.Count; j++)
                                            {
                                                cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mut_kharedi_seller", "token_id, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, fname", "'" + dsappl.Tables[2].Rows[j]["application_id"].ToString() + "','" + dsappl.Tables[2].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin"].ToString() + "' , '" + dsappl.Tables[2].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin8"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["khata_no"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["mayat_fullname"].ToString() + "'", ref dbCommand);
                                                ////   cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_seller", "mut_no, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, fname, seller_name,seller_usrno", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[2].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin"].ToString() + "' , '" + dsappl.Tables[2].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["pin8"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["khata_no"].ToString() + "', '" + dsappl.Tables[2].Rows[j]["mayat_fullname"].ToString() + "','YES',64", ref dbCommand);

                                            }

                                            for (int j = 0; j < dsappl.Tables["ds_mutkhr_buyer"].Rows.Count; j++)
                                            {
                                                if (Convert.ToBoolean(dsappl.Tables["ds_mutkhr_buyer"].Rows[j]["waras_mayat_flag"]) == true)
                                                {
                                                    cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mut_kharedi_buyer", "token_id,ccode,buyer_relation, fname,mname,lname,topan_name,buyer_age,usrno , pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,buyer_mname,buyer_lname,buyer_topan_name", "'" + dsappl.Tables[3].Rows[j]["waras_id"].ToString() + "','" + dsappl.Tables[3].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["relationwith_mayat1"].ToString() + "','" + dsappl.Tables[3].Rows[j]["waras_fname"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["waras_mname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_lname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_topanname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_ageyears"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["usrno"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["pin"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin8"].ToString() + "','मयत','2','" + dsappl.Tables[3].Rows[j]["waras_mayat_date"].ToString() + "'", ref dbCommand);
                                                }
                                                else
                                                {
                                                    cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mut_kharedi_buyer", "token_id,ccode,buyer_relation, fname,mname,lname,topan_name,buyer_age,usrno , pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,buyer_mname,buyer_lname", "'" + dsappl.Tables[3].Rows[j]["waras_id"].ToString() + "','" + dsappl.Tables[3].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["relationwith_mayat1"].ToString() + "','" + dsappl.Tables[3].Rows[j]["waras_fname"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["waras_mname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_lname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_topanname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_ageyears"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["usrno"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["pin"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin8"].ToString() + "','हयात','1'", ref dbCommand);
                                                }

                                                ////   cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_buyer", "mut_no,ccode,buyer_relation, fname,mname,lname,topan_name,buyer_age,usrno , pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, buyer_doc_type1", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[3].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["relationwith_mayat1"].ToString() + "','" + dsappl.Tables[3].Rows[j]["waras_fname"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["waras_mname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_lname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_topanname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_ageyears"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["usrno"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["pin"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin8"].ToString() + "',64", ref dbCommand);

                                            }


                                            ////for (int j = 0; j < dsappl.Tables["ds_mutkhr_buyer"].Rows.Count; j++)
                                            ////{
                                            ////    cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".pde_mut_kharedi_buyer", "token_id,ccode,buyer_relation, fname,mname,lname,topan_name,buyer_age,usrno , pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "'" + dsappl.Tables[3].Rows[j]["waras_id"].ToString() + "','" + dsappl.Tables[3].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["relationwith_mayat1"].ToString() + "','" + dsappl.Tables[3].Rows[j]["waras_fname"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["waras_mname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_lname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_topanname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_ageyears"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["usrno"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["pin"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin8"].ToString() + "'", ref dbCommand);
                                            ////    ////   cls.funInserSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_buyer", "mut_no,ccode,buyer_relation, fname,mname,lname,topan_name,buyer_age,usrno , pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, buyer_doc_type1", "'" + Convert.ToString(ViewState["mut_no"]) + "','" + dsappl.Tables[3].Rows[j]["ccode"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["relationwith_mayat1"].ToString() + "','" + dsappl.Tables[3].Rows[j]["waras_fname"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["waras_mname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_lname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_topanname"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["waras_ageyears"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["usrno"].ToString() + "' , '" + dsappl.Tables[3].Rows[j]["pin"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin1"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin2"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin3"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin4"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin5"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin6"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin7"].ToString() + "', '" + dsappl.Tables[3].Rows[j]["pin8"].ToString() + "',64", ref dbCommand);

                                            ////}

                                            dbTransaction.Commit();

                                            Button btnPush = (Button)item.FindControl("btnPushEntry");
                                            btnPush.Enabled = false;

                                            Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                            btnSave.Enabled = true;
                                            btnSave.Text = "वारस नोंदवही पहा व साठवा";

                                            string popupScript1 = "alert('माहिती साठवली.');";
                                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                                        }
                                        else
                                        {
                                            Button btnPush = (Button)item.FindControl("btnPushEntry");
                                            btnPush.Enabled = false;

                                            Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                                            btnSave.Enabled = false;

                                            Button btnReject = (Button)item.FindControl("btnRejectEntry");
                                            btnReject.Enabled = false;

                                            string popupScript1 = "alert('Mutation is already generated for this entry.');";
                                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                                        }
                                        // }
                                    }
                                    catch (Exception ex)
                                    {
                                        dbTransaction.Rollback();
                                        string popupScript1 = "alert('" + Convert.ToString(ex.Message) + "');";
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                                    }
                                }
                            }
                            connection.Close();
                        }
                    }
                    else
                    {
                        pde2eferfarservice.PdeEferfarWebserviceSoapClient pde2eferfarWS = new pde2eferfarservice.PdeEferfarWebserviceSoapClient();
                        bool flag = pde2eferfarWS.PushEntryByTokenId(Convert.ToInt32(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), muttype, 0);

                        if (flag == true)
                        {

                            cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mutregister", "mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' and ccode= '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '");
                            cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi", "mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' and ccode= '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '");
                            cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_seller", "mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' and ccode= '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '");
                            cls.funDeleteRecord((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_buyer", "mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' and ccode= '" + dsappl.Tables[0].Rows[0]["ccode"].ToString() + " '");

                            cls.funInsertValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mutregister", "", "select distinct ccode, " + Convert.ToString(ViewState["mut_no"]) + ", current_date, mut_type, mut_name, mut_info_date, notice_issue_date, notice_inti_date, notice_period, notice_board_date, notice_code, certi_inti_date, talathi_id, mut_status_code, circle_id, circle_remark, sdo_id, sdo_remark, table_name, ref_no1, ref_no2, ref_date1, ref_date2, amount, notice_last_date, gen_type, gen_subtype, from_date, muktiar, mutcheck, mutation_result, isobjection from " + (string)Session["SchemaName"] + ".pde_mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Session["app_id"]);
                            cls.funInsertValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi", "", "select distinct ccode, " + Convert.ToString(ViewState["mut_no"]) + ", ref_no1, ref_date1, ref_no2, ref_date2, amount, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, table_name, or_code1, or_code2, or_code3, or_code4, remark, other_rights from " + (string)Session["SchemaName"] + ".pde_mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Session["app_id"]);
                            cls.funInsertValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_seller", "", "select distinct ccode, " + Convert.ToString(ViewState["mut_no"]) + ", seller_name, seller_khata_no, seller_area_h, seller_usrno, fname, mname, lname, topan_name, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_area_culti, seller_area_pot, seller_area_pot2, judi, seller_anne, seller_pai, remark, usrno, seller_area_tot, anne, pai, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment from " + (string)Session["SchemaName"] + ".pde_mut_kharedi_seller where ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Session["app_id"]);
                            cls.funInsertValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_buyer", "", "select distinct ccode, " + Convert.ToString(ViewState["mut_no"]) + ", buyer_fname, buyer_mname, buyer_lname, buyer_topan_name, buyer_area_culti, buyer_area_pot, buyer_area_pot2, judi, buyer_khata_no, buyer_userno, buyer_khata_type, buyer_age, buyer_relation, buyer_apk, buyer_true, byuer_doc_type1, byuer_doc_type2, address, fname, mname, lname, topan_name, usrno, buyer_doc_type1, buyer_doc_type2, khata_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, buyer_area_tot, buyer_anne, buyer_pai, buyer_name, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment from " + (string)Session["SchemaName"] + ".pde_mut_kharedi_buyer where ccode='" + Convert.ToString(Session["ccode"]) + "' and token_id=" + Session["app_id"]);


                            Button btnPush = (Button)item.FindControl("btnPushEntry");
                            btnPush.Enabled = false;

                            Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                            btnSave.Enabled = true;

                            Button btnReject = (Button)item.FindControl("btnRejectEntry");
                            btnReject.Enabled = true;
                            string popupScript1 = "alert('माहिती साठवली.');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        }
                        else
                        {
                            Button btnPush = (Button)item.FindControl("btnPushEntry");
                            btnPush.Enabled = true;

                            Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                            btnSave.Enabled = false;

                            Button btnReject = (Button)item.FindControl("btnRejectEntry");
                            btnReject.Enabled = true;
                            string popupScript1 = "alert('PDEToEferfar Service: माहिती साठवली नाही.');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string popupScript1 = "alert('" + Convert.ToString(ex.Message) + "');";

                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);

            }
        }
        else if (e.CommandName == "ViewApplication")
        {
            ListViewItem item = e.Item;
            int i = Convert.ToInt32(e.CommandArgument);
            string dist_code = Session["DistCode"].ToString().Trim();
            string tal_code = Session["TalukaCode"].ToString().Trim();
            string vil_code = Session["ccode"].ToString().Trim();
            //   string id = lstViewApplns.SelectedValue.ToString();
            Session["app_id"] = lstViewApplns.DataKeys[item.DataItemIndex]["application_id"].ToString();
            DataSet dsAllEntries = pdeservice.GetApplicationsByVillage(dist_code, tal_code, vil_code, "", "", "", "");
            if (dsAllEntries == null || dsAllEntries.Tables.Count == 0 || dsAllEntries.Tables[0].Rows.Count == 0)
            {
                string popupScript1 = "alert('PDE Service : माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                return;
            }

            if (dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'").Count() == 0)
            {
                string popupScript1 = "alert('सदर अर्जाची माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                return;
            }

            foreach (DataRow dr in dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'"))
            {
                muttype = Convert.ToString(dr["mut_type"]);
            }
            Session["mut_type"] = muttype;
            string dsViewappl = pdeservice.ViewEntryByTokenID(dist_code, tal_code, vil_code, Convert.ToString(Session["app_id"]), Convert.ToString(Session["mut_type"]), "", "", "", "");
            // Response.Write(dsViewappl);

            Session["Viewappl"] = dsViewappl;

            if (dsViewappl == "")
            {
                string popupScript1 = "alert('र्माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                Button btnPush = (Button)item.FindControl("btnPushEntry");
                btnPush.Enabled = false;

                Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                btnSave.Enabled = false;

                Button btnReject = (Button)item.FindControl("btnRejectEntry");
                btnReject.Enabled = false;
                return;
            }
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "window.open('repo_rptApplication.aspx'); ", true);
            // ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('rptApplication.aspx');"));
        }
        else if (e.CommandName == "ViewAttachments")
        {
            string mimeType = string.Empty;
            ListViewItem item = e.Item;
            int i = Convert.ToInt32(e.CommandArgument);
            string dist_code = Session["DistCode"].ToString().Trim();
            string tal_code = Session["TalukaCode"].ToString().Trim();
            string vil_code = Session["ccode"].ToString().Trim();
            //   string id = lstViewApplns.SelectedValue.ToString();
            Session["app_id"] = lstViewApplns.DataKeys[item.DataItemIndex]["application_id"].ToString();
            DataSet dsAllEntries = pdeservice.GetApplicationsByVillage(dist_code, tal_code, vil_code, "", "", "", "");
            if (dsAllEntries == null || dsAllEntries.Tables.Count == 0 || dsAllEntries.Tables[0].Rows.Count == 0)
            {
                string popupScript1 = "alert('PDE Service : माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                return;
            }

            if (dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'").Count() == 0)
            {
                string popupScript1 = "alert('सदर अर्जाची माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                return;
            }
            foreach (DataRow dr in dsAllEntries.Tables[0].Select("application_id = '" + Convert.ToString(Session["app_id"]) + "'"))
            {
                muttype = Convert.ToString(dr["mut_type"]);
            }
            Session["mut_type"] = muttype;
            files = pdeservice.GetAttachedFilesDS(dist_code, tal_code, vil_code, Convert.ToString(Session["app_id"]), Convert.ToString(Session["mut_type"]), "", "", "", "");

            Session["files"] = files;

            if (files == null)
            {
                string popupScript1 = "alert('र्माहिती उपलब्ध नाही.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                Button btnPush = (Button)item.FindControl("btnPushEntry");
                btnPush.Enabled = false;

                Button btnSave = (Button)item.FindControl("btnSaveMUtation");
                btnSave.Enabled = false;

                Button btnReject = (Button)item.FindControl("btnRejectEntry");
                btnReject.Enabled = false;
                return;
            }
            // ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('frm_attachments.aspx');"));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "window.open('utility_frm_attachments.aspx'); ", true);


            //for (int j = 0; j < files.Length; j++)
            //{

            //    dt.Columns.Add("file");

            //    DataRow dr = dt.NewRow();
            //    dr["file"] = txtFname.Text.ToString();
            //    gdvWarasNames.DataSource = newDtable;
            //    gdvWarasNames.DataBind();
            //    Response.Buffer = true;
            //    Response.Clear();
            //    Response.ClearContent();    // Add this line
            //    Response.ClearHeaders();    // Add this line
            //    Response.ContentType = mimeType;
            //    Response.AddHeader("content-disposition", "attachment; filename=Application_" + j + ".pdf");
            //    Response.BinaryWrite(files[j]);
            //    Response.Flush();
            //}
            //gdvWarasNames.DataSource = newDtable;
            //gdvWarasNames.DataBind();

            //foreach (byte[] file in files)
            //{

            //    Response.Buffer = true;
            //    Response.Clear();
            //    Response.ContentType = mimeType;
            //    Response.AddHeader("content-disposition", "attachment; filename=Application_1.pdf");
            //    Response.BinaryWrite(file);
            //    Response.Flush(); 
            //}




        }
    }

    public string CreateDirectory(string DistCode, string TalukaCode, string ccode, string mut_no)
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        startPath = drive + @"\\MAHARASHTRA\\" + DistCode.Trim() + @"\\" + TalukaCode.Trim() + @"\\" + ccode.Trim() + @"\\Case Files\\" + mut_no + "\\";

        if (!Directory.Exists(startPath.ToLower()))
            Directory.CreateDirectory(startPath);
        return startPath;
    }

    public string CreateDirectory_6C(string DistCode, string TalukaCode, string ccode, string mut_no)
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        startPath = drive + @"\\MAHARASHTRA\\" + DistCode.Trim() + @"\\" + TalukaCode.Trim() + @"\\" + ccode.Trim() + @"\\6C Case Files\\" + mut_no + "\\";

        if (!Directory.Exists(startPath.ToLower()))
            Directory.CreateDirectory(startPath);
        return startPath;
    }







    public void OpenNewWindow1(string url)
    {
        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "newWindow", String.Format("window.open('{0}')", url), true);
        // window.open("Sample.htm", null,"height=200,width=400,status=yes,toolbar=no,menubar=no,location=no");
        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(),, "newWindow", String.Format(" window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no'):</>",url));

    }

    protected void lstViewApplns_LayoutCreated(object sender, EventArgs e)
    {

    }

    protected void lstViewApplns_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        string mut_name = string.Empty;
        if (e.Item.ItemType == ListViewItemType.DataItem)
        {
            // Display the email address in italics.
            mut_name = ((Label)e.Item.FindControl("lbl_mutname")).Text;

            if (mut_name == "हस्तलिखित व संगणीकृत सातबारा मध्ये तफावत दुरुस्तीसाठी करावयाचा अर्ज")
            {
                ((Button)e.Item.FindControl("btnPushEntry")).Text = "अर्ज पोच झाल्याचा शेरा";
                ((Button)e.Item.FindControl("btnSaveMUtation")).Text = "कारवाई झाल्याचा शेरा";

                ((Button)e.Item.FindControl("btnPushEntry")).Enabled = true;
                ((Button)e.Item.FindControl("btnSaveMUtation")).Enabled = true;
            }

        }
    }

    protected void lstViewApplns_Sorting(object sender, ListViewSortEventArgs e)
    {

    }

    protected void lstViewApplns_Sorted(object sender, EventArgs e)
    {

    }


    protected void btnsaveremark_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtremark.Text.Trim() != "" && ddl0.SelectedIndex > 0)
            {
                PdeWebService.PdeEferfarWebserviceSoapClient pdeservice = new PdeWebService.PdeEferfarWebserviceSoapClient();
                bool status = pdeservice.SetApplicationStatusEntry(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["appid"]), "", "", "", ddl0.SelectedValue, ddl0.SelectedItem.Text, txtremark.Text, "", "", "");
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup').style.display = 'none';", true);
                string popupScript1 = "";
                if (status == true)
                {
                    popupScript1 = "alert('अर्ज त्रुटी पूर्ततेसाठी पाठविला आहे.');";

                }
                else
                {
                    popupScript1 = "alert('सदर अर्ज हा मंडळ अधिकारी यांनी मंजूर केला असल्यामुळे त्रुटी पुरतेतेसाठी परत पाठवता येणार नाही.');";
                }
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                string ccode = cls.funReturnsingleValue(Convert.ToString(Session["DataBaseName"]), "select string_agg('\'''||ccode||'\''',',') from " + Convert.ToString(Session["SchemaName"]) + ".m_officermast where username='" + Convert.ToString(Session["UserName"]) + "'");
                DataSet ds_pde = pdeservice.GetPendancyByVillage(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["TalukaCode"]), ccode);
                if (ds_pde != null && ds_pde.Tables[0].Rows.Count > 0)
                {
                    Cache.Remove(Convert.ToString(Session["UserName"]) + "PDEPendancy");
                    Cache.Add(Convert.ToString(Session["UserName"]) + "PDEPendancy", ds_pde, null, DateTime.Now.AddHours(1), Cache.NoSlidingExpiration, CacheItemPriority.Normal, null);

                }

                txtremark.Text = "";
                btnImport_Click("", e);
            }
            else
            {
                string popupScript1 = "alert('कृपया, शेरा भरा.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup').style.display = 'Block';", true);
            }
        }
        catch (Exception ex)
        {
            string popupScript1 = "alert('" + Convert.ToString(ex.Message) + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (txtDeal.Text != "")
        {
            //27/05/2025
            //if (Convert.ToString(Session["mut_type"]) == "5")
            if (Convert.ToString(Session["mut_type"]) == "5" || Convert.ToString(Session["mut_type"]) == "25")
            {
                string popupScript1 = "alert('कृपया, वारसनोंदवहीचा तपशील योग्य असेल तर वारस नोंदवहीची माहिती साठवा करण्यासाठी वारस नोंदवही पहा व साठवा या बटणावर क्लिक करा.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
            }
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup2').style.display = 'none';", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup2').style.display = 'Block';", true);
            string popupScript1 = "alert('कृपया, फेरफाराचा तपशील भरा.');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        txtDeal.Text = "";
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup2').style.display = 'none';", true);
    }
    protected void txtcancel_reject_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup').style.display = 'none';", true);
    }
    protected void btnCancel_initial_Click(object sender, EventArgs e)
    {
        txtRemark_Initial.Text = "";
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup3').style.display = 'none';", true);
        ViewState["isFinal"] = false;
    }
    protected void btnSaveRemark_Initial_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtRemark_Initial.Text.Trim() != "")
            {
                PdeWebService.PdeEferfarWebserviceSoapClient pdeservice = new PdeWebService.PdeEferfarWebserviceSoapClient();
                if (ViewState["isFinal"] != null && Convert.ToBoolean(ViewState["isFinal"]) == true)
                {
                    pdeservice.SetApplicationStatus7Corr(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["appid"]), "", "", "", "", "F", txtRemark_Initial.Text, "", "", "");
                    ViewState["isFinal"] = false;
                }
                else
                {
                    pdeservice.SetApplicationStatus7Corr(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(ViewState["appid"]), "", "", "", "", "I", txtRemark_Initial.Text, "", "", "");
                }
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup').style.display = 'none';", true);
                string popupScript1 = "alert('शेरा साठवला गेला आहे.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                txtremark.Text = "";
                btnImport_Click("", e);
            }
            else
            {
                string popupScript1 = "alert('कृपया, योग्य शेरा भरा.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup').style.display = 'Block';", true);
            }
        }
        catch (Exception ex)
        {
            string popupScript1 = "alert('" + Convert.ToString(ex.Message) + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript1", popupScript1, true);
        }
    }
}
