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

public partial class pgOtherRightTypeChangeMutNo : System.Web.UI.Page
{
    clscommonfunedit objedit;
    clsOtherRightCodeChange objother;
    clsCommonFunction con;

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
         objother = new clsOtherRightCodeChange((clsUser)Session["User"]);
         con = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {

                lblMutNoVal.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                lblMutNameVal.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[2];
                this.FunGetDs();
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
    private void FunGetDs()
    {
        try
        {
            ds = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode", "ccode,  pins,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins,mut_no, old_or_code, old_or_subcode, new_or_code, new_or_subcode, '' as old_orname, '' as old_orsubname, '' as new_orname, '' as  new_orsubname, '' as  selected,tah_id", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and tah_approval_status=true  and  tal_work_done=true and new_mut_no=0 and tah_approval_date  is not  null", "pins");
            ds_mor = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_other_rights", "*", "other_rights_code<>0", "");
            ds_mors = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub", "*", "other_rights_code<>0", "");
            this.FunCreateDTForGrid(ds.Tables[0], ds_mor.Tables[0], ds_mors.Tables[0]);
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
        //if (((DataTable)Session["ortypechangedt"]).Rows.Count > 0)
        //{

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes.Add("onmouseover", "MouseEvents(this, event)");
                e.Row.Attributes.Add("onmouseout", "MouseEvents(this, event)");
            }
        //}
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
                btnsave_btm.Enabled = false;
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
                btn_show.Enabled = false;
                btnsave_btm.Enabled = false;
                btnReport6D_btm.Enabled = false;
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

    protected void btnSave_Click(object sender, System.EventArgs e)
    {
        try
        {
            //string userExist = objedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
            //if (Convert.ToUInt32(userExist) == 0)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);
            //    return;
            //}

            string check = objedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".preview_comments", " distinct entry_verify ", "mut_no=" + lblMutNoVal.Text.ToString().Trim() + " and ccode = '" + Convert.ToString(Session["ccode"]) + "'", "");

            Session["Check"] = check;
            if (check == "Yes")
            {
                string aadeshno_date = string.Empty;
                aadeshno_date = txtOrderNo.Text.ToString() + '#' + txtOrderdate.Text.ToString();
                string returnval = "";

                DataTable dt = con.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_change_orcode", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode  ='" + Convert.ToString(Session["ccode"]) + "' and  tah_approval_status=true  and  tal_work_done=true and new_mut_no=0 and tah_approval_date is not  null and co_approval_status=false and co_approval_date is  null", "");
                Session["ortypechangedt"] = dt;
                //delete html712
                clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), dt);
                returnval = objother.FunSaveMutation_ORCode_Change(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(lblMutNoVal.Text.ToString().Trim()), Convert.ToString(Session["Deal_VI"]), Convert.ToString(Session["UserName"]), aadeshno_date);
                if (returnval == "DONE")
                {
                    lblMessagehow.Text = "माहिती साठवली आहे. फेरफार क्रमांक : " + lblMutNoVal.Text.ToString().Trim();
                    lblMessagehow.Visible = true;
                    txtdeal.Text = "";
                    txtadddeal.Text = "";
                    lblDealdetails.Text = "";
                    txtOrderNo.Text = "";
                    txtOrderdate.Text = "";

                    this.FunGetDs();
                    this.bindGridData((DataTable)Session["_dt"], gdv_orcodeConfirm, 1);
                    btnReport6D_btm.Enabled = true;
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert(' माहिती  साठवली नाही....!!!! " + returnval + "');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }

            else
            {
                //string popupScript = "alert('पुन्हा माहिती साठवा.')";
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                OpenNewWindow1("repo_rpt_Check_Mutation.aspx");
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
    protected void btn_show_Click(object sender, System.EventArgs e)
    {
        try
        {
            if (txtOrderdate.Text.Trim() != "" && txtOrderNo.Text.Trim() != "")
            {
                clsCommonFunc objFun = new clsCommonFunc((clsUser)Session["User"]);
                objFun.funcRollBackEntry_verify(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), lblMutNoVal.Text.ToString().Trim());
                string[] mutdate1 = new string[5];
                mutdate1 = Convert.ToString(Session["MutationDetail"]).Split('#');
                string mutdate12 = mutdate1[3];
                string mutdate2 = mutdate1[4];
                lblDealdetails.Text = "";
                txtdeal.Text = "";
                string dealHeader = "नोंदीचा प्रकार : " + lblMutNameVal.Text + " \n फेरफाराचा दिनांक : " + mutdate12 + "  \n माहिती मिळालेचा दिनांक : " + mutdate2 + " \n";
                lblDealdetails.Text = dealHeader;
                txtdeal.Text = this.GetDealText(dealHeader);

                objother.FunSaveMutation_ORCode_Change_verify(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(lblMutNoVal.Text.ToString().Trim()), Convert.ToString( Session["Deal_VI"]), Convert.ToString(Session["UserName"]));

                Session["pin"] = ((DataTable)Session["_dt"]).Rows[0]["pin"].ToString();
                Session["pin1"] = ((DataTable)Session["_dt"]).Rows[0]["pin1"].ToString();
                Session["pin2"] = ((DataTable)Session["_dt"]).Rows[0]["pin2"].ToString();
                Session["pin3"] = ((DataTable)Session["_dt"]).Rows[0]["pin3"].ToString();
                Session["pin4"] = ((DataTable)Session["_dt"]).Rows[0]["pin4"].ToString();
                Session["pin5"] = ((DataTable)Session["_dt"]).Rows[0]["pin5"].ToString();
                Session["pin6"] = ((DataTable)Session["_dt"]).Rows[0]["pin6"].ToString();
                Session["pin7"] = ((DataTable)Session["_dt"]).Rows[0]["pin7"].ToString();
                Session["pin8"] = ((DataTable)Session["_dt"]).Rows[0]["pin8"].ToString();
                OpenNewWindow1("utility_talathi_preview.aspx");
                txtadddeal.Enabled = true;
                txtdeal.Enabled = true;
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया आदेश क्रमांक / आदेश दिनांक भरा....!!!!!');</script>";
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
    protected void btnReport6D_Click(object sender, System.EventArgs e)
    {
        ClientScript.RegisterStartupScript(this.GetType(), "फेरफार व्यवहाराचा माहिती उतारा", String.Format("<script>window.open('{0}');</script>", "CopyOfReport_6D.aspx"));
    }
    public void OpenNewWindow1(string url)
    {
        Page.ClientScript.RegisterStartupScript(this.GetType(), "OpenWindow", "window.open('" + url + "','_newtab');", true);
        //ClientScript.RegisterStartupScript( this.GetType(), "newWindow", String.Format("window.open('{0}')", url), true);
        // window.open("Sample.htm", null,"height=200,width=400,status=yes,toolbar=no,menubar=no,location=no");
        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(),, "newWindow", String.Format(" window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no'):</>",url));

    }

    private string GetDealText(string vf_header)
    {
        string aadeshkarmank = string.Empty;
        string aadeshdate = string.Empty;
        string Deal_VI = string.Empty;
        aadeshkarmank = txtOrderNo.Text.ToString();
        aadeshdate = txtOrderdate.Text.ToString();

        string tashiladar_name = string.Empty;
        tashiladar_name = objedit.funReturnSingleValue("rcis_uni.fpusers1", "case when  marathiname is null then fullname else marathiname end ", "servarthid='" + ((DataTable)Session["_dt"]).Rows[0]["tah_id"] + "'", "");
        Deal_VI += "\n शासन निर्णया प्रमाणे ७/१२ चे संगणकीकरण करताना अचूक संगणकीकृत ७/१२ व खाते तयार करण्यासाठी तहसीलदार तालुका  " + Convert.ToString(Session["TalukaName"]) + " तहसीलदार (" + tashiladar_name + ") यांनी महाराष्ट्र जमीन  महसुल अधिनियम १९६६ च्या कलम १५५ प्रमाणे दिलेल्या आदेश क्रमांक/१५५/" + aadeshkarmank + "/" + System.DateTime.Now.Year + "  दिनांक :- " + aadeshdate + " प्रमाणे या गावातील खाली नमूद केलेल्या स.नं./ग.नं. मध्ये इतर हक्कामध्ये घेणेत आलेल्या फेरफार नोंदी चे प्रकार / उप प्रकार अयोग्य निवडले असल्याचे दिसून आलेने ते योग्य प्रकार / उप प्रकार घेण्यासाठी आदेश झालेने दुरुस्ती करणेत आली आहे .\n";
        Deal_VI += "\n ";
        foreach (DataRow dr in ((DataTable)Session["_dt"]).Rows)
        {
            if (Convert.ToString(dr["old_orsubname"]) == "")
            {
                if (Convert.ToString(dr["new_orsubname"]) == "")
                {
                    Deal_VI += "स.नं/ग.नं :- " + Convert.ToString(dr["pins"]) + " फेरफार क्रमांक  " + Convert.ToString(dr["mut_no"]) + ",  सध्याचा प्रकार-उपप्रकार : - " + Convert.ToString(dr["old_orname"]) + "  बदलून कायम केलेला प्रकार-उपप्रकार : -   " + Convert.ToString(dr["new_orname"]) +  "   \n";
                }                                                                                                                                                                                                                    
                else                                                                                                                                                                                                                 
                {                                                                                                                                                                                                                    
                    Deal_VI += "स.नं/ग.नं :- " + Convert.ToString(dr["pins"]) + " फेरफार क्रमांक  " + Convert.ToString(dr["mut_no"]) + ",  सध्याचा प्रकार-उपप्रकार : - " + Convert.ToString(dr["old_orname"]) + "  बदलून कायम केलेला प्रकार-उपप्रकार : -   " + Convert.ToString(dr["new_orname"]) + "-" + Convert.ToString(dr["new_orsubname"]) + "   \n";
                }
            }
            else
            {
                if (Convert.ToString(dr["new_orsubname"]) == "")
                {

                    Deal_VI += " स.नं/ग.नं :- " + Convert.ToString(dr["pins"]) + "  फेरफार क्रमांक  " + Convert.ToString(dr["mut_no"]) + ",  सध्याचा प्रकार-उपप्रकार : -  " + Convert.ToString(dr["old_orname"]) + "-" + Convert.ToString(dr["old_orsubname"]) + "  बदलून कायम केलेला प्रकार-उपप्रकार : -  " + Convert.ToString(dr["new_orname"]) + "   \n";
                }                                                                                                                                                                                                                                                                     
                else                                                                                                                                                                                                                                                                  
                {                                                                                                                                                                                                                                                                     
                    Deal_VI += " स.नं/ग.नं :- " + Convert.ToString(dr["pins"]) + "  फेरफार क्रमांक  " + Convert.ToString(dr["mut_no"]) + ",  सध्याचा प्रकार-उपप्रकार : -  " + Convert.ToString(dr["old_orname"]) + "-" + Convert.ToString(dr["old_orsubname"]) + "  बदलून कायम केलेला प्रकार-उपप्रकार : -  " + Convert.ToString(dr["new_orname"]) + "-" + Convert.ToString(dr["new_orsubname"]) + "   \n";
                }
            }
        }
        Deal_VI += "\n  या प्रमाणे दुरुस्ती करणे बाबत चा आदेश पाहून दुरुस्तीची नोंद घेतली.  \n";
        Session["Deal_VI"] =vf_header+" \n "+ Deal_VI;
        return Deal_VI;

    }

}