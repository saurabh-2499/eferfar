using System;
using System.Data;
using System.Data.Common;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using Npgsql;
using System.Web.Caching;
using System.ComponentModel;
using System.Reflection;
using System.IO;

public partial class pgViewUplodedNotice : System.Web.UI.Page
{
    #region [-- Global Variables --]

    clsCommonFunction obj;

    clsCommonFunction objCommFun;
    ClsVarsInformation objMutdetail;
    ClsSellerDetail objSellerDetail;

    clscommonfunedit objclscommfunedit;

    clsDateTime objdatetime = new clsDateTime();
    DataBaseHandler dbHandler;
    DbCommand dbCmd;
    DataSet ds;
    string Mut_number;

    #endregion
    protected void page_Init(object sender, EventArgs e)
    {
        // page init event is used for initiate class library class objects
        base.OnPreInit(e);
        obj = new clsCommonFunction((clsUser)Session["User"]);
        objCommFun = new clsCommonFunction((clsUser)Session["User"]);
        objMutdetail = new ClsVarsInformation((clsUser)Session["User"]);
        objSellerDetail = new ClsSellerDetail((clsUser)Session["User"]);
        objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
    }
    public string CreateDirectoryNoticefiles()
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Notice Files\\" + Convert.ToString(Session["mut_no"]) + "\\";

