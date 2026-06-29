using System;
using System.Diagnostics;
using System.Configuration;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Text;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Data.Common;
using Npgsql;
using System.Linq;

namespace NIC.WebLMISLibrary
{
    public class clscommonfunedit
    {


        clsUser objUser = new clsUser();

        public clscommonfunedit(clsUser _objUser)
        {
            objUser = _objUser;
            clsCommonFunc func = new clsCommonFunc(objUser);
        }

        public DataSet funReturnAllMutatedUnsignedSurvey_nov2020(string databaseName, string schema, string _ccode)
        {
            DataBaseHandler handler = new DataBaseHandler(objUser);
            DbCommand command = handler.SetCommandText(schema + ".sp_get_all_unsigned_survey_for_dsp_new", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@p_ccode", DbType.String, _ccode);
            return handler.FillDataset(command);
        }

        public DataSet FillGridViewCircleWarasVFVI(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        {
            string command = "select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,v.mut_no + 1 as mut_no,mk.waras_vfvi_no,v.village_name,mk.ccode,mk.waras_vfvi_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(mut_date-m.notice_issue_date) is null) then 0 else abs(mut_date-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date,mk.table_name"

                                + " from  " + schemaname + ".waras_vfvi_mut_kharedi mk "
                                + " , " + schemaname + ".waras_vfvi_mutregister m "
                                + " , " + schemaname + ".m_village_census v "
                                + " where m.ccode='" + ccode + "' and m.ccode=mk.ccode and m.ccode=v.ccode and m.mut_no=0 and m.mut_no = mk.mut_no and m.mut_status_code=1  and mk.or_code4=0 and   mk.waras_vfvi_no=m.waras_vfvi_no and  mk.waras_vfvi_no in (select waras_vfvi_no from " + schemaname + ".tbl_6c_casefiles where  ccode='" + ccode + "' and  document_upload_decl= true and document_seen_status = true )  order by village_name ";
            // +" order by mk.or_code4 desc,m.isobjection NULLS LAST,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp";// offset " + (pageIndex * pageSize) + " limit " + pageSize;

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }


            return dsMaster;
            //grv.DataSource = dsMaster;
            //grv.DataBind();

            //if (dsMaster.Tables[0].Rows.Count > 0)
            //{
            //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            //}
            //else
            //{
            //    return 0;
            //}

        }


        public DataSet funReturnDataSet_mis(string querystr)
        {
            DataBaseHandler handler = new DataBaseHandler("MIS Connection String");
            DataSet set = new DataSet();
            DbCommand command = handler.SetCommandText(querystr, CommandType.Text);
            return handler.FillDataset(command);
        }
        public DataSet funReturnDataSet_counter(string querystr)
        {
            DataBaseHandler handler = new DataBaseHandler("Counter Connection String");
            DataSet set = new DataSet();
            DbCommand command = handler.SetCommandText(querystr, CommandType.Text);
            return handler.FillDataset(command);
        }       

        //public string funCheckSurvey_DSP(string DBName, string SchemaName, DataTable dt_pins, string ccode)
        //{
        //    int rpt3_flag = 0;
        //    string pin_value = "";
        //    int imaginary_mut_no = 100000;
        //    int rpt7_flag = 0;
        //    string blockfor = "";
        //    string pincase1 = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        //    pincase1 += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        //    pincase1 += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        //    pincase1 += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        //    pincase1 += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        //    pincase1 += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        //    pincase1 += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        //    pincase1 += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        //    pincase1 += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as pins";

        //    string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
        //    pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
        //    pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
        //    pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
        //    pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
        //    pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
        //    pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
        //    pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
        //    pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')  ";

        //    string pincase2 = "rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||";
        //    pincase2 += "(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||";
        //    pincase2 += "(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||";
        //    pincase2 += "(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||";
        //    pincase2 += "(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||";
        //    pincase2 += "(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||";
        //    pincase2 += "(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||";
        //    pincase2 += "(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||";
        //    pincase2 += "(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as pins";

        //    DataBaseHandler handler = new DataBaseHandler(DBName, "database Connection String");
        //    DataTable dt_chk_survey = new DataTable();
        //    int cont_img_check_set = this.funReturnSingleValueInt(DBName, SchemaName + ".m_village_census_check", "count(*)", "ccode='" + ccode + "'  and imaginary_mut_no_check = false", "");
        //    if (cont_img_check_set == 0)
        //    {
        //        imaginary_mut_no = 100000;
        //    }
        //    else
        //    {
        //        imaginary_mut_no = 5000000;
        //    }
        //    foreach (DataRow dr in dt_pins.Rows)
        //    {
        //        if (pin_value != "")
        //        {
        //            pin_value = pin_value + " or " + "pin||' '||pin1||' '||pin2||' '||pin3||' '||pin4||' '||pin5||' '||pin6||' '||pin7||' '||pin8='" + Convert.ToString(dr["pin"]) + " " + Convert.ToString(dr["pin1"]) + " " + Convert.ToString(dr["pin2"]) + " " + Convert.ToString(dr["pin3"]) + " " + Convert.ToString(dr["pin4"]) + " " + Convert.ToString(dr["pin5"]) + " " + Convert.ToString(dr["pin6"]) + " " + Convert.ToString(dr["pin7"]) + " " + Convert.ToString(dr["pin8"]) + "'";
        //        }
        //        else
        //            pin_value = "(pin||' '||pin1||' '||pin2||' '||pin3||' '||pin4||' '||pin5||' '||pin6||' '||pin7||' '||pin8='" + Convert.ToString(dr["pin"]) + " " + Convert.ToString(dr["pin1"]) + " " + Convert.ToString(dr["pin2"]) + " " + Convert.ToString(dr["pin3"]) + " " + Convert.ToString(dr["pin4"]) + " " + Convert.ToString(dr["pin5"]) + " " + Convert.ToString(dr["pin6"]) + " " + Convert.ToString(dr["pin7"]) + " " + Convert.ToString(dr["pin8"]) + "'";

        //        int dup100_flag_f7 = 0, total_count = 0, dupPK_flag = 0, count_f8A = 0, count_HD = 0, data_int = 0;

        //        #region [---Report 1---]

        //        int rpt1_flag = 0;
        //        //NO Check

        //        DataSet f7_area = this.funReturnDataSet(DBName, SchemaName + ".form7_area a," + SchemaName + ".form7 b", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h", "a.ccode='" + ccode + "'  and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "'  and    (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
        //        DataSet f7_khata = this.funReturnDataSet(DBName, SchemaName + ".form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + ccode + "' and a.marked<>'Y'  and  a.mut_no<" + imaginary_mut_no + "  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and    (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");

        //        if (f7_area.Tables[0].Rows.Count > 0 && f7_khata.Tables[0].Rows.Count > 0)
        //        {
        //            for (int i = 0; i < f7_area.Tables[0].Rows.Count; i++)
        //            {
        //                #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
        //                if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
        //                {
        //                    ///if ((Convert.ToString(f7_area.Tables[0].Rows[i]["form7_area"]) != Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_area"])) && ((Convert.ToString(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToString(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]))))
        //                    if ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) != Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"])) && ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]))))
        //                    {
        //                        rpt1_flag = 1;
        //                    }
        //                }

        //                #endregion

        //                #region [---CASE 2 : Potkharaba is non zero in form7_khata and non zero in form7_area]
        //                if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) != "0.0000")
        //                {
        //                    if ((Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])))
        //                    {
        //                        rpt1_flag = 1;
        //                    }
        //                }
        //            }
        //        }
        //        else
        //        {
        //            rpt1_flag = 1;
        //        }
        //                #endregion

        //        #endregion

        //        #region [---Report 2---]

        //        int rpt2_flag = 0;
        //        DataSet f7area_f7khata_mismatch = this.funReturnDataSet(DBName, "select a.numeric_pin,a.khata_no,sum(a.total_area_h) as form7_khata_area,b.area_8a as form8a_area,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8 from  " + SchemaName + ".form7_khata a," + SchemaName + ".form8a b where a.ccode='" + ccode + "' and a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.khata_no=b.khata_no and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and a.khata_no<>'500001' group by a.numeric_pin,b.area_8a,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.khata_no having b.area_8a<>sum(a.total_area_h) order by a.numeric_pin");
        //        if (f7area_f7khata_mismatch.Tables[0].Rows.Count >= 1)
        //            rpt2_flag = 1;

        //        #endregion


        //        #region [---Report 3 with Logic as  Per Current ODC report3---]
        //        //DataSet ds_form7 = new DataSet();
        //        //ds_form7.Tables.Clear();
        //        //DataSet ds_form1 = new DataSet();
        //        //DataTable dt_report = new DataTable();
        //        ////DataSet ds_form7 = new DataSet();
        //        //DataSet ds_form1_new = new DataSet();
        //        //DataTable dt_form7 = new DataTable();
        //        //DataTable dt_form1 = new DataTable();
        //        //decimal form1_tot = 0, form7_tot = 0, form1_pot = 0, form7_pot = 0, form7_area = 0;
        //        //bool flag;
        //        //int loop = 0, na_flag = 0, c1 = 0, c2 = 0, c3 = 0;
        //        //string f1_pins = string.Empty, f7_pins = string.Empty;
        //        //int mismatch_cnt = 0;
        //        //DataSet ds_f1_not_present = new DataSet();

        //        //ds_form1_new = this.funReturnDataSet(DBName, "(select numeric_pin,pin from " + SchemaName + ".form1 where ccode='" + ccode + "' and pin<>'' and pin='" + Convert.ToString(dr["pin"]) + "') union (select numeric_pin,pin from " + SchemaName + ".form7 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "'  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin, pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from  " + SchemaName + ".form7_khata where  ccode ='" + ccode + "' and khata_no='500001') and  pin not in (select pin from " + SchemaName + ".form1 where ccode='" + ccode + "'  )) order by numeric_pin,pin");
        //        //ds_form1 = this.funReturnDataSet(DBName, SchemaName + ".form1", "*," + pincase1, "ccode='" + ccode + "' and pin<>'' and pin='" + Convert.ToString(dr["pin"]) + "' ", "numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        //        //ds_form7 = this.funReturnDataSet(DBName, SchemaName + ".form7_area a," + SchemaName + ".form7 b", "a.*," + pincase2, "a.ccode='" + ccode + "'  and a.pin='" + Convert.ToString(dr["pin"]) + "'  and  (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  from  " + SchemaName + ".form7_khata where  ccode ='" + ccode + "' and khata_no='500001') and  a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.ccode=b.ccode", "a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");

        //        //ds_form1_new.Tables[0].DefaultView.Sort = "numeric_pin ASC";
        //        //ds_form1_new.AcceptChanges();

        //        //dt_form1 = ds_form1.Tables[0].Clone();
        //        //dt_form7 = ds_form7.Tables[0].Clone();
        //        //this.createTable(dt_report, "survey_no,vf1,vf1_area,vf1_potkharaba,vf7,vf7_area,vf7_potkharaba,khand_no,na_check,f1_pins,f7_pins");

        //        //if (ds_form1.Tables[0].Rows.Count > 0)
        //        //{
        //        //    total_count = ds_form1_new.Tables[0].Rows.Count;
        //        //    foreach (DataRow dr3 in ds_form1_new.Tables[0].Rows)
        //        //    {
        //        //        int khandno = 0;
        //        //        //ds_form1_new = objcls.funReturnDataSet(DBName, SchemaName + ".form1", "*," + pincase1, "ccode='" + Convert.ToString(ccode) + "' and pin='" + Convert.ToString(dr["pin"].ToString()) + "' and (pin1<>'' or pin2<>'' or pin3<>'' or pin4<>'' or pin5<>'' or pin6<>'' or pin7<>'' or pin8<>'')", "numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        //        //        ////ds_form1_new = objcls.funReturnDataSet(DBName, SchemaName + ".form1", "*," + pincase1, "ccode='" + Convert.ToString(ccode) + "' and pin='" + Convert.ToString(dr["pin"]) + "'", "numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        //        //        ////ds_form7 = objcls.funReturnDataSet(DBName, SchemaName + ".form7_area a," + SchemaName + ".form7 b", "a.*," + pincase, "a.ccode='" + Convert.ToString(ccode) + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and b.marked<>'Y' and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.ccode=b.ccode", "a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
        //        //        if (ds_form1.Tables[0].Rows.Count > 0)
        //        //        {
        //        //            foreach (DataRow drowform1 in ds_form1.Tables[0].Select("pin='" + Convert.ToString(dr3["pin"]) + "'"))
        //        //            {
        //        //                dt_form1.ImportRow(drowform1);
        //        //            }
        //        //        }
        //        //        if (ds_form7.Tables[0].Rows.Count > 0)
        //        //        {
        //        //            foreach (DataRow drowf7 in ds_form7.Tables[0].Select("pin='" + Convert.ToString(dr3["pin"]) + "'"))
        //        //            {
        //        //                dt_form7.ImportRow(drowf7);
        //        //            }
        //        //        }
        //        //        #region [---Potkharaba in VF_I is maintained as NA in VF-VII Check 23-06-2014---]
        //        //        if (dt_form7.Rows.Count > 0)
        //        //        {
        //        //            foreach (DataRow drtemp in dt_form7.Select("na_area_h>0.0000"))
        //        //            {
        //        //                na_flag = 1;
        //        //                break;
        //        //            }
        //        //        }
        //        //        #endregion

        //        //        if (dt_form1.Rows.Count > dt_form7.Rows.Count)
        //        //        {
        //        //            for (int i = 0; i < dt_form1.Rows.Count; i++)
        //        //            {
        //        //                DataRow dr_report = dt_report.NewRow();

        //        //                if (i < dt_form1.Rows.Count)// To check if next row exists or not
        //        //                {
        //        //                    dr_report["survey_no"] = Convert.ToString(dt_form1.Rows[i]["pin"]);
        //        //                    dr_report["vf1"] = Convert.ToString(dt_form1.Rows[i]["pins"]);
        //        //                    //dr_report["vf1_area"] = Convert.ToString(dt_form1.Rows[i]["net_cultivable_h"]);
        //        //                    //dr_report["vf1_potkharaba"] = Convert.ToString(dt_form1.Rows[i]["uncultivable_h"]);

        //        //                    dr_report["vf1_area"] = Convert.ToString((Convert.ToDecimal(dt_form1.Rows[i]["net_cultivable_h"])) * 100);
        //        //                    dr_report["vf1_potkharaba"] = Convert.ToString((Convert.ToDecimal(dt_form1.Rows[i]["uncultivable_h"])) * 100);

        //        //                    //dr_report["vf1_area"] = Math.Round((Convert.ToDecimal(dt_form1.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])), 4);
        //        //                    //dr_report["vf1_potkharaba"] = Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])), 4);


        //        //                    form1_tot += (Convert.ToDecimal(dt_form1.Rows[i]["net_cultivable_h"])) * 100;
        //        //                    form1_pot += (Convert.ToDecimal(dt_form1.Rows[i]["uncultivable_h"])) * 100;
        //        //                    f1_pins += Convert.ToString(dt_form1.Rows[i]["pins"]) + ",";
        //        //                }

        //        //                if (i < dt_form7.Rows.Count)// To check if next row exists or not
        //        //                {
        //        //                    dr_report["vf7"] = Convert.ToString(dt_form7.Rows[i]["pins"]);

        //        //                    string khand_no = this.funReturnSingleValue(DBName, SchemaName + ".form7", "khand_no", "ccode='" + ccode + "' and pin='" + Convert.ToString(dt_form7.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_form7.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_form7.Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dt_form7.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_form7.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_form7.Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dt_form7.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_form7.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_form7.Rows[i]["pin8"]) + "'", "");
        //        //                    if (khand_no.Trim() == "2")
        //        //                    {
        //        //                        khandno = 2;
        //        //                        dr_report["vf7_area"] = Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])), 4);
        //        //                        dr_report["vf7_potkharaba"] = Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])), 4);

        //        //                        form7_tot += Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])), 4);
        //        //                        form7_pot += Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])), 4);
        //        //                    }
        //        //                    else
        //        //                    {
        //        //                        dr_report["vf7_area"] = (Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])) * 100;
        //        //                        dr_report["vf7_potkharaba"] = (Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])) * 100;

        //        //                        form7_tot += (Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])) * 100;
        //        //                        form7_pot += (Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])) * 100;
        //        //                    }
        //        //                    f7_pins += Convert.ToString(dt_form7.Rows[i]["pins"]) + ",";
        //        //                }

        //        //                dt_report.Rows.Add(dr_report);
        //        //                flag = true;
        //        //            }

        //        //            DataRow dr_report1 = dt_report.NewRow();
        //        //            dr_report1["vf1"] = "एकुण क्षेत्र";
        //        //            dr_report1["vf1_area"] = Convert.ToDecimal(form1_tot);
        //        //            dr_report1["vf1_potkharaba"] = Convert.ToDecimal(form1_pot);
        //        //            dr_report1["vf7"] = "एकुण क्षेत्र";
        //        //            dr_report1["vf7_area"] = Convert.ToDecimal(form7_tot);
        //        //            dr_report1["vf7_potkharaba"] = Convert.ToString(form7_pot);
        //        //            if (khandno == 2)
        //        //                dr_report1["khand_no"] = "2";
        //        //            if (na_flag == 1)
        //        //                dr_report1["na_check"] = "1";
        //        //            dr_report1["f1_pins"] = f1_pins.Trim(',');
        //        //            dr_report1["f7_pins"] = f7_pins.Trim(',');
        //        //            dt_report.Rows.Add(dr_report1);
        //        //            f1_pins = string.Empty; f7_pins = string.Empty;
        //        //        }
        //        //        else if (dt_form7.Rows.Count > dt_form1.Rows.Count)
        //        //        {
        //        //            for (int i = 0; i < dt_form7.Rows.Count; i++)
        //        //            {
        //        //                DataRow dr_report = dt_report.NewRow();

        //        //                if (i < dt_form7.Rows.Count)// To check if next row exists or not
        //        //                {
        //        //                    dr_report["vf7"] = Convert.ToString(dt_form7.Rows[i]["pins"]);
        //        //                    string khand_no = this.funReturnSingleValue(DBName, SchemaName + ".form7", "khand_no", "ccode='" + ccode + "' and pin='" + Convert.ToString(dt_form7.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_form7.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_form7.Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dt_form7.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_form7.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_form7.Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dt_form7.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_form7.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_form7.Rows[i]["pin8"]) + "'", "");
        //        //                    if (khand_no.Trim() == "2")
        //        //                    {
        //        //                        khandno = 2;
        //        //                        dr_report["vf7_area"] = Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])), 4);
        //        //                        dr_report["vf7_potkharaba"] = Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])), 4);

        //        //                        form7_tot += Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])), 4);
        //        //                        form7_pot += Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])), 4);
        //        //                    }
        //        //                    else
        //        //                    {
        //        //                        dr_report["vf7_area"] = (Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])) * 100;
        //        //                        dr_report["vf7_potkharaba"] = (Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])) * 100;

        //        //                        form7_tot += (Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])) * 100;
        //        //                        form7_pot += (Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])) * 100;
        //        //                    }
        //        //                    f7_pins += Convert.ToString(dt_form7.Rows[i]["pins"]) + ",";
        //        //                }

        //        //                if (i < dt_form1.Rows.Count)// To check if next row exists or not
        //        //                {
        //        //                    dr_report["survey_no"] = Convert.ToString(dt_form1.Rows[i]["pin"]);
        //        //                    dr_report["vf1"] = Convert.ToString(dt_form1.Rows[i]["pins"]);
        //        //                    //dr_report["vf1_area"] = Convert.ToString(dt_form1.Rows[i]["net_cultivable_h"]);
        //        //                    //dr_report["vf1_potkharaba"] = Convert.ToString(dt_form1.Rows[i]["uncultivable_h"]);

        //        //                    dr_report["vf1_area"] = Convert.ToString((Convert.ToDecimal(dt_form1.Rows[i]["net_cultivable_h"])) * 100);
        //        //                    dr_report["vf1_potkharaba"] = Convert.ToString((Convert.ToDecimal(dt_form1.Rows[i]["uncultivable_h"])) * 100);


        //        //                    form1_tot += (Convert.ToDecimal(dt_form1.Rows[i]["net_cultivable_h"])) * 100;
        //        //                    form1_pot += (Convert.ToDecimal(dt_form1.Rows[i]["uncultivable_h"])) * 100;
        //        //                    f1_pins += Convert.ToString(dt_form1.Rows[i]["pins"]) + ",";
        //        //                }
        //        //                dt_report.Rows.Add(dr_report);
        //        //            }

        //        //            DataRow dr_report1 = dt_report.NewRow();
        //        //            dr_report1["vf1"] = "एकुण क्षेत्र";
        //        //            dr_report1["vf1_area"] = Convert.ToDecimal(form1_tot);
        //        //            dr_report1["vf1_potkharaba"] = Convert.ToDecimal(form1_pot);
        //        //            dr_report1["vf7"] = "एकुण क्षेत्र";
        //        //            dr_report1["vf7_area"] = Convert.ToDecimal(form7_tot);
        //        //            dr_report1["vf7_potkharaba"] = Convert.ToString(form7_pot);
        //        //            if (khandno == 2)
        //        //                dr_report1["khand_no"] = "2";
        //        //            if (na_flag == 1)
        //        //                dr_report1["na_check"] = "1";
        //        //            dr_report1["f1_pins"] = f1_pins.Trim(',');
        //        //            dr_report1["f7_pins"] = f7_pins.Trim(',');
        //        //            dt_report.Rows.Add(dr_report1);
        //        //            f1_pins = string.Empty; f7_pins = string.Empty;
        //        //        }
        //        //        else if (dt_form7.Rows.Count == dt_form1.Rows.Count)
        //        //        {
        //        //            for (int i = 0; i < dt_form1.Rows.Count; i++)
        //        //            {
        //        //                DataRow dr_report = dt_report.NewRow();

        //        //                if (i < dt_form1.Rows.Count)// To check if next row exists or not
        //        //                {
        //        //                    dr_report["survey_no"] = Convert.ToString(dt_form1.Rows[i]["pin"]);
        //        //                    dr_report["vf1"] = Convert.ToString(dt_form1.Rows[i]["pins"]);
        //        //                    //dr_report["vf1_area"] = Convert.ToString(dt_form1.Rows[i]["net_cultivable_h"]);
        //        //                    //dr_report["vf1_potkharaba"] = Convert.ToString(dt_form1.Rows[i]["uncultivable_h"]);

        //        //                    dr_report["vf1_area"] = Convert.ToString((Convert.ToDecimal(dt_form1.Rows[i]["net_cultivable_h"])) * 100);
        //        //                    dr_report["vf1_potkharaba"] = Convert.ToString((Convert.ToDecimal(dt_form1.Rows[i]["uncultivable_h"])) * 100);


        //        //                    form1_tot += (Convert.ToDecimal(dt_form1.Rows[i]["net_cultivable_h"])) * 100;
        //        //                    form1_pot += (Convert.ToDecimal(dt_form1.Rows[i]["uncultivable_h"])) * 100; ;
        //        //                    f1_pins += Convert.ToString(dt_form1.Rows[i]["pins"]) + ",";
        //        //                }

        //        //                if (i < dt_form7.Rows.Count)// To check if next row exists or not
        //        //                {
        //        //                    dr_report["vf7"] = Convert.ToString(dt_form7.Rows[i]["pins"]);

        //        //                    string khand_no = this.funReturnSingleValue(DBName, SchemaName + ".form7", "khand_no", "ccode='" + ccode + "' and pin='" + Convert.ToString(dt_form7.Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(dt_form7.Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(dt_form7.Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(dt_form7.Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(dt_form7.Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(dt_form7.Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(dt_form7.Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(dt_form7.Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(dt_form7.Rows[i]["pin8"]) + "'", "");
        //        //                    if (khand_no.Trim() == "2")
        //        //                    {
        //        //                        khandno = 2;
        //        //                        dr_report["vf7_area"] = Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])), 4);
        //        //                        dr_report["vf7_potkharaba"] = Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])), 4);

        //        //                        form7_tot += Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])), 4);
        //        //                        form7_pot += Math.Round((Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])), 4);
        //        //                    }
        //        //                    else
        //        //                    {
        //        //                        dr_report["vf7_area"] = (Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])) * 100;
        //        //                        dr_report["vf7_potkharaba"] = (Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])) * 100;

        //        //                        form7_tot += (Convert.ToDecimal(dt_form7.Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["na_area_h"])) * 100;
        //        //                        form7_pot += (Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(dt_form7.Rows[i]["potkharaba_b_h"])) * 100;
        //        //                    }
        //        //                    f7_pins += Convert.ToString(dt_form7.Rows[i]["pins"]) + ",";
        //        //                }


        //        //                dt_report.Rows.Add(dr_report);

        //        //            }

        //        //            DataRow dr_report1 = dt_report.NewRow();
        //        //            dr_report1["vf1"] = "एकुण क्षेत्र";
        //        //            dr_report1["vf1_area"] = Convert.ToDecimal(form1_tot);
        //        //            dr_report1["vf1_potkharaba"] = Convert.ToDecimal(form1_pot);
        //        //            dr_report1["vf7"] = "एकुण क्षेत्र";
        //        //            dr_report1["vf7_area"] = Convert.ToDecimal(form7_tot);
        //        //            dr_report1["vf7_potkharaba"] = Convert.ToString(form7_pot);
        //        //            if (khandno == 2)
        //        //                dr_report1["khand_no"] = "2";
        //        //            if (na_flag == 1)
        //        //                dr_report1["na_check"] = "1";
        //        //            dr_report1["f1_pins"] = f1_pins.Trim(',');
        //        //            dr_report1["f7_pins"] = f7_pins.Trim(',');
        //        //            dt_report.Rows.Add(dr_report1);

        //        //            f1_pins = string.Empty; f7_pins = string.Empty;
        //        //        }

        //        //        form1_tot = 0;
        //        //        form1_pot = 0;
        //        //        form7_tot = 0;
        //        //        form7_pot = 0;

        //        //        na_flag = 0; dt_form1.Clear(); dt_form7.Clear();
        //        //    }
        //        //    //if (dt_report.Rows.Count >= 1)
        //        //    //    rpt3_flag = 1;

        //        //    //if ((Convert.ToDecimal(dt_report.Rows[dt_report.Rows.Count - 1]["vf1_area"].ToString()) + Convert.ToDecimal(dt_report.Rows[dt_report.Rows.Count - 1]["vf1_potkharaba"].ToString())) == (Convert.ToDecimal(dt_report.Rows[dt_report.Rows.Count - 1]["vf7_area"].ToString()) + Convert.ToDecimal(dt_report.Rows[dt_report.Rows.Count - 1]["vf7_potkharaba"].ToString())))
        //        //    decimal diff = (Convert.ToDecimal(dt_report.Rows[dt_report.Rows.Count - 1]["vf1_area"].ToString()) + Convert.ToDecimal(dt_report.Rows[dt_report.Rows.Count - 1]["vf1_potkharaba"].ToString())) - (Convert.ToDecimal(dt_report.Rows[dt_report.Rows.Count - 1]["vf7_area"].ToString()) + Convert.ToDecimal(dt_report.Rows[dt_report.Rows.Count - 1]["vf7_potkharaba"].ToString()));
        //        //    if (diff == 0.0000M)
        //        //    {
        //        //        rpt3_flag = 0;
        //        //    }
        //        //    else if (Math.Abs(diff) > 0.0000M && Math.Abs(diff) < 1.0000M)
        //        //    {
        //        //        //flag = false;
        //        //        rpt3_flag = 0;
        //        //    }
        //        //    else
        //        //    {
        //        //        rpt3_flag = 1;
        //        //    }
        //        //    ds_form7.Tables.Clear();
        //        //}
        //        //else
        //        //{
        //        //    rpt3_flag = 1;
        //        //}
        //        #endregion

        //        #region [---Report 4---]

        //        int rpt4_flag = 0;

        //        //                DataSet f7_area_mismatch = this.funReturnDataSet(DBName, "select numeric_pin,jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h) as sum,total_area_h,na_area_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_area  where total_area_h<>na_area_h and ccode='" + ccode + "' and total_area_h>0 and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') group by  jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,total_area_h,na_area_h,numeric_pin having sum(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h)<>total_area_h and na_area_h<>0 order by numeric_pin");
        //        DataSet f7_area_mismatch = this.funReturnDataSet(DBName, "select numeric_pin,jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h) as sum,total_area_h,na_area_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_area  where total_area_h<>na_area_h and ccode='" + ccode + "' and total_area_h>0 and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001' ) group by  jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,total_area_h,na_area_h,numeric_pin having sum(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h)<>total_area_h  order by numeric_pin");
        //        if (f7_area_mismatch.Tables[0].Rows.Count >= 1)
        //            rpt4_flag = 1;
        //        #endregion

        //        #region [---Report 5---]

        //        int rpt5_flag = 0;
        //        DataSet holder_detail = this.funReturnDataSet(DBName, "SELECT distinct ccode,khata_no,fname||' '||mname||' '||lname||' '||topan_name as full_name,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "' AND KHATA_NO<>'500001' and mut_no<=" + imaginary_mut_no + " AND (khata_no,fname,mname,lname,topan_name) Not IN (select khata_no,fname,mname,lname,topan_name   from " + SchemaName + ".holder_detail where ccode='" + ccode + "' ) and old_mut_no<=" + imaginary_mut_no + " and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' order by numeric_pin");
        //        if (holder_detail.Tables[0].Rows.Count >= 1)
        //            rpt5_flag = 1;

        //        #endregion

        //        #region [---Report 6---]

        //        int rpt6_flag = 0;
        //        //DataSet rpt6 = this.funReturnDataSet(DBName, "select distinct(numeric_pin) as pins,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,fname,mname,lname,topan_name from " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and fname=(fname||''||mname||''||lname||''||topan_name) and mname='' and lname='' and topan_name='' and fname<>'सरकार' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे'  and (fname,mname,lname,topan_name) in(select fname,mname,lname,topan_name from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and fname=(fname||''||mname||''||lname||''||topan_name) and mname='' and lname='' and topan_name='' and fname<>'सरकार' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे'  and marked<>'Y' group by  fname,mname,lname,topan_name) and marked<>'Y' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,numeric_pin,fname,mname,lname,topan_name order by numeric_pin");
        //        //if (rpt6.Tables[0].Rows.Count >= 1)
        //        //    rpt6_flag = 1;

        //        #endregion

        //        #region [---Report 7---]
        //        int rptKhataType_flag = 0;

        //        DataSet rpt7_khata_nos = this.funReturnDataSet(DBName, "select distinct(khata_no)  from " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'");

        //        foreach (DataRow drow in rpt7_khata_nos.Tables[0].Rows)
        //        {

        //            DataSet rptKhataType = this.funReturnDataSet(DBName, "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) as cnt from " + SchemaName + ".holder_detail a," + SchemaName + ".m_khata_type b " +
        //                    " where ccode='" + ccode + "' and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='2' or a.khata_type='3' or a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
        //                    " group by a.khata_no,a.khata_type,b.khata_description  having count(a.khata_no::int)=1 order by (a.khata_no::int)) union " +

        //                    "( select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + SchemaName + ".holder_detail a," + SchemaName + ".m_khata_type b " +
        //                    " where ccode='" + ccode + "'  and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='1') and a.marked<>'Y'  and a.old_mut_no<" + imaginary_mut_no + " " +
        //                    " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +

        //                    "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + SchemaName + ".holder_detail a," + SchemaName + ".m_khata_type b where ccode='" + ccode + "'  and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
        //                    " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +
        //                    " ( select distinct a.khata_no::int,a.khata_type,'' as khata_description,count(a.*) from " + SchemaName + ".holder_detail as a join " + SchemaName + ".holder_detail as b " +
        //                    " on a.ccode=b.ccode and a.khata_no=b.khata_no and a.khata_type<>b.khata_type and a.marked=b.marked " +
        //                    " where a.ccode='" + ccode + "'  and a.khata_no='" + drow["khata_no"] + "' and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " group by a.khata_no,a.khata_type,khata_description having count(*)>1 order by khata_no)");

        //            if (rptKhataType.Tables[0].Rows.Count >= 1)
        //                rpt7_flag = 1;

        //        }
        //        #endregion
        //        #region [---Report 8---]

        //        int rpt8_flag = 0;
        //        DataSet f7k_mut_blank = this.funReturnDataSet(DBName, "select khata_no,pin,pin,pin2,pin3,pin4,pin5,pin6,pin7,pin8,fname||' '||mname||' '||lname||' '||topan_name as full_name from " + SchemaName + ".form7_khata where mut_no='0' and ccode='" + ccode + "' and marked<>'Y'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') order by (khata_no::int)");
        //        if (f7k_mut_blank.Tables[0].Rows.Count >= 1)
        //            rpt8_flag = 1;

        //        #endregion

        //        #region [---Report 9---]

        //        int rpt9_flag = 0;
        //        //DataSet wrong_pin = this.funReturnDataSet(DBName, "select  numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase1 + " from " + SchemaName + ".form7 where  ccode='" + ccode + "' and (pin like '%\\+%' or pin1 like '%\\+%' or pin2 like '%\\+%' or pin3 like '%\\+%' or pin4 like '%\\+%'  or pin5 like '%\\+%' or pin6 like '%\\+%' or pin7 like '%\\+%'  or pin8 like '%\\+%'  or pin like '%\\-%' or pin1 like '%\\-%' or pin2 like '%\\-%' or pin3 like '%\\-%'  or pin4 like '%\\-%'  or pin5 like '%\\-%' or pin6 like '%\\-%' or pin7 like '%\\-%'  or pin8 like '%\\-%' or pin like '%\\*%' or pin1 like '%\\*%' or pin2 like '%\\*%' or pin3 like '%\\*%'  or pin4 like '%\\*%'  or pin5 like '%\\*%' or pin6 like '%\\*%' or pin7 like '%\\*%'  or pin8 like '%\\*%' or pin like '%\\/%' or pin1 like '%\\/%' or pin2 like '%\\/%'  or pin3 like '%\\/%'  or pin4 like '%\\/%'  or pin5 like '%\\/%' or pin6 like '%\\/%' or pin7 like '%\\/%'     or pin like '%\\ '  or pin1 like '%\\ '  or pin2 like '%\\ ' or pin3 like '%\\ ' or pin4 like '%\\ ' or pin5 like '%\\ '  or pin6 like '%\\ '  or pin7 like '%\\ ' or pin8 like '%\\ '  or pin  like '%़%'   or pin1 like '%़%' or pin2 like '%़%' or pin3 like '%़%' or pin4 like '%़%' or pin5 like '%़%' or pin6 like '%़%' or pin7 like '%़%' or pin8 like '%़%' ) and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'  and (ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not  in ( select  ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')   order by numeric_pin");
        //        //if (wrong_pin.Tables[0].Rows.Count >= 1)
        //        //    rpt9_flag = 1;

        //        #endregion

        //        #region [---Report 10---]

        //        int rpt10_flag = 0;
        //        DataSet anne_pai = this.funReturnDataSet(DBName, "select ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,sum(anne)as anne ,sum(pai) as pai,(sum(anne)+(sum(pai)/12)::int) as calculated_anne,(sum(pai)%12)::int as remaining_pai FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "'  and marked<>'Y' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') group by ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 having (sum(anne)+(sum(pai)/12)::int)>16 order by numeric_pin");
        //        if (anne_pai.Tables[0].Rows.Count >= 1)
        //            rpt10_flag = 1;

        //        #endregion

        //        #region [---Report 11---]

        //        int rpt11_flag = 0;
        //        DataSet other_right_code_zero = this.funReturnDataSet(DBName, SchemaName + ".form7 a left join " + SchemaName + ".form7_orights b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "b.mut_no,b.khata_no,b.tenant_name,b.numeric_pin,b.pin,b.pin1,b.pin2,b.pin3,b.pin4,b.pin5,b.pin6,b.pin7,b.pin8," + pincase2 + "", " b.ccode='" + ccode + "' and  b.tenant_name<>'' and b.marked<>'Y' and b.other_rights_code=0 and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "' and a.pin8='" + Convert.ToString(dr["pin8"]) + "'  and  (b.pin,b.pin1,b.pin2,b.pin3,b.pin4,b.pin5,b.pin6,b.pin7,b.pin8) not  in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where  ccode  ='" + ccode + "' and  khata_no ='500001') ", "numeric_pin");
        //        if (other_right_code_zero.Tables[0].Rows.Count >= 1)
        //            rpt11_flag = 1;

        //        #endregion

        //        #region [---Report 12---]

        //        int rpt12_flag = 0;
        //        DataSet f7or_mut_blank = this.funReturnDataSet(DBName, "select khata_no,numeric_pin,pin,pin,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenant_name from " + SchemaName + ".form7_orights where mut_no='0' and marked<>'Y' and ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') order by numeric_pin");
        //        if (f7or_mut_blank.Tables[0].Rows.Count >= 1)
        //            rpt12_flag = 1;

        //        #endregion

        //        #region [---Report 13---]

        //        int rpt13_flag = 0;
        //        DataSet tenure_0 = this.funReturnDataSet(DBName, "select  numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7 where  ccode='" + ccode + "' and tenure_code not in (1,2,3,4) and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') order by numeric_pin");
        //        if (tenure_0.Tables[0].Rows.Count >= 1)
        //            rpt13_flag = 1;

        //        #endregion

        //        #region [---Report 14---]

        //        int rpt14_flag = 0;
        //        //int year_uptp = 0;
        //        //if (System.DateTime.Now.Month > 7)
        //        //{
        //        //    //year_uptp = System.DateTime.Now.Year; this  is  ok  for  revenue  year but to clear  report we are cosidering  current year-1
        //        //    year_uptp = System.DateTime.Now.Year - 1;
        //        //}
        //        //else if (System.DateTime.Now.Month <= 7)
        //        //{
        //        //    year_uptp = System.DateTime.Now.Year - 1;
        //        //}

        //        //DataSet frm7_present_pin = this.funReturnDataSet(DBName, "select distinct   pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  ( (select a.ccode ,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8  from " + SchemaName + ".form7 a , " + SchemaName + ".form7_area b where a.ccode='" + ccode + "' and b.na_area_h<=0.0000   and a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form12_main where ccode='" + ccode + "' and  year_culti=" + (year_uptp - 2) + ") and   ( a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not  in (select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') order by numeric_pin) union ( select a.ccode, a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8  from  " + SchemaName + ".form7 a, " + SchemaName + ".form7_area b where a.ccode='" + ccode + "' and b.na_area_h<=0.0000 and   a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form12_main where ccode='" + ccode + "' and  year_culti=" + (year_uptp - 1) + ") and   ( a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not  in (select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') order by numeric_pin ) union ( select a.ccode, a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8  from  " + SchemaName + ".form7 a, " + SchemaName + ".form7_area b where a.ccode='" + ccode + "' and b.na_area_h<=0.0000  and   a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form12_main where ccode='" + ccode + "' and  year_culti=" + (year_uptp) + ") and   ( a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not  in (select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') order by numeric_pin ) ) as x");
        //        //if (frm7_present_pin.Tables[0].Rows.Count >= 1)
        //        //    rpt14_flag = 1;

        //        #endregion

        //        //New logic for  newly created  ODC  report 15  to  28
        //        #region [---Report 15---]
        //        int rpt15_flag = 0;
        //        DataSet ds_Blank = this.funReturnDataSet(DBName, SchemaName + ".form7_khata", "" + pincase1 + ",khata_no, (fname ||' '||  mname ||' '||   lname ||' '||  topan_name) as fullname", "ccode ='" + ccode + "'   and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and   (khata_no  like '%-%' or  khata_no= '0' or khata_no='' or  khata_no=  ' ' or khata_no='-' or khata_no  like '%TKN%' or khata_no  like '% ' or khata_no  like ' %' or khata_no  like '0%' or khata_no  like '% %' or khata_no  like '%	%')  and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where  ccode  ='" + ccode + "' and  khata_no ='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') ", "pins");
        //        if (ds_Blank.Tables[0].Rows.Count >= 1)
        //            rpt15_flag = 1;
        //        #endregion
        //        #region [---Report 16---]
        //        int rpt16_flag = 0;
        //        DataSet ds_blank712 = this.funReturnDataSet(DBName, SchemaName + ".form7", pincase1 + ", pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and   (  pin, pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  ) not  in  ( select    pin, pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8    from  " + SchemaName + ".form7_khata where     ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "')", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");
        //        if (ds_blank712.Tables[0].Rows.Count >= 1)
        //            rpt16_flag = 1;
        //        #endregion

        //        #region [---Report 17---]
        //        // dangling  khata report  not  applicable here ,coz we have considerd  only  khata  master in  this  report.
        //        int rpt17_flag = 0;
        //        #endregion


        //        #region [---Report 18---]
        //        int rpt18_flag = 0;
        //        DataSet ds_khata = new DataSet();
        //        DataSet ds_f7k = new DataSet();
        //        DataTable dt_f7k_distinct = new DataTable();
        //        DataTable dt_report18 = new DataTable();
        //        dt_report18.Columns.Add("khata_no");
        //        dt_report18.Columns.Add("pins");
        //        int _total_count = 0; int _count = 0;

        //        ds_khata = this.funReturnDataSet(DBName, SchemaName + ".holder_detail", "distinct khata_no::int", "ccode='" + ccode + "' and khata_no<>'' and khata_no in ( select  distinct  khata_no from  " + SchemaName + ".form7_khata  where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') ", "khata_no::int");
        //        ds_f7k = this.funReturnDataSet(DBName, SchemaName + ".form7_khata", "*,khata_no::int," + pincase1, "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and khata_no<>'' and marked<>'Y'", "khata_no::int,numeric_pin");

        //        dt_f7k_distinct = ds_f7k.Tables[0].DefaultView.ToTable(true, "khata_no", "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "pins");

        //        if (ds_khata.Tables[0].Rows.Count > 0)
        //        {
        //            foreach (DataRow dr1 in ds_khata.Tables[0].Rows)
        //            {
        //                foreach (DataRow r1 in dt_f7k_distinct.Select("khata_no='" + Convert.ToString(dr1["khata_no"]) + "'"))
        //                {
        //                    _total_count = Convert.ToInt32(ds_f7k.Tables[0].Compute("count(usrno)", "khata_no='" + Convert.ToString(dr1["khata_no"]) + "' and pins='" + Convert.ToString(r1["pins"]) + "'"));
        //                    _count = Convert.ToInt32(ds_f7k.Tables[0].Compute("count(usrno)", "(total_area_h>0 or potkharaba>0) and khata_no='" + Convert.ToString(dr1["khata_no"]) + "' and pins='" + Convert.ToString(r1["pins"]) + "'"));
        //                    if (_count > 1 && _total_count > _count)
        //                    {
        //                        DataRow drow = dt_report18.NewRow();
        //                        drow["khata_no"] = Convert.ToString(dr1["khata_no"]);
        //                        drow["pins"] = Convert.ToString(r1["pins"]);
        //                        dt_report18.Rows.Add(drow);
        //                        dt_report18.AcceptChanges();
        //                        _count = 0;
        //                        total_count = 0;
        //                    }
        //                }
        //            }
        //        }
        //        if (dt_report18.Rows.Count >= 1)
        //            rpt18_flag = 1;

        //        #endregion

        //        #region [---Report 19---]
        //        int rpt19_flag = 0;
        //        DataSet _only_anne_pai = this.funReturnDataSet(DBName, "select ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no," + pincase1 + ",sum(anne)as anne ,sum(pai) as pai,(sum(anne)+(sum(pai)/12)::int) as calculated_anne,(sum(pai)%12)::int as remaining_pai,total_area_h FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and   total_area_h=0 and potkharaba=0  and marked<>'Y' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not  in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where  ccode  ='" + ccode + "' and  khata_no ='500001')  group by ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,total_area_h having (sum(anne)+(sum(pai)/12)::int)>0 order by numeric_pin");
        //        if (_only_anne_pai.Tables[0].Rows.Count >= 1)
        //            rpt19_flag = 1;
        //        #endregion

        //        #region [---Report 20---]
        //        // बंद  सर्व्हे / गट क्रमांकाची यादी : not  considered as  discripancy  report , it is  just for  information purpose.
        //        int rpt20_flag = 0;
        //        DataSet dscloseror = this.funReturnDataSet(DBName, "select * FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  khata_no='500001'");
        //        if (dscloseror.Tables[0].Rows.Count >= 1)
        //            rpt20_flag = 1;
        //        #endregion

        //        #region [---Report 21---]
        //        int rpt21_flag = 0;
        //        string colvalue = "a.ccode,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END) ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END) ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase,'हे.आर.चौ.मी' as unit, b.na_area_h as area";
        //        string colvalue1 = "a.ccode,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END) ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END) ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase,'आर.चौ.मी' as unit, b.net_culti_area_h as area";
        //        DataSet ds1 = this.funReturnDataSet(DBName, SchemaName + ".form7 as  a ," + SchemaName + ".form7_area b", colvalue1, "a.ccode  ='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  a.ccode =b.ccode and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and a.khand_no='2' and  b.net_culti_area_h>0  and b.na_area_h=0 group by a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8 ,b.net_culti_area_h", " a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8");
        //        DataSet ds = this.funReturnDataSet(DBName, SchemaName + ".form7 as  a ," + SchemaName + ".form7_area b", colvalue, "a.ccode  ='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and   a.ccode =b.ccode   and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and a.khand_no<>'2'  and  b.na_area_h>0  group by a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8 ,b.na_area_h", " a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8");
        //        if (ds1.Tables[0].Rows.Count >= 1 || ds.Tables[0].Rows.Count >= 1)
        //            rpt21_flag = 1;
        //        #endregion

        //        #region [---Report 22---]
        //        int rpt22_flag = 0;
        //        DataSet ds_ZeroAreaKhataNumbers = this.funReturnDataSet(DBName, SchemaName + ".form7_khata  ", pincase1, "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no<>'500001' and  marked<>'Y' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)   not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata  where  ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no<>'500001') group  by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,ccode  having sum(total_area_h+potkharaba)=0", "khata_no::int");
        //        if (ds_ZeroAreaKhataNumbers.Tables[0].Rows.Count >= 1)
        //            rpt22_flag = 1;
        //        #endregion

        //        #region [---Report 23---]
        //        int rpt23_flag = 0;
        //        //DataSet ds_extraYears = new DataSet();
        //        //if (System.DateTime.Now.Month > 7)
        //        //    ds_extraYears = this.funReturnDataSet(DBName, SchemaName + ".form12_main   ", " distinct " + pincase1 + ",year_culti", "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  year_culti>" + System.DateTime.Now.Year + "", "year_culti");
        //        //else if (System.DateTime.Now.Month <= 7)
        //        //    ds_extraYears = this.funReturnDataSet(DBName, SchemaName + ".form12_main  ", " distinct " + pincase1 + ",year_culti", "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  year_culti>=" + System.DateTime.Now.Year + "", "year_culti");

        //        //if (ds_extraYears.Tables[0].Rows.Count >= 1)
        //        //    rpt23_flag = 1;
        //        #endregion

        //        #region [---Report 24---]
        //        int rpt24_flag = 0;
        //        DataSet ds_sameSurvey = this.funReturnDataSet(DBName, SchemaName + ".form7_area", "distinct  " + pincase + " as pincase  ,numeric_pin,count(*) as mcount", "ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)   not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata  where  ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no='500001')  group by pincase,numeric_pin having count(" + pincase + ")>1  ", "numeric_pin");
        //        DataTable objdt = new DataTable();
        //        objdt.Columns.Add("pincase");
        //        objdt.Columns.Add("numeric_pin");
        //        objdt.Columns.Add("pin");
        //        objdt.Columns.Add("pin1");
        //        objdt.Columns.Add("pin2");
        //        objdt.Columns.Add("pin3");
        //        objdt.Columns.Add("pin4");
        //        objdt.Columns.Add("pin5");
        //        objdt.Columns.Add("pin6");
        //        objdt.Columns.Add("pin7");
        //        objdt.Columns.Add("pin8");
        //        objdt.Columns.Add("total_area_h");

        //        if (ds != null || ds_sameSurvey.Tables[0].Rows.Count > 0)
        //        {
        //            foreach (DataRow drsamesurvey in ds_sameSurvey.Tables[0].Rows)
        //            {
        //                DataSet ds_sameSurvey1 = this.funReturnDataSet(DBName, SchemaName + ".form7_area", " " + pincase + " as pincase ,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,total_area_h  ", "ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and " + pincase + "='" + drsamesurvey["pincase"] + "'", "numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
        //                foreach (DataRow drow in ds_sameSurvey1.Tables[0].Rows)
        //                {
        //                    DataRow d = objdt.NewRow();
        //                    d["pincase"] = drow["pincase"];
        //                    d["numeric_pin"] = drow["numeric_pin"];
        //                    d["pin"] = drow["pin"];
        //                    d["pin1"] = drow["pin1"];
        //                    d["pin2"] = drow["pin2"];
        //                    d["pin3"] = drow["pin3"];
        //                    d["pin4"] = drow["pin4"];
        //                    d["pin5"] = drow["pin5"];
        //                    d["pin6"] = drow["pin6"];
        //                    d["pin7"] = drow["pin7"];
        //                    d["pin8"] = drow["pin8"];
        //                    d["total_area_h"] = drow["total_area_h"];
        //                    objdt.Rows.Add(d);

        //                }
        //                objdt.AcceptChanges();
        //                ds_sameSurvey1 = null;
        //            }

        //        }

        //        if (objdt.Rows.Count >= 1)
        //            rpt24_flag = 1;
        //        #endregion

        //        #region [---Report 25---]
        //        int rpt25_flag = 0;
        //        string form7count = "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,rtrim(((CASE WHEN k.pin<>'' THEN cast(k.pin as text)|| '/' WHEN k.pin='' THEN '' END)  ||(CASE WHEN k.pin1<>'' THEN cast(k.pin1 as text)|| '/' WHEN k.pin1='' THEN '' END)  ||(CASE WHEN k.pin2<>'' THEN cast(k.pin2 as text)|| '/' WHEN k.pin2='' THEN '' END)  ||(CASE WHEN k.pin3<>'' THEN cast(k.pin3 as text)|| '/' WHEN k.pin3='' THEN '' END)  ||(CASE WHEN k.pin4<>'' THEN cast(k.pin4 as text)|| '/' WHEN k.pin4='' THEN '' END)  ||(CASE WHEN k.pin5<>'' THEN cast(k.pin5 as text)|| '/' WHEN k.pin5='' THEN '' END)  ||(CASE WHEN k.pin6<>'' THEN cast(k.pin6 as text)|| '/' WHEN k.pin6='' THEN '' END)  ||(CASE WHEN k.pin7<>'' THEN cast(k.pin7 as text)|| '/' WHEN k.pin7='' THEN '' END)  ||(CASE WHEN k.pin8<>'' THEN cast(k.pin8 as text)|| '/' WHEN k.pin8='' THEN '' END)),'/')AS pincase";
        //        DataSet dsbhudharna = this.funReturnDataSet(DBName, SchemaName + ".form7 ", pincase1, "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and tenure_code=1 and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form1c where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and khata_no='500001')", "numeric_pin::int ");
        //        if (dsbhudharna.Tables[0].Rows.Count >= 1)
        //            rpt25_flag = 1;
        //        #endregion

        //        #region [---Report 26---]
        //        int rpt26_flag = 0;
        //        DataSet dsbhudharna1 = this.funReturnDataSet(DBName, SchemaName + ".form7 ", pincase1, "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and tenure_code=1 and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form1c where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "')", "numeric_pin::int ");
        //        if (dsbhudharna1.Tables[0].Rows.Count >= 1)
        //            rpt26_flag = 1;
        //        #endregion

        //        #region [---Report 27---]
        //        int rpt27_flag = 0;
        //        DataSet ds_Blank_names = this.funReturnDataSet(DBName, "select distinct  a.* , count(b.*) as total_blank_names from (select  count (*) as total_names, ccode, khata_no  ,  rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey  from    " + SchemaName + ".form7_khata  where  ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  (ccode, khata_no  ,  pin, pin1,pin2,pin3,pin4 , pin5, pin6,pin7,pin8  )  in (select distinct  ccode, khata_no  ,  pin, pin1,pin2,pin3,pin4 , pin5, pin6,pin7,pin8    from  " + SchemaName + ".form7_khata  where  ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and (fname || mname  ||lname||topan_name)='' )   group  by ccode, khata_no  , survey  ) as a, " + SchemaName + ".form7_khata  b where  a.ccode ='" + ccode + "' and a.ccode =b.ccode and  (b.fname || b.mname  ||b.lname||b.topan_name)='' group  by a.total_names, a.ccode, a.khata_no  ,  a.survey,  b.ccode, b.khata_no  ,  b.pin, b.pin1,b.pin2,b.pin3,b.pin4 , b.pin5, b.pin6,b.pin7,b.pin8  order by   a.survey, a.khata_no");
        //        if (ds_Blank_names.Tables[0].Rows.Count >= 1)
        //            rpt27_flag = 1;
        //        #endregion

        //        #region [---Report 28---]
        //        int rpt28_flag = 0;
        //        DataSet dsNameNameGroupWithDiffKhata = new DataSet();

        //        if (cont_img_check_set == 0)
        //        {
        //            dsNameNameGroupWithDiffKhata = this.funReturnDataSet(DBName, "select distinct  ccode ,survey,names,string_agg(distinct z.khata_nos, ', ') as khata_nos ,count(khata_nos) as khata_no_count from ((select distinct x.*, string_agg(distinct y.khata_no, ', ') as khata_nos from (select ccode,survey,names,count(names) from (select ccode, string_agg(distinct trim( replace (replace(replace(fname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(mname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(lname,' ','') ,' %','') , '% ',''))||' '||trim(replace (replace(replace(topan_name,' ','') ,' %','') , '% ','') ), ', ') as names ,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey  from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  mut_no<100000  and marked<>'Y'  and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  mut_no<100000   and khata_no='500001') group by ccode,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') ) as a group by ccode,survey,names having count(names)>1) as x ,(select  khata_no,string_agg(distinct trim( fname)||' '||trim( mname)||' '||trim( lname)||' '||trim( topan_name), ', ') as names1,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey1 from  " + SchemaName + ".form7_khata   where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  mut_no<100000  and    khata_no<>'500001'  group by  khata_no,survey1 ) as y where x.names=y.names1 group by y.khata_no,ccode,survey,names,count)  order by survey )as z group by ccode ,survey,names  order by survey");
        //        }
        //        else
        //        {
        //            dsNameNameGroupWithDiffKhata = this.funReturnDataSet(DBName, "select distinct  ccode ,survey,names,string_agg(distinct z.khata_nos, ', ') as khata_nos ,count(khata_nos) as khata_no_count from ((select distinct x.*, string_agg(distinct y.khata_no, ', ') as khata_nos from (select ccode,survey,names,count(names) from (select ccode, string_agg(distinct trim( replace (replace(replace(fname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(mname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(lname,' ','') ,' %','') , '% ',''))||' '||trim(replace (replace(replace(topan_name,' ','') ,' %','') , '% ','') ), ', ') as names ,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey  from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and marked<>'Y'   and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and khata_no='500001') group by ccode,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') ) as a group by ccode,survey,names having count(names)>1) as x ,(select  khata_no,string_agg(distinct trim( fname)||' '||trim( mname)||' '||trim( lname)||' '||trim( topan_name), ', ') as names1,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey1 from  " + SchemaName + ".form7_khata   where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and    khata_no<>'500001'  group by  khata_no,survey1 ) as y where x.names=y.names1 group by y.khata_no,ccode,survey,names,count)  order by survey )as z group by ccode ,survey,names  order by survey");
        //        }
        //        if (dsNameNameGroupWithDiffKhata.Tables[0].Rows.Count >= 1)
        //            rpt28_flag = 1;
        //        #endregion

        //        #region [----Report 29----]
        //        int rpt29_flag = 0;
        //        //DataSet ds_blankorights = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)   ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)   ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase ,b.other_rights_name ,c.other_rights_sub_name , tenant_name  from " + SchemaName + ".form7_orights a,  " + SchemaName + ".m_other_rights b,  " + SchemaName + ".m_other_rights_sub c  where ccode ='" + ccode + "'  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  a.other_rights_code=b.other_rights_code and  a.other_rights_code=c.other_rights_code and  a.other_rights_sub_code =c.other_rights_sub_code and  replace(trim(a.tenant_name), ' ','')='' and  a.other_rights_code<>0 and  a.other_rights_sub_code<>0 and ( a.ccode , a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8)  not  in ( select distinct  ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')  order by pincase");
        //        //if (ds_blankorights.Tables[0].Rows.Count >= 1)
        //        //{
        //        //    rpt29_flag = 1;
        //        //}
        //        #endregion

        //        #region [----Report 30----]
        //        int rpt30_flag = 0;
        //        DataSet ds_naaswellasnonna = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)   ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)   ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)    ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pincase ,net_culti_area_h,potkharaba_a_h,potkharaba_b_h,na_area_h from  " + SchemaName + ".form7_area where ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  (net_culti_area_h+potkharaba_a_h+potkharaba_b_h) >0 and  na_area_h>0 and   (ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not  in ( select distinct ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') order by pincase");

        //        if (ds_naaswellasnonna.Tables[0].Rows.Count >= 1)
        //        {
        //            rpt30_flag = 1;
        //        }
        //        #endregion

        //        #region [----Report 31----]
        //        int rpt31_flag = 0;
        //        DataSet ds_excessarea = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN  t.pin<>'' THEN cast( t.pin as text)|| '/' WHEN  t.pin='' THEN '' END)  ||(CASE WHEN  t.pin1<>'' THEN cast( t.pin1 as text)|| '/' WHEN  t.pin1='' THEN '' END)  ||(CASE WHEN  t.pin2<>'' THEN cast( t.pin2 as text)|| '/' WHEN  t.pin2='' THEN '' END)  ||(CASE WHEN  t.pin3<>'' THEN cast( t.pin3 as text)|| '/' WHEN  t.pin3='' THEN '' END)   ||(CASE WHEN  t.pin4<>'' THEN cast( t.pin4 as text)|| '/' WHEN  t.pin4='' THEN '' END)  ||(CASE WHEN  t.pin5<>'' THEN cast( t.pin5 as text)|| '/' WHEN  t.pin5='' THEN '' END)   ||(CASE WHEN  t.pin6<>'' THEN cast( t.pin6 as text)|| '/' WHEN  t.pin6='' THEN '' END)  ||(CASE WHEN  t.pin7<>'' THEN cast( t.pin7 as text)|| '/' WHEN  t.pin7='' THEN '' END)    ||(CASE WHEN  t.pin8<>'' THEN cast( t.pin8 as text)|| '/' WHEN  t.pin8='' THEN '' END)),'/')AS pincase, t.area , t.ror_type from ((SELECT sum(f7k.total_area_h+f7k.potkharaba)||'  हे.आर.चौ.मी ' as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8, 'शेती सातबारा' as ror_type  FROM " + SchemaName + ".form7 as f7 join " + SchemaName + ".form7_khata as f7k on f7.ccode=f7k.ccode    and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8      where f7.ccode='" + ccode + "'  and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and  f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "'  and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 having sum(f7k.total_area_h+f7k.potkharaba)>20 ) union( SELECT sum(f7k.total_area_h+f7k.potkharaba)||'  आर.चौ.मी '  as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,'बिनशेती सातबारा' as ror_type  FROM " + SchemaName + ".form7 as f7 join " + SchemaName + ".form7_khata as f7k on f7.ccode=f7k.ccode    and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8      where f7.ccode='" + ccode + "'  and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and  f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "'  and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 having sum(f7k.total_area_h+f7k.potkharaba)>99 )) as t  where (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from    " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001' ) and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from    " + SchemaName + ".tbl_allowbigsurvey where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and     approval_flag=true) order by pincase");
        //        if (ds_excessarea.Tables[0].Rows.Count >= 1)
        //        {
        //            rpt31_flag = 1;
        //        }
        //        #endregion

        //        #region [---Report 32---]
        //        int rpt32_flag = 0;
        //        //DataSet ds_rpt1 = this.funReturnDataSet(DBName, "select  * from (select distinct * from  (select ( case   when pk_type=0 then (case when( form7_area<> form7_khata_area and  form7_area+potkharaba_a_h<>form7_khata_area) then 'D' else'' end )  else  ( case when( form7_area+potkharaba_a_h<> form7_khata_area  + form7_khata_potkharaba) then 'D' else'' end)  end) as report1_status  ,* from  (select form7_area,potkharaba_a_h,r.pins,form7_khata_area,form7_khata_potkharaba , (case when h.form7_khata_potkharaba=0.0000 then  0 else 1 end)pk_type  from (select  distinct  (a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as pins from  " + SchemaName + ".form7_area a," + SchemaName + ".form7 b where  a.ccode='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "'  and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 ) r , (select distinct sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as pins from   " + SchemaName + ".form7_khata a where a.ccode='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and a.marked<>'Y' and  a.mut_no<(select (case when imaginary_mut_no_check=true then 100000 else 5000000 end) as imaginary_mut_no from " + SchemaName + ".m_village_census_check where  ccode ='" + ccode + "' ) group by pins) as h where  r.pins=h.pins)a) as a where  a.report1_status='D' and a.pins not in ( select distinct  rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END) ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END) ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)   ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') ) a  where  abs( (form7_area+potkharaba_a_h)-(form7_khata_area  + form7_khata_potkharaba))>0.01");
        //        //if (ds_rpt1 != null && ds_rpt1.Tables[0].Rows.Count > 0)
        //        //{
        //        //    rpt32_flag = 1;
        //        //}
        //        #endregion

        //        #region [----Report 33----]
        //        int rpt33_flag = 0;
        //       // DataSet ds_khataseparation = this.funReturnDataSet(DBName, "select b.* ,string_agg( rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  || (CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  || (CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  || (CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  || (CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  || (CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  || (CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  || (CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  || (CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/'),' , ') as pins   from (select ccode,khata_no::int,count(ccode||khata_no) from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no having count(ccode||khata_no)=1 union select ccode,khata_no::int,count(*) from (select distinct ccode,khata_no,_name from (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(fname||mname||lname||topan_name,',' order by fname,mname,lname,topan_name)as _name  from  " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ) as tmp ) as tmp1 group by ccode,khata_no having count(*)>1) b ,  " + SchemaName + ".form7_khata a where a.ccode='" + ccode + "'  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and b.ccode=a.ccode and b.khata_no=a.khata_no::int group by b.ccode,b.khata_no,b.count");
        //        DataSet ds_khataseparation = this.funReturnDataSet(DBName,"  select * from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'   and khata_no in (select khata_no::text from (select ccode,khata_no::int,count(*) from (select distinct ccode,khata_no,_name from    (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(fname||mname||lname||topan_name,',' order by fname,mname,lname,topan_name) as _name    from  " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and marked<>'Y' and (khata_no,true) in    (select khata_no,count(khata_no)>1 from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and khata_type in ('2','3') group by khata_no)     group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5, pin6,pin7,pin8 ) as tmp ) as tmp1 group by ccode,khata_no having count(*)>1 order by khata_no::int) abc    union    select khata_no::text from ( select distinct * from (select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no::int,count(*) from " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and khata_type in ('2','3') group by khata_no)  group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no having count(*)=1 order by khata_no::int) as t2 order by khata_no) xyz)");
                                       
        //        if (ds_khataseparation.Tables[0].Rows.Count >= 1)
        //        {
        //            rpt33_flag = 1;
        //        }
        //        #endregion

        //        #region [----Report 35----]
        //        int rpt35_flag = 0;
        //        DataSet ds_dashinorights = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)   ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)   ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase ,b.other_rights_name ,c.other_rights_sub_name , tenant_name  from " + SchemaName + ".form7_orights a,  " + SchemaName + ".m_other_rights b,  " + SchemaName + ".m_other_rights_sub c  where ccode ='" + ccode + "'  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  a.other_rights_code=b.other_rights_code and  a.other_rights_code=c.other_rights_code and  a.other_rights_sub_code =c.other_rights_sub_code and a.tenant_name  like '%--%' and  a.other_rights_code<>0 and  a.other_rights_sub_code<>0 and ( a.ccode , a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8)  not  in ( select  ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')  order by pincase");
        //        if (ds_dashinorights.Tables[0].Rows.Count >= 1)
        //        {
        //            rpt35_flag = 1;
        //        }
        //        #endregion

        //        #region [--Report 37---]
        //        int rpt37_flag = 0;
        //        DataSet dsSpaceNameDup = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey, pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no, trim( replace (replace(replace(fname,'	','') ,' %','') , '% ','') )as tfname,trim(replace (replace(replace(mname,'	','') ,' %','') , '% ','') )as tmname,trim(replace (replace(replace(lname,'	','') ,' %','') , '% ','')) as tlname,trim(replace (replace(replace(topan_name,'	','') ,' %','') , '% ','') )as ttopan_name  from  " + SchemaName + ".form7_khata   where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' group by survey, pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no, trim( replace (replace(replace(fname,'	','') ,' %','') , '% ','') ) ,trim(replace (replace(replace(mname,'	','') ,' %','') , '% ','') ) ,trim(replace (replace(replace(lname,'	','') ,' %','') , '% ',''))  ,trim(replace (replace(replace(topan_name,'	','') ,' %','') , '% ','') )   having count(*)>1");
        //        if (dsSpaceNameDup.Tables[0].Rows.Count >= 1)
        //        {
        //            rpt37_flag = 1;
        //        }
        //        #endregion

        //        #region [---Report 41---]
        //        int rpt41_flag = 0;
        //        DataSet ds_extrarpt5 = this.funReturnDataSet(DBName, "select distinct ccode,khata_no::int,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,name from (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg( distinct fname||' '||mname||' '||lname||' '||topan_name,',' order by fname||' '||mname||' '||lname||' '||topan_name) as name from  " + SchemaName + ".form7_khata where ccode='" + ccode + "' group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) as tbl where  (ccode,khata_no,name) not in (select ccode,khata_no,string_agg( distinct fname||' '||mname||' '||lname||' '||topan_name ,','order by fname||' '||mname||' '||lname||' '||topan_name)  from " + SchemaName + ".holder_detail where ccode='" + ccode + "' group by ccode,khata_no) and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  ");
        //        if (ds_extrarpt5.Tables.Count > 0)
        //        {
        //            if (ds_extrarpt5.Tables[0].Rows.Count > 0)
        //            {
        //                rpt41_flag = 1;
        //            }
        //        }


        //        #endregion
        //        #region [---Report 42---]
        //        int rpt42_flag = 0;
        //        // DataSet ds_singlequote = this.funReturnDataSet(DBName, "select  sum(a.count+b.count+c.count+d.count) from (select count(*)  from     " + SchemaName + ".form7_khata where   ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%' ) a,(select count(*)  from     " + SchemaName + ".form7_orights where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  tenant_name like  E'%\\'%'   )b,(select count(*)  from     " + SchemaName + ".form7  where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and local_name like  E'%\\'%'  or boundry_id like  E'%\\'%'    or khand_no like  E'%\\'%'  )c,(select count(*) from     " + SchemaName + ".holder_detail where ccode='" + ccode + "'   and  fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%' and khata_no in(select  khata_no from     " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'))d");
        //        if (Convert.ToBoolean(this.funReturnsingleValue(DBName, "select  ( case when sum(a.count+b.count+c.count+d.count) >0 then true else false end) as is_signle_quote_exists  from (select count(*)  from     " + SchemaName + ".form7_khata where   ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') ) a,(select count(*)  from     " + SchemaName + ".form7_orights where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  tenant_name like  E'%\\'%'   )b,(select count(*)  from     " + SchemaName + ".form7  where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and ( local_name like  E'%\\'%'  or boundry_id like  E'%\\'%'    or khand_no like  E'%\\'%' ) )c,(select count(*) from     " + SchemaName + ".holder_detail where ccode='" + ccode + "'   and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') and khata_no in(select  khata_no from     " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'))d;")))
        //            rpt42_flag = 1;
        //        #endregion

        //        #region [---Report 43---]
        //        int rpt43_flag = 0;
        //        if (false == Convert.ToBoolean(this.funReturnsingleValue(DBName, "select (case when count(*)=3 then true else false end  ) from (select distinct ccode,   pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ,'f7' from   " + SchemaName + ".form7 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' union select distinct ccode,   pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ,'f7a' from   " + SchemaName + ".form7_Area  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' union select distinct ccode,   pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ,'f7k' from   " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "')a")))
        //        {
        //            rpt43_flag = 1;
        //        }
        //        #endregion
        //        #region [---Report 3A---]
        //        int rpt3a_flag = 0;
        //        int count_form1 = this.funReturnSingleValueInt(DBName, SchemaName + ".form1", "count(*)", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "'", "");

        //        if (count_form1 > 0)
        //        {
        //            string str = (this.funReturnsingleValue(DBName, "select (select sum(total_area_h*100)*2 from " + SchemaName + ".form1 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "') <= (select sum(case when khand_no='2' then b.total_area_h else b.total_area_h*100 end) from " + SchemaName + ".form7_area as b  join " + SchemaName + ".form7 as c on b.ccode=c.ccode and b.pin=c.pin and b.pin1=c.pin1 and b.pin2=c.pin2 and b.pin3=c.pin3 and b.pin4=c.pin4 and b.pin5=c.pin5 and b.pin6=c.pin6 and b.pin7=c.pin7 and b.pin8=c.pin8  where b.ccode='" + ccode + "' and b.pin='" + Convert.ToString(dr["pin"]) + "' and b.pin1='" + Convert.ToString(dr["pin1"]) + "' and b.pin2='" + Convert.ToString(dr["pin2"]) + "' and b.pin3='" + Convert.ToString(dr["pin3"]) + "' and b.pin4='" + Convert.ToString(dr["pin4"]) + "' and b.pin5='" + Convert.ToString(dr["pin5"]) + "' and  b.pin6='" + Convert.ToString(dr["pin6"]) + "' and b.pin7='" + Convert.ToString(dr["pin7"]) + "'  and b.pin8='" + Convert.ToString(dr["pin8"]) + "')"));
        //            if (string.Empty == str)
        //            {
        //                rpt3a_flag = 1;
        //            }
        //            else
        //            {
        //                if (true == Convert.ToBoolean(str))
        //                {
        //                    rpt3a_flag = 1;
        //                }
        //                else
        //                    rpt3a_flag = 0;
        //            }
        //        }
        //        else
        //            rpt3a_flag = 0;
        //        #endregion

        //        //

        //        if (rpt1_flag == 1)
        //            blockfor += "अहवाल क्र. - १ ,";
        //        if (rpt3_flag == 1)
        //            blockfor += " अहवाल क्र. - ३ ,";
        //        if (rpt4_flag == 1)
        //            blockfor += " अहवाल क्र. - ४ ,";
        //        if (rpt5_flag == 1)
        //            blockfor += " अहवाल क्र - ५ ,";
        //        if (rpt7_flag == 1)
        //            blockfor += " अहवाल क्र. - ७ ,";
        //        if (rpt8_flag == 1)
        //            blockfor += " अहवाल क्र. - ८ ,";
        //        if (rpt11_flag == 1)
        //            blockfor += " अहवाल क्र. - ११ ,";
        //        if (rpt12_flag == 1)
        //            blockfor += " अहवाल क्र. - १२ ,";
        //        if (rpt13_flag == 1)
        //            blockfor += " अहवाल क्र. - १३ ,";

        //        //
        //        if (rpt15_flag == 1)
        //            blockfor += " अहवाल क्र. - १५ ,";
        //        if (rpt18_flag == 1)
        //            blockfor += " अहवाल क्र. - १८ ,";
        //        if (rpt19_flag == 1)
        //            blockfor += " अहवाल क्र. - १९ ,";
        //        // rpt20_flag = 1;
        //        if (rpt20_flag == 1)
        //            blockfor += " अहवाल क्र. - २० ,";
        //        if (rpt21_flag == 1)
        //            blockfor += " अहवाल क्र. - २१ ,";
        //        if (rpt22_flag == 1)
        //            blockfor += " अहवाल क्र. - २२ ,";
        //        if (rpt24_flag == 1)
        //            blockfor += " अहवाल क्र. - २४ ,";
        //        if (rpt25_flag == 1)
        //            blockfor += " अहवाल क्र. - २५ ,";
        //        if (rpt26_flag == 1)
        //            blockfor += " अहवाल क्र. - २६ ,";
        //        if (rpt27_flag == 1)
        //            blockfor += " अहवाल क्र. - २७ ,";

        //        if (rpt29_flag == 1)
        //            blockfor += " अहवाल क्र. - २९ ,";
        //        if (rpt30_flag == 1)
        //            blockfor += " अहवाल क्र. - ३० ,";
        //        if (rpt31_flag == 1)
        //            blockfor += " अहवाल क्र. - ३१ ,";
        //        if (rpt33_flag == 1)
        //            blockfor += " अहवाल क्र. - ३३ ,";
        //        if (rpt35_flag == 1)
        //            blockfor += " अहवाल क्र. - ३५ ,";

        //        if (rpt37_flag == 1)
        //            blockfor += " अहवाल क्र. - ३७ ,";
        //        if (rpt41_flag == 1)
        //            blockfor += " अहवाल क्र. - ४१ ,";
        //        if (rpt42_flag == 1)
        //            blockfor += " अहवाल क्र. - ४२,";
        //        if (rpt43_flag == 1)
        //            blockfor += " अहवाल क्र. - ४३,";
        //        if (rpt3a_flag == 1)
        //            blockfor += " अहवाल क्र. - ३अ,";

        //        //if (rptExtra8 == 1)
        //        //    blockfor += " अतिरिक्त अहवाल क्र. - ८ ,";
        //        //if (rptExtra12 == 1)
        //        //    blockfor += " अतिरिक्त अहवाल क्र. - १२ ,";
        //    }

        //    if (blockfor != "")
        //    {
        //        // return "सदर सर्व्हे क्रमांक  <b> ODC - " + blockfor.Remove(blockfor.Length - 1).ToString() + " </b> मध्ये प्रतिबंधित (Block) आहे. तथापि सदर  सर्व्हे / गट क्रमांक  डिजिटल स्वाक्षरीयुक्त पीडीएफ (DSP) साठी कन्फर्म करता येणार नाही याची नोंद घ्यावी.....!!!!!";
        //        return "सदर सर्व्हे क्रमांक    ODC - " + blockfor.Remove(blockfor.Length - 1).ToString() + "   मध्ये प्रतिबंधित (Block) आहे. तथापि सदर  सर्व्हे / गट क्रमांक  डिजिटल स्वाक्षरीयुक्त पीडीएफ (DSP) साठी कन्फर्म करता येणार नाही याची नोंद घ्यावी.....!!!!!";
        //    }
        //    else
        //    {
        //        return string.Empty;
        //    }
        //}

        public string funCheckSurvey_DSP(string DBName, string SchemaName, DataTable dt_pins, string ccode)
        {
            int rpt3_flag = 0;
            string pin_value = "";
            int imaginary_mut_no = 100000;
            int rpt7_flag = 0;
            string blockfor = "";
            string pincase1 = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase1 += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as pins";

            string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')  ";

            string pincase2 = "rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||";
            pincase2 += "(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||";
            pincase2 += "(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||";
            pincase2 += "(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||";
            pincase2 += "(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||";
            pincase2 += "(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||";
            pincase2 += "(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||";
            pincase2 += "(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||";
            pincase2 += "(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as pins";
            //------------------------------
            //Changed by Sonali--15-02-2021
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + DBName + "R"].ConnectionString.ToString();
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand1;
                    using (dbCommand1 = connection.CreateCommand())
                    {
                        dbCommand1.Transaction = dbTransaction;
                        dbCommand1.CommandType = CommandType.Text;
                       

                            DataTable dt_chk_survey = new DataTable();
                            //string TableName, string ColValue, string Condition, string Orderby, ref DbCommand dbCommand
                            //Changed by Sonali--15-02-2021
                            int cont_img_check_set = this.funReturnSingleValueInt(SchemaName + ".m_village_census_check", "count(*)", "ccode='" + ccode + "'  and imaginary_mut_no_check = false", "", ref dbCommand1);
                            if (cont_img_check_set == 0)
                            {
                                imaginary_mut_no = 100000;
                            }
                            else
                            {
                                imaginary_mut_no = 5000000;
                            }
                            foreach (DataRow dr in dt_pins.Rows)
                            {
                                if (pin_value != "")
                                {
                                    pin_value = pin_value + " or " + "pin||' '||pin1||' '||pin2||' '||pin3||' '||pin4||' '||pin5||' '||pin6||' '||pin7||' '||pin8='" + Convert.ToString(dr["pin"]) + " " + Convert.ToString(dr["pin1"]) + " " + Convert.ToString(dr["pin2"]) + " " + Convert.ToString(dr["pin3"]) + " " + Convert.ToString(dr["pin4"]) + " " + Convert.ToString(dr["pin5"]) + " " + Convert.ToString(dr["pin6"]) + " " + Convert.ToString(dr["pin7"]) + " " + Convert.ToString(dr["pin8"]) + "'";
                                }
                                else
                                    pin_value = "(pin||' '||pin1||' '||pin2||' '||pin3||' '||pin4||' '||pin5||' '||pin6||' '||pin7||' '||pin8='" + Convert.ToString(dr["pin"]) + " " + Convert.ToString(dr["pin1"]) + " " + Convert.ToString(dr["pin2"]) + " " + Convert.ToString(dr["pin3"]) + " " + Convert.ToString(dr["pin4"]) + " " + Convert.ToString(dr["pin5"]) + " " + Convert.ToString(dr["pin6"]) + " " + Convert.ToString(dr["pin7"]) + " " + Convert.ToString(dr["pin8"]) + "'";

                                int dup100_flag_f7 = 0, total_count = 0, dupPK_flag = 0, count_f8A = 0, count_HD = 0, data_int = 0;

                                #region [---Report 1---]

                                int rpt1_flag = 0;
                                //NO Check

                                //DataSet f7_area = this.funReturnDataSet(DBName, SchemaName + ".form7_area a," + SchemaName + ".form7 b", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h", "a.ccode='" + ccode + "'  and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "'  and    (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
                                //DataSet f7_khata = this.funReturnDataSet(DBName, SchemaName + ".form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + ccode + "' and a.marked<>'Y'  and  a.mut_no<" + imaginary_mut_no + "  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and    (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
                                //Changed by Sonali--15-02-2021
                                DataSet f7_khata = this.funReturnDataSet(DBName, SchemaName + ".form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + ccode + "' and a.marked<>'Y'  and  a.mut_no<" + imaginary_mut_no + "  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and    (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", ref dbCommand1);
                                DataSet f7_area = this.funReturnDataSet(DBName, SchemaName + ".form7_area a," + SchemaName + ".form7 b", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h", "a.ccode='" + ccode + "'  and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "'  and    (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", ref dbCommand1);


                                if (f7_area.Tables[0].Rows.Count > 0 && f7_khata.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < f7_area.Tables[0].Rows.Count; i++)
                                    {
                                        #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
                                        if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
                                        {
                                            ///if ((Convert.ToString(f7_area.Tables[0].Rows[i]["form7_area"]) != Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_area"])) && ((Convert.ToString(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToString(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) != (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]))))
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
                                    }
                                }
                                else
                                {
                                    rpt1_flag = 1;
                                }
                                        #endregion

                                #endregion

                                #region [---Report 2---]

                                int rpt2_flag = 0;
                                //DataSet f7area_f7khata_mismatch = this.funReturnDataSet(DBName, "select a.numeric_pin,a.khata_no,sum(a.total_area_h) as form7_khata_area,b.area_8a as form8a_area,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8 from  " + SchemaName + ".form7_khata a," + SchemaName + ".form8a b where a.ccode='" + ccode + "' and a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.khata_no=b.khata_no and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and a.khata_no<>'500001' group by a.numeric_pin,b.area_8a,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.khata_no having b.area_8a<>sum(a.total_area_h) order by a.numeric_pin");
                                // DataSet f7area_f7khata_mismatch = this.funReturnDataSet(DBName, "select a.numeric_pin,a.khata_no,sum(a.total_area_h) as form7_khata_area,b.area_8a as form8a_area,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8 from  " + SchemaName + ".form7_khata a," + SchemaName + ".form8a b where a.ccode='" + ccode + "' and a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.khata_no=b.khata_no and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and a.khata_no<>'500001' group by a.numeric_pin,b.area_8a,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.khata_no having b.area_8a<>sum(a.total_area_h) order by a.numeric_pin");
                                //Changed by Sonali--15-02-2021
                                DataSet f7area_f7khata_mismatch = this.funReturnDataSet(DBName, SchemaName + ".form7_khata a," + SchemaName + ".form8a b", "a.numeric_pin,a.khata_no,sum(a.total_area_h) as form7_khata_area,b.area_8a as form8a_area,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", "a.ccode='" + ccode + "' and a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.khata_no=b.khata_no and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and a.khata_no<>'500001' group by a.numeric_pin,b.area_8a,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.khata_no having b.area_8a<>sum(a.total_area_h)", "a.numeric_pin", ref dbCommand1);
                                if (f7area_f7khata_mismatch.Tables[0].Rows.Count >= 1)
                                    rpt2_flag = 1;

                                #endregion



                                #region [---Report 4---]

                                int rpt4_flag = 0;

                                //DataSet f7_area_mismatch = this.funReturnDataSet(DBName, "select numeric_pin,jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h) as sum,total_area_h,na_area_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_area  where total_area_h<>na_area_h and ccode='" + ccode + "' and total_area_h>0 and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') group by  jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,total_area_h,na_area_h,numeric_pin having sum(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h)<>total_area_h and na_area_h<>0 order by numeric_pin");

                                //Changed by Sonali--15-02-2021
                                DataSet f7_area_mismatch = this.funReturnDataSet(DBName, SchemaName + ".form7_area ", "numeric_pin,jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h) as sum,total_area_h,na_area_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "total_area_h<>na_area_h and ccode='" + ccode + "' and total_area_h>0 and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001' ) group by  jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,total_area_h,na_area_h,numeric_pin having sum(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h)<>total_area_h", "numeric_pin", ref dbCommand1);

                                if (f7_area_mismatch.Tables[0].Rows.Count >= 1)
                                    rpt4_flag = 1;
                                #endregion

                                #region [---Report 5---]

                                int rpt5_flag = 0;
                                //DataSet holder_detail = this.funReturnDataSet(DBName, "SELECT distinct ccode,khata_no,fname||' '||mname||' '||lname||' '||topan_name as full_name,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "' AND KHATA_NO<>'500001' and mut_no<=" + imaginary_mut_no + " AND (khata_no,fname,mname,lname,topan_name) Not IN (select khata_no,fname,mname,lname,topan_name   from " + SchemaName + ".holder_detail where ccode='" + ccode + "' ) and old_mut_no<=" + imaginary_mut_no + " and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' order by numeric_pin");
                                //Changed by Sonali--15-02-2021
                                DataSet holder_detail = this.funReturnDataSet(DBName, SchemaName + ".form7_khata", "distinct ccode,khata_no,fname||' '||mname||' '||lname||' '||topan_name as full_name,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", " ccode='" + ccode + "' AND KHATA_NO<>'500001' and mut_no<=" + imaginary_mut_no + " AND (khata_no,fname,mname,lname,topan_name) Not IN (select khata_no,fname,mname,lname,topan_name   from " + SchemaName + ".holder_detail where ccode='" + ccode + "' ) and old_mut_no<=" + imaginary_mut_no + " and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'", "numeric_pin", ref dbCommand1);
                                if (holder_detail.Tables[0].Rows.Count >= 1)
                                    rpt5_flag = 1;

                                #endregion

                                #region [---Report 6---]

                                int rpt6_flag = 0;
                                //DataSet rpt6 = this.funReturnDataSet(DBName, "select distinct(numeric_pin) as pins,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,fname,mname,lname,topan_name from " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and fname=(fname||''||mname||''||lname||''||topan_name) and mname='' and lname='' and topan_name='' and fname<>'सरकार' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे'  and (fname,mname,lname,topan_name) in(select fname,mname,lname,topan_name from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and fname=(fname||''||mname||''||lname||''||topan_name) and mname='' and lname='' and topan_name='' and fname<>'सरकार' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे'  and marked<>'Y' group by  fname,mname,lname,topan_name) and marked<>'Y' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,numeric_pin,fname,mname,lname,topan_name order by numeric_pin");
                                //if (rpt6.Tables[0].Rows.Count >= 1)
                                //    rpt6_flag = 1;

                                #endregion

                                #region [---Report 7---]
                                int rptKhataType_flag = 0;

                                //  DataSet rpt7_khata_nos = this.funReturnDataSet(DBName, "select distinct(khata_no)  from " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'");
                                //Changed by Sonali--15-02-2021
                                DataSet rpt7_khata_nos = this.funReturnDataSet(DBName, SchemaName + ".form7_khata", "distinct(khata_no)", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'", "", ref dbCommand1);
                                foreach (DataRow drow in rpt7_khata_nos.Tables[0].Rows)
                                {

                                    //DataSet rptKhataType = this.funReturnDataSet(DBName, "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) as cnt from " + SchemaName + ".holder_detail a," + SchemaName + ".m_khata_type b " +
                                    //        " where ccode='" + ccode + "' and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='2' or a.khata_type='3' or a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
                                    //        " group by a.khata_no,a.khata_type,b.khata_description  having count(a.khata_no::int)=1 order by (a.khata_no::int)) union " +

                                    //        "( select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + SchemaName + ".holder_detail a," + SchemaName + ".m_khata_type b " +
                                    //        " where ccode='" + ccode + "'  and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='1') and a.marked<>'Y'  and a.old_mut_no<" + imaginary_mut_no + " " +
                                    //        " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +

                                    //        "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + SchemaName + ".holder_detail a," + SchemaName + ".m_khata_type b where ccode='" + ccode + "'  and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
                                    //        " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +
                                    //        " ( select distinct a.khata_no::int,a.khata_type,'' as khata_description,count(a.*) from " + SchemaName + ".holder_detail as a join " + SchemaName + ".holder_detail as b " +
                                    //        " on a.ccode=b.ccode and a.khata_no=b.khata_no and a.khata_type<>b.khata_type and a.marked=b.marked " +
                                    //        " where a.ccode='" + ccode + "'  and a.khata_no='" + drow["khata_no"] + "' and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " group by a.khata_no,a.khata_type,khata_description having count(*)>1 order by khata_no)");

                                    DataSet rptKhataType = this.funReturnDataSet(DBName, "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) as cnt from " + SchemaName + ".holder_detail a," + SchemaName + ".m_khata_type b " +
                                            " where ccode='" + ccode + "' and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='2' or a.khata_type='3' or a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
                                            " group by a.khata_no,a.khata_type,b.khata_description  having count(a.khata_no::int)=1 order by (a.khata_no::int)) union " +

                                            "( select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + SchemaName + ".holder_detail a," + SchemaName + ".m_khata_type b " +
                                            " where ccode='" + ccode + "'  and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='1') and a.marked<>'Y'  and a.old_mut_no<" + imaginary_mut_no + " " +
                                            " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +

                                            "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + SchemaName + ".holder_detail a," + SchemaName + ".m_khata_type b where ccode='" + ccode + "'  and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
                                            " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +
                                            " ( select distinct a.khata_no::int,a.khata_type,'' as khata_description,count(a.*) from " + SchemaName + ".holder_detail as a join " + SchemaName + ".holder_detail as b " +
                                            " on a.ccode=b.ccode and a.khata_no=b.khata_no and a.khata_type<>b.khata_type and a.marked=b.marked " +
                                            " where a.ccode='" + ccode + "'  and a.khata_no='" + drow["khata_no"] + "' and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " group by a.khata_no,a.khata_type,khata_description having count(*)>1 order by khata_no)", ref dbCommand1);


                                    if (rptKhataType.Tables[0].Rows.Count >= 1)
                                        rpt7_flag = 1;

                                }
                                #endregion
                                #region [---Report 8---]

                                int rpt8_flag = 0;
                                //DataSet f7k_mut_blank = this.funReturnDataSet(DBName, "select khata_no,pin,pin,pin2,pin3,pin4,pin5,pin6,pin7,pin8,fname||' '||mname||' '||lname||' '||topan_name as full_name from " + SchemaName + ".form7_khata where mut_no='0' and ccode='" + ccode + "' and marked<>'Y'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') order by (khata_no::int)");
                                DataSet f7k_mut_blank = this.funReturnDataSet(DBName, "select khata_no,pin,pin,pin2,pin3,pin4,pin5,pin6,pin7,pin8,fname||' '||mname||' '||lname||' '||topan_name as full_name from " + SchemaName + ".form7_khata where mut_no='0' and ccode='" + ccode + "' and marked<>'Y'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') order by (khata_no::int)", ref dbCommand1);
                                if (f7k_mut_blank.Tables[0].Rows.Count >= 1)
                                    rpt8_flag = 1;

                                #endregion

                                #region [---Report 9---]

                                int rpt9_flag = 0;
                                //DataSet wrong_pin = this.funReturnDataSet(DBName, "select  numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8," + pincase1 + " from " + SchemaName + ".form7 where  ccode='" + ccode + "' and (pin like '%\\+%' or pin1 like '%\\+%' or pin2 like '%\\+%' or pin3 like '%\\+%' or pin4 like '%\\+%'  or pin5 like '%\\+%' or pin6 like '%\\+%' or pin7 like '%\\+%'  or pin8 like '%\\+%'  or pin like '%\\-%' or pin1 like '%\\-%' or pin2 like '%\\-%' or pin3 like '%\\-%'  or pin4 like '%\\-%'  or pin5 like '%\\-%' or pin6 like '%\\-%' or pin7 like '%\\-%'  or pin8 like '%\\-%' or pin like '%\\*%' or pin1 like '%\\*%' or pin2 like '%\\*%' or pin3 like '%\\*%'  or pin4 like '%\\*%'  or pin5 like '%\\*%' or pin6 like '%\\*%' or pin7 like '%\\*%'  or pin8 like '%\\*%' or pin like '%\\/%' or pin1 like '%\\/%' or pin2 like '%\\/%'  or pin3 like '%\\/%'  or pin4 like '%\\/%'  or pin5 like '%\\/%' or pin6 like '%\\/%' or pin7 like '%\\/%'     or pin like '%\\ '  or pin1 like '%\\ '  or pin2 like '%\\ ' or pin3 like '%\\ ' or pin4 like '%\\ ' or pin5 like '%\\ '  or pin6 like '%\\ '  or pin7 like '%\\ ' or pin8 like '%\\ '  or pin  like '%़%'   or pin1 like '%़%' or pin2 like '%़%' or pin3 like '%़%' or pin4 like '%़%' or pin5 like '%़%' or pin6 like '%़%' or pin7 like '%़%' or pin8 like '%़%' ) and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'  and (ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not  in ( select  ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')   order by numeric_pin");
                                //if (wrong_pin.Tables[0].Rows.Count >= 1)
                                //    rpt9_flag = 1;

                                #endregion

                                #region [---Report 10---]

                                int rpt10_flag = 0;
                                //DataSet anne_pai = this.funReturnDataSet(DBName, "select ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,sum(anne)as anne ,sum(pai) as pai,(sum(anne)+(sum(pai)/12)::int) as calculated_anne,(sum(pai)%12)::int as remaining_pai FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "'  and marked<>'Y' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') group by ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 having (sum(anne)+(sum(pai)/12)::int)>16 order by numeric_pin");
                                DataSet anne_pai = this.funReturnDataSet(DBName, "select ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,sum(anne)as anne ,sum(pai) as pai,(sum(anne)+(sum(pai)/12)::int) as calculated_anne,(sum(pai)%12)::int as remaining_pai FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "'  and marked<>'Y' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') group by ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 having (sum(anne)+(sum(pai)/12)::int)>16 order by numeric_pin", ref dbCommand1);
                                if (anne_pai.Tables[0].Rows.Count >= 1)
                                    rpt10_flag = 1;

                                #endregion

                                #region [---Report 11---]

                                int rpt11_flag = 0;
                                //DataSet other_right_code_zero = this.funReturnDataSet(DBName, SchemaName + ".form7 a left join " + SchemaName + ".form7_orights b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "b.mut_no,b.khata_no,b.tenant_name,b.numeric_pin,b.pin,b.pin1,b.pin2,b.pin3,b.pin4,b.pin5,b.pin6,b.pin7,b.pin8," + pincase2 + "", " b.ccode='" + ccode + "' and  b.tenant_name<>'' and b.marked<>'Y' and b.other_rights_code=0 and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "' and a.pin8='" + Convert.ToString(dr["pin8"]) + "'  and  (b.pin,b.pin1,b.pin2,b.pin3,b.pin4,b.pin5,b.pin6,b.pin7,b.pin8) not  in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where  ccode  ='" + ccode + "' and  khata_no ='500001') ", "numeric_pin");
                                DataSet other_right_code_zero = this.funReturnDataSet(DBName, SchemaName + ".form7 a left join " + SchemaName + ".form7_orights b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8", "b.mut_no,b.khata_no,b.tenant_name,b.numeric_pin,b.pin,b.pin1,b.pin2,b.pin3,b.pin4,b.pin5,b.pin6,b.pin7,b.pin8," + pincase2 + "", " b.ccode='" + ccode + "' and  b.tenant_name<>'' and b.marked<>'Y' and b.other_rights_code=0 and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "' and a.pin8='" + Convert.ToString(dr["pin8"]) + "'  and  (b.pin,b.pin1,b.pin2,b.pin3,b.pin4,b.pin5,b.pin6,b.pin7,b.pin8) not  in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where  ccode  ='" + ccode + "' and  khata_no ='500001') ", "numeric_pin", ref dbCommand1);
                                if (other_right_code_zero.Tables[0].Rows.Count >= 1)
                                    rpt11_flag = 1;

                                #endregion

                                #region [---Report 12---]

                                int rpt12_flag = 0;
                                //DataSet f7or_mut_blank = this.funReturnDataSet(DBName, "select khata_no,numeric_pin,pin,pin,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenant_name from " + SchemaName + ".form7_orights where mut_no='0' and marked<>'Y' and ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') order by numeric_pin");
                                DataSet f7or_mut_blank = this.funReturnDataSet(DBName, "select khata_no,numeric_pin,pin,pin,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenant_name from " + SchemaName + ".form7_orights where mut_no='0' and marked<>'Y' and ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') order by numeric_pin", ref dbCommand1);
                                if (f7or_mut_blank.Tables[0].Rows.Count >= 1)
                                    rpt12_flag = 1;

                                #endregion

                                #region [---Report 13---]

                                int rpt13_flag = 0;
                                //DataSet tenure_0 = this.funReturnDataSet(DBName, "select  numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7 where  ccode='" + ccode + "' and tenure_code not in (1,2,3,4) and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') order by numeric_pin");
                                DataSet tenure_0 = this.funReturnDataSet(DBName, "select  numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7 where  ccode='" + ccode + "' and tenure_code not in (1,2,3,4) and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') order by numeric_pin", ref dbCommand1);
                                if (tenure_0.Tables[0].Rows.Count >= 1)
                                    rpt13_flag = 1;

                                #endregion

                                #region [---Report 14---]

                                int rpt14_flag = 0;
                                //int year_uptp = 0;
                                //if (System.DateTime.Now.Month > 7)
                                //{
                                //    //year_uptp = System.DateTime.Now.Year; this  is  ok  for  revenue  year but to clear  report we are cosidering  current year-1
                                //    year_uptp = System.DateTime.Now.Year - 1;
                                //}
                                //else if (System.DateTime.Now.Month <= 7)
                                //{
                                //    year_uptp = System.DateTime.Now.Year - 1;
                                //}

                                //DataSet frm7_present_pin = this.funReturnDataSet(DBName, "select distinct   pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  ( (select a.ccode ,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8  from " + SchemaName + ".form7 a , " + SchemaName + ".form7_area b where a.ccode='" + ccode + "' and b.na_area_h<=0.0000   and a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form12_main where ccode='" + ccode + "' and  year_culti=" + (year_uptp - 2) + ") and   ( a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not  in (select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') order by numeric_pin) union ( select a.ccode, a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8  from  " + SchemaName + ".form7 a, " + SchemaName + ".form7_area b where a.ccode='" + ccode + "' and b.na_area_h<=0.0000 and   a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form12_main where ccode='" + ccode + "' and  year_culti=" + (year_uptp - 1) + ") and   ( a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not  in (select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') order by numeric_pin ) union ( select a.ccode, a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8  from  " + SchemaName + ".form7 a, " + SchemaName + ".form7_area b where a.ccode='" + ccode + "' and b.na_area_h<=0.0000  and   a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form12_main where ccode='" + ccode + "' and  year_culti=" + (year_uptp) + ") and   ( a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not  in (select distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') order by numeric_pin ) ) as x");
                                //if (frm7_present_pin.Tables[0].Rows.Count >= 1)
                                //    rpt14_flag = 1;

                                #endregion

                                //New logic for  newly created  ODC  report 15  to  28
                                #region [---Report 15---]
                                int rpt15_flag = 0;
                                //DataSet ds_Blank = this.funReturnDataSet(DBName, SchemaName + ".form7_khata", "" + pincase1 + ",khata_no, (fname ||' '||  mname ||' '||   lname ||' '||  topan_name) as fullname", "ccode ='" + ccode + "'   and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and   (khata_no  like '%-%' or  khata_no= '0' or khata_no='' or  khata_no=  ' ' or khata_no='-' or khata_no  like '%TKN%' or khata_no  like '% ' or khata_no  like ' %' or khata_no  like '0%' or khata_no  like '% %' or khata_no  like '%	%')  and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where  ccode  ='" + ccode + "' and  khata_no ='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') ", "pins");
                                DataSet ds_Blank = this.funReturnDataSet(DBName, SchemaName + ".form7_khata", "" + pincase1 + ",khata_no, (fname ||' '||  mname ||' '||   lname ||' '||  topan_name) as fullname", "ccode ='" + ccode + "'   and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and   (khata_no  like '%-%' or  khata_no= '0' or khata_no='' or  khata_no=  ' ' or khata_no='-' or khata_no  like '%TKN%' or khata_no  like '% ' or khata_no  like ' %' or khata_no  like '0%' or khata_no  like '% %' or khata_no  like '%	%')  and  (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where  ccode  ='" + ccode + "' and  khata_no ='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') ", "pins", ref dbCommand1);
                                if (ds_Blank.Tables[0].Rows.Count >= 1)
                                    rpt15_flag = 1;
                                #endregion
                                #region [---Report 16---]
                                int rpt16_flag = 0;
                                //DataSet ds_blank712 = this.funReturnDataSet(DBName, SchemaName + ".form7", pincase1 + ", pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and   (  pin, pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  ) not  in  ( select    pin, pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8    from  " + SchemaName + ".form7_khata where     ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "')", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8");
                                DataSet ds_blank712 = this.funReturnDataSet(DBName, SchemaName + ".form7", pincase1 + ", pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and   (  pin, pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8  ) not  in  ( select    pin, pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8    from  " + SchemaName + ".form7_khata where     ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "')", "pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", ref dbCommand1);
                                if (ds_blank712.Tables[0].Rows.Count >= 1)
                                    rpt16_flag = 1;
                                #endregion

                                #region [---Report 17---]
                                // dangling  khata report  not  applicable here ,coz we have considerd  only  khata  master in  this  report.
                                int rpt17_flag = 0;
                                #endregion


                                #region [---Report 18---]
                                int rpt18_flag = 0;
                                DataSet ds_khata = new DataSet();
                                DataSet ds_f7k = new DataSet();
                                DataTable dt_f7k_distinct = new DataTable();
                                DataTable dt_report18 = new DataTable();
                                dt_report18.Columns.Add("khata_no");
                                dt_report18.Columns.Add("pins");
                                int _total_count = 0; int _count = 0;

                                //ds_khata = this.funReturnDataSet(DBName, SchemaName + ".holder_detail", "distinct khata_no::int", "ccode='" + ccode + "' and khata_no<>'' and khata_no in ( select  distinct  khata_no from  " + SchemaName + ".form7_khata  where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') ", "khata_no::int");
                                ds_khata = this.funReturnDataSet(DBName, SchemaName + ".holder_detail", "distinct khata_no::int", "ccode='" + ccode + "' and khata_no<>'' and khata_no in ( select  distinct  khata_no from  " + SchemaName + ".form7_khata  where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') ", "khata_no::int", ref dbCommand1);

                                //ds_f7k = this.funReturnDataSet(DBName, SchemaName + ".form7_khata", "*,khata_no::int," + pincase1, "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and khata_no<>'' and marked<>'Y'", "khata_no::int,numeric_pin");
                                ds_f7k = this.funReturnDataSet(DBName, SchemaName + ".form7_khata", "*,khata_no::int," + pincase1, "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and khata_no<>'' and marked<>'Y'", "khata_no::int,numeric_pin", ref dbCommand1);

                                dt_f7k_distinct = ds_f7k.Tables[0].DefaultView.ToTable(true, "khata_no", "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8", "pins");

                                if (ds_khata.Tables[0].Rows.Count > 0)
                                {
                                    foreach (DataRow dr1 in ds_khata.Tables[0].Rows)
                                    {
                                        foreach (DataRow r1 in dt_f7k_distinct.Select("khata_no='" + Convert.ToString(dr1["khata_no"]) + "'"))
                                        {
                                            _total_count = Convert.ToInt32(ds_f7k.Tables[0].Compute("count(usrno)", "khata_no='" + Convert.ToString(dr1["khata_no"]) + "' and pins='" + Convert.ToString(r1["pins"]) + "'"));
                                            _count = Convert.ToInt32(ds_f7k.Tables[0].Compute("count(usrno)", "(total_area_h>0 or potkharaba>0) and khata_no='" + Convert.ToString(dr1["khata_no"]) + "' and pins='" + Convert.ToString(r1["pins"]) + "'"));
                                            if (_count > 1 && _total_count > _count)
                                            {
                                                DataRow drow = dt_report18.NewRow();
                                                drow["khata_no"] = Convert.ToString(dr1["khata_no"]);
                                                drow["pins"] = Convert.ToString(r1["pins"]);
                                                dt_report18.Rows.Add(drow);
                                                dt_report18.AcceptChanges();
                                                _count = 0;
                                                total_count = 0;
                                            }
                                        }
                                    }
                                }
                                if (dt_report18.Rows.Count >= 1)
                                    rpt18_flag = 1;

                                #endregion

                                #region [---Report 19---]
                                int rpt19_flag = 0;
                                //DataSet _only_anne_pai = this.funReturnDataSet(DBName, "select ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no," + pincase1 + ",sum(anne)as anne ,sum(pai) as pai,(sum(anne)+(sum(pai)/12)::int) as calculated_anne,(sum(pai)%12)::int as remaining_pai,total_area_h FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and   total_area_h=0 and potkharaba=0  and marked<>'Y' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not  in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where  ccode  ='" + ccode + "' and  khata_no ='500001')  group by ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,total_area_h having (sum(anne)+(sum(pai)/12)::int)>0 order by numeric_pin");
                                DataSet _only_anne_pai = this.funReturnDataSet(DBName, "select ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no," + pincase1 + ",sum(anne)as anne ,sum(pai) as pai,(sum(anne)+(sum(pai)/12)::int) as calculated_anne,(sum(pai)%12)::int as remaining_pai,total_area_h FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and   total_area_h=0 and potkharaba=0  and marked<>'Y' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not  in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where  ccode  ='" + ccode + "' and  khata_no ='500001')  group by ccode,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,total_area_h having (sum(anne)+(sum(pai)/12)::int)>0 order by numeric_pin", ref dbCommand1);
                                if (_only_anne_pai.Tables[0].Rows.Count >= 1)
                                    rpt19_flag = 1;
                                #endregion

                                #region [---Report 20---]
                                // बंद  सर्व्हे / गट क्रमांकाची यादी : not  considered as  discripancy  report , it is  just for  information purpose.
                                int rpt20_flag = 0;
                                //DataSet dscloseror = this.funReturnDataSet(DBName, "select * FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  khata_no='500001'");
                                DataSet dscloseror = this.funReturnDataSet(DBName, "select * FROM " + SchemaName + ".form7_khata WHERE ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  khata_no='500001'", ref dbCommand1);
                                if (dscloseror.Tables[0].Rows.Count >= 1)
                                    rpt20_flag = 1;
                                #endregion

                                #region [---Report 21---]
                                int rpt21_flag = 0;
                                string colvalue = "a.ccode,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END) ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END) ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase,'हे.आर.चौ.मी' as unit, b.na_area_h as area";
                                string colvalue1 = "a.ccode,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END) ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END) ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase,'आर.चौ.मी' as unit, b.net_culti_area_h as area";
                                //DataSet ds1 = this.funReturnDataSet(DBName, SchemaName + ".form7 as  a ," + SchemaName + ".form7_area b", colvalue1, "a.ccode  ='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  a.ccode =b.ccode and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and a.khand_no='2' and  b.net_culti_area_h>0  and b.na_area_h=0 group by a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8 ,b.net_culti_area_h", " a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8");
                                DataSet ds1 = this.funReturnDataSet(DBName, SchemaName + ".form7 as  a ," + SchemaName + ".form7_area b", colvalue1, "a.ccode  ='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  a.ccode =b.ccode and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and a.khand_no='2' and  b.net_culti_area_h>0  and b.na_area_h=0 group by a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8 ,b.net_culti_area_h", " a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8", ref dbCommand1);
                                //DataSet ds = this.funReturnDataSet(DBName, SchemaName + ".form7 as  a ," + SchemaName + ".form7_area b", colvalue, "a.ccode  ='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and   a.ccode =b.ccode   and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and a.khand_no<>'2'  and  b.na_area_h>0  group by a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8 ,b.na_area_h", " a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8");
                                DataSet ds = this.funReturnDataSet(DBName, SchemaName + ".form7 as  a ," + SchemaName + ".form7_area b", colvalue, "a.ccode  ='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and   a.ccode =b.ccode   and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and a.khand_no<>'2'  and  b.na_area_h>0  group by a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8 ,b.na_area_h", " a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8", ref dbCommand1);
                                if (ds1.Tables[0].Rows.Count >= 1 || ds.Tables[0].Rows.Count >= 1)
                                    rpt21_flag = 1;
                                #endregion

                                #region [---Report 22---]
                                int rpt22_flag = 0;
                                //DataSet ds_ZeroAreaKhataNumbers = this.funReturnDataSet(DBName, SchemaName + ".form7_khata  ", pincase1, "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no<>'500001' and  marked<>'Y' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)   not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata  where  ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no<>'500001') group  by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,ccode  having sum(total_area_h+potkharaba)=0", "khata_no::int");
                                DataSet ds_ZeroAreaKhataNumbers = this.funReturnDataSet(DBName, SchemaName + ".form7_khata  ", pincase1, "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no<>'500001' and  marked<>'Y' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)   not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata  where  ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no<>'500001') group  by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,ccode  having sum(total_area_h+potkharaba)=0", "khata_no::int", ref dbCommand1);
                                if (ds_ZeroAreaKhataNumbers.Tables[0].Rows.Count >= 1)
                                    rpt22_flag = 1;
                                #endregion

                                #region [---Report 23---]
                                int rpt23_flag = 0;
                                //DataSet ds_extraYears = new DataSet();
                                //if (System.DateTime.Now.Month > 7)
                                //    ds_extraYears = this.funReturnDataSet(DBName, SchemaName + ".form12_main   ", " distinct " + pincase1 + ",year_culti", "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  year_culti>" + System.DateTime.Now.Year + "", "year_culti");
                                //else if (System.DateTime.Now.Month <= 7)
                                //    ds_extraYears = this.funReturnDataSet(DBName, SchemaName + ".form12_main  ", " distinct " + pincase1 + ",year_culti", "ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  year_culti>=" + System.DateTime.Now.Year + "", "year_culti");

                                //if (ds_extraYears.Tables[0].Rows.Count >= 1)
                                //    rpt23_flag = 1;
                                #endregion

                                #region [---Report 24---]
                                int rpt24_flag = 0;
                                //DataSet ds_sameSurvey = this.funReturnDataSet(DBName, SchemaName + ".form7_area", "distinct  " + pincase + " as pincase  ,numeric_pin,count(*) as mcount", "ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)   not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata  where  ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no='500001')  group by pincase,numeric_pin having count(" + pincase + ")>1  ", "numeric_pin");
                                DataSet ds_sameSurvey = this.funReturnDataSet(DBName, SchemaName + ".form7_area", "distinct  " + pincase + " as pincase  ,numeric_pin,count(*) as mcount", "ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)   not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata  where  ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no='500001')  group by pincase,numeric_pin having count(" + pincase + ")>1  ", "numeric_pin", ref dbCommand1);
                                DataTable objdt = new DataTable();
                                objdt.Columns.Add("pincase");
                                objdt.Columns.Add("numeric_pin");
                                objdt.Columns.Add("pin");
                                objdt.Columns.Add("pin1");
                                objdt.Columns.Add("pin2");
                                objdt.Columns.Add("pin3");
                                objdt.Columns.Add("pin4");
                                objdt.Columns.Add("pin5");
                                objdt.Columns.Add("pin6");
                                objdt.Columns.Add("pin7");
                                objdt.Columns.Add("pin8");
                                objdt.Columns.Add("total_area_h");

                                if (ds != null || ds_sameSurvey.Tables[0].Rows.Count > 0)
                                {
                                    foreach (DataRow drsamesurvey in ds_sameSurvey.Tables[0].Rows)
                                    {
                                        //DataSet ds_sameSurvey1 = this.funReturnDataSet(DBName, SchemaName + ".form7_area", " " + pincase + " as pincase ,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,total_area_h  ", "ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and " + pincase + "='" + drsamesurvey["pincase"] + "'", "numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                                        DataSet ds_sameSurvey1 = this.funReturnDataSet(DBName, SchemaName + ".form7_area", " " + pincase + " as pincase ,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,total_area_h  ", "ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and " + pincase + "='" + drsamesurvey["pincase"] + "'", "numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", ref dbCommand1);
                                        foreach (DataRow drow in ds_sameSurvey1.Tables[0].Rows)
                                        {
                                            DataRow d = objdt.NewRow();
                                            d["pincase"] = drow["pincase"];
                                            d["numeric_pin"] = drow["numeric_pin"];
                                            d["pin"] = drow["pin"];
                                            d["pin1"] = drow["pin1"];
                                            d["pin2"] = drow["pin2"];
                                            d["pin3"] = drow["pin3"];
                                            d["pin4"] = drow["pin4"];
                                            d["pin5"] = drow["pin5"];
                                            d["pin6"] = drow["pin6"];
                                            d["pin7"] = drow["pin7"];
                                            d["pin8"] = drow["pin8"];
                                            d["total_area_h"] = drow["total_area_h"];
                                            objdt.Rows.Add(d);

                                        }
                                        objdt.AcceptChanges();
                                        ds_sameSurvey1 = null;
                                    }

                                }

                                if (objdt.Rows.Count >= 1)
                                    rpt24_flag = 1;
                                #endregion

                                #region [---Report 25---]
                                int rpt25_flag = 0;
                                string form7count = "pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,rtrim(((CASE WHEN k.pin<>'' THEN cast(k.pin as text)|| '/' WHEN k.pin='' THEN '' END)  ||(CASE WHEN k.pin1<>'' THEN cast(k.pin1 as text)|| '/' WHEN k.pin1='' THEN '' END)  ||(CASE WHEN k.pin2<>'' THEN cast(k.pin2 as text)|| '/' WHEN k.pin2='' THEN '' END)  ||(CASE WHEN k.pin3<>'' THEN cast(k.pin3 as text)|| '/' WHEN k.pin3='' THEN '' END)  ||(CASE WHEN k.pin4<>'' THEN cast(k.pin4 as text)|| '/' WHEN k.pin4='' THEN '' END)  ||(CASE WHEN k.pin5<>'' THEN cast(k.pin5 as text)|| '/' WHEN k.pin5='' THEN '' END)  ||(CASE WHEN k.pin6<>'' THEN cast(k.pin6 as text)|| '/' WHEN k.pin6='' THEN '' END)  ||(CASE WHEN k.pin7<>'' THEN cast(k.pin7 as text)|| '/' WHEN k.pin7='' THEN '' END)  ||(CASE WHEN k.pin8<>'' THEN cast(k.pin8 as text)|| '/' WHEN k.pin8='' THEN '' END)),'/')AS pincase";
                                //DataSet dsbhudharna = this.funReturnDataSet(DBName, SchemaName + ".form7 ", pincase1, "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and tenure_code=1 and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form1c where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and khata_no='500001')", "numeric_pin::int ");
                                DataSet dsbhudharna = this.funReturnDataSet(DBName, SchemaName + ".form7 ", pincase1, "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and tenure_code=1 and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form1c where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and khata_no='500001')", "numeric_pin::int ", ref dbCommand1);
                                if (dsbhudharna.Tables[0].Rows.Count >= 1)
                                    rpt25_flag = 1;
                                #endregion

                                #region [---Report 26---]
                                int rpt26_flag = 0;
                                //DataSet dsbhudharna1 = this.funReturnDataSet(DBName, SchemaName + ".form7 ", pincase1, "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and tenure_code=1 and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form1c where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "')", "numeric_pin::int ");
                                DataSet dsbhudharna1 = this.funReturnDataSet(DBName, SchemaName + ".form7 ", pincase1, "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and tenure_code=1 and ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form1c where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "') and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "')", "numeric_pin::int ", ref dbCommand1);
                                if (dsbhudharna1.Tables[0].Rows.Count >= 1)
                                    rpt26_flag = 1;
                                #endregion

                                #region [---Report 27---]
                                int rpt27_flag = 0;
                                //DataSet ds_Blank_names = this.funReturnDataSet(DBName, "select distinct  a.* , count(b.*) as total_blank_names from (select  count (*) as total_names, ccode, khata_no  ,  rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey  from    " + SchemaName + ".form7_khata  where  ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  (ccode, khata_no  ,  pin, pin1,pin2,pin3,pin4 , pin5, pin6,pin7,pin8  )  in (select distinct  ccode, khata_no  ,  pin, pin1,pin2,pin3,pin4 , pin5, pin6,pin7,pin8    from  " + SchemaName + ".form7_khata  where  ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and (fname || mname  ||lname||topan_name)='' )   group  by ccode, khata_no  , survey  ) as a, " + SchemaName + ".form7_khata  b where  a.ccode ='" + ccode + "' and a.ccode =b.ccode and  (b.fname || b.mname  ||b.lname||b.topan_name)='' group  by a.total_names, a.ccode, a.khata_no  ,  a.survey,  b.ccode, b.khata_no  ,  b.pin, b.pin1,b.pin2,b.pin3,b.pin4 , b.pin5, b.pin6,b.pin7,b.pin8  order by   a.survey, a.khata_no");
                                DataSet ds_Blank_names = this.funReturnDataSet(DBName, "select distinct  a.* , count(b.*) as total_blank_names from (select  count (*) as total_names, ccode, khata_no  ,  rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey  from    " + SchemaName + ".form7_khata  where  ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  (ccode, khata_no  ,  pin, pin1,pin2,pin3,pin4 , pin5, pin6,pin7,pin8  )  in (select distinct  ccode, khata_no  ,  pin, pin1,pin2,pin3,pin4 , pin5, pin6,pin7,pin8    from  " + SchemaName + ".form7_khata  where  ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and (fname || mname  ||lname||topan_name)='' )   group  by ccode, khata_no  , survey  ) as a, " + SchemaName + ".form7_khata  b where  a.ccode ='" + ccode + "' and a.ccode =b.ccode and  (b.fname || b.mname  ||b.lname||b.topan_name)='' group  by a.total_names, a.ccode, a.khata_no  ,  a.survey,  b.ccode, b.khata_no  ,  b.pin, b.pin1,b.pin2,b.pin3,b.pin4 , b.pin5, b.pin6,b.pin7,b.pin8  order by   a.survey, a.khata_no", ref dbCommand1);
                                if (ds_Blank_names.Tables[0].Rows.Count >= 1)
                                    rpt27_flag = 1;
                                #endregion

                                #region [---Report 28---]
                                int rpt28_flag = 0;
                                DataSet dsNameNameGroupWithDiffKhata = new DataSet();

                                if (cont_img_check_set == 0)
                                {
                                    //dsNameNameGroupWithDiffKhata = this.funReturnDataSet(DBName, "select distinct  ccode ,survey,names,string_agg(distinct z.khata_nos, ', ') as khata_nos ,count(khata_nos) as khata_no_count from ((select distinct x.*, string_agg(distinct y.khata_no, ', ') as khata_nos from (select ccode,survey,names,count(names) from (select ccode, string_agg(distinct trim( replace (replace(replace(fname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(mname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(lname,' ','') ,' %','') , '% ',''))||' '||trim(replace (replace(replace(topan_name,' ','') ,' %','') , '% ','') ), ', ') as names ,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey  from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  mut_no<100000  and marked<>'Y'  and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  mut_no<100000   and khata_no='500001') group by ccode,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') ) as a group by ccode,survey,names having count(names)>1) as x ,(select  khata_no,string_agg(distinct trim( fname)||' '||trim( mname)||' '||trim( lname)||' '||trim( topan_name), ', ') as names1,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey1 from  " + SchemaName + ".form7_khata   where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  mut_no<100000  and    khata_no<>'500001'  group by  khata_no,survey1 ) as y where x.names=y.names1 group by y.khata_no,ccode,survey,names,count)  order by survey )as z group by ccode ,survey,names  order by survey");
                                    dsNameNameGroupWithDiffKhata = this.funReturnDataSet(DBName, "select distinct  ccode ,survey,names,string_agg(distinct z.khata_nos, ', ') as khata_nos ,count(khata_nos) as khata_no_count from ((select distinct x.*, string_agg(distinct y.khata_no, ', ') as khata_nos from (select ccode,survey,names,count(names) from (select ccode, string_agg(distinct trim( replace (replace(replace(fname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(mname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(lname,' ','') ,' %','') , '% ',''))||' '||trim(replace (replace(replace(topan_name,' ','') ,' %','') , '% ','') ), ', ') as names ,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey  from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  mut_no<100000  and marked<>'Y'  and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  mut_no<100000   and khata_no='500001') group by ccode,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') ) as a group by ccode,survey,names having count(names)>1) as x ,(select  khata_no,string_agg(distinct trim( fname)||' '||trim( mname)||' '||trim( lname)||' '||trim( topan_name), ', ') as names1,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey1 from  " + SchemaName + ".form7_khata   where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  mut_no<100000  and    khata_no<>'500001'  group by  khata_no,survey1 ) as y where x.names=y.names1 group by y.khata_no,ccode,survey,names,count)  order by survey )as z group by ccode ,survey,names  order by survey", ref dbCommand1);
                                }
                                else
                                {
                                    //dsNameNameGroupWithDiffKhata = this.funReturnDataSet(DBName, "select distinct  ccode ,survey,names,string_agg(distinct z.khata_nos, ', ') as khata_nos ,count(khata_nos) as khata_no_count from ((select distinct x.*, string_agg(distinct y.khata_no, ', ') as khata_nos from (select ccode,survey,names,count(names) from (select ccode, string_agg(distinct trim( replace (replace(replace(fname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(mname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(lname,' ','') ,' %','') , '% ',''))||' '||trim(replace (replace(replace(topan_name,' ','') ,' %','') , '% ','') ), ', ') as names ,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey  from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and marked<>'Y'   and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and khata_no='500001') group by ccode,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') ) as a group by ccode,survey,names having count(names)>1) as x ,(select  khata_no,string_agg(distinct trim( fname)||' '||trim( mname)||' '||trim( lname)||' '||trim( topan_name), ', ') as names1,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey1 from  " + SchemaName + ".form7_khata   where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and    khata_no<>'500001'  group by  khata_no,survey1 ) as y where x.names=y.names1 group by y.khata_no,ccode,survey,names,count)  order by survey )as z group by ccode ,survey,names  order by survey");
                                    dsNameNameGroupWithDiffKhata = this.funReturnDataSet(DBName, "select distinct  ccode ,survey,names,string_agg(distinct z.khata_nos, ', ') as khata_nos ,count(khata_nos) as khata_no_count from ((select distinct x.*, string_agg(distinct y.khata_no, ', ') as khata_nos from (select ccode,survey,names,count(names) from (select ccode, string_agg(distinct trim( replace (replace(replace(fname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(mname,' ','') ,' %','') , '% ','') )||' '||trim(replace (replace(replace(lname,' ','') ,' %','') , '% ',''))||' '||trim(replace (replace(replace(topan_name,' ','') ,' %','') , '% ','') ), ', ') as names ,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey  from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and marked<>'Y'   and    ( pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + SchemaName + ".form7_khata where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and khata_no='500001') group by ccode,khata_no,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') ) as a group by ccode,survey,names having count(names)>1) as x ,(select  khata_no,string_agg(distinct trim( fname)||' '||trim( mname)||' '||trim( lname)||' '||trim( topan_name), ', ') as names1,rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey1 from  " + SchemaName + ".form7_khata   where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  and    khata_no<>'500001'  group by  khata_no,survey1 ) as y where x.names=y.names1 group by y.khata_no,ccode,survey,names,count)  order by survey )as z group by ccode ,survey,names  order by survey", ref dbCommand1);
                                }
                                if (dsNameNameGroupWithDiffKhata.Tables[0].Rows.Count >= 1)
                                    rpt28_flag = 1;
                                #endregion

                                #region [----Report 29----]
                                int rpt29_flag = 0;
                                //DataSet ds_blankorights = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)   ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)   ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase ,b.other_rights_name ,c.other_rights_sub_name , tenant_name  from " + SchemaName + ".form7_orights a,  " + SchemaName + ".m_other_rights b,  " + SchemaName + ".m_other_rights_sub c  where ccode ='" + ccode + "'  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  a.other_rights_code=b.other_rights_code and  a.other_rights_code=c.other_rights_code and  a.other_rights_sub_code =c.other_rights_sub_code and  replace(trim(a.tenant_name), ' ','')='' and  a.other_rights_code<>0 and  a.other_rights_sub_code<>0 and ( a.ccode , a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8)  not  in ( select distinct  ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')  order by pincase");
                                //if (ds_blankorights.Tables[0].Rows.Count >= 1)
                                //{
                                //    rpt29_flag = 1;
                                //}
                                #endregion

                                #region [----Report 30----]
                                int rpt30_flag = 0;
                                //DataSet ds_naaswellasnonna = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)   ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)   ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)    ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pincase ,net_culti_area_h,potkharaba_a_h,potkharaba_b_h,na_area_h from  " + SchemaName + ".form7_area where ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  (net_culti_area_h+potkharaba_a_h+potkharaba_b_h) >0 and  na_area_h>0 and   (ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not  in ( select distinct ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') order by pincase");
                                DataSet ds_naaswellasnonna = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)   ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)   ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)    ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pincase ,net_culti_area_h,potkharaba_a_h,potkharaba_b_h,na_area_h from  " + SchemaName + ".form7_area where ccode  ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  (net_culti_area_h+potkharaba_a_h+potkharaba_b_h) >0 and  na_area_h>0 and   (ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  not  in ( select distinct ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') order by pincase", ref dbCommand1);

                                if (ds_naaswellasnonna.Tables[0].Rows.Count >= 1)
                                {
                                    rpt30_flag = 1;
                                }
                                #endregion

                                #region [----Report 31----]
                                int rpt31_flag = 0;
                                //DataSet ds_excessarea = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN  t.pin<>'' THEN cast( t.pin as text)|| '/' WHEN  t.pin='' THEN '' END)  ||(CASE WHEN  t.pin1<>'' THEN cast( t.pin1 as text)|| '/' WHEN  t.pin1='' THEN '' END)  ||(CASE WHEN  t.pin2<>'' THEN cast( t.pin2 as text)|| '/' WHEN  t.pin2='' THEN '' END)  ||(CASE WHEN  t.pin3<>'' THEN cast( t.pin3 as text)|| '/' WHEN  t.pin3='' THEN '' END)   ||(CASE WHEN  t.pin4<>'' THEN cast( t.pin4 as text)|| '/' WHEN  t.pin4='' THEN '' END)  ||(CASE WHEN  t.pin5<>'' THEN cast( t.pin5 as text)|| '/' WHEN  t.pin5='' THEN '' END)   ||(CASE WHEN  t.pin6<>'' THEN cast( t.pin6 as text)|| '/' WHEN  t.pin6='' THEN '' END)  ||(CASE WHEN  t.pin7<>'' THEN cast( t.pin7 as text)|| '/' WHEN  t.pin7='' THEN '' END)    ||(CASE WHEN  t.pin8<>'' THEN cast( t.pin8 as text)|| '/' WHEN  t.pin8='' THEN '' END)),'/')AS pincase, t.area , t.ror_type from ((SELECT sum(f7k.total_area_h+f7k.potkharaba)||'  हे.आर.चौ.मी ' as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8, 'शेती सातबारा' as ror_type  FROM " + SchemaName + ".form7 as f7 join " + SchemaName + ".form7_khata as f7k on f7.ccode=f7k.ccode    and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8      where f7.ccode='" + ccode + "'  and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and  f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "'  and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 having sum(f7k.total_area_h+f7k.potkharaba)>20 ) union( SELECT sum(f7k.total_area_h+f7k.potkharaba)||'  आर.चौ.मी '  as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,'बिनशेती सातबारा' as ror_type  FROM " + SchemaName + ".form7 as f7 join " + SchemaName + ".form7_khata as f7k on f7.ccode=f7k.ccode    and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8      where f7.ccode='" + ccode + "'  and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and  f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "'  and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 having sum(f7k.total_area_h+f7k.potkharaba)>99 )) as t  where (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from    " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001' ) and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from    " + SchemaName + ".tbl_allowbigsurvey where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and     approval_flag=true) order by pincase");
                                DataSet ds_excessarea = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN  t.pin<>'' THEN cast( t.pin as text)|| '/' WHEN  t.pin='' THEN '' END)  ||(CASE WHEN  t.pin1<>'' THEN cast( t.pin1 as text)|| '/' WHEN  t.pin1='' THEN '' END)  ||(CASE WHEN  t.pin2<>'' THEN cast( t.pin2 as text)|| '/' WHEN  t.pin2='' THEN '' END)  ||(CASE WHEN  t.pin3<>'' THEN cast( t.pin3 as text)|| '/' WHEN  t.pin3='' THEN '' END)   ||(CASE WHEN  t.pin4<>'' THEN cast( t.pin4 as text)|| '/' WHEN  t.pin4='' THEN '' END)  ||(CASE WHEN  t.pin5<>'' THEN cast( t.pin5 as text)|| '/' WHEN  t.pin5='' THEN '' END)   ||(CASE WHEN  t.pin6<>'' THEN cast( t.pin6 as text)|| '/' WHEN  t.pin6='' THEN '' END)  ||(CASE WHEN  t.pin7<>'' THEN cast( t.pin7 as text)|| '/' WHEN  t.pin7='' THEN '' END)    ||(CASE WHEN  t.pin8<>'' THEN cast( t.pin8 as text)|| '/' WHEN  t.pin8='' THEN '' END)),'/')AS pincase, t.area , t.ror_type from ((SELECT sum(f7k.total_area_h+f7k.potkharaba)||'  हे.आर.चौ.मी ' as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8, 'शेती सातबारा' as ror_type  FROM " + SchemaName + ".form7 as f7 join " + SchemaName + ".form7_khata as f7k on f7.ccode=f7k.ccode    and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8      where f7.ccode='" + ccode + "'  and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and  f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "'  and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' and f7k.mut_no<"+imaginary_mut_no+" group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 having sum(f7k.total_area_h+f7k.potkharaba)>20 ) union( SELECT sum(f7k.total_area_h+f7k.potkharaba)||'  आर.चौ.मी '  as area , f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8,'बिनशेती सातबारा' as ror_type  FROM " + SchemaName + ".form7 as f7 join " + SchemaName + ".form7_khata as f7k on f7.ccode=f7k.ccode    and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and		f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8      where f7.ccode='" + ccode + "'  and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and  f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "'  and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no='2' and f7k.marked<>'Y' group by f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8 having sum(f7k.total_area_h+f7k.potkharaba)>99 )) as t  where (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from    " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001' ) and (t.pin,t.pin1,t.pin2,t.pin3,t.pin4,t.pin5,t.pin6,t.pin7,t.pin8) not in (select  distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from    " + SchemaName + ".tbl_allowbigsurvey where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and     approval_flag=true) order by pincase", ref dbCommand1);
                                if (ds_excessarea.Tables[0].Rows.Count >= 1)
                                {
                                    rpt31_flag = 1;
                                }
                                #endregion

                                #region [---Report 32---]
                                int rpt32_flag = 0;
                                //DataSet ds_rpt1 = this.funReturnDataSet(DBName, "select  * from (select distinct * from  (select ( case   when pk_type=0 then (case when( form7_area<> form7_khata_area and  form7_area+potkharaba_a_h<>form7_khata_area) then 'D' else'' end )  else  ( case when( form7_area+potkharaba_a_h<> form7_khata_area  + form7_khata_potkharaba) then 'D' else'' end)  end) as report1_status  ,* from  (select form7_area,potkharaba_a_h,r.pins,form7_khata_area,form7_khata_potkharaba , (case when h.form7_khata_potkharaba=0.0000 then  0 else 1 end)pk_type  from (select  distinct  (a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as pins from  " + SchemaName + ".form7_area a," + SchemaName + ".form7 b where  a.ccode='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "'  and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 ) r , (select distinct sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba,rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/') as pins from   " + SchemaName + ".form7_khata a where a.ccode='" + ccode + "' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and a.marked<>'Y' and  a.mut_no<(select (case when imaginary_mut_no_check=true then 100000 else 5000000 end) as imaginary_mut_no from " + SchemaName + ".m_village_census_check where  ccode ='" + ccode + "' ) group by pins) as h where  r.pins=h.pins)a) as a where  a.report1_status='D' and a.pins not in ( select distinct  rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END) ||(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END) ||(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)   ||(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')AS pins from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') ) a  where  abs( (form7_area+potkharaba_a_h)-(form7_khata_area  + form7_khata_potkharaba))>0.01");
                                //if (ds_rpt1 != null && ds_rpt1.Tables[0].Rows.Count > 0)
                                //{
                                //    rpt32_flag = 1;
                                //}
                                #endregion

                                #region [----Report 33----]
                                int rpt33_flag = 0;
                                //DataSet ds_khataseparation = this.funReturnDataSet(DBName, "select b.* ,string_agg( rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  || (CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  || (CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  || (CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  || (CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  || (CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  || (CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  || (CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  || (CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/'),' , ') as pins   from (select ccode,khata_no::int,count(ccode||khata_no) from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no having count(ccode||khata_no)=1 union select ccode,khata_no::int,count(*) from (select distinct ccode,khata_no,_name from (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(fname||mname||lname||topan_name,',' order by fname,mname,lname,topan_name)as _name  from  " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ) as tmp ) as tmp1 group by ccode,khata_no having count(*)>1) b ,  " + SchemaName + ".form7_khata a where a.ccode='" + ccode + "'  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and b.ccode=a.ccode and b.khata_no=a.khata_no::int group by b.ccode,b.khata_no,b.count");
                                DataSet ds_khataseparation = this.funReturnDataSet(DBName, "select b.* ,string_agg( rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  || (CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  || (CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  || (CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)  || (CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  || (CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)  || (CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  || (CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)  || (CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/'),' , ') as pins   from (select ccode,khata_no::int,count(ccode||khata_no) from " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no having count(ccode||khata_no)=1 union select ccode,khata_no::int,count(*) from (select distinct ccode,khata_no,_name from (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(fname||mname||lname||topan_name,',' order by fname,mname,lname,topan_name)as _name  from  " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + SchemaName + ".holder_detail where ccode='" + ccode + "' and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ) as tmp ) as tmp1 group by ccode,khata_no having count(*)>1) b ,  " + SchemaName + ".form7_khata a where a.ccode='" + ccode + "'  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and b.ccode=a.ccode and b.khata_no=a.khata_no::int group by b.ccode,b.khata_no,b.count", ref dbCommand1);
                                if (ds_khataseparation.Tables[0].Rows.Count >= 1)
                                {
                                    rpt33_flag = 1;
                                }
                                #endregion

                                #region [----Report 35----]
                                int rpt35_flag = 0;
                                //DataSet ds_dashinorights = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)   ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)   ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase ,b.other_rights_name ,c.other_rights_sub_name , tenant_name  from " + SchemaName + ".form7_orights a,  " + SchemaName + ".m_other_rights b,  " + SchemaName + ".m_other_rights_sub c  where ccode ='" + ccode + "'  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  a.other_rights_code=b.other_rights_code and  a.other_rights_code=c.other_rights_code and  a.other_rights_sub_code =c.other_rights_sub_code and a.tenant_name  like '%--%' and  a.other_rights_code<>0 and  a.other_rights_sub_code<>0 and ( a.ccode , a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8)  not  in ( select  ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')  order by pincase");
                                DataSet ds_dashinorights = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN a.pin<>'' THEN cast(a.pin as text)|| '/' WHEN a.pin='' THEN '' END)  ||(CASE WHEN a.pin1<>'' THEN cast(a.pin1 as text)|| '/' WHEN a.pin1='' THEN '' END)  ||(CASE WHEN a.pin2<>'' THEN cast(a.pin2 as text)|| '/' WHEN a.pin2='' THEN '' END)  ||(CASE WHEN a.pin3<>'' THEN cast(a.pin3 as text)|| '/' WHEN a.pin3='' THEN '' END)   ||(CASE WHEN a.pin4<>'' THEN cast(a.pin4 as text)|| '/' WHEN a.pin4='' THEN '' END)  ||(CASE WHEN a.pin5<>'' THEN cast(a.pin5 as text)|| '/' WHEN a.pin5='' THEN '' END)   ||(CASE WHEN a.pin6<>'' THEN cast(a.pin6 as text)|| '/' WHEN a.pin6='' THEN '' END)  ||(CASE WHEN a.pin7<>'' THEN cast(a.pin7 as text)|| '/' WHEN a.pin7='' THEN '' END)    ||(CASE WHEN a.pin8<>'' THEN cast(a.pin8 as text)|| '/' WHEN a.pin8='' THEN '' END)),'/')AS pincase ,b.other_rights_name ,c.other_rights_sub_name , tenant_name  from " + SchemaName + ".form7_orights a,  " + SchemaName + ".m_other_rights b,  " + SchemaName + ".m_other_rights_sub c  where ccode ='" + ccode + "'  and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  a.other_rights_code=b.other_rights_code and  a.other_rights_code=c.other_rights_code and  a.other_rights_sub_code =c.other_rights_sub_code and a.tenant_name  like '%--%' and  a.other_rights_code<>0 and  a.other_rights_sub_code<>0 and ( a.ccode , a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8)  not  in ( select  ccode ,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + SchemaName + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')  order by pincase", ref dbCommand1);
                                if (ds_dashinorights.Tables[0].Rows.Count >= 1)
                                {
                                    rpt35_flag = 1;
                                }
                                #endregion

                                #region [--Report 37---]
                                int rpt37_flag = 0;
                                //DataSet dsSpaceNameDup = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey, pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no, trim( replace (replace(replace(fname,'	','') ,' %','') , '% ','') )as tfname,trim(replace (replace(replace(mname,'	','') ,' %','') , '% ','') )as tmname,trim(replace (replace(replace(lname,'	','') ,' %','') , '% ','')) as tlname,trim(replace (replace(replace(topan_name,'	','') ,' %','') , '% ','') )as ttopan_name  from  " + SchemaName + ".form7_khata   where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' group by survey, pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no, trim( replace (replace(replace(fname,'	','') ,' %','') , '% ','') ) ,trim(replace (replace(replace(mname,'	','') ,' %','') , '% ','') ) ,trim(replace (replace(replace(lname,'	','') ,' %','') , '% ',''))  ,trim(replace (replace(replace(topan_name,'	','') ,' %','') , '% ','') )   having count(*)>1");
                                DataSet dsSpaceNameDup = this.funReturnDataSet(DBName, "select rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  || (CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  || (CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  || (CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  || (CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  || (CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  || (CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  || (CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  || (CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/') as survey, pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no, trim( replace (replace(replace(fname,'	','') ,' %','') , '% ','') )as tfname,trim(replace (replace(replace(mname,'	','') ,' %','') , '% ','') )as tmname,trim(replace (replace(replace(lname,'	','') ,' %','') , '% ','')) as tlname,trim(replace (replace(replace(topan_name,'	','') ,' %','') , '% ','') )as ttopan_name  from  " + SchemaName + ".form7_khata   where ccode ='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' group by survey, pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no, trim( replace (replace(replace(fname,'	','') ,' %','') , '% ','') ) ,trim(replace (replace(replace(mname,'	','') ,' %','') , '% ','') ) ,trim(replace (replace(replace(lname,'	','') ,' %','') , '% ',''))  ,trim(replace (replace(replace(topan_name,'	','') ,' %','') , '% ','') )   having count(*)>1", ref dbCommand1);
                                if (dsSpaceNameDup.Tables[0].Rows.Count >= 1)
                                {
                                    rpt37_flag = 1;
                                }
                                #endregion

                                #region [---Report 41---]
                                int rpt41_flag = 0;
                                //DataSet ds_extrarpt5 = this.funReturnDataSet(DBName, "select distinct ccode,khata_no::int,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,name from (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg( distinct fname||' '||mname||' '||lname||' '||topan_name,',' order by fname||' '||mname||' '||lname||' '||topan_name) as name from  " + SchemaName + ".form7_khata where ccode='" + ccode + "' group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) as tbl where  (ccode,khata_no,name) not in (select ccode,khata_no,string_agg( distinct fname||' '||mname||' '||lname||' '||topan_name ,','order by fname||' '||mname||' '||lname||' '||topan_name)  from " + SchemaName + ".holder_detail where ccode='" + ccode + "' group by ccode,khata_no) and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  ");
                                DataSet ds_extrarpt5 = this.funReturnDataSet(DBName, "select distinct ccode,khata_no::int,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,name from (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg( distinct fname||' '||mname||' '||lname||' '||topan_name,',' order by fname||' '||mname||' '||lname||' '||topan_name) as name from  " + SchemaName + ".form7_khata where ccode='" + ccode + "' group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) as tbl where  (ccode,khata_no,name) not in (select ccode,khata_no,string_agg( distinct fname||' '||mname||' '||lname||' '||topan_name ,','order by fname||' '||mname||' '||lname||' '||topan_name)  from " + SchemaName + ".holder_detail where ccode='" + ccode + "' group by ccode,khata_no) and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  ", ref dbCommand1);
                                if (ds_extrarpt5.Tables.Count > 0)
                                {
                                    if (ds_extrarpt5.Tables[0].Rows.Count > 0)
                                    {
                                        rpt41_flag = 1;
                                    }
                                }


                                #endregion
                                #region [---Report 42---]
                                int rpt42_flag = 0;
                                // DataSet ds_singlequote = this.funReturnDataSet(DBName, "select  sum(a.count+b.count+c.count+d.count) from (select count(*)  from     " + SchemaName + ".form7_khata where   ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%' ) a,(select count(*)  from     " + SchemaName + ".form7_orights where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  tenant_name like  E'%\\'%'   )b,(select count(*)  from     " + SchemaName + ".form7  where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and local_name like  E'%\\'%'  or boundry_id like  E'%\\'%'    or khand_no like  E'%\\'%'  )c,(select count(*) from     " + SchemaName + ".holder_detail where ccode='" + ccode + "'   and  fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%' and khata_no in(select  khata_no from     " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'))d");
                                //if (Convert.ToBoolean(this.funReturnsingleValue(DBName, "select  ( case when sum(a.count+b.count+c.count+d.count) >0 then true else false end) as is_signle_quote_exists  from (select count(*)  from     " + SchemaName + ".form7_khata where   ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') ) a,(select count(*)  from     " + SchemaName + ".form7_orights where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  tenant_name like  E'%\\'%'   )b,(select count(*)  from     " + SchemaName + ".form7  where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and ( local_name like  E'%\\'%'  or boundry_id like  E'%\\'%'    or khand_no like  E'%\\'%' ) )c,(select count(*) from     " + SchemaName + ".holder_detail where ccode='" + ccode + "'   and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') and khata_no in(select  khata_no from     " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'))d;")))
                                if (Convert.ToBoolean(this.funReturnsingleValue(DBName, "select  ( case when sum(a.count+b.count+c.count+d.count) >0 then true else false end) as is_signle_quote_exists  from (select count(*)  from     " + SchemaName + ".form7_khata where   ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') ) a,(select count(*)  from     " + SchemaName + ".form7_orights where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  tenant_name like  E'%\\'%'   )b,(select count(*)  from     " + SchemaName + ".form7  where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and ( local_name like  E'%\\'%'  or boundry_id like  E'%\\'%'    or khand_no like  E'%\\'%' ) )c,(select count(*) from     " + SchemaName + ".holder_detail where ccode='" + ccode + "'   and ( fname like  E'%\\'%'  or mname like  E'%\\'%'   or  lname like  E'%\\'%'  or   topan_name like  E'%\\'%' or   khata_no like  E'%\\'%') and khata_no in(select  khata_no from     " + SchemaName + ".form7_khata where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'))d;", ref dbCommand1)))
                                    rpt42_flag = 1;
                                #endregion

                                #region [---Report 43---]
                                int rpt43_flag = 0;
                                if (false == Convert.ToBoolean(this.funReturnsingleValue(DBName, "select (case when count(*)=3 then true else false end  ) from (select distinct ccode,   pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ,'f7' from   " + SchemaName + ".form7 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' union select distinct ccode,   pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ,'f7a' from   " + SchemaName + ".form7_Area  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' union select distinct ccode,   pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 ,'f7k' from   " + SchemaName + ".form7_khata  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "')a", ref dbCommand1)))
                                {
                                    rpt43_flag = 1;
                                }
                                #endregion
                                #region [---Report 3A---]
                                int rpt3a_flag = 0;
                                // int count_form1 = this.funReturnSingleValueInt(DBName, SchemaName + ".form1", "count(*)", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "'", "");

                                int count_form1 = this.funReturnSingleValueInt(SchemaName + ".form1", "count(*)", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "'", "", ref dbCommand1);

                                if (count_form1 > 0)
                                {
                                    string str = (this.funReturnsingleValue(DBName, "select (select sum(total_area_h*100)*2 from " + SchemaName + ".form1 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "') <= (select sum(case when khand_no='2' then b.total_area_h else b.total_area_h*100 end) from " + SchemaName + ".form7_area as b  join " + SchemaName + ".form7 as c on b.ccode=c.ccode and b.pin=c.pin and b.pin1=c.pin1 and b.pin2=c.pin2 and b.pin3=c.pin3 and b.pin4=c.pin4 and b.pin5=c.pin5 and b.pin6=c.pin6 and b.pin7=c.pin7 and b.pin8=c.pin8  where b.ccode='" + ccode + "' and b.pin='" + Convert.ToString(dr["pin"]) + "' and b.pin1='" + Convert.ToString(dr["pin1"]) + "' and b.pin2='" + Convert.ToString(dr["pin2"]) + "' and b.pin3='" + Convert.ToString(dr["pin3"]) + "' and b.pin4='" + Convert.ToString(dr["pin4"]) + "' and b.pin5='" + Convert.ToString(dr["pin5"]) + "' and  b.pin6='" + Convert.ToString(dr["pin6"]) + "' and b.pin7='" + Convert.ToString(dr["pin7"]) + "'  and b.pin8='" + Convert.ToString(dr["pin8"]) + "')", ref dbCommand1));
                                    if (string.Empty == str)
                                    {
                                        rpt3a_flag = 1;
                                    }
                                    else
                                    {
                                        if (true == Convert.ToBoolean(str))
                                        {
                                            rpt3a_flag = 1;
                                        }
                                        else
                                            rpt3a_flag = 0;
                                    }
                                }
                                else
                                    rpt3a_flag = 0;
                                dbTransaction.Commit();
                                connection.Close();
                                #endregion

                                //

                                if (rpt1_flag == 1)
                                    blockfor += "अहवाल क्र. - १ ,";
                                if (rpt3_flag == 1)
                                    blockfor += " अहवाल क्र. - ३ ,";
                                if (rpt4_flag == 1)
                                    blockfor += " अहवाल क्र. - ४ ,";
                                if (rpt5_flag == 1)
                                    blockfor += " अहवाल क्र - ५ ,";
                                if (rpt7_flag == 1)
                                    blockfor += " अहवाल क्र. - ७ ,";
                                if (rpt8_flag == 1)
                                    blockfor += " अहवाल क्र. - ८ ,";
                                if (rpt11_flag == 1)
                                    blockfor += " अहवाल क्र. - ११ ,";
                                if (rpt12_flag == 1)
                                    blockfor += " अहवाल क्र. - १२ ,";
                                if (rpt13_flag == 1)
                                    blockfor += " अहवाल क्र. - १३ ,";

                                //
                                if (rpt15_flag == 1)
                                    blockfor += " अहवाल क्र. - १५ ,";
                                if (rpt18_flag == 1)
                                    blockfor += " अहवाल क्र. - १८ ,";
                                if (rpt19_flag == 1)
                                    blockfor += " अहवाल क्र. - १९ ,";
                                // rpt20_flag = 1;
                                if (rpt20_flag == 1)
                                    blockfor += " अहवाल क्र. - २० ,";
                                if (rpt21_flag == 1)
                                    blockfor += " अहवाल क्र. - २१ ,";
                                if (rpt22_flag == 1)
                                    blockfor += " अहवाल क्र. - २२ ,";
                                if (rpt24_flag == 1)
                                    blockfor += " अहवाल क्र. - २४ ,";
                                if (rpt25_flag == 1)
                                    blockfor += " अहवाल क्र. - २५ ,";
                                if (rpt26_flag == 1)
                                    blockfor += " अहवाल क्र. - २६ ,";
                                if (rpt27_flag == 1)
                                    blockfor += " अहवाल क्र. - २७ ,";

                                if (rpt29_flag == 1)
                                    blockfor += " अहवाल क्र. - २९ ,";
                                if (rpt30_flag == 1)
                                    blockfor += " अहवाल क्र. - ३० ,";
                                if (rpt31_flag == 1)
                                    blockfor += " अहवाल क्र. - ३१ ,";
                                if (rpt33_flag == 1)
                                    blockfor += " अहवाल क्र. - ३३ ,";
                                if (rpt35_flag == 1)
                                    blockfor += " अहवाल क्र. - ३५ ,";

                                if (rpt37_flag == 1)
                                    blockfor += " अहवाल क्र. - ३७ ,";
                                if (rpt41_flag == 1)
                                    blockfor += " अहवाल क्र. - ४१ ,";
                                if (rpt42_flag == 1)
                                    blockfor += " अहवाल क्र. - ४२,";
                                if (rpt43_flag == 1)
                                    blockfor += " अहवाल क्र. - ४३,";
                                if (rpt3a_flag == 1)
                                    blockfor += " अहवाल क्र. - ३अ,";

                                //if (rptExtra8 == 1)
                                //    blockfor += " अतिरिक्त अहवाल क्र. - ८ ,";
                                //if (rptExtra12 == 1)
                                //    blockfor += " अतिरिक्त अहवाल क्र. - १२ ,";
                            }

                            if (blockfor != "")
                            {
                                // return "सदर सर्व्हे क्रमांक  <b> ODC - " + blockfor.Remove(blockfor.Length - 1).ToString() + " </b> मध्ये प्रतिबंधित (Block) आहे. तथापि सदर  सर्व्हे / गट क्रमांक  डिजिटल स्वाक्षरीयुक्त पीडीएफ (DSP) साठी कन्फर्म करता येणार नाही याची नोंद घ्यावी.....!!!!!";
                                //       return "सदर सर्व्हे क्रमांक    ODC - " + blockfor.Remove(blockfor.Length - 1).ToString() + "   मध्ये प्रतिबंधित (Block) आहे. तथापि सदर  सर्व्हे / गट क्रमांक  डिजिटल स्वाक्षरीयुक्त पीडीएफ (DSP) साठी कन्फर्म करता येणार नाही याची नोंद घ्यावी.....!!!!!";
                                return "Attention !!!  सदर सर्व्हे क्रमांक ODC - " + blockfor.Remove(blockfor.Length - 1).ToString() + "   मध्ये प्रतिबंधित (Block) आहे. तथापि सदर  सर्व्हे / गट क्रमांक वितरीत करण्यापूर्वी दर्शविलेल्या त्रुटींचा अहवाल दुरुस्त करून घेणे उचित राहील !!!";

                            }
                            else
                            {
                                return string.Empty;
                            }
                       
                    }
                }
            }



        }

        public DataSet funReturnDataSet(string databaseName, string querystr, ref DbCommand dbCommand)
        {
            DataSet ds = new DataSet();
            NpgsqlDataAdapter sqlAdapter = new NpgsqlDataAdapter();
            dbCommand.CommandText = querystr;
            dbCommand.CommandType = CommandType.Text;
            sqlAdapter.SelectCommand = (NpgsqlCommand)dbCommand;
            sqlAdapter.SelectCommand.Connection = (NpgsqlConnection)dbCommand.Connection;
            sqlAdapter.Fill(ds);
            return ds;
        }

        public DataSet funReturnDataSet(string databaseName, string TableName, string ColValue, string Condition, string Orderby, ref DbCommand dbCommand)
        {
            DataSet ds = new DataSet();
            NpgsqlDataAdapter sqlAdapter = new NpgsqlDataAdapter();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_select";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_order", DbType.String, Orderby);
            sqlAdapter.SelectCommand = (NpgsqlCommand)dbCommand;
            sqlAdapter.SelectCommand.Connection = (NpgsqlConnection)dbCommand.Connection;
            sqlAdapter.Fill(ds);
            dbCommand.Parameters.Clear();
            return ds;
        }


        public DataSet funBindPreviewDetails(string DBName, string SchemaName, string ccode)
        {
            DataSet dsRegDco = new DataSet();
            string sroname = string.Empty;
          //  dsRegDco = this.funReturnDataSet(DBName, "select  a.*,b.mut_name from " + SchemaName + ".tblpreview as a join " + SchemaName + ".mutregister as b on a.ccode=b.ccode and a.mut_no=b.mut_no  where  a.ccode ='" + ccode + "' and a.mut_no in (select distinct mut_no from " + SchemaName + ".mut_kharedi where ccode ='" + ccode + "' and or_code1='4' and ref_no2='No')  order by a.mut_no desc  offset " + (pageIndex - 1) + " * 10 limit 10");
            dsRegDco = this.funReturnDataSet(DBName, "select  a.*,b.mut_name from " + SchemaName + ".tblpreview as a join " + SchemaName + ".mutregister as b on a.ccode=b.ccode and a.mut_no=b.mut_no  where  a.ccode ='" + ccode + "' and a.mut_no in (select distinct mut_no from " + SchemaName + ".mut_kharedi where ccode ='" + ccode + "' and or_code1='4' and ref_no2='No')  order by a.mut_no desc");
                   
            return dsRegDco;
        }


       


        public string funReturnsingleValue(string databaseName, string querystr, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = querystr;
            dbCommand.CommandType = CommandType.Text;
            string k = dbCommand.ExecuteScalar().ToString();
            dbCommand.Parameters.Clear();
            return k;
        }
        public string funReturnsingleValue(string databaseName, string querystr)
        {
            DataBaseHandler handler = new DataBaseHandler(objUser);
            DataSet set = new DataSet();
            DbCommand command = handler.SetCommandText(querystr, CommandType.Text);
            return handler.ExecuteScalarstring(command);
        }
        public DataSet funReturnDataSet(string querystr)
        {
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DataSet set = new DataSet();
            DbCommand command = handler.SetCommandText(querystr, CommandType.Text);
            return handler.FillDataset(command);
        }

        public void funExecuteQuery(string databaseName, string query, ref DbCommand dbCmd)
        {

            dbCmd.CommandText = query;
            dbCmd.CommandType = CommandType.Text;
            dbCmd.ExecuteNonQuery();

        }

        public DataSet funBindRegDocDetails(string DBName, string SchemaName, string ccode, ref GridView grdRegDoc)
        {
            DataSet dsRegDco = new DataSet();
            string sroname = string.Empty;
            dsRegDco = this.funReturnDataSet(DBName, @"select  * from (select  distinct a.loginid as srocode, ''  as  SroName, a.documentnumber ::int,a.docyear::int, to_char(a.entrydate,'dd/MM/yyyy') as  docentrydate ,b.mut_name from " + SchemaName + ".tblinputentry a , rcis_uni.tblarticlemaster b ," + SchemaName + ".mutregister c   where  a.censuscode ='" + ccode + "' and a.articlecode =b.article_code  and a.censuscode=c.ccode  and   a.documentnumber::text=c.ref_no2 union select distinct  a.ref_no1 as srocode , ''  as  SroName, a.ref_no2::int, to_char(a.ref_date2,'yyyy')::int as docyear,to_char(a.ref_date2,'dd/MM/yyyy') as  docentrydate ,a.mut_name  from   " + SchemaName + ".mutregister a , " + SchemaName + ".tblinputentry   as b   where  a.ref_no1 not like '%--%' and  a.ccode ='" + ccode + "'  and   a.ccode=b.censuscode and  ref_no2<>'' and a.mut_type not in (5,25) and  to_char(a.ref_date2,'yyyy')<>b.docyear::text and  a.ref_no2<>b.documentnumber::text   and   Replace(ref_no1,E'\\'','') <>'' and ref_no2<>'revised_flow'  ) as x  group  by srocode,SroName,documentnumber,docyear, docentrydate ,mut_name order by  docyear::int   desc ");
            if (dsRegDco != null && dsRegDco.Tables[0].Rows.Count > 0)
            {

                DataSet ds = new DataSet();

                ds = this.funReturnds("rcis_uni.sromaster", "sromname,srocode", "", "");


                foreach (DataRow dr in dsRegDco.Tables[0].Rows)
                {
                    foreach (DataRow dr1 in ds.Tables[0].Select("srocode=" + dr["srocode"].ToString()))
                    {
                        sroname = Convert.ToString(dr1["sromname"]);
                        if (!string.IsNullOrEmpty(sroname))
                        {
                            dr["SroName"] = sroname;
                        }
                    }
                }
                dsRegDco.Tables[0].AcceptChanges();
                grdRegDoc.DataSource = dsRegDco.Tables[0];
                grdRegDoc.DataBind();

            }
            return dsRegDco;
        }


        public DataSet funBindRegDocDetails_deleted(string DBName, string SchemaName, string ccode, ref GridView grdRegDoc)
        {
            DataSet dsRegDco = new DataSet();
            string sroname = string.Empty;
            dsRegDco = this.funReturnDataSet(DBName, @"select  distinct a.loginid as srocode, ''  as  SroName, a.documentnumber ::int,a.docyear::int, to_char(a.entrydate,'dd/MM/yyyy') as  docentrydate ,b.mut_name from " + SchemaName + ".tblinputentry_audit a , rcis_uni.tblarticlemaster b   where  a.censuscode ='" + ccode + "' and a.articlecode =b.article_code and (docyear,documentnumber,loginid) not in (select  distinct docyear,documentnumber,loginid from " + SchemaName + ".tblinputentry where censuscode ='" + ccode + "')   order by  docyear::int,documentnumber,loginid  desc ");
            if (dsRegDco != null && dsRegDco.Tables[0].Rows.Count > 0)
            {

                DataSet ds = new DataSet();

                ds = this.funReturnds("rcis_uni.sromaster", "sromname,srocode", "", "");


                foreach (DataRow dr in dsRegDco.Tables[0].Rows)
                {
                    foreach (DataRow dr1 in ds.Tables[0].Select("srocode=" + dr["srocode"].ToString()))
                    {
                        sroname = Convert.ToString(dr1["sromname"]);
                        if (!string.IsNullOrEmpty(sroname))
                        {
                            dr["SroName"] = sroname;
                        }
                    }
                }
                dsRegDco.Tables[0].AcceptChanges();
                grdRegDoc.DataSource = dsRegDco.Tables[0];
                grdRegDoc.DataBind();

            }
            return dsRegDco;
        }

        public string funReturnSingleValue(string TableName, string ColValue, string Condition, string Orderby, ref DbCommand dbCommand)
        {
            dbCommand.CommandType = CommandType.StoredProcedure;
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_select";
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_order", DbType.String, Orderby);
            string str = Convert.ToString(dbCommand.ExecuteScalar());
            dbCommand.Parameters.Clear();
            return str;
        }

        # region[-- Static Function --]

        public bool IsValidInput(string type, string input)
        {
            switch (type)
            {
                case "UTF":
                    if (!input.Contains("<") && !input.Contains(">") && !input.Contains("'") && !input.Contains("&") && !input.Contains("\""))
                        return true;
                    else
                        return false;
                    break;
                default:
                    return false;
            }
        }

        public void funDeleteDBRecord_audit(string TableName, string Condition, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete_dum";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            //this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            //this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "DBATOOL");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
        }

        public string funReturnIfExistValue(string databaseName, string schema, string table)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DataSet set = new DataSet();
            string cmdText = "SELECT EXISTS (SELECT 1 FROM   pg_catalog.pg_class c  JOIN   pg_catalog.pg_namespace n ON n.oid = c.relnamespace WHERE  n.nspname = '" + schema + "' AND c.relname = '" + table + "' AND c.relkind = 'r');";
            DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            return handler.ExecuteScalarString(command);
        }

        public void funDeleteRecord(string TableName, string Condition, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            //this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            //this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "DBATOOL");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
        }


        public string funReturnSingleValueLink(string databaseName, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalarstring(command);

            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalarstring(command);
        }

        public string funReturnSingleValue(string databaseName, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalarstring(command);
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R","");

            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalarstring(command);
        }
        public int funReturnSingleValueInt(string TableName, string ColValue, string Condition, string Orderby, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_select";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_order", DbType.String, Orderby);
            int k = Convert.ToInt32(dbCommand.ExecuteScalar());
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funReturnSingleValueInt(string databaseName, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalar(command);
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R","");


            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalar(command);
        }


        public string funReturnUniqueID(string databaseName, string TableName, string ccode)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalar(command);
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");


            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_712_uniqueid", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_ccode", DbType.String, ccode);
           // handler.SetInParameter(command, "@para_lgdcode", DbType.String, lgd_code);

