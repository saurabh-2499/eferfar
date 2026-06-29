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
using System.ComponentModel;
using System.Reflection;

public partial class PgAreaCorrectionApproval : System.Web.UI.Page
{
    clscommonfunedit objcomedit;
    clsCommonFunction obj;
    clscommonfun con;
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objcomedit = new clscommonfunedit((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
        con = new clscommonfun((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    lblMutNoDisp.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                    obj.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlOrderof, Convert.ToString(Session["SchemaName"]) +".m_gensub", "gen_subtype,gen_subname", "mut_type=6 and gen_type=1", "gen_subtype");
                    obj.funSetDropDownListLinkageDB(ref ddlFefarType, "rcis_uni.m_area_correction", "mut_type ,mut_name", "mut_type >0", "mut_type");
                    Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
                    Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती करणे";

                    string pincase = "rtrim((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                    pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END),'/')AS pins";
                    DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", " distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, ''  is_khata_selected," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=0  union (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8, ''  is_khata_selected," + pincase + " from " + Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k where ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=0) ", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {

                        DataTable Finaldt = new DataTable();
                        Finaldt.Columns.Add("survey");
                        Finaldt.Columns.Add("f7a");
                        Finaldt.Columns.Add("f7k");
                        Finaldt.Columns.Add("pin");
                        Finaldt.Columns.Add("pin1");
                        Finaldt.Columns.Add("pin2");
                        Finaldt.Columns.Add("pin3");
                        Finaldt.Columns.Add("pin4");
                        Finaldt.Columns.Add("pin5");
                        Finaldt.Columns.Add("pin6");
                        Finaldt.Columns.Add("pin7");
                        Finaldt.Columns.Add("pin8");
                        Finaldt.Columns.Add("is_khata_selected");

                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            DataRow dr = Finaldt.NewRow();
                            dr["survey"] = Convert.ToString(ds.Tables[0].Rows[i]["pins"]);
                            dr["pin"] = Convert.ToString(ds.Tables[0].Rows[i]["pin"]);
                            dr["pin1"] = Convert.ToString(ds.Tables[0].Rows[i]["pin1"]);
                            dr["pin2"] = Convert.ToString(ds.Tables[0].Rows[i]["pin2"]);
                            dr["pin3"] = Convert.ToString(ds.Tables[0].Rows[i]["pin3"]);
                            dr["pin4"] = Convert.ToString(ds.Tables[0].Rows[i]["pin4"]);
                            dr["pin5"] = Convert.ToString(ds.Tables[0].Rows[i]["pin5"]);
                            dr["pin6"] = Convert.ToString(ds.Tables[0].Rows[i]["pin6"]);
                            dr["pin7"] = Convert.ToString(ds.Tables[0].Rows[i]["pin7"]);
                            dr["pin8"] = Convert.ToString(ds.Tables[0].Rows[i]["pin8"]);

                            String f7a = string.Empty;
                            DataSet dsf7a = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", "*, ''  is_khata_selected", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[i]["pin8"]) + "'", "");
                            if (dsf7a != null && dsf7a.Tables.Count > 0 && dsf7a.Tables[0].Rows.Count > 0)
                            {
                                // f7a = "जिरायत = '" + dsf7a.Tables[0].Rows[i]["jirayat_area_h_new"] + "'\t बागायत= '" + dsf7a.Tables[0].Rows[i]["bagayat_area_h_new"] + "'\t तरी= '" + dsf7a.Tables[0].Rows[i]["tari_area_h_new"] + "'\t वरकस= '" + dsf7a.Tables[0].Rows[i]["varkas_area_h_new"] + "'\t इतर= '" + dsf7a.Tables[0].Rows[i]["itar_area_h_new"] + "'\t एकुण लागवड योग्य = '" + dsf7a.Tables[0].Rows[i]["net_culti_area_h_new"] + "'\t आकारणी= '" + dsf7a.Tables[0].Rows[i]["assessment_new"] + "'\t  जुडी = '" + dsf7a.Tables[0].Rows[i]["judi_new"] + "'\t पो.ख. वर्ग-१= '" + dsf7a.Tables[0].Rows[i]["potkharaba_a_h_new"] + "'\t पो.ख. वर्ग-२= '" + dsf7a.Tables[0].Rows[i]["potkharaba_b_h_new"] + "'\t एन. ए .क्षेत्र= '" + dsf7a.Tables[0].Rows[i]["na_area_h_new"] + "'\t एन. ए .आकारणी= '" + dsf7a.Tables[0].Rows[i]["na_assessment_new"] + "'";
                                f7a = " जिरायत = " + dsf7a.Tables[0].Rows[0]["jirayat_area_h_new"] + "\t बागायत= " + dsf7a.Tables[0].Rows[0]["bagayat_area_h_new"] + "\t तरी= " + dsf7a.Tables[0].Rows[0]["tari_area_h_new"] + "\t वरकस= " + dsf7a.Tables[0].Rows[0]["varkas_area_h_new"] + "\t इतर= " + dsf7a.Tables[0].Rows[0]["itar_area_h_new"] + "\t \t एकुण लागवड योग्य = " + dsf7a.Tables[0].Rows[0]["net_culti_area_h_new"] + "\t आकारणी= " + dsf7a.Tables[0].Rows[0]["assessment_new"] + "\t  जुडी = " + dsf7a.Tables[0].Rows[0]["judi_new"] + "\t पो.ख. वर्ग-१= " + dsf7a.Tables[0].Rows[0]["potkharaba_a_h_new"] + "\t पो.ख. वर्ग-२= " + dsf7a.Tables[0].Rows[0]["potkharaba_b_h_new"] + "\t एन. ए .क्षेत्र= " + dsf7a.Tables[0].Rows[0]["na_area_h_new"] + "\t एन. ए .आकारणी= " + dsf7a.Tables[0].Rows[0]["na_assessment_new"] + "";
                            }
                            else
                            {
                                f7a = string.Empty;
                            }
                            dr[1] = f7a;
                            DataSet dsf7k = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k", "*, ''  is_khata_selected   ", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(ds.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[i]["pin8"]) + "' and marked<>'Y'", "");
                            string f7k = string.Empty;
                            if (dsf7k != null && dsf7k.Tables.Count > 0 && dsf7k.Tables[0].Rows.Count > 0)
                            {

                                for (int j = 0; j < dsf7k.Tables[0].Rows.Count; j++)
                                {
                                    // f7k =  f7k + "खाता.क्र.='" + dsf7k.Tables[0].Rows[j]["khata_no"] + "'\tनाव='" + dsf7k.Tables[0].Rows[j]["fname"] + "' '" + dsf7k.Tables[0].Rows[j]["mname"] + "' " + dsf7k.Tables[0].Rows[j]["lname"] + "' " + dsf7k.Tables[0].Rows[j]["topan_name"] + "'\tक्षेत्र='" + dsf7k.Tables[0].Rows[j]["total_area_h_new"] + "'\tआकारणी='" + dsf7k.Tables[0].Rows[j]["assessment_new"] + "'\tपोट.ख.क्षेत्र=='" + dsf7k.Tables[0].Rows[j]["potkharaba_new"] + "'\n ";
                                    f7k = f7k + "खाता.क्र.=" + dsf7k.Tables[0].Rows[j]["khata_no"] + "\t नाव=" + dsf7k.Tables[0].Rows[j]["fname"] + " " + dsf7k.Tables[0].Rows[j]["mname"] + " " + dsf7k.Tables[0].Rows[j]["lname"] + " " + dsf7k.Tables[0].Rows[j]["topan_name"] + "\tक्षेत्र=" + dsf7k.Tables[0].Rows[j]["total_area_h_new"] + "\tआकारणी=" + dsf7k.Tables[0].Rows[j]["assessment_new"] + "\tपोट.ख.क्षेत्र=" + dsf7k.Tables[0].Rows[j]["potkharaba_new"] + " \n ";
                                }
                            }
                            else
                            {
                                f7k = string.Empty;
                            }
                            dr[2] = f7k;
                            Finaldt.Rows.Add(dr);
                        }
                        if (Finaldt != null && Finaldt.Rows.Count > 0)
                        {
                            gdvForm7Khata.DataSource = Finaldt.DefaultView;
                            gdvForm7Khata.DataBind();

                            Session["dt"] = Finaldt;
                        }

                    }
                    else
                    {
                       
                        btnSave.Enabled = false;



                        lblF7kArea.Visible = false;
                        gdvForm7Khata.DataSource = null;
                        gdvForm7Khata.DataBind();


                      
                        string popupScript = "<script language='javascript'>alert('निवडलेल्या सदर गावात आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        //return;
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
    protected void txtOrderNo_TextChanged(object sender, EventArgs e)
    {

    }
    protected void drpSurveyNo_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtOrderNo.Text.Trim() == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('कृपया आदेश क्रमांक भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            if (txtOrderdate.Text.Trim() == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('कृपया आदेश दिनांक निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

            if (txtOrderDetails.Text.Trim() == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('कृपया आदेशाची संक्षिप्त माहिती भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            if(ddlFefarType.SelectedIndex== 0)
            {
                string popupScript = "<script language='javascript'>alert('कृपया आदेशाचा फेरफार प्रकार निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            if(ddlOrderof.SelectedIndex==0)
            {
                string popupScript = "<script language='javascript'>alert('कृपया आदेश पारित केलेले आधिकारी निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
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
                        try
                        {

                                foreach (GridViewRow gvr in gdvForm7Khata.Rows)
                                {
                                    CheckBox chkSelect = (CheckBox)gvr.FindControl("chkSelect");
                                    Label lblSurvey_no = (Label)gvr.FindControl("lblKhataNo");
                                    if (chkSelect.Checked == true)
                                    {

                                        DataRow[] dr = ((DataTable)Session["dt"]).Select("survey = '" + Convert.ToString(lblSurvey_no.Text) + "'");
                                        foreach (DataRow drnew in dr)
                                        {
                                            drnew["is_khata_selected"] = "Y";
                                        }

                                    }
                                    else
                                    {
                                        DataRow[] dr = ((DataTable)Session["dt"]).Select("survey = '" + Convert.ToString(lblSurvey_no.Text) + "'");
                                        foreach (DataRow drnew in dr)
                                        {
                                            drnew["is_khata_selected"] = "";
                                        }
                                    }
                                    ((DataTable)Session["dt"]).AcceptChanges();
                                }

                                DataTable dt = new DataTable();
                                dt = ((DataTable)Session["dt"]).Clone();


                               // for (int i = 0; i < gdvForm7Khata.Rows.Count; i++)
                                //for (int i = 0; i < ((DataTable)Session["dt"]).Rows.Count; i++)
                                //{
                                //   CheckBox chkSelect = (CheckBox)gdvForm7Khata.Rows[i].FindControl("chkSelect");

                                //Label pin = (Label)gdvForm7Khata.Rows[i].FindControl("lblPin");
                                //Label pin1 = (Label)gdvForm7Khata.Rows[i].FindControl("lblPin1");
                                //Label pin2 = (Label)gdvForm7Khata.Rows[i].FindControl("lblPin2");
                                //Label pin3 = (Label)gdvForm7Khata.Rows[i].FindControl("lblPin3");
                                //Label pin4 = (Label)gdvForm7Khata.Rows[i].FindControl("lblPin4");
                                //Label pin5 = (Label)gdvForm7Khata.Rows[i].FindControl("lblPin5");
                                //Label pin6 = (Label)gdvForm7Khata.Rows[i].FindControl("lblPin6");
                                //Label pin7 = (Label)gdvForm7Khata.Rows[i].FindControl("lblPin7");
                                //Label pin8 = (Label)gdvForm7Khata.Rows[i].FindControl("lblPin8");
                                //if (chkSelect.Checked == true)
                                //{
                                    foreach (DataRow dr in ((DataTable)Session["dt"]).Select("is_khata_selected = 'Y'"))
                                    {
                                        obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", " descripancy_status ='OK' , mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "'  and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  approval_flag=True  and mut_no=0  ", ref dbCommand, (string)Session["UserName"]);
                                        obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k", " descripancy_status ='OK' , mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "'  and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  approval_flag=True  and mut_no=0  ", ref dbCommand, (string)Session["UserName"]);
                                        int mkcnt = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "count(*)", "ccode='" + (string)Session["ccode"] + "' and mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "' and pin='" + Convert.ToString(dr["pin"]) + "'  and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'", "");
                                        if (mkcnt == 0)
                                        {
                                            dt.ImportRow(dr);
                                            obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,or_code4", "'" + (string)Session["ccode"] + "','" + Convert.ToString(dr["pin"]) + "', '" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "' ,'" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "', 1 ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,deal_text,deal_text_original_old ", "'" + (string)Session["ccode"] + "','" + Convert.ToString(dr["pin"]) + "', '" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "' ,'" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "','कलम १५५ च्या आदेशाने अहवाल १ ची दुरुस्ती करणे','" + txtOrderNo.Text.Trim().ToString() + "#" + txtOrderdate.Text.ToString() + "#" + txtOrderDetails.Text.ToString() + "#" + ddlOrderof.SelectedItem.Text.ToString() + "#" + ddlFefarType.SelectedItem.Text.ToString() + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        }
                                    }
                                //}
                            //}
                            string mutDate = System.DateTime.Now.ToString("dd/MM/yyyy");
                            mutDate = con.ConvertDateToddMMyyyyFormat(mutDate);
                            int cnt = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "count(*)", "ccode='" + (string)Session["ccode"] + "' and mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "'", "");
                            if (cnt == 0)
                            {
                                obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "','" + mutDate + "','" + Convert.ToString(Session["sub_mut_name"]) + "','113','1','" + Convert.ToString(Session["UserName"]) + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "'", "ccode = '" + Session["ccode"].ToString() + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                            //delete html712
                            clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), dt);
                            dbTransaction.Commit();
                            string popupScript = "<script language='javascript'>alert(' फेरफार क्रमांक " + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "  ची  माहिती साठवली आहे.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            gdvForm7Khata.DataSource = null;
                            gdvForm7Khata.DataBind();
                            Session["ds"] = null;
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
                }
                connection.Close();
            }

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
                            #region[--Deal Formation --]

                            string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";
                            string aadeshkarmank = string.Empty;
                            string aadeshdate = string.Empty;
                            string aadeshdetails = string.Empty;
                            //DataSet tbl_mutdeal = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "*", "ccode = '" + (string)Session["ccode"] + "' and  mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0], "");
                            //aadeshdetails = tbl_mutdeal.Tables[0].Rows[0]["deal_text_original_old"].ToString();
                            aadeshkarmank = txtOrderNo.Text.Trim();
                            aadeshdate = txtOrderdate.Text.Trim();
                            DataTable Finaldt = new DataTable();
                            Finaldt.Columns.Add("survey");
                            Finaldt.Columns.Add("f7a");
                            Finaldt.Columns.Add("f7k");
                            Finaldt.Columns.Add("pin");
                            Finaldt.Columns.Add("pin1");
                            Finaldt.Columns.Add("pin2");
                            Finaldt.Columns.Add("pin3");
                            Finaldt.Columns.Add("pin4");
                            Finaldt.Columns.Add("pin5");
                            Finaldt.Columns.Add("pin6");
                            Finaldt.Columns.Add("pin7");
                            Finaldt.Columns.Add("pin8");
                            DataSet dsf7k = new DataSet();
                            DataSet dsf7a = new DataSet();
                            string Deal_VI = string.Empty;
                            Deal_VI = "नोंदीचा प्रकार : " + Convert.ToString(Session["sub_mut_name"]).Trim() + "\n &nbsp;" + "फेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\n &nbsp; माहिती मिळालेचा दिनांक :- " + Convert.ToString(Session["MutationDetail"]).Split('#')[4] + "\n\n";
                            DataSet dsAh = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", " distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "  union (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase + " from " + Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k where ccode='" + Convert.ToString(Session["ccode"]) + "' and approval_flag=true and mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + ") ", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");
                            if (dsAh != null && dsAh.Tables.Count > 0 && dsAh.Tables[0].Rows.Count > 0)
                            {
                                for (int i = 0; i < dsAh.Tables[0].Rows.Count; i++)
                                {
                                    DataRow dr = Finaldt.NewRow();
                                    dr["survey"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pins"]);
                                    dr["pin"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]);
                                    dr["pin1"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]);
                                    dr["pin2"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]);
                                    dr["pin3"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]);
                                    dr["pin4"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]);
                                    dr["pin5"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]);
                                    dr["pin6"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]);
                                    dr["pin7"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]);
                                    dr["pin8"] = Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]);

                                    String f7a = string.Empty;
                                    dsf7a = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]) + "'", "");
                                    if (dsf7a != null && dsf7a.Tables.Count > 0 && dsf7a.Tables[0].Rows.Count > 0)
                                    {
                                        // f7a = "जिरायत = '" + dsf7a.Tables[0].Rows[i]["jirayat_area_h_new"] + "'\t बागायत= '" + dsf7a.Tables[0].Rows[i]["bagayat_area_h_new"] + "'\t तरी= '" + dsf7a.Tables[0].Rows[i]["tari_area_h_new"] + "'\t वरकस= '" + dsf7a.Tables[0].Rows[i]["varkas_area_h_new"] + "'\t इतर= '" + dsf7a.Tables[0].Rows[i]["itar_area_h_new"] + "'\t एकुण लागवड योग्य = '" + dsf7a.Tables[0].Rows[i]["net_culti_area_h_new"] + "'\t आकारणी= '" + dsf7a.Tables[0].Rows[i]["assessment_new"] + "'\t  जुडी = '" + dsf7a.Tables[0].Rows[i]["judi_new"] + "'\t पो.ख. वर्ग-१= '" + dsf7a.Tables[0].Rows[i]["potkharaba_a_h_new"] + "'\t पो.ख. वर्ग-२= '" + dsf7a.Tables[0].Rows[i]["potkharaba_b_h_new"] + "'\t एन. ए .क्षेत्र= '" + dsf7a.Tables[0].Rows[i]["na_area_h_new"] + "'\t एन. ए .आकारणी= '" + dsf7a.Tables[0].Rows[i]["na_assessment_new"] + "'";
                                        f7a = "जिरायत = " + dsf7a.Tables[0].Rows[0]["jirayat_area_h_new"] + "\t बागायत= " + dsf7a.Tables[0].Rows[0]["bagayat_area_h_new"] + "\t तरी= " + dsf7a.Tables[0].Rows[0]["tari_area_h_new"] + "\t वरकस= " + dsf7a.Tables[0].Rows[0]["varkas_area_h_new"] + "\t इतर= " + dsf7a.Tables[0].Rows[0]["itar_area_h_new"] + "\n एकुण लागवड योग्य = " + dsf7a.Tables[0].Rows[0]["net_culti_area_h_new"] + "\t आकारणी= " + dsf7a.Tables[0].Rows[0]["assessment_new"] + "\t  जुडी = " + dsf7a.Tables[0].Rows[0]["judi_new"] + "\t पो.ख. वर्ग-१= " + dsf7a.Tables[0].Rows[0]["potkharaba_a_h_new"] + "\n पो.ख. वर्ग-२= " + dsf7a.Tables[0].Rows[0]["potkharaba_b_h_new"] + "\t एन. ए .क्षेत्र= " + dsf7a.Tables[0].Rows[0]["na_area_h_new"] + "\t एन. ए .आकारणी= " + dsf7a.Tables[0].Rows[0]["na_assessment_new"] + "";
                                    }
                                    else
                                    {
                                        f7a = string.Empty;
                                    }
                                    dr[1] = f7a;
                                    dsf7k = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dsAh.Tables[0].Rows[i]["pin8"]) + "' and marked<>'Y'", "");
                                    string f7k = string.Empty;
                                    if (dsf7k != null && dsf7k.Tables.Count > 0 && dsf7k.Tables[0].Rows.Count > 0)
                                    {
                                        for (int j = 0; j < dsf7k.Tables[0].Rows.Count; j++)
                                        {
                                            // f7k =  f7k + "खाता.क्र.='" + dsf7k.Tables[0].Rows[j]["khata_no"] + "'\tनाव='" + dsf7k.Tables[0].Rows[j]["fname"] + "' '" + dsf7k.Tables[0].Rows[j]["mname"] + "' " + dsf7k.Tables[0].Rows[j]["lname"] + "' " + dsf7k.Tables[0].Rows[j]["topan_name"] + "'\tक्षेत्र='" + dsf7k.Tables[0].Rows[j]["total_area_h_new"] + "'\tआकारणी='" + dsf7k.Tables[0].Rows[j]["assessment_new"] + "'\tपोट.ख.क्षेत्र=='" + dsf7k.Tables[0].Rows[j]["potkharaba_new"] + "'\n ";
                                            f7k = f7k + "खाता.क्र.=" + dsf7k.Tables[0].Rows[j]["khata_no"] + "\t नाव=" + dsf7k.Tables[0].Rows[j]["fname"] + " " + dsf7k.Tables[0].Rows[j]["mname"] + " " + dsf7k.Tables[0].Rows[j]["lname"] + " " + dsf7k.Tables[0].Rows[j]["topan_name"] + "\tक्षेत्र=" + dsf7k.Tables[0].Rows[j]["total_area_h_new"] + "\tआकारणी=" + dsf7k.Tables[0].Rows[j]["assessment_new"] + "\tपोट.ख.क्षेत्र=" + dsf7k.Tables[0].Rows[j]["potkharaba_new"] + " \n ";
                                        }
                                    }
                                    else
                                    {
                                        f7k = string.Empty;
                                    }
                                    dr[2] = f7k;
                                    Finaldt.Rows.Add(dr);
                                }
                                if (Finaldt != null && Finaldt.Rows.Count > 0)
                                {
                                    Session["dt"] = Finaldt;
                                }
                                if (Convert.ToString(aadeshdetails) != string.Empty)
                                {
                                    string[] tokens = aadeshdetails.Split('#');
                                    aadeshkarmank = tokens[0].ToString();
                                    aadeshdate = tokens[1].ToString();
                                }
                                string tashiladar_name = string.Empty;
                                string talathi_name = string.Empty;
                                string co_name = string.Empty;
                                if (dsf7a.Tables[0].Rows.Count > 0)
                                {
                                    tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                    talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                    co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7a.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                }
                                else
                                {
                                    if (dsf7k.Tables[0].Rows.Count > 0)
                                    {
                                        tashiladar_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "marathiname", "servarthid='" + dsf7k.Tables[0].Rows[0]["tahsildar_sevarthid"] + "'", "");
                                        talathi_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["talathi_sevarthid"] + "'", "");
                                        co_name = con.funReturnSingleValueLink(Convert.ToString(Session["DataBaseName"]), "rcis_uni.fpusers1", "trim(marathiname)", "servarthid='" + dsf7k.Tables[0].Rows[0]["circle_sevarthid"] + "'", "");
                                    }
                                }
                                if (talathi_name.Trim() == string.Empty && co_name.Trim() == string.Empty)
                                {

                                    DataSet dssevarth = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_officermast", "trim(username) as username,user_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                    if (dssevarth != null || dssevarth.Tables[0].Rows.Count > 0)
                                    {
                                        foreach (DataRow dr in dssevarth.Tables[0].Rows)
                                        {
                                            if (Convert.ToString(dr["user_type"]) == "1")
                                            {
                                                talathi_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='T' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                            }
                                            else if (Convert.ToString(dr["user_type"]) == "2")
                                            {
                                                co_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='C' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                            }

                                        }
                                    }

                                }
                                else if (talathi_name.Trim() == string.Empty)
                                {

                                    DataSet dssevarth = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_officermast", "trim(username) as username,user_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                    if (dssevarth != null || dssevarth.Tables[0].Rows.Count > 0)
                                    {
                                        foreach (DataRow dr in dssevarth.Tables[0].Rows)
                                        {
                                            if (Convert.ToString(dr["user_type"]) == "1")
                                            {
                                                talathi_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='T' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                            }
                                            else if (Convert.ToString(dr["user_type"]) == "2")
                                            {
                                                co_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='C' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                            }

                                        }
                                    }

                                }
                                else if (co_name.Trim() == string.Empty)
                                {
                                    DataSet dssevarth = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_officermast", "trim(username) as username,user_type", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                    if (dssevarth != null || dssevarth.Tables[0].Rows.Count > 0)
                                    {
                                        foreach (DataRow dr in dssevarth.Tables[0].Rows)
                                        {
                                            if (Convert.ToString(dr["user_type"]) == "1")
                                            {
                                                talathi_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='T' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                            }
                                            else if (Convert.ToString(dr["user_type"]) == "2")
                                            {
                                                co_name = con.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='C' and  servarthid='" + Convert.ToString(dr["username"]) + "' and user_status='L'", "");
                                            }

                                        }
                                    }
                                }

                                //// Deal_VI += "संगणकीकृत 7/12 वरील एकुण क्षेत्र व खातेदारांच्या नावावरील क्षेत्र तसेच गा.न.नं. 7 (आकारबंद) वरील क्षेत्र यामध्ये दुरुस्ती साठी  तहसिलदार / उप अधीक्षक भूमी अभिलेख   (" + tashiladar_name + ") यांनी त्यांचेकडील आदेश क्रमांक/ " + aadeshkarmank + "/" + System.DateTime.Now.Year + " दिनांक :- " + aadeshdate + " अन्वये  क.जा.प. / आकारफोड/ भूसंपादन निवाडा / बिनशेती आदेश / फाळणी बारा / शुद्धीपत्र प्रमाणे खालीलप्रमाणे क्षेत्र दुरुस्तीसाठी फेरफार नोंद घेण्यात आली आहे.  ग्राम महसूल अधिकारी " + talathi_name + " व मंडळ अधिकारी " + co_name + " यांनी सादर केलेल्या अहवालावरून तहसीलदार " + tashiladar_name + " यांनी खात्री करून गाव नमुना नं. ७ वरील एकूण क्षेत्र अथवा भोगवटादाराचे नावा समोरील क्षेत्र दुरुस्त करणेचा आदेश पारित केला आहे त्याप्रमाणे खाली नमूद स.नं/ गट नं. चे सातबारा मध्ये दुरुस्ती साठी नोंद केली .  \n";
                                Deal_VI += "महाराष्ट्र जमीन महसुल अधिनियम १९६६ च्या तरतुदी प्रमाणे भूमी अभिलेख विभागाच्या अधिकाऱ्यांच्या कडील " + ddlFefarType.SelectedItem.Text.ToString() + " या कारणाने या गावातील खाली नमूद केलेल्या संगणकीकृत स.क्र./ग.क्र. चे ७/१२ मध्ये गाव न.नं. ७ वरील एकूण क्षेत्र व भोगवटादाराचे नावा समोरील क्षेत्राची दुरुस्ती करणेचे साठी आदेश झाले आहेत. त्या आदेशाप्रमाणे फेरफार नोंद घेणेबाबत तहसीलदार " + Convert.ToString(Session["TalukaName"]) + " यांनी लेखी आदेश क्रमांक : कलम १५५ दुरुस्ती/आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती/" + aadeshkarmank + "/" + System.DateTime.Now.Year + " दिनांक : " + aadeshdate + " अन्वये क्षेत्र दुरुस्ती साठी फेरफार नोंद घेतली . अथवा तहसीलदार " + Convert.ToString(Session["TalukaName"]) + " यांनी त्यांचे कडील आदेशाने गाव नमुना ७ वरील मुळ क्षेत्र व भोगवटादाराचे नावा समोरील क्षेत्र दुरुस्त करणेचा आदेश पारित केला आहे. त्याप्रमाणे खाली नमूद स.क्र./ ग.क्र. चे सातबारा मध्ये क्षेत्र दुरुस्तीसाठी नोंद केली. \n"; 

                                for (int i = 0; i < Finaldt.Rows.Count; i++)
                                {
                                    Deal_VI += " स.क्र./ग.क्र. : " + Convert.ToString(Finaldt.Rows[i]["survey"]) + "\n गाव नमुना ७ वरील क्षेत्र :\n " + Convert.ToString(Finaldt.Rows[i]["f7a"]) + "\n भोगवटादाराचे नावासमोरील क्षेत्र :\n " + Convert.ToString(Finaldt.Rows[i]["f7k"]) + "\n";
                                    // Deal_VI += "खाता क्रमांक :-" + tbl_newsurvey_details.Tables[0].Rows[i]["khata_no"] + " , खातेदाराचे नाव :- " + tbl_newsurvey_details.Tables[0].Rows[i]["fullname"] + " , जुना फेरफार क्रमांक :-" + tbl_newsurvey_details.Tables[0].Rows[i]["old_mut_no"] + " ,  नवीन फेरफार क्रमांक :- " + tbl_newsurvey_details.Tables[0].Rows[i]["new_mut_no"] + " , स.नं/ग.नं :- " + tbl_newsurvey_details.Tables[0].Rows[i]["pins"] + "\n";
                                }
                            }


                            
                            #endregion[--End Deal Formation--]

                            obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "deal_text='" + Deal_VI + "'", " ccode='" + (string)Session["ccode"] + "'  and mut_no='" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "'", ref dbCommand, Convert.ToString(Session["UserName"]));

                            dbTransaction.Commit();
                            txtOrderdate.Text = string.Empty;
                            txtOrderNo.Text = string.Empty;
                            lblMutNoDisp.Text = string.Empty;
                            txtOrderDetails.Text = string.Empty;
                            ddlFefarType.SelectedIndex = 0;
                            ddlOrderof.SelectedIndex = 0;

                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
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
            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. ');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("utility_pgselectMutation.aspx", false);
    }
    protected void chkSelect_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkselect = (CheckBox)sender;
        if (chkselect.Checked == true)
        {
            btnSave.Enabled = true;
        }
    }
    protected void gdvForm7Khata_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {

    }
    protected void gdvForm7Khata_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            foreach (GridViewRow gvr in gdvForm7Khata.Rows)
            {
                CheckBox chkSelect = (CheckBox)gvr.FindControl("chkSelect");
                Label lblSurvey_no = (Label)gvr.FindControl("lblKhataNo");
                if (chkSelect.Checked == true)
                {

                    DataRow[] dr = ((DataTable)Session["dt"]).Select("survey = '" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "Y";
                    }

                }
                else
                {
                    DataRow[] dr = ((DataTable)Session["dt"]).Select("survey = '" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "";
                    }
                }
                ((DataTable)Session["dt"]).AcceptChanges();
            }

            gdvForm7Khata.PageIndex = e.NewPageIndex;
            //dgvVillageSelection.DataSource = ((DataSet)Session["ds"]).Tables[0];
            // dgvVillageSelection.DataBind();
            this.BindGrid(((DataTable)Session["dt"]), gdvForm7Khata, e.NewPageIndex);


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

    private void BindGrid(DataTable ds, GridView gdvForm7Khata, int pageindex)
    {
        try
        {
            if (ds.Rows.Count > 0)
            {
                int pagesize = gdvForm7Khata.PageSize;
                pageindex = pageindex + 1;
                gdvForm7Khata.DataSource = ds;
                gdvForm7Khata.DataBind();


                int i = 0;
                int j = 0;
                if (pageindex == 1)
                {
                    i = 0;
                    j = pagesize - 1;

                }
                else
                {
                    i = (pageindex - 1) * 10;
                    j = (pagesize * pageindex) - 1;
                }

                for (int k = i; k <= j; k++)
                {

                    if (k < ds.Rows.Count)
                    {
                        if (Convert.ToString(ds.Rows[k]["is_khata_selected"]).Trim() != string.Empty)
                        {
                            // CheckBox CheckBox1 = (CheckBox)dgvKhataCorrectionApproval.Rows[(i % 10)].FindControl("chkSelect");

                            CheckBox CheckBox1 = (CheckBox)gdvForm7Khata.Rows[(k % 10)].FindControl("chkSelect");
                            if (CheckBox1 != null)
                            {
                                if (Convert.ToString(ds.Rows[k]["is_khata_selected"]) == "Y")
                                    CheckBox1.Checked = true;
                                else
                                    CheckBox1.Checked = false;
                            }
                        }
                    }
                }


                //int i = 0;
                //foreach (DataRow dr in ds.Rows)
                //{
                //    if ((pageindex == 1 && i < pagesize) || (i > pagesize * (pageindex - 1) && i <= (pageindex) * pagesize))
                //    {
                //        if (Convert.ToString(dr["is_khata_selected"]).Trim() != string.Empty)
                //        {
                //            CheckBox chkSelect = (CheckBox)gdvForm7Khata.Rows[(i % 10)].FindControl("chkSelect");
                //            //Label is_khata_selected = (Label)dgvVillageSelection.Rows[i].FindControl("is_khata_selected");
                //            if (Convert.ToString(dr["is_khata_selected"]) == "Y")
                //                chkSelect.Checked = true;
                //            else
                //                chkSelect.Checked = false;
                //        }
                //    }
                //    i++;
                //}
                gdvForm7Khata.Visible = true;
                Session["ds"] = ds;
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