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
using System.Text.RegularExpressions;


public partial class sec155_pgFerfarNoCreation_6cWaras : System.Web.UI.Page
{

    clscommonfun con;
    clsCommonFunction cls;
    string page_name = "sec155_pgFerfarNoCreation_6cWaras";

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        con = new clscommonfun((clsUser)Session["User"]);
        cls = new clsCommonFunction((clsUser)Session["User"]);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {

                Session["mut_no"] = string.Empty;
                Session["mut_type"] = string.Empty;
                Session["waras_vfvi_no"] = string.Empty;
                Session["mut_name"] = string.Empty;

                Session["page_heading"] = "फेरफार क्रमांक तयार करणे";
                string o_mut_set = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "last_mut_no_flag", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
                if (o_mut_set != "True")
                {
                    string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक तयार करण्यापुर्वी ई - फेरफार अज्ञावली मधिल शेवटचा फेरफार अद्यावत करने या पर्यायाचा उपयोग करावा.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }



                //int Tah_approve = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cd", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and lock_flag<>'Lock' and approve_flag_tah='' ", "");
                //if (Tah_approve > 0)
                //{
                //    btnFerfarCreation.Enabled = false;
                //    btnFerfarVI.Enabled = false;
                //    string popupScript = "<script language='javascript'>alert(' चुक दुरुस्ती फेरफाराचा फेरफार क्रमांक तयार करण्यासाठी, यापुर्वी जे परशिष्ट - क तयार केले आहे, त्यासाठी युजर क्रिएशन या अज्ञावली द्वारे तहसिलदारांची मान्यता घेणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                //    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                //    return;
                //}


                //int village_trans_cnt = 0;
                //string max_vill_trans_cnt = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_new_cd", " max(edit_trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and lock_flag='Lock' ", "");

                //if (max_vill_trans_cnt == "")
                //{
                //    village_trans_cnt = 1;
                //}
                //else
                //{
                //    village_trans_cnt = Convert.ToInt32(max_vill_trans_cnt) + 1;
                //}
                //Session["village_trans_cnt"] = village_trans_cnt;



                int waras_vfvi_no = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister", " distinct waras_vfvi_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  mut_status_code=0 and mut_no=0 and certi_inti_date is not null ", "waras_vfvi_no limit 1");

                if (waras_vfvi_no != 0)
                {
                  //  btnFerfarVI.Enabled = true;
                    btnFerfarCreation.Enabled = true;
                    lblVillageDisp.Text = Session["VillageName"].ToString();

                    int mutno_chk = 0;
                    int mutregister_mutno_chk = 0;
                    int next_mutNo = 0;
                   
                    lblCurrentFerfarNoDisp.Text = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_village_census", "mut_no", "ccode='" + Session["ccode"] + "'", "mut_no");
                    next_mutNo = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_village_census", "mut_no + 1 ", "ccode='" + Session["ccode"] + "'", "mut_no");
                    do
                    {
                        mutregister_mutno_chk = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "count(mut_no)", "ccode='" + Session["ccode"] + "' and mut_no=" + next_mutNo + " ", "");
                        if (mutregister_mutno_chk > 0)
                        {
                            next_mutNo = next_mutNo + 1;
                        }
                    } while (!(mutregister_mutno_chk == 0));
                    Session["mut_no"] = next_mutNo.ToString();
                    lblNextFerfarNoDisp.Text = next_mutNo.ToString();
                    Session["empty_mut_no"] = string.Empty;
                   
                //    cls.funUpdateValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_deal_new_cd", "edit_mut_no=0", "ccode ='" + Session["ccode"] + "'  and edit_mut_no<>0 and (pin,pin1,	pin2,	pin3,	pin4,	pin5,	pin6,	pin7,	pin8) in (select pin,pin1,	pin2,	pin3,	pin4,	pin5,	pin6,	pin7,	pin8 from  " + Session["SchemaName"].ToString() + ".edit_mut_new_cd  where ccode ='" + Session["ccode"] + "' and edit_mut_no=0)");

                    Session["waras_vfvi_no"] = waras_vfvi_no;
                    int waras_vfvi_no_type = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister", " distinct mut_type", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no =" + Convert.ToUInt32(waras_vfvi_no) + " ", "");
                    string waras_vfvi_no_name = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".waras_vfvi_mutregister", " distinct trim(mut_name)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and waras_vfvi_no =" + Convert.ToUInt32(waras_vfvi_no) + " ", "");
                    Session["mut_name"] = waras_vfvi_no_name;
                    Session["mut_type"] = waras_vfvi_no_type;

                   

                }
                else
                {
                    btnFerfarVI.Enabled = false;
                    btnFerfarCreation.Enabled = false;
                    string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक तयार करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    return;
                }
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
    protected void btnFerfarCreation_Click(object sender, EventArgs e)
    {



        try
        {
            string o_mut_set = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "last_mut_no_flag", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            if (o_mut_set != "True")
            {
                string popupScript = "<script language='javascript'>alert('ई-फेरफार अज्ञावली मध्ये कामाची सुरवात करण्यापुर्वी ई - फेरफार अज्ञावली मधिल शेवटचा फेरफार अद्यावत करने या पर्यायाचा उपयोग करावा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;

            }

            int cnt = cls.funReturnSingleValueInteger("rcis_uni.tbl_otp", "count(*)", "ccode='" + Session["ccode"] + "' and notice_genflag=true", "");
            if (cnt > 0)
            {
                string popupScript = "<script language='javascript'>alert('ई-फेरफार आज्ञावली मध्ये नमुद चुकिचे संगणकीकृत आदेशाने फेरफार क्रमांक बदलणे या फेरफारचे काम पुर्ण करा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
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
                        dbCommand.CommandType = CommandType.Text;
                        try
                        {
                            
                            


                            ////int cnt1 = con.funReturnSingleValueInt(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", "Count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and user_type='T' and mut_no_flag=1", "");
                            ////if (cnt1 > 0)
                            ////{
                            ////    string popupScript = "<script language='javascript'>alert('सदर गावात ग्राम महसूल अधिकारी फेरफार नोंद साठवा करत आहेत.कृपया थोड्या वेळानी सदर वारस नोंदवही प्रमाणित करा.');</script>";
                            ////    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            ////    return;
                              
                              
                            ////}

                            //Set lock 
                            con.funReturnstring_forUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", Convert.ToString(Session["ccode"]), ref dbCommand);
                            int mut_no = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no", "ccode='" + (string)Session["ccode"].ToString().Trim() + "'", "");
                            int i = 1;
                            while (i == 1)
                            {
                                mut_no = mut_no + 1;
                                i = funmutcheck(mut_no);
                                if (i == 0)
                                {
                                    Session["mut_no"] = mut_no;
                                    break;

                                }
                            }




                            con.funPopulateValueSevarth((string)Session["SchemaName"], (string)Session["SchemaName"] + ".mutregister", "ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date, notice_issue_date,notice_inti_date, notice_period, notice_board_date, notice_code,certi_inti_date, talathi_id, mut_status_code, circle_id, sdo_id, sdo_remark, table_name, ref_no1, ref_no2, ref_date1, ref_date2, amount, notice_last_date, gen_type, gen_subtype, from_date, muktiar, mutcheck, mutation_result, isobjection", " distinct ccode," + Convert.ToInt32(Session["mut_no"]) + ", now()::date, mut_type, trim(mut_name), mut_info_date, notice_issue_date,notice_inti_date, notice_period, notice_board_date, notice_code,certi_inti_date, talathi_id, 1 mut_status_code, circle_id, sdo_id, sdo_remark, table_name, ref_no1, ref_no2, ref_date1, ref_date2, amount, notice_last_date, gen_type, gen_subtype, from_date, muktiar, mutcheck, mutation_result, isobjection", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "'", (string)Session["SchemaName"] + ".waras_vfvi_mutregister", Convert.ToString(Session["UserName"]), ref dbCommand);
                            con.funPopulateValueSevarth((string)Session["SchemaName"], (string)Session["SchemaName"] + ".mut_kharedi", "ccode, mut_no, ref_no1, ref_date1, ref_no2, ref_date2, amount,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, table_name, or_code1, or_code2, or_code3, or_code4, remark, other_rights", " distinct ccode," + Convert.ToInt32(Session["mut_no"]) + ", ref_no1, ref_date1, ref_no2, ref_date2, amount,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, table_name, or_code1, or_code2, or_code3,  1 or_code4, remark, other_rights", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "' ", (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            con.funPopulateValueSevarth((string)Session["SchemaName"], (string)Session["SchemaName"] + ".mut_kharedi_seller", "ccode, mut_no, seller_name, seller_khata_no, seller_area_h, seller_usrno, fname, mname, lname, topan_name, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_area_culti, seller_area_pot, seller_area_pot2, judi, seller_anne, seller_pai, remark, usrno, seller_area_tot, anne, pai, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment", " distinct ccode ," + Convert.ToString(Session["mut_no"]) + ", seller_name, seller_khata_no, seller_area_h, seller_usrno, fname, mname, lname, topan_name, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_area_culti, seller_area_pot, seller_area_pot2, judi, seller_anne, seller_pai, remark, usrno, seller_area_tot, anne, pai, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "' ", (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            con.funPopulateValueSevarth((string)Session["SchemaName"], (string)Session["SchemaName"] + ".tbl_casefiles", "dist_code, taluka_code, ccode, mut_no, file_name, sevarthid,desg", " distinct dist_code, taluka_code, ccode, " + Convert.ToString(Session["mut_no"]) + ", file_name,'" + Convert.ToString(Session["UserName"]) + "','T'", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "' ", (string)Session["SchemaName"] + ".tbl_6c_casefiles ", Convert.ToString(Session["UserName"]), ref dbCommand);
                            if (Convert.ToInt32(Session["mut_type"]) == 5)
                            {
                                con.funPopulateValueSevarth((string)Session["SchemaName"], (string)Session["SchemaName"] + ".mut_kharedi_buyer", "ccode, mut_no, buyer_fname, buyer_mname, buyer_lname, buyer_topan_name, buyer_area_culti, buyer_area_pot, buyer_area_pot2, judi, buyer_khata_no, buyer_userno, buyer_khata_type, buyer_age, buyer_relation, buyer_apk,buyer_true, byuer_doc_type1, byuer_doc_type2, address, fname, mname, lname, topan_name, usrno, buyer_doc_type1, buyer_doc_type2, khata_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, buyer_area_tot, buyer_anne, buyer_pai, buyer_name, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment", " distinct ccode, " + Convert.ToString(Session["mut_no"]) + ", buyer_fname, buyer_mname, buyer_lname, buyer_topan_name, buyer_area_culti, buyer_area_pot, buyer_area_pot2, judi, buyer_khata_no, buyer_userno, buyer_khata_type, buyer_age, buyer_relation, buyer_apk,buyer_true, byuer_doc_type1, byuer_doc_type2, address, fname, mname, lname, topan_name, usrno, buyer_doc_type1, buyer_doc_type2, khata_no, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, buyer_area_tot, buyer_anne, buyer_pai, buyer_name, tenure_code, tenure_sub_code, tenure_sub_code1, vahivatdar, jirayat_area_h, bagayat_area_h, tari_area_h, varkas_area_h, itar_area_h, na_area_h, na_assessment", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "' and buyer_lname <> '2' ", (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", Convert.ToString(Session["UserName"]), ref dbCommand);
                            }
                            con.funPopulateValueSevarth((string)Session["SchemaName"], (string)Session["SchemaName"] + ".mut_deal", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, deal_text, deal_text_old, deal_text_new, deal_text_original, deal_text_original_old, deal_text_original_new", " distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,  " + Convert.ToString(Session["mut_no"]) + ", 'नोंदीचा प्रकार : " + Convert.ToString(Session["mut_name"]) + "  # फेरफाराचा दिनांक :' || to_char(now()::date,'dd/MM/yyyy')|| '#'  || deal_text || 'मयतास वरील वारसाशिवाय अन्य कोणीही वारस नसलेबाबात प्रतिज्ञाप्रत्र, मृत्यु नोंदीचा दाखला जबाब दिलेवरून व वारस ठराव क्रमांक " + Convert.ToString(Session["waras_vfvi_no"]) + " प्रमाणे नावे दाखल केली असे.'  as deal_text, deal_text_old, deal_text_new, deal_text_original, deal_text_original_old, deal_text_original_new", " ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "'", (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", Convert.ToString(Session["UserName"]), ref dbCommand);


                            cls.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mutregister", "mut_no='" + Convert.ToInt32(Session["mut_no"]) + "' , mut_status_code=0,certi_inti_date= now()", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "'", ref dbCommand, (string)Session["UserName"]);
                            cls.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi", "mut_no='" + Convert.ToInt32(Session["mut_no"]) + "',or_code4=2", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "'", ref dbCommand, (string)Session["UserName"]);
                            cls.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_seller", "mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "'", ref dbCommand, (string)Session["UserName"]);
                            cls.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_kharedi_buyer", "mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no='" + Convert.ToString(Session["waras_vfvi_no"]) + "'", ref dbCommand, (string)Session["UserName"]);

                            // string deal= 
                            cls.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".waras_vfvi_mut_deal", "mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no=" + Convert.ToInt32(Session["waras_vfvi_no"]) + "", ref dbCommand, (string)Session["UserName"]);

                            int waras_vfvi_no = Convert.ToInt32(Session["waras_vfvi_no"].ToString().Trim());

                            cls.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".waras_vfvi_new_notice_names", "mut_no=" + Convert.ToInt32(Session["mut_no"]) + "", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no=" + waras_vfvi_no + " ", ref dbCommand, (string)Session["UserName"]);
                            cls.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".waras_vfvi_notice_names", "mut_no=" + Convert.ToInt32(Session["mut_no"]) + "", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no=" + waras_vfvi_no + "", ref dbCommand, (string)Session["UserName"]);
                            cls.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_6c_casefiles", "mut_no=" + Convert.ToInt32(Session["mut_no"]) + "", "ccode = '" + (string)Session["ccode"] + "' and waras_vfvi_no=" + waras_vfvi_no + "", ref dbCommand, (string)Session["UserName"]);

                            cls.funUpdateValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".pde_mutregister", "mut_no=" + Convert.ToInt32(Session["mut_no"]) + " ", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  notice_period='" + Convert.ToString(Session["waras_vfvi_no"]) + "'", ref dbCommand);
                            cls.funUpdateMutTables((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "ccode = '" + (string)Session["ccode"].ToString().Trim() + "'", ref dbCommand, (string)Session["UserName"]);
                          



                            string app_id = con.funReturnSingleValue((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".pde_mutregister", "token_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and  notice_period='" + Convert.ToString(Session["waras_vfvi_no"]) + "'", "");

                            if (app_id != string.Empty)
                            {
                                PdeWebService.PdeEferfarWebserviceSoapClient pdeservice = new PdeWebService.PdeEferfarWebserviceSoapClient();
                                pdeservice.SetApplicationStatusMutno(Convert.ToString(Session["DistCode"]), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), Convert.ToString(app_id), "5", "", "", "", "", Convert.ToInt32(Session["mut_no"]), "", "");
                            }

                            //if mutation number is proper then
                            //Release lock and set mut_no_flag to 1 which idicates an exclusive lock on village
                            cls.setMutationFlag(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T", ref dbCommand);

                            dbTransaction.Commit();
                            connection.Close();


                            btnFerfarCreation.Enabled = false;
                           


                            string popupScriptwaras = "<script language='javascript'>alert('वारस रजिस्टर ठराव क्रमांक  : " + Convert.ToString(Session["waras_vfvi_no"]) + " करीता  फेरफार क्रमांक : " + Convert.ToInt32(Session["mut_no"]) + " योग्य रित्या नोंदविण्यात आला आहे');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScriptwaras);


                            btnFerfarVI.Enabled = true;
                            btnFerfarCreation.Enabled = false;

                            //Session["mut_no"] = string.Empty;
                            //Session["mut_type"] = string.Empty;
                            Session["waras_vfvi_no"] = string.Empty;
                           // Session["mut_name"] = string.Empty;

                            return;



                           
                          
                            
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
    protected void btnFerfarVI_Click(object sender, EventArgs e)
    {
        //Response.Redirect("repo_Report6.aspx", false);  //CopyofReport_6D

        Session["mutno"] = lblNextFerfarNoDisp.Text.ToString();

        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "फेरफार व्यवहाराचा माहिती उतारा", "window.open('repo_Report_6D.aspx', '_blank');", true);
    }


    public int funmutcheck(int mut_no)
    {
        // int mut_no = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".m_village_census", "mut_no", "ccode='" + (string)Session["ccode"].ToString().Trim() + "'", "");
        int i;
        i = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "count(*)", "ccode='" + (string)Session["ccode"].ToString().Trim() + "' and  mut_no =" + Convert.ToString(mut_no) + "", "");
        //if not found check mutregister_audit also
        if (i == 0)
        {
            i = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister_audit", "count(*)", "ccode='" + (string)Session["ccode"].ToString().Trim() + "' and  mut_no =" + Convert.ToString(mut_no) + "", "");
            if (i == 0)
            {
                i = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".tblsrodocno_mutno", "count(*)", "ccode='" + (string)Session["ccode"].ToString().Trim() + "' and  mut_no =" + Convert.ToString(mut_no) + "", "");
            }
        }
        ////if(i==0)
        ////{
        ////    return mut_no;
        ////}
        ////else
        ////{
        return i;
        ////}

    }
}