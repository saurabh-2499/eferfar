using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.Common;
using System.Text.RegularExpressions;
using Npgsql;
using System.Transactions;


namespace NIC.WebLMISLibrary
{
    class clsAgristack
    {
        clscommonfunedit objclscommonfunedit;
        clsCommonFunction objcommonfunction;
        clsUser objUser = new clsUser();

        public clsAgristack(clsUser _objUser)
        {
            objUser = _objUser;
            objclscommonfunedit = new clscommonfunedit(objUser);
            objcommonfunction = new clsCommonFunction(objUser);

        }

        public void CreateHistory(string schema_name, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = schema_name + ".create_farmID_history";
            dbCommand.CommandType = CommandType.StoredProcedure;

            this.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            this.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);
            this.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            this.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            this.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            this.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            this.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            this.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            this.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            this.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            this.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);

            dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();

        }

        public void CreateHistory_non_reg_mutations(string schema_name, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = schema_name + ".create_farmid_history_non_reg_mutations";
            dbCommand.CommandType = CommandType.StoredProcedure;

            this.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            this.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);
            this.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            this.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            this.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            this.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            this.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            this.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            this.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            this.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            this.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);

            dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();

        }

        public void AssignFarmid(string schema_name, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, string khata_no, string farmID, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = schema_name + ".assign_new_farmid";
            dbCommand.CommandType = CommandType.StoredProcedure;

            this.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            this.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);
            this.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            this.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            this.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            this.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            this.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            this.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            this.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            this.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            this.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);
            this.SetInParameter(dbCommand, "@para_khata_no", DbType.String, khata_no);
            this.SetInParameter(dbCommand, "@para_farmID", DbType.Int64, farmID);

            dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();

        }


        public void InsertFarmidRecordInHistory(string schema_name, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, string khata_no, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = schema_name + ".insert_record_farmid_history";
            dbCommand.CommandType = CommandType.StoredProcedure;

            this.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            this.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);
            this.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            this.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            this.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            this.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            this.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            this.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            this.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            this.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            this.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);
            this.SetInParameter(dbCommand, "@para_khata_no", DbType.String, khata_no);

            dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();

        }

        public void DefinedArea_SalePurchase_Parent_Child_Record_Creation(string schema_name, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = schema_name + ".sp_defined_area_sale_purchase_parent_child_record_creation";
            dbCommand.CommandType = CommandType.StoredProcedure;

            this.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            this.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            this.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            this.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            this.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            this.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            this.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            this.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            this.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            this.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);
            this.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);

            dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();

        }

        public void UnDefinedShare_SalePurchase_Parent_Child_Record_Creation(string schema_name, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = schema_name + ".sp_undefined_share_sale_purchase_parent_child_record_creation";
            dbCommand.CommandType = CommandType.StoredProcedure;

            this.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            this.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            this.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            this.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            this.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            this.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            this.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            this.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            this.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            this.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);
            this.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);

            dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();

        }


        public void Waras_types_Parent_Child_Record_Creation(string schema_name, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = schema_name + ".sp_waras_types_parent_child_record_creation";
            dbCommand.CommandType = CommandType.StoredProcedure;

            this.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            this.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            this.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            this.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            this.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            this.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            this.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            this.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            this.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            this.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);
            this.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);

            dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();

        }


        public void Hakksod_types_Parent_Child_Record_Creation(string schema_name, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = schema_name + ".sp_hakksod_parent_child_record_creation";
            dbCommand.CommandType = CommandType.StoredProcedure;

            this.SetInParameter(dbCommand, "@para_ccode", DbType.String, ccode);
            this.SetInParameter(dbCommand, "@para_pin", DbType.String, pin);
            this.SetInParameter(dbCommand, "@para_pin1", DbType.String, pin1);
            this.SetInParameter(dbCommand, "@para_pin2", DbType.String, pin2);
            this.SetInParameter(dbCommand, "@para_pin3", DbType.String, pin3);
            this.SetInParameter(dbCommand, "@para_pin4", DbType.String, pin4);
            this.SetInParameter(dbCommand, "@para_pin5", DbType.String, pin5);
            this.SetInParameter(dbCommand, "@para_pin6", DbType.String, pin6);
            this.SetInParameter(dbCommand, "@para_pin7", DbType.String, pin7);
            this.SetInParameter(dbCommand, "@para_pin8", DbType.String, pin8);
            this.SetInParameter(dbCommand, "@para_mut_no", DbType.Int32, mut_no);

            dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();

        }



        public void MaintainFarmIDs_defined_area_sale_purchase(string schema_name, string taluka_code, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, ref DbCommand dbCommand)
        {
            //assign new farmIDs to buyers if seller is live
            DataSet ds_new_khatedar = objclscommonfunedit.funReturnDataSet("", "SELECT distinct khata_no  FROM " + schema_name + ".form7_khata where   marked<>'Y' and "
            + " (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no) in (select  ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no from " + schema_name + ".mut_kharedi_buyer_khata "
            + " where (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no ) "
            + " in (select  ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no from " + schema_name + ".mut_kharedi_seller_khata where ccode='" + ccode + "' and mut_no=" + mut_no + " and "
            + " pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' "
            + " and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no) in (select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no from " + schema_name + ".form7_khata where  "
            + " ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and marked<>'Y') ))", ref dbCommand);

            DataSet ds_existing_khatedar = objclscommonfunedit.funReturnDataSet("", "(select  ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no from " + schema_name + ".mut_kharedi_seller_khata where ccode='" + ccode + "' and mut_no=" + mut_no + " and "
           + " pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' "
           + " and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no) in (select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no from " + schema_name + ".form7_khata where  "
           + " ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and marked<>'Y'))", ref dbCommand);

            string farmID = "";
            //delete existing khatedar (seller)
            if (ds_existing_khatedar != null)
            {
                foreach (DataRow dr in ds_existing_khatedar.Tables[0].Rows)
                {
                    InsertFarmidRecordInHistory(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr["khata_no"]), ref dbCommand);
                    objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);
                    farmID = funReturnFarmID_FromBuffer(taluka_code, ccode, ref dbCommand);
                    AssignFarmid(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr["khata_no"]), farmID, ref dbCommand);
                    setBufferFlag(taluka_code, ccode, farmID, true, ref dbCommand);
                }
            }


            if (ds_new_khatedar != null)
            {
                foreach (DataRow dr in ds_new_khatedar.Tables[0].Rows)
                {
                    InsertFarmidRecordInHistory(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr["khata_no"]), ref dbCommand);
                    objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);
                    farmID = funReturnFarmID_FromBuffer(taluka_code, ccode, ref dbCommand);
                    AssignFarmid(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr["khata_no"]), farmID, ref dbCommand);
                    setBufferFlag(taluka_code, ccode, farmID, true, ref dbCommand);

                }
            }


            //assign new farmIDs to buyers if seller is dead, if more than one buyers then assign sellers farmID
            DataSet ds_current_khatedar = objclscommonfunedit.funReturnDataSet("", "select  ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no from " + schema_name + ".mut_kharedi_seller_khata where ccode='" + ccode + "' and mut_no=" + mut_no + " and "
           + " pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' "
           + " and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no) in (select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no from " + schema_name + ".form7_khata where  "
           + " ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and marked='Y')", ref dbCommand);

            if (ds_current_khatedar != null)
            {
                int count = 0;

                foreach (DataRow dr in ds_current_khatedar.Tables[0].Rows)
                {

                    DataSet ds_buyer_khatedar = objclscommonfunedit.funReturnDataSet("", "SELECT distinct khata_no  FROM " + schema_name + ".form7_khata where "
           + " (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no) in (select  ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no from " + schema_name + ".mut_kharedi_buyer_khata where "
           + " ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and seller_khata_no='" + Convert.ToString(dr["khata_no"]) + "')  and marked<>'Y'", ref dbCommand);

                    if (ds_buyer_khatedar != null)
                    {
                        count = ds_buyer_khatedar.Tables[0].Rows.Count; //objclscommonfunedit.funReturnSingleValueInt(schema_name + ".mut_kharedi_buyer_khata", "count(distinct khata_no)", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and seller_khata_no='" + Convert.ToString(dr["khata_no"]) + "'", "", ref dbCommand);

                        foreach (DataRow dr2 in ds_buyer_khatedar.Tables[0].Rows)
                        {
                            if (count > 1)
                            {
                                InsertFarmidRecordInHistory(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr["khata_no"]), ref dbCommand);
                                InsertFarmidRecordInHistory(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr2["khata_no"]), ref dbCommand);

                                objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);
                                objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr2["khata_no"]) + "'", ref dbCommand);

                                farmID = funReturnFarmID_FromBuffer(taluka_code, ccode, ref dbCommand);
                                AssignFarmid(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr2["khata_no"]), farmID, ref dbCommand);
                                setBufferFlag(taluka_code, ccode, farmID, true, ref dbCommand);
                            }
                            else if (count == 1)
                            {
                                farmID = objclscommonfunedit.funReturnSingleValue(schema_name + ".agr_farm_farmer_details", "distinct farmid", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", "", ref dbCommand);
                                InsertFarmidRecordInHistory(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr["khata_no"]), ref dbCommand);
                                InsertFarmidRecordInHistory(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr2["khata_no"]), ref dbCommand);
                                objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);
                                objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr2["khata_no"]) + "'", ref dbCommand);
                                AssignFarmid(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr2["khata_no"]), farmID, ref dbCommand);

                            }
                        }
                    }

                }
            }

        }




        public void MaintainFarmIDs_undefined_share_sale_purchase(string schema_name, string taluka_code, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, ref DbCommand dbCommand)
        {

            string farmID = "";
            //sellers where khata numbers are not changed
            DataSet ds_seller = objclscommonfunedit.funReturnDataSet("", "(select  distinct khata_no from " + schema_name + ".mut_kharedi_seller_khata "
            + " where  ccode='" + ccode + "' and mut_no=" + mut_no + " and "
            + " pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' "
            + " and pin7='" + pin7 + "'  and pin8='" + pin8 + "')", ref dbCommand);

            if (ds_seller != null)
            {
                int cnt = 0;
                foreach (DataRow dr in ds_seller.Tables[0].Rows)
                {
                    cnt = objclscommonfunedit.funReturnSingleValueInt(schema_name + ".form7_khata", "count(distinct khata_no)", "ccode='" + ccode + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", "", ref dbCommand);
                    if (cnt != 0)
                    {
                        farmID = objclscommonfunedit.funReturnSingleValue(schema_name + ".agr_farm_farmer_details", "distinct farmid", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", "", ref dbCommand);

                        objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);
                        AssignFarmid(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr["khata_no"]), farmID, ref dbCommand);

                    }

                }
            }

            //sellers where khata numbers are changed so geeting these new khatas using buyer name and mut_no
            DataSet ds_buyer = objclscommonfunedit.funReturnDataSet("", "select  distinct a.khata_no,b.seller_khata_no from " + schema_name + ".form7_khata as a join (select ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,seller_khata_no,replace(unnest(string_to_array(fname,',')),'#','') as name "
                        + " from " + schema_name + ".mut_kharedi_buyer_khata where ccode='" + ccode + "' and mut_no=" + mut_no + " and  pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and mname='-' and lname='-' "
                        + " union select ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no,seller_khata_no, fname||mname||lname||topan_name as name from " + schema_name + ".mut_kharedi_buyer_khata where "
                        + " ccode='" + ccode + "' and mut_no=" + mut_no + " and  pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and mname<>'-' and lname<>'-') as b on "
                        + " a.fname||a.mname||a.lname||a.topan_name=b.name and a.mut_no=b.mut_no "
                        + " where  a.ccode='" + ccode + "' and a.mut_no=" + mut_no + " and  a.pin='" + pin + "' and a.pin1='" + pin1 + "' and a.pin2='" + pin2 + "' and a.pin3='" + pin3 + "' and a.pin4='" + pin4 + "' and a.pin5='" + pin5
                        + "'  and a.pin6='" + pin6 + "' and a.pin7='" + pin7 + "'  and a.pin8='" + pin8 + "'  and a.marked<>'Y'", ref dbCommand);

            if (ds_buyer != null)
            {
                foreach (DataRow dr in ds_buyer.Tables[0].Rows)
                {
                    farmID = objclscommonfunedit.funReturnSingleValue(schema_name + ".agr_farm_farmer_details", "distinct farmid", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'", "", ref dbCommand);
                    objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'", ref dbCommand);
                    AssignFarmid(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr["khata_no"]), farmID, ref dbCommand);
                }

            }

        }



   


        public void MaintainFarmIDs_waras_types(string schema_name, string taluka_code, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no, ref DbCommand dbCommand)
        {

            string farmID = "";
          
            DataSet ds_seller = objclscommonfunedit.funReturnDataSet("", "(select  distinct seller_khata_no as khata_no from " + schema_name + ".mut_kharedi_seller "
            + " where  ccode='" + ccode + "' and mut_no=" + mut_no + " and "
            + " pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' "
            + " and pin7='" + pin7 + "'  and pin8='" + pin8 + "')", ref dbCommand);

            if (ds_seller != null && ds_seller.Tables[0].Rows.Count>0)
            {
                int cnt = 0;
                foreach (DataRow dr in ds_seller.Tables[0].Rows)
                {
                    cnt = objclscommonfunedit.funReturnSingleValueInt(schema_name + ".form7_khata", "count(distinct khata_no)", "ccode='" + ccode + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y'", "", ref dbCommand);
                   
                    //sellers where khata numbers are not changed
                    if (cnt != 0)
                    {
                        farmID = objclscommonfunedit.funReturnSingleValue(schema_name + ".agr_farm_farmer_details", "distinct farmid", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", "", ref dbCommand);

                        objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);
                        AssignFarmid(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr["khata_no"]), farmID, ref dbCommand);

                    }
                    else
                    {

                        //sellers where khata numbers are changed so getting these new khatas using buyer name and mut_no
                        DataSet ds_buyer = objclscommonfunedit.funReturnDataSet("", "select  distinct a.khata_no from " + schema_name + ".form7_khata as a join (select ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,fname,mname,lname,topan_name "
                                    + " from " + schema_name + ".mut_kharedi_buyer where ccode='" + ccode + "' and mut_no=" + mut_no + " and  pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "'"
                                    + ") as b on  a.fname||a.mname||a.lname||a.topan_name=b.fname||b.mname||b.lname||b.topan_name and a.mut_no=b.mut_no "
                                    + " where  a.ccode='" + ccode + "' and a.mut_no=" + mut_no + " and  a.pin='" + pin + "' and a.pin1='" + pin1 + "' and a.pin2='" + pin2 + "' and a.pin3='" + pin3 + "' and a.pin4='" + pin4 + "' and a.pin5='" + pin5
                                    + "'  and a.pin6='" + pin6 + "' and a.pin7='" + pin7 + "'  and a.pin8='" + pin8 + "'  and a.marked<>'Y'", ref dbCommand);

                        if (ds_buyer != null)
                        {
                            foreach (DataRow dr2 in ds_buyer.Tables[0].Rows)
                            {
                                farmID = objclscommonfunedit.funReturnSingleValue(schema_name + ".agr_farm_farmer_details", "distinct farmid", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", "", ref dbCommand);
                                objclscommonfunedit.funDeleteRecord(schema_name + ".agr_farm_farmer_details", "ccode='" + ccode + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "'  and pin3='" + pin3 + "'  and pin4='" + pin4 + "'  and pin5='" + pin5 + "'  and pin6='" + pin6 + "' and pin7='" + pin7 + "'  and pin8='" + pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "'", ref dbCommand);
                                AssignFarmid(schema_name, ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, Convert.ToString(dr2["khata_no"]), farmID, ref dbCommand);
                            }

                        }
                    }

                }
            }
          

        }



        public string funReturnFarmID_FromBuffer(string taluka_code, string ccode, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = "begin ;  select  farmid from rcis_uni.form7_khata_farmid_buffer  Where taluka_code=@taluka_code and ccode=@ccode and is_used=false limit 1 for update NOWAIT;";
            dbCommand.CommandType = CommandType.Text;
            this.SetInParameter(dbCommand, "@taluka_code", DbType.String, taluka_code);
            this.SetInParameter(dbCommand, "@ccode", DbType.String, ccode);
            string k = Convert.ToString(dbCommand.ExecuteScalar());
            dbCommand.Parameters.Clear();
            return k;
        }

        public void setBufferFlag(string taluka_code, string ccode, string farmID, bool isUsed, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = " update   rcis_uni.form7_khata_farmid_buffer set is_used=@IsUsed Where taluka_code=@taluka_code and ccode=@ccode and farmid=@FarmID; commit;";
            dbCommand.CommandType = CommandType.Text;
            this.SetInParameter(dbCommand, "@taluka_code", DbType.String, taluka_code);
            this.SetInParameter(dbCommand, "@ccode", DbType.String, ccode);
            this.SetInParameter(dbCommand, "@FarmID", DbType.Int64, Convert.ToInt64(farmID));
            this.SetInParameter(dbCommand, "@IsUsed", DbType.Boolean, isUsed);
            dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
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
    }
}
