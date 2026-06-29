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

public partial class govlandsurveykhata_block : System.Web.UI.Page
{
    clscommonfun objclscommfun;
    DataTable dtgovlandSavesrveykhatablock = new DataTable();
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
            Session["SelectedPins"] = null;
            string district_details = Session["district_details"].ToString();
            string db_name = district_details.Split('#')[0].ToString();
            string ip = district_details.Split('#')[1].ToString();
            /////on server 
              DataSet dsDeClareSurveyKhata = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select ccode from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select ccode from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govland_arealessthan10gunthe_declaration where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdeclareSurveyKhata (ccode character varying) ");

            ////// on local
         //   DataSet dsDeClareSurveyKhata = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select ccode from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select ccode from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govland_arealessthan10gunthe_declaration where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdeclareSurveyKhata (ccode character varying) ");

            if (dsDeClareSurveyKhata != null && dsDeClareSurveyKhata.Tables[0].Rows.Count > 0)
            {
                string vlgcode = dsDeClareSurveyKhata.Tables[0].Rows[0]["ccode"].ToString();
                if (vlgcode != "")
                {
                    string msg = "सदर गावातील सरकार भूधारणा असणारे गट ई-पीक पाहणी साठी कायमस्वरूपी बंद करणे असे सर्व्हे/खाता क्रमांक घोषणा करून झालेले असल्यामुळे सर्व्हे/खाता उपलब्ध होऊ शकत नाही.";
                    msg = msg.Replace("'", "\\'"); // escape single quotes
                    string popupScript = "<script>alert('" + msg + "');</script>";
                    ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", popupScript);
                    BindGridViewSaveRecords();
                }
                else
                {
                    BindGridView();
                    BindGridViewSaveRecords();
                }
            }
            else
            {
                BindGridView();
                BindGridViewSaveRecords();
            }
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