        if (!Directory.Exists(startPath.ToLower()))
            Directory.CreateDirectory(startPath);
        return startPath;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Session["LinkageDocNo"] = "";
                //assign pageid seession object with new unique id on first time page load to check multiple pages opened in same browser by same user
                //assign value of pageid session object to pageid viewstate object
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);

                Cache[Page.Request.FilePath + "page_heading"] = "अपलोड केलेली नोटिस पहाणे";
            }
            else
            {
                // if seesion of  page id is not matching with current page id (ViewState) then re-set the current seesion id of ccode and redirect to the pgVillageSesction page
                // select the village again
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

           
            //if session of ccode found null then give message and return the control
            if (Convert.ToString(Session["ccode"]) == "")
            {
                lblerrormsg.Visible = true;
                lblerrormsg.Text = "कृपया गाव निवडा";
            }
            else
            {
                if (!Page.IsPostBack)
                {
                    // while first time load of this page here is check of currect user is not login to any other application or in same application 
                    // for this check count of records having current user id and logout time is null in login_details table  of linkageDB 

                    //string userExist = objclscommfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
                    //if (Convert.ToUInt32(userExist) == 0)
                    //{
                    //    // if record found then call javascript function MultipleUserLogin() to take proper input from current user and take proper action as per user input
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);
                    //    return;
                    //}

                    //NEW BY Ar 050915
                    #region[--Heading--]
                    ////query string rid is used to show proper title of the page as per action 
                    ////Cache[Page.Request.FilePath + "page_heading"] object contains page title
                    //string id = Convert.ToString(Request.QueryString["rid"]);
                    //switch (id)
                    //{
                    //    case "1":
                    //        Cache[Page.Request.FilePath + "page_heading"] = "फेरफारची माहिती भरणे";
                    //        break;
                    //    case "2":
                    //        Cache[Page.Request.FilePath + "page_heading"] = "नमुना-9 नोटीस तयार करणे";
                    //        break;
                    //    case "3":
                    //        Cache[Page.Request.FilePath + "page_heading"] = "नोटीस दिल्याच्या तारखा भरणे";
                    //        break;
                    //    case "4":
                    //        Cache[Page.Request.FilePath + "page_heading"] = "हरकतीचा शेरा भरणे";
                    //        break;
                    //    case "5":
                    //        Cache[Page.Request.FilePath + "page_heading"] = "मागील ३ वर्षातील फेरफारनिहाय संख्या भरणे";
                    //        break;
                    //    case "6":
                    //        Cache[Page.Request.FilePath + "page_heading"] = "आज्ञावालीतील अडचणीची माहिती भरणे";
                    //        break;
                    //    case "":
                    //        Cache[Page.Request.FilePath + "page_heading"] = "फेरफार रजिस्टर संबंधी माहिती";
                    //        break;
                    //}
                    //if (id == null)
                    //{
                    //    //if query string is blank then set default title as page heading
                    //    Cache[Page.Request.FilePath + "page_heading"] = "फेरफार रजिस्टर संबंधी माहिती";
                    //}
                    #endregion[--Heading--]
                    //NEW BY Ar 050915

                    if (Session["DataBaseName"] != null)

                        if (Session["SchemaName"] != null)

                            hdfMutationSroTh.Value = "T";

                    //set lblusername lable from master page 
                    Label lblusername = (Label)Master.FindControl("lblusername");
                    //set value of UserName session object to  lblusername
                    lblusername.Text = Convert.ToString(Session["UserName"]);


                    if (Session["ccode"] != null)
                    {
                        hfVillageName.Value = Convert.ToString(Session["villagename"]);
                    }

                    objCommFun.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref drdnMutno, Convert.ToString(Session["SchemaName"]) + ".notice_uploads", "distinct mut_no,mut_no", "mut_no!=0 and ccode='" + Convert.ToString(Session["ccode"]) + "' ", "mut_no");              
                }
                lblerrormsg.Text = "";
                hdfMutationSroTh.Value = "T";
               // objCommFun.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref dlleditno, Convert.ToString(Session["SchemaName"]) + ".tblinputentry as r", "r.mutationno,r.mutationno", "mutationno!=0 and censuscode='" + Convert.ToString(Session["ccode"]) + "'", "");
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["MutationDetail"]).Split('#')[0]);
            string popupscript = "alert('" + error + "')";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupscript, true);
        }
    }
    protected void drdnMutno_SelectedIndexChanged(object sender, EventArgs e)
    {
        string mutno = drdnMutno.SelectedItem.Text;
        ViewState["mutno"] = mutno;
        DataSet dsNoticeUploadedDetails = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".notice_uploads", "firstname, middlename, surname, address, pincode, khata_no, file_name, file_path", "mut_no='" + Convert.ToString(drdnMutno.SelectedItem.Text) + "'", "mut_no");
        grdNoticeUploadedDetails.DataSource = dsNoticeUploadedDetails;
        grdNoticeUploadedDetails.DataBind();
    }
 
    protected void DownloadFile_Command(object sender, CommandEventArgs e)
    {
        string filePath = (sender as LinkButton).CommandArgument;
        string fixedPath = filePath.Replace(@"\\", @"\");
        string fixedPath1 = fixedPath.Replace(@"\\", @"\");
      //  string[] parts = fixedPath.Split('\\');
      //  string filename = parts[parts.Length - 1];
     //   string fullfilepath = fixedPath1 + @"\" + filename;
        Response.ContentType = ContentType;
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(fixedPath1));
        Response.WriteFile(fixedPath1);
        Response.End();
    }

    protected void LinkButton1_Command(object sender, CommandEventArgs e)
    {
        string filePath = (sender as LinkButton).CommandArgument;
        string fixedPath = filePath.Replace(@"\\", @"\");
        string fixedPath1 = fixedPath.Replace(@"\\", @"\");
       // string[] parts = fixedPath.Split('\\');
       // string filename = parts[parts.Length - 1];
      //  string fullfilepath = fixedPath1 + @"\" + filename;
        byte[] fileBytes = File.ReadAllBytes(fixedPath1);
        Session["pdfData"] = fixedPath1;
        Session["docpath"] = fixedPath1;
        ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));

    }
    protected void grdNoticeUploadedDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            grdNoticeUploadedDetails.PageIndex = e.NewPageIndex;
            bindapplicationgrid((String)Session["ccode"]);

        }
        catch (Exception ex)
        { }
        
    }
    public void bindapplicationgrid(string ccode)
    {
        string mutno= Convert.ToString(ViewState["mutno"]);
        DataSet dsNoticeUploadedDetails = objclscommfunedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".notice_uploads", "firstname, middlename, surname, address, pincode, khata_no, file_name, file_path", "mut_no='" + mutno + "'", "mut_no");
        grdNoticeUploadedDetails.DataSource = dsNoticeUploadedDetails;
        grdNoticeUploadedDetails.DataBind();
    }
}