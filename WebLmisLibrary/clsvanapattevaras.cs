using System;
using System.Collections.Generic;
using System.Text;
using System.Data.Common;
using System.Data;
using System.Web.UI.WebControls;
using Npgsql;
using NpgsqlTypes;

namespace NIC.WebLMISLibrary
{
    public class clsvanapattevaras
    {
        clsCommonFunction obj;


        String Vanpatte_appl_id = "";
        clscommonfunedit objclscommonfunedit;
        clsHistory objHistory;
        objCertify history = new objCertify();
        DataSet DS_MK = new DataSet();
        DataSet dsMutKharedi = new DataSet();
        DataSet dsMutKharediBuyer = new DataSet();
        DataSet dsMutOtherRights = new DataSet();
        DataSet ds1 = new DataSet();
        DataSet ds8a = new DataSet();
        DataSet flag = new DataSet();
        DataSet ds_h = new DataSet();

        // DataSet DS_MK = new DataSet();
        DataSet DS_MKB = new DataSet();
        DataSet DS_MKS = new DataSet();
        DataSet DS_HD = new DataSet();
        DataSet DS_F7K = new DataSet();

        string loginid = string.Empty;


        clsCommonFunc func;
        clscommonfunedit objclscommonedit;
        clsInputEntry objclsInputEntry;

        clsUser objUser = new clsUser();

        public clsvanapattevaras(clsUser _objUser)
        {
            objUser = _objUser;
            func = new clsCommonFunc(objUser);
            objclscommonedit = new clscommonfunedit(objUser);
            objclscommonfunedit = new clscommonfunedit(objUser);
            objclsInputEntry = new clsInputEntry(objUser);
            objHistory = new clsHistory(objUser);

            obj = new clsCommonFunction(objUser);
        }
        public void FillDropDownList(string databasname, string schemaname, ref DropDownList ddl, string columnname, string tablename, string condition, string orderb)
        {
            ddl.Items.Clear();
            //string command = "select " + columnname + " from " + schemaname + "." + tablename + " where  " + condition + "";
            //objUser.district_code = objUser.district_code + "R";
            //DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //objUser.district_code = objUser.district_code.Replace("R", "");
            //DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
            //DataSet dsMaster = dbHandler.FillDataset(dbCmd);


            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");

            DbCommand command = handler.SetCommandText(schemaname + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, schemaname + "." + tablename);
            handler.SetInParameter(command, "@para_column_name", DbType.String, columnname);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, condition);
            handler.SetInParameter(command, "@para_order", DbType.String, orderb);
            DataSet dsMaster = handler.FillDataset(command);

