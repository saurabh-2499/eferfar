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

namespace NIC.WebLMISLibrary
{
    public  class cls712ColseOpen
    {
        clsCommonFunction obj;
        clscommonfunedit objclscommonfunedit ;
        clsHistory objHistory ;
        objCertify history = new objCertify();
        string loginid = string.Empty;

         clsUser objUser = new clsUser();

         public cls712ColseOpen(clsUser _objUser)
        {
             objUser = _objUser;
             objclscommonfunedit = new clscommonfunedit(objUser);
             objHistory = new clsHistory(objUser);
             obj = new clsCommonFunction(objUser);
        }

        public string certifyCloseOpen(objCertify openclose, DbCommand dbCmd4)
        {

            openclose.Flag = "true";
            DataSet DS_MK = new DataSet();
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            loginid = objclscommonfunedit.funReturnSingleValue(openclose.Database, openclose.Schema + ".m_officermast", "username", "ccode='" + openclose.Ccode + "' and user_type='2'", "");

            int mut_type = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".mutregister", "distinct mut_type", " mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "'", "");
            if (mut_type == 133)
            {
                 DS_MK = objclscommonfunedit.funReturnDataSet(openclose.Database, openclose.Schema + ".mut_kharedi", "*", "mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "'  and or_code3='75'", "");
            }
            else
            {
                 DS_MK = objclscommonfunedit.funReturnDataSet(openclose.Database, openclose.Schema + ".mut_kharedi", "*", "mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and or_code3='75'", "");
            }
            if (DS_MK != null && DS_MK.Tables.Count > 0 && DS_MK.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i <= DS_MK.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = openclose.Ccode;
                    history.Pin = DS_MK.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = DS_MK.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = DS_MK.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = DS_MK.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = DS_MK.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = DS_MK.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = DS_MK.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = DS_MK.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = DS_MK.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = openclose.Schema;
                    history.Database = openclose.Database;
                    history.Val = openclose.Val;
                    history.User = openclose.User;
                    objHistory.insertdata_history(history, dbCmd4);
                }
                
                objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".form7", "marked='', old_mut_no=mut_no, mut_no='" + openclose.Val + "'", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "'", loginid, ref dbCmd4);
                obj.funExecuteQuery(openclose.Database, "insert into  " + openclose.Schema + ".tblulpin(district_code, taluka_code, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, ulpin, ulpin_string, parent_ulpin,timestatus, div_code, div_desc,district_name,taluka_name,village_name, reversal_status,  sevarth_id, open_ccode, open_mut_no,open_mut_type,open_mut_cert_date, close_ccode,  close_mut_no, close_mut_cert_date) select distinct district_code, taluka_code, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, ulpin, ulpin_string, parent_ulpin, now() as  timestatus, div_code, div_desc,district_name,taluka_name,village_name, reversal_status,  sevarth_id,ccode AS open_ccode, " + Convert.ToString(openclose.Val) + " AS  open_mut_no, " + Convert.ToString(openclose.Mut_type) + " as open_mut_type,now() open_mut_cert_date, close_ccode,  close_mut_no, close_mut_cert_date from  " + openclose.Schema + ".tblulpin_inactive  where  ccode='" + openclose.Ccode + "' and  pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' ; Delete from  " + openclose.Schema + ".tblulpin_inactive  where  ccode='" + openclose.Ccode + "' and  pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' ;  ", ref dbCmd4);
                DataSet DS_MKB = objclscommonfunedit.funReturnDataSet(openclose.Database, openclose.Schema + ".mut_kharedi_buyer", "*", "mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and buyer_doc_type1='75'", "");
                if (DS_MKB != null && DS_MKB.Tables.Count > 0 && DS_MKB.Tables[0].Rows.Count > 0)
                {

                    int mut_no = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".form7_khata", "mut_no", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='500001'", "");
                    int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".form7_mut_no", "count(*)", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and mutation_no='" + mut_no + "'", "");
                    if (cnt_mut_no == 0)
                    {
                        objclscommonfunedit.funInserSingleValueSevarthID(openclose.Database, openclose.Schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + openclose.Ccode + "','" + openclose.Pin + "', '" + openclose.Pin1 + "','" + openclose.Pin2 + "' ,'" + openclose.Pin3 + "' ,'" + openclose.Pin4 + "' ,'" + openclose.Pin5 + "' ,'" + openclose.Pin6 + "' ,'" + openclose.Pin7 + "','" + openclose.Pin8 + "','" + openclose.Val + "','" + openclose.Val + "'", loginid, ref dbCmd4);
                    }

                    objclscommonfunedit.funDeleteRecordSevarthID(openclose.Database, openclose.Schema + ".form7_khata", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='500001'", loginid, ref dbCmd4);
                    for (int i = 0; i < DS_MKB.Tables[0].Rows.Count; i++)
                    {
                        // 09-01-2025
                        //objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".form7_khata", "marked='' ", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='" + DS_MKB.Tables[0].Rows[i]["khata_no"].ToString() + "' and trim(fname)='" + DS_MKB.Tables[0].Rows[i]["fname"].ToString().Trim() + "'  and trim(mname)='" + DS_MKB.Tables[0].Rows[i]["mname"].ToString().Trim() + "' and trim(lname)='" + DS_MKB.Tables[0].Rows[i]["lname"].ToString().Trim() + "' and trim(topan_name)='" + DS_MKB.Tables[0].Rows[i]["topan_name"].ToString().Trim() + "'", loginid, ref dbCmd4);
                        objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".form7_khata", "marked='' ", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='" + DS_MKB.Tables[0].Rows[i]["khata_no"].ToString() + "'  and REPLACE(fname, ' ','') = '" + DS_MKB.Tables[0].Rows[i]["fname"].ToString().Replace(" ", "") + "' " + " and REPLACE(mname, ' ', '') = '" + DS_MKB.Tables[0].Rows[i]["mname"].ToString().Replace(" ", "") + "' " + " and REPLACE(lname, ' ', '') = '" + DS_MKB.Tables[0].Rows[i]["lname"].ToString().Replace(" ", "") + "' " + " and REPLACE(topan_name, ' ', '') = '" + DS_MKB.Tables[0].Rows[i]["topan_name"].ToString().Replace(" ", "") + "'", loginid, ref dbCmd4);
                    }
                }
                objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".tblrordetails", "pending_mut_flag='F'", " ccode = '" + openclose.Ccode + "' and mutationno=" + openclose.Val + " and  pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "'   ", loginid, ref dbCmd4);
                objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + openclose.Ccode + "'and  mut_no=" + Convert.ToInt32(openclose.Val) + " and   pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "'", loginid, ref dbCmd4);
                objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + openclose.Ccode + "' and mut_no=" + Convert.ToInt32(openclose.Val) + " ", loginid, ref dbCmd4);
            
        }
            return "true";
        }



