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
using ClassLibrary1;
using System.Web.Caching;
using System.Text;
using System.Drawing;
using DisplayClassLibrary;
using System.Text.RegularExpressions;
using System.IO;
using System.Globalization;

public partial class utility_warasDealAdd : System.Web.UI.Page
{
    clscommonfunedit objclscommonfunedit;
    clscommonfun objclsCommFun;
    clsCommonFunction obj;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objclsCommFun = new clscommonfun((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Convert.ToString(Session["ccode"]) != string.Empty)
                {

                    DataTable dtMut = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mut_deal", "distinct mut_no", " ccode='" + Session["ccode"].ToString().Trim() + "' and mut_no > 0 and mut_no not in  ( (select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".new_notice_names where ccode='" + Session["ccode"].ToString().Trim() + "') union (select distinct mut_no from " + Convert.ToString(Session["SchemaName"]) + ".notice_names where ccode='" + Session["ccode"].ToString().Trim() + "') )", "");
                    if (dtMut != null && dtMut.Rows.Count > 0)
                    {
                        ddlMutNo.DataSource = dtMut.DefaultView;
                        ddlMutNo.DataTextField = dtMut.Columns["mut_no"].ToString();
                        ddlMutNo.DataValueField = dtMut.Columns["mut_no"].ToString();
                        ddlMutNo.DataBind();
                        ddlMutNo.Items.Insert(0, "---निवडा---");
                    }
                    else
                    {
                        string popupScript = "<script language='javascript'>alert('कृपया, गाव नमुना ६ क - वारस नोंदवही प्रमाणित वारस फेरफारांच्या व्यवहाराची अतिरीक्त माहिती भरण्यासाठी माहिती उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }

                    
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया, कामाची सुरुवात करण्यापूर्वी गावाची निवड करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    Response.Redirect("pgVillageSelection.aspx");
                }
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
    protected void ddlMutNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
                if(ddlMutNo.SelectedIndex != 0)
                {

                    string deal = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "distinct deal_text", " ccode='" + Session["ccode"].ToString().Trim() + "' and mut_no = '"+ ddlMutNo.SelectedItem.Text+"'", "");
                    if (Convert.ToString(deal) != string.Empty)
                    {
                        lblDealDisp.Visible = true;
                        lblDeal.Visible = true;
                        lblAddDealDisp.Visible = true;
                        txtAddDeal.Visible = true;

                        lblDeal.Text = deal;
                        btnSave.Enabled = true;
                    }
                    else
                    {
                        lblDealDisp.Visible = false;
                        lblDeal.Visible = false;
                        lblAddDealDisp.Visible = false;
                        txtAddDeal.Visible = false;
                        btnSave.Enabled = false;
                        string popupScript = "<script language='javascript'>alert('कृपया, गाव नमुना ६ क - वारस नोंदवही प्रमाणित वारस फेरफारांच्या व्यवहाराची अतिरीक्त माहिती भरण्यासाठी माहिती उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }


                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया, फेरफार क्रमांक निवडणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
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
                        if (Request.Form["confirm_value"] != "notOk")
                        {
                           
                            if(txtAddDeal.Text.Trim()!= string.Empty)
                            {

                                obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "deal_text= deal_text ||' '|| '" + Convert.ToString(txtAddDeal.Text).Trim() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no = '" + ddlMutNo.SelectedItem.Text + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                dbTransaction.Commit();

                                txtAddDeal.Text = string.Empty;
                                lblDealDisp.Visible = false;
                                lblDeal.Visible = false;
                                lblAddDealDisp.Visible = false;

                                txtAddDeal.Visible = false;
                                btnSave.Enabled = false;
                                ddlMutNo.SelectedIndex = 0;

                                string popupScript = "<script language='javascript'>alert('माहिती साठवली.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('कृपया, वारस फेरफारांच्या व्यवहाराची अतिरीक्त माहिती भरून साठवा करा.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                        else
                        {
                            string popupScript = "<script language='javascript'>alert('कृपया, वारस फेरफारांच्या व्यवहाराची अतिरीक्त माहिती भरून साठवा करा.');</script>";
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
            }
            connection.Close();
        }
    }
    
}