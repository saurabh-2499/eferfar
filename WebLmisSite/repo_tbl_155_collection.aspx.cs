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
using System.Web.Caching;
using System.ComponentModel;
using System.Reflection;

public partial class repo_tbl_155_collection : System.Web.UI.Page
{
    
    clsCommonFunctions objCommonFun;
    clsCommonFunction objclscommonfunction;
    clsForms objForms;
    clsReport objReport;
    void Page_PreInit(object sender, EventArgs e)
    {

        if ((string)Session["user_type"] == "C")
        {
            if (this.Page.Master.ToString() != "ASP.circlemaster_master")
                this.Page.MasterPageFile = "~/circlemaster.master";
        }

        else if (Convert.ToString(Session["user_type"]) == "DBA")
        {
            if (this.Page.Master.ToString() != "ASP.copy_of_innermaster_master")
                this.MasterPageFile = "~/Copy of InnerMaster.master";
        }
        objCommonFun = new clsCommonFunctions((clsUser)Session["User"]);
        objForms = new clsForms((clsUser)Session["User"]);
        objReport = new clsReport((clsUser)Session["User"]);
        objclscommonfunction = new clsCommonFunction((clsUser)Session["User"]);
        objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
        
    }
    DataSet ds = new DataSet();

    #region [-- Local Variables --]

    clsCommonFunction objclsCommFun;
    clscommonfunedit objclscommfunedit;



    #endregion

