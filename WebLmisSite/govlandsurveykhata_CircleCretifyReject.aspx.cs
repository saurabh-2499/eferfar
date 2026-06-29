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

public partial class govlandsurveykhata_CircleCretifyReject : System.Web.UI.Page
{
    clscommonfun objclscommfun;
    DataTable dtgovlandSavesrveykhatacertify = new DataTable();
    DataTable dtgovlandSavesrveykhatareject = new DataTable();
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
            BindGridViewSaveRecords();
            Bindgridcerify();
            Bindgridreject();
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
       DataSet dsgovlandsrveykhatacertifyrejectSaveRecords = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,area from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock where  ccode=''" + Session["ccode"].ToString() + "'' and (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no) not in (select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject where  ccode=''" + Session["ccode"].ToString() + "''  and (is_circle_cerify=true or is_circle_reject=true )) ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,area numeric)   order by village_name ");

        ////// on local
    //    DataSet dsgovlandsrveykhatacertifyrejectSaveRecords = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,area from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock where  ccode=''" + Session["ccode"].ToString() + "'' and (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no) not in (select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject where  ccode=''" + Session["ccode"].ToString() + "''  and (is_circle_cerify=true or is_circle_reject=true )) ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,area numeric)   order by village_name ");
        DataTable dtgovlandsrveykhatacertifyrejectSaveRecords = (DataTable)dsgovlandsrveykhatacertifyrejectSaveRecords.Tables[0];
        if (dtgovlandsrveykhatacertifyrejectSaveRecords.Rows.Count > 0)
        {
          //  Label1.Visible = true;
            btnCerify.Visible = true;
            btnReject.Visible = true;

            gvgovlandsrveykhatacertifyreject.Visible = true;
          //  btnSaveRecordsExportinexcel.Visible = true;
            gvgovlandsrveykhatacertifyreject.DataSource = dtgovlandsrveykhatacertifyrejectSaveRecords;
            gvgovlandsrveykhatacertifyreject.DataBind();
            ViewState["dtgovlandsrveykhatacertifyrejectSaveRecords"] = dtgovlandsrveykhatacertifyrejectSaveRecords;
            DataSet dsExportexcel1 = new DataSet();
           // dsExportexcel1 = (DataSet)ViewState["dtgovlandsrveykhatacertifyrejectSaveRecords"];
           // ViewState["dsExportexcel1"] = dsExportexcel1;
            //     excelreportshow(dsgovlandarealessthan10guntheSaveRecords);

        }

    }
    protected void btnCerify_Click(object sender, EventArgs e)
    {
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


                        foreach (GridViewRow gvrow in gvgovlandsrveykhatacertifyreject.Rows)
                        {

                            CheckBox CheckBox1 = (CheckBox)gvrow.FindControl("chkgovlandsrveykhatacertifyreject");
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


                                if ((DataTable)ViewState["dtgovlandSavesrveykhatacertify"] != null)
                                {
                                    dtgovlandSavesrveykhatacertify = (DataTable)ViewState["dtgovlandSavesrveykhatacertify"];
                                }
                                else
                                {
                                    dtgovlandSavesrveykhatacertify = CreateDataTable("area10gunthe", new string[] { "district_code", "taluka_code", "village_name", "ccode", "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "pins", "khata_no", "marked", "area" }, new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string) });
                                }

                                DataRow drgovlandSavesrveykhatacertify = dtgovlandSavesrveykhatacertify.NewRow();

                                drgovlandSavesrveykhatacertify["district_code"] = strDistcode.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["taluka_code"] = strTalcode.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["village_name"] = strVlgnm.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["ccode"] = strCcode.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pin"] = strPin.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pin1"] = strPin1.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pin2"] = strPin2.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pin3"] = strPin3.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pin4"] = strPin4.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pin5"] = strPin5.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pin6"] = strPin6.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pin7"] = strPin7.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pin8"] = strPin8.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["pins"] = strSno.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["khata_no"] = strKno.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["marked"] = strMarked.Text.Trim().ToString();
                                drgovlandSavesrveykhatacertify["area"] = strArea.Text.Trim().ToString();

                                dtgovlandSavesrveykhatacertify.Rows.Add(drgovlandSavesrveykhatacertify);
                                dtgovlandSavesrveykhatacertify.AcceptChanges();
                                ViewState["dtgovlandSavesrveykhatacertify"] = dtgovlandSavesrveykhatacertify;
                            }
                        }


                        DataTable dtSave = (DataTable)ViewState["dtgovlandSavesrveykhatacertify"];
                        foreach (DataRow dr in dtSave.Rows)
                        {
                          //  string colvalues = "is_circle_cerify=true";
                          //  string convalues = " district_code='" + dr["district_code"].ToString() + "' and taluka_code='" + dr["taluka_code"].ToString() + "' and village_name='" + dr["village_name"].ToString() + "' and ccode='" + dr["ccode"].ToString() + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "' and pin7='" + dr["pin7"].ToString() + "' and pin8='" + dr["pin8"].ToString() + "' and khata_no='" + dr["khata_no"].ToString() + "' and marked='" + dr["marked"].ToString() + "' and area='" + dr["area"].ToString() + "' ";
                          //  objclscommfunedit.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject", colvalues, convalues, Convert.ToString(Session["UserName"]), ref dbCommand);
                            string colvalues = "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"].ToString() + "','" + dr["village_name"].ToString() + "','" + dr["ccode"].ToString() + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "','" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "','" + dr["pin4"].ToString() + "','" + dr["pin5"].ToString() + "','" + dr["pin6"].ToString() + "','" + dr["pin7"].ToString() + "','" + dr["pin8"].ToString() + "','" + dr["khata_no"].ToString() + "','" + dr["marked"].ToString() + "','" + dr["area"].ToString() +"', 'true' ";
                            objclscommfunedit.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject", "district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, marked, area,is_circle_cerify", colvalues, Convert.ToString(Session["UserName"]), ref dbCommand);

                        }


                        dbTransaction.Commit();
                        string popupScript = "<script language='javascript'>alert('मंडळ अधिकारी यांनी तहसीलदार लॉगिन ला सरकार भूधारणा असणारे गट/खाता क्रमांक ई-पीक पाहणी साठी कायमस्वरूपी बंद केलेले पुन्हा खुले करण्यासाठी मंजूर करून माहिती साठवली आहे.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        Bindgridcerify();
                        ViewState["dtgovlandSavesrveykhatacertify"] = null;
                        foreach (GridViewRow gvRow in gvgovlandsrveykhatacertifyreject.Rows)
                        {
                            CheckBox chk = (CheckBox)gvRow.FindControl("chkgovlandsrveykhatacertifyreject");
                            if (chk != null && chk.Checked)
                            {
                                Label lblSurveyno = (Label)gvRow.FindControl("lblSurveyno");
                                Label lblKno = (Label)gvRow.FindControl("lblKno");
                                Label lblArea = (Label)gvRow.FindControl("lblArea");
                                string sno = lblSurveyno.Text.Trim();
                                string kno = lblKno.Text.Trim();
                                string area = lblArea.Text.Trim();
                                DataTable dtdelete = (DataTable)ViewState["dtgovlandsrveykhatacertifyrejectSaveRecords"];
                                foreach (DataRow dr in dtdelete.Select())
                                {
                                    bool isMatch = dr["pins"].ToString().Trim() == sno && dr["khata_no"].ToString().Trim() == kno && dr["area"].ToString().Trim() == area;

                                    if (isMatch)
                                    {
                                        dr.Delete();
                                    }
                                }

                                dtdelete.AcceptChanges();
                                gvgovlandsrveykhatacertifyreject.DataSource = dtdelete;
                                gvgovlandsrveykhatacertifyreject.DataBind();
                                ViewState["dtgovlandsrveykhatacertifyrejectSaveRecords"] = dtdelete;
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

    protected void btnReject_Click(object sender, EventArgs e)
    {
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


                        foreach (GridViewRow gvrow in gvgovlandsrveykhatacertifyreject.Rows)
                        {

                            CheckBox CheckBox1 = (CheckBox)gvrow.FindControl("chkgovlandsrveykhatacertifyreject");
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


                                if ((DataTable)ViewState["dtgovlandSavesrveykhatareject"] != null)
                                {
                                    dtgovlandSavesrveykhatareject = (DataTable)ViewState["dtgovlandSavesrveykhatareject"];
                                }
                                else
                                {
                                    dtgovlandSavesrveykhatareject = CreateDataTable("area10gunthe", new string[] { "district_code", "taluka_code", "village_name", "ccode", "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "pins", "khata_no", "marked", "area" }, new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string) });
                                }

                                DataRow drgovlandSavesrveykhatareject = dtgovlandSavesrveykhatareject.NewRow();

                                drgovlandSavesrveykhatareject["district_code"] = strDistcode.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["taluka_code"] = strTalcode.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["village_name"] = strVlgnm.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["ccode"] = strCcode.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pin"] = strPin.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pin1"] = strPin1.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pin2"] = strPin2.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pin3"] = strPin3.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pin4"] = strPin4.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pin5"] = strPin5.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pin6"] = strPin6.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pin7"] = strPin7.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pin8"] = strPin8.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["pins"] = strSno.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["khata_no"] = strKno.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["marked"] = strMarked.Text.Trim().ToString();
                                drgovlandSavesrveykhatareject["area"] = strArea.Text.Trim().ToString();

                                dtgovlandSavesrveykhatareject.Rows.Add(drgovlandSavesrveykhatareject);
                                dtgovlandSavesrveykhatareject.AcceptChanges();
                                ViewState["dtgovlandSavesrveykhatareject"] = dtgovlandSavesrveykhatareject;
                            }
                        }


                        DataTable dtSave = (DataTable)ViewState["dtgovlandSavesrveykhatareject"];
                        foreach (DataRow dr in dtSave.Rows)
                        {
                            //string colvalues = "is_circle_reject=true";
                            //string convalues = " district_code='" + dr["district_code"].ToString() + "' and taluka_code='" + dr["taluka_code"].ToString() + "' and village_name='" + dr["village_name"].ToString() + "' and ccode='" + dr["ccode"].ToString() + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "' and pin7='" + dr["pin7"].ToString() + "' and pin8='" + dr["pin8"].ToString() + "' and khata_no='" + dr["khata_no"].ToString() + "' and marked='" + dr["marked"].ToString() + "' and area='" + dr["area"].ToString() + "' ";
                            //objclscommfunedit.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject", colvalues, convalues, Convert.ToString(Session["UserName"]), ref dbCommand);
                            string colvalues = "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"].ToString() + "','" + dr["village_name"].ToString() + "','" + dr["ccode"].ToString() + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "','" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "','" + dr["pin4"].ToString() + "','" + dr["pin5"].ToString() + "','" + dr["pin6"].ToString() + "','" + dr["pin7"].ToString() + "','" + dr["pin8"].ToString() + "','" + dr["khata_no"].ToString() + "','" + dr["marked"].ToString() + "','" + dr["area"].ToString() + "', 'true' ";
                            objclscommfunedit.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject", "district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, marked, area,is_circle_reject", colvalues, Convert.ToString(Session["UserName"]), ref dbCommand);
                        }


                        dbTransaction.Commit();
                        string popupScript = "<script language='javascript'>alert('मंडळ अधिकारी यांनी तहसीलदार लॉगिन ला सरकार भूधारणा असणारे गट/खाता क्रमांक ई-पीक पाहणी साठी कायमस्वरूपी बंद केलेले पुन्हा खुले करण्यासाठी नामंजूर करून माहिती साठवली आहे.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        Bindgridreject();
                        ViewState["dtgovlandSavesrveykhatareject"] = null;
                        foreach (GridViewRow gvRow in gvgovlandsrveykhatacertifyreject.Rows)
                        {
                            CheckBox chk = (CheckBox)gvRow.FindControl("chkgovlandsrveykhatacertifyreject");
                            if (chk != null && chk.Checked)
                            {
                                Label lblSurveyno = (Label)gvRow.FindControl("lblSurveyno");
                                Label lblKno = (Label)gvRow.FindControl("lblKno");
                                Label lblArea = (Label)gvRow.FindControl("lblArea");
                                string sno = lblSurveyno.Text.Trim();
                                string kno = lblKno.Text.Trim();
                                string area = lblArea.Text.Trim();
                                DataTable dtdelete = (DataTable)ViewState["dtgovlandsrveykhatacertifyrejectSaveRecords"];
                                foreach (DataRow dr in dtdelete.Select())
                                {
                                    bool isMatch = dr["pins"].ToString().Trim() == sno && dr["khata_no"].ToString().Trim() == kno && dr["area"].ToString().Trim() == area;

                                    if (isMatch)
                                    {
                                        dr.Delete();
                                    }
                                }

                                dtdelete.AcceptChanges();
                                gvgovlandsrveykhatacertifyreject.DataSource = dtdelete;
                                gvgovlandsrveykhatacertifyreject.DataBind();
                                ViewState["dtgovlandsrveykhatacertifyrejectSaveRecords"] = dtdelete;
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
    private void Bindgridcerify()
    {
        ViewState["dsExportexcel1"] = null;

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
        DataSet dsViewsavegovlandsrveykhatacertify = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,area from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject where  ccode=''" + Session["ccode"].ToString() + "'' and is_circle_cerify=true ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,area numeric)   order by village_name ");

        ////// on local
      //  DataSet dsViewsavegovlandsrveykhatacertify = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,area from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject where  ccode=''" + Session["ccode"].ToString() + "'' and is_circle_cerify=true ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,area numeric)   order by village_name ");
        if (dsViewsavegovlandsrveykhatacertify.Tables[0].Rows.Count > 0)
        {
             Label1.Visible = true;
             btnSaveCertifyRecordsExportinexcel.Visible = true;
            grdViewsavegovlandsrveykhatacertify.Visible = true;
            //  btnSaveRecordsExportinexcel.Visible = true;
            grdViewsavegovlandsrveykhatacertify.DataSource = dsViewsavegovlandsrveykhatacertify;
            grdViewsavegovlandsrveykhatacertify.DataBind();
            ViewState["dsViewsavegovlandsrveykhatacertify"] = dsViewsavegovlandsrveykhatacertify;
            DataSet dsExportexcelcertify = new DataSet();
            dsExportexcelcertify = (DataSet)ViewState["dsViewsavegovlandsrveykhatacertify"];
            ViewState["dsExportexcelcertify"] = dsExportexcelcertify;
            //     excelreportshow(dsgovlandarealessthan10guntheSaveRecords);

        }

    }
    private void Bindgridreject()
    {
        ViewState["dsExportexcel1"] = null;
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
        DataSet dsViewsavegovlandsrveykhatareject = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,area from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject where  ccode=''" + Session["ccode"].ToString() + "'' and is_circle_reject=true ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,area numeric)   order by village_name ");

        ////// on local
     //   DataSet dsViewsavegovlandsrveykhatareject = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,area from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhata_circleCertifyReject where  ccode=''" + Session["ccode"].ToString() + "'' and is_circle_reject=true ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,area numeric)   order by village_name ");
        if (dsViewsavegovlandsrveykhatareject.Tables[0].Rows.Count > 0)
        {
             Label2.Visible = true;
             btnSaveRejectRecordsExportinexcel.Visible = true;
            grdViewsavegovlandsrveykhatareject.Visible = true;
            //  btnSaveRecordsExportinexcel.Visible = true;
            grdViewsavegovlandsrveykhatareject.DataSource = dsViewsavegovlandsrveykhatareject;
            grdViewsavegovlandsrveykhatareject.DataBind();
            ViewState["dsViewsavegovlandsrveykhatareject"] = dsViewsavegovlandsrveykhatareject;
            DataSet dsExportexcelreject = new DataSet();
            dsExportexcelreject = (DataSet)ViewState["dsViewsavegovlandsrveykhatareject"];
            ViewState["dsExportexcelreject"] = dsExportexcelreject;
            //     excelreportshow(dsgovlandarealessthan10guntheSaveRecords);

        }

    }

    public string excelreportshow_certify(DataSet ds)
    {
        DataSet dsExportexcel = new DataSet();
        dsExportexcel = (DataSet)ViewState["dsExportexcelcertify"];
        DataTable dt = dsExportexcel.Tables[0].DefaultView.ToTable(false, "pins", "khata_no", "area");
        dt.Columns["pins"].ColumnName = "सर्व्हे क्रमांक";
        dt.Columns["khata_no"].ColumnName = "खाता क्रमांक";
        dt.Columns["area"].ColumnName = "क्षेत्र";


        StringBuilder sb = new StringBuilder();
        sb.Append("<div style='position:relative;'>");
        sb.Append("<h5 style='text-align:center; position:relative; padding-right:140px;'>सरकार भूधारणा असणारे गट/खाता क्रमांक ई-पीक पाहणी साठी कायमस्वरूपी बंद केलेले पुन्हा खुले करण्यासाठी मंडळ अधिकारी यांनी मंजूर केलेले सर्व्हे/खाता क्रमांक यादी   &nbsp;&nbsp;&nbsp;&nbsp;" + "<span style='position:absolute; right:0; top:4px; font-size:14px;'>दिनांक: " + DateTime.Now.ToString("dd-MMM-yyyy") + "</span></h5>");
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
            string fileName = string.Format("गाव_{0}_सरकार भूधारणा असणारे गट/खाता क्रमांक ई-पीक पाहणी साठी कायमस्वरूपी बंद केलेले पुन्हा खुले करण्यासाठी मंडळ अधिकारी यांनी मंजूर केलेले सर्व्हे व खाता क्रमांकाची यादी.xls", villageName);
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

    public string excelreportshow_reject(DataSet ds)
    {
        DataSet dsExportexcel = new DataSet();
        dsExportexcel = (DataSet)ViewState["dsExportexcelreject"];
        DataTable dt = dsExportexcel.Tables[0].DefaultView.ToTable(false, "pins", "khata_no", "area");
        dt.Columns["pins"].ColumnName = "सर्व्हे क्रमांक";
        dt.Columns["khata_no"].ColumnName = "खाता क्रमांक";
        dt.Columns["area"].ColumnName = "क्षेत्र";


        StringBuilder sb = new StringBuilder();
        sb.Append("<div style='position:relative;'>");
        sb.Append("<h5 style='text-align:center; position:relative; padding-right:140px;'>सरकार भूधारणा असणारे गट/खाता क्रमांक ई-पीक पाहणी साठी कायमस्वरूपी बंद केलेले पुन्हा खुले करण्यासाठी मंडळ अधिकारी यांनी नामंजूर केलेले सर्व्हे/खाता क्रमांक यादी   &nbsp;&nbsp;&nbsp;&nbsp;" + "<span style='position:absolute; right:0; top:4px; font-size:14px;'>दिनांक: " + DateTime.Now.ToString("dd-MMM-yyyy") + "</span></h5>");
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
            string fileName = string.Format("गाव_{0}_सरकार भूधारणा असणारे गट/खाता क्रमांक ई-पीक पाहणी साठी कायमस्वरूपी बंद केलेले पुन्हा खुले करण्यासाठी मंडळ अधिकारी यांनी नामंजूर केलेले सर्व्हे व खाता क्रमांकाची यादी.xls", villageName);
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

    protected void btnSaveCertifyRecordsExportinexcel_Click(object sender, EventArgs e)
    {
        DataSet dsgovlandsrveykhatacertifySaveRecords = (DataSet)ViewState["dsExportexcel1"];
        excelreportshow_certify(dsgovlandsrveykhatacertifySaveRecords);
    }
    protected void btnSaveRejectRecordsExportinexcel_Click(object sender, EventArgs e)
    {
        DataSet dsgovlandsrveykhatarejectSaveRecords = (DataSet)ViewState["dsExportexcel1"];
        excelreportshow_reject(dsgovlandsrveykhatarejectSaveRecords);
    }
}