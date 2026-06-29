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

public partial class pgTenureChanges : System.Web.UI.Page
{
    clscommonfun con ;
    clsCommonFunction obj ;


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
        if (!Page.IsPostBack)
        {
            Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने उपभूधारणा बदलणे";

            string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                Session["imaginary_mutno"] = "100000";
            }
            else
            {
                Session["imaginary_mutno"] = "5000000";
            }
            DataTable dt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure", "distinct tenure_code , tenure_name", "tenure_code in (1,3,4)", "tenure_code");
            if (dt != null && dt.Rows.Count > 0)
            {
                drpOldTenure.DataSource = dt;
                drpOldTenure.DataValueField = dt.Columns[0].ToString();
                drpOldTenure.DataTextField = dt.Columns[1].ToString();
                drpOldTenure.DataBind();
                drpOldTenure.Items.Insert(0, "---निवडा---");
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('आदेशाने उपभूधारणा बदलण्यासाठी माहिती उपलब्ध नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
    }
    protected void gdvSurvey_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void gdvSurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            foreach (GridViewRow gvr in gdvSurvey.Rows)
            {
                CheckBox CheckBox1 = (CheckBox)gvr.FindControl("CheckBox1");
                Label lblSurvey_no = (Label)gvr.FindControl("lblSurvey_no");
                if (CheckBox1.Checked == true)
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "Y";
                    }

                }
                else
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "";
                    }
                }
                ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
            }

            gdvSurvey.PageIndex = e.NewPageIndex;
            //dgvVillageSelection.DataSource = ((DataSet)Session["ds"]).Tables[0];
            // dgvVillageSelection.DataBind();
            this.BindGrid(((DataSet)Session["ds"]), gdvSurvey, e.NewPageIndex);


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
    protected void drpOldTenure_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpOldTenure.SelectedIndex != 0)
        {
            Session["tenure_code"] = drpOldTenure.SelectedItem.Value;
            Session["tenure_name"] = drpOldTenure.SelectedItem.Text;

            string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";


           // DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,tenure_code, tenure_sub_code, tenure_sub_code1,'' as new_tenure_code,'' as new_tenure_sub_code, '' as new_tenure_sub_code1,'' as is_khata_selected," + pincase, " ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code =" + drpOldTenure.SelectedItem.Value + " and  tenure_sub_code= 0  and tenure_sub_code1=0  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_tenurechange_order where ccode='" + Convert.ToString(Session["ccode"]) + "' )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

            DataSet ds_survey = new DataSet();
            if (Convert.ToString(drpOldTenure.SelectedItem.Value) == "1")
            {
                ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7 f, " + (string)Session["SchemaName"] + ".m_tenure m," + (string)Session["SchemaName"] + ".m_tenure_sub s, " + (string)Session["SchemaName"] + ".m_tenure_sub1 s1 ", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,f.tenure_code, f.tenure_sub_code, f.tenure_sub_code1, tenure_name,tenure_sub_name,tenure_sub_name1,'' as new_tenure_code,'' as new_tenure_sub_code, '' as new_tenure_sub_code1,'' as is_khata_selected," + pincase, " ccode='" + Convert.ToString(Session["ccode"]) + "' and f.tenure_code =" + drpOldTenure.SelectedItem.Value + "  and m.tenure_code=f.tenure_code and m.tenure_code=s.tenure_code and f.tenure_sub_code=s.tenure_sub_code  and m.tenure_code=s1.tenure_code  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order where ccode='" + Convert.ToString(Session["ccode"]) + "' )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            }
            else if (Convert.ToString(drpOldTenure.SelectedItem.Value) == "2")
            {
                ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7 f, " + (string)Session["SchemaName"] + ".m_tenure_restriction  m", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,f.tenure_code, f.tenure_sub_code, f.tenure_sub_code1,'भोगवटादार वर्ग - 2' as tenure_name, discription as tenure_sub_name,'' as tenure_sub_name1,'' as new_tenure_code,'' as new_tenure_sub_code, '' as new_tenure_sub_code1,'' as is_khata_selected," + pincase, " ccode='" + Convert.ToString(Session["ccode"]) + "' and f.tenure_code =" + drpOldTenure.SelectedItem.Value + "  and m.tenure_code=f.tenure_code and m.code_no=f.tenure_sub_code  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order where ccode='" + Convert.ToString(Session["ccode"]) + "' )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            }
            else if (Convert.ToString(drpOldTenure.SelectedItem.Value) =="3")
            {
                ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7 f, " + (string)Session["SchemaName"] + ".m_tenure m," + (string)Session["SchemaName"] + ".m_tenure_sub sm ," + (string)Session["SchemaName"] + ".m_tenure_sub1 sm1", "distinct  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7,pin8,f.tenure_code,f.tenure_sub_code,f.tenure_sub_code1 ,m.tenure_name ,sm.tenure_sub_name,sm1.tenure_sub_name1,'' as new_tenure_code,'' as new_tenure_sub_code, '' as new_tenure_sub_code1,'' as is_khata_selected," + pincase, " f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.tenure_code =" + drpOldTenure.SelectedItem.Value + "  and m.tenure_code = f.tenure_code  and sm.tenure_code = f.tenure_code and sm1.tenure_code=f.tenure_code  and f.tenure_sub_code =sm.tenure_sub_code and  f.tenure_sub_code1 = sm1.tenure_sub_code1  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order where ccode='" + Convert.ToString(Session["ccode"]) + "' )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            }
            else if (Convert.ToString(drpOldTenure.SelectedItem.Value) == "4")
            {
                ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7 f, " + (string)Session["SchemaName"] + ".m_tenure m ", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7,pin8,f.tenure_code,f.tenure_sub_code,f.tenure_sub_code1 ,m.tenure_name ,'' as  tenure_sub_name, '' as tenure_sub_name1,'' as new_tenure_code,'' as new_tenure_sub_code, '' as new_tenure_sub_code1,  ''  is_khata_selected ," + pincase, " f.ccode='" + Convert.ToString(Session["ccode"]) + "' and f.tenure_code =" + drpOldTenure.SelectedItem.Value + "  and  m.tenure_code =f.tenure_code  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_tenuresubtenurechange_order where ccode='" + Convert.ToString(Session["ccode"]) + "' )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            }
            if (ds_survey != null && ds_survey.Tables.Count>0 && ds_survey.Tables[0].Rows.Count > 0)
            {
                this.BindGrid(ds_survey, gdvSurvey, 0);
                Session["ds"] = ds_survey;
                drpOldTenure.Enabled = false;
                btnNewTenure.Enabled = true;
                btnCan.Enabled = true;
            }
            else
            {
                btnNewTenure.Enabled = false;
                btnCan.Enabled = false;
                drpOldTenure.Enabled = true;
                drpOldTenure.SelectedIndex = 0;
                string popupScript = "<script language='javascript'>alert('निवडलेल्या भूधारणा प्रकारासाठी माहिती उपलब्ध नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }




        }
        else
        {
            string popupScript = "<script language='javascript'>alert('भूधारणा प्रकार निवडा');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }


    }

    private void BindGrid(DataSet ds_survey, GridView gdvSurvey, int pageindex)
    {
        try
        {
            if (ds_survey.Tables[0].Rows.Count > 0)
            {
                int pagesize = gdvSurvey.PageSize;
                pageindex = pageindex + 1;
                gdvSurvey.DataSource = ds_survey.Tables[0];
                gdvSurvey.DataBind();
                int i = 0;
                foreach (DataRow dr in ds_survey.Tables[0].Rows)
                {
                    if ((pageindex == 1 && i < pagesize) || (i > pagesize * (pageindex - 1) && i <= (pageindex) * pagesize))
                    {
                        if (Convert.ToString(dr["is_khata_selected"]).Trim() != string.Empty)
                        {
                            CheckBox CheckBox1 = (CheckBox)gdvSurvey.Rows[(i % 20)].FindControl("CheckBox1");
                            //Label is_khata_selected = (Label)dgvVillageSelection.Rows[i].FindControl("is_khata_selected");
                            if (Convert.ToString(dr["is_khata_selected"]) == "Y")
                                CheckBox1.Checked = true;
                            else
                                CheckBox1.Checked = false;
                        }
                    }
                    i++;
                }
                gdvSurvey.Visible = true;
                //Session["ds"] = ds;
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
    protected void ddltenure1_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        
        
        if (ddltenure1.SelectedIndex != 0)
        {
            int tenure = Convert.ToInt32(ddltenure1.SelectedItem.Value);
            bind_drop12(tenure);
           // ddltenure12.Enabled = true;
        }
        else
        {

        }
    }
    protected void ddltenure12_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddltenure12.SelectedIndex != 0)
        {
            int tenure = Convert.ToInt32(ddltenure1.SelectedItem.Value);
            int tenure1 = Convert.ToInt32(ddltenure12.SelectedItem.Value);
            bind_drop13(tenure, tenure1);

            //ddltenure13.Enabled = true;
        }
        else
        {

        }

    }
    protected void ddltenure13_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btnNewTenure_Click(object sender, EventArgs e)
    {
        btnTenureSave.Enabled = true;
        ddltenure1.Enabled = true;

        btnNewTenure.Enabled = false;
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('div_bhudharna').style.display = 'block';", true);
        Panel2.Visible = true;
        bind_drop1();

        if (ddltenure1.SelectedIndex != 0)
        {
            int tenure = Convert.ToInt32(ddltenure1.SelectedItem.Value);
            bind_drop12(tenure);

            ddltenure1.Enabled = true;
            // ddltenure12.Enabled = true;
        }
    }


    public void bind_drop1()
    {
        ddltenure1.Items.Clear();
        ddltenure13.Items.Clear();
        ddltenure12.Items.Clear();
        //obj.funSetDropDownList((string)Session["DataBaseName"],  ref ddltenure1, (string)Session["SchemaName"] + ".m_tenure", "tenure_code,tenure_name", "tenure_code in (1,2,3,4)", "");
        obj.funSetDropDownList((string)Session["DataBaseName"], ref ddltenure1, (string)Session["SchemaName"] + ".m_tenure", "tenure_code,tenure_name", "tenure_code =" + drpOldTenure.SelectedItem.Value + "", "");
        ddltenure1.SelectedIndex = 1;
    }

    public void bind_drop12(Int32 intVal1)
    {
        ddltenure12.Items.Clear();
        ddltenure13.Items.Clear();


        DataTable dttenure_sub = new DataTable();
        if (ddltenure1.SelectedItem.Value == "2")
        {
            dttenure_sub = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_restriction", "code_no,discription", "tenure_code = 2 and code_no <> 0", "");
        }
        else
        {
             dttenure_sub = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_sub", "tenure_sub_code,tenure_sub_name", "tenure_code=" + intVal1 + " and tenure_sub_code >0", "");
        }
        if (dttenure_sub != null && dttenure_sub.Rows.Count > 0)
        {
            ddltenure12.DataSource = dttenure_sub;
            ddltenure12.DataValueField =dttenure_sub.Columns[0].ToString();
            ddltenure12.DataTextField = dttenure_sub.Columns[1].ToString();
            ddltenure12.DataBind();
            ddltenure12.Items.Insert(0, "---निवडा---");
            ddltenure12.Enabled = true;
            Session["tenure2"] = dttenure_sub.Rows.Count;
        }
        else
        {
            ddltenure12.Enabled = false;
        }
       // obj.funSetDropDownList((string)Session["DataBaseName"], ref ddltenure12, (string)Session["SchemaName"] + ".m_tenure_sub", "tenure_sub_code,tenure_sub_name", "tenure_code=" + intVal1 + " and tenure_sub_code >0", "");
    }

    public void bind_drop13(Int32 intVal1, Int32 intVal2)
    {
        ddltenure13.Items.Clear();
        DataTable dttenure_sub1 = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_sub1", "tenure_sub_code1,tenure_sub_name1", "tenure_code=" + intVal1 + " and tenure_sub_code =" + intVal2 + " and tenure_sub_code1>0", "");
        if (dttenure_sub1 != null && dttenure_sub1.Rows.Count > 0)
        {
            ddltenure13.DataSource = dttenure_sub1;
            ddltenure13.DataValueField = dttenure_sub1.Columns[0].ToString();
            ddltenure13.DataTextField = dttenure_sub1.Columns[1].ToString();
            ddltenure13.DataBind();
            ddltenure13.Items.Insert(0, "---निवडा---");
            ddltenure13.Enabled = true;
            Session["tenure3"] = dttenure_sub1.Rows.Count;
        }
        else
        {
            ddltenure13.Enabled = false;
        }
      //  obj.funSetDropDownList((string)Session["DataBaseName"], ref ddltenure13, (string)Session["SchemaName"] + ".m_tenure_sub1", "tenure_sub_code1,tenure_sub_name1", "tenure_code=" + intVal1 + " and tenure_sub_code =" + intVal2 + " and tenure_sub_code1>0", "");
    }
    protected void btnTenureSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddltenure1.SelectedIndex == 0)
            {
                string popupScript = "<script language='javascript'>alert('भूधारणा प्रकार निवडा');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            if ((ddltenure12.Items.Count > 1 && ddltenure12.SelectedIndex == 0 && ddltenure1.SelectedValue != "1"))
            {
                string popupScript = "<script language='javascript'>alert('उप भूधारणा प्रकार निवडा');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            if ((ddltenure13.Items.Count > 1 && ddltenure13.SelectedIndex == 0))
            {
                string popupScript = "<script language='javascript'>alert('उप-उपभूधारणा प्रकार निवडा');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            
            //if(Convert.ToInt32(Session["tenure2"]) > 0 && ddltenure12.SelectedIndex==0)
            //{

            //    if(ddltenure1.SelectedItem.Value.ToString()!= "1")
            //    {
            //        string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
            //        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            //    }
            //}
            
            
           
            DataRow[] _dr = ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y'");
            foreach (GridViewRow gvr in gdvSurvey.Rows)
            {
                CheckBox CheckBox1 = (CheckBox)gvr.FindControl("CheckBox1");
                Label lblSurvey_no = (Label)gvr.FindControl("lblSurvey_no");
                if (CheckBox1.Checked == true)
                {
                    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                    foreach (DataRow drnew in dr)
                    {
                        drnew["is_khata_selected"] = "Y";
                    }
                }
                //else
                //{
                //    DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                //    foreach (DataRow drnew in dr)
                //    {
                //        drnew["is_khata_selected"] = "";
                //    }
                //}
                ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
            }


            

           
            //DataRow[] __dr = ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y'");
            //foreach (DataRow drnew in __dr)
            //{
            //    khata_nos = khata_nos + drnew["khata_no"] + ",";

            //}
            //if (__dr.Length > 0)
            //{
            //    khata_nos = khata_nos.TrimEnd(',');
                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
                using (DbConnection connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (DbTransaction transaction = connection.BeginTransaction())
                    {
                        DbCommand dbCmd;
                        using (dbCmd = connection.CreateCommand())
                        {
                            try
                            {
                                //  objcomedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_nameaddinkhata", "ccode='" + Convert.ToString(Session["ccode"]) + "'", ref dbCmd);
                                //Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"])
                                // objcomedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".revert_d3status", "ccode, tahsildar_sevarthid, remark, d3revert_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(Session["UserName"]) + "','" + txtRemark.Text.ToString() + "',now()", ref dbCmd);
                                //objcomedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_nameaddinkhata", "ccode, tahsildar_sevarthid, remark,  khata_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "select  distinct ccode, '" + Convert.ToString(Session["UserName"]) + "' as tahsildar_sevarthid,'" + txtRemark.Text.ToString() + "' as remark, khata_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode ='" + Convert.ToString(Session["ccode"]) + "' and khata_no ::int in (" + khata_nos + ")", ref dbCmd);
                               // objcomedit.funPopulateValue(Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_nameaddinkhata", "ccode, talathi_sevarthid, talathi_remark,  khata_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "distinct ccode, '" + Convert.ToString(Session["UserName"]) + "' as talathi_sevarthid,'" + txtRemark.Text.ToString() + "' as remark, khata_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and khata_no ::int in (" + khata_nos + ")", Convert.ToString(Session["SchemaName"]) + ".form7_khata", ref dbCmd);


                                int newtenurecode = 0; int newtenurecodesub = 0; int newtenurecodesub1 = 0;
                                string newtenurename = string.Empty; string newtenurenamesub = string.Empty; string newtenurenamesub1 = string.Empty;
                                if (ddltenure1.SelectedIndex > 0)
                                {
                                    newtenurecode = Convert.ToInt32(ddltenure1.SelectedItem.Value);
                                    newtenurename = Convert.ToString(ddltenure1.SelectedItem.Text);
                                }
                                if (ddltenure12.SelectedIndex > 0)
                                {
                                    newtenurecodesub = Convert.ToInt32(ddltenure12.SelectedItem.Value);
                                    newtenurenamesub = Convert.ToString(ddltenure12.SelectedItem.Text);
                                }
                                if (ddltenure13.SelectedIndex > 0)
                                {
                                    newtenurecodesub1 = Convert.ToInt32(ddltenure13.SelectedItem.Value);
                                    newtenurenamesub1 = Convert.ToString(ddltenure13.SelectedItem.Text);
                                }

                                string oldtenurename = string.Empty; string oldtenurenamesub = string.Empty; string oldtenurenamesub1 = string.Empty;

                                foreach (DataRow dr in ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y'"))
                                {


                                     oldtenurename = string.Empty;  oldtenurenamesub = string.Empty;  oldtenurenamesub1 = string.Empty;


                                    oldtenurename = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure", " distinct tenure_name", "tenure_code='" + Convert.ToInt32(drpOldTenure.SelectedItem.Value) + "' ", "");

                                    if (Convert.ToInt32(drpOldTenure.SelectedItem.Value) == 2)
                                    {
                                        oldtenurenamesub = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_restriction", " distinct discription", "tenure_code='" + Convert.ToInt32(drpOldTenure.SelectedItem.Value) + "'  and code_no='" + Convert.ToInt32(dr["tenure_sub_code"]) + "'", "");
                                    }
                                    else
                                    {
                                        oldtenurenamesub = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_sub", " distinct tenure_sub_name", "tenure_code='" + Convert.ToInt32(drpOldTenure.SelectedItem.Value) + "'  and tenure_sub_code='" + Convert.ToInt32(dr["tenure_sub_code"]) + "'", "");
                                        oldtenurenamesub1 = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_sub1", " distinct tenure_sub_name1", "tenure_code='" + Convert.ToInt32(drpOldTenure.SelectedItem.Value) + "' and tenure_sub_code='" + Convert.ToInt32(dr["tenure_sub_code"]) + "' and tenure_sub_code1='" + Convert.ToInt32(dr["tenure_sub_code1"]) + "' ", "");

                                    }

                                  
                                    

                               

                                   
                                    ////if (Convert.ToInt32(ddltenure1.SelectedItem.Value) == 2)
                                    ////{
                                    ////    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_tenurechange_order", " ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,new_tenure_code, new_tenure_sub_code,new_tenure_sub_code1,old_tenure_name,old_tenure_sub_name,old_tenure_sub1_name,new_tenure_name, new_tenure_sub_name, new_tenure_sub1_name,form1c_code,year", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "' ,'" + Convert.ToString(dr["pin1"]) + "' ,'" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToInt32(drpOldTenure.SelectedItem.Value) + "','" + Convert.ToInt32(dr["tenure_sub_code"]) + "','" + Convert.ToInt32(dr["tenure_sub_code1"]) + "' , '" + newtenurecode + "', '" + newtenurecodesub + "','" + newtenurecodesub1 + "','" + Convert.ToString(drpOldTenure.SelectedItem.Text) + "','" + oldtenurenamesub + "','" + oldtenurenamesub1 + "', '" + newtenurename + "','" + newtenurenamesub + "','" + newtenurenamesub1 + "', '" + newtenurecode + "','" + System.DateTime.Today.Year + "' ", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    ////   //// obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_type,mut_name,time", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "' ,'" + Convert.ToString(dr["pin1"]) + "' ,'" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "',109,'कलम १५५ च्या आदेशाने चुकीची भूधारणा दुरुस्त करणे',now() ", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    ////}
                                    ////else
                                    //{
                                        obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_tenuresubtenurechange_order", " ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,old_tenure_code,old_tenure_sub_code,old_tenure_sub_code1,new_tenure_code,new_tenure_sub_code,new_tenure_sub_code1,old_tenure_name,old_tenure_sub_name,old_tenure_sub1_name,new_tenure_name,new_tenure_sub_name,new_tenure_sub1_name", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "' ,'" + Convert.ToString(dr["pin1"]) + "' ,'" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToInt32(drpOldTenure.SelectedItem.Value) + "','" + Convert.ToInt32(dr["tenure_sub_code"]) + "','" + Convert.ToInt32(dr["tenure_sub_code1"]) + "', '" + newtenurecode + "', '" + newtenurecodesub + "','" + newtenurecodesub1 + "','" + Convert.ToString(drpOldTenure.SelectedItem.Text) + "','" + oldtenurenamesub + "','" + oldtenurenamesub1 + "','" + newtenurename + "','" + newtenurenamesub + "','" + newtenurenamesub1 + "' ", Convert.ToString(Session["UserName"]), ref dbCmd);
                                        obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_type,mut_name,time", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "' ,'" + Convert.ToString(dr["pin1"]) + "' ,'" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "',131,'कलम १५५ च्या आदेशाने चुकीची उपभूधारणा दुरुस्त करणे',now() ", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    ////}

                                  

                                }
                                transaction.Commit();
                                btnTenureSave.Enabled = false;
                                drpOldTenure.Enabled = true;
                                drpOldTenure.SelectedIndex = 0;
                                gdvSurvey.DataSource = null;
                                gdvSurvey.DataBind();
                                btnNewTenure.Enabled = false;
                                Panel2.Visible = false;
                                btnNewTenure.Enabled = false;
                                btnCan.Enabled = false;
                                ddltenure1.Enabled = false;
                                ddltenure12.Enabled = false;
                                ddltenure13.Enabled = false;
                                ddltenure1.Items.Clear();
                                ddltenure12.Items.Clear();
                                ddltenure13.Items.Clear();

                                //ddltenure1.SelectedIndex = 0;
                                //ddltenure12.SelectedIndex = 0;
                                //ddltenure13.SelectedIndex = 0;
                                
                               

                               
                                string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                ExceptionHandling excpt = new ExceptionHandling();
                                if (Session["LoginID"] != null)
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                                else
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                        }

                    }
                }
            //}
            //else
            //{
            //    string popupScript = "<script language='javascript'>alert(' खाता क्रमांक निवडा.');</script>";
            //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            //}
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
    protected void btnCancel_Click(object sender, EventArgs e)
    {

    }
    protected void btnback_Click(object sender, EventArgs e)
    {
        Panel2.Visible = false;
        btnNewTenure.Enabled = true;
        ddltenure1.Enabled = false;
        ddltenure12.Enabled = false;
        ddltenure13.Enabled = false;
        ddltenure1.Items.Clear();
        ddltenure12.Items.Clear();
        ddltenure13.Items.Clear();
    }

    protected void btnCan_Click(object sender, EventArgs e)
    {
        btnCan.Enabled = false;
        gdvSurvey.DataSource = null;
        gdvSurvey.DataBind();
        btnNewTenure.Enabled = false;
        drpOldTenure.SelectedIndex = 0;
        drpOldTenure.Enabled=true;
    }
}