using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIC.WebLMISLibrary
{

    public class clsKhataMapping
    {
        clscommonfunedit objclscommonfunedit;
        clsCommonFunction objclscommonfun;

        clsUser objUser = new clsUser();
        public clsKhataMapping(clsUser _objUser)
        {
            objUser = _objUser;
            objclscommonfunedit = new clscommonfunedit(objUser);
            objclscommonfun = new clsCommonFunction(objUser);
        }

       public void funKhataMapping(objCertify certify, string ccode, int mut_no, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8)
        {
            // int mut_type = objclscommonfun.funReturnSingleValueInt(certify.Database, certify.Schema + "mutregister", "mut_type", "ccode='" + ccode + "' and mut_no=" + mut_no, "");
            //if (certify.Mut_type == "1" || certify.Mut_type == "12" || certify.Mut_type == "13" || certify.Mut_type == "18" || certify.Mut_type == "15" || certify.Mut_type == "61" ||  certify.Mut_type == "62"  ||  certify.Mut_type == "64"  ||  certify.Mut_type == "65")
            //{

            DataSet ds = objclscommonfun.funReturnDataSet(certify.Database, "select distinct seller_khata_no as khata_no,fname,mname,lname,topan_name from " + certify.Schema + ".mut_kharedi_seller where ccode='" + ccode + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,seller_khata_no) not in (select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,old_khata_no from " + certify.Schema + ".tbl_mut_khata_mapping where  ccode='" + ccode + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' ) order by seller_khata_no,fname,mname,lname,topan_name");

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int cnt = 0;
                    string new_khata_no = "";
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        cnt = 0;
                        new_khata_no = "";
                        cnt = objclscommonfun.funReturnSingleValueInt(certify.Database, certify.Schema + ".form7_khata", "count(*)", "ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and  replace(replace(fname||mname||lname||topan_name,' ',''),'	','') = replace(replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "' ,' ',''),'	','') and marked<>'Y'", "");
                        if (cnt == 0)
                        {
                            new_khata_no = objclscommonfun.funReturnSingleValue(certify.Database, certify.Schema + ".form7_khata", "khata_no", "ccode='" + ccode + "'  and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and  replace(replace(fname||mname||lname||topan_name,' ',''),'	','') = replace(replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "' ,' ',''),'	','') and marked<>'Y' limit 1", "");
                            if (new_khata_no != "")
                            {
                                objclscommonfun.funUpdateValueSevarthID(certify.Database, certify.Schema + ".mut_kharedi_seller", "seller_khata_no='" + new_khata_no + "'", "ccode='" + ccode + "' and seller_khata_no='" + Convert.ToString(dr["khata_no"]) + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and  replace(replace(fname||mname||lname||topan_name,' ',''),'	','') = replace(replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "' ,' ',''),'	','') ", certify.User);
                                objclscommonfun.funInsertValue(certify.Database, certify.Schema + ".tbl_mut_khata_mapping", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,old_khata_no,new_khata_no,fname,mname,lname,topan_name,mut_no,timestatus", "'" + ccode + "','" + pin + "','" + pin1 + "','" + pin2 + "','" + pin3 + "','" + pin4 + "','" + pin5 + "','" + pin6 + "','" + pin7 + "','" + pin8 + "','" + Convert.ToString(dr["khata_no"]) + "','" + new_khata_no + "','" + Convert.ToString(dr["fname"]) + "','" + Convert.ToString(dr["mname"]) + "','" + Convert.ToString(dr["lname"]) + "','" + Convert.ToString(dr["topan_name"]) + "',"+mut_no+",now()");
                            }
                        }
                    }
                }
                else
                {
                    ds = objclscommonfun.funReturnDataSet(certify.Database, "select distinct khata_no ,fname,mname,lname,topan_name from " + certify.Schema + ".mut_kharedi_seller_khata where ccode='" + ccode + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'  and (ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no) not in (select distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,old_khata_no from " + certify.Schema + ".tbl_mut_khata_mapping where  ccode='" + ccode + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' ) order by khata_no,fname,mname,lname,topan_name");
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        int cnt = 0;
                        string new_khata_no = "";
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            cnt = 0;
                            new_khata_no = "";
                            cnt = objclscommonfun.funReturnSingleValueInt(certify.Database, certify.Schema + ".form7_khata", "count(*)", "ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and  replace(replace(fname||mname||lname||topan_name,' ',''),'	','') = replace(replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "' ,' ',''),'	','') and marked<>'Y'", "");
                            if (cnt == 0)
                            {
                                new_khata_no = objclscommonfun.funReturnSingleValue(certify.Database, certify.Schema + ".form7_khata", "khata_no", "ccode='" + ccode + "'  and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and  replace(replace(fname||mname||lname||topan_name,' ',''),'	','') = replace(replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "' ,' ',''),'	','') and marked<>'Y' limit 1", "");
                                if (new_khata_no != "")
                                {
                                    objclscommonfun.funUpdateValueSevarthID(certify.Database, certify.Schema + ".mut_kharedi_seller_khata", "khata_no='" + new_khata_no + "'", "ccode='" + ccode + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' and  replace(replace(fname||mname||lname||topan_name,' ',''),'	','') = replace(replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "' ,' ',''),'	','') ", certify.User);
                                    objclscommonfun.funUpdateValueSevarthID(certify.Database, certify.Schema + ".mut_kharedi_buyer_khata", "seller_khata_no='" + new_khata_no + "'", "ccode='" + ccode + "' and seller_khata_no='" + Convert.ToString(dr["khata_no"]) + "' and mut_no=" + mut_no + " and pin='" + pin + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "' ", certify.User);
                                   
                                    objclscommonfun.funInsertValue(certify.Database, certify.Schema + ".tbl_mut_khata_mapping", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,old_khata_no,new_khata_no,fname,mname,lname,topan_name,mut_no,timestatus", "'" + ccode + "','" + pin + "','" + pin1 + "','" + pin2 + "','" + pin3 + "','" + pin4 + "','" + pin5 + "','" + pin6 + "','" + pin7 + "','" + pin8 + "','" + Convert.ToString(dr["khata_no"]) + "','" + new_khata_no + "','" + Convert.ToString(dr["fname"]) + "','" + Convert.ToString(dr["mname"]) + "','" + Convert.ToString(dr["lname"]) + "','" + Convert.ToString(dr["topan_name"]) + "'," + mut_no + ",now()");
                           
                                }
                            }
                        }
                    }
                }
           // }
        }
    }
}