            return handler.ExecuteScalarstring(command);
        }

        public int funReturnSingleValueInt(string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalar(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalar(command);
        }

        public string funReturnSingleValue(string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalarstring(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalarstring(command);
        }

        public void funSetDropDownList1(string databaseName, ref DropDownList ddl, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //set = handler.FillDataset(command);
            //ddl.DataSource = set.Tables[0].DefaultView;
            //ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            //ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            //ddl.DataBind();
            //ddl.Items.Insert(0, "-------Select Item------");
            //ddl.SelectedIndex = 0;
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = handler.FillDataset(command);
            ddl.DataSource = set.Tables[0].DefaultView;
            ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "-------Select Item------");
            ddl.SelectedIndex = 0;
        }

        public DataSet funSetDropDownList(string databaseName, ref DropDownList ddl, string TableName, string ColValue, string Condition, string Orderby, string str)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //set = handler.FillDataset(command);
            //ddl.DataSource = set.Tables[0].DefaultView;
            //ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            //ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            //ddl.DataBind();
            //ddl.Items.Insert(0, "-------Select Item------");
            //ddl.SelectedIndex = 0;
            //return set;

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R","");

            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = handler.FillDataset(command);
            ddl.DataSource = set.Tables[0].DefaultView;
            ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "-------Select Item------");
            ddl.SelectedIndex = 0;
            return set;
        }

        public void funSetDropDownList(string databaseName, ref DropDownList ddl, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //DataSet set = handler.FillDataset(command);
            //ddl.DataSource = set.Tables[0].DefaultView;
            //ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            //ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            //ddl.DataBind();
            //ddl.Items.Insert(0, "-------Select Item------");
            //ddl.SelectedIndex = 0;

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R","");


            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = handler.FillDataset(command);
            ddl.DataSource = set.Tables[0].DefaultView;
            ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "-------Select Item------");
            ddl.SelectedIndex = 0;
        }

        public void funSetDropDownList_reg(string databaseName, ref DropDownList ddl, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //DataSet set = handler.FillDataset(command);
            //ddl.DataSource = set.Tables[0].DefaultView;
            //ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            //ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            //ddl.DataBind();
            //ddl.Items.Insert(0, "-------Select Item------");
            //ddl.SelectedIndex = 0;

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R","");

            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = handler.FillDataset(command);
            DataView ds = set.Tables[0].DefaultView;
            ds.Sort = "mutationno";
            ddl.DataSource = ds.ToTable();
            ddl.DataValueField = ds.ToTable().Columns[0].ColumnName;
            ddl.DataTextField = ds.ToTable().Columns[1].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "-------Select Item------");
            ddl.SelectedIndex = 0;
        }

        public DataSet funReturnDataSet(string databaseName, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.FillDataset(command);
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R","");

            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.FillDataset(command);
        }

        public DataSet funReturnDataSet_M(string databaseName, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.FillDataset(command);            
            DataBaseHandler handler = new DataBaseHandler(objUser);
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.FillDataset(command);
        }



        public DataSet funReturnDataSet_waras(string databaseName, string SchemaName, string ccode, string khata_no, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, DataTable dt)
        {
            DataSet ds_temp = null;
            foreach (DataRow dr in dt.Select("seller_khata_no='" + khata_no + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'"))
            {
                string Condition = "ccode = '" + ccode + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and  pin='" + pin + "' and pin1='" + pin1 + "' and  pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "'  and pin7='" + pin7 + "' and pin8 ='" + pin8 + "' and khata_no='" + khata_no + "' and marked<>'Y' ";
                string ColValue = "round(round(avg(total_area_h),4),4),round(avg(assessment),2),avg(anne),avg(pai),round(avg(potkharaba),4)";
                objUser.district_code = objUser.district_code + "R";
                DataBaseHandler handler = new DataBaseHandler(objUser);
                objUser.district_code = objUser.district_code.Replace("R", "");
                DbCommand command = handler.SetCommandText(SchemaName + ".sp_select", CommandType.StoredProcedure);
                handler.SetInParameter(command, "@para_table_name", DbType.String, SchemaName + ".Form7_khata");
                handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
                handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
                handler.SetInParameter(command, "@para_order", DbType.String, "");
                DataSet ds = handler.FillDataset(command);

                if (ds_temp == null || ds_temp.Tables[0].Rows.Count == 0)
                {
                    ds_temp = ds;
                }
                else
                {
                    foreach (DataRow dr2 in ds.Tables[0].Rows)
                    {
                        DataRow dr1 = ds_temp.Tables[0].NewRow();
                        dr1[0] = dr2[0];
                        dr1[1] = dr2[1];
                        dr1[2] = dr2[2];
                        dr1[3] = dr2[3];
                        dr1[4] = dr2[4];
                        ds_temp.Tables[0].Rows.Add(dr1);
                    }
                    ds_temp.AcceptChanges();
                }

            }

            return ds_temp;
        }

        public DataSet funReturnDataSet_waras_reg(string databaseName, string SchemaName, string ccode, string khata_no, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, DataTable dt)
        {
            DataSet ds_temp = null;
            foreach (DataRow dr in dt.Select("khata_no='" + khata_no + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'"))
            {
                string Condition = "ccode = '" + ccode + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and  pin='" + pin + "' and pin1='" + pin1 + "' and  pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "'  and pin7='" + pin7 + "' and pin8 ='" + pin8 + "' and khata_no='" + khata_no + "' and marked<>'Y' ";
                string ColValue = "COALESCE(round(avg(total_area_h),4),0),COALESCE(round(avg(assessment),2),0),COALESCE(avg(anne),0),COALESCE(avg(pai),0),COALESCE(round(avg(potkharaba),4),0)";
                objUser.district_code = objUser.district_code + "R";
                DataBaseHandler handler = new DataBaseHandler(objUser);
                objUser.district_code = objUser.district_code.Replace("R","");
                DbCommand command = handler.SetCommandText(SchemaName + ".sp_select", CommandType.StoredProcedure);
                handler.SetInParameter(command, "@para_table_name", DbType.String, SchemaName + ".Form7_khata");
                handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
                handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
                handler.SetInParameter(command, "@para_order", DbType.String, "");
                DataSet ds = handler.FillDataset(command);

                if (ds_temp == null || ds_temp.Tables[0].Rows.Count == 0)
                {
                    ds_temp = ds;
                }
                else
                {
                    foreach (DataRow dr2 in ds.Tables[0].Rows)
                    {
                        DataRow dr1 = ds_temp.Tables[0].NewRow();
                        dr1[0] = dr2[0];
                        dr1[1] = dr2[1];
                        dr1[2] = dr2[2];
                        dr1[3] = dr2[3];
                        dr1[4] = dr2[4];
                        ds_temp.Tables[0].Rows.Add(dr1);
                    }
                    ds_temp.AcceptChanges();
                }

            }

            return ds_temp;
        }

        public DataSet funReturnds(string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.FillDataset(command);

            DataBaseHandler dbHandler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = dbHandler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            dbHandler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            dbHandler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            dbHandler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return dbHandler.FillDataset(command);
        }



        public DataSet funReturnDataSet(string databaseName, string querystr)
        {
            DataBaseHandler handler = new DataBaseHandler(objUser);
            DataSet set = new DataSet();
            DbCommand command = handler.SetCommandText(querystr, CommandType.Text);
            return handler.FillDataset(command);
        }

        // Commented for Ulpin on 25/07/2022
        //new change added notice_code,mut_date,fullname
        public DataSet FillGridViewCircle(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date,mk.table_name"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2 ) and mk.table_name<>'Correct' and or_code4 <> 5 and  "
                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
                               + " order by mk.mut_no,mk.or_code4 desc) as temp";
            // +" order by mk.or_code4 desc,m.isobjection NULLS LAST,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp";// offset " + (pageIndex * pageSize) + " limit " + pageSize;

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }


            return dsMaster;
            //grv.DataSource = dsMaster;
            //grv.DataBind();

            //if (dsMaster.Tables[0].Rows.Count > 0)
            //{
            //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            //}
            //else
            //{
            //    return 0;
            //}

        }

        //28-07-2022 not working on live database 
        //new change added notice_code,mut_date,fullname
//        public DataSet FillGridViewCircle(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
//        {
//            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
//+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
//+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
//+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
//+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,u.ulpin_string,i.ulpin_string as ulpin_inactive ,u.parent_ulpin,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date,mk.table_name"

//                                + " from  " + schemaname + ".mut_kharedi mk "
//                                + " left join  " + schemaname + ".tblulpin u on mk.ccode=u.ccode and mk.pin=u.pin and mk.pin1=u.pin1 and mk.pin2=u.pin2 and mk.pin3=u.pin3 and mk.pin4=u.pin4 and mk.pin5=u.pin5 and mk.pin6=u.pin6 and mk.pin7=u.pin7 and mk.pin8=u.pin8  "
//                                + " left join  " + schemaname + ".tblulpin_inactive i on mk.ccode=i.ccode and mk.pin=i.pin and mk.pin1=i.pin1 and mk.pin2=i.pin2 and mk.pin3=i.pin3 and mk.pin4=i.pin4 and mk.pin5=i.pin5 and mk.pin6=i.pin6 and mk.pin7=i.pin7 and mk.pin8=i.pin8 "
//                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
//                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
//                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2 ) and mk.table_name<>'Correct' and or_code4 <> 5 and  "
//                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
//                               + " order by mk.mut_no,mk.or_code4 desc) as temp";
//            // +" order by mk.or_code4 desc,m.isobjection NULLS LAST,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp";// offset " + (pageIndex * pageSize) + " limit " + pageSize;

//            objUser.district_code = objUser.district_code + "R";
//            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
//            objUser.district_code = objUser.district_code.Replace("R", "");
//            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

//            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
//            if (ds != null)
//            { dsMaster.Merge(ds); }


//            return dsMaster;
//            //grv.DataSource = dsMaster;
//            //grv.DataBind();

//            //if (dsMaster.Tables[0].Rows.Count > 0)
//            //{
//            //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
//            //}
//            //else
//            //{
//            //    return 0;
//            //}

//        }


        public DataSet FillGridViewCircle_fifo(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date,mk.table_name"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                              //29-12-2023
                                // + " where m.ccode='" + ccode + "' and m.mut_no  in  (select  distinct mut_no from "+schemaname+".mut_deal where ccode='"+ccode+"') and  m.mut_status_code =1 and (or_code4 = 0 or or_code4 = 1) and  "
                               + " where m.ccode='" + ccode + "' and  m.mut_status_code =1 and (or_code4 = 0 or or_code4 = 1) and  "
                              
                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
                               + " order by mk.mut_no,mk.or_code4 desc) as temp";
            // +" order by mk.or_code4 desc,m.isobjection NULLS LAST,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp";// offset " + (pageIndex * pageSize) + " limit " + pageSize;

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }


            return dsMaster;
            //grv.DataSource = dsMaster;
            //grv.DataBind();

            //if (dsMaster.Tables[0].Rows.Count > 0)
            //{
            //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            //}
            //else
            //{
            //    return 0;
            //}

        }


       

        public DataSet FillGridViewCircle_cancel(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and m.mut_status_code = 0 and (or_code4 = 0 or or_code4 = 1 ) and  "
                               + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
                               + " order by mk.mut_no,mk.or_code4 ) as temp";// offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }


            return dsMaster;
            //grv.DataSource = dsMaster;
            //grv.DataBind();

            //if (dsMaster.Tables[0].Rows.Count > 0)
            //{
            //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            //}
            //else
            //{
            //    return 0;
            //}

        }


        //        public int FillGridViewCircle_AvailableForCertification(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        //        {
        //            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
        //+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
        //+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
        //+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
        //+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

        //                                + " from  " + schemaname + ".mut_kharedi mk "
        //                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"

        //                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
        //                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 and m.notice_issue_date is not null and ((current_date+1)-m.notice_issue_date)>15 and m.notice_code<>0 and (mk.ref_no2<>'No' or mk.ref_no2 is null)"
        //                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
        //            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
        //            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

        //            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
        //            if (ds != null)
        //            { dsMaster.Merge(ds); }

        //            grv.DataSource = dsMaster;
        //            grv.DataBind();

        //            if (dsMaster.Tables[0].Rows.Count > 0)
        //            {

        //                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
        //            }
        //            else
        //            {
        //                return 0;
        //            }


        //        }

        //        public int FillGridViewCircle_Certified(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        //        {
        //            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
        //+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
        //+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
        //+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
        //+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

        //                                + " from  " + schemaname + ".mut_kharedi mk "
        //                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


        //                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and  or_code4 = 2 and  "
        //                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
        //                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
        //            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
        //            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

        //            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
        //            if (ds != null)
        //            { dsMaster.Merge(ds); }
        //            grv.DataSource = dsMaster;
        //            grv.DataBind();


        //            if (dsMaster.Tables[0].Rows.Count > 0)
        //            {
        //                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
        //            }
        //            else
        //            {
        //                return 0;
        //            }

        //        }

        //        public int FillGridViewCircle_UnMature(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        //        {
        //            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
        //+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
        //+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
        //+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
        //+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

        //                                + " from  " + schemaname + ".mut_kharedi mk "
        //                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


        //                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
        //                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 and m.notice_issue_date is not null and ((current_date+1)-m.notice_issue_date)<15 and m.notice_code<>0"
        //                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
        //            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
        //            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

        //            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
        //            if (ds != null)
        //            { dsMaster.Merge(ds); }
        //            grv.DataSource = dsMaster;
        //            grv.DataBind();

        //            if (dsMaster.Tables[0].Rows.Count > 0)
        //            {

        //                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
        //            }
        //            else
        //            {
        //                return 0;
        //            }

        //        }

        //        public int FillGridViewCircle_NoticeNotGenerated(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        //        {
        //            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
        //+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
        //+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
        //+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
        //+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

        //                                + " from  " + schemaname + ".mut_kharedi mk "
        //                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


        //                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
        //                               + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
        //                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
        //            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
        //            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

        //            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
        //            if (ds != null)
        //            { dsMaster.Merge(ds); }
        //            grv.DataSource = dsMaster;
        //            grv.DataBind();


        //            if (dsMaster.Tables[0].Rows.Count > 0)
        //            {

        //                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
        //            }
        //            else
        //            {
        //                return 0;
        //            }

        //        }

        //        public int FillGridViewCircle_NoticeNotServed(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        //        {
        //            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
        //+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
        //+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
        //+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
        //+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

        //                                + " from  " + schemaname + ".mut_kharedi mk "
        //                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


        //                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
        //                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50  and m.notice_issue_date is null"
        //                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
        //            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
        //            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

        //            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
        //            if (ds != null)
        //            { dsMaster.Merge(ds); }
        //            grv.DataSource = dsMaster;
        //            grv.DataBind();


        //            if (dsMaster.Tables[0].Rows.Count > 0)
        //            {
        //                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
        //            }
        //            else
        //            {
        //                return 0;
        //            }

        //        }

        //        public int FillGridViewCircle_Objection(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        //        {
        //            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
        //+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
        //+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
        //+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
        //+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

        //                                + " from  " + schemaname + ".mut_kharedi mk "
        //                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


        //                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
        //                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 and m.isobjection=true"
        //                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
        //            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
        //            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

        //            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
        //            if (ds != null)
        //            { dsMaster.Merge(ds); }
        //            grv.DataSource = dsMaster;
        //            grv.DataBind();

        //            if (dsMaster.Tables[0].Rows.Count > 0)
        //            {
        //                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
        //            }
        //            else
        //            {
        //                return 0;
        //            }

        //        }


        //        public int FillGridViewCircle_ObjectionNotGiven(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        //        {
        //            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
        //+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
        //+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
        //+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
        //+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

        //                                + " from  " + schemaname + ".mut_kharedi mk "
        //                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


        //                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
        //                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 and m.notice_issue_date is not null and m.notice_code=0"
        //                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
        //            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
        //            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

        //            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
        //            if (ds != null)
        //            { dsMaster.Merge(ds); }
        //            grv.DataSource = dsMaster;
        //            grv.DataBind();


        //            if (dsMaster.Tables[0].Rows.Count > 0)
        //            {

        //                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
        //            }
        //            else
        //            {
        //                return 0;
        //            }

        //        }

        public int FillGridViewCircle_PreviewFailed(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and mk.ref_no2='No'"
                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }
            grv.DataSource = dsMaster;
            grv.DataBind();


            if (dsMaster.Tables[0].Rows.Count > 0)
            {

                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            }
            else
            {
                return 0;
            }

        }




        public int FillGridViewCircleBind(string databasname, string schemaname, string sevarth_id, string ccode, string ddlval, DataSet ds, ref GridView grd, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>''"
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date,mk.table_name"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"



                                + " where m.ccode='" + ccode + "' and mk.mut_no='" + ddlval + "'  and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2) and or_code4 <> 5 and mk.table_name<>'Correct' and "
                               + "  m.mut_type<>100 and  m.mut_type<>101 and  m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50"
                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }

            grd.DataSource = dsMaster;
            grd.DataBind();

            if (dsMaster.Tables[0].Rows.Count > 0)
            {

                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            }
            else
            {
                return 0;
            }

        }

        //Commented For Ulpin on 25-07-2022
        public int FillGridViewCircleBindMultipleMutationCertification(string databasname, string schemaname, string sevarth_id, string ccode, ref GridView grd, string ddlval, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>''"
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>''"
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY') as notice_inti_date,mk.table_name"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and mk.mut_no='" + ddlval + "'  and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2) and or_code4 <>5 and mk.table_name<>'Correct' and  "
                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50"
                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);

            grd.DataSource = dsMaster;
            grd.DataBind();

            if (dsMaster.Tables[0].Rows.Count > 0)
            {

                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            }
            else
            {
                return 0;
            }

        }

        //commented on 28-07-2022 not working on live database
