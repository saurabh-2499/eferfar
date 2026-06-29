using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using NIC.WebLMISLibrary;
using Npgsql;
using System.Data.Common;
using System.ComponentModel;
using System.Reflection;
using System.Web.Caching;

public partial class template_pgVillageNameChange : System.Web.UI.Page
{
    clsCommonFunction objFun ;
    clsSurveyExchange objSurveyExchange ;    
    clscommonfunedit objedit ;

    clsValidInput objvalidip = new clsValidInput();

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

         objFun = new clsCommonFunction((clsUser)Session["User"]);
         objSurveyExchange = new clsSurveyExchange((clsUser)Session["User"]);
         objedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try {
            if (!IsPostBack)
            {
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
            }
            else
            {
                if (Convert.ToString(Session["pageid"]) != Convert.ToString(ViewState[Convert.ToString(Session["pageid"])]))
                {
                    try
                    {
                        Session["ccode"] = "";
                        Response.Redirect("utility_pgVillageSelection.aspx", true);
                    }
                    catch (Exception ex) { }
                    return;
                }
            }
        if (!IsPostBack)
        {
            if (Session["DataBaseName"] != null)

                if (Session["SchemaName"] != null)

                    if (Session["ccode"] != null)
                    {
                        hfVillageName.Value = Convert.ToString(Session["villagename"]);

                     
                    }
            if (Session["MutationDetail"] != null)
            {
                hfMut_No.Value = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                hdfMutType.Value = Convert.ToString(Session["MutationDetail"]).Split('#')[1];
            }

            lblmutype.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[2];
            lblMutNo.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
        }
        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    protected void btnprev_Click(object sender, EventArgs e)
    {
        Response.Redirect("utility_pgselectMutation.aspx");
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        pnlShowDeal.Visible = false;
       
            
        btnsave.Enabled = false;
        btnsave_btm.Enabled = false;
        btnReport6.Enabled = false;
        btnreport6d.Enabled = false;
        txtdeal.Text = "";
        
      
    }
    protected void btnreport6d_Click(object sender, EventArgs e)
    {
        OpenNewWindow("repo_Report_6D.aspx");
    }

    public void OpenNewWindow(string url)
    {
        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", String.Format("window.open('{0}')", url), true);
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        //string userExist = objedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
        //if (Convert.ToUInt32(userExist) == 0)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);
        //    return;
        //}
        try { 
                                
       
        if (txtdeal.Text.Trim().Replace("	", "") != "")
        {
            try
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
                                dbCommand.CommandType = CommandType.StoredProcedure;
                                //-----
                                try
                                {
                                    DataSet ds1 = new DataSet();
                                    ds1 = objedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_no='500001')", "pin limit 1", ref dbCommand);
                                    DataTable dtExchangeSurvey_table = new DataTable();
                                    ExchangeSurvey_table(ref dtExchangeSurvey_table);         
                                   
                                    objFun.funReturnstring_forUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", Convert.ToString(Session["ccode"]), ref dbCommand);

                                    bool status = objSurveyExchange.funInsertVillageNameChange(Convert.ToString(Session["DataBaseName"]).ToString(), Convert.ToString(Session["SchemaName"]).ToString(), ds1.Tables[0],dtExchangeSurvey_table, Convert.ToString(Session["ccode"]),txtNewVillage.Text, Convert.ToString(Session["UserName"]), ref lblMessage, ref dbCommand);

                                    //delete html712
                                    clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), ds1.Tables[0]);
                              
                                    if (status)
                                    {

                                        objFun.updateMutationNO(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(hfMut_No.Value), Convert.ToString(Session["UserName"]), ref dbCommand);
                                        //Release lock and set mut_no_flag to 1
                                        objFun.setMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T", ref dbCommand);
                                       
                                        
                                        txtdeal.Text = "";
                                        lblDealdetails.Text = "";
                                        txtAdeshNo.Text = "";
                                        txtDate.Text = "";
                                        txtNewVillage.Text = "";
                                        txtGRDate.Text = "";
                                        btnsave.Enabled = false;
                                        btnsave_btm.Enabled = false;
                                        dbCommand.Transaction.Commit();
                                    }
                                    else
                                    {
                                        dbCommand.Transaction.Rollback();
                                        return;
                                    }
                                    btnreport6d.Enabled = true;
                                    btnReport6.Enabled = true;
                                    btnprev.Enabled = true;
                                    btnCancel.Enabled = false;
                                    btnCancel_btm.Enabled = false;
                                    btn_show.Enabled = false;
                                    txtdeal.Enabled = false;
                                    lblMessage.Visible = true;                                   
                                    if (Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid"] != null)
                                        Cache.Remove(Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid");
                                }
                                catch (NpgsqlException x)
                                {
                                    if (x.Code == "55P03")
                                    {
                                        string popupscript = "alert('* सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.' )";
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                                    }
                                    else
                                    {
                                        string popupscript = "alert('" + x.Message.Replace("'", " ") + "' )";
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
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
                                    dbCommand.Transaction.Rollback();
                                    ExceptionHandling excpt = new ExceptionHandling();  string error="";
                                    if (Session["UserName"] != null)
                                         error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                    else
                                         error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                    lblMessage.Visible = true;
                                    lblMessage.Text = ex.Message; //"Select Survey Numbers related to Owner selected : "+ ex.Message;
                                    return;
                                }
                            }
                        }
                        connection.Close();

                        //--By Ar on 17/11/2014
                    }
            //    }
            //    else
            //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", "ECT();", true);

            //    if (rpt_othr != "")
            //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", "ECT_Other();", true);

            }

