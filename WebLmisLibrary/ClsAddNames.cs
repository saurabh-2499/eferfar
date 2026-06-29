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


namespace NIC.WebLMISLibrary
{
    public class ClsAddNames
    {
        clscommonfunedit objclscommonfunedit;
        clsHistory objHistory;
        DataSet ds = new DataSet();
        DataSet ds1 = new DataSet();
        objCertify history = new objCertify();
        string userid = "";
        DataSet flag = new DataSet();
        DataSet dsexist = new DataSet();

         clsUser objUser = new clsUser();

         public ClsAddNames(clsUser _objUser)
        {
             objUser = _objUser;
             objclscommonfunedit = new clscommonfunedit(objUser);
             objHistory = new clsHistory(objUser); 
        }

        public string certifyOldKhataNames(objCertify addNames, DbCommand dbCmd4)
        {
            addNames.Flag = "true";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            userid = objclscommonfunedit.funReturnSingleValue(addNames.Database, addNames.Schema + ".m_officermast", "username", "ccode='" + addNames.Ccode + "' and user_type='2'", "");
            ds = objclscommonfunedit.funReturnDataSet(addNames.Database, addNames.Schema + ".mut_kharedi", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8", "mut_no=" + addNames.Val + " and ccode = '" + addNames.Ccode + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                string khata_no = "", fname = "", mname = "", lname = "", topan_name = "";
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = addNames.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = addNames.Schema;
                    history.Database = addNames.Database;
                    history.Val = addNames.Val;
                    history.User = addNames.User;
                    objHistory.insertdata_history(history, dbCmd4);


                    ds1 = objclscommonfunedit.funReturnDataSet(addNames.Database, addNames.Schema + ".mut_kharedi_buyer", "distinct fname,mname,lname,topan_name,khata_no,buyer_khata_type", "mut_no=" + addNames.Val + " and ccode = '" + addNames.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", "fname,mname,lname,topan_name,khata_no");
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                       
                        
                        for (int j = 0; j <= ds1.Tables[0].Rows.Count - 1; j++)
                        {
                            if (khata_no != Convert.ToString(ds1.Tables[0].Rows[j]["khata_no"]) || fname != Convert.ToString(ds1.Tables[0].Rows[j]["fname"]) || mname != Convert.ToString(ds1.Tables[0].Rows[j]["mname"]) || lname != Convert.ToString(ds1.Tables[0].Rows[j]["lname"]) || topan_name != Convert.ToString(ds1.Tables[0].Rows[j]["topan_name"]))
                            {
                                khata_no = Convert.ToString(ds1.Tables[0].Rows[j]["khata_no"]);
                                fname = Convert.ToString(ds1.Tables[0].Rows[j]["fname"]) ;
                                mname = Convert.ToString(ds1.Tables[0].Rows[j]["mname"]);
                                lname = Convert.ToString(ds1.Tables[0].Rows[j]["lname"]);
                                topan_name = Convert.ToString(ds1.Tables[0].Rows[j]["topan_name"]);

                                int strexist = objclscommonfunedit.funReturnSingleValueInt(addNames.Database, addNames.Schema + ".holder_detail", "count(*)", "ccode='" + addNames.Ccode + "' and khata_no='" + ds1.Tables[0].Rows[j]["khata_no"] + "' and fname = '" + ds1.Tables[0].Rows[j]["fname"] + "' and mname= '" + ds1.Tables[0].Rows[j]["mname"] + "' and lname ='" + ds1.Tables[0].Rows[j]["lname"] + "' and topan_name = '" + ds1.Tables[0].Rows[j]["topan_name"] + "'", "");
                                if (strexist == 0)
                                    objclscommonfunedit.funInserSingleValueSevarthID(addNames.Database, addNames.Schema + ".holder_detail", "ccode,khata_no,khata_type,fname,mname,lname,topan_name,old_mut_no", "'" + addNames.Ccode + "','" + ds1.Tables[0].Rows[j]["khata_no"] + "','" + ds1.Tables[0].Rows[j]["buyer_khata_type"] + "','" + ds1.Tables[0].Rows[j]["fname"] + "','" + ds1.Tables[0].Rows[j]["mname"] + "','" + ds1.Tables[0].Rows[j]["lname"] + "','" + ds1.Tables[0].Rows[j]["topan_name"] + "','" + addNames.Val + "'", addNames.User, ref dbCmd4);

                            }
                            int strexistform7k = objclscommonfunedit.funReturnSingleValueInt(addNames.Database, addNames.Schema + ".form7_khata", "count(*)", "ccode='" + addNames.Ccode + "' and khata_no='" + ds1.Tables[0].Rows[j]["khata_no"] + "' and pin='" + history.Pin + "' and pin1 ='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3= '" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'  and fname = '" + ds1.Tables[0].Rows[j]["fname"] + "' and mname= '" + ds1.Tables[0].Rows[j]["mname"] + "' and lname ='" + ds1.Tables[0].Rows[j]["lname"] + "' and topan_name = '" + ds1.Tables[0].Rows[j]["topan_name"] + "' and marked<>'Y'", "");

                            if (strexistform7k == 0)
                                objclscommonfunedit.funInserSingleValueSevarthID(addNames.Database, addNames.Schema + ".form7_khata", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,khata_no,khata_type,fname,mname,lname,topan_name", "'" + addNames.Ccode + "','" + history.Pin + "','" + history.Pin1 + "','" + history.Pin2 + "', '" + history.Pin3 + "','" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "' ,'" + history.Pin7 + "' ,'" + history.Pin8 + "','" + addNames.Val + "','" + ds1.Tables[0].Rows[j]["khata_no"] + "','" + ds1.Tables[0].Rows[j]["buyer_khata_type"] + "','" + ds1.Tables[0].Rows[j]["fname"] + "','" + ds1.Tables[0].Rows[j]["mname"] + "','" + ds1.Tables[0].Rows[j]["lname"] + "','" + ds1.Tables[0].Rows[j]["topan_name"] + "'", addNames.User, ref dbCmd4);
                        }
                        objclscommonfunedit.funUpdateValueSevarthID(addNames.Database, addNames.Schema + ".holder_detail", "khata_type='" + ds1.Tables[0].Rows[0]["buyer_khata_type"] + "'", "ccode='" + addNames.Ccode + "' and khata_no='" + ds1.Tables[0].Rows[0]["khata_no"] + "'",addNames.User,ref dbCmd4);
                    }
                   

                    if (addNames.Flag == "true")
                    {
                        objclscommonfunedit.funUpdateValueSevarthID(addNames.Database, addNames.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + addNames.Ccode + "'and  mut_no=" + Convert.ToInt32(addNames.Val) + " and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", userid, ref dbCmd4);
                        objclscommonfunedit.funUpdateValueSevarthID(addNames.Database, addNames.Schema + ".tblrordetails", "pending_mut_flag='F'", "ccode='" + addNames.Ccode + "' AND mutationno=" + addNames.Val + " and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", userid, ref dbCmd4);
                    }
                }             

                
            }
            return "true";
        }
        public string precertifyOldKhataNames(objCertify addNames, DbCommand dbCmd4)
        {
            addNames.Flag = "true";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            userid = objclscommonfunedit.funReturnSingleValue(addNames.Database, addNames.Schema + ".m_officermast", "username", "ccode='" + addNames.Ccode + "' and user_type='1'", "");
            ds = objclscommonfunedit.funReturnDataSet(addNames.Database, addNames.Schema + ".mut_kharedi", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8", "mut_no=" + addNames.Val + " and ccode = '" + addNames.Ccode + "' and pin='" + addNames.Pin + "' and pin1='" + addNames.Pin1 + "' and pin2='" + addNames.Pin2 + "' and pin3='" + addNames.Pin3 + "' and pin4='" + addNames.Pin4 + "' and pin5='" + addNames.Pin5 + "' and pin6='" + addNames.Pin6 + "' and pin7='" + addNames.Pin7 + "' and pin8='" + addNames.Pin8 + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                ds1 = objclscommonfunedit.funReturnDataSet(addNames.Database, addNames.Schema + ".mut_kharedi_buyer", "fname,mname,lname,topan_name,khata_no,buyer_khata_type", "mut_no=" + addNames.Val + " and ccode = '" + addNames.Ccode + "' and pin='" + addNames.Pin + "' and pin1='" + addNames.Pin1 + "' and pin2='" + addNames.Pin2 + "' and pin3='" + addNames.Pin3 + "' and pin4='" + addNames.Pin4 + "' and pin5='" + addNames.Pin5 + "' and pin6='" + addNames.Pin6 + "' and pin7='" + addNames.Pin7 + "' and pin8='" + addNames.Pin8 + "'", "");
                if (ds1.Tables[0].Rows.Count > 0)
                {
                        for (int j = 0; j <= ds1.Tables[0].Rows.Count - 1; j++)
                        {
                           int strexist = objclscommonfunedit.funReturnSingleValueInt(addNames.Database, addNames.Schema + ".pre_holder_detail", "count(*)", "ccode='" + addNames.Ccode + "' and khata_no='" + ds1.Tables[0].Rows[j]["khata_no"] + "' and fname = '" + ds1.Tables[0].Rows[j]["fname"] + "' and mname= '" + ds1.Tables[0].Rows[j]["mname"] + "' and lname ='" + ds1.Tables[0].Rows[j]["lname"] + "' and topan_name = '" + ds1.Tables[0].Rows[j]["topan_name"] + "'", "");
                           int strexistform7k = objclscommonfunedit.funReturnSingleValueInt(addNames.Database, addNames.Schema + ".pre_form7_khata", "count(*)", "ccode='" + addNames.Ccode + "' and khata_no='" + ds1.Tables[0].Rows[j]["khata_no"] + "' and pin='" + ds.Tables[0].Rows[0]["pin"].ToString() + "' and pin1 ='" + ds.Tables[0].Rows[0]["pin1"].ToString() + "' and pin2='" + ds.Tables[0].Rows[0]["pin2"].ToString() + "' and pin3= '" + ds.Tables[0].Rows[0]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[0]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[0]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[0]["pin6"].ToString() + "' and pin7='" + ds.Tables[0].Rows[0]["pin7"].ToString() + "' and pin8='" + ds.Tables[0].Rows[0]["pin8"].ToString() + "'  and fname = '" + ds1.Tables[0].Rows[j]["fname"] + "' and mname= '" + ds1.Tables[0].Rows[j]["mname"] + "' and lname ='" + ds1.Tables[0].Rows[j]["lname"] + "' and topan_name = '" + ds1.Tables[0].Rows[j]["topan_name"] + "'  and marked<>'Y'", "");

                            if (strexist == 0)
                                objclscommonfunedit.funInserSingleValue(addNames.Database, addNames.Schema + ".pre_holder_detail", "ccode,khata_no,khata_type,fname,mname,lname,topan_name,old_mut_no", "'" + addNames.Ccode + "','" + ds1.Tables[0].Rows[j]["khata_no"] + "','" + ds1.Tables[0].Rows[j]["buyer_khata_type"] + "','" + ds1.Tables[0].Rows[j]["fname"] + "','" + ds1.Tables[0].Rows[j]["mname"] + "','" + ds1.Tables[0].Rows[j]["lname"] + "','" + ds1.Tables[0].Rows[j]["topan_name"] + "','" + addNames.Val + "'", ref dbCmd4);
                            if (strexistform7k == 0)
                            objclscommonfunedit.funInserSingleValue(addNames.Database, addNames.Schema + ".pre_form7_khata", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,khata_no,khata_type,fname,mname,lname,topan_name", "'" + addNames.Ccode + "','" + ds.Tables[0].Rows[0]["pin"].ToString() + "','" + ds.Tables[0].Rows[0]["pin1"].ToString() + "','" + ds.Tables[0].Rows[0]["pin2"].ToString() + "', '" + ds.Tables[0].Rows[0]["pin3"].ToString() + "','" + ds.Tables[0].Rows[0]["pin4"].ToString() + "' ,'" + ds.Tables[0].Rows[0]["pin5"].ToString() + "' ,'" + ds.Tables[0].Rows[0]["pin6"].ToString() + "' ,'" + ds.Tables[0].Rows[0]["pin7"].ToString() + "' ,'" + ds.Tables[0].Rows[0]["pin8"].ToString() + "','" + addNames.Val + "','" + ds1.Tables[0].Rows[j]["khata_no"] + "','" + ds1.Tables[0].Rows[j]["buyer_khata_type"] + "','" + ds1.Tables[0].Rows[j]["fname"] + "','" + ds1.Tables[0].Rows[j]["mname"] + "','" + ds1.Tables[0].Rows[j]["lname"] + "','" + ds1.Tables[0].Rows[j]["topan_name"] + "'", ref dbCmd4);
                        }
                    objclscommonfunedit.funUpdateValue(addNames.Database, addNames.Schema, addNames.Schema + ".pre_holder_detail", "khata_type='" + ds1.Tables[0].Rows[0]["buyer_khata_type"] + "'", "ccode='" + addNames.Ccode + "' and khata_no='" + ds1.Tables[0].Rows[0]["khata_no"] + "'");
                }
            }
            return "true";
        }
        public string talathi_certifyOldKhataNames(objCertify addNames, DbCommand dbCmd4)
        {
            addNames.Flag = "true";
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            userid = objclscommonfunedit.funReturnSingleValue(addNames.Database, addNames.Schema + ".m_officermast", "username", "ccode='" + addNames.Ccode + "' and user_type='1'", "");
            ds = objclscommonfunedit.funReturnDataSet(addNames.Database, addNames.Schema + ".verify_mut_kharedi", "distinct pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8", "mut_no=" + addNames.Val + " and ccode = '" + addNames.Ccode + "' and pin='" + addNames.Pin + "' and pin1='" + addNames.Pin1 + "' and pin2='" + addNames.Pin2 + "' and pin3='" + addNames.Pin3 + "' and pin4='" + addNames.Pin4 + "' and pin5='" + addNames.Pin5 + "' and pin6='" + addNames.Pin6 + "' and pin7='" + addNames.Pin7 + "' and pin8='" + addNames.Pin8 + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                ds1 = objclscommonfunedit.funReturnDataSet(addNames.Database, addNames.Schema + ".verify_mut_kharedi_buyer", "fname,mname,lname,topan_name,khata_no,buyer_khata_type", "mut_no=" + addNames.Val + " and ccode = '" + addNames.Ccode + "' and pin='" + addNames.Pin + "' and pin1='" + addNames.Pin1 + "' and pin2='" + addNames.Pin2 + "' and pin3='" + addNames.Pin3 + "' and pin4='" + addNames.Pin4 + "' and pin5='" + addNames.Pin5 + "' and pin6='" + addNames.Pin6 + "' and pin7='" + addNames.Pin7 + "' and pin8='" + addNames.Pin8 + "'", "");
                if (ds1.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j <= ds1.Tables[0].Rows.Count - 1; j++)
                    {
                        int strexist = objclscommonfunedit.funReturnSingleValueInt(addNames.Database, addNames.Schema + ".pre_holder_detail", "count(*)", "ccode='" + addNames.Ccode + "' and khata_no='" + ds1.Tables[0].Rows[j]["khata_no"] + "' and fname = '" + ds1.Tables[0].Rows[j]["fname"] + "' and mname= '" + ds1.Tables[0].Rows[j]["mname"] + "' and lname ='" + ds1.Tables[0].Rows[j]["lname"] + "' and topan_name = '" + ds1.Tables[0].Rows[j]["topan_name"] + "'", "");
                        int strexistform7k = objclscommonfunedit.funReturnSingleValueInt(addNames.Database, addNames.Schema + ".pre_form7_khata", "count(*)", "ccode='" + addNames.Ccode + "' and khata_no='" + ds1.Tables[0].Rows[j]["khata_no"] + "' and pin='" + ds.Tables[0].Rows[0]["pin"].ToString() + "' and pin1 ='" + ds.Tables[0].Rows[0]["pin1"].ToString() + "' and pin2='" + ds.Tables[0].Rows[0]["pin2"].ToString() + "' and pin3= '" + ds.Tables[0].Rows[0]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[0]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[0]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[0]["pin6"].ToString() + "' and pin7='" + ds.Tables[0].Rows[0]["pin7"].ToString() + "' and pin8='" + ds.Tables[0].Rows[0]["pin8"].ToString() + "'  and fname = '" + ds1.Tables[0].Rows[j]["fname"] + "' and mname= '" + ds1.Tables[0].Rows[j]["mname"] + "' and lname ='" + ds1.Tables[0].Rows[j]["lname"] + "' and topan_name = '" + ds1.Tables[0].Rows[j]["topan_name"] + "'  and marked<>'Y'", "");

                        if (strexist == 0)
                            objclscommonfunedit.funInserSingleValue(addNames.Database, addNames.Schema + ".pre_holder_detail", "ccode,khata_no,khata_type,fname,mname,lname,topan_name,old_mut_no", "'" + addNames.Ccode + "','" + ds1.Tables[0].Rows[j]["khata_no"] + "','" + ds1.Tables[0].Rows[j]["buyer_khata_type"] + "','" + ds1.Tables[0].Rows[j]["fname"] + "','" + ds1.Tables[0].Rows[j]["mname"] + "','" + ds1.Tables[0].Rows[j]["lname"] + "','" + ds1.Tables[0].Rows[j]["topan_name"] + "','" + addNames.Val + "'", ref dbCmd4);
                        if (strexistform7k == 0)
                            objclscommonfunedit.funInserSingleValue(addNames.Database, addNames.Schema + ".pre_form7_khata", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,khata_no,khata_type,fname,mname,lname,topan_name", "'" + addNames.Ccode + "','" + ds.Tables[0].Rows[0]["pin"].ToString() + "','" + ds.Tables[0].Rows[0]["pin1"].ToString() + "','" + ds.Tables[0].Rows[0]["pin2"].ToString() + "', '" + ds.Tables[0].Rows[0]["pin3"].ToString() + "','" + ds.Tables[0].Rows[0]["pin4"].ToString() + "' ,'" + ds.Tables[0].Rows[0]["pin5"].ToString() + "' ,'" + ds.Tables[0].Rows[0]["pin6"].ToString() + "' ,'" + ds.Tables[0].Rows[0]["pin7"].ToString() + "' ,'" + ds.Tables[0].Rows[0]["pin8"].ToString() + "','" + addNames.Val + "','" + ds1.Tables[0].Rows[j]["khata_no"] + "','" + ds1.Tables[0].Rows[j]["buyer_khata_type"] + "','" + ds1.Tables[0].Rows[j]["fname"] + "','" + ds1.Tables[0].Rows[j]["mname"] + "','" + ds1.Tables[0].Rows[j]["lname"] + "','" + ds1.Tables[0].Rows[j]["topan_name"] + "'", ref dbCmd4);
                    }
                    objclscommonfunedit.funUpdateValue(addNames.Database, addNames.Schema, addNames.Schema + ".pre_holder_detail", "khata_type='" + ds1.Tables[0].Rows[0]["buyer_khata_type"] + "'", "ccode='" + addNames.Ccode + "' and khata_no='" + ds1.Tables[0].Rows[0]["khata_no"] + "'");
                }
            }
            return "true";
        }
    }
}