//        public int FillGridViewCircleBindMultipleMutationCertification(string databasname, string schemaname, string sevarth_id, string ccode, ref GridView grd, string ddlval, int pageIndex, int pageSize)
//        {
//            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
//+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>''"
//+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>''"
//+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
//+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,u.ulpin_string,i.ulpin_string as ulpin_inactive ,u.parent_ulpin,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY') as notice_inti_date,mk.table_name"

//                                + " from  " + schemaname + ".mut_kharedi mk "
//                                + " left join  " + schemaname + ".tblulpin u on mk.ccode=u.ccode and mk.pin=u.pin and mk.pin1=u.pin1 and mk.pin2=u.pin2 and mk.pin3=u.pin3 and mk.pin4=u.pin4 and mk.pin5=u.pin5 and mk.pin6=u.pin6 and mk.pin7=u.pin7 and mk.pin8=u.pin8  "
//                                + " left join  " + schemaname + ".tblulpin_inactive i on mk.ccode=i.ccode and mk.pin=i.pin and mk.pin1=i.pin1 and mk.pin2=i.pin2 and mk.pin3=i.pin3 and mk.pin4=i.pin4 and mk.pin5=i.pin5 and mk.pin6=i.pin6 and mk.pin7=i.pin7 and mk.pin8=i.pin8 "
//                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
//                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
//                                + " where m.ccode='" + ccode + "' and mk.mut_no='" + ddlval + "'  and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2) and or_code4 <>5 and mk.table_name<>'Correct' and  "
//                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50"
//                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
//            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
//            objUser.district_code = objUser.district_code + "R";
//            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
//            objUser.district_code = objUser.district_code.Replace("R", "");
//            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

