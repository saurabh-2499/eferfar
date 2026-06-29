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


public partial class arealessthan10gunthe : System.Web.UI.Page
{

    clscommonfun objclscommfun;
    DataTable dtarealessthan10gunthe = new DataTable();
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

            //with year culti
            ///on server 
           DataSet dsDeClareSurveyKhata = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select ccode,year_culti from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select ccode,year_culti from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe_declaration where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdeclareSurveyKhata (ccode character varying,year_culti integer) ");

            //// on local
         //  DataSet dsDeClareSurveyKhata = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select ccode,year_culti from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select ccode,year_culti from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe_declaration where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdeclareSurveyKhata (ccode character varying,year_culti integer) ");

            if (dsDeClareSurveyKhata != null && dsDeClareSurveyKhata.Tables[0].Rows.Count > 0)
            {
                string vlgcode = dsDeClareSurveyKhata.Tables[0].Rows[0]["ccode"].ToString();
                string yrculti = dsDeClareSurveyKhata.Tables[0].Rows[0]["year_culti"].ToString();
                if (vlgcode != "")
                {
                    if (yrculti != "")
                    {
                        string msg = "सदर गावातील वर्ष " + yrculti + " यासाठी कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे सर्व्हे/खाता क्रमांक घोषणा करून झालेले असल्यामुळे सर्व्हे/खाता उपलब्ध होऊ शकत नाही.";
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
            else
            {
                BindGridView();
                BindGridViewSaveRecords();
            }

            ////without year culti
            //  /////on server 
          ////   DataSet dsDeClareSurveyKhata = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select ccode from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select ccode from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe_declaration where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdeclareSurveyKhata (ccode character varying) ");

          //  ////// on local
          //  DataSet dsDeClareSurveyKhata = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select ccode from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select ccode from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe_declaration where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdeclareSurveyKhata (ccode character varying) ");

          //  if (dsDeClareSurveyKhata != null && dsDeClareSurveyKhata.Tables[0].Rows.Count > 0)
          //  {
          //      string vlgcode = dsDeClareSurveyKhata.Tables[0].Rows[0]["ccode"].ToString();
          //      if (vlgcode != "")
          //      {
          //          string msg = "सदर गावातील कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे सर्व्हे/खाता क्रमांक घोषणा करून झालेले असल्यामुळे सर्व्हे/खाता उपलब्ध होऊ शकत नाही.";
          //          msg = msg.Replace("'", "\\'"); // escape single quotes
          //          string popupScript = "<script>alert('" + msg + "');</script>";
          //          ClientScript.RegisterStartupScript(this.GetType(), "PopupScript", popupScript);
          //          BindGridViewSaveRecords();
          //      }
          //      else
          //      {
          //          BindGridView();
          //          BindGridViewSaveRecords();
          //      }
          //  }
          //  else
          //  {
          //      BindGridView();
          //      BindGridViewSaveRecords();
          //  }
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


                        foreach (GridViewRow gvrow in gvarealessthan10gunthe.Rows)
                        {
                           
                                    CheckBox CheckBox1 = (CheckBox)gvrow.FindControl("chkarealessthan10gunthe");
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


                                        if ((DataTable)ViewState["dtSavearealessthan10gunthe"] != null)
                                        {
                                            dtarealessthan10gunthe = (DataTable)ViewState["dtSavearealessthan10gunthe"];
                                        }
                                        else
                                        {
                                            dtarealessthan10gunthe = CreateDataTable("area10gunthe", new string[] { "district_code", "taluka_code", "village_name", "ccode", "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "pins", "khata_no", "marked", "area", "year_culti" }, new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string), typeof(string) });
                                        }
                                      
                                        DataRow drdtarealessthan10gunthe = dtarealessthan10gunthe.NewRow();

                                        drdtarealessthan10gunthe["district_code"] = strDistcode.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["taluka_code"] = strTalcode.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["village_name"] = strVlgnm.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["ccode"] = strCcode.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pin"] = strPin.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pin1"] = strPin1.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pin2"] = strPin2.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pin3"] = strPin3.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pin4"] = strPin4.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pin5"] = strPin5.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pin6"] = strPin6.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pin7"] = strPin7.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pin8"] = strPin8.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["pins"] = strSno.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["khata_no"] = strKno.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["marked"] = strMarked.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["area"] = strArea.Text.Trim().ToString();
                                        drdtarealessthan10gunthe["year_culti"] = stryrculti.Text.Trim().ToString();

                                        dtarealessthan10gunthe.Rows.Add(drdtarealessthan10gunthe);
                                        dtarealessthan10gunthe.AcceptChanges();
                                        ViewState["dtSavearealessthan10gunthe"] = dtarealessthan10gunthe;
                                    }
                            }


