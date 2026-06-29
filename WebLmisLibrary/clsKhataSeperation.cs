using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.Common;
using System.Text.RegularExpressions;
using Npgsql;

namespace NIC.WebLMISLibrary
{

    public class clsKhataSeperation
    {
        clsUser objUser = new clsUser();
        clsCommonFunction common;
        public clsKhataSeperation(clsUser _objUser)
        {
            objUser = _objUser;
            common = new clsCommonFunction(objUser);
        }

        public DataSet check_khata(string ccode, string schemaName, DataSet ds)
        {
            DataSet ds_copy = ds.Copy();
            string imaginary_mut_no_flag = common.funReturnSingleValue(objUser.district_code, schemaName.ToString() + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + ccode + "'", "");
            string imaginary_mut_no = "100000";
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                imaginary_mut_no = "100000";
            }
            else
            {
                imaginary_mut_no = "5000000";
            }

            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(objUser.district_code)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val);;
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
                        int i = 0;
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            i++;
                            DataSet ds_pins = common.funReturnDataSet(objUser.district_code, "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + schemaName + ".form7_khata where ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'");

                            if (ds_pins != null)
                            {
                                //mutation pendency check
                                DataSet ds_pending_mutations = common.funReturnDataSet(objUser.district_code, "select sum(count) from (SELECT count(*)	FROM " + schemaName + ".mut_kharedi_seller as mks join " + schemaName + ".mut_kharedi as mk on "+
                                            "mks.ccode=mk.ccode and mks.pin=mk.pin and mks.pin1=mk.pin1 and mks.pin2=mk.pin2 and mks.pin3=mk.pin3 "+
                                            " and mks.pin4=mk.pin4 and mks.pin5=mk.pin5 and mks.pin6=mk.pin6 and mks.pin7=mk.pin7 and mks.pin8=mk.pin8 "+
                                            "join " + schemaName + ".m_village_census as mv on "+
                                            "mks.ccode=mv.ccode "+
                                            "where mks.ccode='"+ccode+"' and mks.seller_khata_no='" + Convert.ToString(dr["khata_no"]) + "' and mk.mut_no>mv.pending_mut_no_cnt "+
                                            " and mk.or_code4 in (0,1) "+
                                            "union "+
                                            "SELECT count(*)	FROM " + schemaName + ".mut_kharedi_seller_khata as mks join " + schemaName + ".mut_kharedi as mk on " +
                                            "mks.ccode=mk.ccode and mks.pin=mk.pin and mks.pin1=mk.pin1 and mks.pin2=mk.pin2 and mks.pin3=mk.pin3 "+
                                            " and mks.pin4=mk.pin4 and mks.pin5=mk.pin5 and mks.pin6=mk.pin6 and mks.pin7=mk.pin7 and mks.pin8=mk.pin8 "+
                                            "join " + schemaName + ".m_village_census as mv on "+
                                            "mks.ccode=mv.ccode "+
                                            "where mks.ccode='"+ccode+"' and mks.khata_no='" + Convert.ToString(dr["khata_no"]) + "' and mk.mut_no>mv.pending_mut_no_cnt "+
                                            " and mk.or_code4 in (0,1)) tmp ");
                                if(ds_pending_mutations!=null && Convert.ToInt32(ds_pending_mutations.Tables[0].Rows[0][0])>0)
                                {
                                    ds_copy.Tables[0].Rows.Remove(ds_copy.Tables[0].Select("khata_no='" + Convert.ToString(dr["khata_no"]) + "'")[0]);
                                    continue;
                                }

                                //ahwal 7 validation
                                int rptKhataType_flag = 0;
                       //         DataSet rptKhataType = common.funReturnDataSet(objUser.district_code, "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) as cnt from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b " +
                       //" where ccode='" + ccode + "' and khata_no='" + dr["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='2' or a.khata_type='3' or a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
                       //" group by a.khata_no,a.khata_type,b.khata_description  having count(a.khata_no::int)=1 order by (a.khata_no::int)) union " +

                       //"( select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b " +
                       //" where ccode='" + ccode + "'  and khata_no='" + dr["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='1') and a.marked<>'Y'  and a.old_mut_no<" + imaginary_mut_no + " " +
                       //" group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +

                       //"(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b where ccode='" + ccode + "'  and khata_no='" + dr["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
                       //" group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +
                       //" ( select distinct a.khata_no::int,a.khata_type,'' as khata_description,count(a.*) from " + schemaName + ".holder_detail as a join " + schemaName + ".holder_detail as b " +
                       //" on a.ccode=b.ccode and a.khata_no=b.khata_no and a.khata_type<>b.khata_type and a.marked=b.marked " +
                       //" where a.ccode='" + ccode + "'  and a.khata_no='" + dr["khata_no"] + "' and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " group by a.khata_no,a.khata_type,khata_description having count(*)>1 order by khata_no)");

                                DataSet rptKhataType = common.funReturnDataSet(objUser.district_code, "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) as cnt from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b " +
                      " where ccode='" + ccode + "' and khata_no='" + dr["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='2' or a.khata_type='3' or a.khata_type='0')  and a.old_mut_no<" + imaginary_mut_no + " " +
                      " group by a.khata_no,a.khata_type,b.khata_description  having count(a.khata_no::int)=1 order by (a.khata_no::int)) union " +

                      "( select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b " +
                      " where ccode='" + ccode + "'  and khata_no='" + dr["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='1')   and a.old_mut_no<" + imaginary_mut_no + " " +
                      " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +

                      "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b where ccode='" + ccode + "'  and khata_no='" + dr["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='0')  and a.old_mut_no<" + imaginary_mut_no + " " +
                      " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +
                      " ( select distinct a.khata_no::int,a.khata_type,'' as khata_description,count(a.*) from " + schemaName + ".holder_detail as a join " + schemaName + ".holder_detail as b " +
                      " on a.ccode=b.ccode and a.khata_no=b.khata_no and a.khata_type<>b.khata_type and a.marked=b.marked " +
                      " where a.ccode='" + ccode + "'  and a.khata_no='" + dr["khata_no"] + "'  and a.old_mut_no<" + imaginary_mut_no + " group by a.khata_no,a.khata_type,khata_description having count(*)>1 order by khata_no)");


                                if (rptKhataType.Tables[0].Rows.Count >= 1)
                                    rptKhataType_flag = 1;

                                if (rptKhataType_flag == 1)
                                {
                                    ds_copy.Tables[0].Rows.Remove(ds_copy.Tables[0].Select("khata_no='" + Convert.ToString(dr["khata_no"]) + "'")[0]);
                                    continue;
                                }

                                //zero khata validation
                                string blank_area = common.funReturnSingleValue(objUser.district_code, schemaName + ".form7_khata", " case when (sum(total_area_h)=0) Then true else false end as result", "ccode='" + ccode + "' and marked!='Y' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'   and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (Select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + schemaName + ".form7_khata where ccode='" + ccode + "' and khata_no='500001') group by pin,pin1,pin2,pin3,pin4,pin5,pin7,pin8", "");
                                if (Convert.ToBoolean(blank_area) == true)
                                {
                                    ds_copy.Tables[0].Rows.Remove(ds_copy.Tables[0].Select("khata_no='" + Convert.ToString(dr["khata_no"]) + "'")[0]);
                                    continue;
                                }

                                //ahwal5 validation
                                foreach (DataRow dr1 in ds_pins.Tables[0].Rows)
                                {
                                    int rpt5_flag = 0;
                                    DataSet holder_detail = common.funReturnDataSet(objUser.district_code, "SELECT distinct ccode,khata_no,fname||' '||mname||' '||lname||' '||topan_name as full_name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 FROM " + schemaName + ".form7_khata WHERE ccode='" + ccode + "'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "' AND (khata_no,fname,mname,lname,topan_name) Not IN (select khata_no,fname,mname,lname,topan_name   from " + schemaName + ".holder_detail where ccode='" + ccode + "'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "'  )  and pin='" + Convert.ToString(dr1["pin"]) + "' and pin1='" + Convert.ToString(dr1["pin1"]) + "' and pin2='" + Convert.ToString(dr1["pin2"]) + "' and pin3='" + Convert.ToString(dr1["pin3"]) + "' and pin4='" + Convert.ToString(dr1["pin4"]) + "' and pin5='" + Convert.ToString(dr1["pin5"]) + "' and  pin6='" + Convert.ToString(dr1["pin6"]) + "' and pin7='" + Convert.ToString(dr1["pin7"]) + "'  and pin8='" + Convert.ToString(dr1["pin8"]) + "'");
                                    if (holder_detail.Tables[0].Rows.Count >= 1)
                                        rpt5_flag = 1;

                                    DataSet ds1 = common.funReturnDataSet(objUser.district_code, "select distinct ccode,khata_no::int,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,name from (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg( distinct fname||' '||mname||' '||lname||' '||topan_name,',' order by fname||' '||mname||' '||lname||' '||topan_name) as name from  " + schemaName + ".form7_khata where ccode='" + ccode + "' and  khata_no='" + Convert.ToString(dr["khata_no"]) + "' group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) as tbl where  (ccode,khata_no,name) not in (select ccode,khata_no,string_agg(distinct fname||' '||mname||' '||lname||' '||topan_name ,','order by fname||' '||mname||' '||lname||' '||topan_name)  from " + schemaName + ".holder_detail where ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' group by ccode,khata_no) and  khata_no='" + Convert.ToString(dr["khata_no"]) + "' and pin='" + Convert.ToString(dr1["pin"]) + "' and pin1='" + Convert.ToString(dr1["pin1"]) + "' and pin2='" + Convert.ToString(dr1["pin2"]) + "' and pin3='" + Convert.ToString(dr1["pin3"]) + "' and pin4='" + Convert.ToString(dr1["pin4"]) + "' and pin5='" + Convert.ToString(dr1["pin5"]) + "' and  pin6='" + Convert.ToString(dr1["pin6"]) + "' and pin7='" + Convert.ToString(dr1["pin7"]) + "'  and pin8='" + Convert.ToString(dr1["pin8"]) + "'  ");
                                    if (ds1.Tables[0].Rows.Count >= 1)
                                        rpt5_flag = 1;

                                    if (rpt5_flag == 1)
                                    {
                                        ds_copy.Tables[0].Rows.Remove(ds_copy.Tables[0].Select("khata_no='" + Convert.ToString(dr["khata_no"]) + "'")[0]);
                                        break;
                                    }

                                }
                            }

                        }

                        dbTransaction.Commit();

                    }
                }
                connection.Close();
            }
            return ds_copy;
        }



        public string check_khata(string ccode, string schemaName, string khata_no)
        {
           
            string imaginary_mut_no_flag = common.funReturnSingleValue(objUser.district_code, schemaName.ToString() + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + ccode + "'", "");
            string imaginary_mut_no = "100000";
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                imaginary_mut_no = "100000";
            }
            else
            {
                imaginary_mut_no = "5000000";
            }

            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(objUser.district_code)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val);;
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
                        int i = 0;
                       
                            i++;
                            DataSet ds_pins = common.funReturnDataSet(objUser.district_code, "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + schemaName + ".form7_khata where ccode='" + ccode + "' and khata_no='" + khata_no + "' and marked<>'Y'");

                            if (ds_pins != null && ds_pins.Tables[0].Rows.Count>0)
                            {

                                DataSet ds_pending_mutations = common.funReturnDataSet(objUser.district_code, "select distinct mut_no from (SELECT distinct mk.mut_no	FROM " + schemaName + ".mut_kharedi_seller as mks join " + schemaName + ".mut_kharedi as mk on " +
                                            "mks.ccode=mk.ccode and mks.pin=mk.pin and mks.pin1=mk.pin1 and mks.pin2=mk.pin2 and mks.pin3=mk.pin3 " +
                                            " and mks.pin4=mk.pin4 and mks.pin5=mk.pin5 and mks.pin6=mk.pin6 and mks.pin7=mk.pin7 and mks.pin8=mk.pin8 " +
                                            "join " + schemaName + ".m_village_census as mv on " +
                                            "mks.ccode=mv.ccode " +
                                            "where mks.ccode='" + ccode + "' and mks.seller_khata_no='" + khata_no + "' and mk.mut_no>mv.pending_mut_no_cnt " +
                                            " and mk.or_code4 in (0,1) " +
                                            "union " +
                                            "SELECT distinct mk.mut_no	FROM " + schemaName + ".mut_kharedi_seller_khata as mks join " + schemaName + ".mut_kharedi as mk on " +
                                            "mks.ccode=mk.ccode and mks.pin=mk.pin and mks.pin1=mk.pin1 and mks.pin2=mk.pin2 and mks.pin3=mk.pin3 " +
                                            " and mks.pin4=mk.pin4 and mks.pin5=mk.pin5 and mks.pin6=mk.pin6 and mks.pin7=mk.pin7 and mks.pin8=mk.pin8 " +
                                            "join " + schemaName + ".m_village_census as mv on " +
                                            "mks.ccode=mv.ccode " +
                                            "where mks.ccode='" + ccode + "' and mks.khata_no='" + khata_no + "' and mk.mut_no>mv.pending_mut_no_cnt " +
                                            " and mk.or_code4 in (0,1)) tmp ");
                                if (ds_pending_mutations != null && ds_pending_mutations.Tables[0].Rows.Count > 0)
                                {
                                    string mut_list = "";
                                    foreach (DataRow dr in ds_pending_mutations.Tables[0].Rows)
                                    {
                                        mut_list += " "+ Convert.ToString(dr["mut_no"])+",";
;                                    }
                                    return "सुचना:- सदर खात्यावर फेरफार प्रलंबित आहे. (फेरफार क्रमांक : " + mut_list.TrimEnd(',') + " )";
                                }


                                int rptKhataType_flag = 0;
                       //         DataSet rptKhataType = common.funReturnDataSet(objUser.district_code, "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) as cnt from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b " +
                       //" where ccode='" + ccode + "' and khata_no='" + khata_no + "' and a.khata_type=b.khata_type and (a.khata_type='2' or a.khata_type='3' or a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
                       //" group by a.khata_no,a.khata_type,b.khata_description  having count(a.khata_no::int)=1 order by (a.khata_no::int)) union " +

                       //"( select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b " +
                       //" where ccode='" + ccode + "'  and khata_no='" + khata_no + "' and a.khata_type=b.khata_type and (a.khata_type='1') and a.marked<>'Y'  and a.old_mut_no<" + imaginary_mut_no + " " +
                       //" group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +

                       //"(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b where ccode='" + ccode + "'  and khata_no='" + khata_no + "' and a.khata_type=b.khata_type and (a.khata_type='0') and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " " +
                       //" group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +
                       //" ( select distinct a.khata_no::int,a.khata_type,'' as khata_description,count(a.*) from " + schemaName + ".holder_detail as a join " + schemaName + ".holder_detail as b " +
                       //" on a.ccode=b.ccode and a.khata_no=b.khata_no and a.khata_type<>b.khata_type and a.marked=b.marked " +
                       //" where a.ccode='" + ccode + "'  and a.khata_no='" + khata_no + "' and a.marked<>'Y' and a.old_mut_no<" + imaginary_mut_no + " group by a.khata_no,a.khata_type,khata_description having count(*)>1 order by khata_no)");
                        
                        //-----------06-12-2019--change in query----------------------

                               // DataSet rptKhataType = common.funReturnDataSet(objUser.district_code, "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) as cnt from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b " +
                               //" where ccode='" + ccode + "' and khata_no='" + khata_no + "' and a.khata_type=b.khata_type and (a.khata_type='2' or a.khata_type='3' or a.khata_type='0')  and a.old_mut_no<" + imaginary_mut_no + " " +
                               //" group by a.khata_no,a.khata_type,b.khata_description  having count(a.khata_no::int)=1 order by (a.khata_no::int)) union " +

                               //"( select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b " +
                               //" where ccode='" + ccode + "'  and khata_no='" + khata_no + "' and a.khata_type=b.khata_type and (a.khata_type='1')   and a.old_mut_no<" + imaginary_mut_no + " " +
                               //" group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +

                               //"(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + schemaName + ".holder_detail a," + schemaName + ".m_khata_type b where ccode='" + ccode + "'  and khata_no='" + khata_no + "' and a.khata_type=b.khata_type and (a.khata_type='0')  and a.old_mut_no<" + imaginary_mut_no + " " +
                               //" group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +
                               //" ( select distinct a.khata_no::int,a.khata_type,'' as khata_description,count(a.*) from " + schemaName + ".holder_detail as a join " + schemaName + ".holder_detail as b " +
                               //" on a.ccode=b.ccode and a.khata_no=b.khata_no and a.khata_type<>b.khata_type and a.marked=b.marked " +
                               //" where a.ccode='" + ccode + "'  and a.khata_no='" + khata_no + "'  and a.old_mut_no<" + imaginary_mut_no + " group by a.khata_no,a.khata_type,khata_description having count(*)>1 order by khata_no)");

                               //28-11-2025  Changes in query 

                                DataSet rptKhataType = common.funReturnDataSet(objUser.district_code, "(SELECT * FROM ( SELECT * FROM ( SELECT * FROM ((SELECT a.khata_no, a.khata_type, b.khata_description, COUNT(a.*) AS cnt  FROM  " + schemaName + ".holder_detail a  " +
                                " LEFT JOIN   " + schemaName + ".m_khata_type b ON a.khata_type = b.khata_type   WHERE a.ccode = '" + ccode + "' AND khata_no='" + khata_no + "'  AND (a.khata_type IN ('2', '3', '0') OR a.khata_type > 18)  AND a.khata_no <> '500001'  " +
                                " AND a.khata_no <> ''  GROUP BY   a.khata_no, a.khata_type, b.khata_description  HAVING  COUNT(a.khata_no) = 1  ORDER BY   a.khata_no )UNION (SELECT a.khata_no, a.khata_type, b.khata_description, COUNT(a.*)   FROM   " + schemaName + ".holder_detail a  " +
                                " LEFT JOIN  " + schemaName + ".m_khata_type b ON a.khata_type = b.khata_type   WHERE  a.ccode = '" + ccode + "' AND khata_no='" + khata_no + "' AND (a.khata_type = '1' OR a.khata_type > 18)  AND a.khata_no <> '500001'   AND a.khata_no NOT LIKE '%TKN%'  " +
                                " AND a.khata_no <> ''  GROUP BY  a.khata_no, a.khata_type, b.khata_description  HAVING  COUNT(a.khata_no) > 1   ORDER BY   a.khata_no )UNION (SELECT  a.khata_no,a.khata_type,b.khata_description, COUNT(a.*) FROM   " + schemaName + ".holder_detail a " +
                                " LEFT JOIN   " + schemaName + ".m_khata_type b ON a.khata_type = b.khata_type   WHERE   a.ccode = '" + ccode + "' AND khata_no='" + khata_no + "' AND (a.khata_type = '0' OR a.khata_type > 18)  AND a.khata_no <> '500001' AND a.khata_no NOT LIKE '%TKN%'  AND a.khata_no <> ''  " +
                                " GROUP BY  a.khata_no, a.khata_type, b.khata_description  HAVING COUNT(a.khata_no) > 1  ORDER BY  a.khata_no )UNION ( SELECT  a.khata_no, a.khata_type,b.khata_description, COUNT(a.*) FROM  " + schemaName + ".holder_detail a  LEFT JOIN  " + schemaName + ".m_khata_type b ON a.khata_type = b.khata_type " +
                                " WHERE a.ccode = '" + ccode + "' AND khata_no='" + khata_no + "' AND a.khata_no <> '' AND ((b.khata_type NOT IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 18) OR (b.khata_type = 16 AND b.khata_description <> 'खाजगी कंपनी')) OR b.khata_type > 18 )   AND a.khata_no <> '500001' " +
                                " GROUP BY   a.khata_no, a.khata_type, b.khata_description  ORDER BY a.khata_no ) UNION  (   SELECT  a.khata_no, b.khata_type, c.khata_description, COUNT(b.*) AS cnt  FROM  (SELECT khata_no  FROM  (SELECT DISTINCT khata_type, khata_no  FROM " + schemaName + ".holder_detail  WHERE ccode = '" + ccode + "' AND khata_no='" + khata_no + "'  " +
                                " GROUP BY khata_type, khata_no  ORDER BY khata_no) AS x GROUP BY khata_no HAVING COUNT(khata_no) > 1) AS a," + schemaName + ".holder_detail b,  " + schemaName + ".m_khata_type c WHERE  b.ccode = '" + ccode + "' AND b.khata_no='" + khata_no + "'  AND a.khata_no = b.khata_no AND b.khata_type = c.khata_type AND b.khata_no NOT LIKE '%TKN%' AND b.khata_no <> '' " +
                                " GROUP BY  a.khata_no, b.khata_type, c.khata_description )) AS x ORDER BY khata_no ) aa WHERE (khata_no::int) Not In (Select distinct khata_no::int from " + schemaName + ".holder_detail where ccode  ='" + ccode + "' and  (  khata_no::int )  not  in (  select distinct  khata_no::int from  " + schemaName + ".form7_khata " +
                                " where ccode  ='" + ccode + "' AND khata_no='" + khata_no + "'  ) and khata_no::int  NOT IN (( SELECT khata_no::int FROM ( SELECT DISTINCT a.buyer_khata_no AS khata_no FROM " + schemaName + ".mut_kharedi_buyer a, " + schemaName + ".mut_kharedi b  WHERE a.ccode = '" + ccode + "' AND khata_no='" + khata_no + "' " +
                                " AND a.ccode = b.ccode AND a.mut_no = b.mut_no  AND b.or_code4 IN (1, 0)  UNION  SELECT DISTINCT a.khata_no  FROM " + schemaName + ".mut_kharedi_buyer a, " + schemaName + ".mut_kharedi b   WHERE a.ccode = '" + ccode + "' AND khata_no='" + khata_no + "' AND a.ccode = b.ccode  AND a.mut_no = b.mut_no " +
                                " AND b.or_code4 IN (1, 0) UNION SELECT DISTINCT a.khata_no FROM " + schemaName + ".mut_kharedi_buyer_khata a, " + schemaName + ".mut_kharedi b  WHERE a.ccode = '" + ccode + "' AND khata_no='" + khata_no + "' AND a.ccode = b.ccode AND a.mut_no = b.mut_no  AND b.or_code4 IN (1, 0) " +
                                " UNION SELECT DISTINCT a.khata_no FROM " + schemaName + ".edit_form7_khata a, " + schemaName + ".edit_mut b WHERE a.ccode = '" + ccode + "' AND a.ccode = b.ccode AND a.ccode = b.ccode AND a.pin = b.pin AND a.pin1 = b.pin1 AND a.pin2 = b.pin2 AND a.pin3 = b.pin3 AND a.pin4 = b.pin4 AND a.pin5 = b.pin5 AND a.pin6 = b.pin6 AND a.pin7 = b.pin7 AND a.pin8 = b.pin8 " +
                                " AND b.marked_flag = 'Edit' AND b.confirm_flag = ''  AND b.approve_flag = '' UNION SELECT DISTINCT khata_no FROM " + schemaName + ".tblpartydetails a  LEFT JOIN " + schemaName + ".tblinputentry b ON a.documentnumber = b.documentnumber AND a.docyear = b.docyear " +
                                " WHERE b.censuscode = '" + ccode + "' AND b.mutationno IS NULL AND a.partytype = 'P' ) AS z  WHERE (z.khata_no NOT LIKE '%-%' AND z.khata_no <> '0' AND z.khata_no <> '' AND z.khata_no <> ' ' AND z.khata_no <> '-' AND z.khata_no NOT LIKE '%TKN%' AND " +
                                " z.khata_no NOT LIKE '% ' AND z.khata_no NOT LIKE ' %' AND z.khata_no NOT LIKE '0%' AND z.khata_no NOT LIKE '% %' AND z.khata_no NOT LIKE '% %') )  ))) gg )");


                                if (rptKhataType.Tables[0].Rows.Count >= 1)
                                    rptKhataType_flag = 1;

                                if (rptKhataType_flag == 1)
                                {
                                    return "सुचना:- अहवाल - ७ (चुकीचे निवडलेले खाता प्रकार) मध्ये त्रुटी आहे";
                                }


                                string blank_area = common.funReturnSingleValue(objUser.district_code, schemaName + ".form7_khata", " case when (sum(total_area_h+potkharaba)=0) Then true else false end as result", "ccode='" + ccode + "' and marked!='Y' and khata_no='" + khata_no + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (Select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + schemaName + ".form7_khata where ccode='" + ccode + "' and marked!='Y' and khata_no='" + khata_no + "')  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (Select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + schemaName + ".form7_khata where ccode='" + ccode + "' and khata_no='500001') group by pin,pin1,pin2,pin3,pin4,pin5,pin7,pin8", "");
                                if (Convert.ToBoolean(blank_area) == true)
                                {
                                    return "खात्यावरील एकूण क्षेत्र ० आहे";
                                }


                                foreach (DataRow dr1 in ds_pins.Tables[0].Rows)
                                {
                                    int rpt5_flag = 0;
                                    DataSet holder_detail = common.funReturnDataSet(objUser.district_code, "SELECT distinct ccode,khata_no,fname||' '||mname||' '||lname||' '||topan_name as full_name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 FROM " + schemaName + ".form7_khata WHERE ccode='" + ccode + "'  and khata_no='" + khata_no + "' AND (khata_no,fname,mname,lname,topan_name) Not IN (select khata_no,fname,mname,lname,topan_name   from " + schemaName + ".holder_detail where ccode='" + ccode + "'  and khata_no='" + khata_no + "'  )  and pin='" + Convert.ToString(dr1["pin"]) + "' and pin1='" + Convert.ToString(dr1["pin1"]) + "' and pin2='" + Convert.ToString(dr1["pin2"]) + "' and pin3='" + Convert.ToString(dr1["pin3"]) + "' and pin4='" + Convert.ToString(dr1["pin4"]) + "' and pin5='" + Convert.ToString(dr1["pin5"]) + "' and  pin6='" + Convert.ToString(dr1["pin6"]) + "' and pin7='" + Convert.ToString(dr1["pin7"]) + "'  and pin8='" + Convert.ToString(dr1["pin8"]) + "'");
                                    if (holder_detail.Tables[0].Rows.Count >= 1)
                                        rpt5_flag = 1;

                                    DataSet ds1 = common.funReturnDataSet(objUser.district_code, "select distinct ccode,khata_no::int,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,name from (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg( distinct fname||' '||mname||' '||lname||' '||topan_name,',' order by fname||' '||mname||' '||lname||' '||topan_name) as name from  " + schemaName + ".form7_khata where ccode='" + ccode + "' and  khata_no='" + khata_no + "' group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) as tbl where  (ccode,khata_no,name) not in (select ccode,khata_no,string_agg(distinct fname||' '||mname||' '||lname||' '||topan_name ,','order by fname||' '||mname||' '||lname||' '||topan_name)  from " + schemaName + ".holder_detail where ccode='" + ccode + "' and khata_no='" + khata_no + "' group by ccode,khata_no) and  khata_no='" + khata_no + "' and pin='" + Convert.ToString(dr1["pin"]) + "' and pin1='" + Convert.ToString(dr1["pin1"]) + "' and pin2='" + Convert.ToString(dr1["pin2"]) + "' and pin3='" + Convert.ToString(dr1["pin3"]) + "' and pin4='" + Convert.ToString(dr1["pin4"]) + "' and pin5='" + Convert.ToString(dr1["pin5"]) + "' and  pin6='" + Convert.ToString(dr1["pin6"]) + "' and pin7='" + Convert.ToString(dr1["pin7"]) + "'  and pin8='" + Convert.ToString(dr1["pin8"]) + "' and   ( ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + schemaName + ".form7_khata where ccode ='" + ccode + "'  and khata_no='500001') ");
                                    if (ds1.Tables[0].Rows.Count >= 1)
                                        rpt5_flag = 1;

                                    if (rpt5_flag == 1)
                                    {
                                        return "सुचना:- अहवाल - ५ (७/१२ व खाता रजिस्टर मधील नावांचा फ़रक) मध्ये किंवा अतिरिक्त अहवाल ५ (खाते रजिस्टर मधे एकाच व्यक्तीचे नाव २ पद्धतीने लिहिले आहे व ७/१२ वर दोन पैकी एका नावाचा उल्लेख आहे) मधे त्रुटी आहे";
                                    }

                                }
                            }

                        

                        dbTransaction.Commit();

                    }
                }
                connection.Close();
            }
            return "";
        }


        public void khata_seperation(string ccode, string schema_name, string user_name, string khata_no)
        {
            DataSet ds1;
            if (khata_no == "")
            {
                //case 1: khata type is joint but only one name live on 7/12
                ds1 = common.funReturnDataSet(objUser.district_code, "select distinct * from (select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no::int,count(distinct ccode||khata_no) from " + schema_name + ".form7_khata " +
                           "where ccode='" + ccode + "' and marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " +
                            schema_name + ".holder_detail where ccode='" + ccode + "' and khata_type in ('2','3') group by khata_no) " +
                           " group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no having count(*)=1 order by khata_no::int) as t2 order by khata_no");
                ds1 = check_khata(ccode, schema_name, ds1);
            }
            else
            {
                ds1 = common.funReturnDataSet(objUser.district_code, "select distinct * from (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no::int,count(ccode||khata_no) from " + schema_name + ".form7_khata " +
                          "where ccode='" + ccode + "' and marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " +
                           schema_name + ".holder_detail where ccode='" + ccode + "' and khata_no='" + khata_no + "' and khata_type in ('2','3') group by khata_no) " +
                          " group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no having count(*)=1 order by khata_no::int) as t2 order by khata_no");
            }

           

            if (ds1 != null && ds1.Tables[0].Rows.Count > 0)
            {
                

                int max_khata_no = common.funReturnSingleValueInt(objUser.district_code, schema_name + ".holder_detail", "max(khata_no::int)", "ccode='" + ccode + "' and khata_no<>'500001' and  khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>''", "");
                int maxx_khata_no = max_khata_no+1;
                foreach (DataRow dr in ds1.Tables[0].Rows)
                {


                    string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(objUser.district_code)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val);;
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
                                    common.funInserSingleValue(objUser.district_code, schema_name + ".form7_khata_khata_seperation", "", "Select *,'OLD',now() from  " + schema_name + ".form7_khata where ccode = '" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);
                                    common.funInserSingleValue(objUser.district_code, schema_name + ".holder_detail_khata_seperation", "", "Select *,'OLD',now() from  " + schema_name + ".holder_detail where ccode = '" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);

                                    DataSet ds_name_live = common.funReturnDataSet(objUser.district_code, schema_name + ".form7_khata", "distinct fname,mname,lname,topan_name", "ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y'", "");

                                    if (ds_name_live != null && ds_name_live.Tables[0].Rows.Count > 0 && !(ds_name_live.Tables[0].Rows.Count > 1))
                                    {
                                        string m_khata_no = "";//common.funReturnSingleValue(objUser.district_code, schema_name + ".holder_detail", "khata_no", "ccode='" + ccode + "' and fname='" + ds_name_live.Tables[0].Rows[0]["fname"] + "' and mname='" + ds_name_live.Tables[0].Rows[0]["mname"] + "' and lname='" + ds_name_live.Tables[0].Rows[0]["lname"] + "' and topan_name='" + ds_name_live.Tables[0].Rows[0]["topan_name"] + "' and khata_type='1'", "");
                                        
                                        
                                        if (m_khata_no == "")
                                        {
                                            max_khata_no += 1;
                                            common.funUpdateValueSevarthID(objUser.district_code, schema_name + ".form7_khata", "khata_no='" + max_khata_no + "'", "ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and  fname='" + ds_name_live.Tables[0].Rows[0]["fname"] + "' and mname='" + ds_name_live.Tables[0].Rows[0]["mname"] + "' and lname='" + ds_name_live.Tables[0].Rows[0]["lname"] + "' and topan_name='" + ds_name_live.Tables[0].Rows[0]["topan_name"] + "'", user_name, ref dbCommand);
                                            common.funInserSingleValueSevarthID(objUser.district_code, schema_name + ".holder_detail", "ccode,khata_no,fname,mname,lname,topan_name,khata_type", "'" + ccode + "','" + max_khata_no + "','" + ds_name_live.Tables[0].Rows[0]["fname"] + "','" + ds_name_live.Tables[0].Rows[0]["mname"] + "','" + ds_name_live.Tables[0].Rows[0]["lname"] + "','" + ds_name_live.Tables[0].Rows[0]["topan_name"] + "','1'", user_name, ref dbCommand);

                                            DataSet pins = common.funReturnDataSet(objUser.district_code, "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + schema_name + ".form7_khata where ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and  fname='" + ds_name_live.Tables[0].Rows[0]["fname"] + "' and mname='" + ds_name_live.Tables[0].Rows[0]["mname"] + "' and lname='" + ds_name_live.Tables[0].Rows[0]["lname"] + "' and topan_name='" + ds_name_live.Tables[0].Rows[0]["topan_name"] + "'");
                                            if (pins != null)
                                            {
                                                foreach (DataRow d in pins.Tables[0].Rows)
                                                {
                                                    common.funDeleteRecord(objUser.district_code, schema_name + ".ror_sign_tables", "ccode='" + ccode + "' and pin='" + Convert.ToString(d["pin"]) + "' and pin1='" + Convert.ToString(d["pin1"]) + "' and pin2='" + Convert.ToString(d["pin2"]) + "' and pin3='" + Convert.ToString(d["pin3"]) + "' and pin4='" + Convert.ToString(d["pin4"]) + "' and pin5='" + Convert.ToString(d["pin5"]) + "' and pin6='" + Convert.ToString(d["pin6"]) + "' and pin7='" + Convert.ToString(d["pin7"]) + "' and pin8='" + Convert.ToString(d["pin8"]) + "'");
                                                    common.funDeleteRecord(objUser.district_code, schema_name + ".ror_bulk_sign_data", "census_code='" + ccode + "' and pin='" + Convert.ToString(d["pin"]) + "' and pin1='" + Convert.ToString(d["pin1"]) + "' and pin2='" + Convert.ToString(d["pin2"]) + "' and pin3='" + Convert.ToString(d["pin3"]) + "' and pin4='" + Convert.ToString(d["pin4"]) + "' and pin5='" + Convert.ToString(d["pin5"]) + "' and pin6='" + Convert.ToString(d["pin6"]) + "' and pin7='" + Convert.ToString(d["pin7"]) + "' and pin8='" + Convert.ToString(d["pin8"]) + "'");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            common.funUpdateValueSevarthID(objUser.district_code, schema_name + ".form7_khata", "khata_no='" + m_khata_no + "'", "ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and  fname='" + ds_name_live.Tables[0].Rows[0]["fname"] + "' and mname='" + ds_name_live.Tables[0].Rows[0]["mname"] + "' and lname='" + ds_name_live.Tables[0].Rows[0]["lname"] + "' and topan_name='" + ds_name_live.Tables[0].Rows[0]["topan_name"] + "'", user_name, ref dbCommand);

                                            DataSet pins = common.funReturnDataSet(objUser.district_code, "select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + schema_name + ".form7_khata where ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and  fname='" + ds_name_live.Tables[0].Rows[0]["fname"] + "' and mname='" + ds_name_live.Tables[0].Rows[0]["mname"] + "' and lname='" + ds_name_live.Tables[0].Rows[0]["lname"] + "' and topan_name='" + ds_name_live.Tables[0].Rows[0]["topan_name"] + "'");
                                            if (pins != null)
                                            {
                                                foreach (DataRow d in pins.Tables[0].Rows)
                                                {
                                                    common.funDeleteRecord(objUser.district_code, schema_name + ".ror_sign_tables", "ccode='" + ccode + "' and pin='" + Convert.ToString(d["pin"]) + "' and pin1='" + Convert.ToString(d["pin1"]) + "' and pin2='" + Convert.ToString(d["pin2"]) + "' and pin3='" + Convert.ToString(d["pin3"]) + "' and pin4='" + Convert.ToString(d["pin4"]) + "' and pin5='" + Convert.ToString(d["pin5"]) + "' and pin6='" + Convert.ToString(d["pin6"]) + "' and pin7='" + Convert.ToString(d["pin7"]) + "' and pin8='" + Convert.ToString(d["pin8"]) + "'");
                                                    common.funDeleteRecord(objUser.district_code, schema_name + ".ror_bulk_sign_data", "census_code='" + ccode + "' and pin='" + Convert.ToString(d["pin"]) + "' and pin1='" + Convert.ToString(d["pin1"]) + "' and pin2='" + Convert.ToString(d["pin2"]) + "' and pin3='" + Convert.ToString(d["pin3"]) + "' and pin4='" + Convert.ToString(d["pin4"]) + "' and pin5='" + Convert.ToString(d["pin5"]) + "' and pin6='" + Convert.ToString(d["pin6"]) + "' and pin7='" + Convert.ToString(d["pin7"]) + "' and pin8='" + Convert.ToString(d["pin8"]) + "'");

                                                }
                                            }

                                        }
                                    }

                                }
                                catch (Exception ex)
                                {
                                    if (!(dbTransaction == null))
                                    {
                                        dbTransaction.Rollback();
                                    }
                                    throw;
                                }
                                dbTransaction.Commit();

                            }
                        }
                        connection.Close();
                    }
                }

                int to_max_khata_no = common.funReturnSingleValueInt(objUser.district_code, schema_name + ".holder_detail", "max(khata_no::int)", "ccode='" + ccode + "' and khata_no<>'500001' and  khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>''", "");
              

                common.funInsertValue(objUser.district_code, schema_name + ".form7_khata_khata_seperation", "", "Select *,'NEW',now() from  " + schema_name + ".form7_khata where ccode = '" + ccode + "' and khata_no::int between " + maxx_khata_no + " and "+ to_max_khata_no);
                common.funInsertValue(objUser.district_code, schema_name + ".holder_detail_khata_seperation", "", "Select *,'NEW',now() from  " + schema_name + ".holder_detail where ccode = '" + ccode + "' and khata_no::int between " + maxx_khata_no + " and " + to_max_khata_no);

            }
            DataSet ds;
            if (khata_no == "")
            {
                //case 2: different groups of live persons found in same khata 
                ds = common.funReturnDataSet(objUser.district_code, "  select ccode,khata_no::int,count(*) from (select distinct ccode,khata_no,_name from "
                     + "(select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(fname||mname||lname||topan_name,',' order by fname,mname,lname,topan_name) "
                     + "as _name  from  " + schema_name + ".form7_khata  where ccode='" + ccode + "'"
                     + " and marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + schema_name + ".holder_detail where ccode='" + ccode + "' "
                     + " and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ) as tmp ) as tmp1 group by ccode,khata_no having count(*)>1 order by khata_no::int");
                ds = check_khata(ccode, schema_name, ds);
            }
            else
            {
                ds = common.funReturnDataSet(objUser.district_code, "  select ccode,khata_no::int,count(*) from (select distinct ccode,khata_no,_name from "
                    + "(select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(fname||mname||lname||topan_name,',' order by fname,mname,lname,topan_name) "
                    + "as _name  from  " + schema_name + ".form7_khata  where ccode='" + ccode + "'"
                    + " and marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + schema_name + ".holder_detail where ccode='" + ccode + "'  and khata_no='" + khata_no + "' "
                    + " and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ) as tmp ) as tmp1 group by ccode,khata_no having count(*)>1 order by khata_no::int");

            }

           

            if (ds != null && ds.Tables[0].Rows.Count>0)
            {
                int max_khata_no = common.funReturnSingleValueInt(objUser.district_code, schema_name + ".holder_detail", "max(khata_no::int)", "ccode='" + ccode + "' and khata_no<>'500001' and  khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>''", "");
                int maxx_khata_no = max_khata_no+1;
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    DataSet ds2 = common.funReturnDataSet(objUser.district_code, " select distinct ccode,khata_no,_name from "
                + "(select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(fname||mname||lname||topan_name,',' order by fname,mname,lname,topan_name) "
                + "as _name  from  " + schema_name + ".form7_khata  where ccode='" + ccode + "'"
                + " and marked<>'Y' and (khata_no,true) in (select khata_no,count(khata_no)>1 from " + schema_name + ".holder_detail where ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'"
                + " and khata_type in ('2','3') group by khata_no)  group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 ) as tmp ");

                    if (ds2 != null)
                    {
                        foreach (DataRow dr2 in ds2.Tables[0].Rows)
                        {
                            DataSet ds3 = common.funReturnDataSet(objUser.district_code, " select distinct khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + schema_name + ".form7_khata  where ccode='" + ccode + "' " +
                             " and (khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,true) in " +
                             "(select khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(fname||mname||lname||topan_name,',' order by " +
                             " fname,mname,lname,topan_name)='" + Convert.ToString(dr2["_name"]) + "' " +
                                "from " + schema_name + ".form7_khata  where ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr2["khata_no"]) + "' and marked<>'Y' " +
                               "group by khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)");

                            if (ds3 != null && ds3.Tables[0].Rows.Count > 0)
                            {

                                DataSet ds_live = common.funReturnDataSet(objUser.district_code, " select distinct fname,mname,lname,topan_name from " + schema_name + ".form7_khata  where ccode='" + ccode + "' and khata_no='" + Convert.ToString(ds3.Tables[0].Rows[0]["khata_no"]) + "' and pin='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin8"]) + "' and marked='' ");
                                DataSet ds_dead = common.funReturnDataSet(objUser.district_code, " select distinct fname,mname,lname,topan_name from " + schema_name + ".form7_khata  where ccode='" + ccode + "' and khata_no='" + Convert.ToString(ds3.Tables[0].Rows[0]["khata_no"]) + "' and pin='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds3.Tables[0].Rows[0]["pin8"]) + "' and marked='Y' ");

                                string live_khata_type = "1", dead_khata_type = "1";

                                if (ds_live != null && ds_live.Tables[0].Rows.Count > 1)
                                {
                                    live_khata_type = "2";
                                }
                                if (ds_dead != null && ds_dead.Tables[0].Rows.Count > 1)
                                {
                                    dead_khata_type = "2";
                                }
                                if (ds_live != null && ds_live.Tables[0].Rows.Count > 0)
                                {
                                    string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(objUser.district_code)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val);;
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
                                                    common.funInserSingleValue(objUser.district_code, schema_name + ".form7_khata_khata_seperation", "", "Select *,'OLD',now() from  " + schema_name + ".form7_khata where ccode = '" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);
                                                    common.funInserSingleValue(objUser.district_code, schema_name + ".holder_detail_khata_seperation", "", "Select *,'OLD',now() from  " + schema_name + ".holder_detail where ccode = '" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);


                                                    max_khata_no += 1;
                                                    foreach (DataRow d1 in ds_live.Tables[0].Rows)
                                                    {
                                                        common.funInserSingleValueSevarthID(objUser.district_code, schema_name + ".holder_detail", "ccode,khata_no,fname,mname,lname,topan_name,khata_type", "'" + ccode + "','" + max_khata_no + "','" + Convert.ToString(d1["fname"]) + "','" + Convert.ToString(d1["mname"]) + "','" + Convert.ToString(d1["lname"]) + "','" + Convert.ToString(d1["topan_name"]) + "','" + live_khata_type + "'", user_name, ref dbCommand);
                                                    }

                                                    foreach (DataRow d3 in ds3.Tables[0].Rows)
                                                    {

                                                        common.funDeleteRecord(objUser.district_code, schema_name + ".ror_sign_tables", "ccode='" + ccode + "' and pin='" + Convert.ToString(d3["pin"]) + "' and pin1='" + Convert.ToString(d3["pin1"]) + "' and pin2='" + Convert.ToString(d3["pin2"]) + "' and pin3='" + Convert.ToString(d3["pin3"]) + "' and pin4='" + Convert.ToString(d3["pin4"]) + "' and pin5='" + Convert.ToString(d3["pin5"]) + "' and pin6='" + Convert.ToString(d3["pin6"]) + "' and pin7='" + Convert.ToString(d3["pin7"]) + "' and pin8='" + Convert.ToString(d3["pin8"]) + "'");
                                                        common.funDeleteRecord(objUser.district_code, schema_name + ".ror_bulk_sign_data", "census_code='" + ccode + "' and pin='" + Convert.ToString(d3["pin"]) + "' and pin1='" + Convert.ToString(d3["pin1"]) + "' and pin2='" + Convert.ToString(d3["pin2"]) + "' and pin3='" + Convert.ToString(d3["pin3"]) + "' and pin4='" + Convert.ToString(d3["pin4"]) + "' and pin5='" + Convert.ToString(d3["pin5"]) + "' and pin6='" + Convert.ToString(d3["pin6"]) + "' and pin7='" + Convert.ToString(d3["pin7"]) + "' and pin8='" + Convert.ToString(d3["pin8"]) + "'");


                                                        common.funUpdateValueSevarthID(objUser.district_code, schema_name + ".form7_khata", "khata_no='" + max_khata_no + "'", "ccode='" + ccode + "' and khata_no='" + Convert.ToString(d3["khata_no"]) + "' and marked<>'Y' and  pin='" + Convert.ToString(d3["pin"]) + "' and pin1='" + Convert.ToString(d3["pin1"]) + "' and pin2='" + Convert.ToString(d3["pin2"]) + "' and pin3='" + Convert.ToString(d3["pin3"]) + "' and pin4='" + Convert.ToString(d3["pin4"]) + "' and pin5='" + Convert.ToString(d3["pin5"]) + "' and pin6='" + Convert.ToString(d3["pin6"]) + "' and pin7='" + Convert.ToString(d3["pin7"]) + "' and pin8='" + Convert.ToString(d3["pin8"]) + "'", user_name, ref dbCommand);

                                                    }

                                                    if (ds_dead != null && ds_dead.Tables[0].Rows.Count > 0)
                                                    {
                                                        max_khata_no += 1;
                                                        foreach (DataRow d1 in ds_dead.Tables[0].Rows)
                                                        {
                                                            common.funInserSingleValueSevarthID(objUser.district_code, schema_name + ".holder_detail", "ccode,khata_no,fname,mname,lname,topan_name,khata_type", "'" + ccode + "','" + max_khata_no + "','" + Convert.ToString(d1["fname"]) + "','" + Convert.ToString(d1["mname"]) + "','" + Convert.ToString(d1["lname"]) + "','" + Convert.ToString(d1["topan_name"]) + "','" + dead_khata_type + "'", user_name, ref dbCommand);
                                                        }
                                                        foreach (DataRow d3 in ds3.Tables[0].Rows)
                                                        {
                                                            common.funUpdateValueSevarthID(objUser.district_code, schema_name + ".form7_khata", "khata_no='" + max_khata_no + "'", "ccode='" + ccode + "' and khata_no='" + Convert.ToString(d3["khata_no"]) + "' and marked='Y' and  pin='" + Convert.ToString(d3["pin"]) + "' and pin1='" + Convert.ToString(d3["pin1"]) + "' and pin2='" + Convert.ToString(d3["pin2"]) + "' and pin3='" + Convert.ToString(d3["pin3"]) + "' and pin4='" + Convert.ToString(d3["pin4"]) + "' and pin5='" + Convert.ToString(d3["pin5"]) + "' and pin6='" + Convert.ToString(d3["pin6"]) + "' and pin7='" + Convert.ToString(d3["pin7"]) + "' and pin8='" + Convert.ToString(d3["pin8"]) + "'", user_name, ref dbCommand);

                                                        }
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    if (!(dbTransaction == null))
                                                    {
                                                        dbTransaction.Rollback();
                                                    }
                                                    throw;
                                                }
                                                dbTransaction.Commit();

                                            }
                                        }
                                        connection.Close();
                                    }
                                }
                            }
                        }
                    }
                }
                int to_max_khata_no = common.funReturnSingleValueInt(objUser.district_code, schema_name + ".holder_detail", "max(khata_no::int)", "ccode='" + ccode + "' and khata_no<>'500001' and  khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>''", "");
              

                common.funInsertValue(objUser.district_code, schema_name + ".form7_khata_khata_seperation", "", "Select *,'NEW',now() from  " + schema_name + ".form7_khata where ccode = '" + ccode + "' and khata_no::int between " + maxx_khata_no + " and " + to_max_khata_no);
                common.funInsertValue(objUser.district_code, schema_name + ".holder_detail_khata_seperation", "", "Select *,'NEW',now() from  " + schema_name + ".holder_detail where ccode = '" + ccode + "' and khata_no::int between " + maxx_khata_no + " and " + to_max_khata_no);

            }
        }

    }
}