            ddl.DataSource = dsMaster.Tables[0].DefaultView;
            ddl.DataTextField = dsMaster.Tables[0].Columns[1].ColumnName;
            ddl.DataValueField = dsMaster.Tables[0].Columns[0].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "--निवडा--");

        }

      
        public DataTable funReturnSurveyNumbers(string databasname, string schemaname, string ccode, DataTable dt)
        {
            DataTable dt_new = new DataTable();
            foreach (DataRow dr in dt.Rows)
            {
                //,,,
                //    string command = "select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,trim(waras_fname)||' '||trim(waras_mname)||' '||trim(waras_lname)||' '||trim(Waras_topanname) as name, orights_area from " + schemaname + ".oright_forestlease_holder where  ccode=@ccode and pin=@pin and replace(replace(waras_fname||waras_mname||waras_lname||Waras_topanname,' ',''),' ','')=Replace(Replace(@waras_fname,' ',''),'   ','')   and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + schemaname + ".form7 where ccode='" + ccode + "')";

                string command = "select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,trim(waras_fname)||' '||trim(waras_mname)||' '||trim(waras_lname)||' '||trim(Waras_topanname) as name,khata_no, orights_area from " + schemaname + ".oright_forestlease_holder where  ccode=@ccode and pin=@pin and khata_no=@khata_no  and replace(replace(waras_fname||waras_mname||waras_lname||Waras_topanname,' ',''),' ','')=Replace(Replace(@waras_fname,' ',''),'   ','')   and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + schemaname + ".form7 where ccode='" + ccode + "')";

                objUser.district_code = objUser.district_code + "R";
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                objUser.district_code = objUser.district_code.Replace("R", "");
                DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
                dbHandler.SetInParameter(dbCmd, "@ccode", DbType.String, ccode);
                dbHandler.SetInParameter(dbCmd, "@pin", DbType.String, Convert.ToString(dr["pin"]));
                dbHandler.SetInParameter(dbCmd, "@pin1", DbType.String, Convert.ToString(dr["pin1"]));
                dbHandler.SetInParameter(dbCmd, "@pin2", DbType.String, Convert.ToString(dr["pin2"]));
                dbHandler.SetInParameter(dbCmd, "@pin3", DbType.String, Convert.ToString(dr["pin3"]));
                dbHandler.SetInParameter(dbCmd, "@pin4", DbType.String, Convert.ToString(dr["pin4"]));
                dbHandler.SetInParameter(dbCmd, "@pin5", DbType.String, Convert.ToString(dr["pin5"]));
                dbHandler.SetInParameter(dbCmd, "@pin6", DbType.String, Convert.ToString(dr["pin6"]));
                dbHandler.SetInParameter(dbCmd, "@pin7", DbType.String, Convert.ToString(dr["pin7"]));
                dbHandler.SetInParameter(dbCmd, "@pin8", DbType.String, Convert.ToString(dr["pin8"]));
                dbHandler.SetInParameter(dbCmd, "@khata_no", DbType.String, Convert.ToString(dr["khata_no"]));
                dbHandler.SetInParameter(dbCmd, "@waras_fname", DbType.String, Convert.ToString(dr["name"]));
                DataSet dsMaster = dbHandler.FillDataset(dbCmd);

                if (dt_new == null || dt_new.Rows.Count == 0)
                {
                    dt_new = dsMaster.Tables[0];
                }
                else
                {
                    dt_new.Merge(dsMaster.Tables[0]);
                }
            }
            return dt_new;

        }
      
        public DataSet FillGridView(string databasname, string schemaname, ref GridView grv, string colunname, string tablename, string condition, string orderb)
        {
            //string command = "select " + colunname + " from " + schemaname + "." + tablename + " where " + condition + "";
            //objUser.district_code = objUser.district_code + "R";
            //DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //objUser.district_code = objUser.district_code.Replace("R", "");
            //DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
            //DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            //grv.DataSource = dsMaster.Tables[0].DefaultView;
            //grv.DataBind();
            //return dsMaster;
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler handler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");

            DbCommand command = handler.SetCommandText(schemaname + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, schemaname + "." + tablename);
            handler.SetInParameter(command, "@para_column_name", DbType.String, colunname);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, condition);
            handler.SetInParameter(command, "@para_order", DbType.String, orderb);
            // return handler.FillDataset(command);
            DataSet dsMaster = handler.FillDataset(command);
            grv.DataSource = dsMaster.Tables[0].DefaultView;
            grv.DataBind();
            return dsMaster;


        }

        //This method for SQL Injection
        //public DataSet FillGridView(string databasname, string schemaname, ref GridView grv, string colunname, string tablename, string khata_no, string fname, string mname, string lname)
        //{
        //    string command = "select " + colunname + " from " + schemaname + "." + tablename + " where khata_no=@khata_no and fname=@fname and mname=@mname and lname=@lname";
        //    objUser.district_code = objUser.district_code + "R";
        //    DataBaseHandler dbHandler = new DataBaseHandler(objUser);
        //    objUser.district_code = objUser.district_code.Replace("R", "");
        //    DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
        //    dbHandler.SetInParameter(dbCmd, "@khata_no", DbType.String, khata_no);
        //    dbHandler.SetInParameter(dbCmd, "@fname", DbType.String, fname);
        //    dbHandler.SetInParameter(dbCmd, "@mname", DbType.String, mname);
        //    dbHandler.SetInParameter(dbCmd, "@lname", DbType.String, lname);
        //    DataSet dsMaster = dbHandler.FillDataset(dbCmd);
        //    grv.DataSource = dsMaster.Tables[0].DefaultView;
        //    grv.DataBind();
        //    return dsMaster;

        //}

        public void funtblMutvarRgister_verify(string DataBaseName, string SchemaName, string loginid, string ccode, string mutno, string ss, string mutType, string mutName, string fname, string mname, string lname, DataTable NewVarsTable, DataTable PinTable, string refno, DateTime date1, DateTime date2, string mutdate1, string mutdate2, string deal, DataTable DataTblhak, ref Label lblMessage)
        {
            try
            {
                /***Updated Mutno*/
                string login_id = objclscommonedit.funReturnSingleValue(DataBaseName, SchemaName + ".m_officermast", "username", "ccode='" + ccode + "' and user_type='1'", "");

                DataBaseHandler dbHandle = new DataBaseHandler(objUser);
                string sqlCommand = "";


                if (mutType == "15" || mutType == "28" || mutType == "33")
                {
                    refno = "0";
                }
                int intmut_kharedi = 0, intmut_kharedi_seller = 0, intmut_kharedi_buyer = 0;
                string table_name = "verify_mutregister";
                string col_name = "", col_value = "";
                col_name = "ccode,mut_no,mut_date,mut_info_date,mut_type,mut_name,talathi_id,ref_date1,ref_date2,amount,mut_status_code";
                col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToDateTime(mutdate1).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(mutdate2).ToString("yyyy-MM-dd") + "'," + Convert.ToInt32(mutType) + ",'" + Convert.ToString(mutName) + "','" + Convert.ToString(loginid) + "'";
                col_value += ",'" + Convert.ToDateTime(date1).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(date2).ToString("yyyy-MM-dd") + "'," + Convert.ToDecimal(0.0) + ",1";

                // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + mutdate1.ToString("yyyy-MM-dd") func.ConvertDateToMMddyyyyFormat(mutdate1) + "','" + func.ConvertDateToMMddyyyyFormat(mutdate2) + "'," + Convert.ToInt32(mutType) + ",'" + Convert.ToString(mutName) + "','" + Convert.ToString(loginid);
                //col_value += "'," + refno + "," + Convert.ToString("''") + ",'" + func.ConvertDateToMMddyyyyFormat(date1.ToShortDateString()) + "','" + func.ConvertDateToMMddyyyyFormat(date2.ToShortDateString()) + "'," + Convert.ToDecimal(0.0) + ",1";
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                DbCommand dbcommand = dbHandler.SetCommandText(SchemaName + ".sptblmutregister_all", CommandType.StoredProcedure);

                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);

                int intmut_register = dbHandler.ExecuteNonQuery(dbcommand);
                int i = 0;

                foreach (DataRow dr in PinTable.Rows)
                {
                    if (i == 0)
                    {
                        col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code4,remark,ref_no1";
                        col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                        col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 1 + ",'Itar-VP'" + ",'" + refno + "'";
                        string table_name1 = "verify_mut_kharedi";

                        dbcommand = dbHandler.SetCommandText(SchemaName + ".sptblmutregister_all", CommandType.StoredProcedure);
                        dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                        dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);

                        intmut_kharedi = dbHandler.ExecuteNonQuery(dbcommand);
                        i++;

                    }
                    else
                    {
                        col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code4,ref_no1";
                        col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                        col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 1 + ",'" + refno + "'";
                        string table_name1 = "verify_mut_kharedi";

                        dbcommand = dbHandler.SetCommandText(SchemaName + ".sptblmutregister_all", CommandType.StoredProcedure);
                        dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                        dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);

                        intmut_kharedi = dbHandler.ExecuteNonQuery(dbcommand);
                        i++;
                    }
                }


                foreach (DataRow dr in PinTable.Rows)
                {
                    string[] sellernm = Convert.ToString(dr["name"]).ToString().Split(' ');
                    string sellfname = "", sellmname = "", selllname = "";
                    if (sellernm.Length > 0)
                    {
                        int s = 0;
                        foreach (string strnm in sellernm)
                        {
                            if (s == 0)
                                sellfname = strnm;
                            else if (s == 1)
                                sellmname = strnm;
                            else if (s == 2)
                                selllname = strnm;
                            s++;
                        }
                    }
                    else
                    {
                        fname = Convert.ToString(dr["name"]).ToString();
                    }
                    col_name = "ccode,mut_no,seller_khata_no,fname,mname,lname,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,seller_usrno,seller_name,vahivatdar";
                    col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'V" + Convert.ToString(dr["khata_no"]) + "','" + sellfname + "','" + sellmname + "','" + selllname + "','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]);
                    col_value += "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "',64,'YES'" + ",'" + refno + "'";
                    string table_name2 = "verify_mut_kharedi_seller";

                    dbcommand = dbHandler.SetCommandText(SchemaName + ".sptblmutregister_all", CommandType.StoredProcedure);
                    dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                    dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                    dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                    dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);

                    intmut_kharedi_seller = dbHandler.ExecuteNonQuery(dbcommand);
                }

                foreach (DataRow drpin in PinTable.Rows)
                {
                    foreach (DataRow dr in NewVarsTable.Rows)
                    {
                        string buyerage = "";
                        if (dr[6].ToString() == "")
                            buyerage = "0";
                        else
                            buyerage = dr["buyer_age"].ToString();
                        String orights_area = "";
                        if (dr["orights_area"] == "")
                        {
                            orights_area = "0";
                        }
                        else
                        {
                            orights_area = (string)dr["orights_area"];
                        }
                        col_name = "ccode,mut_no, buyer_khata_no,fname,mname,lname,topan_name,buyer_age,buyer_relation,buyer_apk,usrno,buyer_doc_type1,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,itar_area_h";
                        col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'V" + Convert.ToString(dr["khata_no"]) + "','" + Convert.ToString(dr["fname"]) + "','" + Convert.ToString(dr["mname"]) + "','" + dr["lname"].ToString() + "','" + dr["topan_name"].ToString() + "'," + buyerage + ",'" + dr["buyer_relation"].ToString() + "','" + dr["buyer_apk"].ToString();
                        col_value += "'," + Convert.ToString(dr["usrno"]) + "," + 64 + ",'" + Convert.ToString(drpin["pin"]) + "','" + Convert.ToString(drpin["pin1"]) + "','" + Convert.ToString(drpin["pin2"]) + "','" + Convert.ToString(drpin["pin3"]) + "','" + Convert.ToString(drpin["pin4"]) + "','" + Convert.ToString(drpin["pin5"]) + "','" + Convert.ToString(drpin["pin6"]) + "','" + Convert.ToString(drpin["pin7"]) + "','" + Convert.ToString(drpin["pin8"]) + "','" + orights_area + "'";
                        string table_name3 = "verify_mut_kharedi_buyer";

                        dbcommand = dbHandler.SetCommandText(SchemaName + ".sptblmutregister_all", CommandType.StoredProcedure);
                        dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name3);
                        dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);

                        intmut_kharedi_buyer = dbHandler.ExecuteNonQuery(dbcommand);
                    }


                }



                if (deal != " ")
                {
                    foreach (DataRow row in PinTable.Rows)
                    {


                        string str3 = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,deal_text";

                        string str4 = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(row["pin"]) + "','" + Convert.ToString(row["pin1"]) + "','" + Convert.ToString(row["pin2"]) + "','" + Convert.ToString(row["pin3"]) + "','" + Convert.ToString(row["pin4"]) + "','" + Convert.ToString(row["pin5"]) + "',";
                        str4 += "'" + Convert.ToString(row["pin6"]) + "','" + Convert.ToString(row["pin7"]) + "','" + Convert.ToString(row["pin8"]) + "','" + deal + "'";

                        string str5 = "verify_mut_deal";
                        DbCommand command2 = dbHandler.SetCommandText(SchemaName + ".sptblmutregister_all", CommandType.StoredProcedure);
                        dbHandler.SetInParameter(command2, "@para_schema_name", DbType.String, SchemaName);
                        dbHandler.SetInParameter(command2, "@para_table_name", DbType.String, str5);
                        dbHandler.SetInParameter(command2, "@para_column_name", DbType.String, str3);
                        dbHandler.SetInParameter(command2, "@para_column_value", DbType.String, str4);

                        dbHandler.ExecuteNonQuery(command2);

                    }
                }



                if (intmut_register == 0 || intmut_kharedi == 0 || intmut_kharedi_seller == 0 || (intmut_kharedi_buyer == 0 && mutType == "72"))
                {
                    lblMessage.Text = "माहिती साठवली नाही";//"Record Not Store";
                    return;
                }

            }
            catch (Exception ex)
            {
                lblMessage.Text = "समस्या :माहिती साठवली नाही"; //"Error : " + ex.Message;
                new clsCommonFunctionBoja(objUser).funcRollBackEntry(DataBaseName, SchemaName, ccode, Convert.ToInt32(mutno));
                throw ex;
            }
        }

        public void funtblMutvarRgister_new(string DataBaseName, string SchemaName, string loginid, string ccode, string mutno, string ss, string mutType, string mutName, string fname, string mname, string lname, DataTable NewVarsTable, DataTable PinTable, string refno, DateTime date1, DateTime date2, string mutdate1, string mutdate2, string deal, string deal_old, string deal_new, string deal_original, DataTable DataTblhak, ref Label lblMessage, ref DbCommand dbcommand)
        {
            try
            {
                /***Updated Mutno*/

                string login_id = objclscommonedit.funReturnSingleValue(DataBaseName, SchemaName + ".m_officermast", "username", "ccode='" + ccode + "' and user_type='1'", "");
                dbcommand.Parameters.Clear();
                DataBaseHandler dbHandle = new DataBaseHandler(objUser);
                string sqlCommand = "select max(mut_no)+1 from " + SchemaName + ".m_village_census where ccode=@para_ccode";

                dbcommand.CommandText = sqlCommand;
                dbcommand.CommandType = CommandType.Text;
                dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
                string result = dbcommand.ExecuteScalar().ToString();

                mutno = result;
                dbcommand.Parameters.Clear();


                int intmut_kharedi = 0, intmut_kharedi_seller = 0, intmut_kharedi_buyer = 0;
                string table_name = "mutregister";
                string col_name = "", col_value = "";
                col_name = "ccode,mut_no,mut_date,mut_info_date,mut_type,mut_name,talathi_id,ref_date1,ref_date2,amount,mut_status_code";
                col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToDateTime(mutdate1).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(mutdate2).ToString("yyyy-MM-dd") + "'," + Convert.ToInt32(mutType) + ",'" + Convert.ToString(mutName) + "','" + Convert.ToString(loginid);
                col_value += "','" + Convert.ToDateTime(date1.ToShortDateString()).ToString("yyyy-MM-dd") + "','" + Convert.ToDateTime(date2.ToShortDateString()).ToString("yyyy-MM-dd") + "'," + Convert.ToDecimal(0.0) + ",1";
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);

                dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                int intmut_register = dbcommand.ExecuteNonQuery();
                int i = 0;

                foreach (DataRow dr in PinTable.Rows)
                {
                    dbcommand.Parameters.Clear();
                    if (i == 0)
                    {
                        col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code4,remark";
                        col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                        col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 1 + ",'Itar-VP'";
                        string table_name1 = "mut_kharedi";

                        dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                        dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        intmut_kharedi = dbcommand.ExecuteNonQuery();
                        i++;

                    }
                    else
                    {
                        col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code4";
                        col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                        col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 1;
                        string table_name1 = "mut_kharedi";

                        dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                        dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        intmut_kharedi = dbcommand.ExecuteNonQuery();
                        i++;
                    }
                }


                foreach (DataRow dr in PinTable.Rows)
                {
                    dbcommand.Parameters.Clear();
                    col_name = "ccode,mut_no,fname,mname,lname,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,seller_usrno,seller_name";
                    col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr["name"]) + "','','','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]);
                    col_value += "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "',64,'YES'";
                    string table_name2 = "mut_kharedi_seller";

                    dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                    dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                    dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                    dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                    dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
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
                        col_name = "ccode,mut_no,fname,mname,lname,topan_name,buyer_age,buyer_relation,buyer_apk,usrno,buyer_doc_type1,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,itar_area_h";
                        col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[2]) + "','" + Convert.ToString(dr[3]) + "','" + dr[4].ToString() + "','" + dr["topan_name"].ToString() + "'," + buyerage + ",'" + dr[7].ToString() + "','" + dr[8].ToString();
                        col_value += "'," + Convert.ToString(dr[0]) + "," + 64 + ",'" + Convert.ToString(drpin[0]) + "','" + Convert.ToString(drpin[1]) + "','" + Convert.ToString(drpin[2]) + "','" + Convert.ToString(drpin[3]) + "','" + Convert.ToString(drpin[4]) + "','" + Convert.ToString(drpin[5]) + "','" + Convert.ToString(drpin[6]) + "','" + Convert.ToString(drpin[7]) + "','" + Convert.ToString(drpin[8]) + "','" + dr["orights_area"] + "'";
                        string table_name3 = "mut_kharedi_buyer";

                        dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                        dbcommand.CommandType = CommandType.StoredProcedure;
                        dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                        dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name3);
                        dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                        dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                        dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                        dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                        intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
                    }
                }



                if (deal.Trim() != "")
                {


                    dbcommand.Parameters.Clear();
                    string str3 = "ccode,mut_no,deal_text,deal_text_old,deal_text_new,deal_text_original";

                    string str4 = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + deal + "','" + deal_old + "','" + deal_new + "','" + deal_original + "'";

                    string str5 = "mut_deal";
                    dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                    dbcommand.CommandType = CommandType.StoredProcedure;
                    dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                    dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, str5);
                    dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, str3);
                    dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, str4);
                    dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, login_id);
                    dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                    dbcommand.ExecuteNonQuery();


                }




                if (intmut_register == 0 || intmut_kharedi == 0 || intmut_kharedi_seller == 0 || (intmut_kharedi_buyer == 0 && mutType == "5"))
                {
                    lblMessage.Text = "माहिती साठवली नाही";//"Record Not Store";
                    return;
                }
                else
                    // lblMessage.Text = "Record Saved successfully with current Mutation Number as . " + result;
                    lblMessage.Text = "माहिती साठवली फ़्रेरफ़ार क्रमांक ." + result;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "समस्या :माहिती साठवली नाही"; //"Error : " + ex.Message;
                new clsCommonFunctionBoja(objUser).funcRollBackEntry(DataBaseName, SchemaName, ccode, Convert.ToInt32(mutno));
                throw ex;
            }

        }

        string APPSR = "";

        public string talathi_certifyWaras_vanpattedharak(objCertify waras, DbCommand dbCmd4)
        {
            

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            string getapplid = "";
            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,ref_no1", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");

            if (ds_h.Tables[0].Rows.Count > 0)
            {

                for (int w = 0; w <= ds_h.Tables[0].Rows.Count - 1; w++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[w]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[w]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[w]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[w]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[w]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[w]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[w]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[w]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;

                    Vanpatte_appl_id = ds_h.Tables[0].Rows[w]["ref_no1"].ToString();
                    DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");


                    if (DS_MK.Tables[0].Rows.Count > 0)
                    {
                        for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                        {
                            if (waras.Mut_type == "15")
                            {
                                DS_MKB = null;
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (fname||mname||lname||topan_name) in   ( select Replace(fname,' ','') from " + history.Schema + ".verify_mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", ref dbCmd4);

                            }
                            else
                            {
                                DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", "usrno");
                            }
                            DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_seller", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and seller_name='YES'", "");

                            //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'

                            //new code added by rahul to vanpattedharak

                            String Vanpatt_appLn_id = "";



                           // foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                            //{

                            //    int mut_no = 0, selleruserno = 0;
                            //    mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", "Mutation_no", " application_id='" + Vanpatte_appl_id + "' and b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                            //    selleruserno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder b left join " + history.Schema + ".tbl_vanpattedharak_applications a on b.ccode=a.ccode", "usrno", "b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and  replace(b.waras_fname||b.waras_mname||b.waras_lname||b.waras_topanname,' ','') Ilike  '%'||replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') ||'%' and   pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                            //    //  objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and mut_no='" + mut_no + "' and   (( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] +" " + drow[8]+ "' ,' ','')||'%'))  and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                            //    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and mut_no='" + mut_no + "' and   (( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[8] + "' ,' ','')||'%'))  and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                            //    //   objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".oright_forestlease_holder", "marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", " application_id='" + Vanpatte_appl_id + "' and khata_no='V" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and ccode = '" + history.Ccode + "' and waras_fname Ilike '%'||replace('" + drow[6] + "' ,' ','')||'%' and waras_mname Ilike '%'||replace('" + drow[7] + "' ,' ','')||'%' and waras_lname Ilike '%'||replace('" + drow[8] + "' ,' ','')||'%' and waras_topanname Ilike '%'||replace('" + drow[9] + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                            //    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".oright_forestlease_holder", "marked='Y' ,oldmutation_no=mutation_no, mutation_no='" + history.Val + "' ", " application_id='" + Vanpatte_appl_id + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and ccode = '" + history.Ccode + "' and waras_fname Ilike '%'||replace('" + drow[6] + "' ,' ','')||'%' and waras_mname Ilike '%'||replace('" + drow[7] + "' ,' ','')||'%' and waras_lname Ilike '%'||replace('" + drow[8] + "' ,' ','')||'%' and waras_topanname Ilike '%'||replace('" + drow[9] + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);

                            //    DataSet other_vanpattedharak = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".oright_forestlease_holder b ", "distinct waras_fname,waras_mname,waras_lname,waras_topanname,b.mut_type,b.mutation_no,b.khata_no,b.group_no,b.usrno", " b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "'   and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "'  and b.sdoflag='A' and b.application_id='" + Vanpatte_appl_id + "'  Group by  waras_fname,waras_mname,waras_lname,waras_topanname,b.mut_type,mutation_no,khata_no,group_no,usrno", "");
                            //    DataSet form7_orights = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_orights b", " pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,marked,other_rights_code,tenant_name,mut_no", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "'  ", "");


                            //    foreach (DataRow vanpatt in other_vanpattedharak.Tables[0].Rows)//   this loop is to insert another vanpattedharak diclared in oright_forestlease_holder as vanpattedharak
                            //    {
                            //        DataRow[] test = form7_orights.Tables[0].Select("  (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + "%')  and marked='Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ");
                            //        if (test.Length <= 0)
                            //        {
                            //            string group_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  COALESCE(MAX(group_no),0 ) ", "      khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "'  and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                            //            string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]) + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_mname"]) + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_lname"]) + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_topanname"]) + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                            //            int newusrno = 0;
                            //            int maxusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", " COALESCE(MAX(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                            //            int minusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", " COALESCE(MIN(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and marked<>'Y' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                            //            if ((drow[6].ToString().Contains(Convert.ToString(vanpatt["waras_fname"]).Trim()) && drow[7].ToString().Contains(Convert.ToString(vanpatt["waras_mname"]).Trim()) && drow[8].ToString().Contains(Convert.ToString(vanpatt["waras_lname"]).Trim())))
                            //            {
                            //                DataSet temp_v = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + mut_no + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "%'  or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%'  )", "");
                            //                if (temp_v.Tables[0].Rows.Count <= 0)
                            //                {
                            //                    if (Convert.ToInt32(vanpatt["usrno"]) == minusrno)
                            //                    {
                            //                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + ",'Y'", ref dbCmd4);
                            //                    }
                            //                    else
                            //                    {
                            //                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]) + " सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + ",'Y'", ref dbCmd4);
                            //                    }

                            //                    //objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "'," + mut_no + ",0,'Y'", ref dbCmd4);
                            //                }
                            //                else
                            //                {
                            //                    //update record set marked field as Y (bracketed)
                            //                    //  objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                            //                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".form7_orights", " marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + ")' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                            //                }
                            //            }
                            //            else
                            //            {
                            //                try
                            //                {

                            //                    string usrnumber = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "   MAX(COALESCE(usrno,0)) ", "   khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no='" + group_no.ToString() + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_mname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_lname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_topanname"]).Trim() + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                            //                    if (usrnumber == "")
                            //                    {
                            //                        usrnumber = 0.ToString();
                            //                    }

                            //                    int usrno = Convert.ToInt32(usrnumber);
                            //                    //usrno++;

                            //                    DataSet temp_v = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + mut_no + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "%'  or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + "%'  )  ", "");

                            //                    if (temp_v.Tables[0].Rows.Count <= 0)
                            //                    {

                            //                        if (Convert.ToInt32(vanpatt["usrno"]) == minusrno || Convert.ToInt32(vanpatt["usrno"]) == (selleruserno + 1))
                            //                        {
                            //                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,other_rights_sub_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + " सामाईक क्षेत्र (" + orights_area + ") " + "'," + history.Val + "," + mut_no + " ", ref dbCmd4);
                            //                        }
                            //                        else
                            //                        {
                            //                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "'," + history.Val + "," + mut_no + " ", ref dbCmd4);
                            //                        }

                            //                    }
                            //                }
                            //                catch (Exception excs)
                            //                {
                            //                    string popupScript = "<script language='javascript'>alert('updateRecord : " + excs.Message.Replace("'", " ") + " ');</script>";
                            //                    //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                            //                }
                            //            }
                            //        }
                            //    }
                            //    int waras_usrn = 0;


                            //    foreach (DataRow vanpatte_varas in DS_MKB.Tables[0].Rows)//this loop is to insert new vanpatedharak WARAS names diclared in grid
                            //    {
                            //        DataSet temp_v1 = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + mut_no + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%' ) ", "");

                            //        string group_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "   COALESCE(MAX(group_no),0 ) ", "      khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "'  and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                            //        // change to below line on 17-06-2025 for orights area  string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  (( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "' ,' ','')||'%')   or ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "' ,' ','')||'%') or  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "' ,' ','')||'%'))   and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                            //        // change drow["fname "] like 
                            //        string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  (( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["fname"]).Trim() + "' ,' ','')||'%')   or ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["mname"]).Trim() + "' ,' ','')||'%') or  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["lname"]).Trim() + "' ,' ','')||'%'))   and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                            //        int maxusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", " COALESCE(MAX(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no=" + Convert.ToInt32(group_no) + " and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                            //        int minusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", " COALESCE(MIN(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and marked<>'Y' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                            //        int usrno = 0;

                            //        if (maxusrno.ToString() == "")
                            //        {
                            //            maxusrno = 0;
                            //        }
                            //        if (waras_usrn == 0)
                            //        {
                            //            usrno = Convert.ToInt32(maxusrno);
                            //            waras_usrn = usrno;


                            //        }
                            //        else
                            //        {
                            //            usrno = Convert.ToInt32(waras_usrn);

                            //        }
                            //        // DataTable dt = (DataTable) grv ["tblVars"];

                            //        waras_usrn++;


                            //        //   string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  sum(orights_area) ", " application_id='" + Vanpatte_appl_id + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["fname"]) + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["mname"]) + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["lname"]) + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["topan_name"]) + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'    ", "");
                            //        if (temp_v1.Tables[0].Rows.Count <= 0)//Check Whether VAlue is Present in table  form7_orights
                            //        {
                            //            // objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatte_varas["fname"]) + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]) + " " + Convert.ToString(vanpatte_varas["topan_name"]) + "'," + history.Val + "," + mut_no + "", ref dbCmd4);

                            //            if ((minusrno > selleruserno || minusrno == selleruserno) && (maxusrno == selleruserno) && (usrno == selleruserno))
                            //            {
                            //                objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + "", ref dbCmd4);
                            //            }
                            //            else
                            //            {
                            //                objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,other_rights_sub_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "'," + history.Val + "," + mut_no + "", ref dbCmd4);
                            //            }

                            //            // objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".oright_forestlease_holder", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatte_varas["fname"]) + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]) + " " + Convert.ToString(vanpatte_varas["topan_name"]) + "'," + history.Val + "," + mut_no + "", ref dbCmd4);
                            //        }
                            //        usrno++;

                            //        DataSet temp_v12 = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".oright_forestlease_holder b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, waras_fname, waras_mname, waras_lname, waras_topanname", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mutation_no='" + history.Val + "' and mut_type='72' and waras_fname like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "%' and waras_mname like '%" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "%' and waras_lname like '%" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%'and waras_topanname like '%" + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "%' ", " pin");

                            //        if (temp_v12.Tables[0].Rows.Count <= 0)//inserts new member in oright_forestlease_holder 
                            //        {
                            //            if ((getapplid == ""))
                            //            {
                            //                getapplid = get_applicationcode();
                            //                objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".tbl_vanpattedharak_applications", "dist_code,sdoflag,application_id,ccode, mut_no,   application_date,  sevarthid, approved_by,app_Serial,sdoflagdate", "'" + objUser.district_code + "','A','" + getapplid + "','" + waras.Ccode + "'," + history.Val + ", now(),'" + objUser.userName + "','" + objUser.userName + "','" + APPSR + "',now() ", ref dbCmd4);
                            //            }

                            //            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".oright_forestlease_holder", "application_id,khata_no,group_no,usrno, ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, waras_fname, waras_mname, waras_lname, waras_topanname,mut_type,  sdoflag, sdoflagdate, inserted_from, marked, mutation_no,oldmutation_no ,approved_by,orights_area", "'" + getapplid + "','" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "','" + group_no + "','" + (usrno).ToString() + "','" + waras.Ccode + "','" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "','72','A',now(),'TEMP_VP',''," + history.Val + "," + mut_no + ",'" + objUser.userName + "','" + Convert.ToString(vanpatte_varas["itar_area_h"]) + "'", ref dbCmd4);

                            //        }

                            //    }

                            //    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".tbl_vanpattedharak_applications", "proccess_flag='T' ", " application_id='" + Vanpatte_appl_id + "' and ccode = '" + history.Ccode + "'  ", ref dbCmd4);

                            //}

                        }
                    }


                }




            }

            return "true";


        }

        public string pre_talathi_certifyWaras_vanpattedharak(objCertify waras, DbCommand dbCmd4)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            string getapplid = "";
            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,ref_no1", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");

            if (ds_h.Tables[0].Rows.Count > 0)
            {

                for (int w = 0; w <= ds_h.Tables[0].Rows.Count - 1; w++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[w]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[w]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[w]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[w]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[w]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[w]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[w]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[w]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;

                    Vanpatte_appl_id = ds_h.Tables[0].Rows[w]["ref_no1"].ToString();
                    DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");


                    if (DS_MK.Tables[0].Rows.Count > 0)
                    {
                        for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                        {
                            if (waras.Mut_type == "15")
                            {
                                DS_MKB = null;
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (fname||mname||lname||topan_name) in   ( select Replace(fname,' ','') from " + history.Schema + ".verify_mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", ref dbCmd4);

                            }
                            else
                            {
                                DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", "usrno");
                            }
                            DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_seller", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and seller_name='YES'", "");

                            //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'

                            //new code added by rahul to vanpattedharak

                            String Vanpatt_appLn_id = "";



                            foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                            {

                                int mut_no = 0, selleruserno = 0;
                                mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", "Mutation_no", " application_id='" + Vanpatte_appl_id + "' and b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                                selleruserno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder b left join " + history.Schema + ".tbl_vanpattedharak_applications a on b.ccode=a.ccode", "usrno", "b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and  replace(b.waras_fname||b.waras_mname||b.waras_lname||b.waras_topanname,' ','') Ilike  '%'||replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') ||'%' and   pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                                //  objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and mut_no='" + mut_no + "' and   (( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] +" " + drow[8]+ "' ,' ','')||'%'))  and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and mut_no='" + mut_no + "' and   (( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[8] + "' ,' ','')||'%'))  and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                                //   objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".oright_forestlease_holder", "marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", " application_id='" + Vanpatte_appl_id + "' and khata_no='V" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and ccode = '" + history.Ccode + "' and waras_fname Ilike '%'||replace('" + drow[6] + "' ,' ','')||'%' and waras_mname Ilike '%'||replace('" + drow[7] + "' ,' ','')||'%' and waras_lname Ilike '%'||replace('" + drow[8] + "' ,' ','')||'%' and waras_topanname Ilike '%'||replace('" + drow[9] + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_oright_forestlease_holder", "marked='Y' ,oldmutation_no=mutation_no, mutation_no='" + history.Val + "' ", " application_id='" + Vanpatte_appl_id + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and ccode = '" + history.Ccode + "' and waras_fname Ilike '%'||replace('" + drow[6] + "' ,' ','')||'%' and waras_mname Ilike '%'||replace('" + drow[7] + "' ,' ','')||'%' and waras_lname Ilike '%'||replace('" + drow[8] + "' ,' ','')||'%' and waras_topanname Ilike '%'||replace('" + drow[9] + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);

                                DataSet other_vanpattedharak = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_oright_forestlease_holder b ", "distinct waras_fname,waras_mname,waras_lname,waras_topanname,b.mut_type,b.mutation_no,b.khata_no,b.group_no,b.usrno", " b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "'   and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "'  and b.sdoflag='A' and b.application_id='" + Vanpatte_appl_id + "'  Group by  waras_fname,waras_mname,waras_lname,waras_topanname,b.mut_type,mutation_no,khata_no,group_no,usrno", "");
                                DataSet form7_orights = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", " pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,marked,other_rights_code,tenant_name,mut_no", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "'  ", "");


                                foreach (DataRow vanpatt in other_vanpattedharak.Tables[0].Rows)//   this loop is to insert another vanpattedharak diclared in oright_forestlease_holder as vanpattedharak
                                {
                                    DataRow[] test = form7_orights.Tables[0].Select("  (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + "%')  and marked='Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ");
                                    if (test.Length <= 0)
                                    {
                                        string group_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  COALESCE(MAX(group_no),0 ) ", "      khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "'  and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]) + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_mname"]) + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_lname"]) + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_topanname"]) + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        int newusrno = 0;
                                        int maxusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", " COALESCE(MAX(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        int minusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", " COALESCE(MIN(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and marked<>'Y' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        if ((drow[6].ToString().Contains(Convert.ToString(vanpatt["waras_fname"]).Trim()) && drow[7].ToString().Contains(Convert.ToString(vanpatt["waras_mname"]).Trim()) && drow[8].ToString().Contains(Convert.ToString(vanpatt["waras_lname"]).Trim())))
                                        {
                                            DataSet temp_v = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "%'  or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%'  )", "", ref dbCmd4);
                                          //  DataSet temp_v = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + mut_no + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatt["fname"]).Trim() + " " + Convert.ToString(vanpatt["mname"]).Trim() + " " + Convert.ToString(vanpatt["lname"]).Trim() + " " + Convert.ToString(vanpatt["topan_name"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["fname"]).Trim() + " " + Convert.ToString(vanpatt["mname"]).Trim() + " " + Convert.ToString(vanpatt["lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["fname"]).Trim() + " " + Convert.ToString(vanpatt["lname"]).Trim() + "%' ) ", "");

                                            if (temp_v.Tables[0].Rows.Count <= 0)
                                            {
                                                if (Convert.ToInt32(vanpatt["usrno"]) == minusrno)
                                                {
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + " सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + ",'Y'", ref dbCmd4);
                                                }
                                                else
                                                {
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + " सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + ",'Y'", ref dbCmd4);
                                                }

                                                //objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "'," + mut_no + ",0,'Y'", ref dbCmd4);
                                            }
                                            else
                                            {
                                                //update record set marked field as Y (bracketed)
                                                //  objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", " marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "',' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                                            }
                                        }
                                        else
                                        {
                                            try
                                            {

                                                string usrnumber = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "   MAX(COALESCE(usrno,0)) ", "   khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no='" + group_no.ToString() + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_mname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_lname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_topanname"]).Trim() + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                                                if (usrnumber == "")
                                                {
                                                    usrnumber = 0.ToString();
                                                }

                                                int usrno = Convert.ToInt32(usrnumber);
                                                //usrno++;

                                                DataSet temp_v = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "%'  or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%'  )  ", "", ref dbCmd4);

                                                if (temp_v.Tables[0].Rows.Count <= 0)
                                                {

                                                    if (Convert.ToInt32(vanpatt["usrno"]) == minusrno || Convert.ToInt32(vanpatt["usrno"]) == (selleruserno + 1))
                                                    {
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,other_rights_sub_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + " सामाईक क्षेत्र (" + orights_area + ") " + "'," + history.Val + "," + mut_no + " ", ref dbCmd4);
                                                    }
                                                    else
                                                    {
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "'," + history.Val + "," + mut_no + " ", ref dbCmd4);
                                                    }

                                                }

                                                if (DS_MKS.Tables[0].Select("fname='" + Convert.ToString(vanpatt["waras_fname"]).Trim() + "' and mname='" + Convert.ToString(vanpatt["waras_mname"]).Trim() + "' and lname='" + Convert.ToString(vanpatt["waras_lname"]).Trim() + "' and topan_name='" + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "'").Length > 0)
                                                {
                                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", " marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') like '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() +"',' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                                                }
                                            }
                                            catch (Exception excs)
                                            {
                                                string popupScript = "<script language='javascript'>alert('updateRecord : " + excs.Message.Replace("'", " ") + " ');</script>";
                                                //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                            }
                                        }
                                    }
                                }
                                int waras_usrn = 0;
                               

                                foreach (DataRow vanpatte_varas in DS_MKB.Tables[0].Rows)//this loop is to insert new vanpatedharak WARAS names diclared in grid
                                {
                                   // DataSet temp_v1 = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + mut_no + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%' ) ", "");
                                    DataSet temp_v1 = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%' ) ", "", ref dbCmd4);

                                    string group_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "   COALESCE(MAX(group_no),0 ) ", "      khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "'  and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                  // change to below line on 17-06-2025 for orights area  string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  (( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "' ,' ','')||'%')   or ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "' ,' ','')||'%') or  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "' ,' ','')||'%'))   and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    // change drow["fname "] like 
                                    string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  (( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["fname"]).Trim() + "' ,' ','')||'%')   or ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["mname"]).Trim() + "' ,' ','')||'%') or  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["lname"]).Trim() + "' ,' ','')||'%'))   and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    int maxusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", " COALESCE(MAX(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no=" + Convert.ToInt32(group_no) + " and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    int minusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", " COALESCE(MIN(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and marked<>'Y' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    int usrno = 0;
                       
                                    if (maxusrno.ToString() == "")
                                    {
                                        maxusrno = 0;
                                    }
                                    if (waras_usrn == 0)
                                    {
                                       usrno = Convert.ToInt32(maxusrno);
                                       waras_usrn = usrno;
                                   
                                        
                                    }
                                    else
                                    {
                                        usrno = Convert.ToInt32(waras_usrn);
                                        
                                    }
                                    // DataTable dt = (DataTable) grv ["tblVars"];

                                    waras_usrn++;


                                    //   string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  sum(orights_area) ", " application_id='" + Vanpatte_appl_id + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["fname"]) + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["mname"]) + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["lname"]) + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["topan_name"]) + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'    ", "");
                                    if (temp_v1.Tables[0].Rows.Count <= 0)//Check Whether VAlue is Present in table  form7_orights
                                    {
                                        // objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatte_varas["fname"]) + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]) + " " + Convert.ToString(vanpatte_varas["topan_name"]) + "'," + history.Val + "," + mut_no + "", ref dbCmd4);

                                        if ((minusrno > selleruserno || minusrno == selleruserno) && (maxusrno == selleruserno) && (usrno == selleruserno))
                                        {
                                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + " सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + "", ref dbCmd4);
                                        }
                                        else
                                        {
                                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,other_rights_sub_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "'," + history.Val + "," + mut_no + "", ref dbCmd4);
                                        }

                                        // objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".oright_forestlease_holder", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatte_varas["fname"]) + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]) + " " + Convert.ToString(vanpatte_varas["topan_name"]) + "'," + history.Val + "," + mut_no + "", ref dbCmd4);
                                    }
                                    usrno++;

                                    DataSet temp_v12 = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_oright_forestlease_holder b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, waras_fname, waras_mname, waras_lname, waras_topanname", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mutation_no='" + history.Val + "' and mut_type='72' and waras_fname like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "%' and waras_mname like '%" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "%' and waras_lname like '%" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%'and waras_topanname like '%" + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "%'  ", " pin", ref dbCmd4);

                                    if (temp_v12.Tables[0].Rows.Count <= 0)//inserts new member in oright_forestlease_holder 
                                    {
                                        if ((getapplid == ""))
                                        {
                                            getapplid = get_applicationcode();
                                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".tbl_vanpattedharak_applications", "dist_code,sdoflag,application_id,ccode, mut_no,   application_date,  sevarthid, approved_by,app_Serial,sdoflagdate", "'" + objUser.district_code + "','A','" + getapplid + "','" + waras.Ccode + "'," + history.Val + ", now(),'" + objUser.userName + "','" + objUser.userName + "','" + APPSR + "',now() ", ref dbCmd4);
                                        }

                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_oright_forestlease_holder", "application_id,khata_no,group_no,usrno, ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, waras_fname, waras_mname, waras_lname, waras_topanname,mut_type,  sdoflag, sdoflagdate, inserted_from, marked, mutation_no,oldmutation_no ,approved_by,orights_area", "'" + getapplid + "','" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "','" + group_no + "','" + (usrno).ToString() + "','" + waras.Ccode + "','" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "','72','A',now(),'TEMP_VP',''," + history.Val + "," + mut_no + ",'" + objUser.userName + "','" + Convert.ToString(vanpatte_varas["itar_area_h"]) + "'", ref dbCmd4);

                                    }

                                }

                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".tbl_vanpattedharak_applications", "proccess_flag='T' ", " application_id='" + Vanpatte_appl_id + "' and ccode = '" + history.Ccode + "'  ", ref dbCmd4);

                            }

                        }
                    }


                }




            }

            return "true";


        }

       
        public string Circle_certifyWaras_vanpattedharak(objCertify waras, DbCommand dbCmd4)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            string getapplid = "";
            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,ref_no1", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");

            if (ds_h.Tables[0].Rows.Count > 0)
            {

                for (int w = 0; w <= ds_h.Tables[0].Rows.Count - 1; w++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[w]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[w]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[w]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[w]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[w]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[w]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[w]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[w]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;

                    Vanpatte_appl_id = ds_h.Tables[0].Rows[w]["ref_no1"].ToString();
                    DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");


                    if (DS_MK.Tables[0].Rows.Count > 0)
                    {
                        for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                        {
                            if (waras.Mut_type == "15")
                            {
                                DS_MKB = null;
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (fname||mname||lname||topan_name) in   ( select Replace(fname,' ','') from " + history.Schema + ".verify_mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", ref dbCmd4);

                            }
                            else
                            {
                                DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", "usrno");
                            }
                            DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_seller", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and seller_name='YES'", "");

                            //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'

                            //new code added by rahul to vanpattedharak

                            String Vanpatt_appLn_id = "";



                            foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                            {

                                int mut_no = 0, selleruserno = 0;
                                mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", "Mutation_no", " application_id='" + Vanpatte_appl_id + "' and b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                                selleruserno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder b left join " + history.Schema + ".tbl_vanpattedharak_applications a on b.ccode=a.ccode", "usrno", "b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and  replace(b.waras_fname||b.waras_mname||b.waras_lname||b.waras_topanname,' ','') Ilike  '%'||replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') ||'%' and   pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                                //  objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and mut_no='" + mut_no + "' and   (( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] +" " + drow[8]+ "' ,' ','')||'%'))  and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and mut_no='" + mut_no + "' and   (( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[8] + "' ,' ','')||'%'))  and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                                //   objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".oright_forestlease_holder", "marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", " application_id='" + Vanpatte_appl_id + "' and khata_no='V" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and ccode = '" + history.Ccode + "' and waras_fname Ilike '%'||replace('" + drow[6] + "' ,' ','')||'%' and waras_mname Ilike '%'||replace('" + drow[7] + "' ,' ','')||'%' and waras_lname Ilike '%'||replace('" + drow[8] + "' ,' ','')||'%' and waras_topanname Ilike '%'||replace('" + drow[9] + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".oright_forestlease_holder", "marked='Y' ,oldmutation_no=mutation_no, mutation_no='" + history.Val + "' ", " application_id='" + Vanpatte_appl_id + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and ccode = '" + history.Ccode + "' and waras_fname Ilike '%'||replace('" + drow[6] + "' ,' ','')||'%' and waras_mname Ilike '%'||replace('" + drow[7] + "' ,' ','')||'%' and waras_lname Ilike '%'||replace('" + drow[8] + "' ,' ','')||'%' and waras_topanname Ilike '%'||replace('" + drow[9] + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);

                                DataSet other_vanpattedharak = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".oright_forestlease_holder b ", "distinct waras_fname,waras_mname,waras_lname,waras_topanname,b.mut_type,b.mutation_no,b.khata_no,b.group_no,b.usrno", " b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "'   and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "'  and b.sdoflag='A' and b.application_id='" + Vanpatte_appl_id + "'  Group by  waras_fname,waras_mname,waras_lname,waras_topanname,b.mut_type,mutation_no,khata_no,group_no,usrno", "");
                                DataSet form7_orights = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_orights b", " pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,marked,other_rights_code,tenant_name,mut_no", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "'  ", "");


                                foreach (DataRow vanpatt in other_vanpattedharak.Tables[0].Rows)//   this loop is to insert another vanpattedharak diclared in oright_forestlease_holder as vanpattedharak
                                {
                                    DataRow[] test = form7_orights.Tables[0].Select("  (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + "%')  and marked='Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ");
                                    if (test.Length <= 0)
                                    {
                                        string group_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  COALESCE(MAX(group_no),0 ) ", "      khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "'  and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]) + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_mname"]) + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_lname"]) + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_topanname"]) + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        int newusrno = 0;
                                        int maxusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", " COALESCE(MAX(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        int minusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", " COALESCE(MIN(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and marked<>'Y' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        if ((drow[6].ToString().Contains(Convert.ToString(vanpatt["waras_fname"]).Trim()) && drow[7].ToString().Contains(Convert.ToString(vanpatt["waras_mname"]).Trim()) && drow[8].ToString().Contains(Convert.ToString(vanpatt["waras_lname"]).Trim())))
                                        {
                                            DataSet temp_v = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "%'  or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%'  )", "",ref dbCmd4);
                                            if (temp_v.Tables[0].Rows.Count <= 0)
                                            {
                                                if (Convert.ToInt32(vanpatt["usrno"]) == minusrno)
                                                {
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + ",'Y'", ref dbCmd4);
                                                }
                                                else
                                                {
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]) + " सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + ",'Y'", ref dbCmd4);
                                                }

                                                //objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "'," + mut_no + ",0,'Y'", ref dbCmd4);
                                            }
                                            else
                                            {
                                                //update record set marked field as Y (bracketed)
                                                //  objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".form7_orights", " marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') like '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "',' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                                            }
                                        }
                                        else
                                        {
                                            try
                                            {

                                                string usrnumber = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "   MAX(COALESCE(usrno,0)) ", "   khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no='" + group_no.ToString() + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_mname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_lname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_topanname"]).Trim() + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                                                if (usrnumber == "")
                                                {
                                                    usrnumber = 0.ToString();
                                                }

                                                int usrno = Convert.ToInt32(usrnumber);
                                                //usrno++;

                                                DataSet temp_v = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "%'  or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + "%'  )  ", "", ref dbCmd4);

                                                if (temp_v.Tables[0].Rows.Count <= 0)
                                                {

                                                    if (Convert.ToInt32(vanpatt["usrno"]) == minusrno || Convert.ToInt32(vanpatt["usrno"]) == (selleruserno + 1))
                                                    {
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,other_rights_sub_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + " सामाईक क्षेत्र (" + orights_area + ") " + "'," + history.Val + "," + mut_no + " ", ref dbCmd4);
                                                    }
                                                    else
                                                    {
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "'," + history.Val + "," + mut_no + " ", ref dbCmd4);
                                                    }

                                                }


                                                if (DS_MKS.Tables[0].Select("fname='" + Convert.ToString(vanpatt["waras_fname"]).Trim() + "' and mname='" + Convert.ToString(vanpatt["waras_mname"]).Trim() + "' and lname='" + Convert.ToString(vanpatt["waras_lname"]).Trim() + "' and topan_name='" + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "'").Length > 0)
                                                {
                                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".form7_orights", " marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') like '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "',' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                                                }
                                            }
                                            catch (Exception excs)
                                            {
                                                string popupScript = "<script language='javascript'>alert('updateRecord : " + excs.Message.Replace("'", " ") + " ');</script>";
                                                //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                            }
                                        }
                                    }
                                }
                                int waras_usrn = 0;


                                foreach (DataRow vanpatte_varas in DS_MKB.Tables[0].Rows)//this loop is to insert new vanpatedharak WARAS names diclared in grid
                                {
                                    DataSet temp_v1 = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%' ) ", "", ref dbCmd4);

                                    string group_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "   COALESCE(MAX(group_no),0 ) ", "      khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "'  and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    // change to below line on 17-06-2025 for orights area  string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  (( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "' ,' ','')||'%')   or ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "' ,' ','')||'%') or  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "' ,' ','')||'%'))   and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    // change drow["fname "] like 
                                    string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  (( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["fname"]).Trim() + "' ,' ','')||'%')   or ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["mname"]).Trim() + "' ,' ','')||'%') or  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["lname"]).Trim() + "' ,' ','')||'%'))   and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    int maxusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", " COALESCE(MAX(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no=" + Convert.ToInt32(group_no) + " and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    int minusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".oright_forestlease_holder as b ", " COALESCE(MIN(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and marked<>'Y' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    int usrno = 0;

                                    if (maxusrno.ToString() == "")
                                    {
                                        maxusrno = 0;
                                    }
                                    if (waras_usrn == 0)
                                    {
                                        usrno = Convert.ToInt32(maxusrno);
                                        waras_usrn = usrno;


                                    }
                                    else
                                    {
                                        usrno = Convert.ToInt32(waras_usrn);

                                    }
                                    // DataTable dt = (DataTable) grv ["tblVars"];

                                    waras_usrn++;


                                    //   string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  sum(orights_area) ", " application_id='" + Vanpatte_appl_id + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["fname"]) + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["mname"]) + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["lname"]) + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["topan_name"]) + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'    ", "");
                                    if (temp_v1.Tables[0].Rows.Count <= 0)//Check Whether VAlue is Present in table  form7_orights
                                    {
                                        // objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatte_varas["fname"]) + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]) + " " + Convert.ToString(vanpatte_varas["topan_name"]) + "'," + history.Val + "," + mut_no + "", ref dbCmd4);

                                        if ((minusrno > selleruserno || minusrno == selleruserno) && (maxusrno == selleruserno) && (usrno == selleruserno))
                                        {
                                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + "", ref dbCmd4);
                                        }
                                        else
                                        {
                                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,other_rights_sub_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "'," + history.Val + "," + mut_no + "", ref dbCmd4);
                                        }

                                        // objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".oright_forestlease_holder", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatte_varas["fname"]) + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]) + " " + Convert.ToString(vanpatte_varas["topan_name"]) + "'," + history.Val + "," + mut_no + "", ref dbCmd4);
                                    }
                                    usrno++;

                                    DataSet temp_v12 = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".oright_forestlease_holder b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, waras_fname, waras_mname, waras_lname, waras_topanname", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mutation_no='" + history.Val + "' and mut_type='72' and waras_fname like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "%' and waras_mname like '%" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "%' and waras_lname like '%" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%'and waras_topanname like '%" + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "%' ", " pin", ref dbCmd4);

                                    if (temp_v12.Tables[0].Rows.Count <= 0)//inserts new member in oright_forestlease_holder 
                                    {
                                        if ((getapplid == ""))
                                        {
                                            getapplid = get_applicationcode();
                                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".tbl_vanpattedharak_applications", "dist_code,sdoflag,application_id,ccode, mut_no,   application_date,  sevarthid, approved_by,app_Serial,sdoflagdate", "'" + objUser.district_code + "','A','" + getapplid + "','" + waras.Ccode + "'," + history.Val + ", now(),'" + objUser.userName + "','" + objUser.userName + "','" + APPSR + "',now() ", ref dbCmd4);
                                        }

                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".oright_forestlease_holder", "application_id,khata_no,group_no,usrno, ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, waras_fname, waras_mname, waras_lname, waras_topanname,mut_type,  sdoflag, sdoflagdate, inserted_from, marked, mutation_no,oldmutation_no ,approved_by,orights_area", "'" + getapplid + "','" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "','" + group_no + "','" + (usrno).ToString() + "','" + waras.Ccode + "','" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "','72','A',now(),'TEMP_VP',''," + history.Val + "," + mut_no + ",'" + objUser.userName + "','" + Convert.ToString(vanpatte_varas["itar_area_h"]) + "'", ref dbCmd4);

                                    }

                                }

                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".tbl_vanpattedharak_applications", "proccess_flag='T' ", " application_id='" + Vanpatte_appl_id + "' and ccode = '" + history.Ccode + "'  ", ref dbCmd4);

                            }

                        }
                    }


                }


            }

            //    DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");
            int tempint = objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".mut_kharedi", "or_code4=2 ", " mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' ", ref dbCmd4);

            return "true";


        }
        public string Circle_Pre_certifyWaras_vanpattedharak(objCertify waras, DbCommand dbCmd4)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            string getapplid = "";
            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,ref_no1", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");
            if (ds_h.Tables[0].Rows.Count > 0)
            {
                for (int w = 0; w <= ds_h.Tables[0].Rows.Count - 1; w++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[w]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[w]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[w]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[w]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[w]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[w]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[w]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[w]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;
                    Vanpatte_appl_id = ds_h.Tables[0].Rows[w]["ref_no1"].ToString();
                    DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");

                    if (DS_MK.Tables[0].Rows.Count > 0)
                    {
                        for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                        {
                            if (waras.Mut_type == "15")
                            {
                                DS_MKB = null;
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (fname||mname||lname||topan_name) in   ( select Replace(fname,' ','') from " + history.Schema + ".verify_mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", ref dbCmd4);
                            }
                            else
                            {
                                DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", "usrno");
                            }
                            DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_seller", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and seller_name='YES'", "");

                            //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'

                            //new code added by rahul to vanpattedharak

                            String Vanpatt_appLn_id = "";



                            foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                            {
                                int mut_no = 0, selleruserno = 0;
                                mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", "Mutation_no", " application_id='" + Vanpatte_appl_id + "' and b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                                selleruserno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder b left join " + history.Schema + ".tbl_vanpattedharak_applications a on b.ccode=a.ccode", "usrno", "b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and  replace(b.waras_fname||b.waras_mname||b.waras_lname||b.waras_topanname,' ','') Ilike  '%'||replace('" + Convert.ToString( drow[6]).Trim() +Convert.ToString(  drow[7] ).Trim()+Convert.ToString(  drow[8] ).Trim()+Convert.ToString(  drow[9] ).Trim()+ "' ,' ','') ||'%' and   pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                //  objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and mut_no='" + mut_no + "' and   (( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] +" " + drow[8]+ "' ,' ','')||'%'))  and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and mut_no='" + mut_no + "' and   (( replace(tenant_name,' ','') Ilike '%'||replace('" + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + Convert.ToString( drow[6]).Trim() + " " +Convert.ToString(  drow[7]).Trim() + "' ,' ','')||'%') or ( replace(tenant_name,' ','') Ilike '%'||replace('" + Convert.ToString( drow[6]).Trim() + " " + Convert.ToString( drow[8]).Trim() + "' ,' ','')||'%'))  and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                                //   objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".oright_forestlease_holder", "marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", " application_id='" + Vanpatte_appl_id + "' and khata_no='V" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and ccode = '" + history.Ccode + "' and waras_fname Ilike '%'||replace('" + drow[6] + "' ,' ','')||'%' and waras_mname Ilike '%'||replace('" + drow[7] + "' ,' ','')||'%' and waras_lname Ilike '%'||replace('" + drow[8] + "' ,' ','')||'%' and waras_topanname Ilike '%'||replace('" + drow[9] + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);                              objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_oright_forestlease_holder", "marked='Y' ,oldmutation_no=mutation_no, mutation_no='" + history.Val + "' ", " application_id='" + Vanpatte_appl_id + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and ccode = '" + history.Ccode + "' and waras_fname Ilike '%'||replace('" +Convert.ToString(  drow[6]).Trim() + "' ,' ','')||'%' and waras_mname Ilike '%'||replace('" +Convert.ToString(  drow[7]).Trim() + "' ,' ','')||'%' and waras_lname Ilike '%'||replace('" + Convert.ToString( drow[8]).Trim() + "' ,' ','')||'%' and waras_topanname Ilike '%'||replace('" +Convert.ToString( drow[9]).Trim() + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", ref dbCmd4);
                                DataSet other_vanpattedharak = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_oright_forestlease_holder b ", "distinct waras_fname,waras_mname,waras_lname,waras_topanname,b.mut_type,b.mutation_no,b.khata_no,b.group_no,b.usrno", " b.ccode = '" + history.Ccode + "' and khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "'   and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "'  and b.sdoflag='A' and b.application_id='" + Vanpatte_appl_id + "'  Group by  waras_fname,waras_mname,waras_lname,waras_topanname,b.mut_type,mutation_no,khata_no,group_no,usrno", "");
                                DataSet form7_orights = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", " pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,marked,other_rights_code,tenant_name,mut_no", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "'  ", "");

                                foreach (DataRow vanpatt in other_vanpattedharak.Tables[0].Rows)//   this loop is to insert another vanpattedharak diclared in oright_forestlease_holder as vanpattedharak
                                {
                                    DataRow[] test = form7_orights.Tables[0].Select("  (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]) .Trim()+ "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%')  and marked='Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ");
                                    if (test.Length <= 0)
                                    {
                                        string group_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  COALESCE(MAX(group_no),0 ) ", "      khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "'  and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_mname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_lname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_topanname"]).Trim() + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        int newusrno = 0;
                                        int maxusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", " COALESCE(MAX(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        int minusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", " COALESCE(MIN(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and marked<>'Y' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                        if ((drow[6].ToString().Contains(Convert.ToString(vanpatt["waras_fname"])) && drow[7].ToString().Contains(Convert.ToString(vanpatt["waras_mname"])) && drow[8].ToString().Contains(Convert.ToString(vanpatt["waras_lname"]))))
                                        {
                                            DataSet temp_v = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "%'  or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%'  )", "", ref dbCmd4);
                                            if (temp_v.Tables[0].Rows.Count <= 0)
                                            {
                                                if (Convert.ToInt32(vanpatt["usrno"]) == minusrno)
                                                {
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + " सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + ",'Y'", ref dbCmd4);
                                                }
                                                else
                                                {
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,other_rights_sub_code,   tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + " सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + ",'Y'", ref dbCmd4);
                                                }
                                                //objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no,marked", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "'," + mut_no + ",0,'Y'", ref dbCmd4);
                                            }
                                            else
                                            {
                                                //update record set marked field as Y (bracketed)
                                                //  objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]) + " " + Convert.ToString(vanpatt["waras_mname"]) + " " + Convert.ToString(vanpatt["waras_lname"]) + " " + Convert.ToString(vanpatt["waras_Topanname"]) + "' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);
                                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", " marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + ")' ,' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                                            }
                                        }
                                        else
                                        {
                                            try
                                            {

                                                string usrnumber = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "   MAX(COALESCE(usrno,0)) ", "   khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no='" + group_no.ToString() + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_mname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_lname"]).Trim() + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatt["waras_topanname"]).Trim() + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");

                                                if (usrnumber == "")
                                                {
                                                    usrnumber = 0.ToString();
                                                }

                                                int usrno = Convert.ToInt32(usrnumber);
                                                //usrno++;

                                                DataSet temp_v = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "%'  or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).ToString() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%' or tenant_name like '%" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + "%'  )  ", "", ref dbCmd4);

                                                if (temp_v.Tables[0].Rows.Count <= 0)
                                                {

                                                    if (Convert.ToInt32(vanpatt["usrno"]) == minusrno || Convert.ToInt32(vanpatt["usrno"]) == (selleruserno + 1))
                                                    {
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,  other_rights_sub_code, tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + " सामाईक क्षेत्र (" + orights_area + ") " + "'," + mut_no + ",0 ", ref dbCmd4);
                                                    }
                                                    else
                                                    {
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "'," + mut_no + ",0 ", ref dbCmd4);
                                                    }
                                                }

                                                if (DS_MKS.Tables[0].Select("fname='" + Convert.ToString(vanpatt["waras_fname"]).Trim() + "' and mname='" + Convert.ToString(vanpatt["waras_mname"]).Trim() + "' and lname='" + Convert.ToString(vanpatt["waras_lname"]).Trim() + "' and topan_name='" + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "'").Length > 0)
                                                {
                                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_orights", " marked='Y' , old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(tenant_name,' ','') like '%'||replace('" + Convert.ToString(vanpatt["waras_fname"]).Trim() + " " + Convert.ToString(vanpatt["waras_mname"]).Trim() + " " + Convert.ToString(vanpatt["waras_lname"]).Trim() + " " + Convert.ToString(vanpatt["waras_Topanname"]).Trim() + "',' ','')||'%' and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "'  and old_mut_no=" + mut_no + "  and other_rights_code='72' ", ref dbCmd4);

                                                }
                                            }
                                            catch (Exception excs)
                                            {
                                                string popupScript = "<script language='javascript'>alert('updateRecord : " + excs.Message.Replace("'", " ") + " ');</script>";
                                                //ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
                                            }
                                        }
                                    }
                                }

                                int waras_usrn = 0;
                                foreach (DataRow vanpatte_varas in DS_MKB.Tables[0].Rows)//this loop is to insert new vanpatedharak WARAS names diclared in grid
                                {
                                    DataSet temp_v1 = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_orights b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, other_rights_code, other_rights_sub_code, tenant_name, usrno, old_mut_no,marked", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mut_no='" + history.Val + "' and other_rights_code='72' and (tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "%' or tenant_name like '%" +Convert.ToString(vanpatte_varas["lname"]).Trim()+" "+ Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim()  + "%' or tenant_name like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%' ) ", "", ref dbCmd4);

                                    string group_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  COALESCE(MAX(group_no),0 ) ", "      khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "'  and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    //string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["fname"]) + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["mname"]) + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["lname"]) + "' ,' ','')||'%')   and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    // change drow["fname "] like 
                                    string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".pre_oright_forestlease_holder as b", "  orights_area ", "   khata_no='" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "' and b.ccode = '" + history.Ccode + "' and  (( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["fname"]).Trim() + "' ,' ','')||'%')   or ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["mname"]).Trim() + "' ,' ','')||'%') or  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(drow["lname"]).Trim() + "' ,' ','')||'%'))   and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    int maxusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", " COALESCE(MAX(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and group_no=" + Convert.ToInt32(group_no) + " and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    int minusrno = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_oright_forestlease_holder as b ", " COALESCE(MIN(usrno),0) ", "  khata_no='" + (drow["seller_khata_no"].ToString()).Split('V')[1] + "' and marked<>'Y' and group_no='" + group_no + "' and b.ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'  ", "");
                                    int usrno = 0;
                       
                                    if (maxusrno.ToString() == "")
                                    {
                                        maxusrno = 0;
                                    }
                                    if (waras_usrn == 0)
                                    {
                                        usrno = Convert.ToInt32(maxusrno);
                                        waras_usrn = usrno;
                                    }
                                    else
                                    {
                                        usrno = Convert.ToInt32(waras_usrn);
                                    }
                                    // DataTable dt = (DataTable) grv ["tblVars"];
                                    waras_usrn++;


                                    //   string orights_area = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".oright_forestlease_holder as b", "  sum(orights_area) ", " application_id='" + Vanpatte_appl_id + "' and b.ccode = '" + history.Ccode + "' and  ( replace(waras_fname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["fname"]) + "' ,' ','')||'%')   and ( replace(waras_mname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["mname"]) + "' ,' ','')||'%') and  ( replace(waras_lname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["lname"]) + "' ,' ','')||'%') and  ( replace(waras_topanname,' ','') Ilike '%'||replace('" + Convert.ToString(vanpatte_varas["topan_name"]) + "' ,' ','')||'%')  and  sdoflag='A' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'    ", "");
                                    if (temp_v1.Tables[0].Rows.Count <= 0)//Check Whether VAlue is Present in table  form7_orights
                                    {
                                        // objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatte_varas["fname"]) + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]) + " " + Convert.ToString(vanpatte_varas["topan_name"]) + "'," + history.Val + "," + mut_no + "", ref dbCmd4);

                                        if ((minusrno > selleruserno || minusrno == selleruserno) && (maxusrno == selleruserno) && (usrno == selleruserno))
                                        {
                                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code, other_rights_sub_code,  tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "सामाईक क्षेत्र (" + orights_area + ")'," + history.Val + "," + mut_no + "", ref dbCmd4);
                                        }
                                        else
                                        {
                                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,other_rights_sub_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','1','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + " " + Convert.ToString(vanpatte_varas["mname"]).Trim() + " " + Convert.ToString(vanpatte_varas["lname"]).Trim() + " " + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "'," + history.Val + "," + mut_no + "", ref dbCmd4);
                                        }

                                        // objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".oright_forestlease_holder", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, other_rights_code,   tenant_name,   mut_no, old_mut_no", "'" + waras.Ccode + "','" + history.Pin + "', '" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','72','" + Convert.ToString(vanpatte_varas["fname"]) + " " + Convert.ToString(vanpatte_varas["mname"]) + " " + Convert.ToString(vanpatte_varas["lname"]) + " " + Convert.ToString(vanpatte_varas["topan_name"]) + "'," + history.Val + "," + mut_no + "", ref dbCmd4);
                                    }

                                    usrno++;
                                    DataSet temp_v12 = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_oright_forestlease_holder b", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, waras_fname, waras_mname, waras_lname, waras_topanname", " b.ccode = '" + history.Ccode + "'  and  b.pin='" + history.Pin + "' and b.pin1='" + history.Pin1 + "' and  b.pin2='" + history.Pin2 + "' and b.pin3='" + history.Pin3 + "' and b.pin4='" + history.Pin4 + "' and b.pin5='" + history.Pin5 + "' and b.pin6='" + history.Pin6 + "'  and b.pin7='" + history.Pin7 + "' and b.pin8 ='" + history.Pin8.ToString() + "' and  mutation_no='" + history.Val + "' and mut_type='72' and waras_fname like '%" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "%' and waras_mname like '%" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "%' and waras_lname like '%" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "%'and waras_topanname like '%" + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "%'  ", " pin", ref dbCmd4);

                                    if (temp_v12.Tables[0].Rows.Count <= 0)//inserts new member in oright_forestlease_holder 
                                    {
                                        if ((getapplid == ""))
                                        {
                                            getapplid = get_applicationcode();
                                            objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".tbl_vanpattedharak_applications", "dist_code,sdoflag,application_id,ccode, mut_no,   application_date,  sevarthid, approved_by,app_Serial,sdoflagdate", "'" + objUser.district_code + "','A','" + getapplid + "','" + waras.Ccode + "'," + history.Val + ", now(),'" + objUser.userName + "','" + objUser.userName + "','" + APPSR + "',now() ", ref dbCmd4);
                                        }

                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_oright_forestlease_holder", "application_id,khata_no,group_no,usrno, ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, waras_fname, waras_mname, waras_lname, waras_topanname,mut_type,  sdoflag, sdoflagdate, inserted_from, marked, mutation_no,oldmutation_no ,approved_by,orights_area", "'" + getapplid + "','" + (vanpatte_varas["buyer_khata_no"].ToString()).Split('V')[1] + "','" + group_no + "','" + (usrno).ToString() + "','" + waras.Ccode + "','" + history.Pin + "','" + history.Pin1 + "' ,'" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "','" + Convert.ToString(vanpatte_varas["fname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["mname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["lname"]).Trim() + "','" + Convert.ToString(vanpatte_varas["topan_name"]).Trim() + "','72','A',now(),'TEMP_VP',''," + history.Val + "," + mut_no + ",'" + objUser.userName + "','" + Convert.ToString(vanpatte_varas["itar_area_h"]) + "'", ref dbCmd4);

                                    }

                                }

                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".tbl_vanpattedharak_applications", "proccess_flag='T' ", " application_id='" + Vanpatte_appl_id + "' and ccode = '" + history.Ccode + "'  ", ref dbCmd4);

                            }

                        }
                    }


                }




            }

            return "true";



        }


        public int funInsertVanpatte_dt(string databaseName, string schemaname, string TableName, DataTable dt_vanpattedharak, string appid, ref DbCommand dbCommand)
        {
            DataBaseHandler handler = new DataBaseHandler(objUser);

            //  String ColName = "oldmutation_no,mutation_no,tenantname,oright_khata_no,Conc_survey_no,ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,waras_fname,waras_mname,waras_lname,waras_topanname,Mut_type,Mut_type_name";

            int k = 0;
            if (dt_vanpattedharak != null && dt_vanpattedharak.Rows.Count > 0)
            {
                // DbCommand command = handler.SetCommandText(schemaname + ".sp_insert", CommandType.StoredProcedure);
                dbCommand.CommandText = schemaname + ".sp_insert";
                dbCommand.CommandType = CommandType.StoredProcedure;
                foreach (DataRow dr in dt_vanpattedharak.Rows)
                {
                    string ColValue = "";
                    String ColName = "";


                    ColValue = " '" + appid + "'";
                    ColName = "  application_id  ";

                    if (dr["oldmutation_no"] != "" && dr["oldmutation_no"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " oldmutation_no ";
                        }
                        else
                        {
                            ColName += " , oldmutation_no ";
                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["oldmutation_no"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["oldmutation_no"].ToString() + "' ";
                        }
                    }
                    if (dr["mutation_no"] != "" && dr["mutation_no"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " mutation_no ";
                        }
                        else
                        {
                            ColName += " , mutation_no ";
                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["mutation_no"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["mutation_no"].ToString() + "' ";
                        }
                    }

                    if (dr["tenantname"] != "" && dr["tenantname"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " tenantname ";
                        }
                        else
                        {
                            ColName += " , tenantname ";

                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["tenantname"].ToString().Trim() + "' ";
                        }
                        else
                        {

                            ColValue += ", '" + dr["tenantname"].ToString().Trim() + "' ";
                        }
                    }

                    //if (dr["khata_no"] != "" && dr["khata_no"] != null)
                    //{
                    //    if (ColName == "")
                    //    {
                    //        ColName += " khata_no ";
                    //    }
                    //    else
                    //    {
                    //        ColName += " , khata_no ";
                    //    }

                    //    if (ColValue == "")
                    //    {
                    //        ColValue += " '" + dr["khata_no"].ToString() + "' ";
                    //    }
                    //    else
                    //    {
                    //        ColValue += ", '" + dr["khata_no"].ToString() + "' ";
                    //    }
                    //}


                    if (dr["Conc_survey_no"] != "" && dr["Conc_survey_no"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " Conc_survey_no ";
                        }
                        else
                        {
                            ColName += " , Conc_survey_no ";

                        }

                        if (ColValue == "")
                        {

                            ColValue += " '" + dr["Conc_survey_no"].ToString() + "' ";
                        }
                        else
                        {

                            ColValue += ", '" + dr["Conc_survey_no"].ToString() + "' ";
                        }
                    }


                    if (dr["ccode"] != "" && dr["ccode"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " ccode ";

                        }
                        else
                        {
                            ColName += " , ccode ";

                        }
                        if (ColValue == "")
                        {

                            ColValue += " '" + dr["ccode"].ToString() + "' ";
                        }
                        else
                        {

                            ColValue += ", '" + dr["ccode"].ToString() + "' ";
                        }
                    }

                    if (dr["pin"] != "" && dr["pin"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " pin ";

                        }
                        else
                        {
                            ColName += " , pin ";

                        }
                        if (ColValue == "")
                        {

                            ColValue += " '" + dr["pin"].ToString() + "' ";
                        }
                        else
                        {

                            ColValue += ", '" + dr["pin"].ToString() + "' ";
                        }
                    }
                    if (dr["pin1"] != "" && dr["pin1"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " pin1 ";

                        }
                        else
                        {
                            ColName += " , pin1 ";

                        }

                        if (ColValue == "")
                        {

                            ColValue += " '" + dr["pin1"].ToString() + "' ";
                        }
                        else
                        {

                            ColValue += ", '" + dr["pin1"].ToString() + "' ";
                        }
                    }

                    if (dr["pin2"] != "" && dr["pin2"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " pin2 ";

                        }
                        else
                        {
                            ColName += " , pin2 ";

                        }
                        if (ColValue == "")
                        {

                            ColValue += " '" + dr["pin2"].ToString() + "' ";
                        }
                        else
                        {

                            ColValue += ", '" + dr["pin2"].ToString() + "' ";
                        }
                    }

                    if (dr["pin3"] != "" && dr["pin3"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " pin3 ";

                        }
                        else
                        {
                            ColName += " , pin3 ";

                        }

                        if (ColValue == "")
                        {

                            ColValue += " '" + dr["pin3"].ToString() + "' ";
                        }
                        else
                        {

                            ColValue += ", '" + dr["pin3"].ToString() + "' ";
                        }
                    }


                    if (dr["pin4"] != "" && dr["pin4"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " pin4 ";

                        }
                        else
                        {
                            ColName += " , pin4 ";

                        }

                        if (ColValue == "")
                        {

                            ColValue += " '" + dr["pin4"].ToString() + "' ";
                        }
                        else
                        {

                            ColValue += ", '" + dr["pin4"].ToString() + "' ";
                        }
                    }

                    if (dr["pin5"] != "" && dr["pin5"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " pin5 ";
                        }
                        else
                        {
                            ColName += " , pin5 ";
                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["pin5"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["pin5"].ToString() + "' ";
                        }
                    }

                    if (dr["pin6"] != "" && dr["pin6"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " pin6 ";
                        }
                        else
                        {
                            ColName += " , pin6 ";
                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["pin6"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["pin6"].ToString() + "' ";
                        }
                    }

                    if (dr["pin7"] != "" && dr["pin7"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " pin7 ";
                        }
                        else
                        {
                            ColName += " , pin7 ";
                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["pin7"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["pin7"].ToString() + "' ";
                        }
                    }

                    if (dr["pin8"] != "" && dr["pin8"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " pin8 ";
                        }
                        else
                        {
                            ColName += " , pin8 ";
                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["pin8"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["pin8"].ToString() + "' ";
                        }
                    }

                    if (dr["waras_fname"] != "" && dr["waras_fname"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " waras_fname ";
                        }
                        else
                        {
                            ColName += " , waras_fname ";
                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["waras_fname"].ToString().Trim() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["waras_fname"].ToString().Trim() + "' ";
                        }
                    }

                    if (dr["waras_mname"] != "" && dr["waras_mname"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " waras_mname ";

                        }
                        else
                        {
                            ColName += " , waras_mname ";

                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["waras_mname"].ToString().Trim() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["waras_mname"].ToString().Trim() + "' ";
                        }
                    }

                    if (dr["waras_lname"] != "" && dr["waras_lname"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " waras_lname ";

                        }
                        else
                        {
                            ColName += " , waras_lname ";

                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["waras_lname"].ToString().Trim() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["waras_lname"].ToString().Trim() + "' ";
                        }
                    }


                    if (dr["waras_topanname"] != "" && dr["waras_topanname"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " waras_topanname ";

                        }
                        else
                        {
                            ColName += " , waras_topanname ";

                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["waras_topanname"].ToString().Trim() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["waras_topanname"].ToString().Trim() + "' ";
                        }
                    }

                    if (dr["Mut_type"] != "" && dr["Mut_type"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " Mut_type ";

                        }
                        else
                        {
                            ColName += " , Mut_type ";

                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["Mut_type"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["Mut_type"].ToString() + "' ";
                        }
                    }

                    if (dr["orights_area"] != "" && dr["orights_area"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " orights_area ";

                        }
                        else
                        {
                            ColName += " , orights_area ";

                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["orights_area"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ",'" + dr["orights_area"].ToString() + "' ";
                        }
                    }

                    if (dr["groupid"] != "" && dr["groupid"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " group_no ";

                        }
                        else
                        {
                            ColName += " , group_no ";

                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["groupid"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["groupid"].ToString() + "' ";
                        }
                    }
                    if (dr["usrno"] != "" && dr["usrno"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " usrno ";

                        }
                        else
                        {
                            ColName += " , usrno ";

                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["usrno"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["usrno"].ToString() + "' ";
                        }
                    }

                    if (dr["khata_no"] != "" && dr["khata_no"] != null)
                    {
                        if (ColName == "")
                        {
                            ColName += " khata_no ";

                        }
                        else
                        {
                            ColName += " , khata_no ";

                        }

                        if (ColValue == "")
                        {
                            ColValue += " '" + dr["khata_no"].ToString() + "' ";
                        }
                        else
                        {
                            ColValue += ", '" + dr["khata_no"].ToString() + "' ";
                        }
                    }





                    handler.SetInParameter(dbCommand, "@para_table_name", DbType.String, schemaname + "." + TableName);

                    handler.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);


                    handler.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
                    handler.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
                    //  k = handler.ExecuteNonQuery(dbCommand);
                    k = dbCommand.ExecuteNonQuery();
                    dbCommand.Parameters.Clear();


                }
                return k;


            }



            //dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert";
            //dbCommand.CommandType = CommandType.StoredProcedure;

            return k;
        }


        

        public int funInsertVanpatte_application(string databaseName, string schemaname, string TableName, string ColName, string ColValue, ref DbCommand command)
        {
            int k = 0;
            DataBaseHandler handler = new DataBaseHandler(objUser);
            //    DbCommand command = handler.SetCommandText(schemaname + ".sp_insert", CommandType.StoredProcedure);
            command.CommandText = schemaname + ".sp_insert";
            command.CommandType = CommandType.StoredProcedure;
            handler.SetInParameter(command, "@para_table_name", DbType.String, schemaname + "." + TableName);

            handler.SetInParameter(command, "@para_column_name", DbType.String, ColName);


            handler.SetInParameter(command, "@para_column_value", DbType.String, ColValue);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            // k = handler.ExecuteNonQuery(command);
            command.ExecuteNonQuery();
            command.Parameters.Clear();

            return k;
        }


        public string setvanpatteapplicationFlag(string DataBaseName, string SchemaName, string column, string table, string cond)
        {

            string update_flag = "";

            try
            {
                //  string cmdText = string.Concat(new object[] { "update ", SchemaName, ".m_village_census set mut_no=@mut_no where ccode=@ccode" });
                DataBaseHandler handler = new DataBaseHandler(objUser);
                DbCommand command = handler.SetCommandText(SchemaName + ".sp_update", CommandType.StoredProcedure);
                handler.SetInParameter(command, "@para_table_name", DbType.String, SchemaName + "." + table);
                handler.SetInParameter(command, "@para_set_column", DbType.String, column.ToString());
                handler.SetInParameter(command, "@para_condition_column", DbType.String, cond.ToString() + ";");
                handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
                handler.ExecuteNonQuery(command);
                command.Parameters.Clear();

                update_flag = "True";
            }
            catch (Exception exx)
            {
                update_flag = "False";

            }
            //string[] stri = sdoflag.Split('#');




            //int k = 0;
            //DataBaseHandler handler = new DataBaseHandler(objUser);
            //DbCommand command = handler.SetCommandText("update   " + SchemaName + ".tbl_vanpattedharak_applications set sdoflag='" + stri[0] + "',sdoflagdate=now() , approved_by='" + objUser.userName + "', reject_note='" + stri[1] + "'  Where application_id='" + appid + "' and ccode='" + ccode + "'; commit;", CommandType.Text);
            ////handler.SetInParameter(command, "@para_table_name", DbType.String, SchemaName + "." + TableName);

            ////handler.SetInParameter(command, "@para_column_name", DbType.String, ColName);


            ////handler.SetInParameter(command, "@para_column_value", DbType.String, ColValue);
            ////handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            //k = handler.ExecuteNonQuery(command);
            ////   command.Parameters.Clear();

            return update_flag;

            //return i;
        }


        public string get_applicationcode()
        {
            string application_code = "";
            int Application_id = 0;
            if (history.Ccode != null || history.Ccode != "")
            {
                //  Application_id = objclscommonfunedit.funReturnSingleValueInt((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".tbl_vanpattedharak_applications ", " MAX(app_Serial) ", "   ccode='" + Session["ccode"] + "'", "");




                int cnt = obj.funReturnSingleValueInt(history.Database, history.Schema + ".tbl_vanpattedharak_applications ", " count(*) ", "   ccode='" + history.Ccode + "'", "");

                if (cnt > 0)
                {
                    Application_id = obj.funReturnSingleValueInt(history.Database, history.Schema + ".tbl_vanpattedharak_applications ", " MAX(COALESCE(app_serial,0,-1)) ", "   ccode='" + history.Ccode + "'", "");

                }

                Application_id = Application_id + 1;
                APPSR = Convert.ToString(Application_id);

                string lgdcode = (string)obj.funReturnSingleValue("rcis_uni.eferfar_lgd_mapper", "lgd_code", "district_code='" + Convert.ToString(history.Database) + "'   and ccode='" + history.Ccode + "'", "lgd_code");
                application_code = lgdcode + Convert.ToString(Application_id);

                // Session["vanpatteApp_serial"] = Application_id;
            }
            else
            {
                //  lblmessage.Text = "Plaese Select Village";

            }

            return application_code;

        }


    }
}
