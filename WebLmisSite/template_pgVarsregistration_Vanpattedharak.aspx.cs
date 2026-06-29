using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;
using System.IO;
using NIC.WebLMISLibrary;
using System.Diagnostics;
using Npgsql;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Reflection;

using System.Configuration;
using System.Collections;
using System.Data.Common;

public partial class template_pgVarsregistration_Vanpattedharak : System.Web.UI.Page
{

    #region "[[[ Golbal variable]]]]]"
    DataTable NewPurTable = new DataTable("tblVarsvanpatte");
    DataTable NewVarsTable = new DataTable("tblnewVarsvanpatte");
    clsDateTime objClsDatetme = new clsDateTime();
    DataTable Dthaksod = new DataTable("tblhaksod");
    clsValidInput objvalidip = new clsValidInput();
   
    clsCommonFunction obj;
    ClsVarsInformation objClsVarsInformation;
    clsvanapattevaras clsvanpatte;
    clscommonfunedit objclscommonfunedit;
    ClsSellerDetail objSeller;
    clscommonfun objclscommon;
    clsCommonFunc func;

    DataTable dtpin = new DataTable();
    DataTable dt = new DataTable();
    DataTable dthaksodnew = new DataTable();
    DataRow Drow;

    string transactionid = string.Empty;
    #endregion
    //code commenting on 30-11-2019
    //page init event - here we are initialising all class library objects by using object of User class     
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
        obj = new clsCommonFunction((clsUser)Session["User"]);
        objClsVarsInformation = new ClsVarsInformation((clsUser)Session["User"]);
        clsvanpatte = new clsvanapattevaras((clsUser)Session["User"]);
        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objSeller = new ClsSellerDetail((clsUser)Session["User"]);
        objclscommon = new clscommonfun((clsUser)Session["User"]);
        func = new clsCommonFunc((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
    }


    #region"[[[   Event  ]]]"
    // This is page load event where we are  executing some code which need to be executed on first time or every page load    

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //if the page is first time loading then create a new id and assign it to Session["pageid"] also assign its value to viewstate, name of viewstate is value of 
            //Session["pageid"] (This logic is written for restrict user from openning multiple web forms at same time)           

            if (!IsPostBack)
            {
                              
                    bindapprovedapplicationgrid((String)Session["ccode"], "A");

                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
            }
            else
            {
                //when value of Session["pageid"] is not matching with the value of viewstate means user opens anather window
                //then redirect control to pgvillageselection page              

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


            filepratidnyapatra.Attributes["onchange"] = "UploadFile(this)";
            
            
            lblMessagehow.Text = "";
            pnlPopup.Visible = false;
            //if text of input controls have special chracters then stop current event and give user an appropriate message        
            if (!obj.validateTextBox_IsSpecialChar(ref txtArjadar) || !obj.validateTextBox_IsSpecialChar(ref txtdate) || !obj.validateTextBox_IsSpecialChar(ref txtdeal) || !obj.validateTextBox_IsSpecialChar(ref txtNameCriteria)  )
            {
                
                lblMessagehow.Text = "कृपया, योग्य माहिती भरा.";
                lblMessagehow.Visible = true;
                return;
            }
            if (!IsPostBack)
            {









                SetFocus(ImageButton1);
                //if session of district,taluka and village name is not null then assign session value to the respective label
                if (Session["DataBaseName"] != null)

                    if (Session["SchemaName"] != null)

                        if (Session["ccode"] != null)
                        {
                            lblvillagename.Text = Convert.ToString(Session["villagename"]);
                            lbldistrictname.Text = Convert.ToString(Session["DistrictName"]);
                            lbltalukaname.Text = Convert.ToString(Session["TalukaName"]);
                        }
                //set operaion type session value to the respective hiddenfield variable
                if (Session["UserOprationType"] != null)
                {
                    hdfOprType.Value = Convert.ToString(Session["UserOprationType"]).Split('#')[1];
                    hdfuserid.Value = Convert.ToString(Session["UserOprationType"]).Split('#')[0];
                }
               // set hidden fiels value of mut_no and mut_type as per session value of MutationDetail variable
                if (Session["MutationDetail"] != null)
                {
                    hdfMutno.Value = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                    hdfMutType.Value = Convert.ToString(Session["MutationDetail"]).Split('#')[1];

                     
                    hdfMutName.Value = Convert.ToString(Session["MutationDetail"]).Split('#')[2];
                    lblMutNo.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
                    lblmutype.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[2];
                }

                // Cache[Page.Request.FilePath + "page_heading"] = "वारस नोंद";
                //assign marathi name of current user to the lblusername label of innermaster master page
                Label lblusername = (Label)Master.FindControl("lblusername");
                lblusername.Text = Convert.ToString(Session["UserName"]);
                //objClsVarsInformation.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), ddlregistername, "distinct khata_no||'#'||usrno,(fname || ' ' || mname||' '|| lname) As name", "form7_khata", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and marked<>'Y'");
                //objClsVarsInformation.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ddlregistername, "distinct khata_no||'#'||usrno,(fname || ' ' || mname||' '|| lname) As pname", "form7_khata", Convert.ToString(Session["ccode"]), 'Y');

                //toggling of input controls as per operation type
                this.funEnableDisable(false, hdfOprType.Value.ToString());
                //set some input validations by setting javascript function to the keypress event of the text box
                txtArjadar.Attributes.Add("onkeypress", "IsNOTName(this,event)");
               // txtvarsregiserno.Attributes.Add("onkeypress", "IsDigit(this,event)");
               // txtvarsregiserno.Attributes.Add("onkeypress", "IsDigit(this,event)");
                //txtNameCriteria.Attributes.Add("onkeypress", "IsNOTName(this,event)");



            }


            //if rows of dgvAllkhatano are zero then set pnlSurvey and pnlWarasNames panels to visible false
            //else check mutation type and as per mutation requrement show pnlWarasNames pelel
            if (dgvAllkhatano.Rows.Count == 0)
            {
                pnlSurvey.Visible = false;
                pnlWarasNames.Visible = false;
            }
            else
            {

                if (hdfMutType.Value == "72")
                {
                    pnlWarasNames.Visible = true;
                }
            }
            //lblMessage.Text = "";
            #region [---Temporary tables save logic Dt.:24-06-2015---]
            // generation of new transaction id which is used to temporary mutation save
            transactionid = objclscommon.funReturnSingleValue("rcis_uni.tbl_tmp_varas_grid1", "max(transactionid)+1", "district_code='" + Session["DistCode"].ToString() + "' and taluka_code='" + Session["TalukaCode"].ToString() + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            if (transactionid == null || transactionid == "")//Indicates that the transaction is null i.e. No data present in the temporary tables
                transactionid = "1";//So by default we set it to 1
            lblTransactionId.Text = transactionid;
            #endregion

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

            lblMessagehow.Text = error;
            lblMessagehow.Visible = true;
        }

    }



    //this is click event of btnSaveDocInfo button which is used for
    protected void btnSaveDocInfo_Click(object sender, EventArgs e)
    {
        {
            //check of any previous data is exist in temporary tables if data found then first delete the previous data and then save current mutation data
            int cnt1 = objclscommon.funReturnSingleValueInt("rcis_uni.tbl_tmp_varas_grid1", "count(*)", "transactionid=" + lblTransactionId.Text + " and district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

            int cnt2 = objclscommon.funReturnSingleValueInt("rcis_uni.tbl_tmp_varas_gridpin", "count(*)", "transactionid=" + lblTransactionId.Text + " and district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

            int cnt3 = objclscommon.funReturnSingleValueInt("rcis_uni.tbl_tmp_varas_other", "count(*)", "transactionid=" + lblTransactionId.Text + " and district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

            DataTable dtvaras = new DataTable();
            DataTable dtvarasnew = new DataTable();
            DataTable allpin = new DataTable();
            Varas_tablenew(ref dtvaras);

            DataRow drow1 = dtvaras.Rows[0];

            dtvarasnew = (DataTable)Session["tblVars"];
            allpin = (DataTable)Session["allkhata"];

            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["Linkage Connection String1"].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
            using (System.Data.Common.DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                System.Data.Common.DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    System.Data.Common.DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        dbCommand.Transaction = dbTransaction;
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        try
                        {
                            if (Session["tblVars"] != null && dgvAllkhatano.Rows.Count > 0)
                            {

                                if (cnt1 > 0)//Indicates that there are some records already present. So we delete those records first
                                    objclscommon.funDeleteRecord("", "rcis_uni.tbl_tmp_varas_grid1", "transactionid=" + lblTransactionId.Text + " and district_code='" + Session["DistCode"].ToString() + "' and taluka_code='" + Session["TalukaCode"].ToString() + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", ref dbCommand);

                                int k = 0;
                                //tbl_tmp_varas_grid1 table is used to store varas information like varas name,age,relation etc
                                foreach (DataRow drow in dtvarasnew.Rows)
                                {
                                    string col_name = "", col_value = "";
                                    col_name = "transactionid,district_code,taluka_code,ccode, mut_no,usrno,fname,mname,lname,topan_name,buyer_age,buyer_relation,buyer_apk";
                                    col_value = "'" + lblTransactionId.Text + "','" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "','" + Convert.ToString(Session["ccode"]) + "'," + lblMutNo.Text + ",'" + Convert.ToString(drow["usrno"]);
                                    col_value += "','" + Convert.ToString(drow["fname"]) + "','" + Convert.ToString(drow["mname"]) + "','" + Convert.ToString(drow["lname"]) + "','" + Convert.ToString(drow["topan_name"]) + "','" + Convert.ToInt32(drow["buyer_age"]) + "','" + Convert.ToString(drow["buyer_relation"]) + "','" + Convert.ToString(drow["buyer_apk"]) + "'";

                                    // objclscommon.funInserSingleRecord("rcis_uni.tbl_tmp_varas_grid1", col_name, col_value);
                                    k = objclscommon.funInserSingleRecord("", "rcis_uni.tbl_tmp_varas_grid1", col_name, col_value, ref dbCommand);
                                }

                                if (cnt2 > 0)
                                    objclscommon.funDeleteRecord("", "rcis_uni.tbl_tmp_varas_gridpin", "transactionid=" + lblTransactionId.Text + " and district_code='" + Session["DistCode"].ToString() + "' and taluka_code='" + Session["TalukaCode"].ToString() + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", ref dbCommand);
                                //tbl_tmp_varas_gridpin table is used to store survey numbers
                                foreach (DataRow dr in allpin.Rows)
                                {
                                    string col_name = "", col_value = "";
                                    col_name = "transactionid,district_code,taluka_code,ccode,mut_no,pin,pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8";
                                    col_value = "'" + lblTransactionId.Text + "','" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "','" + Convert.ToString(Session["ccode"]) + "'," + lblMutNo.Text + ",'" + Convert.ToString(dr["pin"]);
                                    col_value += "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "'";

                                    // objclscommon.funInserSingleRecord("rcis_uni.tbl_tmp_varas_gridpin", col_name, col_value);
                                    k = objclscommon.funInserSingleRecord("", "rcis_uni.tbl_tmp_varas_gridpin", col_name, col_value, ref dbCommand);
                                }

                                if (cnt3 > 0)
                                    objclscommon.funDeleteRecord("", "rcis_uni.tbl_tmp_varas_other", "transactionid=" + lblTransactionId.Text + " and district_code='" + Session["DistCode"].ToString() + "' and taluka_code='" + Session["TalukaCode"].ToString() + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", ref dbCommand);

                                //tbl_tmp_varas_other table is used to store other information like arjdar name,varas date, varas registration name etc.
                                {
                                    string col_name = "", col_value = "";
                                    col_name = "transactionid,district_code,taluka_code,ccode, mut_no,date1, namecriteria, registername, arjadar, varsregiserno, varsdate, deal_text";
                                    col_value = "'" + lblTransactionId.Text + "','" + Session["DistCode"].ToString() + "','" + Session["TalukaCode"].ToString() + "','" + Convert.ToString(Session["ccode"]) + "'," + lblMutNo.Text + ",'" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow1["date"])) + "','" + txtNameCriteria.Text + "','" + ddlregistername.SelectedValue + "','" + Convert.ToString(drow1["Arjadar"]) + "','" + Convert.ToString(drow1["varsregiserno"]);
                                    col_value += "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow1["varsdate"])) + "','" + Convert.ToString(drow1["deal"]) + "'";

                                    // objclscommon.funInserSingleRecord("rcis_uni.tbl_tmp_varas_other", col_name, col_value);
                                    k = objclscommon.funInserSingleRecord("", "rcis_uni.tbl_tmp_varas_other", col_name, col_value, ref dbCommand);
                                }

                                dbTransaction.Commit();
                                lblMessagehow.Visible = true;
                                lblMessagehow.Text = "माहिती साठवली!!!";
                                lblMessagehow.Visible = true;
                            }

                            else
                            {
                                //string popupScript = "alert('कृपया आवश्यक माहिती भरा!!!')";
                                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                                lblMessagehow.Text = "कृपया आवश्यक माहिती भरा!!!";
                            }
                        }

                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                            if (Session["UserName"] != null)
                                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            //string popupScript = "alert('" + error + "')"; //Response.Redirect("Logout.aspx", false);
                            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            lblMessagehow.Text = error;
                        }

                    }
                }
                connection.Close();
            }

            //string popupScript12 = "alert('कृपया सदरचा जतन क्रमांक व त्याची माहिती यांची नोंद आपणाकडे ठेवा.')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript12, true);

            lblMessagehow.Text = "कृपया सदरचा जतन क्रमांक व त्याची माहिती यांची नोंद आपणाकडे ठेवा.";
        }

    }

    // this is click event of btnContinue button which is used to see previously saved transaction ids 
    protected void btnContinue_Click(object sender, EventArgs e)
    {
        try
        {
            pnlHolder.Visible = true;
            pnltrans.Visible = true;
            if (hdfMutType.Value == "5" || hdfMutType.Value == "28" || hdfMutType.Value == "60" || hdfMutType.Value == "34" || hdfMutType.Value == "33")
            {
                pnlWarasNames.Visible = true;
            }
            lbltrans.Visible = true;
            drpTransactionID.Visible = true;
            DataSet ds_transaction = objclscommon.funReturnDataSet("rcis_uni.tbl_tmp_varas_grid1", "distinct transactionid,transactionid", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "transactionid");
            //if (ds_transaction.Tables.Count > 0 && ds_transaction.Tables[0].Rows.Count == 1)
            //{
            //    lblTransactionId.Text = ds_transaction.Tables[0].Rows[0]["transactionid"].ToString();
            //    fillTransDetails();
            //}

            if (ds_transaction.Tables.Count > 0 && ds_transaction.Tables[0].Rows.Count > 0)
            {
                drpTransactionID.DataSource = ds_transaction.Tables[0].DefaultView;
                drpTransactionID.DataValueField = ds_transaction.Tables[0].Columns[0].ColumnName;
                drpTransactionID.DataTextField = ds_transaction.Tables[0].Columns[0].ColumnName;
                drpTransactionID.DataBind();
                drpTransactionID.Items.Insert(0, "--निवडा--");
                drpTransactionID.SelectedIndex = 0;

                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_transaction').style.display = 'block';", true);
            }
            else
            {
                //string popupScript = "alert('माहिती सापडली नाही')"; //Response.Redirect("Logout.aspx", false);
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                lblMessagehow.Text = "माहिती सापडली नाही";
                //lblMessage.Text = "No data found";
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')"; //Response.Redirect("Logout.aspx", false);
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    //this is SelectedIndexChanged event of drpTransactionID dropdownlist
    //which is used to show previously saved data
    protected void drpTransactionID_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //as per mutation type requirement (like waras,apak,ekume ets) show pnlWarasNames waras panel 
            if (hdfMutType.Value == "5" || hdfMutType.Value == "28" || hdfMutType.Value == "60" || hdfMutType.Value == "34" || hdfMutType.Value == "33")
            {
                pnlWarasNames.Visible = true;
            }
            if (lblTransactionId.Text == "")
                lblTransactionId.Text = drpTransactionID.SelectedItem.Value;//Set the selected transaction id to the label on the page

            if (drpTransactionID.SelectedIndex != 0)
            {
                lblTransactionId.Text = drpTransactionID.SelectedItem.Value;
            }

            //Following line of code disables the popup that was showing the dropdownlist
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_transaction').style.display = 'none';", true);

            //Following is a user defined function that fetches data from temp tables from linkageDB and binds it to the Session and then to the gridview
            fillTransDetails();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')"; //Response.Redirect("Logout.aspx", false);
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    //function used to create temporary table to store waras information
    //assign value of the input field to temporaty tables respective field
    private void Varas_tablenew(ref DataTable dtvaras)
    {
        {
            createTable(ref dtvaras, "date,Arjadar,varsregiserno,varsdate,deal,registername");
            DataRow dr = dtvaras.NewRow();

            if (txtdate.Text != "")
                dr["date"] = txtdate.Text;
            else
                dr["date"] = "1999-01-01";

            dr["Arjadar"] = txtArjadar.Text;

          //  dr["varsregiserno"] = txtvarsregiserno.Text;

            //if (txtvarsdate.Text != "")
            //    dr["varsdate"] = txtvarsdate.Text;
            //else
            //    dr["varsdate"] = "1999-01-01";
            //----------------change by Prashant--------------
            dr["deal"] = lblDealdetails.Text + txtdeal.Text;
            //-------------end P------------------
            dr["registername"] = ddlregistername.SelectedValue;

            dr["registername"] = ddlregistername.SelectedItem.Text;



            dtvaras.Rows.Add(dr);
            dtvaras.AcceptChanges();
        }
    }

    //function which is used to show previosly saved trmporary data
    protected void fillTransDetails()
    {
        //Here we fetch data from LinkageDB's temporary tables into local dataset objects for the current transaction id, district code , taluka cod and ccode
        // DataSet ds_doc_details = objclscommon.funReturnDataSet("rcis_uni.tbl_tmp_varas_details", "*", "transactionid=" + lblTransactionId.Text + " and district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
        //tbl_tmp_varas_grid1 stores varas information 
        DataSet ds_doc_grid1 = objclscommon.funReturnDataSet("rcis_uni.tbl_tmp_varas_grid1", "*", "transactionid=" + lblTransactionId.Text + " and district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
        //tbl_tmp_varas_gridpin stores survey numbers
        DataSet ds_doc_gridpin = objclscommon.funReturnDataSet("rcis_uni.tbl_tmp_varas_gridpin", "*", "transactionid=" + lblTransactionId.Text + " and district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
        //tbl_tmp_varas_other stores other information like arjadar name, varas date, varas registration date etc.
        DataSet ds_doc_other = objclscommon.funReturnDataSet("rcis_uni.tbl_tmp_varas_other", "*", "transactionid=" + lblTransactionId.Text + " and district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "");

        if (ds_doc_other.Tables.Count > 0 && ds_doc_other.Tables[0].Rows.Count > 0)
        {
            if (func.ConvertDateToMMddyyyyFormat(ds_doc_other.Tables[0].Rows[0]["date1"].ToString()) != "01/01/1999")
            {
                // txtdate.Text = func.ConvertDateToMMddyyyyFormat(ds_doc_other.Tables[0].Rows[0]["date1"].ToString());
                DateTime dateAndTime = (DateTime)ds_doc_other.Tables[0].Rows[0]["date1"];
                txtdate.Text = dateAndTime.ToString("dd/MM/yyyy");
            }

            else
                txtdate.Text = "";

            txtNameCriteria.Text = ds_doc_other.Tables[0].Rows[0]["NameCriteria"].ToString();

            if (func.ConvertDateToMMddyyyyFormat(ds_doc_other.Tables[0].Rows[0]["varsdate"].ToString()) != "01/01/1999")
            {
                // txtvarsdate.Text = func.ConvertDateToMMddyyyyFormat(ds_doc_other.Tables[0].Rows[0]["varsdate"].ToString());
                DateTime dateAndTime2 = (DateTime)ds_doc_other.Tables[0].Rows[0]["varsdate"];
                //txtvarsdate.Text = dateAndTime2.ToString("dd/MM/yyyy");
            }
            else
               // txtvarsdate.Text = "";

           // txtvarsregiserno.Text = ds_doc_other.Tables[0].Rows[0]["varsregiserno"].ToString();
            txtArjadar.Text = ds_doc_other.Tables[0].Rows[0]["Arjadar"].ToString();

            //ddlregistername.DataValueField = ds_doc_other.Tables[0].Rows[0]["registername"].ToString();
            //ddlregistername.DataTextField = ds_doc_other.Tables[0].Rows[0]["registername"].ToString();
            //ddlregistername.DataBind();

            ddlregistername.Items.Insert(0, ds_doc_other.Tables[0].Rows[0]["registername"].ToString());

            txtdeal.Text = ds_doc_other.Tables[0].Rows[0]["deal_text"].ToString();

            //  txtregistername.Text = ds_doc_details.Tables[0].Rows[0]["registername"].ToString();

        }

        //grid gvKhataOwners
        Session["tblVars"] = null;

        if (Session["tblVars"] == null)
        {
            this.CreateTable("grvVars");


            DataTable dt_grvVars = (DataTable)Session["tblVars"];

            foreach (DataRow dr in ds_doc_grid1.Tables[0].Rows)
            {
                DataRow row = dt_grvVars.NewRow();
                row["usrno"] = Convert.ToString(dr["usrno"]);
                row["fname"] = Convert.ToString(dr["fname"]);
                row["mname"] = Convert.ToString(dr["mname"]);
                row["lname"] = Convert.ToString(dr["lname"]);
                row["topan_name"] = Convert.ToString(dr["topan_name"]);
                row["buyer_age"] = Convert.ToString(dr["buyer_age"]);
                row["buyer_relation"] = Convert.ToString(dr["buyer_relation"]);
                row["buyer_apk"] = Convert.ToString(dr["buyer_apk"]);
               

                dt_grvVars.Rows.Add(row);
            }
            Session["tblVars"] = dt_grvVars;
            this.FillSellerOrBuyerDetails(grvVars, (DataTable)Session["tblVars"]);
        }

        // Session["allkhata"]
        //dgvEffectareano
        Session["allkhata"] = null;

        if (Session["allkhata"] == null)
        {
            this.CreateTable("dgvEffectareano");


            DataTable dt_dgvEffectareano = (DataTable)Session["allkhata"];

            foreach (DataRow drpin in ds_doc_gridpin.Tables[0].Rows)
            {
                DataRow rowpin = dt_dgvEffectareano.NewRow();
                rowpin["pin"] = Convert.ToString(drpin["khata_no"]);
                //rowpin["pin1"] = Convert.ToString(drpin["pin1"]);
                //rowpin["pin2"] = Convert.ToString(drpin["pin2"]);
                //rowpin["pin3"] = Convert.ToString(drpin["pin3"]);
                //rowpin["pin4"] = Convert.ToString(drpin["pin4"]);
                //rowpin["pin5"] = Convert.ToString(drpin["pin5"]);
                //rowpin["pin6"] = Convert.ToString(drpin["pin6"]);
                //rowpin["pin7"] = Convert.ToString(drpin["pin7"]);
                //rowpin["pin8"] = Convert.ToString(drpin["pin8"]);

                dt_dgvEffectareano.Rows.Add(rowpin);
            }
            Session["allkhata"] = dt_dgvEffectareano;
            this.FillSellerOrBuyerDetails(dgvAllkhatano, (DataTable)Session["allkhata"]);
        }
    }
    //end of code commenting 30/11/2019

    private void FillSellerOrBuyerDetails(GridView grd, DataTable dt)
    {
        if (dt != null && dt.Rows.Count > 0)
        {
            grd.DataSource = dt;
            grd.DataBind();
        }
        else
        {
            dt.Rows.Add(dt.NewRow());
            grd.DataSource = dt;
            grd.DataBind();

            if (dt.Rows.Count == 1) dt.Rows.RemoveAt(0);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            //string userExist = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
            //if (Convert.ToUInt32(userExist) == 0)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);

            //    return;
            //}
            btn_show.Enabled = false;
            txtdeal.Enabled = false;

            string check = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".preview_comments", " distinct entry_verify ", "mut_no=" + hdfMutno.Value + " and ccode = '" + Convert.ToString(Session["ccode"]) + "'", "");

            if (check == "Yes")
            {
                if (txtdeal.Text.Trim().Replace("	", "") != "")
                {

                    if (hdfMutno.Value == "")
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = "फेरफार क्रमांक उपलब्ध नाही";
                        return;
                    }
                    if (Convert.ToString(Session["ccode"]) == "")
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = "कृपया, गाव निवडा ";
                        return;
                    }


                    Session["verifyflag"] = "True";
                    DataTable dtpin = new DataTable();
                    DataTable dt_allkhata = new DataTable();
                    if (Session["verifyflag"].ToString() == "True" || Session["verifyflag"] != "null")
                    {
                        if (dgvEffectKhataNo.Rows.Count == 0)
                        {
                            lblMessage.Visible = true;
                            pnlShowDeal.Visible = false;
                            lblMessage.Text = "या वनपट्टेधारकाच्या नावे खाते क्रमांक उपलब्ध नाही ";
                            return;
                        }
                        else
                        {

                            this.createTable(ref dt_allkhata, "khata_no,name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                            foreach (GridViewRow gvrow in dgvEffectKhataNo.Rows)
                            {
                            
                                DataRow Drow = dt_allkhata.NewRow();
                                Drow["khata_no"] = ((Label)gvrow.FindControl("lblkhata_no")).Text;
                                Drow["pin"] = ((Label)gvrow.FindControl("lblpin")).Text;
                                Drow["pin1"] = ((Label)gvrow.FindControl("lblpin1")).Text;
                                Drow["pin2"] = ((Label)gvrow.FindControl("lblpin2")).Text;
                                Drow["pin3"] = ((Label)gvrow.FindControl("lblpin3")).Text;
                                Drow["pin4"] = ((Label)gvrow.FindControl("lblpin4")).Text;
                                Drow["pin5"] = ((Label)gvrow.FindControl("lblpin5")).Text;
                                Drow["pin6"] = ((Label)gvrow.FindControl("lblpin6")).Text;
                                Drow["pin7"] = ((Label)gvrow.FindControl("lblpin7")).Text;
                                Drow["pin8"] = ((Label)gvrow.FindControl("lblpin8")).Text;
                                Drow["name"] = ((Label)gvrow.FindControl("lblname")).Text;
                                dt_allkhata.Rows.Add(Drow);
                            }

                            if (dt_allkhata.Rows.Count == 0)
                            {
                                //string popupScript = "alert('कृपया, खाता क्रमांक निवडा.')";
                                // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                lblMessagehow.Text = "कृपया, वनपट्टेधारक खाता क्रमांक निवडा.";
                                return;
                            }

                        }

                        if (hdfMutType.Value == "72" || hdfMutType.Value == "34" || hdfMutType.Value == "60" || hdfMutType.Value == "28" || hdfMutType.Value == "33")
                        {
                            if (Session["tblVars"] == null || ((DataTable)Session["tblVars"]).Rows.Count == 0)
                            {
                                //lblMessage.Visible = true;
                                //if (hdfMutType.Value == "34" || hdfMutType.Value == "60")
                                //{
                                //    lblMessage.Text = "बदल झालेले नवीन नाव टाका.";
                                //}
                                //if (hdfMutType.Value == "5" || hdfMutType.Value == "28")
                                //{
                                //    lblMessage.Text = "वारसदाराचे नाव टाका.";
                                //}
                                //if (hdfMutType.Value != "28" && hdfMutType.Value != "33")
                                //{
                                //    return;
                                //}
                            }
                            else
                                dt = (DataTable)Session["tblVars"];
                        }
                        DateTime date1 = new DateTime();
                        DateTime date2 = new DateTime();

                        //if (txtdate.Text != "" && txtvarsdate.Text != "")
                        //{
                            date1 = Convert.ToDateTime(txtdate.Text);
                            date2 = DateTime.Now;
                       // }
                        string[] mutdate = new string[5];
                        string mutdate1 = "", mutdate2 = "";

                        if (Session["Dthaksod"] == null || ((DataTable)Session["Dthaksod"]).Rows.Count == -1)
                        {
                            dthaksodnew = null;
                        }
                        else
                        {
                            dthaksodnew = (DataTable)Session["Dthaksod"];
                        }

                        dtpin = clsvanpatte.funReturnSurveyNumbers(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), dt_allkhata);


                        #region [---Check Survey---]
                        DataTable dtchk = new DataTable();
                        int flag_1_3_10 = 0, flag_all_dup = 0, flag_pk_dup = 0, flag_DI = 0, flag_Othr_Rpt = 0;

                        string rpt_othr = string.Empty, rpt_names = string.Empty, DBATool = string.Empty;

                        string wrongEffects_pending_mutations = obj.funCheckMutationOnSurvey_WithWrongEffects(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dtpin, Convert.ToString(Session["ccode"]));
                        if (wrongEffects_pending_mutations != "0")
                        {
                            string popupScript = "alert('सदर सर्व्हे क्रमांकावर मंडळ अधिकारी यांचे मार्फत यापूर्वीचा फेरफार (" + wrongEffects_pending_mutations + ") योग्यरित्या प्रमाणित न झाल्याचा शेरा नमूद असल्यामुळे या सर्व्हे क्रमांकावर फेरफार तो पर्यंत घेता येणार नाही जोपर्यंत या सर्व्हे क्रमांकावर ग्राम महसूल अधिकारी यांचे द्वारा दुरुस्तीची कारवाई केली जात नाही. दुरुस्तीची कारवाई पूर्ण झाले नंतर सदर सर्व्हे क्रमांक फेरफार घेण्यासाठी उपलब्ध होईल याची कृपया नोंद घ्यावी.');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                            return;
                        }


                        string ODU_pending_mutations = obj.funCheckMutationOnSurvey_ODU(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dtpin, Convert.ToString(Session["ccode"]));
                        if (ODU_pending_mutations != "0")
                        {
                            string popupScript = "alert('सदर सर्वे क्रमांकावर " + ODU_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            lblMessagehow.Text = "सदर सर्वे क्रमांकावर " + ODU_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.";
                            return;
                        }
                        string Edit_pending_mutations = obj.funCheckMutationOnSurvey_Edit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dtpin, Convert.ToString(Session["ccode"]));
                        if (Edit_pending_mutations != "0")
                        {
                            //string popupScript = "alert('सदर सर्वे क्रमांकावर " + Edit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            lblMessagehow.Text = "सदर सर्वे क्रमांकावर " + Edit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.";
                            return;
                        }
                        string ReEdit_pending_mutations = obj.funCheckMutationOnSurvey_ReEdit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dtpin, Convert.ToString(Session["ccode"]));
                        if (ReEdit_pending_mutations != "0")
                        {
                            //string popupScript = "alert('सदर सर्वे क्रमांकावर " + ReEdit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            lblMessagehow.Text = "सदर सर्वे क्रमांकावर " + ReEdit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.";
                            return;
                        }

                        //int GovernmentLand = obj.funCheckGovernmentLand_BojaWaras(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dtpin, Convert.ToString(Session["ccode"]));

                        //if (GovernmentLand > 0)
                        //{// 06-009-2023 coometed to check whether govt Land Or NOt

                        //    lblMessagehow.Text = "सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.";
                        //    Session["allkhata"] = null;
                        //    dgvEffectKhataNo.DataSource = null;
                        //    dgvEffectKhataNo.DataBind();
                        //    return;
                        //}
                        //string restricted_types = obj.funCheckSurveyType(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dtpin, Convert.ToString(Session["ccode"]));

                        //if (restricted_types == "GovernmentLand")
                        //{
                        //    //string popupScript = "alert('सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.');";
                        //    //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        //    lblMessagehow.Text = "सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.";
                        //    Session["allkhata"] = null;
                        //    dgvEffectKhataNo.DataSource = null;
                        //    dgvEffectKhataNo.DataBind();
                        //    return;
                        //}

                        string pending_mutations = obj.funCheckMutationOnSurvey(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), dtpin, Convert.ToString(Session["ccode"]));

                        if (pending_mutations.Contains("X"))
                        {
                            string mutation_list = "";
                            string[] arr;
                            arr = new string[pending_mutations.Split('#').Length];
                            arr = pending_mutations.Split('#');

                            for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                            {
                                mutation_list += arr[i];
                            }
                            mutation_list.TrimEnd(' ');
                            mutation_list.TrimEnd(',');

                            string popupScript = "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            return;

                        }

                        else if (pending_mutations.Contains("W"))
                        {
                            string mutation_list = "";
                            string[] arr;
                            arr = new string[pending_mutations.Split('#').Length];
                            arr = pending_mutations.Split('#');

                            for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                            {
                                mutation_list += arr[i];
                            }
                            mutation_list.TrimEnd(' ');
                            mutation_list.TrimEnd(',');

                            string popupScript = "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            return;
                        }
                        // else if (pending_mutations == "T")
                        // {
                        //     string popupScript = "alert('सदर सर्वे क्रमांकावर प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                        //     ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        //     return;
                        //}               

                        else if (pending_mutations != "0")
                        {
                            foreach (DataRow dr in dtpin.Rows)
                            {
                                string pending = obj.funCheckMutationOnSurveyBojaAndWaras_new(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString(), Convert.ToString(Session["ccode"]), Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]), Convert.ToString(dr["khata_no"]), Convert.ToString(dr["name"]));
                                if (pending != "")
                                {
                                    string popupScript = "alert('सदर सर्वे क्रमांकावर " + pending + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                                    return;
                                }
                            }
                        }



                        #endregion

                        #region [---Check Survey---]

                        string str = obj.funCheckUnit(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", dtpin, Convert.ToString(Session["ccode"]));

                        if (str != "")
                        {
                            string popupScript = "alert('" + str + "');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            return;
                        }

                        str = obj.funCheckArea(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", dtpin, Convert.ToString(Session["ccode"]), Convert.ToInt64(Session["imaginary_mutno"]));

                        
                        if (str != "")
                        {
                            string popupScript = "alert('" + str + "');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            return;
                        }

                        str = obj.funCheckAhwal1NTimes(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", dtpin, Convert.ToString(Session["ccode"]));

                        if (str != "")
                        {
                            string popupScript = "alert('" + str + "');";
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            return;
                        }

                        DataTable dtc = obj.funCheckSurvey(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_check_survey", dtpin, Convert.ToString(Session["ccode"]), Convert.ToInt32(hdfMutno.Value), hdfMutType.Value);
                        Session["dt_chk_survey"] = dtc;
                        if (dtc.Rows.Count > 0)
                        {
                            //string popupScript = " window.open('rpt_survey_chk.aspx')";
                            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                            foreach (DataRow dr in dtc.Rows)
                            {
                                if (Convert.ToString(dr["report1"]) == "True")
                                {
                                    //if (Convert.ToString(dr["report1"]) == "True") rpt_names = "अहवाल - १,";
                                    //hfRptName.Value = rpt_names.Trim(',');
                                    //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('  या ७/१२ वरील गाव नमुना ७ चे क्षेत्र व खातेदार यांचे एकूण क्षेत्र यामध्ये खूपच तफावत आहे - कदाचीत नमुना ७ चे क्षेत्र हे योग्य भरले आहे (क्षेत्र व एकक) परंतु खातेदाराचे क्षेत्र हे चौरस मीटर मध्ये नमूद आहे. यामुळे सदर ७/१२ इ-फेरफार मध्ये फेरफारा साठी घेण्या अगोदर अहवाल-१ दुरुस्तीचा १५५ कलम खाली फेरफार घेऊन योग्य त्या क्षेत्राच्या दुरुस्त्या पूर्ण कराव्यात.');", true);
                                    //return;

                                }
                                if (Convert.ToString(dr["report10"]) == "True")
                                {
                                    flag_1_3_10 = 1;
                                    if (Convert.ToString(dr["report10"]) == "True") rpt_names = "अहवाल - १०,";
                                    hfRptName.Value = rpt_names.Trim(',');
                                }

                                if (Convert.ToString(dr["f7_all_duplicate"]) == "True" || Convert.ToString(dr["f7a_all_duplicate"]) == "True" || Convert.ToString(dr

            ["f7k_all_duplicate"]) == "True" || Convert.ToString(dr["hd_all_duplicate"]) == "True" || Convert.ToString(dr["f8a_all_duplicate"]) == "True" ||

            Convert.ToString(dr["f7_orights_all_duplicate"]) == "True" || Convert.ToString(dr["f7_mut_no_all_duplicate"]) == "True")
                                {
                                    flag_all_dup = 1;
                                    DBATool = System.Configuration.ConfigurationManager.AppSettings["AllDup"];
                                }

                                if (Convert.ToString(dr["f7_pk_duplicate"]) == "True" || Convert.ToString(dr["f7a_pk_duplicate"]) == "True" || Convert.ToString(dr

            ["f7k_pk_duplicate"]) == "True" || Convert.ToString(dr["hd_pk_duplicate"]) == "True" || Convert.ToString(dr["f8a_pk_duplicate"]) == "True" ||

            Convert.ToString(dr["f7_orights_pk_duplicate"]) == "True" || Convert.ToString(dr["f7_mut_no_pk_duplicate"]) == "True")
                                {
                                    flag_pk_dup = 1;
                                    DBATool = System.Configuration.ConfigurationManager.AppSettings["PKDup"];
                                }

                                if (Convert.ToString(dr["f7_data_integrity"]) == "True" || Convert.ToString(dr["f7a_data_integrity"]) == "True" || Convert.ToString(dr

            ["f7k_data_integrity"]) == "True")
                                {
                                    flag_DI = 1;
                                    DBATool = System.Configuration.ConfigurationManager.AppSettings["DI"];
                                }

                                hfDBATool.Value = DBATool.Trim(',');

                                if (Convert.ToString(dr["report2"]) == "True" || Convert.ToString(dr["report4"]) == "True" || Convert.ToString(dr["report5"]) == "True" ||

            Convert.ToString(dr["report6"]) == "True" || Convert.ToString(dr["report7"]) == "True" || Convert.ToString(dr["report8"]) == "True" || Convert.ToString(dr

            ["report9"]) == "True" || Convert.ToString(dr["report11"]) == "True" || Convert.ToString(dr["report12"]) == "True" || Convert.ToString(dr["report13"]) == "True"

            || Convert.ToString(dr["report14"]) == "True")
                                {
                                    flag_Othr_Rpt = 1;
                                    if (Convert.ToString(dr["report2"]) == "True") rpt_othr = "अहवाल - २,";
                                    if (Convert.ToString(dr["report4"]) == "True") { rpt_othr = "अहवाल - ४,"; }
                                    if (Convert.ToString(dr["report5"]) == "True") { rpt_othr = "अहवाल - ५,"; flag_1_3_10 = 1; hfRptName.Value = rpt_othr.Trim(','); }
                                    if (Convert.ToString(dr["report6"]) == "True") rpt_othr = "अहवाल - ६,";
                                    if (Convert.ToString(dr["report7"]) == "True")
                                    { rpt_othr = "अहवाल - ७,"; flag_1_3_10 = 1; hfRptName.Value = rpt_othr.Trim(','); }
                                    if (Convert.ToString(dr["report8"]) == "True") rpt_othr = "अहवाल - ८,";
                                    if (Convert.ToString(dr["report9"]) == "True") rpt_othr = "अहवाल - ९,";
                                    if (Convert.ToString(dr["report11"]) == "True") rpt_othr = "अहवाल - ११,";
                                    if (Convert.ToString(dr["report12"]) == "True") rpt_othr = "अहवाल - १२,";
                                    if (Convert.ToString(dr["report13"]) == "True") rpt_othr = "अहवाल - १३,";
                                    if (Convert.ToString(dr["report14"]) == "True") rpt_othr = "अहवाल - १४,";
                                    hfOther.Value = rpt_othr.Trim(',');
                                }
                            }
                        }

                        #endregion

                        //if (true)
                        //{

                        if (flag_1_3_10 == 0 && flag_all_dup == 0 && flag_pk_dup == 0 && flag_DI == 0)
                        {
                            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
                            //-------- transaction block on 15/11/2014 by Ar
                            using (System.Data.Common.DbConnection connection = new NpgsqlConnection(_connectionString))
                            {
                                connection.Open();
                                System.Data.Common.DbTransaction dbTransaction;
                                using (dbTransaction = connection.BeginTransaction())
                                {
                                    System.Data.Common.DbCommand dbCommand;
                                    using (dbCommand = connection.CreateCommand())
                                    {
                                        dbCommand.Transaction = dbTransaction;
                                        dbCommand.CommandType = CommandType.StoredProcedure;
                                        try
                                        {
                                            if (hdfOprType.Value.ToString() == "N")
                                            {
                                                mutdate = Convert.ToString(Session["MutationDetail"]).Split('#');
                                                //DateTime mutdate1 = Convert.ToDateTime(mutdate[3].ToString());
                                                //DateTime mutdate2 = Convert.ToDateTime(mutdate[4].ToString());
                                                mutdate1 = mutdate[3].ToString();
                                                mutdate2 = mutdate[4].ToString();
                                            }
                                            //------------Change by Prashant---------
                                            string deal = lblDealdetails.Text.ToString().Replace("<br/>", "#") + txtdeal.Text.ToString().Replace('\n', '#');
                                            deal += txtadddeal.Text.ToString().Replace('\n', '#');
                                            string deal_old = lblDealdetails.Text.Replace("<br/>", "#") + txtdeal.Text;
                                            //-------end by Prashant----------------
                                            string deal_new = txtadddeal.Text;
                                            //Place lock
                                            obj.funReturnstring_forUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", Convert.ToString(Session["ccode"]), ref dbCommand);

                                            if (hdfOprType.Value.ToString() == "N")
                                            {
                                                //delete html712
                                                clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), dtpin);

                                                clsvanpatte.funtblMutvarRgister_new(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hdfuserid.Value.ToString(), Convert.ToString(Session["ccode"]), hdfMutno.Value.ToString(), "S", hdfMutType.Value.ToString(), hdfMutName.Value.ToString(), Convert.ToString(ddlregistername.SelectedItem.Text), "", "", dt, dtpin, "", date1, date2, Convert.ToDateTime(mutdate1).ToString(), Convert.ToDateTime(mutdate2).ToString("yyyy-MM-dd"), deal, deal_old, deal_new, Convert.ToString(Cache[Convert.ToString(Session["ccode"]) + Convert.ToString(Session["mut_no"]) + "TextDeal"]), dthaksodnew, ref lblMessagehow, ref dbCommand);
                                               // public void funtblMutvarRgister_new(string DataBaseName,                                       string SchemaName,         string loginid,               string ccode,               string mutno,      string ss,      string mutType,           string mutName,                           string fname, string mname, string lname,                DataTable NewVarsTable, DataTable PinTable, string refno, DateTime date1, DateTime date2, string mutdate1, string mutdate2, string deal, string deal_old, string deal_new, string deal_original, DataTable DataTblhak, ref Label lblMessage, ref DbCommand dbcommand)

                                            }
                                            //else if (hdfOprType.Value.ToString() == "U")
                                            //    objClsVarsInformation.funtblupdateMutvarRgister(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hdfuserid.Value.ToString(), Convert.ToString(Session["ccode"]), hdfMutno.Value.ToString(), DateTime.Now, hdfMutType.Value.ToString(), hdfMutName.Value.ToString(), Convert.ToString(ddlregistername.SelectedItem.Text.Split(' ')[0]), Convert.ToString(ddlregistername.SelectedItem.Text.Split(' ')[1]), Convert.ToString(ddlregistername.SelectedItem.Text.Split(' ')[2]), dt, dtpin, deal, ref lblMessagehow);
                                            string[] resultmutno = lblMessagehow.Text.ToString().Split('.');
                                            lblMessagehow.Visible = true;
                                            hdfMutno.Value = resultmutno[1];
                                            string msg = resultmutno[0];
                                            /* update Mutation Number*/
                                            if (msg == "माहिती साठवली फ़्रेरफ़ार क्रमांक ")
                                            {
                                                if (Cache[Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid"] != null)
                                                    Cache.Remove(Convert.ToString(Session["UserName"]) + Convert.ToString(Session["ccode"]) + "talathi_mainGrid");
                                                saveRefresh(false);
                                                lbltrans.Visible = false;
                                                drpTransactionID.Visible = false;
                                                this.funEnableDisable(false, "S");
                                                ViewState["usrno"] = null;
                                                txtadddeal.Text = "";
                                                txtArjadar.Text = "";
                                                txtdate.Text = "";
                                                txtdeal.Text = "";
                                                txtNameCriteria.Text = "";
                                                txtregno.Text = "";
                                                //txtvarsdate.Text = "";
                                                //txtvarsregiserno.Text = "";
                                                txtVarsRegistername.Text = "";
                                                Session["tblVars"] = "";
                                                dgvEffectKhataNo.DataSource = null;
                                                dgvEffectKhataNo.DataBind();
                                                grvVars.DataSource = null;
                                                grvVars.DataBind();
                                                obj.funDeleteAhwal3(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), dtpin, Convert.ToString(Session["ccode"]), ref dbCommand);

                                                //09/05/2017
                                                // obj.resetMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T");

                                                dbCommand.Parameters.Clear();
                                                obj.updateMutationNO(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(hdfMutno.Value), Convert.ToString(Session["UserName"]), ref dbCommand);
                                                dbCommand.Parameters.Clear();
                                                //Release lock and set mut_no_flag to 1
                                                obj.setMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T", ref dbCommand);


                                                objclscommon.funDeleteRecord("rcis_uni.tbl_tmp_varas_grid1", "transactionid<=" + lblTransactionId.Text + " and district_code='" + Session["DistCode"].ToString() + "' and  ccode='" + Convert.ToString(Session["ccode"]) + "'");
                                                objclscommon.funDeleteRecord("rcis_uni.tbl_tmp_varas_gridpin", "transactionid<=" + lblTransactionId.Text + " and district_code='" + Session["DistCode"].ToString() + "' and  ccode='" + Convert.ToString(Session["ccode"]) + "'");
                                                objclscommon.funDeleteRecord("rcis_uni.tbl_tmp_varas_other", "transactionid<=" + lblTransactionId.Text + " and district_code='" + Session["DistCode"].ToString() + "' and  ccode='" + Convert.ToString(Session["ccode"]) + "'");

                                                dbTransaction.Commit();
                                                obj.funUpdateValueLinkage("rcis_uni.mut_track", "end_time=now()", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + hdfMutno.Value + " and end_time is null");

                                            }
                                            else
                                            {
                                                dbTransaction.Rollback();
                                                return;
                                            }

                                            //this.funEnableDisable(false, "S");

                                        }
                                        catch (NpgsqlException x)
                                        {
                                            if (x.Code == "55P03")
                                            {
                                                // string popupscript = "alert('* सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.' )";
                                                // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                                                lblMessagehow.Text = "* सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.";
                                            }
                                            else
                                            {
                                                // string popupscript = "alert('" + x.Message.Replace("'", " ") + "' )";
                                                //  ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
                                                lblMessagehow.Text = x.Message.Replace("'", " ");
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
                                            //09/05/2017
                                            // obj.resetMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T");


                                            //string popupScript = "alert(' " + ex.Message.Replace("'", " ") + " ')";
                                            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                                            lblMessagehow.Text = ex.Message.Replace("'", " ");
                                        }
                                    }
                                }
                                connection.Close();
                                //--------------------------
                            }


                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "ECT(); ", true);

                            if (rpt_othr != "")
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Javascript", "ECT_Other(); ", true);
                            btnsave_btm.Enabled = false;
                            btnSave.Enabled = false;
                        }
                    }
                    else
                    {
                        lblMessagehow.Visible = true;
                        lblMessagehow.Text = "";
                    }
                    Session["verifyflag"] = "false";
                }
                else
                {
                    lblMessagehow.Visible = true;
                    lblMessagehow.Text = "तपशील भरा!!";
                }
            }
            else
            {
                OpenNewWindow1("repo_rpt_Check_Mutation.aspx");
            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }


    private void saveRefresh(bool flag)
    {
        txtdate.Text = "";
        txtNameCriteria.Text = "";
        ddlregistername.SelectedIndex = -1;
        txtArjadar.Text = "";
        //txtvarsregiserno.Text = "";
        //txtvarsdate.Text = "";
        if (hdfMutType.Value == "5" || hdfMutType.Value == "60" || hdfMutType.Value == "28" || hdfMutType.Value == "33")
        {
            pnlWarasNames.Visible = flag;
        }
        pnlShowDeal.Visible = flag;
        btnSaveDocInfo.Visible = flag;

    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            lbltrans.Visible = false;
            drpTransactionID.Visible = false;
            this.funEnableDisable(true, "S");
            txtadddeal.Text = "";
            txtArjadar.Text = "";
            txtdate.Text = "";
            txtdeal.Text = "";
            txtNameCriteria.Text = "";
           // txtvarsdate.Text = "";
            //txtvarsregiserno.Text = "";
            txtVarsRegistername.Text = "";

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    protected void ddlregistername_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            btneffect.Visible = true;
            dgvAllkhatano.DataSource = null;
            dgvAllkhatano.DataBind();

            DataSet allvanpatteservey = new DataSet();
            if (hdfMutType.Value == "72" )
            {
              //  dsKhata = objClsVarsInformation.FillGridView_Varas(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), ref dgvAllkhatano, "distinct a.khata_no", "form7_khata as a", ddlregistername.SelectedValue.Split('#')[0], ddlregistername.SelectedItem.Text);
              
              
               // for Vanpatte   khata no



               string survey_no=(string) Session["survey_no"];
               String[] arr = survey_no.Split('/');
               string pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "";
               int k = 0;



                if(txtNameCriteria.Enabled==true)
                {
                     // for survey No 
                    allvanpatteservey = clsvanpatte.FillGridView(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref dgvAllkhatano, "distinct b.khata_no,b.pin,b.pin1,b.pin2,b.pin3,b.pin4,b.pin5,b.pin6,b.pin7,b.pin8 ,application_id ", "oright_forestlease_holder b ", " b.ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_fname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[0] + "'||'%' and waras_mname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[1] + "'||'%' and waras_lname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[2] + "'||'%' and b.sdoflag='A' and b.marked <> 'Y'", "b.pin");

                }
                else
                {



               foreach (String temp in arr)
               {
                   if (k == 0)
                   {
                       pin = temp;
                   }
                   if (k == 1)
                   {
                       pin1 = temp;
                   }
                   if (k == 2)
                   {
                       pin2 = temp;
                   }
                   if (k == 3)
                   {
                       pin3 = temp;
                   }
                   if (k == 4)
                   {
                       pin4 = temp;
                   }
                   if (k == 5)
                   {
                       pin5 = temp;
                   }
                   if (k == 6)
                   {
                       pin6 = temp;
                   }
                   if (k == 7)
                   {
                       pin7 = temp;
                   }
                   if (k == 8)
                   {
                       pin8 = temp;
                   }
                   k++;
               }



               allvanpatteservey = clsvanpatte.FillGridView(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref dgvAllkhatano, "distinct b.khata_no,application_id ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "oright_forestlease_holder b ", " b.ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and waras_fname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[0] + "'||'%' and waras_mname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[1] + "'||'%' and waras_lname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[2] + "'||'%' and b.sdoflag='A' ", "b.khata_no");
                    }
            }

            if (allvanpatteservey != null && allvanpatteservey.Tables.Count > 0)
            {
                Session["allvanpatteservey"] = (DataTable)allvanpatteservey.Tables[0];
                Session["Vanpatte-appid"] = allvanpatteservey.Tables[0].Rows[0]["application_id"].ToString();

                  //  ds_h.Tables[0].Rows[w]["pin"].ToString();
            }

            if (dgvAllkhatano.Rows.Count == 0)
            {

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append("<script type = 'text/javascript'>");
                sb.Append("window.onload=function(){");
                sb.Append("alert('");
                sb.Append("सदर वनपट्टेधारकाचे  नावे खाते नंबर उपलब्ध नाहीत..  ");
                sb.Append("')};");
                sb.Append("</script>");
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());

                pnlSurvey.Visible = false;
                pnlWarasNames.Visible = false;
                //string popupScript = "alert('सदर खातेदाराचा नावे खाते नंबर उपलब्ध नाहीत.')";
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
               // lblMessagehow.Text = "सदर वनपट्टेधारकाचे  नावे खाते नंबर उपलब्ध नाहीत..";
            }
            else
            {
                //ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('div_bhudharna').style.display = 'block';", true);
                // pnlSurvey.Visible = true;
                if (hdfMutType.Value == "72" )
                {
                    pnlWarasNames.Visible = true;
                }


            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;

        }
    }
    


    protected void btnBack_Click(object sender, EventArgs e)
    {
        obj.resetMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T");

        Response.Redirect("utility_pgselectMutation.aspx", false);
    }
    #endregion

    #region "[   grvVars    ]"

    protected void grvVars_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            if (((DataTable)Session["tblhaksod"]) == null)
                CreateTable('H', Dthaksod);
            else
            {
                NewPurTable = ((DataTable)Session["txtPresent"]);
                Dthaksod = (DataTable)Session["tblhaksod"];
            }


            Label lblAnoS = (Label)grvVars.Rows[e.RowIndex].FindControl("lblAnoS");
            Label lblPartyFNameS = (Label)grvVars.Rows[e.RowIndex].FindControl("lblPartyFNameS");
            Label lblPartyMNameS = (Label)grvVars.Rows[e.RowIndex].FindControl("lblPartyMNameS");
            Label lblPartyLNameS = (Label)grvVars.Rows[e.RowIndex].FindControl("lblPartyLNameS");
            Label Lbltopanname = (Label)grvVars.Rows[e.RowIndex].FindControl("Label18");
            Label txtPinCode = (Label)grvVars.Rows[e.RowIndex].FindControl("Label19");
            Label lblrelation = (Label)grvVars.Rows[e.RowIndex].FindControl("Label16");
            Label txtPresent = (Label)grvVars.Rows[e.RowIndex].FindControl("Label20");
            Label LblArea = (Label)grvVars.Rows[e.RowIndex].FindControl("LblArea");

            


            Drow = Dthaksod.NewRow();
            Drow["usrno"] = lblAnoS.Text;
            Drow["fname"] = lblPartyFNameS.Text;
            Drow["mname"] = lblPartyMNameS.Text;
            Drow["lname"] = lblPartyLNameS.Text;
            Drow["topan_name"] = Lbltopanname.Text;
            Drow["buyer_age"] = txtPinCode.Text;
            Drow["buyer_relation"] = lblrelation.Text;
            Drow["buyer_apk"] = txtPresent.Text;
            Drow["orights_area"] = LblArea.Text;
            Dthaksod.Rows.Add(Drow);

            Session["Dthaksod"] = (DataTable)Dthaksod;

            if (Session["tblVars"] != null)
            {
                NewPurTable = ((DataTable)Session["tblVars"]);
            }

            if (NewPurTable != null && NewPurTable.Rows.Count > 0)
            {
                Drow = NewPurTable.Rows[e.RowIndex];
                NewPurTable.Rows.Remove(Drow);
                Session["tblVars"] = (DataTable)NewPurTable;
            }
            FilPartyDetails('P');


        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    protected void grvVars_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        try
        {
            grvVars.EditIndex = -1;
            Session["purindex"] = -1;
            FilPartyDetails('P');
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    protected void grvVars_RowEditing(object sender, GridViewEditEventArgs e)
    {
        try
        {
            if (grvVars.Rows.Count >= 1 && ((DataTable)(Session["tblVars"])).Rows.Count > 0)
            {
                grvVars.EditIndex = e.NewEditIndex;
                FilPartyDetails('P');
                Session["purindex"] = e.NewEditIndex;
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    protected void grvVars_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {

        try
        {
            // TextBox txtAno = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtAno");

            TextBox txtFirstName = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtFirstNameS");
            TextBox txtMiddleName = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtMiddleNameS");
            TextBox txtSurName = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtSurNameS");
            TextBox txtAddress = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtAddressS");
            TextBox txtPinCode = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtPinCodeS");
            TextBox txtArea = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtAreaS");
            TextBox txtPresent = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtPresentS");
            TextBox txtwarasarea = (TextBox)grvVars.Rows[e.RowIndex].FindControl("txtArea");

            if (!objvalidip.IsValidInput("not special char", txtFirstName.Text) || !objvalidip.IsValidInput("not special char", txtMiddleName.Text) || !objvalidip.IsValidInput("not special char", txtSurName.Text) || !objvalidip.IsValidInput("not special char", txtAddress.Text) || !objvalidip.IsValidInput("not special char", txtPinCode.Text))
            {
                //string error = "माहिती  बरोबर भरा.";
                //string popupScript = "alert('" + error + "')";
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);

                lblMessagehow.Text = "माहिती  बरोबर भरा.";
            }
            else
            {


                // string strtxtAno = Regex.IsMatch(txtAno.Text, @"^[0-9०-९'.\s][0-9०-९'.\s]{1,2}$") ? String.Replace(txtAno.Text, "'", "''") : "Error";
                string strtxtFirstName = Regex.IsMatch(txtFirstName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtFirstName.Text.Replace("'", "''");
                string strtxtMiddleName = Regex.IsMatch(txtMiddleName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtMiddleName.Text.Replace("'", "''");
                string strtxtSurName = Regex.IsMatch(txtSurName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtSurName.Text.Replace("'", "''");
                string strtxtAddress = "", strtxtPinCode = "", strtxtPresent = "", strtxtArea = "",strtxtwaraarr="";
                if (txtAddress.Text.ToString() != "")
                {
                    strtxtAddress = Regex.IsMatch(txtAddress.Text, @"^[`|@#$%^&*{}~:<>?[]]{1,500}$") ? "Error" : txtAddress.Text.Replace("'", "''");
                }
                if (txtPinCode.Text.ToString() != "")
                {
                    strtxtPinCode = Regex.IsMatch(txtPinCode.Text, @"^\d{1,2}$") ? txtPinCode.Text.Replace("'", "''") : "Error";
                }
                if (txtArea.Text != "")
                {
                    strtxtArea = Regex.IsMatch(txtArea.Text, @"^[0-9०-९,.\s]{1,6}$") ? "Error" : txtArea.Text.Replace("'", "''");
                }
                if (txtPresent.Text != "")
                {
                    strtxtPresent = Regex.IsMatch(txtPresent.Text, @"^[0-9०-९,.\s]{1,12}$") ? txtPresent.Text.Replace("'", "''") : "Error";
                }
                if (txtwarasarea.Text != "")
                {
                    strtxtwaraarr = Regex.IsMatch(txtwarasarea.Text, @"^[0-9०-९,.\s]{1,12}$") ? txtwarasarea.Text.Replace("'", "''") : "Error";
                }


                if (strtxtwaraarr == "Error" || strtxtFirstName == "Error" || strtxtMiddleName == "Error" || strtxtSurName == "Error" || strtxtAddress == "Error" || strtxtArea == "Error")
                {
                    lblMessage.Enabled = true;
                    lblMessage.Text = "माहिती  बरोबर भरा";
                    return;
                }


                
                grvVars.EditIndex = -1;

                if (Session["tblVars"] != null)
                {

                    NewPurTable = ((DataTable)Session["tblVars"]);
                }

                if (Session["purindex"] == null)
                {
                    Drow = NewPurTable.Rows[0];
                }
                else
                {
                    Drow = NewPurTable.Rows[Convert.ToInt16(Session["purindex"])];
                }
                if (ViewState["usrno"] == null)
                {
                    Drow["usrno"] = 1;
                    ViewState["usrno"] = 1;
                }
                else
                {
                    Drow["usrno"] = ((int)ViewState["usrno"]) + 1;
                    ViewState["usrno"] = ((int)ViewState["usrno"]) + 1;
                }

                DataTable dt_allkhata = new DataTable();
                this.createTable(ref dt_allkhata, "khata_no,name");
                foreach (GridViewRow gvrow in dgvEffectKhataNo.Rows)
                {
                    DataRow Drow1 = dt_allkhata.NewRow();
                    Drow1["khata_no"] = ((Label)gvrow.FindControl("lblkhata_no")).Text;

                    Drow1["name"] = ((Label)gvrow.FindControl("lblname")).Text;
                    //   Drow["appid"] = Convert.ToString(Session["Vanpatte-appid"]);  
                    dt_allkhata.Rows.Add(Drow1);
                }

                DataTable dt_allpin = clsvanpatte.funReturnSurveyNumbers(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), dt_allkhata);
                String pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "";
                DataTable dt_view = dt_allpin.DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8" });
                if (dt_view.Rows.Count > 0)
                {
                    for (int i = 0; i < dt_view.Rows.Count; i++)
                    {
                        pin = dt_view.Rows[i]["pin"].ToString();
                        pin1= dt_view.Rows[i]["pin1"].ToString();
                        pin2= dt_view.Rows[i]["pin2"].ToString();
                        pin3= dt_view.Rows[i]["pin3"].ToString();
                        pin4= dt_view.Rows[i]["pin4"].ToString();
                        pin5= dt_view.Rows[i]["pin5"].ToString();
                        pin6= dt_view.Rows[i]["pin6"].ToString();
                        pin7= dt_view.Rows[i]["pin7"].ToString();
                        pin8 = dt_view.Rows[i]["pin8"].ToString();
                        
                    }
                }


             //String arr=  objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "  total_area_h ", " ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
             //Double form7_area = Convert.ToDouble(arr);
             //  // Double form7_area = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_area ", "  total_area_h ", "  ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");

             //  // Double orightsArea = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", "  sum(orights_area) ", "  ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
             //string orrare = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".oright_forestlease_holder", "  sum(orights_area) ", " ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
             //Double orightsArea = Convert.ToDouble(orrare);
                
             //   // Double holderArea = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", "  orights_area ", "  ccode='" + Session["ccode"] + "' and and  replace(b.waras_fname||b.waras_mname||b.waras_lname||b.waras_topanname,' ','') Ilike  '%'||replace('" +  ddlregistername.SelectedItem.Text.ToString() + "' ,' ','') ||'%'  and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
             //String holdar = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".oright_forestlease_holder", "  orights_area ", "  ccode='" + Session["ccode"] + "' and and  replace(b.waras_fname||b.waras_mname||b.waras_lname||b.waras_topanname,' ','') Ilike  '%'||replace('" + ddlregistername.SelectedItem.Text.ToString() + "' ,' ','') ||'%'  and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
             //Double holderArea = Convert.ToDouble(holdar);
             //   Double temp_area = 0;
             //   foreach (DataRow temp in NewPurTable.Rows)
             //   {
             //       temp_area = temp_area + Convert.ToDouble(temp["orights_area"]);
             //   }

               

             //   if ((holderArea < temp_area + Convert.ToDouble(txtwarasarea.ToString())) || (form7_area < (orightsArea + temp_area + Convert.ToDouble(txtwarasarea.ToString()))))
             //   {
             //       //lblmessage.Text = "कृपया क्षेत्राची माहिती बरोबर भरा ... ";
             //       //lblmessage.Visible = true;
             //       lblMessage.Enabled = true;
             //       lblMessage.Text = "कृपया क्षेत्राची माहिती बरोबर भरा ...";
             //       return;
             //       txtArea.Focus();
             //       return;
             //   }


                Drow["fname"] = strtxtFirstName;
                Drow["mname"] = strtxtMiddleName;
                Drow["lname"] = strtxtSurName;
                Drow["topan_name"] = strtxtAddress;
                Drow["buyer_age"] = strtxtPinCode;
                Drow["buyer_relation"] = strtxtArea;
                Drow["buyer_apk"] = strtxtPresent;
                Drow["buyer_apk"] = strtxtPresent;
               Drow["orights_area"] = strtxtwaraarr;
                Session["tblVars"] = (DataTable)NewPurTable;
                FilPartyDetails('P');
                Session["purindex"] = -1;

            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    protected void grvVars_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            grvVars.PageIndex = e.NewPageIndex;
            FilPartyDetails('P');
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    protected void grvVars_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            // TextBox txtNewAno = (TextBox)grvVars.FooterRow.FindControl("txtNewAnoS");

            TextBox txtNewFirstName = (TextBox)grvVars.FooterRow.FindControl("txtNewFirstNameS");
            TextBox txtNewMiddleName = (TextBox)grvVars.FooterRow.FindControl("txtNewMiddleNameS");
            TextBox txtNewSurName = (TextBox)grvVars.FooterRow.FindControl("txtNewSurNameS");
            TextBox txtNewAddress = (TextBox)grvVars.FooterRow.FindControl("txtNewAddressS");
            TextBox txtNewPinCode = (TextBox)grvVars.FooterRow.FindControl("txtNewPinCodeS");
            TextBox txtNewArea = (TextBox)grvVars.FooterRow.FindControl("txtNewAreaS");
            TextBox txtNewPresent = (TextBox)grvVars.FooterRow.FindControl("txtNewPresentS");
            //TextBox txtNewwarasArea = (TextBox)grvVars.FooterRow.FindControl("txtNewArea");
            //LinkButton btnSudharna = (LinkButton)grvVars.FooterRow.FindControl("LinkButton5");
            //LinkButton btnRadd = (LinkButton)grvVars.FooterRow.FindControl("LinkButton6");


            if (!objvalidip.IsValidInput("not special char", txtNewFirstName.Text) || !objvalidip.IsValidInput("not special char", txtNewMiddleName.Text) || !objvalidip.IsValidInput("not special char", txtNewSurName.Text) || !objvalidip.IsValidInput("not special char", txtNewAddress.Text) )
            {
                //string error = "माहिती  बरोबर भरा.";
                //string popupScript = "alert('" + error + "')";
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                lblMessagehow.Text = "माहिती बरोबर भरा.";
            }
            else
            {

                if (e.CommandName.Equals("New"))
                {
                    LinkButton btnNew = (LinkButton)grvVars.FooterRow.FindControl("LinkButton7");
                    LinkButton btncancel = (LinkButton)grvVars.FooterRow.FindControl("LinkButton8");
                   
                    if ((((DataTable)Session["tblVars"]) != null) && (((DataTable)Session["tblVars"]).Rows.Count == 1) && (hdfMutType.Value == "34" || hdfMutType.Value == "60"))
                    {
                        return;
                    }

                    if (btnNew.Text == "साठवा")
                    {
                       //  Panel2.Visible = true;
                        pnlfileuplod.Visible = true;
                        
                        if (txtNewFirstName.Text == "")
                        {
                            lblMessage.Visible = true;
                            lblMessage.Text = "संपुर्ण माहिती भरा";
                            return;
                        }
                        // string strtxtAno = Regex.IsMatch(txtNewAno.Text, @"^[0-9०-९,.\s]{1,6}$") ? String.Replace(txtNewAno.Text, "'", "''") : "Error";
                        string strtxtNewFirstName = Regex.IsMatch(txtNewFirstName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewFirstName.Text.Replace("'", "''");
                        string strtxtNewMiddleName = Regex.IsMatch(txtNewMiddleName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewMiddleName.Text.Replace("'", "''");
                        string strtxtNewSurName = Regex.IsMatch(txtNewSurName.Text, @"^[0-9०-९'.\s]{1,40}$") ? "Error" : txtNewSurName.Text.Replace("'", "''");
                        string strtxtNewAddress = "", strtxtNewPinCode = "", strtxtNewPresent = "", strtxtNewArea = "", strnewwarasarea="";
                        if (txtNewAddress.Text.ToString() != "")
                        {
                            strtxtNewAddress = Regex.IsMatch(txtNewAddress.Text, @"^[`|@#$%^&*{}~:<>?[]]{1,500}$") ? "Error" : txtNewAddress.Text.Replace("'", "''");
                        }
                        if (txtNewPinCode.Text.ToString() != "")
                        {
                            strtxtNewPinCode = Regex.IsMatch(txtNewPinCode.Text, @"^\d{1,2}$") ? txtNewPinCode.Text.Replace("'", "''") : "Error";
                        }
                        if (txtNewArea.Text != "")
                        {
                            strtxtNewArea = Regex.IsMatch(txtNewArea.Text, @"^[0-9०-९,.\s]{1,12}$") ? "Error" : txtNewArea.Text.Replace("'", "''");
                        }
                        if (txtNewPresent.Text != "")
                        {
                            strtxtNewPresent = Regex.IsMatch(txtNewPresent.Text, @"^[0-9०-९,.\s]{1,6}$") ? txtNewPresent.Text.Replace("'", "''") : "Error";
                        }
                        //if(txtNewwarasArea.Text!="")
                        //{
                        //  strnewwarasarea= Regex.IsMatch(txtNewwarasArea.Text, @"^[0-9०-९,.\s]{1,12}$") ? txtNewwarasArea.Text.Replace("'", "''") : "Error";
                        //}
                        //if (strtxtAno == "Error" || strtxtNewFirstName == "Error" || strtxtNewMiddleName == "Error" || strtxtNewSurName == "Error" || strtxtNewAddress == "Error" || strtxtNewPinCode == "Error" || strtxtNewArea == "Error")
                        //{
                        //    lblMessage.Text = "माहिती बरेबर भरा";
                        //    return;
                        //}
                        if (  strtxtNewFirstName == "Error" || strtxtNewMiddleName == "Error" || strtxtNewSurName == "Error" || strtxtNewAddress == "Error" || strtxtNewArea == "Error")
                        {
                            lblMessage.Visible = true;
                            lblMessage.Text = "माहिती  बरोबर भरा";
                            return;
                        }


                        if ((Convert.ToInt32(strtxtNewPinCode.Trim()) < 18) && strtxtNewPresent=="")
                         {
                             lblMessage.Visible = true;
                             lblMessage.Text = "योग्य अ.पा.क.  भरा";
                             return;
                        }



                        
                        if (((DataTable)Session["tblVars"]) == null)
                            CreateTable('P', NewPurTable);
                        else
                            NewPurTable = ((DataTable)Session["tblVars"]);

                        //ddlVarsanumber.Items.Add(strtxtAno);


                        DataTable dt_allkhata = new DataTable();
                        this.createTable(ref dt_allkhata, "khata_no,name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                        foreach (GridViewRow gvrow in dgvEffectKhataNo.Rows)
                        {
                            DataRow Drow1 = dt_allkhata.NewRow();
                            Drow1["khata_no"] = ((Label)gvrow.FindControl("lblkhata_no")).Text;
                            Drow1["pin"] = ((Label)gvrow.FindControl("lblpin")).Text;
                            Drow1["pin1"] = ((Label)gvrow.FindControl("lblpin1")).Text;
                            Drow1["pin2"] = ((Label)gvrow.FindControl("lblpin2")).Text;
                            Drow1["pin3"] = ((Label)gvrow.FindControl("lblpin3")).Text;
                            Drow1["pin4"] = ((Label)gvrow.FindControl("lblpin4")).Text;
                            Drow1["pin5"] = ((Label)gvrow.FindControl("lblpin5")).Text;
                            Drow1["pin6"] = ((Label)gvrow.FindControl("lblpin6")).Text;
                            Drow1["pin7"] = ((Label)gvrow.FindControl("lblpin7")).Text;
                            Drow1["pin8"] = ((Label)gvrow.FindControl("lblpin8")).Text;
                            Drow1["name"] = ((Label)gvrow.FindControl("lblname")).Text;
                            //   Drow["appid"] = Convert.ToString(Session["Vanpatte-appid"]);  
                            dt_allkhata.Rows.Add(Drow1);
                        }
                        DataTable dt_allpin = clsvanpatte.funReturnSurveyNumbers(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), dt_allkhata);
                        //DataTable ddtpin = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", " distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ", " ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_fname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[0] + "'||'%' and waras_mname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[1] + "'||'%' and waras_lname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[2] + "'||'%' and sdoflag='A' ", "");


                        String pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "", orights_area="";
                        DataTable dt_view = dt_allpin.DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "orights_area" });
                        if (dt_view.Rows.Count > 0)
                        {
                            for (int i = 0; i < dt_view.Rows.Count; i++)
                            {
                                pin = dt_view.Rows[i]["pin"].ToString();
                                pin1 = dt_view.Rows[i]["pin1"].ToString();
                                pin2 = dt_view.Rows[i]["pin2"].ToString();
                                pin3 = dt_view.Rows[i]["pin3"].ToString();
                                pin4 = dt_view.Rows[i]["pin4"].ToString();
                                pin5 = dt_view.Rows[i]["pin5"].ToString();
                                pin6 = dt_view.Rows[i]["pin6"].ToString();
                                pin7 = dt_view.Rows[i]["pin7"].ToString();
                                pin8 = dt_view.Rows[i]["pin8"].ToString();
                                orights_area = dt_view.Rows[i]["orights_area"].ToString();
                            }
                        }

                        if (dt_allpin.Rows.Count > 0)
                        {
                            strnewwarasarea = Convert.ToString(dt_allpin.Rows[0]["orights_area"]);
                        }
                        
                       // Double form7_area1 = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_area ", "  total_area_h ", "  ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");

                       // //Double orightsArea = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", "  sum(orights_area) ", "  ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");

                       // //Double holderArea = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", "  orights_area ", " ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_fname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[0] + "'||'%' and waras_mname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[1] + "'||'%' and waras_lname Ilike '%'||'" + ddlregistername.SelectedValue.Split('#')[0].Split(' ')[2] + "'||'%' and sdoflag='A'   and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                       // String arr = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "  total_area_h ", " ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                       // Double form7_area = Convert.ToDouble(arr);
                       // // Double form7_area = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7_area ", "  total_area_h ", "  ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");

                       // // Double orightsArea = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", "  sum(orights_area) ", "  ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                       // string orrare = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".oright_forestlease_holder", "  sum(orights_area) ", " ccode='" + Session["ccode"] + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                       // Double orightsArea = Convert.ToDouble(orrare);

                       // // Double holderArea = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", "  orights_area ", "  ccode='" + Session["ccode"] + "' and and  replace(b.waras_fname||b.waras_mname||b.waras_lname||b.waras_topanname,' ','') Ilike  '%'||replace('" +  ddlregistername.SelectedItem.Text.ToString() + "' ,' ','') ||'%'  and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                       // String holdar = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".oright_forestlease_holder", " COALESCE(orights_area,0)  ", "  ccode='" + Session["ccode"] + "'  and  replace(waras_fname||waras_mname||waras_lname||waras_topanname,' ','') Ilike  '%'||replace('" + ddlregistername.SelectedItem.Text.ToString() + "' ,' ','') ||'%'  and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                       // Double holderArea = Convert.ToDouble(holdar);
                       // Double temp_area = 0;
                       // foreach (DataRow temp in NewPurTable.Rows)
                       // {
                       //     temp_area = temp_area + Convert.ToDouble(temp["orights_area"]);
                       // }

                       //// double roundedNum = Math.Round((orightsArea + temp_area + Convert.ToDouble(strnewwarasarea.ToString())), 2);

                       // //if ((holderArea < temp_area + Convert.ToDouble(strnewwarasarea.ToString())) || (form7_area < (orightsArea + temp_area + Convert.ToDouble(strnewwarasarea.ToString()))))
                       // if ((holderArea < Math.Round(temp_area + Convert.ToDouble(strnewwarasarea.ToString()), 2)) || (form7_area < Math.Round((orightsArea + temp_area + Convert.ToDouble(strnewwarasarea.ToString())), 2)))
                       // {
                       //     //lblmessage.Text = "कृपया क्षेत्राची माहिती बरोबर भरा ... ";
                       //     //lblmessage.Visible = true;
                       //     lblMessage.Enabled = true;
                       //     lblMessage.Visible = true;
                       //     lblMessage.Text = "कृपया क्षेत्राची माहिती बरोबर भरा ...";
                       //    // return;
                       //     txtNewwarasArea.Focus();
                       //     return;
                       // }



                        Drow = NewPurTable.NewRow();
                        if (ViewState["usrno"] == null)
                        {
                           // string usrno = obj.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".oright_forestlease_holder ", "  MAX(COALESCE(usrno,0)) ", "  ccode='" + Session["ccode"] + "' and khata_no='" + (string)dt_allkhata.Rows[0]["Khata_no"] + "'  and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                            String arr = objclscommonfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".oright_forestlease_holder", "   MAX(COALESCE(usrno,0)) ", " ccode='" + Session["ccode"] + "' and khata_no='" + (string)dt_allkhata.Rows[0]["Khata_no"] + "'  and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  ", "");
                            if (arr == "")
                            {
                                arr = "0";
                            }
                            int usrno = Convert.ToInt32(arr);
                            Drow["usrno"] = usrno+1;
                            ViewState["usrno"] = usrno;
                        }
                        else
                        {
                            Drow["usrno"] = ((int)ViewState["usrno"]) + 1;
                            ViewState["usrno"] = ((int)ViewState["usrno"]) + 1;
                        }
                        Drow["fname"] = strtxtNewFirstName;
                        Drow["mname"] = strtxtNewMiddleName;
                        Drow["lname"] = strtxtNewSurName;
                        Drow["topan_name"] = strtxtNewAddress;
                        Drow["buyer_age"] = strtxtNewPinCode;
                        Drow["buyer_relation"] = strtxtNewArea;
                        Drow["buyer_apk"] = strtxtNewPresent;
                       Drow["orights_area"] = strnewwarasarea;
                       Drow["khata_no"]=(string)  dt_allkhata.Rows[0]["Khata_no"];
                        NewPurTable.Rows.Add(Drow);

                        Session["tblVars"] = (DataTable)NewPurTable;
                        FilPartyDetails('P');



                        // txtNewAno.Visible = false;
                        txtNewFirstName.Visible = false;
                        txtNewMiddleName.Visible = false;
                        txtNewSurName.Visible = false;
                        txtNewAddress.Visible = false;
                        txtNewPinCode.Visible = false;
                        txtNewArea.Visible = false;
                        txtNewPresent.Visible = false;
                       // txtNewwarasArea.Visible = false;
                        btnNew.Text = "New";
                        lblMessage.Visible = false;



                    }
                    else if (e.CommandName.Equals("Cancel"))
                    {
                        Session["tblVars"] = (DataTable)NewPurTable;
                        FilPartyDetails('P');

                    }
                    else                
                    {

                        int maxCount = grvVars.Rows.Count;
                        maxCount = maxCount + 1;
                        // txtNewAno.Visible = true;
                        txtNewFirstName.Visible = true;
                        txtNewMiddleName.Visible = true;
                        txtNewSurName.Visible = true;
                        txtNewAddress.Visible = true;
                        txtNewPinCode.Visible = true;
                        txtNewPresent.Visible = true;
                        txtNewArea.Visible = true;
                       // txtNewwarasArea.Visible = true;
                        //RequiredFieldValidator rfvNewFirstName2 = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewFirstNameS2");

                        RequiredFieldValidator rfvNewFirstName = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewFirstNameS");
                        //   RequiredFieldValidator rfvNewMiddleName = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewMiddleNameS");
                        //  RequiredFieldValidator rfvNewSurName = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewSurNameS");
                        // RequiredFieldValidator rfvNewAddress = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewAddressS");
                        RequiredFieldValidator rfvNewPinCode = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewPinCodeS");
                        RequiredFieldValidator rfvNewArea = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewAreaS");
                        // RequiredFieldValidator rfvprsent = (RequiredFieldValidator)grvVars.FooterRow.FindControl("rfvtxtNewPresentS");

                        // rfvNewFirstName2.Enabled = true;
                        rfvNewFirstName.Enabled = true;
                        //   rfvNewMiddleName.Enabled = true;
                        //  rfvNewSurName.Enabled = true;
                        // rfvNewAddress.Enabled = true;
                        rfvNewPinCode.Enabled = true;
                        rfvNewArea.Enabled = true;
                        //rfvprsent.Enabled = true;
                        btnNew.Text = "साठवा";
                        btncancel.Visible = true;
                    }
                }
                else if (e.CommandName.Equals("Cancel"))
                {
                    if (grvVars.Rows.Count == 1 && ((DataTable)(Session["tblVars"])).Rows.Count == 0)
                    {
                        //string popupScript = "alert('कृपया, नवीन या बटनावर क्लिक करा.')";
                        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        lblMessagehow.Text = "कृपया, नवीन या बटनावर क्लिक करा.";
                    }
                    else
                    {
                        //Session["tblVars"] = (DataTable)NewPurTable;
                        //FilPartyDetails('P');

                        DataTable dt = (DataTable)Session["tblVars"];
                        grvVars.DataSource = dt;
                        grvVars.DataBind();
                    }
                }
                else
                {
                    if (grvVars.Rows.Count == 1 && ((DataTable)(Session["tblVars"])).Rows.Count == 0)
                    {
                        //string popupScript = "alert('कृपया, नवीन या बटनावर क्लिक करा.')";
                        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                        lblMessagehow.Text = "कृपया, नवीन या बटनावर क्लिक करा.";
                    }
                }
            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    #endregion

    #region"[[[ UserDefine function ]]]"

    private void funInitilisation()
    {
        Session["tblVars"] = null;

        CreateTable('P', NewPurTable);

        FilPartyDetails('P');


    }

    private void FilPartyDetails(char type)
    {
        //  lblMessage.Text = "";
        //customer.Fetch();

        if (type == 'P')
        {
            DataTable dtPurchaser = (DataTable)Session["tblVars"];
            if (dtPurchaser != null && dtPurchaser.Rows.Count > 0)
            {
                grvVars.DataSource = dtPurchaser;
                grvVars.DataBind();
            }
            else
            {
                dtPurchaser.Rows.Add(dtPurchaser.NewRow());
                grvVars.DataSource = dtPurchaser;
                grvVars.DataBind();
                if (dtPurchaser.Rows.Count == 1) dtPurchaser.Rows.RemoveAt(0);
            }
        }


    }

    protected void CreateTable(string type)
    {

        if (type == "grvVars")
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("usrno");
            dt.Columns.Add("fname");
            dt.Columns.Add("mname");
            dt.Columns.Add("lname");
            dt.Columns.Add("topan_name");
            dt.Columns.Add("buyer_age");
            dt.Columns.Add("buyer_relation");
            dt.Columns.Add("buyer_apk");
            dt.Columns.Add("orights_area");
            dt.Columns.Add("khata_no");
            Session["tblVars"] = dt;
            //Session["AddNewBuyersMKB"] = dt;
        }
        if (type == "dgvEffectareano")
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("khata_no");
            //dt.Columns.Add("pin1");
            //dt.Columns.Add("pin2");
            //dt.Columns.Add("pin3");
            //dt.Columns.Add("pin4");
            //dt.Columns.Add("pin5");
            //dt.Columns.Add("pin6");
            //dt.Columns.Add("pin7");
            //dt.Columns.Add("pin8");
            Session["allkhata"] = dt;
            //Session["AddNewBuyersMKB"] = dt;
        }
        // Session["dgvEffectareano"] = null;
    }

    protected void CreateTable(char type, DataTable dt)
    {
        dt.Columns.Clear();
        dt.Columns.Add("usrno");
        dt.Columns.Add("PartyNo");
        dt.Columns.Add("fname");
        dt.Columns.Add("mname");
        dt.Columns.Add("lname");
        dt.Columns.Add("topan_name");
        dt.Columns.Add("buyer_age");
        dt.Columns.Add("buyer_relation");
        dt.Columns.Add("buyer_apk");
        dt.Columns.Add("orights_area");
        dt.Columns.Add("khata_no");

        if (type == 'P')
            Session["tblVars"] = dt;
        if (type == 'H')
            Session["tblhaksod"] = dt;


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
    public void funEnableDisable(bool flg, string ch)
    {
        txtdate.Enabled = flg;
        ddlregistername.Enabled = flg;
        //txtvarsregiserno.Enabled = flg;
        //txtvarsdate.Enabled = flg;
        // DropDownList1.Enabled = flg;
        //ddlVarsanumber.Enabled = flg;
        //listremoveitem.Enabled = flg;        
        //btnRemovevarsno.Enabled = flg;


        if (ch == "N")
        {
            txtdate.Enabled = true;
            ddlregistername.Enabled = true;
            //txtvarsregiserno.Enabled = true;
            //txtvarsdate.Enabled = true;
            //DropDownList1.Enabled = true;
            //ddlVarsanumber.Enabled = true;
            //listremoveitem.Enabled = true;           
            //btnRemovevarsno.Enabled = true;
            ddlregistername.Visible = true;
            txtVarsRegistername.Visible = false;
            // btnSave.Enabled = true;
            // btnsave_btm.Enabled = true;
            btnCancel.Enabled = true;
            //objClsVarsInformation.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ddlregistername, "distinct khata_no||'#'||usrno,(fname || ' ' || mname||' '|| lname) As pname", "form7_khata", Convert.ToString(Session["ccode"]), 'Y');

            this.funInitilisation();

        }
        else if (ch == "S")
        {
            txtdate.Enabled = false;
            ddlregistername.Enabled = false;
            //txtvarsregiserno.Enabled = false;
           // txtvarsdate.Enabled = false;
            txtArjadar.Enabled = false;
            grvVars.DataSource = null;
            grvVars.DataBind();
            //DropDownList1.Enabled = true;
            //ddlVarsanumber.Enabled = true;
            //listremoveitem.Enabled = true;           
            //btnRemovevarsno.Enabled = true;
            ddlregistername.Visible = false;
            txtVarsRegistername.Visible = false;
            // btnSave.Enabled = true;
            // btnsave_btm.Enabled = true;
            btnCancel.Enabled = true;
            btnSave.Enabled = false;
            btnsave_btm.Enabled = false;
            btnCancel.Enabled = true;
            btnReport6D.Enabled = true;
            btnReport6D_btm.Enabled = true;
        }
        else if (ch == "C")
        {

            btnSave.Enabled = false;
            btnsave_btm.Enabled = false;
            btnCancel.Enabled = false;
        }
        else if (ch == "U")
        {

            // btnSave.Enabled = true;
            // btnsave_btm.Enabled = true;
            btnCancel.Enabled = true;
            txtdate.Enabled = true;
            ddlregistername.Visible = false;
            //txtVarsRegistername.Visible = true;
          //  txtvarsregiserno.Enabled = true;
          //  txtvarsdate.Enabled = true;
            //DropDownList1.Enabled = true;
            //ddlVarsanumber.Enabled = true;
            //listremoveitem.Enabled = true;           
            //btnRemovevarsno.Enabled = true;
        }


    }



    #endregion

    protected void btnverify_Click(object sender, EventArgs e)
    {
        try
        {
            Session["verifyflag"] = "false";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "newWindow", String.Format("window.open('{0}')", "frmTalathiVerify.aspx"), true);
            //Response.Write("window.open('frmTalathiVerify.aspx'); </>");
        }

        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
        }
    }

    protected void dgvEffectareano_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            Session["rno"] = e.NewSelectedIndex;
            int rno;
            rno = e.NewSelectedIndex;
            // rno = GridView1.SelectedRow.RowIndex;


            Label l1 = new System.Web.UI.WebControls.Label();
        

            l1 = (Label)dgvAllkhatano.Rows[rno].FindControl("lblpin");
           


           // Session["ccode"] = Convert.ToString(Session["ccode"]);
            Session["ccode"] = Convert.ToString(Session["ccode"]);
            Session["vname"] = lblvillagename.Text;
            Session["CircleClick"] = "";
            Session["DataBaseName"] = Convert.ToString(Session["DataBaseName"]);
            Session["SchemaName"] = Convert.ToString(Session["SchemaName"]);
            Session["reportType"] = "HTML";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "newWindow", String.Format("window.open('{0}')", "repo_pg712_view.aspx"), true);
        


        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;

        }
    }



    private void OpenNewWindow(string p)
    {
        throw new Exception("The method or operation is not implemented.");
    }
    protected void btnprev_Click(object sender, EventArgs e)
    {
        // Response.Redirect("pgLogout.aspx");
    }
    protected void btn_show_Click(object sender, EventArgs e)
    {
        pnlShowDeal.Visible = true;
        DataTable dt_allkhata = new DataTable();
        this.createTable(ref dt_allkhata, "khata_no,name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        foreach (GridViewRow gvrow in dgvEffectKhataNo.Rows)
        {
            DataRow Drow = dt_allkhata.NewRow();
            Drow["khata_no"] = ((Label)gvrow.FindControl("lblkhata_no")).Text;
            Drow["pin"] = ((Label)gvrow.FindControl("lblpin")).Text;
            Drow["pin1"] = ((Label)gvrow.FindControl("lblpin1")).Text;
            Drow["pin2"] = ((Label)gvrow.FindControl("lblpin2")).Text;
            Drow["pin3"] = ((Label)gvrow.FindControl("lblpin3")).Text;
            Drow["pin4"] = ((Label)gvrow.FindControl("lblpin4")).Text;
            Drow["pin5"] = ((Label)gvrow.FindControl("lblpin5")).Text;
            Drow["pin6"] = ((Label)gvrow.FindControl("lblpin6")).Text;
            Drow["pin7"] = ((Label)gvrow.FindControl("lblpin7")).Text;
            Drow["pin8"] = ((Label)gvrow.FindControl("lblpin8")).Text;
            Drow["name"] = ((Label)gvrow.FindControl("lblname")).Text;
         //   Drow["appid"] = Convert.ToString(Session["Vanpatte-appid"]);  
            dt_allkhata.Rows.Add(Drow);
        }

        if (dt_allkhata.Rows.Count == 0)
        {
            //string popupScript = "alert('कृपया, खाते क्रमांक निवडा.')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Visible = true;
            lblMessagehow.Text = "कृपया, सर्व्हे क्रमांक निवडा.";
            return;
        }

       

        string pins = string.Empty;
        string all_survey_pins = string.Empty;

        DataTable dt_allpin =clsvanpatte.funReturnSurveyNumbers(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), dt_allkhata);

        DataTable dt_view = dt_allpin.DefaultView.ToTable(true, new string[] { "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8" });
        if (dt_view.Rows.Count > 0)
        {
            for (int i = 0; i < dt_view.Rows.Count; i++)
            {
                pins = (dt_view.Rows[i]["pin"] + "/" + dt_view.Rows[i]["pin1"] + "/" + dt_view.Rows[i]["pin2"] + "/" + dt_view.Rows[i]["pin3"] + "/" + dt_view.Rows[i]["pin4"] + "/" + dt_view.Rows[i]["pin5"] + "/" + dt_view.Rows[i]["pin6"] + "/" + dt_view.Rows[i]["pin7"] + "/" + dt_view.Rows[i]["pin8"]).TrimEnd('/');
                all_survey_pins += pins + ", ";
            }
        }

        clsCommonFunc objFun = new clsCommonFunc((clsUser)Session["User"]);
        objFun.funcRollBackEntry_verify(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), hdfMutno.Value);


        if (Session["allvanpatteservey"] == null || ((DataTable)Session["allvanpatteservey"]).Rows.Count == -1)
        {
            pnlShowDeal.Visible = false;
            lblMessage.Visible = true;
            lblMessage.Text = "सदर वनपट्टेधारकाचे  नावे सर्व्हे/गट  उपलब्ध नाही ";
            return;
        }
        else
            dtpin = dt_allpin.Copy();

        if (Session["tblVars"] == null || ((DataTable)Session["tblVars"]).Rows.Count == 0 || ((DataTable)Session["tblVars"]).Rows.Count == -1)
        {
            if (Convert.ToString(Session["MutationDetail"]).Split('#')[1] == "5")
            {
                lblMessage.Visible = true;
                lblMessage.Text = "वारसदाराचे नाव टाका ";
                return;
            }
        }
        else
            dt = (DataTable)Session["tblVars"];
        DateTime date1 = new DateTime();
        DateTime date2 = new DateTime();
        //if (txtdate.Text != "" && txtvarsdate.Text != "")
        //{
            date1 = Convert.ToDateTime(txtdate.Text);
            date2 = DateTime.Now;
        //}
        string[] mutdate = new string[5];

        //if (Session["Dthaksod"] == null || ((DataTable)Session["Dthaksod"]).Rows.Count == -1)
        //{
        //    dthaksodnew = null;
        //}
        //else
        //{
        //    dthaksodnew = (DataTable)Session["Dthaksod"];
        //}


        lblMessagehow.Text = "";
        try
        {
            string[] mutdate1 = new string[5];
            mutdate1 = Convert.ToString(Session["MutationDetail"]).Split('#');
            string mutdate12 = mutdate1[3];
            string mutdate2 = mutdate1[4];
            string pin = "";

            DataTable dtvars = new DataTable();
            // DataTable dtpin = new DataTable();
            if (Session["allvanpatteservey"] == null)
            {
                pnlShowDeal.Visible = false;
                lblMessage.Text = "सदर वनपट्टेधारकाचे  नावे सर्व्हे/गट  नंबर उपलब्ध नाही ";
                return;
            }
            else
            {
                this.createTable(ref dtpin, "khata_no,name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                foreach (GridViewRow gvrow in dgvEffectKhataNo.Rows)
                {
                    DataRow Drow = dtpin.NewRow();
                    Drow["khata_no"] = ((Label)gvrow.FindControl("lblkhata_no")).Text;
                    Drow["pin"] = ((Label)gvrow.FindControl("lblpin")).Text;
                    Drow["pin1"] = ((Label)gvrow.FindControl("lblpin1")).Text;
                    Drow["pin2"] = ((Label)gvrow.FindControl("lblpin2")).Text;
                    Drow["pin3"] = ((Label)gvrow.FindControl("lblpin3")).Text;
                    Drow["pin4"] = ((Label)gvrow.FindControl("lblpin4")).Text;
                    Drow["pin5"] = ((Label)gvrow.FindControl("lblpin5")).Text;
                    Drow["pin6"] = ((Label)gvrow.FindControl("lblpin6")).Text;
                    Drow["pin7"] = ((Label)gvrow.FindControl("lblpin7")).Text;
                    Drow["pin8"] = ((Label)gvrow.FindControl("lblpin8")).Text;
                    Drow["name"] = ((Label)gvrow.FindControl("lblname")).Text;
                 //   Drow["appid"] = Convert.ToString(Session["Vanpatte-appid"]);  
                    dtpin.Rows.Add(Drow);
                }

                for (int k = 0; k < 1; k++)
                {
                    Session["pin"] = ""; Session["pin1"] = ""; Session["pin2"] = ""; Session["pin3"] = ""; Session["pin4"] = "";
                    Session["pin5"] = ""; Session["pin6"] = ""; Session["pin7"] = ""; Session["pin8"] = "";

                    Session["pin"] = Convert.ToString(dt_allpin.Rows[k]["pin"]);
                    if (Convert.ToString(dt_allpin.Rows[k]["pin1"]) != "")
                    {
                        Session["pin1"] = Convert.ToString(dt_allpin.Rows[k]["pin1"]);
                    }
                    if (Convert.ToString(dt_allpin.Rows[k]["pin2"]) != "")
                    {
                        Session["pin2"] = Convert.ToString(dt_allpin.Rows[k]["pin2"]);
                    }
                    if (Convert.ToString(dt_allpin.Rows[k]["pin3"]) != "")
                    {
                        Session["pin3"] = Convert.ToString(dt_allpin.Rows[k]["pin3"]);
                    }
                    if (Convert.ToString(dt_allpin.Rows[k]["pin4"]) != "")
                    {
                        Session["pin4"] = Convert.ToString(dt_allpin.Rows[k]["pin4"]);
                    }
                    if (Convert.ToString(dt_allpin.Rows[k]["pin5"]) != "")
                    {
                        Session["pin5"] = Convert.ToString(dt_allpin.Rows[k]["pin5"]);
                    }
                    if (Convert.ToString(dt_allpin.Rows[k]["pin6"]) != "")
                    {
                        Session["pin6"] = Convert.ToString(dt_allpin.Rows[k]["pin6"]);
                    }
                    if (Convert.ToString(dt_allpin.Rows[k]["pin7"]) != "")
                    {
                        Session["pin7"] = Convert.ToString(dt_allpin.Rows[k]["pin7"]);
                    }
                    if (Convert.ToString(dt_allpin.Rows[k]["pin8"]) != "")
                    {
                        Session["pin8"] = Convert.ToString(dt_allpin.Rows[k]["pin8"]);
                    }
                }
            }
            // pin = pin.TrimEnd(',');



            if (Session["tblVars"] == null || ((DataTable)Session["tblVars"]).Rows.Count == 0)
            {
                if (Convert.ToString(Session["MutationDetail"]).Split('#')[1] == "72")
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.Append("<script type = 'text/javascript'>");
                    sb.Append("window.onload=function(){");
                    sb.Append("alert('");
                    sb.Append("कृपया वनपट्टेधारक वारसांची माहिती भरा ...  ");
                    sb.Append("')};");
                    sb.Append("</script>");
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());
                   // lblMessage.Text = "वारसदाराचे नाव टाका ";
                    return;
                }
            }
            else
                dtvars = (DataTable)Session["tblVars"];

            //DataTable dtvars=(DataTable) Session["tblVars"];
            int count = dtvars.Rows.Count;
            int i = 1, j = 0;
            string name = "";
            while (count > 0)
            {
                if (hdfMutType.Value == "34" || hdfMutType.Value == "60" || hdfMutType.Value == "28" || hdfMutType.Value == "33")
                {
                    name += dtvars.Rows[j]["fname"].ToString() + " " + dtvars.Rows[j]["mname"].ToString() + " " + dtvars.Rows[j]["lname"].ToString() + " " + dtvars.Rows[j]["topan_name"].ToString();
                }
                else
                {
                    name += "\n   " + i + ") " + dtvars.Rows[j]["fname"].ToString() + " " + dtvars.Rows[j]["mname"].ToString() + " " + dtvars.Rows[j]["lname"].ToString() + " " + dtvars.Rows[j]["topan_name"].ToString() + "  नाते : " + dtvars.Rows[j]["buyer_relation"].ToString() + " , वय :" + dtvars.Rows[j]["buyer_age"].ToString() + "  ";

                }
                j++;
                count--;
                i++;
            }

            //txtdeal.Text = " नोंदीचा प्रकार : वारस \n फेरफाराचा दिनांक:- " + mutdate12 + "\n माहिती मिळालेचा दिनांक:-" + mutdate2 + "\n दिनांक " + txtdate.Text + " रोजी\nकै.हे/ह्या " + ddlregistername.SelectedItem.Text.ToString() + " रोजी मयत झाले  झाल्या आसुन  \n त्यांना  वारस  खालीलप्रमाणे" + name + " मयतास वरील वारसाशिवाय अन्य\n कोणीही वारस नसलेबाबात प्रतिज्ञाप्रत्र, \nमृत्यु नोंदीचा दाखला दिलेवरुन व वारस\n ठराव क्रमांक ०९ प्रमाणे नावे दाखल करुन \nवरील कागदपत्रे दप्तरी दाखल  आसे.";
            //-----------Change by Prashant---------------------------
            lblDealdetails.Text = "";
            txtdeal.Text = "";
            lblDealdetails.Text = " नोंदीचा प्रकार : " + lblmutype.Text + " <br/> फेरफाराचा दिनांक : " + mutdate12 + "<br/> माहिती मिळालेचा दिनांक : " + mutdate2;

            if (hdfMutType.Value == "72")//waras
            {
                // txtdeal.Text += "\n श्री. " + txtArjadar.Text + " यांनी अर्ज दिला की गट नंबर/ सर्वे नंबर " + all_survey_pins.TrimEnd(',') + " वरील खातेदार कै. " + Convert.ToString(dt_allpin.Rows[0]["name"]) + " हे/ह्या दिनांक " + txtdate.Text + " रोजी मयत झाले / झाल्या असुन त्यांना वारस खालीलप्रमाणे ";
                //Changed as per dicided in meeting 13-07-2021 
                txtdeal.Text += "\n श्री. " + txtArjadar.Text + " यांनी अर्ज दिला की खातेदार कै. " + Convert.ToString(dt_allpin.Rows[0]["name"]) + " हे/ह्या दिनांक " + txtdate.Text + " रोजी मयत झाले / झाल्या असुन त्यांना वारस खालीलप्रमाणे ";

                txtdeal.Text += name + "\n मयतास वरील वारसाशिवाय अन्य कोणीही वारस नसलेबाबात प्रतिज्ञाप्रत्र, मृत्यु नोंदीचा दाखला जबाब दिलेवरून व इतर अिधकारात नावेदाखल केली असे..";
            }

            //else if (hdfMutType.Value == "25")//Maytache nav kami karne
            //{
            //    txtdeal.Text += "\nश्री/श्रीमती " + txtArjadar.Text.Trim().ToString() + " यांनी अर्ज दिला की, गट नं/स.नं " + all_survey_pins.TrimEnd(',') + " मधिल खातेदार " + Convert.ToString(dt_allpin.Rows[0]["name"]) + "हे दि. " + txtdate.Text.ToString() + " रोजी मयत झाले आहेत तथापि त्यांना असलेल्या सर्व वारसांची नावे यापुर्वीच सर्व गट नं/स.नं वर दाखल झालेली असल्याने मयताचे नाव ७/१२ वरुन कमी केले.   ";
            //    // txtdeal.Text += " श्री." + txtArjadar.Text.Trim().ToString() + " यांनी अर्ज दिला की, जमिन मिळकत गट नंबर / सर्वे नंबर  " + all_survey_pins.TrimEnd(',') + " साठी पूर्वी मंजूर फेरफार क्रमांक " + txtvarsregiserno.Text.Trim() + " प्रमाणे वारस नोंद झालेली आहे. त्यामधील खातेदार  ";
            //    // txtdeal.Text += Convert.ToString(dt_allpin.Rows[0]["name"]) + " रा. " + Convert.ToString(Session["villagename"]) + " यांचा दिनांक " + txtdate.Text.ToString() + " रोजी मृत्यू झाल्याने ७/१२ सदरी असलेले त्यांचे नाव कमी करून मिळावे. अर्ज, मृत्युनोंद दाखला पाहून मयताचे नाव कमी केले असे.\n" + "वरील कागदपत्रे दप्तरी दाखल असे.";
            //}
            //else if (hdfMutType.Value == "34")//Rajpatrane navat badal
            //{
            //    txtdeal.Text += "\n बाजुस दाखल केलेल्या सं न च्या जमीनीचे खातेदार " + txtArjadar.Text + " यांनी अधिकार अभिलेखावर सध्या   त्यांचे असलेले नाव  " + Convert.ToString(dt_allpin.Rows[0]["name"]) + "  ऐवजी " + name + " असे नावात बदल करणेबाबत विनंती अर्ज तहसील कार्यालयाकडे करणेत आलेला होता ,या अनुषंगाने मा.तहसीलदार " + Convert.ToString(Session["TalukaName"]) + " यांच्याकडील आदेश क्रमांक क्र." + txtvarsregiserno.Text + "  दि. " + txtvarsdate.Text + "  प्रमाणे त्यांनी महाराष्ट्र शासन राजपत्र भाग दोन दिनांक  " + txtdate.Text + "  मधील नोंदणी क्र.पी-  " + txtregno.Text + "  अन्वये " + Convert.ToString(dt_allpin.Rows[0]["name"]) + "  ऐवजी " + name + "  असे नावात दुरुस्ती  अधिसूचित केली आहे. त्याप्रमाणे राजपत्राप्रमाणे   नावात बदल  करणेसाठी च्या आदेशाने  फेरफार केला असे .";
            //}
            //else if (hdfMutType.Value == "60")//aadeshane navat durusti
            //{
            //    txtdeal.Text += "\nबाजूस दाखल केलेल्या सं.नं. च्या जमिनीचे खातेदार " + txtArjadar.Text + " यांचे नाव संगणकीकृत अधिकार अभिलेखावर सध्या " + Convert.ToString(dt_allpin.Rows[0]["name"]) + "  ऐवजी " + name + "   करण्याच्या आदेशा क्र " + txtvarsregiserno.Text + "  दि." + txtvarsdate.Text + " वरून नाव दुरुस्ती केले.";
            //    // txtdeal.Text += "\nबाजुस दाखल केलेल्या सं न च्या जमीनीचे खातेदार " + txtArjadar.Text + "  यांनी  संगणकीकृत अधिकार अभिलेखावर सध्या   त्यांचे असलेले नाव  " + Convert.ToString(dt_allpin.Rows[0]["name"]) + "  ऐवजी " + name + "  असे दुरुस्त  करणेबाबत विनंती अर्ज तहसील कार्यालयाकडे करणेत आलेला होता ,या अनुषंगाने मा.तहसीलदार " + Convert.ToString(Session["TalukaName"]) + " यांनी मूळ अभिलेखावरून खात्री करून त्यांचे नावात झालेली लेखनप्रमादाची चूक दुरुस्त करणेसाठी   आदेश क्रमांक क्र. " + txtvarsregiserno.Text + "  दि." + txtvarsdate.Text + "  प्रमाणे आदेश पारित केला आहे. त्याप्रमाणे खातेदार " + Convert.ToString(dt_allpin.Rows[0]["name"]) + " यांच्या नावात प्राप्त आदेशाने दुरुस्ती केली असे .";
            //}
            //else if (hdfMutType.Value == "28")//Ekum nond kami
            //{
            //    txtdeal.Text += "\nगट नंबर/सर्व्हे नंबर " + all_survey_pins.TrimEnd(',') + " वर पूर्वी दाखल केलेला फेरफार क्रमांक ______ दि._______  प्रमाणे ७/१२ सदरी दाखल असलेली ए.कु.मॅ. ची नोंद कमी करून ए.कु.मॅ. च्या फेरफारातील सर्व सह हिस्स्सेदारांची नावे ७/१२ सदरी पुढील प्रमाणे दाखल केली :- " + name;
            //    // txtdeal.Text += "\nगट नंबर / सर्वे नंबर" + all_survey_pins.TrimEnd(',') + " वर दाखल केलेल्या जमिनीस फ़ेरफ़ार क्रमांक " + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " दिनांक:" + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + " प्रमाणे ७/१२ सदरी दाखल असलेली ए.कु.मॅ हि संज्ञा कमी करुन यांचे नाव दाखल करणेबाबत श्री." + txtArjadar.Text + " यांनी ए.कु.मॅ संज्ञा नोंद केलेल्या फ़ेरफ़ारा क्रमांक " + txtvarsregiserno.Text + " ची नक्कल स्कीमचा उतारा दिलेवरुन नॊंद ए.कु.मॅ कमी करुन फ़ेरफ़ार नंबर " + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + " मधील  सर्व वारसांची नावे दाखल केली. वरीलप्रमाणे कागदपत्रे द्प्तरी दाखल असे.";
            //}
            //else if (hdfMutType.Value == "33")//APAK nond kami
            //{
            //    txtdeal.Text += "\nगट नंबर/सर्व्हे नंबर " + all_survey_pins.TrimEnd(',') + " वर पूर्वी दाखल केलेला फेरफार क्रमांक ______ दि._______ प्रमाणे ७/१२ सदरी दाखल असलेला " + Convert.ToString(dt_allpin.Rows[0]["name"]) + " यांचा अ.पा.क. शेरा अर्ज व वयाच्या पुराव्यावरून कमी केला.";
            //    // txtdeal.Text += "\nश्री." + txtArjadar.Text + " यांनी अर्ज  दिला की, जमीन मिळकत स.न./ग.न  " + all_survey_pins.TrimEnd(',') + " चे  ७/१२ सदरी " + Convert.ToString(dt_allpin.Rows[0]["name"]) + " करिता अ.पा.क.म्हणून असलेली नोंद कमी करून मिळावी. असा विनंती अर्ज दिला आहे. \nवरीलप्रमाणे कागदपत्रे द्प्तरी दाखल असे.";
            //}
            //else//hakk sod
            //{
            //    txtdeal.Text += "लिहुन देणार:- " + Convert.ToString(dt_allpin.Rows[0]["name"]) + " रा. " + Convert.ToString(Session["villagename"]);
            //    txtdeal.Text += " यांचे गट क्रमांक/सर्व्हे क्रमांक " + all_survey_pins.TrimEnd(',');
            //}
            Cache[Convert.ToString(Session["ccode"]) + Convert.ToString(Session["mut_no"]) + "TextDeal"] = lblDealdetails.Text.Replace("<br/>", "#") + txtdeal.Text;


            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
            //-------- transaction block on 15/11/2014 by Ar
            using (System.Data.Common.DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                System.Data.Common.DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    System.Data.Common.DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        dbCommand.Transaction = dbTransaction;
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        try
                        {
                            if (hdfOprType.Value.ToString() == "N")
                            {
                                mutdate = Convert.ToString(Session["MutationDetail"]).Split('#');
                                //DateTime mutdate1 = Convert.ToDateTime(mutdate[3].ToString());
                                //DateTime mutdate2 = Convert.ToDateTime(mutdate[4].ToString());

                                mutdate2 = mutdate[4].ToString();
                            }
                            string deal = lblDealdetails.Text.ToString().Replace("<br/>", "#") + txtdeal.Text.ToString().Replace('\n', '#');
                            if (Convert.ToString(Session["MutationDetail"]).Split('#')[1] == "25")
                            {

                               // objClsVarsInformation.funtblMutvarRgister_verify_hakksod(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hdfuserid.Value.ToString(), Convert.ToString(Session["ccode"]), hdfMutno.Value.ToString(), "S", hdfMutType.Value.ToString(), hdfMutName.Value.ToString(), ddlregistername.SelectedItem.Text, "", "", dtvars, dt_allpin, txtvarsregiserno.Text, date1, date2, mutdate[3].ToString(), Convert.ToDateTime(mutdate2).ToString(), deal, dthaksodnew, ref lblMessagehow);
                            }
                            else
                            {
                                string[] sellernm = ddlregistername.SelectedItem.Text.ToString().Split(' ');
                                string fname = "", mname = "", lname = "";
                                if (sellernm.Length > 0)
                                {
                                    int s=0;
                                    foreach (string strnm in sellernm)
                                    {
                                        if (s == 0)
                                            fname = strnm;
                                        else if (s == 1)
                                            mname = strnm;
                                        else if (s == 2)
                                            lname = strnm;
                                        s++;
                                    }
                                }
                                else
                                {
                                    fname = ddlregistername.SelectedItem.Text.ToString();
                                }
                               
                                clsvanpatte.funtblMutvarRgister_verify(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hdfuserid.Value.ToString(), Convert.ToString(Session["ccode"]), hdfMutno.Value.ToString(), "S", hdfMutType.Value.ToString(), hdfMutName.Value.ToString(), fname, mname, lname, dtvars, dt_allpin, Convert.ToString(Convert.ToString(Session["Vanpatte-appid"])), date1, date2, mutdate[3].ToString(), Convert.ToDateTime(mutdate2).ToString(), deal, dthaksodnew, ref lblMessagehow);

                            }
                            dbTransaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            //string popupScript = "alert(' " + ex.Message.Replace("'", " ") + " ')";
                            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                            lblMessagehow.Text = ex.Message.Replace("'", " ");
                            lblMessagehow.Visible = true;
                        }
                    }
                }
                connection.Close();
            }
            // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(),, "newWindow", String.Format("window.open('rpt_Check_Mutation.aspx')"));
            OpenNewWindow1("utility_talathi_preview.aspx");
            btnSave.Enabled = true;
            btnsave_btm.Enabled = true;
            



        }
        catch (Exception ex)
        {
            txtdeal.Text = "";
            lblDealdetails.Text = "";
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "alert('" + error + "')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = error;
            lblMessagehow.Visible = true;
        }

        //if (txtdeal == "")
        //{
        //    pnlShowDeal.Visible = false;
        //}
        //else
        //{
        //    pnlShowDeal.Visible = true;
        //}
    }

    protected void btnReport6D_Click(object sender, EventArgs e)
    {
        OpenNewWindow1("repo_Report_6D.aspx");
    }
    public void OpenNewWindow1(string url)
    {
        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "newWindow", String.Format("window.open('{0}')", url), true);
        // window.open("Sample.htm", null,"height=200,width=400,status=yes,toolbar=no,menubar=no,location=no");
        //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(),, "newWindow", String.Format(" window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no'):</>",url));

    }


    protected void btnHelp_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "newWindow", String.Format("window.open('{0}')", "help/Varas.docx"), true);

    }
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        if (txtNameCriteria.Text == "")
        {
            return;
        }

        int khata_no = 0;
        Session["survey_no"] = txtNameCriteria.Text;
        if (int.TryParse(txtNameCriteria.Text, out khata_no))
        {
            if (hdfMutType.Value == "72" || hdfMutType.Value == "28" || hdfMutType.Value == "33")
            {
                clsvanpatte.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref ddlregistername, "distinct (trim(b.waras_fname) || ' ' || trim(b.waras_mname)||' '|| trim(b.waras_lname)) As pname,(trim(b.waras_fname )|| ' ' ||trim( b.waras_mname)||' '|| trim(b.waras_lname)) As pname", "oright_forestlease_holder b ", "b.ccode = '" + Convert.ToString(Session["ccode"]) + "' and b.pin='" + khata_no + "' and b.sdoflag='A' and b.marked <>'Y' ", " pname");
            }
            else
            {
               // objClsVarsInformation.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref ddlregistername, "distinct (a.fname || ' ' || a.mname||' '|| a.lname||' '||a.topan_name) As pname,(a.fname || ' ' || a.mname||' '|| a.lname||' '||a.topan_name) As pname", "form7_khata as a join " + Convert.ToString(Session["SchemaName"]) + ".holder_detail as b on a.ccode=b.ccode and a.khata_no=b.khata_no ", "a.ccode = '" + Convert.ToString(Session["ccode"]) + "' and a.khata_no='" + khata_no + "' and a.marked<>'Y' ");

            }
        }
        else
        {
            if (hdfMutType.Value == "72" || hdfMutType.Value == "28" || hdfMutType.Value == "33")
            {
                clsvanpatte.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref ddlregistername, "distinct (b.waras_fname || ' ' || b.waras_mname||' '|| b.waras_lname||' '||b.waras_topanname) As pname,(b.waras_fname || ' ' || b.waras_mname||' '|| b.waras_lname||' '||b.waras_topanname) As pname", "oright_forestlease_holder b ", "b.ccode = '" + Convert.ToString(Session["ccode"]) + "' and (b.waras_fname  like '" + txtNameCriteria.Text.Trim() + "%'  or  b.waras_lname like '" + txtNameCriteria.Text.Trim() + "%') and a.sdoflag='A' and marked<>'Y' ", " pname");
            }
            else
            {
              //  objClsVarsInformation.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref ddlregistername, "distinct (a.fname || ' ' || a.mname||' '|| a.lname||' '||a.topan_name) As pname,(a.fname || ' ' || a.mname||' '|| a.lname||' '||a.topan_name) As pname", "form7_khata as a join " + Convert.ToString(Session["SchemaName"]) + ".holder_detail as b on a.ccode=b.ccode and a.khata_no=b.khata_no", "a.ccode = '" + Convert.ToString(Session["ccode"]) + "' and (a.fname like '" + txtNameCriteria.Text.Trim() + "%'  or a.lname like '" + txtNameCriteria.Text.Trim() + "%') and a.marked<>'Y' ");

            }
        }

        if (ddlregistername.Items.Count == 1)
        {
            pnlHolder.Visible = false;
            //string popupScript = "alert('सदर खातेदार उपलब्ध नाही.')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = "सदर वनपट्टेधारक/सर्व्हे क्रमांक उपलब्ध नाही.";
            lblMessagehow.Visible = true;
        }
        else
        {
            pnlHolder.Visible = true;
            btn_show.Enabled = true;
        }
    }
    protected void btneffect_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('div_bhudharna').style.display = 'block';", true);
        pnlSurvey.Visible = true;
    }
    protected void btnbackvaras_Click(object sender, EventArgs e)
    {
        pnlSurvey.Visible = false;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (ddlregistername.SelectedIndex != 0)
        {
            DataTable dt = new DataTable();
            this.createTable(ref dt, "khata_no,name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
            foreach (GridViewRow gvrow in dgvEffectKhataNo.Rows)
            {
                DataRow Drow = dt.NewRow();
                Drow["khata_no"] = ((Label)gvrow.FindControl("lblkhata_no")).Text;
                Drow["pin"] = ((Label)gvrow.FindControl("lblpin")).Text;
                Drow["pin1"] = ((Label)gvrow.FindControl("lblpin1")).Text;
                Drow["pin2"] = ((Label)gvrow.FindControl("lblpin2")).Text;
                Drow["pin3"] = ((Label)gvrow.FindControl("lblpin3")).Text;
                Drow["pin4"] = ((Label)gvrow.FindControl("lblpin4")).Text;
                Drow["pin5"] = ((Label)gvrow.FindControl("lblpin5")).Text;
                Drow["pin6"] = ((Label)gvrow.FindControl("lblpin6")).Text;
                Drow["pin7"] = ((Label)gvrow.FindControl("lblpin7")).Text;
                Drow["pin8"] = ((Label)gvrow.FindControl("lblpin8")).Text;
                Drow["name"] = ((Label)gvrow.FindControl("lblname")).Text;
               // Drow["appid"] = Convert.ToString(Session["Vanpatte-appid"]);  
                dt.Rows.Add(Drow);
            }


            foreach (GridViewRow gvrow in dgvAllkhatano.Rows)
            {
                int index_val = gvrow.RowIndex;
                CheckBox chbox = (CheckBox)gvrow.FindControl("cbcheck");
                if (chbox.Checked == true)
                {
                    if (dt.Select("khata_no='" + ((Label)gvrow.FindControl("lblkhata_no")).Text + "' and name='" + ddlregistername.SelectedItem.Text + "'").Count() == 0)
                    {


                        DataRow Drow = dt.NewRow();
                        Drow["khata_no"] = ((Label)gvrow.FindControl("lblkhata_no")).Text;
                        Drow["pin"] = ((Label)gvrow.FindControl("lblpin")).Text;
                        Drow["pin1"] = ((Label)gvrow.FindControl("lblpin1")).Text;
                        Drow["pin2"] = ((Label)gvrow.FindControl("lblpin2")).Text;
                        Drow["pin3"] = ((Label)gvrow.FindControl("lblpin3")).Text;
                        Drow["pin4"] = ((Label)gvrow.FindControl("lblpin4")).Text;
                        Drow["pin5"] = ((Label)gvrow.FindControl("lblpin5")).Text;
                        Drow["pin6"] = ((Label)gvrow.FindControl("lblpin6")).Text;
                        Drow["pin7"] = ((Label)gvrow.FindControl("lblpin7")).Text;
                        Drow["pin8"] = ((Label)gvrow.FindControl("lblpin8")).Text;
                        Drow["name"] = ddlregistername.SelectedItem.Text;

                        dt.Rows.Add(Drow);

                    }
                }
            }
            dgvEffectKhataNo.DataSource = dt;
            dgvEffectKhataNo.DataBind();
        }
        else
        {
            //string popupScript = "alert('कृपया, खातेदाराचे नाव निवडा.')";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            lblMessagehow.Text = "कृपया, खातेदाराचे नाव निवडा.";
            lblMessagehow.Visible = true;
        }
    }



    protected void grvVars_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (hdfMutType.Value == "34" || hdfMutType.Value == "60" || hdfMutType.Value == "28" || hdfMutType.Value == "33")
        {
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[6].Visible = false;
            e.Row.Cells[7].Visible = false;
        }
    }


    protected void btnUpload_Click(object sender, EventArgs e)
    {
        if (filepratidnyapatra.HasFile && FileUploaddeathcert.HasFile && FileUploadotherdoc.HasFile)  //fileupload control contains a file  
        {

            string pratidnyapatra= CreateDirectory() + filepratidnyapatra.FileName;
            string  deathcert = CreateDirectory() + FileUploaddeathcert.FileName;
            string otherdoc = CreateDirectory() + FileUploadotherdoc.FileName;
            try
            {

                filepratidnyapatra.Enabled = false;
                FileUploaddeathcert.Enabled = false;
                FileUploadotherdoc.Enabled = false;
                //(filepratidnyapatra.FileName.Split('.')[1].ToUpper() == "PNG" || filepratidnyapatra.FileName.Split('.')[1].ToUpper() == "JPEG" || filepratidnyapatra.FileName.Split('.')[1].ToUpper() == "PDF" || filepratidnyapatra.FileName.Split('.')[1].ToUpper() == "JPG")
                //
                //

                pnlfileuplod.Enabled = false;

                if ((filepratidnyapatra.FileName.Split('.')[1].ToUpper() == "PNG" || filepratidnyapatra.FileName.Split('.')[1].ToUpper() == "JPEG" || filepratidnyapatra.FileName.Split('.')[1].ToUpper() == "PDF" || filepratidnyapatra.FileName.Split('.')[1].ToUpper() == "JPG") )
                {

                    if (!IsFIleExist(CreateDirectory() + filepratidnyapatra.FileName))
                    {
                        if (Math.Round(Convert.ToDecimal(filepratidnyapatra.PostedFile.ContentLength / 1024), 0) <= 500)
                        {
                            filepratidnyapatra.SaveAs(CreateDirectory() + filepratidnyapatra.FileName);          // file path where you want to upload 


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

                                            //   lblmsg.ForeColor = System.Drawing.Color.Green;
                                            //obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles_vanpattedharak", "dist_code, taluka_code, ccode,  file_name, timestatus,sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "','" + filepratidnyapatra.FileName + "',now(),'" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                            obj.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles_vanpattedharak", "dist_code, taluka_code, ccode, application_id, file_name, timestatus,sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(lblMutNo.Text.ToString()) + ",'" + filepratidnyapatra.FileName + "',now(),'" + Convert.ToString(Session["UserName"]) + "'");
                                            //   lblmsg.Text = "File Uploaded Sucessfully !! ";// +Math.Round(Convert.ToDecimal(filepratidnyapatra.PostedFile.ContentLength / 1024), 0).ToString() + " kb";     // get the size of the uploaded file  

                                            //string popupScript = "<script language='javascript'>alert('File " + filepratidnyapatra .FileName+ " Uploaded Sucessfully..!!');</script>";
                                            //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                            dbTransaction.Commit();
                                            btnSave.Enabled = true;
                                            // bindgrid();

                                        }
                                        catch (Exception ex)
                                        {

                                            try
                                            {
                                                btnUpload.Enabled = true;
                                                pnlfileuplod.Enabled = true;
                                                if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                                                {
                                                    File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                                                }
                                            }
                                            catch (Exception exes)
                                            { }
                                            ExceptionHandling excpt = new ExceptionHandling();
                                            if (Session["UserName"] != null)
                                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                            else
                                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                            // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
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
                            //lblmsg.ForeColor = System.Drawing.Color.Red;
                            //lblmsg.Text = "File size should be less than 300KB";
                            try
                            {
                                btnUpload.Enabled = true;
                                pnlfileuplod.Enabled = true;

                                filepratidnyapatra.Enabled = true;
                                FileUploaddeathcert.Enabled = true;
                                FileUploadotherdoc.Enabled = true;
                                if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                                {
                                    File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                                }
                                if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                                {
                                    File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                                }
                                if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                                {
                                    File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                                }
                            }
                            catch (Exception exes)
                            { }
                            string popupScript = "<script language='javascript'>alert('File " + filepratidnyapatra.FileName + " size should be less than 500KB');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }

                    }
                    else
                    {
                        //lblmsg.ForeColor = System.Drawing.Color.Red;
                        //lblmsg.Text = "File already exist.";
                        try
                        {
                            filepratidnyapatra.Enabled = true;
                            FileUploaddeathcert.Enabled = true;
                            FileUploadotherdoc.Enabled = true;
                            btnUpload.Enabled = true;
                            pnlfileuplod.Enabled = true;
                            if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                            {
                                File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                            }
                            if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                            {
                                File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                            }
                            if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                            {
                                File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                            }
                        }
                        catch (Exception exes)
                        { }
                        string popupScript = "<script language='javascript'>alert('File " + filepratidnyapatra.FileName + " already exist.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }  
                }
                else
                {                            
                    btnUpload.Enabled = true;
                    string popupScript = "<script language='javascript'>alert('Upload only supports png,jpeg,jpg and pdf files.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }

                //  for file 2




                if ((FileUploaddeathcert.FileName.Split('.')[1].ToUpper() == "PNG" || FileUploaddeathcert.FileName.Split('.')[1].ToUpper() == "JPEG" || FileUploaddeathcert.FileName.Split('.')[1].ToUpper() == "PDF" || FileUploaddeathcert.FileName.Split('.')[1].ToUpper() == "JPG"))
                {

                    if (!IsFIleExist(CreateDirectory() + FileUploaddeathcert.FileName))
                    {
                        if (Math.Round(Convert.ToDecimal(FileUploaddeathcert.PostedFile.ContentLength / 1024), 0) <= 500)
                        {
                            FileUploaddeathcert.SaveAs(CreateDirectory() + FileUploaddeathcert.FileName);          // file path where you want to upload 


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

                                            //obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles_vanpattedharak", "dist_code, taluka_code, ccode,  file_name, timestatus,sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "','" + FileUploaddeathcert.FileName + "',now(),'" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                            obj.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles_vanpattedharak", "dist_code, taluka_code, ccode, application_id, file_name, timestatus,sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(lblMutNo.Text.ToString()) + ",'" + FileUploaddeathcert.FileName + "',now(),'" + Convert.ToString(Session["UserName"]) + "'");
                                            //string popupScript = "<script language='javascript'>alert('File " + FileUploaddeathcert.FileName + " Uploaded Sucessfully..!!');</script>";
                                            //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                            dbTransaction.Commit();
                                            btnSave.Enabled = true;
                                            // bindgrid();

                                        }
                                        catch (Exception ex)
                                        {

                                            try
                                            {
                                                filepratidnyapatra.Enabled = true;
                                                FileUploaddeathcert.Enabled = true;
                                                FileUploadotherdoc.Enabled = true;
                                                btnUpload.Enabled = true;
                                                pnlfileuplod.Enabled = true;
                                                if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                                                {
                                                    File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                                                }
                                                if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                                                {
                                                    File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                                                }
                                            }
                                            catch (Exception exes)
                                            { }

                                            ExceptionHandling excpt = new ExceptionHandling();
                                            if (Session["UserName"] != null)
                                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                            else
                                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                            // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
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
                            //lblmsg.ForeColor = System.Drawing.Color.Red;
                            //lblmsg.Text = "File size should be less than 300KB";
                            try
                            {
                                filepratidnyapatra.Enabled = true;
                                FileUploaddeathcert.Enabled = true;
                                FileUploadotherdoc.Enabled = true;
                                btnUpload.Enabled = true;
                                pnlfileuplod.Enabled = true;
                                if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                                {
                                    File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                                }
                                if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                                {
                                    File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                                }
                                if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                                {
                                    File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                                }
                            }
                            catch (Exception exes)
                            { }
                            string popupScript = "<script language='javascript'>alert('File " + FileUploaddeathcert.FileName + " size should be less than 500KB');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }

                    }
                    else
                    {
                        //lblmsg.ForeColor = System.Drawing.Color.Red;
                        //lblmsg.Text = "File already exist.";
                        try
                        {
                            filepratidnyapatra.Enabled = true;
                            FileUploaddeathcert.Enabled = true;
                            FileUploadotherdoc.Enabled = true;
                            btnUpload.Enabled = true;
                            pnlfileuplod.Enabled = true;
                            if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                            {
                                File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                            }
                            if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                            {
                                File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                            }
                            if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                            {
                                File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                            }
                        }
                        catch (Exception exes)
                        { }
                        string popupScript = "<script language='javascript'>alert('File" + FileUploaddeathcert.FileName + " already exist.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
                else
                {
                    try
                    {
                        filepratidnyapatra.Enabled = true;
                        FileUploaddeathcert.Enabled = true;
                        FileUploadotherdoc.Enabled = true;
                        btnUpload.Enabled = true;
                        pnlfileuplod.Enabled = true;
                        if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                        {
                            File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                        }
                        if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                        {
                            File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                        }
                        if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                        {
                            File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                        }
                    }
                    catch (Exception exes)
                    { }
                    string popupScript = "<script language='javascript'>alert('Upload only supports png,jpeg,jpg and pdf files.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;

                }


                //for file 3

                
                if ((FileUploadotherdoc.FileName.Split('.')[1].ToUpper() == "PNG" || FileUploadotherdoc.FileName.Split('.')[1].ToUpper() == "JPEG" || FileUploadotherdoc.FileName.Split('.')[1].ToUpper() == "PDF" || FileUploadotherdoc.FileName.Split('.')[1].ToUpper() == "JPG"))
                {

                    if (!IsFIleExist(CreateDirectory() + FileUploadotherdoc.FileName))
                    {
                        if (Math.Round(Convert.ToDecimal(FileUploadotherdoc.PostedFile.ContentLength / 1024), 0) <= 500)
                        {
                            FileUploadotherdoc.SaveAs(CreateDirectory() + FileUploadotherdoc.FileName);          // file path where you want to upload 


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

                                            //obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles_vanpattedharak", "dist_code, taluka_code, ccode,  file_name, timestatus,sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Session["ccode"] + "','" + FileUploadotherdoc.FileName + "',now(),'" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);

                                            obj.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_casefiles_vanpattedharak", "dist_code, taluka_code, ccode, application_id, file_name, timestatus,sevarthid", "'" + Session["DistCode"] + "','" + Session["TalukaCode"] + "','" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(lblMutNo.Text.ToString()) + ",'" + FileUploadotherdoc.FileName + "',now(),'" + Convert.ToString(Session["UserName"]) + "'");
                                            //string popupScript = "<script language='javascript'>alert('File " + FileUploadotherdoc.FileName + " Uploaded Sucessfully..!!');</script>";
                                            //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                            dbTransaction.Commit();
                                            btnSave.Enabled = true;
                                            // bindgrid();

                                        }
                                        catch (Exception ex)
                                        {

                                            try
                                            {
                                                filepratidnyapatra.Enabled = true;
                                                FileUploaddeathcert.Enabled = true;
                                                FileUploadotherdoc.Enabled = true;
                                                btnUpload.Enabled = true;
                                                pnlfileuplod.Enabled = true;
                                                if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                                                {
                                                    File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                                                }
                                                if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                                                {
                                                    File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                                                }
                                                 if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                                                {
                                                    File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                                                }
                                            }
                                            catch (Exception exes)
                                            { }

                                            ExceptionHandling excpt = new ExceptionHandling();
                                            if (Session["UserName"] != null)
                                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                            else
                                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                            // string popupScript = "<script language='javascript'>alert('योग्य नविन फेरफार क्रमांक टाका. [ " + Convert.ToString(Session["Error"]) + " ] ');</script>";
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
                            //lblmsg.ForeColor = System.Drawing.Color.Red;
                            //lblmsg.Text = "File size should be less than 300KB";

                            try
                            {
                                filepratidnyapatra.Enabled = true;
                                FileUploaddeathcert.Enabled = true;
                                FileUploadotherdoc.Enabled = true;
                                btnUpload.Enabled = true;
                                pnlfileuplod.Enabled = true;
                                if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                                {
                                    File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                                }
                                if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                                {
                                    File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                                }
                                if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                                {
                                    File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                                }
                            }
                            catch (Exception exes)
                            { }
                            string popupScript = "<script language='javascript'>alert('File " + FileUploadotherdoc.FileName + " size should be less than 500KB');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }

                    }
                    else
                    {
                        //lblmsg.ForeColor = System.Drawing.Color.Red;
                        //lblmsg.Text = "File already exist.";
                        try
                        {
                            filepratidnyapatra.Enabled = true;
                            FileUploaddeathcert.Enabled = true;
                            FileUploadotherdoc.Enabled = true;
                            btnUpload.Enabled = true;
                            pnlfileuplod.Enabled = true;
                            if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                            {
                                File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                            }
                            if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                            {
                                File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                            }
                            if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                            {
                                File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                            }
                        }
                        catch (Exception exes)
                        { }
                        string popupScript = "<script language='javascript'>alert('File" + FileUploadotherdoc.FileName + " already exist.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }
                }
                else
                {
                    try
                    {
                        filepratidnyapatra.Enabled = true;
                        FileUploaddeathcert.Enabled = true;
                        FileUploadotherdoc.Enabled = true;
                        btnUpload.Enabled = true;
                        pnlfileuplod.Enabled = true;
                        if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                        {
                            File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                        }
                        if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                        {
                            File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                        }
                        if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                        {
                            File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                        }
                    }
                    catch (Exception exes)
                    { }
                    
                    string popupScript = "<script language='javascript'>alert('Upload only supports png,jpeg,jpg and pdf files.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;

                }

            }
            catch (Exception ex)
            {
                try
                {
                    filepratidnyapatra.Enabled = true;
                    FileUploaddeathcert.Enabled = true;
                    FileUploadotherdoc.Enabled = true;
                    btnUpload.Enabled = true;
                    pnlfileuplod.Enabled = true;
                    if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
                    {
                        File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
                    }
                    if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
                    {
                        File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
                    }
                    if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
                    {
                        File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
                    }
                }
                catch (Exception exes)
                { }
                
                string popupScript = "<script language='javascript'>alert('File Not Uploaded.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
        else
        {
            filepratidnyapatra.Enabled = true;
            FileUploaddeathcert.Enabled = true;
            FileUploadotherdoc.Enabled = true;
            btnUpload.Enabled = true;
            pnlfileuplod.Enabled = true;
            if (File.Exists(CreateDirectory() + filepratidnyapatra.FileName))
            {
                File.Delete(CreateDirectory() + filepratidnyapatra.FileName);
            }
            if (File.Exists(CreateDirectory() + FileUploaddeathcert.FileName))
            {
                File.Delete(CreateDirectory() + FileUploaddeathcert.FileName);
            }
            if (File.Exists(CreateDirectory() + FileUploadotherdoc.FileName))
            {
                File.Delete(CreateDirectory() + FileUploadotherdoc.FileName);
            }
             
            string popupScript = "<script language='javascript'>alert('Please Select File and Upload Again.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }

        string popupScript123 = "<script language='javascript'>alert('Files uploaded successfully .....');</script>";
        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript123);
    }

   
 
    public string CreateDirectory()
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        //startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Vanapatte_dharak Case Files\\new_mutation\\" + lblMutNo.Text.ToString() + "\\"+lblMutNo.Text.ToString() +"#";
        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Vanapatte_dharak Case Files\\new_mutation\\" + lblMutNo.Text.ToString() + "\\";

        if (!Directory.Exists(startPath.ToLower()))
            Directory.CreateDirectory(startPath);
        return startPath;
    }

    public bool IsFIleExist(string path)
    {
        if (File.Exists(path.ToLower()))
            return true;
        else
            return false;
    }


    public void bindapprovedapplicationgrid(string ccode, string sdoflag)
    {
        DataSet ds1 = new DataSet();

        string cols = " distinct a.application_id,tenantname,mutation_no,conc_survey_no,a.ccode,b.village_name ";
        string tablenm = (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications  as a left join " + (string)Session["SchemaName"] + ".m_village_census b on a.ccode=b.ccode left join " + (string)Session["SchemaName"] + ".oright_forestlease_holder c on a.ccode=c.ccode and a.application_id=c.application_id ";
        String cond = " a.ccode='" + ccode + "'   and a.sdoflag='" + sdoflag + "' and a.sevarthid='" + Convert.ToString(Session["UserName"]) + "' and c.inserted_from='' ";
        // objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grdVanpattedhark_nond, (string)Session["SchemaName"] + ".Oright_forestlease_holder", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8","", " ");
        objclscommonfunedit.funSetGridList((string)Session["DatabaseName"], ref grid_approved, tablenm, cols, cond, " application_id ");
        //   and sevarthid='" + Convert.ToString(Session["UserName"])+ "'
        //  ds1 = objclscommonfunedit.funReturnDataSet((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "", "");

        // grd.Visible = true;
        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
        {
            // lblMsg.Visible = true;
            // lblMsg.Text = "सर्व्हे क्रमांक उपलब्ध नाही.";
        }
        
    }










    protected void grid_approved_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Appl_No")
        {

            int i = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = grid_approved.Rows[i];
            Label lbl1 = (Label)row.FindControl("lblNewccode");
            ImageButton imgappid = (ImageButton)row.FindControl("btnReg");
            Label lbl_mut_no = (Label)row.FindControl("txtNewapprovedby");
            Label lbl_Survey_no = (Label)row.FindControl("txtNewsdoflagnote");
          
            string ccode=lbl1.Text;
            string appid=imgappid.AlternateText;
            string mut_no = lbl_mut_no.Text;
            string survey_no = lbl_Survey_no.Text;

            Session["mut_no_v"] = mut_no;

            Session["survey_no"] = survey_no;
            Session["Vanpatte"] = appid;


           // int PendingCount = objclscommon.funReturnSingleValueInt("rcis_uni.tbl_tmp_varas_grid1", "count(*)", "transactionid=" + lblTransactionId.Text + " and district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            String condtn = "ccode='" + Convert.ToString(Session["ccode"]) + "' and application_date < (select application_date from " + Convert.ToString(Session["SchemaName"]) + ".tbl_vanpattedharak_applications where application_id='" + appid + "') and sevarthid='" + Convert.ToString(Session["UserName"]) + "' and proccess_flag='' and  sdoflag <> 'R' ";
            int PendingCount = objclscommon.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"])+".tbl_vanpattedharak_applications ", " Count(*) as pendancy  ", condtn,"pendancy");
            //funReturnSingleValueInt(string databaseName, string TableName, string ColValue, string Condition, string Orderby)

            if(PendingCount!=0)
            {
                lblmeassage.ForeColor = System.Drawing.Color.Red;
                lblmeassage.Text = "सदर गावामध्ये या  पूर्वी दाखल झालेल्या वनपट्टेधारक अर्जावर काम करणे प्रलंबित आहे...";
                lblmeassage.Visible = true;
                return;
            }
            String[] arr=survey_no.Split('/');
            string pin = "", pin1 = "", pin2 = "", pin3 = "", pin4 = "", pin5 = "", pin6 = "", pin7 = "", pin8 = "";
            int k = 0;
            foreach (String temp in arr)
            { 
                if(k==0)
                {
                    pin = temp;
                }
                if (k == 1)
                {
                    pin1 = temp;
                }
                if (k == 2)
                {
                    pin2 = temp;
                }
                if (k == 3)
                {
                    pin3 = temp;
                }
                if (k == 4)
                {
                    pin4 = temp;
                }
                if (k == 5)
                {
                    pin5 = temp;
                }
                if (k == 6)
                {
                    pin6 = temp;
                }
                if (k == 7)
                {
                    pin7 = temp;
                }
                if (k == 8)
                {
                    pin8 = temp;
                }
                k++;
            }

            ddlregistername.Items.Clear();

            clsvanpatte.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref ddlregistername, "distinct (trim(b.waras_fname) || ' ' || trim(b.waras_mname)||' '|| trim(b.waras_lname)) As pname,(trim(b.waras_fname )|| ' ' ||trim( b.waras_mname)||' '|| trim(b.waras_lname)) As pname", "oright_forestlease_holder b ", "b.ccode = '" + Convert.ToString(Session["ccode"]) + "' and b.pin='" + pin + "' and pin2='" + pin2 + "'  and pin1='" + pin1 + "'  and pin3='" + pin3 + "' and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "'  and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and mutation_no='"+mut_no+"' and b.sdoflag='A' and b.marked <>'Y' and b.application_id='"+appid+"' ", " pname");

         
          //  clsvanpatte.FillDropDownList(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), ref ddlkhatano, "distinct khata_no,khata_no", "oright_forestlease_holder b ", "b.ccode = '" + Convert.ToString(Session["ccode"]) + "' and b.pin='" + pin + "' and pin2='" + pin2 + "'  and pin1='" + pin1 + "'  and pin3='" + pin3 + "' and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "'  and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and mutation_no='" + mut_no + "' and b.sdoflag='A' and b.marked <>'Y' and b.application_id='" + appid + "' ", " khata_no");

           

            if (ddlregistername.Items.Count == 1)
            {
                pnlHolder.Visible = false;
                //string popupScript = "alert('सदर खातेदार उपलब्ध नाही.')";
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                lblMessagehow.ForeColor = System.Drawing.Color.Red;
                lblMessagehow.Text = "सदर वनपट्टेधारक/सर्व्हे क्रमांक उपलब्ध नाही.";
                lblMessagehow.Visible = true;
            }
            else
            {
                txtNameCriteria.Text = pin;
                txtNameCriteria.Enabled = false;
                pnl_header.Visible = true;
                pnl_Vanpatte_appln.Visible = false;
                pnlHolder.Visible = true;
                btn_show.Enabled = true;
                btnsearch.Enabled = false;
                pnlShowDeal.Visible = true;
            }


            //Response.Redirect("pde_frm_PdeEntries.aspx", false);

        }
    }

    protected void serchbyservey_no_Click(object sender, EventArgs e)
    {
        

        txtNameCriteria.Enabled = true;
        pnl_header.Visible = true;
        pnl_Vanpatte_appln.Visible = false;
        pnlHolder.Visible = true;
        btn_show.Enabled = true;
        btnsearch.Enabled = true;
        pnlShowDeal.Visible = true;
    }
}