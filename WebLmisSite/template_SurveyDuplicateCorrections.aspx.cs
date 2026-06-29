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
public partial class template_SurveyDuplicateCorrections : System.Web.UI.Page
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
            Cache[Page.Request.FilePath + "page_heading"] = "सर्व्हे क्रमांक डुप्लिकेट दुरुस्ती करणे";
            lblMutNo.Text = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
            Session["mut_status"] = string.Empty;
            BindDrp();
        }
    }
    protected void drpSurveyNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        gdvSurvey.DataSource = null;
        gdvSurvey.DataBind();
        if (drpSurveyNo.SelectedIndex > 0)
        {
            lblSurveySelectedDisp.Visible = true;
            lblSurveySelcted.Visible = true;
            lblSurveySelcted.Text = drpSurveyNo.SelectedItem.Text.ToString();
        }
        else
        {
            string popupScript = "<script language='javascript'>alert('सर्व्हे क्रमांक निवडा.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
        if (Convert.ToBoolean(imaginary_mut_no_flag))
        {
            Session["imaginary_mutno"] = "100000";
        }
        else
        {
            Session["imaginary_mutno"] = "5000000";
        }
        string pincase = "rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins";

        if (drpSurveyNo.SelectedIndex > 0)
        {
            DataSet ds_survey = (DataSet)Session["ds_survey"];
            if (ds_survey != null && ds_survey.Tables[0].Rows.Count > 0)
            {
                int j = drpSurveyNo.SelectedIndex - 1;


                DataTable dt_survey_list = new DataTable();

                this.createTbl(ref dt_survey_list, "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", 9);
                DataRow drsurvey = dt_survey_list.NewRow();



                Session["pin"] = Convert.ToString(ds_survey.Tables[0].Rows[j]["pin"]);
                Session["pin1"] = Convert.ToString(ds_survey.Tables[0].Rows[j]["pin1"]);
                Session["pin2"] = Convert.ToString(ds_survey.Tables[0].Rows[j]["pin2"]);
                Session["pin3"] = Convert.ToString(ds_survey.Tables[0].Rows[j]["pin3"]);
                Session["pin4"] = Convert.ToString(ds_survey.Tables[0].Rows[j]["pin4"]);
                Session["pin5"] = Convert.ToString(ds_survey.Tables[0].Rows[j]["pin5"]);
                Session["pin6"] = Convert.ToString(ds_survey.Tables[0].Rows[j]["pin6"]);
                Session["pin7"] = Convert.ToString(ds_survey.Tables[0].Rows[j]["pin7"]);
                Session["pin8"] = Convert.ToString(ds_survey.Tables[0].Rows[j]["pin8"]);

                drsurvey["pin"] = Session["pin"];
                drsurvey["pin1"] = Session["pin1"];
                drsurvey["pin2"] = Session["pin2"];
                drsurvey["pin3"] = Session["pin3"];
                drsurvey["pin4"] = Session["pin4"];
                drsurvey["pin5"] = Session["pin5"];
                drsurvey["pin6"] = Session["pin6"];
                drsurvey["pin7"] = Session["pin7"];
                drsurvey["pin8"] = Session["pin8"];
                dt_survey_list.Rows.Add(drsurvey);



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

                ////---- Commented below line to remove mut_kharedi_audit on 08/01/2024
               // DataTable dt_eferfar_pending = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi m," + (string)Session["SchemaName"] + ".mut_kharedi_audit a," + (string)Session["SchemaName"] + ".mutregister r," + (string)Session["SchemaName"] + ".m_village_census mv", "distinct r.mut_no", "m.ccode ='" + Convert.ToString(Session["ccode"]) + "' and m.pin='" + Convert.ToString(Session["pin"]) + "' and m.pin1='" + Convert.ToString(Session["pin1"]) + "' and m.pin2='" + Convert.ToString(Session["pin2"]) + "' and  m.pin3='" + Convert.ToString(Session["pin3"]) + "' and m.pin4='" + Convert.ToString(Session["pin4"]) + "'  and m.pin5='" + Convert.ToString(Session["pin5"]) + "' and m.pin6='" + Convert.ToString(Session["pin6"]) + "' and m.pin7='" + Convert.ToString(Session["pin7"]) + "' and m.pin8='" + Convert.ToString(Session["pin8"]) + "' and m.ccode =a.ccode and m.ccode=r.ccode and a.ccode=r.ccode and m.ccode=mv.ccode and mv.ccode=r.ccode and mv.ccode=a.ccode  and app_name ='eMutation' and m.mut_no= a.mut_no  and m.mut_no=r.mut_no and a.mut_no=r.mut_no and a.pin=m.pin and  a.pin1=m.pin1 and  a.pin2=m.pin2 and  a.pin3=m.pin3 and a.pin4=m.pin4 and  a.pin5=m.pin5 and  a.pin6=m.pin6 and a.pin7=m.pin7 and  a.pin8=m.pin8 and r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  and  r.mut_no > mv.pending_mut_no_cnt ", "r.mut_no");
                DataTable dt_eferfar_pending = obj.funReturnDataTable((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".mut_kharedi m," + (string)Session["SchemaName"] + ".mutregister r," + (string)Session["SchemaName"] + ".m_village_census mv", "distinct r.mut_no", "m.ccode ='" + Convert.ToString(Session["ccode"]) + "' and m.pin='" + Convert.ToString(Session["pin"]) + "' and m.pin1='" + Convert.ToString(Session["pin1"]) + "' and m.pin2='" + Convert.ToString(Session["pin2"]) + "' and  m.pin3='" + Convert.ToString(Session["pin3"]) + "' and m.pin4='" + Convert.ToString(Session["pin4"]) + "'  and m.pin5='" + Convert.ToString(Session["pin5"]) + "' and m.pin6='" + Convert.ToString(Session["pin6"]) + "' and m.pin7='" + Convert.ToString(Session["pin7"]) + "' and m.pin8='" + Convert.ToString(Session["pin8"]) + "'  and m.ccode=r.ccode  and m.ccode=mv.ccode and mv.ccode=r.ccode  and m.mut_no=r.mut_no  and r.mut_status_code <> 4  and   m.or_code4 not in (2,4,5)  and  r.mut_no > mv.pending_mut_no_cnt ", "r.mut_no");

                if (dt_eferfar_pending.Rows.Count > 0)
                {
                    if (dt_eferfar_pending.Rows.Count == 1)
                    {
                        string popupScript122 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ई- फेरफार मधील फेरफार क्रमांक " + dt_eferfar_pending.Rows[0]["mut_no"] + " प्रलंबित आहे. तो प्रमाणित करुन डाटा दुरुस्तीचा फेरफार   मध्ये काम करा.');</script>";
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
                        string popupScript123 = "<script language='javascript'>alert('या सर्व्हे क्रमांकावर ई- फेरफार मधील फेरफार क्रमांक " + mutno + "  प्रलंबित आहेत. ते प्रमाणित करुन डाटा दुरुस्तीचा फेरफार   मध्ये काम करा.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript123);
                        return;

                    }
                }

                # endregion[[--eferfar chk--]

                    

                    string _155_pending_mutations = obj.funCheckMutationOnSurvey_155(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]), (DataTable)dt_survey_list, (string)Session["ccode"], "128");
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
                        if (Convert.ToString(Session["sub_mut_type"]) != string.Empty && Convert.ToInt32(Session["sub_mut_type"]) != 2 && Convert.ToInt32(Session["sub_mut_type"]) != 3 && Convert.ToInt32(Session["sub_mut_type"]) != 4 && Convert.ToInt32(Session["sub_mut_type"]) != 7 && Convert.ToInt32(Session["sub_mut_type"]) != 16 && Convert.ToInt32(Session["sub_mut_type"]) != 21 && Convert.ToInt32(Session["sub_mut_type"]) != 22 && Convert.ToInt32(Session["sub_mut_type"]) != 24 && Convert.ToInt32(Session["sub_mut_type"]) != 30 && Convert.ToInt32(Session["sub_mut_type"]) != 35 && Convert.ToInt32(Session["sub_mut_type"]) != 36 && Convert.ToInt32(Session["sub_mut_type"]) != 37 && Convert.ToInt32(Session["sub_mut_type"]) != 39)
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








                #endregion[---Pending mutation checks ---]

                    #region [---Check Survey---]






                    DataTable dtchk = new DataTable();
                    int flag_1_3_10 = 0, flag_all_dup = 0, flag_pk_dup = 0, flag_DI = 0, flag_Othr_Rpt = 0;

                    string rpt_othr = string.Empty, rpt_names = string.Empty, DBATool = string.Empty;

                    string str = obj.funCheckUnit(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"].ToString() + ".tbl_check_survey", (DataTable)dt_survey_list, Convert.ToString(Session["ccode"]));

                    //सदर ७/१२ हा कृषिक असून त्यावरील एकक हे अकृषिक ७/१२ चे म्हणजेच आर.चौ.मी.आहे \nकिंवा\nसदर ७/१२ हा अकृषिक असून त्यावरील एकक हे कृषिक ७/१२ चे म्हणजेच हे.आर.चौ.मी.आहे, तरी या ७/१२ चे एकक योग्य ते करून घ्यावे त्यानंतरच या ७/१२ वर फेरफार घेता येईल. या साठी २ पर्याय आपणास उपलब्ध आहेत.   पर्याय - १ : १५५ क्षेत्र दुरुस्ती आदेश. पर्याय - 2 : १५५  एकक बदल आदेश  \n सर्वे क्रमांक पुढीलप्रमाणे -399/2


                    if (str != "")
                    {
                        //   str = "सदर ७/१२ हा कृषिक असून त्यावरील एकक हे अकृषिक ७/१२ चे म्हणजेच आर.चौ.मी.आहे किंवा सदर ७/१२ हा अकृषिक असून त्यावरील एकक हे कृषिक ७/१२ चे म्हणजेच हे.आर.चौ.मी.आहे, तरी या ७/१२ चे  सध्याचे क्षेत्राचे एकक योग्य असल्यास , एककास अनुसरुन योग्य क्षेत्र दुरुस्ती करून  घ्यावी.";
                        str = "सदर ७/१२ चे एकक हे अकृषिक ७/१२ चे म्हणजेच आर.चौ.मी.आहे असून त्यावरील क्षेत्र कृषिक  लिहले आहे किंवा सदर ७/१२ चे  एकक  हे.आर.चौ.मी. असून त्यावरील क्षेत्र अकृषिक लिहले आहे. तरी या ७/१२ चे  सध्याचे क्षेत्राचे एकक योग्य असल्यास , एककास अनुसरुन योग्य क्षेत्र दुरुस्ती करून  घ्यावी.";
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
                        ////btnform1.Visible = true;
                        ////btnform1.Enabled = true;
                        //btnArea.Visible = true;
                        //btnArea.Enabled = true;
                        //btnOwner.Visible = true;
                        //btnOwner.Enabled = true;
                        //gdvSurveySearch.DataSource = null;
                        //gdvSurveySearch.DataBind();

                        //string survey = "" + Convert.ToString(Session["pin"]) + "/" + Convert.ToString(Session["pin1"]) + "/" + Convert.ToString(Session["pin2"]) + "/" + Convert.ToString(Session["pin3"]) + "/" + Convert.ToString(Session["pin4"]) + "/" + Convert.ToString(Session["pin5"]) + "/" + Convert.ToString(Session["pin6"]) + "/" + Convert.ToString(Session["pin7"]) + "/" + Convert.ToString(Session["pin8"]) + "";
                        //survey = survey.Trim('/');
                        //lblSurvey.Visible = true;
                        //lblSurveyDisp.Visible = true;
                        //lblSurveyDisp.Text = survey;
                    }
                    else
                    {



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





                    DataSet f7 = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7 f7", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, tenure_code, tenure_sub_code, tenure_sub_code1,'' as tenure_name,'' as  subtenure_name,'' as  subsubtenure_name, local_name, boundry_id, Case when khand_no ='2' then 'हे.आर. चौ.मी.' else  'आर. चौ.मी.' end as unit,khand_no, Case when  marked = 'Y' then' होय' else 'नाही' end as markedtext,marked, old_mut_no, mut_no,'' as is_khata_selected ,'' as talathi_remark ," + pincase, "ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin"]) + "' and pin1='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin1"]) + "' and pin2='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin2"]) + "' and pin3='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin3"]) + "' and pin4='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin4"]) + "' and pin5='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin5"]) + "' and  pin6='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin6"]) + "' and pin7='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin7"]) + "'  and pin8='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin8"]) + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in ( select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7 f7 WHERE  ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin"]) + "' and pin1='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin1"]) + "' and pin2='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin2"]) + "' and pin3='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin3"]) + "' and pin4='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin4"]) + "' and pin5='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin5"]) + "' and  pin6='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin6"]) + "' and pin7='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin7"]) + "'  and pin8='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin8"]) + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 having count(pin || '#' ||pin1|| '#' ||pin2|| '#' ||pin3|| '#' ||pin4|| '#' ||pin5|| '#' ||pin6|| '#' ||pin7|| '#' ||pin8)> 1 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_odc where ccode='" + Convert.ToString(Session["ccode"]) + "'  and pin='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin"]) + "' and pin1='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin1"]) + "' and pin2='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin2"]) + "' and pin3='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin3"]) + "' and pin4='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin4"]) + "' and pin5='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin5"]) + "' and  pin6='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin6"]) + "' and pin7='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin7"]) + "'  and pin8='" + Convert.ToString(ds_survey.Tables[0].Rows[j]["pin8"]) + "' )) ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                    if (f7 != null && f7.Tables.Count > 0 && f7.Tables[0].Rows.Count > 0)
                    {


                        for (int i = 0; i < f7.Tables[0].Rows.Count; i++)
                        {
                            //string tenure_name =  obj.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure", "tenure_name", "tenure_code=" + Convert.ToInt32(ds_survey.Tables[0].Rows[i]["tenure_code"]) + "", "");
                            //string subtenure_name = obj.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_sub m," + (string)Session["SchemaName"] + ".m_tenure_sub s", "tenure_sub_name", "tenure_code=" + Convert.ToInt32(ds_survey.Tables[0].Rows[i]["tenure_code"]) + " and tenure_sub_code=" + Convert.ToInt32(ds_survey.Tables[0].Rows[i]["tenure_sub_code"]) + "", "");
                            //string subsubtenure_name = obj.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_sub1 m," + (string)Session["SchemaName"] + ".m_tenure_sub s", "tenure_sub_name", "tenure_code=" + Convert.ToInt32(ds_survey.Tables[0].Rows[i]["tenure_code"]) + " and tenure_sub_code=" + Convert.ToInt32(ds_survey.Tables[0].Rows[i]["tenure_sub_code"]) + " and tenure_sub_code1=" + Convert.ToInt32(ds_survey.Tables[0].Rows[i]["tenure_sub_code1"]) + "", "");

                            string subtenure_name = string.Empty;
                            string tenure_name = obj.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure", "tenure_name", "tenure_code=" + Convert.ToInt32(f7.Tables[0].Rows[i]["tenure_code"]) + "", "");
                            if (Convert.ToInt32(f7.Tables[0].Rows[i]["tenure_code"]) != 2)
                            {
                                subtenure_name = obj.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_sub ", "tenure_sub_name", "tenure_code=" + Convert.ToInt32(f7.Tables[0].Rows[i]["tenure_code"]) + " and tenure_sub_code=" + Convert.ToInt32(f7.Tables[0].Rows[i]["tenure_sub_code"]) + "", "");
                            }
                            else
                            {
                                subtenure_name = obj.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_restriction ", "discription", "tenure_code=" + Convert.ToInt32(f7.Tables[0].Rows[i]["tenure_code"]) + " and code_no=" + Convert.ToInt32(f7.Tables[0].Rows[i]["tenure_sub_code"]) + "", "");
                            }
                                string subsubtenure_name = obj.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_tenure_sub1 ", "tenure_sub_name1", "tenure_code=" + Convert.ToInt32(f7.Tables[0].Rows[i]["tenure_code"]) + " and tenure_sub_code=" + Convert.ToInt32(f7.Tables[0].Rows[i]["tenure_sub_code"]) + " and tenure_sub_code1=" + Convert.ToInt32(f7.Tables[0].Rows[i]["tenure_sub_code1"]) + "", "");
                            
                            f7.Tables[0].Rows[i]["tenure_name"] = tenure_name;
                            f7.Tables[0].Rows[i]["subtenure_name"] = subtenure_name;
                            f7.Tables[0].Rows[i]["subsubtenure_name"] = subsubtenure_name;
                            f7.Tables[0].AcceptChanges();
                        }

                        gdvSurvey.DataSource = f7.Tables[0].DefaultView;
                        gdvSurvey.DataBind();
                        Session["ds"] = f7;
                        btnSave.Enabled = true;
                    }
                    else
                    {
                        btnSave.Enabled = true;
                        string popupScript = "<script language='javascript'>alert('निवडलेल्या सर्व्हे क्रमांकाची माहिती उपलब्ध नाही.');</script>";
                        ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                    }
                    btnSave.Enabled = true;
                }
            }
            else
            {
                btnSave.Enabled = false;
                string popupScript = "<script language='javascript'>alert('सर्व्हे क्रमांक निवडा.');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                return;
            }
        
    }
    

    public void BindDrp()
    {
        string imaginary_mut_no_flag = con.funReturnSingleValue((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + Convert.ToString(Session["ccode"]) + "'", "");
        if (Convert.ToBoolean(imaginary_mut_no_flag))
        {
            Session["imaginary_mutno"] = "100000";
        }
        else
        {
            Session["imaginary_mutno"] = "5000000";
        }

        string pincase = "rtrim(((CASE WHEN f7.pin<>'' THEN cast(f7.pin as text)|| '/' WHEN f7.pin='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin1<>'' THEN cast(f7.pin1 as text)|| '/' WHEN f7.pin1='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin2<>'' THEN cast(f7.pin2 as text)|| '/' WHEN f7.pin2='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin3<>'' THEN cast(f7.pin3 as text)|| '/' WHEN f7.pin3='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin4<>'' THEN cast(f7.pin4 as text)|| '/' WHEN f7.pin4='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin5<>'' THEN cast(f7.pin5 as text)|| '/' WHEN f7.pin5='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin6<>'' THEN cast(f7.pin6 as text)|| '/' WHEN f7.pin6='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin7<>'' THEN cast(f7.pin7 as text)|| '/' WHEN f7.pin7='' THEN '' END)  ||";
        pincase += "(CASE WHEN f7.pin8<>'' THEN cast(f7.pin8 as text)|| '/' WHEN f7.pin8='' THEN '' END)),'/')AS pins";

        DataSet ds_survey = obj.funReturnDataSet((string)Session["DataBaseName"], (string)Session["SchemaName"] + ".form7 f7", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,"+ pincase , " ccode='" + Convert.ToString(Session["ccode"]) + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 having count(pin || '#' ||pin1|| '#' ||pin2|| '#' ||pin3|| '#' ||pin4|| '#' ||pin5|| '#' ||pin6|| '#' ||pin7|| '#' ||pin8)> 1 and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + (string)Session["SchemaName"] + ".form7_odc where ccode='" + Convert.ToString(Session["ccode"]) + "' ) ", "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        if (ds_survey != null && ds_survey.Tables[0].Rows.Count > 0)
        {
            drpSurveyNo.DataSource = ds_survey.Tables[0].DefaultView;
            drpSurveyNo.DataTextField = ds_survey.Tables[0].Columns["pins"].ToString();
            drpSurveyNo.DataValueField = ds_survey.Tables[0].Columns["pins"].ToString();
            drpSurveyNo.DataBind();
            drpSurveyNo.Items.Insert(0, "---निवडा---");
            //  Session["ds"] = ds_survey;
            Session["ds_survey"] = ds_survey;
            btnSearch.Enabled = true;
            drpSurveyNo.Enabled = true;
            
        }
        else
        {
            btnSearch.Enabled = false;
            drpSurveyNo.Enabled = false;
            btnSave.Enabled = false;
            string popupScript = "<script language='javascript'>alert('निवडलेल्या गावात माहिती उपलब्ध नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
       
    }
    protected void gdvSurvey_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

    }
    protected void gdvSurvey_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
    protected void gdvSurvey_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
   
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        gdvSurvey.DataSource = null;
        gdvSurvey.DataBind();
        lblSurveySelectedDisp.Visible = false;
        lblSurveySelcted.Text = string.Empty;
        lblSurveySelcted.Visible = false;
        btnSave.Enabled = false;
        BindDrp();
    }
    protected void btnback_Click(object sender, EventArgs e)
    {
        gdvSurvey.DataSource = null;
        gdvSurvey.DataBind();
        lblSurveySelectedDisp.Visible = false;
        lblSurveySelcted.Text = string.Empty;
        lblSurveySelcted.Visible = false;
        lblMutNo.Text = string.Empty;
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (DbTransaction transaction = connection.BeginTransaction())
                {
                    DbCommand dbCmd;
                    using (dbCmd = connection.CreateCommand())
                    {
                        try
                        {
                            if (Request.Form["confirm_value"] != "notOk")
                            {
                                int check = 0;
                                DataSet ds = (DataSet)Session["ds"];
                                string descripancy_status = string.Empty;
                                string check_status = string.Empty;

                                for (int i = 0; i < gdvSurvey.Rows.Count; i++)
                                {
                                    CheckBox Check_ = (CheckBox)gdvSurvey.Rows[i].FindControl("CheckBox1");

                                    if (Check_.Checked == true)
                                    {
                                        check_status = "true";
                                        break;
                                    }
                                }
                                if (check_status == string.Empty)
                                {
                                    string popupScript = "<script language='javascript'>alert('सर्व्हे क्रमांक डुप्लिकेट दुरुस्ती करण्यासाठी,  जे रेकॉर्ड योग्य आहे त्यासमोर टिक करुन ते रेकॉर्ड साठविण्यासाठी निवडणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                                }

                                string deal_textual = string.Empty;
                                for (int i = 0; i < gdvSurvey.Rows.Count; i++)
                                {
                                    descripancy_status = string.Empty;

                                    CheckBox CheckBox1 = (CheckBox)gdvSurvey.Rows[i].FindControl("CheckBox1");

                                    if (CheckBox1.Checked == true)
                                    {
                                        descripancy_status = "OK";

                                        // '" + Convert.ToString(ds.Tables[0].Rows[i]["tenure_name"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["subtenure_name"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["subsubtenure_name"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["local_name"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["boundry_id"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["khand_no"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["marked"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["old_mut_no"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["mut_no"]) + "'
                                       // deal_textual = "सर्व्हे क्रमांक डुप्लिकेट दुरुस्ती करण्यासाठी, सदर रेकॉर्ड योग्य असल्याने कायम करण्यासाठी साठविण्यात आले आहे. रेकॉर्डची माहिती:\n सर्व्हे क्रमांक :" + Convert.ToString(ds.Tables[0].Rows[i]["pins"]) + "  भूधारणा प्रकार : " + Convert.ToString(ds.Tables[0].Rows[i]["tenure_name"]) + " भूधारणा उपप्रकार :" + Convert.ToString(ds.Tables[0].Rows[i]["subtenure_name"]) + " भूधारणा उप उपप्रकार :" + Convert.ToString(ds.Tables[0].Rows[i]["subsubtenure_name"]) + "  शेतीचे स्थानिक नाव : " + Convert.ToString(ds.Tables[0].Rows[i]["local_name"]) + " सीमा व भुमापन चिन्हे:" + Convert.ToString(ds.Tables[0].Rows[i]["boundry_id"]) + " एकक :" + Convert.ToString(ds.Tables[0].Rows[i]["unit"]) + " फेरफार क्रमांक :" + Convert.ToString(ds.Tables[0].Rows[i]["old_mut_no"]) + " जुना फेरफार क्रमांक :" + Convert.ToString(ds.Tables[0].Rows[i]["mut_no"]) + " कंस:" + Convert.ToString(ds.Tables[0].Rows[i]["markedtext"]) + "";

                                        deal_textual = " सर्व्हे क्रमांक :" + Convert.ToString(ds.Tables[0].Rows[i]["pins"]) + "\t";
                                        
                                        if(Convert.ToString(ds.Tables[0].Rows[i]["tenure_name"]) !=string.Empty)
                                        {
                                             deal_textual =  deal_textual  + "\t भूधारणा प्रकार : " + Convert.ToString(ds.Tables[0].Rows[i]["tenure_name"]) +"";
                                        }
                                        if(Convert.ToString(ds.Tables[0].Rows[i]["subtenure_name"])!= string.Empty)
                                        {
                                            deal_textual = deal_textual + "\t भूधारणा उपप्रकार : " + Convert.ToString(ds.Tables[0].Rows[i]["subtenure_name"]) + "";
                                        }
                                        if (Convert.ToString(ds.Tables[0].Rows[i]["subsubtenure_name"]) != string.Empty)
                                        {
                                            deal_textual = deal_textual + "\t भूधारणा उपउपप्रकार : " + Convert.ToString(ds.Tables[0].Rows[i]["subsubtenure_name"]) + "";
                                        }
                                        if (Convert.ToString(ds.Tables[0].Rows[i]["local_name"]) != string.Empty)
                                        {
                                            deal_textual = deal_textual + "\t  शेतीचे स्थानिक नाव : " + Convert.ToString(ds.Tables[0].Rows[i]["local_name"]) + "";
                                        }
                                        if (Convert.ToString(ds.Tables[0].Rows[i]["boundry_id"]) != string.Empty)
                                        {
                                            deal_textual = deal_textual + "\t सीमा व भुमापन चिन्हे :" + Convert.ToString(ds.Tables[0].Rows[i]["boundry_id"]) + "";
                                        }
                                        if (Convert.ToString(ds.Tables[0].Rows[i]["unit"]) != string.Empty)
                                        {
                                            deal_textual = deal_textual + "\t एकक : " + Convert.ToString(ds.Tables[0].Rows[i]["unit"]) + "";
                                        }
                                        if (Convert.ToString(ds.Tables[0].Rows[i]["mut_no"]) != string.Empty)
                                        {
                                            deal_textual = deal_textual + "\t फेरफार क्रमांक : " + Convert.ToString(ds.Tables[0].Rows[i]["mut_no"]) + "";
                                        }
                                        if (Convert.ToString(ds.Tables[0].Rows[i]["old_mut_no"]) != string.Empty)
                                        {
                                            deal_textual = deal_textual + "\t  जुना फेरफार क्रमांक : " + Convert.ToString(ds.Tables[0].Rows[i]["old_mut_no"]) + "";
                                        }
                                        if (Convert.ToString(ds.Tables[0].Rows[i]["markedtext"]) != string.Empty)
                                        {
                                            deal_textual = deal_textual + "\t कंस : " + Convert.ToString(ds.Tables[0].Rows[i]["markedtext"]) + "";
                                        }
                                      
                                      

                                    }
                                    else
                                    {
                                        descripancy_status = "NOT OK";
                                    }
                                    obj.funInserSingleValueSevarthID(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_odc", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, tenure_code, tenure_sub_code, tenure_sub_code1,tenure_name, tenure_sub_name, tenure_sub_name1, local_name, boundry_id, khand_no, marked, old_mut_no, mut_no, new_mut_no, descripancy_status, talathi_sevarthid, save_date", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(ds.Tables[0].Rows[i]["pin"]) + "' ,'" + Convert.ToString(ds.Tables[0].Rows[i]["pin1"]) + "' ,'" + Convert.ToString(ds.Tables[0].Rows[i]["pin2"]) + "' ,'" + Convert.ToString(ds.Tables[0].Rows[i]["pin3"]) + "' ,'" + Convert.ToString(ds.Tables[0].Rows[i]["pin4"]) + "' ,'" + Convert.ToString(ds.Tables[0].Rows[i]["pin5"]) + "' ,'" + Convert.ToString(ds.Tables[0].Rows[i]["pin6"]) + "','" + Convert.ToString(ds.Tables[0].Rows[i]["pin7"]) + "','" + Convert.ToString(ds.Tables[0].Rows[i]["pin8"]) + "' ,'" + Convert.ToString(ds.Tables[0].Rows[i]["tenure_code"]) + "','" + Convert.ToString(ds.Tables[0].Rows[i]["tenure_sub_code"]) + "','" + Convert.ToString(ds.Tables[0].Rows[i]["tenure_sub_code1"]) + "' , '" + Convert.ToString(ds.Tables[0].Rows[i]["tenure_name"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["subtenure_name"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["subsubtenure_name"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["local_name"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["boundry_id"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["khand_no"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["marked"]).Trim() + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["old_mut_no"]) + "', '" + Convert.ToString(ds.Tables[0].Rows[i]["mut_no"]) + "', '" + Convert.ToString(lblMutNo.Text) + "', '" + Convert.ToString(descripancy_status) + "','" + Convert.ToString(Session["UserName"]) + "','now()' ", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    check = 1;
                                }

                                DataTable dt = ds.Tables[0].DefaultView.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8");
                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_kharedi", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,or_code4", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[0]["pin"]) + "', '" + Convert.ToString(dt.Rows[0]["pin1"]) + "','" + Convert.ToString(dt.Rows[0]["pin2"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin3"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin4"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin5"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin6"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin7"]) + "','" + Convert.ToString(dt.Rows[0]["pin8"]) + "','" + Convert.ToString(lblMutNo.Text) + "', 1 ", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    int tempcount = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "count(*)", " ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(lblMutNo.Text) + " ", "");
                                    if (tempcount > 0)
                                    {
                                        con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "mut_date=now(), mut_name='डाटा दुरुस्तीचा फेरफार',mut_type='128',mut_status_code='1',talathi_id='" + Convert.ToString(Session["UserName"]) + "',sdo_remark='" + Convert.ToString(Session["fullname"]).Trim() + "# '", "mut_no=" + Convert.ToString(lblMutNo.Text) + " and ccode = '" + Convert.ToString(Session["ccode"]) + "'", ref dbCmd, Convert.ToString(Session["UserName"]));
                                    }
                                    else
                                    {
                                        con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mutregister", "ccode,mut_no,mut_date,mut_name,mut_type,mut_status_code,talathi_id,sdo_remark", "'" + Convert.ToString(Session["ccode"]) + "'," + Convert.ToString(lblMutNo.Text) + ",now(),'डाटा दुरुस्तीचा फेरफार',128,'1','" + Convert.ToString(Session["UserName"]) + "','" + Convert.ToString(Session["fullname"]).Trim() + "# '", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    }

                                    // "नोंदीचा प्रकार : " + Convert.ToString(Session["sub_mut_name"]).Trim() + 

                                   // Deal_VI = "नोंदीचा प्रकार : " + Convert.ToString(Session["mut_name"]).Trim() + "\n" + "फेरफाराचा दिनांक :- " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\nमाहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4] + "\n";
                                    string deal_VI = string.Empty;

                                    int dealcount = con.funReturnSingleValueInt(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "count(*)", " ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(lblMutNo.Text) + " ", "");
                                    if(dealcount >0)
                                    {
                                        deal_VI = con.funReturnSingleValue(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "deal_text", " ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(lblMutNo.Text) + " ", "");
                                        deal_VI = deal_VI + "\n" + deal_textual;
                                    }
                                    else
                                    {
                                        deal_VI = "नोंदीचा प्रकार : " + Convert.ToString(Session["MutationDetail"]).Split('#')[2] + "\n" + "फेरफाराचा दिनांक :- " + Convert.ToString(Session["MutationDetail"]).Split('#')[3] + "\nमाहिती मिळालेचा दिनांक : " + Convert.ToString(Session["MutationDetail"]).Split('#')[4] + "\n";
                                        deal_VI = deal_VI + "सर्व्हे क्रमांक डुप्लिकेट दुरुस्ती करण्यासाठी, सदर रेकॉर्ड योग्य असल्याने कायम करण्यासाठी साठविण्यात आले आहे. रेकॉर्डची माहिती:\n  ";
                                        deal_VI = deal_VI + deal_textual;
                                    }
                                    con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "deal_text='" + deal_VI + "'", "ccode = '" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(lblMutNo.Text) + " ", ref dbCmd, Convert.ToString(Session["UserName"]));
                                    con.funInserSingleValueSevarthID(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".mut_deal", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,deal_text", "'" + Convert.ToString(Session["ccode"]) + "','" + Convert.ToString(dt.Rows[0]["pin"]) + "', '" + Convert.ToString(dt.Rows[0]["pin1"]) + "','" + Convert.ToString(dt.Rows[0]["pin2"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin3"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin4"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin5"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin6"]) + "' ,'" + Convert.ToString(dt.Rows[0]["pin7"]) + "','" + Convert.ToString(dt.Rows[0]["pin8"]) + "','" + Convert.ToString(lblMutNo.Text) + "', '" + Convert.ToString(deal_VI) + "' ", Convert.ToString(Session["UserName"]), ref dbCmd);
                                    if (Convert.ToString(Session["mut_status"]) == string.Empty)
                                    {
                                        con.funUpdateEditTables(Session["DataBaseName"].ToString(), Session["SchemaName"].ToString() + ".m_village_census", "mut_no='" + Convert.ToInt32(Session["mut_no"]) + "'", "ccode = '" + Convert.ToString(Session["ccode"]) + "'", ref dbCmd, Convert.ToString(Session["UserName"]));
                                    }
                                }
                                transaction.Commit();
                                gdvSurvey.DataSource = null;
                                gdvSurvey.DataBind();
                                lblSurveySelectedDisp.Visible = false;
                                lblSurveySelcted.Text = string.Empty;
                                lblSurveySelcted.Visible = false;

                               
                                if (check == 1)
                                {
                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    check = 0;
                                    btnSave.Enabled = false;
                                   
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('सर्व्हे क्रमांक डुप्लिकेट दुरुस्ती करण्यासाठी सर्व्हे क्रमांक निवडणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;

                                }
                                BindDrp();
                             //   Session["MutationDetail"] = grd_mutation.SelectedRow.Cells[1].Text + "#";
                                ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('{0}');</script>", "CopyofReport_6D.aspx"));
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('जे रेकॉर्ड योग्य आहे त्यासमोर टिक करुन ते रेकॉर्ड साठविण्यासाठी निवडावे.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["LoginID"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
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
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
    protected void btnEkFerfarAnekSurvey_Click(object sender, EventArgs e)
    {
       
        con.funSetDropDownList((string)Session["DatabaseName"], ref drpFerfar, (string)Session["SchemaName"] + ".mutregister_audit  a, " + (string)Session["SchemaName"] + ".mutregister  b ", "distinct a.mut_no,a.mut_no", "a.mut_no!=0 and a.ccode='" + (string)Session["ccode"] + "' and app_name='eMutation' and a.ccode=b.ccode and  b.mut_status_code=1 and b.mut_type  =128  and a.mut_no=b.mut_no and a.mut_type=b.mut_type and a.mut_status_code=b.mut_status_code and b.mut_no  not in( select distinct new_mut_no from " + (string)Session["SchemaName"] + ".form7_odc   where  ccode='" + (string)Session["ccode"] + "' and talathi_remark<>'' and (new_mut_no)  not in ((select distinct mut_no from " + (string)Session["SchemaName"] + ".new_notice_names   where  ccode='" + (string)Session["ccode"] + "') union (select distinct mut_no from " + (string)Session["SchemaName"] + ".notice_names   where   ccode='" + (string)Session["ccode"] + "'))) order by a.mut_no ", "");

        int cnt = con.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".mutregister_audit  a, " + (string)Session["SchemaName"] + ".mutregister  b ", "distinct count(a.mut_no)", "a.mut_no!=0 and a.ccode='" + (string)Session["ccode"] + "' and app_name='eMutation' and a.ccode=b.ccode and  b.mut_status_code=1 and b.mut_type  =128  and a.mut_no=b.mut_no and a.mut_type=b.mut_type and a.mut_status_code=b.mut_status_code and b.mut_no  not in( select distinct new_mut_no from " + (string)Session["SchemaName"] + ".form7_odc   where  ccode='" + (string)Session["ccode"] + "' and talathi_remark<>'' and (new_mut_no)  not in ((select distinct mut_no from " + (string)Session["SchemaName"] + ".new_notice_names   where  ccode='" + (string)Session["ccode"] + "') union (select distinct mut_no from " + (string)Session["SchemaName"] + ".notice_names   where   ccode='" + (string)Session["ccode"] + "'))) ", "");
        if (cnt == 0)
        {
            string popupScript = "<script language='javascript'>alert('अपूर्ण फेरफाराची माहिती भरण्यासाठी माहिती उपलब्ध नाही.');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            return;
        }
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_FerfarReuse').style.display = 'block';", true);
        drpFerfar.Enabled = true;
        pnlFerfarReuse.Visible = true;
        pnlFerfarReuse.Enabled = true;
        
    }
    protected void drpFerfar_SelectedIndexChanged(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, GetType(), @"poppup", @"document.getElementById('divpopup_FerfarReuse').style.display = 'block';", true);
        if (drpFerfar.SelectedItem.Text.ToString() != "--निवडा--")
        {
            Session["MutationDetail"] = Convert.ToString(Session["MutationDetail"]).Replace(Convert.ToString(Session["MutationDetail"]).Split('#')[0], drpFerfar.SelectedItem.Text);
            Session["mut_status"] ="Old";
            drpFerfar.Enabled = true;
        }
    }
    protected void lnkclose_Click(object sender, EventArgs e)
    {
        lblMutNo.Text = drpFerfar.SelectedItem.Text;
        pnlFerfarReuse.Visible = false;
        
    }
    protected void btnDeclaration_Click(object sender, EventArgs e)
    {
        try
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val); ;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (DbTransaction transaction = connection.BeginTransaction())
                {
                    DbCommand dbCmd;
                    using (dbCmd = connection.CreateCommand())
                    {
                        try
                        {
                            if (Request.Form["confirm_value"] != "notOk")
                            {
                                int check = 0;


                                int cnt_mut_no = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_odc", "count(*)", "ccode='"+Convert.ToString(Session["ccode"])+"' and new_mut_no='"+ Convert.ToString(lblMutNo.Text)+"' and talathi_remark=''", "");

                                if (cnt_mut_no > 0)
                                {
                                    obj.funUpdateMutTables(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_odc", "talathi_remark='Work Done'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and new_mut_no='" + Convert.ToString(lblMutNo.Text) + "' and talathi_remark='' ", ref dbCmd, Convert.ToString(Session["UserName"]));
                                    check = 1;
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('फेरफारातील सर्व सर्व्हे क्रमांक साठविल्याची घोषणा करण्यासाठी सदर फेरफार क्रमांक साठविण्यात आला नाही याची नोंद घ्यावी.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;
                                }
                                

                             
                                transaction.Commit();
                                gdvSurvey.DataSource = null;
                                gdvSurvey.DataBind();
                                lblSurveySelectedDisp.Visible = false;
                                lblSurveySelcted.Text = string.Empty;
                                lblSurveySelcted.Visible = false;

                                BindDrp();
                                if (check == 1)
                                {
                                    string popupScript = "<script language='javascript'>alert('माहिती साठवली आहे.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    check = 0;
                                    btnSave.Enabled = false;
                                    return;
                                }
                                else
                                {
                                    string popupScript = "<script language='javascript'>alert('फेरफारातील सर्व सर्व्हे क्रमांक साठविल्याची घोषणा करण्यासाठी सदर फेरफार क्रमांक साठविणे आवश्यक आहे याची नोंद घ्यावी.');</script>";
                                    ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                    return;

                                }
                            }
                            else
                            {
                                string popupScript = "<script language='javascript'>alert('फेरफारातील सर्व सर्व्हे क्रमांक साठविल्याची घोषणा करण्यासाठी सदर फेरफार क्रमांक निवडावा.');</script>";
                                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            ExceptionHandling excpt = new ExceptionHandling();
                            if (Session["LoginID"] != null)
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
                            else
                                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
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
            if (Session["LoginID"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["LoginID"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), string.Empty, Request.Url.Authority, Convert.ToString(Session["ccode"]), string.Empty);
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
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
     protected void btnVFVI_Click(object sender, EventArgs e)
     {
         ClientScript.RegisterStartupScript(this.GetType(), "newWindow", String.Format("<script>window.open('{0}');</script>", "CopyofReport_6D.aspx"));
     }
}