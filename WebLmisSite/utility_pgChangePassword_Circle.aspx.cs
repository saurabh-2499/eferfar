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

public partial class pgChangePassword_Circle : System.Web.UI.Page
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

    #region "--------Page Load-------"

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if ( !objclscommonfun.validateTextBox_IsSpecialChar( ref txtConfNewPassword) || !objclscommonfun.validateTextBox_IsSpecialChar( ref txtExistingPassword) || !objclscommonfun.validateTextBox_IsSpecialChar( ref txtNewPassword1) ||  !objclscommonfun.validateTextBox_IsSpecialChar( ref txtSevarthID))
            {
                string popupScript = "<script language='javascript'>alert('कृपया, योग्य माहिती भरा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }


            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath+"page_heading"] = "";

                Session["date1"] = System.DateTime.Now;
                if (Session["DataBaseName"] != null)
                   
                if (Session["SchemaName"] != null)
                    
                this.Session["CaptchaImageText"] = SFix.RandomString(5);
               Session["SaltStr"] = SFix.RandomString(15).ToString();
             
            }
         
        }
        catch (Exception ex)
        {
            if (Session["UserName"] != null)
                  error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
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

                    //string cnt_pass = objclscommonfun.funReturnstring("rcis_uni.fpusers1", "count(*)", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and  password='" + txtNewPassword1.Text.Trim() + "' ");
                    //if (Convert.ToInt16(cnt_pass) > 0)
                    //{
                    //    lbl_msg.Visible = true;
                    //    lbl_msg.Text = "सदर पासवर्ड यापुर्वी वापरला गेला आहे.";
                    //    txtExistingPassword.Text = "";
                    //    txtNewPassword1.Text = "";
                    //    txtConfNewPassword.Text = "";
                    //    return;
                    //}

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
                            //string originalpwd = conObj.funReturnSingleValueString("rcis_uni.tblfaqlogin", "password", "userid ='" + ViewState["Loginid"].ToString() + "' and password='" + txtOldPwd.Text + "' and district_code='" + ViewState["district_code"].ToString() + "'", "");
                            if (newpassword != LoginPass)
                            {
                                if (txtSecurityPass.Text != "")
                                {
                                    string security_password_role = "";
                                    char[] arr = Guid.NewGuid().ToString().ToCharArray();
                                    char[] arr1 = Guid.NewGuid().ToString().ToCharArray();
                                    int i = 0;
                                    security_password_role = txtSecurityPass.Text;
                                    foreach (char chr in arr)
                                    {
                                        security_password_role = security_password_role.Replace(chr, arr1[i]);
                                        i++;
                                    }
                                    objclscommonfun.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".password_history", "user_id, password, date_time", "'" + Convert.ToString(Session["UserName"]).Trim() + "','" + newpassword + "',now()");

                                    int flag = objclscommonfunedit.funUpdateValue1SevarthID_LNK("rcis_uni.fpusers1", "password='" + newpassword + "',security_password='" + txtSecurityPass.Text + "',security_password_role='" + obj.EncryptData(security_password_role) + "',update_role=false", "servarthid='" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]).Trim());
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

                                        

                                     
                                    }
                                    else
                                    {
                                        lbl_msg.Visible = true;
                                        lbl_msg.Text = "वापरकर्ता व पासवर्ड बरोबर नाही";
                                        txtExistingPassword.Text = "";
                                        txtNewPassword1.Text = "";
                                        txtConfNewPassword.Text = "";
                                    }
                                }
                                else
                                {
                                    lbl_msg.Visible = true;
                                    lbl_msg.Text = "कृपया, सिक्युरिटी पासवर्ड भरा.";
                                    txtExistingPassword.Text = "";
                                    txtNewPassword1.Text = "";
                                    txtConfNewPassword.Text = "";
                                }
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
                            lbl_msg.Text = "जुना पासवर्ड बरोबर नाही";
                            txtExistingPassword.Text = "";
                            txtNewPassword1.Text = "";
                            txtConfNewPassword.Text = "";
                        }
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

    //protected void btnsave_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if(op.Value!="0")
    //        {
    //        if (Convert.ToString(Session["UserName"]).Contains("'") != true && Convert.ToString(Session["UserName"]).Contains("=") != true && Convert.ToString(Session["UserName"]).Contains(" or ") != true && Convert.ToString(Session["UserName"]).Contains(" or ") != true && Convert.ToString(Session["UserName"]).Contains("CREATE") != true && Convert.ToString(Session["UserName"]).Contains("create") != true && Convert.ToString(Session["UserName"]).Contains("DROP") != true && Convert.ToString(Session["UserName"]).Contains("drop") != true && Convert.ToString(Session["UserName"]).Contains("%") != true && Convert.ToString(Session["UserName"]) != "")
    //        {
    //            DataSet mDataset = default(DataSet);
    //            //mDataset = conObj.LoginChecking1(ViewState["Loginid"].ToString());

    //            mDataset = objclscommonfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".password_history ", " password ", "user_id='" + Convert.ToString(Session["UserName"]).Trim() + "'", " sr_no desc");

    //            if (mDataset != null)
    //            {
    //                int cnt = mDataset.Tables[0].Rows.Count;
    //                if (cnt != 0)
    //                {
    //                    if (cnt > 3)
    //                    {
    //                        cnt = 3;
    //                    }
    //                    for (int i = 0; i < cnt; i++)
    //                    {
    //                        if (txtConfNewPassword.Text == Convert.ToString(mDataset.Tables[0].Rows[i]["password"]))
    //                        {
    //                            lbl_msg.Visible = true;
    //                            lbl_msg.Text = "भरलेला पासवर्ड  यापूर्वी वापरला गेला आहे. कृपया, नवीन पासवर्ड  भरा.";
    //                            txtExistingPassword.Text = "";
    //                            txtNewPassword1.Text = "";
    //                            txtConfNewPassword.Text = "";
    //                            return;
    //                        }

    //                    }
    //                }
    //            }

    //            mDataset = objclscommonfun.funReturnds("rcis_uni.fpusers1", "*", "servarthid='" + Convert.ToString(Session["UserName"]).Trim() + "' ", "");
               
                
    //            if (mDataset != null && mDataset.Tables[0].Rows.Count != 0)
    //            {
    //                string LoginPass = null;
    //                string LoginId = null;
    //                string MD5pass = null;
    //                //bool flag = true;
    //                LoginPass = mDataset.Tables[0].Rows[0]["password"].ToString();
    //                LoginId = mDataset.Tables[0].Rows[0]["servarthid"].ToString();
    //                MD5pass = SFix.md5en(Session["SaltStr"].ToString() + mDataset.Tables[0].Rows[0]["password"].ToString());//objEncrypt.md5en(LoginPass);

    //                string oldpassword = txtExistingPassword.Text;
    //                if (oldpassword == LoginPass)
    //                {
    //                    //if (LoginId == ViewState["Loginid"].ToString())
    //                    //{
    //                        string newpassword = txtNewPassword1.Text;
    //                        //string originalpwd = conObj.funReturnSingleValueString("rcis_uni.tblfaqlogin", "password", "userid ='" + ViewState["Loginid"].ToString() + "' and password='" + txtOldPwd.Text + "' and district_code='" + ViewState["district_code"].ToString() + "'", "");
    //                        if (newpassword != LoginPass)
    //                        {
    //                            int flag = objclscommonfunedit.funUpdateValue1SevarthID_LNK("rcis_uni.fpusers1", "password='" + newpassword + "'", "servarthid='" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]).Trim());
    //                            if (flag != 0)
    //                            {
    //                                lbl_msg.Visible = true;
    //                                lbl_msg.Text = "पासवर्ड समाविष्ट झाला आहे";

                                    

    //                                string popupScript = "<script language='javascript'>alert('पासवर्ड समाविष्ट झाला आहे');</script>";
    //                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

    //                                objclscommonfun.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".password_history", "user_id, password, date_time", "'" + Convert.ToString(Session["UserName"]).Trim() + "','" + newpassword + "',now()");
                            

    //                                Session.Abandon();
    //                                // ********************** Code to expire session id ****************************
    //                                if (Request.Cookies["ASP.NET_SessionId"] != null)
    //                                {
    //                                    Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
    //                                    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
    //                                }
    //                                if (Request.Cookies[Convert.ToString(Session["newsession_id"])] != null)
    //                                {
    //                                    Response.Cookies[Convert.ToString(Session["newsession_id"])].Value = string.Empty;
    //                                    Response.Cookies[Convert.ToString(Session["newsession_id"])].Expires = DateTime.Now.AddMonths(-20);
    //                                }
    //                                //********************** end **************************************************
    //                                Session["AuthenticatePageRef"] = -1;
    //                                Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));

    //                                Response.Redirect("pgLogin.aspx", false);

    //                                //Convert.ToString(Session["UserName"]) = "";
    //                                txtExistingPassword.Text = "";
    //                                txtNewPassword1.Text = "";
    //                                txtConfNewPassword.Text = "";
    //                            }
    //                            else
    //                            {
    //                                lbl_msg.Visible = true;
    //                                lbl_msg.Text = "वापरकर्ता व पासवर्ड बरोबर नाही";
    //                                txtExistingPassword.Text = "";
    //                                txtNewPassword1.Text = "";
    //                                txtConfNewPassword.Text = "";
    //                            }
    //                        }
    //                        else
    //                        {
    //                            lbl_msg.Visible = true;
    //                            lbl_msg.Text = "पासवर्ड दुसरा निवडा.";
    //                            txtExistingPassword.Text = "";
    //                            txtNewPassword1.Text = "";
    //                            txtConfNewPassword.Text = "";
    //                        }
    //                    //}
    //                    //else
    //                    //{
    //                    //    lbl_msg.Visible = true;
    //                    //    lbl_msg.Text = "वापरकर्ता व पासवर्ड बरोबर नाही";
    //                    //    txtExistingPassword.Text = "";
    //                    //    txtNewPassword1.Text = "";
    //                    //    txtConfNewPassword.Text = "";
    //                    //}
    //                }
    //                else
    //                {
    //                    lbl_msg.Visible = true;
    //                    lbl_msg.Text = "जुना पासवर्ड बरोबर नाही";
    //                    txtExistingPassword.Text = "";
    //                    txtNewPassword1.Text = "";
    //                    txtConfNewPassword.Text = "";
    //                }
    //            }
    //        }
    //        else
    //        {
    //            lbl_msg.Visible = true;
    //            lbl_msg.Text = "कृपया सेवार्थ आय.डी. भरा";
    //        }

    //    }
    //    else
    //    {
    //        lbl_msg.Visible = true;
    //        lbl_msg.Text = "कृपया माहिती बरोबर भरा.";
    //    }
    //    }
    //    catch (Exception ex)
    //    {
    //        if (Session["UserName"] != null)
    //              error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //        else
    //              error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //        string popupScript = "<script language='javascript'>alert('" + error + "');</script>"; 
    //        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //    }
    //}

  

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
        LinkButton LinkButton2 = (LinkButton)Master.FindControl("LinkButton2");
        LinkButton2.Enabled = true;
        LinkButton LinkButton1 = (LinkButton)Master.FindControl("LinkButton1");
        LinkButton1.Enabled = true;
        //LinkButton lbkbtnfailservey_to_Circle = (LinkButton)Master.FindControl("lbkbtnfailservey_to_Circle");
        //lbkbtnfailservey_to_Circle.Enabled = false;
        LinkButton LinkButton10 = (LinkButton)Master.FindControl("LinkButton10");
        LinkButton10.Enabled = true;

        LinkButton lbkbtnfailservey_to_Circle = (LinkButton)Master.FindControl("lbkbtnfailservey_to_Circle");
        lbkbtnfailservey_to_Circle.Enabled = true;
        LinkButton btnlogout = (LinkButton)Master.FindControl("btnlogout");
        btnlogout.Enabled = true;
                
                
        Response.Redirect("dashboard_pgEntryverify.aspx", false);

    }
}
//Land-Records2013*