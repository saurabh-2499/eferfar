using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using NpgsqlTypes;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Security.Cryptography;

public partial class utility_pg32G_mutation : System.Web.UI.Page
{

    clscommonfun con;
    clsCommonFunction obj;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        con = new clscommonfun((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने भूधारणा बदलणे, अनुषंगिक भोगवटा आणि इतर अधिकारात दुरुस्ती करणे";
    }
  
    protected void btnSearchMutNo_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtMutNo.Text.Trim() !=  string.Empty && Convert.ToInt32(txtMutNo.Text) != 0)
            {
                int mutTypeCheck = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mutregister", "distinct Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_status_code=1 and mut_type=74 and mut_no = '"+txtMutNo.Text.Trim()+"' ", "");
                if(mutTypeCheck == 0)
                {
                  
                    string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
                btnSave.Visible = true;
                btnSave.Enabled = true;
                txtMutNo.Enabled = false;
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.Form["confirm_value"] != "notOk")
            {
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
                                

                                        int mkcnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'","");
                                        if (mkcnt > 0)
                                        {
                                             DataTable vmkdt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  "+ (string)Session["SchemaName"] + ".mut_kharedi"+" where  ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "' )  ","");
                                             if ( vmkdt.Rows.Count > 0)
                                            {
                                                con.funUpdateValueSevarthID((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi", "pin='" + Convert.ToString(vmkdt.Rows[0]["pin"]) + "' , pin1 ='" + Convert.ToString(vmkdt.Rows[0]["pin1"]) + "' , pin2 ='" + Convert.ToString(vmkdt.Rows[0]["pin2"]) + "'  , pin3= '" + Convert.ToString(vmkdt.Rows[0]["pin3"]) + "' , pin4 ='" + Convert.ToString(vmkdt.Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(vmkdt.Rows[0]["pin5"]) + "'  , pin6 ='" + Convert.ToString(vmkdt.Rows[0]["pin6"]) + "'  , pin7='" + Convert.ToString(vmkdt.Rows[0]["pin7"]) + "'  , pin8='" + Convert.ToString(vmkdt.Rows[0]["pin8"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            }
                                        }

                                        int mkscnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi_seller", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'","");
                                        if (mkscnt== 0)
                                        {
                                            DataTable vmksdt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_seller", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'","");
                                            if (vmksdt.Rows.Count > 0)
                                            {
                                                con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".mut_kharedi_seller", "ccode, mut_no, seller_name, seller_khata_no, seller_area_h, seller_usrno,fname, mname, lname, topan_name, pin, pin1, pin2, pin3, pin4,pin5, pin6, pin7, pin8, seller_area_culti, seller_area_pot, seller_area_pot2, judi, seller_anne, seller_pai, remark, usrno, seller_area_tot, anne, pai, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar,jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment", "ccode, mut_no, seller_name, seller_khata_no, seller_area_h, seller_usrno,fname, mname, lname, topan_name, pin, pin1, pin2, pin3, pin4,pin5, pin6, pin7, pin8, seller_area_culti, seller_area_pot, seller_area_pot2, judi, seller_anne, seller_pai, remark, usrno, seller_area_tot, anne, pai, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar,jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment","ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'", (string)Session["SchemaName"] + ".verify_mut_kharedi_seller", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            }
                                        }

                                        int mkbcnt = con.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'","");
                                        if (mkbcnt == 0)
                                        {
                                            DataTable vmkbdt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".verify_mut_kharedi_buyer", "distinct *", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'","");
                                            if (vmkbdt.Rows.Count > 0)
                                            {
                                                con.funPopulateValueSevarthID((string)Session["SchemaName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", " ccode, mut_no, buyer_fname, buyer_mname, buyer_lname, buyer_topan_name, buyer_area_culti, buyer_area_pot, buyer_area_pot2, judi, buyer_khata_no,buyer_userno, buyer_khata_type, buyer_age, buyer_relation, buyer_apk,buyer_true, byuer_doc_type1, byuer_doc_type2, address, fname,mname, lname, topan_name, usrno, buyer_doc_type1, buyer_doc_type2,khata_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,buyer_area_tot, buyer_anne, buyer_pai, buyer_name, tenure_code,tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h,bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h,na_assessment", " ccode, mut_no, buyer_fname, buyer_mname, buyer_lname, buyer_topan_name, buyer_area_culti, buyer_area_pot, buyer_area_pot2, judi, buyer_khata_no,buyer_userno, buyer_khata_type, buyer_age, buyer_relation, buyer_apk,buyer_true, byuer_doc_type1, byuer_doc_type2, address, fname,mname, lname, topan_name, usrno, buyer_doc_type1, buyer_doc_type2,khata_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,buyer_area_tot, buyer_anne, buyer_pai, buyer_name, tenure_code,tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h,bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h,na_assessment", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_no='" + Convert.ToInt32(txtMutNo.Text.Trim()) + "'", (string)Session["SchemaName"] + ".verify_mut_kharedi_buyer", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            }
                                        }

                                       
                                        string popupScript = "<script language='javascript'>alert('माहिती साठवली .');</script>";
                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                                        dbTransaction.Commit();

                                        Session["survey"] = string.Empty;
                                        Session["transno"] = string.Empty;
                                        
                                        txtMutNo.Enabled = true;
                                        txtMutNo.Text = string.Empty;
                                        btnSave.Visible = false;
                                        btnSave.Enabled = false;

                            }
                            catch (Exception ex)
                            {
                                ExceptionHandling excpt = new ExceptionHandling();
                                if (Session["UserName"] != null)
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                else
                                    Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                                string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            }
                        }
                    }
                    connection.Close();
                }
            }


            Session["pin"] = string.Empty;
            Session["pin1"] = string.Empty;
            Session["pin2"] = string.Empty;
            Session["pin3"] = string.Empty;
            Session["pin4"] = string.Empty;
            Session["pin5"] = string.Empty;
            Session["pin6"] = string.Empty;
            Session["pin7"] = string.Empty;
            Session["pin8"] = string.Empty;





            lblSelectedSnDisp.Visible = false;
            lblSelectedSn.Visible = false;
            lblSelectedSn.Text = string.Empty;
           
            btnSave.Enabled = false;
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnBacktoOptions_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("utility_pgris.aspx", false);
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}