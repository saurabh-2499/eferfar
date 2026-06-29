using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using NpgsqlTypes;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Security.Cryptography;

public partial class utility_kdmcross : System.Web.UI.Page
{

    clscommonfun con;
    clsCommonFunction obj;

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
        Cache[Page.Request.FilePath + "page_heading"] = "CDKDCM";
    }
  
    //protected void btnSearchMutNo_Click(object sender, EventArgs e)
    //{
    //    try
    //    {

    //        if (txtMutNo.Text.Trim() !=  string.Empty && Convert.ToInt32(txtMutNo.Text) != 0)
    //        {

    //            int mutTypeCheck = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister", "distinct Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type=118 and mut_no = '"+txtMutNo.Text.Trim()+"' ", "");
    //            if(mutTypeCheck > 0)
    //            {

    //                int IXCheck = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister", "distinct Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type=118 and mut_no = '"+txtMutNo.Text.Trim()+"' and notice_inti_date is not null  ", "");
    //                if (IXCheck > 0)
    //                {

    //                    int transno = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct trans_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and newsurvey <> '' and close_decl=true and open_decl=true and approval_flag=true and mut_no='" + Convert.ToString(txtMutNo.Text.Trim()) + "'", "");

    //                    Session["transno"] = transno;
    //                    DataTable dtnewSurveyEntry = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey ", "distinct newsurvey,mut_no ", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and newsurvey <> '' and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(transno) + "'", "newsurvey");

    //                  ////  DataTable dt_sn = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey t ," + (string)Session["SchemaName"] + ".mutregister m", "distinct t.mut_no ", "t.ccode='" + Convert.ToString(Session["ccode"]) + "' and m.ccode=t.ccode   and m.mut_type=118 and mut_status_code =1 and t.mut_no =m.mut_no and newsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(transno) + "'  and t.mut_no<>0  ", "t.mut_no");

    //                    //if (dt_sn != null && dt_sn.Rows.Count == 1)
    //                    //{

    //                    DataTable dtnewSurveyMutationEntry = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey  ", "distinct newsurvey,mut_no ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and newsurvey <> ''  and close_decl=true and open_decl=true and approval_flag=true and trans_no='" + Convert.ToString(transno) + "'  and mut_no<>0 and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,mut_no) in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no from " + (string)Session["SchemaName"] + ".mut_kharedi_buyer where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + Convert.ToString(txtMutNo.Text.Trim()) + "') ", "");
    //                        if (dtnewSurveyEntry != null && dtnewSurveyEntry.Rows.Count > 0)
    //                        {
    //                            if (dtnewSurveyMutationEntry != null && dtnewSurveyMutationEntry.Rows.Count > 0)
    //                            {
    //                                if (dtnewSurveyEntry.Rows.Count != dtnewSurveyMutationEntry.Rows.Count )
    //                                {
    //                                    string survey = string.Empty;
    //                                    foreach (DataRow dr in dtnewSurveyEntry.Select("mut_no=0"))
    //                                    {
    //                                        survey += dr["newsurvey"] + " ,";

    //                                    }

    //                                    survey = survey.Trim(',');

    //                                    Session["survey"] = survey;
    //                                    //  btnDeclOpen.Enabled = false;
    //                                    //string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी  सर्व्हे क्रमांक " + survey + " साठी फेरफार साठविलेला नाही. सामान्य फेरफारातील, अपूर्ण फेरफाराची माहिती भरा या पर्यायातुन फेरफार क्रमांक " + dtnewSurveyMutationEntry.Rows[0]["mut_no"] + "  निवडुन  फेरफार साठवा करुन आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफार साठविल्याची घोषणा करावी.');</script>";
    //                                    //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

    //                                    btnSave.Visible = true;
    //                                    btnSave.Enabled = true;
    //                                    txtMutNo.Enabled = false;

    //                                    string popupScript = "<script language='javascript'>alert('आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी सर्व्हे क्रमांक " + survey + " साठी फेरफार साठविलेला नाही, परंतु नोटिस ९ तयार केलेली आहे. सदर फेरफार क्रमांक   " + txtMutNo.Text.Trim() + " ची आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारची नोटिस रद्द करण्यासाठी आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारची नोटिस रद्द करणे या बटणावर क्लिक करा.');</script>";
    //                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //                                    return;
    //                                }
    //                            }
    //                        }
    //                    ////}
    //                }
    //                else
    //                {
    //                    string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांकाची नमुना-9 नोटीस तयार केलेली नाही याची नोंद घ्यावी.');</script>";
    //                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //                    return;
    //                }




    //            }
    //            else
    //            {
    //                string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक, आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारचा नाही याची नोंद घ्यावी.');</script>";
    //                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //                return;
    //            }

    //          //  DataTable dtdup = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct max(ref_date2),waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no");



    //        }
    //        else
    //        {
    //            string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक भरणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
    //            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //            return;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ExceptionHandling excpt = new ExceptionHandling(); string error = "";
    //        if (Session["UserName"] != null)
    //            error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //        else
    //            error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //        string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
    //        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

    //    }
    //}
    //protected void btnSave_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if (Request.Form["confirm_value"] != "notOk")
    //        {
    //            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
    //            using (DbConnection connection = new NpgsqlConnection(_connectionString))
    //            {
    //                connection.Open();
    //                DbTransaction dbTransaction;
    //                using (dbTransaction = connection.BeginTransaction())
    //                {
    //                    DbCommand dbCommand;
    //                    using (dbCommand = connection.CreateCommand())
    //                    {
    //                        dbCommand.Transaction = dbTransaction;
    //                        dbCommand.CommandType = CommandType.StoredProcedure;
    //                        try
    //                        {
    //                            //if (Convert.ToString(Session["sn_sevarthid"]) == Convert.ToString(Session["UserName"]))
    //                            //{
    //                                    con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister", "notice_issue_date= null, notice_inti_date = null", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'  and mut_status_code=1 ", Convert.ToString(Session["UserName"]), ref dbCommand);
    //                                    con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", "descripancy_status =''", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  trans_no='" + Convert.ToInt32(Session["transno"]) + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
    //                                    con.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".new_notice_names",  "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'  ", Convert.ToString(Session["UserName"]), ref dbCommand);
    //                                    con.funDeleteRecordSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".notice_names",  "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'   ", Convert.ToString(Session["UserName"]), ref dbCommand);

    //                                    string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक   " + txtMutNo.Text.Trim() + " ची आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफारची नोटिस रद्द करण्यात आलेली आहे. आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करण्यासाठी  सर्व्हे क्रमांक " + Convert.ToString(Session["survey"]) + " साठी फेरफार साठविलेला नाही. सामान्य फेरफारातील, अपूर्ण फेरफाराची माहिती भरा या पर्यायातुन फेरफार क्रमांक " + txtMutNo.Text.Trim() + "  निवडुन  फेरफार साठवा करुन आदेशाने जुना ७/१२ बंद व नवीन पोट हिस्सा तयार करणे फेरफार साठविल्याची घोषणा करावी. त्या नंतर नमुना-9 नोटीस तयार करता येईल याची नोंद घ्यावी.');</script>";
    //                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //                                    dbTransaction.Commit();

    //                                    Session["survey"] = string.Empty;
    //                                    Session["transno"] = string.Empty;
                                        
    //                                    txtMutNo.Enabled = true;
    //                                    txtMutNo.Text = string.Empty;
    //                                    btnSave.Visible = false;
    //                                    btnSave.Enabled = false;


                                    
    //                            //}
    //                            //else
    //                            //{
    //                            //    string popupScript = "<script language='javascript'>alert('सदर सर्व्हे क्रमांक " + lblSelectedSn.Text.ToString() + " वर कलम १५५ च्या आदेशाने नवीन ७/१२ तयार करणे हि नोंद आपण घेतली नसल्या कारणास्तव आपणास उपलब्ध करता येणार नाही याची नोंद घ्यावी. कृपया, समस्या निराकरणासाठी आपल्या विभागीय मदत कक्ष तज्ञाशी संपर्क करावा.');</script>";
    //                            //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

    //                            //}



    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            ExceptionHandling excpt = new ExceptionHandling();
    //                            if (Session["UserName"] != null)
    //                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //                            else
    //                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //                            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
    //                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //                        }
    //                    }
    //                }
    //                connection.Close();
    //            }
    //        }


    //        Session["pin"] = string.Empty;
    //        Session["pin1"] = string.Empty;
    //        Session["pin2"] = string.Empty;
    //        Session["pin3"] = string.Empty;
    //        Session["pin4"] = string.Empty;
    //        Session["pin5"] = string.Empty;
    //        Session["pin6"] = string.Empty;
    //        Session["pin7"] = string.Empty;
    //        Session["pin8"] = string.Empty;





    //        lblSelectedSnDisp.Visible = false;
    //        lblSelectedSn.Visible = false;
    //        lblSelectedSn.Text = string.Empty;
           
    //        btnSave.Enabled = false;
    //    }
    //    catch (Exception ex)
    //    {
    //        ExceptionHandling excpt = new ExceptionHandling();
    //        if (Session["UserName"] != null)
    //            Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //        else
    //            Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //        string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
    //        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //    }
    //}
    protected void btnBacktoOptions_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("utility_pgris.aspx", false);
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
    protected void btnSearchMutNo_kdmcross_Click(object sender, EventArgs e)
    {
        try
        {

            if (txtMutNo1.Text.Trim() != string.Empty && Convert.ToInt32(txtMutNo1.Text) != 0)
            {


                DataTable mutnoCheck = obj.funReturnDataTable((string)Session["DataBaseName"], "rcis_uni.tbl_155_kdm_cross kd join " + (string)Session["SchemaName"] + ".mut_kharedi k on kd.ccode=k.ccode and kd.tahsildar_sevarthid::int=k.mut_no ", "distinct kd.ccode,kd.tahsildar_sevarthid,kd.pin,kd.pin1,kd.pin2,kd.pin3,kd.pin4,kd.pin5,kd.pin6,kd.pin7,kd.pin8,kd.approve,kd.flag1,or_code4", "kd.ccode='" + Convert.ToString(Session["ccode"]) + "'  and kd.flag1 ='Not OK' and k.or_code4='2'  and kd.tahsildar_sevarthid = '" + txtMutNo1.Text.Trim() + "' ", "");
                if (mutnoCheck != null && mutnoCheck.Rows.Count > 0 &&  mutnoCheck.Rows.Count == 1 )
                {
                    Session["mutnoCheck"] = mutnoCheck;

                    btnSavekdm.Visible = true;

                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }

                //  DataTable dtdup = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "distinct max(ref_date2),waras_vfvi_no,COUNT(waras_vfvi_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' GROUP BY waras_vfvi_no HAVING COUNT(waras_vfvi_no) > 1 ", "waras_vfvi_no");



            }
            else
            {
                string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक भरणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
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
    protected void btnSave_kdmcross_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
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
                            dbCommand.CommandType = CommandType.StoredProcedure;
                            try
                            {
                                 if (Session["mutnoCheck"] != null )
                                 {
                                     DataTable dt = (DataTable)Session["mutnoCheck"];

                                     for (int i = 0; i < dt.Rows.Count ; i++)
                                     {
                                         con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], "rcis_uni.tbl_155_kdm_cross", "flag1 ='OK'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  tahsildar_sevarthid='" + Convert.ToInt32(dt.Rows[i]["tahsildar_sevarthid"]) + "' and  pin='" + Convert.ToString(dt.Rows[i]["pin"]) + "' and  pin1='" + Convert.ToString(dt.Rows[i]["pin1"]) + "'  and  pin2='" + Convert.ToString(dt.Rows[i]["pin2"]) + "' and  pin3='" + Convert.ToString(dt.Rows[i]["pin3"]) + "' and  pin4='" + Convert.ToString(dt.Rows[i]["pin4"]) + "' and  pin5='" + Convert.ToString(dt.Rows[i]["pin5"]) + "' and  pin6='" + Convert.ToString(dt.Rows[i]["pin6"]) + "' and  pin7='" + Convert.ToString(dt.Rows[i]["pin7"]) + "' and  pin8='" + Convert.ToString(dt.Rows[i]["pin8"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                     }
                                     string popupScript = "<script language='javascript'>alert('माहिती साठवली.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                dbTransaction.Commit();

                                Session["survey"] = string.Empty;
                                Session["transno"] = string.Empty;

                                txtMutNo1.Enabled = true;
                                txtMutNo1.Text = string.Empty;
                                txtMutNo1.Visible = false;
                                txtMutNo1.Enabled = false;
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


            Session["pin"] = string.Empty;
            Session["pin1"] = string.Empty;
            Session["pin2"] = string.Empty;
            Session["pin3"] = string.Empty;
            Session["pin4"] = string.Empty;
            Session["pin5"] = string.Empty;
            Session["pin6"] = string.Empty;
            Session["pin7"] = string.Empty;
            Session["pin8"] = string.Empty;





            lblSelectedSnDisp.Visible = false;
            lblSelectedSn.Visible = false;
            lblSelectedSn.Text = string.Empty;

            btnSavekdm.Enabled = false;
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