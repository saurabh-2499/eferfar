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
using System.ComponentModel;
using System.Reflection;
using System.IO;
using NReco.PdfGenerator;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System.Text;
using DisplayClassLibrary;
using ClassLibrary1;
using System.Text.RegularExpressions;
using System.Linq;
 
public partial class utility_doc_retrieval_system : System.Web.UI.Page
{
    #region [-- Global Variables --]

    NIC.WebLMISLibrary.clsCommonFunction obj;
    NIC.WebLMISLibrary.clsCommonFunction objCommFun;
    NIC.WebLMISLibrary.ClsVarsInformation objMutdetail;
    NIC.WebLMISLibrary.ClsSellerDetail objSellerDetail;
    NIC.WebLMISLibrary.clscommonfunedit objclscommfunedit;
    Class1 obj712 = new Class1();
    clsFastDisplay712 clsNew712 = new clsFastDisplay712();

    clsDateTime objdatetime = new clsDateTime();
    DataSet ds;
    string Mut_number;
    string mut_type = "";
    NIC.WebLMISLibrary.DataBaseHandler dbHandler;
    DbCommand dbCmd;

    #endregion

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        obj = new NIC.WebLMISLibrary.clsCommonFunction((clsUser)Session["User"]);
        objCommFun = new NIC.WebLMISLibrary.clsCommonFunction((clsUser)Session["User"]);
        objMutdetail = new NIC.WebLMISLibrary.ClsVarsInformation((clsUser)Session["User"]);
        objSellerDetail = new NIC.WebLMISLibrary.ClsSellerDetail((clsUser)Session["User"]);
        objclscommfunedit = new NIC.WebLMISLibrary.clscommonfunedit((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
                DataSet dsfiletype = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select * from " + Session["SchemaName"].ToString() + ".tbl_documet_type_master");
                Session["dsfiletype"] = dsfiletype;
                doc_retrieval();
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

           
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    public void bindVillage()
    {
        ds =objCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census as v left join " + Convert.ToString(Session["SchemaName"]) + ".m_officermast as o on v.ccode=o.ccode  ", "distinct v.village_code,trim(v.ccode) as ccode,v.village_name", " o.username='" + Convert.ToString(Session["UserName"]) + "'  group by v.village_code,v.ccode,v.village_name", "v.village_name");


        if(ds!=null && ds.Tables[0].Rows.Count>0)
        {
            ddlvillage.DataSource = ds;
            ddlvillage.DataValueField = "ccode";
            ddlvillage.DataTextField = "village_name";
            ddlvillage.DataBind();
            ddlvillage.Items.Insert(0, "--गाव निवडा--");

            
             
        }
       
    }
    public void bindmutno()
    {
        //ds = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select distinct mr.mut_no,mr.mut_name from " + Session["SchemaName"].ToString() + ".mutregister as mr ," + Session["SchemaName"].ToString() + ".m_village_census as v where   mr.ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mr.ccode=v.ccode  and mr.mut_no>v.pending_mut_no_cnt  order by  mr.mut_no");
        ds = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select distinct mut_no from  " + Session["SchemaName"].ToString() + ".tbl_doc_retrieval_si_files where ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "'  order by mut_no");
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            ddlmutno.DataSource = ds;
            ddlmutno.DataValueField = "mut_no";
            ddlmutno.DataTextField = "mut_no";
            ddlmutno.DataBind();
            ddlmutno.Items.Insert(0, "--फेरफार क्रमांक निवडा--");
            ddlmutno.Visible = true;
            lblmutno.Visible = true;
        }
    }
    public void doc_retrieval()
    {
        ViewState["flag1"] = true;
        ViewState["flag2"] = false;
        pnlselection.Visible = true;
         
        ViewState["alldata"] = null;
        
        lblmutno.Visible = false;
        ddlmutno.Visible = false;
        //btnsign.Visible = false;
        //btnonlinewithmetaandfile.CssClass = "nav-link active";
        //// btnonlinewithmetaonly.CssClass = "nav-link";
        //btnofflinemutatio.CssClass = "nav-link";

        bindVillage();
    }
    protected void btnonlinewithmetaandfile_Click(object sender, EventArgs e)
    {
      
       
    }
    protected void btnonlinewithmetaonly_Click(object sender, EventArgs e)
    {
        bindVillage();        
        pnlselection.Visible = true;
        

    }
   
