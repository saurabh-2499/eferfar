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
            Cache[Page.Request.FilePath + "page_heading"] = "भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे";

            string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                Session["imaginary_mutno"] = "100000";
            }
            else
            {
                Session["imaginary_mutno"] = "5000000";
            }
             Session["tenure_code"] = 2;
             Session["tenure_name"] = "भोगवटादार वर्ग -2";
             dd1ctype.Visible = false;
             lbl1ctype.Visible = false;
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
                int j = 0;
                if (pageindex == 1)
                {
                    i = 0;
                    j = pagesize - 1;
                }
                else
                {
                    i = (pageindex - 1) * 20;
                    j = (pagesize * pageindex) - 1;
                }

                for (int k = i; k <= j; k++)
                {

                    if (k < ds_survey.Tables[0].Rows.Count)
                    {


                        if (Convert.ToString(ds_survey.Tables[0].Rows[k]["is_khata_selected"]).Trim() != string.Empty)
                        {
                            // CheckBox CheckBox1 = (CheckBox)dgvKhataCorrectionApproval.Rows[(i % 10)].FindControl("chkSelect");

                            CheckBox CheckBox1 = (CheckBox)gdvSurvey.Rows[(k % 20)].FindControl("CheckBox1");
                            if (CheckBox1 != null)
                            {
                                if (Convert.ToString(ds_survey.Tables[0].Rows[k]["is_khata_selected"]) == "Y")
                                    CheckBox1.Checked = true;
                                else
                                    CheckBox1.Checked = false;
                            }
                        }
                    }
                }


                //int i = 0;
                //foreach (DataRow dr in ds_survey.Tables[0].Rows)
                //{
                //    if ((pageindex == 1 && i < pagesize) || (i > pagesize * (pageindex - 1) && i <= (pageindex) * pagesize))
                //    {
                //        if (Convert.ToString(dr["is_khata_selected"]).Trim() != string.Empty)
                //        {
                //            CheckBox CheckBox1 = (CheckBox)gdvSurvey.Rows[(i % 20)].FindControl("CheckBox1");
                //            //Label is_khata_selected = (Label)dgvVillageSelection.Rows[i].FindControl("is_khata_selected");
                //            if (Convert.ToString(dr["is_khata_selected"]) == "Y")
                //                CheckBox1.Checked = true;
                //            else
                //                CheckBox1.Checked = false;
                //        }
                //    }
                //    i++;
                //}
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
    
   

   
    protected void btn1CSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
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
                    else if (CheckBox1.Checked == false)
                    {
                        DataRow[] dr = ((DataSet)Session["ds"]).Tables[0].Select("pins='" + Convert.ToString(lblSurvey_no.Text) + "'");
                        foreach (DataRow drnew in dr)
                        {
                            drnew["is_khata_selected"] = "";
                        }
                    }
                  
                    ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
                }

                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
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

                                string save = string.Empty;
                                foreach (DataRow dr in ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y'"))
                                {
                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_type,mut_name,time", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "',124,'भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे',now()", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_form1c_change", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,survey,new_tenure_code,new_tenure_sub_code,form1c_code,code_no,discription,tenure_sub_name,new_tenure_name,new_tenure_sub_name,section,talathi_sevarthid", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "' ,'" + Convert.ToString(dr["pin1"]) + "' ,'" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(dr["pins"]) + "',2, '" + Convert.ToInt32(dr["form1c_code"]) + "','" + Convert.ToInt32(dr["form1c_code"]) + "','" + Convert.ToInt32(dr["form1c_code"]) + "', '" + Convert.ToString(dr["discription"]) + "','" + Convert.ToString(dr["tenure_sub_name"]) + "' , '" + Convert.ToString(dr["tenure_name"]) + "' , '" + Convert.ToString(dr["discription"]) + "' , 1 , '" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    save = "Yes";
                                }

                                if(save != string.Empty)
                                {
                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    transaction.Commit();
                                    btn1CSave.Enabled = false;
                                    gdvSurvey.DataSource = null;
                                    gdvSurvey.DataBind();
                                    btnCan.Enabled = false;
                                    save = string.Empty;
                                  //  rdbForm1C.ClearSelection();
                                    bind();
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                }


                                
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
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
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
    protected void btnCancel_Click(object sender, EventArgs e)
    {

    }
    protected void btnback_Click(object sender, EventArgs e)
    {
       
      
    }

    protected void btnCan_Click(object sender, EventArgs e)
    {
        btn1CSave.Enabled = false;
        btn1CClassificationSave.Enabled = false;
        btnCan.Enabled = false;
        gdvSurvey.DataSource = null;
        gdvSurvey.DataBind();
        rdbForm1C.ClearSelection();
        dd1ctype.Enabled = false;
        dd1ctype.Visible = false;
        lbl1ctype.Visible = false;
    }

    protected void bind()
    {
        string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";

       // DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,tenure_code, tenure_sub_code, tenure_sub_code1,'' as new_tenure_code,'' as new_tenure_sub_code, '' as new_tenure_sub_code1 ,'भोगवटादार वर्ग -१'  as old_tenure_name,case when tenure_sub_code = 1 then 'आदिवाशी खातेदार ची वर्ग १ ची जमीन' else 'मुंबई कुळवहिवाट व शेतजमीन अधिनियम १९४८ चे कलम ६३अ -१ च्या तरतुदीप्रमाणे खरेदी केलेल्या जमिनी' end as old_sub_tenure_name ,'' as is_khata_selected," + pincase, " ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code = 1 and tenure_sub_code != 0 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_subtenurechange where ccode='" + Convert.ToString(Session["ccode"]) + "'  )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        //// commented on 10032022 to remove default selection 
        ////DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form1c  c," + (string)Session["SchemaName"] + ".m_tenure_restriction m", "distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,discription,tenure_sub_name,form1c_code,'भोगवटादार वर्ग - 2' as tenure_name  ,'Y' as is_khata_selected," + pincase, " ccode='" + Convert.ToString(Session["ccode"]) + "' and c.form1c_code =m.code_no and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7 where ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code=2 and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_form1c_change where ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code=2  )  )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form1c  c," + (string)Session["SchemaName"] + ".m_tenure_restriction m", "distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,discription,tenure_sub_name,form1c_code,'भोगवटादार वर्ग - 2' as tenure_name  ,'' as is_khata_selected," + pincase, " ccode='" + Convert.ToString(Session["ccode"]) + "' and c.form1c_code =m.code_no and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7 where ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code=2 and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_form1c_change where ccode='" + Convert.ToString(Session["ccode"]) + "' and tenure_code=2  )  )", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        if (ds_survey != null && ds_survey.Tables[0].Rows.Count > 0)
        {
            this.BindGrid(ds_survey, gdvSurvey, 0);
            Session["ds"] = ds_survey;
            btnCan.Enabled = true;
            btn1CSave.Enabled = true;
            btn1CClassificationSave.Enabled = false;
            btnNiyantritSattaPrakar.Enabled = false;
            btnNiyantritSattaPrakar.Visible = false;
            
        }
        else
        {
            btn1CSave.Enabled = false;
            btn1CClassificationSave.Enabled = false;
            btnCan.Enabled = false;
            string popupScript = "<script language='javascript'>alert('भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण  कन्फर्म  करण्यासाठी माहिती उपलब्ध नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }



    protected void bind_1cClassification()
    {
        string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";


        DataSet ds_survey_classification = obj.funReturnDataSet((string)Session["DataBaseName"], "(select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,discription,tenure_sub_name,f.tenure_sub_code as  form1c_code ,'भोगवटादार वर्ग - 2' as tenure_name,'' as is_khata_selected," + pincase + " from  " + (string)Session["SchemaName"] + ".form7 f ," + (string)Session["SchemaName"] + ".m_tenure_restriction m  where ccode='" + Convert.ToString(Session["ccode"]) + "' and f.tenure_code=2 and m.tenure_code = f.tenure_code  and  m.code_no = f.tenure_sub_code and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in  (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form1c where ccode='" + Convert.ToString(Session["ccode"]) + "'    ) and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in  (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_form1c_change where ccode='" + Convert.ToString(Session["ccode"]) + "')   Order by form1c_code,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ) union (select distinct  ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,'' as discription,'' tenure_sub_name,f.tenure_sub_code as  form1c_code,'भोगवटादार वर्ग - 2' as tenure_name,'' as is_khata_selected," + pincase + " from  " + (string)Session["SchemaName"] + ".form7 f ," + (string)Session["SchemaName"] + ".m_tenure_restriction m where ccode='" + Convert.ToString(Session["ccode"]) + "' and f.tenure_code=2 and m.tenure_code = f.tenure_code and f.tenure_sub_code = m.code_no  and   (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in  (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form1c where ccode='" + Convert.ToString(Session["ccode"]) + "'    ) and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not in  (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_form1c_change where ccode='" + Convert.ToString(Session["ccode"]) + "')   Order by form1c_code,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 )  Order by form1c_code,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        if (ds_survey_classification != null && ds_survey_classification.Tables[0].Rows.Count > 0)
        {
            this.BindGrid(ds_survey_classification, gdvSurvey, 0);
            Session["ds"] = ds_survey_classification;
            btnCan.Enabled = true;
            btn1CSave.Enabled = false;
            btn1CClassificationSave.Enabled = true;
            //btnNiyantritSattaPrakar.Enabled = true;
            //btnNiyantritSattaPrakar.Visible = true;


            if (dd1ctype.Items.Count ==0)
            {
                con.funSetDropDownList((string)Session["DataBaseName"], ref dd1ctype, (string)Session["SchemaName"] + ".m_tenure_restriction", "code_no,discription", "code_no <> 0 and tenure_code<>1", "code_no");
            }
            dd1ctype.Enabled = true;
            dd1ctype.Visible = true;
            lbl1ctype.Visible = true;

        }
        else
        {

            dd1ctype.Enabled = false;
            dd1ctype.Visible = false;
            lbl1ctype.Visible = false;

            btn1CSave.Enabled = false;
            btn1CClassificationSave.Enabled = false;
            btnCan.Enabled = false;
            string popupScript = "<script language='javascript'>alert('भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करण्यासाठी माहिती उपलब्ध नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }


    protected void btn1CClassificationSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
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
                    ((DataSet)Session["ds"]).Tables[0].AcceptChanges();
                }

                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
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

                                string save = string.Empty;
                                foreach (DataRow dr in ((DataSet)Session["ds"]).Tables[0].Select("is_khata_selected='Y'"))
                                {
                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_type,mut_name,time", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "',124,'भोगवटादार वर्ग-२ च्या जमिनींचे नियंत्रित सत्ता प्रकार (१-क) साठीचे वर्गीकरण करणे',now()", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_form1c_change", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,survey,old_tenure_code,old_tenure_sub_code,new_tenure_code,new_tenure_sub_code, form1c_code,code_no,  discription,tenure_sub_name, old_tenure_sub_name,old_tenure_sub1_name,new_tenure_name,new_tenure_sub_name,section,talathi_sevarthid", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dr["pin"]) + "' ,'" + Convert.ToString(dr["pin1"]) + "' ,'" + Convert.ToString(dr["pin2"]) + "' ,'" + Convert.ToString(dr["pin3"]) + "' ,'" + Convert.ToString(dr["pin4"]) + "' ,'" + Convert.ToString(dr["pin5"]) + "' ,'" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(dr["pins"]) + "',2, '" + Convert.ToInt32(dr["form1c_code"]) + "', 2, '" + Convert.ToInt32(dd1ctype.SelectedItem.Value) + "','" + Convert.ToInt32(dd1ctype.SelectedItem.Value) + "','" + Convert.ToInt32(dd1ctype.SelectedItem.Value) + "', '" + Convert.ToString(dd1ctype.SelectedItem.Text) + "','" + Convert.ToString(Session["tenure_sub_name"]) + "' , '" + Convert.ToString(dr["tenure_name"]) + "' , '" + Convert.ToString(dr["discription"]) + "', '" + Convert.ToString(dr["tenure_name"]) + "' , '" + Convert.ToString(Session["tenure_sub_name"]) + "' , 2 , '" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    save = "Yes";
                                }

                                if (save != string.Empty)
                                {
                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    transaction.Commit();
                                    btn1CSave.Enabled = false;
                                    btn1CClassificationSave.Enabled = false;
                                    gdvSurvey.DataSource = null;
                                    gdvSurvey.DataBind();
                                    btnCan.Enabled = false;
                                    save = string.Empty;
                                    bind_1cClassification();
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                }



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
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('कृपया, योग्य सर्व्हे क्रमांक निवडुन साठवा करा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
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
    protected void rdbForm1C_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsPostBack)
            {

                string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";

                if (rdbForm1C.SelectedIndex == 0)
                {
                    dd1ctype.Enabled = false;
                    dd1ctype.Visible = false;
                    lbl1ctype.Visible = false;
                    bind();


                }
                else if (rdbForm1C.SelectedIndex == 1)
                {
                    dd1ctype.Enabled = true;
                    dd1ctype.Visible = true;
                    lbl1ctype.Visible = true;
                    bind_1cClassification();

                }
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


    protected void dd1ctype_SelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
          

                if (dd1ctype.SelectedIndex != 0)
                {
                    Session["tenure_sub_name"] = string.Empty;
                    Session["1c_type"] = dd1ctype.SelectedItem.Value.ToString();
                    Session["1c_name"] = dd1ctype.SelectedItem.Text.ToString();

                    string tenure_sub_name = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_restriction", "tenure_sub_name", "tenure_code=2 and code_no='" + Convert.ToString(dd1ctype.SelectedItem.Value) + "'", "");

                    Session["tenure_sub_name"] = tenure_sub_name;

                    dd1ctype.Visible = true;
                    dd1ctype.Enabled = true;
                    //  select tenure_sub_name from mhrormsd_and.m_tenure_restriction where tenure_code=2 and code_no=1
                }
                else
                {
                    string popupScript = "<script language='javascript'>alert('कृपया, योग्य नियंत्रीत सत्ता प्रकार निवडा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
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
    protected void btnNiyantritSattaPrakar_Click(object sender, EventArgs e)
    {
        try
        {
            con.funSetDropDownList((string)Session["DataBaseName"], ref dd1ctype, (string)Session["SchemaName"] + ".m_tenure_restriction", "code_no,discription", "code_no <> 0 and tenure_code<>1", "code_no");
            dd1ctype.Enabled = true;
            dd1ctype.Visible = true;
            lbl1ctype.Visible = true;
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
}