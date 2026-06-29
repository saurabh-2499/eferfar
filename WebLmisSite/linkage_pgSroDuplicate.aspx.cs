using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Text;
using System.IO;
using System.Data;
using System.Data.Common;
using Npgsql;

public partial class pgSroDuplicate : System.Web.UI.Page
{
    #region [--Global Variables--]
    clsCommonFunctions objCommonFun ;
    clsCommonFunction obj ;
    clscommonfunedit objclscommonfunedit;
    DataSet ds = new DataSet();
    #endregion

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         objCommonFun = new clsCommonFunctions((clsUser)Session["User"]);
         obj = new clsCommonFunction((clsUser)Session["User"]);
         objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    #region [-- Page_Load Method--]
    protected void Page_Load(object sender, EventArgs e)
    {
      

        if (!IsPostBack)
        {
            try { 
            string dbname = Session["DataBaseName"].ToString();
            string schema = Convert.ToString(Session["SchemaName"]);
            string villagename = Convert.ToString(Session["villagename"]);
            string ccode = Convert.ToString(Session["ccode"]);
            Cache[Page.Request.FilePath+"page_heading"] = "ग्राम महसूल अधिकारी स्तरावर  परत घेतले गेलेल्या SRO  दस्तांची नोंद  कमी करणे.";

            clear();
            }
            catch (Exception ex)
            {
                ExceptionHandling excpt = new ExceptionHandling();  string error="";
                if (Session["UserName"] != null)
                     error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                else
                     error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                string popupScript = "<script language='javascript'>alert('" + error + "');</script>";


                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }

        }

    }
    #endregion
    #region [-- User Defined Method--]
    public void bindData(string ccode)
    {
        try
        {


            ds = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b", "a.ref_no2,b.documentnumber,b.docyear,b.entrydate::date,a.mut_no,a.mut_date::date,a.ccode,a.table_name", "a.ref_no2=b.documentnumber::text and   a.table_name<>'SRO'   and a.ccode=b.censuscode and a.ccode ='" + ccode + "' group  by   a.ref_no2,b.documentnumber,b.docyear,b.entrydate,a.mut_no,a.mut_date,a.ccode,a.table_name", "b.documentnumber");

            DataTable dt = new DataTable();
            dt.Columns.Add("documentnumber");
            dt.Columns.Add("docyear");
            dt.Columns.Add("entrydate");
            dt.Columns.Add("mut_no");
            dt.Columns.Add("mut_date");
            dt.Columns.Add("table_name");

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].DefaultView.ToTable(true, "documentnumber").Rows)
                {

                    foreach (DataRow r in ds.Tables[0].Select("documentnumber=" + dr["documentnumber"] + ""))
                    {
                        DataRow d = dt.NewRow();
                        d["documentnumber"] = r["documentnumber"];
                        d["docyear"] = r["docyear"];
                        d["entrydate"] = r["entrydate"];
                        dt.Rows.Add(d);
                        dt.AcceptChanges();
                        break;
                    }
                }
            }
            if (dt != null && dt.Rows.Count > 0)
            {
                gdvSurveySearch.Visible = true;
                gdvSurveySearch.DataSource = dt;
                gdvSurveySearch.DataBind();
            }
            else
            {
                gdvSurveySearch.Visible = false;
                string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही .......');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                  error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));

            return;
        }
    }
    private void bindDataSRO(string ccode)
    {
        try
        {
            ds = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".tblinputentry", "*", "censuscode='" + ccode + "' and  loginid||'-'||documentnumber||'-'||docyear||'-'||articlecode||'-'||censuscode||'-'||surveyno  in(select loginid||'-'||documentnumber||'-'||docyear||'-'||articlecode||'-'||censuscode||'-'||surveyno from  " + Convert.ToString(Session["SchemaName"]) + ".tblinputentry where  censuscode='" + ccode + "'  group by loginid,documentnumber,docyear,articlecode,censuscode,surveyno  having count(documentnumber)>1)", "documentnumber");

            DataTable dt = new DataTable();
            dt.Columns.Add("documentnumber");
            dt.Columns.Add("docyear");
            dt.Columns.Add("entrydate");
            dt.Columns.Add("mutationno");


            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].DefaultView.ToTable(true, "documentnumber").Rows)
                {

                    foreach (DataRow r in ds.Tables[0].Select("documentnumber=" + dr["documentnumber"] + ""))
                    {
                        DataRow d = dt.NewRow();
                        d["documentnumber"] = r["documentnumber"];
                        d["docyear"] = r["docyear"];
                        d["entrydate"] = r["entrydate"];
                        d["mutationno"] = r["mutationno"];
                        dt.Rows.Add(d);
                        dt.AcceptChanges();
                        break;
                    }
                }
            }
            if (dt != null &&  dt.Rows.Count > 0)
            {
                Gvsroduplicate.Visible = true;
                Gvsroduplicate.DataSource = dt;
                Gvsroduplicate.DataBind();
            }
            else
            {
                Gvsroduplicate.Visible = false;
                string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही .......');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";


            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    void clear()
    {
        lblsromutno.Text = "";
        lblsrosurvey.Text = "";
        lblsroseller.Text = "";
        lblsrobuyer.Text = "";
        lblsrocertify.Text = "";
        lblsronotic6.Text = "";
        lblsronotice9.Text = "";

        lbltalathisurvey.Text = "";
        lbltalathimutno.Text = "";
        lbltalathiseller.Text = "";
        lbltalathibuyer.Text = "";
        lbltalathicertify.Text = "";
        lbltalathinotice6.Text = "";
        lbltalathinotice9.Text = "";
        gdvSurveySearch.DataSource = null;
        pnlDetail.Visible = false;
    }
    #endregion
    #region [-- Button Events Method--]
    protected void btndealsro_Click(object sender, EventArgs e)
    {

        lbldealtextsro.Visible = true;
        lbldealtext.Visible = false;
        lbldealheading.Text = "SRO यांचाकडील व्यवहाराचा तपशील";
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_deal').style.display = 'block';", true);
        Paneldeal.Visible = true;
    }
    protected void btndealtalathi_Click(object sender, EventArgs e)
    {
        lbldealtextsro.Visible = false;
        lbldealtext.Visible = true;

        lbldealheading.Text = "ग्राम महसूल अधिकारी यांचाकडील व्यवहाराचा तपशील";
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_deal').style.display = 'block';", true);
        Paneldeal.Visible = true;
    }
    protected void btnbackghe_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_deal').style.display = 'block';", true);
        Paneldeal.Visible = false;
    }
    protected void btnsrodelete_Click(object sender, EventArgs e)
    {
        // btnsrodelete.Attributes.Add("onclick", "return confirm_delete();");
        if (HiddenField1.Value.Equals("true"))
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
                            int i = gdvSurveySearch.SelectedIndex;
                            lblvillage.Text = Convert.ToString(Session["villagename"]);
                            lnldocumnetno.Text = ((Label)gdvSurveySearch.Rows[i].FindControl("lblgdvdocnumber")).Text;
                            lbldocyear.Text = ((Label)gdvSurveySearch.Rows[i].FindControl("lblgdvdocyear")).Text;


                            //delete from mutation table  for SRO
                            int temp = 0;
                            string ccode = Convert.ToString(Session["ccode"]);
                            if (lblsromutno.Text != "")
                            {
                                ////update mutregister record mut_status_code=0
                                temp = objclscommonfunedit.funUpdateValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "mut_status_code=0","mut_no=" + lbltalathimutno.Text + " and  ccode = '" + ccode + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                temp = objclscommonfunedit.funUpdateValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tblrordetails", "pending_mut_flag='F'", "mutationno=" + lbltalathimutno.Text + " and  ccode = '" + ccode + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                temp = obj.funDeleteRecordSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tblinputentry", "documentnumber=" + lnldocumnetno.Text + " and docyear =" + lbldocyear.Text + " and censuscode = '" + ccode + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                             }
                            else
                            {
                                temp = obj.funDeleteRecordSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tblinputentry", "documentnumber=" + lnldocumnetno.Text + " and docyear= " + lbldocyear.Text + " and censuscode = '" + ccode + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            dbTransaction.Commit();
                           
                            clear();
                            string popupScript = "<script language='javascript'>alert('दस्ताची SRO कडील  माहिती  नष्ट करण्यात आली आहे. ');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            bindData(ccode);
                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();  string error="";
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
    protected void btntalathidelete_Click(object sender, EventArgs e)
    {
        // btntalathidelete.Attributes.Add("onclick", "return confirm_delete();");
        if (HiddenField1.Value.Equals("true"))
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
                            int i = gdvSurveySearch.SelectedIndex;
                            lblvillage.Text = Convert.ToString(Session["villagename"]);
                            lnldocumnetno.Text = ((Label)gdvSurveySearch.Rows[i].FindControl("lblgdvdocnumber")).Text;
                            lbldocyear.Text = ((Label)gdvSurveySearch.Rows[i].FindControl("lblgdvdocyear")).Text;

                            int temp = 0;
                            string ccode = Convert.ToString(Session["ccode"]);
                            if (lbltalathimutno.Text != "")
                            {
                               //update mutregister record mut_status_code=0
                                temp = objclscommonfunedit.funUpdateValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister","mut_status_code=0", "mut_no=" + lbltalathimutno.Text + " and  ccode = '" + ccode + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                temp = objclscommonfunedit.funUpdateValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tblrordetails", "pending_mut_flag='F'", "mutationno=" + lbltalathimutno.Text + " and  ccode = '" + ccode + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                           
                            }
                            dbTransaction.Commit();
                          
                            clear();
                            string popupScript = "<script language='javascript'>alert('दस्ताची ग्राम महसूल अधिकारी कडील  माहिती  नष्ट करण्यात आली आहे. ');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            bindData(ccode);
                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();  string error="";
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
    protected void lnksro_Click(object sender, EventArgs e)
    {
        string ccode = Convert.ToString(Session["ccode"]);
        pnlInfo.Visible = true;
        pnlsro.Visible = false;
        bindData(ccode);
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        string ccode = Convert.ToString(Session["ccode"]);
        pnlInfo.Visible = false;
        pnlsro.Visible = true;
        bindDataSRO(ccode);

    }

    #endregion
    #region [-- GridView Method--]
    protected void gdvSurveySearch_SelectedIndexChanged(object sender, EventArgs e)
    {
        int i = gdvSurveySearch.SelectedIndex;
        try
        {
            if (i > -1)
            {
                lblsromutno.Text = "";
                lblsrosurvey.Text = "";
                lblsroseller.Text = "";
                lblsrobuyer.Text = "";
                lblsrocertify.Text = "";
                lblsronotic6.Text = "";
                lblsronotice9.Text = "";

                lbltalathisurvey.Text = "";
                lbltalathimutno.Text = "";
                lbltalathiseller.Text = "";
                lbltalathibuyer.Text = "";
                lbltalathicertify.Text = "";
                lbltalathinotice6.Text = "";
                lbltalathinotice9.Text = "";

                pnlDetail.Visible = true;

                lblvillage.Text = Convert.ToString(Session["villagename"]);
                lnldocumnetno.Text = ((Label)gdvSurveySearch.Rows[i].FindControl("lblgdvdocnumber")).Text;
                lbldocyear.Text = ((Label)gdvSurveySearch.Rows[i].FindControl("lblgdvdocyear")).Text;

                DataSet ds = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b", "a.ref_no2,b.documentnumber,b.docyear,b.entrydate::date,a.mut_no,a.mut_date::date,a.ccode,a.table_name,a.mut_status_code,a.notice_issue_date,a.mut_date", "a.ref_no2=b.documentnumber::text   and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " ", "a.ccode,b.entrydate,b.documentnumber,a.mut_no");

                if (ds != null || ds.Tables[0].Rows.Count > 0)
                {
                    string pincase1 = "rtrim(((CASE WHEN pin<>'' THEN cast(trim(pin) as text)|| '/' WHEN pin='' THEN '' END)  ||";
                    pincase1 += "(CASE WHEN pin1<>'' THEN cast(trim(pin1) as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                    pincase1 += "(CASE WHEN pin2<>'' THEN cast(trim(pin2) as text)|| '/' WHEN pin2='' THEN '' END)  ||";
                    pincase1 += "(CASE WHEN pin3<>'' THEN cast(trim(pin3)as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                    pincase1 += "(CASE WHEN pin4<>'' THEN cast(trim(pin4) as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                    pincase1 += "(CASE WHEN pin5<>'' THEN cast(trim(pin5) as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                    pincase1 += "(CASE WHEN pin6<>'' THEN cast(trim(pin6) as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                    pincase1 += "(CASE WHEN pin7<>'' THEN cast(trim(pin7) as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                    pincase1 += "(CASE WHEN pin8<>'' THEN cast(trim(pin8) as text)|| '/' WHEN pin8='' THEN '' END)),'/') as pincase";


                    //***********Survey number info*********
                    DataSet dssurveysro = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b", "distinct b.surveyno", " a.ref_no2=b.documentnumber::text  and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " ", "b.surveyno");

                    if (dssurveysro != null || dssurveysro.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow d in dssurveysro.Tables[0].Rows)
                        {
                            lblsrosurvey.Text += d["surveyno"] + ",";
                        }
                        lblsrosurvey.Text = lblsrosurvey.Text.TrimEnd(',');

                    }



                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        if (Convert.ToString(dr["table_name"]) == "SRO")
                        {
                            lblsromutno.Text = dr["mut_no"].ToString();
                            lblsronotic6.Text = dr["mut_date"].ToString();
                            lblsronotice9.Text = dr["notice_issue_date"].ToString();
                            if (Convert.ToString(dr["mut_status_code"]) == "0" || Convert.ToString(dr["mut_status_code"]) == "2")
                            {
                                btnsrodelete.Enabled = false;
                                lblsrocertify.Text = "सदर फेरफार प्रमाणित करण्यात आला आहे ";
                            }
                            else
                            {
                                btnsrodelete.Enabled = true;
                                lblsrocertify.Text = "सदर फेरफार  अद्याप प्रमाणित  करण्यात आला नाही ";
                            }



                            //****Selller***
                            // DataSet dsseller = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b," + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller c", "c.seller_name,c.seller_khata_no,c.seller_area_h,c.fname,c.mname,c.lname", "a.ref_no2=b.documentnumber::text and a.table_name='SRO'  and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " and a.ccode=c.ccode and a.mut_no=c.mut_no ", "a.ccode,b.entrydate,b.documentnumber,a.mut_no");
                            DataSet dssellersro = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b," + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller_khata c", "distinct c.fname||' '||c.mname||' '||c.lname as fullname", "a.ref_no2=b.documentnumber::text and a.table_name='SRO'  and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " and a.ccode=c.ccode and a.mut_no=c.mut_no group by c.fname||' '||c.mname||' '||c.lname ", "c.fname||' '||c.mname||' '||c.lname");
                            if (dssellersro != null && dssellersro.Tables[0].Rows.Count > 0)
                            {

                                foreach (DataRow d in dssellersro.Tables[0].Rows)
                                {
                                    lblsroseller.Text += d["fullname"] + ",";
                                }
                                lblsroseller.Text = lblsroseller.Text.TrimEnd(',');

                            }

                            //****Buyer***
                            DataSet dsbuyersro = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b," + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata c", "distinct c.fname||' '||c.mname||' '||c.lname as fullname", "a.ref_no2=b.documentnumber::text and a.table_name='SRO'  and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " and a.ccode=c.ccode and a.mut_no=c.mut_no group by c.fname||' '||c.mname||' '||c.lname ", "c.fname||' '||c.mname||' '||c.lname");

                            if (dsbuyersro != null && dsbuyersro.Tables[0].Rows.Count > 0)
                            {

                                foreach (DataRow d in dsbuyersro.Tables[0].Rows)
                                {
                                    lblsrobuyer.Text += d["fullname"] + ",";
                                }
                                lblsrobuyer.Text = lblsrobuyer.Text.TrimEnd(',');

                            }
                            //*************Deal*********
                            string dealtext = objclscommonfunedit.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b," + Convert.ToString(Session["SchemaName"]) + ".mut_deal c", "c.deal_text", "a.ref_no2=b.documentnumber::text and a.table_name<>'SRO'  and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " and a.ccode=c.ccode and a.mut_no=c.mut_no ", "");

                            if (dealtext != "" && dealtext != null)
                            {
                                btndealsro.Enabled = true;
                                string[] deal = dealtext.Split('#');

                                for (int j = 0; j < deal.Length; j++)
                                {
                                    lbldealtextsro.Text += deal[j] + " <br>&nbsp;";
                                }
                            }
                            else
                            {
                                btndealsro.Enabled = false;
                            }

                        }

                        if (Convert.ToString(dr["table_name"]) != "SRO")
                        {
                            lbltalathimutno.Text = dr["mut_no"].ToString();
                            lbltalathinotice6.Text = dr["mut_date"].ToString();
                            lbltalathinotice9.Text = dr["notice_issue_date"].ToString();
                            if (Convert.ToString(dr["mut_status_code"]) == "0" || Convert.ToString(dr["mut_status_code"]) == "2")
                            {
                                btntalathidelete.Enabled = false;
                                lbltalathicertify.Text = "सदर फेरफार प्रमाणित करण्यात आला आहे ";
                            }
                            else
                            {
                                btntalathidelete.Enabled = true;
                                lbltalathicertify.Text = "सदर फेरफार  अद्याप प्रमाणित  करण्यात आला नाही ";
                            }


                            DataSet dssurvey = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b," + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi c", "" + pincase1 + "", " a.ref_no2=b.documentnumber::text and a.table_name<>'SRO' and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " and a.ccode=c.ccode and a.mut_no=c.mut_no", "a.ccode,b.entrydate,b.documentnumber,a.mut_no");

                            if (dssurvey != null && dssurvey.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow d in dssurvey.Tables[0].Rows)
                                {
                                    lbltalathisurvey.Text += d["pincase"] + ",";
                                }
                                lbltalathisurvey.Text = lbltalathisurvey.Text.TrimEnd(',');

                            }

                            DataSet dsseller = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b," + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller_khata c", "distinct c.fname||' '||c.mname||' '||c.lname as fullname", "a.ref_no2=b.documentnumber::text and a.table_name<>'SRO'  and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " and a.ccode=c.ccode and a.mut_no=c.mut_no  group by c.fname||' '||c.mname||' '||c.lname", "c.fname||' '||c.mname||' '||c.lname");
                            if (dsseller != null && dsseller.Tables[0].Rows.Count > 0)
                            {

                                foreach (DataRow d in dsseller.Tables[0].Rows)
                                {
                                    lbltalathiseller.Text += d["fullname"] + ",";
                                }
                                lbltalathiseller.Text = lbltalathiseller.Text.TrimEnd(',');

                            }

                            //****Buyer***
                            DataSet dsbuyer = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b," + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata c", "distinct c.fname||' '||c.mname||' '||c.lname as fullname", "a.ref_no2=b.documentnumber::text and a.table_name<>'SRO'  and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " and a.ccode=c.ccode and a.mut_no=c.mut_no group by c.fname||' '||c.mname||' '||c.lname ", "c.fname||' '||c.mname||' '||c.lname");

                            if (dsbuyer != null && dsbuyer.Tables[0].Rows.Count > 0)
                            {

                                foreach (DataRow d in dsbuyer.Tables[0].Rows)
                                {
                                    lbltalathibuyer.Text += d["fullname"] + ",";
                                }
                                lbltalathibuyer.Text = lbltalathibuyer.Text.TrimEnd(',');

                            }
                            //**********deal*************


                            string dealtext = objclscommonfunedit.funReturnSingleValue(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".mutregister  a," + Convert.ToString(Session["SchemaName"]) + ".tblinputentry b," + Convert.ToString(Session["SchemaName"]) + ".mut_deal c", "c.deal_text", "a.ref_no2=b.documentnumber::text and a.table_name<>'SRO'  and a.ccode=b.censuscode and a.ccode ='" + Convert.ToString(Session["ccode"]) + "' and  b.documentnumber=" + lnldocumnetno.Text + " and a.ccode=c.ccode and a.mut_no=c.mut_no ", "");

                            if (dealtext != "" && dealtext != null)
                            {
                                btndealtalathi.Enabled = true;
                                string[] deal = dealtext.Split('#');

                                for (int j = 0; j < deal.Length; j++)
                                {
                                    lbldealtext.Text += deal[j] + " <br>&nbsp;";
                                }
                            }
                            else
                            {
                                btndealtalathi.Enabled = false;
                            }
                        }
                    }

                }



            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                  error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));

            return;
        }
    }
    protected void Gvsroduplicate_SelectedIndexChanged(object sender, EventArgs e)
    {
        int i = Gvsroduplicate.SelectedIndex;
        if (i > -1)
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
                            if (HiddenField2.Value.Equals("true"))
                            {
                                string ccode = Convert.ToString(Session["ccode"]);
                                int docunumber = Convert.ToInt32(((Label)Gvsroduplicate.Rows[i].FindControl("lblgdvdocnumber")).Text);
                                int docyear = Convert.ToInt32(((Label)Gvsroduplicate.Rows[i].FindControl("lblgdvdocyear")).Text);
                                ds = objclscommonfunedit.funReturnDataSet(Session["DataBaseName"].ToString(), Convert.ToString(Session["SchemaName"]) + ".tblinputentry", "distinct *", "censuscode='" + ccode + "' and documentnumber=" + docunumber + "", "documentnumber");
                                DataRow[] dr = ds.Tables[0].Select("documentnumber=" + docunumber + "");

                                string colname = this.funReturnColumnList(ds.Tables[0]);
                                string colvalue = this.funReturnvalues(ds.Tables[0], ds.Tables[0].Rows[0]);
                                int temp = obj.funDeleteRecordSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tblinputentry", "documentnumber=" + docunumber + " and docyear =" + docyear + " and censuscode = '" + ccode + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                //skip column intputid
                               // string colname = " intputid,loginid, documentnumber, docyear, articlecode, mut_type,mutationno, censuscode, urbanrural, district_code, taluka_code,village_code, surveyno, surveynoror, lr_surveypin, area, recentseven,statusflag, pending_mut_flag, entrydate, ipaddress, otherinfo,apatrak_ctspatak, mutentry, noticegen, usertype, transdate, property_type_sro,property_type_lr, property_type_other, surveynoother, property_single_multiple,amount, power, unit_type, other_rights, documentinfo, uploadflag,digsignature, noticedownloadtime, noticeuploadtime, pot_area";
                                //string colvalue =  "'" + dr[0]["loginid"].ToString() + "'," + Convert.ToInt32(dr[0]["documentnumber"]) + "," + dr[0]["docyear"] + "," + dr[0]["articlecode"] + "," + dr[0]["mut_type"] + "," + dr[0]["mutationno"] + ",'" + dr[0]["censuscode"] + "','" + dr[0]["urbanrural"] + "','" + dr[0]["district_code"] + "','" + dr[0]["taluka_code"] + "','" + dr[0]["village_code"] + "','" + dr[0]["surveyno"] + "','" + dr[0]["surveynoror"] + "','" + dr[0]["lr_surveypin"] + "'," + dr[0]["area"] + "," + dr[0]["recentseven"] + ",'" + dr[0]["statusflag"] + "','" + dr[0]["pending_mut_flag"] + "','" + dr[0]["entrydate"] + "','" + dr[0]["ipaddress"] + "','" + dr[0]["otherinfo"] + "','" + dr[0]["apatrak_ctspatak"] + "','" + dr[0]["mutentry"] + "','" + dr[0]["noticegen"] + "','" + dr[0]["usertype"] + "','" + dr[0]["transdate"] + "'," + dr[0]["property_type_sro"] + "," + dr[0]["property_type_lr"] + "," + dr[0]["property_type_other"] + ",'" + dr[0]["surveynoother"] + "','" + dr[0]["property_single_multiple"] + "'," + dr[0]["amount"] + "," + dr[0]["power"] + ",'" + dr[0]["unit_type"] + "','" + dr[0]["other_rights"] + "','" + dr[0]["documentinfo"] + "','" + dr[0]["uploadflag"] + "','" + dr[0]["digsignature"] + "','" + dr[0]["noticedownloadtime"] + "','" + dr[0]["noticeuploadtime"] + "'," + dr[0]["pot_area"] + "";
                               
                            temp=obj.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tblinputentry", colname, colvalue, Convert.ToString(Session["UserName"]), ref dbCommand);
                            dbTransaction.Commit();
                            
                            clear();
                            string popupScript = "<script language='javascript'>alert('दस्ताची डुप्लिकेट नोंद  नष्ट करण्यात आली आहे. ');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                            bindDataSRO(ccode);
                            }
                            else
                            {
                             
                            }
                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();  string error="";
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
    public string ConvertToMDY(string dateDMY)
    {
        string[] arrDate = new string[3];
        if (dateDMY.Contains("/"))
        {
            arrDate = dateDMY.Split('/');
        }
        if (dateDMY.Contains("-"))
        {
            arrDate = dateDMY.Split('-');
        }
        //string dateMDY = arrDate[0] + '/' + arrDate[1] + '/' + arrDate[2];

        //for sdc
        string dateMDY = arrDate[1] + '/' + arrDate[0] + '/' + arrDate[2];
        //
        return dateMDY;

    }
    public string funReturnvalues(DataTable dt, DataRow dr)
    {
        string colnmValue = string.Empty;
        for (int i = 0; i < dt.Columns.Count; i++)
        {
            System.Type type = dt.Columns[i].DataType;
            string date = string.Empty;
            //string col = collist[i];
            if (i == dt.Columns.Count - 1)
            {
                if (type == typeof(string) || type == typeof(char) || type == typeof(System.DateTime) || type == typeof(bool))
                {
                    if (type == typeof(System.DateTime))
                    {
                        string date1 = dr[i].ToString();
                        if (date1 == "")
                        {
                            date = "null";
                            colnmValue += "" + date + "";
                        }
                        else
                        {
                            string[] dtdb = date1.Split(' ');
                            string dtnew = dtdb[0];
                            //date = Convert.ToString(convertToMMDDYYY(dtnew));                                   
                            date = ConvertToMDY(dtnew);
                            colnmValue += "'" + date + "'";
                        }

                    }
                    else
                    {
                        if (dr[i].ToString().Equals("'") == true)
                            colnmValue += "''";
                        else
                            colnmValue += "'" + dr[i] + "'";
                    }
                }
                else if (type == typeof(int) || type == typeof(double) || type == typeof(float) || type == typeof(decimal))
                {
                    colnmValue += "" + dr[i] + "";
                }
            }
            else if (type == typeof(string) || type == typeof(char) || type == typeof(System.DateTime) || type == typeof(bool))
            {
                if (type == typeof(System.DateTime))
                {
                    string date1 = dr[i].ToString();
                    if (date1 == "")
                    {
                        date = "null";
                        colnmValue += "" + date + ",";
                    }
                    else
                    {
                        string[] dtdb = date1.Split(' ');
                        string dtnew = dtdb[0];
                        //date = Convert.ToString(convertToMMDDYYY(dtnew));
                        date = ConvertToMDY(dtnew);
                        colnmValue += "'" + date + "',";
                    }

                }
                else
                {
                    if (dr[i].ToString().Equals("'") == true)
                        colnmValue += "'',";
                    else
                        colnmValue += "'" + dr[i] + "',";
                }
            }
            else if (type == typeof(int) || type == typeof(double) || type == typeof(float) || type == typeof(decimal) || type == typeof(Int64) || type == typeof(Int32) || type == typeof(Int16))
            {
                if (string.IsNullOrEmpty(dr[i].ToString()))
                {
                 string   d = "null";
                    colnmValue += "" + d + ",";
                }
                else
                {
                colnmValue += "" + dr[i] + ",";
                    }
            }
        }
        return colnmValue;

    }

    public string funReturnColumnList(DataTable dt)
    {
        string tempcol = string.Empty;
        for (int i = 0; i < dt.Columns.Count; i++)
        {
            if (i < dt.Columns.Count - 1)
                tempcol += dt.Columns[i].ColumnName.ToString() + ",";
            else
                tempcol += dt.Columns[i].ColumnName.ToString();
        }
        return tempcol;
    }

    #endregion
}