            catch (Exception ex)
            {
                ExceptionHandling excpt = new ExceptionHandling();  string error="";
                if (Session["UserName"] != null)
                     error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                else
                     error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));

                lblMessage.Visible = true;
                lblMessage.Text = "समस्या : माहिती साठवली नाही."; //"Select Survey Numbers related to Owner selected : "+ ex.Message;
                return;
            }
        }
        else
        {
            lblMessage.Visible = true;
            lblMessage.Text = "व्यवहाराचा तपशील तयार करा.";
        }

        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }

    private void ExchangeSurvey_table(ref DataTable dtboja)
    {

        try
        { 
        if (!objvalidip.IsValidInput("not special char", txtdeal.Text))
        {
            lblMessage.Visible = true;
            lblMessage.Text = "माहिती बरोबर भरा.";
            return;
        }
        else
        {


            string[] array = Convert.ToString(Session["Owner_name"]).Split('#');
            // strKhataOwner = strkhatano + "#" + strfname + "#" + strmname + "#" + strlname + "#" + strtopanname + "#";

            string[] arrmut_data = Convert.ToString(Session["MutationDetail"]).Split('#');
            // Mutpgdata = Convert.ToString(dlleditno.SelectedItem) + "#" + Convert.ToInt32(dlledittype.SelectedValue) + "#" + Convert.ToString(dlledittype.SelectedItem) + "#" + dtTranmut_info_date.ToString("MM-dd-yyyy") + "#" + dtTranMUTDATE.ToString("MM-dd-yyyy") + "#" + Convert.ToString(hfOperation.Value) + "#";

            createTable(ref dtboja, "ccode,mut_no,mut_type,Mut_name,ref_no1,ref_no2,ref_date1,ref_date2,mut_date,mut_info_date,fnameB,address,khata_no,seller_khata_no,fname,mname,lname,topan_name,tenure_code,tenure_sub_code,information,information_old,information_new,information_original,buyer_name,user_name");
            DataRow dr = dtboja.NewRow();

            dr["ccode"] = Convert.ToString(Session["ccode"]);
            dr["mut_no"] = hfMut_No.Value;
            dr["mut_type"] = arrmut_data[1];
            dr["mut_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[2];
            dr["ref_no1"] = "''";
            dr["ref_no2"] = "''";
            dr["ref_date1"] = "";
            dr["ref_date2"] = "";
            DateTime date = Convert.ToDateTime(arrmut_data[3].ToString());
          
            dr["mut_date"] = date.ToShortDateString();
            DateTime date2 = Convert.ToDateTime(arrmut_data[4].ToString());
         
            dr["mut_info_date"] = date2.ToShortDateString();
            dr["tenure_code"] = 54;
            //-------Change by Prashant--------------------

            string deal = lblDealdetails.Text.Replace('\n', '#')+ txtdeal.Text.Replace('\n', '#');
            dr["information"] = deal.Replace('\n', '#');
            dr["information_old"] = lblDealdetails.Text.Replace('\n', '#') + txtdeal.Text.Replace('\n', '#');
            Cache[Convert.ToString(Session["ccode"]) + Convert.ToString(Session["mut_no"]) + "TextDeal"] = lblDealdetails.Text.Replace('\n', '#') + txtdeal.Text.Replace('\n', '#');
           //-------------------end P-------------------------
            dr["information_original"] = Convert.ToString(Cache[Convert.ToString(Session["ccode"]) + Convert.ToString(Session["mut_no"]) + "TextDeal"]);

            dr["user_name"] = (string)Session["UserName"];
            dtboja.Rows.Add(dr);
            dtboja.AcceptChanges();
        }
        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }

    private void createTable(ref DataTable TableName, string colName)
    {
        //[-- this function is to create table --]
        string[] strSplitArr = colName.Split(',');
        int count = strSplitArr.Length;
        TableName.Columns.Clear();
        for (int i = 0; i < count; i++)
            TableName.Columns.Add(strSplitArr[i]);
        TableName.AcceptChanges();
    }
    protected void btn_show_Click(object sender, EventArgs e)
    {
        try
        {
            if( txtNewVillage.Text=="" || txtDate.Text=="" || txtGRDate.Text=="" || txtAdeshNo.Text=="")
            {
                string popupScript = "alert('कृपया, योग्य माहिती भरा.')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            }
          

        pnlShowDeal.Visible = true;
            //----------------Change by Prashant----------------
       // txtdeal.Text = "सर्व्हे / गट क्रमांक अदलाबदली \n";
        lblDealdetails.Text = "";
        txtdeal.Text = "";
        lblDealdetails.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[2]+" \n "+"<br/>फेरफाराचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "<br/>माहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4]+"\n";
            //-----------------end P----------------------
       // txtdeal.Text = "मा. अधिकारी " + txtTahsildar.Text + " यांच्याकडील आदेश क्र " + txtAdeshNo.Text + " अन्वये निवडलेले गाव "+ddlVillage.SelectedItem.Text+" याचे नाव "+txtNewVillage.Text+" असे बदलण्यात आले..";

        txtdeal.Text = "महाराष्ट्र जमीन महसूल अधिनियम १९६६ चे कलम ४ अन्वये " + Convert.ToString(Session["villagename"]) + "या महसुली गावचे नावात दुरुस्ती करून बदल करण्याची अधिसूचना माहाराष्ट्र शासन राजपत्रात दि." + txtGRDate.Text + " रोजी प्रसिद्ध झाली असून तसे अ महसूल अभिलेखामध्ये बदल करण्या बाबत जिल्हाधिकारी कार्य्यालयाचे आदेश क्रमांक "+txtAdeshNo.Text+" दिनांक " + txtDate.Text + " चे आदेशान्वये बदल करण्यासाठी हा फेरफार नोंदविण्यात आला आहे . आज पासून " + System.DateTime.Now.ToShortDateString() + " तालुक्यातील " + Convert.ToString(Session["TalukaName"]) + " हे मूळ गाव " + txtNewVillage.Text + " नावाने ओळखले जाईल . ";
        //int i = 1;
        //foreach(DataRow dr in dt.Rows)
        //{
        //    string survey = "";
        //    if(i==1)
        //    {
        //        for (int j = 1; j <= 8;j++)
        //        {
        //            if(Convert.ToString(dr[j+1])!="")
        //            {
        //                survey = survey + Convert.ToString(dr[j])+"/";
        //            }
        //            else
        //            {
        //                survey = survey + Convert.ToString(dr[j]);
        //            }
                    
        //        }
        //            txtdeal.Text = txtdeal.Text + "\nपहिला सर्व्हे : "+survey+"\n";
        //    }
        //    else
        //    {
        //        for (int j = 1; j <= 8; j++)
        //        {
        //            if (Convert.ToString(dr[j + 1]) != "")
        //            {
        //                survey = survey + Convert.ToString(dr[j]) + "/";
        //            }
        //            else
        //            {
        //                survey = survey + Convert.ToString(dr[j]);
        //            }

        //        }
        //        txtdeal.Text = txtdeal.Text + "दुसरा सर्व्हे : " + survey;
        //    }
        //    i++;
        //}

       // bool status = objSurveyExchange.funInsertSurveyExchangePreview(Convert.ToString(Session["DataBaseName"]).ToString(), Convert.ToString(Session["SchemaName"]).ToString(), dt, dtExchangeSurvey_table, Convert.ToString(Session["UserName"]), ref lblMessage);
                                  
        btnsave.Enabled = true;
        btnsave_btm.Enabled = true;
        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
        }
    }
    
   
}