                        foreach (GridViewRow gvrow in gvgovlandsrveykhatablock.Rows)
                        {

                            CheckBox CheckBox1 = (CheckBox)gvrow.FindControl("chkgovlandsrveykhatablock");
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


                                if ((DataTable)ViewState["dtgovlandSavesrveykhatablock"] != null)
                                {
                                    dtgovlandSavesrveykhatablock = (DataTable)ViewState["dtgovlandSavesrveykhatablock"];
                                }
                                else
                                {
                                    dtgovlandSavesrveykhatablock = CreateDataTable("area10gunthe", new string[] { "district_code", "taluka_code", "village_name", "ccode", "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "pins", "khata_no", "marked", "area" }, new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string) });
                                }

                                DataRow drgovlandSavesrveykhatablock = dtgovlandSavesrveykhatablock.NewRow();

                                drgovlandSavesrveykhatablock["district_code"] = strDistcode.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["taluka_code"] = strTalcode.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["village_name"] = strVlgnm.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["ccode"] = strCcode.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pin"] = strPin.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pin1"] = strPin1.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pin2"] = strPin2.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pin3"] = strPin3.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pin4"] = strPin4.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pin5"] = strPin5.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pin6"] = strPin6.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pin7"] = strPin7.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pin8"] = strPin8.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["pins"] = strSno.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["khata_no"] = strKno.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["marked"] = strMarked.Text.Trim().ToString();
                                drgovlandSavesrveykhatablock["area"] = strArea.Text.Trim().ToString();

                                dtgovlandSavesrveykhatablock.Rows.Add(drgovlandSavesrveykhatablock);
                                dtgovlandSavesrveykhatablock.AcceptChanges();
                                ViewState["dtgovlandSavesrveykhatablock"] = dtgovlandSavesrveykhatablock;
                            }
                        }


                        DataTable dtSave = (DataTable)ViewState["dtgovlandSavesrveykhatablock"];
                        foreach (DataRow dr in dtSave.Rows)
                        {
                            string colvalues = "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"].ToString() + "','" + dr["village_name"].ToString() + "','" + dr["ccode"].ToString() + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "','" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "','" + dr["pin4"].ToString() + "','" + dr["pin5"].ToString() + "','" + dr["pin6"].ToString() + "','" + dr["pin7"].ToString() + "','" + dr["pin8"].ToString() + "','" + dr["khata_no"].ToString() + "','" + dr["marked"].ToString() + "','" + dr["area"].ToString() + "' ";
                            objclscommfunedit.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock", "district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, marked, area", colvalues, Convert.ToString(Session["UserName"]), ref dbCommand);
                        }


                        dbTransaction.Commit();
                        string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        //////viewstate for declaration of selected survey number 
                        //DataTable dtDeclaregovland = (DataTable)ViewState["dtgovlandSavearealessthan10gunthe"];
                        //DataTable dtDeclaregovlandcopy = dtDeclaregovland.Copy();
                        //ViewState["dtDeclaregovlandSavearealessthan10gunthe"] = dtDeclaregovlandcopy;
                        BindGridViewSaveRecords();
                        foreach (GridViewRow gvRow in gvgovlandsrveykhatablock.Rows)
                        {
                            CheckBox chk = (CheckBox)gvRow.FindControl("chkgovlandsrveykhatablock");
                            if (chk != null && chk.Checked)
                            {
                                Label lblSurveyno = (Label)gvRow.FindControl("lblSurveyno");
                                Label lblKno = (Label)gvRow.FindControl("lblKno");
                                Label lblArea = (Label)gvRow.FindControl("lblArea");
                                string sno = lblSurveyno.Text.Trim();
                                string kno = lblKno.Text.Trim();
                                string area = lblArea.Text.Trim();
                                DataTable dtdelete = (DataTable)ViewState["dtgovlandsrveykhatablock"];
                                foreach (DataRow dr in dtdelete.Select())
                                {
                                    bool isMatch = dr["pins"].ToString().Trim() == sno && dr["khata_no"].ToString().Trim() == kno && dr["area"].ToString().Trim() == area;

                                    if (isMatch)
                                    {
                                        dr.Delete();
                                    }
                                }

                                dtdelete.AcceptChanges();
                                gvgovlandsrveykhatablock.DataSource = dtdelete;
                                gvgovlandsrveykhatablock.DataBind();
                                ViewState["dtgovlandsrveykhatablock"] = dtdelete;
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

    protected void gvgovlandsrveykhatablock_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string id = Convert.ToString(gvgovlandsrveykhatablock.DataKeys[e.Row.RowIndex].Value);
            CheckBox chk = (CheckBox)e.Row.FindControl("chkgovlandsrveykhatablock");
            if (SelectedPins.Contains(id))
                chk.Checked = true;
        }
    }

    private void SaveSelectedPins()
    {
        foreach (GridViewRow row in gvgovlandsrveykhatablock.Rows)
        {
            string id = Convert.ToString(gvgovlandsrveykhatablock.DataKeys[row.RowIndex].Value);
            CheckBox chk = (CheckBox)row.FindControl("chkgovlandsrveykhatablock");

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

    protected void gvgovlandsrveykhatablock_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        SaveSelectedPins();
        gvgovlandsrveykhatablock.PageIndex = e.NewPageIndex;
        BindGridView();
    }
    private void BindGridView()
    {
        string district_details = Session["district_details"].ToString();
        string db_name = district_details.Split('#')[0].ToString();
        string ip = district_details.Split('#')[1].ToString();

        string pincase2 = "rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||";
        pincase2 += "(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||";
        pincase2 += "(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||";
        pincase2 += "(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||";
        pincase2 += "(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||";
        pincase2 += "(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||";
        pincase2 += "(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||";
        pincase2 += "(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||";
        pincase2 += "(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/') as pins";

        /////on server 
        //   DataSet dsgovlandsrveykhatablock = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select mvc.district_code,  mvc.taluka_code,mvc.village_name,  f7.ccode,  f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4,  f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked,  (f7k.total_area_h + f7k.potkharaba) AS area from " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON mvc.ccode = f7.ccode join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin  = f7k.pin  and f7.pin1 = f7k.pin1  and f7.pin2 = f7k.pin2   and f7.pin3 = f7k.pin3  and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5  and f7.pin6 = f7k.pin6  and f7.pin7 = f7k.pin7  and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a    ON f7.ccode = f7a.ccode and f7.pin  = f7a.pin and f7.pin1 = f7a.pin1  and f7.pin2 = f7a.pin2  and f7.pin3 = f7a.pin3  and f7.pin4 = f7a.pin4  and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where f7.ccode = '" + Convert.ToString(Session["ccode"]) + "'  and (f7k.total_area_h + f7k.potkharaba) <= 0.10  and (f7k.total_area_h + f7k.potkharaba) <> 0 and f7k.marked <> 'Y' and not exists (select 1  from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f6 where f6.ccode = f7.ccode and f6.pin = f7.pin  and f6.pin1 = f7.pin1 and f6.pin2= f7.pin2  and f6.pin3 = f7.pin3  and f6.pin4 = f7.pin4 and f6.pin5  = f7.pin5 and f6.pin6  = f7.pin6 and f6.pin7  = f7.pin7 and f6.pin8  = f7.pin8 and f6.khata_no = '500001') and exists (select 1 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f2 where f2.ccode = f7.ccode   and f2.pin   = f7.pin  and f2.pin1  = f7.pin1    and f2.pin2  = f7.pin2  and f2.pin3  = f7.pin3  and f2.pin4  = f7.pin4 and f2.pin5  = f7.pin5 and f2.pin6  = f7.pin6  and f2.pin7  = f7.pin7  and f2.pin8  = f7.pin8 and (f2.fname || f2.mname || f2.lname like '%सरकार%'  or f2.fname || f2.mname || f2.lname like '%शासन%' or f2.fname || f2.mname || f2.lname like '%महाराष्ट्र%' or f2.fname || f2.mname || f2.lname like '%गव्हर्नमेंट%'  OR f7.tenure_code IN (3,4)  OR exists ( select 1  from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail f3  where f3.ccode = f2.ccode  and f3.khata_no = f2.khata_no  and f3.khata_type IN (7,8,9,10,11) ) ))  and  (mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7,f7.pin8, f7k.khata_no) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from  dblink('dbname=" + db_name + "crop user=emutation_admin  password=nlrmpemut$234 host=" + ip + " port=6432', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock where  ccode=''" + Convert.ToString(Session["ccode"]) + "''   ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying) )  order by village_name ");
        ////09-01-2026 updated only gov land not gov land with 10gunthe records
       DataSet dsgovlandsrveykhatablock = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select mvc.district_code,  mvc.taluka_code,mvc.village_name,  f7.ccode,  f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4,  f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked,  (f7k.total_area_h + f7k.potkharaba) AS area from " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON mvc.ccode = f7.ccode join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin  = f7k.pin  and f7.pin1 = f7k.pin1  and f7.pin2 = f7k.pin2   and f7.pin3 = f7k.pin3  and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5  and f7.pin6 = f7k.pin6  and f7.pin7 = f7k.pin7  and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a    ON f7.ccode = f7a.ccode and f7.pin  = f7a.pin and f7.pin1 = f7a.pin1  and f7.pin2 = f7a.pin2  and f7.pin3 = f7a.pin3  and f7.pin4 = f7a.pin4  and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where f7.ccode = '" + Convert.ToString(Session["ccode"]) + "' and (f7k.total_area_h + f7k.potkharaba) <> 0 and f7k.marked <> 'Y' and not exists (select 1  from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f6 where f6.ccode = f7.ccode and f6.pin = f7.pin  and f6.pin1 = f7.pin1 and f6.pin2= f7.pin2  and f6.pin3 = f7.pin3  and f6.pin4 = f7.pin4 and f6.pin5  = f7.pin5 and f6.pin6  = f7.pin6 and f6.pin7  = f7.pin7 and f6.pin8  = f7.pin8 and f6.khata_no = '500001') and exists (select 1 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f2 where f2.ccode = f7.ccode   and f2.pin   = f7.pin  and f2.pin1  = f7.pin1    and f2.pin2  = f7.pin2  and f2.pin3  = f7.pin3  and f2.pin4  = f7.pin4 and f2.pin5  = f7.pin5 and f2.pin6  = f7.pin6  and f2.pin7  = f7.pin7  and f2.pin8  = f7.pin8 and (f2.fname || f2.mname || f2.lname like '%सरकार%'  or f2.fname || f2.mname || f2.lname like '%शासन%' or f2.fname || f2.mname || f2.lname like '%महाराष्ट्र%' or f2.fname || f2.mname || f2.lname like '%गव्हर्नमेंट%'  OR f7.tenure_code IN (3,4)  OR exists ( select 1  from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail f3  where f3.ccode = f2.ccode  and f3.khata_no = f2.khata_no  and f3.khata_type IN (7,8,9,10,11) ) ))  and  (mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7,f7.pin8, f7k.khata_no) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from  dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock where  ccode=''" + Convert.ToString(Session["ccode"]) + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying) )  order by village_name ");

        ////// on local
        // DataSet dsgovlandsrveykhatablock = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select mvc.district_code,  mvc.taluka_code,mvc.village_name,  f7.ccode,  f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4,  f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked,  (f7k.total_area_h + f7k.potkharaba) AS area from " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON mvc.ccode = f7.ccode join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin  = f7k.pin  and f7.pin1 = f7k.pin1  and f7.pin2 = f7k.pin2   and f7.pin3 = f7k.pin3  and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5  and f7.pin6 = f7k.pin6  and f7.pin7 = f7k.pin7  and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a    ON f7.ccode = f7a.ccode and f7.pin  = f7a.pin and f7.pin1 = f7a.pin1  and f7.pin2 = f7a.pin2  and f7.pin3 = f7a.pin3  and f7.pin4 = f7a.pin4  and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where f7.ccode = '" + Convert.ToString(Session["ccode"]) + "'  and (f7k.total_area_h + f7k.potkharaba) <= 0.10  and (f7k.total_area_h + f7k.potkharaba) <> 0 and f7k.marked <> 'Y' and not exists (select 1  from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f6 where f6.ccode = f7.ccode and f6.pin = f7.pin  and f6.pin1 = f7.pin1 and f6.pin2= f7.pin2  and f6.pin3 = f7.pin3  and f6.pin4 = f7.pin4 and f6.pin5  = f7.pin5 and f6.pin6  = f7.pin6 and f6.pin7  = f7.pin7 and f6.pin8  = f7.pin8 and f6.khata_no = '500001') and exists (select 1 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f2 where f2.ccode = f7.ccode   and f2.pin   = f7.pin  and f2.pin1  = f7.pin1    and f2.pin2  = f7.pin2  and f2.pin3  = f7.pin3  and f2.pin4  = f7.pin4 and f2.pin5  = f7.pin5 and f2.pin6  = f7.pin6  and f2.pin7  = f7.pin7  and f2.pin8  = f7.pin8 and (f2.fname || f2.mname || f2.lname like '%सरकार%'  or f2.fname || f2.mname || f2.lname like '%शासन%' or f2.fname || f2.mname || f2.lname like '%महाराष्ट्र%' or f2.fname || f2.mname || f2.lname like '%गव्हर्नमेंट%'  OR f7.tenure_code IN (3,4)  OR exists ( select 1  from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail f3  where f3.ccode = f2.ccode  and f3.khata_no = f2.khata_no  and f3.khata_type IN (7,8,9,10,11) ) ))  and  (mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7,f7.pin8, f7k.khata_no) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from  dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock where  ccode=''" + Convert.ToString(Session["ccode"]) + "''   ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying) )  order by village_name ");
        ////09-01-2026 updated only gov land not gov land with 10gunthe records
       // DataSet dsgovlandsrveykhatablock = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select mvc.district_code,  mvc.taluka_code,mvc.village_name,  f7.ccode,  f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4,  f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked,  (f7k.total_area_h + f7k.potkharaba) AS area from " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON mvc.ccode = f7.ccode join " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin  = f7k.pin  and f7.pin1 = f7k.pin1  and f7.pin2 = f7k.pin2   and f7.pin3 = f7k.pin3  and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5  and f7.pin6 = f7k.pin6  and f7.pin7 = f7k.pin7  and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a    ON f7.ccode = f7a.ccode and f7.pin  = f7a.pin and f7.pin1 = f7a.pin1  and f7.pin2 = f7a.pin2  and f7.pin3 = f7a.pin3  and f7.pin4 = f7a.pin4  and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where f7.ccode = '" + Convert.ToString(Session["ccode"]) + "' and (f7k.total_area_h + f7k.potkharaba) <> 0 and f7k.marked <> 'Y' and not exists (select 1  from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f6 where f6.ccode = f7.ccode and f6.pin = f7.pin  and f6.pin1 = f7.pin1 and f6.pin2= f7.pin2  and f6.pin3 = f7.pin3  and f6.pin4 = f7.pin4 and f6.pin5  = f7.pin5 and f6.pin6  = f7.pin6 and f6.pin7  = f7.pin7 and f6.pin8  = f7.pin8 and f6.khata_no = '500001') and exists (select 1 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f2 where f2.ccode = f7.ccode   and f2.pin   = f7.pin  and f2.pin1  = f7.pin1    and f2.pin2  = f7.pin2  and f2.pin3  = f7.pin3  and f2.pin4  = f7.pin4 and f2.pin5  = f7.pin5 and f2.pin6  = f7.pin6  and f2.pin7  = f7.pin7  and f2.pin8  = f7.pin8 and (f2.fname || f2.mname || f2.lname like '%सरकार%'  or f2.fname || f2.mname || f2.lname like '%शासन%' or f2.fname || f2.mname || f2.lname like '%महाराष्ट्र%' or f2.fname || f2.mname || f2.lname like '%गव्हर्नमेंट%'  OR f7.tenure_code IN (3,4)  OR exists ( select 1  from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail f3  where f3.ccode = f2.ccode  and f3.khata_no = f2.khata_no  and f3.khata_type IN (7,8,9,10,11) ) ))  and  (mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7,f7.pin8, f7k.khata_no) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from  dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock where  ccode=''" + Convert.ToString(Session["ccode"]) + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying) )  order by village_name ");

        DataTable dtgovlandsrveykhatablock = (DataTable)dsgovlandsrveykhatablock.Tables[0];
        if (dtgovlandsrveykhatablock.Rows.Count > 0)
        {
            gvgovlandsrveykhatablock.DataSource = dtgovlandsrveykhatablock;
            gvgovlandsrveykhatablock.DataBind();
            ViewState["dtgovlandsrveykhatablock"] = dtgovlandsrveykhatablock;
            btnSave.Visible = true;
            btnDeclaration.Visible = true;
        }
        else
        {
            BindGridViewSaveRecords();
            string popupScript = "<script language='javascript'>alert('सरकार भूधारणा असणारे गट ई-पीक पाहणी साठी कायमस्वरूपी बंद करणे असे सर्व्हे/खाता निवडण्यासाठी माहिती उपलब्ध नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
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
        DataSet dsViewsavegovlandsrveykhatablock = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,area from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,area numeric)   order by village_name ");

        ////// on local
       // DataSet dsViewsavegovlandsrveykhatablock = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,area from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,area numeric)   order by village_name ");
        DataTable dtViewsavegovlandsrveykhatablock = (DataTable)dsViewsavegovlandsrveykhatablock.Tables[0];
        if (dtViewsavegovlandsrveykhatablock.Rows.Count > 0)
        {
            Label1.Visible = true;
            grdViewsavegovlandsrveykhatablock.Visible = true;
            btnSaveRecordsExportinexcel.Visible = true;
            grdViewsavegovlandsrveykhatablock.DataSource = dsViewsavegovlandsrveykhatablock;
            grdViewsavegovlandsrveykhatablock.DataBind();
            ViewState["dsViewsavegovlandsrveykhatablock"] = dsViewsavegovlandsrveykhatablock;
            DataSet dsExportexcel1 = new DataSet();
            dsExportexcel1 = (DataSet)ViewState["dsViewsavegovlandsrveykhatablock"];
            ViewState["dsExportexcel1"] = dsExportexcel1;
            //     excelreportshow(dsgovlandarealessthan10guntheSaveRecords);

        }

    }
    protected void grdViewsavegovlandsrveykhatablock_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdViewsavegovlandsrveykhatablock.PageIndex = e.NewPageIndex;
        BindGridViewSaveRecords();
    }
    public string excelreportshow(DataSet ds)
    {
        DataSet dsExportexcel = new DataSet();
        dsExportexcel = (DataSet)ViewState["dsExportexcel1"];

        DataTable dt = dsExportexcel.Tables[0].DefaultView.ToTable(false, "pins", "khata_no", "area");
        dt.Columns["pins"].ColumnName = "सर्व्हे क्रमांक";
        dt.Columns["khata_no"].ColumnName = "खाता क्रमांक";
        dt.Columns["area"].ColumnName = "क्षेत्र";


        StringBuilder sb = new StringBuilder();
        sb.Append("<div style='position:relative;'>");
        sb.Append("<h5 style='text-align:center; position:relative; padding-right:140px;'>सरकार भूधारणा असणारे गट ई-पीक पाहणी साठी कायमस्वरूपी तलाठी यांच्या लॉगिन ने बंद केलेले सर्व्हे/खाता क्रमांक यादी  &nbsp;&nbsp;&nbsp;&nbsp;" + "<span style='position:absolute; right:0; top:4px; font-size:14px;'>दिनांक: " + DateTime.Now.ToString("dd-MMM-yyyy") + "</span></h5>");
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
            string fileName = string.Format("गाव_{0}_सरकार भूधारणा असणारे गट ई-पीक पाहणी साठी कायमस्वरूपी बंद करणे असे सर्व्हे_खाता क्रमांक यादी.xls", villageName);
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
        DataSet dsgovlandsrveykhatablockSaveRecords = (DataSet)ViewState["dsExportexcel1"];
        excelreportshow(dsgovlandsrveykhatablockSaveRecords);
    }
    protected void btnDeclaration_Click(object sender, EventArgs e)
    {
        string confirmValue = Request.Form["confirm_value"];
        if (confirmValue == "saveData")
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
                            // DataTable dtDeclaration = (DataTable)ViewState["dtgovlandSavearealessthan10gunthe"];

                            // DataTable dtDeclaration = (DataTable)ViewState["dtDeclaregovlandSavearealessthan10gunthe"];
                            //   foreach (DataRow dr in dtDeclaration.Rows)
                            //   {
                            string colvalues = " '" + Convert.ToString(Session["ccode"]) + "',now(),'" + Convert.ToString(Session["UserName"]) + "' ";
                            objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_govland_arealessthan10gunthe_declaration", "ccode,timestatus,login_id", colvalues, ref dbCommand);
                            //  }
                            dbTransaction.Commit();
                            string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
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
            }
        }
        else
        {
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('सरकार भूधारणा असणारे गट ई-पीक पाहणी साठी कायमस्वरूपी बंद करणे असे सर्व्हे/खाता क्रमांक निवडून साठवा करू शकता..')", true);
        }
    }
    //protected void grdViewMovegovlandarealessthan10gunthe_RowDeleting(object sender, GridViewDeleteEventArgs e)
    //{
    //        foreach (GridViewRow dr in grdViewMovegovlandarealessthan10gunthe.Rows)
    //        {
    //           // Button btnDelete = ((Button)grdViewMovegovlandarealessthan10gunthe.Rows[Convert.ToInt32(e.RowIndex)].FindControl("btnDelete"));
    //            string lblKno = ((Label)grdViewMovegovlandarealessthan10gunthe.Rows[Convert.ToInt32(e.RowIndex)].FindControl("lblKno")).Text;
    //            string lblArea = ((Label)grdViewMovegovlandarealessthan10gunthe.Rows[Convert.ToInt32(e.RowIndex)].FindControl("lblArea")).Text;
    //            string surveyno = ((Label)grdViewMovegovlandarealessthan10gunthe .Rows[Convert.ToInt32(e.RowIndex)].FindControl("lblSurveyno")).Text;
    //            string[] pins = new string[9];

    //            string pin = ""; string pin1 = ""; string pin2 = ""; string pin3 = ""; string pin4 = ""; string pin5 = ""; string pin6 = ""; string pin7 = ""; string pin8 = "";

    //            for (int x = 0; x < 9; x++)
    //            {
    //                if (x >= surveyno.Split('/').Length)
    //                {
    //                    pins[x] = "";
    //                }
    //                else
    //                {
    //                    pins[x] = surveyno.Split('/')[x];
    //                }

    //                    pin = Convert.ToString(pins[0]);
    //                    if (pin != null)
    //                    {
    //                        ViewState["pin"] = pin;
    //                    }
    //                    else
    //                    {
    //                        pin = "";
    //                    }

    //                    pin1 = Convert.ToString(pins[1]);
    //                    if (pin1 != null)
    //                    {
    //                        ViewState["pin1"] = pin1;
    //                    }
    //                    else
    //                    {
    //                        pin1 = "";
    //                    }
    //                    pin2 = Convert.ToString(pins[2]);
    //                    if (pin2 != null)
    //                    {

    //                        ViewState["pin2"] = pin2;
    //                    }
    //                    else
    //                    {
    //                        pin2 = "";
    //                    }
    //                    pin3 = Convert.ToString(pins[3]);
    //                    if (pin3 != null)
    //                    {
    //                        ViewState["pin3"] = pin3;
    //                    }
    //                    else
    //                    {
    //                        pin3 = "";
    //                    }
    //                    pin4 = Convert.ToString(pins[4]);
    //                    if (pin4 != null)
    //                    {
    //                        ViewState["pin4"] = pin4;
    //                    }
    //                    else
    //                    {
    //                        pin4 = "";
    //                    }
    //                    pin5 = Convert.ToString(pins[5]);
    //                    if (pin5 != null)
    //                    {
    //                        ViewState["pin5"] = pin5;
    //                    }
    //                    else
    //                    {
    //                        pin5 = "";
    //                    }
    //                    pin6 = Convert.ToString(pins[6]);
    //                    if (pin6 != null)
    //                    {
    //                        ViewState["pin6"] = pin6;
    //                    }
    //                    else
    //                    {
    //                        pin6 = "";
    //                    }
    //                    pin7 = Convert.ToString(pins[7]);
    //                    if (pin7 != null)
    //                    {
    //                        ViewState["pin7"] = pin7;
    //                    }
    //                    else
    //                    {
    //                        pin7 = "";
    //                    }
    //                    pin8 = Convert.ToString(pins[8]);
    //                    if (pin8 != null)
    //                    {
    //                        ViewState["pin8"] = pin8;
    //                    }
    //                    else
    //                    {
    //                        pin8 = "";
    //                    }
    //            }
    //                 string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"]) + "crop"].ConnectionString.ToString();
    //                 using (DbConnection connection = new NpgsqlConnection(_connectionString))
    //                 {
    //                     connection.Open();
    //                     DbTransaction dbTransaction;
    //                     using (dbTransaction = connection.BeginTransaction())
    //                     {
    //                         DbCommand dbCommand;
    //                         using (dbCommand = connection.CreateCommand())
    //                         {
    //                             dbCommand.Transaction = dbTransaction;
    //                             dbCommand.CommandType = CommandType.Text;
    //                             try
    //                             {
    //                                 objedit.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock", "ccode='" + Session["ccode"].ToString() + "' and pin='" + pin.ToString() + "' and pin1='" + pin1.ToString() + "' and pin2='" + pin2.ToString() + "' and pin3='" + pin3.ToString() + "' and pin4='" + pin4.ToString() + "' and pin5='" + pin5.ToString() + "' and pin6='" + pin6.ToString() + "' and pin7='" + pin7.ToString() + "' and pin8='" + pin8.ToString() + "' and khata_no='" + lblKno.ToString() + "' ", Session["UserName"].ToString(), ref dbCommand);
    //                                 dbTransaction.Commit();
    //                                 string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
    //                                 ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //                             }
    //                             catch (Exception ex)
    //                             {
    //                                 ExceptionHandling excpt = new ExceptionHandling(); string error = "";
    //                                 if (Session["UserName"] != null)
    //                                     error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //                                 else
    //                                     error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //                                 // string popupScript = "alert('" + error + "');";
    //                                 string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
    //                                 ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

    //                             }
    //                         }
    //                     }
    //                 }
    //                 DataSet dsgovlandarealessthan10guntheSaveRecords = ((DataSet)ViewState["dsgovlandarealessthan10guntheSaveRecords"]);
    //                 dsgovlandarealessthan10guntheSaveRecords.Tables[0].Rows.RemoveAt(e.RowIndex);
    //                 ViewState["dsgovlandarealessthan10guntheSaveRecords"] = dsgovlandarealessthan10guntheSaveRecords;
    //                 grdViewMovegovlandarealessthan10gunthe.DataSource = dsgovlandarealessthan10guntheSaveRecords;
    //                 grdViewMovegovlandarealessthan10gunthe.DataBind();

    //        }      
    //}
    //protected void grdViewMovegovlandarealessthan10gunthe_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    if (e.CommandName == "DeleteRow")
    //    {
    //        int rowIndex = Convert.ToInt32(e.CommandArgument);
    //        GridViewRow row = grdViewMovegovlandarealessthan10gunthe.Rows[rowIndex];
    //        Label lblSurveyno = row.FindControl("lblSurveyno") as Label;
    //        string surveyno = lblSurveyno != null ? lblSurveyno.Text : string.Empty;
    //        Label lblKno = row.FindControl("lblKno") as Label;
    //        string kno = lblKno != null ? lblKno.Text : string.Empty;
    //        Label lblArea = row.FindControl("lblArea") as Label;
    //        string area = lblArea != null ? lblArea.Text : string.Empty;
    //        string[] pins = new string[9];

    //        string pin = ""; string pin1 = ""; string pin2 = ""; string pin3 = ""; string pin4 = ""; string pin5 = ""; string pin6 = ""; string pin7 = ""; string pin8 = "";

    //        for (int x = 0; x < 9; x++)
    //        {
    //            if (x >= surveyno.Split('/').Length)
    //            {
    //                pins[x] = "";
    //            }
    //            else
    //            {
    //                pins[x] = surveyno.Split('/')[x];
    //            }

    //            pin = Convert.ToString(pins[0]);
    //            if (pin != null)
    //            {
    //                ViewState["pin"] = pin;
    //            }
    //            else
    //            {
    //                pin = "";
    //            }

    //            pin1 = Convert.ToString(pins[1]);
    //            if (pin1 != null)
    //            {
    //                ViewState["pin1"] = pin1;
    //            }
    //            else
    //            {
    //                pin1 = "";
    //            }
    //            pin2 = Convert.ToString(pins[2]);
    //            if (pin2 != null)
    //            {

    //                ViewState["pin2"] = pin2;
    //            }
    //            else
    //            {
    //                pin2 = "";
    //            }
    //            pin3 = Convert.ToString(pins[3]);
    //            if (pin3 != null)
    //            {
    //                ViewState["pin3"] = pin3;
    //            }
    //            else
    //            {
    //                pin3 = "";
    //            }
    //            pin4 = Convert.ToString(pins[4]);
    //            if (pin4 != null)
    //            {
    //                ViewState["pin4"] = pin4;
    //            }
    //            else
    //            {
    //                pin4 = "";
    //            }
    //            pin5 = Convert.ToString(pins[5]);
    //            if (pin5 != null)
    //            {
    //                ViewState["pin5"] = pin5;
    //            }
    //            else
    //            {
    //                pin5 = "";
    //            }
    //            pin6 = Convert.ToString(pins[6]);
    //            if (pin6 != null)
    //            {
    //                ViewState["pin6"] = pin6;
    //            }
    //            else
    //            {
    //                pin6 = "";
    //            }
    //            pin7 = Convert.ToString(pins[7]);
    //            if (pin7 != null)
    //            {
    //                ViewState["pin7"] = pin7;
    //            }
    //            else
    //            {
    //                pin7 = "";
    //            }
    //            pin8 = Convert.ToString(pins[8]);
    //            if (pin8 != null)
    //            {
    //                ViewState["pin8"] = pin8;
    //            }
    //            else
    //            {
    //                pin8 = "";
    //            }
    //        }
    //        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"]) + "crop"].ConnectionString.ToString();
    //        using (DbConnection connection = new NpgsqlConnection(_connectionString))
    //        {
    //            connection.Open();
    //            DbTransaction dbTransaction;
    //            using (dbTransaction = connection.BeginTransaction())
    //            {
    //                DbCommand dbCommand;
    //                using (dbCommand = connection.CreateCommand())
    //                {
    //                    dbCommand.Transaction = dbTransaction;
    //                    dbCommand.CommandType = CommandType.Text;
    //                    try
    //                    {
    //                        objedit.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_govlandsurveykhatablock", "ccode='" + Session["ccode"].ToString() + "' and pin='" + pin.ToString() + "' and pin1='" + pin1.ToString() + "' and pin2='" + pin2.ToString() + "' and pin3='" + pin3.ToString() + "' and pin4='" + pin4.ToString() + "' and pin5='" + pin5.ToString() + "' and pin6='" + pin6.ToString() + "' and pin7='" + pin7.ToString() + "' and pin8='" + pin8.ToString() + "' and khata_no='" + kno.ToString() + "' and area='" + area.ToString() + "'", Session["UserName"].ToString(), ref dbCommand);
    //                        dbTransaction.Commit();
    //                        string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
    //                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
    //                    }
    //                    catch (Exception ex)
    //                    {
    //                        ExceptionHandling excpt = new ExceptionHandling(); string error = "";
    //                        if (Session["UserName"] != null)
    //                            error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //                        else
    //                            error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
    //                        // string popupScript = "alert('" + error + "');";
    //                        string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
    //                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

    //                    }
    //                }
    //            }
    //        }
    //        DataSet dsgovlandarealessthan10guntheSaveRecords = ((DataSet)ViewState["dsgovlandarealessthan10guntheSaveRecords"]);
    //        dsgovlandarealessthan10guntheSaveRecords.Tables[0].Rows.RemoveAt(rowIndex);
    //        ViewState["dsgovlandarealessthan10guntheSaveRecords"] = dsgovlandarealessthan10guntheSaveRecords;
    //        grdViewMovegovlandarealessthan10gunthe.DataSource = dsgovlandarealessthan10guntheSaveRecords;
    //        grdViewMovegovlandarealessthan10gunthe.DataBind();
    //        BindGridView();
    //    }
    //}

}