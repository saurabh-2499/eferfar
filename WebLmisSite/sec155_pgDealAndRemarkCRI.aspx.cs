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

public partial class pgDealAndRemarkCRI : System.Web.UI.Page
{
    clscommonfunedit objedit;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने फेरफार रजिस्टर दुरुस्त करणे";

                string MutNoAndFirstMutNo = objedit.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no||'#'||pending_mut_no_cnt", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                if (MutNoAndFirstMutNo != "")
                {
                    Session["curruntmutno"] = MutNoAndFirstMutNo.Split('#')[0].ToString();
                    Session["firstmutno"] = MutNoAndFirstMutNo.Split('#')[1].ToString();
                }
                if (objedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  tal_work_done=false and new_mut_no=0", "") > 0)
                {
                    btnworkComplte.Enabled = true;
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
    private void bindGridData(DataTable dt, GridView grd, bool isgridforConfirm)
    {
        try
        {
            if (dt.Rows.Count > 0)
            {
                grd.DataSource = (dt);
                grd.DataBind();
                grd.Visible = true;

                if (isgridforConfirm == false)
                {
                    c.Text = dt.Rows[0]["circle_remark"].ToString();
                    if (dt.Rows[0]["deal_text"].ToString() == "")
                        txtNewDeal.Text = "नोंदीचा प्रकार : " + dt.Rows[0]["mut_name"].ToString() + "\nफेरफाराचा दिनांक : " + dt.Rows[0]["mut_date"].ToString() + "\nमाहिती मिळालेचा दिनांक : " + dt.Rows[0]["mut_info_date"].ToString() + "\n";
                    else if (dt.Rows[0]["deal_text"].ToString().Trim().StartsWith("नोंदीचा प्रकार") == false
                       && dt.Rows[0]["deal_text"].ToString().Trim().Contains("नोंदीचा प्रकार") == false
                       && dt.Rows[0]["deal_text"].ToString().Trim().Contains("फेरफाराचा दिनांक") == false
                       && dt.Rows[0]["deal_text"].ToString().Trim().Contains("माहिती मिळालेचा दिनांक") == false
                       )
                    {
                        txtNewDeal.Text = "नोंदीचा प्रकार : " + dt.Rows[0]["mut_name"].ToString() + "\nफेरफाराचा दिनांक : " + dt.Rows[0]["mut_date"].ToString() + "\nमाहिती मिळालेचा दिनांक : " + dt.Rows[0]["mut_info_date"].ToString() + "\n" + dt.Rows[0]["deal_text"].ToString();
                    }
                    else
                        txtNewDeal.Text = dt.Rows[0]["deal_text"].ToString();
                    txtNewDeal.Height = Unit.Pixel(153);// "153px";
                    this.funEnableDisableCtrl(true);
                }
            }
            else
            {
                if (isgridforConfirm == true)
                {
                    btnSave.Enabled = false;
                }
                dt.Rows.Add(dt.NewRow());
                grd.DataSource = dt;
                grd.DataBind();

                int TotalColumns = grd.Rows[0].Cells.Count;
                grd.Rows[0].Cells.Clear();
                grd.Rows[0].Cells.Add(new TableCell());
                grd.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                grd.Rows[0].Cells[0].Text = "माहिती उपलब्ध नाही";
                if (dt.Rows.Count == 1) dt.Rows.RemoveAt(0);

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
    private void funEnableDisableCtrl(bool status)
    {
        btnSave.Enabled = status;
        txtNewDeal.Enabled = status;
        c.Enabled = status;
        lblNewDeal.Visible = status;
        lblNewRemark.Visible = status;
        btnSave.Visible = status;
        txtNewDeal.Visible = status;
        c.Visible = status;
        lblChangeReason.Visible = status;
        txtReason.Enabled = status;
        txtReason.Visible = status;
        lblMutNoDetails.Visible = status;
        lblGuid.Visible = status;
        BtnNtimesAllow.Enabled = false;
    }
    private void funclearCtrl()
    {
        lblMutNoDetails.Visible = false;
        txtNewDeal.Text = "";
        c.Text = "";
        txtReason.Text = "";
        txtMutNo.Text = "";
        btnSave.Enabled = false;
        txtNewDeal.Enabled = false;
        c.Enabled = false;
        txtReason.Enabled = false;
        gdvMutNoSearch.Visible = false;
        btnworkComplte.Enabled = true;
        lblGuid.Visible = false;

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            int mut_no = 0;
            mut_no = Convert.ToInt32(txtMutNo.Text.Trim());
            gvdealremarkConfirm.Visible = false;
            btnSave.Text = "साठवा";
            txtReason.Text = "";
           // if (objedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + mut_no + " and  tah_approval_status=true and  new_mut_no<>0", "") > 0)
            if (objedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + mut_no + " and tal_work_done=true", "") > 0)
            {

                if (objedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + mut_no + " and tal_work_done=true and tah_approval_status= true", "") > 0)
                {
                    string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक : " + mut_no + " वरील फेरफार तपशिल / मंडळ अधिकारी शेरा यापूर्वीच बदलला आहे, व काम संपल्याची घोषणा करण्यात आली आहे.  तहसीलदार यांनी मान्यता दिली आहे याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
                else
                {
                    BtnNtimesAllow.Enabled = true;
                    string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक : " + mut_no + " वरील फेरफार तपशिल / मंडळ अधिकारी शेरा यापूर्वीच बदलला आहे, व काम संपल्याची घोषणा करण्यात आली आहे याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
            if (mut_no > Convert.ToInt32(Session["curruntmutno"]))
            {
                string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक " + Convert.ToInt32(Session["curruntmutno"]) + " पेक्षा लहान टाका.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            if (mut_no <= Convert.ToInt32(Session["firstmutno"]))
            {
                string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक " + Convert.ToInt32(Session["firstmutno"]) + " पेक्षा मोठा टाका.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            // insert  survey ,mut no  entry  to  mut_deal if  not present in mut_deal.
            objedit.FunInsertToMutDealIfNORecordExists(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), mut_no, Convert.ToString(Session["UserName"]));
            Session["ChanegDealRemarkMutno"] = mut_no;
            string appname = "";
            DataSet dsMutNoDetails = new DataSet();
            //select  details  against  provided mutation  number.
            dsMutNoDetails = objedit.FunReturnMutNoNDetails(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), mut_no);
            Session["dtMutNoDetails"] = dsMutNoDetails.Tables[0];
            if (dsMutNoDetails != null && dsMutNoDetails.Tables.Count > 0 && dsMutNoDetails.Tables[0].Rows.Count > 0)
            {
                if (((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_type"].ToString() == "100")
                    appname = "EDIT";
                else if (((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_type"].ToString() == "101")
                    appname = "ReEDIT";
                else
                    appname = "eFerfar";
                if (appname != "eFerfar")
                {
                    this.funclearCtrl();
                    string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक " + mut_no + "  , हा  " + appname + " आज्ञावली द्वारे घेण्यात आला असल्यामुळे फेरफाराचा तपशिल / मंडळ अधिकारी शेरा दुरुस्त करता येणार नाही याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
                lblMutNoDetails.Text = "फेरफार क्रमांक " + mut_no + " ची माहिती खालील प्रमाणे.";
                lblMutNoDetails.Visible = true;
                bindGridData(dsMutNoDetails.Tables[0], gdvMutNoSearch, false);
                gvdealremarkConfirm.Visible = false;
                BtnNtimesAllow.Enabled = false;
            }
            else
            {
                bindGridData(dsMutNoDetails.Tables[0], gdvMutNoSearch, false);
                gvdealremarkConfirm.Visible = false;
                string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक " + mut_no + " नुसार फेरफार घेण्यात आलेला नाही, अथवा घेतला असल्यास अंमल योग्यरीत्या झाला / नाही झाला याबद्दलचा शेरा मंडळ अधिकारी यांचेकडून देण्याचे काम बाकी आहे , याची नोंद घ्यावी.');</script>";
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
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (btnSave.Text == "माहिती साठवा")
            {
                if (Request.Form["confirm_value1"] == "Y")
                {
                    int i = 0;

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
                                try
                                {
                                    foreach (GridViewRow gvr in gvdealremarkConfirm.Rows)
                                    {
                                        if (((CheckBox)gvr.FindControl("CheckBox1")).Checked == true)
                                        {
                                            objedit.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "tal_work_done=true", "ccode='" + Convert.ToString(Session["ccode"]) + "' and tal_work_done=false and  mut_no =" + ((Label)gvr.FindControl("lblMutNo")).Text.Trim() + "", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            i = 1;
                                        }
                                    }
                                    if (i == 1)
                                    {
                                        dbTransaction.Commit();
                                        connection.Close();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    i = 0;
                                    dbTransaction.Rollback();
                                    connection.Close();
                                }
                            }
                        }
                    }
                    if (i == 1)
                    {
                        this.bindGridData((this.getDsforConfirm()).Tables[0], gvdealremarkConfirm, true);
                        string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे......!!!!!!');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
            }
            else
            {
                if (Request.Form["confirm_value1"] == "Y")
                {
                    if (txtNewDeal.Text.Trim() != "" && c.Text.Trim() != "" && txtReason.Text.Trim() != "")
                    {
                        if (objedit.FunIsContainSpecialChar(txtNewDeal) || objedit.FunIsContainSpecialChar(c) || objedit.FunIsContainSpecialChar(txtReason))
                        {
                            string popupScript = "<script language='javascript'>alert(' कृपया विशिष्ट चिन्हे (Special Character) वापरू नका ....!!!!');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                        // if (txtNewDeal.Text.Trim().StartsWith("नोंदीचा प्रकार") && txtNewDeal.Text.Trim().Contains("नोंदीचा प्रकार") && txtNewDeal.Text.Trim().Contains(((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString()) && txtNewDeal.Text.Trim().Contains("फेरफाराचा दिनांक") && txtNewDeal.Text.Contains(((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_date"].ToString()) && txtNewDeal.Text.Trim().Contains("माहिती मिळालेचा दिनांक") && txtNewDeal.Text.Trim().Contains(((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_info_date"].ToString()))

                        string mut_type=objedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "mut_type", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + txtMutNo.Text, "");
                       


                       // if (txtNewDeal.Text.Trim().Contains(((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString()))
                        if (txtNewDeal.Text.Trim().StartsWith("नोंदीचा प्रकार : " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "") || txtNewDeal.Text.Trim().StartsWith("नोंदीचा प्रकार-" + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "") || txtNewDeal.Text.Trim().StartsWith("नोंदीचा प्रकार:- " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "") || txtNewDeal.Text.Trim().StartsWith("नोंदीचा प्रकार :- " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "") || txtNewDeal.Text.Trim().StartsWith("नोंदीचा प्रकार:-" + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "") || txtNewDeal.Text.Trim().StartsWith("फेरफार प्रकार : " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "") || txtNewDeal.Text.Trim().StartsWith("फेरफार प्रकार-" + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "") || txtNewDeal.Text.Trim().StartsWith("फेरफार प्रकार:- " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "") || txtNewDeal.Text.Trim().StartsWith("फेरफार प्रकार:-" + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "") || txtNewDeal.Text.Trim().StartsWith("फेरफार प्रकार :- " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + ""))
                        {
                            if (((txtNewDeal.Text.Trim().StartsWith("नोंदीचा प्रकार") || txtNewDeal.Text.Trim().StartsWith("फेरफार प्रकार")) && (txtNewDeal.Text.Trim().Contains("नोंदीचा प्रकार") || txtNewDeal.Text.Trim().Contains("फेरफार प्रकार")) && txtNewDeal.Text.Trim().Contains(((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString()) && txtNewDeal.Text.Trim().Contains("फेरफाराचा दिनांक") && txtNewDeal.Text.Contains(((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_date"].ToString()) && txtNewDeal.Text.Trim().Contains("माहिती मिळालेचा दिनांक") && txtNewDeal.Text.Trim().Contains(((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_info_date"].ToString())) || mut_type == "15" || mut_type == "9")
                            {
                                string status = "";
                                status = objedit.FunSaveDeal_RemarkCRI(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(Session["ChanegDealRemarkMutno"]), ((DataTable)Session["dtMutNoDetails"]).Rows[0]["pins"].ToString(), ((DataTable)Session["dtMutNoDetails"]).Rows[0]["deal_text"].ToString(), txtNewDeal.Text.Trim(), ((DataTable)Session["dtMutNoDetails"]).Rows[0]["circle_remark"].ToString(), c.Text.Trim(), txtReason.Text.Trim(), Convert.ToString(Session["UserName"]));
                                if (status == "DONE")
                                {
                                    this.funclearCtrl();
                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे......!!!!!!');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली नाही . " + status + ".');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                                }
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('फेरफार तपशिल च्या  माहितीमध्ये , नोंदीचा प्रकार : " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + " फेरफाराचा दिनांक : " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_date"].ToString() + " माहिती मिळालेचा दिनांक : हि माहिती अनिवार्य आहे , याची नोंद घ्यावी.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                        else
                        {
                            string popupScript = "<script language='javascript'>alert('फेरफार तपशिल च्या  माहितीमध्ये , नोंदीचा प्रकार : " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + " / फेरफाराचा प्रकार : " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + "  हि माहिती अनिवार्य आहे , याची नोंद घ्यावी.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }

                    }
                    else
                    {
                        string popupScript = "<script language='javascript'>alert('कृपया फेरफाराचा तपशिल (नवीन)  / मंडळ अधिकारी शेरा (नवीन) व फेरफाराचा तपशिल / मंडळ अधिकारी शेरा बदलण्याचे कारण हि सर्व माहिती भरावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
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
    protected void btnworkComplte_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] == "Y")
            {
                DataSet dsdealremarkChangeDetails = new DataSet();
                dsdealremarkChangeDetails = this.getDsforConfirm();
                if (dsdealremarkChangeDetails != null && dsdealremarkChangeDetails.Tables.Count > 0 && dsdealremarkChangeDetails.Tables[0].Rows.Count > 0)
                {
                    bindGridData(dsdealremarkChangeDetails.Tables[0], gvdealremarkConfirm, true);
                    this.funEnableDisableCtrl(false);
                    gvdealremarkConfirm.Visible = true;
                    btnSave.Text = "माहिती साठवा";
                    btnSave.Visible = true;
                    btnSave.Enabled = true;
                }
                else
                {
                    btnSave.Enabled = false;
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
    private DataSet getDsforConfirm()
    {
        try
        {
            return objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "' and tal_work_done=false and tah_approval_status=false", "mut_no");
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
            return new DataSet();
        }
    }
    protected void RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)");
            e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)");
        }
    }

    protected void BtnNtimesAllow_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] == "Y")
            {
                ////gdvMutNoSearch.DataSource = null;
                ////gdvMutNoSearch.DataBind();
                ////gvdealremarkConfirm.DataSource = null;
                ////gvdealremarkConfirm.DataBind();
                ////txtNewDeal.Text = string.Empty;
                ////txtNewDeal.Text = string.Empty;
                ////txtReason.Text = string.Empty;
                this.funEnableDisableCtrl(false);
                if (Convert.ToString(txtMutNo.Text) != string.Empty)
                {

                    //  if (objedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + txtMutNo.Text + " and tal_work_done=true and new_mut_no<> 0 and new_mut_no in ( select mut_no from "+Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + txtMutNo.Text + "  and mut_status_code =0 )", "") > 0)

                    if (objedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and   mut_status_code = 0   and   mut_no in ( select  new_mut_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change  where ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no =" + txtMutNo.Text + " and tal_work_done=true and new_mut_no<> 0  )", "") > 0)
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
                                    try
                                    {
                                        objedit.funPopulateValue(Convert.ToString(Session["SchemaName"]), (string)Session["SchemaName"] + ".tbl_deal_remark_change_his", "ccode, mut_no, survey_numbers, old_deal_text, new_deal_text,old_remark_text, new_remark_text, change_reason, tal_work_done, talathi_id, circle_id, new_mut_no, tah_approval_status, tah_revert, tah_approval_date, co_approval_status, co_revert, co_approval_date,tah_id", "ccode, mut_no, survey_numbers, old_deal_text, new_deal_text,old_remark_text, new_remark_text, change_reason, tal_work_done, talathi_id, circle_id, new_mut_no, tah_approval_status, tah_revert, tah_approval_date, co_approval_status, co_revert, co_approval_date,tah_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + txtMutNo.Text + " and tal_work_done=true", (string)Session["SchemaName"] + ".tbl_deal_remark_change", ref dbCommand);
                                        objedit.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + txtMutNo.Text + " and tal_work_done=true", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        BtnNtimesAllow.Enabled = false;
                                        dbTransaction.Commit();
                                        string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक : " + txtMutNo.Text + "  कलम १५५ च्या आदेशाने फेरफार रजिस्टर दुरुस्त करण्यासाठी दुबार उपलब्ध करण्यात आला आहे, याची नोंद घ्यावी.');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                        return;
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
                    else
                    {

                        if (objedit.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and   mut_no =" + txtMutNo.Text + " and  tah_approval_status=false and tah_revert=false and new_mut_no=0 and tal_work_done=true", "") > 0)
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
                                        try
                                        {
                                            objedit.funPopulateValue(Convert.ToString(Session["SchemaName"]), (string)Session["SchemaName"] + ".tbl_deal_remark_change_his", "ccode, mut_no, survey_numbers, old_deal_text, new_deal_text,old_remark_text, new_remark_text, change_reason, tal_work_done, talathi_id, circle_id, new_mut_no, tah_approval_status, tah_revert, tah_approval_date, co_approval_status, co_revert, co_approval_date,tah_id", "ccode, mut_no, survey_numbers, old_deal_text, new_deal_text,old_remark_text, new_remark_text, change_reason, tal_work_done, talathi_id, circle_id, new_mut_no, tah_approval_status, tah_revert, tah_approval_date, co_approval_status, co_revert, co_approval_date,tah_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + txtMutNo.Text + " and tal_work_done=true", (string)Session["SchemaName"] + ".tbl_deal_remark_change", ref dbCommand);
                                            objedit.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no =" + txtMutNo.Text + " and tal_work_done=true", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            BtnNtimesAllow.Enabled = false;
                                            dbTransaction.Commit();
                                            string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक : " + txtMutNo.Text + "  कलम १५५ च्या आदेशाने फेरफार रजिस्टर दुरुस्त करण्यासाठी दुबार उपलब्ध करण्यात आला आहे, याची नोंद घ्यावी.');</script>";
                                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                            return;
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
                        else
                        {
                            string popupScript = "<script language='javascript'>alert('सदर फेरफार क्रमांक : " + txtMutNo.Text + "  कलम १५५ च्या आदेशाने फेरफार रजिस्टर दुरुस्त करण्यासाठी दुबार उपलब्ध करण्यास उपलब्ध नाही, याची नोंद घ्यावी.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                    }
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक भरा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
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
}