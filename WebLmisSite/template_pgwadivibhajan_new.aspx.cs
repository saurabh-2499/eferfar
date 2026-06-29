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

public partial class pgwadivibhajan_new : System.Web.UI.Page
{
    clscommonfun objclscommonfun ;
    clsCommonFunction objclscommonfun1;
    clsCommonFunction con ;
    clscommonfunedit objclscommonfunedit ;
    string page_name = "template_pgwadivibhajan_new.aspx";
    DataSet ds_show = new DataSet();

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        objclscommonfun = new clscommonfun((clsUser)Session["User"]);
        objclscommonfun1 = new clsCommonFunction((clsUser)Session["User"]);
        con = new clsCommonFunction((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);

    }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            lblmsg.Visible = false;
            lbllimitchange.Visible = false;
            txtcount.Visible = false;
            btnchngcount.Visible = false;

            if (!IsPostBack)
            {

                Session["dsnotcorrectnew"] = null;
                Session["dsnotcorrectold"] = null;
               // Session["NotSaved"] = null;
                Session["DatabaseName"] = (string)Session["DataBaseName"];
                ViewState["UserName"] = (string)Session["UserName"];
                Session["SchemaName"] = (string)Session["SchemaName"];
                txtmutno.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
               
                //DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", " distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,numeric_pin", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked <> 'Y' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे'", "numeric_pin");
                //grdPin.DataSource = ds.Tables[0];
                //grdPin.DataBind();
                //fillVillage();
                btnshowsurvey.Enabled = false;
              //  btnshowchsurvey.Enabled = false;
                btnpinsel.Enabled = false;
                btnpinchange.Enabled = false;
                btnnewvillage.Enabled = false;
                btndealinfo.Enabled = false;
                btnwadideal.Enabled = false;
                btnmainsave.Enabled = false;
                pnlchngpin.Visible = false;
                Session["page_heading"] = "वाडीविभाजन";
                Session["dsAdd"] = null;
                //popup of instructions
               // string popupScriptw = "<script language='javascript'>alert('या गावात सर्व्हे क्रमांक उपलब्ध नाहीत ....!!!');</script>";
               // ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);

            }

           
            DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "'and alldone='t'", "");

            //if (Convert.ToInt32(ds.Tables[0].Rows[0]["count"]) > 0)
            //{
            //    btnpinsel.Enabled = false;
            //    Session["btnpinsel"] = "false";
            //}
            string count = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "");

            if (Convert.ToInt32(count) == 0)
            {
                btnnewvillage.Enabled = false;
                btnwadideal.Enabled = false;
                btnmainsave.Enabled = false;
                btnpinchange.Enabled = false;
                pnlchngpin.Visible = false;
                Session["allchange"] = "true";
            }
            else
            {
                Session["allchange"] = "false";
                btnpinchange.Enabled = true;
                pnlchngpin.Visible = false;
            }
            
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                 Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 Session["Error"] = excpt.Setex(ex, page_name, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupscript = "alert('" + Convert.ToString(Session["Error"]) + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
        }
    }
    protected void btnpinsel_Click(object sender, EventArgs e)
    {
        //int  countrec = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and ccode_new is not null or village <>'' ", "");
        //if (countrec ==0)
       // {
           // btnReport.Enabled = true;
       // }

        btnsave.Enabled = true;
        rdbpinsel.ClearSelection();
        surveyselectiontoggle();
        allchange();
        btnwadideal.Enabled = false;
        btnmainsave.Enabled = false;
        btnshowsurvey.Enabled = true;
       // btnshowchsurvey.Enabled = true;
        btnnewvillage.Enabled = false;
        btnReport.Enabled = false;
    }
    protected void rdbpinsel_SelectedIndexChanged(object sender, EventArgs e)
    {
        Label1.Visible = true;
        Label2.Visible = true;
        Label3.Visible = true;
        if (rdbpinsel.SelectedIndex == 0)
        {
            pnlshowsurvey.Visible = true;
            pnlseries.Visible = false;
            
         //old condition
              DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", " distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked <> 'Y' and fname||mname||lname <> 'हा ७/१२ बंद झाला आहे'  and khata_no<>'500001' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".temp_wadi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no="+txtmutno.Text+")", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            //DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", " distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked <> 'Y' and fname||mname||lname <> 'हा ७/१२ बंद झाला आहे'  and khata_no<>'500001' ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");

        
            if (ds != null && ds.Tables.Count != 0 && ds.Tables[0].Rows.Count != 0)
            {
                grdpin.DataSource = ds.Tables[0];
                grdpin.DataBind();
                grdpin.Visible = true;
                btnsave.Visible = true;
                btnsave.Enabled = true;
                Session["allsurvey"] = "Yes";
                Session["series"] = "No";
            }
            else
            {
                string popupScriptw = "<script language='javascript'>alert('या गावात सर्व्हे क्रमांक उपलब्ध नाहीत ....!!!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
                pnlshowsurvey.Visible = false;
            }
        }
        if (rdbpinsel.SelectedIndex == 1)
        {
            txtfirstsurvey.Attributes.Add("onkeypress", "IsDigit(this,event)");
            txtlastsurvey.Attributes.Add("onkeypress", "IsDigit(this,event)");
            pnlshowsurvey.Visible = false;
            btnsave.Visible = false;
            pnlseries.Visible = true;
            grdpin.Visible = false;
        }
    }
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        if (txtfirstsurvey.Text != "" && txtlastsurvey.Text != "")
        {
            int cntcnt = 0;
            pnlshowsurvey.Visible = true;
           // DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", " distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,numeric_pin", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked <> 'Y' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे' and numeric_pin::int between " + txtfirstsurvey.Text + " and " + txtlastsurvey.Text + " and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".temp_wadi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "pin");
            DataSet dsAdd = new DataSet();

            //DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", " distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked <> 'Y' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".temp_wadi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "pin");
            //foreach(DataRow dr in ds.Tables[0].Rows)
            //{
            //char[] charray = (dr["pin"].ToString()).Trim().ToCharArray();
            //string strSurvey = "";
            //foreach (char ch in charray)
            //{
            //    if (ch >= '0' && ch <= '9')
            //        strSurvey = strSurvey + ch;
            //    else
            //        break;
            //}

            //Session["strSurvey"] = strSurvey;
            //}
         

            DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", " distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked <> 'Y' and fname||mname||lname<>'हा ७/१२ बंद झाला आहे' and khata_no<>'500001' and numeric_pin::int between " + txtfirstsurvey.Text + " and " + txtlastsurvey.Text + " and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".temp_wadi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "pin");
            //DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", " distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,numeric_pin", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked <> 'Y' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".temp_wadi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            if (cntcnt == 0)
            {
                dsAdd = ds.Clone();
                cntcnt = 1;
            }

            if ((DataSet)Session["dsAdd"] != null && ((DataSet)Session["dsAdd"]).Tables.Count != null && ((DataSet)Session["dsAdd"]).Tables[0].Rows.Count != 0)
            {
                dsAdd = (DataSet)Session["dsAdd"];
                if (dsAdd.Tables.Count > 0 && dsAdd.Tables[0].Rows.Count > 0)
                {
                    dsAdd.Merge(ds);
                }
            }
            else
                dsAdd.Merge(ds);

            Session["dsAdd"] = dsAdd;

            //if (ds != null && ds.Tables.Count != 0 && ds.Tables[0].Rows.Count != 0)

            if (dsAdd != null && dsAdd.Tables.Count != 0 && dsAdd.Tables[0].Rows.Count != 0)
            {
               // grdpin.DataSource = ds.Tables[0];
                grdpin.DataSource = dsAdd.Tables[0];
                grdpin.DataBind();
                grdpin.Visible = true;
                btnsave.Visible = true;
                btnsave.Enabled = true;
                Session["allsurvey"] = "No";
                Session["series"] = "Yes";
            }
            else
            {
                string popupScriptw = "<script language='javascript'>alert('या serial मध्ये सर्व्हे क्रमांक उपलब्ध नाहीत. . ...!!!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
                grdpin.Visible = false;
                pnlshowsurvey.Visible = false;
                btnsave.Enabled = false;
                btnsaveall.Enabled = false;
            }
        }
        else
        {
            string popupScriptw = "<script language='javascript'>alert('कृपया योग्य सर्व्हे क्रमांक भरा. ...!!!');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
            grdpin.Visible = false;
            pnlshowsurvey.Visible = false;
            btnsave.Enabled = false;
            btnsaveall.Enabled = false;
        }

    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        bool check=false;
       for(int i=0;i<grdpin.Rows.Count;i++)
       {
           CheckBox chk=(CheckBox)grdpin.Rows[i].FindControl("chkmvpin");
           CheckBox chk1=(CheckBox)grdpin.Rows[i].FindControl("chkchngpin");
           if(chk.Checked || chk1.Checked)
           {
               check=true;
               break;
           }
       }
       if (check == true)
       {
           int tempint = 0;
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
                           // Convert.ToString(Session["ccode"]) = Convert.ToString(Session["ccode"]);
                           for (int i = 0; i < grdpin.Rows.Count; i++)
                           {
                               CheckBox chkmv = (CheckBox)grdpin.Rows[i].FindControl("chkmvpin");
                               CheckBox chkchng = (CheckBox)grdpin.Rows[i].FindControl("chkchngpin");
                               if (chkmv.Checked == true && chkchng.Checked == true)
                               {
                                   tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, movepin, updatepin, alldone", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "','Y','Y','F'", ref dbCommand);
                                   tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "'", ref dbCommand);
                                   // tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "'", ref dbCommand);
                               }
                               if (chkmv.Checked == true && chkchng.Checked == false)
                               {
                                   tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, movepin, updatepin, alldone", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "','Y','F','F'", ref dbCommand);
                                   tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "'", ref dbCommand);
                                     //tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "'", ref dbCommand);
                               }
                               if (chkmv.Checked == false && chkchng.Checked == true)
                               {
                                   tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, movepin, updatepin, alldone", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "','F','Y','F'", ref dbCommand);
                                   tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "'", ref dbCommand);
                                   //  tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode, mut_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin1")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin2")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin3")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin4")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin5")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin6")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin7")).Text + "','" + ((Label)grdpin.Rows[i].FindControl("lblpin8")).Text + "'", ref dbCommand);
                               }                                              
                               



                           }

                           string count = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "'", "");
                           if (Convert.ToInt32(count) <= 0)
                           {
                               string dtmutdate = objclscommonfun.ConvertDateToddMMyyyyFormat(Session["mutdate"].ToString());
                               //23sep2016
                               tempint = con.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode, mut_no, mut_date, mut_type, mut_name, mut_status_code,talathi_id", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + dtmutdate + "','" + Int32.Parse(Session["mutype"].ToString()) + "','" + Session["MutName"].ToString() + "','1','" + (string)Session["UserName"] + "'", (string)Session["UserName"], ref dbCommand);
                           }
                           dbTransaction.Commit();
                           grdpin.DataSource = null;
                           grdpin.DataBind();
                           pnlshowsurvey.Visible = false;
                         
                           if (rdbpinsel.SelectedIndex == 0)
                           {
                               rdbpinsel.ClearSelection();
                           }

                       }
                       catch (Exception ex)
                       {
                           ExceptionHandling excpt = new ExceptionHandling();
                           if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                           else
                                Session["Error"] = excpt.Setex(ex, page_name, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                           string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                           ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                       }
                   }
               }
               connection.Close();
           }
       }
       else
       {
           string popupScript = "<script language='javascript'>alert('कृपया सर्व्हे क्रमांक निवडा. ');</script>";
           ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
           btnsave.Enabled = true;
       }

        if (HiddenField1.Value.Equals("true"))
        {
            string popupScriptw = "<script language='javascript'>alert('निवडलेले सर्व्हे क्रमांक पाठवले आहेत.....!!!');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
            //string popupScriptw = "<script language='javascript'>alert('निवडलेले सर्व्हे क्रमांक साठवले आहेत. आपण आणखी सर्व्हे क्रमांक निवडू शकता. . ...!!!');</script>";
            //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
            btnsaveall.Visible = true;
            //btnsave.Visible = false;          
                      
        }
        else
        {
           
            string popupScriptw = "<script language='javascript'>alert('निवडलेले सर्व्हे क्रमांक साठवले आहेत. आपण आणखी सर्व्हे क्रमांक निवडू शकता.....!!!');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
        }

        btnsave.Enabled = false;
        btnsaveall.Enabled = true; ;

    }
    protected void btnsaveall_Click(object sender, EventArgs e)
    {
      
        if (HiddenField1.Value.Equals("true"))
        {
            string count = "";
            int tempint = 0;
            count = objclscommonfun1.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'", "");
            if (Convert.ToInt32(count)>0)
            {
                tempint = objclscommonfun1.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "alldone='t'", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'");
                string popupScriptw = "<script language='javascript'>alert('निवडलेले सर्व सर्व्हे क्रमांक साठवले आहेत. !!!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
            }
            else
            {
                string popupScriptw = "<script language='javascript'>alert('अद्याप या फेरफार क्रमांकाने एक हि वाडी विभाजनासाठी निवडलेला नाही.  . !!!');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);
            }
            btnshowsurvey.Enabled = true;
            btnpinchange.Enabled = false;
            btnsaveall.Enabled = false;

        }
    }
    protected void btnpinchange_Click(object sender, EventArgs e)
    {
      
        txtcount.Attributes.Add("onkeypress", "IsDigit(this,event)");
       //  string count = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "");

        string count = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and updatepin='t'", "");

         if (Convert.ToInt32(count) > 0)
         {
             pinchangetoggle();
             allchange();
             pnloldvillage.Visible = false;
             //DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and movepin='t' and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "')", "");
             //grdnewpin.DataSource = ds_newpin;
             //grdnewpin.DataBind();

             //DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and movepin='f' and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "')", "");
             //grdoldpin.DataSource = ds_oldpin;
             //grdoldpin.DataBind();
         }
         else
         {
             string popupScript = "<script language='javascript'>alert('निवडलेले सर्व सर्व्हे क्रमांक बदलून झाले आहेत');</script>";
             ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
         }
         visible_old.Visible = true;
         visible_new.Enabled = true;
         btnpinchange.Enabled = true;
         btnshowsurvey.Enabled = true;
         btnnewvillage.Enabled = true;
         btnwadideal.Enabled = false;
         btnmainsave.Enabled = false;
         //btnReport.Enabled = true;


       

       //  btnshowchsurvey.Enabled = true;
    }
    protected void btnnewvillage_Click(object sender, EventArgs e)
    {
       string count = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "");

       if (Convert.ToInt32(count) == 0)
       {
           newvillagetoggle();
           allchange();

           btnpinsel.Enabled = false;
           btnshowsurvey.Enabled = true;
         //  btnshowchsurvey.Enabled = false;
           btnpinchange.Enabled = false;
        
           btnmainsave.Enabled = false;
           btnwadideal.Enabled = false;
           btnnewvillage.Enabled = false;
           
      //    DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "ccode,village_name", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "'", "village_name");

          DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "ccode,village_name", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode not in (select distinct ccode from  "+ (string)Session["SchemaName"] + ".form7)", "village_name");


          // DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "ccode,village_name", "district_code='35' and taluka_code='7'", "village_name");


           //select * from mhroramr_ach.m_village_census where district_code='7 ' and taluka_code='4 ' and ccode not in (select ccode from mhroramr_ach.form7)
           //select only newly created villages
          // DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "ccode,village_name", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode not in (select ccode from " + (string)Session["SchemaName"] + ".form7)", "village_name");


           grdnewvillage.DataSource = ds.Tables[0].DefaultView;
           grdnewvillage.DataBind();
           string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
           int tempint = 0;
           //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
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
                         
                           //string count = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "");
                           if (Convert.ToInt32(count) == 0)
                           {
                               DataSet ds_remain = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "");

                               if (ds_remain != null && ds_remain.Tables[0].Rows.Count > 0 && ds_remain.Tables.Count > 0)
                               {
                                   for (int i = 0; i < ds_remain.Tables[0].Rows.Count; i++)
                                   {
                                       tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode, mut_no, village, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','NEW','" + ds_remain.Tables[0].Rows[i]["pin"] + "','" + ds_remain.Tables[0].Rows[i]["pin1"] + "','" + ds_remain.Tables[0].Rows[i]["pin2"] + "','" + ds_remain.Tables[0].Rows[i]["pin3"] + "','" + ds_remain.Tables[0].Rows[i]["pin4"] + "','" + ds_remain.Tables[0].Rows[i]["pin5"] + "','" + ds_remain.Tables[0].Rows[i]["pin6"] + "','" + ds_remain.Tables[0].Rows[i]["pin7"] + "','" + ds_remain.Tables[0].Rows[i]["pin8"] + "','" + ds_remain.Tables[0].Rows[i]["pin"] + "','" + ds_remain.Tables[0].Rows[i]["pin1"] + "','" + ds_remain.Tables[0].Rows[i]["pin2"] + "','" + ds_remain.Tables[0].Rows[i]["pin3"] + "','" + ds_remain.Tables[0].Rows[i]["pin4"] + "','" + ds_remain.Tables[0].Rows[i]["pin5"] + "','" + ds_remain.Tables[0].Rows[i]["pin6"] + "','" + ds_remain.Tables[0].Rows[i]["pin7"] + "','" + ds_remain.Tables[0].Rows[i]["pin8"] + "'", ref dbCommand);
                                   }
                               }
                               dbTransaction.Commit();
                           } 
                           else
                           {
                               string popupScript = "<script language='javascript'>alert('अद्याप असे सर्व्हे शिल्लक आहेत जे सर्व्हे क्रमांक बदलण्यासाठी निवडले आहेत परंतु बदलेले नाहीत. अधिक माहिती साठी वाडी विभाजन स्तिथी दर्शक तक्ता पहा ');</script>";
                               ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                           }
                           grdnewvillage.Visible = true;
                           //lblNewVillage.Text = Convert.ToString(Session["villagename"]);
                           pnlnewvillageselection.Visible = true;
                           btndealinfo.Enabled = false;
                           btnsavenewvillage.Visible = true;
                           btnsavenewvillage.Enabled = false;
                           lblNewVillage.Text = "";
                         


                       }
                       catch (Exception ex)
                       {
                           ExceptionHandling excpt = new ExceptionHandling();
                           if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                           else
                                Session["Error"] = excpt.Setex(ex, page_name, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                           string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                           ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                       }
                   }
               }
           }
       }
       else
       {
           string popupScript = "<script language='javascript'>alert('अद्याप असे सर्व्हे शिल्लक आहेत जे सर्व्हे क्रमांक बदलण्यासाठी निवडले आहेत परंतु बदलेले नाहीत. अधिक माहिती साठी वाडी विभाजन स्तिथी दर्शक तक्ता पहा ');</script>";
           ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
       }
       

    }
    protected void grdnewvillage_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
       Session["NewCcode"] = ((Label)grdnewvillage.Rows[e.RowIndex].FindControl("lblCCode")).Text.Trim();
        Label5.Visible = true;
        lblNewVillage.Text = ((Label)grdnewvillage.Rows[e.RowIndex].FindControl("lblVillageName")).Text.Trim();

        btnsavenewvillage.Visible = true;
        btnsavenewvillage.Enabled = true;
        btndealinfo.Enabled = false;
        string popupScript = "<script language='javascript'>alert('कृपया आपण योग्य नवीन गाव निवडले आहे याची खात्री करा.नवीन गावाची दुरुस्ती परत करता येणार नाही याची कृपया नोंद घ्यावी.!!!');</script>";
        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        

    }
    protected void btnwadideal_Click(object sender, EventArgs e)
    {
        //if (lblNewVillage.Text != "")
        {
            btnwadideal.Enabled = false;
            btnwadideal.BackColor = System.Drawing.Color.Green;
            paneldealinfo.Visible = false;
            lbldeal.Visible = true;
            txtDeal.Visible = true;
            pnleditsurvey.Visible = false;
            Label5.Visible = false;
            lblNewVillage.Visible = false;
            pnlsurveyselection.Visible = false;
            pnlchngpin.Visible = false;
            pnlnewvillageselection.Visible = false;
            btnnewvillage.Enabled = true;
            btnnewvillage.BackColor = System.Drawing.Color.Green;
            pnldeal.Visible = true;
            string txtDeal1 = "";
          //  string new_village = "जुना सर्व्हे क्रमांक \t\t\t" + "बदललेला सर्व्हे क्रमांक \n ";
            string old_village_old_survey="";
            string old_village_new_survey="";
            string new_village_old_survey = "";
            string new_village_new_survey = "";


            DataSet ds_old_survey = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim(trailing '/' FROM  newpin || '/' || newpin1 || '/' || newpin2 || '/' || newpin3 ||'/' || newpin4 || '/' ||newpin5 || '/' ||newpin6 || '/' ||newpin7|| '/' ||newpin8)  as NewSurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            //multideal
            DataSet dsnewvillage = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode_new", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW'", "ccode_new");

            for (int i = 0; i < ds_old_survey.Tables[0].Rows.Count; i++)
            {
                old_village_old_survey += ds_old_survey.Tables[0].Rows[i]["SurveyNo"] + ", ";

            }
            for (int i = 0; i < ds_old_survey.Tables[0].Rows.Count; i++)
            {
                old_village_new_survey += ds_old_survey.Tables[0].Rows[i]["NewSurveyNo"] + ", ";
            }

            txtDeal1 += "फेरफार प्रकार -वाडीविभाजन\nफेरफाराचा दिनांक :" + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\nफेरफार नोंद्वहीमध्ये येणारा तपशिल\n";
            txtDeal1 += "महाराष्ट्र शासन राजपत्र क्रमांक " + txtrajno.Text + "ची शासकीय अधिसूचना,  महसुल व वनविभाग यांचेकडील क्रमांक " + txtvanvibhagno.Text + " दिनांक " + dText1.Text + " अन्वये " + txtoldvillage.Text + "या महसुली गावातून वाडी विभाजनाने " + txtnewvillage.Text + " हे/ही नवीन गांव/गांवे निर्माण होवून त्यांना महसुली गांवांचा दर्जा देण्यात आलेला आहे.";
            txtDeal1 += "उपअधीक्षक भूमी अभिलेख " + lroffice.Text + " यांचेकडील क्रमांक " + lrofficeno.Text + " दिनांक " + dText2.Text + " अन्वये  मूळ महसुली गावासाठी व नव्याने निर्माण झालेल्या महसुली गावासाठी नवीन आकारबंद व गटसूची तयार होवून गांव अमलासाठी प्राप्त झालेली आहे. त्याप्रमाणे मूळ महसुली गांव व नवीन महसुली गावासाठी खालीलप्रमाणे गट /सर्व्हे नंबर दुरुस्त करून गांव वहीवाटीस अंमल देण्यात आलेला आहे.\n\n";


            txtDeal1 += "मुळ महसुली गांव " + Convert.ToString(Session["villagename"]) + "\n";
            txtDeal1 += "मुळ  महसुली गावातील जुने सर्व्हे क्रमांक / गट क्रमांक :" + old_village_old_survey + "\n";
            txtDeal1 += "वाडी विभाजनानंतरचा  नवीन सर्व्हे क्रमांक / गट क्रमांक :" + old_village_new_survey + "\n\n";

            for (int ik = 0; ik < dsnewvillage.Tables[0].Rows.Count; ik++)
            {

                DataSet ds_new_survey = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim(trailing '/' FROM  newpin || '/' || newpin1 || '/' || newpin2 || '/' || newpin3 ||'/' || newpin4 || '/' ||newpin5 || '/' ||newpin6 || '/' ||newpin7|| '/' ||newpin8)  as NewSurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and ccode_new='" + dsnewvillage.Tables[0].Rows[ik]["ccode_new"] + "' and village='NEW'", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                string NewVillage = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), (string)Session["SchemaName"] + ".m_village_census", "village_name", "ccode='" + dsnewvillage.Tables[0].Rows[ik]["ccode_new"] + "'", "");
                txtDeal1 += "नवीन महसुली गांव :" + NewVillage + "\n\n";


                for (int i = 0; i < ds_new_survey.Tables[0].Rows.Count; i++)
                {
                    new_village_old_survey += ds_new_survey.Tables[0].Rows[i]["SurveyNo"] + ", ";

                }
                txtDeal1 += "मुळ  महसुली गावातील जुने सर्व्हे क्रमांक / गट क्रमांक :" + new_village_old_survey + "\n\n";

                for (int i = 0; i < ds_new_survey.Tables[0].Rows.Count; i++)
                {
                    new_village_new_survey += ds_new_survey.Tables[0].Rows[i]["NewSurveyNo"] + ", ";
                }

                txtDeal1 += "नवीन सर्व्हे क्रमांक / गट क्रमांक :" + new_village_new_survey + "\n\n";

                new_village_old_survey = "";
                new_village_new_survey = "";
            }

            //multideal
           
            Session["Deal"] = txtDeal1;
            txtDeal.Text = txtDeal1;
            allchange();
            btnnewvillage.Enabled = false;
            btnwadideal.Enabled = false;
        }
        //else
        //{
        //    string popupScript = "<script language='javascript'>alert('कृपया नवीन गाव निवडा ');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //    btnwadideal.Enabled = true;
        //    btnnewvillage.Enabled = true;
        //}
    }
    protected void btnnvsave_Click(object sender, EventArgs e)
     {
        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
          int tempint = 0;        
        //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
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
                                    for (int i = 0; i < grdnewpin.Rows.Count; i++)
                                    {
                                        //new change --check for new survey number should not be blank
                                        //if (((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin")).Text != "")
                                        {
                                            CheckBox chkmv = (CheckBox)grdnewpin.Rows[i].FindControl("chkselect");
                                            if (chkmv.Checked == true)
                                            {
                                                tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "newpin='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin")).Text + "', newpin1='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin1")).Text + "', newpin2='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin2")).Text + "', newpin3='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin3")).Text + "', newpin4='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin4")).Text + "', newpin5='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin5")).Text + "', newpin6='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin6")).Text + "', newpin7='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin7")).Text + "', newpin8='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin8")).Text + "',village='NEW',flag='N'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and pin='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin")).Text + "' and pin1='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin1")).Text + "' and pin2='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin2")).Text + "' and pin3='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin3")).Text + "' and pin4='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin4")).Text + "' and pin5='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin5")).Text + "' and pin6='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin6")).Text + "' and pin7='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin7")).Text + "' and pin8='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin8")).Text + "'", ref dbCommand);
                                            }
                                            else
                                            {
                                                // tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "newpin='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin")).Text + "', newpin1='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin1")).Text + "', newpin2='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin2")).Text + "', newpin3='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin3")).Text + "', newpin4='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin4")).Text + "', newpin5='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin5")).Text + "', newpin6='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin6")).Text + "', newpin7='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin7")).Text + "', newpin8='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin8")).Text + "',village='NEW'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and pin='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin")).Text + "' and pin1='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin1")).Text + "' and pin2='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin2")).Text + "' and pin3='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin3")).Text + "' and pin4='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin4")).Text + "' and pin5='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin5")).Text + "' and pin6='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin6")).Text + "' and pin7='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin7")).Text + "' and pin8='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin8")).Text + "'", ref dbCommand);
                                                tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "village='NEW'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and pin='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin")).Text + "' and pin1='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin1")).Text + "' and pin2='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin2")).Text + "' and pin3='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin3")).Text + "' and pin4='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin4")).Text + "' and pin5='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin5")).Text + "' and pin6='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin6")).Text + "' and pin7='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin7")).Text + "' and pin8='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin8")).Text + "'", ref dbCommand);
                                            }
                                            btnpinchange.Enabled = true;
                                           
                                        }
                                        //else
                                        //{
                                        //    string popupScript = "<script language='javascript'>alert('Please Dont Enter Blank New Survey Number..!!! ');</script>";
                                        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                        //    btnpinchange.Enabled = true;
                                        //    return;
                                        //}
                                       

                                    }

                                    dbTransaction.Commit();
                                   

                                    //DataSet dscountpins = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode,ccode_new,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW' ", "");

                                    //DataSet dscountnewpins = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode,ccode_new,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW' ", "");

                                    //int countpins = dscountpins.Tables[0].Rows.Count;
                                    //int countnewpins = dscountnewpins.Tables[0].Rows.Count;

                                    //if (countpins != countnewpins)
                                    //{
                                    //    string popupScript12 = "<script language='javascript'>alert('सर्व्हे क्रमांक बदलताना आपण Duplicate सर्व्हे क्रमांक भरला आहे.कृपया Duplicate सर्व्हे क्रमांकाची दुरुस्ती करा..!!! ');</script>";
                                    //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript12);

                                    //    pnlnewvillage.Visible = true;
                                    //    grdnewpin.Visible = true;
                                    //    pnlchngpin.Visible = true;

                                    //    //DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='NEW' or village=''))", "");
                                    //    DataSet ds_newpin = new DataSet();
                                    //    if (Session["dsnotcorrectnew"] == null)
                                    //    {
                                    //        ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and flag<>'N' and (village='NEW' or village=''))", "");
                                    //    }
                                    //    else
                                    //    {
                                    //        ds_newpin = (DataSet)Session["dsnotcorrectnew"];
                                    //    }


                                    //    if (ds_newpin != null && ds_newpin.Tables.Count > 0 && ds_newpin.Tables[0].Rows.Count > 0)
                                    //    {
                                    //        grdnewpin.DataSource = ds_newpin;
                                    //        grdnewpin.DataBind();
                                    //    }
                                    //}
                                    //else
                                   // {
                                    //if (blankflag == 1)
                                    //{
                                    //    string popupScript1 = "<script language='javascript'>alert('Newpin is blank');</script>";
                                    //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                                    //}
                                    //else
                                   // {
                                        Session["dsnotcorrectnew"] = null;
                                        string popupScript1 = "<script language='javascript'>alert('सर्व्हे क्रमांक बदलले आहेत');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                                   // }
                                    //}
                                  
                                    btnpinchange.Enabled = true;
                            }
                            catch (Exception ex)
                            {
                                ExceptionHandling excpt = new ExceptionHandling();
                                if (Session["UserName"] != null)
                                     Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                else
                                     Session["Error"] = excpt.Setex(ex, page_name, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                        }
                    }
                }
    }
    protected void btnovsave_Click(object sender, EventArgs e)
    {
        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
        int tempint = 0;
        //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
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

                        //int cnt = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD'", "");
                        //if (cnt == 0)
                        //{
                        //    for (int i = 0; i < grdoldpin.Rows.Count; i++)
                        //    {
                        //        tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode, ccode_new, mut_no, village, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','OLD','" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin")).Text + "','" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin1")).Text + "','" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin2")).Text + "','" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin3")).Text + "','" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin4")).Text + "','" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin5")).Text + "','" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin6")).Text + "','" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin7")).Text + "','" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin8")).Text + "','" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin")).Text + "','" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin1")).Text + "','" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin2")).Text + "','" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin3")).Text + "','" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin4")).Text + "','" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin5")).Text + "','" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin6")).Text + "','" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin7")).Text + "','" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin8")).Text + "'", ref dbCommand);
                        //    }
                        //}
                        //else

                       
                            for (int i = 0; i < grdoldpin.Rows.Count; i++)
                            {
                               // if (((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin")).Text != "")
                                {
                                    
                                        CheckBox chkmv = (CheckBox)grdoldpin.Rows[i].FindControl("chkselecto");
                                        if (chkmv.Checked == true)
                                        {
                                            if (((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin")).Text == ((Label)grdoldpin.Rows[i].FindControl("ovoldpin")).Text && ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin1")).Text == ((Label)grdoldpin.Rows[i].FindControl("ovoldpin1")).Text && ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin2")).Text == ((Label)grdoldpin.Rows[i].FindControl("ovoldpin2")).Text && ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin3")).Text == ((Label)grdoldpin.Rows[i].FindControl("ovoldpin3")).Text && ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin4")).Text == ((Label)grdoldpin.Rows[i].FindControl("ovoldpin4")).Text && ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin5")).Text == ((Label)grdoldpin.Rows[i].FindControl("ovoldpin5")).Text && ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin6")).Text == ((Label)grdoldpin.Rows[i].FindControl("ovoldpin6")).Text && ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin7")).Text == ((Label)grdoldpin.Rows[i].FindControl("ovoldpin7")).Text && ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin8")).Text == ((Label)grdoldpin.Rows[i].FindControl("ovoldpin8")).Text)
                                            {
                                                string popupScriptw = "<script language='javascript'>alert('आपण जुन्या गावात सर्व्हे क्रमांक बदलताना भरलेला नवीन सर्व्हे क्रमांक व जुना सर्व्हे क्रमांक सारखाच आहे . कृपया अगोदर उपलब्ध नसलेला सर्व्हे क्रमांक भरा. जर आपणाला सदरच्या सर्व्हे क्रमांकामध्ये बदल करावयाचा नसेल तर निवडलेले / बदललेले सर्व्हे क्रमांक पहा हा option वापरून सदरचा सर्व्हे क्रमांक नष्ट करा ..!!!');</script>";
                                               ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptw);

                                                return;
                                            }

                                            tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "newpin='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin")).Text + "', newpin1='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin1")).Text + "', newpin2='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin2")).Text + "', newpin3='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin3")).Text + "', newpin4='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin4")).Text + "', newpin5='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin5")).Text + "', newpin6='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin6")).Text + "', newpin7='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin7")).Text + "', newpin8='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin8")).Text + "',village='OLD',flag='O'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and pin='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin")).Text + "' and pin1='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin1")).Text + "' and pin2='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin2")).Text + "' and pin3='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin3")).Text + "' and pin4='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin4")).Text + "' and pin5='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin5")).Text + "' and pin6='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin6")).Text + "' and pin7='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin7")).Text + "' and pin8='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin8")).Text + "'", ref dbCommand);
                                        }
                                        else
                                        {
                                            //  tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "newpin='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin")).Text + "', newpin1='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin1")).Text + "', newpin2='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin2")).Text + "', newpin3='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin3")).Text + "', newpin4='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin4")).Text + "', newpin5='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin5")).Text + "', newpin6='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin6")).Text + "', newpin7='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin7")).Text + "', newpin8='" + ((TextBox)grdoldpin.Rows[i].FindControl("ovnewpin8")).Text + "',village='OLD'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and pin='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin")).Text + "' and pin1='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin1")).Text + "' and pin2='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin2")).Text + "' and pin3='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin3")).Text + "' and pin4='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin4")).Text + "' and pin5='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin5")).Text + "' and pin6='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin6")).Text + "' and pin7='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin7")).Text + "' and pin8='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin8")).Text + "'", ref dbCommand);
                                            tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "village='OLD'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and pin='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin")).Text + "' and pin1='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin1")).Text + "' and pin2='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin2")).Text + "' and pin3='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin3")).Text + "' and pin4='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin4")).Text + "' and pin5='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin5")).Text + "' and pin6='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin6")).Text + "' and pin7='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin7")).Text + "' and pin8='" + ((Label)grdoldpin.Rows[i].FindControl("ovoldpin8")).Text + "'", ref dbCommand);
                                        }

                                        btnpinchange.Enabled = true;
                                       
                                   
                                }
                                //else
                                //{
                                //    string popupScript = "<script language='javascript'>alert('Please Dont Enter Blank New Survey Number..!!! ');</script>";
                                //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                //    btnpinchange.Enabled = true;
                                //    return;
                                //}
                            }

                            dbTransaction.Commit();
                         

                            //DataSet dscountpins = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode,ccode_new,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD' ", "");

                            //DataSet dscountnewpins = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode,ccode_new,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD' ", "");

                            //int countpins = dscountpins.Tables[0].Rows.Count;
                            //int countnewpins = dscountnewpins.Tables[0].Rows.Count;

                            //if (countpins != countnewpins)
                            //{
                            //    string popupScript12 = "<script language='javascript'>alert('सर्व्हे क्रमांक बदलताना आपण Duplicate सर्व्हे क्रमांक भरला आहे.कृपया Duplicate सर्व्हे क्रमांकाची दुरुस्ती करा..!!! ');</script>";
                            //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript12);

                            //    pnloldvillage.Visible = true;
                            //    grdoldpin.Visible = true;
                            //    pnlchngpin.Visible = true;

                            //   // DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='f' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='OLD' or village='')) ", "");

                            //    DataSet ds_oldpin = new DataSet();
                            //    if (Session["dsnotcorrectold"] == null)
                            //    {
                            //        ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='f' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and flag<>'O' and (village='OLD' or village='')) ", "");
                            //    }
                            //    else
                            //    {
                            //        ds_oldpin = (DataSet)Session["dsnotcorrectold"];
                            //    }

                            //    if (ds_oldpin != null && ds_oldpin.Tables.Count > 0 && ds_oldpin.Tables[0].Rows.Count > 0)
                            //    {
                            //        grdoldpin.DataSource = ds_oldpin;
                            //        grdoldpin.DataBind();
                            //    }
                            //}
                            //else
                            {
                                Session["dsnotcorrectold"] = null;
                                string popupScript1 = "<script language='javascript'>alert('सर्व्हे क्रमांक बदलले आहेत');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                            }
                          
                         
                    }
                    catch (Exception ex)
                    {
                        ExceptionHandling excpt = new ExceptionHandling();
                        if (Session["UserName"] != null)
                             Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        else
                             Session["Error"] = excpt.Setex(ex, page_name, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                }
            }
        }
    }
    protected void btnshowsurvey_Click(object sender, EventArgs e)
    {
        showsurveytoggle();
        allchange();
        btnwadideal.Enabled = false;
        btnmainsave.Enabled = false;
        pnlconfirm.Visible = false;
        
        //ds_show = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi as a  left join " + (string)Session["SchemaName"] + ".survey_no_assign as b  on a.ccode=b.ccode and a.mut_no=b.mut_no and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "(CASE WHEN a.movepin='t' THEN 'होय' WHEN a.movepin='f' THEN 'नाही' END)as movepin,(CASE WHEN a.updatepin='t' THEN 'होय ' WHEN a.updatepin='f' THEN 'नाही' END)as updatepin,a.mut_no,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, trim(trailing '/' FROM  a.pin || '/' || a.pin1 || '/' || a.pin2 || '/' || a.pin3 ||'/' || a.pin4 || '/' ||a.pin5 || '/' ||a.pin6 || '/' ||a.pin7|| '/' ||a.pin8)  as SurveyNo ,(CASE WHEN trim(trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) IS NULL THEN 'Not Available' ELSE trim( trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) END) as NewSurveyNo,b.newpin as newpin,b.newpin1 as newpin1,b.newpin2 as newpin2,b.newpin3 as newpin3,b.newpin4 as newpin4,b.newpin5 as newpin5,b.newpin6 as newpin6,b.newpin7 as newpin7,b.newpin8 as newpin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "'and a.mut_no='" + txtmutno.Text + "'", "");
        //multideal
        //ds_show = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi as a  left join " + (string)Session["SchemaName"] + ".survey_no_assign as b  on a.ccode=b.ccode and a.mut_no=b.mut_no and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "(CASE WHEN a.movepin='t' THEN 'होय' WHEN a.movepin='f' THEN 'नाही' END)as movepin,(CASE WHEN a.updatepin='t' THEN 'होय ' WHEN a.updatepin='f' THEN 'नाही' END)as updatepin,a.mut_no,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, trim(trailing '/' FROM  a.pin || '/' || a.pin1 || '/' || a.pin2 || '/' || a.pin3 ||'/' || a.pin4 || '/' ||a.pin5 || '/' ||a.pin6 || '/' ||a.pin7|| '/' ||a.pin8)  as SurveyNo ,(CASE WHEN trim(trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) IS NULL THEN 'Not Available' ELSE trim( trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) END) as NewSurveyNo,b.newpin as newpin,b.newpin1 as newpin1,b.newpin2 as newpin2,b.newpin3 as newpin3,b.newpin4 as newpin4,b.newpin5 as newpin5,b.newpin6 as newpin6,b.newpin7 as newpin7,b.newpin8 as newpin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "'and a.mut_no='" + txtmutno.Text + "'and b.ccode_new IS NULL", "");
            ds_show = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi as a  left join " + (string)Session["SchemaName"] + ".survey_no_assign as b  on a.ccode=b.ccode and a.mut_no=b.mut_no and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "(CASE WHEN a.movepin='t' THEN 'होय' WHEN a.movepin='f' THEN 'नाही' END)as movepin,(CASE WHEN a.updatepin='t' THEN 'होय ' WHEN a.updatepin='f' THEN 'नाही' END)as updatepin,a.mut_no,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, trim(trailing '/' FROM  a.pin || '/' || a.pin1 || '/' || a.pin2 || '/' || a.pin3 ||'/' || a.pin4 || '/' ||a.pin5 || '/' ||a.pin6 || '/' ||a.pin7|| '/' ||a.pin8)  as SurveyNo ,(CASE WHEN trim(trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) IS NULL THEN 'Not Available' ELSE trim( trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) END) as NewSurveyNo,b.newpin as newpin,b.newpin1 as newpin1,b.newpin2 as newpin2,b.newpin3 as newpin3,b.newpin4 as newpin4,b.newpin5 as newpin5,b.newpin6 as newpin6,b.newpin7 as newpin7,b.newpin8 as newpin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "'and a.mut_no='" + txtmutno.Text + "' and b.ccode_new IS NULL", "");

            if (ds_show == null || ds_show.Tables.Count == null || ds_show.Tables[0].Rows.Count == 0)
            ds_show = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi as a  left join " + (string)Session["SchemaName"] + ".survey_no_assign as b  on a.ccode=b.ccode and a.mut_no=b.mut_no and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "(CASE WHEN a.movepin='t' THEN 'होय' WHEN a.movepin='f' THEN 'नाही' END)as movepin,(CASE WHEN a.updatepin='t' THEN 'होय ' WHEN a.updatepin='f' THEN 'नाही' END)as updatepin,a.mut_no,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, trim(trailing '/' FROM  a.pin || '/' || a.pin1 || '/' || a.pin2 || '/' || a.pin3 ||'/' || a.pin4 || '/' ||a.pin5 || '/' ||a.pin6 || '/' ||a.pin7|| '/' ||a.pin8)  as SurveyNo ,(CASE WHEN trim(trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) IS NULL THEN 'Not Available' ELSE trim( trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) END) as NewSurveyNo,b.newpin as newpin,b.newpin1 as newpin1,b.newpin2 as newpin2,b.newpin3 as newpin3,b.newpin4 as newpin4,b.newpin5 as newpin5,b.newpin6 as newpin6,b.newpin7 as newpin7,b.newpin8 as newpin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "'and a.mut_no='" + txtmutno.Text + "' and b.temppin=''", "");           

            if (ds_show.Tables[0].Rows.Count > 0)
            {
                ViewState["dt"] = ds_show.Tables[0];
                grdshowsurvey.DataSource = ds_show;
                grdshowsurvey.DataBind();

                
                btnpinchange.Enabled = true;
                btnshowsurvey.Enabled = false;
                btnnewvillage.Enabled = false;
                btnsavenewvillage.Visible = false;

              //  string popupScript = "<script language='javascript'>alert('आपणास नवीन गाव निवडल्या नंतर सर्व सर्व्हे क्रमांक दिसतील ....!!! ');</script>";
              //  ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }
            else
            {
                btnpinchange.Enabled = false;
                btnnewvillage.Enabled = false;
                btnsavenewvillage.Visible = false;
                string popupScript = "<script language='javascript'>alert('सर्व्हे क्रमांक निवडलेले नाहीत ');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

            btnpinsel.Enabled = true;
            btnnewvillage.Enabled = true;

    }
    //protected void btnshowchsurvey_Click(object sender, EventArgs e)
    //{

    //    showsurveytoggle();
    //    allchange();
    //    btnwadideal.Enabled = false;
    //    btnmainsave.Enabled = false;

    //    //ds_show = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi as a  left join " + (string)Session["SchemaName"] + ".survey_no_assign as b  on a.ccode=b.ccode and a.mut_no=b.mut_no and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "(CASE WHEN a.movepin='t' THEN 'होय' WHEN a.movepin='f' THEN 'नाही' END)as movepin,(CASE WHEN a.updatepin='t' THEN 'होय ' WHEN a.updatepin='f' THEN 'नाही' END)as updatepin,a.mut_no,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, trim(trailing '/' FROM  a.pin || '/' || a.pin1 || '/' || a.pin2 || '/' || a.pin3 ||'/' || a.pin4 || '/' ||a.pin5 || '/' ||a.pin6 || '/' ||a.pin7|| '/' ||a.pin8)  as SurveyNo ,(CASE WHEN trim(trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) IS NULL THEN 'Not Available' ELSE trim( trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) END) as NewSurveyNo,b.newpin as newpin,b.newpin1 as newpin1,b.newpin2 as newpin2,b.newpin3 as newpin3,b.newpin4 as newpin4,b.newpin5 as newpin5,b.newpin6 as newpin6,b.newpin7 as newpin7,b.newpin8 as newpin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "'and a.mut_no='" + txtmutno.Text + "'", "");
    //    //multideal
    //    //ds_show = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi as a  left join " + (string)Session["SchemaName"] + ".survey_no_assign as b  on a.ccode=b.ccode and a.mut_no=b.mut_no and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "(CASE WHEN a.movepin='t' THEN 'होय' WHEN a.movepin='f' THEN 'नाही' END)as movepin,(CASE WHEN a.updatepin='t' THEN 'होय ' WHEN a.updatepin='f' THEN 'नाही' END)as updatepin,a.mut_no,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, trim(trailing '/' FROM  a.pin || '/' || a.pin1 || '/' || a.pin2 || '/' || a.pin3 ||'/' || a.pin4 || '/' ||a.pin5 || '/' ||a.pin6 || '/' ||a.pin7|| '/' ||a.pin8)  as SurveyNo ,(CASE WHEN trim(trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) IS NULL THEN 'Not Available' ELSE trim( trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) END) as NewSurveyNo,b.newpin as newpin,b.newpin1 as newpin1,b.newpin2 as newpin2,b.newpin3 as newpin3,b.newpin4 as newpin4,b.newpin5 as newpin5,b.newpin6 as newpin6,b.newpin7 as newpin7,b.newpin8 as newpin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "'and a.mut_no='" + txtmutno.Text + "'and b.ccode_new IS NULL", "");
    //    ds_show = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi as a  left join " + (string)Session["SchemaName"] + ".survey_no_assign as b  on a.ccode=b.ccode and a.mut_no=b.mut_no and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "(CASE WHEN a.movepin='t' THEN 'होय' WHEN a.movepin='f' THEN 'नाही' END)as movepin,(CASE WHEN a.updatepin='t' THEN 'होय ' WHEN a.updatepin='f' THEN 'नाही' END)as updatepin,a.mut_no,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, trim(trailing '/' FROM  a.pin || '/' || a.pin1 || '/' || a.pin2 || '/' || a.pin3 ||'/' || a.pin4 || '/' ||a.pin5 || '/' ||a.pin6 || '/' ||a.pin7|| '/' ||a.pin8)  as SurveyNo ,(CASE WHEN trim(trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) IS NULL THEN 'Not Available' ELSE trim( trailing '/' FROM b.newpin||'/'||b.newpin1||'/'||b.newpin2||'/'||b.newpin3||'/'||b.newpin4||'/'||b.newpin5||'/'||b.newpin6||'/'||b.newpin7||'/'||b.newpin8) END) as NewSurveyNo,b.newpin as newpin,b.newpin1 as newpin1,b.newpin2 as newpin2,b.newpin3 as newpin3,b.newpin4 as newpin4,b.newpin5 as newpin5,b.newpin6 as newpin6,b.newpin7 as newpin7,b.newpin8 as newpin8", "a.ccode='" + Convert.ToString(Session["ccode"]) + "'and a.mut_no='" + txtmutno.Text + "' and temppin=''", "");
    //    if (ds_show.Tables[0].Rows.Count > 0)
    //    {
    //        ViewState["dt"] = ds_show.Tables[0];
    //        grdshowsurvey.DataSource = ds_show;
    //        grdshowsurvey.DataBind();
    //    }
    //    else
    //    {
    //        string popupScript = "<script language='javascript'>alert('सर्व्हे क्रमांक निवडलेले नाहीत ');</script>";
    //        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //    }
    //    btnpinchange.Enabled = true;
    //}
    protected void grdshowsurvey_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int index = Convert.ToInt32(e.RowIndex);

        DataTable dt = ViewState["dt"] as DataTable;
       
         string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
       // int tempint = 0;
        //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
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
                        objclscommonfun.funDeleteRecord((string)Session["DatabaseName"],(string)Session["SchemaName"] + ".temp_wadi","ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and pin='"+ dt.Rows[index]["pin"]+"'and pin1='"+ dt.Rows[index]["pin1"]+"'and pin2='"+ dt.Rows[index]["pin2"]+"'and pin3='"+ dt.Rows[index]["pin3"]+"'and pin4='"+ dt.Rows[index]["pin4"]+"'and pin5='"+ dt.Rows[index]["pin5"]+"'and pin6='"+ dt.Rows[index]["pin6"]+"'and pin7='"+ dt.Rows[index]["pin7"]+"'and pin8='"+ dt.Rows[index]["pin8"]+"'",ref dbCommand);
                        objclscommonfun.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and pin='" + dt.Rows[index]["pin"] + "'and pin1='" + dt.Rows[index]["pin1"] + "'and pin2='" + dt.Rows[index]["pin2"] + "'and pin3='" + dt.Rows[index]["pin3"] + "'and pin4='" + dt.Rows[index]["pin4"] + "'and pin5='" + dt.Rows[index]["pin5"] + "'and pin6='" + dt.Rows[index]["pin6"] + "'and pin7='" + dt.Rows[index]["pin7"] + "'and pin8='" + dt.Rows[index]["pin8"] + "'", ref dbCommand);

                        dbTransaction.Commit();
                     }
                    catch (Exception ex)
                    {
                        ExceptionHandling excpt = new ExceptionHandling();
                        if (Session["UserName"] != null)
                             Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        else
                             Session["Error"] = excpt.Setex(ex, page_name, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                        string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                }
            }
        }
        dt.Rows[index].Delete();
        dt.AcceptChanges();
        grdshowsurvey.DataSource = dt;
        grdshowsurvey.DataBind();

        btnpinchange.Enabled = true;
        }
    protected void grdshowsurvey_SelectedIndexChanged(object sender, EventArgs e)
{

}


    protected void btnmainsave_Click(object sender, EventArgs e)
    {
        //string userExist = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
        //if (Convert.ToUInt32(userExist) == 0)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);
        //    return;s
        //}
        if (Request.Form["confirm_value"] == "Yes")
        {
            int cnt_clone = 0;
            DataSet ds_khata_no_type = new DataSet();
            DataTable dtPins = CreateSellerTable();
            DataSet ds = new DataSet();
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            int tempint = 0;
            //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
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
                                 
                            //tempint=objclscommonfun.funDeleteRecord((string)Session["DatabaseName"],(string)Session["SchemaName"] + ".mut_kharedi", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'",ref dbCommand);
                            //tempint = objclscommonfun.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_seller", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'", ref dbCommand);
                            //tempint = objclscommonfun.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'", ref dbCommand);
                            //tempint = objclscommonfun.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'", ref dbCommand);
                            //tempint = objclscommonfun.funDeleteRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'", ref dbCommand);
                          
                            string dtmutdate = objclscommonfun.ConvertDateToddMMyyyyFormat(Session["mutdate"].ToString());

                            //tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister", "ccode, mut_no, mut_date, mut_type, mut_name, mut_status_code,talathi_id", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + dtmutdate + "','" + Int32.Parse(Session["mutype"].ToString()) + "','" + Session["MutName"].ToString() + "','1','" + (string)Session["UserName"] + "'", ref dbCommand);
                            //multideal
                            DataSet ds_all_survey = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'", "");
                            DataSet ds_old_survey = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD' ", "");
                            DataSet ds_new_survey = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW' ", "");

                          
                            ////temppin change

                            int temppin = 0;
                            string temppinmax = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "max(temppin)", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                            if (temppinmax != "")
                            {
                                temppin = Convert.ToInt32(temppinmax) + 1;
                            }
                            else
                            {
                                //old code
                                //temppin = 100000;

                                //new code
                                int tempPinValue = 10000000;
                                int cnt = 0;
                                while (cnt == 0)
                                {
                                    cnt = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(tempPinValue) + "'", "");
                                    if (cnt == 0)
                                    {
                                        temppin = tempPinValue;
                                        break;
                                    }
                                    else
                                    {
                                        temppin = tempPinValue + 1000;
                                        tempPinValue = temppin;
                                        cnt++;
                                    }
                                }
                                //new code
                            }

                            DataSet ds_all_survey_temppin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and temppin=''", "");
                            for (int i = 0; i < ds_all_survey_temppin.Tables[0].Rows.Count; i++)
                            {
                                temppin = temppin + 1;
                                tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "temppin='" + Convert.ToString(temppin) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and  pin='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin"] + "' and  pin1='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin1"] + "' and  pin2='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin2"] + "' and  pin3='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin3"] + "' and  pin4='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin4"] + "' and  pin5='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin5"] + "' and  pin6='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin6"] + "' and  pin7='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin7"] + "' and  pin8='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin8"] + "'", ref dbCommand);
                            }                           
                            ////temppin change

                            //temppin change                            
                            //int temppin = 0;
                            //string temppinmax = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "max(temppin)", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                            //if (temppinmax != "")
                            //{
                            //    temppin = Convert.ToInt32(temppinmax) + 1;
                            //}
                            //else
                            //{
                            //    int tempPinValue = 100000;
                            //    int cnt = 0;
                            //    while (cnt == 0)
                            //    {
                            //        cnt = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(tempPinValue) + "'", "");
                            //        if (cnt == 0)
                            //        {
                            //            temppin = tempPinValue;
                            //            break;
                            //        }
                            //        else
                            //        {
                            //            temppin = tempPinValue + 1000;
                            //            tempPinValue = temppin;
                           //             cnt++;
                            //        }
                            //    }
                            //}
                            //DataSet ds_all_survey_temppin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'", "");
                            //for (int i = 0; i < ds_all_survey_temppin.Tables[0].Rows.Count; i++)
                            //{
                            //    temppin = temppin + 1;
                            //    tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "temppin='" + Convert.ToString(temppin) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and  pin='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin"] + "' and  pin1='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin1"] + "' and  pin2='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin2"] + "' and  pin3='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin3"] + "' and  pin4='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin4"] + "' and  pin5='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin5"] + "' and  pin6='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin6"] + "' and  pin7='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin7"] + "' and  pin8='" + ds_all_survey_temppin.Tables[0].Rows[i]["pin8"] + "'", ref dbCommand);
                            //}
                            //temppin change

                            //update ccode_new later
                          //  tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "ccode_new='" + Convert.ToString(Session["NewCcode"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and ccode_new IS NULL", ref dbCommand);
                            //  tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode_new='" + Convert.ToString(Session["NewCcode"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and ccode_new IS NULL", ref dbCommand);
                            //new changes ccode_new of old n new village updated here
                            //multideal
                           // tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode_new='" + Convert.ToString(Session["ccode"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and village='OLD' and ccode_new IS NULL", ref dbCommand);
                           // tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode_new='" + Convert.ToString(Session["NewCcode"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and village='NEW' and ccode_new IS NULL", ref dbCommand);


                            if (ds_new_survey.Tables.Count > 0 && ds_new_survey.Tables[0].Rows.Count > 0 && ds_new_survey != null)
                            {
                                for (int i = 0; i < ds_new_survey.Tables[0].Rows.Count; i++)
                                {
                                    tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_seller", "ccode, mut_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ds_new_survey.Tables[0].Rows[i]["pin"] + "','" + ds_new_survey.Tables[0].Rows[i]["pin1"] + "','" + ds_new_survey.Tables[0].Rows[i]["pin2"] + "','" + ds_new_survey.Tables[0].Rows[i]["pin3"] + "','" + ds_new_survey.Tables[0].Rows[i]["pin4"] + "','" + ds_new_survey.Tables[0].Rows[i]["pin5"] + "','" + ds_new_survey.Tables[0].Rows[i]["pin6"] + "','" + ds_new_survey.Tables[0].Rows[i]["pin7"] + "','" + ds_new_survey.Tables[0].Rows[i]["pin8"] + "'", ref dbCommand);
                                    tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "ccode,address, mut_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "'" + Convert.ToString(Session["NewCcode"]) + "','NEW VILLAGE','" + txtmutno.Text + "','" + ds_new_survey.Tables[0].Rows[i]["newpin"] + "','" + ds_new_survey.Tables[0].Rows[i]["newpin1"] + "','" + ds_new_survey.Tables[0].Rows[i]["newpin2"] + "','" + ds_new_survey.Tables[0].Rows[i]["newpin3"] + "','" + ds_new_survey.Tables[0].Rows[i]["newpin4"] + "','" + ds_new_survey.Tables[0].Rows[i]["newpin5"] + "','" + ds_new_survey.Tables[0].Rows[i]["newpin6"] + "','" + ds_new_survey.Tables[0].Rows[i]["newpin7"] + "','" + ds_new_survey.Tables[0].Rows[i]["newpin8"] + "'", ref dbCommand);

                                    ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,(khata_no::int) as khata_no,fname,mname,lname,topan_name,total_area_h,assessment,anne::int,pai::int,potkharaba,usrno,numeric_pin", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and pin='" + ds_new_survey.Tables[0].Rows[i]["pin"] + "'and pin1='" + ds_new_survey.Tables[0].Rows[i]["pin1"] + "' and pin2='" + ds_new_survey.Tables[0].Rows[i]["pin2"] + "' and pin3='" + ds_new_survey.Tables[0].Rows[i]["pin3"] + "' and pin4='" + ds_new_survey.Tables[0].Rows[i]["pin4"] + "' and pin5='" + ds_new_survey.Tables[0].Rows[i]["pin5"] + "' and pin6='" + ds_new_survey.Tables[0].Rows[i]["pin6"] + "' and pin7='" + ds_new_survey.Tables[0].Rows[i]["pin7"] + "' and pin8='" + ds_new_survey.Tables[0].Rows[i]["pin8"] + "'  and khata_no<>'500001' and fname||mname||lname <>'हा ७/१२ बंद झाला आहे'", "numeric_pin,khata_no::int,usrno");


                                    //DataSet ds_khta_no_survey = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "distinct khata_no::int", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + ds_new_survey.Tables[0].Rows[i]["pin"] + "'and pin1='" + ds_new_survey.Tables[0].Rows[i]["pin1"] + "'and pin2='" + ds_new_survey.Tables[0].Rows[i]["pin2"] + "'and pin3='" + ds_new_survey.Tables[0].Rows[i]["pin3"] + "'and pin4='" + ds_new_survey.Tables[0].Rows[i]["pin4"] + "'and pin6='" + ds_new_survey.Tables[0].Rows[i]["pin6"] + "'and pin7='" + ds_new_survey.Tables[0].Rows[i]["pin7"] + "'and pin8='" + ds_new_survey.Tables[0].Rows[i]["pin8"] + "'and khata_no<>'500001' and fname||mname||lname <>'हा ७/१२ बंद झाला आहे'", "khata_no::int");
                                    //if (ds_khta_no_survey != null && ds_khta_no_survey.Tables.Count > 0)
                                    //{
                                    //    foreach (DataRow dr_ds_khta_no_survey in ds_khta_no_survey.Tables[0].Rows)
                                    //    {
                                    //        DataSet ds_khata_no_khata_type = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".holder_detail", " distinct khata_no::int,khata_type", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and khata_no='" + dr_ds_khta_no_survey["khata_no"].ToString() + "'", "khata_no::int");
                                    //        if (cnt_clone == 0)
                                    //        {
                                    //            ds_khata_no_type = ds_khata_no_khata_type.Clone();
                                    //            cnt_clone = 1;
                                    //        }
                                    //        ds_khata_no_type.Merge(ds_khata_no_khata_type);
                                    //    }
                                    //}

                                }
                                if (ds != null && ds.Tables.Count > 0)
                                {
                                    foreach (DataRow dRow in ds.Tables[0].Rows)
                                    {
                                        DataRow dr = dtPins.NewRow();
                                        dr["pin"] = dRow["pin"];
                                        dr["pin1"] = dRow["pin1"];
                                        dr["pin2"] = dRow["pin2"];
                                        dr["pin3"] = dRow["pin3"];
                                        dr["pin4"] = dRow["pin4"];
                                        dr["pin5"] = dRow["pin5"];
                                        dr["pin6"] = dRow["pin6"];
                                        dr["pin7"] = dRow["pin7"];
                                        dr["pin8"] = dRow["pin8"];
                                        dr["SurveyNo"] = dRow["SurveyNo"];
                                        dr["khata_no"] = dRow["khata_no"];
                                        dr["fname"] = dRow["fname"];
                                        dr["mname"] = dRow["mname"];
                                        dr["lname"] = dRow["lname"];
                                        dr["topan_name"] = dRow["topan_name"];
                                        dr["total_area_h"] = dRow["total_area_h"];
                                        dr["assessment"] = dRow["assessment"];
                                        dr["anne"] = dRow["anne"];
                                        dr["pai"] = dRow["pai"];
                                        dr["potkharaba"] = dRow["potkharaba"];
                                        dr["usrno"] = dRow["usrno"];
                                        dr["new_khata_no"] = ""; // by Ar on 08May14
                                        ////dr["new_khata_no"] = ""; // by Ar on 05May14
                                        //// dr["new_khata_no"] = dRow["khata_no"]; // by Ar on 08May14
                                        dtPins.Rows.Add(dr);
                                    }
                                }
                                //if (ds_khata_no_type != null && ds_khata_no_type.Tables.Count > 0)
                                //{
                                //   // select max(khata_no) from mhrorpal_wad.form7_khata where ccode='272100060269711000' 
                                //    //newcode tempkhatano
                                //    int temp_khatano = 0;
                                //    string temp_knoexist = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".khata_no_asign", "max(temp_khatano)", "ccode_new='" + Convert.ToString(Session["NewCcode"]) + "'", "");

                                //    if (temp_knoexist != "")
                                //    {
                                //        temp_khatano = Convert.ToInt32(temp_knoexist) + 1;
                                //    }
                                //    else
                                //    {
                                //        string temp_kno = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "max(khata_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                                //        temp_khatano = Convert.ToInt32(temp_kno) + 1000;
                                //    }

                                //    string fname = "";

                                //    foreach (DataRow dr_ds_khata_no_type in ds_khata_no_type.Tables[0].Rows)
                                //    {

                                //        fname = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", "fname", "khata_no='" + dr_ds_khata_no_type["khata_no"].ToString() + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "fname limit 1");
                                //      //  temp_khatano = Convert.ToInt32(dr_ds_khata_no_type["khata_no"].ToString()) + tempkno;
                                //        tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".khata_no_asign", "mut_no,ccode_old,ccode_new,khata_no_old,khata_type,fname,temp_khatano", "'" + txtmutno.Text + "','" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(Session["NewCcode"]) + "','" + dr_ds_khata_no_type["khata_no"].ToString() + "','" + dr_ds_khata_no_type["khata_type"] + "','" + fname.Trim() + "','" + temp_khatano + "'");
                                //        temp_khatano = temp_khatano + 1; 

                                //    }
                                //    //newcode
                                //}
                                //int max_khata_no_new = 1;

                                //DataSet ds_khata_no_assign = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".khata_no_asign", "distinct khata_no_old ,khata_no_new,khata_type,fname", "ccode_old = '" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "'", "khata_type,fname");
                                //if (ds_khata_no_assign != null && ds_khata_no_assign.Tables.Count > 0)
                                //{
                                //    foreach (DataRow dr_ds_khata_no_assign in ds_khata_no_assign.Tables[0].Rows)
                                //    {
                                //        tempint = objclscommonfun.funUpdateValue1((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".khata_no_asign", "khata_no_new='" + max_khata_no_new + "'", "ccode_old='" + Convert.ToString(Session["ccode"]) + "' and khata_no_old='" + dr_ds_khata_no_assign["khata_no_old"] + "'  and mut_no='" + txtmutno.Text + "'");
                                //        max_khata_no_new = max_khata_no_new + 1;
                                //    }
                                //}
                            }
                            if (ds_old_survey.Tables.Count > 0 && ds_old_survey.Tables[0].Rows.Count > 0 && ds_old_survey != null)
                            {
                                for (int i = 0; i < ds_old_survey.Tables[0].Rows.Count; i++)
                                {
                                    tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_seller", "ccode, mut_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ds_old_survey.Tables[0].Rows[i]["pin"] + "','" + ds_old_survey.Tables[0].Rows[i]["pin1"] + "','" + ds_old_survey.Tables[0].Rows[i]["pin2"] + "','" + ds_old_survey.Tables[0].Rows[i]["pin3"] + "','" + ds_old_survey.Tables[0].Rows[i]["pin4"] + "','" + ds_old_survey.Tables[0].Rows[i]["pin5"] + "','" + ds_old_survey.Tables[0].Rows[i]["pin6"] + "','" + ds_old_survey.Tables[0].Rows[i]["pin7"] + "','" + ds_old_survey.Tables[0].Rows[i]["pin8"] + "'", ref dbCommand);
                                    tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "ccode,address, mut_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "'" + Convert.ToString(Session["ccode"]) + "','OLD VILLAGE','" + txtmutno.Text + "','" + ds_old_survey.Tables[0].Rows[i]["newpin"] + "','" + ds_old_survey.Tables[0].Rows[i]["newpin1"] + "','" + ds_old_survey.Tables[0].Rows[i]["newpin2"] + "','" + ds_old_survey.Tables[0].Rows[i]["newpin3"] + "','" + ds_old_survey.Tables[0].Rows[i]["newpin4"] + "','" + ds_old_survey.Tables[0].Rows[i]["newpin5"] + "','" + ds_old_survey.Tables[0].Rows[i]["newpin6"] + "','" + ds_old_survey.Tables[0].Rows[i]["newpin7"] + "','" + ds_old_survey.Tables[0].Rows[i]["newpin8"] + "'", ref dbCommand);
                                }
                            }
                            if (ds_all_survey.Tables.Count > 0 && ds_all_survey.Tables[0].Rows.Count > 0 && ds_all_survey != null)
                            {
                                for (int i = 0; i < ds_all_survey.Tables[0].Rows.Count; i++)
                                {
                                    tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode, mut_no,pin, pin1, pin2, pin3, pin4,pin5, pin6, pin7, pin8,or_code3", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','" + ds_all_survey.Tables[0].Rows[i]["pin"] + "','" + ds_all_survey.Tables[0].Rows[i]["pin1"] + "','" + ds_all_survey.Tables[0].Rows[i]["pin2"] + "','" + ds_all_survey.Tables[0].Rows[i]["pin3"] + "','" + ds_all_survey.Tables[0].Rows[i]["pin4"] + "','" + ds_all_survey.Tables[0].Rows[i]["pin5"] + "','" + ds_all_survey.Tables[0].Rows[i]["pin6"] + "','" + ds_all_survey.Tables[0].Rows[i]["pin7"] + "','" + ds_all_survey.Tables[0].Rows[i]["pin8"] + "','63'", ref dbCommand);
                                }
                            }

                            string deal = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "deal_text", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "'", "");
                            if (deal == "")
                            {
                                tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,deal_text", "'" + Convert.ToString(Session["ccode"]) + "','" + ds_all_survey.Tables[0].Rows[0]["pin"] + "','" + ds_all_survey.Tables[0].Rows[0]["pin1"] + "','" + ds_all_survey.Tables[0].Rows[0]["pin2"] + "','" + ds_all_survey.Tables[0].Rows[0]["pin3"] + "','" + ds_all_survey.Tables[0].Rows[0]["pin4"] + "','" + ds_all_survey.Tables[0].Rows[0]["pin5"] + "','" + ds_all_survey.Tables[0].Rows[0]["pin6"] + "','" + ds_all_survey.Tables[0].Rows[0]["pin7"] + "','" + ds_all_survey.Tables[0].Rows[0]["pin8"] + "','" + txtmutno.Text + "','" + Convert.ToString(Session["Deal"]) + "'", ref dbCommand);
                            }
                            else
                            {
                                tempint = objclscommonfun.funUpdateValue1((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_deal", "deal_text='" + Convert.ToString(Session["Deal"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "'");
                            }

                            string mutno = objclscommonfun.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

                            if (Convert.ToInt32(txtmutno.Text) > Convert.ToInt32(mutno))
                            {
                                int flag1 = objclscommonfun.funUpdateValue1((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no='" + txtmutno.Text + "'", "ccode='" + (string)Session["ccode"] + "'");
                            }

                            dbTransaction.Commit();
                            string popupScript = "<script language='javascript'>alert('फेरफार साठवला आहे');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            btnwadideal.Enabled = false;
                            btndealinfo.Enabled = false;
                            btnnewvillage.Enabled = false;
                            btnpinchange.Enabled = false;
                            btnshowsurvey.Enabled = false;
                         //   btnshowchsurvey.Enabled = false;
                            btnpinsel.Enabled = false;
                            pnldeal.Visible = false;
                            lblwadimut.Visible = false;
                            ddlolmutno.Visible = false;

                        }
                        catch (NpgsqlException x)
                        {
                            if (x.Code == "55P03")
                            {
                                string popupScript = "<script language='javascript'>alert('* सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                            else
                            {                             
                                string popupScript = "<script language='javascript'>alert('" + x.Message.Replace("'", " ") + "' );</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }

                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                            if (Session["UserName"] != null)
                                error = excpt.Setex(x, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
                            else
                                error = excpt.Setex(x, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + x.TargetSite.Name + "#" + x.StackTrace.Substring(x.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);


                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                 Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                 Session["Error"] = excpt.Setex(ex, page_name, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }
                    }
                }
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('फेरफार अदयाप साठवला नाही आपण योग्य ते बदल करू शकता');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
        //clear cache
        HttpContext.Current.Cache.Remove("Villages");
       // Cache[Convert.ToString(Session["UserName"]) + "Villages"] = null;
    }
    protected void btnchngcomplete_Click(object sender, EventArgs e)
    {

        //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
        //int tempint = 0;
        ////string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
        //using (DbConnection connection = new NpgsqlConnection(_connectionString))
        //{
        //    connection.Open();
        //    DbTransaction dbTransaction;
        //    using (dbTransaction = connection.BeginTransaction())
        //    {
        //        DbCommand dbCommand;
        //        using (dbCommand = connection.CreateCommand())
        //        {
        //            dbCommand.Transaction = dbTransaction;
        //            dbCommand.CommandType = CommandType.StoredProcedure;
        //            //-----
        //            try
        //            {
        //                string count = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "");
        //                if (Convert.ToInt32(count) == 0)
        //                {
        //                    DataSet ds_remain = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "");

        //                    if (ds_remain != null && ds_remain.Tables[0].Rows.Count > 0 && ds_remain.Tables.Count > 0)
        //                    {
        //                        for (int i = 0; i < ds_remain.Tables[0].Rows.Count; i++)
        //                        {
        //                            tempint = objclscommonfun.funInserSingleRecord((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode, mut_no, village, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, newpin, newpin1, newpin2, newpin3, newpin4, newpin5, newpin6, newpin7, newpin8", "'" + Convert.ToString(Session["ccode"]) + "','" + txtmutno.Text + "','NEW','" + ds_remain.Tables[0].Rows[i]["pin"] + "','" + ds_remain.Tables[0].Rows[i]["pin1"] + "','" + ds_remain.Tables[0].Rows[i]["pin2"] + "','" + ds_remain.Tables[0].Rows[i]["pin3"] + "','" + ds_remain.Tables[0].Rows[i]["pin4"] + "','" + ds_remain.Tables[0].Rows[i]["pin5"] + "','" + ds_remain.Tables[0].Rows[i]["pin6"] + "','" + ds_remain.Tables[0].Rows[i]["pin7"] + "','" + ds_remain.Tables[0].Rows[i]["pin8"] + "','" + ds_remain.Tables[0].Rows[i]["pin"] + "','" + ds_remain.Tables[0].Rows[i]["pin1"] + "','" + ds_remain.Tables[0].Rows[i]["pin2"] + "','" + ds_remain.Tables[0].Rows[i]["pin3"] + "','" + ds_remain.Tables[0].Rows[i]["pin4"] + "','" + ds_remain.Tables[0].Rows[i]["pin5"] + "','" + ds_remain.Tables[0].Rows[i]["pin6"] + "','" + ds_remain.Tables[0].Rows[i]["pin7"] + "','" + ds_remain.Tables[0].Rows[i]["pin8"] + "'", ref dbCommand);
        //                        }
        //                    }
        //                    dbTransaction.Commit();
        //                }
        //                else
        //                {
        //                    string popupScript = "<script language='javascript'>alert('अद्याप असे सर्व्हे शिल्लक आहेत जे सर्व्हे क्रमांक बदलण्यासाठी निवडले आहेत परंतु बदलेले नाहीत. अधिक माहिती साठी वाडी विभाजन स्तिथी दर्शक तक्ता पहा ');</script>";
        //                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                ExceptionHandling excpt = new ExceptionHandling();
        //                if (Session["UserName"] != null)
        //                     Session["Error"] = excpt.Setex(ex, page_name, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
        //                else
        //                     Session["Error"] = excpt.Setex(ex, page_name, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
        //                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
        //                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //            }
        //        }
        //    }
        //}

    }
    protected void btnchngcount_Click(object sender, EventArgs e)
    {
        if (txtcount.Text != "")
        {
            DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and movepin='t' and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ASC LIMIT '" + Convert.ToInt32(txtcount.Text) + "'");
            grdnewpin.DataSource = ds_newpin;
            grdnewpin.DataBind();
            if(ds_newpin!=null && visible_old.Enabled==false)
            {
                pnlnewvillage.Visible = true;
                grdnewpin.Visible = true;
                pnlchngpin.Visible = true;
            }

            DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and movepin='f' and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "')", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  ASC LIMIT '" + Convert.ToInt32(txtcount.Text) + "'");
            grdoldpin.DataSource = ds_oldpin;
            grdoldpin.DataBind();
            if(ds_oldpin!=null && visible_new.Enabled==false)
            {
                pnloldvillage.Visible = true;
                grdoldpin.Visible = true;
                pnlchngpin.Visible = true;
            }

        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया संख्या भरा. ');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void visible_old_Click(object sender, EventArgs e)
    {
        Label4.Visible = true;
        string popupScript1 = "<script language='javascript'>alert('Note : कृपया सर्व्हे क्रमांक बदलण्यापूर्वी सर्व्हे क्रमांकासमोरील Checkbox क्लिक करा .!!!');</script>";
        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);

        allchange();
        btnpinchange.Enabled = true;
       // btnpinchange.BackColor = System.Drawing.Color.Blue;
       // visible_old.Enabled = false;
       // visible_old.BackColor = System.Drawing.Color.Blue;
       // visible_new.Enabled = true;
       // visible_new.BackColor = System.Drawing.Color.Green;
        pnlnewvillage.Visible = true;
        pnlchngpin.Visible = true;
        pnloldvillage.Visible = false;
        btnnvsave.Enabled = true;
        //lbllimitchange.Visible = true;
        //txtcount.Visible = true;
       // btnchngcount.Visible = true;

        DataSet ds_newpin = new DataSet();
        if (Session["dsnotcorrectnew"] == null)
        {
            ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and flag<>'N' and (village='NEW' or village=''))", "");
        }
        else
        {
            ds_newpin = (DataSet)Session["dsnotcorrectnew"];
        }

        if (ds_newpin != null && ds_newpin.Tables.Count > 0 && ds_newpin.Tables[0].Rows.Count > 0)
        {
            grdnewpin.DataSource = ds_newpin;
            grdnewpin.DataBind();
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('नवीन गावातील सर्व सर्व्हे क्रमांक बदलून झाले आहेत.');</script>";
             ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
             grdnewpin.DataSource = ds_newpin;
              grdnewpin.DataBind();
             btnnvsave.Enabled = false;

        }

        //int cnt = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'", "");
        //if (cnt == 0)
        //{

        //    DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,pin as newpin,pin1 as newpin1,pin2 as newpin2,pin3 as newpin3,pin4 as newpin4,pin5 as newpin5,pin6 as newpin6,pin7 as newpin7,pin8 as newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and movepin='t' and updatepin='t'", "");
        //    if (ds_newpin != null && ds_newpin.Tables.Count > 0 && ds_newpin.Tables[0].Rows.Count > 0)
        //    {
        //        grdnewpin.DataSource = ds_newpin;
        //        grdnewpin.DataBind();
        //    }
        //}
        //else
        //{
        //    DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW'", "");
        //    if (ds_newpin != null && ds_newpin.Tables.Count > 0 && ds_newpin.Tables[0].Rows.Count > 0)
        //    {
        //        grdnewpin.DataSource = ds_newpin;
        //        grdnewpin.DataBind();
        //    }
        //}


        //else
        //{
        //    string popupScript = "<script language='javascript'>alert('नवीन गावातील सर्व सर्व्हे क्रमांक बदलून झाले आहेत.');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //   // ds_newpin = null;
        //    grdnewpin.DataSource = ds_newpin;
        //    grdnewpin.DataBind();
        //    btnnvsave.Enabled = false;

        //}

    }
    protected void visible_new_Click(object sender, EventArgs e)
    {
        Label4.Visible = true;
        string popupScript1 = "<script language='javascript'>alert('Note : कृपया सर्व्हे क्रमांक बदलण्यापूर्वी सर्व्हे क्रमांकासमोरील Checkbox क्लिक करा .!!!');</script>";
        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
        allchange();
        btnpinchange.Enabled = true;
      //  btnpinchange.BackColor = System.Drawing.Color.Blue;
        //visible_old.Enabled = true;
        //visible_old.BackColor = System.Drawing.Color.Green;
       // visible_new.Enabled = false;
      //  visible_new.BackColor = System.Drawing.Color.Blue;
        pnlchngpin.Visible = true;
        pnloldvillage.Visible = true;
        pnlnewvillage.Visible = false;
        //lbllimitchange.Visible = true;
        //txtcount.Visible = true;
        //btnchngcount.Visible = true;

        DataSet ds_oldpin = new DataSet();
        if (Session["dsnotcorrectold"] == null)
        {
            ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='f' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and flag<>'O' and (village='OLD' or village='')) ", "");
        }
        else
        {
            ds_oldpin = (DataSet)Session["dsnotcorrectold"];
        }

        if (ds_oldpin != null && ds_oldpin.Tables.Count > 0 && ds_oldpin.Tables[0].Rows.Count > 0)
        {
            grdoldpin.DataSource = ds_oldpin;
            grdoldpin.DataBind();
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('जुन्या गावातील सर्व सर्व्हे क्रमांक बदलून झाले आहेत.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            grdoldpin.DataSource = ds_oldpin;
            grdoldpin.DataBind();
            btnovsave.Enabled = false;
        }
        //int cnt = objclscommonfun.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD'", "");
        //if (cnt == 0)
        //{
        //    DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,pin as newpin,pin1 as newpin1,pin2 as newpin2,pin3 as newpin3,pin4 as newpin4,pin5 as newpin5,pin6 as newpin6,pin7 as newpin7,pin8 as newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and movepin='f' and updatepin='t'", "");

        //    if (ds_oldpin != null && ds_oldpin.Tables.Count > 0 && ds_oldpin.Tables[0].Rows.Count > 0)
        //    {
        //        grdoldpin.DataSource = ds_oldpin;
        //        grdoldpin.DataBind();
        //    }
        //}
        //else
        //{
        //    DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD'", "");
        //    if (ds_oldpin != null && ds_oldpin.Tables.Count > 0 && ds_oldpin.Tables[0].Rows.Count > 0)
        //    {
        //        grdoldpin.DataSource = ds_oldpin;
        //        grdoldpin.DataBind();
        //    }
        //}


        //DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,pin as newpin,pin1 as newpin1,pin2 as newpin2,pin3 as newpin3,pin4 as newpin4,pin5 as newpin5,pin6 as newpin6,pin7 as newpin6,pin8 as newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and movepin='f' and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "')", "");

        //if (ds_oldpin != null && ds_oldpin.Tables.Count > 0 && ds_oldpin.Tables[0].Rows.Count > 0)
        //{
        //    grdoldpin.DataSource = ds_oldpin;
        //    grdoldpin.DataBind();
        //}
        //else
        //{
        //    string popupScript = "<script language='javascript'>alert('जुन्या गावातील सर्व सर्व्हे क्रमांक बदलून झाले आहेत.');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //}
        
    }

    void surveyselectiontoggle()
    {
        pnlchngpin.Visible = false;
        paneldealinfo.Visible = false;
        btnpinsel.Enabled = false;
        btnpinsel.BackColor = System.Drawing.Color.Blue;
        pnlshowsurvey.Visible = false;
        rdbpinsel.Visible = true;
        pnlsurveyselection.Visible = true;
        visible_old.Visible = false;
        visible_new.Visible = false;
        pnlnewvillageselection.Visible = false;
        pnleditsurvey.Visible = false;
        lbldeal.Visible = false;
        txtDeal.Visible = false;
        btnshowsurvey.Enabled = true;
        btnshowsurvey.BackColor = System.Drawing.Color.Green;
        btnpinchange.Enabled = true;
        btnpinchange.BackColor = System.Drawing.Color.Green;
        btnnewvillage.Enabled = true;
        btnnewvillage.BackColor = System.Drawing.Color.Green;
       // btnwadideal.Enabled = true;
       // btnwadideal.BackColor = System.Drawing.Color.Green;
      //  btnmainsave.Enabled = true;
       // btnmainsave.BackColor = System.Drawing.Color.Green;
    }
    void showsurveytoggle()
    {
        paneldealinfo.Visible = false;
        Label5.Visible = false;
        lblNewVillage.Visible = false;
        pnlsurveyselection.Visible = false;
        pnlchngpin.Visible = false;
        pnlnewvillageselection.Visible = false;
        pnldeal.Visible = false;
        pnleditsurvey.Visible = true;
        btnshowsurvey.Enabled = false;
        btnshowsurvey.BackColor = System.Drawing.Color.Blue;
        if(Convert.ToString(Session["btnpinsel"])!="false")
        {
        btnpinsel.Enabled = true;
        }
        btnpinsel.BackColor = System.Drawing.Color.Green;
        btnpinchange.Enabled = true;
        btnpinchange.BackColor = System.Drawing.Color.Green;
        btnnewvillage.Enabled = true;
        btnnewvillage.BackColor = System.Drawing.Color.Green;
      //  btnwadideal.Enabled = true;
      //  btnwadideal.BackColor = System.Drawing.Color.Green;
       // btnmainsave.Enabled = true;
       // btnmainsave.BackColor = System.Drawing.Color.Green;
    }

    void pinchangetoggle()
    {
        btnpinchange.Enabled = false;
        btnpinchange.BackColor = System.Drawing.Color.Green;
        paneldealinfo.Visible = false;
        lbldeal.Visible = false;
        txtDeal.Visible = false;
        visible_old.Visible = true;
        visible_new.Visible = true;
        pnleditsurvey.Visible = false;
        pnlsurveyselection.Visible = false;
        pnlchngpin.Visible = true;
        pnlnewvillageselection.Visible = false;
        //lbllimitchange.Visible = false;
        //txtcount.Visible = false;
        //btnchngcount.Visible = false;
        pnlnewvillage.Visible = false;
        btnpinchange.Enabled = false;
        btnpinchange.BackColor = System.Drawing.Color.Green;
        btnshowsurvey.Enabled = true;
        btnshowsurvey.BackColor = System.Drawing.Color.Green;
        if (Convert.ToString(Session["btnpinsel"]) != "false")
        {
            btnpinsel.Enabled = true;
            btnpinsel.BackColor = System.Drawing.Color.Green;
        } 
        btnnewvillage.Enabled = true;
        btnnewvillage.BackColor = System.Drawing.Color.Green;
        btnwadideal.Enabled = false;
      //  btnwadideal.BackColor = System.Drawing.Color.Green;
        btnmainsave.Enabled = false;
       // btnmainsave.BackColor = System.Drawing.Color.Green;

    }
    void newvillagetoggle()
    {
        btnnewvillage.Enabled = false;
        btnnewvillage.BackColor = System.Drawing.Color.Green;
        paneldealinfo.Visible = false;
        pnldeal.Visible = false;
        pnleditsurvey.Visible = false;
        Label5.Visible = true;
        lblNewVillage.Visible = true;
        pnlsurveyselection.Visible = false;
        pnlchngpin.Visible = false;
        pnlnewvillageselection.Visible = true;
        btnnewvillage.Enabled = false;
        btnnewvillage.BackColor = System.Drawing.Color.Blue;
        btnshowsurvey.Enabled=true;
        btnshowsurvey.BackColor = System.Drawing.Color.Green;
        if (Convert.ToString(Session["btnpinsel"]) != "false")
        {
            btnpinsel.Enabled = true;
            btnpinsel.BackColor = System.Drawing.Color.Green;
        } 
        btnpinchange.Enabled=true;
        btnpinchange.BackColor = System.Drawing.Color.Green;
        btnwadideal.Enabled = true;
        btnwadideal.BackColor = System.Drawing.Color.Green;
        btnmainsave.Enabled = true;
        btnmainsave.BackColor = System.Drawing.Color.Green;

    }
    protected DataTable CreateSellerTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Clear();
        dt.Columns.Add("pin");
        dt.Columns.Add("pin1");
        dt.Columns.Add("pin2");
        dt.Columns.Add("pin3");
        dt.Columns.Add("pin4");
        dt.Columns.Add("pin5");
        dt.Columns.Add("pin6");
        dt.Columns.Add("pin7");
        dt.Columns.Add("pin8");
        dt.Columns.Add("SurveyNo");
        dt.Columns.Add("khata_no");
        dt.Columns.Add("fname");
        dt.Columns.Add("mname");
        dt.Columns.Add("lname");
        dt.Columns.Add("topan_name");
        dt.Columns.Add("total_area_h");
        dt.Columns.Add("assessment");
        dt.Columns.Add("anne");
        dt.Columns.Add("pai");
        dt.Columns.Add("potkharaba");
        dt.Columns.Add("usrno");
        dt.Columns.Add("new_khata_no");
        return dt;
    }
    protected void mvpinheader_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk = (CheckBox)grdpin.HeaderRow.FindControl("mvpinheader");
        foreach(GridViewRow gr in grdpin.Rows)
        {
            CheckBox chk_row = (CheckBox)gr.FindControl("chkmvpin");
            if(chk.Checked==true)
            {
                chk_row.Checked = true;
            }
            else
            {
                chk_row.Checked = false;
            }
        }
    }

    protected void chkallselect_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk = (CheckBox)grdnewpin.HeaderRow.FindControl("chkallselect");
        foreach (GridViewRow gr in grdnewpin.Rows)
        {
            CheckBox chk_row = (CheckBox)gr.FindControl("chkselect");
            if (chk.Checked == true)
            {
                chk_row.Checked = true;
            }
            else
            {
                chk_row.Checked = false;
            }
        }

        pnlnewvillage.Visible = true;
        grdnewpin.Visible = true;
        pnlchngpin.Visible = true;
    }

    protected void chkallselecto_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk = (CheckBox)grdoldpin.HeaderRow.FindControl("chkallselecto");
        foreach (GridViewRow gr in grdoldpin.Rows)
        {
            CheckBox chk_row = (CheckBox)gr.FindControl("chkselecto");
            if (chk.Checked == true)
            {
                chk_row.Checked = true;
            }
            else
            {
                chk_row.Checked = false;
            }
        }

        pnloldvillage.Visible = true;
        grdoldpin.Visible = true;
        pnlchngpin.Visible = true;
    }

    protected void chngpinheader_CheckedChanged(object sender, EventArgs e)
    {

        CheckBox chk = (CheckBox)grdpin.HeaderRow.FindControl("chngpinheader");
        foreach (GridViewRow gr in grdpin.Rows)
        {
            CheckBox chk_row = (CheckBox)gr.FindControl("chkchngpin");
            if (chk.Checked == true)
            {
                chk_row.Checked = true;
            }
            else
            {
                chk_row.Checked = false;
            }
        }

    }
    protected void grdshowsurvey_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (grdshowsurvey.Rows.Count>0)
        { 
        for (int i = grdshowsurvey.Rows.Count-1; i < grdshowsurvey.Rows.Count; i++)
        {
            if (((Label)grdshowsurvey.Rows[i].FindControl("lblupdatepin")).Text == "होय " && ((Label)grdshowsurvey.Rows[i].FindControl("lblnewsurveyno")).Text == "Not Available")
            {
                grdshowsurvey.Rows[i].BackColor = System.Drawing.Color.Red;
            }
        }
        }

        if (grdshowsurvey.Rows.Count > 0)
        {
            for (int i = grdshowsurvey.Rows.Count - 1; i < grdshowsurvey.Rows.Count; i++)
            {
                if (((Label)grdshowsurvey.Rows[i].FindControl("lblupdatepin")).Text == "नाही" || (((Label)grdshowsurvey.Rows[i].FindControl("lblupdatepin")).Text == "होय " && ((Label)grdshowsurvey.Rows[i].FindControl("lblnewsurveyno")).Text != "Not Available"))
                {
                    grdshowsurvey.Rows[i].BackColor = System.Drawing.Color.Green;
                }
            }
        }
    }
    protected void btnoldmutno_Click(object sender, EventArgs e)
    {
        //objclscommonfun.funSetDropDownList((string)Session["DatabaseName"], ref ddlmut_type, (string)Session["SchemaName"] + ".mutregister", "ccode,mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type='9' and mut_name='वाडी विभाजन' and mut_no not in(select mut_no from " + (string)Session["SchemaName"] +".new_notice_names where ccode='"+Convert.ToString(Session["ccode"])+"')","mut_type");// why it is bind....got it

        //objclscommonfun.funSetDropDownList((string)Session["DatabaseName"], ref ddlolmutno, (string)Session["SchemaName"] + ".mutregister", "mut_no,mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type='9' and mut_name='वाडी विभाजन' and mut_no not in(select mut_no from " + (string)Session["SchemaName"] + ".new_notice_names where ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");
        //int count = ddlolmutno.Items.Count;
        //if (count > 1)
        //{
        //    ddlolmutno.Visible = true;
        //}
        //else
        //{
        //    string popupScript = "<script language='javascript'>alert('या गावात एकही वाडी विभाजनाचा  फेरफार घेतलेला नाही. .');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //}
        
    }
    protected void ddlolmutno_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtmutno.Text = ddlolmutno.SelectedItem.Text;
        Page_Load(sender, e);
        btnshowsurvey.Enabled = true;
       // btnshowchsurvey.Enabled = true;        
    }
    void allchange()
    {
        if (Convert.ToString(Session["allchange"]) == "true")
        {
            btnnewvillage.Enabled = true;
            btnwadideal.Enabled = true;
            btnmainsave.Enabled = true;
            btnpinchange.Enabled = false;
        }
        else
        {
            btnnewvillage.Enabled = false;
            btnwadideal.Enabled = false;
            btnmainsave.Enabled = false;
        }
        if(Convert.ToString(Session["btnpinsel"]) == "false" && Convert.ToString(Session["allchange"])=="true")
        {
            btnnewvillage.Enabled = true;
            btnwadideal.Enabled = true;
            btnmainsave.Enabled = true;
            btnpinsel.Enabled = false;
            btnpinchange.Enabled = false;
        }
    }
    protected void btndealsave_Click(object sender, EventArgs e)
    {
        Session["Deal"] = txtDeal.Text;
        btnmainsave.Enabled = true;
        btndealsave.Enabled = false;
        string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    }
    protected void btndealinfo_Click(object sender, EventArgs e)
    {
        pnlconfirm.Visible = false;
        btndealinfo.Enabled = false;
        btndealinfo.BackColor = System.Drawing.Color.Green;
        paneldealinfo.Visible = true;
        pnlsurveyselection.Visible = false;
        pnldeal.Visible = false;
        pnleditsurvey.Visible = false;
        pnlsurveyselection.Visible = false;
        pnlchngpin.Visible = false;
        pnlnewvillageselection.Visible = false;


    }
    protected void btnprereq_Click(object sender, EventArgs e)
    {
       // objclscommonfun.funSetDropDownList((string)Session["DatabaseName"], ref ddlolmutno, (string)Session["SchemaName"] + ".mutregister", "mut_no,mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type='9' and mut_name='वाडी विभाजन' and mut_no not in(select mut_no from " + (string)Session["SchemaName"] + ".new_notice_names where ccode='" + Convert.ToString(Session["ccode"]) + "')", "mut_no");

        //------------------------
        //archana related varas query pending 
        //new code dummy query

        DataSet dsvaraspendency = new DataSet();
        
       //dsvaraspendency =  objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], "select count(*) as mcount from " + (string)Session["SchemaName"] + ".waras_vfvi_mutregister AS mr join " + (string)Session["SchemaName"] + ".m_village_census as mv on mr.ccode=mv.ccode join " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi as mk on mr.ccode=mk.ccode and mr.waras_vfvi_no=mk.waras_vfvi_no where mr.ccode='" + Convert.ToString(Session["ccode"]) + "'  and mr.mut_status_code=1  and mk.or_code4 in (0,1) and  mr.mut_no =0");
        //query given by archana on 17-02-2025 varas nondvahi pendency
        dsvaraspendency = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], "((SELECT mr.ccode,mv.village_name, mr.waras_vfvi_no,mr.mut_date FROM " + (string)Session["SchemaName"] + ".waras_vfvi_mutregister AS mr JOIN " + (string)Session["SchemaName"] + ".m_village_census AS mv ON mr.ccode = mv.ccode JOIN " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi AS mk ON mr.ccode = mk.ccode AND mr.waras_vfvi_no = mk.waras_vfvi_no WHERE mr.ccode = '" + Convert.ToString(Session["ccode"]).Trim() + "' AND mk.or_code4 IN (0, 1) AND mr.mut_status_code = 1 AND mr.mut_no = 0 AND mr.waras_vfvi_no IN (SELECT waras_vfvi_no FROM " + (string)Session["SchemaName"] + ".tbl_6c_casefiles WHERE ccode = '" + Convert.ToString(Session["ccode"]).Trim() + "' AND talathi_remark <> '' AND document_upload_decl <> false AND circle_remark = '' AND document_seen_status = false)) UNION (SELECT mr.ccode,mv.village_name, mr.waras_vfvi_no,mr.mut_date FROM " + (string)Session["SchemaName"] + ".waras_vfvi_mutregister AS mr JOIN " + (string)Session["SchemaName"] + ".m_village_census AS mv ON mr.ccode = mv.ccode JOIN " + (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi AS mk ON mr.ccode = mk.ccode AND mr.waras_vfvi_no = mk.waras_vfvi_no WHERE mr.ccode = '" + Convert.ToString(Session["ccode"]).Trim() + "' AND mr.mut_status_code = 1 AND mk.or_code4 IN (0, 1) AND mr.mut_no = 0 AND mr.waras_vfvi_no NOT IN (SELECT waras_vfvi_no FROM " + (string)Session["SchemaName"] + ".tbl_6c_casefiles WHERE ccode = '" + Convert.ToString(Session["ccode"]).Trim() + "' AND talathi_remark <> '' AND document_upload_decl <> false)) UNION (SELECT mr.ccode,NULL AS village_name, mr.waras_vfvi_no,mr.mut_date FROM " + (string)Session["SchemaName"] + ".waras_vfvi_mutregister AS mr WHERE  mr.ccode = '" + Convert.ToString(Session["ccode"]).Trim() + "' AND mr.mut_status_code = 0 AND mr.mut_no = 0 AND mr.certi_inti_date IS NOT NULL))");
               


      // if (Convert.ToString(dsvaraspendency.Tables[0].Rows[0][0]) != "0")
        if (dsvaraspendency.Tables[0].Rows.Count > 0)
       {
           string popupScript = "<script language='javascript'>alert('सदर च्या गावामध्ये वारस नोंदवही प्रलंबितता आहे .कृपया प्रलंबितता clear करा व नंतरच वाडीविभाजन चा फेरफार घ्या  !!!');</script>";
           ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
           return;
       } 
        //---------------------------



        objclscommonfun.funSetDropDownList((string)Session["DatabaseName"], ref ddlolmutno, (string)Session["SchemaName"] + ".mutregister", "distinct mut_no,mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_type='9' and mut_name='वाडी विभाजन' and mut_no not in(select mut_no from " + (string)Session["SchemaName"] + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and or_code4=2)", "mut_no");

     //   objclscommonfun.funSetDropDownList((string)Session["DatabaseName"], ref ddlolmutno, (string)Session["SchemaName"] + ".survey_no_assign", "distinct mut_no,mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and temppin=''", "mut_no");

        int count1 = ddlolmutno.Items.Count;
        if (count1 > 1)
        {
            ddlolmutno.Visible = true;
            lblwadimut.Visible = true;
            lblwadimut.Visible = true;
        }
        else
        {
            ddlolmutno.Visible = false;
            lblwadimut.Visible = false;
            lblwadimut.Visible = false;
        }
             
        DataSet ds = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "'and alldone='t'", "");
      
        string count = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "'and updatepin='t' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "");

        if (Convert.ToInt32(count) == 0)
        {
            btnnewvillage.Enabled = true;
            btnwadideal.Enabled = true;
            btnmainsave.Enabled = true;
            btnpinchange.Enabled = false;
            Session["allchange"] = "true";
        }
        else
        {
            Session["allchange"] = "false";
        }


        //DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mut_kharedi as mk join " + (string)Session["SchemaName"] + ".mutregister as m on mk.ccode=m.ccode and mk.mut_no=m.mut_no", "distinct mk.mut_no", "mk.ccode='" + Convert.ToString(Session["ccode"]) + "'and mk.or_code4<>'2' and m.mut_status_code='1'", "mk.mut_no");
        //DataSet ds_khata_type = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".holder_detail", "distinct khata_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and (khata_type='0' or khata_type is null) and khata_no<>'500001'", "khata_no");
        //DataSet ds_mul_khata_types = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".holder_detail","khata_no", " ccode= '" + Convert.ToString(Session["ccode"]) + "' group by khata_no having count(distinct khata_type)>1", "");
        //DataSet ds_alpha_khata=objclscommonfun.funReturnDataSet((string)Session["DatabaseName"],"select khata_no from "+(string)Session["SchemaName"]+".holder_detail where ccode='"+Convert.ToString(Session["ccode"])+"' and khata_no !~ E'^[+-]?[0-9]+(\\\\.[0-9]*)?([Ee][+-]?[0-9]+)?\\$'");


        ////SeemaComment
        ////DataSet ds_integrity = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "') and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_area where ccode='" + Convert.ToString(Session["ccode"]) + "') and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_orights where ccode='" + Convert.ToString(Session["ccode"]) + "') and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_mut_no where ccode='" + Convert.ToString(Session["ccode"]) + "')", "");
        ////DataSet ds_alpha_khata=objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".holder_detail","khata_no","ccode= '" + Convert.ToString(Session["ccode"]) + "' and khata_no !~ E'^[+-]?[0-9]+(\\\\.[0-9]*)?([Ee][+-]?[0-9]+)?\\$'","");

        //string data = null;
        //int i=0;
        //if (ds_oldpin.Tables[0].Rows.Count>0)
        //{
        //    i++;
        //    data += i + ") या गावात प्रलंबित आहेत ते प्रमाणित केल्याशिवाय या गावात वाडी विभाजन फेरफार घेता येणार नाही\\n ";
        //}

        //if (ds_khata_type.Tables[0].Rows.Count>0)
        //{
        //    i++;
        //    data += i + ") या गावात खाता प्रकार ० आहे अशी खाती आहेत त्यांना योग्य तो खाता प्रकार निवडा\\n";
        //}
        ////if (ds_integrity.Tables[0].Rows.Count>0)
        ////{
        ////    i++;
        ////    data += i + ") या गावात Integity संबंधित तफावत आहे\\n ";
        ////}
        //if (ds_mul_khata_types.Tables[0].Rows.Count>0)
        //{
        //    i++;
        //    data += i + ") या गावात एका पेक्षा जास्त खाता प्रकार असणारी खाते आहेत ती दुरुस्त करून घ्या\\n";
        //}
        //if (ds_alpha_khata.Tables[0].Rows.Count > 0)
        //{
        //    i++;
        //    data += i + ") या गावात क्रमांक मध्ये अक्षरे आहेत त्या खाता क्रमांकाची दुरुस्ती करून घ्या";
        //}
        //if (ds_oldpin.Tables[0].Rows.Count > 0 || ds_khata_type.Tables[0].Rows.Count > 0 || ds_integrity.Tables[0].Rows.Count > 0||ds_mul_khata_types.Tables[0].Rows.Count>0||ds_alpha_khata.Tables[0].Rows.Count>0)
        //{
        //    string popupScript = "<script language='javascript'>alert('" + data + "');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        //    btnshowsurvey.Enabled = false;
        //    btnpinsel.Enabled = false;
        //    btnpinchange.Enabled = false;
        //    btnnewvillage.Enabled = false;
        //    btndealinfo.Enabled = false;
        //    btnwadideal.Enabled = false;
        //    btnmainsave.Enabled = false;
        //}
        //else
        //{
            btnprereq.Enabled = false;
            btnshowsurvey.Enabled = true;
          //  btnshowchsurvey.Enabled = false;
            btnpinsel.Enabled = true;
            btnpinchange.Enabled = false;
            btnnewvillage.Enabled = false;
            btndealinfo.Enabled = false;
            btnwadideal.Enabled = false;
            btnmainsave.Enabled = false;
        //}
        
    }
    protected void btndealinfosave_Click(object sender, EventArgs e)
    {
        if (txtrajno.Text != "" && txtvanvibhagno.Text != "" && dText1.Text != "")
        {
            btnwadideal.Enabled = true;
            btndealinfo.Enabled = false;
            btndealinfosave.Enabled = true;

            string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया व्यवहाराच्या तपशिला संबंधित सर्व माहिती भरा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            btndealinfosave.Enabled = true;
        }
      
    }
    protected void btnsavenewvillage_Click(object sender, EventArgs e)
    {
        //multideal
        int tempint = 0;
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
                    dbCommand.CommandType = CommandType.StoredProcedure;
                    tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode_new='" + Convert.ToString(Session["NewCcode"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and village='NEW' and ccode_new is null", ref dbCommand);
                    tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "ccode_new='" + Convert.ToString(Session["ccode"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and village='OLD' and ccode_new is null", ref dbCommand);
                    tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "ccode_new='" + Convert.ToString(Session["NewCcode"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and movepin='t' and ccode_new is null", ref dbCommand);
                    tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi", "ccode_new='" + Convert.ToString(Session["ccode"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and movepin='f' and ccode_new is null", ref dbCommand);

                    DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='f' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and ccode_new is null and (village='NEW' or village=''))", "");
                    for (int i = 0; i < ds_newpin.Tables[0].Rows.Count; i++)
                    {
                        tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "village='NEW',ccode_new='" + Convert.ToString(Session["NewCcode"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and pin='" + ds_newpin.Tables[0].Rows[i]["pin"] + "' and pin1='" + ds_newpin.Tables[0].Rows[i]["pin1"] + "' and pin2='" + ds_newpin.Tables[0].Rows[i]["pin2"] + "' and pin3='" + ds_newpin.Tables[0].Rows[i]["pin3"] + "' and pin4='" + ds_newpin.Tables[0].Rows[i]["pin4"] + "' and pin5='" + ds_newpin.Tables[0].Rows[i]["pin5"] + "' and pin6='" + ds_newpin.Tables[0].Rows[i]["pin6"] + "' and pin7='" + ds_newpin.Tables[0].Rows[i]["pin7"] + "' and pin8='" + ds_newpin.Tables[0].Rows[i]["pin8"] + "'", ref dbCommand);
                        //tempint = objclscommonfun.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "newpin='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin")).Text + "', newpin1='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin1")).Text + "', newpin2='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin2")).Text + "', newpin3='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin3")).Text + "', newpin4='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin4")).Text + "', newpin5='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin5")).Text + "', newpin6='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin6")).Text + "', newpin7='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin7")).Text + "', newpin8='" + ((TextBox)grdnewpin.Rows[i].FindControl("nvnewpin8")).Text + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and  pin='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin")).Text + "' and  pin1='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpi1n")).Text + "' and  pin2='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin2")).Text + "' and  pin3='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin3")).Text + "' and  pin4='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin4")).Text + "' and  pin5='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin5")).Text + "' and  pin6='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin6")).Text + "' and  pin7='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin7")).Text + "' and  pin8='" + ((Label)grdnewpin.Rows[i].FindControl("nvoldpin8")).Text + "'", ref dbCommand);
                    }
                    dbTransaction.Commit();
                }
            }
            connection.Close();
        }
        btnsavenewvillage.Enabled = false;
        //btndealinfo.Enabled = true;

        btnReport.Enabled = true;
      //  btnReportnew.Visible = true;

    }
    protected void btnReport_Click(object sender, EventArgs e)
    {

        pnlnewvillageselection.Visible = false;
        DataSet dssurveyold = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim( trailing '/' FROM newpin||'/'||newpin1||'/'||newpin2||'/'||newpin3||'/'||newpin4||'/'||newpin5||'/'||newpin6||'/'||newpin7||'/'||newpin8) as NewSurveyNo", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD' and flag='O' ", "NewSurveyNo");
        DataSet dssurveynew = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim( trailing '/' FROM newpin||'/'||newpin1||'/'||newpin2||'/'||newpin3||'/'||newpin4||'/'||newpin5||'/'||newpin6||'/'||newpin7||'/'||newpin8) as NewSurveyNo", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW' and flag='N' ", "NewSurveyNo");

        DataSet dssurveyoldnc = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim( trailing '/' FROM newpin||'/'||newpin1||'/'||newpin2||'/'||newpin3||'/'||newpin4||'/'||newpin5||'/'||newpin6||'/'||newpin7||'/'||newpin8) as NewSurveyNo", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='OLD' and flag<>'O' ", "NewSurveyNo");
        DataSet dssurveynewnc = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim( trailing '/' FROM newpin||'/'||newpin1||'/'||newpin2||'/'||newpin3||'/'||newpin4||'/'||newpin5||'/'||newpin6||'/'||newpin7||'/'||newpin8) as NewSurveyNo", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW' and flag<>'N' ", "NewSurveyNo");

        DataSet dsoldvillage = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_khata", " distinct trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked <> 'Y' and khata_no<>'500001' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in(select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".temp_wadi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "')", "SurveyNo");

        btnsavenewvillage.Visible = false;
        lblNewVillage.Text = "";

        Session["oldvillagename"] = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "village_name", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
        Session["newvillagename"] = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "village_name", "ccode='" + Convert.ToString(Session["NewCcode"]) + "'", "");

        Session["dssurveyold"] = dssurveyold;
        Session["dssurveynew"] = dssurveynew;
        Session["dssurveyoldnc"] = dssurveyoldnc;
        Session["dssurveynewnc"] = dssurveynewnc;
        Session["dsoldvillage"] = dsoldvillage;

        btncorrect.Enabled = true;

        //openreport()
        ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:openreport(); ", true);
       // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "javascript:ECT();", true);


    }


    //protected void btnReportnew_Click(object sender, EventArgs e)
    //{
    //  //  string popupScript = "<script language='javascript'>alert('Please check all new village survey correction Report and do necessary changes if you find any discrepancy');</script>";
    //   // ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

    //    pnlnewvillageselection.Visible = false;
    //    DataSet dssurvey = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "trim(trailing '/' FROM  pin || '/' || pin1 || '/' || pin2 || '/' || pin3 ||'/' || pin4 || '/' ||pin5 || '/' ||pin6 || '/' ||pin7|| '/' ||pin8)  as SurveyNo,trim( trailing '/' FROM newpin||'/'||newpin1||'/'||newpin2||'/'||newpin3||'/'||newpin4||'/'||newpin5||'/'||newpin6||'/'||newpin7||'/'||newpin8) as NewSurveyNo", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and village='NEW' ", "");
    //    Session["newvillagename"] = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "village_name", "ccode='" + Convert.ToString(Session["NewCcode"]) + "'", "");
    //    Session["dssurvey"] = dssurvey;

    //    // Response.Redirect("rptSurveylist.aspx",true);
    //    Page.ClientScript.RegisterStartupScript(this.GetType(), "OpenWindow", "window.open('rptSurveylist.aspx', '_blank');", true);
    //    Session["villageoldnew"] = "new";
    //    btncorrect.Enabled = true;

    //    //grdreport.DataSource = dssurvey.Tables[0];
    //    // grdreport.DataBind();
    //}
    protected void btncorrect_Click(object sender, EventArgs e)
    {
        pnlconfirm.Visible = true;

        DataSet dscountblanknew = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode,ccode_new,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and newpin=''", "");
        //DataSet dscountblankold = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode,ccode_new,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and newpin=''", "");
        if (dscountblanknew.Tables[0].Rows.Count > 0)
        {
            string popupScript12 = "<script language='javascript'>alert('आपण काही सर्व्हे क्रमांक दुरुस्त करताना, blank नवीन सर्व्हे क्रमांक भरले आहेत.तरी कृपया सर्व्हे क्रमांक बदलणे option वापरून दुरुस्ती करून घ्यावी ...!!!');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript12);

            DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='NEW' or village=''))", "");
            Session["dsnotcorrectnew"] = ds_newpin;

            DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='f' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='OLD' or village='')) ", "");
            Session["dsnotcorrectold"] = ds_oldpin;

            btndealinfo.Enabled = false;
            btnwadideal.Enabled = false;
            btnmainsave.Enabled = false;
            pnlconfirm.Visible = false;
            btnpinchange.Enabled = true;
           // btndealinfo.Enabled = true;
            //btnwadideal.Enabled = false;
           // btnmainsave.Enabled = false;



            return;
        }


        DataSet dscountpins = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode,ccode_new,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and ccode_new='" + Convert.ToString(Session["NewCcode"]) + "'", "");

        DataSet dscountnewpins = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".survey_no_assign", "distinct ccode,ccode_new,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no='" + txtmutno.Text + "' and ccode_new='" + Convert.ToString(Session["NewCcode"]) + "'", "");

      
        int countpins = dscountpins.Tables[0].Rows.Count;
        int countnewpins = dscountnewpins.Tables[0].Rows.Count;

        if (countpins != countnewpins)
        {
            string popupScript12 = "<script language='javascript'>alert('सर्व्हे क्रमांक बदलताना आपण Duplicate सर्व्हे क्रमांक भरला आहे.कृपया Duplicate सर्व्हे क्रमांकाची दुरुस्ती करा.सदर सर्व्हे क्रमांकांची माहिती आपणास -वाडीविभाजन Duplicate Survey दुरुस्ती- या मेनू मध्ये मिळेल !!! ');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript12);


            DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='NEW' or village=''))", "");
            Session["dsnotcorrectnew"] = ds_newpin;

            DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='f' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='OLD' or village='')) ", "");
            Session["dsnotcorrectold"] = ds_oldpin;

            btndealinfo.Enabled = false;
            btnwadideal.Enabled = false;
            btnmainsave.Enabled = false;
            pnlconfirm.Visible = false;
            btnpinchange.Enabled = true;
            

            return;
        }


        DataSet dsdup = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], "select * from (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 from  " + (string)Session["SchemaName"] + ".survey_no_assign where mut_no='" + txtmutno.Text + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and village='OLD'  and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from   " + (string)Session["SchemaName"] + ".survey_no_assign where mut_no='" + txtmutno.Text + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' )) as temp where(newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + (string)Session["SchemaName"] + ".form7 where ccode='" + Convert.ToString(Session["ccode"]) + "') order by newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8 ");
        int existform7 = dsdup.Tables[0].Rows.Count;

        if (existform7 > 0)
        {
            string popupScript12 = "<script language='javascript'>alert('आपण जुन्या गावात सर्व्हे क्रमांक बदलताना अगोदरपासून उपलब्ध असलेला सर्व्हे क्रमांक, परत भरला आहे . कृपया त्या सर्व्हे क्रमांकाची दुरुस्ती करा.सदर सर्व्हे क्रमांकांची माहिती आपणास -वाडीविभाजन Existing Survey दुरुस्ती- या मेनू मध्ये मिळेल ...!!!');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript12);

            DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='NEW' or village=''))", "");
            Session["dsnotcorrectnew"] = ds_newpin;

            DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='f' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='OLD' or village='')) ", "");
            Session["dsnotcorrectold"] = ds_oldpin;

            btndealinfo.Enabled = false;
            btnwadideal.Enabled = false;
            btnmainsave.Enabled = false;
            pnlconfirm.Visible = false;
            btnpinchange.Enabled = true;

            return;
        }

       
        //else if (dscountblankold.Tables[0].Rows.Count > 0)
        //{
        //    string popupScript12 = "<script language='javascript'>alert('There are some blank survey numbers as new survey numbers in OLD village...!!!');</script>";
        //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript12);

        //    DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='NEW' or village=''))", "");
        //    Session["dsnotcorrectnew"] = ds_newpin;

        //    DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='f' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='OLD' or village='')) ", "");
        //    Session["dsnotcorrectold"] = ds_oldpin;

        //    btndealinfo.Enabled = false;
        //    btnwadideal.Enabled = false;
        //    btnmainsave.Enabled = false;
        //    pnlconfirm.Visible = false;
        //    btnpinchange.Enabled = true;

        //    return;
        //}

        Session["dsnotcorrectnew"] = null;
        Session["dsnotcorrectold"] = null;
        string confirmValue = Request.Form["confirm_value"];
        if (confirmValue == "No")
        {
            DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='NEW' or village=''))", "");
            Session["dsnotcorrectnew"] = ds_newpin;

            DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='f' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='OLD' or village='')) ", "");
            Session["dsnotcorrectold"] = ds_oldpin;

            btndealinfo.Enabled = false;
            btnwadideal.Enabled = false;
            btnmainsave.Enabled = false;

            pnlconfirm.Visible = false;

        }
        else
        {
            btnReport.Enabled = false;
            btncorrect.Enabled = false;
            btndealinfo.Enabled = false;
        }

      //  btncorrect.Enabled = true;


       
    }

    //protected void btnverify_Click(object sender, EventArgs e)
    //{
    //    DataSet ds_newpin = new DataSet();
    //    if (Session["dsnotcorrectnew"] == null)
    //    {
    //        ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and flag<>'N' and (village='NEW' or village=''))", "");
    //    }
    //    else
    //    {
    //        ds_newpin = (DataSet)Session["dsnotcorrectnew"];
    //    }

    //    if (ds_newpin != null && ds_newpin.Tables.Count > 0 && ds_newpin.Tables[0].Rows.Count > 0)
    //    {
    //        grdnewpin.DataSource = ds_newpin;
    //        grdnewpin.DataBind();
    //    }
    //}

    protected void Button2_Click(object sender, EventArgs e)
    {
        pnlconfirm.Visible = true;
        if (RadioButtonList1.SelectedIndex == 0 && RadioButtonList2.SelectedIndex == 0 && RadioButtonList3.SelectedIndex == 0)
        {
            string popupScript12 = "<script language='javascript'>alert('आपण सर्व प्रश्नांची उत्तरे होय अशी दिली आहेत.आपण केलेले काम योग्य आहे याची आपणास खात्री आहे .आता आपणास सदर फेरफार मध्ये काहीही बदल करता येणार नाही याची कृपया नोंद घ्यावी...!!!');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript12);
            btndealinfo.Enabled = true;
            btnwadideal.Enabled = false;
            btnmainsave.Enabled = false;
        }
        else
        {

            string popupScript12 = "<script language='javascript'>alert('आपण केलेले काम योग्य आहे याची आपणास खात्री नाही.कृपया खात्री करून घ्या.आपण सर्व्हे क्रमांक बदलणे option वापरून, जुन्या अथवा नवीन गावात ,नवीन सर्व्हे क्रमांकांमध्ये दुरुस्ती करू शकता...!!!');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript12);

            DataSet ds_newpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='t' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='NEW' or village=''))", "");
            Session["dsnotcorrectnew"] = ds_newpin;

            DataSet ds_oldpin = objclscommonfun.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".temp_wadi t , " + (string)Session["SchemaName"] + ".survey_no_assign s", "s.pin,s.pin1,s.pin2,s.pin3,s.pin4,s.pin5,s.pin6,s.pin7,s.pin8,s.newpin,s.newpin1,s.newpin2,s.newpin3,s.newpin4,s.newpin5,s.newpin6,s.newpin7,s.newpin8", "t.ccode=s.ccode and t.mut_no=s.mut_no and t.pin=s.pin  and t.pin1=s.pin1 and t.pin2=s.pin2 and t.pin3=s.pin3 and t.pin4=s.pin4  and t.pin5=s.pin5 and t.pin6=s.pin6 and t.pin7=s.pin7 and t.pin8=s.pin8  and t.ccode='" + Convert.ToString(Session["ccode"]) + "'and t.mut_no='" + txtmutno.Text + "' and t.movepin='f' and t.updatepin='t' and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".survey_no_assign where ccode='" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + txtmutno.Text + "' and (village='OLD' or village='')) ", "");
            Session["dsnotcorrectold"] = ds_oldpin;

            btndealinfo.Enabled = false;
            btnwadideal.Enabled = false;
            btnmainsave.Enabled = false;



        }
            
    }
}