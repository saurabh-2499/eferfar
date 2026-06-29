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

public partial class pgChangePassword : System.Web.UI.Page
{
    #region "-----Global Variable----"
    clscommonfunedit objclscommonfunedit;
    clsCommonFunction objclscommonfun;
    clscommonfun objcls;
    clsLoginChecking objForms;
    clsForms obj;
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

        objclscommonfunedit = new clscommonfunedit((clsUser)Session["User"]);
        objclscommonfun = new clsCommonFunction((clsUser)Session["User"]);
        objcls = new clscommonfun((clsUser)Session["User"]);
        objForms = new clsLoginChecking((clsUser)Session["User"]);
        obj = new clsForms((clsUser)Session["User"]);
    }

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ////base.OnPreInit(e);

        //  Page.Theme = Session["theme"].ToString();

        //base.OnPreInit(e);
        if ((string)Session["user_type"] == "C")
        {
            if (this.Page.Master.ToString() != "ASP.circlemaster_master")
                this.Page.MasterPageFile = "~/circlemaster.master";
        }


        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        HttpContext.Current.Response.Cache.SetNoStore();
    }

    #region "--------Page Load-------"

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if ( !objclscommonfun.validateTextBox_IsSpecialChar(ref txtConfNewPassword) || !objclscommonfun.validateTextBox_IsSpecialChar(ref txtExistingPassword)  || !objclscommonfun.validateTextBox_IsSpecialChar(ref txtNewPassword1)  || !objclscommonfun.validateTextBox_IsSpecialChar(ref txtSevarthID))
            {
                string popupScript = "<script language='javascript'>alert('कृपया, योग्य माहिती भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }


            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "";              

                Session["date1"] = System.DateTime.Now;               
                        this.Session["CaptchaImageText"] = SFix.RandomString(5);
                Session["SaltStr"] = SFix.RandomString(15).ToString();
                // ViewState["viewstatecnt"] = 0;

                int pass_cnt = objclscommonfun.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".password_history ", "  current_date-date_time::date ", "user_id='" + Convert.ToString(Session["UserName"]).Trim() + "' ", "");
                {
                    if (pass_cnt > 60 || pass_cnt==0)
                    {
                        lbl_msg.Text = "पासवर्ड पोलिसी प्रमाणे वापरकर्त्यांनी दर ६० ते ९० दिवसांमध्ये पासवर्ड बदलणे अनिवार्य आहे. तरी आपण आपला पासवर्ड त्वरित बदलावा.";
                        lbl_msg.ForeColor = System.Drawing.Color.Red;
                        lbl_msg.Visible = true;   
                    }                  
                  
                }
            }

        

        }
        catch (Exception ex)
        {
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }

    #endregion

    #region "---Button Click Event---"

 
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            if (op.Value != "0")
            {


                if (Convert.ToString(Session["UserName"]).Contains("'") != true && Convert.ToString(Session["UserName"]).Contains("=") != true && Convert.ToString(Session["UserName"]).Contains(" or ") != true && Convert.ToString(Session["UserName"]).Contains(" or ") != true && Convert.ToString(Session["UserName"]).Contains("CREATE") != true && Convert.ToString(Session["UserName"]).Contains("create") != true && Convert.ToString(Session["UserName"]).Contains("DROP") != true && Convert.ToString(Session["UserName"]).Contains("drop") != true && Convert.ToString(Session["UserName"]).Contains("%") != true && Convert.ToString(Session["UserName"]) != "")
                {

                    string black_list_pass = objclscommonfun.funReturnstring("rcis_uni.black_list_passwords", "count(*)", "md5(password_val)='" + txtNewPassword1.Text + "' or password_md5='" + txtNewPassword1.Text + "' ");
                    if (black_list_pass == "0")
                    {
                        DataSet mDataset = default(DataSet);
                        //mDataset = conObj.LoginChecking1(ViewState["Loginid"].ToString());

                        mDataset = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".password_history ", " password ", "user_id='" + Convert.ToString(Session["UserName"]).Trim() + "'", " sr_no desc");

                        if (mDataset != null)
                        {
                            int cnt = mDataset.Tables[0].Rows.Count;
                            if (cnt != 0)
                            {
                                if (cnt > 3)
                                {
                                    cnt = 3;
                                }
                                for (int i = 0; i < cnt; i++)
                                {
                                    if (txtConfNewPassword.Text == Convert.ToString(mDataset.Tables[0].Rows[i]["password"]))
                                    {
                                        lbl_msg.Visible = true;
                                        lbl_msg.Text = "भरलेला पासवर्ड  यापूर्वी वापरला गेला आहे. कृपया, नवीन पासवर्ड  भरा.";
                                        txtExistingPassword.Text = "";
                                        txtNewPassword1.Text = "";
                                        txtConfNewPassword.Text = "";
                                        return;
                                    }

                                }
                            }
                        }

                        

                        mDataset = objclscommonfun.funReturnds("rcis_uni.fpusers1", "*", "servarthid='" + Convert.ToString(Session["UserName"]).Trim() + "' ", "");


                        if (mDataset != null && mDataset.Tables[0].Rows.Count != 0)
                        {
                            string LoginPass = null;
                            string LoginId = null;
                            string MD5pass = null;
                            //bool flag = true;
                            LoginPass = mDataset.Tables[0].Rows[0]["password"].ToString();
                            LoginId = mDataset.Tables[0].Rows[0]["servarthid"].ToString();
                            MD5pass = SFix.md5en(Session["SaltStr"].ToString() + mDataset.Tables[0].Rows[0]["password"].ToString());//objEncrypt.md5en(LoginPass);

                            string oldpassword = txtExistingPassword.Text;
                            if (oldpassword == LoginPass)
                            {
                                //if (LoginId == ViewState["Loginid"].ToString())
                                //{
                                string newpassword = txtNewPassword1.Text;
                                string new_256_password = txtConfNewPassword.Text;
                                //string originalpwd = conObj.funReturnSingleValueString("rcis_uni.tblfaqlogin", "password", "userid ='" + ViewState["Loginid"].ToString() + "' and password='" + txtOldPwd.Text + "' and district_code='" + ViewState["district_code"].ToString() + "'", "");
                                if (newpassword != LoginPass)
                                {
                                    //if (txtSecurityPass.Text != "")
                                    //{
                                    string security_password_role = "";
                                    char[] arr = Guid.NewGuid().ToString().ToCharArray();
                                    char[] arr1 = Guid.NewGuid().ToString().ToCharArray();
                                    int i = 0;
                                    //security_password_role = txtSecurityPass.Text;
                                    security_password_role = newpassword;
                                    foreach (char chr in arr)
                                    {
                                        security_password_role = security_password_role.Replace(chr, arr1[i]);
                                        i++;
                                    }
                                        objclscommonfun.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".password_history", "user_id, password, date_time", "'" + Convert.ToString(Session["UserName"]).Trim() + "',encode('" + new_256_password + "','hex'),now()");

                                   // int flag = objclscommonfunedit.funUpdateValue1SevarthID_LNK("rcis_uni.fpusers1", "password='" + newpassword + "',security_password='" + txtSecurityPass.Text + "',security_password_role='" + obj.EncryptData(security_password_role) + "',update_role=false", "servarthid='" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]).Trim());
                                        int flag = objclscommonfunedit.funUpdateValue1SevarthID_LNK("rcis_uni.fpusers1", "password='" + newpassword + "',security_password='" + txtSecurityPass.Text + "'", "servarthid='" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]).Trim());
                                  
                                    if (flag != 0)
                                    {
                                        lbl_msg.Visible = true;
                                        lbl_msg.Text = "पासवर्ड समाविष्ट झाला आहे";



                                        string popupScript = "<script language='javascript'>alert('पासवर्ड समाविष्ट झाला आहे');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                    

                                        Session.Abandon();
                                        // ********************** Code to expire session id ****************************
                                        if (Request.Cookies["ASP.NET_SessionId"] != null)
                                        {
                                            Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                                            Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
                                        }
                                        if (Request.Cookies[Convert.ToString(Session["newsession_id"])] != null)
                                        {
                                            Response.Cookies[Convert.ToString(Session["newsession_id"])].Value = string.Empty;
                                            Response.Cookies[Convert.ToString(Session["newsession_id"])].Expires = DateTime.Now.AddMonths(-20);
                                        }
                                        //********************** end **************************************************
                                        Session["AuthenticatePageRef"] = -1;
                                        Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));

                                        Response.Redirect("Login.aspx?alt=Y", false);

                                        //Convert.ToString(Session["UserName"]) = "";
                                        txtExistingPassword.Text = "";
                                        txtNewPassword1.Text = "";
                                        txtConfNewPassword.Text = "";
                                    }
                                    else
                                    {
                                        lbl_msg.Visible = true;
                                        lbl_msg.Text = "वापरकर्ता व पासवर्ड बरोबर नाही";
                                        txtExistingPassword.Text = "";
                                        txtNewPassword1.Text = "";
                                        txtConfNewPassword.Text = "";
                                    }
                                    //}
                                    //else
                                    //{
                                    //    lbl_msg.Visible = true;
                                    //    lbl_msg.Text = "कृपया, सिक्युरिटी पासवर्ड भरा.";
                                    //    txtExistingPassword.Text = "";
                                    //    txtNewPassword1.Text = "";
                                    //    txtConfNewPassword.Text = "";
                                    //}
                                }
                                else
                                {
                                    lbl_msg.Visible = true;
                                    lbl_msg.Text = "पासवर्ड दुसरा निवडा.";
                                    txtExistingPassword.Text = "";
                                    txtNewPassword1.Text = "";
                                    txtConfNewPassword.Text = "";
                                }
                                //}
                                //else
                                //{
                                //    lbl_msg.Visible = true;
                                //    lbl_msg.Text = "वापरकर्ता व पासवर्ड बरोबर नाही";
                                //    txtExistingPassword.Text = "";
                                //    txtNewPassword1.Text = "";
                                //    txtConfNewPassword.Text = "";
                                //}
                            }
                            else
                            {
                                lbl_msg.Visible = true;
                                lbl_msg.Text = "पासवर्ड बरोबर नाही";
                                txtExistingPassword.Text = "";
                                txtNewPassword1.Text = "";
                                txtConfNewPassword.Text = "";
                            }
                        }
                    }
                    else
                    {
                        lbl_msg.Visible = true;
                        lbl_msg.Text = "भरलेला पासवर्ड यापूर्वी वापरला गेला आहे. कृपया, नवीन पासवर्ड  भरा.";
                        txtExistingPassword.Text = "";
                        txtNewPassword1.Text = "";
                        txtConfNewPassword.Text = "";
                        return;
                    }
                }
                else
                {
                    lbl_msg.Visible = true;
                    lbl_msg.Text = "कृपया सेवार्थ आय.डी. भरा";
                }
            }
            else
            {
                lbl_msg.Visible = true;
                lbl_msg.Text = "कृपया माहिती बरोबर भरा.";
            }
        }
        catch (Exception ex)
        {
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    } 

    #endregion
       

    #region "--------Get IP-------"

    public string GetIP4Address()
    {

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

   
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //ImageButton ImageButton1 = (ImageButton)Master.FindControl("ImageButton1");
        //ImageButton1.Enabled = true;
        //ImageButton ImageButton2 = (ImageButton)Master.FindControl("ImageButton2");
        //ImageButton2.Enabled = true;
        //LinkButton LinkButton2 = (LinkButton)Master.FindControl("LinkButton2");
        //LinkButton2.Enabled = true;
        //LinkButton LinkButton1 = (LinkButton)Master.FindControl("LinkButton1");
        //LinkButton1.Enabled = true;
        //LinkButton imgbtnPherPhar = (LinkButton)Master.FindControl("imgbtnPherPhar");
        //imgbtnPherPhar.Enabled = true;
        //LinkButton LinkButton3 = (LinkButton)Master.FindControl("LinkButton3");
        //LinkButton3.Enabled = true;
        //LinkButton LinkButton5 = (LinkButton)Master.FindControl("LinkButton5");
        //LinkButton5.Enabled = true;
        //LinkButton LinkButton8 = (LinkButton)Master.FindControl("LinkButton8");
        //LinkButton8.Enabled = true;
        //LinkButton LinkButton6 = (LinkButton)Master.FindControl("LinkButton6");
        //LinkButton6.Enabled = true;
        //LinkButton LinkButton4 = (LinkButton)Master.FindControl("LinkButton4");
        //LinkButton4.Enabled = true;
        //LinkButton lbkbtnfailservey_to_talathi = (LinkButton)Master.FindControl("lbkbtnfailservey_to_talathi");
        //lbkbtnfailservey_to_talathi.Enabled = true;
        //LinkButton LinkButton9 = (LinkButton)Master.FindControl("LinkButton9");
        //LinkButton9.Enabled = true;
        //LinkButton LinkButton7 = (LinkButton)Master.FindControl("LinkButton7");
        //LinkButton7.Enabled = true;
        //LinkButton btnNotice = (LinkButton)Master.FindControl("btnNotice");
        //btnNotice.Enabled = true;
        //LinkButton lnkFAQ = (LinkButton)Master.FindControl("lnkFAQ");
        //lnkFAQ.Enabled = true;
        //LinkButton LinkButton10 = (LinkButton)Master.FindControl("LinkButton10");
        //LinkButton10.Enabled = true;
        //LinkButton btnlogout = (LinkButton)Master.FindControl("btnlogout");
        //btnlogout.Enabled = true;
        Response.Redirect("utility_pgLogout.aspx", false);

    }
}
//Land-Records2013* 