//            DataSet dsMaster = dbHandler.FillDataset(dbCmd);

//            grd.DataSource = dsMaster;
//            grd.DataBind();

//            if (dsMaster.Tables[0].Rows.Count > 0)
//            {

//                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
//            }
//            else
//            {
//                return 0;
//            }

//        }


        public DataSet FillGridViewTalathi(string databasname, string schemaname, ref GridView grv, string sevarth_id, string ccode, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END)  ||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,m.notice_code,m.table_name,(CASE WHEN m.notice_board_date is null THEN '0' else '1' END) as circle_remark,mk.ref_no2,abs((current_date+1)-m.notice_issue_date) as days_left,mk.or_code4,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date,current_date-mut_date::date as pending_days"

                                  + " from  " + schemaname + ".mut_kharedi mk "
                                  + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                  + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"

                                  + " where m.ccode='" + ccode + "' and m.mut_status_code = 1 and (mk.or_code4=0 or mk.or_code4=1) and  "
                                 + " m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and mk.ref_no2 not in ('DataChanged_PreviewRejected','PreviewConfirmByTalathi')"
                                 + " order by m.notice_code,m.notice_issue_date NULLS FIRST,mk.ref_no2, mk.mut_no) as temp ";//offset " + (pageIndex * pageSize) + " limit " + pageSize;
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);

            return dsMaster;
            //grv.DataSource = dsMaster;
            //grv.DataBind();

            //if (dsMaster.Tables[0].Rows.Count > 0)
            //{

            //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            //}
            //else
            //{
            //    return 0;
            //}

        }

        ////commented on 25-03-2022 to stop long running queries
        //public DataSet FillGridViewTalathi_rejected(string databasname, string schemaname, ref GridView grv, string sevarth_id, string ccode, int pageIndex, int pageSize)
        //{
        //    string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END)  ||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,m.notice_code,m.table_name,(CASE WHEN m.notice_board_date is null THEN '0' else '1' END) as circle_remark,mk.ref_no2,abs((current_date+1)-m.notice_issue_date) as days_left,mk.or_code4,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date"

        //                          + " from  " + schemaname + ".mut_kharedi mk "
        //                          + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                          + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
        //                           + " join " + schemaname + ".preview_comments pc on mk.ccode=pc.ccode and mk.mut_no=pc.mut_no and mk.pin=pc.pin and mk.pin=pc.pin and mk.pin1=pc.pin1 and mk.pin2=pc.pin2 and mk.pin3=pc.pin3 and mk.pin4=pc.pin4 and mk.pin5=pc.pin5 and mk.pin6=pc.pin6 and mk.pin7=pc.pin7 and mk.pin8=pc.pin8"
        //                          + " where m.ccode='" + ccode + "' and m.mut_status_code = 1 and (mk.or_code4=0 or mk.or_code4=1) and  "
        //                         + " m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115 and m.mut_type<>117  and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and (mk.ref_no2 in ('DataChanged_PreviewRejected','PreviewConfirmByTalathi') or pc.datachangedcase<>'')"
        //                         + " order by m.notice_code,m.notice_issue_date NULLS FIRST,mk.ref_no2, mk.mut_no) as temp ";//offset " + (pageIndex * pageSize) + " limit " + pageSize;
        //    objUser.district_code = objUser.district_code + "R";
        //    DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //    objUser.district_code = objUser.district_code.Replace("R", "");
        //    DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

        //    DataSet dsMaster = dbHandler.FillDataset(dbCmd);

        //    return dsMaster;
        //    //grv.DataSource = dsMaster;
        //    //grv.DataBind();

        //    //if (dsMaster.Tables[0].Rows.Count > 0)
        //    //{

        //    //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
        //    //}
        //    //else
        //    //{
        //    //    return 0;
        //    //}

        //}

        //public DataSet FillGridViewCircleNew(string databasname, string schemaname, string sevarth_id, string ccode, DataSet ds)
        //{
        //    string command = "select DISTINCT mk.mut_no"

        //                        + " from  " + schemaname + ".mut_kharedi mk "
        //                        + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                        + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
        //                        + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2)  and or_code4 <>5 and mk.table_name<>'Correct' and  "
        //                       + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130  and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50;";

        //    //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
        //    objUser.district_code = objUser.district_code + "R";
        //    DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //    objUser.district_code = objUser.district_code.Replace("R", "");

        //    DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
        //    dbHandler.SetInParameter(dbCmd, "@sevarthid", DbType.String, sevarth_id);

        //    DataSet dsMaster = dbHandler.FillDataset(dbCmd);
        //    if (ds != null)
        //    { dsMaster.Merge(ds); }

        //    return dsMaster;

        //}


        public DataSet FillGridViewCircleNew(string databasname, string schemaname, string sevarth_id, string ccode, DataSet ds)
        {
            string command = "select DISTINCT mk.mut_no"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2)  and or_code4 <>5 and mk.table_name<>'Correct' and  "
                               + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130   and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>52 and m.mut_type<>50 and mut_type not in (100,101,102,103,104,105,106,107,108,109,110,111,112,113,114,115,117,119,120,121,122,125,127);";

            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
            dbHandler.SetInParameter(dbCmd, "@sevarthid", DbType.String, sevarth_id);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }

            return dsMaster;

        }

        public int funReturnTotalPendingMutationsCount(string databasname, string schemaname, string ccode)
        {
            string command = "select Count(distinct mk.mut_no||mk.pin||mk.pin1||mk.pin2||mk.pin3||mk.pin4||mk.pin5||mk.pin6||mk.pin7||mk.pin8)"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2)  and or_code4 <>5 and mk.table_name<>'Correct' and  "
                               + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130   and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>52 and m.mut_type<>50 and mut_type not in (100,101,102,103,104,105,106,107,108,109,110,111,112,113,114,115,117,118,119,120,121,122,124,125,127);";

            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
            return dbHandler.ExecuteScalar(dbCmd); 

        }
          public DataSet FillGridViewCircle_FIFOSkip(string databasname, string schemaname, string sevarth_id, string ccode, DataSet ds)
        {
            string command = "select DISTINCT mk.mut_no"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and m.mut_no>v.pending_mut_no_cnt and m.mut_status_code=1 and  (or_code4='0' or or_code4='1') and ((notice_issue_date is not null and current_date-notice_issue_date>15 and isobjection='false') or ((mut_type>50 and mk.mut_no not in (61,62,65,66)) or mut_type in (6,29) or mut_name='न्यायालय आदेश'  or mut_name='आदेशाने क्षेत्र दुरूस्ती'  or mut_name='बिनशेती  आदेश ( NA)'));";

            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
            dbHandler.SetInParameter(dbCmd, "@sevarthid", DbType.String, sevarth_id);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }

            return dsMaster;

        }


      
        public DataSet FillGridViewCircleMultipleSurveyCerification(string databasname, string schemaname, string sevarth_id, string ccode)
        {
            string command = "select DISTINCT mk.mut_no"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2) and  "
                               + " m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115 and m.mut_type<>117  and m.mut_type<>120  and m.mut_type<>129  and m.mut_type<>130  and m.mut_type<>129  and m.mut_type<>130 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and ( m.mut_type in (2,3,5,53,57)  or ( (trim(m.mut_name)  in ('बोजा','इकरार','तारण','गहाण खत','आदेशाने जुन्या खात्यात नाव समाविष्ट करणे ') and mk.ref_no1='M' )));";

            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");

            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
            dbHandler.SetInParameter(dbCmd, "@sevarthid", DbType.String, sevarth_id);
            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            return dsMaster;

        }

        public DataSet funSetGridList(string databaseName, ref GridView gdv, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //set = handler.FillDataset(command);
            //if (set.Tables[0] != null && set.Tables[0].Rows.Count > 0)
            //{
            //    gdv.DataSource = set.Tables[0].DefaultView;
            //    gdv.DataBind();
            //}
            //return set;

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R","");

            DbCommand command = dbHandler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            dbHandler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            dbHandler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            dbHandler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = dbHandler.FillDataset(command);
            gdv.DataSource = set.Tables[0].DefaultView;
            gdv.DataBind();
            return set;
        }

        public DataSet get712DS(string databaseName, string schemaName, string sessionid, string surveyno)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            DbCommand dbCmd = dbHandler.SetCommandText(schemaName + ".spget712ds1", CommandType.StoredProcedure);
            dbHandler.SetInParameter(dbCmd, "@sessionid", DbType.String, sessionid);
            dbHandler.SetInParameter(dbCmd, "@serveno", DbType.String, surveyno);
            DataSet ds712 = dbHandler.FillDataset(dbCmd);
            return ds712;
        }

        public void SetInParameter(DbCommand Cmd, string Name, DbType type, object value)
        {
            NpgsqlParameter para = new NpgsqlParameter();
            para.ParameterName = Name;
            para.Direction = ParameterDirection.Input;
            para.DbType = type;
            para.Value = value;
            Cmd.Parameters.Add(para);
        }

        public void SetOutParameter(DbCommand Cmd, string Name, DbType type, int size)
        {
            NpgsqlParameter para = new NpgsqlParameter();
            para.ParameterName = Name;
            para.Direction = ParameterDirection.Output;
            para.DbType = type;
            para.Size = size;
            Cmd.Parameters.Add(para);
        }

        # endregion

        #region [--- Dynamic Function ---]

        public void funUpdatePassword(string databaseName, string tableName, string oldPass, string newPass, string userId, ref Label lblerror)
        {
            //DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //string CommandText3 = "update " + tableName + " set password='" + newPass + "' where username='" + userId + "' and password='" + oldPass + "';";
            //DbCommand dbCmd3 = dbHandler.SetCommandText(CommandText3, CommandType.Text);
            //int x = dbHandler.ExecuteNonQuery(dbCmd3);
            string SetCol = "password='" + newPass + "'";
            string Condition = "username='" + userId + "' and password='" + oldPass + "'";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            DbCommand dbCmd3 = dbHandler.SetCommandText(tableName.Split('.')[0].ToString() + ".sp_update", CommandType.StoredProcedure);
            dbHandler.SetInParameter(dbCmd3, "@para_table_name", DbType.String, tableName);
            dbHandler.SetInParameter(dbCmd3, "@para_set_column", DbType.String, SetCol);
            dbHandler.SetInParameter(dbCmd3, "@para_condition_column", DbType.String, Condition);
            dbHandler.SetOutParameter(dbCmd3, "@para_id", DbType.Int32, 0);
            int x = dbHandler.ExecuteNonQuery(dbCmd3);

            if (x > 0)
                lblerror.Text = "Paswword Updated";
            else
                lblerror.Text = "Password Not Changed";
        }

        public void funUpdateValue(string TableName, string SetCol, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //int k = handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_update", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, SetCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
        }

        public void funUpdateValueDSP(string TableName, string SetCol, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //int k = handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler("LinkageDSP Connection String");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_update", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, SetCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
        }

      

        public int funDeleteRecord(string TableName, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //string query = "Delete from " + TableName + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);

            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_delete", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }


        public int funUpdateValue1(string databaseName, string TableName, string SetCol, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //int k = handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler(objUser);
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, SetCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }
        public int funUpdateValue(string databaseName, string TableName, string SetCol, string Condition, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funUpdateValue(string databaseName, string schema_name, string TableName, string SetCol, string Condition, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = schema_name + ".sp_update";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funUpdateValueSevarthID(string databaseName, string TableName, string SetCol, string Condition, string loginid, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


        public int funUpdateValue(string databaseName, string schema_name, string TableName, string SetCol, string Condition)
        {
            DataBaseHandler handler = new DataBaseHandler(objUser);
            DbCommand dbCommand = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update", CommandType.StoredProcedure);

            dbCommand.CommandText = schema_name + ".sp_update";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(dbCommand);
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funUpdateValueDSP(string databaseName, string TableName, string SetCol, string Condition)
        {
            objUser.district_code = objUser.district_code + "_dsp";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("_dsp", "");
            DbCommand dbCommand = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update", CommandType.StoredProcedure);

            //dbCommand.CommandText = schema_name + ".sp_update";
           // dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(dbCommand);
            dbCommand.Parameters.Clear();
            return k;
        }

       
        public int funUpdateValueSevarthID(string databaseName, string TableName, string SetCol, string Condition, string loginid)
        {
            DataBaseHandler handler = new DataBaseHandler(objUser);
            DbCommand dbCommand = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update_em", CommandType.StoredProcedure);

            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(dbCommand);
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funUpdateValue_verify(string databaseName, string TableName, string SetCol, string Condition, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }



        public int funUpdateValueNewCondSevarthID(string databaseName, string TableName, string SetCol, string Condition, string newCondition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em_wnew_cond";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_new_cond", DbType.String, newCondition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funInserSingleValueSevarthID(string databaseName, string TableName, string ColName, string ColValue, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


      

        public int funInserSingleValueSevarthID_verify(string databaseName, string TableName, string ColName, string ColValue, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);

            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funPopulateValue(string Sch_name, string To_TableName, string To_ColName, string From_ColName, string CondValue, string From_TableName, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = Sch_name + ".sp_populate";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_to_table_name", DbType.String, To_TableName);
            if (To_ColName != "")
                this.SetInParameter(dbCommand, "@para_to_column_name", DbType.String, To_ColName);
            else
                this.SetInParameter(dbCommand, "@para_to_column_name", DbType.String, "");
            if (From_ColName != "")
                this.SetInParameter(dbCommand, "@para_from_column_name", DbType.String, From_ColName);
            else
                this.SetInParameter(dbCommand, "@para_from_column_name", DbType.String, "");
            if (CondValue != "")
                this.SetInParameter(dbCommand, "@para_cond_value", DbType.String, CondValue);
            else
                this.SetInParameter(dbCommand, "@para_cond_value", DbType.String, "");
            this.SetInParameter(dbCommand, "@para_from_table_name", DbType.String, From_TableName);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funPopulateValueSevarthID(string Sch_name, string To_TableName, string To_ColName, string From_ColName, string CondValue, string From_TableName, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = Sch_name + ".sp_populate_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_to_table_name", DbType.String, To_TableName);
            if (To_ColName != "")
                this.SetInParameter(dbCommand, "@para_to_column_name", DbType.String, To_ColName);
            else
                this.SetInParameter(dbCommand, "@para_to_column_name", DbType.String, "");
            if (From_ColName != "")
                this.SetInParameter(dbCommand, "@para_from_column_name", DbType.String, From_ColName);
            else
                this.SetInParameter(dbCommand, "@para_from_column_name", DbType.String, "");
            if (CondValue != "")
                this.SetInParameter(dbCommand, "@para_cond_value", DbType.String, CondValue);
            else
                this.SetInParameter(dbCommand, "@para_cond_value", DbType.String, "");
            this.SetInParameter(dbCommand, "@para_from_table_name", DbType.String, From_TableName);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funInserSingleRecord(string TableName, string ColName, string ColValue)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColName);
            handler.SetInParameter(command, "@para_column_value", DbType.String, ColValue);
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }
        ////using dbtransacton
        public int funInserSingleRecord(string TableName, string ColName, string ColValue, ref DbCommand dbCommand)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColName);
            handler.SetInParameter(command, "@para_column_value", DbType.String, ColValue);
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }
        public int funInserSingleValue(string databaseName, string TableName, string ColName, string ColValue, ref DbCommand dbCommand)
        {
            //string query = "";
            //if(ColName!="")
            // query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //else
            // query = "Insert into " + TableName + "(" + ColValue + ");";

            //dbCommand.CommandText = query;
            //return dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funInserSingleValue(string databaseName, string schemaname,string TableName, string ColName, string ColValue, ref DbCommand dbCommand)
        {
            //string query = "";
            //if(ColName!="")
            // query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //else
            // query = "Insert into " + TableName + "(" + ColValue + ");";

            //dbCommand.CommandText = query;
            //return dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = schemaname + ".sp_insert";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


        public int funInserSingleValue1(string databaseName, string schema, string TableName, string ColName, string ColValue, ref DbCommand dbCommand)
        {
            //string query = "";
            //if(ColName!="")
            // query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //else
            // query = "Insert into " + TableName + "(" + ColValue + ");";

            //dbCommand.CommandText = query;
            //return dbCommand.ExecuteNonQuery();

            dbCommand.CommandText = schema + ".sp_insertror";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


        public int funInserSingleRecord(string databaseName, string TableName, string ColName, string ColValue)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //string query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler(objUser);

            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, ColName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, ColValue);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }

        public int funInserSingleRecord_dsp(string databaseName, string schemaname,string TableName, string ColName, string ColValue)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //string query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);
            objUser.district_code = objUser.district_code + "_dsp";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("_dsp", "");

            DbCommand command = handler.SetCommandText(schemaname + ".sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, ColName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, ColValue);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }

        public int funInsertError(string databaseName, string schema, string login_id, string form_name, string timestamp, string error_code, string error_dtls)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //string query = "insert into rcis_uni.error_details (login_id,form_name,date_time,error_code,error_dtls) values('" + login_id + "','" + form_name + "','" + timestamp + "','" + error_code + "','" + error_dtls + "');";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);

            DataBaseHandler handler = new DataBaseHandler(objUser);
            string ColName = "login_id,form_name,date_time,error_code,error_dtls";
            string ColValue = "'" + login_id + "','" + form_name + "','" + timestamp + "','" + error_code + "','" + error_dtls + "'";
            DbCommand command = handler.SetCommandText(schema + ".sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, "rcis_uni.error_details");
            handler.SetInParameter(command, "@para_set_column", DbType.String, ColName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, ColValue);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }

        public string funInsertErrorstr(string databaseName, string schema, string login_id, string form_name, string timestamp, string error_code, string error_dtls)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //string query = "insert into rcis_uni.error_details (login_id,form_name,date_time,error_code,error_dtls) values('" + login_id + "','" + form_name + "','" + timestamp + "','" + error_code + "','" + error_dtls + "');select error_mar from rcis_uni.error_master where error_code='" + error_code + "'";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteScalarstring(command);

            DataBaseHandler handler = new DataBaseHandler(objUser);
            string ColName = "login_id,form_name,date_time,error_code,error_dtls";
            string ColValue = "'" + login_id + "','" + form_name + "','" + timestamp + "','" + error_code + "','" + error_dtls + "');select error_mar from rcis_uni.error_master where error_code='" + error_code + "'";
            DbCommand command = handler.SetCommandText(schema + ".sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, "rcis_uni.error_details");
            handler.SetInParameter(command, "@para_set_column", DbType.String, ColName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, ColValue);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            string str = Convert.ToString(handler.ExecuteNonQuery(command));
            return str;
        }

        public int funDeleteRecord(string databaseName, string TableName, string Condition, ref DbCommand dbCommand)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //string query = "Delete from " + TableName + " where " + Condition + ";";
            //dbCommand.CommandText = query;
            //return dbCommand.ExecuteNonQuery();

            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funDeleteRecordSevarthID(string databaseName, string TableName, string Condition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        //public int funDeleteRecord(string databaseName, string TableName, string Condition,  ref DbCommand dbCommand)
        //{
        //    dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete";
        //    dbCommand.CommandType = CommandType.StoredProcedure;
        //    this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
        //    this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
        //    this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);          
        //    int k = dbCommand.ExecuteNonQuery();
        //    dbCommand.Parameters.Clear();
        //    return k;
        //}

        public int funDeleteRecord(string databaseName, string TableName, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //string query = "Delete from " + TableName + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);

            DataBaseHandler handler = new DataBaseHandler(objUser);
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_delete", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }

        #endregion

        public DataSet funReturnDataSet(string databaseName, string schema, string TableName, string ColValue, string Condition, string Orderby)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R","");

            DbCommand command = handler.SetCommandText(schema + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.FillDataset(command);
        }

        public int funSelectInsertSingleValue(string databaseName, string TableName, string InsertColName, string SelectColName, string Condition, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_select_insert";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_insert_column_name", DbType.String, InsertColName);
            this.SetInParameter(dbCommand, "@para_select_column_name", DbType.String, SelectColName);
            if (Condition != "")
                this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, Condition);
            else
                this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, "");

            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funSelectInsertSingleValueSevarthID(string databaseName, string TableName, string InsertColName, string SelectColName, string Condition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_select_insert_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_insert_column_name", DbType.String, InsertColName);
            this.SetInParameter(dbCommand, "@para_select_column_name", DbType.String, SelectColName);
            if (Condition != "")
                this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, Condition);
            else
                this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, "");
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");

            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


        public int funUpdateValue1SevarthID(string databaseName, string TableName, string SetCol, string loginid, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //int k = handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler(objUser);
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update_em", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, SetCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
            return k;
            command.Parameters.Clear();
        }

        public int InsertFormzpgp(string DataBasename, string schemaname, decimal zp_rate, decimal vp_rate)
        {

            string cmdText1 = "update " + schemaname + ".m_village_census set zp_rate=" + zp_rate + ", vp_rate=" + vp_rate;
            DataBaseHandler handler1 = new DataBaseHandler(objUser);
            DbCommand command1 = handler1.SetCommandText(cmdText1, CommandType.Text);
            int i = handler1.ExecuteNonQuery(command1);
            return i;


        }

        public DataSet FillGridViewCircle(string databasname, string schemaname, ref GridView grv, string ccode, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs((current_date+1)-m.notice_issue_date) is null) then 0 else abs((current_date+1)-m.notice_issue_date) end ) as days_left"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and (or_code4 = 0 or or_code4 = 1) and  "
                               + "  m.mut_type=9  "
                               + " order by mk.or_code4 desc,m.isobjection NULLS LAST,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp limit 1 ";// offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");

            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);


            return dsMaster;


        }

        public void funUpdateNewHolderName(string database, string tablename, string setCol, string setCond, string CondNew, string ccode)
        {

            string login_id = this.funReturnSingleValue(database, tablename.Split('.')[0].ToString() + ".m_officermast", "username", "ccode='" + ccode + "' and user_type='1'", "");

            DataBaseHandler handler = new DataBaseHandler(objUser);
            DbCommand command = handler.SetCommandText(tablename.Split('.')[0].ToString() + ".sp_update_em_wnew_cond", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, tablename);
            handler.SetInParameter(command, "@para_set_column", DbType.String, setCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, setCond);
            handler.SetInParameter(command, "@para_new_cond", DbType.String, CondNew);
            handler.SetInParameter(command, "@para_login_id", DbType.String, login_id);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            handler.ExecuteNonQuery(command);

        }

        # region[--New functions  for  Auditing(LinkageDB DataBase)---]
        public int funUpdateValue1SevarthID_LNK(string TableName, string SetCol, string Condition, string loginid)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //int k = handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update_em", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, SetCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
            return k;
            command.Parameters.Clear();
        }
        public int funUpdateValueNewCondSevarthID_LNK(string TableName, string SetCol, string Condition, string newCondition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em_wnew_cond";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_new_cond", DbType.String, newCondition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funUpdateValueSevarthID_Tr_LNK(string TableName, string SetCol, string Condition, string loginid, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funInserSingleValueSevarthID_LNK(string TableName, string ColName, string ColValue, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funInsertValueSevarthID_LNK(string TableName, string ColName, string ColValue, string loginid)
        {
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_insert_em", CommandType.StoredProcedure);
            //dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert";
            //dbCommand.CommandType = CommandType.StoredProcedure;
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                handler.SetInParameter(command, "@para_column_name", DbType.String, ColName);
            else
                handler.SetInParameter(command, "@para_column_name", DbType.String, "");

            handler.SetInParameter(command, "@para_column_value", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
            command.Parameters.Clear();
            return k;
        }
        public int funInserSingleValueSevarthID_Tr_LNK(string TableName, string ColName, string ColValue, string loginid, ref DbCommand dbCommand)
        {

            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funDeleteRecordSevarthID_Tr_LNK(string TableName, string Condition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funDeleteRecordSevarthID_LNK(string TableName, string Condition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funDeleteRecord_Audit_LNK(string TableName, string Condition, string loginid)
        {
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //string query = "Delete from " + TableName + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);

            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_delete_em", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }
        //spinsertall
        public int funInserSingleValueSevarthID_Tr_LNK1(string TableName, string ColName, string ColValue, string loginid)
        {

            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sptinsert_all_em", CommandType.StoredProcedure);
            //dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert";
            //dbCommand.CommandType = CommandType.StoredProcedure;
            handler.SetInParameter(command, "@para_schema_name", DbType.String, "rcis_uni");
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                handler.SetInParameter(command, "@para_column_name", DbType.String, ColName);
            else
                handler.SetInParameter(command, "@para_column_name", DbType.String, "");
            handler.SetInParameter(command, "@para_column_value", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
            command.Parameters.Clear();
            return k;
        }

        # endregion

        public DataSet funSetGrid_SubServey_view712(string DBName, string SchemaName, string pin, string ccode, ref GridView gdv)
        {

            DataSet set = new DataSet();
            set = this.funReturnDataSet(DBName, SchemaName + ".form7 as a  , " + SchemaName + ".form7_khata as b", "distinct   a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", "a.ccode  ='" + ccode + "' and a.ccode=b.ccode and b.khata_no <>'500001'  and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and  a.pin ='" + pin + "'", "a.pin");
            gdv.DataSource = set.Tables[0].DefaultView;
            gdv.DataBind();
            return set;
        }

        public DataSet funSetGrid_SubServey(string DBName, string SchemaName, string pin, string ccode, ref GridView gdv)
        {

            DataSet set = new DataSet();
            // set = this.funReturnDataSet(DBName, SchemaName + ".form7 as a  , " + SchemaName + ".form7_khata as b", "distinct   a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", "a.ccode  ='" + ccode + "' and a.ccode=b.ccode and b.khata_no <>'500001'  and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and  a.pin ='" + pin + "'", "a.pin");
            set = this.funReturnDataSet(DBName, SchemaName + ".form7 as a ", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", "a.ccode  ='" + ccode + "' and  a.pin ='" + pin + "' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8 ) not in ( select distinct   a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8 from " + SchemaName + ".form7_khata a where  a.ccode  ='" + ccode + "'  and a.khata_no ='500001'  and  a.pin ='" + pin + "' )", "a.pin");
            gdv.DataSource = set.Tables[0].DefaultView;
            gdv.DataBind();
            return set;
        }
        public void FunInsertToMutDealIfNORecordExists(string databaseName, string schema, string _ccode, int _mut_no, string _username)
        {
            int count = 0;
            count = this.funReturnSingleValueInt(databaseName, schema + ".mut_deal", "count(*)", "ccode='" + _ccode + "' and  mut_no=" + _mut_no + "", "");
            if (count == 0)
            {
                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(databaseName)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val); ;
                using (DbConnection connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    DbTransaction dbTransaction;
                    using (dbTransaction = connection.BeginTransaction())
                    {
                        DbCommand dbCommand;
                        using (dbCommand = connection.CreateCommand())
                        {
                            try
                            {
                                this.funPopulateValueSevarthID(schema, schema + ".mut_deal", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_no", "distinct ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no", "ccode  ='" + _ccode + "' and  mut_no=" + _mut_no + "", schema + ".mut_kharedi", _username, ref dbCommand);
                                dbTransaction.Commit();
                                connection.Close();
                            }
                            catch (Exception ex)
                            {
                                dbTransaction.Rollback();
                                connection.Close();
                            }
                        }
                    }
                }
            }
        }
        public DataSet FunReturnMutNoNDetails(string databaseName, string schema, string _ccode, int _mut_no)
        {
            DataBaseHandler handler = new DataBaseHandler(objUser);
            DbCommand command = handler.SetCommandText(schema + ".sp_mut_no_details", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@p_ccode", DbType.String, _ccode);
            handler.SetInParameter(command, "@p_mut_no", DbType.Int32, _mut_no);
            return handler.FillDataset(command);
        }
        public string FunSaveDeal_RemarkCRI(string _databaseName, string _schema, string _ccode, int _mut_no, string _survey_numbers, string _old_deal_text, string _new_deal_text, string _old_remark_text, string _new_remark_text, string _change_reason, string _username)
        {
            int count = 0;
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val); ;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            count = this.funReturnSingleValueInt(_databaseName, _schema + ".tbl_deal_remark_change", "count(*)", "ccode='" + _ccode + "' and  mut_no=" + _mut_no + "", "");
                            if (count == 0)
                                this.funInserSingleValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "ccode, mut_no, survey_numbers, old_deal_text, new_deal_text,old_remark_text, new_remark_text, change_reason, talathi_id", "'" + _ccode + "'," + _mut_no + ",'" + _survey_numbers + "','" + _old_deal_text + "','" + _new_deal_text + "','" + _old_remark_text + "','" + _new_remark_text + "','" + _change_reason + "','" + _username + "'", _username, ref  dbCommand);
                            else
                                this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "survey_numbers='" + _survey_numbers + "',old_deal_text='" + _old_deal_text + "', new_deal_text ='" + _new_deal_text + "',old_remark_text='" + _old_remark_text + "', new_remark_text='" + _new_remark_text + "', change_reason='" + _change_reason + "', talathi_id='" + _username + "',tal_work_done=false", "ccode='" + _ccode + "' and  mut_no=" + _mut_no + "", _username, ref  dbCommand);
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }
        public string FunSaveMutation_Deal_Remark_Change(string _databaseName, string _schema, string _ccode, int _mut_no, string _deal_text, string _username, string aadeshno_date)
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val); ;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            //this.funSelectInsertSingleValueSevarthID(_databaseName, _schema + ".mut_kharedi","ccode, mut_no, ref_no1,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8","ccode, "+_mut_no+" as  mut_no, mut_no as ref_no1,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8" ,"ccode  ='" + _ccode + "' and  (ccode ,mut_no) in (select  ccode  ,  mut_no from   " + _schema + ".tbl_deal_remark_change where ccode  ='" + _ccode + "' and  tah_approval_status =true  and tah_approval_date is  not  null)", _username, ref  dbCommand);
                            this.funInserSingleValueSevarthID(_databaseName, _schema + ".mut_deal", "ccode, mut_no,deal_text,deal_text_original_old", "'" + _ccode + "'," + _mut_no + ",'" + _deal_text.Replace("'", "''") + "','" + aadeshno_date + "'", _username, ref dbCommand);
                            this.funInserSingleValueSevarthID(_databaseName, _schema + ".mutregister", "ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date, talathi_id, mut_status_code", "'" + _ccode + "'," + _mut_no + ",now(),'111','कलम १५५ च्या आदेशाने फेरफार रजिस्टर दुरुस्त करणे',now(),'" + _username + "',1", _username, ref dbCommand);
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "new_mut_no=" + _mut_no + "", "ccode  ='" + _ccode + "' and new_mut_no=0 and   tah_approval_status =true  and tah_approval_date is  not  null and co_approval_status=false and   co_approval_date is null", _username, ref dbCommand);
                            this.funUpdateValue(_databaseName, _schema + ".m_village_census_check", "mut_no_flag=0,user_type=''", "ccode  ='" + _ccode + "'", ref dbCommand);
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".m_village_census", "mut_no=" + _mut_no + "", "ccode  ='" + _ccode + "'", _username, ref dbCommand);
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }

        public string FunCertifyMutation_Deal_Remark_Change(string _databaseName, string _schema, string _ccode, int _mut_no, int _old_mut_no, string _new_deal_text, string _new_Co_Remark, string _circle_remark, string _username)
        {
            int cntisonlyonePendingForCerticn = 0;
            cntisonlyonePendingForCerticn = this.funReturnSingleValueInt(_databaseName, _schema + ".tbl_deal_remark_change", "count(*)", "ccode  ='" + _ccode + "' and  new_mut_no=" + _mut_no + " and co_approval_status=false", "");
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val); ;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            //insert mutation  number to form7_mut_no  table  
                            // this.funPopulateValueSevarthID(_schema, _schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mutation_no", "distinct ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, " + _mut_no + " as  mutation_no", "ccode  ='" + _ccode + "' and  mut_no=" + _old_mut_no + "", _schema + ".mut_kharedi", _username, ref  dbCommand);
                            this.funPopulateValueSevarthID(_schema, _schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mutation_no", "distinct ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, " + _mut_no + " as  mutation_no", "ccode  ='" + _ccode + "' and  mut_no=" + _old_mut_no + " and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) not in ( select ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + _schema + ".form7_mut_no where ccode  ='" + _ccode + "' and  mutation_no=" + _mut_no + ")", _schema + ".mut_kharedi", _username, ref  dbCommand);
                            if (cntisonlyonePendingForCerticn == 1)
                            {
                                this.funUpdateValueSevarthID(_databaseName, _schema + ".mutregister", "mut_status_code=0,circle_remark='" + _circle_remark + "'", "ccode  ='" + _ccode + "' and  mut_no=" + _mut_no + "", _username, ref dbCommand);
                            }
                            else
                            {
                                this.funUpdateValueSevarthID(_databaseName, _schema + ".mutregister", "circle_remark='" + _circle_remark + "'", "ccode  ='" + _ccode + "' and  mut_no=" + _mut_no + "", _username, ref dbCommand);

                            }
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".mutregister", "circle_remark='" + _new_Co_Remark + "'", "ccode  ='" + _ccode + "' and  mut_no=" + _old_mut_no + "", _username, ref dbCommand);
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".mut_deal", "deal_text='" + _new_deal_text + "'", "ccode  ='" + _ccode + "' and  mut_no=" + _old_mut_no + "", _username, ref dbCommand);
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "circle_id='" + _username + "',co_approval_status=true,  co_approval_date=now()", "ccode  ='" + _ccode + "' and  new_mut_no=" + _mut_no + " and  mut_no=" + _old_mut_no + "", _username, ref dbCommand);
                            //update new  deal text  to  tbl_deal_remark_change table  if  it chaeged by  Circle  Officer.
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "new_deal_text='" + _new_deal_text + "'", "ccode  ='" + _ccode + "' and  new_mut_no=" + _mut_no + " and  mut_no=" + _old_mut_no + " and new_deal_text<>'" + _new_deal_text + "'", _username, ref dbCommand);
                            //update new  remark text  to  tbl_deal_remark_change table  if  it chaeged by  Circle  Officer.
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "new_remark_text='" + _new_Co_Remark + "'", "ccode  ='" + _ccode + "' and  new_mut_no=" + _mut_no + " and  mut_no=" + _old_mut_no + " and new_remark_text<>'" + _new_Co_Remark + "'", _username, ref dbCommand);
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }

        public bool FunIsContainSpecialChar(TextBox txt)
        {
            if (txt.Text.Trim().ToLower().Contains("'") || txt.Text.Trim().ToLower().Contains("and") ||
                txt.Text.Trim().ToLower().Contains("or") || txt.Text.Trim().ToLower().Contains("and") ||
                txt.Text.Trim().ToLower().Contains("drop") || txt.Text.Trim().ToLower().Contains("delete") ||
                txt.Text.Trim().ToLower().Contains("create") || txt.Text.Trim().ToLower().Contains("insert") ||
                txt.Text.Trim().ToLower().Contains("update") || txt.Text.Trim().ToLower().Contains("--") ||
                txt.Text.Trim().ToLower().Contains("1=1") || txt.Text.Trim().ToLower().Contains("select") ||
                txt.Text.Trim().ToLower().Contains("$") || txt.Text.Trim().ToLower().Contains("*")
                )
            {
                return true;
            }
            else
                return false;
        }

        //public string FunSave_OR_Change_CRI(string _databaseName, string _schema, string _ccode, DataTable dt, string _change_reason, string _new_or_code, string _new_or_subcode, string _username)
        //{
        //    int count = 0;
        //    string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val); ;
        //    using (DbConnection connection = new NpgsqlConnection(_connectionString))
        //    {
        //        connection.Open();
        //        DbTransaction dbTransaction;
        //        using (dbTransaction = connection.BeginTransaction())
        //        {
        //            DbCommand dbCommand;
        //            using (dbCommand = connection.CreateCommand())
        //            {
        //                try
        //                {
        //                    foreach (DataRow dr in dt.Rows)
        //                    {
        //                        if (Convert.ToString(dr["selected"]) == "Y")
        //                            count = this.funReturnSingleValueInt(_databaseName, _schema + ".tbl_change_orcode", "count(*)", "ccode='" + _ccode + "' and  pin='" + Convert.ToString(dr["pin"]) + "' and  pin1='" + Convert.ToString(dr["pin1"]) + "' and  pin2='" + Convert.ToString(dr["pin2"]) + "' and  pin3='" + Convert.ToString(dr["pin3"]) + "' and  pin4='" + Convert.ToString(dr["pin4"]) + "' and  pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and  pin7='" + Convert.ToString(dr["pin7"]) + "' and  pin8='" + Convert.ToString(dr["pin8"]) + "'", "");
        //                        if (count == 0)
        //                        {
        //                            this.funInserSingleValueSevarthID(_databaseName, _schema + ".tbl_change_orcode", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins, mut_no, old_or_code, old_or_subcode, new_or_code,new_or_subcode, change_reason, talathi_id", "'" + _ccode + "','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(dr["pins"]) + "','" + Convert.ToString(dr["mut_no"]) + "','" + Convert.ToString(dr["other_rights_code"]) + "','" + Convert.ToString(dr["other_rights_sub_code"]) + "','" + _new_or_code + "','" + _new_or_subcode + "','" + _change_reason + "','" + _username + "'", _username, ref  dbCommand);
        //                            //  this.funInserSingleValueSevarthID(_databaseName, _schema + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_type,mut_name,time", "'" + _ccode + "','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "',110,'कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे',now()", _username, ref  dbCommand);
        //                        }
        //                        else
        //                        {
        //                            this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_change_orcode", "new_or_code='" + _new_or_code + "',new_or_subcode='" + _new_or_subcode + "', change_reason='" + _change_reason + "', talathi_id='" + _username + "',tal_work_done=false", "ccode='" + _ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and   pin1='" + Convert.ToString(dr["pin1"]) + "' and  pin2='" + Convert.ToString(dr["pin2"]) + "' and  pin3='" + Convert.ToString(dr["pin3"]) + "' and  pin4='" + Convert.ToString(dr["pin4"]) + "' and  pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and  pin7='" + Convert.ToString(dr["pin7"]) + "' and  pin8='" + Convert.ToString(dr["pin8"]) + "'", _username, ref  dbCommand);
        //                        }
        //                    }
        //                    dbTransaction.Commit();
        //                    connection.Close();
        //                    return "DONE";

        //                }
        //                catch (Exception ex)
        //                {
        //                    dbTransaction.Rollback();
        //                    connection.Close();
        //                    return ex.Message.ToString();
        //                }
        //            }
        //        }
        //    }
        //}


        public string FunSave_OR_Change_CRI(string _databaseName, string _schema, string _ccode, DataTable dt, string _change_reason, string _new_or_code, string _new_or_subcode, string _username)
        {
            int count = 0;
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val); ;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                if (Convert.ToString(dr["selected"]) == "Y")
                                    count = this.funReturnSingleValueInt(_databaseName, _schema + ".tbl_change_orcode", "count(*)", "ccode='" + _ccode + "' and  pin='" + Convert.ToString(dr["pin"]) + "' and  pin1='" + Convert.ToString(dr["pin1"]) + "' and  pin2='" + Convert.ToString(dr["pin2"]) + "' and  pin3='" + Convert.ToString(dr["pin3"]) + "' and  pin4='" + Convert.ToString(dr["pin4"]) + "' and  pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and  pin7='" + Convert.ToString(dr["pin7"]) + "' and  pin8='" + Convert.ToString(dr["pin8"]) + "' and   mut_no='" + Convert.ToString(dr["mut_no"]) + "'", "");
                                if (count == 0)
                                {
                                    this.funInserSingleValueSevarthID(_databaseName, _schema + ".tbl_change_orcode", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins, mut_no, old_or_code, old_or_subcode, new_or_code,new_or_subcode, change_reason, talathi_id", "'" + _ccode + "','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(dr["pins"]) + "','" + Convert.ToString(dr["mut_no"]) + "','" + Convert.ToString(dr["other_rights_code"]) + "','" + Convert.ToString(dr["other_rights_sub_code"]) + "','" + _new_or_code + "','" + _new_or_subcode + "','" + _change_reason + "','" + _username + "'", _username, ref  dbCommand);
                                    //  this.funInserSingleValueSevarthID(_databaseName, _schema + ".tbl_155", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_type,mut_name,time", "'" + _ccode + "','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "',110,'कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे',now()", _username, ref  dbCommand);
                                }
                                else
                                {
                                    this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_change_orcode", "new_or_code='" + _new_or_code + "',new_or_subcode='" + _new_or_subcode + "', change_reason='" + _change_reason + "', talathi_id='" + _username + "',tal_work_done=false", "ccode='" + _ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and   pin1='" + Convert.ToString(dr["pin1"]) + "' and  pin2='" + Convert.ToString(dr["pin2"]) + "' and  pin3='" + Convert.ToString(dr["pin3"]) + "' and  pin4='" + Convert.ToString(dr["pin4"]) + "' and  pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and  pin7='" + Convert.ToString(dr["pin7"]) + "' and  pin8='" + Convert.ToString(dr["pin8"]) + "'", _username, ref  dbCommand);
                                }
                            }
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";

                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }

        public string FunSaveOR_TypeChangeConfirm(string _databaseName, string _schema, string _ccode, DataTable dt, string _username)
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val); ;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                if (dr["selected"].ToString() == "Y")
                                {
                                    this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_change_orcode", "tal_work_done=true", "ccode  ='" + _ccode + "' and  pins='" + dr["pins"].ToString() + "' and  mut_no=" + dr["mut_no"].ToString() + " and old_or_code=" + dr["old_or_code"].ToString() + " and  old_or_subcode=" + dr["old_or_subcode"].ToString() + " and  new_or_code=" + dr["new_or_code"].ToString() + " and  new_or_subcode =" + dr["new_or_subcode"].ToString() + "", _username, ref dbCommand);
                                }
                                else
                                {
                                    this.funDeleteRecordSevarthID(_databaseName, _schema + ".tbl_change_orcode", "ccode  ='" + _ccode + "' and  pins='" + dr["pins"].ToString() + "' and  mut_no=" + dr["mut_no"].ToString() + " and old_or_code=" + dr["old_or_code"].ToString() + " and  old_or_subcode=" + dr["old_or_subcode"].ToString() + " and   new_or_code=" + dr["new_or_code"].ToString() + " and  new_or_subcode =" + dr["new_or_subcode"].ToString() + "", _username, ref dbCommand);
                                }
                            }
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }

        public void funCrossDatabaseDataShifting(string databaseName, string schema_name, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, string table_name, string district_code, string taluka_code, string ip)
        {

            clscommonfun objclscommonfun = new clscommonfun(objUser);
            clsForms objForms = new clsForms(objUser);
            //DataSet dsfpusers1 = objclscommonfun.funReturnds("rcis_uni.fpusers1", "distinct servarthid, desg, security_password_role", "district_code='" + district_code + "' and taluka_code='" + taluka_code + "' and user_status='L' limit 1", "");
            DataSet dsfpusers1 = objclscommonfun.funReturnds("rcis_uni.m_taluka_census_role", "distinct role_name,role_password", "district_code='" + district_code + "' and taluka_code='" + taluka_code + "'", "");

            clsUser user = new clsUser();
            foreach (DataRow dr in dsfpusers1.Tables[0].Rows)
            {
                user.userName = Convert.ToString(dr["role_name"]);
                user.val = Convert.ToString(dr["role_password"]);
                // user.userName = "postgres";
                //user.val = "postgres";
                user.district_code = objUser.district_code;
            }

            DataBaseHandler handler = new DataBaseHandler(user);
            DbCommand dbCommand = handler.SetCommandText(schema_name + ".crossDataShifting", CommandType.StoredProcedure);

            handler.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            handler.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            handler.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            handler.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            handler.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            handler.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            handler.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            handler.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            handler.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            handler.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);
            handler.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);
            handler.SetInParameter(dbCommand, "@para_table_name", DbType.String, table_name);
            handler.SetInParameter(dbCommand, "@user", DbType.String, user.userName);
            handler.SetInParameter(dbCommand, "@val", DbType.String, user.val);
            // handler.SetOutParameter(dbCommand, "@val1", DbType.Int32, x);

            // handler.SetInParameter(dbCommand, "@val", DbType.String, "postgres");
            // handler.SetInParameter(dbCommand, "@val", DbType.String, "nlrmpemut$234");
            handler.SetInParameter(dbCommand, "@ip", DbType.String, ip);
            handler.ExecuteNonQuery(dbCommand);

            dbCommand.Parameters.Clear();

            dbCommand = handler.SetCommandText(schema_name + ".crossDataShifting_delete", CommandType.StoredProcedure);
            handler.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            handler.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            handler.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            handler.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            handler.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            handler.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            handler.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            handler.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            handler.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            handler.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);
            handler.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);
            handler.SetInParameter(dbCommand, "@para_table_name", DbType.String, table_name);
            handler.SetInParameter(dbCommand, "@user", DbType.String, user.userName);
            handler.SetInParameter(dbCommand, "@val", DbType.String, user.val);
            //handler.SetInParameter(dbCommand, "@val", DbType.String, "postgres");
            // handler.SetInParameter(dbCommand, "@val", DbType.String, "nlrmpemut$234");
            handler.SetInParameter(dbCommand, "@ip", DbType.String, ip);
            handler.ExecuteNonQuery(dbCommand);

        }

        public int FillGridViewCircle_cdf(string databasname, string schemaname, ref GridView grv, string ccode, int mut_no, int pageIndex, int pageSize)
        {

            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT  m.mut_no,m.mut_name,m.mut_type,k.pin,k.pin1,k.pin2,k.pin3,k.pin4,k.pin5,k.pin6,k.pin7,k.pin8,or_code4,rtrim(((CASE WHEN k.pin<>'' THEN cast(k.pin as text)|| '/' WHEN k.pin='' THEN '' END)  ||(CASE WHEN k.pin1<>'' THEN cast(k.pin1 as text)|| '/' WHEN k.pin1='' THEN '' END)  ||(CASE WHEN k.pin2<>'' THEN cast(k.pin2 as text)|| '/' WHEN k.pin2='' THEN '' END)  ||(CASE WHEN k.pin3<>'' THEN cast(k.pin3 as text)|| '/' WHEN k.pin3='' THEN '' END)  ||(CASE WHEN k.pin4<>'' THEN cast(k.pin4 as text)|| '/' WHEN k.pin4='' THEN '' END)  ||(CASE WHEN k.pin5<>'' THEN cast(k.pin5 as text)|| '/' WHEN k.pin5='' THEN '' END)  ||(CASE WHEN k.pin6<>'' THEN cast(k.pin6 as text)|| '/' WHEN k.pin6='' THEN '' END)  ||(CASE WHEN k.pin7<>'' THEN cast(k.pin7 as text)|| '/' WHEN k.pin7='' THEN '' END)  ||(CASE WHEN k.pin8<>'' THEN cast(k.pin8 as text)|| '/' WHEN k.pin8='' THEN '' END)),'/')AS pincase"

                                + " from  " + schemaname + ".mutregister m, "
                                + schemaname + ".mut_kharedi k"
                                + " where m.ccode = '" + ccode + "' and m.mut_no='" + mut_no + "' and  m.ccode=k.ccode  and or_code4 in (0,1,2 ) and  k.table_name <> 'Correct' and  m.mut_type='117'  and m.mut_no=k.mut_no and  m.mut_status_code <> 0  and trim(k.pin) <>'' "
                                + " order by m.mut_no ,or_code4 ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler(databasname, "LRSRO Connection StringMutation");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);


            //return dsMaster;
            grv.DataSource = dsMaster;
            grv.DataBind();

            if (dsMaster.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            }
            else
            {
                return 0;
            }

        }

        public int FillGridViewCircle_cd(string databasname, string schemaname, ref GridView grv, string ccode, int mut_no, int pageIndex, int pageSize)
        {

            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT  m.mut_no,m.mut_name,m.mut_type,k.pin,k.pin1,k.pin2,k.pin3,k.pin4,k.pin5,k.pin6,k.pin7,k.pin8,or_code4,rtrim(((CASE WHEN k.pin<>'' THEN cast(k.pin as text)|| '/' WHEN k.pin='' THEN '' END)  ||(CASE WHEN k.pin1<>'' THEN cast(k.pin1 as text)|| '/' WHEN k.pin1='' THEN '' END)  ||(CASE WHEN k.pin2<>'' THEN cast(k.pin2 as text)|| '/' WHEN k.pin2='' THEN '' END)  ||(CASE WHEN k.pin3<>'' THEN cast(k.pin3 as text)|| '/' WHEN k.pin3='' THEN '' END)  ||(CASE WHEN k.pin4<>'' THEN cast(k.pin4 as text)|| '/' WHEN k.pin4='' THEN '' END)  ||(CASE WHEN k.pin5<>'' THEN cast(k.pin5 as text)|| '/' WHEN k.pin5='' THEN '' END)  ||(CASE WHEN k.pin6<>'' THEN cast(k.pin6 as text)|| '/' WHEN k.pin6='' THEN '' END)  ||(CASE WHEN k.pin7<>'' THEN cast(k.pin7 as text)|| '/' WHEN k.pin7='' THEN '' END)  ||(CASE WHEN k.pin8<>'' THEN cast(k.pin8 as text)|| '/' WHEN k.pin8='' THEN '' END)),'/')AS pincase"

                                + " from  " + schemaname + ".mutregister m, "
                                + schemaname + ".mut_kharedi k"
                                + " where m.ccode = '" + ccode + "' and m.mut_no='" + mut_no + "' and  m.ccode=k.ccode  and or_code4 in (0,1,2 ) and k.table_name <> 'Correct'  and m.mut_type='120'  and m.mut_no=k.mut_no and  m.mut_status_code <> 0  and trim(k.pin) <>'' "
                                + " order by m.mut_no ,or_code4 ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler(databasname, "LRSRO Connection StringMutation");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);


            //return dsMaster;
            grv.DataSource = dsMaster;
            grv.DataBind();

            if (dsMaster.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            }
            else
            {
                return 0;
            }

        }

        public int FillGridViewCircle_kdf(string databasname, string schemaname, ref GridView grv, string ccode, int mut_no, int pageIndex, int pageSize)
        {

            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT  m.mut_no,m.mut_name,m.mut_type,k.pin,k.pin1,k.pin2,k.pin3,k.pin4,k.pin5,k.pin6,k.pin7,k.pin8,or_code4,rtrim(((CASE WHEN k.pin<>'' THEN cast(k.pin as text)|| '/' WHEN k.pin='' THEN '' END)  ||(CASE WHEN k.pin1<>'' THEN cast(k.pin1 as text)|| '/' WHEN k.pin1='' THEN '' END)  ||(CASE WHEN k.pin2<>'' THEN cast(k.pin2 as text)|| '/' WHEN k.pin2='' THEN '' END)  ||(CASE WHEN k.pin3<>'' THEN cast(k.pin3 as text)|| '/' WHEN k.pin3='' THEN '' END)  ||(CASE WHEN k.pin4<>'' THEN cast(k.pin4 as text)|| '/' WHEN k.pin4='' THEN '' END)  ||(CASE WHEN k.pin5<>'' THEN cast(k.pin5 as text)|| '/' WHEN k.pin5='' THEN '' END)  ||(CASE WHEN k.pin6<>'' THEN cast(k.pin6 as text)|| '/' WHEN k.pin6='' THEN '' END)  ||(CASE WHEN k.pin7<>'' THEN cast(k.pin7 as text)|| '/' WHEN k.pin7='' THEN '' END)  ||(CASE WHEN k.pin8<>'' THEN cast(k.pin8 as text)|| '/' WHEN k.pin8='' THEN '' END)),'/')AS pincase"

                                + " from  " + schemaname + ".mutregister m, "
                                + schemaname + ".mut_kharedi k"
                                + " where m.ccode = '" + ccode + "' and m.mut_no='" + mut_no + "' and  m.ccode=k.ccode  and or_code4 in (0,1,2 ) and k.table_name <> 'Correct'  and  m.mut_type='115'  and m.mut_no=k.mut_no and  m.mut_status_code <> 0  and trim(k.pin) <>'' "
                                + " order by m.mut_no ,or_code4 ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler(databasname, "LRSRO Connection StringMutation");
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);


            //return dsMaster;
            grv.DataSource = dsMaster;
            grv.DataBind();

            if (dsMaster.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            }
            else
            {
                return 0;
            }

        }

    }



}
