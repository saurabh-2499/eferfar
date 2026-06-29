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


public partial class pgDealRemarkChange : System.Web.UI.Page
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

                lblMutNoVal.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                lblMutNameVal.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[2];
                DataSet dsdealremarkChangeDetails = new DataSet();
                dsdealremarkChangeDetails = this.getDsforMutNoGeneration();
                Session["dtMutNoDetails"] = dsdealremarkChangeDetails.Tables[0];
                if   (dsdealremarkChangeDetails != null && dsdealremarkChangeDetails.Tables.Count > 0 && dsdealremarkChangeDetails.Tables[0].Rows.Count > 0)
                {
                    this.bindGridData((DataTable)Session["dtMutNoDetails"], gvdealremarkConfirm, 1);
                    btnSave.Visible = true;
                }
                else
                {
                    this.bindGridData((DataTable)Session["dtMutNoDetails"], gvdealremarkConfirm, 1);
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string savedflg = "";
            string deal_text = "";
            string[] mutdate1 = new string[5];
            mutdate1 = Convert.ToString(Session["MutationDetail"]).Split('#');
            string mutdate12 = mutdate1[3];
            string mutdate2 = mutdate1[4];
            deal_text = "नोंदीचा प्रकार : " + lblMutNameVal.Text + " \n फेरफाराचा दिनांक : " + mutdate12 + "  \n माहिती मिळालेचा दिनांक : " + mutdate2 + " \n";
            string aadeshkarmank = string.Empty;
            string aadeshdate = string.Empty;
            string Deal_VI = string.Empty;
            aadeshkarmank = txtOrderNo.Text.ToString();
            aadeshdate = txtOrderdate.Text.ToString();

            string tashiladar_name = string.Empty;
            tashiladar_name = objedit.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "servarthid='" + ((DataTable)Session["dtMutNoDetails"]).Rows[0]["tah_id"] + "'", "");
            Deal_VI += "\n अचूक संगणकीकृत ७/१२ व खाते तयार करण्यासाठी तहसीलदार तालुका  " + Convert.ToString(Session["TalukaName"]) + " तहसीलदार (" + tashiladar_name + ") यांनी महाराष्ट्र जमीन  महसुल अधिनियम १९६६ च्या कलम १५५ प्रमाणे दिलेल्या आदेश क्रमांक/१५५/" + aadeshkarmank + "/" + System.DateTime.Now.Year + "  दिनांक :- " + aadeshdate + " प्रमाणे या गावातील खाली नमूद केलेल्या फेरफारामध्ये फेरफाराचा तपशील व मं.अ. चा शेरा दुरुस्ती करणेत आला म्हणून फेरफार घेतला आहे\n";
            Deal_VI += "\n ";

            deal_text = this.GetDealText();
            Deal_VI += "\n  या प्रमाणे दुरुस्ती करणे बाबत चा आदेश पाहून दुरुस्तीची नोंद घेतली.  \n";

           string aadeshno_date =string.Empty;
             aadeshno_date = txtOrderNo.Text.ToString() + '#' +txtOrderdate.Text.ToString();



            savedflg = objedit.FunSaveMutation_Deal_Remark_Change(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(Convert.ToString(Session["MutationDetail"]).Split('#')[0]), deal_text, Convert.ToString(Session["UserName"]), aadeshno_date);
            if (savedflg == "DONE")
            {
                lblMutSaveMsg.Text = "माहिती साठवली आहे ,  फेरफार क्रमांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                btnSave.Enabled = false;
                lblMutSaveMsg.Visible = true;
                btnVF6.Enabled = true;
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('" + savedflg + "');</script>";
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
                foreach (DataRow dr in dt.Select().Skip((pageIndex - 1) * 2).Take(2))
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
    protected void RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)");
        //    e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)");
        //}
    }
    private DataSet getDsforMutNoGeneration()
    {
        try
        {
            return objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "' and tal_work_done=true and tah_approval_status=true and  new_mut_no=0 and tah_approval_date is not  null", "mut_no");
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
        double dblPageCount = (double)((decimal)recordCount / 2);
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

    protected void btnBack_Click(object sender, System.EventArgs e)
    {

        try
        {
            objedit.funUpdateValue1(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", "mut_no_flag=0,user_type=''", "ccode  ='" + Convert.ToString(Session["ccode"]) + "'");
            Response.Redirect("utility_pgselectMutation.aspx", true);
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

    private string  GetDealText()
    {
        try
        {

            


            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            //SELECT   mut_no , (case when old_deal_text<>new_deal_text then old_deal_text else '' end) as old_deal_text  , (case when old_deal_text<>new_deal_text then new_deal_text else '' end) as new_deal_text, (case when  old_remark_text<>new_remark_text then old_remark_text else '' end) as old_remark_text,(case when old_remark_text<>new_remark_text then new_remark_text else '' end) as new_remark_text  , change_reason  FROM mhrorwar_hin.tbl_deal_remark_change where  ccode  ='270800070093700000';
            DataSet DsForDeal = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_deal_remark_change", " mut_no , (case when old_deal_text<>new_deal_text then old_deal_text else '' end) as old_deal_text  , (case when old_deal_text<>new_deal_text then new_deal_text else '' end) as new_deal_text, (case when  old_remark_text<>new_remark_text then old_remark_text else '' end) as old_remark_text,(case when old_remark_text<>new_remark_text then new_remark_text else '' end) as new_remark_text  , change_reason", "ccode='" + Convert.ToString(Session["ccode"]) + "' and tal_work_done=true and tah_approval_status=true and  new_mut_no=0", "mut_no");
            sb.Append("<table border='' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000'>");
            sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
            sb.Append("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;फेरफार क्रमांक</b> </font></td>");
            sb.Append("<td width='18%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;फेरफार तपशिल (जुना)</b> </font></td>");
            sb.Append("<td width='18%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;फेरफार तपशिल (नवीन)</b> </font></td>");
            sb.Append("<td width='18%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;मंडळ अधिकारी शेरा (जुना)</b> </font></td>");
            sb.Append("<td width='18%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;मंडळ अधिकारी शेरा (नवीन)</b> </font></td>");
            sb.Append("<td width='18%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;फेरफाराचा तपशिल / मंडळ अधिकारी शेरा बदलण्याचे कारण</b> </font></td>");
            sb.Append("</tr>");
            if (DsForDeal != null && DsForDeal.Tables.Count > 0 && DsForDeal.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in DsForDeal.Tables[0].Rows)
                {
                    sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'></font>");
                    sb.Append("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>"+Convert.ToString(dr["mut_no"])+"</font></td>");
                    sb.Append("<td width='18%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>" + Convert.ToString(dr["old_deal_text"]) + "</font></td>");
                    sb.Append("<td width='18%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>" + Convert.ToString(dr["new_deal_text"]) + "</font></td>");
                    sb.Append("<td width='18%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>" + Convert.ToString(dr["old_remark_text"]) + "</font></td>");
                    sb.Append("<td width='18%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>" + Convert.ToString(dr["new_remark_text"]) + "</font></td>");
                    sb.Append("<td width='18%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>" + Convert.ToString(dr["change_reason"]) + "</font></td>");
                    sb.Append("</tr>");
                }
            }
            else
            {
                sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'></font>");
                sb.Append("<td colspan='6'></td>");
                sb.Append("</tr>");
            }
            sb.Append("</table>");

           
            return sb.ToString();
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
            return "DealNotGenerated";
        }
    }
    protected void btnVF6_Click(object sender, System.EventArgs e)
    {
        ClientScript.RegisterStartupScript(this.GetType(), "फेरफार व्यवहाराचा माहिती उतारा", String.Format("<script>window.open('{0}');</script>", "CopyofReport_6D.aspx"));
    }
}