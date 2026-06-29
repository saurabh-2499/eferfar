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

public partial class utility_order133 : System.Web.UI.Page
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
        if (!Page.IsPostBack)
        {
            if (Convert.ToString(Session["ccode"]) == string.Empty)
            {
                string popupScript = "<script language='javascript'>alert('कृपया गाव निवडणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }

            Cache[Page.Request.FilePath + "page_heading"] = "बंद ७/१२ दुरुस्ती";
        }
    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
        try
        {
            gdvSurveySearch.DataSource = null;
            gdvSurveySearch.DataBind();
            gdvSurveySearch.Visible = false;
          
            gdvSurveySearch.Focus();
           
            if (txtsurvey.Text != "")
            {
                bindsurve();
            }
            else
            {
                string popupScript = "<script language='javascript'>alert('सर्व्हे क्रमांक भरणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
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
   
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            Session["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
            Session["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            Session["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            Session["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            Session["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            Session["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            Session["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            Session["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            Session["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;
            Session["sn_mutno"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn9")).Text;
            Session["sn_sevarthid"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn10")).Text;

           
            string pins = Session["pin"] + "/" + Session["pin1"] + "/" + Session["pin2"] + "/" + Session["pin3"] + "/" + Session["pin4"] + "/" + Session["pin5"] + "/" + Session["pin6"] + "/" + Session["pin7"] + "/" + Session["pin8"];
            pins = pins.Trim('/');


            # region[--survey in Ah-1 allready--]


              int oldmutno = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey_revert", " distinct old_mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no='" + Convert.ToInt32(Session["sn_mutno"]) + "' ", "");

              if (oldmutno == 0)
              {
                 oldmutno = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", " distinct mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no='" + Convert.ToInt32(Session["sn_mutno"]) + "' ", "");
              }

                  string imaginary_mut_no_flag = con.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + (string)Session["ccode"] + "'", "");
                  string imaginary_mut_no = "100000";
                  if (Convert.ToBoolean(imaginary_mut_no_flag))
                  {
                      imaginary_mut_no = "100000";
                  }
                  else
                  {
                      imaginary_mut_no = "5000000";
                  }



                  int rpt1_flag = 0;
                  DataSet f7_area = con.funReturnDataSet(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area a," + Convert.ToString(Session["SchemaName"]) + ".form7 b", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h", "a.ccode='" + (string)Session["ccode"] + "' and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(Session["pin"]) + "' and a.pin1='" + Convert.ToString(Session["pin1"]) + "' and a.pin2='" + Convert.ToString(Session["pin2"]) + "' and a.pin3='" + Convert.ToString(Session["pin3"]) + "' and a.pin4='" + Convert.ToString(Session["pin4"]) + "' and a.pin5='" + Convert.ToString(Session["pin5"]) + "' and a.pin6='" + Convert.ToString(Session["pin6"]) + "' and a.pin7='" + Convert.ToString(Session["pin7"]) + "' and a.pin8='" + Convert.ToString(Session["pin8"]) + "' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + (string)Session["ccode"] + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
                  DataSet f7_khata = con.funReturnDataSet(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + (string)Session["ccode"] + "' and a.pin='" + Convert.ToString(Session["pin"]) + "' and a.pin1='" + Convert.ToString(Session["pin1"]) + "' and a.pin2='" + Convert.ToString(Session["pin2"]) + "' and a.pin3='" + Convert.ToString(Session["pin3"]) + "' and a.pin4='" + Convert.ToString(Session["pin4"]) + "' and a.pin5='" + Convert.ToString(Session["pin5"]) + "' and a.pin6='" + Convert.ToString(Session["pin6"]) + "' and a.pin7='" + Convert.ToString(Session["pin7"]) + "' and a.pin8='" + Convert.ToString(Session["pin8"]) + "' and  mut_no <=" + imaginary_mut_no + " and a.marked='Y' and a.mut_no='" + Convert.ToInt32(oldmutno) + "'  and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + (string)Session["ccode"] + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");

                  if (f7_area == null || f7_khata == null || f7_area.Tables[0].Rows.Count == 0 || f7_khata.Tables[0].Rows.Count == 0)
                  {

                      if (f7_area == null && f7_khata == null)
                      {
                          rpt1_flag = 0;
                      }
                      else if (f7_area != null && f7_khata != null && f7_area.Tables[0].Rows.Count == 0 && f7_khata.Tables[0].Rows.Count == 0)
                      {
                          rpt1_flag = 0;
                      }
                      else
                      {
                          rpt1_flag = 1;
                      }
                  }
                  else
                  {
                      for (int i = 0; i < f7_area.Tables[0].Rows.Count; i++)
                      {
                          #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
                          if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
                          {
                              if ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) != Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"])) && ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]))))
                              {

                                  rpt1_flag = 1;

                              }
                          }
                          #endregion

                          #region [---CASE 2 : Potkharaba is non zero in form7_khata and non zero in form7_area]
                          if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) != "0.0000")
                          {
                              if ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])))
                              {
                                  rpt1_flag = 1;
                              }
                          }
                          #endregion
                      }

                  }
                  if (rpt1_flag == 1)
                  {
                      Session["rpt1_flag_ah_f7_area"] = f7_area;
                      Session["rpt1_flag_ah_f7_khata"] = f7_khata;

                      Session["rpt1_flag_ah"] = "true";
                  }
            #endregion[-----End of survey in Ah-1 allready-----]

                  if (Session["rpt1_flag_ah"] == "true")
                  {
                      lblSelectedSnDisp.Visible = true;
                      lblSelectedSn.Visible = true;
                      lblSelectedSn.Text = pins;

                      txtsurvey.Enabled = false;
                      txtsurvey.Text = string.Empty;
                      btnSearchSurveyNo.Enabled = false;
                      gdvSurveySearch.DataSource = null;
                      gdvSurveySearch.DataBind();
                      gdvSurveySearch.Visible = false;

                      btnSave.Visible = true;
                  }
                  else
                  {
                      string popupScript = "<script language='javascript'>alert('गावातील सदर सर्व्हे क्रमांक " + txtsurvey.Text.Trim() + " हा  उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                      ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                      return;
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

    public void bindsurve()
    {
        try
        {
            DataSet ds1 = new DataSet();
            DataSet ds2 = new DataSet();

            //# region[--survey in Ah-1 allready--]

            //string imaginary_mut_no_flag = con.funReturnSingleValue(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + (string)Session["ccode"] + "'", "");
            //string imaginary_mut_no = "100000";
            //if (Convert.ToBoolean(imaginary_mut_no_flag))
            //{
            //    imaginary_mut_no = "100000";
            //}
            //else
            //{
            //    imaginary_mut_no = "5000000";
            //}



            //int rpt1_flag = 0;
            //DataSet f7_area = con.funReturnDataSet(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area a," + Convert.ToString(Session["SchemaName"]) + ".form7 b", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h", "a.ccode='" + (string)Session["ccode"] + "' and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(Session["pin"]) + "' and a.pin1='" + Convert.ToString(Session["pin1"]) + "' and a.pin2='" + Convert.ToString(Session["pin2"]) + "' and a.pin3='" + Convert.ToString(Session["pin3"]) + "' and a.pin4='" + Convert.ToString(Session["pin4"]) + "' and a.pin5='" + Convert.ToString(Session["pin5"]) + "' and a.pin6='" + Convert.ToString(Session["pin6"]) + "' and a.pin7='" + Convert.ToString(Session["pin7"]) + "' and a.pin8='" + Convert.ToString(Session["pin8"]) + "' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + (string)Session["ccode"] + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
            //DataSet f7_khata = con.funReturnDataSet(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + (string)Session["ccode"] + "' and a.marked<>'Y' and a.pin='" + Convert.ToString(Session["pin"]) + "' and a.pin1='" + Convert.ToString(Session["pin1"]) + "' and a.pin2='" + Convert.ToString(Session["pin2"]) + "' and a.pin3='" + Convert.ToString(Session["pin3"]) + "' and a.pin4='" + Convert.ToString(Session["pin4"]) + "' and a.pin5='" + Convert.ToString(Session["pin5"]) + "' and a.pin6='" + Convert.ToString(Session["pin6"]) + "' and a.pin7='" + Convert.ToString(Session["pin7"]) + "' and a.pin8='" + Convert.ToString(Session["pin8"]) + "' and  mut_no <=" + imaginary_mut_no + " and a.marked<>'Y'  and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + (string)Session["ccode"] + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");

            //if (f7_area == null || f7_khata == null || f7_area.Tables[0].Rows.Count == 0 || f7_khata.Tables[0].Rows.Count == 0)
            //{

            //    if (f7_area == null && f7_khata == null)
            //    {
            //        rpt1_flag = 0;
            //    }
            //    else if (f7_area != null && f7_khata != null && f7_area.Tables[0].Rows.Count == 0 && f7_khata.Tables[0].Rows.Count == 0)
            //    {
            //        rpt1_flag = 0;
            //    }
            //    else
            //    {
            //        rpt1_flag = 1;
            //    }
            //}
            //else
            //{
            //    for (int i = 0; i < f7_area.Tables[0].Rows.Count; i++)
            //    {
            //        #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
            //        if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
            //        {
            //            if ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) != Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"])) && ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]))))
            //            {

            //                rpt1_flag = 1;

            //            }
            //        }
            //        #endregion

            //        #region [---CASE 2 : Potkharaba is non zero in form7_khata and non zero in form7_area]
            //        if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) != "0.0000")
            //        {
            //            if ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])))
            //            {
            //                rpt1_flag = 1;
            //            }
            //        }
            //        #endregion
            //    }

            //}
            //if (rpt1_flag == 1)
            //{
            //    Session["rpt1_flag_ah_f7_area"] = f7_area;
            //    Session["rpt1_flag_ah_f7_khata"] = f7_khata;

            //    Session["rpt1_flag_ah"] = "true";
            //}
            //#endregion[-----End of survey in Ah-1 allready-----]

            //if (Session["rpt1_flag_ah"] == "true")
            //{
                //// ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey_revert n," + (string)Session["SchemaName"] + ".mutregister m", "distinct newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,n.mut_no,talathi_sevarthid", "n.ccode ='" + Convert.ToString(Session["ccode"]) + "' and n.ccode=m.ccode  and   newpin ='" + txtsurvey.Text + "' and  n.circle_remark='Certify' and n.mut_no>0 and n.mut_no=m.mut_no and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,n.mut_no)  in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,r.mut_no from  " + (string)Session["SchemaName"] + ".mut_kharedi k ,   " + (string)Session["SchemaName"] + ".mutregister r where  k.ccode ='" + Convert.ToString(Session["ccode"]) + "' and k.ccode=r.ccode and k.mut_no=r.mut_no and mut_type=133  ) ", "");
                ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey_revert n," + (string)Session["SchemaName"] + ".mutregister m", "distinct newpin pin,newpin1 pin1,newpin2 pin2,newpin3 pin3 ,newpin4 pin4,newpin5 pin5,newpin6 pin6,newpin7 pin7,newpin8 pin8,n.mut_no,talathi_sevarthid", "n.ccode ='" + Convert.ToString(Session["ccode"]) + "' and n.ccode=m.ccode  and   newpin ='" + txtsurvey.Text + "' and  n.circle_remark='Certify' and n.mut_no>0 and n.mut_no=m.mut_no and (newpin,newpin1,newpin2,newpin3,newpin4,newpin5,newpin6,newpin7,newpin8,n.mut_no)  in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,r.mut_no from  " + (string)Session["SchemaName"] + ".mut_kharedi k ,   " + (string)Session["SchemaName"] + ".mutregister r where  k.ccode ='" + Convert.ToString(Session["ccode"]) + "' and k.ccode=r.ccode and k.mut_no=r.mut_no and mut_type=133  ) ", "");
                //18-06-2025
                if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0)
                {
                    gdvSurveySearch.Visible = true;
                    pnlSurveySelection.Visible = true;
                    Session["ds_survey3"] = ds1;
                }
                else if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
                {
                    //// ds2 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey n," + (string)Session["SchemaName"] + ".mutregister m", "distinct oldpin pin ,oldpin1 pin1,oldpin2 pin2,oldpin3 pin3,oldpin4 pin4,oldpin5 pin5,oldpin6 pin6,oldpin7 pin7,oldpin8 pin8,n.mut_no,talathi_sevarthid", "n.ccode ='" + Convert.ToString(Session["ccode"]) + "' and n.ccode=m.ccode  and   oldpin ='" + txtsurvey.Text + "' and n.mut_no>0 and n.mut_no=m.mut_no and (oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,n.mut_no)  in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,r.mut_no from  " + (string)Session["SchemaName"] + ".mut_kharedi k ," + (string)Session["SchemaName"] + ".mutregister r where  k.ccode ='" + Convert.ToString(Session["ccode"]) + "' and k.ccode=r.ccode and k.mut_no=r.mut_no and mut_type=118 ) ", "");
                    ds2 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey n," + (string)Session["SchemaName"] + ".mutregister m", "distinct oldpin pin ,oldpin1 pin1,oldpin2 pin2,oldpin3 pin3,oldpin4 pin4,oldpin5 pin5,oldpin6 pin6,oldpin7 pin7,oldpin8 pin8,n.mut_no,talathi_sevarthid", "n.ccode ='" + Convert.ToString(Session["ccode"]) + "' and n.ccode=m.ccode  and   oldpin ='" + txtsurvey.Text + "' and n.mut_no>0 and n.mut_no=m.mut_no and (oldpin,oldpin1,oldpin2,oldpin3,oldpin4,oldpin5,oldpin6,oldpin7,oldpin8,n.mut_no)  in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,r.mut_no from  " + (string)Session["SchemaName"] + ".mut_kharedi k ," + (string)Session["SchemaName"] + ".mutregister r where  k.ccode ='" + Convert.ToString(Session["ccode"]) + "' and k.ccode=r.ccode and k.mut_no=r.mut_no and mut_type=118 ) ", "");
                    if (ds2 != null && ds2.Tables.Count > 0 && ds2.Tables[0].Rows.Count > 0)
                    {
                        gdvSurveySearch.Visible = true;
                        pnlSurveySelection.Visible = true;
                        Session["ds_survey2"] = ds2;
                    }
                    else if (ds2 != null && ds2.Tables.Count > 0 && ds2.Tables[0].Rows.Count == 0)
                    {
                        string popupScript = "<script language='javascript'>alert('गावातील सदर सर्व्हे क्रमांक " + txtsurvey.Text.Trim() + " हा  उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                        return;
                    }

                }
            ////}
            ////else
            ////{
            ////    string popupScript = "<script language='javascript'>alert('गावातील सदर सर्व्हे क्रमांक " + txtsurvey.Text.Trim() + " हा  उपलब्ध नाही याची नोंद घ्यावी.');</script>";
            ////    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            ////    return;
            ////}
                    
                       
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
                                if (Session["ds_survey3"] != null)
                                {
                                    int oldmutno = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey_revert", " distinct old_mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no='" + Convert.ToInt32(Session["sn_mutno"]) + "' ", "");

                                    if (oldmutno > 0)
                                    {
                                        DataTable dt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and mut_no='" + Convert.ToInt32(oldmutno) + "' ", "");
                                        if (dt != null && dt.Rows.Count > 0)
                                        {
                                            DataTable dta = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area_audit", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' ", " timestatus limit 2");
                                            if (dta != null && dta.Rows.Count > 0)
                                            {
                                                if ((Convert.ToInt32(dta.Rows[1]["mut_no"]) == Convert.ToInt32(dta.Rows[0]["old_mut_no"])) && Convert.ToInt32(dta.Rows[0]["mut_no"]) == oldmutno)
                                                {

                                                    if ((Convert.ToDecimal(dta.Rows[0]["jirayat_area_h"]) != Convert.ToDecimal(dta.Rows[1]["jirayat_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["bagayat_area_h"]) != Convert.ToDecimal(dta.Rows[1]["bagayat_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["tari_area_h"]) != Convert.ToDecimal(dta.Rows[1]["tari_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["varkas_area_h"]) != Convert.ToDecimal(dta.Rows[1]["varkas_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["itar_area_h"]) != Convert.ToDecimal(dta.Rows[1]["itar_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["net_culti_area_h"]) != Convert.ToDecimal(dta.Rows[1]["net_culti_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["potkharaba_a_h"]) != Convert.ToDecimal(dta.Rows[1]["potkharaba_a_h"])) || (Convert.ToDecimal(dta.Rows[0]["potkharaba_b_h"]) != Convert.ToDecimal(dta.Rows[1]["potkharaba_b_h"])) || (Convert.ToDecimal(dta.Rows[0]["na_area_h"]) != Convert.ToDecimal(dta.Rows[1]["na_area_h"])))
                                                    {
                                                        con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area", "jirayat_area_h='" + Convert.ToDecimal(dta.Rows[0]["jirayat_area_h"]) + "', bagayat_area_h= '" + Convert.ToDecimal(dta.Rows[0]["bagayat_area_h"]) + "', tari_area_h='" + Convert.ToDecimal(dta.Rows[0]["tari_area_h"]) + "', varkas_area_h= '" + Convert.ToDecimal(dta.Rows[0]["varkas_area_h"]) + "' , itar_area_h='" + Convert.ToDecimal(dta.Rows[0]["itar_area_h"]) + "', net_culti_area_h= '" + Convert.ToDecimal(dta.Rows[0]["net_culti_area_h"]) + "' , potkharaba_a_h= '" + Convert.ToDecimal(dta.Rows[0]["potkharaba_a_h"]) + "' , potkharaba_b_h='" + Convert.ToDecimal(dta.Rows[0]["potkharaba_b_h"]) + "' , na_area_h= '" + Convert.ToDecimal(dta.Rows[0]["na_area_h"]) + "' ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and mut_no='" + Convert.ToInt32(Session["sn_mutno"]) + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                        dbTransaction.Commit();
                                                        string popupScript1 = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
                                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                                                    }
                                                }

                                            }
                                        }
                                    }
                                }
                                else if (Session["ds_survey2"] != null)
                                {

                                    
                                    
                                    
                                    
                                    
                                    
                                    
                                    int oldmutno = obj.funReturnSingleValueInt((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".tbl_closesurveyopennewsurvey", " distinct mut_no", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and mut_no='" + Convert.ToInt32(Session["sn_mutno"]) + "' ", "");

                                    if (oldmutno > 0)
                                    {
                                        DataTable dt = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and mut_no='" + Convert.ToInt32(oldmutno) + "' ", "");
                                        if (dt != null && dt.Rows.Count > 0)
                                        {
                                            DataTable dta = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area_audit", "*", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' ", " timestatus limit 2");
                                            if (dta != null && dta.Rows.Count > 0)
                                            {
                                              ////  if ((Convert.ToInt32(dta.Rows[1]["mut_no"]) == Convert.ToInt32(dta.Rows[0]["old_mut_no"])) && Convert.ToInt32(dta.Rows[0]["mut_no"]) == oldmutno)
                                                if ((Convert.ToInt32(dta.Rows[1]["mut_no"]) == Convert.ToInt32(dta.Rows[0]["old_mut_no"])) && Convert.ToInt32(dta.Rows[0]["mut_no"]) == oldmutno)
                                                {

                                                    if ((Convert.ToDecimal(dta.Rows[0]["jirayat_area_h"]) != Convert.ToDecimal(dta.Rows[1]["jirayat_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["bagayat_area_h"]) != Convert.ToDecimal(dta.Rows[1]["bagayat_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["tari_area_h"]) != Convert.ToDecimal(dta.Rows[1]["tari_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["varkas_area_h"]) != Convert.ToDecimal(dta.Rows[1]["varkas_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["itar_area_h"]) != Convert.ToDecimal(dta.Rows[1]["itar_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["net_culti_area_h"]) != Convert.ToDecimal(dta.Rows[1]["net_culti_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["potkharaba_a_h"]) != Convert.ToDecimal(dta.Rows[1]["potkharaba_a_h"])) || (Convert.ToDecimal(dta.Rows[0]["potkharaba_b_h"]) != Convert.ToDecimal(dta.Rows[1]["potkharaba_b_h"])) || (Convert.ToDecimal(dta.Rows[0]["na_area_h"]) != Convert.ToDecimal(dta.Rows[1]["na_area_h"])))
                                                    {
                                                     ////   con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area", "jirayat_area_h='" + Convert.ToDecimal(dta.Rows[0]["jirayat_area_h"]) + "', bagayat_area_h= '" + Convert.ToDecimal(dta.Rows[0]["bagayat_area_h"]) + "', tari_area_h='" + Convert.ToDecimal(dta.Rows[0]["tari_area_h"]) + "', varkas_area_h= '" + Convert.ToDecimal(dta.Rows[0]["varkas_area_h"]) + "' , itar_area_h='" + Convert.ToDecimal(dta.Rows[0]["itar_area_h"]) + "', net_culti_area_h= '" + Convert.ToDecimal(dta.Rows[0]["net_culti_area_h"]) + "' , potkharaba_a_h= '" + Convert.ToDecimal(dta.Rows[0]["potkharaba_a_h"]) + "' , potkharaba_b_h='" + Convert.ToDecimal(dta.Rows[0]["potkharaba_b_h"]) + "' , na_area_h= '" + Convert.ToDecimal(dta.Rows[0]["na_area_h"]) + "' ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and mut_no='" + Convert.ToInt32(Session["sn_mutno"]) + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                        con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area", "jirayat_area_h='" + Convert.ToDecimal(dta.Rows[1]["jirayat_area_h"]) + "', bagayat_area_h= '" + Convert.ToDecimal(dta.Rows[1]["bagayat_area_h"]) + "', tari_area_h='" + Convert.ToDecimal(dta.Rows[1]["tari_area_h"]) + "', varkas_area_h= '" + Convert.ToDecimal(dta.Rows[1]["varkas_area_h"]) + "' , itar_area_h='" + Convert.ToDecimal(dta.Rows[1]["itar_area_h"]) + "', net_culti_area_h= '" + Convert.ToDecimal(dta.Rows[1]["net_culti_area_h"]) + "' , potkharaba_a_h= '" + Convert.ToDecimal(dta.Rows[1]["potkharaba_a_h"]) + "' , potkharaba_b_h='" + Convert.ToDecimal(dta.Rows[1]["potkharaba_b_h"]) + "' , na_area_h= '" + Convert.ToDecimal(dta.Rows[1]["na_area_h"]) + "' ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and mut_no='" + Convert.ToInt32(Session["sn_mutno"]) + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                        dbTransaction.Commit();
                                                        string popupScript1 = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
                                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                                                    }
                                                }
                                                else if ((Convert.ToInt32(dta.Rows[1]["old_mut_no"]) == Convert.ToInt32(dta.Rows[0]["mut_no"])) && Convert.ToInt32(dta.Rows[1]["mut_no"]) == oldmutno)
                                                {
                                                    if ((Convert.ToDecimal(dta.Rows[0]["jirayat_area_h"]) != Convert.ToDecimal(dta.Rows[1]["jirayat_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["bagayat_area_h"]) != Convert.ToDecimal(dta.Rows[1]["bagayat_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["tari_area_h"]) != Convert.ToDecimal(dta.Rows[1]["tari_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["varkas_area_h"]) != Convert.ToDecimal(dta.Rows[1]["varkas_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["itar_area_h"]) != Convert.ToDecimal(dta.Rows[1]["itar_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["net_culti_area_h"]) != Convert.ToDecimal(dta.Rows[1]["net_culti_area_h"])) || (Convert.ToDecimal(dta.Rows[0]["potkharaba_a_h"]) != Convert.ToDecimal(dta.Rows[1]["potkharaba_a_h"])) || (Convert.ToDecimal(dta.Rows[0]["potkharaba_b_h"]) != Convert.ToDecimal(dta.Rows[1]["potkharaba_b_h"])) || (Convert.ToDecimal(dta.Rows[0]["na_area_h"]) != Convert.ToDecimal(dta.Rows[1]["na_area_h"])))
                                                    {
                                                        ////   con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area", "jirayat_area_h='" + Convert.ToDecimal(dta.Rows[0]["jirayat_area_h"]) + "', bagayat_area_h= '" + Convert.ToDecimal(dta.Rows[0]["bagayat_area_h"]) + "', tari_area_h='" + Convert.ToDecimal(dta.Rows[0]["tari_area_h"]) + "', varkas_area_h= '" + Convert.ToDecimal(dta.Rows[0]["varkas_area_h"]) + "' , itar_area_h='" + Convert.ToDecimal(dta.Rows[0]["itar_area_h"]) + "', net_culti_area_h= '" + Convert.ToDecimal(dta.Rows[0]["net_culti_area_h"]) + "' , potkharaba_a_h= '" + Convert.ToDecimal(dta.Rows[0]["potkharaba_a_h"]) + "' , potkharaba_b_h='" + Convert.ToDecimal(dta.Rows[0]["potkharaba_b_h"]) + "' , na_area_h= '" + Convert.ToDecimal(dta.Rows[0]["na_area_h"]) + "' ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and mut_no='" + Convert.ToInt32(Session["sn_mutno"]) + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                        con.funUpdateValueSevarthIDNewROR((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7_area", "jirayat_area_h='" + Convert.ToDecimal(dta.Rows[0]["jirayat_area_h"]) + "', bagayat_area_h= '" + Convert.ToDecimal(dta.Rows[0]["bagayat_area_h"]) + "', tari_area_h='" + Convert.ToDecimal(dta.Rows[0]["tari_area_h"]) + "', varkas_area_h= '" + Convert.ToDecimal(dta.Rows[0]["varkas_area_h"]) + "' , itar_area_h='" + Convert.ToDecimal(dta.Rows[0]["itar_area_h"]) + "', net_culti_area_h= '" + Convert.ToDecimal(dta.Rows[0]["net_culti_area_h"]) + "' , potkharaba_a_h= '" + Convert.ToDecimal(dta.Rows[0]["potkharaba_a_h"]) + "' , potkharaba_b_h='" + Convert.ToDecimal(dta.Rows[0]["potkharaba_b_h"]) + "' , na_area_h= '" + Convert.ToDecimal(dta.Rows[0]["na_area_h"]) + "' ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2 ='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5 ='" + Convert.ToString(Session["pin5"]) + "' and pin6 ='" + Convert.ToString(Session["pin6"]) + "' and pin7 ='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' and mut_no='" + Convert.ToInt32(Session["sn_mutno"]) + "' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                        dbTransaction.Commit();
                                                        string popupScript1 = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
                                                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript1);
                                                    }
                                                }

                                            }
                                        }
                                    }

                                    string popupScript = "<script language='javascript'>alert('माहिती उपलब्ध नाही याची नोंद घ्यावी.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                                }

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
            gdvSurveySearch.Visible = true;
            txtsurvey.Visible = true;
            btnSearchSurveyNo.Visible = true;
            txtsurvey.Enabled = true;
            btnSearchSurveyNo.Enabled = true;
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