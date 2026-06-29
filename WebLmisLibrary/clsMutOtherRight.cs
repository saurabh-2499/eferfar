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
    public class clsMutOtherRight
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

        //constructor - used for intitialise other class objects
        public clsMutOtherRight(clsUser _objUser)
        {
            objUser = _objUser;
            objclscommonfunedit = new clscommonfunedit(objUser);
            objHistory = new clsHistory(objUser);
        }

        //mutation certification function (same effect in other rights) 
        //first parameter of function (or_mut) contains information about mutation and village like mutation number,database name, schema name, ccode, village name,selected pin, current user etc.
        //second parameter of function is command object. Used to implement transaction      
        public string certifyMutOtheRight(objCertify or_mut, DbCommand dbCmd4)
        {
            //cerated object of DBHandler class
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);

            //Here we fetch the login id (sevarth) of the current user (circle officer) as we need to save it in the audit table for application level auditing             
            userid = objclscommonfunedit.funReturnSingleValue(or_mut.Database, or_mut.Schema + ".m_officermast", "username", "ccode='" + or_mut.Ccode + "' and user_type='2' ", "");
           
                //Assignment of values to properties of history class object 
                    history.Ccode = or_mut.Ccode;                 
                    history.Schema = or_mut.Schema;
                    history.Database = or_mut.Database;
                    history.Val = or_mut.Val;
                    history.User = or_mut.User;
                    //Here we invoke the insert function present in the clsHistory class which actually inserts
                    //data from the important 7 related tables into the history schema's 7 related tables//
                    objHistory.insertdata_history(history, history.Val, dbCmd4);

                //here we inserting rows in form7_orights in single shot as per the mutation entry
                    objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + history.Schema + ".form7_orights (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,other_rights_code, other_rights_sub_code, tenant_name,mut_no) (select distinct ccode, 0, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, tenure_code,tenure_sub_code,buyer_name,mut_no from " + history.Schema + ".mut_kharedi_buyer where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select distinct pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and or_code4 in ('0','1'))) ", ref dbCmd4);
                        
                //here we update mut_status_code=2 and circle_id=userid of mutregister
                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mutregister", "mut_status_code=2,circle_id='" + history.User + "'", "ccode='" + history.Ccode + "' and mut_no='" + history.Val + "'", history.User, ref dbCmd4);
                //here we update or_code4=0    for all surveys of mut_kharedi
                objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mut_kharedi", "or_code4='2'", "ccode='" + history.Ccode + "' and mut_no='" + history.Val + "' and or_code4 in (0,1)", history.User, ref dbCmd4);

                    // }
               
          

            return "true";

        }

        // this function is used to generate preview after mutation entry is saved
        // logic is as same as certification function except some point mentioned below
        // 1. history function is not called
        // 2. audit maintaning functions are not used
        // 3. in preview code we used pre tables to show desired effects which are exact replica of 7 tables
        // 4. in preview we are not updating any mutation data for certification flags like mutation certified/rejected, effects are correct / incorrect etc
        //    no main table of 7/12 are updated here - only the post certification 7/12 from preview temp tables is shown to user
        public string precertifyMutOtheRight(objCertify or_mut, DbCommand dbCmd4)
        {

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            ds = objclscommonfunedit.funReturnDataSet(or_mut.Database, or_mut.Schema + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,ref_no2", "mut_no=" + or_mut.Val + " and ccode = '" + or_mut.Ccode + "' and pin='" + or_mut.Pin + "' and pin1='" + or_mut.Pin1 + "' and pin2='" + or_mut.Pin2 + "' and pin3='" + or_mut.Pin3 + "' and pin4='" + or_mut.Pin4 + "' and pin5='" + or_mut.Pin5 + "' and pin6='" + or_mut.Pin6 + "' and pin7='" + or_mut.Pin7 + "' and pin8='" + or_mut.Pin8 + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = or_mut.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = or_mut.Schema;
                    history.Database = or_mut.Database;
                    history.Val = or_mut.Val;
                    history.User = or_mut.User;

                    objclscommonfunedit.funExecuteQuery(history.Database,"insert into "+ history.Schema + ".pre_form7_orights (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,other_rights_code, other_rights_sub_code, tenant_name,mut_no) (select distinct ccode, 0, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, tenure_code,tenure_sub_code,buyer_name,mut_no from " + history.Schema + ".mut_kharedi_buyer where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select distinct pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and or_code4 in ('0','1'))) ", ref dbCmd4);
                  


                }

            }




            return "true";


        }
    }
}
