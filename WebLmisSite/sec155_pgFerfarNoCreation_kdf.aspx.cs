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

public partial class pgFerfarNoCreation : System.Web.UI.Page
{
    clscommonfun con ;
    clsCommonFunction cls ;
    string page_name = "pgFerfarNoCreation";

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
        if (!Page.IsPostBack)
        {
            //string userExist = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), "rcis_uni.login_details", "Count(*)", "session_id='" + Convert.ToString(Session["newsession_id"]) + "' and logout_time is null", "");
            //if (Convert.ToUInt32(userExist) == 0)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('आपल्या सेवार्थ आयडी ने अन्य ठिकाणी लॉगिन करण्यात आले आहे, तथापि आपणास लॉग आऊट करण्यात येत आहे.');window.location ='Logout.aspx';", true);
            //}
            Session["page_heading"] = "फेरफार क्रमांक तयार करणे";
            string o_mut_set = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "last_mut_no_flag", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
            if (o_mut_set != "True")
            {
                string popupScript = "<script language='javascript'>alert('एडिट अज्ञावली मध्ये कामाची सुरवात करण्यापुर्वी ई - फेरफार अज्ञावली मधिल शेवटचा फेरफार अद्यावत करने या पर्यायाचा उपयोग करावा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
           }

            int max_trans_cnt = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", "edit_trans_no", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated'  and  lock_flag <>'Lock'  and edit_trans_no<>0 and approval_flag<>'f'", "edit_trans_no");
          
            if ( max_trans_cnt != 0)
            {
                btnFerfarVI.Enabled = true;
                btnFerfarCreation.Enabled = true;
                lblVillageDisp.Text = Session["VillageName"].ToString();

                int  mutno_chk = 0 ;
                int mutregister_mutno_chk = 0;                  

                lblCurrentFerfarNoDisp.Text = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_village_census", "mut_no", "ccode='" + Session["ccode"] + "'", "mut_no");
                int next_mutNo = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_village_census", "mut_no + 1 ", "ccode='" + Session["ccode"] + "'", "mut_no");
                do
                {
                    mutregister_mutno_chk = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "count(mut_no)", "ccode='" + Session["ccode"] + "' and mut_no=" + next_mutNo + " ", "");
                   // mutregister_mutno_chk = objclsmut.funCheckMutDeatilmutRegister(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString(), "mutregister", hfvillageccode.Value, Convert.ToString(lblNextFerfarNoDisp.Text));
                    if (mutregister_mutno_chk > 0)
                    {
                        next_mutNo = next_mutNo + 1;
                       // lblNextFerfarNoDisp.Text = lblNextFerfarNoDisp.Text + 1;
                    }
                } while (!(mutregister_mutno_chk == 0));


