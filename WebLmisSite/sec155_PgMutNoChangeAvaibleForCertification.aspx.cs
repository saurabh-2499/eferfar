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
using LandRecordMasterLibrary;
public partial class PgMutNoChangeAvaibleForCertification : System.Web.UI.Page
{

    string page_name = "PgMutNoChangeAvaibleForCertification";

    clsInputEntry objclsInputEntry;
    clscommonfunedit objclscommonfunedit;
    clscommonfun objclsCommFun;
    NIC.WebLMISLibrary.clsCommonFunction objclsCommFunction;

    void Page_PreInit(object sender, EventArgs e)
    {
        // base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objclsInputEntry = new clsInputEntry((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objclsCommFun = new clscommonfun((clsUser)Session["User"]);
        objclsCommFunction = new NIC.WebLMISLibrary.clsCommonFunction((clsUser)Session["User"]);


        if ((string)Session["user_type"] == "C")
        {
            if (this.Page.Master.ToString() != "ASP.circlemaster_master")
                this.Page.MasterPageFile = "~/circlemaster.master";
        }
    }

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
         if (!IsPostBack)
         {
             Cache[Page.Request.FilePath + "page_heading"] = "कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती फेरफार प्रमाणित करण्यासाठी उपलब्ध करणे";
             if (Convert.ToString(Session["ccode"]) != string.Empty)
             {
                 binddl();

                
             }
             else
             {
                 string popupScript = "<script language='javascript'>alert('गाव निवडा.');</script>";
                 ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                 return;
             }
         }
    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (Request.Form["confirm_value"] != "notOk")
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
                        dbCommand.CommandType = CommandType.Text;
                        try
                        {
                            objclsCommFun.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "mut_status_code=1,  mut_type =103", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no ='" + drpMutNo.SelectedItem.Text.ToString() + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            objclsCommFun.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "or_code4=1 , table_name=''", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no ='" + drpMutNo.SelectedItem.Text.ToString() + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            objclsCommFun.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_mut_no",  "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mutation_no ='" + drpMutNo.SelectedItem.Text.ToString() + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            dbTransaction.Commit();
                            string popupScript = "<script language='javascript'>alert(' माहिती साठवली.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                            binddl();
                            lblSelctedMutNo.Text = string.Empty;
                            
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
                        }
                    }
                }
                connection.Close();
            }
        }
        else
        {
            drpMutNo.SelectedIndex = 0;
            lblSelctedMutNo.Text = string.Empty;
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('कृपया योग्य फेरफार क्रमांक निवडुन साठवा करा.');", true);
            return;
        }







    }
    protected void txtMutNo_TextChanged(object sender, EventArgs e)
    {

    }
    protected void drpMutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
         
        if(drpMutNo.SelectedIndex != 0)
        {
            lblSelctedMutNo.Visible = true;
            lblSelctedMutNo.Text = drpMutNo.SelectedItem.Text.ToString();
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }

    }


    protected void binddl()
    {
        if (Convert.ToString(Session["ccode"]) != string.Empty)
        {
            DataTable dt = objclsCommFunction.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct mut_no,mut_no", " ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_name = 'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती' and mut_status_code = 0 and  mut_no in ( select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".mutregister_audit WHERE   ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_name = 'कलम १५५ च्या आदेशाने फेरफार क्रमांकाची दुरुस्ती'  and mut_status_code = 0 and to_char(timestatus::date,'dd-mm-yyyy') <= '08-08-2019')", "mut_no");
            if (dt != null && dt.Rows.Count > 0)
            {
                drpMutNo.DataSource = dt.DefaultView;
                drpMutNo.DataTextField = dt.Columns[0].ToString();
                drpMutNo.DataValueField = dt.Columns[1].ToString();
                drpMutNo.DataBind();
                drpMutNo.Items.Insert(0, "---निवडा---");
                
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('गाव निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
}