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


public partial class pgBigMutNoChange : System.Web.UI.Page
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
        try
        {
            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करणे";



                string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

                if (Convert.ToBoolean(imaginary_mut_no_flag))
                {
                    Session["imaginary_mutno"] = "100000";
                }
                else
                {
                    Session["imaginary_mutno"] = "5000000";
                }

                if (Convert.ToString(Session["ccode"]) != string.Empty)
                {

                    bind();
                   
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया गाव निवडा.');</script>";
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
    
    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            CheckBox chkselect = (CheckBox)sender;
            if (chkselect.Checked == true)
            {
                btnSave.Enabled = true;

            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            btnSave.Enabled = true;
        }
    }
    protected void chkeffect_CheckedChanged(object sender, EventArgs e)
    {

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            btnSave.Enabled = false;
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_chklOwnerMutNo').style.display = 'block';", true);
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
                        //-----
                        try
                        {
                            if (Request.Form["confirm_value"] != "notOk")
                            {
                                for (int i = 0; i < gdvMutNo.Rows.Count; i++)
                                {
                                    TextBox txtRemark = (TextBox)gdvMutNo.Rows[i].FindControl("txtRemark");
                                    Label lblMutNo = (Label)gdvMutNo.Rows[i].FindControl("lblMutNo");
                                    
                                    int cnt = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_bigmutnochange", "count(*)", "ccode='" + (string)Session["ccode"] + "' and big_mut_no='" + Convert.ToString(lblMutNo.Text) + "'", "");
                                    if (cnt == 0)
                                    {
                                        obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tbl_bigmutnochange", " ccode, big_mut_no,mut_no_remark,declaration_remark,talathi_sevarthid", "'" + (string)Session["ccode"] + "','" + Convert.ToString(lblMutNo.Text) + "','" + Convert.ToString(txtRemark.Text) + "','" + lblDeclaration.Text.ToString() + "','" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    }
                                }
                                dbTransaction.Commit();
                                string popupScript1 = "<script language='javascript'>alert('माहिती साठवली.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                                gdvMutNo.Enabled = true;
                                gdvMutNo.DataSource = null;
                                gdvMutNo.DataBind();
                                Session["ds_bigmutno"] = null;
                                Session["ds"] = null;
                                btnDeclaration.Visible = false;
                                CheckBoxDeclaration.Checked = false;
                                CheckBoxDeclaration.Visible = false;
                                lblDeclaration.Visible = false;
                                bind();
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('कृपया  गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करण्यासाठी योग्य माहिती निवडुन साठवा करा.');</script>";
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
                            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            btnSave.Enabled = true;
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
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnbackOwnerMutNo_Click(object sender, EventArgs e)
    {

        try
        {
            Response.Redirect("sec155_pgCIR.aspx", false);
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            btnSave.Enabled = true;
        }

    }
    protected void txtMutNo_TextChanged(object sender, EventArgs e)
    {
       
    }
    protected void CheckBoxList1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btnAssignMutNo_Click(object sender, EventArgs e)
    {


        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {

                int select = 0;
                DataSet ds = new DataSet();
                DataSet ds_selectedMutno = new DataSet();
                ds = (DataSet)Session["ds_bigmutno"];
                ds_selectedMutno = ds.Clone();
                for (int i = 0; i < CheckBoxList1.Items.Count; i++)
                {
                    if (CheckBoxList1.Items[i].Selected == true)
                    {
                        select = 1;
                        foreach (DataRow dr in ds.Tables[0].Select("big_mut_no = '" + CheckBoxList1.Items[i].Text + "'"))
                        {
                            DataRow dr_new = ds_selectedMutno.Tables[0].NewRow();
                            dr_new = dr;
                            ds_selectedMutno.Tables[0].ImportRow(dr);
                        }
                        ds.AcceptChanges();

                    }
                }
                if (select == 1)
                {
                    btnAssignMutNo.Enabled = true;
                    gdvMutNo.DataSource = ds_selectedMutno.Tables[0].DefaultView;
                    gdvMutNo.DataBind();
                    PnlgdvMutNo.Visible = true;
                    Session["ds_bigmutno"] = ds_selectedMutno;
                    CheckBoxList1.Enabled = false;
                    btnDeclaration.Visible = true;
                    btnDeclaration.Enabled = true;
                    btnAssignMutNo.Enabled = false;
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक निवडणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;

                }
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करण्यासाठी सर्व फेरफार क्रमांक निवडुन ,फेरफार क्रमांक निवडुन झाले आहेत ह्या बटणावर क्लिक करावे.');</script>";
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
            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            btnSave.Enabled = true;
        }
    }
    protected void btnCurrentMutNo_Click(object sender, EventArgs e)
    {

    }
    protected void btnMutNOL1Back_Click(object sender, EventArgs e)
    {
        try
        {
            Cache[Page.Request.FilePath + "page_heading"] = "गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करणे";
            pnlCheckboxMutNoList.Visible = false;
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            btnSave.Enabled = true;
        }
    }
    protected void btnDeclaration_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
                for (int i = 0; i < gdvMutNo.Rows.Count; i++)
                {
                    TextBox txtRemark = (TextBox)gdvMutNo.Rows[i].FindControl("txtRemark");
                    if (txtRemark.Text.Trim() == string.Empty)
                    {
                        Label lblMutNo = (Label)gdvMutNo.Rows[i].FindControl("lblMutNo");
                        string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक " + lblMutNo.Text + "  साठी शेरा भरला नाही. निवडलेल्या प्रत्येक फेरफार क्रमांकासाठी शेरा भरणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }

                CheckBoxDeclaration.Visible = true;
                CheckBoxDeclaration.Enabled = true;
                lblDeclaration.Visible = true;
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करण्यासाठी सर्व फेरफार क्रमांक निवडुन घोषणा करावी.');</script>";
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
            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            btnSave.Enabled = true;
        }


    }
    protected void CheckBoxDeclaration_CheckedChanged(object sender, EventArgs e)
    {
        try
        {

            if (CheckBoxDeclaration.Checked == true)
            {
                btnDeclaration.Enabled = false;
                gdvMutNo.Enabled = false;
                btnSave.Enabled = true;
            }
            else
            {
                btnDeclaration.Enabled = true;
                gdvMutNo.Enabled = true;
                btnSave.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            btnSave.Enabled = true;
        }
    }

    protected void bind()
    {
        try
        {
           // DataSet ds = con.funReturnDataSet((string)Session["DataBaseName"], "select distinct * from ((select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt +1 as pending_mut_no_cnt ,'' as new_mut_no ,'' as remark,'' as mut_no,'' is_selected from  " + (string)Session["SchemaName"] + ".form7_khata t ," + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from  mhroramr_chi.tbl_bigmutnochange t  where t.ccode='" + Convert.ToString(Session["ccode"]) + "'   )  order by t.mut_no   )   union (select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt+1 as pending_mut_no_cnt,'' as new_mut_no ,'' as remark,'' as mut_no ,'' is_selected  from  " + (string)Session["SchemaName"] + ".form7_orights t , " + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from  mhroramr_chi.tbl_bigmutnochange t where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  )  order by t.mut_no  )     union (select  distinct t.mutation_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt+1  as pending_mut_no_cnt,'' as new_mut_no ,'' as remark,'' as mut_no ,'' is_selected from  " + (string)Session["SchemaName"] + ".form7_mut_no t , " + (string)Session["SchemaName"] + ".m_village_census  m where  t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from  mhroramr_chi.tbl_bigmutnochange t where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  )  order by  t.mutation_no   ) ) AS a order by a.big_mut_no");

            DataSet ds = con.funReturnDataSet((string)Session["DataBaseName"], "select distinct * from (  (select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt +1 as pending_mut_no_cnt ,'' as new_mut_no ,'' as remark,'' as mut_no,'' is_selected from  " + (string)Session["SchemaName"] + ".form7 t ," + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from   " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t  where t.ccode='" + Convert.ToString(Session["ccode"]) + "'   )  order by t.mut_no   )   union  (select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt +1 as pending_mut_no_cnt ,'' as new_mut_no ,'' as remark,'' as mut_no,'' is_selected from  " + (string)Session["SchemaName"] + ".form7_area t ," + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from  " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t  where t.ccode='" + Convert.ToString(Session["ccode"]) + "'   )  order by t.mut_no   )   union  (select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt +1 as pending_mut_no_cnt ,'' as new_mut_no ,'' as remark,'' as mut_no,'' is_selected from  " + (string)Session["SchemaName"] + ".form7_khata t ," + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from   " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t  where t.ccode='" + Convert.ToString(Session["ccode"]) + "'   )  order by t.mut_no   )   union (select distinct t.mut_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt+1 as pending_mut_no_cnt,'' as new_mut_no ,'' as remark,'' as mut_no ,'' is_selected  from  " + (string)Session["SchemaName"] + ".form7_orights t , " + (string)Session["SchemaName"] + ".m_village_census  m where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from   " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  )  order by t.mut_no  )     union (select  distinct t.mutation_no as big_mut_no,m.mut_no as current_mut_no, m.pending_mut_no_cnt+1  as pending_mut_no_cnt,'' as new_mut_no ,'' as remark,'' as mut_no ,'' is_selected from  " + (string)Session["SchemaName"] + ".form7_mut_no t , " + (string)Session["SchemaName"] + ".m_village_census  m where  t.ccode='" + Convert.ToString(Session["ccode"]) + "'  and  m.ccode=t.ccode  and t.mut_no > m.mut_no  and (t.mut_no) not in ( select big_mut_no from   " + (string)Session["SchemaName"] + ".tbl_bigmutnochange t where t.ccode='" + Convert.ToString(Session["ccode"]) + "'  )  order by  t.mutation_no   ) ) AS a order by a.big_mut_no");
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0].DefaultView.ToTable(true, "big_mut_no");
                CheckBoxList1.Items.Clear();
                for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    CheckBoxList1.Items.Add(dt.Rows[cnt][0].ToString());
                lblOnlineMutNoL1.Text = Convert.ToString(ds.Tables[0].Rows[0]["pending_mut_no_cnt"]);
                lblCurrentMutNoL1.Text = Convert.ToString(ds.Tables[0].Rows[0]["current_mut_no"]);
                Session["ds_bigmutno"] = ds;
                Session["dt_bigmutno"] = dt;
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_ChkMutNo').style.display = 'block';", true);
                pnlCheckbox.Visible = true;
                pnlCheckboxMutNoList.Visible = true;
                btnAssignMutNo.Enabled = true;
                CheckBoxList1.Enabled = true;
                CheckBoxDeclaration.Checked = false;
            }
            else
            {
                CheckBoxList1.Items.Clear();
                string popupScript = "<script language='javascript'>alert('गावातील चालू फेरफार क्रमांका पेक्षा मोठे असलेले फेरफार क्रमांक यांना मॅन्युअल दप्तरी (ऑफलाईन) फेरफार क्रमांक असे कायम करण्यासाठी माहिती उपलब्ध नाही याची नोंद घ्यावी.');</script>";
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
            string popupScript = "<script language='javascript'>alert('"+ex+"');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            btnSave.Enabled = true;
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        CheckBoxList1.Items.Clear();
        gdvMutNo.Enabled = true;
        gdvMutNo.DataSource = null;
        gdvMutNo.DataBind();
        Session["ds_bigmutno"] = null;
        Session["ds"] = null;
        btnDeclaration.Visible = false;
        CheckBoxDeclaration.Checked = false;
        CheckBoxDeclaration.Visible = false;
        lblDeclaration.Visible = false;
        bind();
    }
    protected void btnReport_Click(object sender, EventArgs e)
    {
        Response.Redirect("repo_higherMutNo.aspx", false);
    }
    protected void btnReportconfirmedMut_Click(object sender, EventArgs e)
    {
        Response.Redirect("repo_ConfirmedHigherMutNo.aspx", false);
    }
}