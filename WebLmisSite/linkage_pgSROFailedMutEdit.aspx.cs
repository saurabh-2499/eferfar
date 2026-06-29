//1 21-12-2015 Commented because no use of this session  and logout issue occure at server
/*2) 30-12-2015 Dhaval- it is used in current page and whole application and as per my need it is getting null on kharedi_preview.aspx page
  3)30-12-2015 Dhaval-assign color to selected row*/
using System;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Drawing;
using NIC.WebLMISLibrary;
using System.IO;
using System.Diagnostics;
using Npgsql;

public partial class pgSROFailedMutEdit : System.Web.UI.Page
{

    #region[-- global Variable --]
    clsCommonFunction obj;
    clsCommonFunctionBoja objCommFun;
    clscommonfunedit objcomedit;
    clsNoticeGen objNoticeGen;
    DataSet dsSellerBuyerDetails = new DataSet();
    int mx_trid = 0;

    #endregion

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        obj = new clsCommonFunction((clsUser)Session["User"]);
        objCommFun = new clsCommonFunctionBoja((clsUser)Session["User"]);
        objcomedit = new clscommonfunedit((clsUser)Session["User"]);
        objNoticeGen = new clsNoticeGen((clsUser)Session["User"]);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {


            if (!Page.IsPostBack)
            {
                Session["DatabaseName"] = Convert.ToString(Session["DataBaseName"]);
                Session["SchemaName"] = Convert.ToString(Session["SchemaName"]);

                ViewState["DistCode"] = Convert.ToString(Session["DistCode"]);
                ViewState["TalukaCode"] = Convert.ToString(Session["TalukaCode"]);

                Label lblusername = (Label)Master.FindControl("lblusername");
                lblusername.Text = Convert.ToString(Session["UserName"]);
                if (Session["DataBaseName"] != null)

                    if (Session["SchemaName"] != null)



                        if (Session["ccode"] != null)
                        {
                            hfVillageName.Value = Convert.ToString(Session["villagename"]);

                        }
                Cache[Page.Request.FilePath + "page_heading"] = "नोंदणीकृत फेरफार दुरुस्ती (SKN-TKN)";
                //lblMessage.Text = "";

                objcomedit.funSetGridList(Convert.ToString(Session["DataBaseName"]).ToString(), ref gvsroFailedMutation, Session["SchemaName"].ToString() + ".mutregister as a  join " + Session["SchemaName"].ToString() + ".mut_kharedi as b on a.ccode=b.ccode and a.mut_no=b.mut_no  join " + Session["SchemaName"].ToString() + ".tblinputentry as c on a.ccode=c.censuscode and  c.mutationno=a.mut_no ", " distinct  a.mut_no,a.mut_name", "a.ccode ='" + Convert.ToString(Session["ccode"]) + "'  and  a.mut_status_code=1 and b.or_code4=0 and a.mut_type<>100 and a.mut_type<>101 and a.mut_type<>115 and a.mut_type<>117 and a.mut_type<>9", "a.mut_no,a.mut_name");

                if (gvsroFailedMutation.Rows.Count == 0)
                {
                    Button2.Enabled = false;
                    Button1.Enabled = false;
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


    protected void gvsroFailedMutation_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            grdSellerBuyerKhataNameWise.EditIndex = -1; 
            gvsroFailedMutation.SelectedRowStyle.BackColor = System.Drawing.Color.Violet; /*3)30-12-2015 Dhaval-assign color to selected row*/

            Label mut_no = (Label)gvsroFailedMutation.Rows[e.NewSelectedIndex].FindControl("lblmut_no");
            ViewState["mut_no"] = mut_no.Text;
            Label mutname = (Label)gvsroFailedMutation.Rows[e.NewSelectedIndex].FindControl("lblmutname");
            ViewState["mut_no"] = mut_no.Text;


            int isTKN = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + mut_no.Text + " and (khata_no='0' or khata_no like '%TKN%')", "");
            if (isTKN > 0)
            {
                string popupScript = "<script language='javascript'>alert('घेणाराचे नवीन खाते असल्यास आधी \"नवीन खाते\" या पर्यायाचा वापर करून घेणाऱ्याला खाते क्रमांक द्यावा व नंतर पुढील कार्यवाही करावी ');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
            string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";//Aliased as pins 
            Session["pincase"] = pincase;

            string pincase1 = "rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pins";
            Session["pincase1"] = pincase1;


            obj.funDeleteVerifyEntry(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(ViewState["mut_no"]));


            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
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
                        dbCommand.CommandType = CommandType.StoredProcedure;

                        //DataBaseHandler dbHandle = new DataBaseHandler((clsUser)Session["User"]);
                        obj.funInsertformTable(Convert.ToString(Session["SchemaName"]) + ".verify_mutregister", Convert.ToString(Session["SchemaName"]) + ".mutregister", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]), ref dbCommand);
                        obj.funInsertformTable(Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi", Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]), ref dbCommand);
                        obj.funInsertformTable(Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi_seller_khata", Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller_khata", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]), ref dbCommand);
                        obj.funInsertformTable(Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi_buyer_khata", Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]), ref dbCommand);
                        dbTransaction.Commit();
                        //---------------block - close change by prashant 04/02/17---
                    }
                }
                connection.Close();
            }
            //-----------------------------end----------------------------

            objcomedit.funSetGridList(Convert.ToString(Session["DataBaseName"]).ToString(), ref grdSurveySellerKhataNameWise, Session["SchemaName"].ToString().ToString() + ".mut_kharedi_seller_khata", "khata_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7,pin8," + pincase + " ,nave_area, vikri_area, nave_pot, vikri_pot, nave_assessment,replace(fname,'#',' ')as fname, mname, lname, topan_name,temp_khata_no", "ccode ='" + Convert.ToString(Session["ccode"]) + "'  and mut_no=" + mut_no.Text + "", "khata_no");

            objcomedit.funSetGridList(Convert.ToString(Session["DataBaseName"]).ToString(), ref grdBuyerKhataNameWise, Session["SchemaName"].ToString().ToString() + ".mut_kharedi_buyer_khata", "khata_no,seller_temp_khata_no,replace(fname,'#',' ')as fname, mname,lname,topan_name", "ccode ='" + Convert.ToString(Session["ccode"]) + "'  and mut_no=" + mut_no.Text + "", "khata_no");
            dsSellerBuyerDetails = objcomedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]).ToString(), Session["SchemaName"].ToString().ToString() + ".mut_kharedi_buyer_khata as  a  join  " + Session["SchemaName"].ToString().ToString() + ".mut_kharedi_seller_khata  as   b on   a.ccode=b.ccode  and a.mut_no=b.mut_no  and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2 =b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6 = b.pin6 and  a.pin7= b.pin7 and  a.pin8=b.pin8 and   a.seller_khata_no=b.khata_no", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, " + pincase1 + " ,a.seller_khata_no,(replace(b.fname,'#',' ')||' '||replace(b.mname,'#',' ')||' '||replace(b.lname,'#',' ') )  as  seller_fullname,(b.nave_area + b.nave_pot) as nave_totalArea,b.nave_area,b.nave_assessment,b.nave_pot as nave_potkharaba,b.vikri_pot as vikri_potkharaba,b.vikri_area,(case WHEN a.khata_no  like '%TKN%' then substring (a.khata_no from 4 for 4) else a.khata_no end) as buyer_khata_no, (case WHEN a.khata_no  like '%TKN%' then 'TKN' else '' end) as TKN ,a.purchase_area,a.buyer_assessment, a.purchase_pot as buyer_potkharaba,a.mut_no,0 as nave_anne,0 as nave_pai,( replace(a.fname,'#',' ')||' '||replace(a.mname,'#',' ')||' '||replace(a.lname,'#',' ') ) as buyer_fullname, b.temp_khata_no as seller_temp_khata_no,replace(b.fname,'#',' ') as seller_fname ,replace(b.fname,'#',' ') as seller_fname1, b.mname as seller_mname ,b.lname as seller_lname  , b.topan_name as seller_topan_name ,replace(a.fname,'#',' ') as buyer_fname,a.fname as buyer_fname1, a.mname as buyer_mname ,a.lname as buyer_lname  , a.topan_name as buyer_topan_name ,b.special_case ,b.nave_area as area8a ", "a.ccode ='" + Convert.ToString(Session["ccode"]) + "'  and a.mut_no=" + mut_no.Text + "", "");
            this.FilBuyerDetails(grdSellerBuyerKhataNameWise, dsSellerBuyerDetails.Tables[0]);
            //mx_trid = objcomedit.funReturnSingleValueInt("rcis_uni.tbl_tmp_seller_buyer", "( case when( max(transactionid)=null) then 1 else max(transactionid+1) end)", "district_code='" + ViewState["DistCode"].ToString() + "' and  taluka_code='" + ViewState["TalukaCode"].ToString() + "' and  ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            int mx_trid = objcomedit.funReturnSingleValueInt("rcis_uni.tbl_tmp_seller_buyer", " coalesce(max(transactionid),0)+1 ", "district_code='" + ViewState["DistCode"].ToString() + "' and  taluka_code='" + ViewState["TalukaCode"].ToString() + "' and  ccode='" + Convert.ToString(Session["ccode"]) + "' ", "");
            ViewState["mx_trid"] = mx_trid;

            if (dsSellerBuyerDetails.Tables[0].Rows.Count > 0)
            {
                clscommonfun objCommon = new clscommonfun((clsUser)Session["User"]);
                //--------------Add using dbrefcommand block by prashant---04/02/17--------------
                string _connectionString1 = (string)System.Configuration.ConfigurationManager.ConnectionStrings["Linkage Connection String1"].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
                using (DbConnection connection1 = new NpgsqlConnection(_connectionString1))
                {
                    connection1.Open();
                    DbTransaction dbTransaction1;
                    using (dbTransaction1 = connection1.BeginTransaction())
                    {
                        DbCommand dbCommand;
                        using (dbCommand = connection1.CreateCommand())
                        {
                            dbCommand.Transaction = dbTransaction1;
                            dbCommand.CommandType = CommandType.StoredProcedure;

                            for (int i = 0; i < dsSellerBuyerDetails.Tables[0].Rows.Count; i++)
                            {
                                // objcomedit.funInserSingleRecord("rcis_uni.tbl_tmp_seller_buyer", "transactionid, district_code, taluka_code, ccode, pin, pin1,pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins, seller_khata_no,seller_temp_khata_no, seller_fname, seller_fname1, seller_mname,seller_lname, seller_topan_name, seller_fullname, nave_totalarea,nave_area, nave_anne, nave_pai,nave_assessment,nave_potkharaba,vikri_area, tkn, vikri_potkharaba,buyer_khata_no,buyer_fname, buyer_fname1, buyer_mname, buyer_lname, buyer_topan_name,buyer_fullname,purchase_area,buyer_assessment,buyer_potkharaba,mut_no,area8a,special_case", "" + (mx_trid) + ",'" + ViewState["DistCode"].ToString() + "','" + ViewState["TalukaCode"].ToString() + "','" + Convert.ToString(Session["ccode"]) + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin1"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin2"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin3"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin4"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin5"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin6"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin7"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin8"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pins"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_khata_no"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_temp_khata_no"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_fname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_fname1"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_mname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_lname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_topan_name"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_fullname"] + "'," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_totalarea"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_area"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_anne"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_pai"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_assessment"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_potkharaba"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["vikri_area"] + ",'" + dsSellerBuyerDetails.Tables[0].Rows[i]["tkn"] + "'," + dsSellerBuyerDetails.Tables[0].Rows[i]["vikri_potkharaba"] + ",'" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_khata_no"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_fname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_fname1"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_mname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_lname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_topan_name"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_fullname"] + "'," + dsSellerBuyerDetails.Tables[0].Rows[i]["purchase_area"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_assessment"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_potkharaba"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["mut_no"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["area8a"] + ",'" + dsSellerBuyerDetails.Tables[0].Rows[i]["special_case"] + "'");
                                objCommon.funInserSingleRecord("rcis_uni.tbl_tmp_seller_buyer", "transactionid, district_code, taluka_code, ccode, pin, pin1,pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins, seller_khata_no,seller_temp_khata_no, seller_fname, seller_fname1, seller_mname,seller_lname, seller_topan_name, seller_fullname, nave_totalarea,nave_area, nave_anne, nave_pai,nave_assessment,nave_potkharaba,vikri_area, tkn, vikri_potkharaba,buyer_khata_no,buyer_fname, buyer_fname1, buyer_mname, buyer_lname, buyer_topan_name,buyer_fullname,purchase_area,buyer_assessment,buyer_potkharaba,mut_no,area8a,special_case", "" + (mx_trid) + ",'" + ViewState["DistCode"].ToString() + "','" + ViewState["TalukaCode"].ToString() + "','" + Convert.ToString(Session["ccode"]) + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin1"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin2"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin3"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin4"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin5"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin6"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin7"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pin8"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["pins"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_khata_no"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_temp_khata_no"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_fname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_fname1"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_mname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_lname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_topan_name"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["seller_fullname"] + "'," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_totalarea"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_area"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_anne"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_pai"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_assessment"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["nave_potkharaba"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["vikri_area"] + ",'" + dsSellerBuyerDetails.Tables[0].Rows[i]["tkn"] + "'," + dsSellerBuyerDetails.Tables[0].Rows[i]["vikri_potkharaba"] + ",'" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_khata_no"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_fname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_fname1"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_mname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_lname"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_topan_name"] + "','" + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_fullname"] + "'," + dsSellerBuyerDetails.Tables[0].Rows[i]["purchase_area"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_assessment"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["buyer_potkharaba"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["mut_no"] + "," + dsSellerBuyerDetails.Tables[0].Rows[i]["area8a"] + ",'" + dsSellerBuyerDetails.Tables[0].Rows[i]["special_case"] + "'", ref dbCommand);
                                dbCommand.Parameters.Clear();
                            }
                            dbTransaction1.Commit();
                        }
                    }
                    connection1.Close();
                }

                //----------------------------------end--------------------------------------------------------------
            }



            //21-12-2015 Commented because no use of this session   --- 1
            // Session["dtSellerBuyerDetails"] = dsSellerBuyerDetails.Tables[0].DefaultView;

            Button1.Enabled = false;
            Button2.Enabled = true;

            Panel1.Visible = true;
            Panel2.Visible = true;
            Panel3.Visible = true;
            Panel4.Visible = true;
        }
        catch (Exception ex)
        {
            //Saves the exception in the error_details table using the "Getex" function present in the "ExceptionHandling" class
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void grdSellerBuyerKhataNameWise_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

    }
    protected void grdSellerBuyerKhataNameWise_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        try
        {
            grdSellerBuyerKhataNameWise.EditIndex = -1;//Set the editing mode to mode by setting the edit index to -1
            //objcomedit.funSetGridList(Convert.ToString(Session["DataBaseName"]).ToString(), ref grdSellerBuyerKhataNameWise, Session["SchemaName"].ToString().ToString() + ".mut_kharedi_buyer_khata as  a  join  " + Session["SchemaName"].ToString().ToString() + ".mut_kharedi_seller_khata  as   b on   a.ccode=b.ccode  and a.mut_no=b.mut_no  and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2 =b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6 = b.pin6 and  a.pin7= b.pin7 and  a.pin8=b.pin8 and   a.seller_khata_no=b.khata_no", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, " + Session["pincase1"] + " ,a.seller_khata_no,b.fname  as  seller_fullname,(b.nave_area + b.nave_pot) as nave_totalArea,b.nave_area,b.nave_assessment,b.nave_pot as nave_potkharaba,b.vikri_pot as vikri_potkharaba,b.vikri_area,(case WHEN a.khata_no  like '%TKN%' then substring (a.khata_no from 4 for 4) else a.khata_no end) as buyer_khata_no, (case WHEN a.khata_no  like '%TKN%' then 'TKN' else '' end) as TKN ,a.purchase_area,a.buyer_assessment, a.purchase_pot as buyer_potkharaba,a.mut_no,0 as nave_anne,0 as nave_pai,( a.fname||' '||a.mname||' '||a.lname ) as buyer_fullname, b.temp_khata_no as seller_temp_khata_no ", "a.ccode ='" + Convert.ToString(Session["ccode"]) + "'  and a.mut_no=" + ViewState["mut_no"] + "", "");
            this.RebindGrid(ref grdSellerBuyerKhataNameWise);

            TextBox txt_buyer_khata_no = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_khata_no");

            if (txt_buyer_khata_no != null)
            {
                if (txt_buyer_khata_no.Text != "")
                {

                    ((TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_khata_no")).Enabled = false;
                    ((TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_khata_notemp")).Enabled = false;

                }
                else
                {
                    ((TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_khata_notemp")).Enabled = false;
                    ((TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_khata_notemp")).Text = "TKN";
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
    protected void grdSellerBuyerKhataNameWise_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            TextBox txt_vikri_area = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_vikri_area");
            TextBox txt_purchase_area = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_purchase_area");
            TextBox txt_akarni = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_akarni");
            Label lbl_seller_khata_no = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblSellerKhataNo");
            TextBox txt_seller_temp_khata_no = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_seller_temp_khata_no");
            TextBox txt_buyer_khata_notemp = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_khata_notemp");
            TextBox txt_buyer_khata_no = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_khata_no");
            Label lbl_buyer_khata_no = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblbuyer_khata_no");
            Label lbl_pins = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblPins");
            Label lbl_seller_name = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblSellerName");
            Label lbl_nave_potkharaba = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lbl_nave_potkharaba");
            TextBox txt_vikri_potkharaba = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_vikri_potkharaba");
            TextBox txt_buyer_potkharaba = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_potkharaba");
            Label lbl_total_area = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lbl_Nave_totalArea");
            Label lbl_nave_area = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lbl_Nave_area");
            TextBox txt_nave_area = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_Nave_area");
            TextBox txt_nave_potkharaba = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_Nave_potkharaba");
            Label lbl_buyer_name = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblBuyerName");
            Label lbl_Vikri_area = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lbl_Vikri_area");
            Label lbl_Vikri_potkharaba = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lbl_Vikri_potkharaba");
            Label lblbuyer_khata_notemp = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblbuyer_khata_notemp");
            Label lbl_purchase_area = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lbl_purchase_area");
            Label lbl_purchase_potkharaba = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lbl_purchase_potkharaba");

            //objcomedit.funUpdateValue("rcis_uni.tbl_tmp_seller_buyer","seller_temp_khata_no='" + txt_seller_temp_khata_no.Text.Trim().ToString() + "', nave_area=" + Convert.ToInt32(txt_nave_area.Text.Trim().ToString()) + ", nave_potkharaba=" + Convert.ToInt32(txt_nave_potkharaba.Text.Trim().ToString()) + ",vikri_area=" + Convert.ToInt32(txt_vikri_area.Text.Trim().ToString()) + ", vikri_potkharaba=" + Convert.ToInt32(txt_vikri_potkharaba.Text.Trim().ToString()) + ", buyer_khata_no='" + txt_buyer_khata_no.Text.Trim().ToString() + "', tkn='" + txt_buyer_khata_notemp.Text.Trim().ToString() + "', purchase_area=" + Convert.ToInt32(txt_purchase_area.Text.Trim().ToString()) + ", buyer_potkharaba=" + Convert.ToInt32(txt_buyer_potkharaba.Text.Trim().ToString()) + "", "district_code='" + ViewState["DistCode"].ToString() + "' and  taluka_code='" + ViewState["TalukaCode"].ToString() + "' and  ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ViewState["mut_no"].ToString() + " and transactionid=" + mx_trid + " and pins='" + lbl_pins.Text.ToString().Trim() + "' and seller_khata_no='" + lbl_seller_khata_no.Text.ToString().Trim() + "'");
            objcomedit.funDeleteRecord("rcis_uni.tbl_tmp_seller_buyer", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ViewState["mut_no"].ToString() + "  and pins='" + lbl_pins.Text.ToString().Trim() + "' and seller_khata_no='" + lbl_seller_khata_no.Text.ToString().Trim() + "' and replace(seller_fullname,'-','^')=replace('" + lbl_seller_name.Text + "','-','^') and replace(buyer_fullname,'-','^')=replace('" + lbl_buyer_name.Text + "','-','^') and nave_area=" + lbl_nave_area.Text + " and nave_potkharaba=" + lbl_nave_potkharaba.Text + " and vikri_area=" + lbl_Vikri_area.Text + " and vikri_potkharaba=" + lbl_Vikri_potkharaba.Text + " and replace(buyer_temp_khata_no,' ','')=replace('" + lblbuyer_khata_notemp.Text + "',' ','') and buyer_khata_no='" + lbl_buyer_khata_no.Text + "' and purchase_area=" + lbl_purchase_area.Text + " and buyer_potkharaba=" + lbl_purchase_potkharaba.Text + " and transactionid=" + Convert.ToString(ViewState["mx_trid"]));
            grdSellerBuyerKhataNameWise.EditIndex = -1;
            this.RebindGrid(ref grdSellerBuyerKhataNameWise);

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
    protected void grdSellerBuyerKhataNameWise_RowEditing(object sender, GridViewEditEventArgs e)
    {
        try
        {
            grdSellerBuyerKhataNameWise.EditIndex = e.NewEditIndex;//Here we set the row in editing mode

            //We maintain the current sellers nave area and nave potkharaba into Session so that we can use it in the Row Updating event for doing the area validation
            Label nave_area_c = (Label)grdSellerBuyerKhataNameWise.Rows[e.NewEditIndex].FindControl("lbl_Nave_area");
            Label nave_area_pk = (Label)grdSellerBuyerKhataNameWise.Rows[e.NewEditIndex].FindControl("lbl_nave_potkharaba");
           

            //objcomedit.funSetGridList(Convert.ToString(Session["DataBaseName"]).ToString(), ref grdSellerBuyerKhataNameWise, Session["SchemaName"].ToString().ToString() + ".mut_kharedi_buyer_khata as  a  join  " + Session["SchemaName"].ToString().ToString() + ".mut_kharedi_seller_khata  as   b on   a.ccode=b.ccode  and a.mut_no=b.mut_no  and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2 =b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6 = b.pin6 and  a.pin7= b.pin7 and  a.pin8=b.pin8 and   a.seller_khata_no=b.khata_no", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, " + Session["pincase1"] + " ,a.seller_khata_no,b.fname  as  seller_fullname,(b.nave_area + b.nave_pot) as nave_totalArea,b.nave_area,b.nave_assessment,b.nave_pot as nave_potkharaba,b.vikri_pot as vikri_potkharaba,b.vikri_area,(case WHEN a.khata_no  like '%TKN%' then substring (a.khata_no from 4 for 4) else a.khata_no end) as buyer_khata_no, (case WHEN a.khata_no  like '%TKN%' then 'TKN' else '' end) as TKN ,a.purchase_area,a.buyer_assessment, a.purchase_pot as buyer_potkharaba,a.mut_no,0 as nave_anne,0 as nave_pai,( a.fname||' '||a.mname||' '||a.lname ) as buyer_fullname, b.temp_khata_no as seller_temp_khata_no ", "a.ccode ='" + Convert.ToString(Session["ccode"]) + "'  and a.mut_no=" + ViewState["mut_no"] + "", "");
            this.RebindGrid(ref grdSellerBuyerKhataNameWise);

            TextBox txt_buyer_khata_no = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.NewEditIndex].FindControl("txt_buyer_khata_no");

            if (txt_buyer_khata_no.Text != "")
            {

                ((TextBox)grdSellerBuyerKhataNameWise.Rows[e.NewEditIndex].FindControl("txt_buyer_khata_no")).Enabled = false;
                ((TextBox)grdSellerBuyerKhataNameWise.Rows[e.NewEditIndex].FindControl("txt_buyer_khata_notemp")).Enabled = false;

            }
            else
            {
                ((TextBox)grdSellerBuyerKhataNameWise.Rows[e.NewEditIndex].FindControl("txt_buyer_khata_notemp")).Enabled = false;
                ((TextBox)grdSellerBuyerKhataNameWise.Rows[e.NewEditIndex].FindControl("txt_buyer_khata_notemp")).Text = "TKN";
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
    protected void grdSellerBuyerKhataNameWise_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        try
        {
            TextBox txt_vikri_area = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_vikri_area");
            TextBox txt_purchase_area = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_purchase_area");
            TextBox txt_akarni = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_akarni");
            Label lbl_seller_khata_no = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblSellerKhataNo");
            TextBox txt_seller_temp_khata_no = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_seller_temp_khata_no");
            TextBox txt_buyer_khata_notemp = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_khata_notemp");
            TextBox txt_buyer_khata_no = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_khata_no");
            Label lbl_buyer_khata_no = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblbuyer_khata_no");
            Label lbl_pins = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblPins");
            Label lbl_seller_name = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblSellerName");
            Label lbl_nave_potkharaba = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lbl_nave_potkharaba");
            TextBox txt_vikri_potkharaba = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_vikri_potkharaba");
            TextBox txt_buyer_potkharaba = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_buyer_potkharaba");
            Label lbl_total_area = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lbl_Nave_totalArea");
            TextBox txt_nave_area = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_Nave_area");
            TextBox txt_nave_potkharaba = (TextBox)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("txt_Nave_potkharaba");
            Label lbl_buyer_name = (Label)grdSellerBuyerKhataNameWise.Rows[e.RowIndex].FindControl("lblBuyerName");    
            
            //objcomedit.funUpdateValue("rcis_uni.tbl_tmp_seller_buyer","seller_temp_khata_no='" + txt_seller_temp_khata_no.Text.Trim().ToString() + "', nave_area=" + Convert.ToInt32(txt_nave_area.Text.Trim().ToString()) + ", nave_potkharaba=" + Convert.ToInt32(txt_nave_potkharaba.Text.Trim().ToString()) + ",vikri_area=" + Convert.ToInt32(txt_vikri_area.Text.Trim().ToString()) + ", vikri_potkharaba=" + Convert.ToInt32(txt_vikri_potkharaba.Text.Trim().ToString()) + ", buyer_khata_no='" + txt_buyer_khata_no.Text.Trim().ToString() + "', tkn='" + txt_buyer_khata_notemp.Text.Trim().ToString() + "', purchase_area=" + Convert.ToInt32(txt_purchase_area.Text.Trim().ToString()) + ", buyer_potkharaba=" + Convert.ToInt32(txt_buyer_potkharaba.Text.Trim().ToString()) + "", "district_code='" + ViewState["DistCode"].ToString() + "' and  taluka_code='" + ViewState["TalukaCode"].ToString() + "' and  ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ViewState["mut_no"].ToString() + " and transactionid=" + mx_trid + " and pins='" + lbl_pins.Text.ToString().Trim() + "' and seller_khata_no='" + lbl_seller_khata_no.Text.ToString().Trim() + "'");
            objcomedit.funUpdateValue("rcis_uni.tbl_tmp_seller_buyer", "seller_temp_khata_no='" + txt_seller_temp_khata_no.Text.Trim().ToString() + "', nave_area=" + txt_nave_area.Text.Trim() + ", nave_potkharaba=" + txt_nave_potkharaba.Text.Trim() + ",vikri_area=" + txt_vikri_area.Text.Trim() + ", vikri_potkharaba=" + txt_vikri_potkharaba.Text.Trim() + ", buyer_khata_no='" + txt_buyer_khata_no.Text.Trim().ToString() + "', tkn='" + txt_buyer_khata_notemp.Text.Trim().ToString() + "', purchase_area=" + txt_purchase_area.Text.Trim() + ", buyer_potkharaba=" + txt_buyer_potkharaba.Text.Trim(), "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ViewState["mut_no"].ToString() + "  and pins='" + lbl_pins.Text.ToString().Trim() + "' and seller_khata_no='" + lbl_seller_khata_no.Text.ToString().Trim() + "' and replace(seller_fullname,'-','^')=replace('" + lbl_seller_name.Text + "','-','^') and replace(buyer_fullname,'-','^')=replace('" + lbl_buyer_name.Text + "','-','^') and transactionid=" + Convert.ToString(ViewState["mx_trid"]));
            grdSellerBuyerKhataNameWise.EditIndex = -1;
            this.RebindGrid(ref grdSellerBuyerKhataNameWise);

            
            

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

    void RebindGrid(ref GridView grd)
    {
        try
        {
            DataSet ds_SBG = objcomedit.funReturnds("rcis_uni.tbl_tmp_seller_buyer", "*", "district_code='" + ViewState["DistCode"].ToString() + "' and  taluka_code='" + ViewState["TalukaCode"].ToString() + "' and  ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + ViewState["mut_no"].ToString() + " and  transactionid=" + ViewState["mx_trid"] + "", "");
            if (ds_SBG.Tables[0] != null && ds_SBG.Tables[0].Rows.Count > 0)
            {
                grd.DataSource = ds_SBG.Tables[0];
                grd.DataBind();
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
    private void FilBuyerDetails(GridView grd, DataTable dt)
    {
        try
        {
            if (dt != null && dt.Rows.Count > 0)
            {
                grd.DataSource = dt;
                grd.DataBind();
            }
            else
            {
                dt.Rows.Add(dt.NewRow());
                grd.DataSource = dt;
                grd.DataBind();

                if (dt.Rows.Count == 1) dt.Rows.RemoveAt(0);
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
    //protected void CreateTable(string type)
    //{
    //    if (type == "mut_buyer" || type == "AddNewBuyersMKB")
    //    {
    //        DataTable dt = new DataTable();
    //        dt.Columns.Add("numeric_pin");
    //        dt.Columns.Add("pin");
    //        dt.Columns.Add("pin1");
    //        dt.Columns.Add("pin2");
    //        dt.Columns.Add("pin3");
    //        dt.Columns.Add("pin4");
    //        dt.Columns.Add("pin5");
    //        dt.Columns.Add("pin6");
    //        dt.Columns.Add("pin7");
    //        dt.Columns.Add("pin8");
    //        dt.Columns.Add("pins");
    //        dt.Columns.Add("buyer_khata_no");
    //        dt.Columns.Add("khata_no");
    //        dt.Columns.Add("TKN");
    //        dt.Columns.Add("fname");
    //        dt.Columns.Add("mname");
    //        dt.Columns.Add("lname");
    //        dt.Columns.Add("topan_name");


    //        dt.Columns.Add("mut_no");

    //        Session["mut_buyer"] = dt;
    //        Session["AddNewBuyersMKB"] = dt;
    //    }

    //    if (type == "mut_seller")
    //    {
    //        DataTable dt = new DataTable();
    //        dt.Columns.Add("numeric_pin");
    //        dt.Columns.Add("pin");
    //        dt.Columns.Add("pin1");
    //        dt.Columns.Add("pin2");
    //        dt.Columns.Add("pin3");
    //        dt.Columns.Add("pin4");
    //        dt.Columns.Add("pin5");
    //        dt.Columns.Add("pin6");
    //        dt.Columns.Add("pin7");
    //        dt.Columns.Add("pin8");
    //        dt.Columns.Add("pins");
    //        dt.Columns.Add("seller_khata_no");
    //        dt.Columns.Add("fname");
    //        dt.Columns.Add("mname");
    //        dt.Columns.Add("lname");
    //        dt.Columns.Add("topan_name");


    //        dt.Columns.Add("mut_no");

    //        Session["mut_seller"] = dt;
    //    }

    //    if (type == "Seller_Buyer_Grid")
    //    {
    //        if (hfKharediType.Value == "Normal")
    //        {
    //            DataTable dt = new DataTable();
    //            dt.Columns.Add("numeric_pin");
    //            dt.Columns.Add("pin");
    //            dt.Columns.Add("pin1");
    //            dt.Columns.Add("pin2");
    //            dt.Columns.Add("pin3");
    //            dt.Columns.Add("pin4");
    //            dt.Columns.Add("pin5");
    //            dt.Columns.Add("pin6");
    //            dt.Columns.Add("pin7");
    //            dt.Columns.Add("pin8");
    //            dt.Columns.Add("pins");
    //            dt.Columns.Add("seller_khata_no");
    //            dt.Columns.Add("nave_totalArea");
    //            dt.Columns.Add("nave_area");
    //            dt.Columns.Add("nave_assessment");
    //            dt.Columns.Add("nave_potkharaba");
    //            dt.Columns.Add("vikri_potkharaba");
    //            dt.Columns.Add("vikri_area");
    //            dt.Columns.Add("buyer_khata_no");
    //            dt.Columns.Add("TKN");
    //            dt.Columns.Add("purchase_area");
    //            dt.Columns.Add("buyer_assessment");
    //            dt.Columns.Add("buyer_potkharaba");
    //            dt.Columns.Add("mut_no");

    //            Session["Seller_Buyer_Grid"] = dt;
    //        }
    //        else if (hfKharediType.Value == "Complex")
    //        {
    //            DataTable dt = new DataTable();
    //            dt.Columns.Add("numeric_pin");
    //            dt.Columns.Add("pin");
    //            dt.Columns.Add("pin1");
    //            dt.Columns.Add("pin2");
    //            dt.Columns.Add("pin3");
    //            dt.Columns.Add("pin4");
    //            dt.Columns.Add("pin5");
    //            dt.Columns.Add("pin6");
    //            dt.Columns.Add("pin7");
    //            dt.Columns.Add("pin8");
    //            dt.Columns.Add("pins");
    //            dt.Columns.Add("seller_khata_no");
    //            dt.Columns.Add("seller_temp_khata_no");
    //            dt.Columns.Add("seller_fname1");
    //            dt.Columns.Add("seller_fname");
    //            dt.Columns.Add("seller_mname");
    //            dt.Columns.Add("seller_lname");
    //            dt.Columns.Add("seller_tname");
    //            dt.Columns.Add("seller_fullname");
    //            dt.Columns.Add("nave_totalArea");
    //            dt.Columns.Add("nave_area");
    //            dt.Columns.Add("nave_anne");
    //            dt.Columns.Add("nave_pai");
    //            dt.Columns.Add("nave_assessment");
    //            dt.Columns.Add("nave_potkharaba");
    //            dt.Columns.Add("vikri_potkharaba");
    //            dt.Columns.Add("vikri_area");
    //            dt.Columns.Add("buyer_khata_no");
    //            dt.Columns.Add("TKN");
    //            dt.Columns.Add("buyer_fname1");
    //            dt.Columns.Add("buyer_fname");
    //            dt.Columns.Add("buyer_mname");
    //            dt.Columns.Add("buyer_lname");
    //            dt.Columns.Add("buyer_tname");
    //            dt.Columns.Add("buyer_fullname");
    //            dt.Columns.Add("purchase_area");
    //            dt.Columns.Add("buyer_assessment");
    //            dt.Columns.Add("buyer_potkharaba");
    //            dt.Columns.Add("mut_no");
    //            dt.Columns.Add("area_8a");
    //            dt.Columns.Add("special_case");
    //            dt.Columns.Add("part_def");

    //            Session["Seller_Buyer_Grid"] = dt;
    //        }
    //    }

    //    if (type == "AddNewBuyers")
    //    {
    //        DataTable dt = new DataTable();
    //        dt.Columns.Add("buyer_khata_no");
    //        dt.Columns.Add("khata_no");
    //        dt.Columns.Add("TKN");
    //        dt.Columns.Add("fname");
    //        dt.Columns.Add("mname");
    //        dt.Columns.Add("lname");
    //        dt.Columns.Add("topan_name");
    //        dt.Columns.Add("mut_no");

    //        Session["AddNewBuyers"] = dt;
    //    }

    //    if (type == "Buyer_Grid")
    //    {
    //        if (hfKharediType.Value == "Normal")
    //        {
    //            DataTable dt_buyer = new DataTable();
    //            dt_buyer.Columns.Add("buyer_khata_no");
    //            dt_buyer.Columns.Add("khata_no");
    //            dt_buyer.Columns.Add("TKN");
    //            Session["Buyer_Grid"] = dt_buyer;
    //        }
    //        else if (hfKharediType.Value == "Complex")
    //        {
    //            DataTable dt_buyer = new DataTable();
    //            dt_buyer.Columns.Add("buyer_khata_no");
    //            dt_buyer.Columns.Add("khata_no");
    //            dt_buyer.Columns.Add("TKN");
    //            dt_buyer.Columns.Add("fname1");
    //            dt_buyer.Columns.Add("fname");
    //            dt_buyer.Columns.Add("mname");
    //            dt_buyer.Columns.Add("lname");
    //            dt_buyer.Columns.Add("topan_name");
    //            Session["Buyer_Grid"] = dt_buyer;
    //        }
    //    }
    //    if (type == "Seller_Grid")
    //    {
    //        if (hfKharediType.Value == "Complex")
    //        {
    //            DataTable dt_temp = new DataTable();
    //            dt_temp.Columns.Add("khata_no");
    //            dt_temp.Columns.Add("numeric_pin");
    //            dt_temp.Columns.Add("pin");
    //            dt_temp.Columns.Add("pin1");
    //            dt_temp.Columns.Add("pin2");
    //            dt_temp.Columns.Add("pin3");
    //            dt_temp.Columns.Add("pin4");
    //            dt_temp.Columns.Add("pin5");
    //            dt_temp.Columns.Add("pin6");
    //            dt_temp.Columns.Add("pin7");
    //            dt_temp.Columns.Add("pin8");
    //            dt_temp.Columns.Add("fname1");
    //            dt_temp.Columns.Add("fname");
    //            dt_temp.Columns.Add("mname");
    //            dt_temp.Columns.Add("lname");
    //            dt_temp.Columns.Add("topan_name");

    //            dt_temp.Columns.Add("nave_anne");
    //            dt_temp.Columns.Add("nave_pai");

    //            dt_temp.Columns.Add("nave_area");
    //            dt_temp.Columns.Add("nave_assessment");
    //            dt_temp.Columns.Add("nave_potkharaba");
    //            dt_temp.Columns.Add("pins");

    //            dt_temp.Columns.Add("anne_8a");
    //            dt_temp.Columns.Add("pai_8a");

    //            dt_temp.Columns.Add("area_8a");
    //            dt_temp.Columns.Add("assessment_8a");
    //            dt_temp.Columns.Add("special_case");
    //            dt_temp.Columns.Add("temp_khata_no");
    //            dt_temp.Columns.Add("part_def");
    //            Session["Seller_Grid"] = dt_temp;
    //        }
    //    }
    //}

    public DataTable createTable(DataTable TableName, string colName)
    {
        string[] strSplitArr = colName.Split(',');
        int count = strSplitArr.Length;
        TableName.Columns.Clear();
        for (int i = 0; i < count; i++)
            TableName.Columns.Add(strSplitArr[i]);
        TableName.AcceptChanges();
        return TableName;
    }
    protected void gvsroFailedMutation_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int i = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = gvsroFailedMutation.Rows[i];

            Label mut_no = (Label)row.FindControl("lblmut_no");
            ViewState["mut_no"] = mut_no.Text;
            Session["ccode"] = Convert.ToString(Session["ccode"]); /*2) 30-12-2015 Dhaval- it is used in current page and whole application and as per my need it is getting null on kharedi_preview.aspx page*/
            Session["ccode"] = Convert.ToString(Session["ccode"]);
            Session["ccode"] = Convert.ToString(Session["ccode"]);
            Session["vname"] = (string)ViewState["vname"];

            Session["val"] = (string)ViewState["mut_no"];

            string lbldistrictname = "", lbltalukaname = "";
            DataSet villageds = objcomedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_taluka_census as t," + Convert.ToString(Session["SchemaName"]) + ".m_district_census as d," + Convert.ToString(Session["SchemaName"]) + ".fpusers as u", "d.district_name,t.taluka_name,d.district_code,t.taluka_code", "t.taluka_code=u.taluka_code and t.district_code=d.district_code", "");
            if (villageds != null && villageds.Tables.Count > 0 && villageds.Tables[0].Rows.Count > 0)
            {
                lbldistrictname = villageds.Tables[0].Rows[0][0].ToString();
                lbltalukaname = villageds.Tables[0].Rows[0][1].ToString();
            }
            Session["UserOprationType"] = " " + "#" + "C";
            Session["MutationDetail"] = (string)ViewState["mut_no"];
            //Session["VillageDetail"] = (string)Session["ccode"]  + "#" + (string)ViewState["vname"] + "#" + " " + "#" + lbldistrictname + "#" + " " + "#" + lbltalukaname;

            if (e.CommandName == "chkreport6")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('{0}');</script>", "repo_Report_6D.aspx"));
            }
            else if (e.CommandName == "chkreport9")
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('{0}');</script>", "repo_Notice9htmlnew.aspx"));
            }
            else if (e.CommandName == "chkindex2")
            {
                DataSet dsindexII = objcomedit.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tblinputentry", "*", "mutationno=" + Convert.ToString(ViewState["mut_no"]) + " and censuscode='" + Convert.ToString(Session["ccode"]) + "'", "");
                if (dsindexII.Tables[0].Rows.Count > 0)
                {
                    Session["srodocno"] = dsindexII.Tables[0].Rows[0]["documentnumber"];
                    Session["srodocyear"] = dsindexII.Tables[0].Rows[0]["docyear"];
                    Session["srocode"] = dsindexII.Tables[0].Rows[0]["loginid"];

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('{0}');</script>", "isaritaHTMLReportSuchiKramank2.aspx"));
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
            string popupScript = "<script language='javascript'>alert('" + ex.Message + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
           

            DataTable dt = new DataTable();
            DataRow dr;

            dt.Columns.Add(new System.Data.DataColumn("pin", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin1", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin2", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin3", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin4", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin5", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin6", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin7", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin8", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("seller_khata_no", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("seller_temp_khata_no", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("seller_fullname", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("nave_totalarea", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("nave_area", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("nave_potkharaba", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("vikri_area", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("vikri_potkharaba", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("buyer_khata_no", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("buyer_name", typeof(String)));

            foreach (GridViewRow row in grdSellerBuyerKhataNameWise.Rows)
            {
                Label txt_vikri_area = (Label)row.FindControl("lbl_Vikri_area");
                Label txt_purchase_area = (Label)row.FindControl("lbl_purchase_area");
                Label txt_akarni = (Label)row.FindControl("lbl_akarni");
                Label lbl_seller_khata_no = (Label)row.FindControl("lblSellerKhataNo");
                Label txt_seller_temp_khata_no = (Label)row.FindControl("lblSellerTempKhataNo");
                Label txt_buyer_khata_notemp = (Label)row.FindControl("lblbuyer_khata_notemp");
                Label txt_buyer_khata_no = (Label)row.FindControl("lblbuyer_khata_no");
                Label lbl_buyer_khata_no = (Label)row.FindControl("lblbuyer_khata_no");
                Label lbl_pins = (Label)row.FindControl("lblPins");
                Label lbl_seller_name = (Label)row.FindControl("lblSellerName");
                Label lbl_nave_potkharaba = (Label)row.FindControl("lbl_nave_potkharaba");
                Label txt_vikri_potkharaba = (Label)row.FindControl("lbl_Vikri_potkharaba");
                Label txt_buyer_potkharaba = (Label)row.FindControl("lbl_purchase_potkharaba");
                Label lbl_total_area = (Label)row.FindControl("lbl_Nave_totalArea");
                Label txt_nave_area = (Label)row.FindControl("lbl_Nave_area");
                Label txt_nave_potkharaba = (Label)row.FindControl("lbl_nave_potkharaba");
                Label lbl_buyer_name = (Label)row.FindControl("lblBuyerName");

                dr = dt.NewRow();
                int cnt = 0;
                foreach (string i in lbl_pins.Text.Split('/'))
                {
                    dr[cnt] = i;
                    cnt++;
                }
                dr["seller_khata_no"] = lbl_seller_khata_no.Text;
                dr["seller_temp_khata_no"] = txt_seller_temp_khata_no.Text;
                dr["seller_fullname"] = lbl_seller_name.Text;
                dr["nave_totalarea"] = lbl_seller_name.Text;
                dr["nave_area"] = txt_nave_area.Text;
                dr["nave_potkharaba"] = lbl_nave_potkharaba.Text;
                dr["vikri_area"] = txt_purchase_area.Text;
                dr["vikri_potkharaba"] = txt_buyer_potkharaba.Text;
                dr["buyer_khata_no"] = Convert.ToString(txt_buyer_khata_notemp.Text + txt_buyer_khata_no.Text).Trim();
                dr["buyer_name"] = lbl_buyer_name.Text;

                if (Convert.ToString(txt_buyer_khata_notemp.Text + txt_buyer_khata_no.Text).Trim() == "")
                {
                    string popupScript = "<script language='javascript'>alert('कृपया योग्य खाता क्रमांक भरा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }

                dt.Rows.Add(dr);
            }

            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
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
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        try
                        {
                            // DataBaseHandler dbHandle = new DataBaseHandler((clsUser)Session["User"]);

                            foreach (DataRow drow in dt.Rows)
                            {
                                objcomedit.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller_khata", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + "  and nave_area=0 and nave_pot=0", Convert.ToString(Session["Username"]), ref dbCommand);

                                //objcomedit.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]),Convert.ToString(Session["SchemaName"])+".mut_kharedi_seller_khata"," ccode='"+Convert.ToString(Session["ccode"])+"', mut_no="+Convert.ToString(ViewState["mut_no"])+", pin='"+drow["pin"]+"', pin1='"+drow["pin1"]+"', pin2='"+drow["pin2"]+"', pin3='"+drow["pin3"]+"', pin4='"+drow["pin4"]+"', pin5='"+drow["pin5"]+"', pin6='"+drow["pin6"]+"', pin7='"+drow["pin7"]+"', pin8='"+drow["pin8"]+"', khata_no='"+drow["seller_khata_no"]+"'",Convert.ToString(Session["UserName"]),ref dbCommand);
                                objcomedit.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller_khata", "temp_khata_no='" + drow["seller_temp_khata_no"] + "'", " ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and pin='" + Convert.ToString(drow["pin"]) + "' and pin1='" + Convert.ToString(drow["pin1"]) + "' and pin2='" + Convert.ToString(drow["pin2"]) + "' and pin3='" + Convert.ToString(drow["pin3"]) + "' and pin4='" + Convert.ToString(drow["pin4"]) + "' and pin5='" + Convert.ToString(drow["pin5"]) + "' and pin6='" + Convert.ToString(drow["pin6"]) + "' and pin7='" + Convert.ToString(drow["pin7"]) + "' and pin8='" + Convert.ToString(drow["pin8"]) + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and replace(replace(fname||mname||lname,'#',' '),' ','')=replace(replace('" + Convert.ToString(drow["seller_fullname"]) + "','#',' '),' ','')", Convert.ToString(Session["UserName"]), ref dbCommand);
                                objcomedit.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata", "seller_temp_khata_no='" + drow["seller_temp_khata_no"] + "',khata_no='" + Convert.ToString(drow["buyer_khata_no"]) + "',remarks='updated'", " ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and pin='" + Convert.ToString(drow["pin"]) + "' and pin1='" + Convert.ToString(drow["pin1"]) + "' and pin2='" + Convert.ToString(drow["pin2"]) + "' and pin3='" + Convert.ToString(drow["pin3"]) + "' and pin4='" + Convert.ToString(drow["pin4"]) + "' and pin5='" + Convert.ToString(drow["pin5"]) + "' and pin6='" + Convert.ToString(drow["pin6"]) + "' and pin7='" + Convert.ToString(drow["pin7"]) + "' and pin8='" + Convert.ToString(drow["pin8"]) + "' and replace(replace(fname||mname||lname,'#',' '),' ','')=replace(replace('" + Convert.ToString(drow["buyer_name"]) + "','#',' '),' ','')", Convert.ToString(Session["UserName"]), ref dbCommand);
                                objcomedit.funDeleteRecordSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller_khata", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and pin='" + Convert.ToString(drow["pin"]) + "' and pin1='" + Convert.ToString(drow["pin1"]) + "' and pin2='" + Convert.ToString(drow["pin2"]) + "' and pin3='" + Convert.ToString(drow["pin3"]) + "' and pin4='" + Convert.ToString(drow["pin4"]) + "' and pin5='" + Convert.ToString(drow["pin5"]) + "' and pin6='" + Convert.ToString(drow["pin6"]) + "' and pin7='" + Convert.ToString(drow["pin7"]) + "' and pin8='" + Convert.ToString(drow["pin8"]) + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and temp_khata_no not in (select seller_temp_khata_no from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and pin='" + Convert.ToString(drow["pin"]) + "' and pin1='" + Convert.ToString(drow["pin1"]) + "' and pin2='" + Convert.ToString(drow["pin2"]) + "' and pin3='" + Convert.ToString(drow["pin3"]) + "' and pin4='" + Convert.ToString(drow["pin4"]) + "' and pin5='" + Convert.ToString(drow["pin5"]) + "' and pin6='" + Convert.ToString(drow["pin6"]) + "' and pin7='" + Convert.ToString(drow["pin7"]) + "' and pin8='" + Convert.ToString(drow["pin8"]) + "')", Convert.ToString(Session["UserName"]), ref dbCommand);

                            }


                            if (dt != null && dt.Rows.Count > 0)
                            {
                                dbTransaction.Commit();
                                Button1.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('माहिती  साठवली  आहे.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                grdBuyerKhataNameWise.DataBind();
                                grdSellerBuyerKhataNameWise.DataBind();
                                grdSurveySellerKhataNameWise.DataBind();
                            }
                            else
                            {
                                dbTransaction.Rollback();
                                Button1.Enabled = true;
                                string popupScript = "<script language='javascript'>alert('माहिती  साठवली नाही.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                            }

                            string deal_text = "";
                            DataSet dsMutregister = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select * from " + Convert.ToString(Session["SchemaName"]) + ".mutregister where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]));
                            if (dsMutregister != null && dsMutregister.Tables[0].Rows.Count > 0)
                            {
                                if (objNoticeGen.funCheckMultipleDefineShareCase(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToInt32(dsMutregister.Tables[0].Rows[0]["ref_no2"]), Convert.ToInt32(Convert.ToString(dsMutregister.Tables[0].Rows[0]["ref_date2"]).Split(' ')[0].Substring(Convert.ToString(dsMutregister.Tables[0].Rows[0]["ref_date2"]).Split(' ')[0].Length - 4, 4)),Convert.ToString(Session["ccode"])))
                                {
                                    string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
                                    pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
                                    pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
                                    pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
                                    pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
                                    pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
                                    pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
                                    pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
                                    pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins";

                                    DataSet dsMutKharedi = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights," + pincase + " from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]));

                                    DataSet dsMutKharediSellerKhata = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select *,fname||' '||mname||' '||lname||' '||topan_name as seller_name from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]));
                                    DataSet dsMutKharediBuyerKhata = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select *,fname||' '||mname||' '||lname||' '||topan_name as buyer_name from " + Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]));

                                    if (dsMutKharedi != null && dsMutKharedi.Tables[0].Rows.Count > 0 && dsMutKharediSellerKhata != null && dsMutKharediSellerKhata.Tables[0].Rows.Count > 0 && dsMutKharediBuyerKhata != null && dsMutKharediBuyerKhata.Tables[0].Rows.Count > 0)
                                    {
                                        string mut_type = "";

                                        deal_text = " नोदीचा प्रकार:-" + Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_name"]) + "#माहिती मिळालेचा दिनांक:-" + Convert.ToString(dsMutregister.Tables[0].Rows[0]["ref_date2"]).Split(' ')[0] + "#फेरफाराचा दिनांक:-" + Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_date"]).Split(' ')[0] + "#";
                                        if (Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"]) == "1")
                                        {
                                            deal_text += "खरेदी ";
                                        }
                                        else if (Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"]) == "15")
                                        {
                                            deal_text += "हक्कसोड पत्राने ";
                                        }
                                        else if (Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"]) == "12")
                                        {
                                            deal_text += "वाटणीपत्राने ";
                                        }
                                        else if (Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"]) == "13")
                                        {
                                            deal_text += "बक्षीसपत्राने ";
                                        }

                                        foreach (DataRow dr1 in dsMutKharedi.Tables[0].Rows)
                                        {
                                            string areaUnit = "हे.आर.चौ.मी";
                                            string area_type = "लागवडीयोग्य";
                                            string khand_no = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "khand_no", "ccode   = '" + Convert.ToString(Session["ccode"]) + "' and pin =  '" + Convert.ToString(dr1["pin"]) + "' and pin1 = '" + Convert.ToString(dr1["pin1"]) + "' and pin2 = '" + Convert.ToString(dr1["pin2"]) + "' and pin3 = '" + Convert.ToString(dr1["pin3"]) + "' and pin4 = '" + Convert.ToString(dr1["pin4"]) + "' and pin5 = '" + Convert.ToString(dr1["pin5"]) + "' and pin6 = '" + Convert.ToString(dr1["pin6"]) + "' and pin7 = '" + Convert.ToString(dr1["pin7"]) + "' and pin8 = '" + Convert.ToString(dr1["pin8"]) + "'", "");

                                            if (khand_no.Equals("2"))
                                            {
                                                areaUnit = "आर.चौ.मी";
                                                area_type = "बिगरशेती";
                                            }
                                            foreach (DataRow drSeller in dsMutKharediSellerKhata.Tables[0].Select("pin='" + Convert.ToString(dr1["pin"]) + "' and pin1='" + Convert.ToString(dr1["pin1"]) + "' and pin2='" + Convert.ToString(dr1["pin2"]) + "' and pin3='" + Convert.ToString(dr1["pin3"]) + "' and pin4='" + Convert.ToString(dr1["pin4"]) + "' and pin5='" + Convert.ToString(dr1["pin5"]) + "' and pin6='" + Convert.ToString(dr1["pin6"]) + "' and pin7='" + Convert.ToString(dr1["pin7"]) + "' and pin8='" + Convert.ToString(dr1["pin8"]) + "'"))
                                            {

                                                if (Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"]) == "1")
                                                {
                                                    deal_text += "\nलिहुन देणार:- " + Convert.ToString(drSeller["seller_name"]) + "रा. " + Convert.ToString(Session["villagename"]) + "(खाता क्रमांक" + Convert.ToString(drSeller["khata_no"]) + ") यांचे गट/सर्व्हे क्रमांक" + Convert.ToString(dr1["pins"]);
                                                    deal_text += ", " + area_type + " क्षेत्र " + Convert.ToDecimal(drSeller["nave_area"]) + " " + areaUnit;
                                                    if (!khand_no.Equals("2"))
                                                    {
                                                        deal_text += " आणि पोटखराब क्षेत्र " + Convert.ToString(drSeller["nave_pot"]) + " " + areaUnit;
                                                    }
                                                    deal_text += " पैकी ";
                                                }

                                                foreach (DataRow drBuyer in dsMutKharediBuyerKhata.Tables[0].Select("pin='" + Convert.ToString(dr1["pin"]) + "' and pin1='" + Convert.ToString(dr1["pin1"]) + "' and pin2='" + Convert.ToString(dr1["pin2"]) + "' and pin3='" + Convert.ToString(dr1["pin3"]) + "' and pin4='" + Convert.ToString(dr1["pin4"]) + "' and pin5='" + Convert.ToString(dr1["pin5"]) + "' and pin6='" + Convert.ToString(dr1["pin6"]) + "' and pin7='" + Convert.ToString(dr1["pin7"]) + "' and pin8='" + Convert.ToString(dr1["pin8"]) + "' and seller_khata_no='" + Convert.ToString(drSeller["khata_no"]) + "' and seller_temp_khata_no='" + Convert.ToString(drSeller["temp_khata_no"]) + "'"))
                                                {

                                                    if (Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"]) == "1")
                                                    {
                                                        deal_text += area_type + " क्षेत्र " + Convert.ToString(drBuyer["purchase_area"]) + " " + areaUnit;
                                                        if (!khand_no.Equals("2"))
                                                        {
                                                            deal_text += " आणि पोटखराब क्षेत्र " + Convert.ToString(drBuyer["purchase_pot"]) + " " + areaUnit;
                                                        }
                                                        deal_text += " हे त्यांनी ";
                                                        if (Convert.ToString(dr1["other_rights"]) != "")
                                                            deal_text += Convert.ToString(dr1["other_rights"]) + " हक्का सह ";
                                                        deal_text += "\nलिहुन घेणार :" + Convert.ToString(drBuyer["buyer_name"]) + ", (खाता क्रमांक :-" + Convert.ToString(drBuyer["khata_no"]) + ")";
                                                        deal_text += "गट/सर्व्हे क्रमांक " + Convert.ToString(dr1["pins"]) + " " + area_type + " क्षेत्र " + Convert.ToString(drBuyer["purchase_area"]) + " " + areaUnit;
                                                        if (!khand_no.Equals("2"))
                                                        {
                                                            deal_text += " आणि पोटखराब क्षेत्र " + Convert.ToString(drBuyer["purchase_pot"]) + " " + areaUnit + "\n";
                                                        }

                                                    }

                                                }

                                            }
                                        }
                                        string SRO = "";
                                        if (Convert.ToString(dsMutregister.Tables[0].Rows[0]["ref_no1"]).Replace("'", "") != "")
                                        {
                                            SRO = obj.funReturnSingleValue("rcis_uni.form7", "sromname", "srocode   = " + Convert.ToString(dsMutregister.Tables[0].Rows[0]["ref_no1"]).Replace("'", " "), "");
                                        }
                                        deal_text += " यांना दुय्यम निंबधक  " + SRO + " जिल्हा " + Convert.ToString(Session["DistrictName"]) + " यांचेकडील " + mut_type + " दस्त क्रमांक " + Convert.ToString(dsMutregister.Tables[0].Rows[0]["ref_no2"]) + " दिनांक " + Convert.ToString(dsMutregister.Tables[0].Rows[0]["ref_date2"]).Split(' ')[0] + " प्रमाणे रक्कम रुपये " + Convert.ToString(dsMutregister.Tables[0].Rows[0]["amount"]) + " घेऊन ";

                                        if (Convert.ToString(Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"])) == "1")
                                            deal_text += "खरेदी दिली.सबब खरेदी घेणा-याचे नाव गाव नमुना नं. 7/12 वर दाखल केले.";
                                        if (Convert.ToString(Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"])) == "15")
                                            deal_text += "विनामोबदला हक्कसोड पत्र करुण दिले वरुन हक्कसोड पत्र लिहुण घेणा-याचे नाव गाव नमुना नं. 7/12 वर दाखल केले.";
                                        if (Convert.ToString(Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"])) == "12")
                                            deal_text += "वाटणीपत्राने दिलेने अपत्रक वरून वाटणीपत्राने घेणार यांचे नावे दाखल केले.";
                                        if (Convert.ToString(Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"])) == "13")
                                            deal_text += "विनामूल्य बक्षीस दिल्याने बक्षीसपत्र लिहुन घेणा-याचे नाव गाव नमुना नं. 7/12 वर दाखल केले.";
                                        if (Convert.ToString(Convert.ToString(dsMutregister.Tables[0].Rows[0]["mut_type"])) == "31")
                                            deal_text += "आदलाबदलीने दिलेने अपत्रक वरून आदलाबदलीने घेणार यांचे नावे दाखल केले.";
                                    }

                                    if (deal_text != "")
                                    {
                                        objcomedit.funUpdateValue1SevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "deal_text='" + deal_text.Replace("'", "") + "'", Convert.ToString(Session["UserName"]), " ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]));
                                    }

                                }
                            }



                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                            if (Session["UserName"] != null)
                                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }

                    }
                }
                connection.Close();
            }


            ////obj.funDeleteMutEntry(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), Convert.ToInt32(ViewState["mut_no"]), Convert.ToString(Session["UserName"]));

            //string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            //using (DbConnection connection = new NpgsqlConnection(_connectionString))
            //{
            //    connection.Open();
            //    DbTransaction dbTransaction;
            //    using (dbTransaction = connection.BeginTransaction())
            //    {
            //        DbCommand dbCommand;
            //        using (dbCommand = connection.CreateCommand())
            //        {
            //            dbCommand.Transaction = dbTransaction;
            //            dbCommand.CommandType = CommandType.StoredProcedure;
            //            try
            //            {
            //                DataBaseHandler dbHandle = new DataBaseHandler((clsUser)Session["User"]);

            //                 obj.funInsertformTable(Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_seller_khata", Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi_seller_khata", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]), ref dbCommand);
            //                obj.funInsertformTable(Convert.ToString(Session["SchemaName"]) + ".mut_kharedi_buyer_khata", Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi_buyer_khata", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]), ref dbCommand);
            //                dbTransaction.Commit();

            //            }
            //            catch (Exception ex)
            //            {
            //                dbTransaction.Rollback();
            //                ExceptionHandling excpt = new ExceptionHandling();  string error="";
            //                if (Session["UserName"] != null)
            //                      error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]),  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //                else
            //                      error = excpt.Setex(ex, Page.Request.FilePath, "Unknown",  System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //                string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            //                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

            //            }
            //        }
            //    }
            //}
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

    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr;

            dt.Columns.Add(new System.Data.DataColumn("pin", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin1", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin2", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin3", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin4", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin5", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin6", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin7", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("pin8", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("seller_khata_no", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("seller_temp_khata_no", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("seller_fullname", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("nave_totalarea", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("nave_area", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("nave_potkharaba", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("vikri_area", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("vikri_potkharaba", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("buyer_khata_no", typeof(String)));
            dt.Columns.Add(new System.Data.DataColumn("buyer_name", typeof(String)));

            foreach (GridViewRow row in grdSellerBuyerKhataNameWise.Rows)
            {


                Label txt_vikri_area = (Label)row.FindControl("lbl_Vikri_area");
                Label txt_purchase_area = (Label)row.FindControl("lbl_purchase_area");
                Label txt_akarni = (Label)row.FindControl("lbl_akarni");
                Label lbl_seller_khata_no = (Label)row.FindControl("lblSellerKhataNo");
                Label txt_seller_temp_khata_no = (Label)row.FindControl("lblSellerTempKhataNo");
                Label txt_buyer_khata_notemp = (Label)row.FindControl("lblbuyer_khata_notemp");
                Label txt_buyer_khata_no = (Label)row.FindControl("lblbuyer_khata_no");
                Label lbl_buyer_khata_no = (Label)row.FindControl("lblbuyer_khata_no");
                Label lbl_pins = (Label)row.FindControl("lblPins");
                Label lbl_seller_name = (Label)row.FindControl("lblSellerName");
                Label lbl_nave_potkharaba = (Label)row.FindControl("lbl_nave_potkharaba");
                Label txt_vikri_potkharaba = (Label)row.FindControl("lbl_Vikri_potkharaba");
                Label txt_buyer_potkharaba = (Label)row.FindControl("lbl_purchase_potkharaba");
                Label lbl_total_area = (Label)row.FindControl("lbl_Nave_totalArea");
                Label txt_nave_area = (Label)row.FindControl("lbl_Nave_area");
                Label txt_nave_potkharaba = (Label)row.FindControl("lbl_nave_potkharaba");
                Label lbl_buyer_name = (Label)row.FindControl("lblBuyerName");



                dr = dt.NewRow();
                int cnt = 0;
                foreach (string i in lbl_pins.Text.Split('/'))
                {
                    dr[cnt] = i;
                    cnt++;
                }
                dr["seller_khata_no"] = lbl_seller_khata_no.Text;
                dr["seller_temp_khata_no"] = txt_seller_temp_khata_no.Text;
                dr["seller_fullname"] = lbl_seller_name.Text;
                dr["nave_totalarea"] = lbl_seller_name.Text;
                dr["nave_area"] = txt_nave_area.Text;
                dr["nave_potkharaba"] = lbl_nave_potkharaba.Text;
                dr["vikri_area"] = txt_purchase_area.Text;
                dr["vikri_potkharaba"] = txt_buyer_potkharaba.Text;
                dr["buyer_khata_no"] = Convert.ToString(txt_buyer_khata_notemp.Text + txt_buyer_khata_no.Text).Trim();
                dr["buyer_name"] = lbl_buyer_name.Text;

                dt.Rows.Add(dr);
            }

            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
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
                        dbCommand.CommandType = CommandType.StoredProcedure;
                        try
                        {
                            //DataBaseHandler dbHandle = new DataBaseHandler((clsUser)Session["User"]);

                            foreach (DataRow drow in dt.Rows)
                            {

                                objcomedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi_seller_khata", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + "  and nave_area=0 and nave_pot=0");

                                objcomedit.funUpdateValue_verify(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi_seller_khata", "temp_khata_no='" + drow["seller_temp_khata_no"] + "'", " ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and pin='" + Convert.ToString(drow["pin"]) + "' and pin1='" + Convert.ToString(drow["pin1"]) + "' and pin2='" + Convert.ToString(drow["pin2"]) + "' and pin3='" + Convert.ToString(drow["pin3"]) + "' and pin4='" + Convert.ToString(drow["pin4"]) + "' and pin5='" + Convert.ToString(drow["pin5"]) + "' and pin6='" + Convert.ToString(drow["pin6"]) + "' and pin7='" + Convert.ToString(drow["pin7"]) + "' and pin8='" + Convert.ToString(drow["pin8"]) + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and replace(replace(fname||mname||lname,'#',' '),' ','')=replace(replace('" + Convert.ToString(drow["seller_fullname"]) + "','#',' '),' ','')", ref dbCommand);
                                objcomedit.funUpdateValue_verify(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi_buyer_khata", "seller_temp_khata_no='" + drow["seller_temp_khata_no"] + "',khata_no='" + Convert.ToString(drow["buyer_khata_no"]) + "'", " ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and pin='" + Convert.ToString(drow["pin"]) + "' and pin1='" + Convert.ToString(drow["pin1"]) + "' and pin2='" + Convert.ToString(drow["pin2"]) + "' and pin3='" + Convert.ToString(drow["pin3"]) + "' and pin4='" + Convert.ToString(drow["pin4"]) + "' and pin5='" + Convert.ToString(drow["pin5"]) + "' and pin6='" + Convert.ToString(drow["pin6"]) + "' and pin7='" + Convert.ToString(drow["pin7"]) + "' and pin8='" + Convert.ToString(drow["pin8"]) + "' and replace(replace(fname||mname||lname,'#',' '),' ','')=replace(replace('" + Convert.ToString(drow["buyer_name"]) + "','#',' '),' ','')", ref dbCommand);

                                objcomedit.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi_seller_khata", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and pin='" + Convert.ToString(drow["pin"]) + "' and pin1='" + Convert.ToString(drow["pin1"]) + "' and pin2='" + Convert.ToString(drow["pin2"]) + "' and pin3='" + Convert.ToString(drow["pin3"]) + "' and pin4='" + Convert.ToString(drow["pin4"]) + "' and pin5='" + Convert.ToString(drow["pin5"]) + "' and pin6='" + Convert.ToString(drow["pin6"]) + "' and pin7='" + Convert.ToString(drow["pin7"]) + "' and pin8='" + Convert.ToString(drow["pin8"]) + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and temp_khata_no not in (select seller_temp_khata_no from " + Convert.ToString(Session["SchemaName"]) + ".verify_mut_kharedi_buyer_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(ViewState["mut_no"]) + " and pin='" + Convert.ToString(drow["pin"]) + "' and pin1='" + Convert.ToString(drow["pin1"]) + "' and pin2='" + Convert.ToString(drow["pin2"]) + "' and pin3='" + Convert.ToString(drow["pin3"]) + "' and pin4='" + Convert.ToString(drow["pin4"]) + "' and pin5='" + Convert.ToString(drow["pin5"]) + "' and pin6='" + Convert.ToString(drow["pin6"]) + "' and pin7='" + Convert.ToString(drow["pin7"]) + "' and pin8='" + Convert.ToString(drow["pin8"]) + "')", ref dbCommand);

                                Session["pin"] = Convert.ToString(drow["pin"]);
                                Session["pin1"] = Convert.ToString(drow["pin1"]);
                                Session["pin2"] = Convert.ToString(drow["pin2"]);
                                Session["pin3"] = Convert.ToString(drow["pin3"]);
                                Session["pin4"] = Convert.ToString(drow["pin4"]);
                                Session["pin5"] = Convert.ToString(drow["pin5"]);
                                Session["pin6"] = Convert.ToString(drow["pin6"]);
                                Session["pin7"] = Convert.ToString(drow["pin7"]);
                                Session["pin8"] = Convert.ToString(drow["pin8"]);

                            }




                            dbTransaction.Commit();
                            Button1.Enabled = true;
                            //string popupScript = "<script language='javascript'>alert('माहिती  साठवली  आहे.');</script>";
                            // ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);


                            // grdBuyerKhataNameWise.DataBind();
                            // grdSellerBuyerKhataNameWise.DataBind();
                            // grdSurveySellerKhataNameWise.DataBind();
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                            if (Session["UserName"] != null)
                                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        }

                    }
                }
                connection.Close();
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

        //Session["reportType"] = "PREVIEW";
        //objCertify kharedi = new objCertify();
        //kharedi.Database = Convert.ToString(Session["DataBaseName"]);
        //kharedi.Schema = Convert.ToString(Session["SchemaName"]);
        //kharedi.ReportType = "CRYSTALHTML";
        //kharedi.Ccode = Convert.ToString(Session["ccode"]);
        //kharedi.Pin = (string)Session["pin"]; ;
        //kharedi.Pin1 = (string)Session["pin1"];
        //kharedi.Pin2 = (string)Session["pin2"];
        //kharedi.Pin3 = (string)Session["pin3"];
        //kharedi.Pin4 = (string)Session["pin4"];
        //kharedi.Pin5 = (string)Session["pin5"];
        //kharedi.Pin6 = (string)Session["pin6"];
        //kharedi.Pin7 = (string)Session["pin7"];
        //kharedi.Pin8 = (string)Session["pin8"];
        //kharedi.Val = Convert.ToString(ViewState["mut_no"]);
        //Session["Type"] = "Pre";      

        string popupwindow = "<script language='javascript'>window.open('utility_kharedi_preview.aspx'); </Script>";
        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupwindow);



    }
    protected void grdSurveySellerKhataNameWise_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int i = Convert.ToInt32(e.CommandArgument);
        GridViewRow row = grdSurveySellerKhataNameWise.Rows[i];
        string pins = ((Label)row.FindControl("lblpins")).Text;
        Session["pin"] = "";
        Session["pin1"] = "";
        Session["pin2"] = "";
        Session["pin3"] = "";
        Session["pin4"] = "";
        Session["pin5"] = "";
        Session["pin6"] = "";
        Session["pin7"] = "";
        Session["pin8"] = "";
        Session["reportType"] = "";
        int j = 0;
        foreach (string str in pins.Split('/'))
        {
            if (j == 0)
            {
                Session["pin"] = str;

            }
            else
            {
                Session["pin" + j] = str;

            }
            j++;

        }

        if (e.CommandName == "7/12")
        {
            ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('{0}');</script>", "repo_pg712.aspx"));
        }
    }
   
}