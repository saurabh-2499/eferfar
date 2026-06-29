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
using System.IO;
using System.Data.Common;
using System.Text.RegularExpressions;
using NIC.WebLMISLibrary;
using Npgsql;
using System.Net.Security;
using System.Text;
using System.Linq;
using System.Collections.Generic;
//using ClosedXML.Excel;
public partial class arealessthan10gunthe_unblock : System.Web.UI.Page
{
    clscommonfun objclscommfun;
    DataTable dtarealessthan10guntheunblockedSaveRecords = new DataTable();
    clscommonfunedit objedit;
    clscommonfunedit objclscommfunedit;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        objclscommfun = new clscommonfun((clsUser)Session["User"]);
        objedit = new clscommonfunedit((clsUser)Session["User"]);
        objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ////bind records talathi block survey khata 
            BindGridViewSaveRecords();
        }
    }
    private void BindGridViewSaveRecords()
    {
        string district_details = Session["district_details"].ToString();
        string db_name = district_details.Split('#')[0].ToString();
        string ip = district_details.Split('#')[1].ToString();

        string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as pins";
        /////on server 
        DataSet dsarealessthan10guntheSaveRecords = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,year_culti,area from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric)   order by village_name ");

        ////// on local
      //  DataSet dsarealessthan10guntheSaveRecords = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,year_culti,area from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric)   order by village_name ");
        DataTable dtarealessthan10guntheSaveRecords = (DataTable)dsarealessthan10guntheSaveRecords.Tables[0];
        if (dtarealessthan10guntheSaveRecords.Rows.Count > 0)
        {
            btnSave.Visible = true;
            Label1.Visible = true;
            gvarealessthan10guntheunblock.Visible = true;
            btnSaveRecordsExportinexcel.Visible = true;
            gvarealessthan10guntheunblock.DataSource = dtarealessthan10guntheSaveRecords;
            gvarealessthan10guntheunblock.DataBind();
            ViewState["dtarealessthan10guntheSaveRecords"] = dtarealessthan10guntheSaveRecords;     
        }

    }
    static DataTable CreateDataTable(string tableName, string[] columnNames, Type[] columnTypes)
    {
        DataTable dt = new DataTable(tableName);

        for (int i = 0; i < columnNames.Length; i++)
        {
            dt.Columns.Add(columnNames[i], columnTypes[i]);
        }

        return dt;
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        int maxyear;

        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"]) + "crop"].ConnectionString.ToString();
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
                        int monthcr = System.DateTime.Today.Month;
                        if (monthcr > 0 && monthcr < 8)
                        {
                            maxyear = Convert.ToInt32(System.DateTime.Today.Year) - 1;
                        }
                        else
                        {
                            maxyear = Convert.ToInt32(System.DateTime.Today.Year);
                        }


                        foreach (GridViewRow gvrow in gvarealessthan10guntheunblock.Rows)
                        {

                            CheckBox CheckBox1 = (CheckBox)gvrow.FindControl("chkarealessthan10guntheunblock");
                            if (CheckBox1.Checked)
                            {
                                Label strVlgnm = (Label)gvrow.FindControl("lblVlgnm");
                                Label strSno = (Label)gvrow.FindControl("lblSurveyno");
                                Label strKno = (Label)gvrow.FindControl("lblKno");
                                Label strArea = (Label)gvrow.FindControl("lblArea");
                                Label strDistcode = (Label)gvrow.FindControl("lblDistrict_code");
                                Label strTalcode = (Label)gvrow.FindControl("lblTaluka_code");
                                Label strCcode = (Label)gvrow.FindControl("lblCcode");
                                Label strPin = (Label)gvrow.FindControl("lblPin");
                                Label strPin1 = (Label)gvrow.FindControl("lblPin1");
                                Label strPin2 = (Label)gvrow.FindControl("lblPin2");
                                Label strPin3 = (Label)gvrow.FindControl("lblPin3");
                                Label strPin4 = (Label)gvrow.FindControl("lblPin4");
                                Label strPin5 = (Label)gvrow.FindControl("lblPin5");
                                Label strPin6 = (Label)gvrow.FindControl("lblPin6");
                                Label strPin7 = (Label)gvrow.FindControl("lblPin7");
                                Label strPin8 = (Label)gvrow.FindControl("lblPin8");
                                Label strMarked = (Label)gvrow.FindControl("lblMarked");
                                Label stryrculti = (Label)gvrow.FindControl("lblyrCulti");


                                if ((DataTable)ViewState["dtarealessthan10guntheunblockedSaveRecords"] != null)
                                {
                                    dtarealessthan10guntheunblockedSaveRecords = (DataTable)ViewState["dtarealessthan10guntheunblockedSaveRecords"];
                                }
                                else
                                {
                                    dtarealessthan10guntheunblockedSaveRecords = CreateDataTable("area10gunthe", new string[] { "district_code", "taluka_code", "village_name", "ccode", "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "pins", "khata_no", "marked", "area", "year_culti" }, new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string) });
                                }

                                DataRow drarealessthan10guntheunblockedSaveRecords = dtarealessthan10guntheunblockedSaveRecords.NewRow();

                                drarealessthan10guntheunblockedSaveRecords["district_code"] = strDistcode.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["taluka_code"] = strTalcode.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["village_name"] = strVlgnm.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["ccode"] = strCcode.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pin"] = strPin.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pin1"] = strPin1.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pin2"] = strPin2.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pin3"] = strPin3.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pin4"] = strPin4.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pin5"] = strPin5.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pin6"] = strPin6.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pin7"] = strPin7.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pin8"] = strPin8.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["pins"] = strSno.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["khata_no"] = strKno.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["marked"] = strMarked.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["area"] = strArea.Text.Trim().ToString();
                                drarealessthan10guntheunblockedSaveRecords["year_culti"] = stryrculti.Text.Trim().ToString();

                                dtarealessthan10guntheunblockedSaveRecords.Rows.Add(drarealessthan10guntheunblockedSaveRecords);
                                dtarealessthan10guntheunblockedSaveRecords.AcceptChanges();
                                dtarealessthan10guntheunblockedSaveRecords.DefaultView.ToTable(true, new string[] { "district_code", "taluka_code", "village_name", "ccode", "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "khata_no", "marked", "year_culti", "area"});
                                ViewState["dtarealessthan10guntheunblockedSaveRecords"] = dtarealessthan10guntheunblockedSaveRecords;
                            }
                        }

                        if ((DataTable)ViewState["dtarealessthan10guntheunblockedSaveRecords"] != null)
                        {
                            DataTable dtSave = (DataTable)ViewState["dtarealessthan10guntheunblockedSaveRecords"];

                            foreach (DataRow dr in dtSave.Rows)
                            {
                                ///for unblock survey khata number delete from block table and insert into ubblock 
                                string colvalues = "district_code='" + dr["district_code"].ToString() + "' and taluka_code='" + dr["taluka_code"].ToString() + "' and village_name='" + dr["village_name"].ToString() + "' and ccode='" + dr["ccode"].ToString() + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "' and pin7='" + dr["pin7"].ToString() + "' and pin8='" + dr["pin8"].ToString() + "' and khata_no='" + dr["khata_no"].ToString() + "'  and year_culti=" + dr["year_culti"] + " and area='" + dr["area"].ToString() + "' ";
                                objclscommfunedit.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe", colvalues, Convert.ToString(Session["UserName"]), ref dbCommand);

                                string colvalues1 = "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"].ToString() + "','" + dr["village_name"].ToString() + "','" + dr["ccode"].ToString() + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "','" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "','" + dr["pin4"].ToString() + "','" + dr["pin5"].ToString() + "','" + dr["pin6"].ToString() + "','" + dr["pin7"].ToString() + "','" + dr["pin8"].ToString() + "','" + dr["khata_no"].ToString() + "','" + dr["marked"].ToString() + "'," + dr["year_culti"] + ",'" + dr["area"].ToString() + "' ";
                                objclscommfunedit.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe_circleunblock", "district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, marked, year_culti, area", colvalues1, Convert.ToString(Session["UserName"]), ref dbCommand);
                            }


                            dbTransaction.Commit();
                            string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            ViewState["dtarealessthan10guntheunblockedSaveRecords"] = null;
                        }
                        BindGridViewUnblockRecords();
                        foreach (GridViewRow gvRow in gvarealessthan10guntheunblock.Rows)
                        {
                            CheckBox chk = (CheckBox)gvRow.FindControl("chkarealessthan10guntheunblock");
                            if (chk != null && chk.Checked)
                            {
                                Label lblSurveyno = (Label)gvRow.FindControl("lblSurveyno");
                                Label lblKno = (Label)gvRow.FindControl("lblKno");
                                Label lblArea = (Label)gvRow.FindControl("lblArea");
                                Label lblyear_culti = (Label)gvRow.FindControl("lblyrCulti");
                                string sno = lblSurveyno.Text.Trim();
                                string kno = lblKno.Text.Trim();
                                string area = lblArea.Text.Trim();
                                string yr = lblyear_culti.Text.Trim();
                                DataTable dtdelete = (DataTable)ViewState["dtarealessthan10guntheSaveRecords"];
                                foreach (DataRow dr in dtdelete.Select())
                                {
                                    bool isMatch = dr["pins"].ToString().Trim() == sno && dr["khata_no"].ToString().Trim() == kno && dr["area"].ToString().Trim() == area && dr["year_culti"].ToString().Trim() == yr.ToString();

                                    if (isMatch)
                                    {
                                        dr.Delete();
                                    }
                                }

                                dtdelete.AcceptChanges();
                                gvarealessthan10guntheunblock.DataSource = dtdelete;
                                gvarealessthan10guntheunblock.DataBind();
                                ViewState["dtarealessthan10guntheSaveRecords"] = dtdelete;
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
                        // string popupScript = "alert('" + error + "');";
                        string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                    }
                }
            }
            connection.Close();
        }
    }

    private List<string> SelectedPins
    {
        get
        {
            if (Session["SelectedPins"] == null)
                Session["SelectedPins"] = new List<string>();
            return (List<string>)Session["SelectedPins"];
        }
        set
        {
            Session["SelectedPins"] = value;
        }
    }
    private void SaveSelectedPins()
    {
        foreach (GridViewRow row in gvarealessthan10guntheunblock.Rows)
        {
            string id = Convert.ToString(gvarealessthan10guntheunblock.DataKeys[row.RowIndex].Value);
            CheckBox chk = (CheckBox)row.FindControl("chkarealessthan10guntheunblock");

            if (chk != null)
            {
                if (chk.Checked)
                {
                    if (!SelectedPins.Contains(id))
                        SelectedPins.Add(id);
                }
                else
                {
                    if (SelectedPins.Contains(id))
                        SelectedPins.Remove(id);
                }
            }
        }
    }
    protected void gvarealessthan10guntheunblock_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        SaveSelectedPins();
        gvarealessthan10guntheunblock.PageIndex = e.NewPageIndex;
        BindGridViewSaveRecords(); 
    }
    protected void grdViewMoveunblock10guntherecords_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

    }
    private void BindGridViewUnblockRecords()
    {
        string district_details = Session["district_details"].ToString();
        string db_name = district_details.Split('#')[0].ToString();
        string ip = district_details.Split('#')[1].ToString();

        string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as pins";
        /////on server 
        DataSet dsarealessthan10guntheunblockRecords = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,year_culti,area from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe_circleunblock where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric)   order by village_name ");

        ////// on local
       // DataSet dsarealessthan10guntheunblockRecords = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,year_culti,area from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe_circleunblock where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric)   order by village_name ");
        DataTable dtarealessthan10guntheunblockRecords = (DataTable)dsarealessthan10guntheunblockRecords.Tables[0];
        if (dtarealessthan10guntheunblockRecords.Rows.Count > 0)
        {
            btnSaveRecordsExportinexcel.Visible = true;
            Label1.Visible = true;
            grdViewMoveunblock10guntherecords.Visible = true;
            btnSaveRecordsExportinexcel.Visible = true;
            grdViewMoveunblock10guntherecords.DataSource = dsarealessthan10guntheunblockRecords;
            grdViewMoveunblock10guntherecords.DataBind();
            ViewState["dsarealessthan10guntheunblockRecords"] = dsarealessthan10guntheunblockRecords;
            DataSet dsExportexcel1 = new DataSet();
            dsExportexcel1 = (DataSet)ViewState["dsarealessthan10guntheunblockRecords"];
            ViewState["dsExportexcel1"] = dsExportexcel1;
            //     excelreportshow(dsarealessthan10guntheSaveRecords);

        }

    }
    public string excelreportshow(DataSet ds)
    {
        DataSet dsExportexcel = new DataSet();
        dsExportexcel = (DataSet)ViewState["dsExportexcel1"];
        DataTable dt = dsExportexcel.Tables[0].DefaultView.ToTable(false, "pins", "khata_no", "area", "year_culti");
        dt.Columns["pins"].ColumnName = "सर्व्हे क्रमांक";
        dt.Columns["khata_no"].ColumnName = "खाता क्रमांक";
        dt.Columns["area"].ColumnName = "क्षेत्र";
        dt.Columns["year_culti"].ColumnName = "वर्ष";

        StringBuilder sb = new StringBuilder();
        sb.Append("<div style='position:relative;'>");
        sb.Append("<h5 style='text-align:center; position:relative; padding-right:140px;'>कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे मंडळ अधिकारी यांच्या लॉगिन ने पुन्हा खुले केलेले सर्व्हे/खाता क्रमांक यादी  &nbsp;&nbsp;&nbsp;&nbsp;" + "<span style='position:absolute; right:0; top:4px; font-size:14px;'>दिनांक: " + DateTime.Now.ToString("dd-MMM-yyyy") + "</span></h5>");
        //sb.Append("<span style='position:absolute; right:0; top:0; font-size:14px;'>Date: " + DateTime.Now.ToString("dd-MMM-yyyy") + "</span>");
        sb.Append("</div>");
        //   sb.Append("<table border='1' cellpadding='5' cellspacing='0'>");
        sb.Append("<table border='1'>");  
        sb.Append("<tr>");
        foreach (DataColumn col in dt.Columns)
        {
            sb.Append("<th>" + col.ColumnName + "</th>");
        }
        sb.Append("</tr>");
        foreach (DataRow row in dt.Rows)
        {
            sb.Append("<tr>");
            foreach (var item in row.ItemArray)
            {
                sb.Append("<td>" + item.ToString() + "</td>");
            }
            sb.Append("</tr>");
        }
        sb.Append("</table>");

        if (dt.Rows.Count > 0)
        {
            string villageName = Session["villagename"].ToString();
            string fileName = string.Format("गाव_{0}_कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे मंडळ अधिकारी यांनी खुले केलेले सर्व्हे/खाता क्रमांक यादी.xls", villageName);
            string encodedFileName = HttpUtility.UrlPathEncode(fileName);
            Response.Clear();
            Response.Buffer = true;
            Response.ContentEncoding = Encoding.UTF8;
            Response.Charset = "UTF-8";
            Response.BinaryWrite(Encoding.UTF8.GetPreamble());
            Response.AddHeader("Content-Disposition", "attachment; filename*=UTF-8''" + encodedFileName);
            Response.ContentType = "application/vnd.ms-excel";
            Response.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        return sb.ToString();
    }

    protected void btnSaveRecordsExportinexcel_Click(object sender, EventArgs e)
    {
        DataSet dsarealessthan10guntheunblockRecords = (DataSet)ViewState["dsExportexcel1"];
        excelreportshow(dsarealessthan10guntheunblockRecords);
    }
}