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

    public class clsGenericOtherRight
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

        public clsGenericOtherRight(clsUser _objUser)
        {
            objUser = _objUser;
            objclscommonfunedit = new clscommonfunedit(objUser);
            objHistory = new clsHistory(objUser);
        }
        public string precertifyGenericOtherRight(objCertify GenericOtherRight, DbCommand dbCmd4)
        {
            
            history.Flag = "true";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);

           // ds = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_kharedi", "distinct *", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "' and  pin='" + GenericOtherRight.Pin + "' and pin1='" + GenericOtherRight.Pin1 + "' and pin2='" + GenericOtherRight.Pin2 + "' and pin3='" + GenericOtherRight.Pin3 + "' and pin4='" + GenericOtherRight.Pin4 + "' and pin5='" + GenericOtherRight.Pin5 + "' and pin6='" + GenericOtherRight.Pin6 + "' and pin7='" + GenericOtherRight.Pin7 + "' and pin8='" + GenericOtherRight.Pin8 + "'", "");
            ds = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_kharedi", "distinct  ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "' and  pin='" + GenericOtherRight.Pin + "' and pin1='" + GenericOtherRight.Pin1 + "' and pin2='" + GenericOtherRight.Pin2 + "' and pin3='" + GenericOtherRight.Pin3 + "' and pin4='" + GenericOtherRight.Pin4 + "' and pin5='" + GenericOtherRight.Pin5 + "' and pin6='" + GenericOtherRight.Pin6 + "' and pin7='" + GenericOtherRight.Pin7 + "' and pin8='" + GenericOtherRight.Pin8 + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                //Here we loop through the ds and save the records in the history schema for important 7 related tables
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    //Assignment of values to properties of history class object 
                    history.Ccode = GenericOtherRight.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = GenericOtherRight.Schema;
                    history.Database = GenericOtherRight.Database;
                    history.Val = GenericOtherRight.Val;
                    history.User = GenericOtherRight.User;

                   // objHistory.insertdata_history(history, dbCmd4);

                    ds1 = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_other_rights_generic", "distinct *", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", "");
                    
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        //loop on buyers records
                        foreach(DataRow dr in ds1.Tables[0].Rows)
                        {
                            //if (dr["Type"].ToString() == "Entry")
                            if (dr["type"].ToString() == "Entry")
                            {
                              //  objclscommonfunedit.funDeleteRecord(GenericOtherRight.Database, GenericOtherRight.Schema + ".pre_form7_orights", "ccode = '" + GenericOtherRight.Ccode + "'and  mut_no=" + GenericOtherRight.Val + " and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "' and pin7='" + dr["pin7"].ToString() + "' and pin8='" + dr["pin8"].ToString() + "' and other_rights_code='" + dr["other_rights_code"] + "' and other_rights_sub_code='" + dr["other_rights_sub_code"] + "' and tenant_name='" + dr["other_rights_description"] + "' and usrno=" + dr["usrno"] + "", ref dbCmd4);
                                objclscommonfunedit.funInserSingleValue(GenericOtherRight.Database, GenericOtherRight.Schema + ".pre_form7_orights", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no,usrno", "'" + GenericOtherRight.Ccode + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "', '" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "' ,'" + dr["pin4"].ToString() + "' ,'" + dr["pin5"].ToString() + "' ,'" + dr["pin6"].ToString() + "' ,'" + dr["pin7"].ToString() + "' ,'" + dr["pin8"].ToString() + "','" + dr["other_rights_code"].ToString() + "','" + dr["other_rights_sub_code"] + "','" + dr["other_rights_description"] + "','" + GenericOtherRight.Val + "','" + dr["usrno"] + "'", ref dbCmd4);

                         //       objclscommonfunedit.funInserSingleValue(GenericOtherRight.Database, GenericOtherRight.Schema + ".pre_form7_orights", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no,usrno",
                               //     "'" + GenericOtherRight.Ccode + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "', '" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "' ,'" + dr["pin4"].ToString() + "' ,'" + dr["pin5"].ToString() + "' ,'" + dr["pin6"].ToString() + "' ,'" + dr["pin7"].ToString() + "' ,'" + dr["pin8"].ToString() + "','" + dr["other_rights_code"].ToString() + "','" + dr["other_rights_sub_code"] + "','" + dr["other_rights_description"] + "','" + dr["mut_no_orights"] + "','" + dr["usrno"] + "'", userid.ToString(), ref dbCmd4);
                            }
                            else
                            {
                                objclscommonfunedit.funUpdateValue(GenericOtherRight.Database, GenericOtherRight.Schema + ".pre_form7_orights", "marked='Y',mut_no=" + GenericOtherRight.Val + "", "ccode = '" + GenericOtherRight.Ccode + "'and  mut_no=" + dr["mut_no_orights"] + " and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "' and pin7='" + dr["pin7"].ToString() + "' and pin8='" + dr["pin8"].ToString() + "'  and other_rights_code='" + dr["other_rights_code"] + "' and other_rights_sub_code='" + dr["other_rights_sub_code"] + "' and tenant_name='" + dr["other_rights_description"] + "' and usrno=" + dr["usrno"] + "", ref dbCmd4);
                            }
                        }
                            
                            
                    }

                }
            }
            return "true"; 
        }

        public string certifyGenericOtherRightAllSurveys(objCertify GenericOtherRight, DbCommand dbCmd4)
        {
            history.Flag = "true";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            userid = objclscommonfunedit.funReturnSingleValue(GenericOtherRight.Database, GenericOtherRight.Schema + ".m_officermast", "username", "ccode='" + GenericOtherRight.Ccode + "' and user_type='2'", "");
            //ds = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_kharedi", "distinct *", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "'", "");

            // ds = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_kharedi", "distinct *", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "'  and  pin='" + GenericOtherRight.Pin + "' and pin1='" + GenericOtherRight.Pin1 + "' and pin2='" + GenericOtherRight.Pin2 + "' and pin3='" + GenericOtherRight.Pin3 + "' and pin4='" + GenericOtherRight.Pin4 + "' and pin5='" + GenericOtherRight.Pin5 + "' and pin6='" + GenericOtherRight.Pin6 + "' and pin7='" + GenericOtherRight.Pin7 + "' and pin8='" + GenericOtherRight.Pin8 + "'", "");

            ds = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_kharedi", "distinct  ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "'", "");
            if (ds.Tables[0].Rows.Count > 0)
            {
                //Here we loop through the ds and save the records in the history schema for important 7 related tables
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    //Assignment of values to properties of history class object 
                    history.Ccode = GenericOtherRight.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = GenericOtherRight.Schema;
                    history.Database = GenericOtherRight.Database;
                    history.Val = GenericOtherRight.Val;
                    history.User = GenericOtherRight.User;



                    ds1 = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_other_rights_generic", "distinct *", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", "");

                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        //loop on buyers records
                        foreach (DataRow dr in ds1.Tables[0].Rows)
                        {
                            //if (dr["Type"].ToString() == "Entry")
                            if (dr["type"].ToString() == "Entry")
                            {
                                //  objclscommonfunedit.funDeleteRecord(GenericOtherRight.Database, GenericOtherRight.Schema + ".form7_orights", "ccode = '" + GenericOtherRight.Ccode + "'and  mut_no=" + GenericOtherRight.Val + " and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "' and pin7='" + dr["pin7"].ToString() + "' and pin8='" + dr["pin8"].ToString() + "' and other_rights_code='" + dr["other_rights_code"] + "' and other_rights_sub_code='" + dr["other_rights_sub_code"] + "' and tenant_name='" + dr["other_rights_description"] + "' and usrno=" + dr["usrno"] + "", ref dbCmd4);
                                objclscommonfunedit.funInserSingleValue(GenericOtherRight.Database, GenericOtherRight.Schema + ".form7_orights", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no,usrno", "'" + GenericOtherRight.Ccode + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "', '" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "' ,'" + dr["pin4"].ToString() + "' ,'" + dr["pin5"].ToString() + "' ,'" + dr["pin6"].ToString() + "' ,'" + dr["pin7"].ToString() + "' ,'" + dr["pin8"].ToString() + "','" + dr["other_rights_code"].ToString() + "','" + dr["other_rights_sub_code"] + "','" + dr["other_rights_description"] + "','" + GenericOtherRight.Val + "','" + dr["usrno"] + "'", ref dbCmd4);
                            }
                            else
                            {
                                objclscommonfunedit.funUpdateValue(GenericOtherRight.Database, GenericOtherRight.Schema + ".form7_orights", "marked='Y',mut_no=" + GenericOtherRight.Val + "", "ccode = '" + GenericOtherRight.Ccode + "'and  mut_no=" + dr["mut_no_orights"] + " and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "' and pin7='" + dr["pin7"].ToString() + "' and pin8='" + dr["pin8"].ToString() + "'  and other_rights_code='" + dr["other_rights_code"] + "' and other_rights_sub_code='" + dr["other_rights_sub_code"] + "' and tenant_name='" + dr["other_rights_description"] + "' and usrno=" + dr["usrno"] + "", ref dbCmd4);
                            }
                        }


                    }
                }
            }
            return "true";
        }

        public string certifyGenericOtherRight(objCertify GenericOtherRight, DbCommand dbCmd4)
        {
            history.Flag = "true";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            userid = objclscommonfunedit.funReturnSingleValue(GenericOtherRight.Database, GenericOtherRight.Schema + ".m_officermast", "username", "ccode='" + GenericOtherRight.Ccode + "' and user_type='2'", "");
            //ds = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_kharedi", "distinct *", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "'", "");

           // ds = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_kharedi", "distinct *", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "'  and  pin='" + GenericOtherRight.Pin + "' and pin1='" + GenericOtherRight.Pin1 + "' and pin2='" + GenericOtherRight.Pin2 + "' and pin3='" + GenericOtherRight.Pin3 + "' and pin4='" + GenericOtherRight.Pin4 + "' and pin5='" + GenericOtherRight.Pin5 + "' and pin6='" + GenericOtherRight.Pin6 + "' and pin7='" + GenericOtherRight.Pin7 + "' and pin8='" + GenericOtherRight.Pin8 + "'", "");

            ds = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_kharedi", "distinct  ccode,mut_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "'  and  pin='" + GenericOtherRight.Pin + "' and pin1='" + GenericOtherRight.Pin1 + "' and pin2='" + GenericOtherRight.Pin2 + "' and pin3='" + GenericOtherRight.Pin3 + "' and pin4='" + GenericOtherRight.Pin4 + "' and pin5='" + GenericOtherRight.Pin5 + "' and pin6='" + GenericOtherRight.Pin6 + "' and pin7='" + GenericOtherRight.Pin7 + "' and pin8='" + GenericOtherRight.Pin8 + "'", "");
            if (ds.Tables[0].Rows.Count > 0)
            {
                //Here we loop through the ds and save the records in the history schema for important 7 related tables
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    //Assignment of values to properties of history class object 
                    history.Ccode = GenericOtherRight.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = GenericOtherRight.Schema;
                    history.Database = GenericOtherRight.Database;
                    history.Val = GenericOtherRight.Val;
                    history.User = GenericOtherRight.User;

                  

                    ds1 = objclscommonfunedit.funReturnDataSet(GenericOtherRight.Database, GenericOtherRight.Schema + ".mut_other_rights_generic", "distinct *", "mut_no=" + GenericOtherRight.Val + " and ccode = '" + GenericOtherRight.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", "");

                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        //loop on buyers records
                        foreach (DataRow dr in ds1.Tables[0].Rows)
                        {
                            //if (dr["Type"].ToString() == "Entry")
                            if (dr["type"].ToString() == "Entry")
                            {
                              //  objclscommonfunedit.funDeleteRecord(GenericOtherRight.Database, GenericOtherRight.Schema + ".form7_orights", "ccode = '" + GenericOtherRight.Ccode + "'and  mut_no=" + GenericOtherRight.Val + " and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "' and pin7='" + dr["pin7"].ToString() + "' and pin8='" + dr["pin8"].ToString() + "' and other_rights_code='" + dr["other_rights_code"] + "' and other_rights_sub_code='" + dr["other_rights_sub_code"] + "' and tenant_name='" + dr["other_rights_description"] + "' and usrno=" + dr["usrno"] + "", ref dbCmd4);
                                objclscommonfunedit.funInserSingleValue(GenericOtherRight.Database, GenericOtherRight.Schema + ".form7_orights", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no,usrno", "'" + GenericOtherRight.Ccode + "','" + dr["pin"].ToString() + "','" + dr["pin1"].ToString() + "', '" + dr["pin2"].ToString() + "','" + dr["pin3"].ToString() + "' ,'" + dr["pin4"].ToString() + "' ,'" + dr["pin5"].ToString() + "' ,'" + dr["pin6"].ToString() + "' ,'" + dr["pin7"].ToString() + "' ,'" + dr["pin8"].ToString() + "','" + dr["other_rights_code"].ToString() + "','" + dr["other_rights_sub_code"] + "','" + dr["other_rights_description"] + "','" + GenericOtherRight.Val + "','" + dr["usrno"] + "'", ref dbCmd4);
                            }
                            else
                            {
                                objclscommonfunedit.funUpdateValue(GenericOtherRight.Database, GenericOtherRight.Schema + ".form7_orights", "marked='Y',mut_no=" + GenericOtherRight.Val + "", "ccode = '" + GenericOtherRight.Ccode + "'and  mut_no=" + dr["mut_no_orights"] + " and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "' and pin7='" + dr["pin7"].ToString() + "' and pin8='" + dr["pin8"].ToString() + "'  and other_rights_code='" + dr["other_rights_code"] + "' and other_rights_sub_code='" + dr["other_rights_sub_code"] + "' and tenant_name='" + dr["other_rights_description"] + "' and usrno=" + dr["usrno"] + "", ref dbCmd4);
                            }
                        }


                    }
                }
            }
            return "true"; 
        }
 
    }
}
