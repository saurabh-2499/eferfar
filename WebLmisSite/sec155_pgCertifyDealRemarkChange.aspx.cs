using System;
using System.Collections.Generic;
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
using System.Linq;


public partial class pgCertifyDealRemarkChange : System.Web.UI.Page
{
    clscommonfunedit objedit ;
    DataSet dsdealremarkChangeDetails = new DataSet();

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

                Cache[Page.Request.FilePath + "page_heading"] = "कलम १५५ नुसार फेरफार रजिस्टर दुरुस्तीचे प्रमाणिकरण";

                dsdealremarkChangeDetails = this.getDsforMutNoGeneration();
                Session["dtMutNoDetails"] = dsdealremarkChangeDetails.Tables[0];
                if (dsdealremarkChangeDetails != null && dsdealremarkChangeDetails.Tables.Count > 0 && dsdealremarkChangeDetails.Tables[0].Rows.Count > 0)
                {
                    this.bindGridData((DataTable)Session["dtMutNoDetails"], gvdealremarkConfirm, 1);
                    btnSave.Visible = true;
                }
                else
                {
                    this.bindGridData((DataTable)Session["dtMutNoDetails"], gvdealremarkConfirm, 1);
                }
            }
            else
            {
               // ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divdetail').style.display = 'block';document.getElementById('divsave').style.display = 'block';", true);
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
            string savedflg = "";
            if (txtRemark.Text.Trim().ToString() != "")
            {
                if (objedit.FunIsContainSpecialChar(txtRemark) || objedit.FunIsContainSpecialChar(txtCoRemardk) || objedit.FunIsContainSpecialChar(txtDeal))
                {
                    string popupScript = "<script language='javascript'>alert(' कृपया विशिष्ट चिन्हे (Special Character) वापरू नका....!!!!');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
                savedflg = objedit.FunCertifyMutation_Deal_Remark_Change(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(Session["Mut_No"]), Convert.ToInt32(Session["Old_Mut_No"]), txtDeal.Text.Trim().ToString(), txtCoRemardk.Text.Trim().ToString(), txtRemark.Text.Trim().ToString(), Convert.ToString(Session["UserName"]));
                if (savedflg == "DONE")
                {
                    dsdealremarkChangeDetails = this.getDsforMutNoGeneration();
                    Session["dtMutNoDetails"] = dsdealremarkChangeDetails.Tables[0];
                    this.bindGridData((DataTable)Session["dtMutNoDetails"], gvdealremarkConfirm, 1);
                    txtRemark.Text = "";
                    txtDeal.Text = "";
                    txtCoRemardk.Text = "";
                    ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divdetail').style.display = 'none';", true);
                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .....!!!!!!');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('" + savedflg + "');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया मंडळ अधिकारी शेरा भरा......!!!!!!');</script>";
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
    private void bindGridData(DataTable dt, GridView grd, int pageIndex)
    {
        try
        {
            if (dt.Rows.Count > 0)
            {
                grd.DataSource = (dt);
                grd.DataBind();
                grd.Visible = true;
                DataTable tempdt = dt.Clone();
                foreach (DataRow dr in dt.Select().Skip((pageIndex - 1) * 5).Take(5))
                {
                    DataRow dr1 = tempdt.NewRow();
                    dr1 = dr;
                    tempdt.ImportRow(dr1);
                }
                grd.DataSource = tempdt;
                grd.DataBind();
                grd.Visible = true;
                this.PopulatePager(dt.Rows.Count, pageIndex);

            }
            else
            {
                dt.Rows.Add(dt.NewRow());
                grd.DataSource = dt;
                grd.DataBind();
                grd.Visible = true;
                int TotalColumns = grd.Rows[0].Cells.Count;
                grd.Rows[0].Cells.Clear();
                grd.Rows[0].Cells.Add(new TableCell());
                grd.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                grd.Rows[0].Cells[0].Text = @"सदर गावामध्ये ""कलम १५५ च्या आदेशाने फेरफार रजिस्टर दुरुस्त करणे"" ची माहिती उपलब्ध नाही";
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

    private DataSet getDsforMutNoGeneration()
    {
        try
        {
            return objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change a," + Convert.ToString(Session["SchemaName"]) + ".mutregister b," + Convert.ToString(Session["SchemaName"]) + ".mutregister c", "distinct a.ccode,a.new_mut_no,to_char(b.mut_date,'dd/MM/yyyy') as mut_date,a.mut_no,a.survey_numbers,a.change_reason,a.old_deal_text, a.new_deal_text,a.old_remark_text, a.new_remark_text, to_char(c.mut_date,'dd/MM/yyyy') as old_mut_date,to_char(c.mut_info_date,'dd/MM/yyyy') as old_mut_info_date, c.mut_name,b.circle_remark", "a.ccode='" + Convert.ToString(Session["ccode"]) + "' and  a.ccode=b.ccode and  a.ccode=c.ccode and  a.new_mut_no=b.mut_no and  a.mut_no=c.mut_no  and a.tal_work_done=true and a.tah_approval_status=true and  a.new_mut_no<>0 and b.mut_status_code=1 and c.mut_status_code<>1 and  co_approval_status=false", "a.new_mut_no");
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

    protected void Page_Changed(object sender, EventArgs e)
    {
        int pageIndex = int.Parse((sender as LinkButton).CommandArgument);
        this.bindGridData((DataTable)Session["dtMutNoDetails"], gvdealremarkConfirm, pageIndex);

    }
    private void PopulatePager(int recordCount, int currentPage)
    {
        double dblPageCount = (double)((decimal)recordCount / 5);
        int pageCount = (int)Math.Ceiling(dblPageCount);
        List<ListItem> pages = new List<ListItem>();
        if (pageCount > 0)
        {
            pages.Add(new ListItem("First", "1", currentPage > 1));
            for (int i = 1; i <= pageCount; i++)
            {
                pages.Add(new ListItem(i.ToString(), i.ToString(), i != currentPage));
            }
            pages.Add(new ListItem("Last", pageCount.ToString(), currentPage < pageCount));
        }
        rptPager.DataSource = pages;
        rptPager.DataBind();
    }

    protected void RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)");
            // e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)");
        }
    }
    protected void gvdealremarkConfirm_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            foreach (GridViewRow row in gvdealremarkConfirm.Rows)
            {
                if (row.RowIndex == gvdealremarkConfirm.SelectedIndex)
                {
                    row.BackColor = System.Drawing.ColorTranslator.FromHtml("#A1DCF2");
                }
                else
                {
                    row.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
                }
            }

            //gvdealremarkConfirm.Rows[e.NewSelectedIndex].BackColor = System.Drawing.ColorTranslator.FromHtml("#A1DCF2");
            Session["rowindex"] = e.NewSelectedIndex;
            txtDeal.Enabled = false;
            txtCoRemardk.Enabled = false;
            btnSave.Enabled = true;
            txtRemark.Enabled = true;
            lnkDeal.Text = "संपादन";
            lnkCoRemark.Text = "संपादन";
            Session["Mut_No"] = ((Label)gvdealremarkConfirm.Rows[e.NewSelectedIndex].FindControl("lblMutNo")).Text;
            Session["Old_Mut_No"] = ((Label)gvdealremarkConfirm.Rows[e.NewSelectedIndex].FindControl("lblAffectedMutNo")).Text;
            lblOldDeal_Val.Text = Convert.ToString(((DataTable)Session["dtMutNoDetails"]).Rows[e.NewSelectedIndex]["old_deal_text"]);
            txtDeal.Text = Convert.ToString(((DataTable)Session["dtMutNoDetails"]).Rows[e.NewSelectedIndex]["new_deal_text"]);
            lblOdlCoRemarkVal.Text = Convert.ToString(((DataTable)Session["dtMutNoDetails"]).Rows[e.NewSelectedIndex]["old_remark_text"]);
            txtCoRemardk.Text = Convert.ToString(((DataTable)Session["dtMutNoDetails"]).Rows[e.NewSelectedIndex]["new_remark_text"]);
            txtRemark.Text = Convert.ToString(((DataTable)Session["dtMutNoDetails"]).Rows[e.NewSelectedIndex]["circle_remark"]);
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divdetail').style.display = 'block';document.getElementById('divsave').style.display = 'block';", true);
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
    protected void lnkDeal_Click(object sender, System.EventArgs e)
    {
        if (lnkDeal.Text == "संपादन")
        {
            txtDeal.Enabled = true;
            lnkDeal.Text = "दुरुस्त";
            btnSave.Enabled = false;
        }
        else
        {
            if (objedit.FunIsContainSpecialChar(txtDeal) || objedit.FunIsContainSpecialChar(txtCoRemardk))
            {
                string popupScript = "<script language='javascript'>alert(' कृपया विशिष्ट चिन्हे (Special Character) वापरू नका....!!!!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            if (txtDeal.Text.Trim().StartsWith("नोंदीचा प्रकार") && txtDeal.Text.Trim().Contains("नोंदीचा प्रकार") && txtDeal.Text.Trim().Contains(((DataTable)Session["dtMutNoDetails"]).Rows[Convert.ToInt32(Session["rowindex"])]["mut_name"].ToString()) && txtDeal.Text.Trim().Contains("फेरफाराचा दिनांक") && txtDeal.Text.Trim().Contains(((DataTable)Session["dtMutNoDetails"]).Rows[Convert.ToInt32(Session["rowindex"])]["old_mut_date"].ToString()) && txtDeal.Text.Trim().Contains("माहिती मिळालेचा दिनांक") && txtDeal.Text.Trim().Contains(((DataTable)Session["dtMutNoDetails"]).Rows[0]["old_mut_info_date"].ToString()))
            {
                txtRemark.Enabled = true;
                lnkDeal.Text = "संपादन";
                txtDeal.Enabled = false;
                btnSave.Enabled = true;
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('फेरफार तपशिल च्या  माहितीमध्ये , नोंदीचा प्रकार : " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["mut_name"].ToString() + " फेरफाराचा दिनांक : " + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["old_mut_date"].ToString() + " माहिती मिळालेचा दिनांक : हि माहिती अनिवार्य आहे , याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
        }
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divdetail').style.display = 'block';document.getElementById('divsave').style.display = 'block';", true);
    }
    protected void lnkCoRemark_Click(object sender, System.EventArgs e)
    {
        if (lnkCoRemark.Text == "संपादन")
        {
            txtCoRemardk.Enabled = true;
            lnkCoRemark.Text = "दुरुस्त";
            btnSave.Enabled = false;
        }
        else
        {
            txtRemark.Enabled = true;
            lnkCoRemark.Text = "संपादन";
            txtCoRemardk.Enabled = false;
            btnSave.Enabled = true;
        }
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divdetail').style.display = 'block';document.getElementById('divsave').style.display = 'block';", true);
    }
    protected void btnreport6_Click(object sender, System.EventArgs e)
    {

    }
    protected void gvdealremarkConfirm_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "vf6")
            {
                int i = Convert.ToInt32(e.CommandArgument);

                GridViewRow row = gvdealremarkConfirm.Rows[i];
                Session["MutationDetail"] = ((Label)row.FindControl("lblMutNo")).Text;
                ClientScript.RegisterStartupScript(this.GetType(), "फेरफार व्यवहाराचा माहिती उतारा", String.Format("<script>window.open('{0}');</script>", "repo_Report_6D.aspx"));
                if(txtDeal.Text.Trim().ToString()!="" || txtCoRemardk.Text.Trim().ToString()!="")
                {
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divdetail').style.display = 'block';document.getElementById('divsave').style.display = 'block';", true);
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