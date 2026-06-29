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
using System.Data.Common;
using System.Web.SessionState;
using System.Net;
using NIC.WebLMISLibrary;
using System.Net.NetworkInformation;
using System.Diagnostics;
using System.Web.Caching;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using System.Collections;

public partial class pgLogin : System.Web.UI.Page
{
    #region "-----Global Variable----"
    clscommonfunedit objclscommonfunedit;
    clsCommonFunction objclscommonfun;
    clscommonfun objcls;
    clsLoginChecking objForms;
    ExceptionHandling excpt = new ExceptionHandling(); string error = "";


    DataSet mDataset = new DataSet();
    string MD5pass = "";
    #endregion



    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        clsUser objUser = new clsUser();
        objclscommonfunedit = new clscommonfunedit(objUser);
        objclscommonfun = new clsCommonFunction(objUser);
        objcls = new clscommonfun(objUser);
        objForms = new clsLoginChecking(objUser);
    }




    #region "--------Page Load-------"

    protected void Page_Load(object sender, EventArgs e)
    {
       // string time = System.DateTime.Now.ToString();
        try
        {
            //string paa1 = SFixLibrary.EncryptData("Admin@123");

            //string paa = SFixLibrary.DecryptString("Yx2I0Mku5CUTXV1FHTr/M3DmDc/8yHcLcGKZ253U23WV6oP/83KWFg==");
            //SFixLibrary.EncryptData("");
            if (!objclscommonfun.validateTextBox_IsSpecialChar(ref txtLoginName) || !objclscommonfun.validateTextBox_IsSpecialChar(ref txtPassword) || !objclscommonfun.validateTextBox_IsSpecialChar(ref CodeNumberTextBox))
            {
                string popupScript = "alert('कृपया, योग्य माहिती भरा.')";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
                return;
            }

            if (!Page.IsPostBack)
            {

                if (Request.QueryString["alt"]=="Y")
                {
                    string popupScript = "alert('आपला पासवर्ड यशस्वीरीत्या बदलला गेला आहे. तरी नवीन पासवर्ड वापरून लॉगिन करा.')";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
                }
                //code for delete certificates for ie 
                //string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\Microsoft\\SystemCertificates\\My\\Certificates";

                //DirectoryInfo dd = new DirectoryInfo(path);
                //foreach (System.IO.FileInfo file in dd.GetFiles())
                //{
                //    file.Delete();
                //}
                txtLoginName.Attributes.Add("autocomplete", "off");
                txtPassword.Attributes.Add("autocomplete", "off");
                CodeNumberTextBox.Attributes.Add("autocomplete", "off");

                txtLoginName.Focus();
                Session["date1"] = System.DateTime.Now;
                Session["DatabaseName"] = "";
                Session["SchemaName"] = "";
                Session["SaltStr"] = SFix.RandomString(15).ToString();
                Session["viewstatecnt"] = 0;
                this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);

                // CodeNumberTextBox.Text = Convert.ToString(Session["CaptchaImageText"]);

            }

            if (this.CodeNumberTextBox.Text != Convert.ToString(this.Session["CaptchaImageText"]))
            {
                this.CodeNumberTextBox.Text = "";
                this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
            }
            lblerror.Text = "";
            this.Form.DefaultButton = cmdLogin.UniqueID;

            lblerror.Text = "";


            IPHostEntry ipHostInfo = Dns.GetHostEntry(Dns.GetHostName()); // `Dns.Resolve()` method is deprecated.

            if (ipHostInfo.AddressList.Length > 0)
            {
                foreach (IPAddress str in ipHostInfo.AddressList)
                {
                    if (str.ToString().Split('.').Length == 4)
                    {

                        lblserver.Text = "    वेब सर्वर : <span class='back_yellow'>" + str.ToString().Split('.')[3] + "</span>";
                        break;
                    }
                    else
                    {
                        lblserver.Text = "    वेब सर्वर : <span class='back_yellow'>" + str.ToString() + "</span>";
                    }

                }
            }

        }
        catch (Exception ex)
        {
            string popupScript = "alert('" + ex.Message + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
        }

        //if (Application["Users"] != null && Convert.ToDateTime(Application["UserCkeckTimeCounter"]).AddMinutes(20) > System.DateTime.Now)
        //{
        //    List<User> users = (List<User>)Application["Users"];

        //    lblserver.Text += "    वापरकर्ते संख्या : <span class='back_yellow'>" + users.Count + "</span>";
        //}


    }

    #endregion

    #region "---Button Click Event---"

    protected void cmdLogin_Click(object sender, EventArgs e)
    {

        try
        {
            if (Convert.ToInt32(Session["viewstatecnt"]) >= 2)
            {
                // number of attempts allowed are 3
                this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                lblerror.Text = "Login failed";
                lblattemptno.Text = "";
                cmdLogin.Enabled = false;
                txtLoginName.Text = "";
                txtPassword.Text = "";
                CodeNumberTextBox.Text = "";
                //CodeNumberTextBox.Text = (string)Session["CaptchaImageText"];
                return;
            }

            if (CodeNumberTextBox.Text == Session["CaptchaImageText"].ToString())
            // if captcha matched 
            {
                if (txtLoginName.Text.Contains("'") != true && txtLoginName.Text.Contains("=") != true && (txtLoginName.Text.ToUpper() == "HFORSJF6901" || (txtLoginName.Text.Contains(" or ") != true && txtLoginName.Text.Contains(" OR ") != true)) && txtLoginName.Text.Contains("CREATE") != true && txtLoginName.Text.Contains("create") != true && txtLoginName.Text.Contains("DROP") != true && txtLoginName.Text.Contains("drop") != true && txtLoginName.Text.Contains("%") != true)
                { //checked for some specific keywords harmful for database like creation or dropping of objections etc - SQL Injections
                    lblerror.Visible = false;

                    //join with fpusers1 and dsc_tokenmaster for featch user details like designation, user marathi name, mobile number, district code, taluka code etc.
                    DataSet dsfpusers1 = objclscommonfun.funReturnds("rcis_uni.fpusers1 as a left join  rcis_uni.dsc_tokenmaster as b on b.sevarth_id=a.servarthid", "distinct servarthid, password, desg, district_code, taluka_code, user_type, marathiname, security_password_role,mobileno", "servarthid='" + txtLoginName.Text.Trim() + "' and user_status='L' and desg<>'' and (md5(token_publickey||'" + Session["SaltStr"].ToString() + "')='" + HiddenField1.Value + "' or desg in ('TAH', 'SDO','DDE','DDC','SC'))", "");
                    // DataSet dsfpusers1 = objclscommonfun.funReturnds("rcis_uni.fpusers1 as a join  rcis_uni.dsc_tokenmaster as b on b.sevarth_id=a.servarthid", "distinct servarthid, password, desg, district_code, taluka_code, user_type, marathiname, security_password_role,mobileno", "servarthid='" + txtLoginName.Text.Trim() + "' ", "");

                    dsfpusers1.CaseSensitive = true;
                    // details of registered user are fetched from database table like dist code, tal code, sevarth id etc
                    DataSet dsfpusers1_1 = new DataSet();

                    if (dsfpusers1 != null && dsfpusers1.Tables[0] != null && dsfpusers1.Tables[0].Rows.Count > 0)
                    { // using this data a new DT is created for usage in application
                        dsfpusers1_1.Tables.Add(new DataTable());
                        dsfpusers1_1.Tables[0].Columns.Add("servarthid");
                        dsfpusers1_1.Tables[0].Columns.Add("password");
                        dsfpusers1_1.Tables[0].Columns.Add("val");
                        dsfpusers1_1.Tables[0].Columns.Add("desg");
                        dsfpusers1_1.Tables[0].Columns.Add("district_code");
                        dsfpusers1_1.Tables[0].Columns.Add("taluka_code");
                        dsfpusers1_1.Tables[0].Columns.Add("user_type");
                        dsfpusers1_1.Tables[0].Columns.Add("marathiname");
                        dsfpusers1_1.Tables[0].Columns.Add("role_val");
                        dsfpusers1_1.Tables[0].Columns.Add("mobileno");

                        foreach (DataRow dr in dsfpusers1.Tables[0].Select("servarthid='" + txtLoginName.Text.Trim() + "'"))
                        {
                            DataRow drow = dsfpusers1_1.Tables[0].NewRow();
                            drow["servarthid"] = dr["servarthid"];
                            drow["password"] = dr["password"];
                            drow["val"] = dr["password"];
                            drow["desg"] = dr["desg"];
                            drow["district_code"] = dr["district_code"];
                            drow["taluka_code"] = dr["taluka_code"];
                            drow["user_type"] = dr["user_type"];
                            drow["marathiname"] = dr["marathiname"];
                            drow["role_val"] = dr["security_password_role"];
                            drow["mobileno"] = dr["mobileno"];

                            dsfpusers1_1.Tables[0].Rows.Add(drow);
                        }
                        Session["DigSigReg"] = "Yes";
                        ViewState["DigSigReg"] = "Yes";

                    }
                    else
                    { // if records not fetched for entered slogin id - pl check login id (sevarth id ) is displayed as follows
                        Session["SaltStr"] = SFix.RandomString(15).ToString();
                        this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                        //txtLoginName.Text = txtLoginName.Text;
                        lblerror.Text = "कृपया, ई-फेरफार प्रणालीचा वापर करण्यापूर्वी आपल्या डीजीटल सिग्नेचरची नोंदणी करा किंवा योग्य डीजीटल सिग्नेचर निवडा.";
                        lblerror.Visible = true;
                        this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                        Session["DigSigReg"] = "";
                        ViewState["DigSigReg"] = "";
                        return;
                    }
                    if (dsfpusers1_1 != null && dsfpusers1_1.Tables.Count > 0 && dsfpusers1_1.Tables[0].Rows.Count > 0)
                    { // user is registered one, Password is converted to sha 1 and salt is added, this new string and the one which was assigned
                        // to hiden filed are matched, if found matched, then the data is checked for exstece in master data which is cached like district details + district code
                        // if cache is null, data is fetcehd from table and cached for future use.
                        string salt = Session["SaltStr"].ToString();
                        MD5pass = SFix.md5en(Session["SaltStr"].ToString() + SFix.ComputeSha256Hash(dsfpusers1_1.Tables[0].Rows[0]["password"].ToString()));
                        if (hfhp.Value == MD5pass)
                        {
                            //Session["UserName"] = txtLoginName.Text.Trim();

                            if (Cache["district_details" + Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["district_code"]).Trim()] == null)
                            {

                                string district_details = objclscommonfun.funReturnSingleValueLink("", "rcis_uni.m_district_census", "district_code||'#'||district_name||'#'||db_name||'#'||ip||'#'||webip", "district_code='" + Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["district_code"]).Trim() + "'", "");

                                Cache.Add("district_details" + Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["district_code"]).Trim(), district_details, null, DateTime.Now.AddDays(1), Cache.NoSlidingExpiration, CacheItemPriority.High, null);

                            } // end of above comments till this line
                            string dbDetails = Convert.ToString(Cache["district_details" + Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["district_code"]).Trim()]);
                            // district details are stored here in concatenated format
                            // 2 variables are defined in configuration IP CHECK and APPNAME for the purpose of usage of multiple server scenario
                            // for one user logging in to a server not defined for his district then the user is transferred to that server allowed for him
                            // if IPCHECK is true,  if false, user can work on current web server. APPNAME is used when user is transfreed to other server if IPCHECK if true
                            // then one must know which application he is redirected to
                            string str = System.Configuration.ConfigurationManager.AppSettings["ipcheck"];
                            string appname = System.Configuration.ConfigurationManager.AppSettings["appname"];


                            if (Convert.ToBoolean(str) == false || dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() != "DBA")
                            { // if IPCHECK is false, DSC will be checked for all users, else if ipcheck is true then DSC will be checked except for DBA
                                //if (Cache["tockens" + Convert.ToString(dbDetails.Split('#')[0])] == null)
                                //{
                                //  //  DSC details stored in cache  are tockens + dist-code stores all dsc details for a district for memory optimization
                                //    // for storing district wise users on district based web servers in cache for upto 3 hours. New registrations will have to wait
                                //    //for cache to expire in 3 hours (max)
                                //    DataSet data = new DataSet();
                                //    DataBaseHandler dbHandler1 = new DataBaseHandler("Linkage Connection String1");
                                //    string CommandText4 = "select sevarth_id, token_publickey from rcis_uni.dsc_tokenmaster as a join rcis_uni.fpusers1 as b on a.sevarth_id=b.servarthid where b.district_code='" + Convert.ToString(dbDetails.Split('#')[0]) + "'";
                                //    // string CommandText4 = "select sevarth_id, token_publickey from rcis_uni.dsc_tokenmaster  where  sevarth_id = '" + txtLoginName.Text + "'";

                                //    System.Data.Common.DbCommand dataC = dbHandler1.SetCommandText(CommandText4, CommandType.Text);
                                //    data = dbHandler1.FillDataset(dataC);
                                //    Cache.Add("tockens" + Convert.ToString(dbDetails.Split('#')[0]), data, null, DateTime.Now.AddHours(3), Cache.NoSlidingExpiration, CacheItemPriority.High, null);

                                //}
                                //if (dsfpusers1_1 == null || dsfpusers1_1.Tables[0].Rows.Count == 0)
                                //{// are the details eneterd are available in cache (i.e from database too) , if not DSC has to be registered

                                //    if (!Convert.ToString(dbDetails.Split('#')[2]).EndsWith("_tr"))
                                //    {
                                //        lblerror.Text = "कृपया, ई-फेरफार प्रणालीचा वापर करण्यापूर्वी आपल्या डीजीटल सिग्नेचरची नोंदणी करा.";
                                //        lblerror.Visible = true;
                                //        txtLoginName.Text = "";
                                //        txtPassword.Text = "";
                                //        CodeNumberTextBox.Text = "";
                                //        this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                                //        return;
                                //    }
                                //    else
                                //    { 
                                //        Session["DigSigReg"] = "";
                                //        ViewState["DigSigReg"] = "";
                                //    }
                                //}
                                //else
                                //{
                                //    //ClientScript.RegisterStartupScript(typeof(Page), "Test", "<script type='text/javascript'>RegisterTK()");
                                //    // below variables are set to kepp consistency of session values if dsc is registered for the current user
                                //    Session["DigSigReg"] = "Yes";
                                //    ViewState["DigSigReg"] = "Yes";
                                //}
                            }

                            //}


                            if (dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() == "T")
                                ViewState["UserType"] = "T";
                            else if (dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() == "DBA")
                                ViewState["UserType"] = "DBA";
                            else if (dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() == "MCI")
                                ViewState["UserType"] = "MCI";
                            else if (dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() == "C")
                                ViewState["UserType"] = "C";
                            else if (dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() == "SDO")
                                ViewState["UserType"] = "SDO";
                            else if (dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() == "TAH")
                                ViewState["UserType"] = "TAH";
                            else if (dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() == "SC")
                                ViewState["UserType"] = "SC";
                            else if (dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() == "DDC")
                                ViewState["UserType"] = "DDC";
                            else if (dsfpusers1_1.Tables[0].Rows[0]["desg"].ToString().Trim() == "DDE")
                                ViewState["UserType"] = "DDE";
                            else
                                Response.Redirect("Logout.aspx", false);

                            if (dbDetails != "" && ViewState["UserType"] != "SC" && ViewState["UserType"] != "DDC")
                            {
                                Session["DatabaseName"] = Convert.ToString(dbDetails.Split('#')[2]);
                                ViewState["DistrictName"] = Convert.ToString(dbDetails.Split('#')[1]);
                                ViewState["DistCode"] = Convert.ToString(dbDetails.Split('#')[0]);
                                ViewState["ip"] = Convert.ToString(dbDetails.Split('#')[3]);
                                ViewState["webip"] = Convert.ToString(dbDetails.Split('#')[4]);

                                string schDetails = "";
                                // tahsil schema details are cached
                                clsUser objUser = new clsUser();
                                objUser.databaseType = "";
                                objUser.userName = Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["servarthid"]).Trim();
                                objUser.userType = Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["user_type"]).Trim();
                                objUser.district_code = Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["district_code"]).Trim();
                                if (Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["role_val"]).Trim() != "")
                                {
                                    objUser.val = Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["role_val"]).Trim();
                                }
                                else
                                {

                                    objUser.val = "";
                                }

                                //to support policy
                                //if (Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["role_val"]).Trim() == "")
                                //{
                                //    string schroleDetails = "";
                                //    if (Cache["tahsil_role" + Convert.ToString(dbDetails.Split('#')[0]) + Convert.ToString(Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["taluka_code"]))] == null)
                                //    {
                                //        schroleDetails = objclscommonfun.funReturnSingleValue("rcis_uni.m_taluka_census_role", "role_name||'#'||role_password", "district_code='" + Convert.ToString(dbDetails.Split('#')[0]) + "' and taluka_code='" + Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["taluka_code"]).Trim() + "'", "");
                                //        Cache.Add("tahsil_role" + Convert.ToString(dbDetails.Split('#')[0]) + Convert.ToString(Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["taluka_code"])), schroleDetails, null, DateTime.Now.AddHours(3), Cache.NoSlidingExpiration, CacheItemPriority.High, null);
                                //    }
                                //    else
                                //    {
                                //        schroleDetails = Convert.ToString(Cache["tahsil_role" + Convert.ToString(dbDetails.Split('#')[0]) + Convert.ToString(Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["taluka_code"]))]);
                                //    }

                                //    if (schroleDetails != "")
                                //    {
                                //        ((clsUser)Session["User"]).userName = schroleDetails.Split('#')[0];
                                //        ((clsUser)Session["User"]).val = schroleDetails.Split('#')[1];
                                //    }
                                //}
                                ViewState["User"] = objUser;
                                objclscommonfun = new clsCommonFunction(objUser);
                                //if (Cache["tahsil" +Convert.ToString(dbDetails.Split('#')[0])+ Convert.ToString(Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["taluka_code"]))] == null)
                                //{

                                schDetails = objclscommonfun.funReturnSingleValue(Convert.ToString(ViewState["DistCode"]), "rcis_uni.m_taluka_census", "taluka_code||'#'||taluka_name||'#'||sch_name", "district_code='" + Convert.ToString(dbDetails.Split('#')[0]) + "' and taluka_code='" + Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["taluka_code"]).Trim() + "'", "");
                                //    Cache.Add("tahsil" + Convert.ToString(dbDetails.Split('#')[0])+ Convert.ToString(Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["taluka_code"])), schDetails, null, DateTime.Now.AddHours(3), Cache.NoSlidingExpiration, CacheItemPriority.High, null);

                                //}
                                //else
                                //{
                                //    schDetails = Convert.ToString(Cache["tahsil" + Convert.ToString(dbDetails.Split('#')[0])+ Convert.ToString(Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["taluka_code"]))]);
                                //}



                                if (schDetails != "" && schDetails.Split('#').Length == 3)
                                {
                                    Session["SchemaName"] = Convert.ToString(schDetails.Split('#')[2]);
                                    ViewState["TalukaCode"] = Convert.ToString(schDetails.Split('#')[0]);
                                    ViewState["TalukaName"] = Convert.ToString(schDetails.Split('#')[1]);
                                }
                                else if (ViewState["UserType"] != "DDE")
                                {
                                    lblerror.Text = "Data missing in Tehsil Master table";
                                    txtLoginName.Text = "";
                                    txtPassword.Text = "";
                                    CodeNumberTextBox.Text = "";
                                    this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                                    return;
                                }


                                //mac id checking

                                //DataSet data_mac = new DataSet();
                                //DataBaseHandler dbHandler1 = new DataBaseHandler("Linkage Connection String1");
                                //string CommandText4 = "select * from rcis_uni.mac_master  where (sevarth_id='" + Convert.ToString(dsfpusers1_1.Tables[0].Rows[0]["servarthid"]).Trim() + "' or sevarth_id like '%" + Convert.ToString(ViewState["TalukaName"]) + "%') and mac_id='"+hdmac.Value+"'";
                                //// string CommandText4 = "select sevarth_id, token_publickey from rcis_uni.dsc_tokenmaster  where  sevarth_id = '" + txtLoginName.Text + "'";

                                //System.Data.Common.DbCommand dataC = dbHandler1.SetCommandText(CommandText4, CommandType.Text);
                                //data_mac = dbHandler1.FillDataset(dataC);
                                //if (data_mac == null || data_mac.Tables.Count == 0 || data_mac.Tables[0].Rows.Count == 0)
                                //{
                                //    lblerror.Text = "सदर संगणकाची नोंद ई-फेरफार आज्ञावली वापरासाठी झालेली नाही.";
                                //    lblerror.Visible = true;
                                //    txtLoginName.Text = "";
                                //    txtPassword.Text = "";
                                //    CodeNumberTextBox.Text = "";
                                //    return;
                                //}
                            }
                            else if (ViewState["UserType"] != "SC" && ViewState["UserType"] != "DDC")
                            {
                                lblerror.Text = "Data missing in Master table";
                                lblerror.Visible = true;
                                lblerror.ForeColor = System.Drawing.Color.Red;
                                txtLoginName.Text = "";
                                txtPassword.Text = "";
                                CodeNumberTextBox.Text = "";
                                this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                                return;
                            }
                            //******************** Code to generate new session-id****************
                            SessionIDManager Manager = new SessionIDManager();
                            string NewID = Manager.CreateSessionID(Context);
                            string OldID = Context.Session.SessionID;

                            bool redirected = false;
                            bool IsAdded = false;
                            string Type = (string)ViewState["UserType"];
                            Session.Abandon();
                            //string datetime = System.DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss");
                            Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
                            Manager.SaveSessionID(Context, NewID, out redirected, out IsAdded);
                            // for security new session is created and further all session is abondended
                            // new session id stored in cookie (in user broweser - new session id)
                            // login_insert function uses login name, dist code & name, tal code & name, user type, name,
                            // salt - data is inserted to login_table
                            if (Convert.ToString(ViewState["UserType"]) == "SC" || Convert.ToString(ViewState["UserType"]) == "DDC")
                            {
                                objForms.LoginInsert(Convert.ToString(ViewState["DistCode"]), Convert.ToString(Session["SchemaName"]), NewID, GetIP4Address(), "", txtLoginName.Text, Convert.ToString(ViewState["DistrictName"]), Convert.ToString(ViewState["TalukaName"]), Convert.ToString(ViewState["DistCode"]), Convert.ToString(ViewState["TalukaCode"]), (string)ViewState["UserType"] + "#" + dsfpusers1_1.Tables[0].Rows[0]["marathiname"].ToString().Trim() + "#" + dsfpusers1_1.Tables[0].Rows[0]["mobileno"].ToString().Trim(), salt, hfSpeed.Value, "", "");
                            }
                            else
                            {
                                objForms.LoginInsert(Convert.ToString(ViewState["DistCode"]), Convert.ToString(Session["SchemaName"]), NewID, GetIP4Address(), "", txtLoginName.Text, Convert.ToString(ViewState["DistrictName"]), Convert.ToString(ViewState["TalukaName"]), Convert.ToString(ViewState["DistCode"]), Convert.ToString(ViewState["TalukaCode"]), (string)ViewState["UserType"] + "#" + dsfpusers1_1.Tables[0].Rows[0]["marathiname"].ToString().Trim() + "#" + dsfpusers1_1.Tables[0].Rows[0]["mobileno"].ToString().Trim(), salt, hfSpeed.Value, ((clsUser)ViewState["User"]).val, ((clsUser)ViewState["User"]).userName);
                            }
                            // new session id created - against this new data is fetched from database
                            string guid = Guid.NewGuid().ToString();
                            Session["token"] = guid; // created for storing in session toekn after creation o new session, cookie name is new session id
                            //cookie id is created dynamically every time on each request by adding the guid for security to get different cokkie names
                            // each time a rquest is made so that any one can not track based on cokkie name - this is for security as seen below
                            Response.Cookies.Add(new HttpCookie(Convert.ToString(Session["newsession_id"]), guid));
                            //******************** Code end **************************************

                            txtPassword.Text = "";
                            CodeNumberTextBox.Text = "";


                            if (Convert.ToString(ViewState["UserType"]) == "SC" || Convert.ToString(ViewState["UserType"]) == "DDC" || Convert.ToString(ViewState["UserType"]) == "DDE" || (Convert.ToString(Session["DatabaseName"]) != "" && Convert.ToString(Session["SchemaName"]) != ""))
                            {
                                try
                                {
                                    string userName = txtLoginName.Text;
                                    txtLoginName.Text = "";

                                    if (Convert.ToBoolean(str))
                                    {
                                        if (Convert.ToString(HiddenField1.Value) != "") // hiddenfield1 value is public key
                                        // names are assigned so that one should not guess what it contains
                                        {
                                            Response.Cookies[userName + "PKCookies"].Value = Convert.ToString(HiddenField1.Value); // public key is stored in cookie
                                            // redirects to correct web server if user tries to access non designated web serever
                                            // with parametere new id which is new session id as seen below - NEWID parameter
                                            Response.Redirect("https://" + Convert.ToString(ViewState["webip"]) + "/" + appname + "/pgRedirectpagenew.aspx?page=" + NewID, false);

                                        }
                                        else // if no values already assigned to public key (public key is not stored)
                                        {
                                            if (Convert.ToString(ViewState["UserType"]) == "TAH" || Convert.ToString(ViewState["UserType"]) == "SDO" || Convert.ToString(ViewState["UserType"]) == "DDE" || Convert.ToString(ViewState["UserType"]) == "DDC" || Convert.ToString(ViewState["UserType"]) == "SC" || Convert.ToString(ViewState["UserType"]) == "DBA" || Convert.ToString(Session["DatabaseName"]).EndsWith("_tr"))
                                            {
                                                Response.Cookies[userName + "PKCookies"].Value = ""; // cookie is made blank and redirected to below site

                                                Response.Redirect("https://" + Convert.ToString(ViewState["webip"]) + "/" + appname + "/pgRedirectpagenew.aspx?page=" + NewID, false);
                                            }
                                            else // user is not DBA - DSC not matched, or not fetched then below alert is given to select correct DSC
                                            {

                                                // Response.Redirect("pgLogin.aspx", false);
                                                string popupScript = "alert('Please, select correct digital signature')";
                                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
                                                Session["SaltStr"] = SFix.RandomString(15).ToString();
                                                this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                                            }
                                        }
                                    }
                                    else // IPCHECK=false - redirects to pgredirectnew and public key stored in PKCookies
                                    {
                                        if (Convert.ToString(ViewState["UserType"]) == "TAH" || Convert.ToString(ViewState["UserType"]) == "SDO" || Convert.ToString(ViewState["UserType"]) == "DDE" || Convert.ToString(ViewState["UserType"]) == "DDC" || Convert.ToString(ViewState["UserType"]) == "SC" || Convert.ToString(HiddenField1.Value) != "" || Convert.ToString(Session["DatabaseName"]).EndsWith("_tr"))
                                        {
                                            Response.Cookies[userName + "PKCookies"].Value = Convert.ToString(HiddenField1.Value);
                                            Response.Redirect("pgRedirectpagenew.aspx", false);

                                        }
                                        else // public key not found - i.e. DSC not matched, or not fetched then below alert is given to select correct DSC
                                        {

                                            // Response.Redirect("pgLogin.aspx", false);
                                            string popupScript = "alert('Please, select correct digital signature')";
                                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
                                            Session["SaltStr"] = SFix.RandomString(15).ToString();
                                            this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                                        }
                                    }

                                }
                                catch (Exception ex)
                                {
                                    throw;
                                    this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                                    string popupScript = "alert('" + ex.Message + "')";
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
                                    
                                }

                            }


                        }
                        else
                        {
                            Session["SaltStr"] = SFix.RandomString(15).ToString();
                            this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                            //txtLoginName.Text = txtLoginName.Text;
                            lblerror.Text = "कृपया सेवार्थ आय.डी. किंवा पासवर्ड तपासून पहा.";
                            lblerror.Visible = true;
                            Session["viewstatecnt"] = Convert.ToInt16(Session["viewstatecnt"]) + 1;
                            if (Convert.ToInt16(Session["viewstatecnt"]) == 1)
                                lblattemptno.Text = "Last 2 attempts";
                            else if (Convert.ToInt16(Session["viewstatecnt"]) == 2)
                                lblattemptno.Text = "Last 1 attempt";
                            txtLoginName.Text = txtLoginName.Text;
                            CodeNumberTextBox.Text = "";
                            txtLoginName.Text = "";
                            txtPassword.Text = "";
                            CodeNumberTextBox.Text = "";
                        }
                    }
                    else
                    {
                        Session["SaltStr"] = SFix.RandomString(15).ToString();
                        this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                        //txtLoginName.Text = txtLoginName.Text;
                        lblerror.Text = "कृपया सेवार्थ आय.डी. किंवा पासवर्ड तपासून पहा.";
                        lblerror.Visible = true;
                        Session["viewstatecnt"] = Convert.ToInt16(Session["viewstatecnt"]) + 1;
                        if (Convert.ToInt16(Session["viewstatecnt"]) == 1)
                            lblattemptno.Text = "Last 2 attempts";
                        else if (Convert.ToInt16(Session["viewstatecnt"]) == 2)
                            lblattemptno.Text = "Last 1 attempt";
                        txtLoginName.Text = txtLoginName.Text;
                        CodeNumberTextBox.Text = "";
                        txtLoginName.Text = "";
                        txtPassword.Text = "";
                        CodeNumberTextBox.Text = "";
                    }
                }
                else
                {
                    Session["SaltStr"] = SFix.RandomString(15).ToString();
                    this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                    //txtLoginName.Text = txtLoginName.Text;
                    lblerror.Text = "कृपया सदर जागेमध्ये  ही विशिष्ट  चिन्हे(',=,or,%...इ. ) भरू नका.";
                    lblerror.Visible = true;
                    Session["viewstatecnt"] = Convert.ToInt16(Session["viewstatecnt"]) + 1;
                    if (Convert.ToInt16(Session["viewstatecnt"]) == 1)
                        lblattemptno.Text = "Last 2 attempts";
                    else if (Convert.ToInt16(Session["viewstatecnt"]) == 2)
                        lblattemptno.Text = "Last 1 attempt";
                    txtLoginName.Text = txtLoginName.Text;
                    txtLoginName.Text = "";
                    txtPassword.Text = "";
                    CodeNumberTextBox.Text = "";
                }
            }
            else
            {
                Session["SaltStr"] = SFix.RandomString(15).ToString();
                this.Session["CaptchaImageText"] = SFix.RandomString4Chars(3);
                //txtLoginName.Text = txtLoginName.Text;
                // Clear the input and create a new random code.
                Session["viewstatecnt"] = Convert.ToInt16(Session["viewstatecnt"]) + 1;
                if (Convert.ToInt16(Session["viewstatecnt"]) == 1)
                    lblattemptno.Text = "Last 2 attempts";
                else if (Convert.ToInt16(Session["viewstatecnt"]) == 2)
                    lblattemptno.Text = "Last 1 attempt";
                txtLoginName.Text = txtLoginName.Text;
                this.CodeNumberTextBox.Text = "";
                txtLoginName.Text = "";
                txtPassword.Text = "";
                CodeNumberTextBox.Text = "";
            }

        }
        catch (Exception ex)
        {
            throw;
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, txtLoginName.Text, System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, txtLoginName.Text, System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + ex.StackTrace + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
            txtLoginName.Text = "";
            txtPassword.Text = "";
            CodeNumberTextBox.Text = "";
           
        }
    }



    #endregion

    #region [--- Dropdown ---]

    protected void ddldistrict_SelectedIndexChanged(object sender, EventArgs e)
    { // This code is not in user today - earlier for selection of district tahsil etc
        try
        {
            if (ddldistrict.SelectedIndex != -1 && ddldistrict.SelectedItem.Text != "--निवडा--")
            {
                ddltaluka.Items.Clear();
                Session["DatabaseName"] = objclscommonfun.funReturnSingleValueLink("", "rcis_uni.m_district_census", "db_name", "district_name='" + ddldistrict.SelectedItem.Text + "'", "");
                objclscommonfun.funSetDropDownList((string)Session["DatabaseName"], ref ddltaluka, "rcis_uni.m_taluka_census", "taluka_code,taluka_name", "", "");
                ViewState["DistrictName"] = ddldistrict.SelectedItem.Text.ToString();
                // ViewState["DistCode"] = ddldistrict.SelectedValue.ToString();
            }
            else
            {
                lblerror.Text = "Select District from dropdown";
            }
        }
        catch (Exception ex)
        {
            //if (Session["UserName"] != null)
            //     error = excpt.Setex(ex, Page.Request.FilePath, txtLoginName.Text, System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //else
            //     error = excpt.Setex(ex, Page.Request.FilePath, txtLoginName.Text, System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + ex.Message + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
        }
    }

    protected void ddltaluka_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddltaluka.SelectedIndex != -1 && ddltaluka.SelectedItem.Text != "--निवडा--")
            {
                Session["SchemaName"] = objclscommonfun.funReturnSingleValue((string)Session["DatabaseName"], "rcis_uni.m_taluka_census", "sch_name", "taluka_code='" + ddltaluka.SelectedValue.ToString() + "'", "");
                Session["DatabaseName"] = (string)Session["DatabaseName"];
                Session["SchemaName"] = (string)Session["SchemaName"];
                ViewState["TalukaCode"] = ddltaluka.SelectedValue.ToString();
                ViewState["TalukaName"] = ddltaluka.SelectedItem.Text.ToString();
            }
            else
            {
                lblerror.Text = "Select District from dropdown";
            }
        }
        catch (Exception ex)
        {
            //if (Session["UserName"] != null)
            //     error = excpt.Setex(ex, Page.Request.FilePath, txtLoginName.Text, System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //else
            //     error = excpt.Setex(ex, Page.Request.FilePath, txtLoginName.Text, System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "alert('" + ex.Message + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", popupScript, true);
        }
    }

    #endregion

    #region "--------Get IP-------"

    public string GetIP4Address()
    {
        // tries to get client IP - but in SDC since VPN exists we get only firewwall IP
        string IP4Address = String.Empty;

        foreach (IPAddress IPA in Dns.GetHostAddresses(Request.ServerVariables["REMOTE_ADDR"].ToString()))
        {
            if (IPA.AddressFamily.ToString() == "InterNetwork")
            {
                IP4Address = IPA.ToString();
                break;
            }
        }

        if (IP4Address != String.Empty)
        {
            return IP4Address;
        }

        foreach (IPAddress IPA in Dns.GetHostAddresses(Dns.GetHostName()))
        {
            if (IPA.AddressFamily.ToString() == "InterNetwork")
            {
                IP4Address = IPA.ToString();
                break;
            }
        }

        return IP4Address;
    }
    #endregion


    protected void btnParichay_Click(object sender, EventArgs e)
    {
        Response.Redirect("https://parichay.staging.nic.in");
    }
}
//Land-Records2013*