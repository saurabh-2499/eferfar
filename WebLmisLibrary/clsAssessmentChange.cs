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
using System.Text.RegularExpressions;

namespace NIC.WebLMISLibrary
{
    public class clsAssessmentChange
    {
        clscommonfunedit objclscommonfunedit;
        clsHistory objHistory;
        objCertify history = new objCertify();
        DataSet ds = new DataSet();
        DataSet dsMutKharedi = new DataSet();
        DataSet dsMutKharediBuyer = new DataSet();
        DataSet dsMutOtherRights = new DataSet();

        DataSet ds1 = new DataSet();
        DataSet ds8a = new DataSet();
        DataSet flag = new DataSet();
        string userid = "";

        clsUser objUser = new clsUser();

        public clsAssessmentChange(clsUser _objUser)
        {
            objUser = _objUser;
            objclscommonfunedit = new clscommonfunedit(objUser);
            objHistory = new clsHistory(objUser);
        }

        //mutation certification function (area change/n times area conversion) 
        //first parameter of function (AssessmentChange) contains information about mutation and village like mutation number,database name, schema name, ccode, village name,selected pin, current user etc.
        //second parameter of function is command object. Used to implement transaction

        public string certifyAssessmentChange(objCertify AssessmentChange, DbCommand dbCmd4)
        {
            //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
            //this objUser contains database name,district code, user name and user type         
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //Here we fetch the login id (sevarth) of the current user (circle officer) as we need to save it in the audit table for application level auditing
            userid = objclscommonfunedit.funReturnSingleValue(AssessmentChange.Database, AssessmentChange.Schema + ".m_officermast", "username", "ccode='" + AssessmentChange.Ccode + "' and user_type='2' ", "");
            int rate = Convert.ToInt32(objclscommonfunedit.funReturnSingleValue(AssessmentChange.Database, AssessmentChange.Schema + ".tbl_na_assessment_change", "distinct rate", "ccode='" + AssessmentChange.Ccode + "' and mut_no= " + AssessmentChange.Val, ""));
          
            //Here we fetch all survey numbers of current mutation which are yet not certified
            //for this we use condition or_code4<>2 means not certified state          
            ds = objclscommonfunedit.funReturnDataSet(AssessmentChange.Database, AssessmentChange.Schema + ".mut_kharedi as mk join " + AssessmentChange.Schema + ".mutregister as mr on mk.ccode=mr.ccode and mk.mut_no=mr.mut_no ", "distinct mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,mk.ref_no2", "mk.mut_no=" + AssessmentChange.Val + " and mk.ccode = '" + AssessmentChange.Ccode + "' and mk.or_code4<>2", "");
            //Here we update mut_status_code to 2 in mutregister 
            objclscommonfunedit.funUpdateValueSevarthID(AssessmentChange.Database, AssessmentChange.Schema + ".mutregister", "mut_status_code=2 ", "ccode = '" + AssessmentChange.Ccode + "' and mut_no=" + AssessmentChange.Val, userid, ref dbCmd4);
            try
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    //Assignment of values to properties of history class object 

                    history.Ccode = AssessmentChange.Ccode;
                    history.Pin = ds.Tables[0].Rows[0]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[0]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[0]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[0]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[0]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[0]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[0]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[0]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[0]["pin8"].ToString();
                    history.Schema = AssessmentChange.Schema;
                    history.Database = AssessmentChange.Database;
                    history.Val = AssessmentChange.Val;
                    history.User = AssessmentChange.User;

                    //Here we invoke the insert function present in the clsHistory class which actually inserts
                    //data from the important 7 related tables into the history schema's 7 related tables//
                    objHistory.insertdata_history(history, history.Val, dbCmd4);

                    //insert current mutation number into history mutation number 
                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".form7_mut_no", "", "(select distinct ccode, 0, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, '', 0, mut_no from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and or_code4 in ('0','1')) ", ref dbCmd4);

                    //if ("*100" == "*100")
                    //{
                    //update all area fields of form7_area by mutltiplying them by 100 for this use ref_no2='*100' condion on mut_kharedi to find out which surveys should be fecth for update
                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_area", "na_assessment=Round(na_area_h*"+rate+")", "ccode = '" + history.Ccode + "' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " )", userid, ref dbCmd4);

