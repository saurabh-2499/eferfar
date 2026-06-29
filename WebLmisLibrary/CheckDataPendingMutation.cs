using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.Common;

using System.Text.RegularExpressions;

namespace NIC.WebLMISLibrary
{
    public class CheckDataPendingMutation
    {
        clsUser objUser = new clsUser();

        public CheckDataPendingMutation(clsUser _objUser)
        {
            objUser = _objUser;
        }
        public string CheckSurveyDataRespectiveKhata(string databaseName, string schemaName, string ccode, string p_pin, string p_pin1, string p_pin2, string p_pin3, string p_pin4, string p_pin5, string p_pin6, string p_pin7, string p_pin8, string khata_no, string mut_type, int mutno)
        {
            clscommonfunedit objclscommfunedit = new clscommonfunedit(objUser);
            string imaginary_mut_no_flag = objclscommfunedit.funReturnSingleValue(databaseName, schemaName + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + ccode + "'", "");
            string imaginary_mut_no = "100000";
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                imaginary_mut_no = "100000";
            }
            else
            {
                imaginary_mut_no = "5000000";
            }

            string pins = "";
            if (p_pin != "")
            {
                pins += p_pin;
            }
            if (p_pin1 != "")
            {
                pins += "/" + p_pin1;
            }
            if (p_pin2 != "")
            {
                pins += "/" + p_pin2;
            }
            if (p_pin3 != "")
            {
                pins += "/" + p_pin3;
            }
            if (p_pin4 != "")
            {
                pins += "/" + p_pin4;
            }
            if (p_pin5 != "")
            {
                pins += "/" + p_pin5;
            }
            if (p_pin6 != "")
            {
                pins += "/" + p_pin6;
            }
            if (p_pin7 != "")
            {
                pins += "/" + p_pin7;
            }
            if (p_pin8 != "")
            {
                pins += "/" + p_pin8;
            }

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DataSet set = new DataSet();
            string cmdText = "select ((case when(sum(case when f7k.total_area_h is null then 0.0000 else f7k.total_area_h end)-sum(vikri.vikri_area))<0 then 0.0000 else " +
           " sum(case when f7k.total_area_h is null then 0.0000 else f7k.total_area_h end) -sum(vikri.vikri_area) end) " +
           " ||'#'||" +
           " (case when (sum(case when f7k.potkharaba is null then 0.0000 else f7k.potkharaba end)-sum(vikri.vikri_pot))<0 then 0.0000 " +
           " else sum(case when f7k.potkharaba is null then 0.0000 else f7k.potkharaba end)-sum(vikri.vikri_pot) end ))as available_area " +
           " from " + schemaName + ".form7_khata as f7k " +
           " join (select * from (select sum(vikri_area) as vikri_area,sum(vikri_pot) as vikri_pot,'" + ccode + "'::text as ccode from ( select (case when sum(t2.vikri_area) is null then 0.0000 else sum(t2.vikri_area) end) as vikri_area,(case when sum(t2.vikri_pot) is null then 0.0000 else sum(t2.vikri_pot) end) as vikri_pot   from " + schemaName + ".tblinputentry as t1 " +
           " join  " + schemaName + ".tblpartydetails as t2 on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear " +
           " where t1.censuscode='" + ccode + "' and t2.pins='" + pins + "' and t2.partytype='S'  and t2.khata_no='" + khata_no + "' and t1.mutationno is null  and t1.statusflag<>'N'" +
           " union all " +
           " select   (case when sum(mkbk.purchase_area) is null then 0.000 else sum(mkbk.purchase_area) end) as vikri_area,(case when sum(mkbk.purchase_pot) is null then 0.0000 else sum(mkbk.purchase_pot) end) as vikri_pot " +
           " from  " + schemaName + ".mutregister as m " +
           " join  " + schemaName + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
           " join " + schemaName + ".mut_kharedi_buyer_khata as mkbk on mk.ccode=mkbk.ccode and mk.mut_no=mkbk.mut_no and mk.pin=mkbk.pin and mk.pin1=mkbk.pin1 and mk.pin2=mkbk.pin2 and mk.pin3=mkbk.pin3 and mk.pin4=mkbk.pin4  and mk.pin5=mkbk.pin5 and mk.pin6=mkbk.pin6 and mk.pin7=mkbk.pin7 and mk.pin8=mkbk.pin8 " +
           " join " + schemaName + ".mut_kharedi_seller_khata as mksk on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no and mk.pin=mksk.pin and mk.pin1=mksk.pin1 and mk.pin2=mksk.pin2 and mk.pin3=mksk.pin3 and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5 and mk.pin6=mksk.pin6 and mk.pin7=mksk.pin7 and mk.pin8=mksk.pin8 " +
           " join  " + schemaName + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "'  and mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "'  and mk.pin7='" + p_pin7 + "'  and mk.pin8='" + p_pin8 + "' and mksk.khata_no='" + khata_no + "'  and seller_khata_no='" + khata_no + "'  and m.mut_status_code=1 and (mk.or_code4=0 or mk.or_code4=1) and mk.mut_no<>" + mutno + ") as temp)as temp1) as vikri on f7k.ccode=vikri.ccode " +
           " where " + "f7k.ccode='" + ccode + "' and f7k.pin='" + p_pin + "' and f7k.pin1='" + p_pin1 + "'  and f7k.pin2='" + p_pin2 + "' and f7k.pin3='" + p_pin3 + "' and f7k.pin4='" + p_pin4 + "' and f7k.pin5='" + p_pin5 + "' and f7k.pin6='" + p_pin6 + "' and f7k.pin7='" + p_pin7 + "' and f7k.pin8='" + p_pin8 + "' and f7k.khata_no='" + khata_no + "'" +
           " and (f7k.total_area_h+f7k.potkharaba)<>0 and f7k.marked<>'Y' and f7k.mut_no<"+imaginary_mut_no+" ";


            DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            DataSet ds = handler.FillDataset(command);
            if (ds != null && Convert.ToString(ds.Tables[0].Rows[0][0]) != "")
            {
                return Convert.ToString(ds.Tables[0].Rows[0]["available_area"]);
            }

            return "";
        }


        public DataSet CheckCertifiedMutaionsOnKhata(string databaseName, string schemaName, string ccode, string p_pin, string p_pin1, string p_pin2, string p_pin3, string p_pin4, string p_pin5, string p_pin6, string p_pin7, string p_pin8, string khata_no)
        {
            clscommonfunedit objclscommfunedit = new clscommonfunedit(objUser);



            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DataSet set = new DataSet();
            string cmdText = "select distinct mut_no from(SELECT distinct mk.mut_no  FROM " + schemaName + ".mutregister as m join " + schemaName + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no join  " + schemaName + ".mut_kharedi_seller as mks on mk.ccode=mks.ccode and mk.mut_no=mks.mut_no and mk.pin=mks.pin and mk.pin1=mks.pin1 and mk.pin2=mks.pin2 and mk.pin3=mks.pin3 and mk.pin4=mks.pin4 and mk.pin5=mks.pin5 and mk.pin6=mks.pin6 and mk.pin7=mks.pin7 and mk.pin8=mks.pin8 " +
            " where mk.ccode='" + ccode + "' and mk.or_code4=2 and mks.seller_khata_no='" + khata_no + "'  and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "' and mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "' and mk.pin7='" + p_pin7 + "' and mk.pin8='" + p_pin8 + " and (m.mut_name='बक्षीसपत्राने / देणगीने' or m.mut_name='वाटपाने / वाटणीपत्राने' or m.mut_name='हक्कसोड पत्र / रिलीज डिड' or m.mut_name='खरेदी')' union " +
            "SELECT distinct mk.mut_no  FROM " + schemaName + ".mutregister as m join " + schemaName + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no join " + schemaName + ".mut_kharedi_seller_khata as mksk on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no and mk.pin1=mksk.pin1 and mk.pin2=mksk.pin2 and mk.pin3=mksk.pin3 and mk.pin4=mksk.pin4 and mk.pin5=mksk.pin5 and mk.pin6=mksk.pin6 and mk.pin7=mksk.pin7 and mk.pin8=mksk.pin8 " +
            " where mk.ccode=''" + ccode + "'' and mk.or_code4=2 and  mksk.khata_no='" + khata_no + "' and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "' and mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "' and mk.pin7='" + p_pin7 + "' and mk.pin8='" + p_pin8 + "' and (m.mut_name='बक्षीसपत्राने / देणगीने' or m.mut_name='वाटपाने / वाटणीपत्राने' or m.mut_name='हक्कसोड पत्र / रिलीज डिड' or m.mut_name='खरेदी')) as temp";


            DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            return handler.FillDataset(command);
            
        }

        public DataSet CheckSurveyMutationAndAreaRespectiveKhata(string databaseName, string schemaName, string ccode, string p_pin, string p_pin1, string p_pin2, string p_pin3, string p_pin4, string p_pin5, string p_pin6, string p_pin7, string p_pin8, string khata_no, string mut_type)
        {

            string pins = "";
            if (p_pin != "")
            {
                pins += p_pin;
            }
            if (p_pin1 != "")
            {
                pins += "/" + p_pin1;
            }
            if (p_pin2 != "")
            {
                pins += "/" + p_pin2;
            }
            if (p_pin3 != "")
            {
                pins += "/" + p_pin3;
            }
            if (p_pin4 != "")
            {
                pins += "/" + p_pin4;
            }
            if (p_pin5 != "")
            {
                pins += "/" + p_pin5;
            }
            if (p_pin6 != "")
            {
                pins += "/" + p_pin6;
            }
            if (p_pin7 != "")
            {
                pins += "/" + p_pin7;
            }
            if (p_pin8 != "")
            {
                pins += "/" + p_pin8;
            }
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DataSet set = new DataSet();
            //string cmdText = "select   sum(mkbk.purchase_area) as purchase_area,sum(mkbk.purchase_pot) as purchase_pot,m.mut_no   from  " + schemaName + ".mutregister as m " +
            //                 "join  " + schemaName + ".mut_kharedi " +
            //                 "as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
            //                 "join " + schemaName + ".mut_kharedi_buyer_khata as mkbk " +
            //                 "on mk.ccode=mkbk.ccode and mk.mut_no=mkbk.mut_no and mk.pin=mkbk.pin and mk.pin1=mkbk.pin1 and mk.pin2=mkbk.pin2 and mk.pin3=mkbk.pin3 and mk.pin4=mkbk.pin4  and mk.pin5=mkbk.pin5 and mk.pin6=mkbk.pin6 and mk.pin7=mkbk.pin7 " +
            //                 " and mk.pin8=mkbk.pin8 " +
            //                 "join " + schemaName + ".mut_kharedi_seller_khata as mksk " +
            //                 "on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no and mk.pin=mksk.pin and mk.pin1=mksk.pin1 and mk.pin2=mksk.pin2 and mk.pin3=mksk.pin3 and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5 and mk.pin6=mksk.pin6 and mk.pin7=mksk.pin7 " +
            //                 " and mk.pin8=mksk.pin8 " +                            
            //                 " join  " + schemaName + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "'  and " +
            //                 "mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "' and mk.pin7='" + p_pin7 + "' and mk.pin8='" + p_pin8 + "' and mksk.khata_no='" + khata_no + "'  and seller_khata_no='" + khata_no + "' " +
            //                 " and m.mut_status_code=1 and mk.or_code4<>2 and mk.or_code4<>5  group by m.mut_no";


            string cmdText = " (select * from (select sum(vikri_area) as vikri_area,sum(vikri_pot) as vikri_pot,pending_no,isreg from ( select (case when sum(t2.vikri_area) is null then 0.0000 else sum(t2.vikri_area) end) as vikri_area,(case when sum(t2.vikri_pot) is null then 0.0000 else sum(t2.vikri_pot) end) as vikri_pot, t1.documentnumber as pending_no,'T' as isreg   from " + schemaName + ".tblinputentry as t1 " +
            " join  " + schemaName + ".tblpartydetails as t2 on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear " +
            " where t1.censuscode='" + ccode + "' and t2.pins='" + pins + "' and t2.partytype='S'  and t2.khata_no='" + khata_no + "' and t1.mutationno is null and t1.statusflag<>'N' group by t1.documentnumber  " +
            " union all " +
            " select   (case when sum(mkbk.purchase_area) is null then 0.000 else sum(mkbk.purchase_area) end) as vikri_area,(case when sum(mkbk.purchase_pot) is null then 0.0000 else sum(mkbk.purchase_pot) end) as vikri_pot , mkbk.mut_no as pending_no,'F' as isReg " +
            " from  " + schemaName + ".mutregister as m " +
            " join  " + schemaName + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
            " join " + schemaName + ".mut_kharedi_buyer_khata as mkbk on mk.ccode=mkbk.ccode and mk.mut_no=mkbk.mut_no and mk.pin=mkbk.pin and mk.pin1=mkbk.pin1 and mk.pin2=mkbk.pin2 and mk.pin3=mkbk.pin3 and mk.pin4=mkbk.pin4  and mk.pin5=mkbk.pin5 and mk.pin6=mkbk.pin6 and mk.pin7=mkbk.pin7 and mk.pin8=mkbk.pin8 " +
            " join " + schemaName + ".mut_kharedi_seller_khata as mksk on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no and mk.pin=mksk.pin and mk.pin1=mksk.pin1 and mk.pin2=mksk.pin2 and mk.pin3=mksk.pin3 and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5 and mk.pin6=mksk.pin6 and mk.pin7=mksk.pin7 and mk.pin8=mksk.pin8 " +
            " join  " + schemaName + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "'  and mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "'  and mk.pin7='" + p_pin7 + "'  and mk.pin8='" + p_pin8 + "' and mksk.khata_no='" + khata_no + "'  and seller_khata_no='" + khata_no + "'  and m.mut_status_code=1 and  (mk.or_code4=0 or mk.or_code4=1) group by mkbk.mut_no) as temp group by pending_no,isreg)as temp1 order by isreg)";
            DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            DataSet ds = handler.FillDataset(command);


            return ds;
        }


        public DataSet CheckSurveyMutationRespectiveKhata(string databaseName, string schemaName, string ccode, string p_pin, string p_pin1, string p_pin2, string p_pin3, string p_pin4, string p_pin5, string p_pin6, string p_pin7, string p_pin8, string khata_no, string document_date)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DataSet set = new DataSet();
            string cmdText = "select   distinct m.mut_no   from  " + schemaName + ".mutregister as m " +
                             "join  " + schemaName + ".mut_kharedi " +
                             "as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
                             "join " + schemaName + ".mut_kharedi_seller_khata as mksk " +
                             "on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no and mk.pin=mksk.pin and mk.pin1=mksk.pin1 and mk.pin2=mksk.pin2 and mk.pin3=mksk.pin3 and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5 and mk.pin6=mksk.pin6 and mk.pin7=mksk.pin7 " +
                             " and mk.pin8=mksk.pin8 " +
                            
                             "join  " + schemaName + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "'  and " +
                             "mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "' and mk.pin7='" + p_pin7 + "' and mk.pin8='" + p_pin8 + "' and mksk.khata_no='" + khata_no + "' " +
                             " and m.ref_date2< '" + document_date + "' and m.mut_status_code=1 and m.isobjection=false and    (mk.or_code4=0 or mk.or_code4=1) and (m.mut_type in (1,12,13,31) or m.table_name='SRO') and m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>9 order by m.mut_no ";
            DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            DataSet ds = handler.FillDataset(command);


            return ds;
        }

        public DataSet CheckSurveyMutation(string databaseName, string schemaName, string ccode, string p_pin, string p_pin1, string p_pin2, string p_pin3, string p_pin4, string p_pin5, string p_pin6, string p_pin7, string p_pin8, string mut_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DataSet set = new DataSet();
            string cmdText = "select  distinct m.mut_no   from  " + schemaName + ".mutregister as m " +
                             "join  " + schemaName + ".mut_kharedi " +
                             "as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
                            
                             " join  " + schemaName + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "'  and " +
                             "mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "' and mk.pin7='" + p_pin7 + "' and mk.pin8='" + p_pin8 + "' " +
                             " and m.mut_no< '" + mut_no + "' and m.isobjection='FALSE' and m.mut_status_code=1 and (mk.or_code4=0 or mk.or_code4=1) and m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115  and m.mut_type<>117  and m.mut_type<>120 and m.mut_type<>9 order by m.mut_no ";
            DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            DataSet ds = handler.FillDataset(command);
            return ds;
        }

        public string CheckSurveyDataRespectiveKhataReg(string databaseName, string schemaName, string ccode, string p_pin, string p_pin1, string p_pin2, string p_pin3, string p_pin4, string p_pin5, string p_pin6, string p_pin7, string p_pin8, string khata_no, string mut_type, string documentnumber, string docyear, string uniqueDocNumber)
        {

            clscommonfunedit objclscommfunedit = new clscommonfunedit(objUser);
            string imaginary_mut_no_flag = objclscommfunedit.funReturnSingleValue(databaseName, schemaName + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + ccode + "'", "");
            string imaginary_mut_no = "100000";
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                imaginary_mut_no = "100000";
            }
            else
            {
                imaginary_mut_no = "5000000";
            }

            
            string pins = "";
            if (p_pin != "")
            {
                pins += p_pin;
            }
            if (p_pin1 != "")
            {
                pins += "/" + p_pin1;
            }
            if (p_pin2 != "")
            {
                pins += "/" + p_pin2;
            }
            if (p_pin3 != "")
            {
                pins += "/" + p_pin3;
            }
            if (p_pin4 != "")
            {
                pins += "/" + p_pin4;
            }
            if (p_pin5 != "")
            {
                pins += "/" + p_pin5;
            }
            if (p_pin6 != "")
            {
                pins += "/" + p_pin6;
            }
            if (p_pin7 != "")
            {
                pins += "/" + p_pin7;
            }
            if (p_pin8 != "")
            {
                pins += "/" + p_pin8;
            }

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DataSet set = new DataSet();
            string cmdText = "select ((case when(sum(case when f7k.total_area_h is null then 0.0000 else f7k.total_area_h end)-sum(vikri.vikri_area))<0 then 0.0000 else " +
           " sum(case when f7k.total_area_h is null then 0.0000 else f7k.total_area_h end) -sum(vikri.vikri_area) end) " +
           " ||'#'||" +
           " (case when (sum(case when f7k.potkharaba is null then 0.0000 else f7k.potkharaba end)-sum(vikri.vikri_pot))<0 then 0.0000 " +
           " else sum(case when f7k.potkharaba is null then 0.0000 else f7k.potkharaba end)-sum(vikri.vikri_pot) end ))as available_area " +
           " from " + schemaName + ".form7_khata as f7k " +
           " join (select * from (select sum(vikri_area) as vikri_area,sum(vikri_pot) as vikri_pot,'" + ccode + "'::text as ccode from ( select (case when sum(t2.vikri_area) is null then 0.0000 else sum(t2.vikri_area) end) as vikri_area,(case when sum(t2.vikri_pot) is null then 0.0000 else sum(t2.vikri_pot) end) as vikri_pot   from " + schemaName + ".tblinputentry as t1 " +
           " join  " + schemaName + ".tblpartydetails as t2 on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear  and t1.uniquedocnumber=t2.uniquedocnumber " +
           " where t1.censuscode='" + ccode + "' and t2.pins='" + pins + "' and t2.partytype='S'  and t2.khata_no='" + khata_no + "' and t1.mutationno is null  and t1.statusflag<>'N' and t1.uniquedocnumber<>'" + uniqueDocNumber + "'" +
           " union all " +
           " select   (case when sum(mkbk.purchase_area) is null then 0.000 else sum(mkbk.purchase_area) end) as vikri_area,(case when sum(mkbk.purchase_pot) is null then 0.0000 else sum(mkbk.purchase_pot) end) as vikri_pot " +
           " from  " + schemaName + ".mutregister as m " +
           " join  " + schemaName + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
           " join " + schemaName + ".mut_kharedi_buyer_khata as mkbk on mk.ccode=mkbk.ccode and mk.mut_no=mkbk.mut_no and mk.pin=mkbk.pin and mk.pin1=mkbk.pin1 and mk.pin2=mkbk.pin2 and mk.pin3=mkbk.pin3 and mk.pin4=mkbk.pin4  and mk.pin5=mkbk.pin5 and mk.pin6=mkbk.pin6 and mk.pin7=mkbk.pin7 and mk.pin8=mkbk.pin8 " +
           " join " + schemaName + ".mut_kharedi_seller_khata as mksk on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no and mk.pin=mksk.pin and mk.pin1=mksk.pin1 and mk.pin2=mksk.pin2 and mk.pin3=mksk.pin3 and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5 and mk.pin6=mksk.pin6 and mk.pin7=mksk.pin7 and mk.pin8=mksk.pin8 " +
           " join  " + schemaName + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "'  and mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "'  and mk.pin7='" + p_pin7 + "'  and mk.pin8='" + p_pin8 + "' and mksk.khata_no='" + khata_no + "'  and seller_khata_no='" + khata_no + "' and (mk.or_code4=0 or mk.or_code4=1)) as temp)as temp1) as vikri on f7k.ccode=vikri.ccode " +
           " where " + "f7k.ccode='" + ccode + "' and f7k.pin='" + p_pin + "' and f7k.pin1='" + p_pin1 + "'  and f7k.pin2='" + p_pin2 + "' and f7k.pin3='" + p_pin3 + "' and f7k.pin4='" + p_pin4 + "' and f7k.pin5='" + p_pin5 + "' and f7k.pin6='" + p_pin6 + "' and f7k.pin7='" + p_pin7 + "' and f7k.pin8='" + p_pin8 + "' and f7k.khata_no='" + khata_no + "'" +
           " and (f7k.total_area_h+f7k.potkharaba)<>0 and f7k.marked<>'Y' and f7k.mut_no<"+imaginary_mut_no+" ";


            DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            DataSet ds = handler.FillDataset(command);
            if (ds != null && Convert.ToString(ds.Tables[0].Rows[0][0]) != "")
            {
                return Convert.ToString(ds.Tables[0].Rows[0]["available_area"]);
            }

            return "";
        }

        public DataSet CheckSurveyMutationAndAreaRespectiveKhataReg(string databaseName, string schemaName, string ccode, string p_pin, string p_pin1, string p_pin2, string p_pin3, string p_pin4, string p_pin5, string p_pin6, string p_pin7, string p_pin8, string khata_no, string mut_type, string documentnumber, string docyear, string uniqueDocNumber)
        {

            string pins = "";
            if (p_pin != "")
            {
                pins += p_pin;
            }
            if (p_pin1 != "")
            {
                pins += "/" + p_pin1;
            }
            if (p_pin2 != "")
            {
                pins += "/" + p_pin2;
            }
            if (p_pin3 != "")
            {
                pins += "/" + p_pin3;
            }
            if (p_pin4 != "")
            {
                pins += "/" + p_pin4;
            }
            if (p_pin5 != "")
            {
                pins += "/" + p_pin5;
            }
            if (p_pin6 != "")
            {
                pins += "/" + p_pin6;
            }
            if (p_pin7 != "")
            {
                pins += "/" + p_pin7;
            }
            if (p_pin8 != "")
            {
                pins += "/" + p_pin8;
            }
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DataSet set = new DataSet();
            //string cmdText = "select   sum(mkbk.purchase_area) as purchase_area,sum(mkbk.purchase_pot) as purchase_pot,m.mut_no   from  " + schemaName + ".mutregister as m " +
            //                 "join  " + schemaName + ".mut_kharedi " +
            //                 "as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
            //                 "join " + schemaName + ".mut_kharedi_buyer_khata as mkbk " +
            //                 "on mk.ccode=mkbk.ccode and mk.mut_no=mkbk.mut_no and mk.pin=mkbk.pin and mk.pin1=mkbk.pin1 and mk.pin2=mkbk.pin2 and mk.pin3=mkbk.pin3 and mk.pin4=mkbk.pin4  and mk.pin5=mkbk.pin5 and mk.pin6=mkbk.pin6 and mk.pin7=mkbk.pin7 " +
            //                 " and mk.pin8=mkbk.pin8 " +
            //                 "join " + schemaName + ".mut_kharedi_seller_khata as mksk " +
            //                 "on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no and mk.pin=mksk.pin and mk.pin1=mksk.pin1 and mk.pin2=mksk.pin2 and mk.pin3=mksk.pin3 and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5 and mk.pin6=mksk.pin6 and mk.pin7=mksk.pin7 " +
            //                 " and mk.pin8=mksk.pin8 " +                            
            //                 " join  " + schemaName + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "'  and " +
            //                 "mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "' and mk.pin7='" + p_pin7 + "' and mk.pin8='" + p_pin8 + "' and mksk.khata_no='" + khata_no + "'  and seller_khata_no='" + khata_no + "' " +
            //                 " and m.mut_status_code=1 and mk.or_code4<>2 and mk.or_code4<>5  group by m.mut_no";


            string cmdText = " (select * from (select sum(vikri_area) as vikri_area,sum(vikri_pot) as vikri_pot,pending_no,isreg from ( select (case when sum(t2.vikri_area) is null then 0.0000 else sum(t2.vikri_area) end) as vikri_area,(case when sum(t2.vikri_pot) is null then 0.0000 else sum(t2.vikri_pot) end) as vikri_pot, t1.documentnumber as pending_no,'T' as isreg   from " + schemaName + ".tblinputentry as t1 " +
            " join  " + schemaName + ".tblpartydetails as t2 on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear and t1.uniquedocnumber=t2.uniquedocnumber " +
            " where t1.censuscode='" + ccode + "' and t2.pins='" + pins + "' and t2.partytype='S'  and t2.khata_no='" + khata_no + "' and t1.mutationno is null  and t1.statusflag<>'N' and t1.uniquedocnumber<>'" + uniqueDocNumber + "' and (t1.documentnumber<" + documentnumber + " or t1.docyear<" + docyear + ") group by t1.documentnumber  " +
            " union all " +
            " select   (case when sum(mkbk.purchase_area) is null then 0.000 else sum(mkbk.purchase_area) end) as vikri_area,(case when sum(mkbk.purchase_pot) is null then 0.0000 else sum(mkbk.purchase_pot) end) as vikri_pot , mkbk.mut_no as pending_no,'F' as isReg " +
            " from  " + schemaName + ".mutregister as m " +
            " join  " + schemaName + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
            " join " + schemaName + ".mut_kharedi_buyer_khata as mkbk on mk.ccode=mkbk.ccode and mk.mut_no=mkbk.mut_no and mk.pin=mkbk.pin and mk.pin1=mkbk.pin1 and mk.pin2=mkbk.pin2 and mk.pin3=mkbk.pin3 and mk.pin4=mkbk.pin4  and mk.pin5=mkbk.pin5 and mk.pin6=mkbk.pin6 and mk.pin7=mkbk.pin7 and mk.pin8=mkbk.pin8 " +
            " join " + schemaName + ".mut_kharedi_seller_khata as mksk on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no and mk.pin=mksk.pin and mk.pin1=mksk.pin1 and mk.pin2=mksk.pin2 and mk.pin3=mksk.pin3 and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5 and mk.pin6=mksk.pin6 and mk.pin7=mksk.pin7 and mk.pin8=mksk.pin8 " +
            " join  " + schemaName + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + p_pin + "' and mk.pin1='" + p_pin1 + "'  and mk.pin2='" + p_pin2 + "' and mk.pin3='" + p_pin3 + "' and mk.pin4='" + p_pin4 + "' and mk.pin5='" + p_pin5 + "' and mk.pin6='" + p_pin6 + "'  and mk.pin7='" + p_pin7 + "'  and mk.pin8='" + p_pin8 + "' and mksk.khata_no='" + khata_no + "'  and seller_khata_no='" + khata_no + "' and (mk.or_code4=0 or mk.or_code4=1) group by mkbk.mut_no) as temp group by pending_no,isreg)as temp1 order by isreg)";
            DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            DataSet ds = handler.FillDataset(command);


            return ds;
        }

    }
}