        public string certifyCloseOpen133(objCertify openclose, DbCommand dbCmd4)
        {

            openclose.Flag = "true";
            DataSet DS_MK = new DataSet();
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            loginid = objclscommonfunedit.funReturnSingleValue(openclose.Database, openclose.Schema + ".m_officermast", "username", "ccode='" + openclose.Ccode + "' and user_type='2'", "");

            int mut_type = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".mutregister", "distinct mut_type", " mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "'", "");
            if (mut_type == 133)
            {
                DS_MK = objclscommonfunedit.funReturnDataSet(openclose.Database, openclose.Schema + ".mut_kharedi", "*", "mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "'  and or_code3='75'", "");
            }

            if (DS_MK != null && DS_MK.Tables.Count > 0 && DS_MK.Tables[0].Rows.Count > 0)
            {

                for (int j = 0; j <= DS_MK.Tables[0].Rows.Count - 1; j++)
                {
                    history.Ccode = openclose.Ccode;
                    history.Pin = DS_MK.Tables[0].Rows[j]["pin"].ToString();
                    history.Pin1 = DS_MK.Tables[0].Rows[j]["pin1"].ToString();
                    history.Pin2 = DS_MK.Tables[0].Rows[j]["pin2"].ToString();
                    history.Pin3 = DS_MK.Tables[0].Rows[j]["pin3"].ToString();
                    history.Pin4 = DS_MK.Tables[0].Rows[j]["pin4"].ToString();
                    history.Pin5 = DS_MK.Tables[0].Rows[j]["pin5"].ToString();
                    history.Pin6 = DS_MK.Tables[0].Rows[j]["pin6"].ToString();
                    history.Pin7 = DS_MK.Tables[0].Rows[j]["pin7"].ToString();
                    history.Pin8 = DS_MK.Tables[0].Rows[j]["pin8"].ToString();
                    history.Schema = openclose.Schema;
                    history.Database = openclose.Database;
                    history.Val = openclose.Val;
                    history.User = openclose.User;
                    objHistory.insertdata_history(history, dbCmd4);


                    objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".form7", "marked='', old_mut_no=mut_no, mut_no='" + openclose.Val + "'", "ccode = '" + openclose.Ccode + "' and pin='" + DS_MK.Tables[0].Rows[j]["pin"].ToString() + "' and pin1='" + DS_MK.Tables[0].Rows[j]["pin1"].ToString() + "' and  pin2='" + DS_MK.Tables[0].Rows[j]["pin2"].ToString() + "' and pin3='" + DS_MK.Tables[0].Rows[j]["pin3"].ToString() + "' and pin4='" + DS_MK.Tables[0].Rows[j]["pin4"].ToString() + "' and pin5='" + DS_MK.Tables[0].Rows[j]["pin5"].ToString() + "' and pin6='" + DS_MK.Tables[0].Rows[j]["pin6"].ToString() + "'  and pin7='" + DS_MK.Tables[0].Rows[j]["pin7"].ToString() + "' and pin8 ='" + DS_MK.Tables[0].Rows[j]["pin8"].ToString() + "'", loginid, ref dbCmd4);

                    obj.funExecuteQuery(openclose.Database, "insert into  " + openclose.Schema + ".tblulpin(district_code, taluka_code, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, ulpin, ulpin_string, parent_ulpin,timestatus, div_code, div_desc,district_name,taluka_name,village_name, reversal_status,  sevarth_id, open_ccode, open_mut_no,open_mut_type,open_mut_cert_date, close_ccode,  close_mut_no, close_mut_cert_date) select distinct district_code, taluka_code, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, ulpin, ulpin_string, parent_ulpin, now() as  timestatus, div_code, div_desc,district_name,taluka_name,village_name, reversal_status,  sevarth_id,ccode AS open_ccode, " + Convert.ToString(openclose.Val) + " AS  open_mut_no, " + Convert.ToString(openclose.Mut_type) + " as open_mut_type,now() open_mut_cert_date, close_ccode,  close_mut_no, close_mut_cert_date from  " + openclose.Schema + ".tblulpin_inactive  where  ccode='" + openclose.Ccode + "' and  pin='" + DS_MK.Tables[0].Rows[j]["pin"].ToString() + "' and pin1='" + DS_MK.Tables[0].Rows[j]["pin1"].ToString() + "' and  pin2='" + DS_MK.Tables[0].Rows[j]["pin2"].ToString() + "' and pin3='" + DS_MK.Tables[0].Rows[j]["pin3"].ToString() + "' and pin4='" + DS_MK.Tables[0].Rows[j]["pin4"].ToString() + "' and pin5='" + DS_MK.Tables[0].Rows[j]["pin5"].ToString() + "' and pin6='" + DS_MK.Tables[0].Rows[j]["pin6"].ToString() + "'  and pin7='" + DS_MK.Tables[0].Rows[j]["pin7"].ToString() + "' and pin8 ='" + DS_MK.Tables[0].Rows[j]["pin8"].ToString() + "' ;  ", ref dbCmd4);
                    obj.funExecuteQuery(openclose.Database, "Delete from  " + openclose.Schema + ".tblulpin_inactive  where  ccode='" + openclose.Ccode + "' and  pin='" + DS_MK.Tables[0].Rows[j]["pin"].ToString() + "' and pin1='" + DS_MK.Tables[0].Rows[j]["pin1"].ToString() + "' and  pin2='" + DS_MK.Tables[0].Rows[j]["pin2"].ToString() + "' and pin3='" + DS_MK.Tables[0].Rows[j]["pin3"].ToString() + "' and pin4='" + DS_MK.Tables[0].Rows[j]["pin4"].ToString() + "' and pin5='" + DS_MK.Tables[0].Rows[j]["pin5"].ToString() + "' and pin6='" + DS_MK.Tables[0].Rows[j]["pin6"].ToString() + "'  and pin7='" + DS_MK.Tables[0].Rows[j]["pin7"].ToString() + "' and pin8 ='" + DS_MK.Tables[0].Rows[j]["pin8"].ToString() + "' ;  ", ref dbCmd4);

                    DataSet DS_MKB = objclscommonfunedit.funReturnDataSet(openclose.Database, openclose.Schema + ".mut_kharedi_buyer", " distinct * ", "mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "'  and buyer_doc_type1='75' and pin='" + DS_MK.Tables[0].Rows[j]["pin"].ToString() + "' and pin1='" + DS_MK.Tables[0].Rows[j]["pin1"].ToString() + "' and  pin2='" + DS_MK.Tables[0].Rows[j]["pin2"].ToString() + "' and pin3='" + DS_MK.Tables[0].Rows[j]["pin3"].ToString() + "' and pin4='" + DS_MK.Tables[0].Rows[j]["pin4"].ToString() + "' and pin5='" + DS_MK.Tables[0].Rows[j]["pin5"].ToString() + "' and pin6='" + DS_MK.Tables[0].Rows[j]["pin6"].ToString() + "'  and pin7='" + DS_MK.Tables[0].Rows[j]["pin7"].ToString() + "' and pin8 ='" + DS_MK.Tables[0].Rows[j]["pin8"].ToString() + "'", "");
                    if (DS_MKB != null && DS_MKB.Tables.Count > 0 && DS_MKB.Tables[0].Rows.Count > 0)
                    {


                        int mut_no = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".form7_khata", "mut_no", "ccode = '" + openclose.Ccode + "' and pin='" + DS_MKB.Tables[0].Rows[0]["pin"].ToString() + "' and pin1='" + DS_MKB.Tables[0].Rows[0]["pin1"].ToString() + "' and  pin2='" + DS_MKB.Tables[0].Rows[0]["pin2"].ToString() + "' and pin3='" + DS_MKB.Tables[0].Rows[0]["pin3"].ToString() + "' and pin4='" + DS_MKB.Tables[0].Rows[0]["pin4"].ToString() + "' and pin5='" + DS_MKB.Tables[0].Rows[0]["pin5"].ToString() + "' and pin6='" + DS_MKB.Tables[0].Rows[0]["pin6"].ToString() + "'  and pin7='" + DS_MKB.Tables[0].Rows[0]["pin7"].ToString() + "' and pin8 ='" + DS_MKB.Tables[0].Rows[0]["pin8"].ToString() + "' and khata_no='500001'", "");
                        int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".form7_mut_no", "count(*)", "ccode = '" + openclose.Ccode + "' and pin='" + DS_MKB.Tables[0].Rows[0]["pin"].ToString() + "' and pin1='" + DS_MKB.Tables[0].Rows[0]["pin1"].ToString() + "' and  pin2='" + DS_MKB.Tables[0].Rows[0]["pin2"].ToString() + "' and pin3='" + DS_MKB.Tables[0].Rows[0]["pin3"].ToString() + "' and pin4='" + DS_MKB.Tables[0].Rows[0]["pin4"].ToString() + "' and pin5='" + DS_MKB.Tables[0].Rows[0]["pin5"].ToString() + "' and pin6='" + DS_MKB.Tables[0].Rows[0]["pin6"].ToString() + "'  and pin7='" + DS_MKB.Tables[0].Rows[0]["pin7"].ToString() + "' and pin8 ='" + DS_MKB.Tables[0].Rows[0]["pin8"].ToString() + "' and mutation_no='" + mut_no + "'", "");
                        if (cnt_mut_no == 0)
                        {
                            objclscommonfunedit.funInserSingleValueSevarthID(openclose.Database, openclose.Schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + openclose.Ccode + "','" + DS_MKB.Tables[0].Rows[0]["pin"].ToString() + "', '" + DS_MKB.Tables[0].Rows[0]["pin1"].ToString() + "','" + DS_MKB.Tables[0].Rows[0]["pin2"].ToString() + "' ,'" + DS_MKB.Tables[0].Rows[0]["pin3"].ToString() + "' ,'" + DS_MKB.Tables[0].Rows[0]["pin4"].ToString() + "' ,'" + DS_MKB.Tables[0].Rows[0]["pin5"].ToString() + "' ,'" + DS_MKB.Tables[0].Rows[0]["pin6"].ToString() + "' ,'" + DS_MKB.Tables[0].Rows[0]["pin7"].ToString() + "','" + DS_MKB.Tables[0].Rows[0]["pin8"].ToString() + "','" + openclose.Val + "','" + openclose.Val + "'", loginid, ref dbCmd4);
                        }

                        objclscommonfunedit.funDeleteRecordSevarthID(openclose.Database, openclose.Schema + ".form7_khata", "ccode = '" + openclose.Ccode + "' and pin='" + DS_MKB.Tables[0].Rows[0]["pin"].ToString() + "' and pin1='" + DS_MKB.Tables[0].Rows[0]["pin1"].ToString() + "' and  pin2='" + DS_MKB.Tables[0].Rows[0]["pin2"].ToString() + "' and pin3='" + DS_MKB.Tables[0].Rows[0]["pin3"].ToString() + "' and pin4='" + DS_MKB.Tables[0].Rows[0]["pin4"].ToString() + "' and pin5='" + DS_MKB.Tables[0].Rows[0]["pin5"].ToString() + "' and pin6='" + DS_MKB.Tables[0].Rows[0]["pin6"].ToString() + "'  and pin7='" + DS_MKB.Tables[0].Rows[0]["pin7"].ToString() + "' and pin8 ='" + DS_MKB.Tables[0].Rows[0]["pin8"].ToString() + "' and khata_no='500001'", loginid, ref dbCmd4);
                        for (int i = 0; i < DS_MKB.Tables[0].Rows.Count; i++)
                        {
                            objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".form7_khata", "marked='' ", "ccode = '" + openclose.Ccode + "' and pin='" + DS_MKB.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + DS_MKB.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_MKB.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_MKB.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_MKB.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_MKB.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_MKB.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + DS_MKB.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + DS_MKB.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_MKB.Tables[0].Rows[i]["khata_no"].ToString() + "' and trim(fname)='" + DS_MKB.Tables[0].Rows[i]["fname"].ToString().Trim() + "'  and trim(mname)='" + DS_MKB.Tables[0].Rows[i]["mname"].ToString().Trim() + "' and trim(lname)='" + DS_MKB.Tables[0].Rows[i]["lname"].ToString().Trim() + "' and trim(topan_name)='" + DS_MKB.Tables[0].Rows[i]["topan_name"].ToString().Trim() + "'", loginid, ref dbCmd4);
                        }


                    }

                   

                    objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".tblrordetails", "pending_mut_flag='F'", " ccode = '" + openclose.Ccode + "' and mutationno=" + openclose.Val + " and  pin='" + DS_MK.Tables[0].Rows[j]["pin"].ToString() + "' and pin1='" + DS_MK.Tables[0].Rows[j]["pin1"].ToString() + "' and  pin2='" + DS_MK.Tables[0].Rows[j]["pin2"].ToString() + "' and pin3='" + DS_MK.Tables[0].Rows[j]["pin3"].ToString() + "' and pin4='" + DS_MK.Tables[0].Rows[j]["pin4"].ToString() + "' and pin5='" + DS_MK.Tables[0].Rows[j]["pin5"].ToString() + "' and pin6='" + DS_MK.Tables[0].Rows[j]["pin6"].ToString() + "'  and pin7='" + DS_MK.Tables[0].Rows[j]["pin7"].ToString() + "' and pin8 ='" + DS_MK.Tables[0].Rows[j]["pin8"].ToString() + "'   ", loginid, ref dbCmd4);
                    objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + openclose.Ccode + "'and  mut_no=" + Convert.ToInt32(openclose.Val) + " and   pin='" + DS_MK.Tables[0].Rows[j]["pin"].ToString() + "' and pin1='" + DS_MK.Tables[0].Rows[j]["pin1"].ToString() + "' and  pin2='" + DS_MK.Tables[0].Rows[j]["pin2"].ToString() + "' and pin3='" + DS_MK.Tables[0].Rows[j]["pin3"].ToString() + "' and pin4='" + DS_MK.Tables[0].Rows[j]["pin4"].ToString() + "' and pin5='" + DS_MK.Tables[0].Rows[j]["pin5"].ToString() + "' and pin6='" + DS_MK.Tables[0].Rows[j]["pin6"].ToString() + "'  and pin7='" + DS_MK.Tables[0].Rows[j]["pin7"].ToString() + "' and pin8 ='" + DS_MK.Tables[0].Rows[j]["pin8"].ToString() + "'", loginid, ref dbCmd4);
                   
                        
                }

                
                objclscommonfunedit.funUpdateValueSevarthID(openclose.Database, openclose.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + openclose.Ccode + "' and mut_no=" + Convert.ToInt32(openclose.Val) + " ", loginid, ref dbCmd4);
            }
                return "true";
            
        }



        public string pre_CloseOpen(objCertify openclose, DbCommand dbCmd4)
        {

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            loginid = objclscommonfunedit.funReturnSingleValue(openclose.Database, openclose.Schema + ".m_officermast", "username", "ccode='" + openclose.Ccode + "' and user_type='2'", "");

            DataSet DS_MK = objclscommonfunedit.funReturnDataSet(openclose.Database, openclose.Schema + ".mut_kharedi", "*", "mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and or_code3='75'", "");
            if (DS_MK != null && DS_MK.Tables.Count > 0 && DS_MK.Tables[0].Rows.Count > 0)
            {
                objclscommonfunedit.funUpdateValue(openclose.Database, openclose.Schema + ".pre_form7", "marked='', old_mut_no=mut_no, mut_no='" + openclose.Val + "'", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "'", ref dbCmd4);
                DataSet DS_MKB = objclscommonfunedit.funReturnDataSet(openclose.Database, openclose.Schema + ".mut_kharedi_buyer", "*", "mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and buyer_doc_type1='75'", "");
                if (DS_MKB != null && DS_MKB.Tables.Count > 0 && DS_MKB.Tables[0].Rows.Count > 0)
                {
                    int mut_no = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".pre_form7_khata", "mut_no", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='500001'", "");
                    int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".pre_form7_mut_no", "count(*)", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and mutation_no='" + mut_no + "'", "");
                    if (cnt_mut_no == 0)
                    {
                        objclscommonfunedit.funInserSingleValue(openclose.Database, openclose.Schema + ".pre_form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + openclose.Ccode + "','" + openclose.Pin + "', '" + openclose.Pin1 + "','" + openclose.Pin2 + "' ,'" + openclose.Pin3 + "' ,'" + openclose.Pin4 + "' ,'" + openclose.Pin5 + "' ,'" + openclose.Pin6 + "' ,'" + openclose.Pin7 + "','" + openclose.Pin8 + "','" + openclose.Val + "','" + openclose.Val + "'", ref dbCmd4);
                    }

                    objclscommonfunedit.funDeleteRecord(openclose.Database, openclose.Schema + ".pre_form7_khata", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='500001'", ref dbCmd4);
                    for (int i = 0; i < DS_MKB.Tables[0].Rows.Count; i++)
                    {
                        //08-01-2025
                        //objclscommonfunedit.funUpdateValue(openclose.Database, openclose.Schema + ".pre_form7_khata", "marked='' ", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='" + DS_MKB.Tables[0].Rows[i]["khata_no"].ToString() + "' and trim(fname)='" + DS_MKB.Tables[0].Rows[i]["fname"].ToString().Trim() + "'  and trim(mname)='" + DS_MKB.Tables[0].Rows[i]["mname"].ToString().Trim() + "' and trim(lname)='" + DS_MKB.Tables[0].Rows[i]["lname"].ToString().Trim() + "' and trim(topan_name)='" + DS_MKB.Tables[0].Rows[i]["topan_name"].ToString().Trim() + "'", ref dbCmd4);
                        objclscommonfunedit.funUpdateValue(openclose.Database, openclose.Schema + ".pre_form7_khata", "marked='' ", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='" + DS_MKB.Tables[0].Rows[i]["khata_no"].ToString() + "' and REPLACE(fname, ' ','') = '" + DS_MKB.Tables[0].Rows[i]["fname"].ToString().Replace(" ", "") + "' " + " and REPLACE(mname, ' ', '') = '" + DS_MKB.Tables[0].Rows[i]["mname"].ToString().Replace(" ", "") + "' " + " and REPLACE(lname, ' ', '') = '" + DS_MKB.Tables[0].Rows[i]["lname"].ToString().Replace(" ", "") + "' " + " and REPLACE(topan_name, ' ', '') = '" + DS_MKB.Tables[0].Rows[i]["topan_name"].ToString().Replace(" ", "") + "'", ref dbCmd4);
                    }
                }

            }
            return "true";
        }

        public string pre_th_CloseOpen(objCertify openclose, DbCommand dbCmd4)
        {

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            loginid = objclscommonfunedit.funReturnSingleValue(openclose.Database, openclose.Schema + ".m_officermast", "username", "ccode='" + openclose.Ccode + "' and user_type='2'", "");

            DataSet DS_MK = objclscommonfunedit.funReturnDataSet(openclose.Database, openclose.Schema + ".verify_mut_kharedi", "*", "mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and or_code3='75'", "");
            if (DS_MK != null && DS_MK.Tables.Count > 0 && DS_MK.Tables[0].Rows.Count > 0)
            {
                objclscommonfunedit.funUpdateValue(openclose.Database, openclose.Schema + ".pre_form7", "marked='', old_mut_no=mut_no, mut_no='" + openclose.Val + "'", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "'", ref dbCmd4);
                DataSet DS_MKB = objclscommonfunedit.funReturnDataSet(openclose.Database, openclose.Schema + ".verify_mut_kharedi_buyer", "*", "mut_no=" + openclose.Val + " and ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and buyer_doc_type1='75'", "");
                if (DS_MKB != null && DS_MKB.Tables.Count > 0 && DS_MKB.Tables[0].Rows.Count > 0)
                {
                    int mut_no = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".pre_form7_khata", "mut_no", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='500001'", "");
                    int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(openclose.Database, openclose.Schema + ".pre_form7_mut_no", "count(*)", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and mutation_no='" + mut_no + "'", "");
                    if (cnt_mut_no == 0)
                    {
                        objclscommonfunedit.funInserSingleValue(openclose.Database, openclose.Schema + ".pre_form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + openclose.Ccode + "','" + openclose.Pin + "', '" + openclose.Pin1 + "','" + openclose.Pin2 + "' ,'" + openclose.Pin3 + "' ,'" + openclose.Pin4 + "' ,'" + openclose.Pin5 + "' ,'" + openclose.Pin6 + "' ,'" + openclose.Pin7 + "','" + openclose.Pin8 + "','" + openclose.Val + "','" + openclose.Val + "'", ref dbCmd4);
                    }

                    objclscommonfunedit.funDeleteRecord(openclose.Database, openclose.Schema + ".pre_form7_khata", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='500001'", ref dbCmd4);
                    for (int i = 0; i < DS_MKB.Tables[0].Rows.Count; i++)
                    {
                        // 07-01-2025 
                        // objclscommonfunedit.funUpdateValue(openclose.Database, openclose.Schema + ".pre_form7_khata", "marked='' ", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='" + DS_MKB.Tables[0].Rows[i]["khata_no"].ToString() + "' and trim(fname)='" + DS_MKB.Tables[0].Rows[i]["fname"].ToString().Trim() + "'  and trim(mname)='" + DS_MKB.Tables[0].Rows[i]["mname"].ToString().Trim() + "' and trim(lname)='" + DS_MKB.Tables[0].Rows[i]["lname"].ToString().Trim() + "' and trim(topan_name)='" + DS_MKB.Tables[0].Rows[i]["topan_name"].ToString().Trim() + "'", ref dbCmd4);
                        objclscommonfunedit.funUpdateValue(openclose.Database, openclose.Schema + ".pre_form7_khata", "marked='' ", "ccode = '" + openclose.Ccode + "' and pin='" + openclose.Pin + "' and pin1='" + openclose.Pin1 + "' and  pin2='" + openclose.Pin2 + "' and pin3='" + openclose.Pin3 + "' and pin4='" + openclose.Pin4 + "' and pin5='" + openclose.Pin5 + "' and pin6='" + openclose.Pin6 + "'  and pin7='" + openclose.Pin7 + "' and pin8 ='" + openclose.Pin8 + "' and khata_no='" + DS_MKB.Tables[0].Rows[i]["khata_no"].ToString() + "' and REPLACE(fname, ' ','') = '" + DS_MKB.Tables[0].Rows[i]["fname"].ToString().Replace(" ", "") + "' " + " and REPLACE(mname, ' ', '') = '" + DS_MKB.Tables[0].Rows[i]["mname"].ToString().Replace(" ", "") + "' " + " and REPLACE(lname, ' ', '') = '" + DS_MKB.Tables[0].Rows[i]["lname"].ToString().Replace(" ", "") + "' " + " and REPLACE(topan_name, ' ', '') = '" + DS_MKB.Tables[0].Rows[i]["topan_name"].ToString().Replace(" ", "") + "'", ref dbCmd4);
                    }
                }

            }
            return "true";
        }


    }
    
}
