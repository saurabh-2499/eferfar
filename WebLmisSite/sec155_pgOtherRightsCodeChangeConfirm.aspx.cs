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
using System.Collections.Generic;
public partial class pgOtherRightsCodeChangeConfirm : System.Web.UI.Page
{
    clscommonfunedit objedit ;
    DataSet ds = new DataSet();
    DataSet ds_mor = new DataSet();
    DataSet ds_mors = new DataSet();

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
                lblHeader.Text = "आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलने-काम संपल्याची घोषणा";
                ds = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode", "ccode,  pins,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins,mut_no, old_or_code, old_or_subcode, new_or_code, new_or_subcode, '' as old_orname, '' as old_orsubname, '' as new_orname, '' as  new_orsubname, '' as  selected", "ccode='" + Convert.ToString(Session["ccode"]) + "'   and tah_approval_status=false  and  tal_work_done=false and new_mut_no=0", "pins");
                ds_mor = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_other_rights", "*", "other_rights_code<>0", "");
                ds_mors = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub", "*", "other_rights_code<>0", "");
                this.FunCreateDTForGrid(ds.Tables[0], ds_mor.Tables[0], ds_mors.Tables[0]);
                this.bindGridData((DataTable)Session["_dt"], gdv_orcodeConfirm, 1);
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
    private DataTable FunCreateDTForGrid(DataTable _dt, DataTable _dt_mor, DataTable _dt_mors)
    {
        //other_rights_code other_rights_sub_code
        //'' as old_orname, '' as old_orsubname, '' as new_orname, '' as  new_orsubname
         //(c)string d1 = (datatable1().AsEnumerable().FirstOrDefault(p => p["id"].ToString() == "1")["Name"].ToString());
        string old_orname = string.Empty;
        string old_orsubname = string.Empty;
        string new_orname = string.Empty;
        string new_orsubname = string.Empty;
        foreach (DataRow dr in _dt.Rows)
        {

            //old_orname = (_dt_mor.AsEnumerable().FirstOrDefault(p => p["other_rights_code"].ToString() == dr["old_or_code"].ToString())["other_rights_name"].ToString());
            //old_orsubname = (_dt_mors.AsEnumerable().FirstOrDefault(p => p["other_rights_code"].ToString() == dr["old_or_code"].ToString() && p["other_rights_sub_code"].ToString() == dr["old_or_subcode"].ToString())["other_rights_subname"].ToString());
           
            //new_orname = (_dt_mor.AsEnumerable().FirstOrDefault(p => p["other_rights_code"].ToString() == dr["new_or_code"].ToString())["other_rights_name"].ToString());
            //new_orsubname = (_dt_mors.AsEnumerable().FirstOrDefault(p => p["other_rights_code"].ToString() == dr["new_or_code"].ToString() && p["other_rights_sub_code"].ToString() == dr["new_or_subcode"].ToString())["other_rights_subname"].ToString());

            DataRow[] result = _dt_mor.Select("other_rights_code=" + dr["old_or_code"].ToString() + "");
            foreach (DataRow row in result)
            {
                dr["old_orname"] = row["other_rights_name"];
            }
            DataRow[] result1 = _dt_mors.Select("other_rights_code=" + dr["old_or_code"].ToString() + " and  other_rights_sub_code=" + dr["old_or_subcode"].ToString() + "");
            foreach (DataRow row in result1)
            {
                dr["old_orsubname"] = row["other_rights_sub_name"];
            }
            DataRow[] result2 = _dt_mor.Select("other_rights_code=" + dr["new_or_code"].ToString() + "");
            foreach (DataRow row in result2)
            {
                dr["new_orname"] = row["other_rights_name"];
            }
            DataRow[] result3 = _dt_mors.Select("other_rights_code=" + dr["new_or_code"].ToString() + " and  other_rights_sub_code=" + dr["new_or_subcode"].ToString() + "");
            foreach (DataRow row in result3)
            {
                dr["new_orsubname"] = row["other_rights_sub_name"];
            }
            
        }
        _dt.AcceptChanges();
        Session["_dt"] = _dt;
        return _dt;
    }

    protected void RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
             e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)");
             e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)");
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
                foreach (DataRow dr in dt.Select().Skip((pageIndex - 1) * 20).Take(20))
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
                btnsave.Enabled = false;
                dt.Rows.Add(dt.NewRow());
                grd.DataSource = dt;
                grd.DataBind();
                grd.Visible = true;
                int TotalColumns = grd.Rows[0].Cells.Count;
                grd.Rows[0].Cells.Clear();
                grd.Rows[0].Cells.Add(new TableCell());
                grd.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                grd.Rows[0].Cells[0].Text = @"सदर गावामध्ये ""आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलने"" ची माहिती उपलब्ध नाही";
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

    protected void Page_Changed(object sender, EventArgs e)
    {
        int pageIndex = int.Parse((sender as LinkButton).CommandArgument);
        this.bindGridData((DataTable)Session["_dt"], gdv_orcodeConfirm, pageIndex);

    }
    private void PopulatePager(int recordCount, int currentPage)
    {
        double dblPageCount = (double)((decimal)recordCount / 20);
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

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"].ToString() == "Y")
            {
                string savestring = string.Empty;
                foreach (GridViewRow gvr in gdv_orcodeConfirm.Rows)
                {
                    if (((CheckBox)gvr.FindControl("CheckBox1")).Checked == true)
                    {
                        foreach (DataRow row in ((DataTable)Session["_dt"]).Rows)
                        {
                            if (row["pins"].ToString() == ((Label)gvr.FindControl("lblpins")).Text.ToString() && row["mut_no"].ToString() == ((Label)gvr.FindControl("lblMutNo")).Text.ToString()) // getting the row to edit , change it as you need
                            {
                                row["selected"] = "Y";
                            }
                        }

                    }
                    else
                    {
                        foreach (DataRow row in ((DataTable)Session["_dt"]).Rows)
                        {
                            if (row["pins"].ToString() == ((Label)gvr.FindControl("lblpins")).Text.ToString() && row["mut_no"].ToString() == ((Label)gvr.FindControl("lblMutNo")).Text.ToString()) // getting the row to edit , change it as you need
                            {
                                row["selected"] = "N";
                            }
                        }
                    }
                }
                ((DataTable)Session["_dt"]).AcceptChanges();
                savestring = objedit.FunSaveOR_TypeChangeConfirm(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), ((DataTable)Session["_dt"]), Convert.ToString(Session["UserName"]));
                if (savestring == "DONE")
                {
                    Session["_dt"] =(objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode", "ccode,  pins,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins,mut_no, old_or_code, old_or_subcode, new_or_code, new_or_subcode, '' as old_orname, '' as old_orsubname, '' as new_orname, '' as  new_orsubname, '' as  selected", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and tah_approval_status=false  and  tal_work_done=false", "pins")).Tables[0];
                    this.bindGridData((DataTable)Session["_dt"], gdv_orcodeConfirm, 1);
                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे, कृपया पुन्हा मा.तहसीलदार यांची मान्यता घेऊन फेरफार क्रमांक तयार करता येईल याची नोंद घ्यावी....!!!!!');window.close();</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    //string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे......!!!!!!');</script>";
                    //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('माहिती साठवली नाही . " + savestring + ".');</script>";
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