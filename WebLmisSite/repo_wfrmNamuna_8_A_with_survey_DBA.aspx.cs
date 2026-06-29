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
//using CrystalDecisions.Shared;
using NIC.WebLMISLibrary;
//using CrystalDecisions.CrystalReports.Engine;
using System.Text;
using System.Net;
using System.Threading;
using System.IO;
using System.ComponentModel;
using System.Reflection;

public partial class repo_wfrmNamuna_8_A_with_survey_DBA : System.Web.UI.Page
{
    clsCommonFunctions objCommonFun;
    clsCommonFunction obj;
    clsForms objForms;
    clsReport objReport;
    rpt8a dsNotice = new rpt8a();
    DataTable tabel1 = new DataTable();
    DataTable dt = new DataTable();
    DataTable dtPin;
    // DataRow Drow;
    DataSet ds, ds2, ds1;
    string[] namearr = new string[3];
    //    ReportDocument report = new ReportDocument();
    decimal zp = 0, gp = 0;
    StringBuilder sb = new StringBuilder();
    string khata_no = "", sCond = "", ReportLocation;
    int z = 0, a = 0, i;
    string khata_no1 = "", name = "";
    decimal total = 0, asses = 0;
    DataRow drtemp, drtemp1;
    DataRow[] drArray;
    DataTable dtData = new DataTable();
    //string pins = "";
    //int a = 0;