    protected void ddlvillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindmutno();
      //  txtmut_no.Text = "";
      //  ddlmut_type.ClearSelection();
        Session["ccode"] = ddlvillage.SelectedValue.ToString().Trim();
        Session["villagename"] = ddlvillage.SelectedItem.Text.ToString().Trim();
        //ddlstatus.ClearSelection();
    }
    protected void ddlmutno_SelectedIndexChanged(object sender, EventArgs e)
    {


        //by rahul
        Session["MutationDetail"] = ddlmutno.SelectedValue.ToString() + "#";
        Session["Documet_Retrieval_System"] = true;
        ViewState["mut_no"] = ddlmutno.SelectedValue.ToString();

        // end by rahul
        DataTable dt1 = new DataTable();
        ViewState["alldata"] = null;
        
         DataSet dsfiles = new DataSet();
         string startPath = string.Empty;
         dsfiles = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select mut_no, docpath,file_name  from " + Session["SchemaName"].ToString() + ".tbl_doc_retrieval_si_files where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "'");
          
           
                 grdsifiles.DataSource = dsfiles;
                 grdsifiles.DataBind();
                 grdsifiles.Visible = true;
             
    }
    public int[] ReadY(string Filename)
    {
        return ReadPdfFile(Filename);
    }
    public int[] ReadPdfFile(Object fileName)
    {
        PdfReader pdfReader = new PdfReader((string)fileName);
        int[] position = new int[pdfReader.NumberOfPages];

        try
        {

            if (File.Exists((string)fileName))
            {
                for (int page = 1; page <= pdfReader.NumberOfPages; page++)
                {
                    //if (page == pdfReader.NumberOfPages)
                    //{
                    PdfReaderContentParser parser = new PdfReaderContentParser(pdfReader);
                    TextMarginFinder finder;
                    finder = parser.ProcessContent(page, new TextMarginFinder());
                    position[page - 1] = 760 - Convert.ToInt16(finder.GetHeight());
                    //}
                }
            }

            pdfReader.Close();

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

        }
        return (position);
    }

    protected void LinkButton1_Command(object sender, CommandEventArgs e)
    {
        //string filePath = (sender as LinkButton).CommandArgument;
        //string fixedPath = filePath.Replace(@"\\", @"\");
        //string fixedPath1 = fixedPath.Replace(@"\\", @"\");
        //string[] parts = fixedPath.Split('\\');
        //string filename = parts[parts.Length - 1];
        //string fullfilepath = fixedPath1  ;
        //byte[] fileBytes = File.ReadAllBytes(fullfilepath);
        //Session["pdfData"] = fullfilepath;
        //Session["docpath"] = fullfilepath;
        //ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));

        string strPDFFile = (sender as LinkButton).CommandArgument;
        byte[] pdfData = File.ReadAllBytes(strPDFFile);
        hf.Value = Convert.ToBase64String(pdfData);
        Session["pdfData"] = pdfData;
        hfdate.Value = DateTime.Now.ToString("ddd MMM d HH:mm:ss \"UTC\"zzz yyyy");
        int[] PosArray = ReadY(strPDFFile);
        for (int iArray = 0; iArray <= PosArray.Length - 1; iArray++)
        {
            hfyd.Value += PosArray[iArray].ToString() + ",";
        }
        hfyd.Value = hfyd.Value.Substring(0, hfyd.Value.Length - 1);


        Session["docpath"] = strPDFFile;
        ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));
      

    }
    protected void DownloadFile_Command(object sender, CommandEventArgs e)
    {
        string filePath = (sender as LinkButton).CommandArgument;
        string fixedPath = filePath.Replace(@"\\", @"\");
        string fixedPath1 = fixedPath.Replace(@"\\", @"\");
        string[] parts = fixedPath.Split('\\');
        string filename = parts[parts.Length - 1];
        string fullfilepath = fixedPath1 ;
        Response.ContentType = ContentType;
        Response.AppendHeader("Content-Disposition", "attachment; filename=" +System.IO.Path.GetFileName(fullfilepath));
        Response.WriteFile(fullfilepath);
        Response.End();
    }
    

    }
