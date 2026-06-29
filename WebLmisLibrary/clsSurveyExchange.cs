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

using System.Text.RegularExpressions;

namespace NIC.WebLMISLibrary
{
    public class clsSurveyExchange
    {
        clsCommonFunc func;
        clsCommonFunction objclscommonfunc;
        clscommonfunedit objclscommonfunedit;
        clsHistory objHistory;
        objCertify history = new objCertify();
        DataSet ds = new DataSet();
        DataSet dsMutKharedi = new DataSet();
        DataSet dsMutKharediBuyer = new DataSet();
        DataSet dsMutOtherRights = new DataSet();
        DataSet ds7 = new DataSet();
        DataSet ds7_area = new DataSet();
        DataSet ds7_khata = new DataSet();
        DataSet ds7_khata_farmid = new DataSet();
        DataSet ds7_mutno = new DataSet();
        DataSet ds7_orights = new DataSet();
        DataSet flag = new DataSet();
        string userid = "";

        clsUser objUser = new clsUser();

        public clsSurveyExchange(clsUser _objUser)
        {
            objUser = _objUser;
            func = new clsCommonFunc(objUser);
            objclscommonfunc = new clsCommonFunction(objUser);
            objclscommonfunedit = new clscommonfunedit(objUser);
            objHistory = new clsHistory(objUser);
        }

        public string certifySurveyExchange(objCertify surveyExchange, DbCommand dbCmd4, string taluka_code)
        {

            //This is a flag that will be used to return a success / failure of the certification logic in the pgEntryVerify page
            //By default we set it to true and in case if an error occurs then we return a false
            surveyExchange.Flag = "true";

            //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
            //this objUser contains database name,district code, user name and user type

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            userid = surveyExchange.User;

            //Here we fetch all survey numbers of current mutation which are yet not certified
            //for this we use condition or_code4<>2 and  means uncertified state          
            ds = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".mut_kharedi", "*", "mut_no=" + surveyExchange.Val + " and ccode = '" + surveyExchange.Ccode + "' and or_code4<>2", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                //Here we loop through the ds and save the records in the history schema for important 7 related tables
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    //Assignment of values to properties of history class object 
                    history.Ccode = surveyExchange.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = surveyExchange.Schema;
                    history.Database = surveyExchange.Database;
                    history.Val = surveyExchange.Val;
                    history.User = surveyExchange.User;
                    //Here we invoke the insert function present in the clsHistory class which actually inserts
                    //data from the important 7 related tables into the history schema's 7 related tables
                    objHistory.insertdata_history(history, dbCmd4);
                }