    protected void page_Init(object sender, EventArgs e)
    {
        // page init event is used for remove cache and initiate class library class objects
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objclsCommFun = new clsCommonFunction((clsUser)Session["User"]);
        objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objclscommonfunction = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Panel2.Visible = false;
               Panel2.Visible = true;
               
               BindGrid();
               
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript", popupScript, true);
        }
    }
    protected void chkayogya_CheckedChanged(object sender, EventArgs e)
    {
        Panel3.Visible = true;
        
        Panel4.Visible = true;
        lblMessage.Visible = false;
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
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
        }
    }

    public void BindGrid()
    {
        DataSet ds = new DataSet();

       // ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DistCode"]).Trim(), Session["SchemaName"].ToString(), "rcis_uni.tbl_155_kdm_cross", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,mut_name", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  (flag1 ='' or flag1 is null) and  (flag2 ='' or flag2 is null) ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no");
        ds = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DistCode"]).Trim(), Session["SchemaName"].ToString(), "rcis_uni.tbl_155_kdm_cross", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,mut_name", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  (flag1 ='Not OK') and  (flag2 ='' or flag2 is null) and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".tbl_155 where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type='999') and flag3<>'cd'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no");
        if (ds != null & ds.Tables[0].Rows.Count > 0)
        {
            dgtbl_155_collection.DataSource = ds.Tables[0].DefaultView;
            dgtbl_155_collection.DataBind();
            ds.Dispose();
        }
        else
        {
            dgtbl_155_collection.DataSource = ds.Tables[0].DefaultView;
            dgtbl_155_collection.DataBind();
            ds.Dispose();
            string popupScript = "alert('माहिती उपलब्ध नाही .');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupScript", popupScript, true);
            Panel3.Visible = false;
            Panel4.Visible = false;
        }
    }
    protected void btnsave_btm_Click(object sender, EventArgs e)
    {

        try
        {
            
            DataTable dt_survey_list = new DataTable();
            this.createTbl(ref dt_survey_list, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,mut_name", 11);

            foreach (GridViewRow gvrow in dgtbl_155_collection.Rows)
            {
                CheckBox Checkyogya = (CheckBox)gvrow.FindControl("chkyogya");
                CheckBox Checkayogya = (CheckBox)gvrow.FindControl("chkayogya");
                Label lblSurvey_no = (Label)gvrow.FindControl("lblSurvey_no");
                if (Checkyogya.Checked == true && Checkayogya.Checked == true)
                {
                    string popupscript = "alert('कृपया योग्य पर्याय निवडा.' )";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                }
                if (Checkyogya.Checked == true)
                {
                    DataRow drpins = dt_survey_list.NewRow();
                    drpins["pin"] = ((Label)gvrow.FindControl("lblpin")).Text;
                    drpins["pin1"] = ((Label)gvrow.FindControl("lblpin1")).Text;
                    drpins["pin2"] = ((Label)gvrow.FindControl("lblpin2")).Text;
                    drpins["pin3"] = ((Label)gvrow.FindControl("lblpin3")).Text;
                    drpins["pin4"] = ((Label)gvrow.FindControl("lblpin4")).Text;
                    drpins["pin5"] = ((Label)gvrow.FindControl("lblpin5")).Text;
                    drpins["pin6"] = ((Label)gvrow.FindControl("lblpin6")).Text;
                    drpins["pin7"] = ((Label)gvrow.FindControl("lblpin7")).Text;
                    drpins["pin8"] = ((Label)gvrow.FindControl("lblpin8")).Text;
                    drpins["mut_no"] = ((Label)gvrow.FindControl("lblmutno")).Text;
                    drpins["mut_name"] = ((Label)gvrow.FindControl("lblmutname")).Text;
                    dt_survey_list.Rows.Add(drpins);

                    if (dt_survey_list.Rows.Count > 0)
                    {
                        objclscommfunedit.funUpdateValueSevarthID(Convert.ToString(Session["DistCode"]).Trim(), "rcis_uni.tbl_155_kdm_cross", "flag1='OK',talathi_sevarthid='" + Convert.ToString(Session["UserName"]) + "',save_date=now(),approve_date=now()", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + drpins["pin"] + "' and pin1='" + drpins["pin1"] + "' and pin2='" + drpins["pin2"] + "' and pin3='" + drpins["pin3"] + "' and pin4='" + drpins["pin4"] + "' and pin6='" + drpins["pin6"] + "' and pin7='" + drpins["pin7"] + "' and pin8='" + drpins["pin8"] + "' and mut_no='" + drpins["mut_no"] + "' and mut_name='" + drpins["mut_name"] + "'", Convert.ToString(Session["UserName"]));
                        dt_survey_list.Rows.Remove(drpins);
                    }
                    BindGrid();

                    lblMessage.Visible = true;
                    lblMessage.Text = "माहिती साठवली.";
                 
                }
                else if (Checkayogya.Checked == true)
                {
                   
                    if (txtremark.Text == "")
                    {

                        string popupscript = "alert('कृपया शेरा भरा.' )";
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                        Panel3.Visible = true;
                    }
                    DataRow drpins = dt_survey_list.NewRow();
                    drpins["pin"] = ((Label)gvrow.FindControl("lblpin")).Text;
                    drpins["pin1"] = ((Label)gvrow.FindControl("lblpin1")).Text;
                    drpins["pin2"] = ((Label)gvrow.FindControl("lblpin2")).Text;
                    drpins["pin3"] = ((Label)gvrow.FindControl("lblpin3")).Text;
                    drpins["pin4"] = ((Label)gvrow.FindControl("lblpin4")).Text;
                    drpins["pin5"] = ((Label)gvrow.FindControl("lblpin5")).Text;
                    drpins["pin6"] = ((Label)gvrow.FindControl("lblpin6")).Text;
                    drpins["pin7"] = ((Label)gvrow.FindControl("lblpin7")).Text;
                    drpins["pin8"] = ((Label)gvrow.FindControl("lblpin8")).Text;
                    drpins["mut_no"] = ((Label)gvrow.FindControl("lblmutno")).Text;
                    drpins["mut_name"] = ((Label)gvrow.FindControl("lblmutname")).Text;
                    dt_survey_list.Rows.Add(drpins);

                    if (dt_survey_list.Rows.Count > 0)
                    {

                        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);
                        using (System.Data.Common.DbConnection connection = new NpgsqlConnection(_connectionString))
                        {
                            connection.Open();
                            System.Data.Common.DbTransaction dbTransaction;
                            using (dbTransaction = connection.BeginTransaction())
                            {
                                System.Data.Common.DbCommand dbCommand;
                                using (dbCommand = connection.CreateCommand())
                                {
                                    dbCommand.Transaction = dbTransaction;
                                    dbCommand.CommandType = CommandType.StoredProcedure;
                                    try
                                    {
                                        
                                        int count = 0;

                                        count = objclscommfunedit.funReturnSingleValueInt(Convert.ToString(Session["SchemaName"]) + ".tbl_155", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + drpins["pin"] + "' and pin1='" + drpins["pin1"] + "' and pin2='" + drpins["pin2"] + "' and pin3='" + drpins["pin3"] + "' and pin4='" + drpins["pin4"] + "' and pin6='" + drpins["pin6"] + "' and pin7='" + drpins["pin7"] + "' and pin8='" + drpins["pin8"] + "' and mut_type='999'", "", ref dbCommand);
                                        if(count==0)
                                        {
                                            objclscommfunedit.funUpdateValueSevarthID(Convert.ToString(Session["DistCode"]).Trim(), "rcis_uni.tbl_155_kdm_cross", "tahsildar_remark='" + txtremark.Text + "' , flag1='Not OK',flag2='Talathi',approve='t',talathi_sevarthid='" + Convert.ToString(Session["UserName"]) + "',save_date=Now(),approve_date=Now()", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + drpins["pin"] + "' and pin1='" + drpins["pin1"] + "' and pin2='" + drpins["pin2"] + "' and pin3='" + drpins["pin3"] + "' and pin4='" + drpins["pin4"] + "' and pin6='" + drpins["pin6"] + "' and pin7='" + drpins["pin7"] + "' and pin8='" + drpins["pin8"] + "' and mut_no='" + drpins["mut_no"] + "' and mut_name='" + drpins["mut_name"] + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,old_mut_no,mut_type,mut_name,approve,approve_date", "'" + Convert.ToString(Session["ccode"]) + "','" + drpins["pin"] + "','" + drpins["pin1"] + "','" + drpins["pin2"] + "','" + drpins["pin3"] + "','" + drpins["pin4"] + "','" + drpins["pin5"] + "','" + drpins["pin6"] + "','" + drpins["pin7"] + "','" + drpins["pin8"] + "','" + drpins["mut_no"] + "','999','सर्व्हे क्रमांक दुरुस्तीसाठी राखीव ठेवणे (मार्क करणे)','t',Now()", ref dbCommand);
                                        dbTransaction.Commit();
                                        dt_survey_list.Rows.Remove(drpins);

                                        BindGrid();

                                        lblMessage.Visible = true;
                                        lblMessage.Text = "माहिती साठवली.";
                                        txtremark.Text = "";
                                        Panel3.Visible = false;
                                        }
                                        else
                                        {
                                            
                                            lblMessage.Visible = true;
                                            lblMessage.Text = "सदर सर्वे क्रमांक हा खाता दुरुस्ती दरम्यान प्रमाणित केलेल्या इतर फेरफारांची दुरुस्ती या फेरफार साठी यापूर्वीच साठवण्यात आला आहे ";
                                        
                                            Checkayogya.Checked = false;
                                        }
                                        
                                        //dbTransaction.Commit();
                                        //dt_survey_list.Rows.Remove(drpins);
                                       
                                    }
                                    catch (Exception ex)
                                    {
                                        dbTransaction.Rollback();
                                        connection.Close();
                                    }
                                }

                            }

                        }

                       


                    }
                }

            }

            //BindGrid();
            
            //lblMessage.Visible = true;
            //lblMessage.Text = "माहिती साठवली.";
            txtremark.Text = "";
        
                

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
    protected void chkyogya_CheckedChanged(object sender, EventArgs e)
    {
        Panel4.Visible = true;
        lblMessage.Visible = false;
       
        
    }
    protected void dgtbl_155_collection_RowCommand(object sender, GridViewCommandEventArgs e)
    {
       
        if (e.CommandName == "6")
        {
            try
            {
                int i = Convert.ToInt32(e.CommandArgument);

                GridViewRow row = dgtbl_155_collection.Rows[i];

                Session["pin"] = ((Label)row.FindControl("lblpin")).Text;
                Session["pin1"] = ((Label)row.FindControl("lblpin1")).Text;
                Session["pin2"] = ((Label)row.FindControl("lblpin2")).Text;
                Session["pin3"] = ((Label)row.FindControl("lblpin3")).Text;
                Session["pin4"] = ((Label)row.FindControl("lblpin4")).Text;
                Session["pin5"] = ((Label)row.FindControl("lblpin5")).Text;
                Session["pin6"] = ((Label)row.FindControl("lblpin6")).Text;
                Session["pin7"] = ((Label)row.FindControl("lblpin7")).Text;
                Session["pin8"] = ((Label)row.FindControl("lblpin8")).Text;
                Session["val"] = ((Label)row.FindControl("lblmutno")).Text;
                Session["mut_name"] = ((Label)row.FindControl("lblmutname")).Text;

                Session["vname"] = Convert.ToString(Session["villagename"]); 
                Session["mut_type"] = "";   
               

                char[] charray = ((string)Session["pin"]).Trim().ToCharArray();
                string strSurvey = "";
                foreach (char ch in charray)
                {
                    if (ch >= '0' && ch <= '9')
                        strSurvey = strSurvey + ch;
                    else
                        break;
                }

                Session["strSurvey"] = strSurvey;
                string lbldistrictname = "", lbltalukaname = "";
                DataSet villageds = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["SchemaName"]) + ".m_taluka_census as t," + Convert.ToString(Session["SchemaName"]) + ".m_district_census as d," + Convert.ToString(Session["SchemaName"]) + ".fpusers as u", "d.district_name,t.taluka_name,d.district_code,t.taluka_code", "t.taluka_code=u.taluka_code and t.district_code=d.district_code", "");
                if (villageds != null && villageds.Tables.Count > 0 && villageds.Tables[0].Rows.Count > 0)
                {
                    lbldistrictname = villageds.Tables[0].Rows[0][0].ToString();
                    lbltalukaname = villageds.Tables[0].Rows[0][1].ToString();
                }
                Session["UserOprationType"] = " " + "#" + "C";
                Session["MutationDetail"] = (string)Session["val"];
                Session["VillageDetail"] = (string)Session["ccode"] + "#" + (string)Session["vname"] + "#" + " " + "#" + lbldistrictname + "#" + " " + "#" + lbltalukaname;
                // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "newWindow", String.Format("window.open('{0}');", "Report_6D.aspx"));
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", String.Format("window.open('{0}');", "CopyofReport_6D.aspx"), true);
            }
            catch (Exception ex)
            {
                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                if (Session["UserName"] != null)
                    error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
                else
                    error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
                string popupScript = "alert('" + error + "');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            }
        }
        if (e.CommandName == "7")
        {
            int i = Convert.ToInt32(e.CommandArgument);

            GridViewRow row = dgtbl_155_collection.Rows[i];



            Session["reportType"] = "";
           
                try
                {
                    Session["pin"] = ((Label)row.FindControl("lblpin")).Text;
                    Session["pin1"] = ((Label)row.FindControl("lblpin1")).Text;
                    Session["pin2"] = ((Label)row.FindControl("lblpin2")).Text;
                    Session["pin3"] = ((Label)row.FindControl("lblpin3")).Text;
                    Session["pin4"] = ((Label)row.FindControl("lblpin4")).Text;
                    Session["pin5"] = ((Label)row.FindControl("lblpin5")).Text;
                    Session["pin6"] = ((Label)row.FindControl("lblpin6")).Text;
                    Session["pin7"] = ((Label)row.FindControl("lblpin7")).Text;
                    Session["pin8"] = ((Label)row.FindControl("lblpin8")).Text;

                    Session["val"] = ((Label)row.FindControl("lblmutno")).Text;


                    //Session["strSurvey"] = ((Label)row.FindControl("lblmutno")).Text;

                    //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "newWindow", String.Format("window.open('{0}');", "repo_pg712.aspx"));
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", String.Format("window.open('{0}');", "repo_pg712.aspx"), true);
                    Session["reset"] = "";
                }
                catch (Exception ex)
                {
                    ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                    if (Session["UserName"] != null)
                        error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
                    else
                        error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mutno"]));
                    string popupScript = "alert('" + error + "');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                }
            
        }
    }
}