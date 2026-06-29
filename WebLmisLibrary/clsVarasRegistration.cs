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
   public class clsVarasRegistration
    {
        clsUser objUser = new clsUser();
        clsCommonFunc func;
        clsNewCommonsp objclsnewcommonsp;
        string login_id = "";
        bool isReentry;
        public clsVarasRegistration(clsUser _objUser)
        {
            objUser = _objUser;
           clsCommonFunc func = new clsCommonFunc(objUser);
           
        }


        public DataSet fun_get_hakk_denaryachi_nave(string DistrictCode, string SchemaName, string ccode,string name, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, string khata_no)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_hakk_denaryachi_nave", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@name", DbType.String, name);
            dbHandler.SetInParameter(command, "@pin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@pin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@pin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@pin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@pin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@pin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@pin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@pin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@pin8", DbType.String, pin8);
            dbHandler.SetInParameter(command, "@khata_no", DbType.String, khata_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_get_survey_from_mut_kharedi_by_mut_no_survey_no(string DistrictCode, string SchemaName, string ccode, int mut_no, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_survey_from_mut_kharedi_by_mut_no_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
            dbHandler.SetInParameter(command, "@pin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@pin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@pin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@pin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@pin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@pin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@pin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@pin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@pin8", DbType.String, pin8);
             DataSet set = dbHandler.FillDataset(command);
            return set;
        }


       

        public bool checkDocumentNumber(string DistrictCode, string SchemaName, string ccode, string unique_doc_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_unique_doc_no_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@unique_doc_no", DbType.String, unique_doc_no);
            
            int cnt = 0;
            cnt = Convert.ToInt32(dbHandler.ExecuteScalar(command));
            if (cnt == 0)
                return true;
            else
                return false;
        }


        public bool checkDocumentNumber(string DistrictCode, string SchemaName, int doc_no, int doc_year, string login_id)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_doc_no_doc_year_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@doc_no", DbType.Int32, doc_no);
            dbHandler.SetInParameter(command, "@doc_year", DbType.Int32, doc_year);
            dbHandler.SetInParameter(command, "@login_id", DbType.String, login_id);
            int cnt = 0;
            cnt = Convert.ToInt32(dbHandler.ExecuteScalar(command));
            if (cnt == 0)
                return true;
            else
                return false;
        }
        public bool fun_get_docno_sro_code_count(string DistrictCode, string SchemaName, string ccode, string documentno, int doc_year, string sro_code, int mut_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_docno_sro_code_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@docno", DbType.String, documentno);
            dbHandler.SetInParameter(command, "@doc_year", DbType.Int32, doc_year);
            dbHandler.SetInParameter(command, "@sro_code", DbType.String, sro_code);
            dbHandler.SetInParameter(command, "@mut_no_new", DbType.Int32, mut_no);

            int cnt = 0;
            cnt = Convert.ToInt32(dbHandler.ExecuteScalar(command));
            if (cnt == 0)
                return true;
            else
                return false;

        }

        public DataSet fun_get_survey_by_docno_docyear_srocode(string DistrictCode, string SchemaName, string ccode, string documentno, int doc_year, string srocode, int mut_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_survey_by_docno_docyear_srocode", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@documentno", DbType.String, documentno);
            dbHandler.SetInParameter(command, "@doc_year", DbType.Int32, doc_year);
            dbHandler.SetInParameter(command, "@srocode", DbType.String, srocode);
            dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
            
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }


        public bool checkDocumentNumber(string DistrictCode, string SchemaName, string ccode, string documentno, int doc_year, string sro_code, DataTable dt, int mut_no)
        {
            //objUser.district_code = objUser.district_code + "R";
            //DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //objUser.district_code = objUser.district_code.Replace("R", "");
            //DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_docno_sro_code_count", CommandType.StoredProcedure);
            //dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            //dbHandler.SetInParameter(command, "@documentno", DbType.Int32, documentno);
            //dbHandler.SetInParameter(command, "@doc_year", DbType.Int32, doc_year);
            //dbHandler.SetInParameter(command, "@sro_code", DbType.String, sro_code);
            //dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);

            //int cnt = 0;
            //cnt = Convert.ToInt32(dbHandler.ExecuteScalar(command));
            //if (cnt == 0)
            //    return true;
            //else
            //    return false;

            //Changed by Sonali-26-02-2020
            this.fun_get_docno_sro_code_count(DistrictCode, SchemaName, ccode, documentno, doc_year, sro_code, mut_no);

            //string sqlCommand = "select b.pin,b.pin1,b.pin2,b.pin3,b.pin4,b.pin5,b.pin6,b.pin7,b.pin8 from " + SchemaName + ".mutregister as a join " + SchemaName + ".mut_kharedi as b on a.ccode=b.ccode and a.mut_no=b.mut_no  where a.ccode=@para_ccode and a.ref_no2=@para_documentnumber and (to_char(a.ref_date2,'YYYY')::int)=@para_docyear and a.ref_no1=@sro_code  and a.ccode='" + ccode + "' and b.or_code1=4 and a.mut_no<>" + mut_no;
            //DbCommand dbCommand = dbHandler.SetCommandText(sqlCommand, CommandType.Text);
            //dbHandler.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            //dbHandler.SetInParameter(dbCommand, "@para_loginid", DbType.String, loginid);
            //dbHandler.SetInParameter(dbCommand, "@para_docyear", DbType.Int32, year);
            //dbHandler.SetInParameter(dbCommand, "@para_documentnumber", DbType.String, documentno);
            //dbHandler.SetInParameter(dbCommand, "@sro_code", DbType.String, sro_code);
            
            //Changed by Sonali-26-02-2020
            DataSet ds = new DataSet();

            ds = this.fun_get_survey_by_docno_docyear_srocode(DistrictCode, SchemaName, ccode, documentno, doc_year, sro_code, mut_no);
            
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    if ((dt.Select("pin='" + dr1["pin"] + "' and pin1='" + dr1["pin1"] + "' and pin2='" + dr1["pin2"] + "' and pin3='" + dr1["pin3"] + "' and pin4='" + dr1["pin4"] + "' and pin5='" + dr1["pin5"] + "' and pin6='" + dr1["pin6"] + "' and pin7='" + dr1["pin7"] + "' and pin8='" + dr1["pin8"] + "'").Length == 0))
                    {
                        return false;
                    }

                }
            }
            else
            {
                //string sqlCommand1 = "select count(*) from " + SchemaName + ".mutregister  where ccode=@para_ccode and ref_no2=@para_documentnumber and (to_char(ref_date2,'YYYY')::int)=@para_docyear and ref_no1=@sro_code  and ccode='" + ccode + "' and mut_no<>" + mut_no;
                //DbCommand dbCommand1 = dbHandler.SetCommandText(sqlCommand1, CommandType.Text);
                //dbHandler.SetInParameter(dbCommand1, "@para_ccode", DbType.String, ccode);
                //dbHandler.SetInParameter(dbCommand1, "@para_loginid", DbType.String, loginid);
                //dbHandler.SetInParameter(dbCommand1, "@para_docyear", DbType.Int32, year);
                //dbHandler.SetInParameter(dbCommand1, "@para_documentnumber", DbType.String, documentno);
                //dbHandler.SetInParameter(dbCommand1, "@sro_code", DbType.String, sro_code);
                //int count = dbHandler.ExecuteScalar(dbCommand1);
                //if (count > 0)
                //{
                //    return false;
                //}

                //Changed by Sonali-26-02-2020
                this.fun_get_docno_sro_code_count(DistrictCode, SchemaName, ccode, documentno, doc_year, sro_code, mut_no);
            }

            return true;
        }

        public string fun_get_count_login_details(string DistrictCode, string SchemaName,string sessionid)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".get_count_login_details", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@sessionid", DbType.String, sessionid);
            DataSet set = dbHandler.FillDataset(command);
            return dbHandler.ExecuteScalarstring(command);
        }

        public string fun_get_entry_verify_by_mut_no(string DistrictCode, string SchemaName, string ccode,int mut_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_entry_verify_by_mut_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@mut_no_new", DbType.Int32, mut_no);
            DataSet set = dbHandler.FillDataset(command);
            return dbHandler.ExecuteScalarstring(command);
        }
        public string returnPins(DataRow dr)
        {
            string pins = "";
            if (Convert.ToString(dr["pin"]) != "")
            {
                pins += Convert.ToString(dr["pin"]);
            }
            if (Convert.ToString(dr["pin1"]) != "")
            {
                pins += "/" + Convert.ToString(dr["pin1"]);
            }
            if (Convert.ToString(dr["pin2"]) != "")
            {
                pins += "/" + Convert.ToString(dr["pin2"]);
            }
            if (Convert.ToString(dr["pin3"]) != "")
            {
                pins += "/" + Convert.ToString(dr["pin3"]);
            }
            if (Convert.ToString(dr["pin4"]) != "")
            {
                pins += "/" + Convert.ToString(dr["pin4"]);
            }
            if (Convert.ToString(dr["pin5"]) != "")
            {
                pins += "/" + Convert.ToString(dr["pin5"]);
            }
            if (Convert.ToString(dr["pin6"]) != "")
            {
                pins += "/" + Convert.ToString(dr["pin6"]);
            }
            if (Convert.ToString(dr["pin7"]) != "")
            {
                pins += "/" + Convert.ToString(dr["pin7"]);
            }
            if (Convert.ToString(dr["pin8"]) != "")
            {
                pins += "/" + Convert.ToString(dr["pin8"]);
            }
            return pins;
        }

        public DataSet fun_get_form7_count_for_tenure_code_1(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_form7_count_for_tenure_code_1", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_form1c_count_for_Permission(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_form1c_count_for_Permission", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_form7_count_for_tenure_code_3_or_4(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_form7_count_for_tenure_code_3_or_4", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_form1c_Blocked_count(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_form1c_Blocked_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_form7_count_for_tenure_code_2(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_form7_count_for_tenure_code_2", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public string funCheckSurveyType(string DistrictCode, string SchemaName, string ccode, DataTable dt_pins)
        {

            foreach (DataRow dr in dt_pins.Rows)
            {
                string pins = "";
                pins = returnPins(dr);
                //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

                //DataBaseHandler handler = new DataBaseHandler(objUser);
                //DataSet set = new DataSet();
               // string cmdText = "select count(*) from  " + schema + ".form7 " +
                               //  " where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
                                // "pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and ((tenure_code=1 and tenure_sub_code>0) or tenure_code=2) ";

               // DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                //DataSet ds = handler.FillDataset(command);
                
                //changed by sonali--27-02-2020
                DataSet ds = this.fun_get_form7_count_for_tenure_code_1(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
               
                if (ds != null && Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0)
                {
                    ds.Clear();
                   // string cmdText1 = "select count(*) from  " + schema + ".form1c " +
                             //   " where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
                               // "pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and  restriction='Permission Granted' ";

                 //   DbCommand command1 = handler.SetCommandText(cmdText1, CommandType.Text);
                   // ds = handler.FillDataset(command1);

                    //changed by sonali--27-02-2020
                    ds = this.fun_get_form1c_count_for_Permission(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                    if (ds == null || Convert.ToInt32(ds.Tables[0].Rows[0][0]) == 0)
                    {
                        //restriction<>'Permission Granted'
                        return "1cBlocked";
                    }


                }
            }

            foreach (DataRow dr in dt_pins.Rows)
            {
                string pins = "";
                pins = returnPins(dr);
                //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

                //DataBaseHandler handler = new DataBaseHandler(objUser);
                //DataSet set = new DataSet();
                //string cmdText = "select count(*) from  " + schema + ".form7 " +
                //                 " where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
                //                 "pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and (tenure_code=4 or tenure_code=3) ";

                //DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                //DataSet ds = handler.FillDataset(command);

                //changed by Sonali--27-02-2020
                DataSet ds = new DataSet();
                ds = this.fun_get_form7_count_for_tenure_code_3_or_4(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                
                if (ds != null && Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0)
                {
                    ds.Clear();
                    //string cmdText1 = "select count(*) from  " + schema + ".form1c " +
                    //            " where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
                    //            "pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'  and  restriction='Permission Granted'";

                    //DbCommand command1 = handler.SetCommandText(cmdText1, CommandType.Text);
                    //ds = handler.FillDataset(command1);

                    //changed by sonali--27-02-2020
                    ds = this.fun_get_form1c_count_for_Permission(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                   
                    if (ds == null || Convert.ToInt32(ds.Tables[0].Rows[0][0]) == 0)
                    {
                        //restriction<>'Permission Granted'
                        return "GovernmentLand";
                    }
                    else
                    {
                        return "GovernmentLand";
                    }
                    //else
                    //{

                    //    string cmdText2 = "select count(*) from  " + schema + ".form1c " +
                    //                     " where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
                    //                     "pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and  (restriction<>'Permission Granted' or restriction is  null)";

                    //    DbCommand command2 = handler.SetCommandText(cmdText2, CommandType.Text);
                    //    DataSet ds2 = handler.FillDataset(command2);
                    //    if (ds2 != null && Convert.ToInt32(ds2.Tables[0].Rows[0][0]) > 0)
                    //    {
                    //        return "GovernmentLand";
                    //    }
                    //    else
                    //    {
                    //        return "GovernmentLand";
                    //    }
                    //}


                }
            }

            foreach (DataRow dr in dt_pins.Rows)
            {

                //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

                //DataBaseHandler handler = new DataBaseHandler(objUser);
                //DataSet set = new DataSet();
                //string cmdText = "select count(*) from  " + schema + ".form1c " +
                //                 " where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
                //                 "pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and  (restriction<>'Permission Granted' or restriction is  null)";

                //DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                //DataSet ds = handler.FillDataset(command);

                //Changed by Sonali--27-02-2020
                DataSet ds = new DataSet();
                ds = this.fun_form1c_Blocked_count(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                if (ds != null && Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0)
                {
                    return "1cBlocked";
                }
            }
            //foreach (DataRow dr in dt_pins.Rows)
            //{
            //    //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

            //    //DataBaseHandler handler = new DataBaseHandler(objUser);
            //   // DataSet set = new DataSet();
            //   // string cmdText = "select count(*) from  " + schema + ".form7 " +
            //                 //    " where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
            //                   //  "pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and tenure_code=2 ";

            //    //DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            //   // DataSet ds = handler.FillDataset(command);
            //    //Changed by Sonali--27-02-2020
            //    DataSet ds = new DataSet();
            //    ds = this.fun_get_form7_count_for_tenure_code_2(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
            //    if (ds != null && Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0)
            //    {
            //        return "Bogvatdar2Land";
            //    }
            //}
            return "";
        }

        public DataSet fun_get_mutname_docno_docyear_khata_no_sro(string DistrictCode, string SchemaName, string ccode, string SurveyNo)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_mutname_docno_docyear_khata_no_sro", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@survey_no", DbType.String, SurveyNo);
            
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_pendingmutations_sellerkhatano_khatano_mutname1(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_pendingmutations_sellerkhatano_khatano_mutname1", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_pendingmutations_sellerkhatano_khatano_mutname2(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_pendingmutations_sellerkhatano_khatano_mutname2", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_pendingmutations_sellerkhatano_khatano_mutname3(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_pendingmutations_sellerkhatano_khatano_mutname3", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public string funCheckMutationOnSurvey(string DistrictCode, string SchemaName, string ccode, DataTable dt_pins)
        {
            //string count="";
            string mutations = "";
            foreach (DataRow dr in dt_pins.Rows)
            {

                string pins = "";
                pins = returnPins(dr);
                //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

                //DataBaseHandler handler = new DataBaseHandler(objUser);
                //DataSet set = new DataSet();
                //string cmdText = "select  distinct  mn.mut_name,t1.documentnumber,t1.docyear ,t2.khata_no  from " +
                //   schema + ".tblinputentry as t1 " +
                //   "join  " + schema + ".tblpartydetails as t2 on t1.documentnumber=t2.documentnumber and t1.docyear=t2.docyear " +
                //   "join rcis_uni.tblarticlemaster as mn on mn.article_code=t1.articlecode " +
                //   "where t1.censuscode='" + ccode + "'   and t2.pins='" + pins + "' and t1.mutationno is null and t2.partytype='S'";
                //DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                //DataSet ds = handler.FillDataset(command);
               
                //Changed by Sonali--27-02-2020
                DataSet ds = new DataSet();
                ds = this.fun_get_mutname_docno_docyear_khata_no_sro(DistrictCode, SchemaName, ccode, pins);
                if (ds != null && Convert.ToInt32(ds.Tables[0].Rows.Count) > 0)
                {
                    mutations += "\\n";
                    foreach (DataRow drx in ds.Tables[0].Rows)
                    {
                        if (Convert.ToString(drx["khata_no"]) != "")
                            mutations += "दस्त नोंद : " + Convert.ToString(drx["mut_name"]) + " -" + " दस्त क्र. " + Convert.ToString(drx["documentnumber"]) + "- दस्त वर्ष " + Convert.ToString(drx["docyear"]) + " (खाता क्र." + Convert.ToString(drx["khata_no"]) + "), \\n" + "#";
                        else
                            mutations += "दस्त नोंद : " + Convert.ToString(drx["mut_name"]) + " -" + " दस्त क्र. " + Convert.ToString(drx["documentnumber"]) + "- दस्त वर्ष " + Convert.ToString(drx["docyear"]) + ", \\n" + "#";
                    }
                }


            }

            foreach (DataRow dr in dt_pins.Rows)
            {

                string pins = "";
                pins = returnPins(dr);
                //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

                //DataBaseHandler handler = new DataBaseHandler(objUser);
                //DataSet set = new DataSet();
                //string cmdText = "select   distinct  m.mut_no as pending_mutations,mks.seller_khata_no,mksk.khata_no,m.mut_name from  " + schema + ".mutregister as m join  " + schema + ".mut_kharedi " +
                //                 "as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
                //                 "left join  " + schema + ".mut_kharedi_seller as mks on mk.ccode=mks.ccode and mk.mut_no=mks.mut_no  and mk.pin=mks.pin  and mk.pin1=mks.pin1  and mk.pin2=mks.pin2 " +
                //                 " and mk.pin3=mks.pin3  and mk.pin4=mks.pin4  and mk.pin5=mks.pin5  and mk.pin6=mks.pin6  and mk.pin7=mks.pin7  and mk.pin8=mks.pin8 " +
                //                 "left join  " + schema + ".mut_kharedi_seller_khata as mksk on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no  and mk.pin=mksk.pin  and mk.pin1=mksk.pin1  and mk.pin2=mksk.pin2 " +
                //                 " and mk.pin3=mksk.pin3  and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5  and mk.pin6=mksk.pin6  and mk.pin7=mksk.pin7  and mk.pin8=mksk.pin8 " +

                //                 "join  " + schema + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
                //                 "mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' " +
                //                 " and m.mut_status_code=1 and (mk.or_code4=0 or mk.or_code4=1) and (((m.mut_type=6 or m.mut_type=8 or m.mut_type=9) and (m.mut_name='आदेश व दस्तावेज'  or m.mut_name='वाडी विभाजन'  or m.mut_name='पोट विभाजन' or m.mut_name='एकत्रिकरन' or m.mut_name='घोषणापत्र' or m.mut_name='भूसंपादन' or m.mut_name='फाळणी बाराने' or m.mut_name='न्यायालय आदेश')) or  (m.mut_type>50 and m.mut_type not in (108,109,110,111)) ) and m.mut_type<>100   and m.mut_type<>101 order by m.mut_no ";

                //DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                //DataSet ds = handler.FillDataset(command);

                //Changed by Sonali--27-02-2020
                DataSet ds = new DataSet();
                ds=this.fun_get_pendingmutations_sellerkhatano_khatano_mutname1(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                if (ds != null && Convert.ToInt32(ds.Tables[0].Rows.Count) > 0)
                {
                    mutations += "\\n";
                    foreach (DataRow drx in ds.Tables[0].Rows)
                    {
                        if (Convert.ToString(drx["seller_khata_no"]) != "")
                            mutations += "फेरफार : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + " (खाता क्र." + Convert.ToString(drx["seller_khata_no"]) + "), \\n" + "#";
                        else if (Convert.ToString(drx["khata_no"]) != "")
                            mutations += "फेरफार : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + " (खाता क्र." + Convert.ToString(drx["khata_no"]) + "), \\n" + "#";
                        else
                            mutations += "फेरफार : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + ", \\n" + "#";
                    }

                    return mutations + "X";
                }
            }
            foreach (DataRow dr in dt_pins.Rows)
            {
                string pins = "";
                pins = returnPins(dr);
                //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

                //DataBaseHandler handler = new DataBaseHandler(objUser);
                //DataSet set = new DataSet();

                //string cmdText = "select   distinct  m.mut_no as pending_mutations,mks.seller_khata_no,mksk.khata_no,m.mut_name from  " + schema + ".mutregister as m join  " + schema + ".mut_kharedi " +
                //                 "as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
                //                 "left join  " + schema + ".mut_kharedi_seller as mks on mk.ccode=mks.ccode and mk.mut_no=mks.mut_no  and mk.pin=mks.pin  and mk.pin1=mks.pin1  and mk.pin2=mks.pin2 " +
                //                 " and mk.pin3=mks.pin3  and mk.pin4=mks.pin4  and mk.pin5=mks.pin5  and mk.pin6=mks.pin6  and mk.pin7=mks.pin7  and mk.pin8=mks.pin8 " +
                //                 "left join  " + schema + ".mut_kharedi_seller_khata as mksk on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no  and mk.pin=mksk.pin  and mk.pin1=mksk.pin1  and mk.pin2=mksk.pin2 " +
                //                 " and mk.pin3=mksk.pin3  and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5  and mk.pin6=mksk.pin6  and mk.pin7=mksk.pin7  and mk.pin8=mksk.pin8 " +
                //                 " join  " + schema + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
                //                 "mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' " +
                //                 " and m.mut_status_code=1 and (mk.or_code4=0 or mk.or_code4=1) and (m.mut_type=6 or m.mut_type=8) and (m.mut_name<>'बोजा' and m.mut_name<>'इकरार' and m.mut_name<>'तारण' and m.mut_name<>'बोजा कमी करणे' and m.mut_name<>'वापरात बदल' and m.mut_name<>'विशेष वसुली अधिकारी यांचे आदेशाने बोजा नोंद' and m.mut_name<>'स्थावर मालमत्ता जप्ती आदेशाने' and m.mut_name<>'नोटीस ऑफ लिस पेंडन्सी' and m.mut_name<>'गहाण खत') and m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>9 order by m.mut_no ";
                //DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                //DataSet ds = handler.FillDataset(command);

                //Changed by Sonali--27-02-2020
                DataSet ds = new DataSet();
                ds = this.fun_get_pendingmutations_sellerkhatano_khatano_mutname2(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                
                if (ds != null && Convert.ToInt32(ds.Tables[0].Rows.Count) > 0)
                {
                    mutations += "\\n";
                    foreach (DataRow drx in ds.Tables[0].Rows)
                    {
                        if (Convert.ToString(drx["seller_khata_no"]) != "")
                            mutations += "फेरफार : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + " (खाता क्र." + Convert.ToString(drx["seller_khata_no"]) + "), \\n" + "#";
                        else if (Convert.ToString(drx["khata_no"]) != "")
                            mutations += "फेरफार : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + " (खाता क्र." + Convert.ToString(drx["khata_no"]) + "), \\n" + "#";
                        else
                            mutations += "फेरफार : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + ", \\n" + "#";
                    }

                    return mutations + "W";
                }
            }

            foreach (DataRow dr in dt_pins.Rows)
            {

                string pins = "";
                pins = returnPins(dr);
                //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

                //DataBaseHandler handler = new DataBaseHandler(objUser);
                //DataSet set = new DataSet();
                //string cmdText = "select   distinct  m.mut_no as pending_mutations,mks.seller_khata_no,mksk.khata_no,m.mut_name from  " + schema + ".mutregister as m join  " + schema + ".mut_kharedi " +
                //                 "as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no " +
                //                 "left join  " + schema + ".mut_kharedi_seller as mks on mk.ccode=mks.ccode and mk.mut_no=mks.mut_no  and mk.pin=mks.pin  and mk.pin1=mks.pin1  and mk.pin2=mks.pin2 " +
                //                 " and mk.pin3=mks.pin3  and mk.pin4=mks.pin4  and mk.pin5=mks.pin5  and mk.pin6=mks.pin6  and mk.pin7=mks.pin7  and mk.pin8=mks.pin8 " +
                //                 "left join  " + schema + ".mut_kharedi_seller_khata as mksk on mk.ccode=mksk.ccode and mk.mut_no=mksk.mut_no  and mk.pin=mksk.pin  and mk.pin1=mksk.pin1  and mk.pin2=mksk.pin2 " +
                //                 " and mk.pin3=mksk.pin3  and mk.pin4=mksk.pin4  and mk.pin5=mksk.pin5  and mk.pin6=mksk.pin6  and mk.pin7=mksk.pin7  and mk.pin8=mksk.pin8 " +

                //                 " join  " + schema + ".m_village_census as v on m.ccode=v.ccode and m.mut_no>v.pending_mut_no_cnt where mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and " +
                //                 "mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' " +
                //                  " and m.mut_status_code=1 and (mk.or_code4=0 or mk.or_code4=1) and m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117  and m.mut_type<>120 and m.mut_type<>9 and m.mut_name<>'बोजा' and m.mut_name<>'इकरार' and m.mut_name<>'तारण' and m.mut_name<>'बोजा कमी करणे' and m.mut_name<>'वापरात बदल' and m.mut_name<>'विशेष वसुली अधिकारी यांचे आदेशाने बोजा नोंद' and m.mut_name<>'स्थावर मालमत्ता जप्ती आदेशाने' and m.mut_name<>'नोटीस ऑफ लिस पेंडन्सी' and m.mut_name<>'गहाण खत'  order by m.mut_no  ";

                //DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                //DataSet ds = handler.FillDataset(command);

                //Changed by Sonali--27-02-2020
                DataSet ds = new DataSet();
                ds = this.fun_get_pendingmutations_sellerkhatano_khatano_mutname3(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                
                if (ds != null && Convert.ToInt32(ds.Tables[0].Rows.Count) > 0)
                {
                    mutations += "\\n";
                    foreach (DataRow drx in ds.Tables[0].Rows)
                    {
                        if (Convert.ToString(drx["seller_khata_no"]) != "")
                            mutations += "फेरफार : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + " (खाता क्र." + Convert.ToString(drx["seller_khata_no"]) + "), \\n";
                        else if (Convert.ToString(drx["khata_no"]) != "")
                            mutations += "फेरफार : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + " (खाता क्र." + Convert.ToString(drx["khata_no"]) + "), \\n";
                        else
                            mutations += "फेरफार : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + ", \\n";
                    }

                    return mutations;
                }
            }

            if (mutations != "")
            {
                return mutations;
            }
            else
            {
                return "0";
            }
        }

        public string fun_get_get_documentnumber(string DistrictCode, string SchemaName, string mut_no,string ccode)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_documentnumber", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@mutno", DbType.Int32, mut_no);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            DataSet set = dbHandler.FillDataset(command);
            return dbHandler.ExecuteScalarstring(command);
        }

        public string fun_get_max_trans_id(string DistrictCode, string taluka_code, string ccode)
        {

            DataBaseHandler dbHandler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = dbHandler.SetCommandText("rcis_uni.sp_max_trans_id", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@distcode", DbType.String, DistrictCode);
            dbHandler.SetInParameter(command, "@talukacode", DbType.String, taluka_code);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            return dbHandler.ExecuteScalarstring(command);
           
        }
        public DataSet fun_ChecSurveykUnit(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_CheckUnit", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public string funCheckUnit(string DistrictCode, string SchemaName, string ccode, DataTable dt_pins)
        {
            string msg = "सदर ७/१२ हा कृषिक असून त्यावरील एकक हे अकृषिक ७/१२ चे म्हणजेच आर.चौ.मी.आहे \\nकिंवा\\nसदर ७/१२ हा अकृषिक असून त्यावरील एकक हे कृषिक ७/१२ चे म्हणजेच हे.आर.चौ.मी.आहे, तरी या ७/१२ चे एकक योग्य ते करून घ्यावे त्यानंतरच या ७/१२ वर फेरफार घेता येईल. या साठी २ पर्याय आपणास उपलब्ध आहेत.   पर्याय - १ : १५५ क्षेत्र दुरुस्ती आदेश. पर्याय - 2 : १५५  एकक बदल आदेश  \\n सर्वे क्रमांक पुढीलप्रमाणे -";
            clscommonfunedit objclscommfunedit = new clscommonfunedit(objUser);
            string str = "";
            if (dt_pins != null)
            {
                foreach (DataRow dr in dt_pins.Rows)
                {
                    //DataSet ds1 = this.funReturnDataSet(objUser.district_code, "select sum(cnt) from (select 	count(f7.*) as cnt from " + TableName.Split('.')[0].ToString() + ".form7 as f7 join " + TableName.Split('.')[0].ToString() + ".form7_area as f7a on " +
                    //       "f7.ccode=f7a.ccode and f7.pin=f7a.pin and	f7.pin1=f7a.pin1  and	f7.pin2=f7a.pin2  and " +
                    //       "	f7.pin3=f7a.pin3  and	f7.pin4=f7a.pin4  and	f7.pin5=f7a.pin5  and	" +
                    //       "	f7.pin6=f7a.pin6  and	f7.pin7=f7a.pin7  and	f7.pin8=f7a.pin8 " +
                    //       "	where f7.ccode='" + ccode + "' and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "' and f7.pin8='" + Convert.ToString(dr["pin8"]) + "' and  f7.khand_no<>'2' and f7a.na_area_h>0 " +
                    //       "	union " +
                    //      "	select 	count(f7.*) as cnt from " + TableName.Split('.')[0].ToString() + ".form7 as f7 join " + TableName.Split('.')[0].ToString() + ".form7_area as f7a on " +
                    //      "f7.ccode=f7a.ccode and f7.pin=f7a.pin and	f7.pin1=f7a.pin1  and	f7.pin2=f7a.pin2  and " +
                    //      "	f7.pin3=f7a.pin3  and	f7.pin4=f7a.pin4  and	f7.pin5=f7a.pin5  and	" +
                    //      "	f7.pin6=f7a.pin6  and	f7.pin7=f7a.pin7  and	f7.pin8=f7a.pin8 " +
                    //      "	where f7.ccode='" + ccode + "' and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "' and f7.pin8='" + Convert.ToString(dr["pin8"]) + "' and f7.khand_no='2' and f7a.net_culti_area_h>0) as tmp");
                    
                    //Changed by Sonali--27-02-2020
                    DataSet ds1 = this.fun_ChecSurveykUnit(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                    if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && Convert.ToInt32(ds1.Tables[0].Rows[0][0]) >= 1)
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            if (i == 0)
                            {
                                if (str != "")
                                {
                                    str += ", " + Convert.ToString(dr["pin"]);
                                }
                                else
                                {
                                    str = Convert.ToString(dr["pin"]);
                                }
                            }
                            else
                            {
                                if (Convert.ToString(dr["pin" + i]) != "")
                                {
                                    str += "/" + Convert.ToString(dr["pin" + i]);
                                }
                            }
                        }

                    }
                }
            }

            if (str != "")
            {
                msg += str;
            }
            else
            {
                msg = "";
            }

            return msg;
        }
        public DataSet fun_CheckArea(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_CheckArea", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_total_area_potkharaba_count(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_total_area_potkharaba_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_net_culti_area_and_potkharaba_count(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_net_culti_area_and_potkharaba_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public string funCheckArea(string DistrictCode, string SchemaName, string ccode, DataTable dt_pins)
        {
            string msg = "सूचना : जे ७/१२ कृषिक  आहेत त्या ७/१२ चे क्षेत्र जर 20 हेक्टर पेक्षा जास्त असल्यास अथवा  जे ७/१२ अकृषिक  आहेत त्या ७/१२ चे क्षेत्र जर 99 आर पेक्षा जास्त असल्यास त्यांचे क्षेत्र व एकक पुन्हा खात्री करणे आवश्यक आहे. या साठी २ पर्याय आपणास उपलब्ध आहेत.   पर्याय - १ : जर क्षेत्र दुरुस्ती चे काम अपूर्ण असल्यास - कलम १५५ च्या आदेशाने  क्षेत्र दुरुस्ती चा फेरफार घ्यावा.पर्याय - २ : जर या ७/१२ चे क्षेत्र व एकक बरोबर असल्याची आपणास खात्री असल्यास या ७/१२ साठी एकदा तहसीलदार/नायब तहसीलदार यांची एकवेळ मान्यता घ्यावयाची आहे. सदर मान्यता घेण्यासाठी तहसीलदार/नायब तहसीलदार यांना User Creation Module मध्ये  गावातील वरील नमूद क्षेत्र गटानुसार जास्त क्षेत्र असलेले ७/१२ मान्यतेसाठी उपलब्ध केले आहेत, त्यानुसार कारवाई करावी.म्हणजेच स्थिती नुसार पर्याय - १ किवा पर्याय - २ चा वापर करूनच फेरफार घेता येईल याची नोंद घ्यावी. \\n सर्वे क्रमांक पुढीलप्रमाणे -";
            clscommonfunedit objclscommfunedit = new clscommonfunedit(objUser);
            string str = "";
            if (dt_pins != null)
            {
                foreach (DataRow dr in dt_pins.Rows)
                {

                    //DataSet ds2 = this.funReturnDataSet(objUser.district_code, "select (select sum(total_area_h*100)*2 from " + TableName.Split('.')[0].ToString() + ".form1 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "') <= (select sum(case when khand_no='2' then b.total_area_h else b.total_area_h*100 end) from " + TableName.Split('.')[0].ToString() + ".form7_area as b  join " + TableName.Split('.')[0].ToString() + ".form7 as c on b.ccode=c.ccode and b.pin=c.pin and b.pin1=c.pin1 and b.pin2=c.pin2 and b.pin3=c.pin3 and b.pin4=c.pin4 and b.pin5=c.pin5 and b.pin6=c.pin6 and b.pin7=c.pin7 and b.pin8=c.pin8  where b.ccode='" + ccode + "' and b.pin='" + Convert.ToString(dr["pin"]) + "' and b.pin1='" + Convert.ToString(dr["pin1"]) + "' and b.pin2='" + Convert.ToString(dr["pin2"]) + "' and b.pin3='" + Convert.ToString(dr["pin3"]) + "' and b.pin4='" + Convert.ToString(dr["pin4"]) + "' and b.pin5='" + Convert.ToString(dr["pin5"]) + "' and b.pin6='" + Convert.ToString(dr["pin6"]) + "' and  b.pin7='" + Convert.ToString(dr["pin7"]) + "' and b.pin8='" + Convert.ToString(dr["pin8"]) + "')");
                    DataSet ds2 = this.fun_ChecSurveykUnit(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                    if (ds2 != null && ds2.Tables.Count > 0 && ds2.Tables[0].Rows.Count > 0 && Convert.ToString(ds2.Tables[0].Rows[0][0]) != "" && Convert.ToBoolean(ds2.Tables[0].Rows[0][0]) == true)
                    {
                        msg = "अहवाल ३ ची तफावत (पटीने). संभाव्य कारण :- सदर ७/१२ हा एकक-क्षेत्र (unit-area) मधील दुरुस्ती पूर्ण न केल्यामुळे येत आहे. (उदा. मूळ ७/१२ हा ०.५ हे.आर.चौ.मी  होता. तो आता NA झाला व त्याचे क्षेत्र हे ५० केले आहे परंतु त्याचे एकक (unit) हे आर.चौ.मी करणे राहिले आहे .) तरी या ७/१२ चे क्षेत्र-एकक section-१५५ mutation मधून फेरफार घेऊन दुरुस्त करूनच नवीन फेरफार घेता येईल याची कृपया नोंद घ्यावी. अथवा ७/१२ वरील क्षेत्र हे गाव नमुना १ च्या क्षेत्रापेक्षा पटीने जास्त आहे त्यामुळे ७ वरील क्षेत्राची योग्य ती दुरुस्ती (गाव नमुना १ चा मेळात) कलम १५५ क्षेत्र दुरुस्ती फेरफार घेऊन नंतरच हा ७/१२ फेरफारासाठी घ्यावा.";
                        return msg;
                    }


     //               DataSet ds1 = this.funReturnDataSet(objUser.district_code, "select sum(cnt) from (select count(*) as cnt from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area " +
     //                                "FROM " + TableName.Split('.')[0].ToString() + ".form7 as f7 join " + TableName.Split('.')[0].ToString() + ".form7_khata as f7k on f7.ccode=f7k.ccode " +
     //                                " and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and " +
     //"f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	" +
     //"f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  " +
     //"where f7.ccode='" + ccode + "' and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "' and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no<>'2' and f7k.marked<>'Y' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0].ToString() + ".tbl_allowbigsurvey where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and approval_flag=true union select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0].ToString() + ".tbl_allowbigsurvey_ah1 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and approval_flag=true)) as tmp where area>20  " +
     //"union " +
     //"select count(*) as cnt  from ( SELECT sum(f7k.total_area_h+f7k.potkharaba) as area " +
     //"FROM " + TableName.Split('.')[0].ToString() + ".form7 as f7 join " + TableName.Split('.')[0].ToString() + ".form7_khata as f7k on f7.ccode=f7k.ccode " +
     //" and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and " +
     //"f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	" +
     //"f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + ccode + "' and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "' and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no='2' and f7k.marked<>'Y'  and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0].ToString() + ".tbl_allowbigsurvey where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and approval_flag=true  union select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0].ToString() + ".tbl_allowbigsurvey_ah1 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and approval_flag=true)) as tmp where area>100 ) t ");
                    
                    //changed by Sonali--27-02-2020
                    DataSet ds1 = this.fun_get_total_area_potkharaba_count(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                    if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && Convert.ToInt32(ds1.Tables[0].Rows[0][0]) >= 1)
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            if (i == 0)
                            {
                                if (str != "")
                                {
                                    str += ", " + Convert.ToString(dr["pin"]);
                                }
                                else
                                {
                                    str = Convert.ToString(dr["pin"]);
                                }
                            }
                            else
                            {
                                if (Convert.ToString(dr["pin" + i]) != "")
                                {
                                    str += "/" + Convert.ToString(dr["pin" + i]);
                                }
                            }
                        }

                    }
                    else
                    {
     //                   ds1 = this.funReturnDataSet(objUser.district_code, "select sum(cnt) from (select count(*) as cnt from ( SELECT sum(f7k.net_culti_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area " +
     //                                "FROM " + TableName.Split('.')[0].ToString() + ".form7 as f7 join " + TableName.Split('.')[0].ToString() + ".form7_area as f7k on f7.ccode=f7k.ccode " +
     //                                " and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and " +
     //"f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	" +
     //"f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  " +
     //"where f7.ccode='" + ccode + "' and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "' and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no<>'2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0].ToString() + ".tbl_allowbigsurvey where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and approval_flag=true union  select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0].ToString() + ".tbl_allowbigsurvey_ah1 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and approval_flag=true)) as tmp where area>20  " +
     //"union " +
     //"select count(*) as cnt  from ( SELECT sum(f7k.na_area_h+f7k.potkharaba_a_h+f7k.potkharaba_b_h) as area " +
     //"FROM " + TableName.Split('.')[0].ToString() + ".form7 as f7 join " + TableName.Split('.')[0].ToString() + ".form7_area as f7k on f7.ccode=f7k.ccode " +
     //" and	f7.pin=f7k.pin and	f7.pin1=f7k.pin1  and	f7.pin2=f7k.pin2  and " +
     //"f7.pin3=f7k.pin3  and	f7.pin4=f7k.pin4  and	f7.pin5=f7k.pin5  and	" +
     //"f7.pin6=f7k.pin6  and	f7.pin7=f7k.pin7  and	f7.pin8=f7k.pin8  where f7.ccode='" + ccode + "' and f7.pin='" + Convert.ToString(dr["pin"]) + "' and f7.pin1='" + Convert.ToString(dr["pin1"]) + "' and f7.pin2='" + Convert.ToString(dr["pin2"]) + "' and f7.pin3='" + Convert.ToString(dr["pin3"]) + "' and f7.pin4='" + Convert.ToString(dr["pin4"]) + "' and f7.pin5='" + Convert.ToString(dr["pin5"]) + "' and f7.pin6='" + Convert.ToString(dr["pin6"]) + "' and f7.pin7='" + Convert.ToString(dr["pin7"]) + "' and f7.pin8='" + Convert.ToString(dr["pin8"]) + "'  and khand_no='2' and (f7.pin,f7.pin1,f7.pin2,f7.pin3,f7.pin4,f7.pin5,f7.pin6,f7.pin7,f7.pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0].ToString() + ".tbl_allowbigsurvey where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and approval_flag=true union  select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0].ToString() + ".tbl_allowbigsurvey_ah1 where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and approval_flag=true)) as tmp where area>100 ) t ");

                        //Changed by Sonali--27-02-2020
                        ds1 = this.fun_get_net_culti_area_and_potkharaba_count(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0 && Convert.ToInt32(ds1.Tables[0].Rows[0][0]) >= 1)
                        {
                            for (int i = 0; i < 8; i++)
                            {
                                if (i == 0)
                                {
                                    if (str != "")
                                    {
                                        str += ", " + Convert.ToString(dr["pin"]);
                                    }
                                    else
                                    {
                                        str = Convert.ToString(dr["pin"]);
                                    }
                                }
                                else
                                {
                                    if (Convert.ToString(dr["pin" + i]) != "")
                                    {
                                        str += "/" + Convert.ToString(dr["pin" + i]);
                                    }
                                }
                            }

                        }
                    }
                }
            }

            if (str != "")
            {
                msg += str;
            }
            else
            {
                msg = "";
            }

            //Ahwal 3 check ummented on 20/05/2019
            //string approval_flag = "";
            //foreach (DataRow dr in dt_pins.Rows)
            //{
            //    approval_flag = funReturnSingleValue(DBName, TableName.Split('.')[0].ToString() + ".tbl_allowahwal3", "approval_flag", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'  ", "");
            //    if (approval_flag == "" || Convert.ToBoolean(approval_flag)==false)
            //    {
            //        break;
            //    }
            //}

            //if (approval_flag == "")
            //{
            //    int ahwal3 = funCheckAhwal3(DBName, TableName.Split('.')[0].ToString(), dt_pins, ccode);

            //    if(ahwal3==1)
            //    {
            //        if (msg != "")
            //            msg += "\\n आणि";
            //        msg += "\\n सदर सर्व्हे क्रमांक हा अहवाल-३ (गाव नमुना १ व गाव नमुना ७ यांच्यामधील क्षेत्राचा फरक) मध्ये असून या सर्व्हे क्रमांकावर फेरफार घेण्यापूर्वी तहसीलदार अथवा नायब तहसीलदार (DBA) यांची परवानगी घेणे आवश्यक आहे. सदर परवानगी USER CREATION Module मध्ये Section १५५ Mutations या option मधून घेता येईल.";
            //    }
            //}
            //else if  (Convert.ToBoolean(approval_flag)==false)
            //{
            //    if (msg != "")
            //        msg += "\\n आणि";
            //    msg += "\\n सदर सर्व्हे क्रमांक हा अहवाल-३ (गाव नमुना १ व गाव नमुना ७ यांच्यामधील क्षेत्राचा फरक) मध्ये असून या सर्व्हे क्रमांकावर फेरफार घेण्यापूर्वी तहसीलदार अथवा नायब तहसीलदार (DBA) यांची परवानगी घेणे आवश्यक आहे. सदर परवानगी USER CREATION Module मध्ये Section १५५ Mutations या option मधून घेता येईल.";
            //}           

            return msg;
        }

        public DataSet fun_CheckSurveyAhwal1NTimes(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_CheckAhwal1NTimes", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public string funCheckAhwal1NTimes(string DistrictCode, string SchemaName, string ccode, DataTable dt_pins)
        {
            string msg = "अहवाल १ ची तफावत (पटीने). संभाव्य कारण : खातेदारांची क्षेत्र हे गाव नमुना ७ वरील क्षेत्रापेक्षा पटीने जास्त असल्यामुळे कलम १५५ चा अहवाल १ दुरुस्तीचा फेरफार घेऊन खातेदारांची क्षेत्र गाव नमुना ७ वरील क्षेत्राचा मेळात घेऊन योग्य ती दुरुस्ती करून मगच ७/१२ वर फेरफार घ्यावा. \\n सर्वे क्रमांक पुढीलप्रमाणे -";
            clscommonfunedit objclscommfunedit = new clscommonfunedit(objUser);
            string str = "";
            foreach (DataRow dr in dt_pins.Rows)
            {

                //DataSet ds2 = this.funReturnDataSet(objUser.district_code, "select (SELECT sum(jirayat_area_h+  bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h)*2  FROM " + TableName.Split('.')[0].ToString() + ".form7_area where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' )<=(SELECT sum(total_area_h+potkharaba)  FROM " + TableName.Split('.')[0].ToString() + ".form7_khata where  ccode='" + ccode + "' and marked<>'Y' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' ) ");
                
                //Changed by Sonali--27-02-2020
                DataSet ds2 = this.fun_CheckSurveyAhwal1NTimes(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                if (ds2 != null && ds2.Tables.Count > 0 && ds2.Tables[0].Rows.Count > 0 && Convert.ToString(ds2.Tables[0].Rows[0][0]) != "" && Convert.ToInt32(ds2.Tables[0].Rows[0][0]) >= 1)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        if (i == 0)
                        {
                            if (str != "")
                            {
                                str += ", " + Convert.ToString(dr["pin"]);
                            }
                            else
                            {
                                str = Convert.ToString(dr["pin"]);
                            }
                        }
                        else
                        {
                            if (Convert.ToString(dr["pin" + i]) != "")
                            {
                                str += "/" + Convert.ToString(dr["pin" + i]);
                            }
                        }
                    }

                }

            }

            if (str != "")
            {
                msg += str;
            }
            else
            {
                msg = "";
            }



            return msg;
        }

        public string fun_get_imaginary_mut_no_check(string DistrictCode, string SchemaName, string ccode)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_imaginary_mut_no_check", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            DataSet set = dbHandler.FillDataset(command);
            return dbHandler.ExecuteScalarstring(command);
        }
        public string fun_get_username_user_type_1(string DistrictCode, string SchemaName, string ccode)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_username_user_type_1", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            DataSet set = dbHandler.FillDataset(command);
            return dbHandler.ExecuteScalarstring(command);
        }

        public DataSet fun_get_closed_survey_count(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_closed_survey_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public int fun_get_tbl_allowahwal1_count(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_tbl_allowahwal1_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return dbHandler.ExecuteScalar(command);
            
        }
        public DataSet fun_get_f7_area_live_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_f7_area_live_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_f7k_area_live_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8,int img_mut_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_f7k_area_live_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            dbHandler.SetInParameter(command, "@imgmutno", DbType.Int32, img_mut_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_get_pre_f7_area_live_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_pre_f7_area_live_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_pre_f7k_area_live_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8,int img_mut_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_pre_f7k_area_live_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            dbHandler.SetInParameter(command, "@imgmutno", DbType.Int32, img_mut_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_holder_detail(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_holder_detail", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_f7k_details_not_in_hd(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_f7k_details_not_in_hd", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_get_khata_details_by_khatano(string DistrictCode, string SchemaName, string ccode, string khata_no,int img_mut_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_khata_details_by_khatano", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@khatano", DbType.String, khata_no);
            dbHandler.SetInParameter(command, "@imgmutno", DbType.Int32, img_mut_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public int fun_get_tbl_check_survey_count(string DistrictCode, string SchemaName, string ccode,int mut_no, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8,string mut_type)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_tbl_check_survey_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@mutno", DbType.Int32, mut_no);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            dbHandler.SetInParameter(command, "@mutation_type", DbType.String, mut_type);
            DataSet set = dbHandler.FillDataset(command);
            return dbHandler.ExecuteScalar(command);

        }

        public DataTable fun_get_tbl_check_survey_details(string DistrictCode, string SchemaName, string ccode, int mut_no, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, string mut_type)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_tbl_check_survey_details", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            dbHandler.SetInParameter(command, "@mut_type", DbType.String, mut_type);
            DataTable dt = dbHandler.FillDataTable(command);
            return dt;
        }
        public DataSet fun_get_khata_no_by_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_khata_no_by_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }


        public void fun_insert_tbl_check_survey(string DistrictCode, string SchemaName, string ccode, string newpin, string newpin1, string newpin2, string newpin3, string newpin4, string newpin5, string newpin6, string newpin7, string newpin8, Boolean newreport1, Boolean newreport2, Boolean newreport3, Boolean newreport4, Boolean newreport5, Boolean newreport6, Boolean newreport7, Boolean newreport8, Boolean newreport9, Boolean newreport10, Boolean newreport11, Boolean newreport12, Boolean newreport13, Boolean newreport14, Boolean newf7_all_duplicate, Boolean newf7a_all_duplicate, Boolean newf7k_all_duplicate, Boolean newhd_all_duplicate, Boolean newf8a_all_duplicate, Boolean newf7_mut_no_all_duplicate, Boolean newf7_orights_all_duplicate, Boolean newf7_pk_duplicate, Boolean newf7a_pk_duplicate, Boolean newf7k_pk_duplicate, Boolean newhd_pk_duplicate, Boolean newf8a_pk_duplicate, Boolean newf7_mut_no_pk_duplicate, Boolean newf7_orights_pk_duplicate, Boolean newf7_data_integrity, Boolean newf7a_data_integrity, Boolean newf7k_data_integrity, Boolean newhd_data_integrity, Boolean newf8a_data_integrity, Boolean newf7_mut_no_data_integrity, Boolean newf7_orights_data_integrity, int newmut_no, string newremark, string newmut_type)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_insert_tbl_check_survey", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, newpin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, newpin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, newpin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, newpin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, newpin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, newpin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, newpin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, newpin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, newpin8);
            dbHandler.SetInParameter(command, "@newreport1", DbType.Boolean, newreport1);
            dbHandler.SetInParameter(command, "@newreport2", DbType.Boolean, newreport2);
            dbHandler.SetInParameter(command, "@newreport3", DbType.Boolean, newreport3);
            dbHandler.SetInParameter(command, "@newreport4", DbType.Boolean, newreport4);
            dbHandler.SetInParameter(command, "@newreport5", DbType.Boolean, newreport5);
            dbHandler.SetInParameter(command, "@newreport6", DbType.Boolean, newreport6);
            dbHandler.SetInParameter(command, "@newreport7", DbType.Boolean, newreport7);
            dbHandler.SetInParameter(command, "@newreport8", DbType.Boolean, newreport8);
            dbHandler.SetInParameter(command, "@newreport9", DbType.Boolean, newreport9);
            dbHandler.SetInParameter(command, "@newreport10", DbType.Boolean, newreport10);
            dbHandler.SetInParameter(command, "@newreport11", DbType.Boolean, newreport11);
            dbHandler.SetInParameter(command, "@newreport12", DbType.Boolean, newreport12);
            dbHandler.SetInParameter(command, "@newreport13", DbType.Boolean, newreport13);
            dbHandler.SetInParameter(command, "@newreport14", DbType.Boolean, newreport14);
            dbHandler.SetInParameter(command, "@newf7_all_duplicate", DbType.Boolean, newf7_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7a_all_duplicate", DbType.Boolean, newf7a_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7k_all_duplicate", DbType.Boolean, newf7k_all_duplicate);
            dbHandler.SetInParameter(command, "@newhd_all_duplicate", DbType.Boolean, newhd_all_duplicate);
            dbHandler.SetInParameter(command, "@newf8a_all_duplicate", DbType.Boolean, newf8a_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7_mut_no_all_duplicate", DbType.Boolean, newf7_mut_no_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7_orights_all_duplicate", DbType.Boolean, newf7_orights_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7_pk_duplicate", DbType.Boolean, newf7_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7a_pk_duplicate", DbType.Boolean, newf7a_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7k_pk_duplicate", DbType.Boolean, newf7k_pk_duplicate);
            dbHandler.SetInParameter(command, "@newhd_pk_duplicate", DbType.Boolean, newhd_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf8a_pk_duplicate", DbType.Boolean, newf8a_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7_mut_no_pk_duplicate", DbType.Boolean, newf7_mut_no_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7_orights_pk_duplicate", DbType.Boolean, newf7_orights_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7_data_integrity", DbType.Boolean, newf7_data_integrity);
            dbHandler.SetInParameter(command, "@newf7a_data_integrity", DbType.Boolean, newf7a_data_integrity);
            dbHandler.SetInParameter(command, "@newf7k_data_integrity", DbType.Boolean, newf7k_data_integrity);
            dbHandler.SetInParameter(command, "@newhd_data_integrity", DbType.Boolean, newhd_data_integrity);
            dbHandler.SetInParameter(command, "@newf8a_data_integrity", DbType.Boolean, newf8a_data_integrity);
            dbHandler.SetInParameter(command, "@newf7_mut_no_data_integrity", DbType.Boolean, newf7_mut_no_data_integrity);
            dbHandler.SetInParameter(command, "@newf7_orights_data_integrity", DbType.Boolean, newf7_orights_data_integrity);
            dbHandler.SetInParameter(command, "@newmut_no", DbType.Int32, newmut_no);
            dbHandler.SetInParameter(command, "@newremark", DbType.String, newremark);
            dbHandler.SetInParameter(command, "@newmut_type", DbType.String, newmut_type);        

            DataSet set = dbHandler.FillDataset(command);
           //return dbHandler.ExecuteScalar(command);
            dbHandler.ExecuteNonQuery(command);
        }


        public void fun_update_tbl_check_survey(string DistrictCode, string SchemaName, string ccode, string newpin, string newpin1, string newpin2, string newpin3, string newpin4, string newpin5, string newpin6, string newpin7, string newpin8, Boolean newreport1, Boolean newreport2, Boolean newreport3, Boolean newreport4, Boolean newreport5, Boolean newreport6, Boolean newreport7, Boolean newreport8, Boolean newreport9, Boolean newreport10, Boolean newreport11, Boolean newreport12, Boolean newreport13, Boolean newreport14, Boolean newf7_all_duplicate, Boolean newf7a_all_duplicate, Boolean newf7k_all_duplicate, Boolean newhd_all_duplicate, Boolean newf8a_all_duplicate, Boolean newf7_mut_no_all_duplicate, Boolean newf7_orights_all_duplicate, Boolean newf7_pk_duplicate, Boolean newf7a_pk_duplicate, Boolean newf7k_pk_duplicate, Boolean newhd_pk_duplicate, Boolean newf8a_pk_duplicate, Boolean newf7_mut_no_pk_duplicate, Boolean newf7_orights_pk_duplicate, Boolean newf7_data_integrity, Boolean newf7a_data_integrity, Boolean newf7k_data_integrity, Boolean newhd_data_integrity, Boolean newf8a_data_integrity, Boolean newf7_mut_no_data_integrity, Boolean newf7_orights_data_integrity, string newremark)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_update_tbl_check_survey", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, newpin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, newpin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, newpin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, newpin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, newpin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, newpin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, newpin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, newpin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, newpin8);
            dbHandler.SetInParameter(command, "@newreport1", DbType.Boolean, newreport1);
            dbHandler.SetInParameter(command, "@newreport2", DbType.Boolean, newreport2);
            dbHandler.SetInParameter(command, "@newreport3", DbType.Boolean, newreport3);
            dbHandler.SetInParameter(command, "@newreport4", DbType.Boolean, newreport4);
            dbHandler.SetInParameter(command, "@newreport5", DbType.Boolean, newreport5);
            dbHandler.SetInParameter(command, "@newreport6", DbType.Boolean, newreport6);
            dbHandler.SetInParameter(command, "@newreport7", DbType.Boolean, newreport7);
            dbHandler.SetInParameter(command, "@newreport8", DbType.Boolean, newreport8);
            dbHandler.SetInParameter(command, "@newreport9", DbType.Boolean, newreport9);
            dbHandler.SetInParameter(command, "@newreport10", DbType.Boolean, newreport10);
            dbHandler.SetInParameter(command, "@newreport11", DbType.Boolean, newreport11);
            dbHandler.SetInParameter(command, "@newreport12", DbType.Boolean, newreport12);
            dbHandler.SetInParameter(command, "@newreport13", DbType.Boolean, newreport13);
            dbHandler.SetInParameter(command, "@newreport14", DbType.Boolean, newreport14);
            dbHandler.SetInParameter(command, "@newf7_all_duplicate", DbType.Boolean, newf7_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7a_all_duplicate", DbType.Boolean, newf7a_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7k_all_duplicate", DbType.Boolean, newf7k_all_duplicate);
            dbHandler.SetInParameter(command, "@newhd_all_duplicate", DbType.Boolean, newhd_all_duplicate);
            dbHandler.SetInParameter(command, "@newf8a_all_duplicate", DbType.Boolean, newf8a_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7_mut_no_all_duplicate", DbType.Boolean, newf7_mut_no_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7_orights_all_duplicate", DbType.Boolean, newf7_orights_all_duplicate);
            dbHandler.SetInParameter(command, "@newf7_pk_duplicate", DbType.Boolean, newf7_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7a_pk_duplicate", DbType.Boolean, newf7a_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7k_pk_duplicate", DbType.Boolean, newf7k_pk_duplicate);
            dbHandler.SetInParameter(command, "@newhd_pk_duplicate", DbType.Boolean, newhd_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf8a_pk_duplicate", DbType.Boolean, newf8a_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7_mut_no_pk_duplicate", DbType.Boolean, newf7_mut_no_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7_orights_pk_duplicate", DbType.Boolean, newf7_orights_pk_duplicate);
            dbHandler.SetInParameter(command, "@newf7_data_integrity", DbType.Boolean, newf7_data_integrity);
            dbHandler.SetInParameter(command, "@newf7a_data_integrity", DbType.Boolean, newf7a_data_integrity);
            dbHandler.SetInParameter(command, "@newf7k_data_integrity", DbType.Boolean, newf7k_data_integrity);
            dbHandler.SetInParameter(command, "@newhd_data_integrity", DbType.Boolean, newhd_data_integrity);
            dbHandler.SetInParameter(command, "@newf8a_data_integrity", DbType.Boolean, newf8a_data_integrity);
            dbHandler.SetInParameter(command, "@newf7_mut_no_data_integrity", DbType.Boolean, newf7_mut_no_data_integrity);
            dbHandler.SetInParameter(command, "@newf7_orights_data_integrity", DbType.Boolean, newf7_orights_data_integrity);
            dbHandler.SetInParameter(command, "@newremark", DbType.String, newremark);
          

            DataSet set = dbHandler.FillDataset(command);
           // return dbHandler.ExecuteScalar(command);

            dbHandler.ExecuteNonQuery(command);
        }
        public DataTable funCheckSurvey(string DistrictCode, string SchemaName, DataTable dt_pins, string ccode, int mut_no, string mut_type)
        {

            clscommonfunedit objclscommfunedit = new clscommonfunedit(objUser);
          //  string imaginary_mut_no_flag = objclscommfunedit.funReturnSingleValue(DBName, TableName.Split('.')[0].ToString() + ".m_village_census_check", "imaginary_mut_no_check", "ccode='" + ccode + "'", "");
            
            //Changed by Sonali--27-02-2020
            string imaginary_mut_no_flag = this.fun_get_imaginary_mut_no_check(DistrictCode, SchemaName, ccode);
            string imaginary_mut_no = "100000";
            if (Convert.ToBoolean(imaginary_mut_no_flag))
            {
                imaginary_mut_no = "100000";
            }
            else
            {
                imaginary_mut_no = "5000000";
            }

            bool report1 = false, report2 = false, report3 = false, report4 = false, report5 = false, report6 = false,
                 report7 = false, report8 = false, report9 = false, report10 = false, report11 = false, report12 = false,
                 report13 = false, report14 = false, f7_all_duplicate = false, f7a_all_duplicate = false, f7k_all_duplicate = false,
                 hd_all_duplicate = false, f8a_all_duplicate = false, f7_mut_no_all_duplicate = false,
                 f7_orights_all_duplicate = false, f7_pk_duplicate = false, f7a_pk_duplicate = false,
                 f7k_pk_duplicate = false, hd_pk_duplicate = false, f8a_pk_duplicate = false, f7_mut_no_pk_duplicate = false,
                 f7_orights_pk_duplicate = false, f7_data_integrity = false, f7a_data_integrity = false, f7k_data_integrity = false,
                 hd_data_integrity = false, f8a_data_integrity = false, f7_mut_no_data_integrity = false, f7_orights_data_integrity = false;

            string pin_value = "";
            string blank_area = "";
             DataTable dt_chk_surveynew=new DataTable();
            DataBaseHandler handler = new DataBaseHandler(objUser);

            //string loginid = this.funReturnSingleValue(DBName, TableName.Split('.')[0].ToString() + ".m_officermast", "username", "ccode='" + ccode + "' and user_type='1'", "");
            //Changed by Sonali--27-02-2020
            string loginid = this.fun_get_username_user_type_1(DistrictCode, SchemaName,ccode);
            foreach (DataRow dr in dt_pins.Rows)
            {
                if (pin_value != "")
                {
                    pin_value = pin_value + " or " + "pin||' '||pin1||' '||pin2||' '||pin3||' '||pin4||' '||pin5||' '||pin6||' '||pin7||' '||pin8='" + Convert.ToString(dr["pin"]) + " " + Convert.ToString(dr["pin1"]) + " " + Convert.ToString(dr["pin2"]) + " " + Convert.ToString(dr["pin3"]) + " " + Convert.ToString(dr["pin4"]) + " " + Convert.ToString(dr["pin5"]) + " " + Convert.ToString(dr["pin6"]) + " " + Convert.ToString(dr["pin7"]) + " " + Convert.ToString(dr["pin8"]) + "'";
                }
                else
                    pin_value = "(pin||' '||pin1||' '||pin2||' '||pin3||' '||pin4||' '||pin5||' '||pin6||' '||pin7||' '||pin8='" + Convert.ToString(dr["pin"]) + " " + Convert.ToString(dr["pin1"]) + " " + Convert.ToString(dr["pin2"]) + " " + Convert.ToString(dr["pin3"]) + " " + Convert.ToString(dr["pin4"]) + " " + Convert.ToString(dr["pin5"]) + " " + Convert.ToString(dr["pin6"]) + " " + Convert.ToString(dr["pin7"]) + " " + Convert.ToString(dr["pin8"]) + "'";

                #region [---100% Duplicates Check---]
                //This check is dissabled on 28/02/2017
                //int  total_count = 0,  count_f8A = 0, count_HD = 0;
                //DataTable dt;
                //total_count = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form7", "count(*)", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                ////dt = this.funReturnDataTable(DBName, TableName.Split('.')[0] + ".form7", " distinct  *", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'", "");
                //dt = this.funReturnDataTable(DBName, TableName.Split('.')[0] + ".form7", " distinct  *", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                //if (total_count > dt.Rows.Count)
                //    f7_all_duplicate = true;
                //total_count = 0;
                //dt = null;

                //total_count = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form7_area", "count(*)", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                //dt = this.funReturnDataTable(DBName, TableName.Split('.')[0] + ".form7_area", " distinct  *", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                //if (total_count > dt.Rows.Count)
                //    f7a_all_duplicate = true;
                //total_count = 0;
                //dt = null;

                //total_count = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form7_khata", "count(*)", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                //dt = this.funReturnDataTable(DBName, TableName.Split('.')[0] + ".form7_khata", " distinct  *", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                //if (total_count > dt.Rows.Count)
                //    f7k_all_duplicate = true;
                //total_count = 0;
                //dt = null;

                //total_count = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form7_mut_no", "count(*)", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                //dt = this.funReturnDataTable(DBName, TableName.Split('.')[0] + ".form7_mut_no", " distinct  *", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                //if (total_count > dt.Rows.Count)
                //    f7_mut_no_all_duplicate = true;
                //total_count = 0;
                //dt = null;

                //total_count = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form7_orights", "count(*)", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                //dt = this.funReturnDataTable(DBName, TableName.Split('.')[0] + ".form7_orights", " distinct  *", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "");
                //if (total_count > dt.Rows.Count)
                //    f7_orights_all_duplicate = true;
                //total_count = 0;
                //dt = null;

                //DataTable dt_khata = this.funReturnDataTable(DBName, TableName.Split('.')[0] + ".form7_khata", " distinct  khata_no", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and marked<>'Y'", "");
                //if (dt_khata.Rows.Count > 0)
                //{
                //    foreach (DataRow drow in dt_khata.Rows)
                //    {
                //        total_count = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form8a", "count(*)", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "' and replace(replace(trim(khata_no),' ',''),'	','')='" + Convert.ToString(drow["khata_no"]) + "'", "");
                //        dt = this.funReturnDataTable(DBName, TableName.Split('.')[0] + ".form8a", " distinct  *", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "' and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", "");
                //        if (total_count > dt.Rows.Count)
                //            f8a_all_duplicate = true;
                //        total_count = 0;
                //        dt = null;

                //        DataSet ds_form8a = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form8a a inner join (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no from " + TableName.Split('.')[0] + ".form8a group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no having count(*)>1) b on a.ccode = b.ccode and a.pin = b.pin and a.pin1 = b.pin1 and a.pin2 = b.pin2 and a.pin3 = b.pin3 and a.pin4 = b.pin4 and a.pin5 = b.pin5 and a.pin6 = b.pin6 and a.pin7 = b.pin7 and a.pin8 = b.pin8 and a.khata_no=b.khata_no and a.ccode='" + ccode + "' and replace(replace(trim(a.pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(a.pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(a.pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(a.pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(a.pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(a.pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(a.pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(a.pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(a.pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "' and replace(replace(trim(a.khata_no),' ',''),'	','')='" + Convert.ToString(drow["khata_no"]) + "'", "a.*", "", "a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5,a.pin6, a.pin7, a.pin8, a.khata_no, a.area_8a, a.assessment_8a");
                //        if (ds_form8a.Tables[0].Rows.Count > 1)
                //            f8a_pk_duplicate = true;

                //        count_f8A = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form8a", "count(*)", "ccode='" + ccode + "' and replace(replace(trim(pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "' and replace(replace(trim(khata_no),' ',''),'	','')='" + Convert.ToString(drow["khata_no"]) + "'", "");
                //        if (count_f8A == 0)
                //            f8a_data_integrity = true;

                //        total_count = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".holder_detail", "count(*)", "ccode='" + ccode + "' and replace(replace(trim(khata_no),' ',''),'	','')='" + Convert.ToString(drow["khata_no"]) + "'", "");
                //        dt = this.funReturnDataTable(DBName, TableName.Split('.')[0] + ".holder_detail", " distinct  *", "ccode='" + ccode + "' and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", "");
                //        if (total_count > dt.Rows.Count)
                //            hd_all_duplicate = true;
                //        total_count = 0;
                //        dt = null;
                //        //select  a.ccode,a.khata_no,a.fname,a.mname,a.lname,a.topan_name,a.old_mut_no,a.marked from mhrorpun_mul.holder_detail a inner join (select ccode,khata_no,fname,mname,lname,topan_name,usrno,old_mut_no ,marked from mhrorpun_mul.holder_detail group by ccode,khata_no,fname,mname,lname,topan_name,usrno,old_mut_no,marked having count(*)>1) b on a.ccode = b.ccode  and a.khata_no = b.khata_no and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.usrno = b.usrno and a.old_mut_no=b.old_mut_no and a.ccode='272500060310660000' and b.marked<>'Y' and replace(replace(trim(a.khata_no),' ',''),'	','') in ('1191','132','1546','1575','290','3371','919')  Order by a.ccode,a.khata_no,a.fname,a.mname,a.lname,a.topan_name,a.usrno,a.old_mut_no 
                //        DataSet ds_holder_detail = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".holder_detail a inner join (select ccode,khata_no,fname,mname,lname,topan_name,usrno,old_mut_no,marked  from " + TableName.Split('.')[0] + ".holder_detail group by ccode,khata_no,fname,mname,lname,topan_name,usrno,old_mut_no,marked having count(*)>1) b on a.ccode = b.ccode  and a.khata_no = b.khata_no and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.usrno = b.usrno and a.old_mut_no=b.old_mut_no and a.ccode='" + ccode + "' and b.marked<>'Y' and replace(replace(trim(a.khata_no),' ',''),'	','')='" + Convert.ToString(drow["khata_no"]) + "' ", "a.ccode,a.khata_no,a.fname,a.mname,a.lname,a.topan_name,a.old_mut_no,a.marked", "", "a.ccode,a.khata_no,a.fname,a.mname,a.lname,a.topan_name,a.usrno,a.old_mut_no");
                //        if (ds_holder_detail.Tables[0].Rows.Count > 1)
                //            hd_pk_duplicate = true;

                //        count_HD = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".holder_detail", "count(*)", "ccode='" + ccode + "' and replace(replace(trim(khata_no),' ',''),'	','')='" + Convert.ToString(drow["khata_no"]) + "'", "");
                //        if (count_HD == 0)
                //            hd_data_integrity = true;

                //        #region [---Report 7---]

                //        //int rpt7_flag = 0;
                //        //DataSet holder_khata_type_mismatch = this.funReturnDataSet(DBName, "(select a.khata_no,a.khata_type,b.khata_description,count(a.*) as cnt from " + TableName.Split('.')[0] + ".holder_detail a," + TableName.Split('.')[0] + ".m_khata_type b where ccode='" + ccode + "' and a.khata_type=b.khata_type and (a.khata_type='2' or a.khata_type='3' or a.khata_type='4' or a.khata_type='5' or a.khata_type='0') and a.marked<>'Y' and khata_no not like '%TKN%' and khata_no<>'' group by a.khata_no,a.khata_type,b.khata_description  having count(a.khata_no::int)=1 order by (a.khata_no::int))  union (select a.khata_no,a.khata_type,b.khata_description,count(a.*) from " + TableName.Split('.')[0] + ".holder_detail a," + TableName.Split('.')[0] + ".m_khata_type b where ccode='" + ccode + "' and a.khata_type=b.khata_type and (a.khata_type='1') and a.marked<>'Y' and khata_no not like '%TKN%' and khata_no<>'' group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int))");
                //        //if (holder_khata_type_mismatch.Tables[0].Rows.Count >= 1)
                //        //    rpt7_flag = 1;

                //        #endregion

                //        blank_area = this.funReturnSingleValue(DBName, TableName.Split('.')[0].ToString() + ".form7_khata", " case when (sum(total_area_h)=0) Then true else false end as result", "ccode='" + ccode + "' and marked!='Y' and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", "");
                //        if (blank_area == "True")
                //        {
                //            break;
                //        }

                //    }
                //}

                #endregion

                #region [---PK Duplicates---]
                //This check is dissabled on 28/02/2017
                //DataSet ds_form7 = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form7 a inner join (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenure_code,tenure_sub_code,tenure_sub_code1,mut_no from " + TableName.Split('.')[0] + ".form7 group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenure_code,tenure_sub_code,tenure_sub_code1,mut_no having count(*)>1) b on a.ccode = b.ccode  and a.pin = b.pin and a.pin1 = b.pin1 and a.pin2 = b.pin2 and a.pin3 = b.pin3 and a.pin4 = b.pin4 and a.pin5 = b.pin5 and a.pin6 = b.pin6 and a.pin7 = b.pin7 and a.pin8 = b.pin8 and a.tenure_code=b.tenure_code and a.tenure_sub_code=b.tenure_sub_code and a.tenure_sub_code1=b.tenure_sub_code1 and a.mut_no=b.mut_no and a.ccode='" + ccode + "' and replace(replace(trim(a.pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(a.pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(a.pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(a.pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(a.pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(a.pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(a.pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(a.pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(a.pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "a.*", "", "a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5,a.pin6, a.pin7, a.pin8, a.tenure_code, a.tenure_sub_code, a.tenure_sub_code1,a.mut_no");
                //if (ds_form7.Tables[0].Rows.Count > 1)
                //    f7_pk_duplicate = true;

                //DataSet ds_form7_area = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form7_area a  inner join (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,na_mut_no from " + TableName.Split('.')[0] + ".form7_area group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,na_mut_no having count(*)>1) b on a.ccode = b.ccode and a.pin = b.pin and a.pin1 = b.pin1 and a.pin2 = b.pin2 and a.pin3 = b.pin3 and a.pin4 = b.pin4 and a.pin5 = b.pin5 and a.pin6 = b.pin6 and a.pin7 = b.pin7 and a.pin8 = b.pin8 and a.mut_no=b.mut_no and a.na_mut_no=b.na_mut_no  and a.ccode='" + ccode + "' and replace(replace(trim(a.pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(a.pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(a.pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(a.pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(a.pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(a.pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(a.pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(a.pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(a.pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "a.*", "", "a.ccode, a.pin,a.pin1, a.pin2, a.pin3, a.pin4, a.pin5,a.pin6, a.pin7,a.pin8,a.mut_no,a.na_mut_no");
                //if (ds_form7_area.Tables[0].Rows.Count > 1)
                //    f7a_pk_duplicate = true;

                //DataSet ds_form7_khata = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form7_khata a inner join (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,fname,mname,lname,topan_name,marked from " + TableName.Split('.')[0] + ".form7_khata group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,fname,mname,lname,topan_name,marked having count(*)>1) b on a.ccode = b.ccode and a.pin = b.pin and a.pin1 = b.pin1 and a.pin2 = b.pin2 and a.pin3 = b.pin3 and a.pin4 = b.pin4 and a.pin5 = b.pin5 and a.pin6 = b.pin6 and a.pin7 = b.pin7 and a.pin8 = b.pin8 and a.khata_no = b.khata_no and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.marked=b.marked and a.ccode='" + ccode + "' and replace(replace(trim(a.pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(a.pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(a.pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(a.pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(a.pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(a.pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(a.pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(a.pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(a.pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "a.*", "", "a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7, a.pin8, a.khata_no, a.fname, a.mname, a.lname, a.topan_name, a.marked");
                //if (ds_form7_khata.Tables[0].Rows.Count > 1)
                //    f7k_pk_duplicate = true;

                //DataSet ds_form7_orights = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form7_orights a inner join (SELECT ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,other_rights_code,other_rights_sub_code,tenant_name,usrno,old_mut_no FROM " + TableName.Split('.')[0] + ".form7_orights GROUP BY ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_no,other_rights_code,other_rights_sub_code,tenant_name,usrno,old_mut_no HAVING count(*) > 1 ) b on a.ccode = b.ccode and a.pin = b.pin and a.pin1 = b.pin1 and a.pin2 =  b.pin2 and a.pin3 = b.pin3 and a.pin4 = b.pin4 and a.pin5 = b.pin5 and a.pin6 = b.pin6 and a.pin7 = b.pin7 and a.pin8 = b.pin8  and  a.mut_no = b.mut_no and a.other_rights_code = b.other_rights_code  and a.other_rights_sub_code = b.other_rights_sub_code and  a.tenant_name=b.tenant_name and a.usrno = b.usrno and a.old_mut_no=b.old_mut_no and a.ccode='" + ccode + "' and replace(replace(trim(a.pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(a.pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(a.pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(a.pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(a.pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(a.pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(a.pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(a.pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(a.pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "a.*", "", "a.ccode, a.pin, a.pin1, a.pin2, a.pin3, a.pin4, a.pin5, a.pin6, a.pin7,a.pin8,a.mut_no,a.other_rights_code,a.other_rights_sub_code,a.tenant_name,a.usrno,a.old_mut_no");
                //if (ds_form7_orights.Tables[0].Rows.Count > 1)
                //    f7_orights_pk_duplicate = true;

                //DataSet ds_form7_mut_no = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form7_mut_no a inner join (select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mutation_no from " + TableName.Split('.')[0] + ".form7_mut_no group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mutation_no having count(*)>1) b on a.ccode = b.ccode and a.pin = b.pin and a.pin1 = b.pin1 and a.pin2 = b.pin2 and a.pin3 = b.pin3 and a.pin4 = b.pin4 and a.pin5 = b.pin5 and a.pin6 = b.pin6 and a.pin7 = b.pin7 and a.pin8 = b.pin8  and a.mutation_no = b.mutation_no and a.ccode='" + ccode + "' and replace(replace(trim(a.pin),' ',''),'	','')='" + Convert.ToString(dr["pin"]) + "' and replace(replace(trim(a.pin1),' ',''),'	','')='" + Convert.ToString(dr["pin1"]) + "' and replace(replace(trim(a.pin2),' ',''),'	','')='" + Convert.ToString(dr["pin2"]) + "' and replace(replace(trim(a.pin3),' ',''),'	','')='" + Convert.ToString(dr["pin3"]) + "' and replace(replace(trim(a.pin4),' ',''),'	','')='" + Convert.ToString(dr["pin4"]) + "' and replace(replace(trim(a.pin5),' ',''),'	','')='" + Convert.ToString(dr["pin5"]) + "' and replace(replace(trim(a.pin6),' ',''),'	','')='" + Convert.ToString(dr["pin6"]) + "' and replace(replace(trim(a.pin7),' ',''),'	','')='" + Convert.ToString(dr["pin7"]) + "' and replace(replace(trim(a.pin8),' ',''),'	','')='" + Convert.ToString(dr["pin8"]) + "'", "a.*", "", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mutation_no");
                //if (ds_form7_mut_no.Tables[0].Rows.Count > 1)
                //    f7_mut_no_pk_duplicate = true;

                #endregion

                #region [---Data Integrity Check---]
                //This check is dissabled on 28/02/2017
                //int count_f7 = 0, count_f7A = 0, count_f7K = 0;
                //count_f7 = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form7", "count(*)", "ccode='" + ccode + "'and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'", "");
                ////if (count_f7 == 0)
                ////    f7_data_integrity = true;

                //count_f7A = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form7_area", "count(*)", "ccode='" + ccode + "'and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'", "");
                ////if (count_f7A == 0)
                ////    f7a_data_integrity = true;

                //count_f7K = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form7_khata", "count(*)", "ccode='" + ccode + "'and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'", "");
                ////if (count_f7K == 0)
                ////    f7k_data_integrity = true;

                //if (count_f7 > 0)
                //{
                //    f7_data_integrity = false;
                //    if (count_f7A > 0)
                //    {
                //        f7a_data_integrity = false;
                //    }
                //    else
                //    {
                //        f7a_data_integrity = true;
                //    }

                //    if (count_f7K > 0)
                //    {
                //        f7k_data_integrity = false;
                //    }
                //    else
                //    {
                //        f7k_data_integrity = true;
                //    }
                //}
                //else
                //{
                //    f7_data_integrity = true;
                //    if (count_f7A > 0)
                //    {
                //        f7a_data_integrity = false;
                //    }
                //    else
                //    {
                //        f7a_data_integrity = true;
                //    }

                //    if (count_f7K > 0)
                //    {
                //        f7k_data_integrity = false;
                //    }
                //    else
                //    {
                //        f7k_data_integrity = true;
                //    }

                //}


                #endregion

                #region [---Report 1---]


                //DataSet f7_closed = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form7_khata ", "count(*)", "ccode='" + ccode + "'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and  khata_no ='500001' ", "");
                //Changed by Sonali--27-02-2020
                DataSet f7_closed = this.fun_get_closed_survey_count(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                int rpt1_flag = 0;
                if (f7_closed == null || f7_closed.Tables.Count == 0 || Convert.ToInt32(f7_closed.Tables[0].Rows[0][0]) == 0)
                {
                    //int cnt = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".tbl_allowahwal1 ", "Count(*)", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and approval_flag=true", "");
                    //Changed by Sonali--27-02-2020
                    int cnt = this.fun_get_tbl_allowahwal1_count(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                    if (cnt == 0)
                    {
                        //DataSet f7_area = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form7_area a," + TableName.Split('.')[0] + ".form7 b", " distinct  a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h,b.khand_no", "a.ccode='" + ccode + "' and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + TableName.Split('.')[0] + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
                       // DataSet f7_khata = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + ccode + "' and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  mut_no <=" + imaginary_mut_no + " and a.marked<>'Y'  and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + TableName.Split('.')[0] + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
                       
                         //Changed by Sonali--27-02-2020
                        DataSet f7_area=this.fun_get_f7_area_live_survey_no(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                        DataSet f7_khata = this.fun_get_f7k_area_live_survey_no(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]),Convert.ToInt32(imaginary_mut_no));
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

                                if (Convert.ToString(f7_area.Tables[0].Rows[i]["khand_no"]) != "2")
                                {
                                    #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
                                    if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
                                    {
                                        if ((Convert.ToDecimal(Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"])) > Convert.ToDecimal(0.01) && ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.01))) || (Convert.ToDecimal(Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"])) < Convert.ToDecimal(-0.01) && ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.01))))
                                        {

                                            rpt1_flag = 1;

                                        }
                                    }
                                    #endregion

                                    #region [---CASE 2 : Potkharaba is non zero in form7_khata and non zero in form7_area]
                                    if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) != "0.0000")
                                    {
                                        if ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.01) || (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.01))
                                        {
                                            rpt1_flag = 1;
                                        }
                                    }
                                    #endregion
                                }
                                else
                                {
                                    #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
                                    if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
                                    {
                                        if ((Convert.ToDecimal(Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"])) > Convert.ToDecimal(0.10) && ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.10))) || (Convert.ToDecimal(Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"])) < Convert.ToDecimal(-0.10) && ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.10))))
                                        {

                                            rpt1_flag = 1;

                                        }
                                    }
                                    #endregion

                                    #region [---CASE 2 : Potkharaba is non zero in form7_khata and non zero in form7_area]
                                    if (Convert.ToString(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) != "0.0000")
                                    {
                                        if ((Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.10) || (Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.10))
                                        {
                                            rpt1_flag = 1;
                                        }
                                    }
                                    #endregion
                                }
                            }

                        }
                        if (rpt1_flag != 1)
                        {
                            //DataSet pre_f7_area = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".pre_form7_area a," + TableName.Split('.')[0] + ".pre_form7 b", " distinct  a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,(a.net_culti_area_h+a.na_area_h) as form7_area,(a.potkharaba_a_h+a.potkharaba_b_h) as potkharaba_a_h,b.khand_no", "a.ccode='" + ccode + "' and b.marked<>'Y' and a.ccode=b.ccode  and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + TableName.Split('.')[0] + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001')", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
                            //DataSet pre_f7_khata = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".pre_form7_khata a", "a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,sum(a.total_area_h) as form7_khata_area,sum(a.potkharaba) form7_khata_potkharaba", "a.ccode='" + ccode + "' and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and  mut_no <=" + imaginary_mut_no + " and a.marked<>'Y'  and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8)  not  in ( select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + TableName.Split('.')[0] + ".form7_khata where  ccode='" + ccode + "' and   khata_no='500001') group by a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", " a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");
                            
                            //Changed by Sonali--27-02-2020
                            DataSet pre_f7_area = this.fun_get_pre_f7_area_live_survey_no(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                            DataSet pre_f7_khata = this.fun_get_pre_f7k_area_live_survey_no(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]), Convert.ToInt32(imaginary_mut_no));
                            if (pre_f7_area != null && pre_f7_khata != null && pre_f7_area.Tables[0].Rows.Count > 0 && pre_f7_khata.Tables[0].Rows.Count > 0)
                                for (int i = 0; i < pre_f7_area.Tables[0].Rows.Count; i++)
                                {
                                    if (Convert.ToString(pre_f7_area.Tables[0].Rows[i]["khand_no"]) != "2")
                                    {
                                        #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
                                        if (Convert.ToString(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
                                        {
                                            if ((Convert.ToDecimal(Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"])) > Convert.ToDecimal(0.01) && ((Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.01))) || (Convert.ToDecimal(Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"])) < Convert.ToDecimal(-0.01) && ((Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.01))))
                                            {

                                                rpt1_flag = 1;

                                            }
                                        }
                                        #endregion

                                        #region [---CASE 2 : Potkharaba is non zero in form7_khata and non zero in form7_area]
                                        if (Convert.ToString(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) != "0.0000")
                                        {
                                            if ((Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.01) || (Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.01))
                                            {
                                                rpt1_flag = 1;
                                            }
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        #region [---CASE 1 : Potkharaba is 0.00 in form7_khata but non zero in form7_area---]
                                        if (Convert.ToString(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) == "0.0000")
                                        {
                                            if ((Convert.ToDecimal(Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"])) > Convert.ToDecimal(0.10) && ((Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.10))) || (Convert.ToDecimal(Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) - Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"])) < Convert.ToDecimal(-0.10) && ((Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.10))))
                                            {

                                                rpt1_flag = 1;

                                            }
                                        }
                                        #endregion

                                        #region [---CASE 2 : Potkharaba is non zero in form7_khata and non zero in form7_area]
                                        if (Convert.ToString(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"]) != "0.0000")
                                        {
                                            if ((Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) > Convert.ToDecimal(0.10) || (Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_area"]) + Convert.ToDecimal(pre_f7_khata.Tables[0].Rows[i]["form7_khata_potkharaba"])) - (Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["form7_area"]) + Convert.ToDecimal(pre_f7_area.Tables[0].Rows[i]["potkharaba_a_h"])) < Convert.ToDecimal(-0.10))
                                            {
                                                rpt1_flag = 1;
                                            }
                                        }
                                        #endregion
                                    }
                                }
                        }
                    }


                }


                #endregion

                #region [---Report 2---]
                //This check is dissabled on 28/02/2017
                //int rpt2_flag = 0;
                //DataSet f7area_f7khata_mismatch = this.funReturnDataSet(DBName, "select a.khata_no,sum(a.total_area_h) as form7_khata_area,b.area_8a as form8a_area,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8 from  " + TableName.Split('.')[0] + ".form7_khata a," + TableName.Split('.')[0] + ".form8a b where a.ccode='" + ccode + "' and a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.khata_no=b.khata_no and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' group by b.area_8a,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.khata_no having b.area_8a<>sum(a.total_area_h) ");
                //if (f7area_f7khata_mismatch.Tables[0].Rows.Count >= 1)
                //    rpt2_flag = 1;

                #endregion

                #region [---Report 3 but logic of 15---]

                //int rpt3_flag = 0, na_flag = 0;
                //DataSet ds_form1_new = new DataSet();
                //DataSet ds_form7_rpt3 = new DataSet();
                //decimal form1_tot = 0, form7_tot = 0, form1_pot = 0, form7_pot = 0, form7_area = 0;
                //DataSet ds_form1 = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form1", " distinct  numeric_pin,pin", "ccode='" + ccode + "' and pin<>'' and pin='" + Convert.ToString(dr["pin"]) + "'", "numeric_pin,pin");
                //if (ds_form1.Tables[0].Rows.Count > 0)
                //{
                //    foreach (DataRow dr_rpt3 in ds_form1.Tables[0].Rows)
                //    {
                //        ds_form1_new = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form1", "*", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr_rpt3["pin"]) + "'", "numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8");
                //        ds_form7_rpt3 = this.funReturnDataSet(DBName, TableName.Split('.')[0] + ".form7_area a," + TableName.Split('.')[0] + ".form7 b", "a.*", "a.ccode='" + ccode + "' and a.pin='" + Convert.ToString(dr_rpt3["pin"]) + "' and b.marked<>'Y' and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.ccode=b.ccode", "a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8");

                //        #region [---Potkharaba in VF_I is maintained as NA in VF-VII Check 30-07-2014---]
                //        if (ds_form7_rpt3.Tables[0].Rows.Count > 0)
                //        {
                //            foreach (DataRow drtemp in ds_form7_rpt3.Tables[0].Select("na_area_h>0.0000"))
                //            {
                //                na_flag = 1;
                //                break;
                //            }
                //        }
                //        #endregion

                //        if (ds_form1_new.Tables[0].Rows.Count > 0)
                //        {
                //            for (int i = 0; i < ds_form1_new.Tables[0].Rows.Count; i++)
                //            {
                //                form1_tot += Convert.ToDecimal(ds_form1_new.Tables[0].Rows[i]["net_cultivable_h"]);
                //                form1_pot += Convert.ToDecimal(ds_form1_new.Tables[0].Rows[i]["uncultivable_h"]);
                //            }
                //        }

                //        if (ds_form7_rpt3.Tables[0].Rows.Count > 0)
                //        {
                //            for (int i = 0; i < ds_form7_rpt3.Tables[0].Rows.Count; i++)
                //            {
                //                string khand_no = this.funReturnSingleValue(DBName, TableName.Split('.')[0] + ".form7", "khand_no", "ccode='" + ccode + "' and pin='" + Convert.ToString(ds_form7_rpt3.Tables[0].Rows[i]["pin"]) + "' and pin1='" + Convert.ToString(ds_form7_rpt3.Tables[0].Rows[i]["pin1"]) + "' and pin2='" + Convert.ToString(ds_form7_rpt3.Tables[0].Rows[i]["pin2"]) + "' and pin3='" + Convert.ToString(ds_form7_rpt3.Tables[0].Rows[i]["pin3"]) + "' and pin4='" + Convert.ToString(ds_form7_rpt3.Tables[0].Rows[i]["pin4"]) + "' and pin5='" + Convert.ToString(ds_form7_rpt3.Tables[0].Rows[i]["pin5"]) + "' and pin6='" + Convert.ToString(ds_form7_rpt3.Tables[0].Rows[i]["pin6"]) + "' and pin7='" + Convert.ToString(ds_form7_rpt3.Tables[0].Rows[i]["pin7"]) + "' and pin8='" + Convert.ToString(ds_form7_rpt3.Tables[0].Rows[i]["pin8"]) + "'", "");
                //                if (khand_no.Trim() == "2")
                //                {
                //                    form7_tot += Math.Round((Convert.ToDecimal(ds_form7_rpt3.Tables[0].Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(ds_form7_rpt3.Tables[0].Rows[i]["na_area_h"])) / 100, 4);
                //                    form7_pot += Math.Round((Convert.ToDecimal(ds_form7_rpt3.Tables[0].Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(ds_form7_rpt3.Tables[0].Rows[i]["potkharaba_b_h"])) / 100, 4);
                //                }
                //                else
                //                {
                //                    form7_tot += Convert.ToDecimal(ds_form7_rpt3.Tables[0].Rows[i]["net_culti_area_h"]) + Convert.ToDecimal(ds_form7_rpt3.Tables[0].Rows[i]["na_area_h"]);
                //                    form7_pot += Convert.ToDecimal(ds_form7_rpt3.Tables[0].Rows[i]["potkharaba_a_h"]) + Convert.ToDecimal(ds_form7_rpt3.Tables[0].Rows[i]["potkharaba_b_h"]);
                //                }
                //            }
                //        }
                //        if (na_flag == 1)
                //        {
                //            if ((form1_tot + form1_pot) != (form7_tot + form7_pot))
                //                rpt3_flag = 1;
                //        }
                //        else if (form1_tot != form7_tot || form1_pot != form7_pot)
                //            rpt3_flag = 1;

                //        form1_tot = 0;
                //        form1_pot = 0;
                //        form7_tot = 0;
                //        form7_pot = 0;
                //        ds_form1_new = null;
                //        ds_form7_rpt3 = null;
                //        na_flag = 0;
                //    }
                //}
                //if (ds_form1.Tables[0].Rows.Count == 0)
                //    rpt3_flag = 1;
                //int f7_cnt = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".form7", "count(*)", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and marked<>'Y'", "");
                //if (f7_cnt == 0)
                //    rpt3_flag = 1;

                #endregion

                #region [---Report 4---]

                //int rpt4_flag = 0;
                //DataSet f7_area_mismatch = this.funReturnDataSet(DBName, "select jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h) as sum,total_area_h,na_area_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0] + ".form7_area  where total_area_h<>na_area_h and ccode='" + ccode + "' and total_area_h>0 and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' group by  jirayat_area_h,bagayat_area_h,tari_area_h,varkas_area_h,itar_area_h,potkharaba_a_h,potkharaba_b_h,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,total_area_h,na_area_h having sum(jirayat_area_h+bagayat_area_h+tari_area_h+varkas_area_h+itar_area_h+potkharaba_a_h+potkharaba_b_h+na_area_h)<>total_area_h and na_area_h<>0");
                //if (f7_area_mismatch.Tables[0].Rows.Count >= 1)
                //    rpt4_flag = 1;
                #endregion

                #region [---Report 5---]

                int rpt5_flag = 0;
               // DataSet holder_detail = this.funReturnDataSet(DBName, "SELECT  distinct  ccode,khata_no,fname||' '||mname||' '||lname||' '||topan_name as full_name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 FROM " + TableName.Split('.')[0] + ".form7_khata WHERE ccode='" + ccode + "' AND (khata_no,fname,mname,lname,topan_name) Not IN (select khata_no,fname,mname,lname,topan_name   from " + TableName.Split('.')[0] + ".holder_detail where ccode='" + ccode + "'  )  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'");
                
                //Changed by Sonali--27-02-2020
                DataSet holder_detail = this.fun_get_holder_detail(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                if (holder_detail.Tables[0].Rows.Count >= 1)
                    rpt5_flag = 1;


               // DataSet ds = funReturnDataSet(DBName, "select  distinct  ccode,khata_no::int,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,name from (select ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,string_agg(  distinct  fname||' '||mname||' '||lname||' '||topan_name,',' order by fname||' '||mname||' '||lname||' '||topan_name) as name from  " + TableName.Split('.')[0] + ".form7_khata where ccode='" + ccode + "' group by ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) as tbl where  (ccode,khata_no,name) not in (select ccode,khata_no,string_agg( distinct  fname||' '||mname||' '||lname||' '||topan_name ,','order by fname||' '||mname||' '||lname||' '||topan_name)  from " + TableName.Split('.')[0] + ".holder_detail where ccode='" + ccode + "' group by ccode,khata_no) and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'  ");
                
                //Changed by Sonali--27-02-2020
                DataSet ds = this.fun_get_f7k_details_not_in_hd(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                if (ds.Tables[0].Rows.Count >= 1)
                    rpt5_flag = 1;


                #endregion

                #region [---Report 6---]
                //This check is dissabled on 28/02/2017
                //int rpt6_flag = 0;
                //DataSet rpt6 = this.funReturnDataSet(DBName, "select  distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,fname,mname,lname,topan_name from " + TableName.Split('.')[0] + ".form7_khata  where ccode='" + ccode + "' and fname=(fname||''||mname||''||lname||''||topan_name) and mname='' and lname='' and topan_name='' and fname<>'सरकार' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे'  and (fname,mname,lname,topan_name) in(select fname,mname,lname,topan_name from " + TableName.Split('.')[0] + ".holder_detail where ccode='" + ccode + "' and fname=(fname||''||mname||''||lname||''||topan_name) and mname='' and lname='' and topan_name='' and fname<>'सरकार' and khata_no<>'500001' and fname<>'हा ७/१२ बंद झाला आहे'  and marked<>'Y' group by  fname,mname,lname,topan_name) and marked<>'Y' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' group by pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,fname,mname,lname,topan_name");
                //if (rpt6.Tables[0].Rows.Count >= 1)
                //    rpt6_flag = 1;

                #endregion

                #region [---Report 7---]

                int rptKhataType_flag = 0;
                //DataSet rpt7_khata_nos = this.funReturnDataSet(DBName, "select  distinct (khata_no)  from " + TableName.Split('.')[0] + ".form7_khata  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'");
                //Changed by Sonali--27-02-2020
                DataSet rpt7_khata_nos =this.fun_get_khata_no_by_survey_no(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                foreach (DataRow drow in rpt7_khata_nos.Tables[0].Rows)
                {

                    //DataSet rptKhataType = this.funReturnDataSet(DBName, "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) as cnt from " + TableName.Split('.')[0] + ".holder_detail a," + TableName.Split('.')[0] + ".m_khata_type b " +
                    //        " where ccode='" + ccode + "' and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='2' or a.khata_type='3' or a.khata_type='0')  and a.old_mut_no<" + imaginary_mut_no + " " +
                    //        " group by a.khata_no,a.khata_type,b.khata_description  having count(a.khata_no::int)=1 order by (a.khata_no::int)) union " +

                    //        "( select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + TableName.Split('.')[0] + ".holder_detail a," + TableName.Split('.')[0] + ".m_khata_type b " +
                    //        " where ccode='" + ccode + "'  and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='1')   and a.old_mut_no<" + imaginary_mut_no + " " +
                    //        " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +

                    //        "(select a.khata_no::int,a.khata_type,b.khata_description,count(a.*) from " + TableName.Split('.')[0] + ".holder_detail a," + TableName.Split('.')[0] + ".m_khata_type b where ccode='" + ccode + "'  and khata_no='" + drow["khata_no"] + "' and a.khata_type=b.khata_type and (a.khata_type='0')  and a.old_mut_no<" + imaginary_mut_no + " " +
                    //        " group by a.khata_no,a.khata_type,b.khata_description having count(a.khata_no::int)>1 order by (a.khata_no::int)) union " +
                    //        " ( select  distinct  a.khata_no::int,a.khata_type,'' as khata_description,count(a.*) from " + TableName.Split('.')[0] + ".holder_detail as a join " + TableName.Split('.')[0] + ".holder_detail as b " +
                    //        " on a.ccode=b.ccode and a.khata_no=b.khata_no and a.khata_type<>b.khata_type  " +
                    //        " where a.ccode='" + ccode + "'  and a.khata_no='" + drow["khata_no"] + "'  and a.old_mut_no<" + imaginary_mut_no + " group by a.khata_no,a.khata_type,khata_description having count(*)>1 order by khata_no)");


                    DataSet rptKhataType = this.fun_get_khata_details_by_khatano(DistrictCode, SchemaName, ccode, Convert.ToString(drow["khata_no"]), Convert.ToInt32(imaginary_mut_no));
                    if (rptKhataType.Tables[0].Rows.Count >= 1)
                        rptKhataType_flag = 1;

                }

                #endregion

                #region [---Report 8---]
                //This check is dissabled on 28/02/2017
                //int rpt8_flag = 0;
                //DataSet f7k_mut_blank = this.funReturnDataSet(DBName, "select khata_no,pin,pin,pin2,pin3,pin4,pin5,pin6,pin7,pin8,fname||' '||mname||' '||lname||' '||topan_name as full_name from " + TableName.Split('.')[0] + ".form7_khata where mut_no='0' and ccode='" + ccode + "' and marked<>'Y' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' order by (khata_no::int)");
                //if (f7k_mut_blank.Tables[0].Rows.Count >= 1)
                //    rpt8_flag = 1;

                #endregion

                #region [---Report 9---]
                //This check is dissabled on 28/02/2017
                //int rpt9_flag = 0;
                //DataSet wrong_pin = this.funReturnDataSet(DBName, "select  numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0] + ".form7 where  ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and (pin like '%\\+%' or pin1 like '%\\+%' or pin2 like '%\\+%' or pin3 like '%\\+%' or pin4 like '%\\+%'  or pin5 like '%\\+%' or pin6 like '%\\+%' or pin7 like '%\\+%'  or pin8 like '%\\+%'  or pin like '%\\-%' or pin1 like '%\\-%' or pin2 like '%\\-%' or pin3 like '%\\-%'  or pin4 like '%\\-%'  or pin5 like '%\\-%' or pin6 like '%\\-%' or pin7 like '%\\-%'  or pin8 like '%\\-%' or pin like '%\\*%' or pin1 like '%\\*%' or pin2 like '%\\*%' or pin3 like '%\\*%'  or pin4 like '%\\*%'  or pin5 like '%\\*%' or pin6 like '%\\*%' or pin7 like '%\\*%'  or pin8 like '%\\*%' or pin like '%\\/%' or pin1 like '%\\/%' or pin2 like '%\\/%'  or pin3 like '%\\/%'  or pin4 like '%\\/%'  or pin5 like '%\\/%' or pin6 like '%\\/%' or pin7 like '%\\/%'  or pin8 like '%\\/%'  ) order by numeric_pin");
                //if (wrong_pin.Tables[0].Rows.Count >= 1)
                //    rpt9_flag = 1;

                #endregion

                #region [---Report 10---]
                //This check is dissabled on 28/02/2017
                //int rpt10_flag = 0;
                //DataSet anne_pai = this.funReturnDataSet(DBName, "select ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,sum(anne)as anne ,sum(pai) as pai,(sum(anne)+(sum(pai)/12)::int) as calculated_anne,(sum(pai)%12)::int as remaining_pai FROM " + TableName.Split('.')[0] + ".form7_khata WHERE ccode='" + ccode + "'  and marked<>'Y' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' group by ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 having (sum(anne)+(sum(pai)/12)::int)>16");
                //if (anne_pai.Tables[0].Rows.Count >= 1)
                //    rpt10_flag = 1;

                #endregion

                #region [---Report 11---]
                //This check is dissabled on 28/02/2017
                //int rpt11_flag = 0;
                //DataSet other_right_code_zero = this.funReturnDataSet(DBName, "select mut_no,khata_no,tenant_name,numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0] + ".form7_orights where tenant_name<>'' and marked<>'Y' and other_rights_code=0 and ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' order by numeric_pin");
                //if (other_right_code_zero.Tables[0].Rows.Count >= 1)
                //    rpt11_flag = 1;

                #endregion

                #region [---Report 12---]
                //This check is dissabled on 28/02/2017
                //int rpt12_flag = 0;
                //DataSet f7or_mut_blank = this.funReturnDataSet(DBName, "select khata_no,numeric_pin,pin,pin,pin2,pin3,pin4,pin5,pin6,pin7,pin8,tenant_name from " + TableName.Split('.')[0] + ".form7_orights where mut_no='0' and marked<>'Y' and ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' order by numeric_pin");
                //if (f7or_mut_blank.Tables[0].Rows.Count >= 1)
                //    rpt12_flag = 1;

                #endregion

                #region [---Report 13---]
                //This check is dissabled on 28/02/2017
                //int rpt13_flag = 0;
                //DataSet tenure_0 = this.funReturnDataSet(DBName, "select  numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0] + ".form7 where  ccode='" + ccode + "' and tenure_code='0' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' order by numeric_pin");
                //if (tenure_0.Tables[0].Rows.Count >= 1)
                //    rpt13_flag = 1;

                #endregion

                #region [---Report 14---]
                //This check is dissabled on 28/02/2017
                //int rpt14_flag = 0;
                //DataSet frm7_present_pin = this.funReturnDataSet(DBName, "select a.ccode,a.khata_no,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8 from " + TableName.Split('.')[0] + ".form7 a," + TableName.Split('.')[0] + ".form7_area b where a.ccode='" + ccode + "' and b.na_area_h<=0.0000 and a.marked<>'Y' and a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "' and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and  a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "'  and a.pin8='" + Convert.ToString(dr["pin8"]) + "' and a.ccode=b.ccode and a.numeric_pin=b.numeric_pin and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and (a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in (select numeric_pin,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + TableName.Split('.')[0] + ".form12_main where ccode='" + ccode + "') order by numeric_pin");
                //if (frm7_present_pin.Tables[0].Rows.Count >= 1)
                //    rpt14_flag = 1;

                #endregion


                if (rpt1_flag == 1)
                    report1 = true;
                // if (rpt2_flag == 1)
                // report2 = true;
                //if (rpt3_flag == 1)
                //    report3 = true;
                //if (rpt4_flag == 1)
                //    report4 = true;
                if (rpt5_flag == 1)
                    report5 = true;
                //if (rpt6_flag == 1)
                //    report6 = true;
                if (rptKhataType_flag == 1)
                    report7 = true;
                // if (rpt8_flag == 1)
                // report8 = true;
                // if (rpt9_flag == 1)
                //report9 = true;
                // if (rpt10_flag == 1)
                // report10 = true;
                // if (rpt11_flag == 1)
                // report11 = true;
                // if (rpt12_flag == 1)
                // report12 = true;
                // if (rpt13_flag == 1)
                //report13 = true;
                //if (rpt14_flag == 1)
                //    report14 = true;

              //  int count_chk = this.funReturnSingleValueInt(DBName, TableName.Split('.')[0] + ".tbl_check_survey", "count(*)", "ccode='" + ccode + "' and mut_no='" + mut_no + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "' and mut_type='" + mut_type + "'", "");
               //Changed by Sonali--27-02-2020
                int count_chk = this.fun_get_tbl_check_survey_count(DistrictCode, SchemaName, ccode, Convert.ToInt32(mut_no), Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]), Convert.ToString(mut_type));
                  
                 if (count_chk == 0)
                    
                    //this.funInsertValueSevarthID(DBName, TableName.Split('.')[0] + ".tbl_check_survey", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,report1,report2,report3,report4,report5,report6,report7,report8,report9,report10,report11,report12,report13,report14,f7_all_duplicate,f7a_all_duplicate,f7k_all_duplicate,hd_all_duplicate,f8a_all_duplicate,f7_mut_no_all_duplicate,f7_orights_all_duplicate,f7_pk_duplicate,f7a_pk_duplicate,f7k_pk_duplicate,hd_pk_duplicate,f8a_pk_duplicate,f7_mut_no_pk_duplicate,f7_orights_pk_duplicate,f7_data_integrity,f7a_data_integrity,f7k_data_integrity,hd_data_integrity,f8a_data_integrity,f7_mut_no_data_integrity,f7_orights_data_integrity,mut_no,remark,mut_type", "'" + ccode + "','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + report1 + "','" + report2 + "','" + report3 + "','" + report4 + "','" + report5 + "','" + report6 + "','" + report7 + "','" + report8 + "','" + report9 + "','" + report10 + "','" + report11 + "','" + report12 + "','" + report13 + "','" + report14 + "','" + f7_all_duplicate + "','" + f7a_all_duplicate + "','" + f7k_all_duplicate + "','" + hd_all_duplicate + "','" + f8a_all_duplicate + "','" + f7_mut_no_all_duplicate + "','" + f7_orights_all_duplicate + "','" + f7_pk_duplicate + "','" + f7a_pk_duplicate + "','" + f7k_pk_duplicate + "','" + hd_pk_duplicate + "','" + f8a_pk_duplicate + "','" + f7_mut_no_pk_duplicate + "','" + f7_orights_pk_duplicate + "','" + f7_data_integrity + "','" + f7a_data_integrity + "','" + f7k_data_integrity + "','" + hd_data_integrity + "','" + f8a_data_integrity + "','" + f7_mut_no_data_integrity + "','" + f7_orights_data_integrity + "'," + mut_no + ",'" + blank_area + "','" + mut_type + "'", loginid);
                     //Changed by Sonali-28-02-2020 
                     this.fun_insert_tbl_check_survey(DistrictCode,SchemaName,ccode,Convert.ToString(dr["pin"]),Convert.ToString(dr["pin1"]),Convert.ToString(dr["pin2"]),Convert.ToString(dr["pin3"]),Convert.ToString(dr["pin4"]),Convert.ToString(dr["pin5"]),Convert.ToString(dr["pin6"]),Convert.ToString(dr["pin7"]),Convert.ToString(dr["pin8"]),report1,report2,report3,report4,report5,report6,report7,report8,report9,report10,report11,report12,report13,report14,f7_all_duplicate,f7a_all_duplicate,f7k_all_duplicate,hd_all_duplicate,f8a_all_duplicate,f7_mut_no_all_duplicate,f7_orights_all_duplicate,f7_pk_duplicate , f7a_pk_duplicate , f7k_pk_duplicate , hd_pk_duplicate , f8a_pk_duplicate , f7_mut_no_pk_duplicate , f7_orights_pk_duplicate , f7_data_integrity , f7a_data_integrity , f7k_data_integrity , hd_data_integrity , f8a_data_integrity , f7_mut_no_data_integrity , f7_orights_data_integrity , mut_no , blank_area , mut_type);
                     else
                 // this.funUpdateValueSevarthID(DBName, TableName.Split('.')[0] + ".tbl_check_survey", "report1='" + report1 + "',report2='" + report2 + "',report3='" + report3 + "',report4='" + report4 + "',report5='" + report5 + "',report6='" + report6 + "',report7='" + report7 + "',report8='" + report8 + "',report9='" + report9 + "',report10='" + report10 + "',report11='" + report11 + "',report12='" + report12 + "',report13='" + report13 + "',report14='" + report14 + "',f7_all_duplicate='" + f7_all_duplicate + "',f7a_all_duplicate='" + f7a_all_duplicate + "',f7k_all_duplicate='" + f7k_all_duplicate + "',hd_all_duplicate='" + hd_all_duplicate + "',f8a_all_duplicate='" + f8a_all_duplicate + "',f7_mut_no_all_duplicate='" + f7_mut_no_all_duplicate + "',f7_orights_all_duplicate='" + f7_orights_all_duplicate + "',f7_pk_duplicate='" + f7_pk_duplicate + "',f7a_pk_duplicate='" + f7a_pk_duplicate + "',f7k_pk_duplicate='" + f7k_pk_duplicate + "',hd_pk_duplicate='" + hd_pk_duplicate + "',f8a_pk_duplicate='" + f8a_pk_duplicate + "',f7_mut_no_pk_duplicate='" + f7_mut_no_pk_duplicate + "',f7_orights_pk_duplicate='" + f7_orights_pk_duplicate + "',f7_data_integrity='" + f7_data_integrity + "',f7a_data_integrity='" + f7a_data_integrity + "',f7k_data_integrity='" + f7k_data_integrity + "',hd_data_integrity='" + hd_data_integrity + "',f8a_data_integrity='" + f8a_data_integrity + "',f7_mut_no_data_integrity='" + f7_mut_no_data_integrity + "',f7_orights_data_integrity='" + f7_orights_data_integrity + "', remark='" + blank_area + "'", "ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "'  and pin8='" + Convert.ToString(dr["pin8"]) + "'", loginid);
                  //Changed by Sonali-28-02-2020 
                this.fun_update_tbl_check_survey(DistrictCode,SchemaName,ccode,Convert.ToString(dr["pin"]),Convert.ToString(dr["pin1"]),Convert.ToString(dr["pin2"]),Convert.ToString(dr["pin3"]),Convert.ToString(dr["pin4"]),Convert.ToString(dr["pin5"]),Convert.ToString(dr["pin6"]),Convert.ToString(dr["pin7"]),Convert.ToString(dr["pin8"]),report1,report2,report3,report4,report5,report6,report7,report8,report9,report10,report11,report12,report13,report14,f7_all_duplicate,f7a_all_duplicate,f7k_all_duplicate,hd_all_duplicate,f8a_all_duplicate,f7_mut_no_all_duplicate,f7_orights_all_duplicate,f7_pk_duplicate , f7a_pk_duplicate , f7k_pk_duplicate , hd_pk_duplicate , f8a_pk_duplicate , f7_mut_no_pk_duplicate , f7_orights_pk_duplicate , f7_data_integrity , f7a_data_integrity , f7k_data_integrity , hd_data_integrity , f8a_data_integrity , f7_mut_no_data_integrity , f7_orights_data_integrity  , blank_area );

            }
            pin_value = pin_value + ")";
          // DataTable dt_chk_survey = this.fun_get_tbl_check_survey_details(DBName, TableName.Split('.')[0] + ".tbl_check_survey", "*", "ccode='" + ccode + "' and mut_no='" + mut_no + "'  and " + pin_value + " and mut_type='" + mut_type + "'", "");

            //Changed by Sonali--28-02-2020
             foreach (DataRow dr in dt_pins.Rows)
            {
            DataTable dt_chk_survey = this.fun_get_tbl_check_survey_details(DistrictCode, SchemaName, ccode, mut_no,Convert.ToString(dr["pin"]),Convert.ToString(dr["pin1"]),Convert.ToString(dr["pin2"]),Convert.ToString(dr["pin3"]),Convert.ToString(dr["pin4"]),Convert.ToString(dr["pin5"]),Convert.ToString(dr["pin6"]),Convert.ToString(dr["pin7"]),Convert.ToString(dr["pin8"]), Convert.ToString(mut_type));
          
            dt_chk_surveynew.Merge(dt_chk_survey);
           
             }
             return dt_chk_surveynew;
        }

        public string fun_get_max_mut_no(string DistrictCode, string SchemaName, string ccode)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_max_mut_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            DataSet set = dbHandler.FillDataset(command);
            return dbHandler.ExecuteScalarstring(command);
        }

        public int fun_get_mutregister_count(string DistrictCode, string SchemaName, string ccode, int mut_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_mutregister_count", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@mutno", DbType.Int32, mut_no);

            DataSet set = dbHandler.FillDataset(command);
            return dbHandler.ExecuteScalar(command);

        }

        public void fun_delete_mut_kharedi_by_mutno(string DistrictCode, string SchemaName, string ccode, int mut_no, ref DbCommand dbCommand)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            dbCommand.CommandText = SchemaName + ".sp_delete_mut_kharedi_by_mutno";
            dbCommand.CommandType = CommandType.StoredProcedure;
            dbHandler.SetInParameter(dbCommand, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(dbCommand, "@mutno", DbType.Int32, mut_no);
            DataSet set = dbHandler.FillDataset(dbCommand);
            dbHandler.ExecuteScalarstring(dbCommand);
        
           
        }
        public void fun_delete_mut_kharedi_seller_by_mutno(string DistrictCode, string SchemaName, string ccode, int mut_no, ref DbCommand dbCommand)
        {
             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             dbCommand.CommandText = SchemaName + ".sp_delete_mut_kharedi_seller_by_mutno";
             dbCommand.CommandType = CommandType.StoredProcedure;
             dbHandler.SetInParameter(dbCommand, "@censuscode", DbType.String, ccode);
             dbHandler.SetInParameter(dbCommand, "@mutno", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(dbCommand);
             dbHandler.ExecuteScalarstring(dbCommand);
        }
        public void fun_delete_mut_kharedi_buyer_by_mutno(string DistrictCode, string SchemaName, string ccode, int mut_no, ref DbCommand dbCommand)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            dbCommand.CommandText = SchemaName + ".sp_delete_mut_kharedi_buyer_by_mutno";
            dbCommand.CommandType = CommandType.StoredProcedure;
            dbHandler.SetInParameter(dbCommand, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(dbCommand, "@mutno", DbType.Int32, mut_no);
            DataSet set = dbHandler.FillDataset(dbCommand);
            dbHandler.ExecuteScalarstring(dbCommand);
        }
        public void fun_delete_mut_kharedi_seller_khata_by_mutno(string DistrictCode, string SchemaName, string ccode, int mut_no, ref DbCommand dbCommand)
        {
            //objUser.district_code = objUser.district_code + "R";
            //DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //objUser.district_code = objUser.district_code.Replace("R", "");
            //DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_delete_mut_kharedi_seller_khata_by_mutno", CommandType.StoredProcedure);
            //dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            //dbHandler.SetInParameter(command, "@mutno", DbType.Int32, mut_no);
            //DataSet set = dbHandler.FillDataset(command);
            // dbHandler.ExecuteScalarstring(command);

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             dbCommand.CommandText = SchemaName + ".sp_delete_mut_kharedi_seller_khata_by_mutno";
             dbCommand.CommandType = CommandType.StoredProcedure;
             dbHandler.SetInParameter(dbCommand, "@censuscode", DbType.String, ccode);
             dbHandler.SetInParameter(dbCommand, "@mutno", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(dbCommand);
             dbHandler.ExecuteScalarstring(dbCommand);
        }
        public void fun_delete_mut_kharedi_buyer_khata_by_mutno(string DistrictCode, string SchemaName, string ccode, int mut_no, ref DbCommand dbCommand)
        {
            //objUser.district_code = objUser.district_code + "R";
            //DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //objUser.district_code = objUser.district_code.Replace("R", "");
            //DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_delete_mut_kharedi_buyer_khata_by_mutno", CommandType.StoredProcedure);
            //dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            //dbHandler.SetInParameter(command, "@mutno", DbType.Int32, mut_no);
            //DataSet set = dbHandler.FillDataset(command);
            // dbHandler.ExecuteScalarstring(command);

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             dbCommand.CommandText = SchemaName + ".sp_delete_mut_kharedi_buyer_khata_by_mutno";
             dbCommand.CommandType = CommandType.StoredProcedure;
             dbHandler.SetInParameter(dbCommand, "@censuscode", DbType.String, ccode);
             dbHandler.SetInParameter(dbCommand, "@mutno", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(dbCommand);
             dbHandler.ExecuteScalarstring(dbCommand);
        }
        public void fun_delete_mut_deal_by_mutno(string DistrictCode, string SchemaName, string ccode, int mut_no, ref DbCommand dbCommand)
        {
            //objUser.district_code = objUser.district_code + "R";
            //DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //objUser.district_code = objUser.district_code.Replace("R", "");
            //DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_delete_mut_deal_by_mutno", CommandType.StoredProcedure);
            //dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            //dbHandler.SetInParameter(command, "@mutno", DbType.Int32, mut_no);
            //DataSet set = dbHandler.FillDataset(command);
            //dbHandler.ExecuteScalarstring(command);

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            dbCommand.CommandText = SchemaName + ".sp_delete_mut_deal_by_mutno";
            dbCommand.CommandType = CommandType.StoredProcedure;
            dbHandler.SetInParameter(dbCommand, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(dbCommand, "@mutno", DbType.Int32, mut_no);
            DataSet set = dbHandler.FillDataset(dbCommand);
            dbHandler.ExecuteScalarstring(dbCommand);
        }
        public void fun_insert_delete_from_mutation_tables(string DistrictCode, string SchemaName, string ccode, int mut_no, string loginid)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_insert_delete_from_mutation_tables", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@mutno", DbType.Int32, mut_no);
            dbHandler.SetInParameter(command, "@login_id_n", DbType.String, loginid);
            dbHandler.SetInParameter(command, "@app_name_n", DbType.Int32, "eMutation");  
            DataSet set = dbHandler.FillDataset(command);
             dbHandler.ExecuteScalarstring(command);
        }
       
        public void funcRollBackEntry(string DistrictCode, string SchemaName, string ccode, int mut_no)
         {
            // string loginid = this.(DistrictCode, SchemaName, ccode);
              string login_id= this.fun_get_username_user_type_1(DistrictCode, SchemaName, ccode);

             //DataBaseHandler dbhandler = new DataBaseHandler(objUser);
             //string[] tablename = { "mut_kharedi", "mut_kharedi_seller", "mut_kharedi_buyer", "mutregister", "mut_deal" };
             //for (int i = 0; i <= 4; i++)
             //{
             //    DbCommand dbcommand = dbhandler.SetCommandText(SchemaName + ".sp_delete_em", CommandType.StoredProcedure);
             //    dbhandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, SchemaName + "." + tablename[i]);
             //    dbhandler.SetInParameter(dbcommand, "@para_condition_column", DbType.String, "ccode='" + ccode + "' and mut_no=" + mut_no);
             //    dbhandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
             //    dbhandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
             //    int check = dbhandler.ExecuteNonQuery(dbcommand);
             //    dbcommand.Parameters.Clear();
            // }

             //string deletequery = "Delete from "+SchemaName+"."+ tablename[i] + " where ccode='" + ccode + "' and mut_no=" + mut_no;
             //string deletequery = "Delete from " + SchemaName + "." + tablename[i] + " where ccode=@ccode and mut_no=@mut_no";


             //dbhandler.SetInParameter(dbcommand, "@ccode", DbType.String, ccode);
             //dbhandler.SetInParameter(dbcommand, "@mut_no", DbType.Int32, mut_no);
             //int check = dbhandler.ExecuteNonQuery(dbcommand);
              this.fun_insert_delete_from_mutation_tables(DistrictCode, SchemaName, ccode, mut_no, login_id);
         }


        public void funtblMutvarRgister_newHakkSod(string DistrictCode, string SchemaName, string loginid, string ccode, string mutno, string ss, string mutType, string mutName, string fname, string mname, string lname, DataTable NewVarsTable, DataTable PinTable, string refno, string refno1, DateTime date1, DateTime date2, string mutdate1, string mutdate2, string deal, string deal_old, string deal_new, string deal_original, DataTable DataTblhak, ref Label lblMessage, ref DbCommand dbcommand, bool isReentry)
        {
            try
            {
                /***Updated Mutno*/

                //string login_id = objclscommonedit.funReturnSingleValue(DataBaseName, SchemaName + ".m_officermast", "username", "ccode='" + ccode + "' and user_type='1'", "");
               
                 login_id = this.fun_get_username_user_type_1(DistrictCode, SchemaName, ccode);
                dbcommand.Parameters.Clear();
                DataBaseHandler dbHandle = new DataBaseHandler(objUser);

                int intmut_kharedi = 0, intmut_kharedi_seller = 0, intmut_kharedi_buyer = 0;
                string table_name = "mutregister";
                string col_name = "", col_value = "";

                if (refno == "")
                {
                    refno = "0";
                    refno1 = "0";
                }

                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                int intmut_register = 0;
                if (!isReentry)
                {
                    //string sqlCommand = "select max(mut_no)+1 from " + SchemaName + ".m_village_census where ccode=@para_ccode";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //string result = dbcommand.ExecuteScalar().ToString();
                    //mutno = result;

                    //dbcommand.Parameters.Clear();

                    mutno = this.fun_get_max_mut_no(DistrictCode, SchemaName, ccode);

                  //  col_name = "ccode,mut_no,mut_date,mut_info_date,mut_type,mut_name,talathi_id,ref_no1,ref_no2,ref_date1,ref_date2,amount,mut_status_code";
                   // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + func.ConvertDateToMMddyyyyFormat(mutdate1) + "','" + func.ConvertDateToMMddyyyyFormat(mutdate2) + "'," + Convert.ToInt32(mutType) + ",'" + Convert.ToString(mutName) + "','" + Convert.ToString(loginid);
                 //   col_value += "'," + refno1 + "," + refno + ",'" + func.ConvertDateToMMddyyyyFormat(date1.ToShortDateString()) + "','" + func.ConvertDateToMMddyyyyFormat(date2.ToShortDateString()) + "'," + Convert.ToDecimal(0.0) + ",1";


                    dbcommand.CommandText = SchemaName + ".sp_insert_mutregister";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                    dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                    dbHandler.SetInParameter(dbcommand, "@mut_date_n", DbType.Date, Convert.ToDateTime(mutdate1).Date);
                    dbHandler.SetInParameter(dbcommand, "@mut_type_n", DbType.Int32, Convert.ToInt32(mutType));
                    dbHandler.SetInParameter(dbcommand, "@mut_name_n", DbType.String, Convert.ToString(mutName));
                    dbHandler.SetInParameter(dbcommand, "@mut_info_date_n", DbType.Date, Convert.ToDateTime(mutdate2).Date);
                    dbHandler.SetInParameter(dbcommand, "@notice_issue_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@notice_inti_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@notice_period_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@notice_board_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@notice_code_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@certi_inti_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@talathi_id_n", DbType.String, Convert.ToString(loginid));
                    dbHandler.SetInParameter(dbcommand, "@mut_status_code", DbType.Int32, 1);
                    dbHandler.SetInParameter(dbcommand, "@circle_id_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@circle_remark_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@sdo_id_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@sdo_remark_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@ref_no1", DbType.String, Convert.ToString(refno1));
                    dbHandler.SetInParameter(dbcommand, "@ref_no2", DbType.String, Convert.ToString(refno));
                    dbHandler.SetInParameter(dbcommand, "@ref_date1", DbType.Date, Convert.ToDateTime(date1).Date);
                    dbHandler.SetInParameter(dbcommand, "@ref_date2", DbType.Date, Convert.ToDateTime(date2).Date);
                    dbHandler.SetInParameter(dbcommand, "@amount", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@notice_last_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@gen_type_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@gen_subtype_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@from_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@muktiar_n", DbType.String, "");
                    //dbHandler.SetInParameter(dbcommand, "@mutcheck_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@mutation_result_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@isobjection_n", DbType.Boolean, false);
                    dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                    
                    //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                    //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                    intmut_register = dbcommand.ExecuteNonQuery();




                }
                else
                {
                    //int cnt = objclscommonedit.funReturnSingleValueInt(DataBaseName, SchemaName + ".mutregister", "count(*)", "ccode='" + ccode + "' and mut_no=" + mutno, "");
                    //Changed by Sonali--02-03-2020
                    int cnt = this.fun_get_mutregister_count(DistrictCode, SchemaName, ccode,Convert.ToInt32(mutno));
                    if (cnt == 0)
                    {
                        //col_name = "ccode,mut_no,mut_date,mut_info_date,mut_type,mut_name,talathi_id,ref_no1,ref_no2,ref_date1,ref_date2,amount,mut_status_code";
                        //col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + func.ConvertDateToMMddyyyyFormat(mutdate1) + "','" + func.ConvertDateToMMddyyyyFormat(mutdate2) + "'," + Convert.ToInt32(mutType) + ",'" + Convert.ToString(mutName) + "','" + Convert.ToString(loginid);
                       // col_value += "'," + refno1 + "," + refno + ",'" + func.ConvertDateToMMddyyyyFormat(date1.ToShortDateString()) + "','" + func.ConvertDateToMMddyyyyFormat(date2.ToShortDateString()) + "'," + Convert.ToDecimal(0.0) + ",1";


                        //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        //dbcommand.CommandType = CommandType.StoredProcedure;
                        //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        //intmut_register = dbcommand.ExecuteNonQuery();
                        //dbcommand.Parameters.Clear();


                        //Changed by Sonali--02-03-2020

                        dbcommand.CommandText = SchemaName + ".sp_insert_mutregister";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@mut_date_n", DbType.Date, Convert.ToDateTime(mutdate1).Date);
                        dbHandler.SetInParameter(dbcommand, "@mut_type_n", DbType.Int32, Convert.ToInt32(mutType));
                        dbHandler.SetInParameter(dbcommand, "@mut_name_n", DbType.String, Convert.ToString(mutName));
                        dbHandler.SetInParameter(dbcommand, "@mut_info_date_n", DbType.Date, Convert.ToDateTime(mutdate2).Date);
                        dbHandler.SetInParameter(dbcommand, "@notice_issue_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@notice_inti_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@notice_period_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@notice_board_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@notice_code_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@certi_inti_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@talathi_id_n", DbType.String, Convert.ToString(loginid));
                        dbHandler.SetInParameter(dbcommand, "@mut_status_code", DbType.Int32, 1);
                        dbHandler.SetInParameter(dbcommand, "@circle_id_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@circle_remark_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@sdo_id_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@sdo_remark_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "Talathi");
                        dbHandler.SetInParameter(dbcommand, "@ref_no1", DbType.String, Convert.ToString(refno1));
                        dbHandler.SetInParameter(dbcommand, "@ref_no2", DbType.String, Convert.ToString(refno));
                        dbHandler.SetInParameter(dbcommand, "@ref_date1", DbType.Date, Convert.ToDateTime(date1).Date);
                        dbHandler.SetInParameter(dbcommand, "@ref_date2", DbType.Date, Convert.ToDateTime(date2).Date);
                        dbHandler.SetInParameter(dbcommand, "@amount", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@notice_last_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@gen_type_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@gen_subtype_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@from_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@muktiar_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@mutcheck_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@mutation_result_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@isobjection_n", DbType.Boolean, false);
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        intmut_register = dbcommand.ExecuteNonQuery();
                    }

                    intmut_register = 1;

                    //string sqlCommand = "delete from " + SchemaName + ".mut_kharedi where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();
                    this.fun_delete_mut_kharedi_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno),ref dbcommand);

                    //sqlCommand = "delete from " + SchemaName + ".mut_kharedi_seller where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();

                    this.fun_delete_mut_kharedi_seller_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno),ref dbcommand);
                    //sqlCommand = "delete from " + SchemaName + ".mut_kharedi_buyer where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();
                    this.fun_delete_mut_kharedi_buyer_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno),ref dbcommand);


                    //sqlCommand = "delete from " + SchemaName + ".mut_kharedi_seller_khata where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();

                    this.fun_delete_mut_kharedi_seller_khata_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno),ref dbcommand);

                    //sqlCommand = "delete from " + SchemaName + ".mut_kharedi_buyer_khata where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();
                    this.fun_delete_mut_kharedi_buyer_khata_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno),ref dbcommand);


                    //sqlCommand = "delete from " + SchemaName + ".mut_deal where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();
                    this.fun_delete_mut_deal_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno),ref dbcommand);

                }

                int i = 0;

                foreach (DataRow dr in PinTable.Rows)
                {
                    dbcommand.Parameters.Clear();
                    if (i == 0)
                    {
                        //col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3,remark";
                      //  col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                      //  col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 64 + ",'Itar-M'";
                        string table_name1 = "mut_kharedi";

                        //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        //dbcommand.CommandType = CommandType.StoredProcedure;
                        //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        //intmut_kharedi = dbcommand.ExecuteNonQuery();
                        //i++;

                        //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_kharedi", CommandType.StoredProcedure);
                        //dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));

                        dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@ref_no1_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date1_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@ref_no2_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date2_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@amount_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, Convert.ToString(dr[0]));
                        dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, Convert.ToString(dr[1]));
                        dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, Convert.ToString(dr[2]));
                        dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, Convert.ToString(dr[3]));
                        dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, Convert.ToString(dr[4]));
                        dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, Convert.ToString(dr[5]));
                        dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, Convert.ToString(dr[6]));
                        dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, Convert.ToString(dr[7]));
                        dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, Convert.ToString(dr[8]));
                        dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@or_code1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code2_n", DbType.Int32,0);
                        dbHandler.SetInParameter(dbcommand, "@or_code3_n", DbType.Int32, 64);
                        dbHandler.SetInParameter(dbcommand, "@or_code4_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@remark_n", DbType.String, "Itar-M");
                        dbHandler.SetInParameter(dbcommand, "@other_rights_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");

                        intmut_kharedi = dbcommand.ExecuteNonQuery();
                        i++;

                    }
                    else
                    {
                       // col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3";
                       // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                       // col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 64;
                        string table_name1 = "mut_kharedi";

                        //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        //dbcommand.CommandType = CommandType.StoredProcedure;
                        //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        //intmut_kharedi = dbcommand.ExecuteNonQuery();
                        //i++;

                        //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_kharedi", CommandType.StoredProcedure);
                        dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@ref_no1_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date1_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@ref_no2_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date2_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@amount_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, Convert.ToString(dr[0]));
                        dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, Convert.ToString(dr[1]));
                        dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, Convert.ToString(dr[2]));
                        dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, Convert.ToString(dr[3]));
                        dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, Convert.ToString(dr[4]));
                        dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, Convert.ToString(dr[5]));
                        dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, Convert.ToString(dr[6]));
                        dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, Convert.ToString(dr[7]));
                        dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, Convert.ToString(dr[8]));
                        dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@or_code1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code3_n", DbType.Int32, 64);
                        dbHandler.SetInParameter(dbcommand, "@or_code4_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@remark_n", DbType.String, "Itar-M");
                        dbHandler.SetInParameter(dbcommand, "@other_rights_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");

                        intmut_kharedi = dbcommand.ExecuteNonQuery();
                        i++;
                    }
                }


                foreach (DataRow dr in PinTable.Rows)
                {
                    dbcommand.Parameters.Clear();
                  //  col_name = "ccode,mut_no,fname,mname,lname,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,seller_khata_no,seller_usrno,seller_name";
                  //  col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr["name"]) + "','','','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]);
                  //  col_value += "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(dr["khata_no"]) + "',64,'YES'";
                    string table_name2 = "mut_kharedi_seller";

                    //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                    //dbcommand.CommandType = CommandType.StoredProcedure;
                    //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                    //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                    //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                    //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                    //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                    //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                    //intmut_kharedi_seller = dbcommand.ExecuteNonQuery();


                    //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_kharedi_seller", CommandType.StoredProcedure);

                    dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi_seller";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@censuscode", DbType.String, Convert.ToString(ccode));
                    dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                    dbHandler.SetInParameter(dbcommand, "@seller_name_n", DbType.String, "YES");
                    dbHandler.SetInParameter(dbcommand, "@seller_khata_no_n", DbType.String, Convert.ToString(dr["khata_no"]));
                    dbHandler.SetInParameter(dbcommand, "@seller_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_usrno_n", DbType.Decimal, 64);
                    dbHandler.SetInParameter(dbcommand, "@fname_n", DbType.String, Convert.ToString(dr["name"]));
                    dbHandler.SetInParameter(dbcommand, "@mname_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@lname_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@topan_name_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin", DbType.String, Convert.ToString(dr["pin"]));
                    dbHandler.SetInParameter(dbcommand, "@pin1", DbType.String, Convert.ToString(dr["pin1"]));
                    dbHandler.SetInParameter(dbcommand, "@pin2", DbType.String, Convert.ToString(dr["pin2"]));
                    dbHandler.SetInParameter(dbcommand, "@pin3", DbType.String, Convert.ToString(dr["pin3"]));
                    dbHandler.SetInParameter(dbcommand, "@pin4", DbType.String, Convert.ToString(dr["pin4"]));
                    dbHandler.SetInParameter(dbcommand, "@pin5", DbType.String, Convert.ToString(dr["pin5"]));
                    dbHandler.SetInParameter(dbcommand, "@pin6", DbType.String, Convert.ToString(dr["pin6"]));
                    dbHandler.SetInParameter(dbcommand, "@pin7", DbType.String, Convert.ToString(dr["pin7"]));
                    dbHandler.SetInParameter(dbcommand, "@pin8", DbType.String, Convert.ToString(dr["pin8"]));
                    dbHandler.SetInParameter(dbcommand, "@seller_area_culti_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_area_pot_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_area_pot2_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@judi_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_anne_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_pai_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@remark_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@usrno_n", DbType.Decimal,0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_area_tot_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@anne_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@pai_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@tenure_code_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@tenure_sub_code_n", DbType.Int32,0);
                    dbHandler.SetInParameter(dbcommand, "@tenure_sub_code1_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@vahivatdar_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@jirayat_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@bagayat_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@tari_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@varkas_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@itar_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@na_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@na_assessment_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                    intmut_kharedi_seller = dbcommand.ExecuteNonQuery();
                }

                foreach (DataRow drpin in PinTable.Rows)
                {
                    foreach (DataRow dr in NewVarsTable.Rows)
                    {
                        dbcommand.Parameters.Clear();
                        string buyerage = "";
                        if (dr[6].ToString() == "")
                            buyerage = "0";
                        else
                            buyerage = dr[6].ToString();
                        //col_name = "ccode,mut_no,fname,buyer_name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no";
                        //col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr["buyer_name"]) + "','" + Convert.ToString(dr["seller_name"]) + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "','" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "','" + dr["pin4"].ToString();
                        //col_value += "','" + dr["pin5"].ToString() + "','" + dr["pin6"].ToString() + "','" + dr["pin7"].ToString() + "','" + dr["pin8"].ToString() + "','" + dr["khata_no"].ToString() + "'";
                        //string table_name3 = "mut_kharedi_buyer";

                        //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        //dbcommand.CommandType = CommandType.StoredProcedure;
                        //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name3);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        //intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();


                        //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_kharedi_buyer", CommandType.StoredProcedure);
                        dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi_buyer";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censuscode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@buyer_fname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_mname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_lname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_topan_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_culti_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_pot_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_pot2_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@judi_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_khata_no_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_userno_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_khata_type_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_age_n", DbType.Int32, buyerage);
                        dbHandler.SetInParameter(dbcommand, "@buyer_relation_n", DbType.String,"");
                        dbHandler.SetInParameter(dbcommand, "@buyer_apk_n", DbType.String,"");
                        dbHandler.SetInParameter(dbcommand, "@buyer_true_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@byuer_doc_type1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@byuer_doc_type2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@address_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@fname_n", DbType.String, Convert.ToString(dr["buyer_name"]));
                        dbHandler.SetInParameter(dbcommand, "@mname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@lname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@topan_name_n", DbType.String,"");
                        dbHandler.SetInParameter(dbcommand, "@usrno_n", DbType.Int32,0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_doc_type1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_doc_type2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@khata_no_n", DbType.String, dr["khata_no"].ToString());
                        dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String,  Convert.ToString(dr["pin"]));
                        dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, Convert.ToString(dr["pin1"]));
                        dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, Convert.ToString(dr["pin2"]));
                        dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, Convert.ToString(dr["pin3"]));
                        dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, Convert.ToString(dr["pin4"]));
                        dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, Convert.ToString(dr["pin5"]));
                        dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, Convert.ToString(dr["pin6"]));
                        dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, Convert.ToString(dr["pin7"]));
                        dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, Convert.ToString(dr["pin8"]));
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_tot_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_anne_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_pai_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_name_n", DbType.String, Convert.ToString(dr["seller_name"]));
                        dbHandler.SetInParameter(dbcommand, "@tenure_code_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@tenure_sub_code_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@tenure_sub_code1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@vahivatdar_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@jirayat_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@bagayat_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@tari_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@varkas_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@itar_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@na_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@na_assessment_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                        intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
                    }
                }

                if (deal.Trim() != "")
                {


                    dbcommand.Parameters.Clear();
                 //   string str3 = "ccode,mut_no,deal_text,deal_text_old,deal_text_new,deal_text_original";

                   // string str4 = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + deal + "','" + deal_old + "','" + deal_new + "','" + deal_original + "'";

                  //  string str5 = "mut_deal";
                    //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                    //dbcommand.CommandType = CommandType.StoredProcedure;
                    //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                    //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, str5);
                    //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, str3);
                    //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, str4);
                    //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                    //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                    //dbcommand.ExecuteNonQuery();



                    //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_deal", CommandType.StoredProcedure);

                    dbcommand.CommandText = SchemaName + ".sp_insert_mut_deal";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@censuscode", DbType.String, Convert.ToString(ccode));
                    dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                    dbHandler.SetInParameter(dbcommand, "@deal_text_n", DbType.String, deal);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_old_n", DbType.String, deal_old);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_new_n", DbType.String, deal_new);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_original_n", DbType.String, deal_original);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_original_old_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@deal_text_original_new_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");

                    dbcommand.ExecuteNonQuery();
                }





                /************************* Pending mutation (Red ink mark)*****************************/
                //foreach (DataRow drpin in PinTable.Rows)
                //{
                //    foreach (DataRow dr in NewVarsTable.Rows)
                //    {
                //        dbcommand.Parameters.Clear();
                //        col_name = "ccode,mutationno,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,pending_mut_flag";
                //        col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno);
                //        col_value += ",'" + Convert.ToString(drpin["pin"]) + "','" + Convert.ToString(drpin["pin1"]) + "','" + Convert.ToString(drpin["pin2"]) + "','" + Convert.ToString(drpin["pin3"]) + "','" + Convert.ToString(drpin["pin4"]) + "','" + Convert.ToString(drpin["pin5"]) + "','" + Convert.ToString(drpin["pin6"]) + "','" + Convert.ToString(drpin["pin7"]) + "','" + Convert.ToString(drpin["pin8"]) + "','T'";
                //        string table_name3 = "tblrordetails";

                //        dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                //        dbcommand.CommandType = CommandType.StoredProcedure;
                //        dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                //        dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name3);
                //        dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                //        dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                //        dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                //        dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                //        dbcommand.ExecuteNonQuery();
                //    }
                //}               


                if (intmut_register == 0 || intmut_kharedi == 0 || intmut_kharedi_seller == 0 || (intmut_kharedi_buyer == 0 && mutType == "5"))
                {
                    lblMessage.Text = "माहिती साठवली नाही";//"Record Not Store";
                    return;
                }
                else
                    // lblMessage.Text = "Record Saved successfully with current Mutation Number as . " + result;
                    lblMessage.Text = "माहिती साठवली फ़्रेरफ़ार क्रमांक ." + mutno;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "समस्या :माहिती साठवली नाही"; //"Error : " + ex.Message;
               // new clsCommonFunctionBoja(objUser).funcRollBackEntry(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno));
                this.fun_insert_delete_from_mutation_tables(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno), login_id);
                throw ex;
            }
        }
        public void funtblMutvarRgister_newVaras(string DistrictCode, string SchemaName, string loginid, string ccode, string mutno, string ss, string mutType, string mutName, string fname, string mname, string lname, DataTable NewVarsTable, DataTable PinTable, string refno, string refno1, DateTime date1, DateTime date2, string mutdate1, string mutdate2, string deal, string deal_old, string deal_new, string deal_original, DataTable DataTblhak, ref Label lblMessage, ref DbCommand dbcommand)
        {
            try
            {
                /***Updated Mutno*/

                //string login_id = objclscommonedit.funReturnSingleValue(DataBaseName, SchemaName + ".m_officermast", "username", "ccode='" + ccode + "' and user_type='1'", "");

                login_id = this.fun_get_username_user_type_1(DistrictCode, SchemaName, ccode);
                dbcommand.Parameters.Clear();
                DataBaseHandler dbHandle = new DataBaseHandler(objUser);

                int intmut_kharedi = 0, intmut_kharedi_seller = 0, intmut_kharedi_buyer = 0;
                string table_name = "mutregister";
                string col_name = "", col_value = "";

                if (refno == "")
                {
                    refno = "0";
                    refno1 = "0";
                }

                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                int intmut_register = 0;
                if (!isReentry)
                {
                    //string sqlCommand = "select max(mut_no)+1 from " + SchemaName + ".m_village_census where ccode=@para_ccode";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //string result = dbcommand.ExecuteScalar().ToString();
                    //mutno = result;

                    //dbcommand.Parameters.Clear();

                    mutno = this.fun_get_max_mut_no(DistrictCode, SchemaName, ccode);

                    //  col_name = "ccode,mut_no,mut_date,mut_info_date,mut_type,mut_name,talathi_id,ref_no1,ref_no2,ref_date1,ref_date2,amount,mut_status_code";
                    // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + func.ConvertDateToMMddyyyyFormat(mutdate1) + "','" + func.ConvertDateToMMddyyyyFormat(mutdate2) + "'," + Convert.ToInt32(mutType) + ",'" + Convert.ToString(mutName) + "','" + Convert.ToString(loginid);
                    //   col_value += "'," + refno1 + "," + refno + ",'" + func.ConvertDateToMMddyyyyFormat(date1.ToShortDateString()) + "','" + func.ConvertDateToMMddyyyyFormat(date2.ToShortDateString()) + "'," + Convert.ToDecimal(0.0) + ",1";


                    dbcommand.CommandText = SchemaName + ".sp_insert_mutregister";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                    dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                    dbHandler.SetInParameter(dbcommand, "@mut_date_n", DbType.Date, Convert.ToDateTime(mutdate1).Date);
                    dbHandler.SetInParameter(dbcommand, "@mut_type_n", DbType.Int32, Convert.ToInt32(mutType));
                    dbHandler.SetInParameter(dbcommand, "@mut_name_n", DbType.String, Convert.ToString(mutName));
                    dbHandler.SetInParameter(dbcommand, "@mut_info_date_n", DbType.Date, Convert.ToDateTime(mutdate2).Date);
                    dbHandler.SetInParameter(dbcommand, "@notice_issue_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@notice_inti_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@notice_period_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@notice_board_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@notice_code_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@certi_inti_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@talathi_id_n", DbType.String, Convert.ToString(loginid));
                    dbHandler.SetInParameter(dbcommand, "@mut_status_code", DbType.Int32, 1);
                    dbHandler.SetInParameter(dbcommand, "@circle_id_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@circle_remark_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@sdo_id_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@sdo_remark_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "Talathi");
                    dbHandler.SetInParameter(dbcommand, "@ref_no1", DbType.String, Convert.ToString(refno1));
                    dbHandler.SetInParameter(dbcommand, "@ref_no2", DbType.String, Convert.ToString(refno));
                    dbHandler.SetInParameter(dbcommand, "@ref_date1", DbType.Date, Convert.ToDateTime(date1).Date);
                    dbHandler.SetInParameter(dbcommand, "@ref_date2", DbType.Date, Convert.ToDateTime(date2).Date);
                    dbHandler.SetInParameter(dbcommand, "@amount", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@notice_last_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@gen_type_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@gen_subtype_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@from_date_n", DbType.Date, null);
                    dbHandler.SetInParameter(dbcommand, "@muktiar_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@mutcheck_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@mutation_result_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@isobjection_n", DbType.Boolean, false);
                    dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");

                    //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                    //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                    intmut_register = dbcommand.ExecuteNonQuery();




                }
                else
                {
                    //int cnt = objclscommonedit.funReturnSingleValueInt(DataBaseName, SchemaName + ".mutregister", "count(*)", "ccode='" + ccode + "' and mut_no=" + mutno, "");
                    //Changed by Sonali--02-03-2020
                    int cnt = this.fun_get_mutregister_count(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno));
                    if (cnt == 0)
                    {
                        //col_name = "ccode,mut_no,mut_date,mut_info_date,mut_type,mut_name,talathi_id,ref_no1,ref_no2,ref_date1,ref_date2,amount,mut_status_code";
                        //col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + func.ConvertDateToMMddyyyyFormat(mutdate1) + "','" + func.ConvertDateToMMddyyyyFormat(mutdate2) + "'," + Convert.ToInt32(mutType) + ",'" + Convert.ToString(mutName) + "','" + Convert.ToString(loginid);
                        // col_value += "'," + refno1 + "," + refno + ",'" + func.ConvertDateToMMddyyyyFormat(date1.ToShortDateString()) + "','" + func.ConvertDateToMMddyyyyFormat(date2.ToShortDateString()) + "'," + Convert.ToDecimal(0.0) + ",1";


                        //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        //dbcommand.CommandType = CommandType.StoredProcedure;
                        //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        //intmut_register = dbcommand.ExecuteNonQuery();
                        //dbcommand.Parameters.Clear();


                        //Changed by Sonali--02-03-2020

                        dbcommand.CommandText = SchemaName + ".sp_insert_mutregister";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@mut_date_n", DbType.Date, Convert.ToDateTime(mutdate1).Date);
                        dbHandler.SetInParameter(dbcommand, "@mut_type_n", DbType.Int32, Convert.ToInt32(mutType));
                        dbHandler.SetInParameter(dbcommand, "@mut_name_n", DbType.String, Convert.ToString(mutName));
                        dbHandler.SetInParameter(dbcommand, "@mut_info_date_n", DbType.Date, Convert.ToDateTime(mutdate2).Date);
                        dbHandler.SetInParameter(dbcommand, "@notice_issue_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@notice_inti_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@notice_period_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@notice_board_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@notice_code_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@certi_inti_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@talathi_id_n", DbType.String, Convert.ToString(loginid));
                        dbHandler.SetInParameter(dbcommand, "@mut_status_code", DbType.Int32, 1);
                        dbHandler.SetInParameter(dbcommand, "@circle_id_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@circle_remark_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@sdo_id_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@sdo_remark_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "Talathi");
                        dbHandler.SetInParameter(dbcommand, "@ref_no1", DbType.String, Convert.ToString(refno1));
                        dbHandler.SetInParameter(dbcommand, "@ref_no2", DbType.String, Convert.ToString(refno));
                        dbHandler.SetInParameter(dbcommand, "@ref_date1", DbType.Date, Convert.ToDateTime(date1).Date);
                        dbHandler.SetInParameter(dbcommand, "@ref_date2", DbType.Date, Convert.ToDateTime(date2).Date);
                        dbHandler.SetInParameter(dbcommand, "@amount", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@notice_last_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@gen_type_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@gen_subtype_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@from_date_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@muktiar_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@mutcheck_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@mutation_result_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@isobjection_n", DbType.Boolean, false);
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        intmut_register = dbcommand.ExecuteNonQuery();
                    }

                    intmut_register = 1;

                    //string sqlCommand = "delete from " + SchemaName + ".mut_kharedi where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();
                    this.fun_delete_mut_kharedi_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno), ref dbcommand);

                    //sqlCommand = "delete from " + SchemaName + ".mut_kharedi_seller where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();

                    this.fun_delete_mut_kharedi_seller_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno), ref dbcommand);
                    //sqlCommand = "delete from " + SchemaName + ".mut_kharedi_buyer where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();
                    this.fun_delete_mut_kharedi_buyer_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno), ref dbcommand);


                    //sqlCommand = "delete from " + SchemaName + ".mut_kharedi_seller_khata where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();

                    this.fun_delete_mut_kharedi_seller_khata_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno), ref dbcommand);

                    //sqlCommand = "delete from " + SchemaName + ".mut_kharedi_buyer_khata where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();
                    this.fun_delete_mut_kharedi_buyer_khata_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno), ref dbcommand);


                    //sqlCommand = "delete from " + SchemaName + ".mut_deal where ccode=@para_ccode and mut_no=@para_mut_no";

                    //dbcommand.CommandText = sqlCommand;
                    //dbcommand.CommandType = CommandType.Text;
                    //dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                    //dbHandle.SetInParameter(dbcommand, "@para_mut_no", DbType.Int32, mutno);
                    //dbcommand.ExecuteNonQuery();

                    //dbcommand.Parameters.Clear();
                    this.fun_delete_mut_deal_by_mutno(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno), ref dbcommand);

                }

                int i = 0;

                foreach (DataRow dr in PinTable.Rows)
                {
                    dbcommand.Parameters.Clear();
                    if (i == 0)
                    {
                        //col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3,remark";
                        //  col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                        //  col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 64 + ",'Itar-M'";
                        string table_name1 = "mut_kharedi";

                        //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        //dbcommand.CommandType = CommandType.StoredProcedure;
                        //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        //intmut_kharedi = dbcommand.ExecuteNonQuery();
                        //i++;

                        //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_kharedi", CommandType.StoredProcedure);
                        //dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));

                        dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@ref_no1_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date1_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@ref_no2_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date2_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@amount_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, Convert.ToString(dr[0]));
                        dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, Convert.ToString(dr[1]));
                        dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, Convert.ToString(dr[2]));
                        dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, Convert.ToString(dr[3]));
                        dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, Convert.ToString(dr[4]));
                        dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, Convert.ToString(dr[5]));
                        dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, Convert.ToString(dr[6]));
                        dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, Convert.ToString(dr[7]));
                        dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, Convert.ToString(dr[8]));
                        dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@or_code1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code3_n", DbType.Int32, 64);
                        dbHandler.SetInParameter(dbcommand, "@or_code4_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@remark_n", DbType.String, "Itar-M");
                        dbHandler.SetInParameter(dbcommand, "@other_rights_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");

                        intmut_kharedi = dbcommand.ExecuteNonQuery();
                        i++;

                    }
                    else
                    {
                        // col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3";
                        // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                        // col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 64;
                        string table_name1 = "mut_kharedi";

                        //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        //dbcommand.CommandType = CommandType.StoredProcedure;
                        //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        //intmut_kharedi = dbcommand.ExecuteNonQuery();
                        //i++;

                        //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_kharedi", CommandType.StoredProcedure);
                        dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@ref_no1_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date1_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@ref_no2_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date2_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@amount_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, Convert.ToString(dr[0]));
                        dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, Convert.ToString(dr[1]));
                        dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, Convert.ToString(dr[2]));
                        dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, Convert.ToString(dr[3]));
                        dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, Convert.ToString(dr[4]));
                        dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, Convert.ToString(dr[5]));
                        dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, Convert.ToString(dr[6]));
                        dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, Convert.ToString(dr[7]));
                        dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, Convert.ToString(dr[8]));
                        dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@or_code1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code3_n", DbType.Int32, 64);
                        dbHandler.SetInParameter(dbcommand, "@or_code4_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@remark_n", DbType.String, "Itar-M");
                        dbHandler.SetInParameter(dbcommand, "@other_rights_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");

                        intmut_kharedi = dbcommand.ExecuteNonQuery();
                        i++;
                    }
                }


                foreach (DataRow dr in PinTable.Rows)
                {
                    dbcommand.Parameters.Clear();
                    //  col_name = "ccode,mut_no,fname,mname,lname,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,seller_khata_no,seller_usrno,seller_name";
                    //  col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr["name"]) + "','','','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]);
                    //  col_value += "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(dr["khata_no"]) + "',64,'YES'";
                    string table_name2 = "mut_kharedi_seller";

                    //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                    //dbcommand.CommandType = CommandType.StoredProcedure;
                    //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                    //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                    //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                    //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                    //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                    //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                    //intmut_kharedi_seller = dbcommand.ExecuteNonQuery();


                    //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_kharedi_seller", CommandType.StoredProcedure);

                    dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi_seller";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@censuscode", DbType.String, Convert.ToString(ccode));
                    dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                    dbHandler.SetInParameter(dbcommand, "@seller_name_n", DbType.String, "YES");
                    dbHandler.SetInParameter(dbcommand, "@seller_khata_no_n", DbType.String, Convert.ToString(dr["khata_no"]));
                    dbHandler.SetInParameter(dbcommand, "@seller_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_usrno_n", DbType.Decimal, 64);
                    dbHandler.SetInParameter(dbcommand, "@fname_n", DbType.String, Convert.ToString(dr["name"]));
                    dbHandler.SetInParameter(dbcommand, "@mname_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@lname_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@topan_name_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin", DbType.String, Convert.ToString(dr["pin"]));
                    dbHandler.SetInParameter(dbcommand, "@pin1", DbType.String, Convert.ToString(dr["pin1"]));
                    dbHandler.SetInParameter(dbcommand, "@pin2", DbType.String, Convert.ToString(dr["pin2"]));
                    dbHandler.SetInParameter(dbcommand, "@pin3", DbType.String, Convert.ToString(dr["pin3"]));
                    dbHandler.SetInParameter(dbcommand, "@pin4", DbType.String, Convert.ToString(dr["pin4"]));
                    dbHandler.SetInParameter(dbcommand, "@pin5", DbType.String, Convert.ToString(dr["pin5"]));
                    dbHandler.SetInParameter(dbcommand, "@pin6", DbType.String, Convert.ToString(dr["pin6"]));
                    dbHandler.SetInParameter(dbcommand, "@pin7", DbType.String, Convert.ToString(dr["pin7"]));
                    dbHandler.SetInParameter(dbcommand, "@pin8", DbType.String, Convert.ToString(dr["pin8"]));
                    dbHandler.SetInParameter(dbcommand, "@seller_area_culti_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_area_pot_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_area_pot2_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@judi_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_anne_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_pai_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@remark_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@usrno_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_area_tot_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@anne_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@pai_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@tenure_code_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@tenure_sub_code_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@tenure_sub_code1_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@vahivatdar_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@jirayat_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@bagayat_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@tari_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@varkas_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@itar_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@na_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@na_assessment_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                    intmut_kharedi_seller = dbcommand.ExecuteNonQuery();
                }

                foreach (DataRow drpin in PinTable.Rows)
                {
                    foreach (DataRow dr in NewVarsTable.Rows)
                    {
                        dbcommand.Parameters.Clear();
                        string buyerage = "";
                        if (dr[6].ToString() == "")
                            buyerage = "0";
                        else
                            buyerage = dr[6].ToString();
                        //col_name = "ccode,mut_no,fname,buyer_name,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no";
                        //col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr["buyer_name"]) + "','" + Convert.ToString(dr["seller_name"]) + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "','" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "','" + dr["pin4"].ToString();
                        //col_value += "','" + dr["pin5"].ToString() + "','" + dr["pin6"].ToString() + "','" + dr["pin7"].ToString() + "','" + dr["pin8"].ToString() + "','" + dr["khata_no"].ToString() + "'";
                        //string table_name3 = "mut_kharedi_buyer";

                        //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        //dbcommand.CommandType = CommandType.StoredProcedure;
                        //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name3);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        //intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();


                        //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_kharedi_buyer", CommandType.StoredProcedure);
                        dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi_buyer";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censuscode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@buyer_fname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_mname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_lname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_topan_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_culti_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_pot_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_pot2_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@judi_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_khata_no_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_userno_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_khata_type_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_age_n", DbType.Int32, buyerage);
                        dbHandler.SetInParameter(dbcommand, "@buyer_relation_n", DbType.String, Convert.ToString(dr[7]));
                        dbHandler.SetInParameter(dbcommand, "@buyer_apk_n", DbType.String, Convert.ToString(dr[8]));
                        dbHandler.SetInParameter(dbcommand, "@buyer_true_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@byuer_doc_type1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@byuer_doc_type2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@address_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@fname_n", DbType.String, Convert.ToString(dr[2]));
                        dbHandler.SetInParameter(dbcommand, "@mname_n", DbType.String, Convert.ToString(dr[3]));
                        dbHandler.SetInParameter(dbcommand, "@lname_n", DbType.String, Convert.ToString(dr[4]));
                        dbHandler.SetInParameter(dbcommand, "@topan_name_n", DbType.String, Convert.ToString(dr["topan_name"]));
                        dbHandler.SetInParameter(dbcommand, "@usrno_n", DbType.Int32, Convert.ToString(dr[0]));
                        dbHandler.SetInParameter(dbcommand, "@buyer_doc_type1_n", DbType.Int32, 64);
                        dbHandler.SetInParameter(dbcommand, "@buyer_doc_type2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@khata_no_n", DbType.String,"");
                        dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, Convert.ToString(drpin[0]));
                        dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, Convert.ToString(drpin[1]));
                        dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, Convert.ToString(drpin[2]));
                        dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, Convert.ToString(drpin[3]));
                        dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, Convert.ToString(drpin[4]));
                        dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, Convert.ToString(drpin[5]));
                        dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, Convert.ToString(drpin[6]));
                        dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, Convert.ToString(drpin[7]));
                        dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, Convert.ToString(drpin[8]));
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_tot_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_anne_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_pai_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@tenure_code_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@tenure_sub_code_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@tenure_sub_code1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@vahivatdar_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@jirayat_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@bagayat_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@tari_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@varkas_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@itar_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@na_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@na_assessment_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                        intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
                    }
                }

                if (deal.Trim() != "")
                {


                    dbcommand.Parameters.Clear();
                    //   string str3 = "ccode,mut_no,deal_text,deal_text_old,deal_text_new,deal_text_original";

                    // string str4 = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + deal + "','" + deal_old + "','" + deal_new + "','" + deal_original + "'";

                    //  string str5 = "mut_deal";
                    //dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                    //dbcommand.CommandType = CommandType.StoredProcedure;
                    //dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                    //dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, str5);
                    //dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, str3);
                    //dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, str4);
                    //dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                    //dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                    //dbcommand.ExecuteNonQuery();



                    //dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_mut_deal", CommandType.StoredProcedure);

                    dbcommand.CommandText = SchemaName + ".sp_insert_mut_deal";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@censuscode", DbType.String, Convert.ToString(ccode));
                    dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                    dbHandler.SetInParameter(dbcommand, "@deal_text_n", DbType.String, deal);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_old_n", DbType.String, deal_old);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_new_n", DbType.String, deal_new);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_original_n", DbType.String, deal_original);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_original_old_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@deal_text_original_new_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");

                    dbcommand.ExecuteNonQuery();
                }





                /************************* Pending mutation (Red ink mark)*****************************/
                //foreach (DataRow drpin in PinTable.Rows)
                //{
                //    foreach (DataRow dr in NewVarsTable.Rows)
                //    {
                //        dbcommand.Parameters.Clear();
                //        col_name = "ccode,mutationno,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,pending_mut_flag";
                //        col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno);
                //        col_value += ",'" + Convert.ToString(drpin["pin"]) + "','" + Convert.ToString(drpin["pin1"]) + "','" + Convert.ToString(drpin["pin2"]) + "','" + Convert.ToString(drpin["pin3"]) + "','" + Convert.ToString(drpin["pin4"]) + "','" + Convert.ToString(drpin["pin5"]) + "','" + Convert.ToString(drpin["pin6"]) + "','" + Convert.ToString(drpin["pin7"]) + "','" + Convert.ToString(drpin["pin8"]) + "','T'";
                //        string table_name3 = "tblrordetails";

                //        dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                //        dbcommand.CommandType = CommandType.StoredProcedure;
                //        dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                //        dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name3);
                //        dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                //        dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                //        dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                //        dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                //        dbcommand.ExecuteNonQuery();
                //    }
                //}               


                if (intmut_register == 0 || intmut_kharedi == 0 || intmut_kharedi_seller == 0 || (intmut_kharedi_buyer == 0 && mutType == "5"))
                {
                    lblMessage.Text = "माहिती साठवली नाही";//"Record Not Store";
                    return;
                }
                else
                    // lblMessage.Text = "Record Saved successfully with current Mutation Number as . " + result;
                    lblMessage.Text = "माहिती साठवली फ़्रेरफ़ार क्रमांक ." + mutno;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "समस्या :माहिती साठवली नाही"; //"Error : " + ex.Message;
                // new clsCommonFunctionBoja(objUser).funcRollBackEntry(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno));
                this.fun_insert_delete_from_mutation_tables(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno), login_id);
                throw ex;
            }
        }

        public void funtblMutvarRgister_new(string DistrictCode, string SchemaName, string loginid, string ccode, string mutno, string ss, string mutType, string mutName, string fname, string mname, string lname, DataTable NewVarsTable, DataTable PinTable, string refno, string refno1, DateTime date1, DateTime date2, string mutdate1, string mutdate2, string deal, string deal_old, string deal_new, string deal_original, DataTable DataTblhak, ref Label lblMessage, ref DbCommand dbcommand)
        {
            try
            {
                /***Updated Mutno*/

                login_id = this.fun_get_username_user_type_1(DistrictCode, SchemaName, ccode);
                dbcommand.Parameters.Clear();
              

                if (mutType == "15" || mutType == "28" || mutType == "33")
                {
                    refno = "0";
                }

                mutno = this.fun_get_max_mut_no(DistrictCode, SchemaName, ccode);

                int intmut_kharedi = 0, intmut_kharedi_seller = 0, intmut_kharedi_buyer = 0;
               // string table_name = "mutregister";
               // string col_name = "", col_value = "";
               // col_name = "ccode,mut_no,mut_date,mut_info_date,mut_type,mut_name,talathi_id,ref_no1,ref_no2,ref_date1,ref_date2,amount,mut_status_code";
               // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + func.ConvertDateToMMddyyyyFormat(mutdate1) + "','" + func.ConvertDateToMMddyyyyFormat(mutdate2) + "'," + Convert.ToInt32(mutType) + ",'" + Convert.ToString(mutName) + "','" + Convert.ToString(loginid);
               // col_value += "'," + refno + ",'revised_flow','" + func.ConvertDateToMMddyyyyFormat(date1.ToShortDateString()) + "','" + func.ConvertDateToMMddyyyyFormat(date2.ToShortDateString()) + "'," + Convert.ToDecimal(0.0) + ",1";
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);

                dbcommand.CommandText = SchemaName + ".sp_insert_mutregister";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                dbHandler.SetInParameter(dbcommand, "@mut_date_n", DbType.Date, Convert.ToDateTime(mutdate1).Date);
                dbHandler.SetInParameter(dbcommand, "@mut_type_n", DbType.Int32, Convert.ToInt32(mutType));
                dbHandler.SetInParameter(dbcommand, "@mut_name_n", DbType.String, Convert.ToString(mutName));
                dbHandler.SetInParameter(dbcommand, "@mut_info_date_n", DbType.Date, Convert.ToDateTime(mutdate2).Date);
                dbHandler.SetInParameter(dbcommand, "@notice_issue_date_n", DbType.Date, null);
                dbHandler.SetInParameter(dbcommand, "@notice_inti_date_n", DbType.Date, null);
                dbHandler.SetInParameter(dbcommand, "@notice_period_n", DbType.Int32, 0);
                dbHandler.SetInParameter(dbcommand, "@notice_board_date_n", DbType.Date, null);
                dbHandler.SetInParameter(dbcommand, "@notice_code_n", DbType.Int32, 0);
                dbHandler.SetInParameter(dbcommand, "@certi_inti_date_n", DbType.Date, null);
                dbHandler.SetInParameter(dbcommand, "@talathi_id_n", DbType.String, Convert.ToString(loginid));
                dbHandler.SetInParameter(dbcommand, "@mut_status_code", DbType.Int32, 1);
                dbHandler.SetInParameter(dbcommand, "@circle_id_n", DbType.String, "");
                dbHandler.SetInParameter(dbcommand, "@circle_remark_n", DbType.String, "");
                dbHandler.SetInParameter(dbcommand, "@sdo_id_n", DbType.String, "");
                dbHandler.SetInParameter(dbcommand, "@sdo_remark_n", DbType.String, "");
                dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "Talathi");
                dbHandler.SetInParameter(dbcommand, "@ref_no1", DbType.String, Convert.ToString(refno));
                dbHandler.SetInParameter(dbcommand, "@ref_no2", DbType.String, "revised_flow");
                dbHandler.SetInParameter(dbcommand, "@ref_date1", DbType.Date, Convert.ToDateTime(date1).Date);
                dbHandler.SetInParameter(dbcommand, "@ref_date2", DbType.Date, Convert.ToDateTime(date2).Date);
                dbHandler.SetInParameter(dbcommand, "@amount", DbType.Decimal, 0.0);
                dbHandler.SetInParameter(dbcommand, "@notice_last_date_n", DbType.Date, null);
                dbHandler.SetInParameter(dbcommand, "@gen_type_n", DbType.Int32, 0);
                dbHandler.SetInParameter(dbcommand, "@gen_subtype_n", DbType.Int32, 0);
                dbHandler.SetInParameter(dbcommand, "@from_date_n", DbType.Date, null);
                dbHandler.SetInParameter(dbcommand, "@muktiar_n", DbType.String, "");
                //dbHandler.SetInParameter(dbcommand, "@mutcheck_n", DbType.String, "");
                dbHandler.SetInParameter(dbcommand, "@mutation_result_n", DbType.String, "");
                dbHandler.SetInParameter(dbcommand, "@isobjection_n", DbType.Boolean, false);
                dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                int intmut_register = dbcommand.ExecuteNonQuery();
                int i = 0;

                foreach (DataRow dr in PinTable.Rows)
                {
                    dbcommand.Parameters.Clear();
                    if (i == 0)
                    {
                        //col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3,remark";
                       // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                       // col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 64 + ",'Itar-M'";
                       // string table_name1 = "mut_kharedi";

                        dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@ref_no1_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date1_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@ref_no2_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date2_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@amount_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, Convert.ToString(dr[0]));
                        dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, Convert.ToString(dr[1]));
                        dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, Convert.ToString(dr[2]));
                        dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, Convert.ToString(dr[3]));
                        dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, Convert.ToString(dr[4]));
                        dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, Convert.ToString(dr[5]));
                        dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, Convert.ToString(dr[6]));
                        dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, Convert.ToString(dr[7]));
                        dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, Convert.ToString(dr[8]));
                        dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@or_code1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code3_n", DbType.Int32, 64);
                        dbHandler.SetInParameter(dbcommand, "@or_code4_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@remark_n", DbType.String, "Itar-M");
                        dbHandler.SetInParameter(dbcommand, "@other_rights_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                        intmut_kharedi = dbcommand.ExecuteNonQuery();
                        i++;

                    }
                    else
                    {
                      //  col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3";
                       // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                       // col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 64;
                      //  string table_name1 = "mut_kharedi";

                        dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@censusccode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@ref_no1_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date1_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@ref_no2_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@ref_date2_n", DbType.Date, null);
                        dbHandler.SetInParameter(dbcommand, "@amount_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, Convert.ToString(dr[0]));
                        dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, Convert.ToString(dr[1]));
                        dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, Convert.ToString(dr[2]));
                        dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, Convert.ToString(dr[3]));
                        dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, Convert.ToString(dr[4]));
                        dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, Convert.ToString(dr[5]));
                        dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, Convert.ToString(dr[6]));
                        dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, Convert.ToString(dr[7]));
                        dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, Convert.ToString(dr[8]));
                        dbHandler.SetInParameter(dbcommand, "@table_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@or_code1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@or_code3_n", DbType.Int32, 64);
                        dbHandler.SetInParameter(dbcommand, "@or_code4_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@remark_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@other_rights_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                        intmut_kharedi = dbcommand.ExecuteNonQuery();
                        i++;
                    }
                }


                foreach (DataRow dr in PinTable.Rows)
                {
                    dbcommand.Parameters.Clear();
                   // col_name = "ccode,mut_no,fname,mname,lname,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,seller_khata_no,seller_usrno,seller_name";
                   // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr["name"]) + "','','','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]);
                   // col_value += "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(dr["khata_no"]) + "',64,'YES'";
                   // string table_name2 = "mut_kharedi_seller";

                    dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi_seller";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@censuscode", DbType.String, Convert.ToString(ccode));
                    dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                    dbHandler.SetInParameter(dbcommand, "@seller_name_n", DbType.String, "YES");
                    dbHandler.SetInParameter(dbcommand, "@seller_khata_no_n", DbType.String, Convert.ToString(dr["khata_no"]));
                    dbHandler.SetInParameter(dbcommand, "@seller_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_usrno_n", DbType.Decimal, 64);
                    dbHandler.SetInParameter(dbcommand, "@fname_n", DbType.String, Convert.ToString(dr["name"]));
                    dbHandler.SetInParameter(dbcommand, "@mname_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@lname_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@topan_name_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin", DbType.String, Convert.ToString(dr["pin"]));
                    dbHandler.SetInParameter(dbcommand, "@pin1", DbType.String, Convert.ToString(dr["pin1"]));
                    dbHandler.SetInParameter(dbcommand, "@pin2", DbType.String, Convert.ToString(dr["pin2"]));
                    dbHandler.SetInParameter(dbcommand, "@pin3", DbType.String, Convert.ToString(dr["pin3"]));
                    dbHandler.SetInParameter(dbcommand, "@pin4", DbType.String, Convert.ToString(dr["pin4"]));
                    dbHandler.SetInParameter(dbcommand, "@pin5", DbType.String, Convert.ToString(dr["pin5"]));
                    dbHandler.SetInParameter(dbcommand, "@pin6", DbType.String, Convert.ToString(dr["pin6"]));
                    dbHandler.SetInParameter(dbcommand, "@pin7", DbType.String, Convert.ToString(dr["pin7"]));
                    dbHandler.SetInParameter(dbcommand, "@pin8", DbType.String, Convert.ToString(dr["pin8"]));
                    dbHandler.SetInParameter(dbcommand, "@seller_area_culti_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_area_pot_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_area_pot2_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@judi_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_anne_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_pai_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@remark_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@usrno_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@seller_area_tot_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@anne_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@pai_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@tenure_code_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@tenure_sub_code_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@tenure_sub_code1_n", DbType.Int32, 0);
                    dbHandler.SetInParameter(dbcommand, "@vahivatdar_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@jirayat_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@bagayat_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@tari_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@varkas_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@itar_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@na_area_h_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@na_assessment_n", DbType.Decimal, 0.0);
                    dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                    intmut_kharedi_seller = dbcommand.ExecuteNonQuery();
                }

                foreach (DataRow drpin in PinTable.Rows)
                {
                    foreach (DataRow dr in NewVarsTable.Rows)
                    {
                        dbcommand.Parameters.Clear();
                        string buyerage = "";
                        if (dr[6].ToString() == "")
                            buyerage = "0";
                        else
                            buyerage = dr[6].ToString();
                       // col_name = "ccode,mut_no,fname,mname,lname,topan_name,buyer_age,buyer_relation,buyer_apk,usrno,buyer_doc_type1,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8";
                        //col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[2]) + "','" + Convert.ToString(dr[3]) + "','" + dr[4].ToString() + "','" + dr["topan_name"].ToString() + "'," + buyerage + ",'" + dr[7].ToString() + "','" + dr[8].ToString();
                        //col_value += "'," + Convert.ToString(dr[0]) + "," + 64 + ",'" + Convert.ToString(drpin[0]) + "','" + Convert.ToString(drpin[1]) + "','" + Convert.ToString(drpin[2]) + "','" + Convert.ToString(drpin[3]) + "','" + Convert.ToString(drpin[4]) + "','" + Convert.ToString(drpin[5]) + "','" + Convert.ToString(drpin[6]) + "','" + Convert.ToString(drpin[7]) + "','" + Convert.ToString(drpin[8]) + "'";
                       // string table_name3 = "mut_kharedi_buyer";

                        dbcommand.CommandText = SchemaName + ".sp_insert_mut_kharedi_buyer";
                        dbHandler.SetInParameter(dbcommand, "@censuscode", DbType.String, Convert.ToString(ccode));
                        dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                        dbHandler.SetInParameter(dbcommand, "@buyer_fname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_mname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_lname_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_topan_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_culti_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_pot_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_pot2_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@judi_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_khata_no_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@buyer_userno_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_khata_type_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_age_n", DbType.Int32, buyerage);
                        dbHandler.SetInParameter(dbcommand, "@buyer_relation_n", DbType.String, Convert.ToString(dr[7]));
                        dbHandler.SetInParameter(dbcommand, "@buyer_apk_n", DbType.String, Convert.ToString(dr[8]));
                        dbHandler.SetInParameter(dbcommand, "@buyer_true_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@byuer_doc_type1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@byuer_doc_type2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@address_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@fname_n", DbType.String, Convert.ToString(dr[2]));
                        dbHandler.SetInParameter(dbcommand, "@mname_n", DbType.String, Convert.ToString(dr[3]));
                        dbHandler.SetInParameter(dbcommand, "@lname_n", DbType.String, Convert.ToString(dr[4]));
                        dbHandler.SetInParameter(dbcommand, "@topan_name_n", DbType.String, Convert.ToString(dr["topan_name"]));
                        dbHandler.SetInParameter(dbcommand, "@usrno_n", DbType.Int32, Convert.ToString(dr[0]));
                        dbHandler.SetInParameter(dbcommand, "@buyer_doc_type1_n", DbType.Int32, 64);
                        dbHandler.SetInParameter(dbcommand, "@buyer_doc_type2_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@khata_no_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, Convert.ToString(drpin[0]));
                        dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, Convert.ToString(drpin[1]));
                        dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, Convert.ToString(drpin[2]));
                        dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, Convert.ToString(drpin[3]));
                        dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, Convert.ToString(drpin[4]));
                        dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, Convert.ToString(drpin[5]));
                        dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, Convert.ToString(drpin[6]));
                        dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, Convert.ToString(drpin[7]));
                        dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, Convert.ToString(drpin[8]));
                        dbHandler.SetInParameter(dbcommand, "@buyer_area_tot_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_anne_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_pai_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@buyer_name_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@tenure_code_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@tenure_sub_code_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@tenure_sub_code1_n", DbType.Int32, 0);
                        dbHandler.SetInParameter(dbcommand, "@vahivatdar_n", DbType.String, "");
                        dbHandler.SetInParameter(dbcommand, "@jirayat_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@bagayat_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@tari_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@varkas_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@itar_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@na_area_h_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@na_assessment_n", DbType.Decimal, 0.0);
                        dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                        intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
                    }
                }



                if (deal.Trim() != "")
                {


                    dbcommand.Parameters.Clear();
                    string str3 = "ccode,mut_no,deal_text,deal_text_old,deal_text_new,deal_text_original";

                    string str4 = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + deal + "','" + deal_old + "','" + deal_new + "','" + deal_original + "'";

                    string str5 = "mut_deal";
                    dbcommand.CommandText = SchemaName + ".sp_insert_mut_deal";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@censuscode", DbType.String, Convert.ToString(ccode));
                    dbHandler.SetInParameter(dbcommand, "@pin_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin1_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin2_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin3_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin4_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin5_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin6_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin7_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@pin8_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@mut_no_n", DbType.Int32, Convert.ToInt32(mutno));
                    dbHandler.SetInParameter(dbcommand, "@deal_text_n", DbType.String, deal);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_old_n", DbType.String, deal_old);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_new_n", DbType.String, deal_new);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_original_n", DbType.String, deal_original);
                    dbHandler.SetInParameter(dbcommand, "@deal_text_original_old_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@deal_text_original_new_n", DbType.String, "");
                    dbHandler.SetInParameter(dbcommand, "@login_id_n", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@app_name_n", DbType.String, "eMutation");
                    dbcommand.ExecuteNonQuery();


                }





                /************************* Pending mutation (Red ink mark)*****************************/
                //foreach (DataRow drpin in PinTable.Rows)
                //{
                //    foreach (DataRow dr in NewVarsTable.Rows)
                //    {
                //        dbcommand.Parameters.Clear();
                //        col_name = "ccode,mutationno,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,pending_mut_flag";
                //        col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno);
                //        col_value += ",'" + Convert.ToString(drpin["pin"]) + "','" + Convert.ToString(drpin["pin1"]) + "','" + Convert.ToString(drpin["pin2"]) + "','" + Convert.ToString(drpin["pin3"]) + "','" + Convert.ToString(drpin["pin4"]) + "','" + Convert.ToString(drpin["pin5"]) + "','" + Convert.ToString(drpin["pin6"]) + "','" + Convert.ToString(drpin["pin7"]) + "','" + Convert.ToString(drpin["pin8"]) + "','T'";
                //        string table_name3 = "tblrordetails";

                //        dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                //        dbcommand.CommandType = CommandType.StoredProcedure;
                //        dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                //        dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name3);
                //        dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                //        dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                //        dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                //        dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                //        dbcommand.ExecuteNonQuery();
                //    }
                //}               


                if (intmut_register == 0 || intmut_kharedi == 0 || intmut_kharedi_seller == 0 || (intmut_kharedi_buyer == 0 && mutType == "5"))
                {
                    lblMessage.Text = "माहिती साठवली नाही";//"Record Not Store";
                    return;
                }
                else
                    // lblMessage.Text = "Record Saved successfully with current Mutation Number as . " + result;
                    lblMessage.Text = "माहिती साठवली फ़्रेरफ़ार क्रमांक ." + mutno;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "समस्या :माहिती साठवली नाही"; //"Error : " + ex.Message;
                //new clsCommonFunctionBoja(objUser).funcRollBackEntry(DataBaseName, SchemaName, ccode, Convert.ToInt32(mutno));
                this.fun_insert_delete_from_mutation_tables(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno), login_id);
                throw ex;
            }
        }
        public void fun_delete_tbl_allowbigsurvey_ah1(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8,string username)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_delete_tbl_allowbigsurvey_ah1", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@newpin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@newpin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@newpin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@newpin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@newpin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@newpin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@newpin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@newpin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@newpin8", DbType.String, pin8);
            dbHandler.SetInParameter(command, "@talathi_sevarthid_n", DbType.String, username);
            dbHandler.SetInParameter(command, "@appname_n", DbType.String, "eMutation");
            DataSet set = dbHandler.FillDataset(command);
            dbHandler.ExecuteScalarstring(command);
        }
        public void funDeleteAhwal3(string DistrictCode, string schemaName, DataTable dt_pins, string ccode)
        {
            foreach (DataRow dr in dt_pins.Rows)
            {
                //funDeleteRecordSevarthID(DBName, schemaName + ".tbl_allowbigsurvey_ah1", "ccode='" + ccode + "'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' ", objUser.userName, ref db_cmd);

                this.fun_delete_tbl_allowbigsurvey_ah1(DistrictCode, schemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]), objUser.userName);

                //funDeleteRecordSevarthID(DBName, schemaName + ".tbl_allowahwal3bigsurvey", "ccode='" + ccode + "'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' ", objUser.userName, ref db_cmd);
                // funDeleteRecordSevarthID(DBName, schemaName + ".tbl_allowahwal3", "ccode='" + ccode + "'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' ", objUser.userName, ref db_cmd);

                // objclscommonfunedit.funInserSingleValue(DBName, schemaName + ".tbl_allowahwal1status", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey,talathi_sevarthid, talathi_remark, save_date, tahsildar_sevarthid,approval_flag, approve_date,hsildar_remark", "Select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey,talathi_sevarthid,talathi_remark,save_date,tahsildar_sevarthid,approval_flag,approve_date,tahsildar_remark from " + schemaName + ".tbl_allowahwal1 where ccode = '" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' ", ref db_cmd);

                // objclscommonfunedit.funExecuteQuery(DBName, "insert into " + schemaName + ".tbl_allowahwal1status (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey,talathi_sevarthid, talathi_remark, save_date, tahsildar_sevarthid,approval_flag, approve_date,tahsildar_remark)   (Select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, survey,talathi_sevarthid,talathi_remark,save_date,tahsildar_sevarthid,approval_flag,approve_date,tahsildar_remark from " + schemaName + ".tbl_allowahwal1 where ccode = '" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "'  )", ref db_cmd);
                // funDeleteRecordSevarthID(DBName, schemaName + ".tbl_allowahwal1", "ccode='" + ccode + "'  and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' ", objUser.userName, ref db_cmd);

            }
        }

        public void funSetDropDownListLinkageDB(string DistrictCode, ref DropDownList ddl)
        {
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_get_sroname", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@district_code", DbType.String, DistrictCode);
            
            DataSet set = handler.FillDataset(command);
            ddl.DataSource = set.Tables[0].DefaultView;
            ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "--निवडा--");
            ddl.SelectedIndex = 0;
        }

        //public void updateMutationNO(string DistrictCode, string SchemaName, string ccode, int mut_no)
        //{
        //    //string cmdText = string.Concat(new object[] { "update ", SchemaName, ".m_village_census set mut_no=@mut_no where ccode=@ccode" });
        //    DataBaseHandler handler = new DataBaseHandler(objUser);
        //    //string login_id = objclscommonfunedit.funReturnSingleValue(DataBaseName, SchemaName + ".m_officermast", "username", "ccode='" + ccode + "' and user_type='1'", "");
        //    string login_id = this.fun_get_username_user_type_1(DistrictCode, SchemaName, ccode);

        //    DbCommand command = handler.SetCommandText(SchemaName + ".sp_update_em", CommandType.StoredProcedure);
        //    handler.SetInParameter(command, "@para_table_name", DbType.String, SchemaName + ".m_village_census");
        //    handler.SetInParameter(command, "@para_set_column", DbType.String, "mut_no=" + mut_no + "");
        //    handler.SetInParameter(command, "@para_condition_column", DbType.String, "ccode='" + ccode + "'");
        //    handler.SetInParameter(command, "@para_login_id", DbType.String, login_id);
        //    handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
        //    this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
        //    handler.ExecuteNonQuery(command);



        //}

        public void fun_delete_from_tmp_tables(string DistrictCode, string SchemaName, string ccode, string transactionid)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_delete_from_tmp_tables", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@transactionid_new", DbType.String, transactionid);
            dbHandler.SetInParameter(command, "@district_code_new", DbType.String, DistrictCode);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
           
            DataSet set = dbHandler.FillDataset(command);
            dbHandler.ExecuteScalarstring(command);
        }
        public int funDeleteRecord(string DistrictCode, string SchemaName, string ccode, int transactionid)
        {
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_delete_from_tmp_tables", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@transactionid_new", DbType.Int32, transactionid);
            handler.SetInParameter(command, "@district_code_new", DbType.String, DistrictCode);
            handler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            return handler.ExecuteNonQuery(command);
        }

        public void setMutationFlag(string DistrictCode, string SchemaName, string ccode, string user_type)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_update_m_village_census_check", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@user_type_n", DbType.String, user_type);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);

            DataSet set = dbHandler.FillDataset(command);
            dbHandler.ExecuteScalarstring(command);
        }



        public DataSet FillGridView_Varas(string DistrictCode, string SchemaName, string ccode, string khatedar_name, ref GridView gdv)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_khata_no_by_name", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@name", DbType.String, khatedar_name);
            DataSet set = dbHandler.FillDataset(command);
            gdv.DataSource = set.Tables[0].DefaultView;
            gdv.DataBind();
            return set;
        }

        public DataSet FillGridView_mayat(string DistrictCode, string SchemaName, string ccode, string khatedar_name, ref GridView gdv)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_khata_no_by_name_varas", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@name", DbType.String, khatedar_name);
            DataSet set = dbHandler.FillDataset(command);
            gdv.DataSource = set.Tables[0].DefaultView;
            gdv.DataBind();
            return set;
        }

        public DataTable Get_surveyno_khata_no_name_varas(string DistrictCode, string SchemaName, string ccode, DataTable dt)
        {
            DataTable dt_new = new DataTable();
            foreach (DataRow dr in dt.Rows)
            {
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_surveyno_khata_no_name_varas", CommandType.StoredProcedure);
                dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
                dbHandler.SetInParameter(command, "@khatano", DbType.String, Convert.ToString(dr["khata_no"]));
                dbHandler.SetInParameter(command, "@name", DbType.String, Convert.ToString(dr["name"]));
                DataSet set = dbHandler.FillDataset(command); 

                if (dt_new == null || dt_new.Rows.Count == 0)
                {
                    dt_new = set.Tables[0];
                }
                else
                {
                    dt_new.Merge(set.Tables[0]);
                }
            }
            return dt_new;

        }

        public void fun_delete_from_verify_mutation_tables(string DistrictCode, string SchemaName, string ccode, int mut_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_delete_from_verify_mutation_tables", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@mutno", DbType.Int32, mut_no);

            DataSet set = dbHandler.FillDataset(command);
            dbHandler.ExecuteScalarstring(command);
            command.Parameters.Clear();
        }
    }
}
