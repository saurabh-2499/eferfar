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
  public  class clsNewCommonsp
    {
         clsUser objUser = new clsUser();
         clsCommonFunc func;
         public clsNewCommonsp(clsUser _objUser)
        {
            objUser = _objUser;
           clsCommonFunc func = new clsCommonFunc(objUser);
        }



        

         public DataSet funSetGridListSurveyNoByPin(string DistrictCode, string SchemaName, ref GridView gdv, string ccode, string survey_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_survey_no_by_pin", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@pin", DbType.String, survey_no);
             DataSet set = dbHandler.FillDataset(command);
             gdv.DataSource = set.Tables[0].DefaultView;
             gdv.DataBind();
             return set;
         }

         public DataSet funSetGridListSurveyNoByKhataNo(string DistrictCode, string SchemaName, ref GridView gdv, string ccode, string khata_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_survey_no_by_khata_no", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@khata_no", DbType.String, khata_no);
             DataSet set = dbHandler.FillDataset(command);
             gdv.DataSource = set.Tables[0].DefaultView;
             gdv.DataBind();
             return set;
         }

         public DataSet funSetGridListSurveyNoByFname(string DistrictCode, string SchemaName, ref GridView gdv, string ccode, string fname)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_survey_no_by_fname", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@fname", DbType.String, fname);
             DataSet set = dbHandler.FillDataset(command);
             gdv.DataSource = set.Tables[0].DefaultView;
             gdv.DataBind();
             return set;
         }

         public DataSet funSetGridListSurveyNoByMname(string DistrictCode, string SchemaName, ref GridView gdv, string ccode, string mname)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_survey_no_by_mname", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@mname", DbType.String, mname);
             DataSet set = dbHandler.FillDataset(command);
             gdv.DataSource = set.Tables[0].DefaultView;
             gdv.DataBind();
             return set;
         }

         public DataSet funSetGridListSurveyNoByLname(string DistrictCode, string SchemaName, ref GridView gdv, string ccode, string lname)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_survey_no_by_lname", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@lname", DbType.String, lname);
             DataSet set = dbHandler.FillDataset(command);
             gdv.DataSource = set.Tables[0].DefaultView;
             gdv.DataBind();
             return set;
         }

         public DataSet fun_select_form7_area_by_ccode(string DistrictCode, string SchemaName, string ccode)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_area_by_ccode", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);          
             DataSet set = dbHandler.FillDataset(command);          
             return set;
         }
        public DataSet fun_select_form7_area_by_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_area_by_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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

        public DataSet fun_select_form7_khata_by_ccode(string DistrictCode, string SchemaName, string ccode)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_by_ccode", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_khata_by_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_by_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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
        public DataSet fun_select_form7_khata_by_survey_no_khata_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, string khata_no)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_by_survey_no_khata_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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

        public DataSet fun_select_form7_khata_with_khata_type_by_survey_no_khata_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, string khata_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_with_khata_type_by_survey_no_khata_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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
        public DataSet fun_select_form7_khata_by_khata_no(string DistrictCode, string SchemaName, string ccode,string khata_no)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_by_khata_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@khata_no", DbType.String, khata_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_khata_with_khata_type_by_khata_no(string DistrictCode, string SchemaName, string ccode, string khata_no)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_with_khata_type_by_khata_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@khata_no", DbType.String, khata_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_khata_by_survey_no_khata_no_name(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, string khata_no, string fname, string mname, string lname, string topan_name)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_by_survey_no_khata_no_name", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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
            dbHandler.SetInParameter(command, "@fname", DbType.String, fname);
            dbHandler.SetInParameter(command, "@mname", DbType.String, mname);
            dbHandler.SetInParameter(command, "@lname", DbType.String, lname);
            dbHandler.SetInParameter(command, "@topan_name", DbType.String, topan_name);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_khata_with_khata_type_by_surveyno_khata_no_name(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, string khata_no, string fname, string mname, string lname, string topan_name)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_with_khata_type_by_surveyno_khata_no_name", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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
            dbHandler.SetInParameter(command, "@fname", DbType.String, fname);
            dbHandler.SetInParameter(command, "@mname", DbType.String, mname);
            dbHandler.SetInParameter(command, "@lname", DbType.String, lname);
            dbHandler.SetInParameter(command, "@topan_name", DbType.String, topan_name);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_khata_by_khata_no_name(string DistrictCode, string SchemaName, string ccode, string khata_no, string fname, string mname, string lname, string topan_name)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_by_khata_no_name", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@khata_no", DbType.String, khata_no);
            dbHandler.SetInParameter(command, "@fname", DbType.String, fname);
            dbHandler.SetInParameter(command, "@mname", DbType.String, mname);
            dbHandler.SetInParameter(command, "@lname", DbType.String, lname);
            dbHandler.SetInParameter(command, "@topan_name", DbType.String, topan_name);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_khata_with_khata_type_by_khata_no_name(string DistrictCode, string SchemaName, string ccode, string khata_no, string fname, string mname, string lname, string topan_name)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_with_khata_type_by_khata_no_name", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@khata_no", DbType.String, khata_no);
            dbHandler.SetInParameter(command, "@fname", DbType.String, fname);
            dbHandler.SetInParameter(command, "@mname", DbType.String, mname);
            dbHandler.SetInParameter(command, "@lname", DbType.String, lname);
            dbHandler.SetInParameter(command, "@topan_name", DbType.String, topan_name);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_khata_area_by_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_area_by_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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

        public DataSet fun_select_form7_khata_area_by_survey_no_khata_no (string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, string khata_no)
        {
            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_area_by_survey_no_khata_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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

        public DataSet fun_select_form7_khata_area_by_khata_no(string DistrictCode, string SchemaName, string ccode, string khata_no)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_area_by_khata_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@khata_no", DbType.String, khata_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_select_form7_khata_with_khata_type_by_ccode(string DistrictCode, string SchemaName, string ccode)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_with_khata_type_by_ccode", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_khata_with_khata_type_by_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_khata_with_khata_type_by_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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

        public DataSet fun_select_form7_orights_by_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_orights_by_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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

        public DataSet fun_select_form7_orights_by_survey_no_mut_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8,int mut_no)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_orights_by_survey_no_mut_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@pin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@pin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@pin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@pin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@pin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@pin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@pin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@pin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@pin8", DbType.String, pin8);
            dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_orights_by_mut_no(string DistrictCode, string SchemaName, string ccode, int mut_no)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_orights_by_mut_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_mut_no_by_survey_no(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_mut_no_by_survey_no", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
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

        public DataSet fun_select_form7_mut_no_by_surveyno_mutno(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, int mut_no)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_mut_no_by_surveyno_mutno", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@pin", DbType.String, pin);
            dbHandler.SetInParameter(command, "@pin1", DbType.String, pin1);
            dbHandler.SetInParameter(command, "@pin2", DbType.String, pin2);
            dbHandler.SetInParameter(command, "@pin3", DbType.String, pin3);
            dbHandler.SetInParameter(command, "@pin4", DbType.String, pin4);
            dbHandler.SetInParameter(command, "@pin5", DbType.String, pin5);
            dbHandler.SetInParameter(command, "@pin6", DbType.String, pin6);
            dbHandler.SetInParameter(command, "@pin7", DbType.String, pin7);
            dbHandler.SetInParameter(command, "@pin8", DbType.String, pin8);
            dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_form7_mut_no_by_mutno(string DistrictCode, string SchemaName, string ccode, int mut_no)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_form7_mut_no_by_mutno", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

        public DataSet fun_select_m_village_census_by_ccode(string DistrictCode, string SchemaName, string ccode)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_village_census_by_ccode", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }
        public DataSet fun_select_m_officermast_by_ccode(string DistrictCode, string SchemaName, string ccode)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_officermast_by_ccode", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

         public DataSet fun_select_m_officermast_by_username(string DistrictCode, string SchemaName, string user_name)
        {

            objUser.district_code = objUser.district_code + "R";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            objUser.district_code = objUser.district_code.Replace("R", "");
            DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_officermast_by_username", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@username", DbType.String, user_name);
            DataSet set = dbHandler.FillDataset(command);
            return set;
        }

         public DataSet fun_select_m_village_census_and_m_officermast(string DistrictCode, string SchemaName, string user_name)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_officermast_by_username", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@username", DbType.String, user_name);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_m_checklist_by_mut_type(string DistrictCode, string SchemaName, int mut_type)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_checklist_by_mut_type", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@mut_type", DbType.Int32, mut_type);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_m_khata_type_by_khata_type(string DistrictCode, string SchemaName, int khata_type)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_khata_type_by_khata_type", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@khata_type", DbType.Int32, khata_type);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_m_mut_name_by_mut_type(string DistrictCode, string SchemaName, int mut_type)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_mut_name_by_mut_type", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@mut_type", DbType.Int32, mut_type);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_other_rights_code(string DistrictCode, string SchemaName, int other_rights_code)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_other_rights_code", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@other_rights_code", DbType.Int32, other_rights_code);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_other_rights_sub_code(string DistrictCode, string SchemaName, int other_rights_code, int other_rights_sub_code)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_other_rights_sub_code", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@other_rights_code", DbType.Int32, other_rights_code);
             dbHandler.SetInParameter(command, "@other_rights_sub_code", DbType.Int32, other_rights_sub_code);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_m_tenure_restriction(string DistrictCode, string SchemaName, int tenure_code)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_tenure_restriction", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@tenure_code", DbType.Int32, tenure_code);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }
         public DataSet fun_select_m_tenure(string DistrictCode, string SchemaName, int tenure_code)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_tenure", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@tenure_code", DbType.Int32, tenure_code);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_m_tenure_sub(string DistrictCode, string SchemaName, int tenure_code, int tenure_sub_code)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_tenure_sub", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@tenure_code", DbType.Int32, tenure_code);
             dbHandler.SetInParameter(command, "@tenure_sub_code", DbType.Int32, tenure_sub_code);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_m_village_census_check_by_cccode(string DistrictCode, string SchemaName, string ccode)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_m_village_census_check_by_cccode", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_mutregister(string DistrictCode, string SchemaName, string ccode, int mut_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_mutregister", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_mut_kharedi(string DistrictCode, string SchemaName, string ccode, int mut_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_mut_kharedi", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }

         public DataSet fun_select_mut_kharedi_seller(string DistrictCode, string SchemaName, string ccode, int mut_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_mut_kharedi_seller", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }
         public DataSet fun_select_mut_kharedi_seller_khata(string DistrictCode, string SchemaName, string ccode, int mut_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_mut_kharedi_seller_khata", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }
         public DataSet fun_select_mut_kharedi_buyer(string DistrictCode, string SchemaName, string ccode, int mut_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_mut_kharedi_buyer", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }
         public DataSet fun_select_mut_kharedi_buyer_khata(string DistrictCode, string SchemaName, string ccode, int mut_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_mut_kharedi_buyer_khata", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }
         public DataSet fun_select_mut_deal(string DistrictCode, string SchemaName, string ccode, int mut_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_mut_deal", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@mut_no", DbType.Int32, mut_no);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }
         public DataSet fun_select_kharedar_by_khata_no(string DistrictCode, string SchemaName, string ccode, string khata_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_mut_deal", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@khata_no", DbType.String, khata_no);
             DataSet set = dbHandler.FillDataset(command);
             return set;
         }
         public void fun_get_kharedar_for_hakkasod_by_khata_no(string DistrictCode, string SchemaName, ref DropDownList ddl, string ccode, string khata_no)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_kharedar_for_hakkasod_by_khata_no", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@khata_no", DbType.String, khata_no);
             DataSet set = dbHandler.FillDataset(command);

             ddl.DataSource = set.Tables[0].DefaultView;
             ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
             ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
             ddl.DataBind();
             ddl.Items.Insert(0, "--निवडा--");
                       
         }
         public void fun_get_kharedar_for_hakkasod_by_fname_or_lname(string DistrictCode, string SchemaName, ref DropDownList ddl, string ccode, string name)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_kharedar_for_hakkasod_by_fname_or_lname", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@name", DbType.String, name);         
             DataSet set = dbHandler.FillDataset(command);
             ddl.DataSource = set.Tables[0].DefaultView;
             ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
             ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
             ddl.DataBind();
             ddl.Items.Insert(0, "--निवडा--");
         }
         public DataSet fun_get_khata_no_survey_no_by_fullname(string DistrictCode, string SchemaName, ref GridView gdv, string ccode, string name)
         {

             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_khata_no_survey_no_by_fullname", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             dbHandler.SetInParameter(command, "@name", DbType.String, name);
             DataSet set = dbHandler.FillDataset(command);
             gdv.DataSource = set.Tables[0].DefaultView;
             gdv.DataBind();
             return set;
         }
         public string fun_select_username_by_usertype(string DistrictCode, string SchemaName, string ccode)
         {
             objUser.district_code = objUser.district_code + "R";
             DataBaseHandler dbHandler = new DataBaseHandler(objUser);
             objUser.district_code = objUser.district_code.Replace("R", "");
             DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_select_username_by_usertype", CommandType.StoredProcedure);
             dbHandler.SetInParameter(command, "@ccode", DbType.String, ccode);
             DataSet set = dbHandler.FillDataset(command);
             return dbHandler.ExecuteScalarstring(command);
         }
             public void funtblMutvarRgister_verify(string DistrictCode, string SchemaName, string loginid, string ccode, string mutno, string ss, string mutType, string mutName, string fname, string mname, string lname, DataTable NewVarsTable, DataTable PinTable, string refno, DateTime date1, DateTime date2, string mutdate1, string mutdate2, string deal, DataTable DataTblhak, ref Label lblMessage)
             {
             try
             {
                 /***Updated Mutno*/
                 //string login_id = objclscommonedit.funReturnSingleValue(DataBaseName, SchemaName + ".m_officermast", "username", "ccode='" + ccode + "' and user_type='1'", "");
                string login_id=    this.fun_select_username_by_usertype(DistrictCode, SchemaName, ccode);
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                 string sqlCommand = "";


                 if (mutType == "15" || mutType == "28" || mutType == "33")
                 {
                     refno = "0";
                 }
                 int intmut_register=0,intmut_kharedi = 0, intmut_kharedi_seller = 0, intmut_kharedi_buyer = 0;
                 string table_name = "verify_mutregister";
                 string col_name = "", col_value = "";
               
                 //col_name = "ccode,mut_no,mut_date,mut_info_date,mut_type,mut_name,talathi_id,ref_no1,ref_no2,ref_date1,ref_date2,amount,mut_status_code";
                 //col_name = "ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date,talathi_id, mut_status_code, table_name, ref_no1, ref_no2, ref_date1,ref_date2, amount";
                 //col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + func.ConvertDateToMMddyyyyFormat(mutdate1) + "','" + func.ConvertDateToMMddyyyyFormat(mutdate2) + "'," + Convert.ToInt32(mutType) + ",'" + Convert.ToString(mutName) + "','" + Convert.ToString(loginid);
                 //col_value += "'," + refno + "," + Convert.ToString("''") + ",'" + func.ConvertDateToMMddyyyyFormat(date1.ToShortDateString()) + "','" + func.ConvertDateToMMddyyyyFormat(date2.ToShortDateString()) + "'," + Convert.ToDecimal(0.0) + ",1";

              

                // DataBaseHandler dbHandler = new DataBaseHandler(objUser);
               //  DbCommand dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_verify_mutregister", CommandType.StoredProcedure); 

                 DbCommand dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_verify_mutregister", CommandType.StoredProcedure); 
                 dbHandler.SetInParameter(dbcommand, "@ccode", DbType.String, Convert.ToString(ccode));
                 dbHandler.SetInParameter(dbcommand, "@mut_no", DbType.Int32, Convert.ToInt32(mutno));
                 dbHandler.SetInParameter(dbcommand, "@mut_date", DbType.Date, Convert.ToDateTime(mutdate1).Date);
                 dbHandler.SetInParameter(dbcommand, "@mut_type", DbType.Int32, Convert.ToInt32(mutType));
                 dbHandler.SetInParameter(dbcommand, "@mut_name", DbType.String, Convert.ToString(mutName));
                 dbHandler.SetInParameter(dbcommand, "@mut_info_date", DbType.Date, Convert.ToDateTime(mutdate2).Date);
                 dbHandler.SetInParameter(dbcommand, "@talathi_id", DbType.String, Convert.ToString(loginid));
                 dbHandler.SetInParameter(dbcommand, "@mut_status_code", DbType.Int32, 1);
                 dbHandler.SetInParameter(dbcommand, "@table_name", DbType.String, "Talathi");
                 dbHandler.SetInParameter(dbcommand, "@ref_no1", DbType.String, Convert.ToString(refno));
                 dbHandler.SetInParameter(dbcommand, "@ref_no2", DbType.String, Convert.ToString(""));
                 dbHandler.SetInParameter(dbcommand, "@ref_date1", DbType.Date, Convert.ToDateTime(date1).Date);
                 dbHandler.SetInParameter(dbcommand, "@ref_date2", DbType.Date, Convert.ToDateTime(date2).Date);
                 dbHandler.SetInParameter(dbcommand, "@amount", DbType.Decimal, 0.0);


                 //intmut_register = dbcommand.ExecuteNonQuery();
                 intmut_register = dbHandler.ExecuteNonQuery(dbcommand);
                 


                 int i = 0;

                 foreach (DataRow dr in PinTable.Rows)
                 {
                     if (i == 0)
                     {
                        // col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3,remark";
                        // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                        // col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 64 + ",'Itar-M'";
                       //  string table_name1 = "verify_mut_kharedi";

                         dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_verify_mut_kharedi", CommandType.StoredProcedure);
                         dbHandler.SetInParameter(dbcommand, "@ccode", DbType.String, Convert.ToString(ccode));
                         dbHandler.SetInParameter(dbcommand, "@mut_no", DbType.Int32, Convert.ToInt32(mutno));
                         dbHandler.SetInParameter(dbcommand, "@pin", DbType.String, Convert.ToString(dr[0]));
                         dbHandler.SetInParameter(dbcommand, "@pin1", DbType.String, Convert.ToString(dr[1]));
                         dbHandler.SetInParameter(dbcommand, "@pin2", DbType.String, Convert.ToString(dr[2]));
                         dbHandler.SetInParameter(dbcommand, "@pin3", DbType.String, Convert.ToString(dr[3]));
                         dbHandler.SetInParameter(dbcommand, "@pin4", DbType.String, Convert.ToString(dr[4]));
                         dbHandler.SetInParameter(dbcommand, "@pin5", DbType.String, Convert.ToString(dr[5]));
                         dbHandler.SetInParameter(dbcommand, "@pin6", DbType.String, Convert.ToString(dr[6]));
                         dbHandler.SetInParameter(dbcommand, "@pin7", DbType.String, Convert.ToString(dr[7]));
                         dbHandler.SetInParameter(dbcommand, "@pin8", DbType.String, Convert.ToString(dr[8]));
                         dbHandler.SetInParameter(dbcommand, "@or_code3", DbType.Int32, "64");
                         dbHandler.SetInParameter(dbcommand, "@remark", DbType.String, "Itar-M");
                         //intmut_kharedi = dbcommand.ExecuteNonQuery();
                         intmut_kharedi = dbHandler.ExecuteNonQuery(dbcommand);
                 
                         i++;

                     }
                     else
                     {
                        // col_name = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code3";
                        // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr[0]) + "','" + Convert.ToString(dr[1]) + "','" + Convert.ToString(dr[2]);
                        // col_value += "','" + Convert.ToString(dr[3]) + "','" + Convert.ToString(dr[4]) + "','" + Convert.ToString(dr[5]) + "','" + Convert.ToString(dr[6]) + "','" + Convert.ToString(dr[7]) + "','" + Convert.ToString(dr[8]) + "'," + 64;
                         //string table_name1 = "verify_mut_kharedi";

                         dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_verify_mut_kharedi", CommandType.StoredProcedure);
                         dbHandler.SetInParameter(dbcommand, "@ccode", DbType.String, Convert.ToString(ccode));
                         dbHandler.SetInParameter(dbcommand, "@mut_no", DbType.Int32, Convert.ToInt32(mutno));
                         dbHandler.SetInParameter(dbcommand, "@pin", DbType.String, Convert.ToString(dr[0]));
                         dbHandler.SetInParameter(dbcommand, "@pin1", DbType.String, Convert.ToString(dr[1]));
                         dbHandler.SetInParameter(dbcommand, "@pin2", DbType.String, Convert.ToString(dr[2]));
                         dbHandler.SetInParameter(dbcommand, "@pin3", DbType.String, Convert.ToString(dr[3]));
                         dbHandler.SetInParameter(dbcommand, "@pin4", DbType.String, Convert.ToString(dr[4]));
                         dbHandler.SetInParameter(dbcommand, "@pin5", DbType.String, Convert.ToString(dr[5]));
                         dbHandler.SetInParameter(dbcommand, "@pin6", DbType.String, Convert.ToString(dr[6]));
                         dbHandler.SetInParameter(dbcommand, "@pin7", DbType.String, Convert.ToString(dr[7]));
                         dbHandler.SetInParameter(dbcommand, "@pin8", DbType.String, Convert.ToString(dr[8]));
                         dbHandler.SetInParameter(dbcommand, "@or_code3", DbType.Int32, 64);
                         dbHandler.SetInParameter(dbcommand, "@remark", DbType.String, "");
                         //intmut_kharedi = dbcommand.ExecuteNonQuery();
                         intmut_kharedi = dbHandler.ExecuteNonQuery(dbcommand);
                         i++;
                     }
                 }


                 foreach (DataRow dr in PinTable.Rows)
                 {
                     //col_name = "ccode,mut_no,fname,mname,lname,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,seller_khata_no,seller_usrno,seller_name";
                    // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr["name"]) + "','','','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]);
                    // col_value += "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(dr["khata_no"]) + "',64,'YES'";
                    // string table_name2 = "verify_mut_kharedi_seller";

                     dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_verify_mut_kharedi_seller", CommandType.StoredProcedure);
                     dbHandler.SetInParameter(dbcommand, "@ccode", DbType.String, Convert.ToString(ccode));
                     dbHandler.SetInParameter(dbcommand, "@mut_no", DbType.Int32, Convert.ToInt32(mutno));
                     dbHandler.SetInParameter(dbcommand, "@seller_name", DbType.String, "YES");
                     dbHandler.SetInParameter(dbcommand, "@seller_khata_no", DbType.String, Convert.ToString(dr["khata_no"]));
                     dbHandler.SetInParameter(dbcommand, "@seller_usrno", DbType.Decimal, 64);
                     dbHandler.SetInParameter(dbcommand, "@fname", DbType.String, Convert.ToString(dr["name"]));
                     dbHandler.SetInParameter(dbcommand, "@mname", DbType.String, "");
                     dbHandler.SetInParameter(dbcommand, "@lname", DbType.String, "");             
                     dbHandler.SetInParameter(dbcommand, "@pin", DbType.String, Convert.ToString(dr["pin"]));
                     dbHandler.SetInParameter(dbcommand, "@pin1", DbType.String, Convert.ToString(dr["pin1"]));
                     dbHandler.SetInParameter(dbcommand, "@pin2", DbType.String, Convert.ToString(dr["pin2"]));
                     dbHandler.SetInParameter(dbcommand, "@pin3", DbType.String, Convert.ToString(dr["pin3"]));
                     dbHandler.SetInParameter(dbcommand, "@pin4", DbType.String, Convert.ToString(dr["pin4"]));
                     dbHandler.SetInParameter(dbcommand, "@pin5", DbType.String, Convert.ToString(dr["pin5"]));
                     dbHandler.SetInParameter(dbcommand, "@pin6", DbType.String, Convert.ToString(dr["pin6"]));
                     dbHandler.SetInParameter(dbcommand, "@pin7", DbType.String, Convert.ToString(dr["pin7"]));
                     dbHandler.SetInParameter(dbcommand, "@pin8", DbType.String, Convert.ToString(dr["pin8"]));

                     //intmut_kharedi_seller = dbcommand.ExecuteNonQuery();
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
                        // col_name = "ccode,mut_no,fname,mname,lname,topan_name,buyer_age,buyer_relation,buyer_apk,usrno,buyer_doc_type1,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8";
                        // col_value = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(dr["fname"]) + "','" + Convert.ToString(dr["mname"]) + "','" + dr["lname"].ToString() + "','" + dr["topan_name"].ToString() + "'," + buyerage + ",'" + dr["buyer_relation"].ToString() + "','" + dr["buyer_apk"].ToString();
                         //col_value += "'," + Convert.ToString(dr["usrno"]) + "," + 64 + ",'" + Convert.ToString(drpin[0]) + "','" + Convert.ToString(drpin[1]) + "','" + Convert.ToString(drpin[2]) + "','" + Convert.ToString(drpin[3]) + "','" + Convert.ToString(drpin[4]) + "','" + Convert.ToString(drpin[5]) + "','" + Convert.ToString(drpin[6]) + "','" + Convert.ToString(drpin[7]) + "','" + Convert.ToString(drpin[8]) + "'";
                         string table_name3 = "verify_mut_kharedi_buyer";

                         dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_verify_mut_kharedi_buyer", CommandType.StoredProcedure);
                         dbHandler.SetInParameter(dbcommand, "@ccode", DbType.String, Convert.ToString(ccode));
                         dbHandler.SetInParameter(dbcommand, "@mut_no", DbType.Int32, Convert.ToInt32(mutno));
                         dbHandler.SetInParameter(dbcommand, "@buyer_age", DbType.Int32,buyerage);
                         dbHandler.SetInParameter(dbcommand, "@buyer_relation", DbType.String, Convert.ToString(dr["buyer_relation"]));
                         dbHandler.SetInParameter(dbcommand, "@buyer_apk", DbType.String, Convert.ToString(dr["buyer_apk"]));
                         dbHandler.SetInParameter(dbcommand, "@buyer_doc_type1", DbType.Int32, 64);
                         //dbHandler.SetInParameter(dbcommand, "@address", DbType.String, "");
                         dbHandler.SetInParameter(dbcommand, "@fname", DbType.String, Convert.ToString(dr["fname"]));
                         dbHandler.SetInParameter(dbcommand, "@mname", DbType.String, Convert.ToString(dr["mname"]));
                         dbHandler.SetInParameter(dbcommand, "@lname", DbType.String, Convert.ToString(dr["lname"]));
                         dbHandler.SetInParameter(dbcommand, "@topan_name", DbType.String, Convert.ToString(dr["topan_name"]));
                         dbHandler.SetInParameter(dbcommand, "@usrno", DbType.Int32, Convert.ToInt32(dr["usrno"]));
                         //dbHandler.SetInParameter(dbcommand, "@khata_no", DbType.String,"");
                         dbHandler.SetInParameter(dbcommand, "@pin", DbType.String, Convert.ToString(drpin[0]));
                         dbHandler.SetInParameter(dbcommand, "@pin1", DbType.String, Convert.ToString(drpin[1]));
                         dbHandler.SetInParameter(dbcommand, "@pin2", DbType.String, Convert.ToString(drpin[2]));
                         dbHandler.SetInParameter(dbcommand, "@pin3", DbType.String, Convert.ToString(drpin[3]));
                         dbHandler.SetInParameter(dbcommand, "@pin4", DbType.String, Convert.ToString(drpin[4]));
                         dbHandler.SetInParameter(dbcommand, "@pin5", DbType.String, Convert.ToString(drpin[5]));
                         dbHandler.SetInParameter(dbcommand, "@pin6", DbType.String, Convert.ToString(drpin[6]));
                         dbHandler.SetInParameter(dbcommand, "@pin7", DbType.String, Convert.ToString(drpin[7]));
                         dbHandler.SetInParameter(dbcommand, "@pin8", DbType.String, Convert.ToString(drpin[8]));

                         //intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
                         intmut_kharedi_buyer = dbHandler.ExecuteNonQuery(dbcommand);
                     }
                 }



                 if (deal != " ")
                 {
                     foreach (DataRow row in PinTable.Rows)
                     {


                        // string str3 = "ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,deal_text";

                       //  string str4 = "'" + Convert.ToString(ccode) + "'," + Convert.ToInt32(mutno) + ",'" + Convert.ToString(row["pin"]) + "','" + Convert.ToString(row["pin1"]) + "','" + Convert.ToString(row["pin2"]) + "','" + Convert.ToString(row["pin3"]) + "','" + Convert.ToString(row["pin4"]) + "','" + Convert.ToString(row["pin5"]) + "',";
                       //  str4 += "'" + Convert.ToString(row["pin6"]) + "','" + Convert.ToString(row["pin7"]) + "','" + Convert.ToString(row["pin8"]) + "','" + deal + "'";

                         string str5 = "verify_mut_deal";
                       
                          dbcommand = dbHandler.SetCommandText(SchemaName + ".sp_insert_verify_mut_deal", CommandType.StoredProcedure);
                         dbHandler.SetInParameter(dbcommand, "@ccode", DbType.String, Convert.ToString(ccode));
                         dbHandler.SetInParameter(dbcommand, "@pin", DbType.String, Convert.ToString(row["pin"]));
                         dbHandler.SetInParameter(dbcommand, "@pin1", DbType.String, Convert.ToString(row["pin1"]));
                         dbHandler.SetInParameter(dbcommand, "@pin2", DbType.String, Convert.ToString(row["pin2"]));
                         dbHandler.SetInParameter(dbcommand, "@pin3", DbType.String, Convert.ToString(row["pin3"]));
                         dbHandler.SetInParameter(dbcommand, "@pin4", DbType.String, Convert.ToString(row["pin4"]));
                         dbHandler.SetInParameter(dbcommand, "@pin5", DbType.String, Convert.ToString(row["pin5"]));
                         dbHandler.SetInParameter(dbcommand, "@pin6", DbType.String, Convert.ToString(row["pin6"]));
                         dbHandler.SetInParameter(dbcommand, "@pin7", DbType.String, Convert.ToString(row["pin7"]));
                         dbHandler.SetInParameter(dbcommand, "@pin8", DbType.String, Convert.ToString(row["pin8"]));
                         dbHandler.SetInParameter(dbcommand, "@mut_no", DbType.Int32, Convert.ToInt32(mutno));

                         dbHandler.SetInParameter(dbcommand, "@deal_text", DbType.String, deal);

                         //dbcommand.ExecuteNonQuery();
                         dbHandler.ExecuteNonQuery(dbcommand);
                     }
                 }



                 if (intmut_register == 0 || intmut_kharedi == 0 || intmut_kharedi_seller == 0 || (intmut_kharedi_buyer == 0 && mutType == "5"))
                 {
                     lblMessage.Text = "माहिती साठवली नाही";//"Record Not Store";
                     return;
                 }

             }
             catch (Exception ex)
             {
                 lblMessage.Text = "समस्या :माहिती साठवली नाही"; //"Error : " + ex.Message;
                  new clsCommonFunctionBoja(objUser).funcRollBackEntry(DistrictCode, SchemaName, ccode, Convert.ToInt32(mutno));
                 throw ex;
             }
         }

             public string funCheckMutationOnSurvey_WithWrongEffects(string DistrictCode, string SchemaName, string ccode, DataTable dt_pins)
             {
                 //string count="";
                 string mutations = "";

                 foreach (DataRow dr in dt_pins.Rows)
                 {

                     DataBaseHandler handler = new DataBaseHandler(objUser);
                     DataSet ds = new DataSet();

                     ds=this.fun_get_wrongEffects_pending_mutations(DistrictCode, SchemaName,ccode,Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                    // string cmdText = "select   distinct  mut_no as pending_mutations from " + schema + ".mut_kharedi_copy where ccode='" + ccode + "' and  pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and  pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "'  and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and wrong_effects=true and mut_no<>0  and mut_no not in ( select mut_no from  " + schema + ".mutregister where  ccode='" + ccode + "' and mut_type in (100,101,102,103,108,109,110,111,112,113,114,115,118,119) )  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8)  in ( select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from  " + schema + ".edit_mut_new_cdm where  ccode='" + ccode + "' )";

                   //  DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                    // DataSet ds = handler.FillDataset(command);
                     if (ds != null && Convert.ToInt32(ds.Tables[0].Rows.Count) > 0)
                     {
                         foreach (DataRow drx in ds.Tables[0].Rows)
                         {
                             mutations += " : फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + "  \\n";
                         }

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

             public DataSet fun_get_wrongEffects_pending_mutations(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
             {
                 objUser.district_code = objUser.district_code + "R";
                 DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                 objUser.district_code = objUser.district_code.Replace("R", "");
                 DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_wrongEffects_pending_mutations", CommandType.StoredProcedure);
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
             public string funReturnget_d3status(string DistrictCode, string SchemaName, string ccode)
             {

                 objUser.district_code = objUser.district_code + "R";
                 DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                 objUser.district_code = objUser.district_code.Replace("R", "");
                 DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_d3status", CommandType.StoredProcedure);
                 dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
                 DataSet set = dbHandler.FillDataset(command);
                 return dbHandler.ExecuteScalarstring(command);
             }

             public DataSet fun_get_MutationOnSurvey_ODU(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
             {
                 objUser.district_code = objUser.district_code + "R";
                 DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                 objUser.district_code = objUser.district_code.Replace("R", "");
                 DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_MutationOnSurvey_ODU", CommandType.StoredProcedure);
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
             public string funCheckMutationOnSurvey_ODU(string DistrictCode, string SchemaName, string ccode, DataTable dt_pins)
             {
                // if (Convert.ToBoolean(objclscommonfunedit.funReturnSingleValue(DBName, schema + ".tblewc_proforma3", "(case when count(*)=1 then true else false end) as d3status ", "ccode ='" + ccode + "'   and  trim(ah1remark)='होय' and trim(ah2remark)='होय' and  	trim(docremark)='होय' and  	trim(prapatr2remark)='होय' ", "")) == true)
                 if (Convert.ToBoolean(this.funReturnget_d3status(DistrictCode,SchemaName,ccode))==true)
                 {
                     return "0";
                 }
                 else
                 {
                     //string count="";
                     string mutations = "";

                     foreach (DataRow dr in dt_pins.Rows)
                     {

                         DataBaseHandler handler = new DataBaseHandler(objUser);
                         DataSet ds = new DataSet();

                         //changed by sonali--27-02-2020
                         ds = this.fun_get_MutationOnSurvey_ODU(DistrictCode, SchemaName,ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));

                         //string cmdText = "select   distinct  b.mut_no as pending_mutations,b.mut_name from " + schema + ".mut_kharedi a, " + schema + ".mutregister b, " + schema + ".mr_sign_data_pending_ferfar c where " +
                         //"((a.ccode = b.ccode and a.ccode = c.ccode and  a.mut_no = b.mut_no and a.mut_no=c.mut_no and a.pin=c.pin and " +
                         //"a.pin1=c.pin1 and a.pin2=c.pin2 and a.pin3=c.pin3 and a.pin4=c.pin4 and a.pin5=c.pin5 and a.pin6=c.pin6 and " +
                         //"a.pin7=c.pin7 and a.pin8=c.pin8 and or_code4 =0 and a.ccode = '" + ccode + "' " +
                         //" and ((or_code3=66 and a.remark='Itar-M') or or_code3<>66) and mut_status_code != 2) or " +
                         //"(a.ccode = b.ccode and a.ccode = c.ccode and a.mut_no = b.mut_no and a.mut_no = c.mut_no  and or_code4 =0 and a.ccode = '" + ccode + "' and  (or_code3=69  or or_code3=70))) and " +
                         //"a.pin='" + Convert.ToString(dr["pin"]) + "' and a.pin1='" + Convert.ToString(dr["pin1"]) + "' and a.pin2='" + Convert.ToString(dr["pin2"]) + "' and  a.pin3='" + Convert.ToString(dr["pin3"]) + "' and a.pin4='" + Convert.ToString(dr["pin4"]) + "'  and a.pin5='" + Convert.ToString(dr["pin5"]) + "' and a.pin6='" + Convert.ToString(dr["pin6"]) + "' and a.pin7='" + Convert.ToString(dr["pin7"]) + "' and a.pin8='" + Convert.ToString(dr["pin8"]) + "'";

                         //DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                         //DataSet ds = handler.FillDataset(command);
                         if (ds != null && Convert.ToInt32(ds.Tables[0].Rows.Count) > 0)
                         {
                             mutations += "\\n ODU : ";
                             foreach (DataRow drx in ds.Tables[0].Rows)
                             {
                                 mutations += " : " + Convert.ToString(drx["mut_name"]) + "-" + " फेरफार क्र. " + Convert.ToString(drx["pending_mutations"]) + "  \\n";
                             }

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
             }


            public DataSet fun_get_Survey_from_tbl_155(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
            {
                objUser.district_code = objUser.district_code + "R";
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                objUser.district_code = objUser.district_code.Replace("R", "");
                DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_Survey_from_tbl_155", CommandType.StoredProcedure);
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

            public DataSet fun_get_MutationOnSurvey_Edit(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
            {
                objUser.district_code = objUser.district_code + "R";
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                objUser.district_code = objUser.district_code.Replace("R", "");
                DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_MutationOnSurvey_Edit", CommandType.StoredProcedure);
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
            public string funCheckMutationOnSurvey_Edit(string DistrictCode, string SchemaName, string ccode, DataTable dt_pins)
            {
               // if (Convert.ToBoolean(objclscommonfunedit.funReturnSingleValue(DBName, schema + ".tblewc_proforma3", "(case when count(*)=1 then true else false end) as d3status ", "ccode ='" + ccode + "'   and  trim(ah1remark)='होय' and trim(ah2remark)='होय' and  	trim(docremark)='होय' and  	trim(prapatr2remark)='होय' ", "")) == true)
                if (Convert.ToBoolean(this.funReturnget_d3status(DistrictCode, SchemaName, ccode)) == true)
                {
                    //string count="";
                    string mutations = "";

                    foreach (DataRow dr in dt_pins.Rows)
                    {

                        DataSet ds = new DataSet();
                        DataSet ds1 = new DataSet();
                        //NpgsqlDataAdapter sqlAdapter = new NpgsqlDataAdapter();
                        ////Query changed on 25-08-2016 as suggested by Archna
                        //string cmdText = "select  distinct  pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mut_name from " + schema + ".tbl_155 where  ccode='" + ccode + "'  " +
                        //" and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' ";

                        //command.CommandText = cmdText;
                        //command.CommandType = CommandType.Text;
                        //sqlAdapter.SelectCommand = (NpgsqlCommand)command;
                        //sqlAdapter.SelectCommand.Connection = (NpgsqlConnection)command.Connection;
                        //sqlAdapter.Fill(ds);

                        ds = this.fun_get_Survey_from_tbl_155(DistrictCode, SchemaName,ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                        if (ds != null && Convert.ToInt32(ds.Tables[0].Rows.Count) > 0)
                        {
                            string survey = Convert.ToString(dr["pin"]) + "/";
                            for (int i = 1; i < 9; i++)
                            {
                                if (Convert.ToString(dr["pin" + i]) != "")
                                {
                                    survey += Convert.ToString(dr["pin" + i]) + "/";
                                }
                            }
                            survey = survey.TrimEnd('/');
                            mutations += "\\n " + Convert.ToString(ds.Tables[0].Rows[0]["mut_name"]) + " : सर्व्हे क्र.-" + survey + ", ";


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
                else
                {
                    //string count="";
                    string mutations = "";

                    foreach (DataRow dr in dt_pins.Rows)
                    {

                        DataSet ds = new DataSet();
                        DataSet ds1 = new DataSet();
                        //NpgsqlDataAdapter sqlAdapter = new NpgsqlDataAdapter();
                        ////Query changed on 25-08-2016 as suggested by Archna
                        //string cmdText = "(select  distinct   edit_mut_no as mut_no from " + schema + ".edit_mut as em where  em.marked_flag='Edit' and em.confirm_flag<>'Confirm' and em.ccode='" + ccode + "'  " +
                        //" and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and edit_mut_no" +
                        //" in (select  distinct  mut_no as edit_mut_no from " + schema + ".mut_kharedi where ccode='" + ccode + "' and  or_code4<>2 and  or_code4<>5 and or_code4<>4 and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' union select 0 ))" +
                        //"union (select  distinct   edit_mut_no as mut_no from " + schema + ".edit_mut_new as em where  em.marked_flag='Edit' and em.confirm_flag<>'Confirm' and em.ccode='" + ccode + "'  " +
                        //" and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and edit_mut_no" +
                        //" in (select  distinct  mut_no as edit_mut_no from " + schema + ".mut_kharedi where ccode='" + ccode + "' and  or_code4<>2 and  or_code4<>5 and or_code4<>4 and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' union select 0 ))";

                        //command.CommandText = cmdText;
                        //command.CommandType = CommandType.Text;
                        //sqlAdapter.SelectCommand = (NpgsqlCommand)command;
                        //sqlAdapter.SelectCommand.Connection = (NpgsqlConnection)command.Connection;
                        //sqlAdapter.Fill(ds);
                        ds = this.fun_get_MutationOnSurvey_Edit(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                        if (ds != null && Convert.ToInt32(ds.Tables[0].Rows.Count) > 0)
                        {
                            string survey = Convert.ToString(dr["pin"]) + "/";
                            for (int i = 1; i < 9; i++)
                            {
                                if (Convert.ToString(dr["pin" + i]) != "")
                                {
                                    survey += Convert.ToString(dr["pin" + i]) + "/";
                                }
                            }
                            survey = survey.TrimEnd('/');
                            mutations += "\\n EDIT/Re-Edit  : सर्व्हे क्र. -" + survey + "- ";

                            if (ds.Tables[0].Rows.Count == 0 || Convert.ToString(ds.Tables[0].Rows[0]["mut_no"]) == "0")
                            {
                                mutations += "परिशिष्ठा संबंधित काम अपूर्ण आहे ";
                            }
                            foreach (DataRow drx in ds.Tables[0].Rows)
                            {
                                if (Convert.ToString(drx["mut_no"]) != "0")
                                {
                                    mutations += " फेरफार क्र. " + Convert.ToString(drx["mut_no"]) + " \\n";
                                }

                            }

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

            }

            public DataSet fun_get_edit_mut_new_count(string DistrictCode, string SchemaName, string ccode, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
            {
                objUser.district_code = objUser.district_code + "R";
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                objUser.district_code = objUser.district_code.Replace("R", "");
                DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_edit_mut_new_count", CommandType.StoredProcedure);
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

            public DataSet fun_get_edit_holder_detail_kp_count(string DistrictCode, string SchemaName, string ccode, string khata_no)
            {
                objUser.district_code = objUser.district_code + "R";
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);
                objUser.district_code = objUser.district_code.Replace("R", "");
                DbCommand command = dbHandler.SetCommandText(SchemaName + ".sp_get_edit_holder_detail_kp_count", CommandType.StoredProcedure);
                dbHandler.SetInParameter(command, "@censuscode", DbType.String, ccode);
                dbHandler.SetInParameter(command, "@khata_number", DbType.String, khata_no);
                
                DataSet set = dbHandler.FillDataset(command);
                return set;
            }
            public string funCheckMutationOnSurvey_ReEdit(string DistrictCode, string SchemaName, string ccode, DataTable dt_pins)
            {
                //if (Convert.ToBoolean(objclscommonfunedit.funReturnSingleValue(DBName, schema + ".tblewc_proforma3", "(case when count(*)=1 then true else false end) as d3status ", "ccode ='" + ccode + "'   and  trim(ah1remark)='होय' and trim(ah2remark)='होय' and  	trim(docremark)='होय' and  	trim(prapatr2remark)='होय' ", "")) == true)
                //changed by sonali--27-02-2020
                if (Convert.ToBoolean(this.funReturnget_d3status(DistrictCode, SchemaName, ccode)) == true)
                {
                    return "0";
                }
                else
                {
                    //string count="";
                    string mutations = "";

                    foreach (DataRow dr in dt_pins.Rows)
                    {
                        //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

                       // DataBaseHandler handler = new DataBaseHandler(objUser);

                        //Query changed on 28-07-2016 as suggested by Archna
                       // string cmdText = "select count(*) from " + schema + ".edit_mut_new  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' and  marked_flag='Edit' and approve_flag<>'Approve'";

                        //DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                        //DataSet ds = handler.FillDataset(command);
                        
                        //changed by sonali--27-02-2020
                        DataSet ds = new DataSet();
                        ds = this.fun_get_edit_mut_new_count(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));
                        if (ds != null && Convert.ToInt32(ds.Tables[0].Rows[0][0]) > 0)
                        {
                            return " RE-EDIT चे सर्व्हे क्रमांक दुरुस्तीचे काम ";
                            // return mutations += " RE-EDIT चे खाता प्रोसेसिंग चे काम ";   

                        }
                    }

                    foreach (DataRow dr in dt_pins.Rows)
                    {
                        //count = this.funReturnSingleValue(DBName, schema + ".mutregister as m join " + schema + ".mut_kharedi as mk on m.ccode=mk.ccode and m.mut_no=mk.mut_no", "count(*)", "mk.ccode='" + ccode + "' and mk.pin='" + Convert.ToString(dr["pin"]) + "' and mk.pin1='" + Convert.ToString(dr["pin1"]) + "'  and mk.pin2='" + Convert.ToString(dr["pin2"]) + "' and mk.pin3='" + Convert.ToString(dr["pin3"]) + "' and mk.pin4='" + Convert.ToString(dr["pin4"]) + "' and mk.pin5='" + Convert.ToString(dr["pin5"]) + "' and mk.pin6='" + Convert.ToString(dr["pin6"]) + "' and mk.pin7='" + Convert.ToString(dr["pin7"]) + "' and mk.pin8='" + Convert.ToString(dr["pin8"]) + "' and m.mut_status_code=1 and mk.or_code4<>2", "");

                        DataBaseHandler handler = new DataBaseHandler(objUser);
                        DataSet set = new DataSet();
                        //Query changed on 28-07-2017 as suggested by Archna
                       // string cmdText = " select  distinct  khata_no from " + schema + ".form7_khata  where ccode='" + ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and pin1='" + Convert.ToString(dr["pin1"]) + "' and pin2='" + Convert.ToString(dr["pin2"]) + "' and pin3='" + Convert.ToString(dr["pin3"]) + "' and pin4='" + Convert.ToString(dr["pin4"]) + "' and pin5='" + Convert.ToString(dr["pin5"]) + "' and pin6='" + Convert.ToString(dr["pin6"]) + "' and pin7='" + Convert.ToString(dr["pin7"]) + "' and pin8='" + Convert.ToString(dr["pin8"]) + "' ";

                       // DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
                       // DataSet ds = handler.FillDataset(command);
                        //changed by sonali--27-02-2020
                        DataSet ds = new DataSet();
                        ds = this.fun_get_khata_no_by_survey_no(DistrictCode, SchemaName, ccode, Convert.ToString(dr["pin"]), Convert.ToString(dr["pin1"]), Convert.ToString(dr["pin2"]), Convert.ToString(dr["pin3"]), Convert.ToString(dr["pin4"]), Convert.ToString(dr["pin5"]), Convert.ToString(dr["pin6"]), Convert.ToString(dr["pin7"]), Convert.ToString(dr["pin8"]));

                        foreach (DataRow dr1 in ds.Tables[0].Rows)
                        {
                          //  string cmdText1 = " select count(*) from " + schema + ".edit_holder_detail_kp  where ccode='" + ccode + "' and khata_no ='" + Convert.ToString(dr1["khata_no"]) + "' and khata_no_status= false ";

                           // DbCommand command1 = handler.SetCommandText(cmdText1, CommandType.Text);
                           // DataSet ds1 = handler.FillDataset(command1);

                            //changed by Sonali--27-02-2020
                            DataSet ds1 = new DataSet();
                            ds1 = this.fun_get_edit_holder_detail_kp_count(DistrictCode, SchemaName, ccode, Convert.ToString(dr1["khata_no"]));
                            if (ds1 != null && Convert.ToInt32(ds1.Tables[0].Rows[0][0]) > 0)
                            {
                                return " RE-EDIT चे खाता प्रोसेसिंग चे काम ";
                            }
                        }
                    }

                    return "0";
                }
            }



  }
}