                //select records of first survye from form7 table and assign it to ds7
                ds7 = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7", "*", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");
                //select records of first survye from form7_area table and assign it to ds7_area
                ds7_area = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7_area", "*", " ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");
                //select records of first survye from form7_khata table and assign it to ds7_khata
                ds7_khata = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7_khata", "*", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");
                //select records of first survye from form7_mut_no table and assign it to ds7_mutno
                ds7_mutno = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7_mut_no", "*", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "' and (mutation_no) not in (select distinct mutation_no from " + surveyExchange.Schema + ".form7_mut_no where ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "')", "");
                //select records of first survye from form7_orights table and assign it to ds7_orights
                ds7_orights = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7_orights", "*", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");

                //delete first survey records from form7
                objclscommonfunedit.funDeleteRecordSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", userid, ref dbCmd4);
                //delete first survey records from form7_area
                objclscommonfunedit.funDeleteRecordSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_area", " ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", userid, ref dbCmd4);
                //delete first survey records from form7_khata
                objclscommonfunedit.funDeleteRecordSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_khata", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", userid, ref dbCmd4);
                //delete first survey records from form7_mut_no
                objclscommonfunc.funDeleteRecordSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_mut_no", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", userid, ref dbCmd4);
                //delete first survey records from form7_orights
                objclscommonfunedit.funDeleteRecordSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_orights", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", userid, ref dbCmd4);


                //update second survey pins by first survey pins in form7 table
                objclscommonfunedit.funUpdateValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", userid, ref dbCmd4);
                //update second survey pins by first survey pins in form7_area table
                objclscommonfunedit.funUpdateValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_area", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", " ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", userid, ref dbCmd4);
                //update second survey pins by first survey pins in form7_khata table
                objclscommonfunedit.funUpdateValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_khata", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", userid, ref dbCmd4);
                //update second survey pins by first survey pins in form7_mut_no table
                objclscommonfunedit.funUpdateValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_mut_no", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'  and (mutation_no) not in (select distinct mutation_no from " + surveyExchange.Schema + ".form7_mut_no where ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "')", userid, ref dbCmd4);
                //update second survey pins by first survey pins in form7_orights table
                objclscommonfunedit.funUpdateValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_orights", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", userid, ref dbCmd4);

                //if ds7 is not null then insert records of ds7 into form7 but use second survey pins insted of first survey pins
                if (ds7 != null && ds7.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7.Tables[0].Rows)
                    {
                        objclscommonfunedit.funInserSingleValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, tenure_code, tenure_sub_code, tenure_sub_code1,land_usage_code, land_usage_sub_code, land_usage_text, local_name, boundry_id, khand_no, khand_date, land_usage_mut_no, username, marked, old_mut_no, mut_no", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "','" + dr["khata_no"] + "'," + dr["tenure_code"] + "," + dr["tenure_sub_code"] + "," + dr["tenure_sub_code1"] + "," + dr["land_usage_code"] + "," + dr["land_usage_sub_code"] + ",'" + dr["land_usage_text"] + "','" + dr["local_name"] + "','" + dr["boundry_id"] + "','" + dr["khand_no"] + "','" + dr["khand_date"] + "'," + dr["land_usage_mut_no"] + ",'" + dr["username"] + "','" + dr["marked"] + "'," + dr["old_mut_no"] + "," + dr["mut_no"], userid, ref dbCmd4);
                    }
                }
                //if ds7_area is not null then insert records of ds7_area into form7_area but use second survey pins insted of first survey pins
                if (ds7_area != null && ds7_area.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7_area.Tables[0].Rows)
                    {
                        objclscommonfunedit.funInserSingleValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_area", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h, jirayat_area_r, jirayat_area_sqm, bagayat_area_h, bagayat_area_r, bagayat_area_sqm, tari_area_h, tari_area_r, tari_area_sqm, varkas_area_h, varkas_area_r, varkas_area_sqm, itar_area_h, itar_area_r, itar_area_sqm, total_area_h, total_area_r, total_area_sqm, net_culti_area_h, assessment, judi, potkharaba_a_h, potkharaba_a_r, potkharaba_a_sqm, potkharaba_b_h, potkharaba_b_r, potkharaba_b_sqm, total_potkharaba_h, total_potkharaba_r, total_potkharaba_sqm, na_area_h, na_assessment, na_mut_no, marked, old_mut_no, mut_no", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "'," + dr["jirayat_area_h"] + "," + dr["jirayat_area_r"] + "," + dr["jirayat_area_sqm"] + "," + dr["bagayat_area_h"] + "," + dr["bagayat_area_r"] + "," + dr["bagayat_area_sqm"] + "," + dr["tari_area_h"] + "," + dr["tari_area_r"] + "," + dr["tari_area_sqm"] + "," + dr["varkas_area_h"] + "," + dr["varkas_area_r"] + "," + dr["varkas_area_sqm"] + "," + dr["itar_area_h"] + "," + dr["itar_area_r"] + "," + dr["itar_area_sqm"] + "," + dr["total_area_h"] + "," + dr["total_area_r"] + "," + dr["total_area_sqm"] + "," + dr["net_culti_area_h"] + "," + dr["assessment"] + "," + dr["judi"] + "," + dr["potkharaba_a_h"] + "," + dr["potkharaba_a_r"] + "," + dr["potkharaba_a_sqm"] + "," + dr["potkharaba_b_h"] + "," + dr["potkharaba_b_r"] + "," + dr["potkharaba_b_sqm"] + "," + dr["total_potkharaba_h"] + "," + dr["total_potkharaba_r"] + "," + dr["total_potkharaba_sqm"] + "," + dr["na_area_h"] + "," + dr["na_assessment"] + "," + dr["na_mut_no"] + ",'" + dr["marked"] + "'," + dr["old_mut_no"] + "," + dr["mut_no"], userid, ref dbCmd4);
                    }
                }
                //if ds7_khata is not null then insert records of ds7_khata into form7_khata but use second survey pins insted of first survey pins
                if (ds7_khata != null && ds7_khata.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7_khata.Tables[0].Rows)
                    {
                        objclscommonfunedit.funInserSingleValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_khata", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "','" + dr["khata_no"] + "','" + dr["fname"] + "','" + dr["mname"] + "','" + dr["lname"] + "'," + dr["usrno"] + "," + dr["total_area_h"] + "," + dr["assessment"] + "," + dr["anne"] + "," + dr["pai"] + "," + dr["mut_no"] + ",'" + dr["topan_name"] + "','" + dr["marked"] + "'," + dr["old_mut_no"] + "," + dr["nave_area"] + "," + dr["nave_assessment"] + "," + dr["nave_anne"] + "," + dr["nave_pai"] + ",'" + dr["khata_type"] + "'," + dr["potkharaba"], userid, ref dbCmd4);
                    }
                }
                //if ds7_mutno is not null then insert records of ds7_mutno into form7_mut_no but use second survey pins insted of first survey pins
                if (ds7_mutno != null && ds7_mutno.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7_mutno.Tables[0].Rows)
                    {

                        objclscommonfunedit.funInserSingleValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_mut_no", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mutation_no, marked, old_mut_no, mut_no", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "', " + dr["mutation_no"] + ",'" + dr["marked"] + "'," + dr["old_mut_no"] + "," + dr["mut_no"], userid, ref dbCmd4);
                    }
                }
                //if ds7_orights is not null then insert records of ds7_orights into form7_orights but use second survey pins insted of first survey pins
                if (ds7_orights != null && ds7_orights.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7_orights.Tables[0].Rows)
                    {
                        objclscommonfunedit.funInserSingleValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, other_rights_code, other_rights_sub_code, other_rights_text,khata_no, tenant_name, total_area_h, rent, mut_no, usrno, assessment, marked, old_mut_no", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "', " + dr["other_rights_code"] + "," + dr["other_rights_sub_code"] + ",'" + dr["other_rights_text"] + "','" + dr["khata_no"] + "','" + dr["tenant_name"] + "'," + dr["total_area_h"] + "," + dr["rent"] + "," + dr["mut_no"] + "," + dr["usrno"] + "," + dr["assessment"] + ",'" + dr["marked"] + "'," + dr["old_mut_no"], userid, ref dbCmd4);
                    }
                }
            }

            //Agristack

            //Move record to history
            objclscommonfunedit.funExecuteQuery(surveyExchange.Database, "insert into rcis_uni.form7_khata_his (district_code, taluka_code, ccode, lgd_code, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, topan_name, old_mut_no, nave_area, nave_assessment, nave_anne, nave_pai, khata_type, potkharaba, farmid, farmid_char, old_farmid_char, owner_no, old_owner_no, main_owner_no, old_main_owner_no,trans_date) (select district_code, taluka_code, ccode, lgd_code, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, topan_name, old_mut_no, nave_area, nave_assessment, nave_anne, nave_pai, khata_type, potkharaba, farmid, farmid_char, old_farmid_char, owner_no, old_owner_no, main_owner_no, old_main_owner_no, now() from rcis_uni.form7_khata_farmid where taluka_code='" + taluka_code + "' and  ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "')", ref dbCmd4);
            objclscommonfunedit.funExecuteQuery(surveyExchange.Database, "insert into rcis_uni.form7_khata_his (district_code, taluka_code, ccode, lgd_code, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, topan_name, old_mut_no, nave_area, nave_assessment, nave_anne, nave_pai, khata_type, potkharaba, farmid, farmid_char, old_farmid_char, owner_no, old_owner_no, main_owner_no, old_main_owner_no,trans_date) (select district_code, taluka_code, ccode, lgd_code, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, topan_name, old_mut_no, nave_area, nave_assessment, nave_anne, nave_pai, khata_type, potkharaba, farmid, farmid_char, old_farmid_char, owner_no, old_owner_no, main_owner_no, old_main_owner_no, now() from rcis_uni.form7_khata_farmid where taluka_code='" + taluka_code + "' and  ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "')", ref dbCmd4);

            ds7_khata_farmid = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, "rcis_uni.form7_khata_farmid", "*", "taluka_code='" + taluka_code + "' and ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");
            objclscommonfunedit.funDeleteRecord("rcis_uni.form7_khata_farmid", "taluka_code='" + taluka_code + "' and ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", ref dbCmd4);
            //update second survey pins by first survey pins in form7_khata table
            objclscommonfunedit.funUpdateValueSevarthID(surveyExchange.Database, "rcis_uni.form7_khata_farmid", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "taluka_code='" + taluka_code + "' and ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", userid, ref dbCmd4);

            if (ds7_khata_farmid != null && ds7_khata_farmid.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds7_khata_farmid.Tables[0].Rows)
                {
                    objclscommonfunedit.funInserSingleValueSevarthID(surveyExchange.Database,  "rcis_uni.form7_khata_farmid", "district_code, taluka_code, ccode, lgd_code, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, topan_name, old_mut_no, nave_area, nave_assessment, nave_anne, nave_pai, khata_type, potkharaba, farmid, farmid_char, old_farmid_char, trans_date", "'" + dr["district_code"] + "','" + dr["taluka_code"] + "','" + dr["ccode"] + "','" + dr["lgd_code"] + "','" + dr["numeric_pin"] + "','" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "','" + dr["khata_no"] + "','" + dr["fname"] + "','" + dr["mname"] + "','" + dr["lname"] + "'," + dr["usrno"] + "," + dr["total_area_h"] + "," + dr["assessment"] + "," + dr["anne"] + "," + dr["pai"] + "," + dr["mut_no"] + ",'" + dr["topan_name"] + "'," + dr["old_mut_no"] + "," + dr["nave_area"] + "," + dr["nave_assessment"] + "," + dr["nave_anne"] + "," + dr["nave_pai"] + ",'" + dr["khata_type"] + "'," + dr["potkharaba"]+",'" + dr["farmid"] + "','" + dr["farmid_char"] + "','" + dr["old_farmid_char"] + "',now()", userid, ref dbCmd4);
                }
            }

            for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
            {
                history.Ccode = surveyExchange.Ccode;
                history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                history.Schema = surveyExchange.Schema;
                history.Database = surveyExchange.Database;
                history.Val = surveyExchange.Val;
                history.User = surveyExchange.User;
                //insert mut_no in form7_mut_no table for both curvey
                objclscommonfunedit.funInserSingleValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".form7_mut_no", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mutation_no, marked, old_mut_no, mut_no", "'" + history.Ccode + "',0,'" + history.Pin + "','" + history.Pin1 + "','" + history.Pin2 + "','" + history.Pin3 + "','" + history.Pin4 + "','" + history.Pin5 + "','" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "', " + history.Val + ",''," + history.Val + "," + history.Val, userid, ref dbCmd4);

            }

            if (surveyExchange.Flag == "true")
            {
                //update or_code4=2 of mut_kharedi for current survey (certification flag)
                objclscommonfunedit.funUpdateValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + surveyExchange.Ccode + "'and  mut_no=" + surveyExchange.Val, userid, ref dbCmd4);

            }
            return "true";

        }


        //public void funInsertUpdateDataInputEntry(string DataBaseName, string SchemaName, DataTable dtpintable, ref DataTable dtSurveyExchange, ref lblMessage)
        public bool funInsertSurveyExchange(string DataBaseName, string SchemaName, DataTable dtpintable, DataTable dtSurveyExchange, string loginid, ref Label lblMessage, ref DbCommand dbcommand)
        {
            //declare and instantiate ccode and mut_no variable
            string ccode = "";
            int mut_no = 0;
            DataRow drow = dtSurveyExchange.Rows[0];
            ccode = Convert.ToString(drow[0]);
            mut_no = Convert.ToInt32(drow[1]);

            //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
            //this objUser contains database name,district code, user name and user type
            DataBaseHandler dbHandle = new DataBaseHandler(objUser);

            string sqlCommand = "select max(mut_no)+1 from " + SchemaName + ".m_village_census where ccode=@para_ccode";
            //dbcommand = dbHandle.SetCommandText(sqlCommand, CommandType.Text);
            dbcommand.CommandText = sqlCommand;
            dbcommand.CommandType = CommandType.Text;
            dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
            int result = Convert.ToInt32(dbcommand.ExecuteScalar());
            dbcommand.Parameters.Clear();

            //insert into mutaregister table
            int intmut_register = 0, intmut_kharedi = 0, intmut_kharedi_seller = 0, intmut_kharedi_buyer = 0;
            string table_name = "mutregister";
            string col_name = "", col_value = "";
            col_name = "ccode ,mut_no ,mut_type,mut_name,ref_date1,ref_date2,mut_date,mut_info_date,mut_status_code,talathi_id";
            col_value = "'" + ccode + "'," + result + "," + Convert.ToInt32(drow[2]) + ",'" + Convert.ToString(drow[3]) + "',";
            col_value += "'" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow[8])) + "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow[9])) + "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow[8])) + "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow[9])) + "',1,'" + Convert.ToString(drow["user_name"]) + "'";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
            dbcommand.CommandType = CommandType.StoredProcedure;
            dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
            dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name);
            dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
            dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
            dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
            dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
            intmut_register = dbcommand.ExecuteNonQuery();
            dbcommand.Parameters.Clear();

            //loop on all syrvey
            foreach (DataRow dr in dtpintable.Rows)
            {
                //insert into mut_kharedi table
                col_name = "ccode ,mut_no,pin,pin1,pin2,pin3,pin4 ,pin5 ,pin6 ,pin7 ,pin8";
                col_value = "'" + ccode + "'," + result + ",";
                col_value += "'" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "'";
                string table_name1 = "mut_kharedi";
                dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
                dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                intmut_kharedi = dbcommand.ExecuteNonQuery();
                dbcommand.Parameters.Clear();
            }
            foreach (DataRow dr in dtpintable.Rows)
            {
                //insert into mut_kharedi_seller table
                col_name = "ccode ,mut_no ,pin,pin1,pin2,pin3,pin4 ,pin5,pin6 ,pin7 ,pin8";
                col_value = "'" + ccode + "'," + result + ",";
                col_value += "'" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "'";
                string table_name2 = "mut_kharedi_seller";
                dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
                dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                intmut_kharedi_seller = dbcommand.ExecuteNonQuery();
                dbcommand.Parameters.Clear();
            }
            foreach (DataRow dr in dtpintable.Rows)
            {
                //insert into mut_kharedi_buyer table
                col_name = "ccode ,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8";
                col_value = "'" + ccode + "'," + result + ",'" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "'";
                string table_name2 = "mut_kharedi_buyer";
                dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
                dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
                dbcommand.Parameters.Clear();
            }


            //insert into mut_deal table
            col_name = "ccode ,mut_no ,deal_text,deal_text_original";
            col_value = "'" + ccode + "'," + result + ",'" + Convert.ToString(drow["information"]) + "','" + Convert.ToString(drow["information_original"]) + "'";
            dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
            dbcommand.CommandType = CommandType.StoredProcedure;
            dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
            dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, "mut_deal");
            dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
            dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
            dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
            dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
            intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
            dbcommand.Parameters.Clear();


            foreach (DataRow dr in dtpintable.Rows)
            {
                //insert into preview_comments table
                col_name = "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,entry_verify";
                col_value = "'" + ccode + "','";
                col_value += Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "'," + result + ",'Yes'";
                string table_name2 = "preview_comments";
                dbcommand.CommandText = SchemaName + ".sptblmutregister_all";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
                dbcommand.Parameters.Clear();
            }


            if (intmut_register == 0 || intmut_kharedi == 0 || intmut_kharedi_seller == 0 || intmut_kharedi_buyer == 0)
            {
                lblMessage.Text = "माहिती साठवली नाही";
                dbcommand.Transaction.Rollback();
                return false;
            }
            else
            {
                lblMessage.Text = "माहिती साठवली फ़्रेरफ़ार क्रमांक . " + result;
                return true;
            }


        }


        public bool funInsertVillageNameChange(string DataBaseName, string SchemaName, DataTable dtpintable, DataTable dtSurveyExchange, string ccode, string village_new, string loginid, ref Label lblMessage, ref DbCommand dbcommand)
        {
            //declare and instantiate ccode and mut_no variable

            int mut_no = 0;
            DataRow drow = dtSurveyExchange.Rows[0];
            ccode = Convert.ToString(drow[0]);
            mut_no = Convert.ToInt32(drow[1]);
            //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
            //this objUser contains database name,district code, user name and user type
            DataBaseHandler dbHandle = new DataBaseHandler(objUser);

            string sqlCommand = "select max(mut_no)+1 from " + SchemaName + ".m_village_census where ccode=@para_ccode";
            //dbcommand = dbHandle.SetCommandText(sqlCommand, CommandType.Text);
            dbcommand.CommandText = sqlCommand;
            dbcommand.CommandType = CommandType.Text;
            dbHandle.SetInParameter(dbcommand, "@para_ccode", DbType.String, ccode);
            int result = Convert.ToInt32(dbcommand.ExecuteScalar());
            dbcommand.Parameters.Clear();

            //insert into mutaregister table
            int intmut_register = 0, intmut_kharedi = 0, intmut_kharedi_seller = 0, intmut_kharedi_buyer = 0;
            string table_name = "mutregister";
            string col_name = "", col_value = "";
            col_name = "ccode ,mut_no ,mut_type,mut_name,ref_date1,ref_date2,mut_date,mut_info_date,mut_status_code,talathi_id";
            col_value = "'" + ccode + "'," + result + "," + Convert.ToInt32(drow[2]) + ",'" + Convert.ToString(drow[3]) + "',";
            col_value += "'" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow[8])) + "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow[9])) + "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow[8])) + "','" + func.ConvertDateToMMddyyyyFormat(Convert.ToString(drow[9])) + "',1,'" + Convert.ToString(drow["user_name"]) + "'";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
            dbcommand.CommandType = CommandType.StoredProcedure;
            dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
            dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name);
            dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
            dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
            dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
            dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
            intmut_register = dbcommand.ExecuteNonQuery();
            dbcommand.Parameters.Clear();

            //loop on all syrvey
            foreach (DataRow dr in dtpintable.Rows)
            {
                //insert into mut_kharedi table
                col_name = "ccode ,mut_no,pin,pin1,pin2,pin3,pin4 ,pin5 ,pin6 ,pin7 ,pin8";
                col_value = "'" + ccode + "'," + result + ",";
                col_value += "'" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "'";
                string table_name1 = "mut_kharedi";
                dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name1);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
                dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                intmut_kharedi = dbcommand.ExecuteNonQuery();
                dbcommand.Parameters.Clear();
            }
            foreach (DataRow dr in dtpintable.Rows)
            {
                //insert into mut_kharedi_seller table
                col_name = "ccode ,mut_no ,pin,pin1,pin2,pin3,pin4 ,pin5,pin6 ,pin7 ,pin8";
                col_value = "'" + ccode + "'," + result + ",";
                col_value += "'" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "'";
                string table_name2 = "mut_kharedi_seller";
                dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
                dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                intmut_kharedi_seller = dbcommand.ExecuteNonQuery();
                dbcommand.Parameters.Clear();
            }
            foreach (DataRow dr in dtpintable.Rows)
            {
                //insert into mut_kharedi_buyer table
                col_name = "ccode ,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,buyer_fname";
                col_value = "'" + ccode + "'," + result + ",'" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + village_new + "'";
                string table_name2 = "mut_kharedi_buyer";
                dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
                dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
                dbcommand.Parameters.Clear();
            }


            //insert into mut_deal table
            col_name = "ccode ,mut_no ,deal_text,deal_text_original";
            col_value = "'" + ccode + "'," + result + ",'" + Convert.ToString(drow["information"]) + "','" + Convert.ToString(drow["information_original"]) + "'";
            dbcommand.CommandText = SchemaName + ".sptblmutregister_all_em";
            dbcommand.CommandType = CommandType.StoredProcedure;
            dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
            dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, "mut_deal");
            dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
            dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
            dbHandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
            dbHandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
            intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
            dbcommand.Parameters.Clear();


            foreach (DataRow dr in dtpintable.Rows)
            {
                //insert into preview_comments table
                col_name = "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no,entry_verify";
                col_value = "'" + ccode + "','";
                col_value += Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "'," + result + ",'Yes'";
                string table_name2 = "preview_comments";
                dbcommand.CommandText = SchemaName + ".sptblmutregister_all";
                dbcommand.CommandType = CommandType.StoredProcedure;
                dbHandler.SetInParameter(dbcommand, "@para_schema_name", DbType.String, SchemaName);
                dbHandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, table_name2);
                dbHandler.SetInParameter(dbcommand, "@para_column_name", DbType.String, col_name);
                dbHandler.SetInParameter(dbcommand, "@para_column_value", DbType.String, col_value);
                intmut_kharedi_buyer = dbcommand.ExecuteNonQuery();
                dbcommand.Parameters.Clear();
            }


            if (intmut_register == 0 || intmut_kharedi == 0 || intmut_kharedi_seller == 0 || intmut_kharedi_buyer == 0)
            {
                lblMessage.Text = "माहिती साठवली नाही";
                dbcommand.Transaction.Rollback();
                return false;
            }
            else
            {
                lblMessage.Text = "माहिती साठवली फ़्रेरफ़ार क्रमांक . " + result;
                return true;
            }


        }

        public void funcRollBackEntry(string DataBaseName, string SchemaName, string ccode, int mut_no, string loginid)
        {

            DataBaseHandler dbhandler = new DataBaseHandler(objUser);
            string[] tablename = { "mut_kharedi", "mut_kharedi_seller", "mut_kharedi_buyer", "mutregister", "mut_deal" };
            for (int i = 0; i <= 4; i++)
            {
                DbCommand dbcommand = dbhandler.SetCommandText(SchemaName + ".sp_delete_em", CommandType.StoredProcedure);
                dbhandler.SetInParameter(dbcommand, "@para_table_name", DbType.String, SchemaName + "." + tablename[i]);
                dbhandler.SetInParameter(dbcommand, "@para_condition_column", DbType.String, "ccode='" + ccode + "' and mut_no=" + mut_no);
                dbhandler.SetInParameter(dbcommand, "@para_login_id", DbType.String, loginid);
                dbhandler.SetInParameter(dbcommand, "@para_app_name", DbType.String, "eMutation");
                int check = dbhandler.ExecuteNonQuery(dbcommand);
                dbcommand.Parameters.Clear();
            }

            //string deletequery = "Delete from "+SchemaName+"."+ tablename[i] + " where ccode='" + ccode + "' and mut_no=" + mut_no;
            //string deletequery = "Delete from " + SchemaName + "." + tablename[i] + " where ccode=@ccode and mut_no=@mut_no";


            //dbhandler.SetInParameter(dbcommand, "@ccode", DbType.String, ccode);
            //dbhandler.SetInParameter(dbcommand, "@mut_no", DbType.Int32, mut_no);
            //int check = dbhandler.ExecuteNonQuery(dbcommand);

        }


        public string precertifySurveyExchange(objCertify surveyExchange, DbCommand dbCmd4)
        {
            //This is a flag that will be used to return a success / failure of the certification logic in the pgEntryVerify page
            //By default we set it to true and in case if an error occurs then we return a false
            surveyExchange.Flag = "true";

            //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
            //this objUser contains database name,district code, user name and user type
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            userid = surveyExchange.User;

            //Here we fetch all survey numbers of current mutation which are yet not certified
            //for this we use condition or_code4<>2 and  means uncertified state 
            ds = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".mut_kharedi", "*", "mut_no=" + surveyExchange.Val + " and ccode = '" + surveyExchange.Ccode + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                //loop on all surveys
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = surveyExchange.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = surveyExchange.Schema;
                    history.Database = surveyExchange.Database;
                    history.Val = surveyExchange.Val;
                    history.User = surveyExchange.User;
                    //insert mut_no in form7_mut_no table for both curvey
                    objclscommonfunedit.funInserSingleValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_mut_no", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mutation_no, marked, old_mut_no, mut_no", "'" + history.Ccode + "',0,'" + history.Pin + "','" + history.Pin1 + "','" + history.Pin2 + "','" + history.Pin3 + "','" + history.Pin4 + "','" + history.Pin5 + "','" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "', " + history.Val + ",''," + history.Val + "," + history.Val, ref dbCmd4);

                }

                //select records of first survye from form7 table and assign it to ds7
                ds7 = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7", "*", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");
                //select records of first survye from form7_area table and assign it to ds7_area
                ds7_area = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7_area", "*", " ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");
                //select records of first survye from form7_khata table and assign it to ds7_khata
                ds7_khata = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7_khata", "*", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");
                //select records of first survye from form7_mut_no table and assign it to ds7_mut_no
                ds7_mutno = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7_mut_no", "*", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");
                //select records of first survye from form7_orights table and assign it to ds7_orights
                ds7_orights = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".form7_orights", "*", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "");

                //delete first survey records from pre_form7
                objclscommonfunedit.funDeleteRecord(surveyExchange.Database, surveyExchange.Schema + ".pre_form7", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", ref dbCmd4);
                //delete first survey records from pre_form7_area
                objclscommonfunedit.funDeleteRecord(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_area", " ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", ref dbCmd4);
                //delete first survey records from pre_form7_khata
                objclscommonfunedit.funDeleteRecord(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_khata", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", ref dbCmd4);
                //delete first survey records from pre_form7_mut_no
                objclscommonfunedit.funDeleteRecord(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_mut_no", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", ref dbCmd4);
                //delete first survey records from pre_form7_orights
                objclscommonfunedit.funDeleteRecord(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_orights", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", ref dbCmd4);

                //update second survey pins by first survey pins in pre_form7 table
                objclscommonfunedit.funUpdateValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", ref dbCmd4);
                //update second survey pins by first survey pins in pre_form7_area table
                objclscommonfunedit.funUpdateValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_area", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", " ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", ref dbCmd4);
                //update second survey pins by first survey pins in pre_form7_khata table
                objclscommonfunedit.funUpdateValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_khata", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", ref dbCmd4);
                //update second survey pins by first survey pins in pre_form7_mut_no table
                objclscommonfunedit.funUpdateValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_mut_no", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", ref dbCmd4);
                //update second survey pins by first survey pins in pre_form7_orights table
                objclscommonfunedit.funUpdateValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_orights", "pin='" + Convert.ToString(ds.Tables[0].Rows[0]["pin"]) + "' , pin1='" + Convert.ToString(ds.Tables[0].Rows[0]["pin1"]) + "' , pin2='" + Convert.ToString(ds.Tables[0].Rows[0]["pin2"]) + "' , pin3='" + Convert.ToString(ds.Tables[0].Rows[0]["pin3"]) + "' , pin4='" + Convert.ToString(ds.Tables[0].Rows[0]["pin4"]) + "' , pin5='" + Convert.ToString(ds.Tables[0].Rows[0]["pin5"]) + "' ,pin6='" + Convert.ToString(ds.Tables[0].Rows[0]["pin6"]) + "' , pin7='" + Convert.ToString(ds.Tables[0].Rows[0]["pin7"]) + "' , pin8='" + Convert.ToString(ds.Tables[0].Rows[0]["pin8"]) + "'", "ccode = '" + surveyExchange.Ccode + "' and pin='" + Convert.ToString(ds.Tables[0].Rows[1]["pin"]) + "' and pin1='" + Convert.ToString(ds.Tables[0].Rows[1]["pin1"]) + "' and pin2='" + Convert.ToString(ds.Tables[0].Rows[1]["pin2"]) + "' and pin3='" + Convert.ToString(ds.Tables[0].Rows[1]["pin3"]) + "' and pin4='" + Convert.ToString(ds.Tables[0].Rows[1]["pin4"]) + "' and pin5='" + Convert.ToString(ds.Tables[0].Rows[1]["pin5"]) + "' and pin6='" + Convert.ToString(ds.Tables[0].Rows[1]["pin6"]) + "' and pin7='" + Convert.ToString(ds.Tables[0].Rows[1]["pin7"]) + "' and pin8='" + Convert.ToString(ds.Tables[0].Rows[1]["pin8"]) + "'", ref dbCmd4);

                //if ds7 is not null then insert records of ds7 into pre_form7 but use second survey pins insted of first survey pins
                if (ds7 != null && ds7.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7.Tables[0].Rows)
                    {
                        objclscommonfunedit.funInserSingleValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, tenure_code, tenure_sub_code, tenure_sub_code1,land_usage_code, land_usage_sub_code, land_usage_text, local_name, boundry_id, khand_no, khand_date, land_usage_mut_no, username, marked, old_mut_no, mut_no", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "','" + dr["khata_no"] + "'," + dr["tenure_code"] + "," + dr["tenure_sub_code"] + "," + dr["tenure_sub_code1"] + "," + dr["land_usage_code"] + "," + dr["land_usage_sub_code"] + ",'" + dr["land_usage_text"] + "','" + dr["local_name"] + "','" + dr["boundry_id"] + "','" + dr["khand_no"] + "','" + dr["khand_date"] + "'," + dr["land_usage_mut_no"] + ",'" + dr["username"] + "','" + dr["marked"] + "'," + dr["old_mut_no"] + "," + dr["mut_no"], ref dbCmd4);
                    }
                }
                //if ds7_area is not null then insert records of ds7_area into pre_form7_area but use second survey pins insted of first survey pins
                if (ds7_area != null && ds7_area.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7_area.Tables[0].Rows)
                    {
                        objclscommonfunedit.funInserSingleValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_area", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, jirayat_area_h, jirayat_area_r, jirayat_area_sqm, bagayat_area_h, bagayat_area_r, bagayat_area_sqm, tari_area_h, tari_area_r, tari_area_sqm, varkas_area_h, varkas_area_r, varkas_area_sqm, itar_area_h, itar_area_r, itar_area_sqm, total_area_h, total_area_r, total_area_sqm, net_culti_area_h, assessment, judi, potkharaba_a_h, potkharaba_a_r, potkharaba_a_sqm, potkharaba_b_h, potkharaba_b_r, potkharaba_b_sqm, total_potkharaba_h, total_potkharaba_r, total_potkharaba_sqm, na_area_h, na_assessment, na_mut_no, marked, old_mut_no, mut_no", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "'," + dr["jirayat_area_h"] + "," + dr["jirayat_area_r"] + "," + dr["jirayat_area_sqm"] + "," + dr["bagayat_area_h"] + "," + dr["bagayat_area_r"] + "," + dr["bagayat_area_sqm"] + "," + dr["tari_area_h"] + "," + dr["tari_area_r"] + "," + dr["tari_area_sqm"] + "," + dr["varkas_area_h"] + "," + dr["varkas_area_r"] + "," + dr["varkas_area_sqm"] + "," + dr["itar_area_h"] + "," + dr["itar_area_r"] + "," + dr["itar_area_sqm"] + "," + dr["total_area_h"] + "," + dr["total_area_r"] + "," + dr["total_area_sqm"] + "," + dr["net_culti_area_h"] + "," + dr["assessment"] + "," + dr["judi"] + "," + dr["potkharaba_a_h"] + "," + dr["potkharaba_a_r"] + "," + dr["potkharaba_a_sqm"] + "," + dr["potkharaba_b_h"] + "," + dr["potkharaba_b_r"] + "," + dr["potkharaba_b_sqm"] + "," + dr["total_potkharaba_h"] + "," + dr["total_potkharaba_r"] + "," + dr["total_potkharaba_sqm"] + "," + dr["na_area_h"] + "," + dr["na_assessment"] + "," + dr["na_mut_no"] + ",'" + dr["marked"] + "'," + dr["old_mut_no"] + "," + dr["mut_no"], ref dbCmd4);
                    }
                }
                //if ds7_khata is not null then insert records of ds7_khata into pre_form7_khata but use second survey pins insted of first survey pins
                if (ds7_khata != null && ds7_khata.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7_khata.Tables[0].Rows)
                    {
                        objclscommonfunedit.funInserSingleValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_khata", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h, assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "','" + dr["khata_no"] + "','" + dr["fname"] + "','" + dr["mname"] + "','" + dr["lname"] + "'," + dr["usrno"] + "," + dr["total_area_h"] + "," + dr["assessment"] + "," + dr["anne"] + "," + dr["pai"] + "," + dr["mut_no"] + ",'" + dr["topan_name"] + "','" + dr["marked"] + "'," + dr["old_mut_no"] + "," + dr["nave_area"] + "," + dr["nave_assessment"] + "," + dr["nave_anne"] + "," + dr["nave_pai"] + ",'" + dr["khata_type"] + "'," + dr["potkharaba"], ref dbCmd4);
                    }
                }
                //if ds7_mutno is not null then insert records of ds7_mutno into pre_form7_mut_no but use second survey pins insted of first survey pins
                if (ds7_mutno != null && ds7_mutno.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7_mutno.Tables[0].Rows)
                    {

                        objclscommonfunedit.funInserSingleValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_mut_no", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mutation_no, marked, old_mut_no, mut_no", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "', " + dr["mutation_no"] + ",'" + dr["marked"] + "'," + dr["old_mut_no"] + "," + dr["mut_no"], ref dbCmd4);
                    }
                }
                //if ds7_orights is not null then insert records of ds7_orights into pre_form7_orights but use second survey pins insted of first survey pins
                if (ds7_orights != null && ds7_orights.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds7_orights.Tables[0].Rows)
                    {
                        objclscommonfunedit.funInserSingleValue(surveyExchange.Database, surveyExchange.Schema + ".pre_form7_orights", "ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8, other_rights_code, other_rights_sub_code, other_rights_text,khata_no, tenant_name, total_area_h, rent, mut_no, usrno, assessment, marked, old_mut_no", "'" + dr["ccode"] + "'," + dr["numeric_pin"] + ",'" + ds.Tables[0].Rows[1]["pin"] + "','" + ds.Tables[0].Rows[1]["pin1"] + "','" + ds.Tables[0].Rows[1]["pin2"] + "','" + ds.Tables[0].Rows[1]["pin3"] + "','" + ds.Tables[0].Rows[1]["pin4"] + "','" + ds.Tables[0].Rows[1]["pin5"] + "','" + ds.Tables[0].Rows[1]["pin6"] + "','" + ds.Tables[0].Rows[1]["pin7"] + "','" + ds.Tables[0].Rows[1]["pin8"] + "', " + dr["other_rights_code"] + "," + dr["other_rights_sub_code"] + ",'" + dr["other_rights_text"] + "','" + dr["khata_no"] + "','" + dr["tenant_name"] + "'," + dr["total_area_h"] + "," + dr["rent"] + "," + dr["mut_no"] + "," + dr["usrno"] + "," + dr["assessment"] + ",'" + dr["marked"] + "'," + dr["old_mut_no"], ref dbCmd4);
                    }
                }
            }

            return "true";

        }


        public string certifyVillageNameChange(objCertify surveyExchange,string district_code,string taluka_code, DbCommand dbCmd4)
        {

            //This is a flag that will be used to return a success / failure of the certification logic in the pgEntryVerify page
            //By default we set it to true and in case if an error occurs then we return a false
            surveyExchange.Flag = "true";

            //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
            //this objUser contains database name,district code, user name and user type

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            userid = surveyExchange.User;

            //Here we fetch all survey numbers of current mutation which are yet not certified
            //for this we use condition or_code4<>2 and  means uncertified state          
            ds = objclscommonfunedit.funReturnDataSet(surveyExchange.Database, surveyExchange.Schema + ".mut_kharedi", "*", "mut_no=" + surveyExchange.Val + " and ccode = '" + surveyExchange.Ccode + "' and or_code4<>2", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                //Here we loop through the ds and save the records in the history schema for important 7 related tables
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    //Assignment of values to properties of history class object 
                    history.Ccode = surveyExchange.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = surveyExchange.Schema;
                    history.Database = surveyExchange.Database;
                    history.Val = surveyExchange.Val;
                    history.User = surveyExchange.User;
                    //Here we invoke the insert function present in the clsHistory class which actually inserts
                    //data from the important 7 related tables into the history schema's 7 related tables
                    objHistory.insertdata_history(history, dbCmd4);
                }
                string village_name_new = objclscommonfunedit.funReturnSingleValue(surveyExchange.Database, surveyExchange.Schema + ".mut_kharedi_buyer","distinct buyer_fname","ccode='"+surveyExchange.Ccode+"' and mut_no="+surveyExchange.Val,"");
                objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".form7_mut_no", "", "(select distinct ccode, 0, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, " + surveyExchange.Val + ", '', 0, " + surveyExchange.Val + " from " + history.Schema + ".form7 where ccode='" + history.Ccode + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".form7_khata where ccode='" + history.Ccode + "' and khata_no='500001')  and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) not in (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".form7_mut_no where ccode='" + history.Ccode + "' and mutation_no=" + surveyExchange.Val + ")) ", ref dbCmd4);
             
                //eferfar database
                 objclscommonfunedit.funInserSingleValue(history.Database, history.Schema , "rcis_uni.tbl_village_name_change", "", "(select distinct ccode, district_code, taluka_code, village_name,now()  from " + history.Schema + ".m_village_census where ccode='" + history.Ccode + "' ) ", ref dbCmd4);
                 objclscommonfunedit.funUpdateValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".m_village_census", "village_name='"+village_name_new+"'", "ccode = '" + surveyExchange.Ccode + "'", userid, ref dbCmd4);
                //LinkageDB
                 objclscommonfunedit.funUpdateValue( "rcis_uni.m_village_census", "village_name='" + village_name_new + "'", "ccode = '" + surveyExchange.Ccode + "'");
               
                ////DSP
                // objclscommonfunedit.funInserSingleRecord_dsp(history.Database, history.Schema, "rcis_uni.tbl_village_name_change", "", "(select distinct ccode, district_code, taluka_code, village_name,now()  from " + history.Schema + ".m_village_census where ccode='" + history.Ccode + "' ) ");
                // objclscommonfunedit.funUpdateValueDSP(surveyExchange.Database, surveyExchange.Schema + ".m_village_census", "village_name='" + village_name_new + "'", "ccode = '" + surveyExchange.Ccode + "'");
              
                 //DSP LinkageDB
                // objclscommonfunedit.funUpdateValueDSP("rcis_uni.m_village_census", "village_name='" + village_name_new + "'", "ccode = '" + surveyExchange.Ccode + "'");
                // objclscommonfunedit.funUpdateValueDSPPAY("rcis_uni.m_village_census", "village_name='" + village_name_new + "'", "ccode = '" + surveyExchange.Ccode + "'");
               
                 objclscommonfunedit.funUpdateValueSevarthID(surveyExchange.Database, surveyExchange.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + surveyExchange.Ccode + "'and  mut_no=" + surveyExchange.Val, userid, ref dbCmd4);

                
                return "true";

            }
            return "false";
        }
    }
}

