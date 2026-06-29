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
   public class clsBojaKamiKarane
    {
        clscommonfunedit objclscommonfunedit ;
        clsHistory objHistory;
        objCertify history = new objCertify();
        DataSet ds = new DataSet();
        DataSet dsMutKharedi = new DataSet();
        DataSet dsMutKharediBuyer = new DataSet();
        DataSet dsMutOtherRights = new DataSet();       
        DataSet ds1 = new DataSet();
        DataSet ds8a = new DataSet();        
       
       string userid = "";

        clsUser objUser = new clsUser();

        public clsBojaKamiKarane(clsUser _objUser)
        {
            objUser = _objUser;
             objclscommonfunedit = new clscommonfunedit(objUser);
             objHistory = new clsHistory(objUser);
        }

        //mutation certification function (boja_kami) 
        //first parameter of function (boja_kami) contains information about mutation and village like mutation number,database name, schema name, ccode, village name,selected pin, current user etc.
        //second parameter of function is command object. Used to implement transaction      
       public string certifyBojaKamiKarane(objCertify bojaK, DbCommand dbCmd4)
        {


            //This is a flag that will be used to return a success / failure of the certification logic in the pgEntryVerify page
            //By default we set it to true and in case if an error occurs then we return a false          
                bojaK.Flag = "true";
           
           //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
                //this objUser contains database name,district code, user name and user type           
                DataBaseHandler dbHandler = new DataBaseHandler(objUser);

                //Here we fetch all survey numbers of current mutation which are yet not certified
                //for this we use condition or_code4<>2 and  means not certified state, aslo check for or_code3=66  to identify boja mutation entry
                // with table_name='M' which used to mark survey for perform single shot certification of multiple survyes          
                ds = objclscommonfunedit.funReturnDataSet(bojaK.Database, bojaK.Schema + ".mut_kharedi", "*", "mut_no=" + bojaK.Val + " and ccode = '" + bojaK.Ccode + "' and  pin='" + bojaK.Pin + "' and pin1='" + bojaK.Pin1 + "' and pin2='" + bojaK.Pin2 + "' and pin3='" + bojaK.Pin3 + "' and pin4='" + bojaK.Pin4 + "' and pin5='" + bojaK.Pin5 + "' and pin6='" + bojaK.Pin6 + "' and pin7='" + bojaK.Pin7 + "' and pin8='" + bojaK.Pin8 + "' and  or_code3 =69", "");

                //Here we fetch the login id (sevarth) of the current user (circle officer) as we need to save it in the audit table for application level auditing            
                userid = objclscommonfunedit.funReturnSingleValue(bojaK.Database, bojaK.Schema + ".m_officermast", "username", "ccode='" + bojaK.Ccode + "' and user_type='2'", "");
                
           if (ds.Tables[0].Rows.Count > 0)
                {
                    //assign boja mut_no (which is going to bracket) to old_mut_no_bracket
                    int old_mut_no_bracket = Convert.ToInt32(ds.Tables[0].Rows[0]["or_code1"]);

                    //Here we loop through the ds and save the records in the history schema for important 7 related tables              
                    for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                    {
                        //Assignment of values to properties of history class object
                        history.Ccode = bojaK.Ccode;
                        history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                        history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                        history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                        history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                        history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                        history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                        history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                        history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                        history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                        history.Schema = bojaK.Schema;
                        history.Database = bojaK.Database;
                        history.Val = bojaK.Val;
                        history.User = bojaK.User;
                        //Here we invoke the insert function present in the clsHistory class which actually inserts
                        //data from the important 7 related tables into the history schema's 7 related tables                   
                        objHistory.insertdata_history(history, dbCmd4);
                    }

                    //select records from mut_kharedi_buyer using survey, mut_no and buyer_doc_type1=57 in condition                   
                    ds1 = objclscommonfunedit.funReturnDataSet(bojaK.Database, bojaK.Schema + ".mut_kharedi_buyer", "*", "mut_no='" + bojaK.Val + "' and ccode = '" + bojaK.Ccode + "'and  pin='" + bojaK.Pin + "' and pin1='" + bojaK.Pin1 + "' and pin2='" + bojaK.Pin2 + "' and pin3='" + bojaK.Pin3 + "' and pin4='" + bojaK.Pin4 + "' and pin5='" + bojaK.Pin5 + "' and pin6='" + bojaK.Pin6 + "' and pin7='" + bojaK.Pin7 + "' and pin8='" + bojaK.Pin8 + "' and buyer_doc_type1=57", "");
                        if (ds1.Tables[0].Rows.Count > 0)
                        {
                            for (int k = 0; k <= ds1.Tables[0].Rows.Count - 1; k++)
                            {

                                //objclscommonfunedit.funUpdateValue(bojaK.Database, bojaK.Schema + ".form7_orights", "marked='Y' ", "ccode='" + bojaK.Ccode + "' and pin='" + ds1.Tables[0].Rows[k][28].ToString() + "' and pin1='" + ds1.Tables[0].Rows[k][29].ToString() + "' and pin2='" + ds1.Tables[0].Rows[k][30].ToString() + "' and pin3='" + ds1.Tables[0].Rows[k][31].ToString() + "' and pin4='" + ds1.Tables[0].Rows[k][32].ToString() + "' and pin5='" + ds1.Tables[0].Rows[k][33].ToString() + "' and pin6='" + ds1.Tables[0].Rows[k][34].ToString() + "' and pin7='" + ds1.Tables[0].Rows[k][35].ToString() + "' and pin8='" + ds1.Tables[0].Rows[k][36].ToString() + "' and mut_no='" + old_mut_no_bracket + "'", ref dbCmd4);
                                //update marked='Y' of form7_orights where mut_no='" + old_mut_no_bracket + "' for selected survey number
                                objclscommonfunedit.funUpdateValueSevarthID(bojaK.Database, bojaK.Schema + ".form7_orights", "marked='Y' ,mut_no="+bojaK.Val+",old_mut_no=mut_no", "ccode='" + bojaK.Ccode + "' and pin='" + ds1.Tables[0].Rows[k][28].ToString() + "' and pin1='" + ds1.Tables[0].Rows[k][29].ToString() + "' and pin2='" + ds1.Tables[0].Rows[k][30].ToString() + "' and pin3='" + ds1.Tables[0].Rows[k][31].ToString() + "' and pin4='" + ds1.Tables[0].Rows[k][32].ToString() + "' and pin5='" + ds1.Tables[0].Rows[k][33].ToString() + "' and pin6='" + ds1.Tables[0].Rows[k][34].ToString() + "' and pin7='" + ds1.Tables[0].Rows[k][35].ToString() + "' and pin8='" + ds1.Tables[0].Rows[k][36].ToString() + "' and mut_no='" + old_mut_no_bracket + "'", userid, ref dbCmd4);

                                //objclscommonfunedit.funInserSingleValue(bojaK.Database, bojaK.Schema + ".form7_orights", "ccode,numeric_pin,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,mut_no,usrno,old_mut_no", "'" + bojaK.Ccode + "'," + ds1.Tables[0].Rows[k]["pin"].ToString() + ",'" + ds1.Tables[0].Rows[k]["pin"].ToString() + "','" + ds1.Tables[0].Rows[k]["pin1"].ToString() + "', '" + ds1.Tables[0].Rows[k]["pin2"].ToString() + "','" + ds1.Tables[0].Rows[k]["pin3"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin4"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin5"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin6"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin7"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin8"].ToString() + "','" + ds1.Tables[0].Rows[k]["tenure_code"].ToString() + "','" + ds1.Tables[0].Rows[k]["tenure_sub_code"] + "','" + ds1.Tables[0].Rows[k]["mut_no"] + "','" + ds1.Tables[0].Rows[k]["usrno"] + "'," + old_mut_no_bracket, ref dbCmd4);
                               // objclscommonfunedit.funInserSingleValueSevarthID(bojaK.Database, bojaK.Schema + ".form7_orights", "ccode,numeric_pin,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,mut_no,usrno,old_mut_no", "'" + bojaK.Ccode + "'," + ((Regex.Replace(ds1.Tables[0].Rows[k]["pin"].ToString(), "[^0-9]+", string.Empty) == String.Empty) ? "0" : Regex.Replace(ds1.Tables[0].Rows[k]["pin"].ToString(), "[^0-9]+", string.Empty)) + ",'" + ds1.Tables[0].Rows[k]["pin"].ToString() + "','" + ds1.Tables[0].Rows[k]["pin1"].ToString() + "', '" + ds1.Tables[0].Rows[k]["pin2"].ToString() + "','" + ds1.Tables[0].Rows[k]["pin3"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin4"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin5"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin6"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin7"].ToString() + "' ,'" + ds1.Tables[0].Rows[k]["pin8"].ToString() + "','105','" + ds1.Tables[0].Rows[k]["tenure_sub_code"] + "','" + ds1.Tables[0].Rows[k]["mut_no"] + "','" + ds1.Tables[0].Rows[k]["usrno"] + "'," + old_mut_no_bracket, userid, ref dbCmd4);
                                //this.funForm7_MutEntry(bojaK.Ccode, Convert.ToString(old_mut_no_bracket), ds1.Tables[0].Rows[k][28].ToString(), ds1.Tables[0].Rows[k][29].ToString(), ds1.Tables[0].Rows[k][30].ToString(), ds1.Tables[0].Rows[k][31].ToString(), ds1.Tables[0].Rows[k][32].ToString(), ds1.Tables[0].Rows[k][33].ToString(), ds1.Tables[0].Rows[k][34].ToString(), ds1.Tables[0].Rows[k][35].ToString(), ds1.Tables[0].Rows[k][36].ToString());

                               }
                        }
                       
                    }      
                    //update or_code4=2 of mut_kharedi for current survey (certification flag)                       
                    objclscommonfunedit.funUpdateValueSevarthID(bojaK.Database, bojaK.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + bojaK.Ccode + "'and  mut_no=" + Convert.ToInt32(bojaK.Val) + " and pin='" + bojaK.Pin + "' and pin1='" + bojaK.Pin1 + "' and pin2='" + bojaK.Pin2 + "' and pin3='" + bojaK.Pin3 + "' and pin4='" + bojaK.Pin4 + "' and pin5='" + bojaK.Pin5 + "' and pin6='" + bojaK.Pin6 + "' and pin7='" + bojaK.Pin7 + "' and pin8='" + bojaK.Pin8 + "'", userid, ref dbCmd4);
             
           return "true";
           

        }

       // this function is used to generate preview after mutation entry is saved
       // logic is as same as certification function except some point mentioned below
       // 1. history function is not called
       // 2. audit maintaning functions are not used
       // 3. in preview code we used pre tables to show desired effects which are exact replica of 7 tables
       // 4. in preview we are not updating any mutation data for certification flags like mutation certified/rejected, effects are correct / incorrect etc
       //    no main table of 7/12 are updated here - only the post certification 7/12 from preview temp tables is shown to user
       public string precertifyBojaKamiKarane(objCertify bojaK, DbCommand dbCmd4)
       {
           
          
               bojaK.Flag = "true";

               DataBaseHandler dbHandler = new DataBaseHandler(objUser);             

               ds = objclscommonfunedit.funReturnDataSet(bojaK.Database, bojaK.Schema + ".mut_kharedi", "*", "mut_no=" + bojaK.Val + " and ccode = '" + bojaK.Ccode + "'and  or_code3 =69", "");

               if (ds.Tables[0].Rows.Count > 0)
               {
                   int old_mut_no_bracket = Convert.ToInt32(ds.Tables[0].Rows[0]["or_code1"]);
                   for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                   {
                       ds1 = objclscommonfunedit.funReturnDataSet(bojaK.Database, bojaK.Schema + ".mut_kharedi_buyer", "*", "mut_no='" + bojaK.Val + "' and ccode = '" + bojaK.Ccode + "'and pin='" + ds.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + ds.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + ds.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + ds.Tables[0].Rows[i]["pin8"].ToString() + "' and buyer_doc_type1=57", "");
                       if (ds1.Tables[0].Rows.Count > 0)
                       {
                           for (int k = 0; k <= ds1.Tables[0].Rows.Count - 1; k++)
                           {

                               objclscommonfunedit.funUpdateValue(bojaK.Database, bojaK.Schema + ".pre_form7_orights", "marked='Y'  ,mut_no=" + bojaK.Val + ",old_mut_no=mut_no ", "ccode='" + bojaK.Ccode + "' and pin='" + ds1.Tables[0].Rows[k][28].ToString() + "' and pin1='" + ds1.Tables[0].Rows[k][29].ToString() + "' and pin2='" + ds1.Tables[0].Rows[k][30].ToString() + "' and pin3='" + ds1.Tables[0].Rows[k][31].ToString() + "' and pin4='" + ds1.Tables[0].Rows[k][32].ToString() + "' and pin5='" + ds1.Tables[0].Rows[k][33].ToString() + "' and pin6='" + ds1.Tables[0].Rows[k][34].ToString() + "' and pin7='" + ds1.Tables[0].Rows[k][35].ToString() + "' and pin8='" + ds1.Tables[0].Rows[k][36].ToString() + "' and mut_no='" + old_mut_no_bracket + "'", ref dbCmd4);

                               //objclscommonfunedit.funInserSingleValue(bojaK.Database, bojaK.Schema + ".pre_form7_orights", "ccode,numeric_pin,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,mut_no,usrno,old_mut_no", "'" + bojaK.Ccode + "','" + ((Regex.Replace(ds1.Tables[0].Rows[k]["pin"].ToString(), "[^0-9]+", string.Empty) == String.Empty) ? "0" : Regex.Replace(ds1.Tables[0].Rows[k]["pin"].ToString(), "[^0-9]+", string.Empty)) + "','" + ds1.Tables[0].Rows[k][28].ToString() + "','" + ds1.Tables[0].Rows[k][29].ToString() + "', '" + ds1.Tables[0].Rows[k][30].ToString() + "','" + ds1.Tables[0].Rows[k][31].ToString() + "' ,'" + ds1.Tables[0].Rows[k][32].ToString() + "' ,'" + ds1.Tables[0].Rows[k][33].ToString() + "' ,'" + ds1.Tables[0].Rows[k][34].ToString() + "' ,'" + ds1.Tables[0].Rows[k][35].ToString() + "' ,'" + ds1.Tables[0].Rows[k][36].ToString() + "','105','" + ds1.Tables[0].Rows[k][42] + "','" + ds1.Tables[0].Rows[k][1] + "','" + ds1.Tables[0].Rows[k][24] + "'," + old_mut_no_bracket, ref dbCmd4);
                               //this.funForm7_MutEntry(bojaK.Ccode, Convert.ToString(old_mut_no_bracket), ds1.Tables[0].Rows[k][28].ToString(), ds1.Tables[0].Rows[k][29].ToString(), ds1.Tables[0].Rows[k][30].ToString(), ds1.Tables[0].Rows[k][31].ToString(), ds1.Tables[0].Rows[k][32].ToString(), ds1.Tables[0].Rows[k][33].ToString(), ds1.Tables[0].Rows[k][34].ToString(), ds1.Tables[0].Rows[k][35].ToString(), ds1.Tables[0].Rows[k][36].ToString());
                           }
                          
                       }
                     

                   }

               }
              

               return "true";
         

       }

       // this function is used to generate preview before mutation entry is save
       // logic is as same as certification function except some point mentioned below
       // 1. history function is not called
       // 2. audit maintaning functions are not used
       // 3. in preview code we used pre and verify tables to show desired effects which are exact replica of 7 and mut tables respectively
       // 4. in preview we are not updating any mutation data for certification flags like mutation certified/rejected, effects are correct / incorrect etc
       //   no main table of 7/12 are updated here - only the post certification 7/12 from preview temp tables is shown to user
     
       public string precertifyBojaKamiKarane_verify(objCertify bojaK, DbCommand dbCmd4)
       {
           
          
               bojaK.Flag = "true";

               DataBaseHandler dbHandler = new DataBaseHandler(objUser);


               ds = objclscommonfunedit.funReturnDataSet(bojaK.Database, bojaK.Schema + ".verify_mut_kharedi", "*", "mut_no=" + bojaK.Val + " and ccode = '" + bojaK.Ccode + "'and  or_code3 =69", "");

               if (ds.Tables[0].Rows.Count > 0)
               {
                   int old_mut_no_bracket = Convert.ToInt32(ds.Tables[0].Rows[0]["or_code1"]);
                   for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                   {
                       ds1 = objclscommonfunedit.funReturnDataSet(bojaK.Database, bojaK.Schema + ".verify_mut_kharedi_buyer", "*", "mut_no='" + bojaK.Val + "' and ccode = '" + bojaK.Ccode + "'and pin='" + ds.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + ds.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + ds.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + ds.Tables[0].Rows[i]["pin8"].ToString() + "' and buyer_doc_type1=57", "");
                       if (ds1.Tables[0].Rows.Count > 0)
                       {
                           for (int k = 0; k <= ds1.Tables[0].Rows.Count - 1; k++)
                           {
                               objclscommonfunedit.funUpdateValue(bojaK.Database, bojaK.Schema + ".pre_form7_orights", "marked='Y',mut_no=" + bojaK.Val + ",old_mut_no=mut_no ", "ccode='" + bojaK.Ccode + "' and pin='" + ds1.Tables[0].Rows[k][28].ToString() + "' and pin1='" + ds1.Tables[0].Rows[k][29].ToString() + "' and pin2='" + ds1.Tables[0].Rows[k][30].ToString() + "' and pin3='" + ds1.Tables[0].Rows[k][31].ToString() + "' and pin4='" + ds1.Tables[0].Rows[k][32].ToString() + "' and pin5='" + ds1.Tables[0].Rows[k][33].ToString() + "' and pin6='" + ds1.Tables[0].Rows[k][34].ToString() + "' and pin7='" + ds1.Tables[0].Rows[k][35].ToString() + "' and pin8='" + ds1.Tables[0].Rows[k][36].ToString() + "' and mut_no='" + old_mut_no_bracket + "'", ref dbCmd4);

                              // objclscommonfunedit.funInserSingleValue(bojaK.Database, bojaK.Schema + ".pre_form7_orights", "ccode,numeric_pin,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,mut_no,usrno,old_mut_no", "'" + bojaK.Ccode + "','" + ((Regex.Replace(ds1.Tables[0].Rows[k]["pin"].ToString(), "[^0-9]+", string.Empty) == String.Empty) ? "0" : Regex.Replace(ds1.Tables[0].Rows[k]["pin"].ToString(), "[^0-9]+", string.Empty)) + "','" + ds1.Tables[0].Rows[k][28].ToString() + "','" + ds1.Tables[0].Rows[k][29].ToString() + "', '" + ds1.Tables[0].Rows[k][30].ToString() + "','" + ds1.Tables[0].Rows[k][31].ToString() + "' ,'" + ds1.Tables[0].Rows[k][32].ToString() + "' ,'" + ds1.Tables[0].Rows[k][33].ToString() + "' ,'" + ds1.Tables[0].Rows[k][34].ToString() + "' ,'" + ds1.Tables[0].Rows[k][35].ToString() + "' ,'" + ds1.Tables[0].Rows[k][36].ToString() + "','105','" + ds1.Tables[0].Rows[k][42] + "','" + ds1.Tables[0].Rows[k][1] + "','" + ds1.Tables[0].Rows[k][24] + "'," + old_mut_no_bracket, ref dbCmd4);
                               //this.funForm7_MutEntry(bojaK.Ccode, Convert.ToString(old_mut_no_bracket), ds1.Tables[0].Rows[k][28].ToString(), ds1.Tables[0].Rows[k][29].ToString(), ds1.Tables[0].Rows[k][30].ToString(), ds1.Tables[0].Rows[k][31].ToString(), ds1.Tables[0].Rows[k][32].ToString(), ds1.Tables[0].Rows[k][33].ToString(), ds1.Tables[0].Rows[k][34].ToString(), ds1.Tables[0].Rows[k][35].ToString(), ds1.Tables[0].Rows[k][36].ToString());
                           }
                       
                       }
                   }

               }


              
               return "true";
          

       }
    }
}