                    //update all area fields of form7_khata by mutltiplying them by 100 for this use ref_no2='*100' condion on mut_kharedi to find out which surveys should be fecth for update
                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "assessment=Round(total_area_h*" + rate + ")", "ccode = '" + history.Ccode + "' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " )", userid, ref dbCmd4);
                    //update  or_code4=2 of mut_kharedi table  for those survey numbers  having  ref_no2='*100'
                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mut_kharedi", "or_code4=2,table_name=''", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val) + "  and table_name<>'Correct' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " )", userid, ref dbCmd4);
                    //}
                   
                    //update circle_id field of mutregister by circle's sevarthid
                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mutregister", "circle_id='" + history.User + "'", "ccode='" + history.Ccode + "' and mut_no='" + history.Val + "'", history.User, ref dbCmd4);

                    // }
                }
            }
            catch (Exception ex)
            {
                //if error occures then reset mut_status_code to 1
                objclscommonfunedit.funUpdateValueSevarthID(AssessmentChange.Database, AssessmentChange.Schema + ".mutregister", "mut_status_code=1 ", "ccode = '" + AssessmentChange.Ccode + "' and mut_no=" + AssessmentChange.Val, userid);
                throw;
            }

            return "true";

        }

        // this function is used to generate preview after mutation entry is saved
        // logic is as same as certification function except some point mentioned below
        // 1. history function is not called
        // 2. audit maintaning functions are not used
        // 3. in preview code we used pre tables to show desired effects which are exact replica of 7 tables
        // 4. in preview we are not updating any mutation data for certification flags like mutation certified/rejected, effects are correct / incorrect etc
        //    no main table of 7/12 are updated here - only the post certification 7/12 from preview temp tables is shown to user

        public string previewAssessmentChange(objCertify AssessmentChange, DbCommand dbCmd4)
        {

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            ds = objclscommonfunedit.funReturnDataSet(AssessmentChange.Database, AssessmentChange.Schema + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,ref_no2", "mut_no=" + AssessmentChange.Val + " and ccode = '" + AssessmentChange.Ccode + "' and pin='" + AssessmentChange.Pin + "' and pin1='" + AssessmentChange.Pin1 + "' and pin2='" + AssessmentChange.Pin2 + "' and pin3='" + AssessmentChange.Pin3 + "' and pin4='" + AssessmentChange.Pin4 + "' and pin5='" + AssessmentChange.Pin5 + "' and pin6='" + AssessmentChange.Pin6 + "' and pin7='" + AssessmentChange.Pin7 + "' and pin8='" + AssessmentChange.Pin8 + "'", "");

            int rate = Convert.ToInt32(objclscommonfunedit.funReturnSingleValue(AssessmentChange.Database, AssessmentChange.Schema + ".tbl_na_assessment_change", "distinct rate", "ccode='" + AssessmentChange.Ccode + "' and mut_no= " + AssessmentChange.Val, ""));
          
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = AssessmentChange.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = AssessmentChange.Schema;
                    history.Database = AssessmentChange.Database;
                    history.Val = AssessmentChange.Val;
                    history.User = AssessmentChange.User;

                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_area", "na_assessment=Round(na_area_h*" + rate + ")", "ccode = '" + history.Ccode + "' and   pin='" + history.Pin + "' and   pin1='" + history.Pin1 + "' and   pin2='" + history.Pin2 + "' and   pin3='" + history.Pin3 + "' and   pin4='" + history.Pin4 + "' and   pin5='" + history.Pin5 + "' and   pin6='" + history.Pin6 + "' and   pin7='" + history.Pin7 + "' and   pin8='" + history.Pin8 + "'",  ref dbCmd4);

                    //update all area fields of form7_khata by mutltiplying them by 100 for this use ref_no2='*100' condion on mut_kharedi to find out which surveys should be fecth for update
                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "assessment=Round(total_area_h*" + rate + ")", "ccode = '" + history.Ccode + "' and   pin='" + history.Pin + "' and   pin1='" + history.Pin1 + "' and   pin2='" + history.Pin2 + "' and   pin3='" + history.Pin3 + "' and   pin4='" + history.Pin4 + "' and   pin5='" + history.Pin5 + "' and   pin6='" + history.Pin6 + "' and   pin7='" + history.Pin7 + "' and   pin8='" + history.Pin8 + "'", ref dbCmd4);
                    

                    objclscommonfunedit.funInserSingleValue(AssessmentChange.Database, AssessmentChange.Schema + ".pre_form7_mut_no", "ccode,numeric_pin,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + AssessmentChange.Ccode + "'," + ((Regex.Replace(history.Pin, "[^0-9]+", string.Empty) == String.Empty) ? "0" : Regex.Replace(history.Pin, "[^0-9]+", string.Empty)) + ",'" + history.Pin + "','" + history.Pin1 + "', '" + history.Pin2 + "','" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "' ,'" + history.Pin7 + "' ,'" + history.Pin8 + "'," + history.Val + "," + history.Val, ref dbCmd4);



                }

            }




            return "true";


        }
    }
}