    void Page_PreInit(object sender, EventArgs e)
    {

        if ((string)Session["user_type"] == "DBA")
        {  
          this.Page.MasterPageFile = "~/Copy of InnerMaster.master";
        }

        objCommonFun = new clsCommonFunctions((clsUser)Session["User"]);
        objForms = new clsForms((clsUser)Session["User"]);
        objReport = new clsReport((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void ddlVillage_SelectedIndexChanged(object sender, EventArgs e)
    {
        clscommonfunedit objclscommfunedit = new clscommonfunedit((clsUser)Session["User"]);
        string imaginary_mut_no_flag = objclscommfunedit.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + ddlVillage.SelectedValue + "'", "");

        if (Convert.ToBoolean(imaginary_mut_no_flag))
        {
            Session["imaginary_mutno"] = "100000";
        }
        else
        {
            Session["imaginary_mutno"] = "5000000";
        }
        Session["ccode"] = ddlVillage.SelectedValue;
        hf3.Value = ddlVillage.SelectedValue;
        Session["villagename"] = ddlVillage.SelectedItem.Text;
        GenerateReport();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);

                obj.funSetDropDownList(Convert.ToString(Session["DatabaseName"]), ref ddlVillage, Convert.ToString(Session["SchemaName"]) + ".m_village_census as v", "distinct v.ccode,v.village_name", "", "village_name");
                hf3.Value = Convert.ToString(Session["ccode"]);
                Cache[Page.Request.FilePath + "page_heading"] = "खातेदारांची माहिती (सर्व्हे सहित)";
                dtPin = (DataTable)Session["tblSurveypin1"];
                GenerateReport();
            }
            else
            {
                if (Convert.ToString(Session["pageid"]) != Convert.ToString(ViewState[Convert.ToString(Session["pageid"])]))
                {
                    try
                    {
                        Session["ccode"] = "";
                        if (Convert.ToString(Session["user_type"]) == "T")
                        {
                            Response.Redirect("utility_pgVillageSelection.aspx", true);
                        }
                        else
                        {
                            Response.Redirect("dashboard_pgEntryverify.aspx", true);
                        }
                    }
                    catch (Exception ex) { }
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                  error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>"; 
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
     
    }
   void GenerateReport()
    {
        try
        {
            clsCommonFunction obj = new clsCommonFunction((clsUser)Session["User"]);
            obj.funform8aProcessing(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, "");

            dsNotice.Tables["table8A"].Clear();
            dsNotice.Tables["table8a_names"].Clear();
            dsNotice.Tables["table_sum"].Clear();

            dtPin = (DataTable)Session["tblSurveypin1"];

            //ds = objReport.spreport8AKhata(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, "");

            //true for agriculture

            if (rdbLandType.SelectedIndex == 0)
            {
                ds = objReport.spreport8AKhata_agri_na_pk(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, "true");
            }
            else
            {
                ds = objReport.spreport8AKhata_agri_na_pk(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, "false");
            }

            if (!IsPostBack)
            {
                if (ds.Tables[0].Rows.Count > 5000)
                {
                    string popupScript = "<script language='javascript'>alert('सदर गावामध्ये खातेदारांची संख्या फार मोठी आहे, त्यामुळे सादर गावाची on - screen खातेदारांची माहिती दिसणार नाही. अशावेळेस आपणास direct excel file download / open चा alert येईल याची कृपया नोंद घ्यावी. कृपया, जमिनीचा प्रकार निवडा. ');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    pnl2.Visible = true;
                    Label3.Text = "सदर गावामध्ये खातेदारांची संख्या फार मोठी आहे, त्यामुळे सादर गावाची on - screen खातेदारांची माहिती दिसणार नाही. अशावेळेस आपणास direct excel file download / open चा alert येईल याची कृपया नोंद घ्यावी.";
                    rdbLandType.ClearSelection();
                    return;
                }

            }


            //DataSet ds1 = objForms.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census ", "zp_rate,vp_rate", "ccode='" + hf3.Value + "'", "");
            ds1 = objForms.spReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value);
            //if (ds1 != null)
            //{
            //    if (ds1.Tables[0].Rows.Count > 0)
            //    {
            //        if (ds1.Tables[0].Rows[0]["zp_rate"].ToString() != null && ds1.Tables[0].Rows[0]["vp_rate"].ToString() != null)
            //        {
            zp = 0;
            gp = 0;
            //        }

            //    }
            //}

            // string khata_no2 = "";
            DataRow drtemp2 = dsNotice.Tables["table_sum"].NewRow();

            if (ds != null)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    drtemp = dsNotice.Tables["table8a"].NewRow();
                    drtemp["district"] = Session["DistrictName"].ToString();
                    drtemp["taluka"] = Session["talukaname"].ToString();
                    drtemp["village"] = Convert.ToString(Convert.ToString(Session["villagename"]));
                    drtemp["blankReport"] = "निरंक गाव नमुना";
                    drtemp["year"] = Convert.ToString(Session["Year"]);
                    dsNotice.Tables["table8A"].Rows.Add(drtemp);
                }
            }
            if (ds != null)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        total = 0;
                        asses = 0;
                        DataRow drtemp = dsNotice.Tables["table8a"].NewRow();

                        //drtemp["numeric_pin"] = dr["numeric_pin"];
                        //drtemp["pin"] = dr["pin"];
                        //drtemp["pin1"] = dr["pin1"];
                        //drtemp["pin2"] = dr["pin2"];
                        //drtemp["pin3"] = dr["pin3"];
                        //drtemp["pin4"] = dr["pin4"];
                        //drtemp["pin5"] = dr["pin5"];
                        //drtemp["pin6"] = dr["pin6"];
                        //drtemp["pin7"] = dr["pin7"];
                        //drtemp["pin8"] = dr["pin8"];


                        drtemp["total_area_h"] = dr["area_8a"];
                        drtemp["potkharaba"] = dr["potkharaba"];
                        drtemp["total_judi"] = dr["assessment_8a"];
                        asses = Convert.ToDecimal(dr["assessment_8a"]);

                        drtemp["nuksan"] = 0;

                        drtemp["zp_cess"] = 0;
                        drtemp["vp_cess"] = 0;

                        drtemp["zp_cess"] = Convert.ToString(asses * zp);
                        total = asses * zp;
                        drtemp["vp_cess"] = Convert.ToString(asses * gp);
                        total = asses + total + (asses * gp);
                        drtemp["total"] = Convert.ToString(total);
                        //khata_no2 = dr["khata_no"];         
                        drtemp["khata_no"] = dr["khata_no"];
                        drtemp["type"] = dr["khata_description"];
                        // drtemp["fname"] = dr["fname"];
                        //drtemp["mname"] = dr["mname"];
                        //drtemp["lname"] = dr["lname"];
                        drtemp["district"] = Session["DistrictName"].ToString();
                        drtemp["year"] = Convert.ToString(Session["Year"]);
                        drtemp["taluka"] = Session["talukaname"].ToString();
                        drtemp["village"] = Convert.ToString(Convert.ToString(Session["villagename"]));
                        dsNotice.Tables["table8a"].Rows.Add(drtemp);
                    }
                }
            }
            ds.Clear();
            //ds = objReport.spreport8Anames(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, "");
            ds = objReport.spreport8A_names(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value);
            khata_no1 = "";
            name = "";
            khata_no = "";

            ds2 = objForms.spReturn_8a_khata_no(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, "");

            //for (int j = 1; j <= max_khata_no; j++)
            //{
            //    if (khata_no == j.ToString())
            //    {
            //        j++;
            //        khata_no = j.ToString();
            //    }
            //    else

            //        khata_no = j.ToString();
            //    }
            //    string sCond1 = string.Format("khata_no = '" + khata_no + "'");

            //    DataRow[] drArray1 = ds.Tables[0].Select(sCond1);


            //    DataTable dtData1 = new DataTable();

            //    dtData1 = ds.Tables[0].Clone();
            //    khata_no = "";


            if (ds2 != null)
            {
                if (ds2.Tables[0].Rows.Count > 0)
                {

                    foreach (DataRow dr1 in ds2.Tables[0].Rows)
                    {
                        // foreach (DataRow dr1 in ds.Tables[0]. Select("khata_no > -1"))
                        // {
                        if (khata_no != Convert.ToString(dr1["khata_no"]))
                        {
                            drtemp1 = dsNotice.Tables["table8a_names"].NewRow();

                            //drtemp1["numeric_pin"] = dr1["numeric_pin"];
                            //drtemp1["pin"] = dr1["pin"];
                            //drtemp1["pin1"] = dr1["pin1"];
                            //drtemp1["pin2"] = dr1["pin2"];
                            //drtemp1["pin3"] = dr1["pin3"];
                            //drtemp1["pin4"] = dr1["pin4"];
                            //drtemp1["pin5"] = dr1["pin5"];
                            //drtemp1["pin6"] = dr1["pin6"];
                            //drtemp1["pin7"] = dr1["pin7"];
                            //drtemp1["pin8"] = dr1["pin8"];              

                            khata_no = Convert.ToString(dr1["khata_no"]);
                            drtemp1["khata_no"] = dr1["khata_no"];

                            //if (khata_no1 != khata_no)
                            //{
                            //   name = "";
                            //}
                            name = "";
                            khata_no1 = khata_no;
                            //'blahdt.Select("Item_No='" & intNo & "'")
                            //  ds.Tables[0].Select("khata_no='" + khata_no1 + "'");
                            // ds.RowFilter = "khata_no = 'khata_no1'";
                            sCond = string.Format("khata_no = '" + khata_no1 + "'");

                            if (ds != null)
                            {
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    drArray = ds.Tables[0].Select(sCond);


                                    dtData = ds.Tables[0].Clone();
                                }
                            }

                            foreach (DataRow dr in drArray)
                            {

                                dtData.ImportRow(dr);

                            }
                            a = dtData.Rows.Count;
                            for (i = 0; i < a; i++)
                            {
                                if (khata_no1 == dtData.Rows[i]["khata_no"].ToString())
                                {
                                    sb = sb.Append(name);
                                    sb = sb.Append(dtData.Rows[i]["fname"].ToString());
                                    sb = sb.Append(" ");
                                    sb = sb.Append(dtData.Rows[i]["mname"].ToString());
                                    sb = sb.Append(" ");
                                    sb = sb.Append(dtData.Rows[i]["lname"].ToString());
                                    if (dtData.Rows[i]["topan_name"].ToString() != "")
                                    {
                                        sb = sb.Append(" ");
                                        sb = sb.Append(dtData.Rows[i]["topan_name"].ToString());
                                    }
                                    drtemp1["name"] = sb.ToString();
                                    z = sb.Length;
                                    sb.Remove(0, z);
                                    sb = sb.Append(Convert.ToString(drtemp1["name"]));
                                    sb = sb.Append(", ");
                                    name = sb.ToString();
                                    z = sb.Length;
                                    sb.Remove(0, z);
                                }

                            }
                            drtemp1["name"] = Convert.ToString(drtemp1["name"]) + ".";
                            //drtemp1["fname"] = dr1["fname"];
                            //drtemp1["mname"] = dr1["mname"];
                            //drtemp1["lname"] = dr1["lname"];

                            dsNotice.Tables["table8a_names"].Rows.Add(drtemp1);
                        }
                    }

                }
            }

            pnl2.Visible = true;
            btnPrint.Visible = true;
            //btnBack.Visible = true;

            DataSet dsKhata_types = objForms.funReturnDataSetTahsil(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".holder_detail as a join  " + Convert.ToString(Session["SchemaName"]) + ".m_khata_type as b on a.khata_type=b.khata_type",
                                                                                 " distinct a.khata_type, b.khata_description, count(a.*), count(distinct a.khata_no) as khata_count ", "a.ccode='" + hf3.Value + "' group by a.khata_type,b.khata_description", "a.khata_type");
            dsNotice.Tables.Add("khata_types");
            dsNotice.AcceptChanges();
            if (dsKhata_types != null && dsKhata_types.Tables[0].Rows.Count > 0)
            {

                dsNotice.Tables["khata_types"].Merge(dsKhata_types.Tables[0]);
                dsNotice.AcceptChanges();

            }


            ViewState["dataSet"] = dsNotice;
            //ReportLocation = "Reports/crpNmuna-8-A.rpt";
            //report.Load(Server.MapPath(ReportLocation));

            //report.SetDataSource(dsNotice);
            Label3.Text = createHtml8A(dsNotice);
            // this.CrystalReportViewer1.ReportSource = report;                           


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
    protected void btnShow_Click(object sender, EventArgs e)
    {
        try
        {
       
        dsNotice.Tables["table8A"].Clear();
        dsNotice.Tables["table8a_names"].Clear();
        dsNotice.Tables["table_sum"].Clear();
  
            
                dtPin = (DataTable)Session["tblSurveypin1"];
                if (ddlKhata_no.SelectedIndex != 0)
                {
                    ds = objReport.spreport8AKhata(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, hfKhata_no.Value);
                    //ds = objReport.spreport8AKhata(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, hfKhata_no.Value);

                }
                else
                {
                    ds = objReport.spreport8AKhata(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, "");
                    //ds = objReport.funreport8A(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value);
                }

                //DataSet ds1 = objForms.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census ", "zp_rate,vp_rate", "ccode='" + hf3.Value + "'", "");
                ds1 = objForms.spReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value);
                if (ds1 != null)
                {
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        if (ds1.Tables[0].Rows[0]["zp_rate"].ToString() != null && ds1.Tables[0].Rows[0]["vp_rate"].ToString() != null)
                        {
                            zp = Convert.ToDecimal(ds1.Tables[0].Rows[0]["zp_rate"].ToString());
                            gp = Convert.ToDecimal(ds1.Tables[0].Rows[0]["vp_rate"].ToString());
                        }

                    }
                }

                // string khata_no2 = "";
                DataRow drtemp2 = dsNotice.Tables["table_sum"].NewRow();

                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        drtemp = dsNotice.Tables["table8a"].NewRow();
                        drtemp["district"] = Session["DistrictName"].ToString();
                        drtemp["taluka"] = Session["talukaname"].ToString();
                        drtemp["village"] = Convert.ToString(Session["VillageName"]);
                        drtemp["blankReport"] = "निरंक गाव नमुना";
                        drtemp["year"] = Convert.ToString(Session["Year"]);
                        dsNotice.Tables["table8A"].Rows.Add(drtemp);
                    }
                }
                 if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            total = 0;
                            asses = 0;
                            DataRow drtemp = dsNotice.Tables["table8a"].NewRow();

                            //drtemp["numeric_pin"] = dr["numeric_pin"];
                            //drtemp["pin"] = dr["pin"];
                            //drtemp["pin1"] = dr["pin1"];
                            //drtemp["pin2"] = dr["pin2"];
                            //drtemp["pin3"] = dr["pin3"];
                            //drtemp["pin4"] = dr["pin4"];
                            //drtemp["pin5"] = dr["pin5"];
                            //drtemp["pin6"] = dr["pin6"];
                            //drtemp["pin7"] = dr["pin7"];
                            //drtemp["pin8"] = dr["pin8"];

                            drtemp["total_area_h"] = dr["area_8a"];
                            drtemp["total_judi"] = dr["assessment_8a"];
                            asses = Convert.ToDecimal(dr["assessment_8a"]);

                            drtemp["nuksan"] = dr["nuksan"];

                            drtemp["zp_cess"] = dr["zp_cess"];
                            drtemp["vp_cess"] = dr["vp_cess"];

                            drtemp["zp_cess"] = Convert.ToString(asses * zp);
                            total = asses * zp;
                            drtemp["vp_cess"] = Convert.ToString(asses * gp);
                            total = asses + total + (asses * gp);
                            drtemp["total"] = Convert.ToString(total);
                            //khata_no2 = dr["khata_no"];         
                            drtemp["khata_no"] = dr["khata_no"];
                            drtemp["type"] = dr["khata_description"];
                            // drtemp["fname"] = dr["fname"];
                            //drtemp["mname"] = dr["mname"];
                            //drtemp["lname"] = dr["lname"];
                            drtemp["district"] = Session["DistrictName"].ToString();
                            drtemp["year"] = Convert.ToString(Session["Year"]);
                            drtemp["taluka"] = Session["talukaname"].ToString();
                            drtemp["village"] = Convert.ToString(Session["VillageName"]);
                            dsNotice.Tables["table8a"].Rows.Add(drtemp);
                        }
                    }
                 }
                    ds.Clear();
                    //ds = objReport.spreport8Anames(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, "");
                    ds = objReport.spreport8A_names(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value);
                    khata_no1 = "";
                    name = "";
                    khata_no = "";

                    ds2 = objForms.spReturn_8a_khata_no(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), hf3.Value, "");

                    //for (int j = 1; j <= max_khata_no; j++)
                    //{
                    //    if (khata_no == j.ToString())
                    //    {
                    //        j++;
                    //        khata_no = j.ToString();
                    //    }
                    //    else

                    //        khata_no = j.ToString();
                    //    }
                    //    string sCond1 = string.Format("khata_no = '" + khata_no + "'");

                    //    DataRow[] drArray1 = ds.Tables[0].Select(sCond1);


                    //    DataTable dtData1 = new DataTable();

                    //    dtData1 = ds.Tables[0].Clone();
                    //    khata_no = "";


             if (ds2 != null)
                {
                    if (ds2.Tables[0].Rows.Count > 0)
                    {

                        foreach (DataRow dr1 in ds2.Tables[0].Rows)
                        {
                            // foreach (DataRow dr1 in ds.Tables[0]. Select("khata_no > -1"))
                            // {
                            if (khata_no != Convert.ToString(dr1["khata_no"]))
                            {
                                drtemp1 = dsNotice.Tables["table8a_names"].NewRow();

                                //drtemp1["numeric_pin"] = dr1["numeric_pin"];
                                //drtemp1["pin"] = dr1["pin"];
                                //drtemp1["pin1"] = dr1["pin1"];
                                //drtemp1["pin2"] = dr1["pin2"];
                                //drtemp1["pin3"] = dr1["pin3"];
                                //drtemp1["pin4"] = dr1["pin4"];
                                //drtemp1["pin5"] = dr1["pin5"];
                                //drtemp1["pin6"] = dr1["pin6"];
                                //drtemp1["pin7"] = dr1["pin7"];
                                //drtemp1["pin8"] = dr1["pin8"];              

                                khata_no = Convert.ToString(dr1["khata_no"]);
                                drtemp1["khata_no"] = dr1["khata_no"];

                                //if (khata_no1 != khata_no)
                                //{
                                //   name = "";
                                //}
                                name = "";
                                khata_no1 = khata_no;
                                //'blahdt.Select("Item_No='" & intNo & "'")
                                //  ds.Tables[0].Select("khata_no='" + khata_no1 + "'");
                                // ds.RowFilter = "khata_no = 'khata_no1'";
                                sCond = string.Format("khata_no = '" + khata_no1 + "'");

                                         if (ds != null)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                drArray = ds.Tables[0].Select(sCond);


                                dtData = ds.Tables[0].Clone();
                            }
                                         }

                                foreach (DataRow dr in drArray)
                                {

                                    dtData.ImportRow(dr);

                                }
                                a = dtData.Rows.Count;
                                for (i = 0; i < a; i++)
                                {
                                    if (khata_no1 == dtData.Rows[i]["khata_no"].ToString())
                                    {
                                        sb = sb.Append(name);
                                        sb = sb.Append(dtData.Rows[i]["fname"].ToString());
                                        sb = sb.Append(" ");
                                        sb = sb.Append(dtData.Rows[i]["mname"].ToString());
                                        sb = sb.Append(" ");
                                        sb = sb.Append(dtData.Rows[i]["lname"].ToString());
                                        sb = sb.Append(" ");
                                        sb = sb.Append(dtData.Rows[i]["topan_name"].ToString());
                                        drtemp1["name"] = sb.ToString();
                                        z = sb.Length;
                                        sb.Remove(0, z);
                                        sb = sb.Append(Convert.ToString(drtemp1["name"]));
                                        sb = sb.Append(", ");
                                        name = sb.ToString();
                                        z = sb.Length;
                                        sb.Remove(0, z);
                                    }

                                }
                                drtemp1["name"] = Convert.ToString(drtemp1["name"]) + ".";
                                //drtemp1["fname"] = dr1["fname"];
                                //drtemp1["mname"] = dr1["mname"];
                                //drtemp1["lname"] = dr1["lname"];

                                dsNotice.Tables["table8a_names"].Rows.Add(drtemp1);
                            }
                        }
                    
             }
                }

                pnl2.Visible = true;
                btnPrint.Visible = true;
               // btnBack.Visible = true;

               ViewState["dataSet"] = dsNotice;
                //ReportLocation = "Reports/crpNmuna-8-A.rpt";
                //report.Load(Server.MapPath(ReportLocation));

                //report.SetDataSource(dsNotice);
               Label3.Text = createHtml8A(dsNotice);
                // this.CrystalReportViewer1.ReportSource = report;                           

           
        }
        catch(Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                  error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                  error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>"; 
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
        //try
        //{

            

        //    report.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "ExportedReport");
        //}
        //catch (Exception)
        //{
        //}

       

    }

   
   
    protected void ddlName_SelectedIndexChanged1(object sender, EventArgs e)
    {
        try
        {
            dsNotice.Clear();
            if (ddlName.Text == "--निवडा--")
            {

            }
            else
            {

                namearr = ddlName.Text.Split(' ');
                hfFname.Value = namearr[0];
                hfMname.Value = namearr[1];
                hfLname.Value = namearr[2];
                //objForms.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddlKhata_no, Convert.ToString(Session["SchemaName"]) + ".form7_khata", " distinct cast(khata_no as integer), cast(khata_no as integer) ", "ccode='" + hf3.Value + "' and fname='" + hfFname.Value + "' and mname='" + hfMname.Value + "' and lname='" + hfLname.Value + "'", " cast(khata_no as integer) ");
                objForms.spreport8AKhata(Convert.ToString(Session["DataBaseName"]), ref ddlKhata_no, Convert.ToString(Session["SchemaName"]), hf3.Value, hfFname.Value, hfMname.Value, hfLname.Value);
                btnShow.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('Message : " + ex.Message.Replace("'", " ") + " ');</script>"; ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }

    }
    protected void HiddenField1_ValueChanged(object sender, EventArgs e)
    {

    }
  protected void ddlKhata_no_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            dsNotice.Clear();
            if (ddlName.Text == "--निवडा--")
            {


            }
            else
            {
                hfKhata_no.Value = ddlKhata_no.Text;
                btnShow.Enabled = true;
            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();  string error="";
            if (Session["UserName"] != null)
                 error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                 error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('Message : " + ex.Message.Replace("'", " ") + " ');</script>"; ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
   
    protected void Button1_Click(object sender, EventArgs e)
    {

        string path = @"E:\jdr.pdf";
        WebClient client = new WebClient();
        Byte[] buffer =  client.DownloadData(path);

        if (buffer != null)
        {
            Response.ContentType = "application/pdf"; 
            Response.AddHeader("content-length",buffer.Length.ToString());
    
           Response.BinaryWrite(buffer);
          
         
        }

   
    }

    public string createHtml8A(DataSet ds)
    {
        try
        {
            string year;          
            year = Convert.ToString(Session["Year"]);
             StringBuilder sb = new StringBuilder();
            // ds.Tables.Add(ds.Tables[0].SetColumnsOrder("total_area_h"));

             DataSet dsKhata_surveys=new DataSet();
             if (rdbLandType.SelectedIndex == 0)
             {
                 dsKhata_surveys = objForms.funReturnDataSetTahsil(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata ", " distinct khata_no,string_agg(distinct rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END) ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END) ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN  pin5='' THEN '' END)  ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)    ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/'),', ')  ", "ccode='" + hf3.Value + "' and marked<>'Y' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_area where ccode='" + hf3.Value + "' and na_area_h=0) group by khata_no", "");
             }
             else
             {
                 dsKhata_surveys = objForms.funReturnDataSetTahsil(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata ", " distinct khata_no,string_agg(distinct rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END) ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END) ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN  pin5='' THEN '' END)  ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)    ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/'),', ')  ", "ccode='" + hf3.Value + "' and marked<>'Y' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + Convert.ToString(Session["SchemaName"]) + ".form7_area where ccode='" + hf3.Value + "' and na_area_h<>0) group by khata_no", "");
          
             }


   
 sb.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
        sb.Append("<head>");
        sb.Append("<title></title>");

        sb.Append("<span class='blinking'>खातेदारांची माहिती बाबत महत्वाची सूचना :</span><br /><span style='Background-color:yellow'>खातेदाराची माहिती व गाव नमुना ८-अ या दोन्ही अहवालांची माहिती अचूक येण्यासाठी ODC मधील पुढील अहवाल हे निरंक असणे आवश्यक आहे, याची कृपया नोंद घ्यावी.</span><br />   अहवाल १ : गाव नमुना ७ वरील एकुण क्षेत्र व ७/१२ वरील खात्यांच्या एकुण क्षेत्रांचा फ़रक.<br /> " +
"अहवाल ५ : ७/१२ व खाता रजिस्टर मधील खात्यावरील नावांचा फ़रक<br /> "+
"अहवाल ७ : खाता रजिस्टर मध्ये चुकीचे निवडलेले खाता प्रकार.<br /> "+
"अहवाल ८ : फ़ेरफ़ार क्र. नसलेल्या कब्जेदारांची नावे. <br /> "+
"अहवाल १३ : भूधारणा पद्धती साठी प्रकार निवडलेला नाही.<br />"+ 
"अहवाल १५. निरंक अथवा - अथवा 0 अथवा TKN असलेले खाते. <br />"+ 
"अहवाल २१. ७/१२ वरील एकूण क्षेत्र व क्षेत्राचे एकक यामध्ये तफावत असलेले सर्व्हे क्र. <br />"+ 
"अहवाल २२. शून्य क्षेत्र असलेले ७/१२ वरील चालू खाता क्रमांक.<br /> "+
"अहवाल २८. समान नावांची एकापेक्षा जास्त खाती असलेल्या सर्वे क्रमांक.<br />"+
"ODC अतिरिक्त अहवाल - खातेदारांच्या नावामध्ये स्पेस असल्याने तयार झालेले डूप्लीकेट.<br />" +
"ODC अतिरिक्त अहवाल - अतिरिक्त अहवाल - 5 <br />  ");
            // "तसेच खातेदारांची माहिती हा  अहवाल काढण्यापूर्वी फेरफार मंजुरीने नावे कंस झालेल्या खात्यांची  खाता विभागणी पूर्ण करावी. ( नवीन सुविधा \"फेरफारामुळे होणारे खाते विभाजन\" या मेनू option दिली आहे )");
            // sb.Append("<div > महत्वाच्या सूचना:</div>");
        sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
         
       

        sb.Append("<tr>");
        sb.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle;'><strong>");

        sb.Append("<strong><span style='font-family: Sakal Marathi'>  गाव:</span></strong>");
        sb.Append(Convert.ToString(Session["villagename"]));
        sb.Append("</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle;'><strong>");

        if (rdbLandType.SelectedIndex == 0)
        {
            sb.Append("खातेदारांची माहिती (कृषिक)");
        }
        else
        {
            sb.Append("खातेदारांची माहिती (अकृषिक)");
        }
        sb.Append("</td>");
        sb.Append("</tr>");

        sb.Append("</table>");




        //sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
        //sb.Append("<tr>");      

        //sb.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //sb.Append("खाते प्रकार");
        //sb.Append("</td>");

        //sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //sb.Append("खातेदारांची एकूण संख्या");
        //sb.Append("</td>");

        //sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //sb.Append("एकूण खाते");
        //sb.Append("</td>");

        //sb.Append("<td  style='width: 75%;'>");
        //sb.Append("");
        //sb.Append("</td>");


     
        //sb.Append("</tr>"); ;

        //foreach (DataRow drow in ds.Tables["khata_types"].Rows)
        //{
        //    sb.Append("<tr>");

        //    sb.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //    sb.Append(drow["khata_description"]);
        //    sb.Append("</td>");

        //    sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //    sb.Append(drow["count"]);
        //    sb.Append("</td>");
        //    sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
        //    sb.Append(drow["khata_count"]);
        //    sb.Append("</td>");

        //    sb.Append("<td  style='width: 75%;'>");
        //    sb.Append("");
        //    sb.Append("</td>");



        //    sb.Append("</tr>"); 
        //}

       

        //sb.Append("</table>");
        //sb.Append("</br>");
        





        
        sb.Append("</head>");

        sb.Append("<body>");


        sb.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");


        sb.Append("<thead >");

         sb.Append("<tr>");
         sb.Append("<td style='width: 10%; font-family: Sakal Marathi; text-align: center;vertical-align:top; border-right: #000000 thin solid;'><strong>");
         sb.Append("खाते क्रमांक</strong>");

         sb.Append("</td>");

         sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
         sb.Append("खाते प्रकार");
         sb.Append("</td>");

         sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
         if (rdbLandType.SelectedIndex == 0)
         {
             sb.Append("कृषिक क्षेत्र (हे.आर.चौ.मी.)");
         }
         else
         {
             sb.Append("अकृषिक क्षेत्र (आर.चौ.मी.)");
         }
        
         sb.Append("</td>");

         sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
         if (rdbLandType.SelectedIndex == 0)
         {
             sb.Append("पोटखराब क्षेत्र (हे.आर.चौ.मी.)");
         }
         else
         {
             sb.Append("पोटखराब क्षेत्र (आर.चौ.मी.)");
         }

         sb.Append("</td>");


         sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
         if (rdbLandType.SelectedIndex == 0)
         {
             sb.Append("एकूण क्षेत्र (हे.आर.चौ.मी.)");
         }
         else
         {
             sb.Append("एकूण क्षेत्र (आर.चौ.मी.)");
         }

         sb.Append("</td>");


         sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
         sb.Append("आकारणी");
         sb.Append("</td>");


         sb.Append("<td  style='width: 25%;font-family: Sakal Marathi;text-align:center;vertical-align:top;'>");

         sb.Append("खातेदाराचे नाव");
         sb.Append(" <br/>");
         sb.Append("</td>");

         sb.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;'>");

         sb.Append("सर्व्हे क्रमांक");
         sb.Append(" <br/>");
         sb.Append("</td>");
         sb.Append("</tr>");

 sb.Append("</thead>");

 sb.Append("<tbody>");

 DataView dataview = ds.Tables[0].DefaultView;
 dataview.Sort = "total_area_h";
 DataTable dt = dataview.ToTable();

 foreach (DataRow dr in dt.DefaultView.ToTable(true , "khata_no").Rows)
                   {
                       int i = 0;
                       decimal zp=0, gp=0, total=0, judi=0, nuksan=0, area=0, assessment=0,potkharaba=0;
                       try
                       {


                           if (Convert.ToString(dr["khata_no"]) != "")
                           {

                               foreach (DataRow dr1 in ds.Tables["table8a"].Select("khata_no=" + Convert.ToInt32(Convert.ToString(dr["khata_no"]))))
                               {

                                   i++;

                                   zp = Convert.ToDecimal(dr1["zp_cess"]);
                                   gp = Convert.ToDecimal(dr1["vp_cess"]);
                                   if (ds.Tables["table8a"].Select("khata_no=" + Convert.ToInt32(Convert.ToString(dr["khata_no"])) + " and total<>0").Length == 0)
                                   {
                                       total = 0;
                                   }
                                   else
                                   {
                                       total = Convert.ToDecimal(ds.Tables["table8a"].Select("khata_no=" + Convert.ToInt32(Convert.ToString(dr["khata_no"])) + " and total<>0")[0]["total"]);
                                   }
                                   if (ds.Tables["table8a"].Select("khata_no=" + Convert.ToInt32(Convert.ToString(dr["khata_no"])) + " and total_judi<>0").Length == 0)
                                   {
                                       judi = 0;
                                   }
                                   else
                                   {
                                       judi = Convert.ToDecimal(ds.Tables["table8a"].Select("khata_no=" + Convert.ToInt32(Convert.ToString(dr["khata_no"])) + " and total_judi<>0")[0]["total_judi"]);// Convert.ToDecimal(dr1["total_judi"]);
                               
                                   }
                                       nuksan = Convert.ToDecimal(dr1["nuksan"]);
                                   area = 0;
                                   assessment = 0;




                                   if (i == 1 && Convert.ToString(dr1["khata_no"]) != "0")
                                   {
                                       foreach (DataRow dr2 in ds.Tables["table8a"].Select("khata_no=" + Convert.ToInt32(Convert.ToString(dr["khata_no"]))))
                                       {
                                           area += Convert.ToDecimal(dr2["total_area_h"]);
                                           assessment += Convert.ToDecimal(dr2["total_judi"]);
                                           potkharaba += Convert.ToDecimal(dr2["potkharaba"]);
                                       }

                                       sb.Append("<tr>");
                                       sb.Append("<td style='width: 10%;font-family: Sakal Marathi; text-align: center;vertical-align:top;border-right: #000000 thin solid;'>");

                                       sb.Append(dr1["khata_no"]);
                                       sb.Append("</td>");

                                       sb.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                                       sb.Append(dr1["type"]);
                                       sb.Append("</td>");

                                       sb.Append("<td style='width: 10%;font-family: Times New Roman; text-align: center;vertical-align:top;border-right: #000000 thin solid;'>");

                                       sb.Append(area);
                                       //if (area == 0)
                                       //{
                                       //    sb.Append(Convert.ToDecimal(dr1["total_area_h"]));
                                       //}
                                       //else
                                       //{
                                       //    string total_area = "0";

                                       //    if (Convert.ToString(area).Split('.')[1].Length == 1)
                                       //    {
                                       //        total_area = Convert.ToString(area).Insert(Convert.ToString(area).Length, "000");
                                       //        sb.Append(total_area.Insert(total_area.Length - 2, "."));
                                       //    }
                                       //    else if (Convert.ToString(area).Split('.')[1].Length == 2)
                                       //    {
                                       //        total_area = Convert.ToString(area).Insert(Convert.ToString(area).Length, "00");
                                       //        sb.Append(total_area.Insert(total_area.Length - 2, "."));
                                       //    }
                                       //    else if (Convert.ToString(area).Split('.')[1].Length == 3)
                                       //    {
                                       //        total_area = Convert.ToString(area).Insert(Convert.ToString(area).Length, "0");
                                       //        sb.Append(total_area.Insert(total_area.Length - 2, "."));
                                       //    }
                                       //    else
                                       //    {
                                       //        sb.Append(Convert.ToString(area).Insert(Convert.ToString(area).Length - 2, "."));
                                       //    }


                                       //}
                                       sb.Append("</td>");

                                       sb.Append("<td style='width: 10%;font-family: Times New Roman; text-align: center;vertical-align:top;border-right: #000000 thin solid;'>");
                                       sb.Append(potkharaba);
                                       sb.Append("</td>");

                                       sb.Append("<td style='width: 10%;font-family: Times New Roman; text-align: center;vertical-align:top;border-right: #000000 thin solid;'>");
                                       sb.Append(potkharaba + area);
                                       sb.Append("</td>");

                                       sb.Append("<td style='width: 10%;font-family: Times New Roman; text-align: center;vertical-align:top;border-right: #000000 thin solid;'>");

                                       if (assessment == 0)
                                       {
                                           sb.Append(Convert.ToDecimal(dr1["total_judi"]));
                                       }
                                       else
                                       {
                                           sb.Append(assessment);
                                       }

                                       sb.Append("</td>");

                                       sb.Append("<td  style='width: 25%;font-family: Sakal Marathi;text-align:left;vertical-align:top;'>");

                                       sb.Append(ds.Tables["table8a_names"].Select("khata_no=" + Convert.ToInt32(Convert.ToString(dr["khata_no"])))[0]["name"].ToString());

                                       sb.Append("</td>");

                                       sb.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:left;vertical-align:top;'>");

                                       sb.Append(dsKhata_surveys.Tables[0].Select("khata_no='" + Convert.ToInt32(Convert.ToString(dr["khata_no"]))+"'")[0]["string_agg"].ToString()+".");

                                       sb.Append("</td>");
                                       sb.Append("</tr>");



                                   }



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

                   sb.Append("</tbody>");

                              
                 
                  
              
         

           #region [--footer--]
           sb.Append("<tfoot>");

           sb.Append("<tr><td width=100% colspan='11'><hr  size=1 noshade /></td></tr>");

           sb.Append("</tfoot>");

           #endregion [--footer--]


          


       sb.Append("</table>");

        sb.Append("</body>");
        sb.Append("</html>");


             
     //  pnl1.Visible = false;
       //pnl2.Visible = true;

       //btnBack.Visible = true;
       //btnPrint.Visible = true;
        sb.Append("");


      if(ds.Tables[0].Rows.Count>5000)
      {
          
          Response.Clear();
          Response.Buffer = true;
          Response.AddHeader("content-disposition", "attachment;filename=Report8A_with_survey.xls");
          Response.Charset = "";
          Response.ContentType = "application/vnd.ms-excel";
          Response.Output.Write(Convert.ToString(sb));
          Response.Flush();
          Response.End();
          
          return "";
      }
      else
      {
          return Convert.ToString(sb);
      }

        
        }
        catch (Exception ex)
        {
            return null;
        }


       
}

  

    protected void btnPrint_Click(object sender, ImageClickEventArgs e)
    {
        ReportLocation = "Reports/crpNmuna-8-A.rpt";
       // report.Load(Server.MapPath(ReportLocation));
       // report.SetDataSource((DataSet)ViewState["dataSet"]);
        try
        {
            //if (!Directory.Exists(@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"])))
            //{
            //    Directory.CreateDirectory((@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"])));
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, (@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"]) + "\\" + "गाव नमुना ८-अ -" + hf3.Value + "-" + Session["year"].ToString() + ".pdf"));
            //    System.Diagnostics.Process.Start(@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"]) + "\\" + "गाव नमुना ८-अ -" + hf3.Value + "-" + Session["year"].ToString() + ".pdf");
            //    System.Diagnostics.Process.Start(@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"]) + "\\" + "गाव नमुना ८-अ -" + hf3.Value + "-" + Session["year"].ToString() + ".pdf");
            //    System.Diagnostics.Process.Start(@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"]) + "\\" + "गाव नमुना ८-अ -" + hf3.Value + "-" + Session["year"].ToString() + ".pdf");
            //}
            //else
            //{
            //    report.ExportToDisk(ExportFormatType.PortableDocFormat, (@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"]) + "\\" + "गाव नमुना ८-अ -" + hf3.Value + "-" + Session["year"].ToString() + ".pdf"));
            //    System.Diagnostics.Process.Start(@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"]) + "\\" + "गाव नमुना ८-अ -" + hf3.Value + "-" + Session["year"].ToString() + ".pdf");
            //    System.Diagnostics.Process.Start(@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"]) + "\\" + "गाव नमुना ८-अ -" + hf3.Value + "-" + Session["year"].ToString() + ".pdf");
            //    System.Diagnostics.Process.Start(@"D:\\ECHAWADI\\MAHARASHTRA\\" + Session["year"].ToString() + "\\" + Session["DistrictName"].ToString() + "\\" + Session["talukaname"].ToString() + "\\" + Convert.ToString(Session["VillageName"]) + "\\" + "गाव नमुना ८-अ -" + hf3.Value + "-" + Session["year"].ToString() + ".pdf");

            //}

            //report.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "ExportedReport");
        }
        catch (Exception ex)
        {
        }


    }

    protected void btnBack_Click1(object sender, ImageClickEventArgs e)
    {
        pnl1.Visible = true;
        pnl2.Visible = false;
       // btnBack.Visible = false;
        btnPrint.Visible = false;
      
    }


    protected void btnExportToExcel_Click(object sender, ImageClickEventArgs e)
    {
        if (Label3.Text != "")
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=Report8A_with_survey.xls");           
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            Response.Output.Write(Label3.Text);
            Response.Flush();
            Response.End();
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('Please generate report and then try again..');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void rdbLandType_SelectedIndexChanged(object sender, EventArgs e)
    {
        GenerateReport();
    }
}