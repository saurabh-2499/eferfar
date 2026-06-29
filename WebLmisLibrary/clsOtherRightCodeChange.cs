using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIC.WebLMISLibrary
{
    public class clsOtherRightCodeChange
    {
        clscommonfunedit objclscommonedit ;
        clsHistory objHistory;
        objCertify history = new objCertify();

         clsUser objUser = new clsUser();

         public clsOtherRightCodeChange(clsUser _objUser)
        {
            objUser = _objUser;
             objclscommonedit = new clscommonfunedit(objUser);
             objHistory = new clsHistory(objUser);
        }

         public string FunSaveMutation_ORCode_Change(string _databaseName, string _schema, string _ccode, int _mut_no, string _deal_text, string _username, string aadeshno_date)
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val);;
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

                            objclscommonedit.funPopulateValueSevarthID(_schema, _schema + ".mut_kharedi", "ccode, mut_no,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "ccode, " + _mut_no + " as  mut_no,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "ccode  ='" + _ccode + "' and  tah_approval_status=true  and  tal_work_done=true and new_mut_no=0 and tah_approval_date is not  null and co_approval_status=false and co_approval_date is  null", _schema + ".tbl_change_orcode", _username, ref dbCommand);
                            objclscommonedit.funPopulateValueSevarthID(_schema, _schema + ".mut_deal", "ccode, mut_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,deal_text,deal_text_original_old", "ccode, " + _mut_no + " as  mut_no,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,'" + _deal_text.Replace("'", "''") + "','" + aadeshno_date + "'", "ccode  ='" + _ccode + "' and  tah_approval_status=true  and  tal_work_done=true and new_mut_no=0 and tah_approval_date is not  null and co_approval_status=false and co_approval_date is  null", _schema + ".tbl_change_orcode", _username, ref dbCommand);
                            objclscommonedit.funInserSingleValueSevarthID(_databaseName, _schema + ".mutregister", "ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date, talathi_id, mut_status_code", "'" + _ccode + "'," + _mut_no + ",now(),'110','कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे',now(),'" + _username + "',1", _username, ref dbCommand);
                            objclscommonedit.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_change_orcode", "new_mut_no=" + _mut_no + "", "ccode  ='" + _ccode + "' and new_mut_no=0 and   tah_approval_status =true  and tah_approval_date is  not  null and co_approval_status=false and   co_approval_date is null", _username, ref dbCommand);
                            objclscommonedit.funUpdateValue(_databaseName, _schema + ".m_village_census_check", "mut_no_flag=0,user_type=''", "ccode  ='" + _ccode + "'", ref dbCommand);
                            objclscommonedit.funUpdateValueSevarthID(_databaseName, _schema + ".m_village_census", "mut_no=" + _mut_no + "", "ccode  ='" + _ccode + "'", _username, ref dbCommand);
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
        public string FunSaveMutation_ORCode_Change_verify(string _databaseName, string _schema, string _ccode, int _mut_no, string _deal_text, string _username)
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", objUser.userName).Replace("0000", objUser.val);;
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
                            objclscommonedit.funPopulateValue(_schema, _schema + ".verify_mut_kharedi", "ccode, mut_no,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "ccode, " + _mut_no + " as  mut_no,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8", "ccode  ='" + _ccode + "' and  tah_approval_status=true  and  tal_work_done=true and new_mut_no=0 and tah_approval_date is not  null and co_approval_status=false and co_approval_date is  null", _schema + ".tbl_change_orcode", ref dbCommand);
                            objclscommonedit.funPopulateValue(_schema, _schema + ".verify_mut_deal", "ccode, mut_no,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,deal_text", "ccode, " + _mut_no + " as  mut_no,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,'" + _deal_text.Replace("'", "''") + "'", "ccode  ='" + _ccode + "' and  tah_approval_status=true  and  tal_work_done=true and new_mut_no=0 and tah_approval_date is not  null and co_approval_status=false and co_approval_date is  null", _schema + ".tbl_change_orcode", ref dbCommand);
                            objclscommonedit.funInserSingleValue(_databaseName, _schema + ".verify_mutregister", "ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date, talathi_id, mut_status_code", "'" + _ccode + "'," + _mut_no + ",now(),'110','कलम १५५ च्या आदेशाने इतर अधिकाराचा प्रकार व उपप्रकार बदलणे',now(),'" + _username + "',1", ref dbCommand);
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

        public string FunPreviewORCode_Change(objCertify OrcodeChange, DbCommand dbCmd4)
        {
            try
            {
                DataSet ds = new DataSet();
                ds = objclscommonedit.funReturnDataSet(OrcodeChange.Database, OrcodeChange.Schema + ".tbl_change_orcode", "*", "ccode='" + OrcodeChange.Ccode + "'  and  pin='" + OrcodeChange.Pin + "' and   pin1='" + OrcodeChange.Pin1 + "' and pin2='" + OrcodeChange.Pin2 + "' and pin3='" + OrcodeChange.Pin3 + "' and pin4='" + OrcodeChange.Pin4 + "' and pin5='" + OrcodeChange.Pin5 + "' and pin6='" + OrcodeChange.Pin6 + "' and pin7='" + OrcodeChange.Pin7 + "' and pin8='" + OrcodeChange.Pin8 + "'", "");

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    objclscommonedit.funUpdateValue(OrcodeChange.Database, OrcodeChange.Schema + ".pre_form7_orights", "mut_no=" + OrcodeChange.Val + " , other_rights_code=" + dr["new_or_code"] + " , other_rights_sub_code=" + dr["new_or_subcode"] + "", "ccode='" + OrcodeChange.Ccode + "'  and   pin='" + OrcodeChange.Pin + "' and   pin1='" + OrcodeChange.Pin1 + "' and pin2='" + OrcodeChange.Pin2 + "' and pin3='" + OrcodeChange.Pin3 + "' and pin4='" + OrcodeChange.Pin4 + "' and pin5='" + OrcodeChange.Pin5 + "' and pin6='" + OrcodeChange.Pin6 + "' and pin7='" + OrcodeChange.Pin7 + "' and pin8='" + OrcodeChange.Pin8 + "' and  mut_no=" + dr["mut_no"] + " and  other_rights_code=" + dr["old_or_code"] + " and other_rights_sub_code=" + dr["old_or_subcode"] + "", ref dbCmd4);
                }
                objclscommonedit.funInserSingleValue(OrcodeChange.Database, OrcodeChange.Schema + ".pre_form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7,pin8, mutation_no,  mut_no", "'" + OrcodeChange.Ccode + "','" + OrcodeChange.Pin + "','" + OrcodeChange.Pin1 + "','" + OrcodeChange.Pin2 + "','" + OrcodeChange.Pin3 + "','" + OrcodeChange.Pin4 + "','" + OrcodeChange.Pin5 + "','" + OrcodeChange.Pin6 + "','" + OrcodeChange.Pin7 + "','" + OrcodeChange.Pin8 + "'," + Convert.ToInt32(OrcodeChange.Val) + ",'" + Convert.ToInt32(OrcodeChange.Val) + "'", ref dbCmd4);
                return "true";
            }
            catch(Exception ex)
            {
                return "false";
            }
        }

        public string FunCertify_ORCode_Change(objCertify OrcodeChange, DbCommand dbCmd4)
        {
            try
            {
                DataSet ds = new DataSet();
                ds = objclscommonedit.funReturnDataSet(OrcodeChange.Database, OrcodeChange.Schema + ".tbl_change_orcode", "*", "ccode='" + OrcodeChange.Ccode + "'  and  pin='" + OrcodeChange.Pin + "' and   pin1='" + OrcodeChange.Pin1 + "' and pin2='" + OrcodeChange.Pin2 + "' and pin3='" + OrcodeChange.Pin3 + "' and pin4='" + OrcodeChange.Pin4 + "' and pin5='" + OrcodeChange.Pin5 + "' and pin6='" + OrcodeChange.Pin6 + "' and pin7='" + OrcodeChange.Pin7 + "' and pin8='" + OrcodeChange.Pin8 + "'", "");

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    objclscommonedit.funUpdateValueSevarthID(OrcodeChange.Database, OrcodeChange.Schema + ".form7_orights", "mut_no=" + OrcodeChange.Val + " , other_rights_code=" + dr["new_or_code"] + " , other_rights_sub_code=" + dr["new_or_subcode"] + "", "ccode='" + OrcodeChange.Ccode + "'  and   pin='" + OrcodeChange.Pin + "' and   pin1='" + OrcodeChange.Pin1 + "' and pin2='" + OrcodeChange.Pin2 + "' and pin3='" + OrcodeChange.Pin3 + "' and pin4='" + OrcodeChange.Pin4 + "' and pin5='" + OrcodeChange.Pin5 + "' and pin6='" + OrcodeChange.Pin6 + "' and pin7='" + OrcodeChange.Pin7 + "' and pin8='" + OrcodeChange.Pin8 + "' and  mut_no=" + dr["mut_no"] + " and  other_rights_code=" + dr["old_or_code"] + " and other_rights_sub_code=" + dr["old_or_subcode"] + "", OrcodeChange.User, ref dbCmd4);
                }
                objclscommonedit.funUpdateValueSevarthID(OrcodeChange.Database, OrcodeChange.Schema + ".mut_kharedi", "or_code4=2", "ccode='" + OrcodeChange.Ccode + "'  and   pin='" + OrcodeChange.Pin + "' and   pin1='" + OrcodeChange.Pin1 + "' and pin2='" + OrcodeChange.Pin2 + "' and pin3='" + OrcodeChange.Pin3 + "' and pin4='" + OrcodeChange.Pin4 + "' and pin5='" + OrcodeChange.Pin5 + "' and pin6='" + OrcodeChange.Pin6 + "' and pin7='" + OrcodeChange.Pin7 + "' and pin8='" + OrcodeChange.Pin8 + "' and  mut_no=" + OrcodeChange.Val + "", OrcodeChange.User, ref dbCmd4);
                objclscommonedit.funInserSingleValueSevarthID(OrcodeChange.Database, OrcodeChange.Schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7,pin8, mutation_no,  mut_no", "'" + OrcodeChange.Ccode + "','" + OrcodeChange.Pin + "','" + OrcodeChange.Pin1 + "','" + OrcodeChange.Pin2 + "','" + OrcodeChange.Pin3 + "','" + OrcodeChange.Pin4 + "','" + OrcodeChange.Pin5 + "','" + OrcodeChange.Pin6 + "','" + OrcodeChange.Pin + "','" + OrcodeChange.Pin8 + "'," + Convert.ToInt32(OrcodeChange.Val) + ",'" + Convert.ToInt32(OrcodeChange.Val) + "'", OrcodeChange.User, ref dbCmd4);
                return "true";
            }
            catch (Exception ex)
            {
                return "false";
            }
        }
    }
}
