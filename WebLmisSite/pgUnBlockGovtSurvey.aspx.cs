using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using NIC.WebLMISLibrary;
using System.Text.RegularExpressions;
using System.Drawing;
using Npgsql;
using System.IO;
using System.Net;
using System.Data.Common;

public partial class pgUnBlockGovtSurvey : System.Web.UI.Page
{
    #region "[    Local Variable    ]"

    clscommonfun objclscommonfun;
    clsCommonFunction objclscommon;
    clscommonfunedit objclscommonedit;


    #endregion
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclscommonfun = new clscommonfun((clsUser)Session["User"]);
        objclscommon = new clsCommonFunction((clsUser)Session["User"]);
        objclscommonedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
         try
        {
        if (!IsPostBack)
        {
            Cache[Page.Request.FilePath + "page_heading"] = "व्यक्ती/संस्था/मंडळाच्या नावामध्ये सरकार/सरकारी नावाचा उल्लेख असलेले खाते दस्त नोंदणीस उपलब्ध करून देणे";
            if ((string)Session["user_type"] == "T")
            {
                objclscommonfun.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlvillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as a join " + Convert.ToString(Session["SchemaName"]) + ".m_officermast as b on a.ccode=b.ccode", "a.ccode,a.village_name", "b.username='" + Convert.ToString(Session["UserName"]) + "'", "village_name");
            }
          //  ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> alert('कृपया, गाव निवडा.');</script>", "pgUnBlockGovtSurvey.aspx"));              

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
    protected void dgvBlockGovtSurvey_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void dgvBlockGovtSurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        dgvBlockGovtSurvey.PageIndex = e.NewPageIndex;
        bindGrid();
        DataTable dt = (DataTable)ViewState["dtremove"];
        if (dt != null && dt.Rows.Count > 0)
        {
            foreach (GridViewRow grd in dgvBlockGovtSurvey.Rows)
            {

                CheckBox chkSelect = (CheckBox)grd.FindControl("chkSelect");
                Label Survey_no = (Label)grd.FindControl("lblSurvey_no");

                Label khata_no = (Label)grd.FindControl("lblkhata_no");

                DataRow[] dr = (dt.Select("khata_no='" + khata_no.Text + "' and survey_no='" + Survey_no.Text + "'"));

                foreach (DataRow drnew in dr)
                {
                    chkSelect.Checked = true;
                }

            }
        }

       
    }
    public bool IsFIleExist(string path)
    {
        if (File.Exists(path.ToLower()))
            return true;
        else
            return false;
    }
    public string CreateDirectory()
    {

        try
        {
            string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
            string startPath;

            string filename = fu1.FileName.Split('.')[0] + "_" + DateTime.Now.ToString("yyyyMMdd_hhmmss") +"."+fu1.FileName.Split('.')[1];

          //  startPath = drive + @"\\UnblockGovtSurvey\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim();// +@"\\" + "" + filename + "";
            //startPath = @"\\10.10.248.43\eFerFarshare" + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\";


            startPath = drive + "\\UnblockGovtSurvey\\" + Convert.ToString(Session["DistCode"]) + "\\" + Convert.ToString(Session["TalukaCode"]) + "\\" + Convert.ToString(Session["ccode"]) + "\\" + filename + "";

            if (!Directory.Exists(startPath.ToLower()))
                Directory.CreateDirectory(startPath);


            return startPath;
        }
        catch (Exception ex)
        {

            string popupScript = "<script language='javascript'>alert('" + ex.Message.ToString() + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return popupScript;
        }



    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
         
        DataTable dtremove = new DataTable();
      
        if (ViewState["dtremove"] != null)
        {
            dtremove = ViewState["dtremove"] as DataTable;//dt_checked_records
        }
        else
        {
            this.createTbl(ref dtremove, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,pins,khata_no,khatedar_name,khatedar_name1", 13);
        }
                  string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
                string startPath;
          ////     startPath = drive+"\\" + @"\\UnblockGovtSurvey\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim()+"";
          //    //  startPath = drive + "\\" + "\\UnblockGovtSurvey\\" + Convert.ToString(Session["DistCode"]).Trim() + "\\" + Convert.ToString(Session["TalukaCode"]).Trim() + "\\" + Convert.ToString(Session["ccode"]).Trim() + "";

          //     startPath = drive + "\\UnblockGovtSurvey\\" + Convert.ToString(Session["DistCode"]) + "\\" + Convert.ToString(Session["TalukaCode"]) + "\\" + Convert.ToString(Session["ccode"]) + "";
               
          //      string filename = string.Empty;
          //      if (fu1.FileName.Split('.')[1].ToUpper() == "PNG" || fu1.FileName.Split('.')[1].ToUpper() == "JPEG" || fu1.FileName.Split('.')[1].ToUpper() == "PDF" || fu1.FileName.Split('.')[1].ToUpper() == "JPG")
          //      {
                    
          //          if (!IsFIleExist(CreateDirectory() +fu1.FileName))
          //          {
          //                filename = fu1.FileName.Split('.')[0] + "_" + DateTime.Now.ToString("yyyyMMdd_hhmmss") + "." + fu1.FileName.Split('.')[1];
          //              //  fu1.SaveAs(CreateDirectory()+@"\\" + filename);          // file path where you want to upload  
          //               fu1.SaveAs(CreateDirectory()+"\\" + filename);  
          //                // file path where you want to upload  
          //          }
          //      }
          //   //   startPath = startPath + @"\\" + filename;
         
          //     startPath = startPath + "\\" + filename;


        //New code started
                startPath = drive + "\\UnblockGovtSurvey\\" + Convert.ToString(Session["DistCode"]) + "\\" + Convert.ToString(Session["TalukaCode"]) + "\\" + Convert.ToString(Session["ccode"]) + "";
                Directory.CreateDirectory(startPath);
                string filename = string.Empty;
        if(fu1.FileName!="")
        {
                if (fu1.FileName.Split('.')[1].ToUpper() == "PNG" || fu1.FileName.Split('.')[1].ToUpper() == "JPEG" || fu1.FileName.Split('.')[1].ToUpper() == "PDF" || fu1.FileName.Split('.')[1].ToUpper() == "JPG")
                {

                    //if (!IsFIleExist(CreateDirectory() + fu1.FileName))

                   // {
                        filename = fu1.FileName.Split('.')[0] + "_" + DateTime.Now.ToString("yyyyMMdd_hhmmss") + "." + fu1.FileName.Split('.')[1];
                        fu1.SaveAs(startPath + "\\" + filename);
                    //}
                }
                if (filename != "")
                {
                    startPath = startPath + "\\" + filename;
                    //New code Ended
                    startPath = startPath.Replace("\\", "#");

                    string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString();
                    using (DbConnection connection = new NpgsqlConnection(_connectionString))
                    {
                        connection.Open();
                        using (DbTransaction transaction = connection.BeginTransaction())
                        {
                            try
                            {
                                DbCommand dbCmd6;
                                using (dbCmd6 = connection.CreateCommand())
                                {


                                    foreach (DataRow dr in dtremove.Rows)
                                    {
                                        objclscommonfun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), "" + Convert.ToString(Session["SchemaName"]) + ".tbl_unblock_govt_survey_khata", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + dr["pin"] + "'  and pin1='" + dr["pin1"] + "'  and pin2='" + dr["pin2"] + "'  and pin3='" + dr["pin3"] + "'  and pin4='" + dr["pin4"] + "'  and pin5='" + dr["pin5"] + "'  and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "'  and pin8='" + dr["pin8"] + "' and khata_no='" + dr["khata_no"] + "'", ref dbCmd6);
                                        objclscommonfun.funInserSingleRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_unblock_govt_survey_khata", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,survey_no,khata_no,khatedar_name,remark,restriction,talathi_sevarthid,talathi_entry_date,docpath", "'" + Session["ccode"].ToString() + "','" + dr["pin"] + "','" + dr["pin1"] + "','" + dr["pin2"] + "','" + dr["pin3"] + "','" + dr["pin4"] + "','" + dr["pin5"] + "','" + dr["pin6"] + "','" + dr["pin7"] + "','" + dr["pin8"] + "','" + dr["Survey_no"] + "','" + dr["khata_no"] + "','" + dr["khatedar_name1"] + "','" + txtremark.Text + "','Sent for Approval','" + (string)Session["UserName"] + "',Now(),'" + startPath + "'", ref dbCmd6);


                                    }

                                    transaction.Commit();
                                }
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();

                                string popupScript = "<script language='javascript'>alert('updateRecord : " + ex.Message.Replace("'", " ") + " ');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                    }

                    ViewState["dtremove"] = dtremove;

                    ShowMessage("निवडलेले सर्व्हे क्रमांक/खाता क्रमांक तहसिलदार मान्यतेसाठी पाठवले आहेत.");
                    txtremark.Text = "";
                    btnsave.Enabled = false;
                    bindGrid();
                }
                else
                {
                    ShowMessage("कृपया अर्ज/आदेश अपलोड करा.");
                }
        }
        else
        {
            ShowMessage("कृपया अर्ज/आदेश अपलोड करा.");
        }
    }
    protected void ddlvillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewState["dtremove"] = null;
        if (ddlvillage.SelectedIndex != 0)
        {
            Session["ccode"] = ddlvillage.SelectedItem.Value;
            Session["villagename"] = ddlvillage.SelectedItem.Text;

            bindGrid();
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('गाव निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    public void bindGrid()
    {
       // DataSet ds = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8, rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  || (CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/') as pins,f7k.khata_no,string_agg(distinct concat( f7k.fname, ' ', f7k.mname, ' ',f7k.lname, ' ' || f7k.topan_name), ', ')  as khatedar_name,string_agg(distinct concat( f7k.fname, '#', f7k.mname, '#',f7k.lname, '#' || f7k.topan_name), ', ')  as khatedar_name1 from  " + Convert.ToString(Session["SchemaName"]) + ".form7 as f7 join rcis_uni.eferfar_lgd_mapper as lgd on f7.ccode=lgd.ccode join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mvc on f7.ccode=mvc.ccode join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as f7k on f7.ccode=f7k.ccode and f7.pin=f7k.pin  and f7.pin1=f7k.pin1  and f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3 and f7.pin4=f7k.pin4  and f7.pin5=f7k.pin5  and f7.pin6=f7k.pin6 and f7.pin7=f7k.pin7  and f7.pin8=f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area as f7a on f7.ccode=f7a.ccode and f7.pin=f7a.pin  and f7.pin1=f7a.pin1  and f7.pin2=f7a.pin2  and f7.pin3=f7a.pin3 and f7.pin4=f7a.pin4  and f7.pin5=f7a.pin5  and f7.pin6=f7a.pin6 and f7.pin7=f7a.pin7  and f7.pin8=f7a.pin8 join (select distinct ccode,khata_no,khata_type from  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "') as hd on f7k.ccode=hd.ccode and f7k.khata_no=hd.khata_no join " + Convert.ToString(Session["SchemaName"]) + ".m_khata_type as kt on hd.khata_type=kt.khata_type join " + Convert.ToString(Session["SchemaName"]) + ".m_tenure as mt on f7.tenure_code=mt.tenure_code where f7.ccode='" + Convert.ToString(Session["ccode"]) + "' and (f7.tenure_code=3 or hd.khata_type in (7,8,9,10,11) or (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and (fname||mname||lname like '%सरकार%' or fname||mname||lname like '%महाराष्ट्र%शासन%' or fname||mname||lname like '%गव्हर्नमेंट%') and marked<>'Y')) and f7k.marked<>'Y' and (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')  and (f7.ccode,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,f7k.khata_no) not in (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_unblock_govt_survey_khata where ccode='" + Session["ccode"].ToString() + "' and (restriction='Permission Granted' or restriction='Sent for Approval'))  group by f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8,f7k.khata_no order by f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8,f7k.khata_no");
        //DataSet ds = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8, rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  || (CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/') as pins,f7k.khata_no,string_agg(distinct concat( f7k.fname, ' ', f7k.mname, ' ',f7k.lname, ' ' || f7k.topan_name), ', ')  as khatedar_name,string_agg(distinct concat( f7k.fname, '#', f7k.mname, '#',f7k.lname, '#' || f7k.topan_name), ', ')  as khatedar_name1 from  " + Convert.ToString(Session["SchemaName"]) + ".form7 as f7 join rcis_uni.eferfar_lgd_mapper as lgd on f7.ccode=lgd.ccode join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mvc on f7.ccode=mvc.ccode join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as f7k on f7.ccode=f7k.ccode and f7.pin=f7k.pin  and f7.pin1=f7k.pin1  and f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3 and f7.pin4=f7k.pin4  and f7.pin5=f7k.pin5  and f7.pin6=f7k.pin6 and f7.pin7=f7k.pin7  and f7.pin8=f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area as f7a on f7.ccode=f7a.ccode and f7.pin=f7a.pin  and f7.pin1=f7a.pin1  and f7.pin2=f7a.pin2  and f7.pin3=f7a.pin3 and f7.pin4=f7a.pin4  and f7.pin5=f7a.pin5  and f7.pin6=f7a.pin6 and f7.pin7=f7a.pin7  and f7.pin8=f7a.pin8 join (select distinct ccode,khata_no,khata_type from  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "') as hd on f7k.ccode=hd.ccode and f7k.khata_no=hd.khata_no join " + Convert.ToString(Session["SchemaName"]) + ".m_khata_type as kt on hd.khata_type=kt.khata_type join " + Convert.ToString(Session["SchemaName"]) + ".m_tenure as mt on f7.tenure_code=mt.tenure_code where f7.ccode='" + Convert.ToString(Session["ccode"]) + "' and (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and (fname||mname||lname like '%सरकार%' or fname||mname||lname like '%महाराष्ट्र%शासन%' or fname||mname||lname like '%गव्हर्नमेंट%') and marked<>'Y')  and (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7  where ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code in (3,4) )  and f7k.marked<>'Y' and (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')  and (f7.ccode,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,f7k.khata_no) not in (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_unblock_govt_survey_khata where ccode='" + Session["ccode"].ToString() + "' and (restriction='Permission Granted' or restriction='Sent for Approval'))  group by f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8,f7k.khata_no order by f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8,f7k.khata_no");
       
        //Commented on 14/11/2025 because there is bug in this query
       // DataSet ds = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=99999;select  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8, rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  || (CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END) ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7=''   THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/') as pins,f7.khata_no,string_agg(distinct concat( f7.fname, ' ', f7.mname, ' ',f7.lname, ' ' || f7.topan_name), ', ')  as khatedar_name,   string_agg(distinct concat( f7.fname, '#', f7.mname, '#',f7.lname, '#' || f7.topan_name), ', ')  as khatedar_name1 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as f7 join    (select distinct ccode,khata_no,khata_type from  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "') as hd on f7.ccode=hd.ccode and f7.khata_no=hd.khata_no     join " + Convert.ToString(Session["SchemaName"]) + ".m_khata_type as kt on hd.khata_type=kt.khata_type   where f7.ccode='" + Convert.ToString(Session["ccode"]) + "' and (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8)      in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8   from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "'          and (fname||mname||lname like '%सरकार%' or fname||mname||lname like '%महाराष्ट्र%शासन%' or fname||mname||lname like '%गव्हर्नमेंट%'         or (khata_no) in (select khata_no from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "' and           khata_type in ('9','10','11','13') ))  and marked<>'Y' ) and f7.marked<>'Y' and (f7.pin, f7.pin1, f7.pin2, f7.pin3,         f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')          and (f7.ccode,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,f7.khata_no) not in         (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_unblock_govt_survey_khata         where ccode='" + Convert.ToString(Session["ccode"]) + "' and (restriction='Permission Granted' or restriction='Sent for Approval'))  group by f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8,f7.khata_no order by       f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8,f7.khata_no");
      //new query written on 14/11/2025
        DataSet ds = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=99999;select  f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8, rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  || (CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END) ||(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7=''   THEN '' END)  ||(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/') as pins,f7.khata_no,string_agg(distinct concat( f7.fname, ' ', f7.mname, ' ',f7.lname, ' ' || f7.topan_name), ', ')  as khatedar_name,   string_agg(distinct concat( f7.fname, '#', f7.mname, '#',f7.lname, '#' || f7.topan_name), ', ')  as khatedar_name1 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as f7 join    (select distinct ccode,khata_no,khata_type from  " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "') as hd on f7.ccode=hd.ccode and f7.khata_no=hd.khata_no     join " + Convert.ToString(Session["SchemaName"]) + ".m_khata_type as kt on hd.khata_type=kt.khata_type   where f7.ccode='" + Convert.ToString(Session["ccode"]) + "' and (f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8)      in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8   from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "'          and (((fname||mname||lname like '%सरकार%' or fname||mname||lname like '%महारा%शासन%' or fname||mname||lname like '%गव्हर्नमेंट%') and (ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ) in (select ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7    where  ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code in (1))) or (khata_no) in (select khata_no from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + Convert.ToString(Session["ccode"]) + "' and           khata_type in ('9','10','11','13') ))  and marked<>'Y' ) and f7.marked<>'Y' and (f7.pin, f7.pin1, f7.pin2, f7.pin3,         f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in (select pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')          and (f7.ccode,f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,f7.khata_no) not in         (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_unblock_govt_survey_khata         where ccode='" + Convert.ToString(Session["ccode"]) + "' and (restriction='Permission Granted' or restriction='Sent for Approval'))  group by f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8,f7.khata_no order by       f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8,f7.khata_no");
      
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {

            dgvBlockGovtSurvey.DataSource = ds;
            dgvBlockGovtSurvey.DataBind();
            pnlgovtsurvey.Visible = true;

        }
        else
        {
            pnlgovtsurvey.Visible = false;
            ShowMessage("माहिती उपलब्ध नाही.");
            ViewState["dtremove"] = null;
        }
    }
    protected void ShowMessage(string Message)
    {
        if (!string.IsNullOrEmpty(Message))
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('" + Message + " ...................!')", true);
    }
    private void createTbl(ref DataTable TableName, string colName, int Number_cols)
    {

        string[] strSplitArr = colName.Split(',');
        TableName.Columns.Clear();
        for (int i = 0; i < Number_cols; i++)
            TableName.Columns.Add(strSplitArr[i]);
        TableName.AcceptChanges();

    }    
    protected void chkSelect_CheckedChanged(object sender, EventArgs e)
    {
        fu1.Enabled = true;
        
        btnsave.Enabled = true;
        int rno = 0;
        DataTable dtremove = new DataTable();
        if (ViewState["dtremove"] != null)
        {
            dtremove = ViewState["dtremove"] as DataTable;//dt_checked_records
        }
        else
        {
            this.createTbl(ref dtremove, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,khatedar_name,khatedar_name1,survey_no", 13);
        }
        foreach (GridViewRow gvrow in dgvBlockGovtSurvey.Rows)
        {
            CheckBox ChkBoxRows = (CheckBox)gvrow.FindControl("chkSelect");
            if (ChkBoxRows.Checked == true)
            {
                ViewState["rowIndex"] = rno;
                ChkBoxRows.Checked = true;
                Label Survey_no = (Label)gvrow.FindControl("lblSurvey_no");
                Label pin = (Label)gvrow.FindControl("lblpin");
                Label pin1 = (Label)gvrow.FindControl("lblpin1");
                Label pin2 = (Label)gvrow.FindControl("lblpin2");
                Label pin3 = (Label)gvrow.FindControl("lblpin3");
                Label pin4 = (Label)gvrow.FindControl("lblpin4");
                Label pin5 = (Label)gvrow.FindControl("lblpin5");
                Label pin6 = (Label)gvrow.FindControl("lblpin6");
                Label pin7 = (Label)gvrow.FindControl("lblpin7");
                Label pin8 = (Label)gvrow.FindControl("lblpin8");
                Label khata_no = (Label)gvrow.FindControl("lblkhata_no");
                Label khatedar_name = (Label)gvrow.FindControl("lblkhatedar_name");
                Label khatedar_name1 = (Label)gvrow.FindControl("lblkhatedar_name1");
                DataRow row = dtremove.NewRow();

                row["pin"] = pin.Text;
                row["pin1"] = pin1.Text;
                row["pin2"] = pin2.Text;
                row["pin3"] = pin3.Text;
                row["pin4"] = pin4.Text;
                row["pin5"] = pin5.Text;
                row["pin6"] = pin6.Text;
                row["pin7"] = pin7.Text;
                row["pin8"] = pin8.Text;
                row["khata_no"] = khata_no.Text;
                row["khatedar_name1"] = khatedar_name1.Text;
                row["survey_no"] = Survey_no.Text;
                dtremove.Rows.Add(row);

            }
        }
        ViewState["dtremove"] = dtremove;
    }
}