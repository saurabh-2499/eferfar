using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using System.ComponentModel;
using System.Reflection;

public partial class pgAreaCorrections : System.Web.UI.Page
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
            Session["pageid"] = Guid.NewGuid(); ViewState[Convert.ToString(Session["pageid"])] = Convert.ToString(Session["pageid"]);
            Cache[Page.Request.FilePath + "page_heading"] = "आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती करणे";

            txtsurvey.Enabled = true;
            btnSearchSurveyNo.Enabled = true;

            if (Convert.ToString(Session["pde_pin"]) != string.Empty)
            {

                
                    //btnform1.Visible = true;
                    //btnform1.Enabled = true;
                    btnArea.Visible = true;
                    btnArea.Enabled = true;
                    btnOwner.Visible = true;
                    btnOwner.Enabled = true;
                    gdvSurveySearch.DataSource = null;
                    gdvSurveySearch.DataBind();

                    Session["pin"] = Convert.ToString(Session["pde_pin"]);
                    Session["pin1"] = Convert.ToString(Session["pde_pin1"]);
                    Session["pin2"] = Convert.ToString(Session["pde_pin2"]);
                    Session["pin3"] = Convert.ToString(Session["pde_pin3"]);
                    Session["pin4"] = Convert.ToString(Session["pde_pin4"]);
                    Session["pin5"] = Convert.ToString(Session["pde_pin5"]);
                    Session["pin6"] = Convert.ToString(Session["pde_pin6"]);
                    Session["pin7"] = Convert.ToString(Session["pde_pin7"]);
                    Session["pin8"] = Convert.ToString(Session["pde_pin8"]);


                    string survey = "" + Convert.ToString(Session["pin"]) + "/" + Convert.ToString(Session["pin1"]) + "/" + Convert.ToString(Session["pin2"]) + "/" + Convert.ToString(Session["pin3"]) + "/" + Convert.ToString(Session["pin4"]) + "/" + Convert.ToString(Session["pin5"]) + "/" + Convert.ToString(Session["pin6"]) + "/" + Convert.ToString(Session["pin7"]) + "/" + Convert.ToString(Session["pin8"]) + "";
                    survey = survey.Trim('/');
                    lblSurvey.Visible = true;
                    lblSurveyDisp.Visible = true;
                    lblSurveyDisp.Text = survey;

                    txtsurvey.Enabled = false;
                    btnSearchSurveyNo.Enabled = false;

                   

                
            }
          

        }
    }
    protected void btnSearchSurveyNo_Click(object sender, EventArgs e)
    {
        ViewState["grdOldkhata"] = null;
        ViewState["dsshetra"] = null;
        ViewState["shetramain"] = null;
        if (txtsurvey.Text != "")
        {
            DataSet ds1 = new DataSet();
            ds1 = con.funSetGridList((string)Session["DataBaseName"], ref gdvSurveySearch, (string)Session["SchemaName"] + ".form7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode ='" + Convert.ToString(Session["ccode"]) + "' and  pin ='" + txtsurvey.Text + "' and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in ( (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_area_corr where ccode='" + Convert.ToString(Session["ccode"]) + "' ) union (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".tbl_area_corr_f7k where ccode='" + Convert.ToString(Session["ccode"]) + "' ) ) ", "");
            if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count == 0)
            {
                gdvSurveySearch.DataSource = null;
                gdvSurveySearch.DataBind();
                string popupScript = "<script language='javascript'>alert('सदर सर्वे क्रमांक आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती  करण्यासाठी उपलब्ध नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('कृपया सर्वे क्रमांक टाका.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void gdvSurveySearch_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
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

        DataTable dt_survey_list = new DataTable();
        this.createTbl(ref dt_survey_list, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", 9);
        DataRow drpins = dt_survey_list.NewRow();
        drpins["pin"] = Convert.ToString(Session["pin"]);
        drpins["pin1"] = Convert.ToString(Session["pin1"]);
        drpins["pin2"] = Convert.ToString(Session["pin2"]);
        drpins["pin3"] = Convert.ToString(Session["pin3"]);
        drpins["pin4"] = Convert.ToString(Session["pin4"]);
        drpins["pin5"] = Convert.ToString(Session["pin5"]);
        drpins["pin6"] = Convert.ToString(Session["pin6"]);
        drpins["pin7"] = Convert.ToString(Session["pin7"]);
        drpins["pin8"] = Convert.ToString(Session["pin8"]);
        dt_survey_list.Rows.Add(drpins);
        # region[--survey in Ah-1 allready--]

        string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + (string)Session["ccode"] + "'", "");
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
        DataSet f7_area = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area a," + Convert.ToString(Session["SchemaName"]) + ".form7 b", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h", "a.ccode='" + (string)Session["ccode"] + "' and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(Session["pin"]) + "' and a.pin1='" + Convert.ToString(Session["pin1"]) + "' and a.pin2='" + Convert.ToString(Session["pin2"]) + "' and a.pin3='" + Convert.ToString(Session["pin3"]) + "' and a.pin4='" + Convert.ToString(Session["pin4"]) + "' and a.pin5='" + Convert.ToString(Session["pin5"]) + "' and a.pin6='" + Convert.ToString(Session["pin6"]) + "' and a.pin7='" + Convert.ToString(Session["pin7"]) + "' and a.pin8='" + Convert.ToString(Session["pin8"]) + "' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + (string)Session["ccode"] + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
        DataSet f7_khata = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + (string)Session["ccode"] + "' and a.marked<>'Y' and a.pin='" + Convert.ToString(Session["pin"]) + "' and a.pin1='" + Convert.ToString(Session["pin1"]) + "' and a.pin2='" + Convert.ToString(Session["pin2"]) + "' and a.pin3='" + Convert.ToString(Session["pin3"]) + "' and a.pin4='" + Convert.ToString(Session["pin4"]) + "' and a.pin5='" + Convert.ToString(Session["pin5"]) + "' and a.pin6='" + Convert.ToString(Session["pin6"]) + "' and a.pin7='" + Convert.ToString(Session["pin7"]) + "' and a.pin8='" + Convert.ToString(Session["pin8"]) + "' and  mut_no <=" + imaginary_mut_no + " and a.marked<>'Y'  and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where  ccode='" + (string)Session["ccode"] + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");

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
            Session["rnot_ah1"] = "true";
            btnOwner.Enabled = false;
            btnArea.Enabled = false;
            gdvSurveySearch.DataSource = null;
            gdvSurveySearch.DataBind();
            string popupScript = "<script language='javascript'>alert('सदर सर्व्हे / गट हा अहवाल - १ मध्ये आहे. आदेशाने अहवाल १ ची दुरुस्ती करणे  ह्या फेरफाराने दुरुस्ती करावी. ');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
        else
        {
            #region[---Pending mutation checks---]
            string wrongEffects_pending_mutations = obj.funCheckMutationOnSurvey_WithWrongEffects(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]));
            if (wrongEffects_pending_mutations != "0")
            {
                string popupScript = "alert('सदर सर्व्हे क्रमांकावर मंडळ अधिकारी यांचे मार्फत यापूर्वीचा फेरफार (" + wrongEffects_pending_mutations + ") योग्यरित्या प्रमाणित न झाल्याचा शेरा नमूद असल्यामुळे या सर्व्हे क्रमांकावर फेरफार तो पर्यंत घेता येणार नाही जोपर्यंत या सर्व्हे क्रमांकावर ग्राम महसूल अधिकारी यांचे द्वारा दुरुस्तीची कारवाई केली जात नाही. दुरुस्तीची कारवाई पूर्ण झाले नंतर सदर सर्व्हे क्रमांक फेरफार घेण्यासाठी उपलब्ध होईल याची कृपया नोंद घ्यावी.');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
                return;
            }
            string ODU_pending_mutations = obj.funCheckMutationOnSurvey_ODU(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            if (ODU_pending_mutations != "0")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + ODU_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                return;
            }

            # region[--eferfar chk--]
            ////---- Commented below line to remove mut_kharedi_audit on 05/01/2024
          ////  DataTable dt_eferfar_pending = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi m," + (string)Session["SchemaName"] + ".mut_kharedi_audit a," + (string)Session["SchemaName"] + ".mutregister r," + (string)Session["SchemaName"] + ".m_village_census mv", "distinct r.mut_no", "m.ccode ='" + Convert.ToString(Session["ccode"]) + "' and m.pin='" + Convert.ToString(Session["pin"]) + "' and m.pin1='" + Convert.ToString(Session["pin1"]) + "' and m.pin2='" + Convert.ToString(Session["pin2"]) + "' and  m.pin3='" + Convert.ToString(Session["pin3"]) + "' and m.pin4='" + Convert.ToString(Session["pin4"]) + "'  and m.pin5='" + Convert.ToString(Session["pin5"]) + "' and m.pin6='" + Convert.ToString(Session["pin6"]) + "' and m.pin7='" + Convert.ToString(Session["pin7"]) + "' and m.pin8='" + Convert.ToString(Session["pin8"]) + "' and m.ccode =a.ccode and m.ccode=r.ccode and a.ccode=r.ccode and m.ccode=mv.ccode and mv.ccode=r.ccode and mv.ccode=a.ccode  and app_name ='eMutation' and m.mut_no= a.mut_no  and m.mut_no=r.mut_no and a.mut_no=r.mut_no and a.pin=m.pin and  a.pin1=m.pin1 and  a.pin2=m.pin2 and  a.pin3=m.pin3 and a.pin4=m.pin4 and  a.pin5=m.pin5 and  a.pin6=m.pin6 and a.pin7=m.pin7 and  a.pin8=m.pin8 and r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  and  r.mut_no > mv.pending_mut_no_cnt ", "r.mut_no");

            DataTable dt_eferfar_pending = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi m," + (string)Session["SchemaName"] + ".mutregister r," + (string)Session["SchemaName"] + ".m_village_census mv", "distinct r.mut_no", "m.ccode ='" + Convert.ToString(Session["ccode"]) + "' and m.pin='" + Convert.ToString(Session["pin"]) + "' and m.pin1='" + Convert.ToString(Session["pin1"]) + "' and m.pin2='" + Convert.ToString(Session["pin2"]) + "' and  m.pin3='" + Convert.ToString(Session["pin3"]) + "' and m.pin4='" + Convert.ToString(Session["pin4"]) + "'  and m.pin5='" + Convert.ToString(Session["pin5"]) + "' and m.pin6='" + Convert.ToString(Session["pin6"]) + "' and m.pin7='" + Convert.ToString(Session["pin7"]) + "' and m.pin8='" + Convert.ToString(Session["pin8"]) + "'  and m.ccode=r.ccode  and m.ccode=mv.ccode and mv.ccode=r.ccode  and m.mut_no=r.mut_no  and r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  and  r.mut_no > mv.pending_mut_no_cnt ", "r.mut_no");

            if (dt_eferfar_pending.Rows.Count > 0)
            {
                if (dt_eferfar_pending.Rows.Count == 1)
                {
                    btnOwner.Enabled = false;
                    btnArea.Enabled = false;
                    string popupScript122 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ई- फेरफार मधील फेरफार क्रमांक " + dt_eferfar_pending.Rows[0]["mut_no"] + " प्रलंबित आहे. तो प्रमाणित करुन खाता दुरुस्ती  फेरफार   मध्ये काम करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript122);
                    return;
                }
                else
                {
                    string mutno = string.Empty;
                    for (int i = 0; i < dt_eferfar_pending.Rows.Count; i++)
                    {
                        mutno = mutno + dt_eferfar_pending.Rows[i]["mut_no"] + ", ";
                    }
                    mutno = mutno.ToString().TrimEnd(',');
                    btnOwner.Enabled = false;
                    btnArea.Enabled = false;
                    string popupScript123 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ई- फेरफार मधील फेरफार क्रमांक " + mutno + "  प्रलंबित आहेत. ते प्रमाणित करुन खाता दुरुस्ती  फेरफार   मध्ये काम करा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript123);
                    return;
                }
            }

            # endregion[[--eferfar chk--]

            //string Edit_pending_mutations = obj.funCheckMutationOnSurvey_Edit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            //if (Edit_pending_mutations != "0")
            //{
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + Edit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
            //    return;
            //}

            string _155_pending_mutations = obj.funCheckMutationOnSurvey_155(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"], "113");
            if (_155_pending_mutations != "0")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + _155_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + Edit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true); 
                return;
            } 


            string ReEdit_pending_mutations = obj.funCheckMutationOnSurvey_ReEdit(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            if (ReEdit_pending_mutations != "0")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + ReEdit_pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                return;
            }

            if (Convert.ToBoolean(obj.funReturnsingleValue(Convert.ToString(Session["DataBaseName"]), "select  ( case when sum(a.count+b.count+c.count+d.count) >0 then true else false end) as is_signle_quote_exists  from (select count(*)  from     " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where   ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') ) a,(select count(*)  from     " + Convert.ToString(Session["SchemaName"]) + ".form7_orights where ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and  tenant_name like  E'%\\'%'   )b,(select count(*)  from     " + Convert.ToString(Session["SchemaName"]) + ".form7  where  ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and ( local_name like  E'%\\'%'  or boundry_id like  E'%\\'%'    or khand_no like  E'%\\'%' ) )c,(select count(*) from     " + Convert.ToString(Session["SchemaName"]) + ".holder_detail where ccode='" + (string)Session["ccode"] + "'   and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') and khata_no in(select  khata_no from     " + Convert.ToString(Session["SchemaName"]) + ".form7_khata where ccode='" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "'))d;")))
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांक ODC : अहवाल क्र.४२  मध्ये प्रतिबंधित (Block) असल्यामुळे नवीन नोंद घेता येणार नाही याची नोंद घ्यावी.ODC मधिल सातबारावरील एकेरी अवतरण चिन्ह(Single Quote) माहिती(अहवाल क्र.४२) ची दुरुस्ती करावी. त्यानंतर फेरफार घेता येइल याची नोंद घ्यावी.');", true);
                return;
            }

            DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "SELECT ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,  tenant_name as old, Replace(tenant_name,'--','-') as new, 'इतर अधिकार' as _type FROM " + Convert.ToString(Session["SchemaName"]) + ".form7_orights where ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and tenant_name like '%--%' union  SELECT ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, fname||' '||mname||' '||lname||' '||topan_name as old, Replace(fname||' '||mname||' '||lname||' '||topan_name,'--','') as new, 'भोगवटादार' as _type  FROM " + (string)Session["SchemaName"] + ".form7_khata where ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "'  and pin8='" + Convert.ToString(Session["pin8"]) + "' and  (fname like '%--%' or mname like '%--%' or lname like '%--%' or lname like '%--%' or topan_name like '%--%')");
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे क्रमांकावरील नावांमध्ये अथवा इतर अधिकार मध्ये -- असल्यामुळे नवीन नोंद घेता येणार नाही याची नोंद घ्यावी. ई-फेरफार मधिल नावांमधील अथवा इतर अधिकार मधील -- असलेल्या नोंदी दुरुस्त करणे या पर्यायाचा उपयोग करुन दुरुस्ती करावी. त्यानंतर फेरफार घेता येइल याची नोंद घ्यावी.');", true);
                return;
            }





            string pending_mutations = obj.funCheckMutationOnSurvey(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
          ////  string restricted_types = obj.funCheckSurveyType(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"]);
            if (pending_mutations.Contains("X"))
            {
                int x = 0;
                if (x == 0)
                {
                    string mutation_list = "";
                    string[] arr;
                    arr = new string[pending_mutations.Split('#').Length];
                    arr = pending_mutations.Split('#');

                    for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                    {
                        mutation_list += arr[i];
                    }
                    mutation_list.TrimEnd(',');
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                    return;
                }
            }
            else if (pending_mutations.Contains("W"))
            {
                string mutation_list = "";
                string[] arr;
                arr = new string[pending_mutations.Split('#').Length];

                arr = pending_mutations.Split('#');
                for (int i = 0; i < pending_mutations.Split('#').Length - 1; i++)
                {
                    mutation_list += arr[i]; ;
                }
                mutation_list.TrimEnd(',');
                pending_mutations = pending_mutations.TrimEnd('W');
                pending_mutations = pending_mutations.TrimEnd('#');
                pending_mutations = pending_mutations.TrimEnd(',');
                if (Convert.ToInt32(Session["sub_mut_type"]) == 2 || Convert.ToInt32(Session["sub_mut_type"]) == 3 || Convert.ToInt32(Session["sub_mut_type"]) == 4 || Convert.ToInt32(Session["sub_mut_type"]) == 5 || Convert.ToInt32(Session["sub_mut_type"]) == 7 || Convert.ToInt32(Session["sub_mut_type"]) == 10 || Convert.ToInt32(Session["sub_mut_type"]) == 11 || Convert.ToInt32(Session["sub_mut_type"]) == 15 || Convert.ToInt32(Session["sub_mut_type"]) == 16 || Convert.ToInt32(Session["sub_mut_type"]) == 18 || Convert.ToInt32(Session["sub_mut_type"]) == 19 || Convert.ToInt32(Session["sub_mut_type"]) == 21 || Convert.ToInt32(Session["sub_mut_type"]) == 22 || Convert.ToInt32(Session["sub_mut_type"]) == 24 || Convert.ToInt32(Session["sub_mut_type"]) == 25 || Convert.ToInt32(Session["sub_mut_type"]) == 28 || Convert.ToInt32(Session["sub_mut_type"]) == 30 || Convert.ToInt32(Session["sub_mut_type"]) == 32 || Convert.ToInt32(Session["sub_mut_type"]) == 33 || Convert.ToInt32(Session["sub_mut_type"]) == 34 || Convert.ToInt32(Session["sub_mut_type"]) == 35 || Convert.ToInt32(Session["sub_mut_type"]) == 36 || Convert.ToInt32(Session["sub_mut_type"]) == 37 || Convert.ToInt32(Session["sub_mut_type"]) == 39)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                }

                if (Convert.ToInt32(Session["sub_mut_type"]) == 6 || Convert.ToInt32(Session["sub_mut_type"]) == 29)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                }
                if (Convert.ToInt32(Session["sub_mut_type"]) == 1 || Convert.ToInt32(Session["sub_mut_type"]) == 12 || Convert.ToInt32(Session["sub_mut_type"]) == 13 || Convert.ToInt32(Session["sub_mut_type"]) == 31)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे  खरेदी, बक्षीसपत्राने / देणगीने , वाटपाने / वाटणीपत्राने ,आदलाबदलीने या फेरफारा प्रकाराची नवीन नोंद सामान्य फेरफार प्रकारातुन घेता येणार नाही. सदर सर्वे क्रमांकावर या फेरफारा प्रकाराची नवीन नोंद स्टँडर्ड  टेम्पलट मधुन घेता येइल याची नोंद घ्यावी.');", true);
                    return;
                }
                else if (Convert.ToInt32(Session["sub_mut_type"]) != 2 && Convert.ToInt32(Session["sub_mut_type"]) != 3 && Convert.ToInt32(Session["sub_mut_type"]) != 4 && Convert.ToInt32(Session["sub_mut_type"]) != 5 && Convert.ToInt32(Session["sub_mut_type"]) != 6 && Convert.ToInt32(Session["sub_mut_type"]) != 7 && Convert.ToInt32(Session["sub_mut_type"]) != 10 && Convert.ToInt32(Session["sub_mut_type"]) != 11 && Convert.ToInt32(Session["sub_mut_type"]) != 15 && Convert.ToInt32(Session["sub_mut_type"]) != 16 && Convert.ToInt32(Session["sub_mut_type"]) != 18 && Convert.ToInt32(Session["sub_mut_type"]) != 19 && Convert.ToInt32(Session["sub_mut_type"]) != 21 && Convert.ToInt32(Session["sub_mut_type"]) != 22 && Convert.ToInt32(Session["sub_mut_type"]) != 24 && Convert.ToInt32(Session["sub_mut_type"]) != 25 && Convert.ToInt32(Session["sub_mut_type"]) != 28 && Convert.ToInt32(Session["sub_mut_type"]) != 29 && Convert.ToInt32(Session["sub_mut_type"]) != 30 && Convert.ToInt32(Session["sub_mut_type"]) != 32 && Convert.ToInt32(Session["sub_mut_type"]) != 33 && Convert.ToInt32(Session["sub_mut_type"]) != 34 && Convert.ToInt32(Session["sub_mut_type"]) != 35 && Convert.ToInt32(Session["sub_mut_type"]) != 36 && Convert.ToInt32(Session["sub_mut_type"]) != 37 && Convert.ToInt32(Session["sub_mut_type"]) != 39)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + mutation_list + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                    return;
                }

            }
            else if (pending_mutations != "0")
            {
                if (  Convert.ToString(Session["sub_mut_type"]) != string.Empty && Convert.ToInt32(Session["sub_mut_type"]) != 2 && Convert.ToInt32(Session["sub_mut_type"]) != 3 && Convert.ToInt32(Session["sub_mut_type"]) != 4 && Convert.ToInt32(Session["sub_mut_type"]) != 7 && Convert.ToInt32(Session["sub_mut_type"]) != 16 && Convert.ToInt32(Session["sub_mut_type"]) != 21 && Convert.ToInt32(Session["sub_mut_type"]) != 22 && Convert.ToInt32(Session["sub_mut_type"]) != 24 && Convert.ToInt32(Session["sub_mut_type"]) != 30 && Convert.ToInt32(Session["sub_mut_type"]) != 35 && Convert.ToInt32(Session["sub_mut_type"]) != 36 && Convert.ToInt32(Session["sub_mut_type"]) != 37 && Convert.ToInt32(Session["sub_mut_type"]) != 39)
                {
                    if (Convert.ToInt32(Session["sub_mut_type"]) == 8 || Convert.ToInt32(Session["sub_mut_type"]) == 1 || Convert.ToInt32(Session["sub_mut_type"]) == 2 || Convert.ToInt32(Session["sub_mut_type"]) == 3 || Convert.ToInt32(Session["sub_mut_type"]) == 4 || Convert.ToInt32(Session["sub_mut_type"]) == 5 || Convert.ToInt32(Session["sub_mut_type"]) == 9 || Convert.ToInt32(Session["sub_mut_type"]) == 10 || Convert.ToInt32(Session["sub_mut_type"]) == 11 || Convert.ToInt32(Session["sub_mut_type"]) == 12 || Convert.ToInt32(Session["sub_mut_type"]) == 13 || Convert.ToInt32(Session["sub_mut_type"]) == 14 || Convert.ToInt32(Session["sub_mut_type"]) == 15 || Convert.ToInt32(Session["sub_mut_type"]) == 31 || Convert.ToInt32(Session["sub_mut_type"]) == 32)
                    {
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                        return;
                    }
                    else if (Convert.ToInt32(Session["sub_mut_type"]) == 6 || Convert.ToInt32(Session["sub_mut_type"]) == 102 || Convert.ToInt32(Session["sub_mut_type"]) == 29)
                    {
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित असल्यामुळे नवीन नोंद घेता येणार नाही.');", true);
                        return;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे क्रमांकावर " + pending_mutations + " प्रलंबित आहेत, तरी नवीन नोंद घेण्यापूर्वी प्रलंबित फेरफारांचे फेरफार register पाहून व  योग्य ती पडताळणी करूनच नवी नोंद घ्यावी.');", true);
                }
            }
            //if (restricted_types == "Bogvatdar2Land")
            //{
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे हा भोगवटदार वर्ग - २ असून सदर सर्वे वर फेरफार घेण्यासाठी जिल्हा कलेक्टर किंवा त्यांचे प्रतिनिधी यांची पुर्व परवानगी असणे आवश्यक आहे याची नोंद घ्यावी.');", true);
            //}
            //else if (restricted_types == "1cBlocked")
            //{
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे हा प्रतिबंधित सत्ताप्रकारामधील असून सदर सर्वे वर फेरफार घेता येणार नाही.');", true);
            //    return;
            //}
            //else 
            ////if (restricted_types == "GovernmentLand")
            ////{
            ////    btnArea.Visible = true;
            ////    btnArea.Enabled = false;
            ////    btnOwner.Visible = true;
            ////    btnOwner.Enabled = false;

            ////    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्वे हा सरकारी असून सदर सर्वे वर फेरफार घेता येणार नाही.');", true);
            ////    return;
            ////}




            //ViewState["pin"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn")).Text;
            //ViewState["pin1"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn1")).Text;
            //ViewState["pin2"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn2")).Text;
            //ViewState["pin3"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn3")).Text;
            //ViewState["pin4"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn4")).Text;
            //ViewState["pin5"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn5")).Text;
            //ViewState["pin6"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn6")).Text;
            //ViewState["pin7"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn7")).Text;
            //ViewState["pin8"] = ((Label)gdvSurveySearch.Rows[e.NewSelectedIndex].FindControl("lblColumn8")).Text;







            #endregion[---Pending mutation checks ---]

            #region [---Check Survey---]

            dt_survey_list.Clear();
            if ((DataSet)ViewState["DS_Survey_Delete"] != null && ((DataSet)ViewState["DS_Survey_Delete"]).Tables[0].Rows.Count > 0)
                dt_survey_list = ((DataSet)(ViewState["DS_Survey_Delete"])).Tables[0];
            else
            {
                this.createTbl(ref dt_survey_list, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", 9);
                DataRow dr = dt_survey_list.NewRow();
                dr["pin"] = Session["pin"];
                dr["pin1"] = Session["pin1"];
                dr["pin2"] = Session["pin2"];
                dr["pin3"] = Session["pin3"];
                dr["pin4"] = Session["pin4"];
                dr["pin5"] = Session["pin5"];
                dr["pin6"] = Session["pin6"];
                dr["pin7"] = Session["pin7"];
                dr["pin8"] = Session["pin8"];
                dt_survey_list.Rows.Add(dr);
            }
            ViewState["dtCheckSurvey"] = dt_survey_list;


            DataTable dtchk = new DataTable();
            int flag_1_3_10 = 0, flag_all_dup = 0, flag_pk_dup = 0, flag_DI = 0, flag_Othr_Rpt = 0;

            string rpt_othr = string.Empty, rpt_names = string.Empty, DBATool = string.Empty;

            string str = obj.funCheckUnit(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]));

            //सदर ७/१२ हा कृषिक असून त्यावरील एकक हे अकृषिक ७/१२ चे म्हणजेच आर.चौ.मी.आहे \nकिंवा\nसदर ७/१२ हा अकृषिक असून त्यावरील एकक हे कृषिक ७/१२ चे म्हणजेच हे.आर.चौ.मी.आहे, तरी या ७/१२ चे एकक योग्य ते करून घ्यावे त्यानंतरच या ७/१२ वर फेरफार घेता येईल. या साठी २ पर्याय आपणास उपलब्ध आहेत.   पर्याय - १ : १५५ क्षेत्र दुरुस्ती आदेश. पर्याय - 2 : १५५  एकक बदल आदेश  \n सर्वे क्रमांक पुढीलप्रमाणे -399/2


            if (str != "")
            {
             //   str = "सदर ७/१२ हा कृषिक असून त्यावरील एकक हे अकृषिक ७/१२ चे म्हणजेच आर.चौ.मी.आहे किंवा सदर ७/१२ हा अकृषिक असून त्यावरील एकक हे कृषिक ७/१२ चे म्हणजेच हे.आर.चौ.मी.आहे, तरी या ७/१२ चे  सध्याचे क्षेत्राचे एकक योग्य असल्यास , एककास अनुसरुन योग्य क्षेत्र दुरुस्ती करून  घ्यावी.";
                str = "सदर ७/१२ चे एकक हे अकृषिक ७/१२ चे म्हणजेच आर.चौ.मी. असून त्यावरील क्षेत्र कृषिक लिहले आहे किंवा सदर ७/१२ चे एकक हे.आर.चौ.मी. असून त्यावरील क्षेत्र अकृषिक लिहले आहे. तरी या ७/१२ चे सध्याचे क्षेत्राचे एकक योग्य असल्यास, एककास अनुसरुन योग्य क्षेत्र दुरुस्ती करून घ्यावी.";
                string popupScript = "alert('" + str + "');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
              //  return;
            }

           // str = obj.funCheckArea(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]));

            //if (str != "")
            //{
            //    string popupScript = "alert('" + str + "');";
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "popupscript", popupScript, true);
            //    return;
            //}


            dtchk = obj.funCheckSurvey(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_check_survey", (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]), 0, " ");

            if (Convert.ToString(Session["gvnamuna1"]) == "true")
            {
                for (int i = 0; i < dtchk.Rows.Count; i++)
                {
                    dtchk.Rows[i]["report1"] = "false";
                }
            }
            Session["dt_chk_survey_chk"] = dtchk;
            if (dtchk.Rows.Count > 0)
            {
                //string popupScript = "<script language='javascript'> window.open('rpt_survey_chk.aspx');</script>";
                //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                foreach (DataRow dr in dtchk.Rows)
                {
                    pnlPopup.Visible = true;

                    if (Convert.ToString(dr["report1"]) == "True")
                    {
                        rpt_names = "अहवाल - १";
                        hfRptName.Value = rpt_names;
                        string errormsg = obj.funReturnMessageValue(hfRptName.Value);
                        lblpopup.Text = errormsg;

                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('  या ७/१२ वरील गाव नमुना ७ चे क्षेत्र व खातेदार यांचे एकूण क्षेत्र यामध्ये खूपच तफावत आहे - कदाचीत नमुना ७ चे क्षेत्र हे योग्य भरले आहे (क्षेत्र व एकक) परंतु खातेदाराचे क्षेत्र हे चौरस मीटर मध्ये नमूद आहे. यामुळे सदर ७/१२ इ-फेरफार मध्ये फेरफारा साठी घेण्या अगोदर अहवाल-१ दुरुस्तीचा १५५ कलम खाली फेरफार घेऊन योग्य त्या क्षेत्राच्या दुरुस्त्या पूर्ण कराव्यात.');", true);
                        return;
                        //this.mpe.Show();
                    }


                    if (Convert.ToString(dr["report5"]) == "True" || Convert.ToString(dr["report7"]) == "True" || Convert.ToString(dr["report10"]) == "True")
                    {
                        flag_1_3_10 = 1;
                        if (Convert.ToString(dr["report5"]) == "True") rpt_names = "अहवाल - ५,";
                        if (Convert.ToString(dr["report7"]) == "True") rpt_names = "अहवाल - ७,";
                        if (Convert.ToString(dr["report10"]) == "True") rpt_names = "अहवाल - १०,";
                        hfRptName.Value = rpt_names.Trim(',');
                        string errormsg = obj.funReturnMessageValue(hfRptName.Value);
                        // lblpopup.Text = errormsg;
                        // this.mpe.Show();

                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);

                        // clearall();
                        return;
                    }



                    if (Convert.ToString(dr["f7_all_duplicate"]) == "True" || Convert.ToString(dr["f7a_all_duplicate"]) == "True" || Convert.ToString(dr

["f7k_all_duplicate"]) == "True" || Convert.ToString(dr["hd_all_duplicate"]) == "True" || Convert.ToString(dr["f8a_all_duplicate"]) == "True" ||

Convert.ToString(dr["f7_orights_all_duplicate"]) == "True" || Convert.ToString(dr["f7_mut_no_all_duplicate"]) == "True")
                    {
                        flag_all_dup = 1;
                        DBATool = System.Configuration.ConfigurationManager.AppSettings["AllDup"];

                        string errormsg = obj.funReturnMessageValue("AllDup");
                        // lblpopup.Text = errormsg;
                        // this.mpe.Show();
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        //clearall();
                        return;
                    }

                    if (Convert.ToString(dr["f7_pk_duplicate"]) == "True" || Convert.ToString(dr["f7a_pk_duplicate"]) == "True" || Convert.ToString(dr

["f7k_pk_duplicate"]) == "True" || Convert.ToString(dr["hd_pk_duplicate"]) == "True" || Convert.ToString(dr["f8a_pk_duplicate"]) == "True" ||

Convert.ToString(dr["f7_orights_pk_duplicate"]) == "True" || Convert.ToString(dr["f7_mut_no_pk_duplicate"]) == "True")
                    {
                        flag_pk_dup = 1;
                        DBATool = System.Configuration.ConfigurationManager.AppSettings["PKDup"];

                        string errormsg = obj.funReturnMessageValue("PKDup");
                        // lblpopup.Text = errormsg;
                        // this.mpe.Show();
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        // clearall();
                        return;
                    }

                    if (Convert.ToString(dr["f7_data_integrity"]) == "True" || Convert.ToString(dr["f7a_data_integrity"]) == "True" || Convert.ToString(dr

["f7k_data_integrity"]) == "True")
                    {
                        flag_DI = 1;
                        DBATool = System.Configuration.ConfigurationManager.AppSettings["DI"];

                        string errormsg = obj.funReturnMessageValue("DI");
                        // lblpopup.Text = errormsg;
                        //this.mpe.Show();
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        //clearall();
                        return;
                    }

                    hfDBATool.Value = DBATool.Trim(',');

                    if (Convert.ToString(dr["report2"]) == "True" || Convert.ToString(dr["report4"]) == "True" || Convert.ToString(dr["report5"]) == "True" ||

Convert.ToString(dr["report6"]) == "True" || Convert.ToString(dr["report7"]) == "True" || Convert.ToString(dr["report8"]) == "True" || Convert.ToString(dr

["report9"]) == "True" || Convert.ToString(dr["report11"]) == "True" || Convert.ToString(dr["report12"]) == "True" || Convert.ToString(dr["report13"]) == "True"

|| Convert.ToString(dr["report14"]) == "True")
                    {
                        //flag_Othr_Rpt = 1;
                        flag_Othr_Rpt = 2;
                        if (Convert.ToString(dr["report2"]) == "True") rpt_othr = "अहवाल - २,";

                        if (Convert.ToString(dr["report6"]) == "True") rpt_othr = "अहवाल - ६,";
                        if (Convert.ToString(dr["report8"]) == "True") rpt_othr = "अहवाल - ८,";
                        if (Convert.ToString(dr["report9"]) == "True") rpt_othr = "अहवाल - ९,";
                        if (Convert.ToString(dr["report11"]) == "True") rpt_othr = "अहवाल - ११,";
                        if (Convert.ToString(dr["report12"]) == "True") rpt_othr = "अहवाल - १२,";
                        if (Convert.ToString(dr["report13"]) == "True") rpt_othr = "अहवाल - १३,";
                        if (Convert.ToString(dr["report14"]) == "True") rpt_othr = "अहवाल - १४,";
                        hfOther.Value = rpt_othr.Trim(',');

                        string errormsg = obj.funReturnMessageValue(hfOther.Value);
                        //lblpopup.Text = errormsg;
                        //this.mpe.Show();
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        //clearall();
                        // return;
                    }
                    if (Convert.ToString(dr["report5"]) == "True" || Convert.ToString(dr["report7"]) == "True")
                    {
                        flag_Othr_Rpt = 1;



                        if (Convert.ToString(dr["report5"]) == "True") rpt_othr = "अहवाल - ५,";

                        if (Convert.ToString(dr["report7"]) == "True") rpt_othr = "अहवाल - ७,";

                        hfOther.Value = rpt_othr.Trim(',');

                        string errormsg = obj.funReturnMessageValue(hfOther.Value);
                        // lblpopup.Text = errormsg;
                        // this.mpe.Show();
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + errormsg.Replace("\n", "-") + "');", true);
                        //  clearall();
                        return;
                    }
                }
            }
            if (flag_1_3_10 == 0 && flag_all_dup == 0 && flag_pk_dup == 0 && flag_DI == 0 || flag_Othr_Rpt == 2)
            {
                //btnform1.Visible = true;
                //btnform1.Enabled = true;
                btnArea.Visible = true;
                btnArea.Enabled = true;
                btnOwner.Visible = true;
                btnOwner.Enabled = true;
                gdvSurveySearch.DataSource = null;
                gdvSurveySearch.DataBind();

                string survey = "" + Convert.ToString(Session["pin"]) + "/" + Convert.ToString(Session["pin1"]) + "/" + Convert.ToString(Session["pin2"]) + "/" + Convert.ToString(Session["pin3"]) + "/" + Convert.ToString(Session["pin4"]) + "/" + Convert.ToString(Session["pin5"]) + "/" + Convert.ToString(Session["pin6"]) + "/" + Convert.ToString(Session["pin7"]) + "/" + Convert.ToString(Session["pin8"]) + "";
                survey = survey.Trim('/');
                lblSurvey.Visible = true;
                lblSurveyDisp.Visible = true;
                lblSurveyDisp.Text = survey;
            }
            else
            {
                // clearall();
                txtsurvey.Text = "";
                ViewState["pin"] = null;
                ViewState["pin1"] = null;
                ViewState["pin2"] = null;
                ViewState["pin3"] = null;
                ViewState["pin4"] = null;
                ViewState["pin5"] = null;
                ViewState["pin6"] = null;
                ViewState["pin7"] = null;
                ViewState["pin8"] = null;

                Session["pin"] = null;
                Session["pin1"] = null;
                Session["pin2"] = null;
                Session["pin3"] = null;
                Session["pin4"] = null;
                Session["pin5"] = null;
                Session["pin6"] = null;
                Session["pin7"] = null;
                Session["pin8"] = null;
            }

            if (rpt_othr != "" && flag_Othr_Rpt != 2)
            {

                // clearall();


                ViewState["pin"] = null;
                ViewState["pin1"] = null;
                ViewState["pin2"] = null;
                ViewState["pin3"] = null;
                ViewState["pin4"] = null;
                ViewState["pin5"] = null;
                ViewState["pin6"] = null;
                ViewState["pin7"] = null;
                ViewState["pin8"] = null;

                Session["pin"] = null;
                Session["pin1"] = null;
                Session["pin2"] = null;
                Session["pin3"] = null;
                Session["pin4"] = null;
                Session["pin5"] = null;
                Session["pin6"] = null;
                Session["pin7"] = null;
                Session["pin8"] = null;
            }

            #endregion

        }

        #endregion[-----End of survey in Ah-1 allready-----]
 
    }
    protected void btnArea_Click(object sender, EventArgs e)
    {
        try
        {
            txtNewArea1.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea2.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea3.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea4.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea5.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea6.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea13.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea10.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea8.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea9.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea7.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea11.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            txtNewArea12.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
            btnSearchSurveyNo.Enabled = false;

            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_area').style.display = 'block';", true);
            Label65.Visible = false;
            Label65.Text = "";
            btnKshetraExit.Enabled = true;

            Panel41.Visible = true;
            txtNewArea1.Focus();
            DataSet ds = new DataSet();
            if (ViewState["dsshetra"] == null )
            {
                ds = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,net_culti_area_h,assessment,potkharaba_a_h,potkharaba_b_h,judi,na_area_h,na_assessment,old_mut_no", "ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(Session["pin"]) + "' and  pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and  pin4='" + Convert.ToString(Session["pin4"]) + "' and  pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and  pin7='" + Convert.ToString(Session["pin7"]) + "' and  pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
                if (((string)ViewState["newserve"] == "1") || (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0))
                {
                    ViewState["shetramain"] = ds;
                    ViewState["dsshetra"] = ds;

                }
                else
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('निवडलेल्या सर्वे क्रमांकासाठी क्षेत्र संबंधित माहिती उपलब्ध नाही');", true);
                    return;
                }
            }
            else
            {
                
                ds = (DataSet)ViewState["dsshetra"];
            }
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ViewState["dsshetra"] != null)
                {
                    txtNewArea1.Text = ds.Tables[0].Rows[0]["jirayat_area_h"].ToString();//jirayat
                    txtNewArea2.Text = ds.Tables[0].Rows[0]["bagayat_area_h"].ToString();//bagayat
                    txtNewArea3.Text = ds.Tables[0].Rows[0]["tari_area_h"].ToString();//tari
                    txtNewArea4.Text = ds.Tables[0].Rows[0]["varkas_area_h"].ToString();//warkas
                    txtNewArea5.Text = ds.Tables[0].Rows[0]["itar_area_h"].ToString();//itar
                    txtNewArea6.Text = ds.Tables[0].Rows[0]["net_culti_area_h"].ToString();//total
                    txtNewArea7.Text = ds.Tables[0].Rows[0]["assessment"].ToString();//assessment
                    txtNewArea8.Text = ds.Tables[0].Rows[0]["potkharaba_a_h"].ToString();//potkharaba1
                    txtNewArea9.Text = ds.Tables[0].Rows[0]["potkharaba_b_h"].ToString();//potkharaba2
                    txtNewArea10.Text = ds.Tables[0].Rows[0]["judi"].ToString();//judi
                    txtNewArea11.Text = ds.Tables[0].Rows[0]["na_area_h"].ToString();//na_area
                    txtNewArea12.Text = ds.Tables[0].Rows[0]["na_assessment"].ToString();//na_assessment

                    txtoldArea1.Text = ds.Tables[0].Rows[0]["jirayat_area_h"].ToString();//jirayat
                    txtoldArea2.Text = ds.Tables[0].Rows[0]["bagayat_area_h"].ToString();//bagayat
                    txtoldArea3.Text = ds.Tables[0].Rows[0]["tari_area_h"].ToString();//tari
                    txtoldArea4.Text = ds.Tables[0].Rows[0]["varkas_area_h"].ToString();//warkas
                    txtoldArea5.Text = ds.Tables[0].Rows[0]["itar_area_h"].ToString();//itar
                    txtoldArea6.Text = ds.Tables[0].Rows[0]["net_culti_area_h"].ToString();//total
                    txtoldArea7.Text = ds.Tables[0].Rows[0]["assessment"].ToString();//assessment
                    txtoldArea8.Text = ds.Tables[0].Rows[0]["potkharaba_a_h"].ToString();//potkharaba1
                    txtoldArea9.Text = ds.Tables[0].Rows[0]["potkharaba_b_h"].ToString();//potkharaba2
                    txtoldArea10.Text = ds.Tables[0].Rows[0]["judi"].ToString();//judi
                    txtoldArea11.Text = ds.Tables[0].Rows[0]["na_area_h"].ToString();//na_area
                    txtoldArea12.Text = ds.Tables[0].Rows[0]["na_assessment"].ToString();//na_assessment
                    txtoldArea13.Text = ds.Tables[0].Rows[0]["old_mut_no"].ToString();//// old mut no
                    ds = (DataSet)ViewState["shetramain"];


                    //For Area unit mismatch , Unit is correct area need to modify . This case is allowed by checking current unit on 12-06-2019

                    string khand_no_for_unit = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7", "khand_no", "ccode='" + Session["ccode"] + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'", "");

                    if (Convert.ToString(khand_no_for_unit) =="2")
                    {
                       
                        txtNewArea1.Text = "0.0000";
                        txtNewArea2.Text = "0.0000";
                        txtNewArea3.Text = "0.0000";
                        txtNewArea4.Text = "0.0000";
                        txtNewArea5.Text = "0.0000";
                        txtNewArea6.Text = "0.0000";
                        txtNewArea7.Text = "0.00";
                        txtNewArea8.Text = "0.0000";
                        txtNewArea9.Text = "0.0000";
                        txtNewArea10.Text = "0.0000";

                        txtNewArea1.Enabled = false;
                        txtNewArea2.Enabled = false;
                        txtNewArea3.Enabled = false;
                        txtNewArea4.Enabled = false;
                        txtNewArea5.Enabled = false;
                        txtNewArea6.Enabled = false;
                        txtNewArea7.Enabled = false;
                        txtNewArea8.Enabled = false;
                        txtNewArea9.Enabled = false;
                        txtNewArea10.Enabled = false;




                        txtNewArea11.Enabled = true;
                        txtNewArea12.Enabled = true;
                    }
                    else
                    {

                        txtNewArea11.Text = "0.0000";
                        txtNewArea12.Text = "0.0000";

                        txtNewArea11.Enabled = false;
                        txtNewArea12.Enabled = false;

                        txtNewArea1.Enabled = true;
                        txtNewArea2.Enabled = true;
                        txtNewArea3.Enabled = true;
                        txtNewArea4.Enabled = true;
                        txtNewArea5.Enabled = true;
                        txtNewArea6.Enabled = true;
                        txtNewArea7.Enabled = true;
                        txtNewArea8.Enabled = true;
                        txtNewArea9.Enabled = true;
                        txtNewArea10.Enabled = true;
                    }


                    //Based on na_area fields are allowed previously till 12-06-2019
                    //if (Convert.ToDecimal(ds.Tables[0].Rows[0]["na_area_h"]) == 0 )//Convert.ToString(dr_new_712[14]) == "1")
                    //{
                    //    txtNewArea11.Enabled = false;
                    //    txtNewArea12.Enabled = false;
                    //}
                    //else
                    //{
                    //    txtNewArea1.Enabled = false;
                    //    txtNewArea2.Enabled = false;
                    //    txtNewArea3.Enabled = false;
                    //    txtNewArea4.Enabled = false;
                    //    txtNewArea5.Enabled = false;
                    //    txtNewArea6.Enabled = false;
                    //    txtNewArea7.Enabled = false;
                    //    txtNewArea8.Enabled = false;
                    //    txtNewArea9.Enabled = false;
                    //    txtNewArea10.Enabled = false;
                    //}



                }
               
            }

            #region[--form7_area javasctipt calls--]

            txtNewArea1.Attributes.Add("onkeyup", "return TotalKshtra();");
            txtNewArea2.Attributes.Add("onkeyup", "return TotalKshtra();");
            txtNewArea3.Attributes.Add("onkeyup", "return TotalKshtra();");
            txtNewArea4.Attributes.Add("onkeyup", "return TotalKshtra();");
            txtNewArea5.Attributes.Add("onkeyup", "return TotalKshtra();");
            txtNewArea11.Attributes.Add("onkeyup", "return TotalKshtra();");
            txtNewArea8.Attributes.Add("onkeyup", "return TotalKshtra();");
            txtNewArea9.Attributes.Add("onkeyup", "return TotalKshtra();");


            txtNewArea11.Attributes.Add("onclick", "return  NaAreaclick();");
            txtNewArea1.Attributes.Add("onclick", "return Areaclick;");
            txtNewArea2.Attributes.Add("onclick", "return Areaclick();");
            txtNewArea3.Attributes.Add("onclick", "return Areaclick();");
            txtNewArea4.Attributes.Add("onclick", "return Areaclick();");
            txtNewArea5.Attributes.Add("onclick", "return Areaclick();");
            txtNewArea6.Attributes.Add("onclick", "return Areaclick();");
            txtNewArea7.Attributes.Add("onclick", "return Areaclick();");
            txtNewArea8.Attributes.Add("onclick", "return Areaclick();");
            txtNewArea9.Attributes.Add("onclick", "return Areaclick();");
            txtNewArea10.Attributes.Add("onclick", "return Areaclick();");

            # endregion[--form7_area javasctipt calls--]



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
            return;
        }
    }
    protected void btnOwner_Click(object sender, EventArgs e)
    {
        try
        {
            btnSearchSurveyNo.Enabled = false;
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_bhogvatdar').style.display = 'block';", true);
            Panel51.Visible = false;
            gdvOldBhogvatdar1.Focus();
            ViewState["SocietyTrans"] = "";
            txtsurvey.Enabled = false;
            Session["ccode"] = (string)Session["ccode"];
            DataSet ds = new DataSet();

            #region[--- For Seller Bhogavatdar ---]


            if ((DataSet)ViewState["grdOldkhata"] == null)
            {
                ds = con.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata", "(khata_no::int) as seller_khata_no,fname,mname,lname,topan_name,total_area_h as seller_area_tot,assessment as na_assessment,anne::int,pai,potkharaba,usrno,cast(0 as int) as tenure_code,'' as Checked,marked", "ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(Session["pin"]) + "' and  pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and  pin4='" + Convert.ToString(Session["pin4"]) + "' and  pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and  pin7='" + Convert.ToString(Session["pin7"]) + "' and  pin8='" + Convert.ToString(Session["pin8"]) + "'  and khata_no<>'' and mut_no < " + Convert.ToInt64(Session["imaginary_mutno"]) + " ", "khata_no::int,usrno");
                ViewState["orignal_sellers_ds"] = ds;
                if (ds == null || ds.Tables[0].Rows.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे/गट क्रमांकावर सर्व नावे कंस झाली आहेत');", true);
                }




                if (Convert.ToString(Session["pde_pin"]) != string.Empty)
                {

                    if(Session["area_corr_pde"] != null)
                    {
                        DataTable dt_area = (DataTable)Session["area_corr_pde"];



                        foreach( DataRow dr in ds.Tables[0].Select( " seller_khata_no='"+ Convert.ToString(dt_area.Rows[0]["khata_no"])+"' and  (seller_area_tot > 0  or potkharaba > 0 ) "))
                        {
                            dr["seller_area_tot"] = Convert.ToDecimal(dt_area.Rows[0]["corr_total_area_h"]);
                            dr["potkharaba"] = Convert.ToDecimal(dt_area.Rows[0]["corr_potkharaba"]);
                        }
                        ds.AcceptChanges();
                    }
                }



                gdvOldBhogvatdar1.DataSource = ds.Tables[0].DefaultView;
                gdvOldBhogvatdar1.DataBind();
                ViewState["Ds_toEnble"] = ds;
            }
            else
            {
                ds = (DataSet)ViewState["grdOldkhata"];
                if (ds == null || ds.Tables[0].Rows.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('सदर सर्व्हे/गट क्रमांकावर सर्व नावे कंस झाली आहेत');", true);
                }
                gdvOldBhogvatdar1.DataSource = ds.Tables[0].DefaultView;
                gdvOldBhogvatdar1.DataBind();
                ViewState["Ds_toEnble"] = ds;
            }

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToString(ds.Tables[0].Rows[i]["marked"]) == "Y")
                    {
                        gdvOldBhogvatdar1.Rows[i].Enabled = false;
                        Label larea = (Label)gdvOldBhogvatdar1.Rows[i].FindControl("Label7");
                        Label lassement = (Label)gdvOldBhogvatdar1.Rows[i].FindControl("Label8");
                        Label lpotkharaba = (Label)gdvOldBhogvatdar1.Rows[i].FindControl("lblColumn11");
                        larea.Text = "0.0000";
                        lassement.Text = "0.00";
                        lpotkharaba.Text = "0.0000";
                    }
                }
            }
            ViewState["grdOldkhata"] = ds;
            #endregion
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_bhogvatdar').style.display = 'block';", true);
            Panel51.Visible = true;
        }
        catch (Exception ex)
        {
            Trace.Warn("Exception Caught", "Exception: btnSubmit_Click", ex);
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }
    }
    protected void btnKshetraExit_Click(object sender, EventArgs e)
    {
        if (Convert.ToDouble(txtNewArea6.Text) > 0.0000 && Convert.ToDouble(txtNewArea11.Text) > 0.0000)
        {
            Label65.Visible = true;
            Label65.Text = "क्षेत्र लागवडीयोग्य किंवा  बिनशेती(एन.ए.क्षेत्र) यांपैकी एकाच प्रकारात भरता येइल.";
            Panel41.Visible = true;
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_area').style.display = 'block';", true);
        }
        else
        {
            try
            {
                Label65.Visible = false;
                DataSet dsgrd = new dsshetra();
                DataRow drq = dsgrd.Tables[0].NewRow();
                decimal total_area;
                decimal total_potkharaba;
                if (txtNewArea1.Text != "" && txtNewArea2.Text != "" && txtNewArea3.Text != "" && txtNewArea4.Text != "" && txtNewArea5.Text != "" && txtNewArea6.Text != "" && txtNewArea7.Text != "" && txtNewArea8.Text != "" && txtNewArea9.Text != "" && txtNewArea10.Text != "" && txtNewArea11.Text != "" && txtNewArea12.Text != "")
                {
                    decimal x = 0;
                    if (!(Decimal.TryParse(txtNewArea1.Text, out x)) || !(Decimal.TryParse(txtNewArea2.Text, out x)) || !(Decimal.TryParse(txtNewArea3.Text, out x)) || !(Decimal.TryParse(txtNewArea4.Text, out x)) || !(Decimal.TryParse(txtNewArea5.Text, out x)) || !(Decimal.TryParse(txtNewArea6.Text, out x)) || !(Decimal.TryParse(txtNewArea7.Text, out x)) || !(Decimal.TryParse(txtNewArea8.Text, out x)) || !(Decimal.TryParse(txtNewArea9.Text, out x)) || !(Decimal.TryParse(txtNewArea10.Text, out x)) || !(Decimal.TryParse(txtNewArea11.Text, out x)) || !(Decimal.TryParse(txtNewArea12.Text, out x)))
                    {
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('क्षेत्र संबंधी माहिती अंकात भरा');", true);
                        return;
                    }
                    else
                    {
                        total_area = Convert.ToDecimal(txtNewArea1.Text) + Convert.ToDecimal(txtNewArea2.Text) + Convert.ToDecimal(txtNewArea3.Text) + Convert.ToDecimal(txtNewArea4.Text) + Convert.ToDecimal(txtNewArea5.Text);
                        txtNewArea6.Text = total_area.ToString();
                        total_potkharaba = Convert.ToDecimal(txtNewArea8.Text) + Convert.ToDecimal(txtNewArea9.Text);

                        if (total_area == 0 && total_potkharaba == 0)
                        {
                            total_area = Convert.ToDecimal(txtNewArea11.Text);
                        }
                        DataRow dr_new_712 = (DataRow)Session["new712dr"];
                        if (dr_new_712 != null)
                        {
                            if (Convert.ToString(dr_new_712[14]) == "1")
                            {
                                if (Convert.ToDecimal(dr_new_712[15]) == total_area)
                                {
                                    if (Convert.ToDecimal(dr_new_712[17]) == total_potkharaba)
                                    {

                                    }
                                    else
                                    {
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('पोटखराबा क्षेत्र संबंधी योग्य माहिती भरा. पोटखराबा क्षेत्र " + Convert.ToDecimal(dr_new_712[17]) + " हे आहे ');", true);
                                        return;
                                    }

                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('क्षेत्र संबंधी योग्य माहिती भरा. क्षेत्र " + Convert.ToDecimal(dr_new_712[15]) + " हे आहे ');", true);
                                    return;
                                }
                            }
                            else
                            {
                                if (Convert.ToDecimal(dr_new_712[18]) != Convert.ToDecimal(txtNewArea11.Text))
                                {
                                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('एन.ए. क्षेत्र संबंधी योग्य माहिती भरा. एन.ए.क्षेत्र " + Convert.ToDecimal(dr_new_712[18]) + " हे आहे ');", true);
                                    return;
                                }

                            }
                        }

                    }
                    Session["total_potkharaba"] = total_potkharaba.ToString();
                    drq["jirayat_area_h"] = txtNewArea1.Text;
                    drq["bagayat_area_h"] = txtNewArea2.Text;
                    drq["tari_area_h"] = txtNewArea3.Text;
                    drq["varkas_area_h"] = txtNewArea4.Text;
                    drq["itar_area_h"] = txtNewArea5.Text;
                    drq["net_culti_area_h"] = txtNewArea6.Text;
                    drq["assessment"] = txtNewArea7.Text;
                    drq["potkharaba_a_h"] = txtNewArea8.Text;
                    drq["potkharaba_b_h"] = txtNewArea9.Text;
                    drq["judi"] = txtNewArea10.Text;
                    drq["na_area_h"] = txtNewArea11.Text;
                    drq["na_assessment"] = txtNewArea12.Text;
                    drq["old_mut_no"] = txtNewArea13.Text;
                    dsgrd.Tables[0].Rows.Add(drq);
                    ViewState["dsshetra"] = dsgrd;
                    ViewState["shetra"] = "2";

                    string change = "NO";
                    Session["Deal_area_old"] = "";
                    Session["Deal_area_new"] = "";
                    Session["Deal_area_old"] = "क्षेत्र :- \n";
                    if (txtoldArea1.Text.ToString() != txtNewArea1.Text.ToString() && (Convert.ToDecimal(txtoldArea1.Text) > 0 || Convert.ToDecimal(txtNewArea1.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "जिरायत : " + txtoldArea1.Text + "\n";
                        change = "YES";
                    }
                    if (txtoldArea2.Text.ToString() != txtNewArea2.Text.ToString() && (Convert.ToDecimal(txtoldArea2.Text) > 0 || Convert.ToDecimal(txtNewArea2.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "बागायत : " + txtoldArea2.Text + "\n";
                        change = "YES";
                    }
                    if (txtoldArea3.Text.ToString() != txtNewArea3.Text.ToString() && (Convert.ToDecimal(txtoldArea3.Text) > 0 || Convert.ToDecimal(txtNewArea3.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "तरी : " + txtoldArea3.Text + "\n";
                        change = "YES";
                    }
                    if (txtoldArea4.Text.ToString() != txtNewArea4.Text.ToString() && (Convert.ToDecimal(txtoldArea4.Text) > 0 || Convert.ToDecimal(txtNewArea4.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "वरकस : " + txtoldArea4.Text + "\n";
                        change = "YES";
                    }
                    if (txtoldArea5.Text.ToString() != txtNewArea5.Text.ToString() && (Convert.ToDecimal(txtoldArea5.Text) > 0 || Convert.ToDecimal(txtNewArea5.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "इतर : " + txtoldArea5.Text + "\n";
                        change = "YES";
                    }
                    if (txtoldArea10.Text.ToString() != txtNewArea10.Text.ToString() && (Convert.ToDecimal(txtoldArea10.Text) > 0 || Convert.ToDecimal(txtNewArea10.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "जुडी : " + txtoldArea10.Text + "\n";
                        change = "YES";
                    }
                    if (txtoldArea8.Text.ToString() != txtNewArea8.Text.ToString() && (Convert.ToDecimal(txtoldArea8.Text) > 0 || Convert.ToDecimal(txtNewArea8.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "पो.ख. वर्ग-१ : " + txtoldArea8.Text + "\n";
                        change = "YES";
                    }
                    if (txtoldArea9.Text.ToString() != txtNewArea9.Text.ToString() && (Convert.ToDecimal(txtoldArea9.Text) > 0 || Convert.ToDecimal(txtNewArea9.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "पो.ख. वर्ग-२  : " + txtoldArea9.Text + "\n";
                        change = "YES";
                    }
                    if (change == "YES")
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "एकुण लागवड योग्य  : " + txtoldArea6.Text + "\n";
                    }
                    else
                    {
                        Session["Deal_area_old"] = "";
                    }

                    if (txtoldArea7.Text.ToString() != txtNewArea7.Text.ToString() && (Convert.ToDecimal(txtoldArea7.Text) > 0 || Convert.ToDecimal(txtNewArea7.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "आकारणी : " + txtoldArea7.Text + "\n";
                        change = "YES";
                    }
                    if (txtoldArea11.Text.ToString() != txtNewArea11.Text.ToString() && (Convert.ToDecimal(txtoldArea11.Text) > 0 || Convert.ToDecimal(txtNewArea11.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "एन. ए .क्षेत्र : " + txtoldArea11.Text + "\n";
                        change = "YES";
                    }
                    if (txtoldArea12.Text.ToString() != txtNewArea12.Text.ToString() && (Convert.ToDecimal(txtoldArea12.Text) > 0 || Convert.ToDecimal(txtNewArea12.Text) > 0))
                    {
                        Session["Deal_area_old"] = Session["Deal_area_old"].ToString() + "एन. ए .आकारणी : " + txtoldArea12.Text + "\n";
                        change = "YES";
                    }

                    if (change == "YES")
                    {
                        Session["Deal_area_new"] = "क्षेत्र :- \n";

                        if (txtoldArea1.Text.ToString() != txtNewArea1.Text.ToString() && (Convert.ToDecimal(txtoldArea1.Text) > 0 || Convert.ToDecimal(txtNewArea1.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "जिरायत : " + txtNewArea1.Text + "\n";
                        }
                        if (txtoldArea2.Text.ToString() != txtNewArea2.Text.ToString() && (Convert.ToDecimal(txtoldArea2.Text) > 0 || Convert.ToDecimal(txtNewArea2.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "बागायत : " + txtNewArea2.Text + "\n";
                        }
                        if (txtoldArea3.Text.ToString() != txtNewArea3.Text.ToString() && (Convert.ToDecimal(txtoldArea3.Text) > 0 || Convert.ToDecimal(txtNewArea3.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "तरी : " + txtNewArea3.Text + "\n";
                        }
                        if (txtoldArea4.Text.ToString() != txtNewArea4.Text.ToString() && (Convert.ToDecimal(txtoldArea4.Text) > 0 || Convert.ToDecimal(txtNewArea4.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "वरकस : " + txtNewArea4.Text + "\n";
                        }
                        if (txtoldArea5.Text.ToString() != txtNewArea5.Text.ToString() && (Convert.ToDecimal(txtoldArea5.Text) > 0 || Convert.ToDecimal(txtNewArea5.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "इतर : " + txtNewArea5.Text + "\n";
                        }
                        if (txtoldArea10.Text.ToString() != txtNewArea10.Text.ToString() && (Convert.ToDecimal(txtoldArea10.Text) > 0 || Convert.ToDecimal(txtNewArea10.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "जुडी : " + txtNewArea10.Text + "\n";
                        }
                        if (txtoldArea8.Text.ToString() != txtNewArea8.Text.ToString() && (Convert.ToDecimal(txtoldArea8.Text) > 0 || Convert.ToDecimal(txtNewArea8.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "पो.ख. वर्ग-१ : " + txtNewArea8.Text + "\n";
                        }
                        if (txtoldArea9.Text.ToString() != txtNewArea9.Text.ToString() && (Convert.ToDecimal(txtoldArea9.Text) > 0 || Convert.ToDecimal(txtNewArea9.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "पो.ख. वर्ग-२  : " + txtNewArea9.Text + "\n";
                        }
                        Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "एकुण लागवड योग्य  : " + txtNewArea6.Text + "\n";

                        if (txtoldArea7.Text.ToString() != txtNewArea7.Text.ToString() && (Convert.ToDecimal(txtoldArea7.Text) > 0 || Convert.ToDecimal(txtNewArea7.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "आकारणी : " + txtNewArea7.Text + "\n";
                        }
                        if (txtoldArea11.Text.ToString() != txtNewArea11.Text.ToString() && (Convert.ToDecimal(txtoldArea11.Text) > 0 || Convert.ToDecimal(txtNewArea11.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "एन. ए .क्षेत्र : " + txtNewArea11.Text + "\n";
                        }
                        if (txtoldArea12.Text.ToString() != txtNewArea12.Text.ToString() && (Convert.ToDecimal(txtoldArea12.Text) > 0 || Convert.ToDecimal(txtNewArea12.Text) > 0))
                        {
                            Session["Deal_area_new"] = Session["Deal_area_new"].ToString() + "एन. ए .आकारणी : " + txtNewArea12.Text + "\n ";
                        }
                        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_area').style.display = 'block';", true);
                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('क्षेत्रातील माहिती साठवली.');", true);
                        Panel41.Visible = true;
                        btnKshetraExit.Enabled = false;
                        btnMainSave.Visible = true;
                        btnMainSave.Enabled = true;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('क्षेत्र संबंधी माहिती नसल्यास 0 भरा.');", true);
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
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
            }
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {

    }
    protected void btnback_Click(object sender, EventArgs e)
    {
        Panel41.Visible = false;
    }
    protected void gdvOldBhogvatdar1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_bhogvatdar').style.display = 'block';", true);
            Panel51.Visible = true;
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }
    }
    protected void gdvOldBhogvatdar1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
    protected void gdvOldBhogvatdar1_RowEditing1(object sender, GridViewEditEventArgs e)
    {
        try
        {

            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_bhogvatdar').style.display = 'block';", true);
            Panel51.Visible = true;
            gdvOldBhogvatdar1.EditIndex = e.NewEditIndex;
            // lbl_error_area.Visible = true;
            // lbl_error_area.Text = e.NewEditIndex.ToString();
            TextBox t6 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewEditIndex].FindControl("grd2text6");
            TextBox t7 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewEditIndex].FindControl("grd2text7");
            TextBox t8 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewEditIndex].FindControl("grd2text8");
            TextBox t9 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewEditIndex].FindControl("grd2text9");
            TextBox t11 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewEditIndex].FindControl("grd2text11");
            CheckBox chk = (CheckBox)gdvOldBhogvatdar1.Rows[e.NewEditIndex].FindControl("chkbrk");
            t9.Enabled = true;
            t6.Enabled = true; t7.Enabled = true; t8.Enabled = true;
            t11.Enabled = true;
            chk.Enabled = true;
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }
    }
    protected void gdvOldBhogvatdar1_SelectedIndexChanged1(object sender, EventArgs e)
    {
        try
        {

            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_bhogvatdar').style.display = 'block';", true);
            Panel51.Visible = true;
            if (gdvOldBhogvatdar1.Rows.Count > 0)
            {
                for (int index = 0; index < gdvOldBhogvatdar1.Rows.Count; index++)
                {

                    TextBox t6 = (TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text6");
                    TextBox t7 = (TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text7");
                    TextBox t8 = (TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text8");
                    TextBox t9 = (TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text9");

                    TextBox t11 = (TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text11");
                    t9.Enabled = true;
                    t6.Enabled = true; t7.Enabled = true; t8.Enabled = true;
                    t11.Enabled = true;

                    t6.Attributes.Add("onkeypress", "IsDigitAndDecimal(this,event)");
                    t7.Attributes.Add("onkeypress", "IsDigitAndDecimal(this,event)");
                    t8.Attributes.Add("onkeypress", "IsDigitAndDecimal(this,event)");
                    t11.Attributes.Add("onkeypress", "IsDigitAndDecimal(this,event)");
                }
            }

            //if (ds != null && ds.Tables[0].Rows.Count > 0)
            //{
            //    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            //    {
            //        if (Convert.ToString(ds.Tables[0].Rows[i]["marked"]) == "Y")
            //        {
            //            gdvOldBhogvatdar1.Rows[i].Enabled = false;
            //        }
            //    }
            //}


        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }
    }
    protected void gdvOldBhogvatdar1_SelectedIndexChanging1(object sender, GridViewSelectEventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_bhogvatdar').style.display = 'block';", true);
            Panel51.Visible = true;
            TextBox t6 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewSelectedIndex].FindControl("grd2text6");
            TextBox t7 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewSelectedIndex].FindControl("grd2text7");
            TextBox t8 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewSelectedIndex].FindControl("grd2text8");
            TextBox t9 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewSelectedIndex].FindControl("grd2text9");
            TextBox t11 = (TextBox)gdvOldBhogvatdar1.Rows[e.NewSelectedIndex].FindControl("grd2text11");
            CheckBox chkselect = (CheckBox)gdvOldBhogvatdar1.Rows[e.NewSelectedIndex].FindControl("chkselect");
            t9.Visible = true; t6.Visible = true; t7.Visible = true; t8.Visible = true; t11.Visible = true;
            chkselect.Checked = true;
            // hfTextArea.Value = t6.Text;
            //  hfTextValue.Value = t7.Text;

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
        }
    }
    protected void btnbackbgvt_Click(object sender, EventArgs e)
    {
        bindOldBhogvatdarData();

        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('माहिती साठवली...!!!');", true);
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_bhogvatdar').style.display = 'block';", true);
        Panel51.Visible = false;
        btnMainSave.Visible = true;
        btnMainSave.Enabled = true;
    }
    protected void btnbackbog_Click1(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_bhogvatdar').style.display = 'block';", true);
        Panel51.Visible = false;
    }
    protected void btnMainSave_Click(object sender, EventArgs e)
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
                        dbCommand.CommandType = CommandType.Text;
                        try
                        {
                            decimal F7karea = 0;
                            decimal F7kpotkharaba = 0;
                            decimal F7area = 0;
                            decimal F7potkharaba = 0;
                            decimal F7_assessment = 0;
                            decimal F7k_assessment = 0;
                            if ((string)ViewState["shetra"] != null && ViewState["shetra"].Equals("2"))
                            {
                                DataSet dsshtra = (DataSet)ViewState["dsshetra"];
                                DataSet dsshtramain = (DataSet)ViewState["shetramain"];
                                if (dsshtramain.Tables[0].Rows.Count > 0)
                                {
                                    if (dsshtramain.Tables[0].Rows[0][4].ToString() == "")
                                        dsshtramain.Tables[0].Rows[0][4] = 0; // 12
                                    if (dsshtramain.Tables[0].Rows[0][5].ToString() == "")
                                        dsshtramain.Tables[0].Rows[0][5] = 0; //18
                                    if (dsshtramain.Tables[0].Rows[0][6].ToString() == "")
                                        dsshtramain.Tables[0].Rows[0][6] = 0; //19
                                    if (dsshtramain.Tables[0].Rows[0][7].ToString() == "")
                                        dsshtramain.Tables[0].Rows[0][7] = 0; //20
                                    if (dsshtramain.Tables[0].Rows[0][8].ToString() == "")
                                        dsshtramain.Tables[0].Rows[0][8] = 0;//21
                                    if (dsshtramain.Tables[0].Rows[0][9].ToString() == "")
                                        dsshtramain.Tables[0].Rows[0][9] = 0;//24
                                    if (dsshtramain.Tables[0].Rows[0][11].ToString() == "")
                                        dsshtramain.Tables[0].Rows[0][11] = 0; //31
                                }
                                if (dsshtra.Tables[0].Rows.Count > 0)
                                {
                                    if (dsshtra.Tables[0].Rows[0][0].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][0] = 0;
                                    if (dsshtra.Tables[0].Rows[0][1].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][1] = 0;
                                    if (dsshtra.Tables[0].Rows[0][2].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][2] = 0;
                                    if (dsshtra.Tables[0].Rows[0][3].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][3] = 0;
                                    if (dsshtra.Tables[0].Rows[0][4].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][4] = 0;
                                    if (dsshtra.Tables[0].Rows[0][5].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][5] = 0;
                                    if (dsshtra.Tables[0].Rows[0][6].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][6] = 0;
                                    if (dsshtra.Tables[0].Rows[0][7].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][7] = 0;
                                    if (dsshtra.Tables[0].Rows[0][8].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][8] = 0;
                                    if (dsshtra.Tables[0].Rows[0][9].ToString() == "")
                                        dsshtra.Tables[0].Rows[0][9] = 0;
                                }
                                if (Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["na_area_h"]) > 0)
                                {
                                    F7area = Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["na_area_h"]);
                                    F7potkharaba = 0;
                                    F7_assessment = Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["na_assessment"]);
                                }
                                else
                                {
                                    F7area = Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["net_culti_area_h"]);
                                    F7potkharaba = Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["potkharaba_a_h"]) + Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["potkharaba_b_h"]);
                                    F7_assessment = Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["assessment"]);
                                }
                            }
                            else
                            {
                                DataTable dt = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,net_culti_area_h,assessment,potkharaba_a_h,potkharaba_b_h,judi,na_area_h,na_assessment,old_mut_no", "ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(Session["pin"]) + "' and  pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and  pin4='" + Convert.ToString(Session["pin4"]) + "' and  pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and  pin7='" + Convert.ToString(Session["pin7"]) + "' and  pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    if (Convert.ToDecimal(dt.Rows[0]["na_area_h"]) > 0)
                                    {
                                        F7area = Convert.ToDecimal(dt.Rows[0]["na_area_h"]);
                                        F7potkharaba = 0;
                                        F7k_assessment = Convert.ToDecimal(dt.Rows[0]["na_assessment"]);
                                    }
                                    else
                                    {
                                        F7area = Convert.ToDecimal(dt.Rows[0]["net_culti_area_h"]);
                                        F7potkharaba = Convert.ToDecimal(dt.Rows[0]["potkharaba_a_h"]) + Convert.ToDecimal(dt.Rows[0]["potkharaba_b_h"]);
                                        F7_assessment = Convert.ToDecimal(dt.Rows[0]["assessment"]);
                                    }
                                }
                            }
                            DataSet ds_pins = (DataSet)ViewState["grdOldkhata"];
                            DataSet dspin = new DataSet();
                            DataSet grdOldkhata = (DataSet)ViewState["grdOldkhata"];
                            if (grdOldkhata != null)
                            {
                                if (grdOldkhata.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i <= grdOldkhata.Tables[0].Rows.Count - 1; i++)
                                    {
                                        if (Convert.ToString(grdOldkhata.Tables[0].Rows[i]["marked"]) != "Y")
                                        {
                                            F7karea = F7karea + Convert.ToDecimal(grdOldkhata.Tables[0].Rows[i]["seller_area_tot"]);
                                            F7kpotkharaba = F7kpotkharaba + Convert.ToDecimal(grdOldkhata.Tables[0].Rows[i]["potkharaba"]);
                                            F7k_assessment = F7k_assessment + Convert.ToDecimal(grdOldkhata.Tables[0].Rows[i]["na_assessment"]);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                //and marked <> 'Y'
                                DataTable dt = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata", "(khata_no::int) as seller_khata_no,fname,mname,lname,topan_name,total_area_h as seller_area_tot,assessment as na_assessment,anne::int,pai,potkharaba,usrno,cast(0 as int) as tenure_code,'' as Checked,marked", "ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(Session["pin"]) + "' and  pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and  pin4='" + Convert.ToString(Session["pin4"]) + "' and  pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and  pin7='" + Convert.ToString(Session["pin7"]) + "' and  pin8='" + Convert.ToString(Session["pin8"]) + "'  and khata_no<>'' and mut_no < " + Convert.ToInt64(Session["imaginary_mutno"]) + "", "khata_no::int,usrno");
                                if (dt.Rows.Count > 0)
                                {
                                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                                    {
                                        if (Convert.ToString(dt.Rows[i]["marked"]) != "Y")
                                        {
                                            F7karea = F7karea + Convert.ToDecimal(dt.Rows[i]["seller_area_tot"]);
                                            F7kpotkharaba = F7kpotkharaba + Convert.ToDecimal(dt.Rows[i]["potkharaba"]);
                                            F7k_assessment = F7k_assessment + Convert.ToDecimal(dt.Rows[i]["na_assessment"]);
                                        }
                                    }
                                }
                            }
                            if (Convert.ToDecimal(F7karea) == Convert.ToDecimal(F7area))
                            {
                                if ((Convert.ToDecimal(F7potkharaba) == Convert.ToDecimal(F7kpotkharaba)) || (Convert.ToDecimal(F7kpotkharaba) == 0))
                                {

                                    if (Convert.ToDecimal(F7_assessment) == Convert.ToDecimal(F7k_assessment))
                                    {

                                        // DataTable dtf7a = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_area", "jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,net_culti_area_h,assessment,potkharaba_a_h,potkharaba_b_h,judi,na_area_h,na_assessment,old_mut_no", "ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(Session["pin"]) + "' and  pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and  pin4='" + Convert.ToString(Session["pin4"]) + "' and  pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and  pin7='" + Convert.ToString(Session["pin7"]) + "' and  pin8='" + Convert.ToString(Session["pin8"]) + "'", "");
                                        string change = string.Empty;
                                        if ((string)ViewState["shetra"] != null && ViewState["shetra"].Equals("2"))
                                        {
                                            DataSet dsshtra = (DataSet)ViewState["dsshetra"];
                                            DataSet dsshtramain = (DataSet)ViewState["shetramain"];
                                            //jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,net_culti_area_h,assessment,potkharaba_a_h,potkharaba_b_h,judi,na_area_h,na_assessment,old_mut_no
                                            decimal toatal_area_h = 0;
                                            if (Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["na_area_h"]) > 0)
                                            {
                                                toatal_area_h = Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["na_area_h"]);
                                            }
                                            else
                                            {
                                                toatal_area_h = Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["net_culti_area_h"]) + Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["potkharaba_a_h"]) + Convert.ToDecimal(dsshtra.Tables[0].Rows[0]["potkharaba_b_h"]);
                                            }

                                            if (Session["area_corr_pde"] != null)
                                            {

                                                con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h_old,bagayat_area_h_old, tari_area_h_old, varkas_area_h_old, itar_area_h_old,net_culti_area_h_old, assessment_old, potkharaba_a_h_old, potkharaba_b_h_old,judi_old, na_area_h_old, na_assessment_old, jirayat_area_h_new, bagayat_area_h_new, tari_area_h_new, varkas_area_h_new,itar_area_h_new,net_culti_area_h_new, assessment_new, potkharaba_a_h_new, potkharaba_b_h_new,judi_new,na_area_h_new,na_assessment_new,total_area_h_new,talathi_sevarthid,old_mut_no", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["jirayat_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["bagayat_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["tari_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["varkas_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["itar_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["net_culti_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["assessment"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["judi"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["na_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["na_assessment"]) + "'      ,'" + Convert.ToString(dsshtra.Tables[0].Rows[0]["jirayat_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["bagayat_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["tari_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["varkas_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["itar_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["net_culti_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["assessment"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["judi"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["na_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["na_assessment"]) + "' ,'" + Convert.ToString(toatal_area_h) + "' ,'" + Convert.ToString(Session["UserName"]) + "', '" + Convert.ToString(((DataTable)Session["area_corr_pde"]).Rows[0]["application_id"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            }
                                            else
                                            {
                                                con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h_old,bagayat_area_h_old, tari_area_h_old, varkas_area_h_old, itar_area_h_old,net_culti_area_h_old, assessment_old, potkharaba_a_h_old, potkharaba_b_h_old,judi_old, na_area_h_old, na_assessment_old, jirayat_area_h_new, bagayat_area_h_new, tari_area_h_new, varkas_area_h_new,itar_area_h_new,net_culti_area_h_new, assessment_new, potkharaba_a_h_new, potkharaba_b_h_new,judi_new,na_area_h_new,na_assessment_new,total_area_h_new,talathi_sevarthid", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["jirayat_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["bagayat_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["tari_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["varkas_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["itar_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["net_culti_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["assessment"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["judi"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["na_area_h"]) + "','" + Convert.ToString(dsshtramain.Tables[0].Rows[0]["na_assessment"]) + "'      ,'" + Convert.ToString(dsshtra.Tables[0].Rows[0]["jirayat_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["bagayat_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["tari_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["varkas_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["itar_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["net_culti_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["assessment"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["potkharaba_a_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["potkharaba_b_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["judi"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["na_area_h"]) + "','" + Convert.ToString(dsshtra.Tables[0].Rows[0]["na_assessment"]) + "' ,'" + Convert.ToString(toatal_area_h) + "' ,'" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            }
                                            change = "Yes";
                                        }
                                        if (grdOldkhata != null)
                                        {
                                            DataTable dt = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata", "(khata_no::int) as seller_khata_no,fname,mname,lname,topan_name,total_area_h as seller_area_tot,assessment as na_assessment,anne::int,pai,potkharaba,usrno,cast(0 as int) as tenure_code,'' as Checked,marked", "ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(Session["pin"]) + "' and  pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and  pin4='" + Convert.ToString(Session["pin4"]) + "' and  pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and  pin7='" + Convert.ToString(Session["pin7"]) + "' and  pin8='" + Convert.ToString(Session["pin8"]) + "'  and khata_no<>'' and mut_no < " + Convert.ToInt64(Session["imaginary_mutno"]) + "", "khata_no::int,usrno");
                                            if (dt.Rows.Count > 0)
                                            {
                                                if (grdOldkhata.Tables[0].Rows.Count > 0)
                                                {
                                                    ////for (int i = 0; i < grdOldkhata.Tables[0].Rows.Count; i++)
                                                    ////{
                                                    ////    //(khata_no::int) as seller_khata_no,fname,mname,lname,topan_name,total_area_h as seller_area_tot,assessment as na_assessment,anne::int,pai,potkharaba,usrno,cast(0 as int) as tenure_code,'' as Checked,marked
                                                    ////    con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name,marked,total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new,talathi_sevarthid", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["seller_khata_no"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["fname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["mname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["lname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["topan_name"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["marked"]) + "','" + Convert.ToString(dt.Rows[i]["seller_area_tot"]) + "','" + Convert.ToString(dt.Rows[i]["na_assessment"]) + "','" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["seller_area_tot"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["na_assessment"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["potkharaba"]) + "','" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                    ////}

                                                    for (int i = 0; i < grdOldkhata.Tables[0].Rows.Count; i++)
                                                    {
                                                        if (Convert.ToString(grdOldkhata.Tables[0].Rows[i]["checked"]) == "YES")
                                                        {
                                                            //(khata_no::int) as seller_khata_no,fname,mname,lname,topan_name,total_area_h as seller_area_tot,assessment as na_assessment,anne::int,pai,potkharaba,usrno,cast(0 as int) as tenure_code,'' as Checked,marked

                                                            if (Session["area_corr_pde"] != null)
                                                            {
                                                                con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name,marked,total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new,talathi_sevarthid,old_mut_no", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["seller_khata_no"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["fname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["mname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["lname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["topan_name"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["marked"]) + "','" + Convert.ToString(dt.Rows[i]["seller_area_tot"]) + "','" + Convert.ToString(dt.Rows[i]["na_assessment"]) + "','" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["seller_area_tot"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["na_assessment"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["potkharaba"]) + "','" + Convert.ToString(Session["UserName"]) + "', '" + Convert.ToString(((DataTable)Session["area_corr_pde"]).Rows[0]["application_id"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                            }
                                                            else
                                                            {
                                                                con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name,marked,total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new,talathi_sevarthid", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["seller_khata_no"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["fname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["mname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["lname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["topan_name"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["marked"]) + "','" + Convert.ToString(dt.Rows[i]["seller_area_tot"]) + "','" + Convert.ToString(dt.Rows[i]["na_assessment"]) + "','" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["seller_area_tot"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["na_assessment"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["potkharaba"]) + "','" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                            }
                                                        }
                                                        else if (Session["area_corr_pde"] != null)
                                                        {
                                                            con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_f7k", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, topan_name,marked,total_area_h_old, assessment_old, potkharaba_old, total_area_h_new,assessment_new, potkharaba_new,talathi_sevarthid,old_mut_no", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["seller_khata_no"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["fname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["mname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["lname"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["topan_name"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["marked"]) + "','" + Convert.ToString(dt.Rows[i]["seller_area_tot"]) + "','" + Convert.ToString(dt.Rows[i]["na_assessment"]) + "','" + Convert.ToString(dt.Rows[i]["potkharaba"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["seller_area_tot"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["na_assessment"]) + "','" + Convert.ToString(grdOldkhata.Tables[0].Rows[i]["potkharaba"]) + "','" + Convert.ToString(Session["UserName"]) + "', '" + Convert.ToString(((DataTable)Session["area_corr_pde"]).Rows[0]["application_id"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                                        }
                                                    }
                                                    change = "Yes";
                                                }
                                            }
                                        }

                                        //Session["Form1tenure_text"] = ddltenure.SelectedItem.Text.ToString();
                                        //Session["Form1uncultivable"] = ddluncultivable.SelectedIndex;
                                        //Session["Form1uncultivable_text"] = ddluncultivable.SelectedItem.Text.ToString();


                                        //if (Convert.ToString(Session["Form1"]) == "Yes")
                                        //{
                                        //    con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_area_corr_form1", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, tenure_code,tenure_text,total_area_h, uncultivable_code,uncultivable_text, uncultivable_h, net_cultivable_h,assessment,talathi_sevarthid", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "','" + Convert.ToString(Session["Form1tenure"]) + "','" + Convert.ToString(Session["Form1tenure_text"]) + "', '" + Convert.ToString(Session["Form1TotalArea"]) + "','" + Convert.ToString(Session["Form1uncultivable"]) + "','" + Convert.ToString(Session["Form1uncultivable_text"]) + "','" + Convert.ToString(Session["Form1PotArea"]) + "','" + Convert.ToString(Session["Form1CultiArea"]) + "','" + Convert.ToString(Session["Form1Assessment"]) + "','" + Convert.ToString(Session["UserName"]) + "'", Convert.ToString(Session["UserName"]), ref dbCommand);
                                        //    change = "Yes";
                                        //}
                                        if (change == "Yes")
                                        {
                                            con.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_type,mut_name,time", "'" + (string)Session["ccode"] + "','" + Convert.ToString(Session["pin"]) + "','" + Convert.ToString(Session["pin1"]) + "','" + Convert.ToString(Session["pin2"]) + "','" + Convert.ToString(Session["pin3"]) + "','" + Convert.ToString(Session["pin4"]) + "','" + Convert.ToString(Session["pin5"]) + "','" + Convert.ToString(Session["pin6"]) + "','" + Convert.ToString(Session["pin7"]) + "','" + Convert.ToString(Session["pin8"]) + "',113,'आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती करणे',now()", Convert.ToString(Session["UserName"]), ref dbCommand);
                                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('माहिती साठवली...!!! सदर माहिती तहसीलदारांच्या मान्येतेसाठी युजर क्रियेशन मॉड्युल मध्ये मान्यतेसाठी उपलब्ध झाली आहे . तहसीलदारांच्या मान्येतेनंतर सर्व्हे क्रमांक आदेशाने ७/१२ वरील क्षेत्राची दुरुस्ती करणे हा फेरफार घेण्यासाठी ई-फेरफार अज्ञावली मध्ये उपलब्ध होतील याची नोंद घ्यावी.');", true);
                                        }

                                        if (Convert.ToString(Session["app_id"]) != string.Empty)
                                        {
                                            PdeWebService.PdeEferfarWebserviceSoapClient pdeservice = new PdeWebService.PdeEferfarWebserviceSoapClient();
                                            pdeservice.SetApplicationStatusMutno(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["app_id"]), Convert.ToString(Session["mut_type"]), "", "", "", "", 1, "", "");
                                        }

                                        Session["Form1TotalArea"] = string.Empty;
                                        Session["Form1CultiArea"] = string.Empty;
                                        Session["Form1Assessment"] = string.Empty;
                                        Session["Form1PotArea"] = string.Empty;
                                        Session["Form1tenure"] = string.Empty;
                                        Session["Form1uncultivable"] = string.Empty;
                                        Session["Form1"] = string.Empty;
                                        Session["Form1tenure_text"] = string.Empty;
                                        Session["Form1uncultivable_text"] = string.Empty;
                                        ViewState["dsshetra"] = null;
                                        ViewState["grdOldkhata"] = null;
                                        ViewState["grdOldkhata"] = null;
                                        ViewState["dsshetra"] = null;
                                        ViewState["shetramain"] = null;

                                        btnMainSave.Visible = false;
                                        btnMainSave.Enabled = false;
                                        lblSurvey.Visible = false;
                                        lblSurveyDisp.Visible = false;
                                        btnArea.Enabled = false;
                                        btnOwner.Enabled = false;
                                        txtsurvey.Enabled = true;
                                        btnSearchSurveyNo.Enabled = true;
                                        txtsurvey.Text = string.Empty;



                                        Session["pde_pin"] = string.Empty;
                                        Session["pde_pin1"] = string.Empty;
                                        Session["pde_pin2"] = string.Empty;
                                        Session["pde_pin3"] = string.Empty;
                                        Session["pde_pin4"] = string.Empty;
                                        Session["pde_pin5"] = string.Empty;
                                        Session["pde_pin6"] = string.Empty;
                                        Session["pde_pin7"] = string.Empty;
                                        Session["pde_pin8"] = string.Empty;


                                        dbTransaction.Commit();
                                    }
                                    else
                                    {
                                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('आकारणी संबंधी योग्य माहिती भरा. दुरुस्त्या केल्यानंतर ७ वरील  आकारणी " + F7_assessment + " हे आहे व भोगवटदारांच्या नावासमोरील  आकारणी " + F7k_assessment + " हे आहे. योग्य ती दुरुस्ती करुन माहिती साठवावी.');", true);
                                            return;
                                    }


                                }
                                else
                                {
                                    if (F7kpotkharaba != 0)
                                    {
                                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('पोटखराब संबंधी योग्य माहिती भरा. दुरुस्त्या केल्यानंतर ७ वरील  पोटखराब  क्षेत्र " + F7potkharaba + " हे आहे व भोगवटदारांच्या नावासमोरील  पोटखराब  क्षेत्र " + F7kpotkharaba + " हे आहे. योग्य ती दुरुस्ती करुन माहिती साठवावी.');", true);
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('क्षेत्र संबंधी योग्य माहिती भरा. दुरुस्त्या केल्यानंतर ७ वरील क्षेत्र " + F7area + " हे आहे व भोगवटदारांच्या नावासमोरील क्षेत्र " + F7karea + " हे आहे. योग्य ती दुरुस्ती करुन माहिती साठवावी.');", true);
                                return;
                            }

                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["UserName"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);
                        }
                    }
                }
                connection.Close();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('कृपया,योग्यरित्या माहिती भरुन साठवा करा..!');", true);
        }
    }
    protected void btnCan_Click(object sender, EventArgs e)
    {
        btnMainSave.Visible = false;
        btnMainSave.Enabled = false;       
        btnArea.Enabled = false;
        btnOwner.Enabled = false;
        if (Convert.ToString(Session["pde_pin"]) == string.Empty)
        {
            lblSurvey.Visible = false;
            lblSurveyDisp.Visible = false;
            txtsurvey.Enabled = true;
            btnSearchSurveyNo.Enabled = true;
        }
        else
        {
            lblSurvey.Visible = true;
            lblSurveyDisp.Visible = true;
            txtsurvey.Enabled = false;
            btnSearchSurveyNo.Enabled = false;
        }
        gdvSurveySearch.DataSource = null;
        gdvSurveySearch.DataBind();
        gdvOldBhogvatdar1.DataSource = null;
        gdvOldBhogvatdar1.DataBind();
        txtsurvey.Text = string.Empty;
        ViewState["dsshetra"] = null;
        ViewState["grdOldkhata"] = null;
    }
    protected void grd2text6_TextChanged(object sender, EventArgs e)
    {

    }

    private void createTbl(ref DataTable TableName, string colName, int Number_cols)
    {
        try
        {
            //[-- this function is to create table --]
            string[] strSplitArr = colName.Split(',');
            TableName.Columns.Clear();
            for (int i = 0; i < Number_cols; i++)
                TableName.Columns.Add(strSplitArr[i]);
            TableName.AcceptChanges();
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            //string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            // ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('" + Convert.ToString(Session["Error"]) + "');", true);

        }
    }


    protected void bindOldBhogvatdarData()
    {
        DataSet dsgrd1 = ((DataSet)ViewState["grdOldkhata"]).Clone();
        DataSet dsgrd2 = ((DataSet)ViewState["grdOldkhata"]).Clone();
        string flag = "NonCheck";
        if (gdvOldBhogvatdar1.Rows.Count > 0)
        {
            for (int index = 0; index < gdvOldBhogvatdar1.Rows.Count; index++)
            {
                CheckBox chkselect = (CheckBox)gdvOldBhogvatdar1.Rows[index].FindControl("chkselect");
                
                DataRow drq1 = dsgrd1.Tables[0].NewRow();
                flag = "Checked";
                drq1["seller_khata_no"] = ((TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text1")).Text;
                ViewState["seller_khata_no"] = drq1["seller_khata_no"];
                drq1["fname"] = ((TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text2")).Text;
                drq1["mname"] = ((TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text3")).Text;
                drq1["lname"] = ((TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text4")).Text;
                drq1["topan_name"] = ((TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text5")).Text;
                drq1["seller_area_tot"] = ((TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text6")).Text;
                drq1["na_assessment"] = ((TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text7")).Text;
                drq1["potkharaba"] = ((TextBox)gdvOldBhogvatdar1.Rows[index].FindControl("grd2text11")).Text;
                drq1["usrno"] = ((Label)gdvOldBhogvatdar1.Rows[index].FindControl("lblColumn10")).Text;
                drq1["tenure_code"] = 0;
                if (chkselect.Checked == true)
                {
                    drq1["Checked"] = "YES";
                }
                else
                {
                    drq1["Checked"] = "NO";
                }
                drq1["marked"] = ((Label)gdvOldBhogvatdar1.Rows[index].FindControl("lblMarked")).Text;
                dsgrd1.Tables[0].Rows.Add(drq1);
            }
        }
        ViewState["grdOldkhata"] = dsgrd1;
    }
    protected void btnform1_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_area').style.display = 'block';", true);
        PanelForm1.Visible = true;
        con.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddltenure, Convert.ToString(Session["SchemaName"]) +".m_tenure", "tenure_code,tenure_name", "tenure_code in (1,2,3,4)", "tenure_code");
        con.funSetDropDownList(Convert.ToString(Session["DataBaseName"]), ref ddluncultivable, Convert.ToString(Session["SchemaName"]) + ".m_uncultivable_type", "uncultivable_code,uncultivable_name", "uncultivable_code<>0", "uncultivable_code");

        DataTable dt = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form1", "tenure_code,total_area_h,uncultivable_code,uncultivable_h,net_cultivable_h,assessment", "ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(Session["pin"]) + "' and  pin1='" + Convert.ToString(Session["pin1"]) + "' and  pin2='" + Convert.ToString(Session["pin2"]) + "' and  pin3='" + Convert.ToString(Session["pin3"]) + "' and  pin4='" + Convert.ToString(Session["pin4"]) + "' and  pin5='" + Convert.ToString(Session["pin5"]) + "' and  pin6='" + Convert.ToString(Session["pin6"]) + "' and  pin7='" + Convert.ToString(Session["pin7"]) + "' and  pin8='" + Convert.ToString(Session["pin8"]) + "'  ", "");
        if(dt != null && dt.Rows.Count > 0)
        {
            txtForm1TotalArea.Text = Convert.ToString(dt.Rows[0]["total_area_h"]);
            txtForm1CultiArea.Text = Convert.ToString(dt.Rows[0]["net_cultivable_h"]);
            txtForm1Assessment.Text = Convert.ToString(dt.Rows[0]["assessment"]);
            txtForm1PotArea.Text = Convert.ToString(dt.Rows[0]["uncultivable_h"]);
            ddltenure.SelectedIndex = Convert.ToInt32(dt.Rows[0]["tenure_code"]);
            ddluncultivable.SelectedIndex = Convert.ToInt32(dt.Rows[0]["uncultivable_code"]);
        }
        else
        {
            dt = obj.funReturnDataTable(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form1", "tenure_code,total_area_h,uncultivable_code,uncultivable_h,net_cultivable_h,assessment", "ccode = '" + (string)Session["ccode"] + "' and  pin='" + Convert.ToString(Session["pin"]) + "' ", "");
            if (dt != null && dt.Rows.Count > 0)
            {
                txtForm1TotalArea.Text = Convert.ToString(dt.Rows[0]["total_area_h"]);
                txtForm1CultiArea.Text = Convert.ToString(dt.Rows[0]["net_cultivable_h"]);
                txtForm1Assessment.Text = Convert.ToString(dt.Rows[0]["assessment"]);
                txtForm1PotArea.Text = Convert.ToString(dt.Rows[0]["uncultivable_h"]);
                ddltenure.SelectedIndex = Convert.ToInt32(dt.Rows[0]["total_area_h"]);
                ddluncultivable.SelectedIndex = Convert.ToInt32(dt.Rows[0]["uncultivable_code"]);
            }
            

        }
    }
    protected void btnForm1Save_Click(object sender, EventArgs e)
    {

        if (ddltenure.SelectedIndex != 0)
        {
            //if (ddluncultivable.SelectedIndex != 0)
            //{
                Session["Form1TotalArea"] = txtForm1TotalArea.Text;
                Session["Form1CultiArea"] = txtForm1CultiArea.Text;
                Session["Form1Assessment"] = txtForm1Assessment.Text;
                Session["Form1PotArea"] = txtForm1PotArea.Text;
                Session["Form1tenure"] = ddltenure.SelectedIndex;
                Session["Form1tenure_text"] = ddltenure.SelectedItem.Text.ToString();
                Session["Form1uncultivable"] = ddluncultivable.SelectedIndex;
                Session["Form1uncultivable_text"] = ddluncultivable.SelectedItem.Text.ToString();
                Session["Form1"] = "Yes";
                ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_area').style.display = 'block';", true);
                PanelForm1.Visible = true;
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('आकारबंद क्षेत्राची माहिती साठवली.');", true);
                btnForm1Save.Enabled = false;
                btnMainSave.Visible = true;
                btnMainSave.Enabled = true;
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('आकारबंद क्षेत्राची भूधारणा पद्धती निवडा.');", true);
            //}
        }
        else
        {
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "PopupScript", "alert('आकारबंद क्षेत्राची भूधारणा पद्धती निवडा.');", true);
        }
    }
    protected void btnForm1Cancel_Click(object sender, EventArgs e)
    {

    }
    protected void btnForm1Back_Click(object sender, EventArgs e)
    {
        PanelForm1.Visible = false;
    }
    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
      

       GridViewRow gvr = ((GridViewRow)((Control)sender).Parent.Parent);

       int i = gvr.RowIndex ;
       if (((CheckBox)gdvOldBhogvatdar1.Rows[i].FindControl("chkselect")).Checked == true)
       {
           TextBox t6 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text6");
           TextBox t7 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text7");
           TextBox t8 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text8");
           TextBox t9 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text9");
           TextBox t11 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text11");
           CheckBox chkselect = (CheckBox)gdvOldBhogvatdar1.Rows[i].FindControl("chkselect");
           t9.Visible = true; t6.Visible = true; t7.Visible = true; t8.Visible = true; t11.Visible = true;
           chkselect.Checked = true;
          //CheckBox chkselect = (CheckBox)gdvOldBhogvatdar1.Rows[i].FindControl("chkselect");

          //   Label lblKhata = (Label)gvr.FindControl("lblColumn1");
       }
       else
       {
           TextBox t6 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text6");
           TextBox t7 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text7");
           TextBox t8 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text8");
           TextBox t9 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text9");
           TextBox t11 = (TextBox)gdvOldBhogvatdar1.Rows[i].FindControl("grd2text11");
           CheckBox chkselect = (CheckBox)gdvOldBhogvatdar1.Rows[i].FindControl("chkselect");
           t9.Visible = false; t6.Visible = false; t7.Visible = false; t8.Visible = false; t11.Visible = false;

           Label larea = (Label)gdvOldBhogvatdar1.Rows[i].FindControl("Label7");
           Label lassement = (Label)gdvOldBhogvatdar1.Rows[i].FindControl("Label8");
           Label lpotkharaba = (Label)gdvOldBhogvatdar1.Rows[i].FindControl("lblColumn11");

           t6.Text = larea.Text.ToString();
           t7.Text = lassement.Text.ToString();
           t11.Text = lpotkharaba.Text.ToString(); 




           //chkselect.Checked = true;

       }
    }
    protected void chkeffect_CheckedChanged(object sender, EventArgs e)
    {

    }
}