                        DataTable dtSave = (DataTable)ViewState["dtSavearealessthan10gunthe"];
                        foreach (DataRow dr in dtSave.Rows)
                        {
                            string colvalues = "'" + dr["district_code"].ToString() + "','" + dr["taluka_code"].ToString() + "','" + dr["village_name"].ToString() + "','" + dr["ccode"].ToString() + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "','" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "','" + dr["pin4"].ToString() + "','" + dr["pin5"].ToString() + "','" + dr["pin6"].ToString() + "','" + dr["pin7"].ToString() + "','" + dr["pin8"].ToString() + "','" + dr["khata_no"].ToString() + "','" + dr["marked"].ToString() + "'," + maxyear + ",'" + dr["area"].ToString() + "' ";
                            objclscommfunedit.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"])+"crop", Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe", "district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, marked, year_culti, area", colvalues, Convert.ToString(Session["UserName"]), ref dbCommand);
                        }
                                                                         

                        dbTransaction.Commit();
                        string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे .');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        BindGridViewSaveRecords();
                        foreach (GridViewRow gvRow in gvarealessthan10gunthe.Rows)
                        {
                            CheckBox chk = (CheckBox)gvRow.FindControl("chkarealessthan10gunthe");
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
                                DataTable dtdelete = (DataTable)ViewState["dtarealessthan10gunthe"];
                                foreach (DataRow dr in dtdelete.Select())
                                {
                                    bool isMatch = dr["pins"].ToString().Trim() == sno && dr["khata_no"].ToString().Trim() == kno && dr["area"].ToString().Trim() == area && dr["year_culti"].ToString().Trim() == yr.ToString();

                                    if (isMatch)
                                    {
                                        dr.Delete();
                                    }
                                }

                                dtdelete.AcceptChanges();
                                gvarealessthan10gunthe.DataSource = dtdelete;
                                gvarealessthan10gunthe.DataBind();
                                ViewState["dtarealessthan10gunthe"] = dtdelete;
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

    protected void gvarealessthan10gunthe_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string  id = Convert.ToString(gvarealessthan10gunthe.DataKeys[e.Row.RowIndex].Value);
            CheckBox chk = (CheckBox)e.Row.FindControl("chkarealessthan10gunthe");
            if (SelectedPins.Contains(id))
                chk.Checked = true;
        }
    }

    private void SaveSelectedPins()
    {
        foreach (GridViewRow row in gvarealessthan10gunthe.Rows)
        {
            string id = Convert.ToString(gvarealessthan10gunthe.DataKeys[row.RowIndex].Value);
            CheckBox chk = (CheckBox)row.FindControl("chkarealessthan10gunthe");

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

    protected void gvarealessthan10gunthe_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        SaveSelectedPins();
        gvarealessthan10gunthe.PageIndex = e.NewPageIndex;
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
     //   DataSet dsarealessthan10gunthe = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked, year_culti, area  from (select distinct district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked,  area,CASE WHEN EXTRACT(MONTH FROM CURRENT_DATE) BETWEEN 1 AND 7 THEN EXTRACT(YEAR FROM CURRENT_DATE) - 1 ELSE EXTRACT(YEAR FROM CURRENT_DATE) END AS year_culti from (select mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked, (f7a.jirayat_area_h +  f7a.bagayat_area_h +  f7a.tari_area_h +  f7a.varkas_area_h +  f7a.itar_area_h +  f7a.potkharaba_a_h +  f7a.potkharaba_b_h +  f7a.na_area_h) as area from  " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join  " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON f7.ccode = mvc.ccode join  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin = f7k.pin and f7.pin1 = f7k.pin1 and f7.pin2 = f7k.pin2 and f7.pin3 = f7k.pin3 and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5 and f7.pin6 = f7k.pin6 and f7.pin7 = f7k.pin7 and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a ON f7.ccode = f7a.ccode and f7.pin = f7a.pin and f7.pin1 = f7a.pin1 and f7.pin2 = f7a.pin2 and f7.pin3 = f7a.pin3 and f7.pin4 = f7a.pin4 and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where  (f7a.jirayat_area_h +  f7a.bagayat_area_h +  f7a.tari_area_h +  f7a.varkas_area_h +  f7a.itar_area_h +  f7a.potkharaba_a_h +  f7a.potkharaba_b_h +  f7a.na_area_h) <= 0.10  and f7k.marked <> 'Y' and (f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in ( select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where khata_no = '500001' or fname || mname || lname like '%सरकार%'  or fname || mname || lname like '%शासन%' or fname || mname || lname like '%महाराष्ट्र%' or fname || mname || lname like '%गव्हर्नमेंट%') and (f7k.ccode, f7k.khata_no) not in (select distinct ccode, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where khata_type IN (7, 8, 9, 10, 11) )and f7.tenure_code not in (3, 4))) where  ccode='" + Session["ccode"].ToString() + "' and  (district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from  dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric) )  order by village_name ");
        ////updated on 04/12/2025
        DataSet dsarealessthan10gunthe = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked, year_culti, area  from (select distinct district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked,  area,CASE WHEN EXTRACT(MONTH FROM CURRENT_DATE) BETWEEN 1 AND 7 THEN EXTRACT(YEAR FROM CURRENT_DATE) - 1 ELSE EXTRACT(YEAR FROM CURRENT_DATE) END AS year_culti from (select mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked, ( f7k.total_area_h +  f7k.potkharaba ) as area from  " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join  " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON f7.ccode = mvc.ccode join  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin = f7k.pin and f7.pin1 = f7k.pin1 and f7.pin2 = f7k.pin2 and f7.pin3 = f7k.pin3 and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5 and f7.pin6 = f7k.pin6 and f7.pin7 = f7k.pin7 and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a ON f7.ccode = f7a.ccode and f7.pin = f7a.pin and f7.pin1 = f7a.pin1 and f7.pin2 = f7a.pin2 and f7.pin3 = f7a.pin3 and f7.pin4 = f7a.pin4 and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where   ( f7k.total_area_h +  f7k.potkharaba ) <= 0.10 and f7k.marked <> 'Y' and (f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in ( select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where khata_no = '500001' or fname || mname || lname like '%सरकार%'  or fname || mname || lname like '%शासन%' or fname || mname || lname like '%महाराष्ट्र%' or fname || mname || lname like '%गव्हर्नमेंट%') and (f7k.ccode, f7k.khata_no) not in (select distinct ccode, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where khata_type IN (7, 8, 9, 10, 11) )and f7.tenure_code not in (3, 4))) where  ccode='" + Session["ccode"].ToString() + "' and area<>'0.0000' and  (district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from  dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric) )  order by village_name ");
        ////updated on 17/12/2025 year area and marked filds not check in 10 gunthe block table
     //   DataSet dsarealessthan10gunthe = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked, year_culti, area  from (select distinct district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked,  area,CASE WHEN EXTRACT(MONTH FROM CURRENT_DATE) BETWEEN 1 AND 7 THEN EXTRACT(YEAR FROM CURRENT_DATE) - 1 ELSE EXTRACT(YEAR FROM CURRENT_DATE) END AS year_culti from (select mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked, ( f7k.total_area_h +  f7k.potkharaba ) as area from  " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join  " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON f7.ccode = mvc.ccode join  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin = f7k.pin and f7.pin1 = f7k.pin1 and f7.pin2 = f7k.pin2 and f7.pin3 = f7k.pin3 and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5 and f7.pin6 = f7k.pin6 and f7.pin7 = f7k.pin7 and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a ON f7.ccode = f7a.ccode and f7.pin = f7a.pin and f7.pin1 = f7a.pin1 and f7.pin2 = f7a.pin2 and f7.pin3 = f7a.pin3 and f7.pin4 = f7a.pin4 and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where   ( f7k.total_area_h +  f7k.potkharaba ) <= 0.10 and f7k.marked <> 'Y' and (f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in (select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where khata_no = '500001' ) and (f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in ( select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  fname || mname || lname like '%सरकार%'  or fname || mname || lname like '%शासन%' or fname || mname || lname like '%महाराष्ट्र%' or fname || mname || lname like '%गव्हर्नमेंट%') and (f7k.ccode, f7k.khata_no) not in (select distinct ccode, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where khata_type IN (7, 8, 9, 10, 11) )and f7.tenure_code not in (3, 4))) where  ccode='" + Session["ccode"].ToString() + "' and area<>'0.0000' and  (district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from  dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying) )  order by village_name ");

        ////// on local
        //  DataSet dsarealessthan10gunthe = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked, year_culti, area  from (select distinct district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked,  area,CASE WHEN EXTRACT(MONTH FROM CURRENT_DATE) BETWEEN 1 AND 7 THEN EXTRACT(YEAR FROM CURRENT_DATE) - 1 ELSE EXTRACT(YEAR FROM CURRENT_DATE) END AS year_culti from (select mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked, (f7a.jirayat_area_h +  f7a.bagayat_area_h +  f7a.tari_area_h +  f7a.varkas_area_h +  f7a.itar_area_h +  f7a.potkharaba_a_h +  f7a.potkharaba_b_h +  f7a.na_area_h) as area from  " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join  " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON f7.ccode = mvc.ccode join  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin = f7k.pin and f7.pin1 = f7k.pin1 and f7.pin2 = f7k.pin2 and f7.pin3 = f7k.pin3 and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5 and f7.pin6 = f7k.pin6 and f7.pin7 = f7k.pin7 and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a ON f7.ccode = f7a.ccode and f7.pin = f7a.pin and f7.pin1 = f7a.pin1 and f7.pin2 = f7a.pin2 and f7.pin3 = f7a.pin3 and f7.pin4 = f7a.pin4 and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where  (f7a.jirayat_area_h +  f7a.bagayat_area_h +  f7a.tari_area_h +  f7a.varkas_area_h +  f7a.itar_area_h +  f7a.potkharaba_a_h +  f7a.potkharaba_b_h +  f7a.na_area_h) <= 0.10  and f7k.marked <> 'Y' and (f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in ( select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where khata_no = '500001' or fname || mname || lname like '%सरकार%'  or fname || mname || lname like '%शासन%' or fname || mname || lname like '%महाराष्ट्र%' or fname || mname || lname like '%गव्हर्नमेंट%') and (f7k.ccode, f7k.khata_no) not in (select distinct ccode, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where khata_type IN (7, 8, 9, 10, 11) )and f7.tenure_code not in (3, 4))) where  ccode='" + Session["ccode"].ToString() + "' and  (district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric) )  order by village_name ");
        ////updated on 04/12/2025
     //    DataSet dsarealessthan10gunthe = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked, year_culti, area  from (select distinct district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked,  area,CASE WHEN EXTRACT(MONTH FROM CURRENT_DATE) BETWEEN 1 AND 7 THEN EXTRACT(YEAR FROM CURRENT_DATE) - 1 ELSE EXTRACT(YEAR FROM CURRENT_DATE) END AS year_culti from (select mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked, ( f7k.total_area_h +  f7k.potkharaba ) as area from  " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join  " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON f7.ccode = mvc.ccode join  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin = f7k.pin and f7.pin1 = f7k.pin1 and f7.pin2 = f7k.pin2 and f7.pin3 = f7k.pin3 and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5 and f7.pin6 = f7k.pin6 and f7.pin7 = f7k.pin7 and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a ON f7.ccode = f7a.ccode and f7.pin = f7a.pin and f7.pin1 = f7a.pin1 and f7.pin2 = f7a.pin2 and f7.pin3 = f7a.pin3 and f7.pin4 = f7a.pin4 and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where   ( f7k.total_area_h +  f7k.potkharaba ) <= 0.10 and f7k.marked <> 'Y' and (f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in ( select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where khata_no = '500001' or fname || mname || lname like '%सरकार%'  or fname || mname || lname like '%शासन%' or fname || mname || lname like '%महाराष्ट्र%' or fname || mname || lname like '%गव्हर्नमेंट%') and (f7k.ccode, f7k.khata_no) not in (select distinct ccode, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where khata_type IN (7, 8, 9, 10, 11) )and f7.tenure_code not in (3, 4))) where  ccode='" + Session["ccode"].ToString() + "' and area<>'0.0000' and  (district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from  dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric) )  order by village_name ");
        ////updated on 17/12/2025 year area and marked filds not check in 10 gunthe block table      
       // DataSet dsarealessthan10gunthe = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked, year_culti, area  from (select distinct district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,pins, khata_no, marked,  area,CASE WHEN EXTRACT(MONTH FROM CURRENT_DATE) BETWEEN 1 AND 7 THEN EXTRACT(YEAR FROM CURRENT_DATE) - 1 ELSE EXTRACT(YEAR FROM CURRENT_DATE) END AS year_culti from (select mvc.district_code, mvc.taluka_code, mvc.village_name, f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8, " + pincase2 + ",f7k.khata_no, f7k.marked, ( f7k.total_area_h +  f7k.potkharaba ) as area from  " + Convert.ToString(Session["SchemaName"]) + ".form7 f7 join  " + Convert.ToString(Session["SchemaName"]) + ".m_village_census mvc ON f7.ccode = mvc.ccode join  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata f7k ON f7.ccode = f7k.ccode and f7.pin = f7k.pin and f7.pin1 = f7k.pin1 and f7.pin2 = f7k.pin2 and f7.pin3 = f7k.pin3 and f7.pin4 = f7k.pin4  and f7.pin5 = f7k.pin5 and f7.pin6 = f7k.pin6 and f7.pin7 = f7k.pin7 and f7.pin8 = f7k.pin8 join " + Convert.ToString(Session["SchemaName"]) + ".form7_area f7a ON f7.ccode = f7a.ccode and f7.pin = f7a.pin and f7.pin1 = f7a.pin1 and f7.pin2 = f7a.pin2 and f7.pin3 = f7a.pin3 and f7.pin4 = f7a.pin4 and f7.pin5 = f7a.pin5  and f7.pin6 = f7a.pin6 and f7.pin7 = f7a.pin7 and f7.pin8 = f7a.pin8 where   ( f7k.total_area_h +  f7k.potkharaba ) <= 0.10 and f7k.marked <> 'Y' and (f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in (select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where khata_no = '500001' ) and (f7.ccode, f7.pin, f7.pin1, f7.pin2, f7.pin3, f7.pin4, f7.pin5, f7.pin6, f7.pin7, f7.pin8) not in ( select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  fname || mname || lname like '%सरकार%'  or fname || mname || lname like '%शासन%' or fname || mname || lname like '%महाराष्ट्र%' or fname || mname || lname like '%गव्हर्नमेंट%') and (f7k.ccode, f7k.khata_no) not in (select distinct ccode, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where khata_type IN (7, 8, 9, 10, 11) )and f7.tenure_code not in (3, 4))) where  ccode='" + Session["ccode"].ToString() + "' and area<>'0.0000' and  (district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no) not in (select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from  dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying) )  order by village_name ");
        DataTable dtarealessthan10gunthe = (DataTable)dsarealessthan10gunthe.Tables[0];
        if (dtarealessthan10gunthe.Rows.Count > 0)
        {
            gvarealessthan10gunthe.DataSource = dtarealessthan10gunthe;
            gvarealessthan10gunthe.DataBind();
            ViewState["dtarealessthan10gunthe"] = dtarealessthan10gunthe;
            btnSave.Visible = true;
            btnDeclaration.Visible = true;
        }
        else
        {
            BindGridViewSaveRecords();
            string popupScript = "<script language='javascript'>alert('कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे सर्व्हे/खाता  क्रमांक निवडण्यासाठी माहिती उपलब्ध नाही.');</script>";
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
       DataSet dsarealessthan10guntheSaveRecords = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=900000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,year_culti,area from dblink('dbname=" + db_name + "crop port=6432 host=" + ip + "  user=emutation_admin  password=nlrmpemut$234', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric)   order by village_name ");

        ////// on local
    //    DataSet dsarealessthan10guntheSaveRecords = objclscommfun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "set work_mem=90000;select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, " + pincase + ", khata_no, marked,year_culti,area from dblink('dbname=" + db_name + "crop port=5432 host=" + ip + "  user=postgres  password=postgres', 'select district_code, taluka_code, village_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8, khata_no, marked,year_culti,area from " + Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe where  ccode=''" + Session["ccode"].ToString() + "'' ' )as crpdata ( district_code character varying,taluka_code character varying,village_name character varying,ccode character varying,pin character varying,pin1 character varying,pin2 character varying,pin3 character varying,pin4 character varying,pin5 character varying,pin6 character varying,pin7 character varying,pin8 character varying,khata_no character varying,marked character varying,year_culti integer,area numeric)   order by village_name ");
         DataTable dtarealessthan10gunthe = (DataTable)dsarealessthan10guntheSaveRecords.Tables[0];
        if (dtarealessthan10gunthe.Rows.Count > 0)
        {
            Label1.Visible = true;
            grdViewMove10guntherecords.Visible = true;
            btnSaveRecordsExportinexcel.Visible = true;
            grdViewMove10guntherecords.DataSource = dsarealessthan10guntheSaveRecords;
            grdViewMove10guntherecords.DataBind();
            ViewState["dsarealessthan10guntheSaveRecords"] = dsarealessthan10guntheSaveRecords;
            DataSet dsExportexcel1 = new DataSet();
            dsExportexcel1 =(DataSet)ViewState["dsarealessthan10guntheSaveRecords"];
            ViewState["dsExportexcel1"] = dsExportexcel1;
       //     excelreportshow(dsarealessthan10guntheSaveRecords);

        }

    }
    protected void grdViewMove10guntherecords_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdViewMove10guntherecords.PageIndex = e.NewPageIndex;
        BindGridViewSaveRecords(); 
    }
    public string excelreportshow(DataSet ds)
    {
        DataSet dsExportexcel = new DataSet();

        if ((DataSet)ViewState["dsarealessthan10guntheSaveRecords"] != null)
        {
            dsExportexcel = (DataSet)ViewState["dsarealessthan10guntheSaveRecords"];
        }
        else
        {
            BindGridViewSaveRecords();
            dsExportexcel = (DataSet)ViewState["dsExportexcel1"];
        }
        DataTable dt = dsExportexcel.Tables[0].DefaultView.ToTable(false, "pins", "khata_no", "area", "year_culti");
        dt.Columns["pins"].ColumnName = "सर्व्हे क्रमांक";
        dt.Columns["khata_no"].ColumnName = "खाता क्रमांक";
        dt.Columns["area"].ColumnName = "क्षेत्र";
        dt.Columns["year_culti"].ColumnName = "वर्ष";

        StringBuilder sb = new StringBuilder();
        sb.Append("<div style='position:relative;'>");
        sb.Append("<h5 style='text-align:center; position:relative; padding-right:140px;'>कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे तलाठी यांच्या लॉगिन ने बंद केलेले सर्व्हे/खाता क्रमांक यादी &nbsp;&nbsp;&nbsp;&nbsp;" + "<span style='position:absolute; right:0; top:4px; font-size:14px;'>दिनांक: " + DateTime.Now.ToString("dd-MMM-yyyy") + "</span></h5>");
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
            string fileName = string.Format("गाव_{0}_कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे तलाठी यांनी बंद केलेले सर्व्हे_खाता क्रमांक यादी.xls", villageName);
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

     private void excelreportshow()
    {
        
        //DataSet dsExportexcel = new DataSet();
        //if ((DataSet)ViewState["dsarealessthan10guntheSaveRecords"]!=null)
        // {
        //     dsExportexcel = (DataSet)ViewState["dsarealessthan10guntheSaveRecords"];          
        // }
        // else
        // {
        //     BindGridViewSaveRecords();
        //     dsExportexcel = (DataSet)ViewState["dsExportexcel1"];          
        // }
        //DataTable dtExportexcelnew = dsExportexcel.Tables[0].DefaultView .ToTable(false, "pins", "khata_no", "area", "year_culti");
        //dtExportexcelnew.Columns["pins"].ColumnName = "सर्व्हे क्रमांक";
        //dtExportexcelnew.Columns["khata_no"].ColumnName = "खाता क्रमांक";
        //dtExportexcelnew.Columns["area"].ColumnName = "क्षेत्र";
        //dtExportexcelnew.Columns["year_culti"].ColumnName = "वर्ष";
        //DataSet dsExportexcelFinal = new DataSet();
        //dsExportexcelFinal.Tables.Add(dtExportexcelnew);
        //string villageName = Session["villagename"].ToString();
        //using (XLWorkbook wb = new XLWorkbook())
        //{
        //    wb.Worksheets.Add(dsExportexcelFinal.Tables[0], "Sheet1");

        //    using (MemoryStream ms = new MemoryStream())
        //    {
        //        wb.SaveAs(ms);
        //        byte[] bytes = ms.ToArray();

        //        Response.Clear();
        //        Response.Buffer = true;
        //        string fileName = string.Format("गाव_{0}_कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे सर्व्हे_खाता क्रमांक यादी.xlsx", villageName);
        //        string utf8FileName = Uri.EscapeDataString(fileName);
        //        Response.Clear();
        //        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //        Response.AddHeader("Content-Disposition", "attachment; filename=Export.xlsx; filename*=UTF-8''" + utf8FileName);
        //        Response.BinaryWrite(bytes);
        //        Response.Flush();
        //        Response.End();
        //    }
        //}  
      
    }
    protected void btnSaveRecordsExportinexcel_Click(object sender, EventArgs e)
    {
        DataSet dsarealessthan10guntheSaveRecords = (DataSet)ViewState["dsExportexcel1"];
        excelreportshow(dsarealessthan10guntheSaveRecords);
    }
    protected void btnDeclaration_Click(object sender, EventArgs e)
    {
        int maxyear;
        int monthcr = System.DateTime.Today.Month;
        if (monthcr > 0 && monthcr < 8)
        {
            maxyear = Convert.ToInt32(System.DateTime.Today.Year) - 1;
        }
        else
        {
            maxyear = Convert.ToInt32(System.DateTime.Today.Year);
        }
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
                             DataTable dtDeclaration = (DataTable)ViewState["dtSavearealessthan10gunthe"];
                             //foreach (DataRow dr in dtDeclaration.Rows)
                             //{
                               //  string colvalues = " '" + dr["ccode"].ToString() + "','" + dr["year_culti"].ToString() + "',now(),'"+Convert.ToString(Session["UserName"])+"' ";
                           //  objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe_declaration", "ccode,year_culti,timestatus,login_id", colvalues, ref dbCommand);

                                 string colvalues = " '" + Convert.ToString(Session["ccode"]) + "','"+ maxyear +"',now(),'" + Convert.ToString(Session["UserName"]) + "' ";
                                 objclscommfunedit.funInserSingleValue(Convert.ToString(Session["DataBaseName"]) + "crop", Convert.ToString(Session["SchemaName"]) + ".tbl_arealessthan10gunthe_declaration", "ccode,year_culti,timestatus,login_id", colvalues, ref dbCommand);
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
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('कमी क्षेत्राची जमीन ज्या मध्ये शेती नाही किंवा होण्याची शक्यता नाही असे सर्व्हे/खाता क्रमांक निवडून साठवा करू शकता..')", true);
        }
    }
}