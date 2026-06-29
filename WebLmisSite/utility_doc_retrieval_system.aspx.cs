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

            ddlvillageoffline.DataSource = ds;
            ddlvillageoffline.DataValueField = "ccode";
            ddlvillageoffline.DataTextField = "village_name";
            ddlvillageoffline.DataBind();
            ddlvillageoffline.Items.Insert(0, "--गाव निवडा--");
            ddlvillageoffline.Visible = true;
            ddlvillage.Visible = true;
             
        }
       
    }
    public void bindmutno()
    {
        //ds = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select distinct mr.mut_no,mr.mut_name from " + Session["SchemaName"].ToString() + ".mutregister as mr ," + Session["SchemaName"].ToString() + ".m_village_census as v where   mr.ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mr.ccode=v.ccode  and mr.mut_no>v.pending_mut_no_cnt  order by  mr.mut_no");
        ds = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select distinct mut_no from(select distinct mr.mut_no from " + Session["SchemaName"].ToString() + ".mutregister as mr ," + Session["SchemaName"].ToString() + ".m_village_census as v where   mr.ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mr.ccode=v.ccode  and mr.mut_no>v.pending_mut_no_cnt  and mut_status_code <> 0   union select distinct mut_no  from " + Session["SchemaName"].ToString() + ".tbl_doc_retrieval_files where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "') aa where mut_no not in(select mut_no from " + Session["SchemaName"].ToString() + ".tbl_doc_retrieval_si_files where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "')  order by mut_no");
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
        btnsave.Enabled = false;
        btnsave.Visible = false;
        btngeneratesifile.Visible = false;
        btnviewsiile.Visible = false;
        pnlmetadata.Visible = true;
        pnlUploadDoc.Visible = false;
        pnlmetadata.Visible = false;
        ViewState["alldata"] = null;
        grdfiles.Visible = false;
        pnldocupload.Visible = false;
        lblmutno.Visible = false;
        ddlmutno.Visible = false;
        btnsign.Visible = false;
        btnonlinewithmetaandfile.CssClass = "nav-link active";
        // btnonlinewithmetaonly.CssClass = "nav-link";
        btnofflinemutatio.CssClass = "nav-link";

        bindVillage();
    }
    protected void btnonlinewithmetaandfile_Click(object sender, EventArgs e)
    {
      
       
    }
    protected void btnonlinewithmetaonly_Click(object sender, EventArgs e)
    {
        bindVillage();        
        pnlselection.Visible = true;
        pnlmetadata.Visible = true;
        pnlUploadDoc.Visible = false;
        btnonlinewithmetaandfile.CssClass = "nav-link";
     //   btnonlinewithmetaonly.CssClass = "nav-link active";
        btnofflinemutatio.CssClass = "nav-link";

    }
    protected void btnofflinemutatio_Click(object sender, EventArgs e)
    {
        btnsave.Visible = false;
        btngeneratesifile.Visible = false;
        btnviewsiile.Visible = false;
        ViewState["flag1"] = false;
        ViewState["flag2"] = true;
        pnlUploadDoc.Visible = true;
        ViewState["alldata"] = null;
        grdfiles.Visible = false;
        pnlmetadata.Visible = false;
        pnlselection.Visible = false;
        ddlvillageoffline.Visible = true;
        btnsign.Visible = false;
        txtmut_no.Text = "";
        txtmut_date.Text = "";
        btnonlinewithmetaandfile.CssClass = "nav-link";
        bindVillage();  
      //  btnonlinewithmetaonly.CssClass = "nav-link";
        btnofflinemutatio.CssClass = "nav-link active";
        ds = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select * from " + Session["SchemaName"].ToString() + ".m_mutname");
         if (ds != null && ds.Tables[0].Rows.Count > 0)
         {
             ddlmut_type.DataSource = ds;
             ddlmut_type.DataTextField = "mut_name";
             ddlmut_type.DataValueField = "mut_type";
             ddlmut_type.DataBind();
             ddlmut_type.Items.Insert(0, "--फेरफार प्रकार निवडा--");
         }


    }
    protected void ddlvillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindmutno();
        txtmut_no.Text = "";
        ddlmut_type.ClearSelection();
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
        grdfiles.DataSource = null;
        grdfiles.DataBind();
        pnlmetadata.Visible = true;
        lblmutdate.Visible = true;
        lblmustatus.Visible = true;
        lblmuttype.Visible = true;
        pnlmetadata.Visible = true;
        btnviewsiile.Enabled = false;
        btngeneratesifile.Enabled = false;
        pnlgrid.Visible = true;
        btnnewdoc.Enabled = true;
        ds = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select distinct a.mut_type,mut_name,mut_status_code,mut_date from " + Session["SchemaName"].ToString() + ".tbl_doc_retrieval_files a join " + Session["SchemaName"].ToString() + ".m_mutname b on a.mut_type=b.mut_type  where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "'");
         if (ds.Tables[0].Rows.Count == 0)
         {
             ds = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select * from " + Session["SchemaName"].ToString() + ".mutregister where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "'");
         }

         if (ds != null && ds.Tables[0].Rows.Count > 0)
         {
             foreach (DataRow dr in ds.Tables[0].Rows)
             {
                 lblmutdatedisplay.Text =Convert.ToDateTime(ds.Tables[0].Rows[0]["mut_date"]).ToString("dd/MM/yyyy");
                 lblmuttypedisplay.Text = ds.Tables[0].Rows[0]["mut_name"].ToString();
                 ViewState["mut_type"] = ds.Tables[0].Rows[0]["mut_type"].ToString();
                 int status = Convert.ToInt32(ds.Tables[0].Rows[0]["mut_status_code"]);
                 ViewState["status"] = status;
                 if (status == 0)
                 {
                     lblmustatusdisplay.Text = "निर्गत";
                 }
                 else
                 {
                     lblmustatusdisplay.Text = "प्रलंबित";
                 }
             }
         }

         DataSet dsfiles = new DataSet();
         string startPath = string.Empty;
         dsfiles = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select file_name,doc_type,case when doc_type in('01','13','17','04','19') then 'System Generated' else 'User Uploaded' end as file_type from " + Session["SchemaName"].ToString() + ".tbl_doc_retrieval_files where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "'");
         if (dsfiles.Tables[0].Rows.Count == 0)
         {

             //dsfiles = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select file_name,0 as doc_type,'tbl_casefiles' as type from " + Session["SchemaName"].ToString() + ".tbl_casefiles where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "'");

             //dsfiles = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select file_name,0 as doc_type from " + Session["SchemaName"].ToString() + ".tbl_casefiles where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "' union select file_name,11 as doc_type from " + Session["SchemaName"].ToString() + ".tbl_objectiondocuments where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "'");
             dsfiles = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select file_name,0 as doc_type,'User Uploaded' as file_type from " + Session["SchemaName"].ToString() + ".tbl_casefiles where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "' union select file_name,11 as doc_type,'User Uploaded' as file_type from " + Session["SchemaName"].ToString() + ".tbl_objectiondocuments where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "' union select file_name,19 as doc_type,'User Uploaded' as file_type from " + Session["SchemaName"].ToString() + ".notice_uploads where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "' and mut_no='" + ddlmutno.SelectedValue + "' union select file_name,09 as doc_type,'User Uploaded' as file_type from " + Session["SchemaName"].ToString() + ".tbl_6c_casefiles where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "'  and mut_no='" + ddlmutno.SelectedValue + "' union select file_name,11 as doc_type,'User Uploaded' as file_type from " + Session["SchemaName"].ToString() + ".tbl_objectiondocuments where   ccode='" + Convert.ToString(ddlvillage.SelectedValue) + "'  and mut_no='" + ddlmutno.SelectedValue + "'");
         }
          if (dsfiles != null && dsfiles.Tables[0].Rows.Count > 0)
             {
                 DataTable dt = new DataTable();
           //      this.createTbl(ref dt, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name", 8);
                   //this.createTbl(ref dt, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code", 11);
              //   this.createTbl(ref dt, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code", 11);
                 this.createTbl(ref dt, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code,file_type", 12);
                 
                 foreach (DataRow dr in dsfiles.Tables[0].Rows)
                 {
                     DataRow drow = dt.NewRow();
                     drow["district_code"] = Convert.ToString(Session["DistCode"]);
                     drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                     drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                     drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                     drow["doc_type"] = Convert.ToString(dr["doc_type"]);
                     drow["file_type"] = Convert.ToString(dr["file_type"]);
                     drow["file_name"] = dr["file_name"].ToString();
                    
                     string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
                     if (Convert.ToInt32(dr["doc_type"]) == 11)
                     {
                         startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Objection Documents\\" + ddlmutno.SelectedValue + @"\\" + dr["file_name"].ToString();
                   
                      }
                     else if (Convert.ToInt32(dr["doc_type"]) == 19)
                     {
                         startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Notice Files\\" + ddlmutno.SelectedValue + @"\\" + dr["file_name"].ToString();
                         //startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Objection Documents\\" + Convert.ToString(ViewState["mut_no"]) + "\\";
                     }
                     else
                     {
                         startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + ddlmutno.SelectedValue + @"\\" + dr["file_name"].ToString();
               
                           //startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Objection Documents\\" + Convert.ToString(ViewState["mut_no"]) + "\\";
                     }
                     drow["doc_path"] = startPath;
                     drow["doc_name"] = "";
                     drow["mut_date"] = lblmutdatedisplay.Text;
                     drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                     drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                     
                     dt.Rows.Add(drow);
                 }
                  ViewState["alldata"] = dt;

                 grdfiles.DataSource = dsfiles;
                 grdfiles.DataBind();
                 grdfiles.Visible = true;
             }
             else
             {
                 grdfiles.DataSource = null;
                 grdfiles.DataBind();
                 grdfiles.Visible = false;
             }

          DataSet dsfiletype = (DataSet)Session["dsfiletype"]; //objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select * from " + Session["SchemaName"].ToString() + ".tbl_documet_type_master");

          if (dsfiletype != null && dsfiletype.Tables[0].Rows.Count > 0)
          {
              ddldoctype.DataSource = dsfiletype;
              ddldoctype.DataTextField = "type_name";
              ddldoctype.DataValueField = "type_code";                  
              ddldoctype.DataBind();
              ddldoctype.Items.Insert(0, "--दस्त प्रकार निवडा--");      
              pnldocupload.Visible = true;
              pnlsave.Visible = true;
          }
 
      //   dt1= (DataTable)ViewState["alldata"];
          if (ViewState["alldata"] != null)
          {
              DataRow rw = (ViewState["alldata"] as DataTable).AsEnumerable().FirstOrDefault(tt => tt.Field<string>("doc_type") == "04");
              if (rw != null)
              { }
              else
              {
                  //"गाव नमुना ६"
                  generatereportstring(); generateReport6_html_pdf();
              }
              DataRow rw1 = (ViewState["alldata"] as DataTable).AsEnumerable().FirstOrDefault(tt => tt.Field<string>("doc_type") == "19");
              if (rw1 != null)
              { }
              else
              {
                  //Report namuna9
                  report9();
              }
              DataRow rw2 = (ViewState["alldata"] as DataTable).AsEnumerable().FirstOrDefault(tt => tt.Field<string>("doc_type") == "13");
              if (rw2 != null)
              { }
              else
              {
                  //"गाव नमुना ६ अ"
                  get_report_6A();
              }
          }
        else
          {
              generatereportstring(); generateReport6_html_pdf();
              report9();
              get_report_6A();
            //  generate7_12();
          }
          btnsave.Enabled = true;
          btnsave.Visible = true;
    }
    
    protected void grdfiles_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        

    }
    protected void grdfiles_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("View Document"))
        {
            string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
            string startPath;

            int rowcount = grdfiles.Rows.Count;
            // GridViewRow row = (GridViewRow)e.CommandSource;
            // GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
            Control control = (Control)e.CommandSource;
            GridViewRow row = control.NamingContainer as GridViewRow;
            Label lblfilename = (Label)row.FindControl("lblfile_name");
            Label lbldoc_type = (Label)row.FindControl("lbldoc_type");

            //string docpath= startPath + lblfilename;
            if (lbldoc_type.Text == "11")
            {
                startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Objection Documents\\" + ddlmutno.SelectedValue + @"\\" + lblfilename.Text;
                
            }
            {
                startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + ddlmutno.SelectedValue + @"\\" + lblfilename.Text;
            }
            Session["docpath"] = startPath;
            ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));

        }
        else if (e.CommandName.Equals("Delete Document"))
        {
            DataTable dt = (DataTable)ViewState["alldata"];
            int rowcount = grdfiles.Rows.Count;         
            Control control = (Control)e.CommandSource;
            GridViewRow row = control.NamingContainer as GridViewRow;
            Label lblfilename = (Label)row.FindControl("lblfile_name");
             
                 DropDownList ddl = (DropDownList)row.FindControl("DropDownList1");
                 //Label file_name = (Label)row.FindControl("lblfile_name");
                 if (ddl != null)
                 {
                     string file_type = ddl.SelectedValue;
                     foreach (DataRow drall in dt.Select("file_name='" + lblfilename.Text + "'"))
                     {
                         
                         dt.Rows.Remove(drall);
                         dt.AcceptChanges();
                     }
                 }
                
                 dt.AcceptChanges();
                 ViewState["alldata"] = dt;
                 grdfiles.DataSource = dt;
                 grdfiles.DataBind();

                 btnsave.Enabled = true;
        }
    }
     
    protected void grdfiles_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList DropDownList1 = (e.Row.FindControl("DropDownList1") as DropDownList);
            DataSet ds = objclscommfunedit.funReturnDataSet((string)Session["DataBaseName"], "select * from " + Session["SchemaName"].ToString() + ".tbl_documet_type_master");
            DropDownList1.DataSource = ds;
            DropDownList1.DataTextField = "type_name";
            DropDownList1.DataValueField = "type_code";
            DropDownList1.DataBind();
            DropDownList1.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--दस्त प्रकार निवडा--", "0"));
        }
          
         DataTable dt = (DataTable)ViewState["alldata"];
         if (dt != null)
         {
            // foreach (DataRow dr in dt.Rows)
             //{

                 //if (e.Row.RowType == DataControlRowType.DataRow)
                 //  {
                     
                 DropDownList ddl = (DropDownList)e.Row.FindControl("DropDownList1");
                 Label file_name = (Label)e.Row.FindControl("lblfile_name");
                 if (ddl != null)
                 {
                     string file_type = ddl.SelectedValue;
                     foreach (DataRow drall in dt.Select("file_name='" + file_name.Text + "'"))
                     {
                         drall["doc_type"] =Convert.ToString(drall["doc_type"]);
                         ddl.SelectedValue = Convert.ToString(drall["doc_type"]);
                     }
                 }
                 // }
           //  }
             dt.AcceptChanges();
             ViewState["alldata"] = dt;

          }
          
             

    }
    private void createTbl(ref DataTable TableName, string colName, int Number_cols)
    {

        string[] strSplitArr = colName.Split(',');
        TableName.Columns.Clear();
        for (int i = 0; i < Number_cols; i++)
            TableName.Columns.Add(strSplitArr[i]);
        TableName.AcceptChanges();

    }
    public bool IsFIleExist(string path)
    {
        if (File.Exists(path.ToLower()))
            return true;
        else
            return false;
    }
    public string CreateDirectory(int doc_type)
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        //startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + Convert.ToString(ddlmutno.SelectedValue.ToString().Trim()) + "\\";

        //if (!Directory.Exists(startPath.ToLower()))
        //    Directory.CreateDirectory(startPath);
        //return startPath;



        if (Convert.ToInt32(doc_type) != 11)
        {
            startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + Convert.ToInt32(ViewState["mut_no"]) + @"\\";
            if (!Directory.Exists(startPath.ToLower()))
                Directory.CreateDirectory(startPath);
        }
        else
        {
            startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Objection Documents\\" + Convert.ToInt32(ViewState["mut_no"]) + @"\\";
            if (!Directory.Exists(startPath.ToLower()))
                Directory.CreateDirectory(startPath);
        }
        return startPath;

    }

    public string CreateDirectorySIfiles( )
    {
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;

        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\SI Files\\" + Convert.ToInt32(ViewState["mut_no"]) + @"\\";

        if (!Directory.Exists(startPath.ToLower()))
            Directory.CreateDirectory(startPath);
        return startPath;

    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        DataTable dt = (DataTable)ViewState["alldata"];

          
        //DataSet ds = objclscommfunedit.funReturnDataSet((string)Session["DataBaseName"], "select type_code from " + Session["SchemaName"].ToString() + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]).Trim() + "' and mut_no="++"");
         
           // int row_cnt = dt.Select("doc_type='04'").Count();
      


          int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".mutregister", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]).Trim() + "' and mut_no='" +Convert.ToString(ViewState["mut_no"]) + "' ", ""); 
            if (cnt > 0)
            {
                      if (dt.Select("doc_type='04' and mut_no='"+Convert.ToString(ViewState["mut_no"])+"'").Count() == 0)
                {
                    ShowMessage("\\\"नमुना ६\\\" फाईल अपलोड करा ");
                    return;
                }
            }

            int Objctioncnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".objection_details", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]).Trim() + "' and mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' ", "");
            if (Objctioncnt > 0)
            {
                if (dt.Select("doc_type='13' and mut_no='" + Convert.ToString(ViewState["mut_no"]) + "'").Count() == 0)
                {
                    ShowMessage("\\\"गाव नमुना ६ अ\\\" फाईल अपलोड करा ");
                    return;
                }
                if (dt.Select("doc_type='11' and mut_no='" + Convert.ToString(ViewState["mut_no"]) + "'").Count() == 0)
                {
                    ShowMessage("\\\"हरकतीचा अर्ज\\\" फाईल अपलोड करा ");
                    return;
                }
            }

            int warascnt_6k = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".waras_vfvi_mutregister", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]).Trim() + "' and mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' ", "");
            if (Objctioncnt > 0)
            {
                if (dt.Select("doc_type='09' and mut_no='" + Convert.ToString(ViewState["mut_no"]) + "'").Count() == 0)
                {
                    ShowMessage("\\\"गाव नमुना ६ क\\\" फाईल अपलोड करा ");
                    return;
                }
            }
            int notice_cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".new_notice_names", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]).Trim() + "' and mut_no='" + Convert.ToString(ViewState["mut_no"]) + "' ", "");
            if (Objctioncnt > 0)
            {
                if (dt.Select("doc_type='19' and mut_no='" + Convert.ToString(ViewState["mut_no"]) + "'").Count() == 0)
                {
                    ShowMessage("\\\"गाव नमुना ६ क\\\" फाईल अपलोड करा ");
                    return;
                }
            }
         

        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;
       
        //foreach (GridViewRow row in grdfiles.Rows)
        //{

        //    if (row.RowType == DataControlRowType.DataRow)
        //    {
        //        DropDownList ddl = (DropDownList)row.FindControl("DropDownList1");
        //        Label file_name = (Label)row.FindControl("lblfile_name");
        //        if (ddl != null)
        //        {
        //            string file_type = ddl.SelectedValue;
        //            foreach (DataRow drall in dt.Select("file_name='" + file_name.Text + "'"))
        //            {
        //                drall["doc_type"] = file_type;
        //                drall["doc_name"] = ddl.SelectedItem.Text;
        //            }
        //        }
        //    }
        //}
        //dt.AcceptChanges();
        //ViewState["alldata"] = dt;
        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString();
        using (DbConnection connection = new NpgsqlConnection(_connectionString))
        {
            connection.Open();
            using (DbTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    DbCommand dbCmd6;
                    using (dbCmd6 = connection.CreateCommand())
                    {
                        objclscommfunedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "ccode='" + Convert.ToString(dt.Rows[0]["ccode"]) + "' and mut_no='" + dt.Rows[0]["mut_no"] + "'", ref dbCmd6);
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (Convert.ToInt32(dr["doc_type"]) != 11)
                            {
                                startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + Convert.ToString(ddlmutno.SelectedValue.ToString().Trim()) + @"\\";
                                if (!IsFIleExist(CreateDirectory(Convert.ToInt32(dr["doc_type"])) + dr["file_name"].ToString()))
                                {
                                    fu1.SaveAs(startPath + "\\" + dr["file_name"].ToString());
                                }
                            }
                            else
                            {
                                startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Objection Documents\\" + ddlmutno.SelectedValue.ToString().Trim() + @"\\";
                                if (!IsFIleExist(CreateDirectory(Convert.ToInt32(dr["doc_type"])) + dr["file_name"].ToString()))
                                {
                                    fu1.SaveAs(startPath + "\\" + dr["file_name"].ToString());
                                }                            
                            }

                            if (Convert.ToBoolean(ViewState["flag1"]) == true)
                            {
                                //objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type", "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"] + "','" + dr["ccode"] + "','" + dr["mut_no"] + "','" + dr["file_name"] + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + dr["doc_path"] + "','" + dr["doc_type"] + "'", ref dbCmd6);                                   
                                // objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type,mut_date,mut_type,mut_status_code", "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"] + "','" + dr["ccode"] + "','" + dr["mut_no"] + "','" + dr["file_name"] + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + dr["doc_path"] + "','" + dr["doc_type"] + "','" + DateTime.ParseExact(lblmutdatedisplay.Text, "MM/dd/yyyy", null) + "','" + Convert.ToInt32(ViewState["mut_type"]) + "','" + Convert.ToInt32(ViewState["status"]) + "'", ref dbCmd6);

                                //objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type,mut_date,mut_type,mut_status_code", "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"] + "','" + dr["ccode"] + "','" + dr["mut_no"] + "','" + dr["file_name"] + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + dr["doc_path"] + "','" + dr["doc_type"] + "','" + DateTime.ParseExact(lblmutdatedisplay.Text, "MM/dd/yyyy", null) + "','" + Convert.ToInt32(ViewState["mut_type"]) + "','" + Convert.ToInt32(ViewState["status"]) + "'", ref dbCmd6);
                                //DateTime datetime = DateTime.ParseExact(lblmutdatedisplay.Text, "dd/MM/yyyy", null);
                                //datetime = Convert.ToDateTime(datetime, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);

                                objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type,mut_date,mut_type,mut_status_code", "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"] + "','" + dr["ccode"] + "','" + dr["mut_no"] + "','" + dr["file_name"] + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + dr["doc_path"] + "','" + dr["doc_type"] + "','" + Convert.ToDateTime(this.lblmutdatedisplay.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(ViewState["mut_type"]) + "','" + Convert.ToInt32(ViewState["status"]) + "'", ref dbCmd6);
                                //DateTime.ParseExact(lblmutdatedisplay.Text, "dd/MM/yyyy", null)
                            }
                            else
                            {
                                //objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type", "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"] + "','" + dr["ccode"] + "','" + dr["mut_no"] + "','" + dr["file_name"] + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + dr["doc_path"] + "','" + dr["doc_type"] + "'", ref dbCmd6);                                    //objclscommfunedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "ccode='" + Convert.ToString(dr["ccode"]) + "' and mut_no='" + dr["mut_no"] + "'", ref dbCmd6);
                                //objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type,mut_date,mut_type,mut_status_code", "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"] + "','" + dr["ccode"] + "','" + dr["mut_no"] + "','" + dr["file_name"] + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + dr["doc_path"] + "','" + dr["doc_type"] + "','" + DateTime.ParseExact(txtmut_date.Text, "MM/dd/yyyy", null) + "'," + ddlmut_type.SelectedValue + "," + ddlstatus.SelectedValue + "", ref dbCmd6);
                                objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type,mut_date,mut_type,mut_status_code", "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"] + "','" + dr["ccode"] + "','" + dr["mut_no"] + "','" + dr["file_name"] + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + dr["doc_path"] + "','" + dr["doc_type"] + "','" + Convert.ToDateTime(dr["mut_date"]).ToString("yyyy-MM-dd") + "'," + dr["mut_type"] + "," + dr["mut_status_code"] + "", ref dbCmd6);
                            }
                        }

                        transaction.Commit();
                        ShowMessage("माहिती साठवली आहे...!");
                        btnsave.Enabled = false;
                        txtmut_no.Text = "";
                        txtmut_date.Text = "";
                        btngeneratesifile.Enabled = true;
                        btngeneratesifile.Visible = true;
                        ViewState["alldata"] = null;
                        //grdfiles.DataSource = null;
                        //grdfiles.DataBind();
                        grdfiles.Enabled = false;
                        ddlmut_type.ClearSelection();
                        ddlstatus.ClearSelection();
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    string popupScript = "<script language='javascript'>alert('updateRecord : " + ex.Message.Replace("'", " ") + " ');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
            }
        }

    }
    protected void btndocupload_Click(object sender, EventArgs e)
        {
        if (fu1.FileName != "")
        {
            if (fu1.FileName.Split('.')[1].ToUpper() == "PDF" && ddldoctype.SelectedValue != "--दस्त प्रकार निवडा--")
            {
                //check if document type '09','13','14','04' already presents in table then do not allow to upload
                int count = Convert.ToInt32(objclscommfunedit.funReturnsingleValue(Convert.ToString(Session["DataBaseName"]), "select count(*) from " + Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files where ccode='" + Convert.ToString(Session["ccode"]).ToString() + "' and doc_type='" + ddldoctype.SelectedValue + "' and mut_no=" +Convert.ToInt32(ViewState["mut_no"]) + ""));
                if(count>0)
                {
                    ShowMessage("निवडलेल्या फाईल चा प्रकार हा आधीच अपलोड केला आहे त्यामुळे पुन्हा अपलोड करू शकत नाही याची नोंद घ्यावी.");
                }
                else
                {
                DataTable dt = (DataTable)ViewState["alldata"];
                if (dt != null)
                {
                    DataRow drow = dt.NewRow();
                    drow["district_code"] = Convert.ToString(Session["DistCode"]);
                    drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);

                    drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                    drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                    if (Convert.ToBoolean(ViewState["flag1"]) == true)
                    {
                        drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                        drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                        drow["mut_date"] = lblmutdatedisplay.Text;
                        drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                        drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                        ViewState["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                    }
                    else
                    {
                        drow["ccode"] = Convert.ToString(ddlvillageoffline.SelectedValue.ToString().Trim());
                        drow["mut_no"] = Convert.ToString(txtmut_no.Text.ToString().Trim());
                        drow["mut_date"] = txtmut_date.Text;
                        drow["mut_type"] = Convert.ToInt32(ddlmut_type.SelectedValue);
                        drow["mut_status_code"] = Convert.ToInt32(ddlstatus.SelectedValue);
                        ViewState["mut_no"] = Convert.ToString(txtmut_no.Text.ToString().Trim());
                    }

                    drow["doc_type"] = ddldoctype.SelectedValue;
                    drow["file_type"] ="User Uploaded";
                    drow["file_name"] = fu1.FileName;

                    string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
                //    string startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + ddlmutno.SelectedValue + @"\\" + fu1.FileName;
                //    string startPath1 = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + ddlmutno.SelectedValue + "\\";
                    string startPath = CreateDirectory(Convert.ToInt32(ddldoctype.SelectedValue))  + fu1.FileName;
                    string startPath1 = CreateDirectory(Convert.ToInt32(ddldoctype.SelectedValue));
                    if (!IsFIleExist(CreateDirectory(Convert.ToInt32(ddldoctype.SelectedValue)) + fu1.FileName))
                    {
                        fu1.SaveAs(startPath1  + fu1.FileName.ToString());
                    }

                 // startpath     D:\\MAHARASHTRA\\27\\8\\272700080346270000\\Objection Documents\\933\\CRF 58.pdf
                    //startpath1  D:\\MAHARASHTRA\\27\\8\\272700080346270000\\Objection Documents\\933\\\CRF 58.pdf

                    drow["doc_path"] = startPath;
                    drow["doc_name"] = ddldoctype.SelectedItem.Text;
                    
                    dt.Rows.Add(drow);
                    ViewState["alldata"] = dt;
                }
                else
                {
                    DataTable dt1 = new DataTable();
                    //this.createTbl(ref dt1, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name", 8);
                    this.createTbl(ref dt1, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code,file_type", 12);

                    DataRow drow = dt1.NewRow();
                    drow["district_code"] = Convert.ToString(Session["DistCode"]);
                    drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                   
                    if (Convert.ToBoolean(ViewState["flag1"]) == true)
                    {
                        drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                        drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                        drow["mut_date"] = lblmutdatedisplay.Text;
                        drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                        drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                        ViewState["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                    }
                    else
                    {
                        drow["ccode"] = Convert.ToString(ddlvillageoffline.SelectedValue.ToString().Trim());
                        drow["mut_no"] = Convert.ToString(txtmut_no.Text.ToString().Trim());
                        drow["mut_date"] = txtmut_date.Text;
                        drow["mut_type"] = Convert.ToInt32(ddlmut_type.SelectedValue);
                        drow["mut_status_code"] = Convert.ToInt32(ddlstatus.SelectedValue);
                        ViewState["mut_no"] = Convert.ToString(txtmut_no.Text.ToString().Trim());

                    }
                    drow["doc_type"] = ddldoctype.SelectedValue;
                    drow["file_type"] = "User Uploaded";
                    drow["file_name"] = fu1.FileName;

                    string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
                    string startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + Convert.ToInt32(ViewState["mut_no"]) + @"\\" + fu1.FileName;
                    string startPath1 = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + Convert.ToInt32(ViewState["mut_no"]) + "\\";
                    if (!IsFIleExist(CreateDirectory(Convert.ToInt32(ViewState["mut_no"])) + fu1.FileName))
                    {
                        fu1.SaveAs(startPath1 + "\\" + fu1.FileName.ToString());
                    }

                    drow["doc_path"] = startPath;
                    drow["doc_name"] = ddldoctype.SelectedItem.Text;
                   
                    dt1.Rows.Add(drow);
                    ViewState["alldata"] = dt1;
                }
                DataTable dt2 = (DataTable)ViewState["alldata"];
                grdfiles.DataSource =dt2;
                grdfiles.DataBind();
                grdfiles.Visible = true;
                //ddlstatus.ClearSelection();
                //ddlmut_type.ClearSelection();
                btnsave.Enabled = true;
                btnsave.Visible = true;
                pnlgrid.Visible = true;
                ddldoctype.ClearSelection();


                btnnewdoc.Enabled = true;
                lblfile.Enabled = false;
                lbltypename.Enabled = false;
                fu1.Enabled = false;
                ddldoctype.Enabled = false;
                btndocupload.Enabled = false;
                }
            }
            else
            {
                ShowMessage("कृपया दस्त अपलोड करा अथवा प्रकार निवडा.");
            }
        }
        else
        {
            ShowMessage("कृपया दस्त अपलोड करा .");
        }

    }
    protected void ShowMessage(string Message)
    {
        if (!string.IsNullOrEmpty(Message))
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('" + Message + " ...................!')", true);
    }
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = (DataTable)ViewState["alldata"];
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string startPath;
        startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + Convert.ToString(ddlmutno.SelectedValue.ToString().Trim()) + "\\";

        foreach (GridViewRow row in grdfiles.Rows)
        {

            if (row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddl = (DropDownList)row.FindControl("DropDownList1");
                Label file_name = (Label)row.FindControl("lblfile_name");
                if (ddl != null)
                {
                    string file_type = ddl.SelectedValue;
                    foreach (DataRow drall in dt.Select("file_name='" + file_name.Text + "'"))
                    {
                        drall["doc_type"] = file_type;
                        drall["doc_name"] = ddl.SelectedItem.Text;

                    }
                }
            }
        }
        dt.AcceptChanges();
        ViewState["alldata"] = dt;
    }
    protected void ddlstatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnldocupload.Visible = true;
        ddldoctype.DataSource=(DataSet)Session["dsfiletype"];
        ddldoctype.DataTextField = "type_name";
        ddldoctype.DataValueField = "type_code";
        ddldoctype.DataBind();
        ddldoctype.Items.Insert(0, "--दस्त प्रकार निवडा--");
        pnldocupload.Visible = true;
        pnlsave.Visible = true;
    }
    protected void ddlvillageoffline_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session["ccode"] = ddlvillageoffline.SelectedValue.ToString().Trim();
        txtmut_no.Text = "";
        txtmut_date.Text = "";

    }
    protected void txtmut_no_TextChanged(object sender, EventArgs e)
    {
        grdfiles.DataSource = null;
        grdfiles.DataBind();
        btnsave.Visible = false;
        grdfiles.Visible = false;
        if (txtmut_no.Text != "")
        {
            int count = Convert.ToInt32(objclscommfunedit.funReturnsingleValue(Convert.ToString(Session["DataBaseName"]), "select count(*) from " + Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files where ccode='" + Convert.ToString(Session["ccode"]).ToString() + "' and mut_no=" + txtmut_no.Text + ""));
            if (count > 0)
            {
                ShowMessage("टाकलेल्या फेरफार क्रमांकाची माहिती आधीच भरलेली आहे.");
                txtmut_date.Enabled = false;
                ddlmut_type.Enabled = false;
                ddlstatus.Enabled = false;
            }
            else
            {
                ViewState["alldata"] = null;
                txtmut_date.Enabled = true;
                ddlmut_type.Enabled = true;
                ddlstatus.Enabled = true;
                ViewState["mut_no"] = txtmut_no.Text.Trim();
                //DataSet dsfiletype = objCommFun.funReturnDataSet((string)Session["DataBaseName"], "select * from " + Session["SchemaName"].ToString() + ".tbl_documet_type_master");
                DataSet dsfiletype = (DataSet)Session["dsfiletype"];
                if (dsfiletype != null && dsfiletype.Tables[0].Rows.Count > 0)
                {

                    ddldoctype.DataSource = dsfiletype;
                    ddldoctype.DataTextField = "type_name";
                    ddldoctype.DataValueField = "type_code";
                    ddldoctype.DataBind();
                    ddldoctype.Items.Insert(0, "--दस्त प्रकार निवडा--");
                    pnldocupload.Visible = true;
                    pnlsave.Visible = true;

                }
            }
        }
        else
        {

            ShowMessage("कृपया फेरफार क्रमांक टाका..");
        }
        //objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type", "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"] + "','" + dr["ccode"] + "','" + dr["mut_no"] + "','" + dr["file_name"] + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + dr["doc_path"] + "','" + dr["doc_type"] + "'", ref dbCmd6);
    }
    protected void grdfiles_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdfiles.PageIndex = e.NewPageIndex;
        grdfiles.DataSource = (DataTable)ViewState["alldata"];
        grdfiles.DataBind();
    }

    public async Task generatereportstring()
    {
        mut_type = objCommFun.funReturnSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "mut_type", "ccode='" + Session["ccode"].ToString().Trim() + "' and mut_no=" + ddlmutno.SelectedValue.ToString() + "", "");

        Report_fabtnsearch_Click();
        Report6htmlcall();

    }
    protected void Report_fabtnsearch_Click()
    {
        try
        {
            NIC.WebLMISLibrary.DataBaseHandler dbHandler1 = new NIC.WebLMISLibrary.DataBaseHandler((clsUser)Session["User"]);

            //string commandText1 = "select mut_no,EXTRACT(DATE FROM TIMESTAMP mut_date) from mhrorpun_mul.mutregister where mut_no='" + txtmut_no.Text + "' and ccode='" + ddlgaon.SelectedValue + "'";
            string commandText1 = "select mut_no, to_char(mut_date,'dd/mm/yyyy') AS mut_date from " + Session["SchemaName"] + ".mutregister where mut_no='" + ddlmutno.SelectedValue.ToString() + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'";
            DbCommand dbCmd1 = dbHandler1.SetCommandText(commandText1, CommandType.Text);
            ds = dbHandler1.FillDataset(dbCmd1);
            if (ds.Tables[0].Rows.Count.ToString() == "0")
            {
                //lblmessage.Text = "Data not available for that mut_no.....";
                return;
            }
            // EXTRACT(HOUR FROM TIMESTAMP '2001-02-16 20:38:40');
            ds.Tables[0].Columns.Add("name", typeof(string));
            ds.Tables[0].Columns.Add("jilha", typeof(string));
            ds.Tables[0].Columns.Add("taluka", typeof(string));
            ds.Tables[0].Columns.Add("gaon", typeof(string));

            // Adding rows to new added columns************

            ViewState["districtname"] = Convert.ToString(Session["DistrictName"]);
            ViewState["talukaname"] = Convert.ToString(Session["TalukaName"]);
            ViewState["talathiname"] = Convert.ToString(Session["UserName"]);
            ViewState["gaon"] = Convert.ToString(Session["villagename"]);


            DataRow dr = ds.Tables[0].NewRow();
            dr["jilha"] = ViewState["districtname"].ToString();
            dr["taluka"] = ViewState["talukaname"].ToString();
            dr["gaon"] = ViewState["gaon"].ToString();
            ds.Tables[0].Rows[0][3] = dr["jilha"];
            ds.Tables[0].Rows[0][4] = dr["taluka"];
            ds.Tables[0].Rows[0][5] = dr["gaon"];


            NIC.WebLMISLibrary.DataBaseHandler dbHandler5 = new NIC.WebLMISLibrary.DataBaseHandler("Linkage Connection String1");
            //**************Fullname********************
            // select fullname from mhrorpun_mul.fpusers1 where username in (select username from mhrorpun_mul.m_officermast where ccode='272500060310250000' and user_type='2')
            DataSet ds2 = new DataSet();
            //string commandText12 = "select fullname from " + Session["SchemaName"] + ".fpusers1 where username in (select username from " + Session["SchemaName"] + ".m_officermast where ccode='" +hfCcode .Value + "' and user_type='2')";
            string commandText12 = "select marathiname from rcis_uni.fpusers1 where servarthid='" + Session["UserName"].ToString() + "'";
            DbCommand dbCmd12 = dbHandler5.SetCommandText(commandText12, CommandType.Text);
            ds2 = dbHandler5.FillDataset(dbCmd12);
            ds.Tables[0].Columns.Add("fullname", typeof(string));
            dr["fullname"] = ds2.Tables[0].Rows[0][0];
            ds.Tables[0].Rows[0][6] = dr["fullname"];

            //*******************showing Pins******************
            DataSet ds3 = new DataSet();
            //string CommandText3 = "select pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8 from  " + Session["SchemaName"] + ".form7 where ccode = '" + ddlgaon.SelectedValue + "'and numeric_pin='" + txtmut_no.Text + "'";
            //22/01/2016
            // string CommandText3 = "select distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8 from  " + Session["SchemaName"] + ".mut_kharedi where ccode = '" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + ddlmutno.SelectedValue.ToString()+ "' order by pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8";

            string CommandText3 = "";
            if (mut_type != "111")
            {
                CommandText3 = "select distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, case when or_code1=4 then 'नामंजूर' else (case when or_code4 not in (0,1) then 'मंजूर' else 'प्रलंबित' end) end as status from  " + Session["SchemaName"] + ".mut_kharedi where ccode = '" + Convert.ToString(Session["ccode"]) + "'and mut_no='" + ddlmutno.SelectedValue.ToString() + "'   order by pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8";

            }
            else
            {
                CommandText3 = "select distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, case when or_code1=4 then 'नामंजूर' else (case when or_code4 not in (0,1) then 'मंजूर' else 'प्रलंबित' end) end as status  from  " + Session["SchemaName"] + ".mut_kharedi where ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no in (select mut_no from  " + Session["SchemaName"] + ".tbl_deal_remark_change where ccode = '" + Convert.ToString(Session["ccode"]) + "' and  new_mut_no=" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + ") order by pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8";
            }
            DbCommand dbCmd3 = dbHandler1.SetCommandText(CommandText3, CommandType.Text);
            ds3 = dbHandler1.FillDataset(dbCmd3);
            if (ds3.Tables[0].Rows.Count.ToString() == "0")
            {
                // lblmessage.Text = "Data not available for that pins.........";
                return;
            }
            string pins = "";
            //pins = "0";

            try
            {

                //****************************Sajja & circle******************************

                DataSet ds4 = new DataSet();
                //string commandText12 = "select fullname from " + Session["SchemaName"] + ".fpusers1 where username in (select username from " + Session["SchemaName"] + ".m_officermast where ccode='" +hfCcode .Value + "' and user_type='2')";
                string commandText13 = "select sajja_name,circle_name from " + Session["SchemaName"] + ".m_village_census as v " +
                                        "join " + Session["SchemaName"] + ".m_sajja_census as s on v.sajja_code=s.sajja_code " +
                                        "join " + Session["SchemaName"] + ".m_circle_census as c on v.circle_code=c.circle_code " +

                                        "where v.ccode='" + Convert.ToString(Session["ccode"]) + "'";
                DbCommand dbCmd13 = dbHandler1.SetCommandText(commandText13, CommandType.Text);
                ds4 = dbHandler1.FillDataset(dbCmd13);
                if (ds4.Tables[0].Rows.Count > 0)
                {
                    ViewState["saja"] = ds4.Tables[0].Rows[0]["sajja_name"].ToString();
                    ViewState["circle"] = ds4.Tables[0].Rows[0]["circle_name"].ToString();


                }
                else
                {
                    ViewState["saja"] = "";
                    ViewState["circle"] = "";

                }



                ds4.Clear();
                //****************************circle officer******************************


                DataSet dsuser = objCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "(select login_id as circle_id from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_audit where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt32(ddlmutno.SelectedValue.ToString()) + " and login_id<>'' and or_code4 not in (0,1) order by timestatus limit 1) as mutregister", "circle_id", "", "");
                if (dsuser != null && dsuser.Tables[0].Rows.Count > 0 && dsuser.Tables[0].Rows[0][0].ToString() != "")
                {
                    NIC.WebLMISLibrary.DataBaseHandler dbHandlert = new NIC.WebLMISLibrary.DataBaseHandler("Linkage Connection String1");
                    DataSet dstalthiname = new DataSet();
                    //string commandText12 = "select fullname from " + Session["SchemaName"] + ".fpusers1 where username in (select username from " + Session["SchemaName"] + ".m_officermast where ccode='" +hfCcode .Value + "' and user_type='2')";
                    string commandText121 = "select marathiname from rcis_uni.fpusers1 where servarthid='" + Convert.ToString(dsuser.Tables[0].Rows[0][0]).Trim() + "'";
                    DbCommand dbCmd121 = dbHandlert.SetCommandText(commandText121, CommandType.Text);
                    dstalthiname = dbHandlert.FillDataset(dbCmd121);
                    if (dstalthiname != null && dstalthiname.Tables[0].Rows.Count > 0)
                    {
                        ViewState["CircleOfficer"] = dstalthiname.Tables[0].Rows[0][0].ToString();
                    }
                    else
                    {
                        ViewState["CircleOfficer"] = "";
                    }
                }
                else
                {
                    //commandText13 = "select distinct username from " + Session["SchemaName"] + ".m_officermast where ccode='" + Convert.ToString(Session["ccode"]) + "' and user_type='2'";
                    commandText13 = "SELECT distinct login_id , sr_no FROM " + Session["SchemaName"] + ".mutregister_audit where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt32(ddlmutno.SelectedValue.ToString()) + "  and circle_remark!=''  order by sr_no";
                    dbCmd13 = dbHandler1.SetCommandText(commandText13, CommandType.Text);
                    ds4 = dbHandler1.FillDataset(dbCmd13);
                    if (ds4 != null && ds4.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToString(ds4.Tables[0].Rows[0]["login_id"]) != "")
                        {
                            commandText13 = "select marathiname from rcis_uni.fpusers1 where servarthid='" + Convert.ToString(ds4.Tables[0].Rows[0]["login_id"]).Trim() + "'";
                            dbCmd13 = dbHandler5.SetCommandText(commandText13, CommandType.Text);
                            ds4.Clear();
                            ds4 = dbHandler5.FillDataset(dbCmd13);
                            ViewState["CircleOfficer"] = Convert.ToString(ds4.Tables[0].Rows[0]["marathiname"]);
                        }

                    }
                    else
                    {
                        ViewState["CircleOfficer"] = "";
                    }
                }
            }
            catch (Exception ex)
            {
                Session["ReportError"] = true;
                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                if (Session["UserName"] != null)
                    error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                else
                    error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }


            //************* Deal Text********************************
            DataSet ds1 = new DataSet();
            // string commandText11 = "select deal_text from " + Session["SchemaName"] + ".mut_deal where mut_no='" + ddlmutno.SelectedValue.ToString().Value + "' and ccode='" + Convert.ToString(Session["ccode"]) + "'";
            string commandText11 = "select distinct deal_text,length(deal_text) as len  from " + Session["SchemaName"] + ".mut_deal where mut_no='" + ddlmutno.SelectedValue.ToString() + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' order by len desc limit 1";
            DbCommand dbCmd11 = dbHandler1.SetCommandText(commandText11, CommandType.Text);
            ds1 = dbHandler1.FillDataset(dbCmd11);

            //if (ds1 == null || Convert.ToString(ds1.Tables[0].Rows[0][0]) == "")
            //{
            //    // string commandText11 = "select deal_text from " + Session["SchemaName"] + ".mut_deal where mut_no='" + ddlmutno.SelectedValue.ToString()+ "' and ccode='" + Convert.ToString(Session["ccode"]) + "'";
            //    commandText11 = "select deal_text from " + Session["SchemaName"] + ".mut_deal_audit where mut_no='" + ddlmutno.SelectedValue.ToString()+ "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and deal_text!='' order by sr_no desc limit 1";
            //    DbCommand dbCmd = dbHandler1.SetCommandText(commandText11, CommandType.Text);
            //    ds1 = dbHandler1.FillDataset(dbCmd);
            //}

            string[] array21;
            string[] array1;
            string newstr = "";
            string newstrcryst = "";
            //array1 = ds1.Tables[0].Rows[0][0].ToString().Split(new Char[] { '#', '-' });
            array1 = ds1.Tables[0].Rows[0][0].ToString().Split('#');
            ViewState["sign_data"] = Convert.ToString(ds1.Tables[0].Rows[0][0]);
            for (int j = 0; j < array1.Length; j++)
            {
                newstr += array1[j] + "<br />&nbsp;";
            }
            // array2 = newstr.Split(new Char[] { '-', '-' });
            array21 = newstr.Split('\n');

            ds.Tables[0].Columns.Add("deal_text1", typeof(string));
            dr["deal_text1"] = newstr;
            ds.Tables[0].Rows[0][7] = dr["deal_text1"];

            //new 
            array1 = ds1.Tables[0].Rows[0][0].ToString().Split('#');
            for (int j = 0; j < array1.Length; j++)
            {
                newstrcryst += array1[j] + '\n';
            }
            // array2 = newstr.Split(new Char[] { '-', '-' });
            array21 = newstrcryst.Split('\n');

            ds.Tables[0].Columns.Add("deal_cryst", typeof(string));
            dr["deal_cryst"] = newstrcryst.Replace("<br/>", "").Replace("&nbsp;", "").Replace("@", ""); ;
            ds.Tables[0].Rows[0][8] = dr["deal_cryst"];

            // string commandText11 = "select deal_text from " + Session["SchemaName"] + ".mut_deal where mut_no='" + ddlmutno.SelectedValue.ToString()+ "' and ccode='" + Convert.ToString(Session["ccode"]) + "'";
            // string commandTextremark = "select case when (notice_board_date is null or notice_board_date='') then circle_remark else notice_board_date ||' <br/> '||circle_remark end as circle_remark from " + Session["SchemaName"] + ".mutregister where mut_no='" + ddlmutno.SelectedValue.ToString()+ "' and ccode='" + Convert.ToString(Session["ccode"]) + "'";

            string commandTextremark = " select distinct case when (notice_board_date is null or notice_board_date='') then  circle_remark||'<br/><br/>'||string_agg( 'हरकत दिनांक :'||(case when objection_date::text is null or objection_date::text='' then '' else objection_date::text end)::text ||'<br/>'||'हरकतीचा तपशील :'||(case when objection_remark is null then '' else objection_remark end),'<br/><br/>')  else   notice_board_date ||' <br/> '||circle_remark||'<br/><br/>'||string_agg('हरकत दिनांक :'||(case when objection_date::text is null or objection_date::text ='' then '' else objection_date::text end)::text ||'<br/>'||'हरकतीचा तपशील :'||(case when objection_remark is null then '' else objection_remark end),'<br/><br/>')   end as circle_remark from  " + Session["SchemaName"] + ".mutregister as a left join (select distinct ccode,mut_no,TO_CHAR(objection_date,'dd/mm/yyyy') as objection_date,objection_remark from  " + Session["SchemaName"] + ".objection_details where ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no=" + ddlmutno.SelectedValue.ToString() + ") as b  on a.ccode=b.ccode and a.mut_no=b.mut_no and a.mut_no=b.mut_no  where  a.ccode='" + Convert.ToString(Session["ccode"]) + "' and  a.mut_no='" + ddlmutno.SelectedValue.ToString() + "' group by notice_board_date,circle_remark";


            DbCommand dbCmdremark = dbHandler1.SetCommandText(commandTextremark, CommandType.Text);
            string dsremark = dbHandler1.ExecuteScalarstring(dbCmdremark);

            ds.Tables[0].Columns.Add("circle_remark", typeof(string));
            dr["circle_remark"] = dsremark;
            ds.Tables[0].Rows[0]["circle_remark"] = dr["circle_remark"];



            if (ds3.Tables[0].Rows.Count <= 1)
            {
                // ds.Tables[0].Columns.Add("pin", typeof(string));
                // for(int i=0;i<ds3.Tables[0].Rows.Count ;i++)
                //{
                if (ddlmutno.SelectedValue.ToString() != "")
                {

                    if (ds3.Tables[0].Rows[0][0].ToString() != "")
                    {
                        pins = pins + "/" + ds3.Tables[0].Rows[0][0].ToString();
                    }
                    if (ds3.Tables[0].Rows[0][1].ToString() != "")
                    {
                        pins = pins + "/" + ds3.Tables[0].Rows[0][1].ToString();
                    }
                    if (ds3.Tables[0].Rows[0][2].ToString() != "")
                    {
                        pins = pins + "/" + ds3.Tables[0].Rows[0][2].ToString();
                    }
                    if (ds3.Tables[0].Rows[0][3].ToString() != "")
                    {
                        pins = pins + "/" + ds3.Tables[0].Rows[0][3].ToString();
                    }
                    if (ds3.Tables[0].Rows[0][4].ToString() != "")
                    {
                        pins = pins + "/" + ds3.Tables[0].Rows[0][4].ToString();
                    }
                    if (ds3.Tables[0].Rows[0][5].ToString() != "")
                    {
                        pins = pins + "/" + ds3.Tables[0].Rows[0][5].ToString();
                    }
                    if (ds3.Tables[0].Rows[0][6].ToString() != "")
                    {
                        pins = pins + "/" + ds3.Tables[0].Rows[0][6].ToString();
                    }
                    if (ds3.Tables[0].Rows[0][7].ToString() != "")
                    {
                        pins = pins + "/" + ds3.Tables[0].Rows[0][7].ToString();
                    }
                    if (ds3.Tables[0].Rows[0][8].ToString() != "")
                    {
                        pins = pins + "/" + ds3.Tables[0].Rows[0][8].ToString();
                    }

                    ds.Tables[0].Columns.Add("pin", typeof(string));
                    dr["pin"] = pins.TrimStart('/');
                    ds.Tables[0].Rows[0]["pin"] = Convert.ToString(dr["pin"]) + " (" + ds3.Tables[0].Rows[0][9].ToString() + ")";
                    dr["pin"].ToString().TrimEnd(new char[] { ',', ' ' });
                    ViewState["pins"] = dr["pin"];
                    // ds3.Tables[0].Rows.Count;
                    //}
                }
                ds.Tables[0].Columns.Add("total", typeof(Int32));
                dr["total"] = ds3.Tables[0].Rows.Count;
                ds.Tables[0].Rows[0][11] = dr["total"];
            }
            else
            {
                if (ddlmutno.SelectedValue.ToString() != "")
                {
                    ds.Tables[0].Columns.Add("pin", typeof(string));
                    // string pins;
                    for (int i = 0; i < ds3.Tables[0].Rows.Count; i++)
                    {
                        string pins1 = "";
                        if (ds3.Tables[0].Rows[i][0].ToString() != "")
                        {

                            pins1 = pins1 + "/" + ds3.Tables[0].Rows[i][0].ToString();
                        }
                        if (ds3.Tables[0].Rows[i][1].ToString() != "")
                        {
                            pins1 = pins1 + "/" + ds3.Tables[0].Rows[i][1].ToString();
                        }
                        if (ds3.Tables[0].Rows[i][2].ToString() != "")
                        {
                            pins1 = pins1 + "/" + ds3.Tables[0].Rows[i][2].ToString();
                        }
                        if (ds3.Tables[0].Rows[i][3].ToString() != "")
                        {
                            pins1 = pins1 + "/" + ds3.Tables[0].Rows[i][3].ToString();
                        }
                        if (ds3.Tables[0].Rows[i][4].ToString() != "")
                        {
                            pins1 = pins1 + "/" + ds3.Tables[0].Rows[i][4].ToString();
                        }
                        if (ds3.Tables[0].Rows[i][5].ToString() != "")
                        {
                            pins1 = pins1 + "/" + ds3.Tables[0].Rows[i][5].ToString();
                        }
                        if (ds3.Tables[0].Rows[i][6].ToString() != "")
                        {
                            pins1 = pins1 + "/" + ds3.Tables[0].Rows[i][6].ToString();
                        }
                        if (ds3.Tables[0].Rows[i][7].ToString() != "")
                        {
                            pins1 = pins1 + "/" + ds3.Tables[0].Rows[i][7].ToString();
                        }
                        if (ds3.Tables[0].Rows[i][8].ToString() != "")
                        {
                            pins1 = pins1 + "/" + ds3.Tables[0].Rows[i][8].ToString();
                        }
                        //dr["pin"] = ds3.Tables[0].Rows[i][0] + ",";
                        dr["pin"] = dr["pin"] + pins1.TrimStart('/');
                        dr["pin"] = Convert.ToString(dr["pin"]) + " (" + ds3.Tables[0].Rows[i][9].ToString() + ")" + ", ";
                        ds.Tables[0].Rows[0]["pin"] = dr["pin"].ToString().TrimEnd(new char[] { ',', ' ' });
                        ViewState["pins"] = dr["pin"].ToString().TrimEnd(new char[] { ',', ' ' });
                    }

                    ds.Tables[0].Columns.Add("total", typeof(Int32));
                    dr["total"] = ds3.Tables[0].Rows.Count;
                    ds.Tables[0].Rows[0][11] = dr["total"];

                }



            }
            string last_mut_date = "";
            DataSet dsmutregister1 = objSellerDetail.FillDataset(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), "max(notice_issue_date)", "mutregister", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt32(ddlmutno.SelectedValue.ToString()) + "");
            if (dsmutregister1.Tables[0].Rows[0][0].ToString() != "")
            {
                last_mut_date = dsmutregister1.Tables[0].Rows[0][0].ToString().Split(' ')[0];
            }
            ds.Tables[0].Columns.Add("date_new", typeof(string));
            if (last_mut_date != "")
                ds.Tables[0].Rows[0]["date_new"] = last_mut_date;

            DataSet dsusername = objSellerDetail.FillDataset(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), "talathi_id", "mutregister", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt32(ddlmutno.SelectedValue.ToString()));
            if (dsusername.Tables[0].Rows[0][0].ToString() != "")
            {
                NIC.WebLMISLibrary.DataBaseHandler dbHandlert = new NIC.WebLMISLibrary.DataBaseHandler("Linkage Connection String1");
                DataSet dstalthiname = new DataSet();
                //string commandText12 = "select fullname from " + Session["SchemaName"] + ".fpusers1 where username in (select username from " + Session["SchemaName"] + ".m_officermast where ccode='" +hfCcode .Value + "' and user_type='2')";
                string commandText121 = "select marathiname from rcis_uni.fpusers1 where servarthid='" + Convert.ToString(dsusername.Tables[0].Rows[0][0]).Trim() + "'";
                DbCommand dbCmd121 = dbHandlert.SetCommandText(commandText121, CommandType.Text);
                dstalthiname = dbHandlert.FillDataset(dbCmd121);
                ds.Tables[0].Columns.Add("talthi_name", typeof(string));
                if (dstalthiname != null && dstalthiname.Tables[0].Rows.Count > 0)
                {
                    ds.Tables[0].Rows[0]["talthi_name"] = dstalthiname.Tables[0].Rows[0][0].ToString();
                    Session["talathiname"] = dstalthiname.Tables[0].Rows[0][0].ToString();
                }
                else
                {
                    ds.Tables[0].Rows[0]["talthi_name"] = "";
                    Session["talathiname"] = "";
                }


            }
            ds.Tables[0].Columns.Add("saja", typeof(string));
            dr["saja"] = Convert.ToString(ViewState["saja"]);
            ds.Tables[0].Rows[0]["saja"] = dr["saja"];

            ds.Tables[0].Columns.Add("mandal", typeof(string));
            dr["mandal"] = Convert.ToString(ViewState["circle"]);
            ds.Tables[0].Rows[0]["mandal"] = dr["mandal"];

            ds.Tables[0].Columns.Add("circlename", typeof(string));
            dr["circlename"] = Convert.ToString(ViewState["CircleOfficer"]);
            ds.Tables[0].Rows[0]["circlename"] = dr["circlename"];


        }
        catch (Exception ex)
        {
            Session["ReportError"] = true;
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }

    protected void Report6htmlcall()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("  <head>");
        sb.Append("<style type='text/css'>");
        sb.Append(".clsbody");
        sb.Append("{");
        sb.Append("font-family: 'Sakal Marathi';");
        sb.Append("}");
        sb.Append(" </style>");
        sb.Append("<meta http-equiv='content-type' content='text/html; charset=utf-8' />");
        sb.Append("  </head>");

        // sb.Append("<body background='Image/Landscape_watermark.jpg' >");
        sb.Append("<body style='background-color:#F5F5DC'>");
        sb.Append("<table class='clsbody' border='0' cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<thead>");
        sb.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;गाव नमुना ६</b></td><br /> </font></tr>");
        sb.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;फेरफार  नोंदवही ( फेरफार पत्रक )</b></td><br /> </font></tr>");
        sb.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;[ महाराष्ट्र जमीन महसुल अधिकार अभिलेख आणि नोंदवह्या ( तयार करणे व सुस्थितीत ठेवणे ) नियम, १९७१ यातील नियम १० ]</b></td><br /> </font></tr>");
        sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
        sb.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");

        sb.Append("<td width='33%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal' ><b>&nbsp;गाव : &nbsp;</b>" + Convert.ToString(ViewState["gaon"]) + "</font></td>");
        sb.Append("<td width='33%' valign='top'>");
        sb.Append("<p align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;तालुका : </b> &nbsp;" + Convert.ToString(ViewState["talukaname"]) + "</font></td>");
        sb.Append("<td width='34%' valign='top'>");
        sb.Append("<p align='center'><font size='2' face='Sakal Marathi Normal'><b>जिल्हा : </b> &nbsp;" + Convert.ToString(ViewState["districtname"]) + "</font></td>"); //TalukaName
        sb.Append("<br/>");
        sb.Append("</tr>");
        sb.Append("</table>");
        sb.Append("</thead>");
        sb.Append("<tbody>");

        string certDate = "";
        try
        {
            NIC.WebLMISLibrary.DataBaseHandler dbHandler1 = new NIC.WebLMISLibrary.DataBaseHandler((clsUser)Session["User"]);
            string commandTextremark2 = "select Count(*) from " + Session["SchemaName"] + ".mut_kharedi where mut_no='" + ddlmutno.SelectedValue.ToString() + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and (or_code4=0 or or_code4=1)";
            DbCommand dbCmdremark2 = dbHandler1.SetCommandText(commandTextremark2, CommandType.Text);
            string cnt = dbHandler1.ExecuteScalarstring(dbCmdremark2);

            if (Convert.ToInt32(cnt) == 0)
            {
                string commandTextremark = "select min(timestatus) from " + Session["SchemaName"] + ".mut_kharedi_audit where mut_no='" + ddlmutno.SelectedValue.ToString() + "' and ccode='" + Convert.ToString(Session["ccode"]) + "' and or_code4!=0 and or_code4!=1";
                DbCommand dbCmdremark = dbHandler1.SetCommandText(commandTextremark, CommandType.Text);
                certDate = dbHandler1.ExecuteScalarstring(dbCmdremark);
                if (certDate != "")
                {
                    certDate = certDate.Split(' ')[0];
                }
                Session["certDate"] = certDate;
            }
            else
            {
                Session["certDate"] = "";
            }

        }
        catch (Exception ex)
        {
            Session["ReportError"] = true;
        }


        sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
        sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
        sb.Append("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;&nbsp;नोंदीचा अनुक्रमांक</b> </font></td>");
        sb.Append("<td width='50%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;संपादन केलेल्या अधिकाराचे स्वरुप</b> </font></td>");
        try
        {

            string gutwari = "";
            NIC.WebLMISLibrary.DataBaseHandler dbHandler1 = new NIC.WebLMISLibrary.DataBaseHandler((clsUser)Session["User"]);
            string commandTextremark = "select gutwari from " + Session["SchemaName"] + ".m_village_census where  ccode='" + Convert.ToString(Session["ccode"]) + "'";
            DbCommand dbCmdremark = dbHandler1.SetCommandText(commandTextremark, CommandType.Text);
            gutwari = dbHandler1.ExecuteScalarstring(dbCmdremark);
            if (gutwari != "" && gutwari == "Y")
            {
                sb.Append("<td width='10%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;परिणाम झालेले गट क्रमांक </b> </font></td>");

            }
            else
            {
                sb.Append("<td width='10%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;परिणाम झालेले भुमापन व उपविभाग क्रमांक </b> </font></td>");

            }

        }
        catch (Exception ex)
        {
            Session["ReportError"] = true;
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
        string padnam = "";
        try
        {


            NIC.WebLMISLibrary.DataBaseHandler dbHandler1 = new NIC.WebLMISLibrary.DataBaseHandler((clsUser)Session["User"]);
            string commandTextremark = "select table_name from " + Session["SchemaName"] + ".mutregister where  ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlmutno.SelectedValue.ToString();
            DbCommand dbCmdremark = dbHandler1.SetCommandText(commandTextremark, CommandType.Text);
            padnam = dbHandler1.ExecuteScalarstring(dbCmdremark);
            if (padnam != "" && padnam == "SRO")
            {
                padnam = "फेरफार कक्ष";
            }
            else
            {
                padnam = "";

            }

        }
        catch (Exception ex)
        {
            Session["ReportError"] = true;
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

        sb.Append("<td width='30%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;अधिकाऱ्याचे नाव ,  आद्याक्षरी व शेरा </b> </font></td>");
        sb.Append("</tr>");
        sb.Append("<br/>");


        sb.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
        sb.Append("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + ds.Tables[0].Rows[0]["mut_no"] + "</font></td>");



        if (mut_type == "102" || mut_type == "103" || mut_type == "108" || mut_type == "109" || mut_type == "110" || mut_type == "111" || mut_type == "112" || mut_type == "113" || mut_type == "114" || mut_type == "115" || mut_type == "117" || mut_type == "118" || mut_type == "119" || mut_type == "120" || mut_type == "121" || mut_type == "122" || mut_type == "123" || mut_type == "124" || mut_type == "125")
        {
            sb.Append("<td width='50%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>&nbsp;" + ds.Tables[0].Rows[0]["deal_text1"].ToString().Replace("\n", "<br/>").Replace("@", "") + "<br/><br/>हितसंबधितांना नोटीस बजावल्याचा  दि. : आदेश नोंद  <br/>फेरफार नोंद निर्गतीचा दि. " + certDate);
        }
        else
        {
            sb.Append("<td width='50%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>&nbsp;" + ds.Tables[0].Rows[0]["deal_text1"].ToString().Replace("\n", "<br/>").Replace("@", "") + "<br/><br/>हितसंबधितांना नोटीस बजावल्याचा  दि. " + ds.Tables[0].Rows[0]["date_new"] + "<br/>फेरफार नोंद निर्गतीचा दि. " + certDate);
        }
        if (Convert.ToString(ViewState["saja"]) != "")
        {
            // sb.Append("<table width='100%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>( " + Convert.ToString(Session["talathiname"]) + ")<br/>ग्राम महसूल अधिकारी " + padnam + "<br/>  " + lblvillagename.Text + " साझा " + Convert.ToString(ViewState["saja"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"] + " </font><td/></tr></table>");

            if (Convert.ToString(Session["talathiname"]) != string.Empty)
            {
                sb.Append("<table width='100%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>( " + Convert.ToString(Session["talathiname"]) + " ) <br/>ग्राम महसूल अधिकारी " + padnam + " <br/>  साजा " + Convert.ToString(ViewState["saja"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + " </font><td/></tr></table>");
            }
            else
            {
                sb.Append("<table width='100%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>ग्राम महसूल अधिकारी " + padnam + "  <br/>  साजा " + Convert.ToString(ViewState["saja"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + " </font><td/></tr></table>");
            }
        }
        else
        {
            // sb.Append("<table width='100%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>( " + Convert.ToString(Session["talathiname"]) + ")<br/>ग्राम महसूल अधिकारी " + padnam + ",  " + lblvillagename.Text + "<br/> साझा " + Convert.ToString(ViewState["saja"]) + " ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"] + " </font><td/></tr></table>");

            if (Convert.ToString(Session["talathiname"]) != string.Empty)
            {
                sb.Append("<table width='100%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>( " + Convert.ToString(Session["talathiname"]) + " ) <br/>ग्राम महसूल अधिकारी " + padnam + "  <br/>  साजा &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + " </font><td/></tr></table>");
            }
            else
            {
                sb.Append("<table width='100%'><tr><td style='text-align:right'><font size='2' face='Sakal Marathi Normal'><br/>ग्राम महसूल अधिकारी " + padnam + "  <br/>  साजा &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;ता. " + Convert.ToString(Session["TalukaName"]) + " जि. " + Convert.ToString(Session["DistrictName"]) + " </font><td/></tr></table>");
            }
        }
        sb.Append("</font></td>");

        //if (mut_type == "125")
        //{
        //    sb.Append("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>" + ds.Tables[0].Rows[0]["pin"] + "&nbsp;<br/><br/><br/>&nbsp;<b>एकूण :</b> &nbsp;   &nbsp; </font></td>");
        //}
        //else
        //{
        sb.Append("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>" + ds.Tables[0].Rows[0]["pin"] + "&nbsp;<br/><br/><br/>&nbsp;<b>एकूण :</b> &nbsp;" + ds.Tables[0].Rows[0]["total"] + "&nbsp; </font></td>");
        // sb.Append("<td width='28%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>&nbsp;" + ds.Tables[0].Rows[0]["circle_remark"]);
        // }
        if (Convert.ToString(ViewState["CircleOfficer"]) != string.Empty)
        {
            sb.Append("<td width='30%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> &nbsp;" + ds.Tables[0].Rows[0]["circle_remark"].ToString() + "<BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><font size='2' face='Sakal Marathi Normal'>&nbsp; ( " + Convert.ToString(ViewState["CircleOfficer"]) + "  ) <br/>&nbsp; मंडळ अधिकारी <br/>&nbsp; मंडळ :  " + Convert.ToString(ViewState["circle"]) + " <br/>&nbsp; ता. : " + Convert.ToString(Session["TalukaName"]) + "<br/>&nbsp; जि. : " + Convert.ToString(Session["DistrictName"]) + "<br/>&nbsp; दि.  : " + certDate + " </font></td>");
        }
        else
        {
            sb.Append("<td width='30%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> &nbsp;" + ds.Tables[0].Rows[0]["circle_remark"].ToString() + "<BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><font size='2' face='Sakal Marathi Normal'>&nbsp;  <br/>&nbsp; मंडळ अधिकारी<br/>&nbsp; मंडळ :  " + Convert.ToString(ViewState["circle"]) + " <br/>&nbsp; ता. : " + Convert.ToString(Session["TalukaName"]) + "<br/>&nbsp; जि. : " + Convert.ToString(Session["DistrictName"]) + "<br/>&nbsp; दि.  : " + certDate + " </font></td>");
        }
        // sb.Append("<td width='30%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> &nbsp;" + ds.Tables[0].Rows[0]["circle_remark"].ToString() + " &nbsp;<BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><BR/><font size='2' face='Sakal Marathi Normal'>&nbsp;  &nbsp;" + Convert.ToString(ViewState["CircleOfficer"]) + "<br/>&nbsp; मंडळ अधिकारी :-  " + Convert.ToString(ViewState["circle"]) + " <br/>&nbsp;ता.: " + Convert.ToString(Session["TalukaName"]) + "<br/>&nbsp; जि.: " + Convert.ToString(Session["DistrictName"] + "<br/>&nbsp; दि.: " + certDate + "</font></td>");
        sb.Append("</tr>");
        sb.Append("<br/>");

        sb.Append("</tbody>");
        sb.Append("</table>");



        sb.Append("<body>");


        Session["Htmlstring"] = sb;
        // return;

        //Response.Write(sb.ToString());

        try
        {
            //Bitmap finalImage = HtmlToImageConverter.CreateImage(sb.ToString(),false);
            //finalImage.Save(Page.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Jpeg);
            //Page.Response.ContentType = "image/jpeg";

            // Response.Write(sb.ToString());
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
    public void generateReport6_html_pdf()
    {
        string htmlContent = "";

        if (Convert.ToString(Convert.ToString(Session["Htmlstring"])) == null || Convert.ToString(Convert.ToString(Session["Htmlstring"])) == "")
        {
            ShowMessage("Error to Generate Report 6 A  ... !!");
            return;
        }
        htmlContent = "<html>" + Convert.ToString(Convert.ToString(Session["Htmlstring"])) + "</html>";
        var htmlToPdf = new HtmlToPdfConverter();
        // string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";
        //string outputFilePath = Path.Combine(CreateDirectory(), Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "_report6D.pdf");
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string outputFilePath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + ddlmutno.SelectedValue + @"\\" + ddlmutno.SelectedValue.ToString().Trim() + "_report6D.pdf";
        // Correct method call
        //htmlToPdf.GeneratePdf(htmlContent, null, outputFilePath);

        if (!IsFIleExist(CreateDirectory(04) + ddlmutno.SelectedValue.ToString().Trim() + "_report6D.pdf"))
        {
             
        }
        try
        {
            byte[] pdfBytes = htmlToPdf.GeneratePdf(htmlContent);
            File.WriteAllBytes(outputFilePath, pdfBytes);
            Console.WriteLine("PDF successfully generated and saved to: {outputFilePath}");



            DataTable dt = (DataTable)ViewState["alldata"];
            if (dt != null)
            {
                DataRow drow = dt.NewRow();
                drow["district_code"] = Convert.ToString(Session["DistCode"]);
                drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                drow["doc_type"] = "04";
                drow["file_type"] = "System Generated";
                drow["file_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "_report6D.pdf";
                drow["doc_name"] = "";
                drow["doc_path"] = outputFilePath;
                drow["mut_date"] = lblmutdatedisplay.Text;
                drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                dt.Rows.Add(drow);
                ViewState["alldata"] = dt;
                grdfiles.DataSource = dt;
                grdfiles.DataBind();
            }
            else
            {
                DataTable dtnew = new DataTable();
               // this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name", 8);
                //this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code", 11);//
                this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code,file_type", 12);
              
                DataRow drow = dtnew.NewRow();
                drow["district_code"] = Convert.ToString(Session["DistCode"]);
                drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                drow["doc_type"] = "04";
                drow["file_type"] = "System Generated";
                drow["file_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "_report6D.pdf";
                drow["doc_name"] = "";
               
                drow["doc_path"] = outputFilePath;
                drow["mut_date"] = lblmutdatedisplay.Text;
                drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                dtnew.Rows.Add(drow);
                ViewState["alldata"] = dtnew;
                grdfiles.DataSource = dtnew;
                grdfiles.DataBind();
                grdfiles.Visible = true;
            }


            grdfiles.Enabled = true;


        }
        catch (Exception esd)
       { 


        }

    }

    protected void btngeneratesifile_Click(object sender, EventArgs e)
    {


        //DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "distinct dist_code, taluka_code, ccode, mut_no, file_name, timestatus,sevarthid,docpath", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(Convert.ToString(Session["MutationDetail"]).Split('#')[0]), "");

        DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "distinct dist_code, taluka_code, ccode, mut_no, file_name, timestatus,sevarthid,docpath,mut_date", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(ViewState["mut_no"]), "");


        string uniqid = obj.funReturnvfviuniqueid(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), "03");
        Session["File_Unique_id"] = uniqid;
        string mut_date = string.Empty;
        mut_date = ds.Tables[0].Rows[0]["mut_date"].ToString();
        string filepath = string.Empty;
        using (Document document = new Document(iTextSharp.text.PageSize.A4, 36, 36, 36, 36)) // Adjusted margins
        {
          //  string filepath = CreateDirectory() + @"\\" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "_SI_File.pdf";
              filepath = CreateDirectorySIfiles()  + Convert.ToString(ViewState["mut_no"]) + "_SI_File.pdf";
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filepath, FileMode.Create));

            Session["SIFile_Path"] = filepath;
            // Set custom event for header and footer
            PdfHeaderFooter eventHelper = new PdfHeaderFooter(uniqid, "Document Retrieval System")
            {
                // Title = "Document Retrieval System";
            };

            writer.PageEvent = eventHelper;

            document.Open();
            PdfContentByte cb = writer.DirectContent;

            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    string filesignature = dr["file_name"].ToString().Split('.')[1];
                    string fpath = dr["docpath"].ToString();
                    string filestring = Fileread.base64readfile(fpath);
                    byte[] fileBytes = Convert.FromBase64String(filestring);

                    if (filesignature.StartsWith("pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        PdfReader reader = new PdfReader(fileBytes);
                        for (int i = 1; i <= reader.NumberOfPages; i++)
                        {
                            document.NewPage();
                            PdfImportedPage page = writer.GetImportedPage(reader, i);
                            float pageWidth = document.PageSize.Width;
                            float pageHeight = document.PageSize.Height;

                            // Ensure the page content fits
                            float scale = Math.Min(pageWidth / page.Width, pageHeight / page.Height);
                            cb.AddTemplate(page, scale, 0, 0, scale, 0, 0);
                        }
                    }
                    else if (filesignature.Equals("jpg", StringComparison.OrdinalIgnoreCase) ||
                             filesignature.Equals("jpeg", StringComparison.OrdinalIgnoreCase) ||
                             filesignature.Equals("png", StringComparison.OrdinalIgnoreCase))
                    {
                        iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(fileBytes);
                        float maxWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                        float maxHeight = document.PageSize.Height - document.TopMargin - document.BottomMargin;
                        image.ScaleToFit(maxWidth, maxHeight);
                        image.Alignment = Element.ALIGN_CENTER;
                        document.Add(image);
                        document.Add(new Paragraph("\n"));
                    }
                }
            }

            document.Close();
        }

        obj.funUpdateValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_files", "verification_id='" + uniqid + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(ViewState["mut_no"]));
        obj.funUpdateValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_si_files", "verification_id='" + uniqid + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt64(ViewState["mut_no"]));


        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString();
        using (DbConnection connection = new NpgsqlConnection(_connectionString))
        {
            connection.Open();

            using (DbTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    DbCommand dbCmd6;
                    using (dbCmd6 = connection.CreateCommand())
                    {
                        
                        //    objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_si_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type,mut_date,mut_type,mut_status_code", "'" + Convert.ToString(Session["DistCode"]) + "','" + Convert.ToString(Session["TalukaCode"]) + "','" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToInt64(ViewState["mut_no"]) + "','" + Convert.ToString(ViewState["mut_no"]) + "_SI_File.pdf" + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + Session["SIFile_Path"] + "',' SI','" + Convert.ToDateTime(this.lblmutdatedisplay.Text).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(ViewState["mut_type"]) + "','" + Convert.ToInt32(ViewState["status"]) + "'", ref dbCmd6);
                        objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_doc_retrieval_si_files", "dist_code,taluka_code,ccode,mut_no,file_name,timestatus,sevarthid,desg,docpath,doc_type,mut_date,mut_type,mut_status_code", "'" + Convert.ToString(Session["DistCode"]) + "','" + Convert.ToString(Session["TalukaCode"]) + "','" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToInt64(ViewState["mut_no"]) + "','" + Convert.ToString(ViewState["mut_no"]) + "_SI_File.pdf" + "',Now(),'" + Convert.ToString(Session["UserName"]) + "','T','" + Session["SIFile_Path"] + "',' SI','" + Convert.ToDateTime(mut_date).ToString("yyyy-MM-dd") + "','" + Convert.ToInt32(ViewState["mut_type"]) + "','" + Convert.ToInt32(ViewState["status"]) + "'", ref dbCmd6);
                         

                    }
                    transaction.Commit();
                    bindmutno();
                    ddlmutno.Enabled = false;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    string popupScript = "<script language='javascript'>alert('updateRecord : " + ex.Message.Replace("'", " ") + " ');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }

            }
            connection.Close();
        }

                           
        btngeneratesifile.Enabled = false;
        btnviewsiile.Enabled = true;
        btnviewsiile.Visible = true;
        btnnewdoc.Enabled = false;
        ShowMessage("फाईल यशस्वीरित्या तयार झाली आहे ...!");

       // string filepath = CreateDirectory() + @"\\" + Convert.ToString(ViewState["mut_no"]) + "_SI_File.pdf";
        Session["path"] = filepath;
         

        

        //using (Document document = new Document())
        //{
            
        //    string filepath = CreateDirectory() + @"\\" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "_SI_File.pdf";
        //    PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filepath, FileMode.Create));

        //    Session["SIFile_Path"] = filepath;
        //    // Set custom event for header and footer
        //    PdfHeaderFooter eventHelper = new PdfHeaderFooter
        //    {
        //        Title = "Document Retrieval System"
        //    };
        //    writer.PageEvent = eventHelper;
        //    document.Open();
        //    PdfContentByte cb = writer.DirectContent;
        //    if (ds.Tables[0].Rows.Count > 0)
        //    {
        //        foreach (DataRow dr in ds.Tables[0].Rows)
        //        {
        //            string filesignature = dr["file_name"].ToString().Split('.')[1];
        //           // string fpath = CreateDirectory() + @"\\" + Convert.ToString(Session["MutationDetail"]).Split('#')[0] + @"\\" + dr["file_name"];
        //           string fpath =dr["docpath"].ToString();
        //            string filestring = Fileread.base64readfile(fpath);
        //            byte[] fileBytes = Convert.FromBase64String(filestring);
        //            if (filesignature.StartsWith("pdf") || filesignature.StartsWith("PDF"))
        //            {
        //                PdfReader reader = new PdfReader(fileBytes);
        //                for (int i = 1; i <= reader.NumberOfPages; i++)
        //                {
        //                    document.NewPage();
        //                    PdfImportedPage page = writer.GetImportedPage(reader, i);
        //                    cb.AddTemplate(page, 0, 0);
        //                }
        //            }
        //            else if (filesignature == "JPG" || filesignature == "JPEG" || filesignature == "PNG" | filesignature == "jpg" || filesignature == "jpeg" || filesignature == "png" || filesignature == "?jpg" || filesignature == "?jpeg" || filesignature == "?png" || filesignature == "?JPG" || filesignature == "?JPEG" || filesignature == "?PNG" || filesignature == "%jpg" || filesignature == "%jpeg" || filesignature == "%png" || filesignature == "%JPG" || filesignature == "%JPEG" || filesignature == "%PNG" || filesignature.StartsWith("\xFF\xD8\xFF") || filesignature.StartsWith("\x89\x50\x4E\x47")) // JPEG or PNG
        //            {
        //                iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(fileBytes);
        //                float maxWidth = 500f; // Specify the maximum width
        //                float maxHeight = 600f; // Specify the maximum height
        //                image.ScaleToFit(maxWidth, maxHeight);
        //                image.Alignment = Element.ALIGN_CENTER;
        //                document.Add(image);
        //                document.Add(new Paragraph("\n"));
        //            }
        //        }

        //    }
        //    document.Close();
        //}
       
        //btngeneratesifile.Enabled = false;
        //btnviewsiile.Enabled = true;
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

    }
    protected void btnviewsiile_Click(object sender, EventArgs e)
    {
        if (Session["SIFile_Path"] != null && Session["SIFile_Path"] != "")
        {
            string strPDFFile = Convert.ToString(Session["path"]);
            byte[] pdfData = File.ReadAllBytes(strPDFFile);
            hf.Value = Convert.ToBase64String(pdfData);
            Session["pdfData"]= pdfData;
            hfdate.Value = DateTime.Now.ToString("ddd MMM d HH:mm:ss \"UTC\"zzz yyyy");
            int[] PosArray = ReadY(strPDFFile);
            for (int iArray = 0; iArray <= PosArray.Length - 1; iArray++)
            {
                hfyd.Value += PosArray[iArray].ToString() + ",";
            }
            hfyd.Value = hfyd.Value.Substring(0, hfyd.Value.Length - 1);
            btnsign.Visible = true;

            Session["docpath"] = Convert.ToString(Session["SIFile_Path"]);
            ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script> window.open('{0}','height=200,width=400,status=yes,toolbar=no,menubar=no,location=no');</script>", "utility_pgDocument.aspx"));
        }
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

    protected void btnsign_Click(object sender, EventArgs e)
    {
      //Session["hf"] = hf.Value;
        //Session["hfdate"] = hfdate.Value;
        //Session["hfyd"] = hfyd.Value;

        hf_serail_key.Value = hf_serail_key.Value;
        hfname.Value = (hfname.Value.Trim());
        string[] myarray = hfname.Value.Split(',');
        string fName = myarray[0];

        if (txt.Text != "N")
        {
            byte[] pdfData = Convert.FromBase64String(txt.Text);
            string filepath = Convert.ToString(Session["path"]);
            File.WriteAllBytes(Convert.ToString(Session["path"]), pdfData);
            Session["pdfData"] = pdfData;
            //WebClient client = new WebClient();
            //Byte[] buffer = client.DownloadData(filepath);
            //Response.ContentType = "application/pdf";
            //Response.AddHeader("content-length", buffer.Length.ToString());
            //Response.BinaryWrite(buffer);
            //Response.Flush();
            //Response.Close();
            obj.funUpdate(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_doc_retrieval_si_files", "doc_is_signed=true,sign_date=Now(),signed_by='" + Convert.ToString(Session["UserName"]) + "',public_key='" + Convert.ToString(Session["pk"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ViewState["mut_no"] + "");
            bindmutno();
            btngeneratesifile.Visible = false;
            grdfiles.DataSource = null;
            grdfiles.DataBind();
            pnlmetadata.Visible = false;
            lblmutdate.Visible = false;
            lblmustatus.Visible = false;
            lblmuttype.Visible = false;
            pnlmetadata.Visible = false;
            btnviewsiile.Visible = false;
            btngeneratesifile.Visible = false;
            pnldocupload.Visible = false;
            pnlgrid.Visible = false;
            btnsign.Visible = false;
            btnsave.Visible = false;
            ddlmutno.Enabled = true; ;
        }
        string url = "utility_sign_doc_pdf.aspx";
        ClientScript.RegisterStartupScript(this.GetType(), "alert", "window.open('" + url + "');", true);
    }





    public void get_report_6A()
    {

        StringBuilder sb_report_6A = new StringBuilder();
        clsCommonFunction obj = new clsCommonFunction((clsUser)Session["User"]);

        DataTable dt = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".objection_details as a left join  " + (string)Session["SchemaName"] + ".judgement_details as b on a.ccode=b.ccode and a.mut_no=b.mut_no", "distinct a.ccode, a.mut_no, a.fname, a.mname, a.lname, a.topan_name, a.aadhar_no, a.mobile_no, a.objection_remark||'<br/> ग्राम महसूल अधिकारी :'||a.talathi_name as objection_remark, a.objection_date,a.objection_entry_time, a.report_index_no, a.sevarthid,b.judgement_details||'<br/> मंडळ अधिकारी :'||b.circle_name as judgement_details,b.judgement_date", "a.ccode='" + Convert.ToString(Session["ccode"]) + "' and a.mut_no=" + ViewState["mut_no"], "");
        if (dt == null && dt.Rows.Count == 0)
        {
            sb_report_6A.Append("<h2>माहिती उपलब्ध नाही.</h2>");
            //return sb_report_6A.ToString();
        }
        string pincase = "distinct rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')";
        string survey_no = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".mut_kharedi", "string_agg(" + pincase + ",', ')", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ViewState["mut_no"], "");

        sb_report_6A.Append(" <!DOCTYPE html>");
        sb_report_6A.Append(" <html>");
        sb_report_6A.Append(" <head>");
        sb_report_6A.Append(" <style>");

        sb_report_6A.Append(" div {");
        sb_report_6A.Append(" padding-right: 50px;");
        sb_report_6A.Append(" padding-bottom: 50px;");
        sb_report_6A.Append(" padding-left: 80px;");

        sb_report_6A.Append(" }");

        sb_report_6A.Append(" table, td, th {");
        sb_report_6A.Append(" border: 1px solid black; text-align:center;");
        sb_report_6A.Append(" }");

        sb_report_6A.Append(" table {");
        sb_report_6A.Append(" border-collapse: collapse;");
        sb_report_6A.Append(" width: 100%;");
        sb_report_6A.Append(" }");

        sb_report_6A.Append(" th {");
        sb_report_6A.Append(" height: 70px;");
        sb_report_6A.Append(" }");

        sb_report_6A.Append(" td {");
        sb_report_6A.Append(" height: 70px;");
        sb_report_6A.Append(" }");
        sb_report_6A.Append(" hr.new4 {");
        sb_report_6A.Append(" border: 5px outset brown;");



        sb_report_6A.Append(" }");

        sb_report_6A.Append(" .alignleft {");
        sb_report_6A.Append(" float: left;");
        sb_report_6A.Append(" }");
        sb_report_6A.Append(" .alignright {");
        sb_report_6A.Append(" float: right;");
        sb_report_6A.Append(" }");

        sb_report_6A.Append(" body {");
        sb_report_6A.Append(" background-color: GhostWhite ;");
        sb_report_6A.Append(" }");

        sb_report_6A.Append(" </style>");
        sb_report_6A.Append(" </head>");
        sb_report_6A.Append(" <body>");

        sb_report_6A.Append(" <h2><p><center><b>गाव  नमुना सहा -अ </b></center></p></h2>");
        sb_report_6A.Append(" <h1><p><center><b>विवादग्रस्त प्रकरणाची  नोंदवही </b></center></p></h1>");
        sb_report_6A.Append(" <h2><p><center><b>[ महाराष्ट्र  जमीन  महसूल  अभिलेख  आणि नोंदवह्या (तयार करणे  व </br>सुस्थितीत ठेवणे ) नियम,१९७१,यातील  नियम ५(२),१६ आणि २५ ]</b></center></p></h2>");

        sb_report_6A.Append(" <div>");

        sb_report_6A.Append(" <table style='width:100%;border: none;'>");

        sb_report_6A.Append("<tr style='border: none;'>");
        sb_report_6A.Append("<td style='border: none;'>");
        sb_report_6A.Append("<strong><span style='font-family: Sakal Marathi; '>  गाव:&nbsp;</span></strong>");
        sb_report_6A.Append(Convert.ToString(Convert.ToString(Session["villagename"])));
        sb_report_6A.Append("</td>");
        sb_report_6A.Append("<td  style=' border: none; text-align: center'>");
        sb_report_6A.Append("<strong><span style='font-family: Sakal Marathi'>  तालुका:&nbsp;</span></strong>");
        sb_report_6A.Append(Session["talukaname"].ToString());
        sb_report_6A.Append("</td>");
        sb_report_6A.Append("<td  style='border: none;'>");
        sb_report_6A.Append("<strong><span style='font-family: Sakal Marathi;'>जिल्हा:&nbsp;</span></strong>");
        sb_report_6A.Append(Session["DistrictName"].ToString());
        sb_report_6A.Append("</td>");
        sb_report_6A.Append("</tr>");
        sb_report_6A.Append(" </table>");

        sb_report_6A.Append(" <table style='width:100%'>");
        sb_report_6A.Append(" <tr>");
        sb_report_6A.Append(" <th style='width:10%'>अनुक्रमांक </th>");
        sb_report_6A.Append(" <th style='width:15%'>फेरफाराच्या नोंदवहीतील अनुक्रमांक  किंवा अधिकार अभिलेखाची प्रत </th> ");
        sb_report_6A.Append(" <th style='width:20%'>भूमापन क्रमांक  व उपविभाग क्रमांक </th>");
        sb_report_6A.Append(" <th style='width:10%'>हरकत मिळाल्याचा दिनांक </th>");
        sb_report_6A.Append(" <th style='width:25%'>विवाद करणाऱ्याचा पक्षकाराकच्या नावासह विवादाचा तपशील </th>");
        sb_report_6A.Append(" <th style='width:20%'>अधिकाऱ्यांचा निर्णय </th>");
        sb_report_6A.Append(" </tr>");


        sb_report_6A.Append(" <tr>");
        sb_report_6A.Append(" <td height='50' style='width:10%'><center>(1)</center></td>");
        sb_report_6A.Append(" <td height='50' style='width:15%'><center>(2)</center></td>");
        sb_report_6A.Append(" <td height='50' style='width:20%'><center>(3)</center></td>");
        sb_report_6A.Append(" <td height='50' style='width:10%'><center>(4)</center></td>");
        sb_report_6A.Append(" <td height='50' style='width:25%'><center>(5)</center></td>");
        sb_report_6A.Append(" <td height='50' style='width:20%'><center>(6)</center></td>");
        sb_report_6A.Append(" </tr>");
        // int i = 0;
        foreach (DataRow dr in dt.Rows)
        {
            // i++;
            sb_report_6A.Append(" <tr>");
            sb_report_6A.Append(" <td height='50' style='width:10%'>" + Convert.ToString(dr["report_index_no"]) + "</td>");
            sb_report_6A.Append(" <td height='50' style='width:15%'>" + ViewState["mut_no"] + "<br/> दिनांक :" + Convert.ToString(dr["objection_entry_time"]).Split(' ')[0] + " </td>");
            sb_report_6A.Append(" <td height='50' style='width:20%'> " + survey_no + "</td>");
            sb_report_6A.Append(" <td height='50' style='width:10%'> " + Convert.ToString(dr["objection_date"]).Split(' ')[0] + "</td>");
            sb_report_6A.Append(" <td height='50' style='width:25%;text-align:left;margin-left:2px;'> पक्षकाराचे नाव :" + Convert.ToString(dr["fname"]) + " " + Convert.ToString(dr["mname"]) + " " + Convert.ToString(dr["lname"]) + "<br/>" + Convert.ToString(dr["objection_remark"]) + "</td>");
            sb_report_6A.Append(" <td height='50' style='width:20%;text-align:left;margin-left:2px;'> " + Convert.ToString(dr["judgement_details"]) + "<br/> दिनांक :" + Convert.ToString(dr["judgement_date"]).Split(' ')[0] + "</td>");
            sb_report_6A.Append(" </tr>");
        }
        sb_report_6A.Append(" </table>");

        sb_report_6A.Append(" <hr class='new4'>");


        sb_report_6A.Append(" <p class='alignleft'  style='color:blue;'><u></u></p>");
        //sb.Append(" <p class='alignright'>पुष्ट क्रं. २३३.</p>");


        sb_report_6A.Append(" </div>");
        sb_report_6A.Append(" </body>");
        sb_report_6A.Append(" </html>");
      //  return sb_report_6A.ToString();

        string htmlContent = "";
        htmlContent =  Convert.ToString(Convert.ToString(sb_report_6A.ToString())) ;
       
      // htmlContent.ObjectSettings.WebSettings.DefaultEncoding = "utf-8";
       

        var htmlToPdf = new HtmlToPdfConverter();
        htmlToPdf.CustomWkHtmlArgs = "--encoding utf-8";
        string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
        string outputFilePath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + ddlmutno.SelectedValue + @"\\" + ddlmutno.SelectedValue.ToString().Trim() + "_report6A.pdf";

        if (!IsFIleExist(CreateDirectory(04) + ddlmutno.SelectedValue.ToString().Trim() + "_report6A.pdf"))
        {

        }
        try
        {
            byte[] pdfBytes = htmlToPdf.GeneratePdf(htmlContent);
            File.WriteAllBytes(outputFilePath, pdfBytes);
            Console.WriteLine("PDF successfully generated and saved to: {outputFilePath}");



            DataTable dt2 = (DataTable)ViewState["alldata"];
            if (dt2 != null)
            {
                DataRow drow = dt2.NewRow();
                drow["district_code"] = Convert.ToString(Session["DistCode"]);
                drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                drow["doc_type"] = "13";
                drow["file_type"] = "System Generated";
                drow["file_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "_report6A.pdf";
                drow["doc_name"] = "";
                drow["doc_path"] = outputFilePath;
                drow["mut_date"] = lblmutdatedisplay.Text;
                drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                dt2.Rows.Add(drow);
                ViewState["alldata"] = dt2;
                grdfiles.DataSource = dt2;
                grdfiles.DataBind();
            }
            else
            {
                DataTable dtnew = new DataTable();
                // this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name", 8);
              //  this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code", 11);

                this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code,file_type", 12);

                DataRow drow = dtnew.NewRow();
                drow["district_code"] = Convert.ToString(Session["DistCode"]);
                drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                drow["doc_type"] = "13";
                drow["file_type"] = "System Generated";
                drow["file_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "_report6A.pdf";
                drow["doc_name"] = "";

                drow["doc_path"] = outputFilePath;
                drow["mut_date"] = lblmutdatedisplay.Text;
                drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                dtnew.Rows.Add(drow);
                ViewState["alldata"] = dtnew;
                grdfiles.DataSource = dtnew;
                grdfiles.DataBind();
                grdfiles.Visible = true;
            }


            grdfiles.Enabled = true;


        }
        catch (Exception esd)
        {


        }

    }


    public void report9()
    {
        StringBuilder sb_report9 = new StringBuilder();
        try
        {


            string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')";

            string deal = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "distinct deal_text,length(deal_text) as len", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlmutno.SelectedValue.ToString() + "", "len desc limit 1");
            string pins = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "string_agg(" + pincase + ",', ')", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlmutno.SelectedValue.ToString() + "", "");
            DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".new_notice_names", "distinct firstname, middlename, surname, address, pincode", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlmutno.SelectedValue.ToString() + "", "");


            string talathi_id = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct talathi_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlmutno.SelectedValue.ToString() + "", "");


            string[] array1;
            string newstr = "";
           
                if (deal != null)
                {
                    array1 = deal.Replace("#", "\n").Replace("@", "").Replace("&nbsp;", "").ToString().Split('\n');
                    for (int j = 0; j < array1.Length; j++)
                    {
                        newstr += array1[j] + "<br />&nbsp;";
                    }
                    // array2 = newstr.Split(new Char[] { '-', '-' });
                    deal = newstr;

                    sb_report9.Append("<body>");
                    sb_report9.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");

                    sb_report9.Append("<thead>");

                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;नमुना ९</b></td><br /> </font></tr>");
                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;[ नियम १४ व २४ पहा ]</b></td><br /> </font></tr>");
                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;महाराष्ट्र जमीन  महसुल अधिनियम, १९६६ यांच्या कलम १५० ( २ ) अन्वये सूचना </b></td><br /> </font></tr>");

                    sb_report9.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    sb_report9.Append("<td width='50%' valign='top'>");
                    sb_report9.Append("<p align='left'><font size='2' face='Sakal Marathi Normal'>&nbsp;ज्याअर्थी <b>तालुका :- </b> &nbsp;" + Convert.ToString(Session["TalukaName"]) + "</font></td>");
                    sb_report9.Append("<td width='50%' valign='top' align='right'><font size='2' face='Sakal Marathi Normal' ><b>&nbsp; गाव :- &nbsp;</b>" + Convert.ToString(Session["villagename"]) + "</font></td>");
                    sb_report9.Append("</tr>");
                    sb_report9.Append("</table>");
                    sb_report9.Append("<br/>");

                    sb_report9.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    sb_report9.Append("<td width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;गावच्या फेरफाराच्या नोंदवहीत खाली विनिर्दिष्ट केल्याप्रमाणे जमिनीतील अधिकारांच्या संपादनासंबंधी नोंद करण्यात आली आहे &nbsp;</font></td>");
                    sb_report9.Append("</tr>");
                    sb_report9.Append("</table>");

                    sb_report9.Append("</thead>");
                    sb_report9.Append("<tbody>");

                    sb_report9.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    sb_report9.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
                    sb_report9.Append("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;&nbsp;फेरफाराच्या नोंदवहीतील नोंदीचा <br />&nbsp;&nbsp;अनुक्रमांक किंवा तारीख </b> </font></td>");
                    sb_report9.Append("<td width='70%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;संपादन केलेल्या अधिकाराचे स्वरुप</b> </font></td>");



                    string gutwari = "";
                    NIC.WebLMISLibrary.DataBaseHandler dbHandler1 = new NIC.WebLMISLibrary.DataBaseHandler((clsUser)Session["User"]);
                    string commandTextremark = "select gutwari from " + Session["SchemaName"] + ".m_village_census where  ccode='" + Convert.ToString(Session["ccode"]) + "'";
                    DbCommand dbCmdremark = dbHandler1.SetCommandText(commandTextremark, CommandType.Text);
                    gutwari = dbHandler1.ExecuteScalarstring(dbCmdremark);
                    if (gutwari != "" && gutwari == "Y")
                    {
                        sb_report9.Append("<td width='10%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;ज्यातील अधिकार संपादन करण्यात आले आहे ते गट क्रमांक </b> </font></td>");

                    }
                    else
                    {
                        sb_report9.Append("<td width='10%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;ज्यातील अधिकार संपादन करण्यात आले आहे ते भुमापन व उपविभाग क्रमांक </b> </font></td>");

                    }


                    // sb_report9.Append("<td width='20%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;ज्यातील अधिकार संपादन करण्यात आले आहे ते भुमापन क्रमांक किंवा उपविभाग क्रमांक </b> </font></td>");
                    sb_report9.Append("</tr>");
                    sb_report9.Append("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
                    sb_report9.Append("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + ddlmutno.SelectedValue.ToString() + " &nbsp;&nbsp;</font></td>");
                    sb_report9.Append("<td width='70%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>&nbsp;" + deal.Replace("@", "").Replace("&nbsp;", "") + " &nbsp;</font></td>");
                    sb_report9.Append("<td width='20%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>" + pins + "&nbsp;</font></td>");
                    sb_report9.Append("</tr>");
                    sb_report9.Append("<br />");
                    sb_report9.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    sb_report9.Append("<td width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;आणि ज्याअर्थी , तुमचा उक्त फेरफारात हितसंबंध आहे असे अधिकार अभिलेखावरुन / फेरफाराच्या नोंदवहीवरुन मला वाटते ; आणि ज्याअर्थी उक्त फेरफारात तुमचा हितसंबंध आहे असे मानण्यास मला संयुक्तिक कारण आहे. &nbsp;<br /> त्याअर्थी  आता मी,&nbsp;" + Convert.ToString(Session["fullname"]).Trim() + " <br /> ज्या ठिकाणी उपरोक्त जमीन आहे त्या गावाचा ग्राम महसूल अधिकारी  याव्दारे , उक्त फेरफाराच्या नोंदी संबंधी तुम्हांस सूचना देत आहे व ही सूचना मिळाल्यापासून पंधरा दिवसांच्या आत , उक्त नोंदीसंबंधी तुमची हरकत कोणतीही असल्यास , ती तोंडी किंवा लेखी पाठविण्यास तुम्हांस फर्मावित आहे. ग्राम महसूल अधिकारी<b> " + Convert.ToString(Session["villagename"]) + "</b> यांच्याकडे  उक्त पंधरा दिवसांच्या मुदतीत कोणतीही हरकत त्यांचेकडे न मिळाल्यास , उक्त नोंदीस तुमची संमती आहे , असे गृहीत धरले जाईल , कृपया याची नोंद घ्यावी . </font></td>");
                    sb_report9.Append("</tr>");
                    sb_report9.Append("</table>");

                    sb_report9.Append("<br />");
                    sb_report9.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");


                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    sb_report9.Append("<td width='50%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>ठिकाण :&nbsp;&nbsp;</b>" + Convert.ToString(Session["villagename"]) + "</font></td>");
                    sb_report9.Append("</tr>");



                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    sb_report9.Append("<td width='50%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>दिनांक :&nbsp;&nbsp;</b>");
                    try
                    {

                        sb_report9.Append(NoticeDate());
                    }
                    catch (Exception ex)
                    {
                        StringBuilder sb = new StringBuilder();
                        Response.Clear();
                        sb.Append("<body>");
                        sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                        sb.Append("<thead>");
                        sb.Append("<tr width='100%' valign='top' align='center'><td><font size='5' face='Sakal Marathi Normal'><b>&nbsp; सदर अहवाल नेटवर्क अडथळा / काही तांत्रिक कारणामुळे दाखवला जाऊ शकत नाही, कृपया, पुन्हा नोटीस तयार करा.</b></td><br /> </font></tr>");
                        sb.Append("</thead>");
                        sb.Append("<tbody>");
                        sb_report9.Append(sb.ToString());
                       // return sb_report9.ToString();
                    }

                    sb_report9.Append("</font></td>");
                    sb_report9.Append("<td width='50%' valign='top' align='right'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>ग्राम महसूल अधिकारी ( सही व शिक्का )</b></font></td>");
                    sb_report9.Append("</tr>");
                    sb_report9.Append("</table>");

                    sb_report9.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                    sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    sb_report9.Append("<td width='33%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>नाव </b> </font></td>");
                    sb_report9.Append("<td width='33%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>पत्ता&nbsp;</b><br /> </font></td>");
                    sb_report9.Append("<td width='34%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>सही</b></font></td>");
                    sb_report9.Append("</tr>");
                    sb_report9.Append("<br />");
                    sb_report9.Append("<br />");
                    if (ds != null)
                    {
                        foreach (DataRow dr1 in ds.Tables[0].Rows)
                        {
                            sb_report9.Append("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                            sb_report9.Append("<td width='33%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;" + dr1["firstname"].ToString() + "&nbsp;&nbsp" + dr1["middlename"].ToString() + "&nbsp;&nbsp" + dr1["surname"].ToString() + " </font></td>");
                            sb_report9.Append("<td width='33%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;&nbsp;" + dr1["address"] + "<br /> </font></td>");
                            sb_report9.Append("<td width='34%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;</font></td>");
                            sb_report9.Append("</tr>");
                        }
                    }

                    sb_report9.Append("</table>");

                    sb_report9.Append("</tbody>");
                    sb_report9.Append("</table>");
                    sb_report9.Append("<body>");

                    obj.funUpdateValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".new_notice_names", "statusflag='0'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and statusflag<>'0' and mut_no=" + ddlmutno.SelectedValue.ToString());
               

            }

            string htmlContent = "";

            htmlContent = "<html>" + Convert.ToString(sb_report9.ToString()) + "</html>";
            var htmlToPdf = new HtmlToPdfConverter();
            string drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
            string outputFilePath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + ddlmutno.SelectedValue + @"\\" + ddlmutno.SelectedValue.ToString().Trim() + "_report9.pdf";
            if (!IsFIleExist(CreateDirectory(04) + ddlmutno.SelectedValue.ToString().Trim() + "_report9.pdf"))
            {

            }




            try
            {

                htmlToPdf.CustomWkHtmlArgs = "--encoding utf-8";

                byte[] pdfBytes = htmlToPdf.GeneratePdf(htmlContent);
                File.WriteAllBytes(outputFilePath, pdfBytes);
                Console.WriteLine("PDF successfully generated and saved to: {outputFilePath}");



                DataTable dt = (DataTable)ViewState["alldata"];
                if (dt != null)
                {
                    DataRow drow = dt.NewRow();
                    drow["district_code"] = Convert.ToString(Session["DistCode"]);
                    drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                    drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                    drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                    drow["doc_type"] = "19";
                    drow["file_type"] = "System Generated";
                    drow["file_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "_report9.pdf";
                    drow["doc_name"] = "";
                    drow["doc_path"] = outputFilePath;
                    drow["mut_date"] = lblmutdatedisplay.Text;
                    drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                    drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                    dt.Rows.Add(drow);
                    ViewState["alldata"] = dt;
                    grdfiles.DataSource = dt;
                    grdfiles.DataBind();
                }
                else
                {
                    DataTable dtnew = new DataTable();
                    // this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name", 8);
                  //  this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code", 11);
                    this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code,file_type", 12);

                    DataRow drow = dtnew.NewRow();
                    drow["district_code"] = Convert.ToString(Session["DistCode"]);
                    drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                    drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                    drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                    drow["doc_type"] = "19";
                    drow["file_type"] = "System Generated";
                    drow["file_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0] + "_report9.pdf";
                    drow["doc_name"] = "";

                    drow["doc_path"] = outputFilePath;
                    drow["mut_date"] = lblmutdatedisplay.Text;
                    drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                    drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                    dtnew.Rows.Add(drow);
                    ViewState["alldata"] = dtnew;
                    grdfiles.DataSource = dtnew;
                    grdfiles.DataBind();
                    grdfiles.Visible = true;
                }


                grdfiles.Enabled = true;


            }
            catch (Exception esd)
            {


            }
            //return sb_report9.ToString();
        }
        catch (Exception ex)
        {
            StringBuilder sb1 = new StringBuilder();
            Response.Clear();
            sb1.Append("<body>");
            sb1.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
            sb1.Append("<thead>");
            sb1.Append("<tr width='100%' valign='top' align='center'><td><font size='10' face='Sakal Marathi Normal'><b>&nbsp; सदर अहवाल नेटवर्क अडथळा / काही तांत्रिक कारणामुळे दाखवला जाऊ शकत नाही, कृपया थोड्या वेळाने प्रयत्न करा.</b></td><br /> </font></tr>");
            sb1.Append("</thead>");
            sb1.Append("<tbody>");
            sb_report9.Append(sb1.ToString());
          //  return sb_report9.ToString();
        }

    }
    public string NoticeDate()
    {

        string Date = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"] + ".mutregister", "case when mut_date>'2017-02-18' then notice_inti_date else mut_date end", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlmutno.SelectedValue.ToString(), "");

        if (Date == "")
        {
            int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"] + ".mut_deal", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlmutno.SelectedValue.ToString() + " and deal_text<>''", "");
            if (cnt != 0)
            {
                obj.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"] + ".mutregister", "notice_inti_date=now()", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ddlmutno.SelectedValue.ToString() + " and  mut_status_code=1 and notice_inti_date is null  and mut_no in (select mut_no from " + (string)Session["SchemaName"] + ".mut_deal where ccode='" + (string)Session["ccode"] + "' and mut_no=" + ddlmutno.SelectedValue.ToString() + ")   and mut_no in (select mut_no from " + (string)Session["SchemaName"] + ".new_notice_names where ccode='" + (string)Session["ccode"] + "' and mut_no=" + ddlmutno.SelectedValue.ToString() + ")", Convert.ToString(Session["UserName"]));
            }
            return System.DateTime.Now.ToString("dd/MM/yyyy");
        }
        else
        {
            return Convert.ToDateTime(Date).ToString("dd/MM/yyyy");
        }

    }

    protected void btnnewdoc_Click(object sender, EventArgs e)
    {
        btnnewdoc.Enabled = false;
        lblfile.Enabled=true;
    lbltypename.Enabled=true;
    fu1.Enabled=true;
    ddldoctype.Enabled=true;
    btndocupload.Enabled = true;
    }

    public void generate7_12()
    {
        DataSet DS_pin = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no= " + Convert.ToInt32(ddlmutno.SelectedValue.ToString().Trim()) + "");



       if (DS_pin.Tables.Count > 0)
       {

           foreach (DataRow dr in DS_pin.Tables[0].Rows)
           {

               Session["pin"] = dr["pin"];
               Session["pin1"] = dr["pin1"];
               Session["pin2"] = dr["pin2"];
               Session["pin3"] = dr["pin3"];
               Session["pin4"] = dr["pin4"];
               Session["pin5"] = dr["pin5"];
               Session["pin6"] = dr["pin6"];
               Session["pin7"] = dr["pin7"];
               Session["pin8"] = dr["pin8"];
               string final_htmldata = string.Empty;
               ////********************************
               try
               {
                   clsCommonFunction objCommon = new clsCommonFunction((clsUser)Session["User"]);
                   clscommonfun objclscommonfun = new clscommonfun((clsUser)Session["User"]);
                   string district_details = "";
                   // If Cache("district_details" + Convert.ToString(Session["DistCode"]).Trim()) Is Nothing Then

                   district_details = objclscommonfun.funReturnSingleValueLink("", "rcis_uni.m_district_census_igr as a join rcis_uni.m_district_census as b on a.district_code=b.district_code", "a.district_code||'#'||a.district_name||'#'||a.db_name||'#'||a.ip||'#'||b.ip", "a.district_code='" + Convert.ToString(Session["DistCode"]).Trim() + "'", "");
                   // Cache.Add("district_details" + Convert.ToString(Session["DistCode"]), district_details, Nothing, DateTime.Now.AddHours(12), Cache.NoSlidingExpiration, CacheItemPriority.High, Nothing)

                   // Else
                   // district_details = Convert.ToString(Cache("district_details" + Convert.ToString(Session["DistCode"]).Trim()))
                   // End If

                   string drive = System.Configuration.ConfigurationManager.AppSettings["drive"].ToString();
                   string startPath;
                   string sno = "";

                   sno = Convert.ToString(Session["pin"]);
                   for (int i = 1; i < 9; i++)
                   {
                       if (Convert.ToString(Session["pin" + i]) != "")
                       {
                           sno += "#" + Convert.ToString(Session["pin" + i]);
                       }
                       else
                       {
                           break;
                       }
                   }

                   sno = Regex.Replace(sno, @"\s+", string.Empty);

                   string passkey = SFix.key_creator(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]).Trim(), Convert.ToString(Session["ccode"]).Trim(), sno);

                   string pin_hash = SFix.EncryptData(sno, passkey).Replace("\\", "").Replace("/", "").Replace("#", "").Replace("_", "");
                   string Directory_path = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]) + @"\\" + Convert.ToString(Session["ccode"]) + @"\\Case Files\\7";
                   startPath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]) + @"\\" + Convert.ToString(Session["ccode"]) + @"\\Case Files\\7" + @"\\" + sno + "#.html";

                   string startPath_hash = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]) + @"\\" + Convert.ToString(Session["ccode"]) + @"\\Case Files\\7" + @"\\" + pin_hash + ".html";

                   if (System.IO.File.Exists(startPath_hash))
                   {
                       //string htmlText = NIC.WebLMISLibrary.SFixLibrary.DecryptString(System.IO.File.ReadAllText(startPath));

                       string htmlText = System.IO.File.ReadAllText(startPath_hash);

                       htmlText = SFix.DecryptString(htmlText, passkey);

                       string pending_mut_no = objclscommonfun.funReturnSingleValue(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi as mk join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mk.ccode=mv.ccode", "string_agg(mk.mut_no::text,', ')", "mk.ccode='" + Convert.ToString(Session["ccode"]) + "' and mk.mut_no>mv.pending_mut_no_cnt and or_code4 in (0,1) and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'", "");

                       if (htmlText.Contains("प्रलंबित"))
                       {
                           final_htmldata = htmlText.Replace(" प्रलंबित फ़ेरफ़ार क्र. : ", " प्रलंबित फ़ेरफ़ार क्र. : " + pending_mut_no + ",").Replace("'1'", "'3'").Replace("size='1.5", "size='3");
                       }
                       else
                       {
                           //final_htmldata = htmlText.Replace("<tr width='100%'><td width='20%' valign='top'  align='left'> <font size='2' face='Sakal Marathi Normal' >गाव :", "<tr width='100%'><td colspan='3' width='100%' valign='top' forecolor='Red' align='left'> <font size='2' face='Sakal Marathi Normal' >प्रलंबित फेरफार :" + pending_mut_no + "</td></tr><tr width='100%'><td width='20%' valign='top'  align='left'> <font size='2' face='Sakal Marathi Normal' >गाव :");

                           final_htmldata = htmlText.Replace("size='1.5'", "size='3'").Replace("<tr><td width='100%' valign='top' align='left' colspan='3'><font size='2' face='Sakal Marathi Normal'> <b> &nbsp;भुमापन क्रमांक व उपविभाग :", "<tr width='100%'><td colspan='3' width='100%' valign='top' align='left'> <font size='2' color='Red' face='Sakal Marathi Normal' > प्रलंबित फ़ेरफ़ार क्र. : " + pending_mut_no + "</td></tr><tr><td width='100%' valign='top' align='left' colspan='3'><font size='2' face='Sakal Marathi Normal'> <b> &nbsp;भुमापन क्रमांक व उपविभाग :");
                       }
                   }

                   else if (System.IO.File.Exists(startPath))
                   {
                       //string htmlText = NIC.WebLMISLibrary.SFixLibrary.DecryptString(System.IO.File.ReadAllText(startPath));

                       string htmlText = System.IO.File.ReadAllText(startPath);

                       //if(!htmlText.Contains("गाव"))
                       //{
                       //    htmlText = SFix.DecryptString(htmlText, passkey);

                       //}
                       if (htmlText.Contains("गाव नमुना सात"))
                       {
                           if (!(htmlText.Contains("सूचना :- सदरचे क्षेत्र अकृषक क्षेत्रामध्ये रुपांतरीत झाले असल्याने या क्षेत्रासाठी गाव नमुना न.१२ ची आवश्यकता नाही") && htmlText.Contains("हे.आर.चौ.मी")))
                           {
                               string pending_mut_no = objclscommonfun.funReturnSingleValue(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi as mk join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mk.ccode=mv.ccode", "string_agg(mk.mut_no::text,', ')", "mk.ccode='" + Convert.ToString(Session["ccode"]) + "' and mk.mut_no>mv.pending_mut_no_cnt and or_code4 in (0,1) and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'", "");

                               if (htmlText.Contains("प्रलंबित"))
                               {
                                   final_htmldata = htmlText.Replace(" प्रलंबित फ़ेरफ़ार क्र. : ", " प्रलंबित फ़ेरफ़ार क्र. : " + pending_mut_no + ",").Replace("size='1.5", "size='3");
                               }
                               else
                               {
                                   final_htmldata = htmlText.Replace("<tr><td width='100%' valign='top' align='left' colspan='3'><font size='2' face='Sakal Marathi Normal'> <b> &nbsp;भुमापन क्रमांक व उपविभाग :", "<tr width='100%'><td colspan='3' width='100%' valign='top' align='left'> <font size='2' color='Red' face='Sakal Marathi Normal' > प्रलंबित फ़ेरफ़ार क्र. : " + pending_mut_no + "</td></tr><tr><td width='100%' valign='top' align='left' colspan='3'><font size='2' face='Sakal Marathi Normal'> <b> &nbsp;भुमापन क्रमांक व उपविभाग :");
                               }
                           }
                           else
                           {
                               final_htmldata = obj712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3", false, false).Replace("size='1'", "size='3'").Replace("size='1.5'", "size='3'");

                           }
                       }
                       else
                       {
                           final_htmldata = obj712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3", false, false).Replace("size='1'", "size='3'").Replace("size='1.5'", "size='3'");

                       }


                   }
                   else
                   {
                       bool isTempTable712 = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["useTempTable712"]);

                       if (isTempTable712)
                       {
                           final_htmldata = clsNew712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3", false).Replace("size='1'", "size='3'").Replace("size='1.5'", "size='3'");

                       }
                       else
                       {
                           //int cnt = Convert.ToInt32(objclscommonfun.funReturnSingleValue_Database_ip(Convert.ToString(district_details.Split('#')[3]), Convert.ToString(district_details.Split('#')[2]), Convert.ToString(Session["SchemaName"]) + ".Form7_khata", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'", ""));
                           //if (cnt >= 50)
                           //{
                           //    clsNew712 = new clsFastDisplay712();
                           //    final_htmldata = clsNew712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[4]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3",false).Replace("size='1'", "size='3'");
                           //}
                           //else
                           //{
                           final_htmldata = obj712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3", false, false).Replace("size='1'", "size='3'").Replace("size='1.5'", "size='3'");
                           //}
                       }

                       //if (final_htmldata.Contains("गाव नमुना सात"))
                       //{
                       //    if (!(final_htmldata.Contains("सूचना :- सदरचे क्षेत्र अकृषक क्षेत्रामध्ये रुपांतरीत झाले असल्याने या क्षेत्रासाठी गाव नमुना न.१२ ची आवश्यकता नाही") && final_htmldata.Contains("हे.आर.चौ.मी")))
                       //    {
                       //        if (!Directory.Exists(Directory_path))
                       //            Directory.CreateDirectory(Directory_path);
                       //        System.IO.File.WriteAllText(startPath, final_htmldata, Encoding.UTF8);
                       //    }
                       //}
                   }



            


                   string file_name = string.Empty;
                   if (Convert.ToString(Session["pin"]).Trim() != "")
                   {
                       file_name = file_name + Convert.ToString(Session["pin"]).Trim();
                   }
                   if (Convert.ToString(Session["pin1"]).Trim() != "")
                   {
                       file_name = file_name +"_"+ Convert.ToString(Session["pin1"]).Trim();
                   }

                   if (Convert.ToString(Session["pin2"]).Trim() != "")
                   {
                       file_name = file_name + "_" + Convert.ToString(Session["pin2"]).Trim();
                   }
                   if (Convert.ToString(Session["pin3"]).Trim() != "")
                   {
                       file_name = file_name + "_" + Convert.ToString(Session["pin3"]).Trim();
                   }
                   if (Convert.ToString(Session["pin4"]).Trim() != "")
                   {
                       file_name = file_name + "_" + Convert.ToString(Session["pin4"]).Trim();
                   }

                   if (Convert.ToString(Session["pin5"]).Trim() != "")
                   {
                       file_name = file_name + "_" + Convert.ToString(Session["pin5"]).Trim();
                   }
                   if (Convert.ToString(Session["pin6"]).Trim() != "")
                   {
                       file_name = file_name + "_" + Convert.ToString(Session["pin6"]).Trim();
                   }
                   if (Convert.ToString(Session["pin7"]).Trim() != "")
                   {
                       file_name = file_name + "_" + Convert.ToString(Session["pin7"]).Trim();
                   }

                   if (Convert.ToString(Session["pin8"]).Trim() != "")
                   {
                       file_name = file_name + "_" + Convert.ToString(Session["pin8"]).Trim();
                   }
                  // string htmlContent = final_htmldata;
                   string htmlContent = "<html>" + Convert.ToString(final_htmldata) + "</html>";
                   var htmlToPdf = new HtmlToPdfConverter();
                     drive = System.Configuration.ConfigurationManager.AppSettings["drive"];
                   string outputFilePath = drive + @"\\MAHARASHTRA\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]).Trim() + @"\\" + Convert.ToString(Session["ccode"]).Trim() + @"\\Case Files\\" + ddlmutno.SelectedValue + @"\\" + ddlmutno.SelectedValue.ToString().Trim() + @"_"+file_name+@"_7_12.pdf";
                   if (!IsFIleExist(CreateDirectory(04) + ddlmutno.SelectedValue.ToString().Trim() + @"_" + file_name + @"_7_12.pdf"))
                   {

                   }

                   try
                   {
                      
                       ///create pdf file here

                       htmlToPdf.CustomWkHtmlArgs = "--encoding utf-8";

                       byte[] pdfBytes = htmlToPdf.GeneratePdf(htmlContent);
                       File.WriteAllBytes(outputFilePath, pdfBytes);
                       Console.WriteLine("PDF successfully generated and saved to: {outputFilePath}");



                       DataTable dt = (DataTable)ViewState["alldata"];
                       if (dt != null)
                       {
                           DataRow drow = dt.NewRow();
                           drow["district_code"] = Convert.ToString(Session["DistCode"]);
                           drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                           drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                           drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                           drow["doc_type"] = "01";
                           drow["file_type"] = "System Generated";
                           drow["file_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0] + @"_" + file_name + @"_7_12.pdf";
                           drow["doc_name"] = "";
                           drow["doc_path"] = outputFilePath;
                           drow["mut_date"] = lblmutdatedisplay.Text;
                           drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                           drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                           dt.Rows.Add(drow);
                           ViewState["alldata"] = dt;
                           grdfiles.DataSource = dt;
                           grdfiles.DataBind();
                       }
                       else
                       {
                           DataTable dtnew = new DataTable();
                           // this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name", 8);
                           //  this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code", 11);
                           this.createTbl(ref dtnew, "district_code,taluka_code,ccode,mut_no,doc_type,file_name,doc_path,doc_name,mut_date,mut_type,mut_status_code,file_type", 12);

                           DataRow drow = dtnew.NewRow();
                           drow["district_code"] = Convert.ToString(Session["DistCode"]);
                           drow["taluka_code"] = Convert.ToString(Session["TalukaCode"]);
                           drow["ccode"] = Convert.ToString(ddlvillage.SelectedValue.ToString().Trim());
                           drow["mut_no"] = Convert.ToString(ddlmutno.SelectedValue.ToString().Trim());
                           drow["doc_type"] = "01";
                           drow["file_type"] = "System Generated";
                           drow["file_name"] = Convert.ToString(Session["MutationDetail"]).Split('#')[0] + @"_" + file_name + @"_7_12.pdf";
                           drow["doc_name"] = "";

                           drow["doc_path"] = outputFilePath;
                           drow["mut_date"] = lblmutdatedisplay.Text;
                           drow["mut_type"] = Convert.ToInt32(ViewState["mut_type"]);
                           drow["mut_status_code"] = Convert.ToInt32(ViewState["status"]);
                           dtnew.Rows.Add(drow);
                           ViewState["alldata"] = dtnew;
                           grdfiles.DataSource = dtnew;
                           grdfiles.DataBind();
                           grdfiles.Visible = true;
                       }


                       grdfiles.Enabled = true;




                       //Response.Write(final_htmldata);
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
               //***********************************

           }
       }

    }
}