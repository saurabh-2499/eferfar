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
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.IO;
using System.Linq;
using NIC.WebLMISLibrary;



public partial class pgGovLandOrderDashbord : System.Web.UI.Page
{

    #region[---Start : Global Data ---]
    clscommonfun objclscommonfun;
    clsCommonFunctions obj;
    clsCommonFunction objclscommonfunction;
    clsCommonFunction con;
    clscommonfunedit objedit;
    clsCommonFunction objcommfun;
    clsCommonFunc func;
    #endregion[--- End : Global Data ---]


    protected void Page_PreInit(object sender, EventArgs e)
    {
        ////base.OnPreInit(e);

        //  Page.Theme = Session["theme"].ToString();

        //base.OnPreInit(e);
        if ((string)Session["user_type"] == "C")
        {
            if (this.Page.Master.ToString() != "ASP.circlemaster_master")
                this.Page.MasterPageFile = "~/circlemaster.master";
        }

       
    }


    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);

        objclscommonfun = new clscommonfun((clsUser)Session["User"]);
        obj = new clsCommonFunctions((clsUser)Session["User"]);
        objclscommonfunction = new clsCommonFunction((clsUser)Session["User"]);
        con = new clsCommonFunction((clsUser)Session["User"]);
        objedit = new clscommonfunedit((clsUser)Session["User"]);
        objcommfun = new clsCommonFunction((clsUser)Session["User"]);
        func = new clsCommonFunc((clsUser)Session["User"]);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //        {
            //            Session["ccode"] = "";
            //            Response.Redirect("utility_pgVillageSelection.aspx", true);
            //        }
            //if (!IsPostBack)
            //{
            //    Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
            //}
            //else
            //{
            //    if (Convert.ToString(Session["pageid"]) != Convert.ToString(ViewState[Convert.ToString(Session["pageid"])]))
            //   {
            //        try
            //        {
            //            Session["ccode"] = "";
            //            Response.Redirect("utility_pgVillageSelection.aspx", true);
            //        }
            //        catch (Exception ex)
            //        {
            //            ExceptionHandling excpt = new ExceptionHandling();
            //            if (Session["UserName"] != null)
            //                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //            else
            //                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
            //        }
            //    return;
            //}
            if (!IsPostBack)
            {
                DataTable dt = con.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tah_permission", "distinct order_no,approve_date", " ccode='" + (string)Session["ccode"] + "' and  mut_no = 0 ", "approve_date,order_no");
                if(dt != null && dt.Rows.Count>0)
                {
                    ddlOrderNo.DataSource = dt.DefaultView;
                    ddlOrderNo.DataTextField = dt.Columns[0].ToString();
                    ddlOrderNo.DataValueField = dt.Columns[0].ToString();
                    ddlOrderNo.DataBind();
                    ddlOrderNo.Items.Insert(0, "---निवडा---");

                   
                }
                Cache[Page.Request.FilePath + "page_heading"] = "भूधारणा सरकार असलेल्या सर्व्हे क्रमांकावर फेरफार घेण्याचा आदेश";
            }

            //}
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
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        int rno = 0;

        int rowcount = gdvGovLandOrder.Rows.Count;

        while (rowcount > 0)
        {
            if (((CheckBox)gdvGovLandOrder.Rows[rno].FindControl("CheckBox1")).Checked)
            {
                Session["order_no"] = ((Label)gdvGovLandOrder.Rows[rno].FindControl("lblorderno")).Text;
                Session["docpath"] = CreateDirectory() + ((Label)gdvGovLandOrder.Rows[rno].FindControl("lblfilename")).Text;

            }
            rno++;
            rowcount--;
        }

        ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));
    }
    protected void gdvGovLandOrder_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOtherRightsMutNo').style.display = 'block';", true);
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString();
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
                            String fileName = ((Label)gdvGovLandOrder.Rows[gdvGovLandOrder.SelectedIndex].FindControl("lblfilename")).Text;
                            String order_no = ((Label)gdvGovLandOrder.Rows[gdvGovLandOrder.SelectedIndex].FindControl("lblorderno")).Text;
                            Session["order_no"] = order_no;
                            //// and survey_no='" + survey_no + "'

                            int cnt1 = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_tah_permission", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no<> 0 ", "");
                            if (cnt1 == 0)
                            {
                                int cnt = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_tah_permission", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and tahsildar_sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'", "");
                                //// int cntSurveyFilename = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_tah_permission", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and tahsildar_sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'", "");
                                if (cnt > 0)
                                {
                                    con.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_tah_permission", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and tahsildar_sevarthid='" + Convert.ToString(Session["UserName"]) + "' and file_name='" + fileName + "'", (string)Session["UserName"], ref dbCommand);
                                    dbTransaction.Commit();
                                    ////if (cntSurveyFilename == 1)
                                    ////{
                                    if (File.Exists(CreateDirectory() + fileName))
                                        File.Delete(CreateDirectory() + fileName);
                                    ////}
                                 ///////   bindgrid();
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('सदर फाइल आपणास काढता येणार नाही, कारण ती फाइल आपण अपलोड केलेली नाही.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                }
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('ग्राम महसूल अधिकारी यांनी फेरफार क्रामांक तयार केला आहे. त्यामुळे आपणास अपलोड केलेली फाइल काढता येणार नाही.');</script>";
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
    protected void ddlOrderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
         try
        {
        if(ddlOrderNo.SelectedIndex != 0)
        {

            //DataTable dt = con.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tah_permission", "distinct dist_code, taluka_code, ccode, order_no, order_date,file_name,'' as survey_no", " ccode='" + (string)Session["ccode"] + "' and order_no='" + ddlOrderNo.SelectedItem.Text.ToString() + "' and  mut_no = 0 ", "order_no,mut_no,file_name");
            //string survey_no = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tah_permission", "string_agg(survey_no,',') survey_no", " ccode='" + (string)Session["ccode"] + "' and order_no='" + ddlOrderNo.SelectedItem.Text.ToString() + "' and  mut_no = 0 ", "survey_no");

           // DataTable dt = con.funReturnDataTable((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_tah_permission", " distinct a.* ,b.survey_no ", " ccode='" + (string)Session["ccode"] + "' and order_no='" + ddlOrderNo.SelectedItem.Text.ToString() + "' and  mut_no = 0 ", "order_no,mut_no,file_name");

            DataTable dt = con.funExecuteQuery((string)Session["DatabaseName"], "select a.* ,b.survey_no from (select  distinct dist_code,taluka_code,ccode, file_name ,order_no,order_date  from " + (string)Session["SchemaName"] + ".tbl_tah_permission WHERE  ccode='" + (string)Session["ccode"] + "' and order_no='" + ddlOrderNo.SelectedItem.Text.ToString() + "' and  mut_no = 0 ) a ,(select  distinct STRING_AGG( distinct survey_no, ',') survey_no,order_no  from " + (string)Session["SchemaName"] + ".tbl_tah_permission WHERE ccode='" + (string)Session["ccode"] + "' and order_no='" + ddlOrderNo.SelectedItem.Text.ToString() + "' and  mut_no = 0  group by order_no) b where a.order_no = b.order_no order by  order_no,file_name");

            if (dt != null && dt.Rows.Count > 0)
            {
                //foreach (DataRow dr in dt.Rows)
                //{
                //    dr["survey_no"] = survey_no;
                //}

                

                gdvGovLandOrder.DataSource = dt.DefaultView;
                gdvGovLandOrder.DataBind();
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('आदेश क्रमांक निवडा.');</script>";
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
             ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
         }
    }



    public string CreateDirectory()
    {

        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;
        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + Convert.ToString(Session["order_no"]) + "\\";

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
}