                Session["mut_no"] = next_mutNo.ToString();
                lblNextFerfarNoDisp.Text = next_mutNo.ToString();
            }
            else
            {
                btnFerfarVI.Enabled=false;
                btnFerfarCreation.Enabled = false;
                string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक तयार करण्यासाठी माहिती उपलब्ध नाही.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        }

    }
    protected void btnFerfarCreation_Click(object sender, EventArgs e)
    {
        string o_mut_set = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census", "last_mut_no_flag", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
        if (o_mut_set != "True")
        {
            string popupScript = "<script language='javascript'>alert('खाता दुरुस्ती अज्ञावली मध्ये कामाची सुरवात करण्यापुर्वी ई - फेरफार अज्ञावली मधिल शेवटचा फेरफार अद्यावत करने या पर्यायाचा उपयोग करावा.');</script>";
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
       string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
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


                        if (txtOrderNo.Text.Trim() == string.Empty)
                        {
                            string popupScript = "<script language='javascript'>alert('कृपया आदेश क्रमांक भरा.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }
                        if (txtOrderdate.Text.Trim() == string.Empty)
                        {
                            string popupScript = "<script language='javascript'>alert('कृपया आदेश दिनांक निवडा.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            return;
                        }



                        string flag_chk = "";
                        try
                        {
                            flag_chk = con.funReturnstring_forUpdate(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".m_village_census_check", Convert.ToString(Session["ccode"]), ref dbCommand);
                        }
                        catch (Exception ex)
                        {
                            ExceptionHandling excpt = new ExceptionHandling();
                            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(ex) + "');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

                        }
                        int mutno_chk = 1;
                        if (flag_chk != "" && Convert.ToInt32(flag_chk) == 0)
                        {
                            mutno_chk = 0;
                        }
                        if (mutno_chk == 0)
                        {
                            string dtmutdate = con.ConvertDateToddMMyyyyFormat(System.DateTime.Now.Date.ToString("dd/MM/yyyy"));
                            int max_trans_cnt = con.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd", " max(edit_trans_no)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and  lock_flag<>'Lock' and approval_flag<>'f' ", "");
                            Session["village_trans_cnt"] = max_trans_cnt;
                            string date = con.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd_audit", " timestatus::date", "ccode='" + Convert.ToString(Session["ccode"]) + "' and report_status='Generated' and edit_trans_no=" + max_trans_cnt + " ", "");
                            string date1 = (Convert.ToDateTime(date)).ToString("dd/MM/yyyy");
                            string tahsildarname = con.funReturnSingleValue("rcis_uni.fpusers1", "marathiname||' - '||servarthid", "district_code='" + Convert.ToString(Session["DistCode"]) + "' and taluka_code='" + Convert.ToString(Session["TalukaCode"]) + "' and desg='TAH' and user_status='L'", "");


                          ////  string deal_VI = "नोंदीचा प्रकार :- आदेशाने खाता दुरुस्ती " + "\n  फेरफाराचा दिनांक :- " + System.DateTime.Now.Date.ToString("dd/MM/yyyy") + "\n मा. तहसिलदार : " + tahsildarname + " यांच्या दुरुस्ती च्या आदेश परिशिष्ट क्र." + max_trans_cnt + "   व दिनांक " + date1 + "    रोजी  बाजुला दर्शविलेल्या  सर्व्हे / गट क्रमांकांवर  चुक  दुरुस्तीचा  फेरफार घेण्यास मान्यता प्राप्त झाल्याने फेरफार नोंद घेण्यात येत आहे. संपुर्ण तपशिला साठी परिशिष्ट अ पहावे.";
                          ////  DataSet allpins = con.funReturnDataSet(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_deal_kd", " distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and report_status<>'') and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".mut_deal WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and  deal_text_old='" + max_trans_cnt + "' and deal_text_old<>'') ", "");
                            DataSet allpins = con.funReturnDataSet(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_deal_kd", " distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and report_status<>'') ", "");
                            if (allpins != null && allpins.Tables[0].Rows.Count > 0)
                            {
                                int tempcount = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "count(*)", "mut_no=" + Session["mut_no"].ToString() + " and ccode = '" + Convert.ToString(Session["ccode"]) + "'", "");
                                if (tempcount > 0)
                                {
                                    con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "mut_date='" + dtmutdate + "', mut_name='आदेशाने खाता दुरुस्ती',mut_type='115',mut_status_code='1',talathi_id='" + Convert.ToString(Session["UserName"]) + "',sdo_remark='" + Convert.ToString(Session["fullname"]).Trim() + "# '", "mut_no=" + Convert.ToString(Session["mut_no"]) + " and ccode = '" + Convert.ToString(Session["ccode"]) + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                }
                                else
                                {
                                    con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(Session["mut_no"]) + ",'" + dtmutdate + "','आदेशाने खाता दुरुस्ती','115','1','" + Convert.ToString(Session["UserName"]) + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", Convert.ToString(Session["UserName"]), ref dbCommand);
                                }


                                DataTable dt_pins = ((DataSet)allpins).Tables[0].DefaultView.ToTable(true);
                                for (int i = 0; i < dt_pins.Rows.Count; i++)
                                {

                                    con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,or_code4", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt_pins.Rows[i]["pin"]) + "', '" + Convert.ToString(dt_pins.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_pins.Rows[i]["pin2"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin3"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin4"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin5"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin6"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_pins.Rows[i]["pin8"]) + "','" + Convert.ToString(Session["mut_no"]) + "', 1 ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    //29-07-2017con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".tblrordetails", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mutationno,pending_mut_flag", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt_pins.Rows[i]["pin"]) + "', '" + Convert.ToString(dt_pins.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_pins.Rows[i]["pin2"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin3"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin4"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin5"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin6"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_pins.Rows[i]["pin8"]) + "'," + Convert.ToString(Session["mut_no"]) + ", 'T' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    int f7m_cnt = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7_mut_no", "count(*)", "ccode = '" + (string)Session["ccode"] + "' and pin='" + Convert.ToString(dt_pins.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_pins.Rows[i]["pin1"]) + "' and  pin2='" + Convert.ToString(dt_pins.Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dt_pins.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_pins.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_pins.Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dt_pins.Rows[i]["pin6"]) + "'  and pin7='" + Convert.ToString(dt_pins.Rows[i]["pin7"]) + "' and pin8 ='" + Convert.ToString(dt_pins.Rows[i]["pin8"]) + "' and  mutation_no ='" + Convert.ToString(Session["mut_no"]) + "'", "");
                                    if (f7m_cnt == 0)
                                    {
                                        con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7_mut_no", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, mutation_no,mut_no, edit_mut_no,edit_trans_no,edit_appname, edit_flag", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt_pins.Rows[i]["pin"]) + "', '" + Convert.ToString(dt_pins.Rows[i]["pin1"]) + "','" + Convert.ToString(dt_pins.Rows[i]["pin2"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin3"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin4"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin5"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin6"]) + "' ,'" + Convert.ToString(dt_pins.Rows[i]["pin7"]) + "','" + Convert.ToString(dt_pins.Rows[i]["pin8"]) + "','" + Convert.ToString(Session["mut_no"]) + "','" + Convert.ToString(Session["mut_no"]) + "','" + Convert.ToString(Session["mut_no"]) + "'," + Convert.ToInt32(Session["village_trans_cnt"]) + ",'edit', '61' ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                    }
                                    con.funUpdateValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".dcu_form7_orights", "mut_no='" + Session["mut_no"].ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(dt_pins.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_pins.Rows[i]["pin1"]) + "' and  pin2='" + Convert.ToString(dt_pins.Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dt_pins.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_pins.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_pins.Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dt_pins.Rows[i]["pin6"]) + "'  and pin7='" + Convert.ToString(dt_pins.Rows[i]["pin7"]) + "' and pin8 ='" + Convert.ToString(dt_pins.Rows[i]["pin8"]) + "'  and other_rights_code='11' and ( other_rights_sub_code='100' or  other_rights_sub_code='101' ) and report_name='edit' and mut_no = 0", ref dbCommand);
                                }

                                con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'  , deal_text_original_old='" + txtOrderNo.Text.Trim().ToString() + "#" + txtOrderdate.Text.ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and deal_text_old='" + max_trans_cnt + "' and  mut_no=0 and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and confirm_flag<>'Confirm' and report_status='Generated' and approval_flag='TRUE' )", ref dbCommand, Convert.ToString(Session["UserName"]));
                                //con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_deal_kd", "edit_mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + " and  edit_mut_no=0  and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".mut_deal WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and  deal_text_old='" + max_trans_cnt + "' and deal_text_old<>'')", ref dbCommand, Convert.ToString(Session["UserName"]));
                                con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_deal_kd", "edit_mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + " and  edit_mut_no=0  and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and  confirm_flag<>'Confirm' and report_status='Generated' and approval_flag='TRUE') and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".mut_deal WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and   deal_text_old<>'')", ref dbCommand, Convert.ToString(Session["UserName"]));
                                con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_village_census", "mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "ccode = '" + Convert.ToString(Session["ccode"]) + "'", ref dbCommand, Convert.ToString(Session["UserName"]));
                                con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_mut_kd", "edit_mut_no='" + Convert.ToInt32(Session["mut_no"]) + "',lock_flag='Lock'", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + max_trans_cnt + " and confirm_flag<>'Confirm' and report_status='Generated' and approval_flag='TRUE'", ref dbCommand, Convert.ToString(Session["UserName"]));

                                //con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7", "edit_mut_no='" + Session["mut_no"].ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                //con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7_area", "edit_mut_no='" + Session["mut_no"].ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7_khata_kd", "edit_mut_no='" + Session["mut_no"].ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + " and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and  confirm_flag<>'Confirm' and report_status='Generated' and approval_flag='TRUE')", ref dbCommand, Convert.ToString(Session["UserName"]));
                                //con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7_orights", "edit_mut_no='" + Session["mut_no"].ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + "", ref dbCommand, Convert.ToString(Session["UserName"]));
                                con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form7_mut_no", "edit_mut_no='" + Session["mut_no"].ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + " and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and  confirm_flag<>'Confirm' and report_status='Generated' and approval_flag='TRUE')", ref dbCommand, Convert.ToString(Session["UserName"]));
                                con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_holder_detail_kd", "edit_mut_no='" + Session["mut_no"].ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + " and edit_mut_no=0 ", ref dbCommand, Convert.ToString(Session["UserName"]));
                                con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".edit_form8a", "edit_mut_no='" + Session["mut_no"].ToString() + "'", "ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + " and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  )   in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "' and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and  confirm_flag<>'Confirm' and report_status='Generated' and approval_flag='TRUE')", ref dbCommand, Convert.ToString(Session["UserName"]));

                                //cls.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + "rcis_uni.tbl_155", "mut_no=" + Session["mut_no"].ToString() + "", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and  mut_type= '999' and approve=true    and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + " and edit_mut_no='0' and  confirm_flag<>'Confirm' and report_status='Generated' and approval_flag='TRUE') ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                //cls.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), "rcis_uni.tbl_155_kdm_cross", "section=" + Session["mut_no"].ToString() + "", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and  mut_type= '999' and approve=true    and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and edit_mut_no='0' and  confirm_flag<>'Confirm' and report_status='Generated' and approval_flag='TRUE') ", Convert.ToString(Session["UserName"]), ref dbCommand);

                                cls.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]),  "rcis_uni.tbl_155", "mut_no=" + Session["mut_no"].ToString() + "", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and  mut_type= '999' and approve=true    and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + max_trans_cnt + " and report_status='Generated' ) ", Convert.ToString(Session["UserName"]), ref dbCommand);
                                cls.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), "rcis_uni.tbl_155_kdm_cross", "section=" + Session["mut_no"].ToString() + "", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and  mut_type= '999' and approve=true    and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from " + Convert.ToString(Session["SchemaName"]) + ".edit_mut_kd WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "'  and edit_trans_no=" + Convert.ToInt32(Session["village_trans_cnt"]) + " and  report_status='Generated' ) ", Convert.ToString(Session["UserName"]), ref dbCommand);


                                // delete html712
                                clsFileHandling.deleteHtmlFile(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]), Convert.ToString(Session["ccode"]), dt_pins);

                               // deal_VI = "";
                                Session["village_trans_cnt"] = max_trans_cnt + 1; // For next survey edit or Confirm
                                con.setMutationFlag(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["ccode"]), "T", ref dbCommand);
                                dbTransaction.Commit();
                                btnFerfarCreation.Enabled = false;
                                string popupScript = "<script language='javascript'>alert('फेरफार क्रमांक तयार झाला आहे.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                        else
                        {
                            dbTransaction.Rollback();
                            string popupScript = "<script language='javascript'>alert('सदर गावामध्ये अन्य वापरकर्त्याकडून काम सुरू आहे.');</script>";
                            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);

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
                        string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                }
                connection.Close();
            }
        }
        }
    
    protected void btnFerfarVI_Click(object sender, EventArgs e)
    {
        Response.Redirect("repo_Report6_kdf.aspx", false);
    }
    protected void txtOrderNo_TextChanged(object sender, EventArgs e)
    {

    }
}