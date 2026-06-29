using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NIC.WebLMISLibrary
{
    public class clsMrutyupatra
    {
        clscommonfunedit objclscommonfunedit;
        clsHistory objHistory;
        objCertify history = new objCertify();
        clsAgristack objAgristack;

        clsUser objUser = new clsUser();

        public clsMrutyupatra(clsUser _objUser)
        {
            objUser = _objUser;
            objclscommonfunedit = new clscommonfunedit(objUser);
            objHistory = new clsHistory(objUser);
            objAgristack = new clsAgristack(objUser);
        }
        public string certifyMrutyupatra(objCertify kharedi, DbCommand dbCmd4, bool fullsale)
        {

            string old_khata_no = "";
            //Here we fetch the login id of the current village code as we need to save it in the audit table for application level auditing
            string loginid = objclscommonfunedit.funReturnSingleValue(kharedi.Database, kharedi.Schema + ".m_officermast", "username", "ccode='" + kharedi.Ccode + "' and user_type='2'", "");

            //ds contains the current survey number that is selected to be certified
            //We fetch it from mut_kharedi table for current mutation number and ccode
            DataSet ds = objclscommonfunedit.funReturnDataSet(kharedi.Database, kharedi.Schema + ".mut_kharedi", " distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights ", "mut_no=" + kharedi.Val + " and ccode = '" + kharedi.Ccode + "' and  or_code3 =53 and pin='" + kharedi.Pin + "' and pin1='" + kharedi.Pin1 + "' and pin2='" + kharedi.Pin2 + "' and pin3='" + kharedi.Pin3 + "' and pin4='" + kharedi.Pin4 + "' and pin5='" + kharedi.Pin5 + "' and pin6='" + kharedi.Pin6 + "' and pin7='" + kharedi.Pin7 + "' and pin8='" + kharedi.Pin8 + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                //Here we loop through the ds and save the records in the history schema for important 7 related tables
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = kharedi.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = kharedi.Schema;
                    history.Database = kharedi.Database;
                    history.Val = kharedi.Val;
                    history.User = kharedi.User;
                    objHistory.insertdata_history(history, dbCmd4);//Here we invoke the insert function present in the clsHistory class which actually inserts
                    //data from the important 7 related tables into the history schema's 7 related tables
                }
            }
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    //Here we find out the numeric value of the survey number and keep it in a "strSurvey" variable and we use it while inserting data
                    //in the form7_khata and form8a tables specifically for the numeric_pin field 
                    char[] charray = ((string)ds.Tables[0].Rows[i]["pin"]).Trim().ToCharArray();
                    string strSurvey = string.Empty;
                    foreach (char ch in charray)
                    {
                        if (ch >= '0' && ch <= '9')
                            strSurvey = strSurvey + ch;
                        else
                            break;
                    }
                    if (strSurvey == string.Empty)//Indicates that the survey number is having only character data and no numeric value so we set it to 0
                        strSurvey = "0";

                    //select sellers records of given survey and assign to dsMKSK dataset
                    DataSet dsMKSK = objclscommonfunedit.funReturnDataSet(kharedi.Database, kharedi.Schema + ".mut_kharedi_seller_khata", "*", "mut_no='" + kharedi.Val + "' and ccode = '" + kharedi.Ccode + "' and pin='" + ds.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + ds.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + ds.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + ds.Tables[0].Rows[i]["pin8"].ToString() + "' ", "khata_no,temp_khata_no");

                    //select buyers records of given survey and assign to dsMKBK dataset
                    DataSet dsMKBK = objclscommonfunedit.funReturnDataSet(kharedi.Database, kharedi.Schema + ".mut_kharedi_buyer_khata", "*,array_to_string(regexp_split_to_array(regexp_split_to_table(fname,E'\\,+'),E'\\#+'),',') as name", "mut_no='" + kharedi.Val + "' and ccode = '" + kharedi.Ccode + "' and pin='" + ds.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + ds.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + ds.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + ds.Tables[0].Rows[i]["pin8"].ToString() + "'", "");

                    //declare and instantiate variables
                    string seller_khata_no = "";
                    string area = "";
                    //loop on seller records
                    string bracketed_seller = "";
                    string buyer_entry = "";
                    int khata_no = 0;
                    foreach (DataRow dr in dsMKSK.Tables[0].Rows)
                    {
                        //check is khata number exist on multiple survey numbers
                        int cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".form7_khata", "Count(distinct pin||pin1||pin2||pin3||pin4||pin5||pin6||pin7||pin8)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "'", "");
                        if (cnt > 1 && (khata_no == 0 || seller_khata_no != Convert.ToString(dr["khata_no"])))
                        {
                            if (khata_no != 0 && seller_khata_no != Convert.ToString(dr["khata_no"]))
                            {
                                khata_no++;
                            }
                            else
                            {
                                //if khata is exist more than 1 survey number then fetch max khata number of village from holder_details table and assign it to khata_no variable
                                khata_no = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".holder_detail", "max(khata_no::int)+1", "ccode = '" + kharedi.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                            }
                        }
                        else
                        {
                            if (seller_khata_no != Convert.ToString(dr["khata_no"]))
                            {
                                //if khata number exist on single survey number then assign current khata number of seller to khata_no varisble
                                khata_no = Convert.ToInt32(dr["khata_no"]);
                            }

                        }


                        //if fullsale is true then proceed, fullsale is true means sellers selling his full share to buyer
                        if ((fullsale == true && Convert.ToString(dr["special_case"]) == "") || (Convert.ToString(dr["special_case"]) != "" && Convert.ToString(dr["special_case"]) == "Yes") || (Convert.ToString(dr["special_case"]) != "" && Convert.ToBoolean(dr["special_case"]) == true))
                        {
                            //if is gretter than 1 then update khata number by max khata number 
                            if (cnt > 1)
                            {
                                objclscommonfunedit.funUpdateValueSevarthID(kharedi.Database, kharedi.Schema + ".form7_khata", "khata_no='" + khata_no + "'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "'", kharedi.User, ref dbCmd4);
                                if (old_khata_no != khata_no.ToString())
                                {
                                    objclscommonfunedit.funExecuteQuery(kharedi.Database, "insert into " + kharedi.Schema + ".holder_detail (ccode,   fname, mname, lname,  khata_no, khata_type, topan_name) select ccode,   fname, mname, lname,  " + khata_no + ", '2', topan_name from " + kharedi.Schema + ".holder_detail where  ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' ", ref dbCmd4);
                                    objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".holder_detail", "khata_type='2'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "'", ref dbCmd4);

                                    old_khata_no = khata_no.ToString();
                                }
                            }
                            //fetch total area an dpotkharaba of seller from fom7_khata table
                            area = objclscommonfunedit.funReturnSingleValue(kharedi.Database, kharedi.Schema + ".form7_khata", "total_area_h||'#'||potkharaba||'#'||assessment", "ccode = '" + kharedi.Ccode + "'  and khata_no='" + dr["khata_no"] + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"].ToString() + dr["mname"].ToString() + dr["lname"].ToString() + dr["topan_name"].ToString() + "' ,' ','')", "");

                            //update mark='Y' of fom7_khata table to bracket the seller
                            //if (!bracketed_seller.Contains(khata_no + dr["fname"].ToString() + dr["mname"].ToString() + dr["lname"].ToString() + dr["topan_name"].ToString()))
                            //{
                            objclscommonfunedit.funUpdateValueSevarthID(kharedi.Database, kharedi.Schema + ".form7_khata", "marked='Y',mut_no=" + kharedi.Val + ",old_mut_no=mut_no", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"].ToString() + dr["mname"].ToString() + dr["lname"].ToString() + dr["topan_name"].ToString() + "' ,' ','')", kharedi.User, ref dbCmd4);
                            //    bracketed_seller += khata_no + dr["fname"].ToString() + dr["mname"].ToString() + dr["lname"].ToString() + dr["topan_name"].ToString();
                            //}
                            //else
                            //{
                            //    objclscommonfunedit.funDeleteRecordSevarthID(kharedi.Database, kharedi.Schema + ".form7_khata",  "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"].ToString() + dr["mname"].ToString() + dr["lname"].ToString() + dr["topan_name"].ToString() + "' ,' ','')", kharedi.User, ref dbCmd4);

                            //}
                            //declare and instantiate variables 
                            decimal total_area_h = Convert.ToDecimal(area.Split('#')[0]);
                            decimal potkharaba = Convert.ToDecimal(area.Split('#')[1]);
                            decimal assessment = Convert.ToDecimal(area.Split('#')[2]);

                            //if seller_khata_no is not equal to current khata then proceed.
                            if (seller_khata_no != Convert.ToString(dr["khata_no"]))
                            {
                                //assign current khata number to seller_khata_no variable
                                seller_khata_no = Convert.ToString(dr["khata_no"]);
                                int j = 0;
                                //loop on buyer
                                foreach (DataRow dr1 in dsMKBK.Tables[0].Select("seller_khata_no='" + dr["khata_no"] + "'"))
                                {
                                    //declare and instantiate the variables
                                    string fname = "", mname = "", lname = "", topan_name = "";
                                    //if buyer name have contain '#' in fname it means all buyer names are in concatenated form
                                    // so there is need of split these names
                                    //below logic is written to split buyer names into simple form
                                    if (Convert.ToString(dr1["fname"]).Contains("#"))
                                    {
                                        if (Convert.ToString(dr1["name"]).Split(',').Length == 1)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = "";
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 2)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 3)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 4)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = Convert.ToString(dr1["name"]).Split(',')[3];
                                        }

                                    }
                                    else
                                    {
                                        //if buyer name does not contain # then assign the buyer name value to fname,manem,lname and topan_name
                                        fname = Convert.ToString(dr1["fname"]);
                                        mname = Convert.ToString(dr1["mname"]);
                                        lname = Convert.ToString(dr1["lname"]);
                                        topan_name = Convert.ToString(dr1["topan_name"]);
                                    }

                                    int buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".form7_khata", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' ", "");

                                    if (buyer_cnt == 0 && !buyer_entry.Contains(khata_no + fname + mname + lname + topan_name))
                                    {
                                        if (j == 0)
                                        {
                                            //assign 1 to flag variable j
                                            j = 1;
                                            // insert buyer name into form7_khata using sellers area
                                            objclscommonfunedit.funInserSingleValueSevarthID(kharedi.Database, kharedi.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname,topan_name,mut_no,total_area_h,potkharaba", "'" + kharedi.Ccode + "','" + Convert.ToString(dr1["pin"]) + "','" + Convert.ToString(dr1["pin1"]) + "','" + Convert.ToString(dr1["pin2"]) + "','" + Convert.ToString(dr1["pin3"]) + "','" + Convert.ToString(dr1["pin4"]) + "','" + Convert.ToString(dr1["pin5"]) + "','" + Convert.ToString(dr1["pin6"]) + "','" + Convert.ToString(dr1["pin7"]) + "','" + Convert.ToString(dr1["pin8"]) + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "'," + kharedi.Val + "," + total_area_h + "," + potkharaba, kharedi.User, ref dbCmd4);
                                            buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".holder_detail", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') ", "");
                                            if (buyer_cnt == 0)
                                            {
                                                objclscommonfunedit.funInserSingleValueSevarthID(kharedi.Database, kharedi.Schema + ".holder_detail", "ccode,   khata_no, fname, mname, lname,topan_name,khata_type", "'" + kharedi.Ccode + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "','2'", kharedi.User, ref dbCmd4);
                                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".holder_detail", "khata_type='2'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "'", ref dbCmd4);
                                            }
                                        }
                                        else
                                        {
                                            // insert buyer name into form7_khata with no area
                                            objclscommonfunedit.funInserSingleValueSevarthID(kharedi.Database, kharedi.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname,topan_name,mut_no", "'" + kharedi.Ccode + "','" + Convert.ToString(dr1["pin"]) + "','" + Convert.ToString(dr1["pin1"]) + "','" + Convert.ToString(dr1["pin2"]) + "','" + Convert.ToString(dr1["pin3"]) + "','" + Convert.ToString(dr1["pin4"]) + "','" + Convert.ToString(dr1["pin5"]) + "','" + Convert.ToString(dr1["pin6"]) + "','" + Convert.ToString(dr1["pin7"]) + "','" + Convert.ToString(dr1["pin8"]) + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "'," + kharedi.Val, kharedi.User, ref dbCmd4);
                                            buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".holder_detail", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') ", "");
                                            if (buyer_cnt == 0)
                                            {
                                                objclscommonfunedit.funInserSingleValueSevarthID(kharedi.Database, kharedi.Schema + ".holder_detail", "ccode,   khata_no, fname, mname, lname,topan_name,khata_type", "'" + kharedi.Ccode + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "','2'", kharedi.User, ref dbCmd4);
                                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".holder_detail", "khata_type='2'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "'", ref dbCmd4);

                                            }
                                        }

                                        buyer_entry += khata_no + fname + mname + lname + topan_name;
                                    }
                                    else
                                    {
                                        total_area_h = Convert.ToDecimal(area.Split('#')[0]);
                                        potkharaba = Convert.ToDecimal(area.Split('#')[1]);
                                        if (j == 0)
                                        {
                                            if (total_area_h > 0 || potkharaba > 0)
                                            {

                                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + ",assessment=" + assessment, "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr1["pin"].ToString() + "' and pin1='" + dr1["pin1"].ToString() + "' and  pin2='" + dr1["pin2"].ToString() + "' and pin3='" + dr1["pin3"].ToString() + "' and pin4='" + dr1["pin4"].ToString() + "' and pin5='" + dr1["pin5"].ToString() + "' and pin6='" + dr1["pin6"].ToString() + "'  and pin7='" + dr1["pin7"].ToString() + "' and pin8 ='" + dr1["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','')", ref dbCmd4);

                                                area = "0#0#0";

                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                //if seller khata is already processed for another seller name the this code block is executes
                                //
                                foreach (DataRow dr1 in dsMKBK.Tables[0].Select("seller_khata_no='" + dr["khata_no"] + "'"))
                                {
                                    //declarare and instantiate the variables
                                    string fname = "", mname = "", lname = "", topan_name = "";

                                    //if buyer name have contain '#' in fname it means all buyer names are in concatenated form
                                    // so there is need of split these names
                                    //below logic is written to split buyer names into simple form
                                    if (Convert.ToString(dr1["fname"]).Contains("#"))
                                    {
                                        if (Convert.ToString(dr1["name"]).Split(',').Length == 1)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = "";
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 2)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 3)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 4)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = Convert.ToString(dr1["name"]).Split(',')[3];
                                        }

                                    }
                                    else
                                    {
                                        //if buyer name does not contain # then assign the buyer name value to fname,manem,lname and topan_name
                                        fname = Convert.ToString(dr1["fname"]);
                                        mname = Convert.ToString(dr1["mname"]);
                                        lname = Convert.ToString(dr1["lname"]);
                                        topan_name = Convert.ToString(dr1["topan_name"]);
                                    }
                                    total_area_h = Convert.ToDecimal(area.Split('#')[0]);
                                    potkharaba = Convert.ToDecimal(area.Split('#')[1]);
                                    if (total_area_h > 0 || potkharaba > 0)
                                    {
                                        //update seller area into buyers area of form7_khata table
                                        objclscommonfunedit.funUpdateValueSevarthID(kharedi.Database, kharedi.Schema + ".form7_khata", "total_area_h=total_area_h+" + total_area_h + ",potkharaba=potkharaba+" + potkharaba, "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr1["pin"].ToString() + "' and pin1='" + dr1["pin1"].ToString() + "' and  pin2='" + dr1["pin2"].ToString() + "' and pin3='" + dr1["pin3"].ToString() + "' and pin4='" + dr1["pin4"].ToString() + "' and pin5='" + dr1["pin5"].ToString() + "' and pin6='" + dr1["pin6"].ToString() + "'  and pin7='" + dr1["pin7"].ToString() + "' and pin8 ='" + dr1["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','')", kharedi.User, ref dbCmd4);

                                        area = "0#0";

                                    }
                                }
                            }
                        }
                        else
                        {
                            //if this is not a full sale case then proceed 

                            //sellers loop
                            foreach (DataRow dr1 in dsMKSK.Tables[0].Select("khata_no='" + dr["khata_no"] + "'"))
                            {
                                //update mut_no of seller 
                                objclscommonfunedit.funUpdateValueSevarthID(kharedi.Database, kharedi.Schema + ".form7_khata", "mut_no=" + kharedi.Val + ",old_mut_no=mut_no", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr1["pin"].ToString() + "' and pin1='" + dr1["pin1"].ToString() + "' and  pin2='" + dr1["pin2"].ToString() + "' and pin3='" + dr1["pin3"].ToString() + "' and pin4='" + dr1["pin4"].ToString() + "' and pin5='" + dr1["pin5"].ToString() + "' and pin6='" + dr1["pin6"].ToString() + "'  and pin7='" + dr1["pin7"].ToString() + "' and pin8 ='" + dr1["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr1["fname"].ToString() + dr1["mname"].ToString() + dr1["lname"].ToString() + dr1["topan_name"].ToString() + "' ,' ','')", kharedi.User, ref dbCmd4);

                            }
                            //if cnt is gretter than 1 then update khata number to max khata number
                            if (cnt > 1)
                            {
                                objclscommonfunedit.funUpdateValueSevarthID(kharedi.Database, kharedi.Schema + ".form7_khata", "khata_no='" + khata_no + "'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "'", kharedi.User, ref dbCmd4);
                                if (old_khata_no != khata_no.ToString())
                                {
                                    objclscommonfunedit.funExecuteQuery(kharedi.Database, "insert into " + kharedi.Schema + ".holder_detail (ccode,   fname, mname, lname,  khata_no, khata_type, topan_name) select ccode,   fname, mname, lname,  " + khata_no + ", '2', topan_name from " + kharedi.Schema + ".holder_detail where  ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' ", ref dbCmd4);
                                    objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".holder_detail", "khata_type='2'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "'", ref dbCmd4);

                                    old_khata_no = khata_no.ToString();
                                }
                            }

                            //if seller_khata_no not equal to sellers current khata_no
                            if (seller_khata_no != Convert.ToString(dr["khata_no"]))
                            {
                                //assign khata_no to seller_khata_no
                                seller_khata_no = Convert.ToString(dr["khata_no"]);

                                //if buyer name have contain '#' in fname it means all buyer names are in concatenated form
                                // so there is need of split these names
                                //below logic is written to split buyer names into simple form
                                foreach (DataRow dr1 in dsMKBK.Tables[0].Select("seller_khata_no='" + dr["khata_no"] + "'"))
                                {
                                    string fname = "", mname = "", lname = "", topan_name = "";
                                    if (Convert.ToString(dr1["fname"]).Contains("#"))
                                    {
                                        if (Convert.ToString(dr1["name"]).Split(',').Length == 1)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = "";
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 2)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 3)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 4)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = Convert.ToString(dr1["name"]).Split(',')[3];
                                        }

                                    }
                                    else
                                    {
                                        //if buyer name does not contain # then assign the buyer name value to fname,manem,lname and topan_name
                                        fname = Convert.ToString(dr1["fname"]);
                                        mname = Convert.ToString(dr1["mname"]);
                                        lname = Convert.ToString(dr1["lname"]);
                                        topan_name = Convert.ToString(dr1["topan_name"]);
                                    }

                                    int buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".form7_khata", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' ", "");

                                    if (buyer_cnt == 0)
                                    {
                                        //insret buyer into form7_khata
                                        objclscommonfunedit.funInserSingleValueSevarthID(kharedi.Database, kharedi.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname,topan_name,mut_no", "'" + kharedi.Ccode + "','" + Convert.ToString(dr1["pin"]) + "','" + Convert.ToString(dr1["pin1"]) + "','" + Convert.ToString(dr1["pin2"]) + "','" + Convert.ToString(dr1["pin3"]) + "','" + Convert.ToString(dr1["pin4"]) + "','" + Convert.ToString(dr1["pin5"]) + "','" + Convert.ToString(dr1["pin6"]) + "','" + Convert.ToString(dr1["pin7"]) + "','" + Convert.ToString(dr1["pin8"]) + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "'," + kharedi.Val, kharedi.User, ref dbCmd4);
                                        buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".holder_detail", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') ", "");
                                        if (buyer_cnt == 0)
                                        {
                                            objclscommonfunedit.funInserSingleValueSevarthID(kharedi.Database, kharedi.Schema + ".holder_detail", "ccode,   khata_no, fname, mname, lname,topan_name,khata_type", "'" + kharedi.Ccode + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "','2'", kharedi.User, ref dbCmd4);
                                            objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".holder_detail", "khata_type='2'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "'", ref dbCmd4);

                                        }
                                    }
                                }
                            }
                        }

                    }

                    #region [---form7_orights---]
                    //Now we check whether there are other rights for the current survey number
                    if (Convert.ToString(ds.Tables[0].Rows[i]["other_rights"]) != "")
                        //Other rights found so we insert them in the form7_orights table with the other_rights_code = 25
                        //and other_rights_sub_code = 0
                        objclscommonfunedit.funInserSingleValueSevarthID(kharedi.Database, kharedi.Schema + ".form7_orights", "ccode,numeric_pin,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no", "'" + kharedi.Ccode + "'," + strSurvey + ",'" + ds.Tables[0].Rows[i]["pin"].ToString() + "','" + ds.Tables[0].Rows[i]["pin1"].ToString() + "', '" + ds.Tables[0].Rows[i]["pin2"].ToString() + "','" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin6"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin8"].ToString() + "'," + 25 + "," + 0 + ",'" + ds.Tables[0].Rows[i]["other_rights"] + "'," + kharedi.Val + "", loginid, ref dbCmd4);
                    #endregion

                }


               // objAgristack.CreateHistory(kharedi.Schema, kharedi.Ccode, kharedi.Pin, kharedi.Pin1, kharedi.Pin2, kharedi.Pin3, kharedi.Pin4, kharedi.Pin5, kharedi.Pin6, kharedi.Pin7, kharedi.Pin8, Convert.ToInt32(kharedi.Val), ref dbCmd4);
               // objAgristack.MaintainFarmIDs_undefined_share_sale_purchase(kharedi.Schema, kharedi.talukaCode, kharedi.Ccode, kharedi.Pin, kharedi.Pin1, kharedi.Pin2, kharedi.Pin3, kharedi.Pin4, kharedi.Pin5, kharedi.Pin6, kharedi.Pin7, kharedi.Pin8, Convert.ToInt32(kharedi.Val), ref dbCmd4);
               // objAgristack.UnDefinedShare_SalePurchase_Parent_Child_Record_Creation(kharedi.Schema, kharedi.Ccode, kharedi.Pin, kharedi.Pin1, kharedi.Pin2, kharedi.Pin3, kharedi.Pin4, kharedi.Pin5, kharedi.Pin6, kharedi.Pin7, kharedi.Pin8, Convert.ToInt32(kharedi.Val), ref dbCmd4);
      

            }

            //update or_code4=2 of mut_kharedi for current survey (certification flag) 
            objclscommonfunedit.funUpdateValueSevarthID(kharedi.Database, kharedi.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + kharedi.Ccode + "' and  mut_no=" + Convert.ToInt32(kharedi.Val) + " and remark='Itar-M' and pin='" + kharedi.Pin + "' and pin1='" + kharedi.Pin1 + "' and pin2='" + kharedi.Pin2 + "' and pin3='" + kharedi.Pin3 + "' and pin4='" + kharedi.Pin4 + "' and pin5='" + kharedi.Pin5 + "' and pin6='" + kharedi.Pin6 + "' and pin7='" + kharedi.Pin7 + "' and pin8='" + kharedi.Pin8 + "'", loginid, ref dbCmd4);

            return "true";
        }


        // this function is used to generate preview after mutation entry is saved
        // logic is as same as certification function except some point mentioned below
        // 1. history function is not called
        // 2. audit maintaning functions are not used
        // 3. in preview code we used pre tables instead of 7 main tables to show desired effects which are exact replica of 7 tables
        // 4. in preview we are not updating any mutation data for certification flags like mutation certified/rejected, effects are correct / incorrect etc
        //    no main table of 7/12 are updated here - only the post certification 7/12 from preview temp tables is shown to user
        public void preview_Mrutyupatra(objCertify kharedi, DbCommand dbCmd4, bool fullsale)
        {
            string old_khata_no = "";

            //Here we fetch the login id of the current village code as we need to save it in the audit table for application level auditing
            string loginid = objclscommonfunedit.funReturnSingleValue(kharedi.Database, kharedi.Schema + ".m_officermast", "username", "ccode='" + kharedi.Ccode + "' and user_type='2'", "");

            //ds contains the current survey number that is selected to be certified
            //We fetch it from mut_kharedi table for current mutation number and ccode
            DataSet ds = objclscommonfunedit.funReturnDataSet(kharedi.Database, kharedi.Schema + ".mut_kharedi", " distinct ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights ", "mut_no=" + kharedi.Val + " and ccode = '" + kharedi.Ccode + "' and  or_code3 =53 and pin='" + kharedi.Pin + "' and pin1='" + kharedi.Pin1 + "' and pin2='" + kharedi.Pin2 + "' and pin3='" + kharedi.Pin3 + "' and pin4='" + kharedi.Pin4 + "' and pin5='" + kharedi.Pin5 + "' and pin6='" + kharedi.Pin6 + "' and pin7='" + kharedi.Pin7 + "' and pin8='" + kharedi.Pin8 + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = kharedi.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = kharedi.Schema;
                    history.Database = kharedi.Database;
                    history.Val = kharedi.Val;
                    history.User = kharedi.User;

                }
            }
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    //Here we find out the numeric value of the survey number and keep it in a "strSurvey" variable and we use it while inserting data
                    //in the form7_khata and form8a tables specifically for the numeric_pin field 
                    char[] charray = ((string)ds.Tables[0].Rows[i]["pin"]).Trim().ToCharArray();
                    string strSurvey = string.Empty;
                    foreach (char ch in charray)
                    {
                        if (ch >= '0' && ch <= '9')
                            strSurvey = strSurvey + ch;
                        else
                            break;
                    }
                    if (strSurvey == string.Empty)//Indicates that the survey number is having only character data and no numeric value so we set it to 0
                        strSurvey = "0";

                    objclscommonfunedit.funUpdateValueSevarthID(kharedi.Database, kharedi.Schema + ".mut_kharedi_buyer_khata", "seller_topan_name=''", "ccode='" + kharedi.Ccode + "' and pin='" + ds.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + ds.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + ds.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + ds.Tables[0].Rows[i]["pin8"].ToString() + "' and mut_no=" + kharedi.Val + " and seller_topan_name like '%@%'", "");


                    //select sellers records of given survey and assign to dsMKSK dataset                   
                    DataSet dsMKSK = objclscommonfunedit.funReturnDataSet(kharedi.Database, kharedi.Schema + ".mut_kharedi_seller_khata", "*", "mut_no='" + kharedi.Val + "' and ccode = '" + kharedi.Ccode + "' and pin='" + ds.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + ds.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + ds.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + ds.Tables[0].Rows[i]["pin8"].ToString() + "' ", "khata_no,temp_khata_no");

                    //select buyers records of given survey and assign to dsMKBK dataset
                    DataSet dsMKBK = objclscommonfunedit.funReturnDataSet(kharedi.Database, kharedi.Schema + ".mut_kharedi_buyer_khata", "distinct *,array_to_string(regexp_split_to_array(regexp_split_to_table(fname,E'\\,+'),E'\\#+'),',') as name", "mut_no='" + kharedi.Val + "' and ccode = '" + kharedi.Ccode + "' and pin='" + ds.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + ds.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + ds.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + ds.Tables[0].Rows[i]["pin8"].ToString() + "'", "");

                    string seller_khata_no = "";
                    string area = "";
                    int x = 0;

                    foreach (DataRow dr in dsMKSK.Tables[0].Rows)
                    {
                        int khata_no = 0;
                        int cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".form7_khata", "Count(distinct pin||pin1||pin2||pin3||pin4||pin5||pin6||pin7||pin8)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "'", "");
                        if (cnt > 1)
                        {
                            khata_no = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".holder_detail", "max(khata_no::int)+1", "ccode = '" + kharedi.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");

                        }
                        else
                        {
                            khata_no = Convert.ToInt32(dr["khata_no"]);

                        }



                        if ((fullsale == true && Convert.ToString(dr["special_case"]) == "") || (Convert.ToString(dr["special_case"]) != "" && Convert.ToString(dr["special_case"]) == "Yes") || (Convert.ToString(dr["special_case"]) != "" && Convert.ToBoolean(dr["special_case"]) == true))
                        {
                            if (cnt > 1)
                            {
                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "khata_no='" + khata_no + "'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "'", ref dbCmd4);
                                if (old_khata_no != khata_no.ToString())
                                {

                                    objclscommonfunedit.funExecuteQuery(kharedi.Database, "insert into " + kharedi.Schema + ".pre_holder_detail (ccode,   fname, mname, lname,  khata_no, khata_type, topan_name) select ccode,   fname, mname, lname,  " + khata_no + ", '2', topan_name from " + kharedi.Schema + ".pre_holder_detail where  ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' ", ref dbCmd4);
                                    objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "khata_type='2'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "'", ref dbCmd4);



                                    old_khata_no = khata_no.ToString();
                                }


                            }

                            area = objclscommonfunedit.funReturnSingleValue(kharedi.Database, kharedi.Schema + ".form7_khata", "total_area_h||'#'||potkharaba||'#'||assessment", "ccode = '" + kharedi.Ccode + "'  and khata_no='" + dr["khata_no"] + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"].ToString() + dr["mname"].ToString() + dr["lname"].ToString() + dr["topan_name"].ToString() + "' ,' ','')", "");

                            objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "marked='Y',mut_no=" + kharedi.Val + ",old_mut_no=mut_no", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"].ToString() + dr["mname"].ToString() + dr["lname"].ToString() + dr["topan_name"].ToString() + "' ,' ','')", ref dbCmd4);


                            decimal total_area_h = Convert.ToDecimal(area.Split('#')[0]);
                            decimal potkharaba = Convert.ToDecimal(area.Split('#')[1]);
                            decimal assessment = Convert.ToDecimal(area.Split('#')[2]);




                            if (seller_khata_no != Convert.ToString(dr["khata_no"]))
                            {
                                seller_khata_no = Convert.ToString(dr["khata_no"]);
                                int j = 0;

                                foreach (DataRow dr1 in dsMKBK.Tables[0].Select("seller_khata_no='" + dr["khata_no"] + "'"))
                                {
                                    string fname = "", mname = "", lname = "", topan_name = "";
                                    if (Convert.ToString(dr1["fname"]).Contains("#"))
                                    {
                                        if (Convert.ToString(dr1["name"]).Split(',').Length == 1)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = "";
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 2)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 3)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 4)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = Convert.ToString(dr1["name"]).Split(',')[3];
                                        }

                                    }
                                    else
                                    {
                                        fname = Convert.ToString(dr1["fname"]);
                                        mname = Convert.ToString(dr1["mname"]);
                                        lname = Convert.ToString(dr1["lname"]);
                                        topan_name = Convert.ToString(dr1["topan_name"]);
                                    }

                                    int buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".form7_khata", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' ", "");

                                    if (buyer_cnt == 0)
                                    {
                                        if (j == 0)
                                        {
                                            j = 1;
                                            objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname,topan_name,mut_no,total_area_h,potkharaba,assessment", "'" + kharedi.Ccode + "','" + Convert.ToString(dr1["pin"]) + "','" + Convert.ToString(dr1["pin1"]) + "','" + Convert.ToString(dr1["pin2"]) + "','" + Convert.ToString(dr1["pin3"]) + "','" + Convert.ToString(dr1["pin4"]) + "','" + Convert.ToString(dr1["pin5"]) + "','" + Convert.ToString(dr1["pin6"]) + "','" + Convert.ToString(dr1["pin7"]) + "','" + Convert.ToString(dr1["pin8"]) + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "'," + kharedi.Val + "," + total_area_h + "," + potkharaba + "," + assessment, ref dbCmd4);

                                            buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') ", "");
                                            if (buyer_cnt == 0)
                                            {
                                                objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "ccode,   khata_no, fname, mname, lname,topan_name,khata_type", "'" + kharedi.Ccode + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "','2'", ref dbCmd4);
                                            }
                                        }
                                        else
                                        {
                                            objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname,topan_name,mut_no", "'" + kharedi.Ccode + "','" + Convert.ToString(dr1["pin"]) + "','" + Convert.ToString(dr1["pin1"]) + "','" + Convert.ToString(dr1["pin2"]) + "','" + Convert.ToString(dr1["pin3"]) + "','" + Convert.ToString(dr1["pin4"]) + "','" + Convert.ToString(dr1["pin5"]) + "','" + Convert.ToString(dr1["pin6"]) + "','" + Convert.ToString(dr1["pin7"]) + "','" + Convert.ToString(dr1["pin8"]) + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "'," + kharedi.Val, ref dbCmd4);
                                            buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') ", "");
                                            if (buyer_cnt == 0)
                                            {
                                                objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "ccode, khata_no, fname, mname, lname,topan_name,khata_type", "'" + kharedi.Ccode + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "','2'", ref dbCmd4);
                                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "khata_type='2'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "'", ref dbCmd4);

                                            }
                                        }
                                    }
                                    else
                                    {
                                        total_area_h = Convert.ToDecimal(area.Split('#')[0]);
                                        potkharaba = Convert.ToDecimal(area.Split('#')[1]);
                                        if (j == 0)
                                        {
                                            if (total_area_h > 0 || potkharaba > 0)
                                            {

                                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + ",assessment=" + assessment, "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr1["pin"].ToString() + "' and pin1='" + dr1["pin1"].ToString() + "' and  pin2='" + dr1["pin2"].ToString() + "' and pin3='" + dr1["pin3"].ToString() + "' and pin4='" + dr1["pin4"].ToString() + "' and pin5='" + dr1["pin5"].ToString() + "' and pin6='" + dr1["pin6"].ToString() + "'  and pin7='" + dr1["pin7"].ToString() + "' and pin8 ='" + dr1["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','')", ref dbCmd4);

                                                area = "0#0#0";

                                            }
                                        }
                                    }
                                }

                            }
                            else
                            {


                                foreach (DataRow dr1 in dsMKBK.Tables[0].Select("seller_khata_no='" + dr["khata_no"] + "'"))
                                {
                                    string fname = "", mname = "", lname = "", topan_name = "";
                                    if (Convert.ToString(dr1["fname"]).Contains("#"))
                                    {
                                        if (Convert.ToString(dr1["name"]).Split(',').Length == 1)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = "";
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 2)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 3)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 4)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = Convert.ToString(dr1["name"]).Split(',')[3];
                                        }

                                    }
                                    else
                                    {
                                        fname = Convert.ToString(dr1["fname"]);
                                        mname = Convert.ToString(dr1["mname"]);
                                        lname = Convert.ToString(dr1["lname"]);
                                        topan_name = Convert.ToString(dr1["topan_name"]);
                                    }
                                    total_area_h = Convert.ToDecimal(area.Split('#')[0]);
                                    potkharaba = Convert.ToDecimal(area.Split('#')[1]);
                                    if (total_area_h > 0 || potkharaba > 0)
                                    {

                                        objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + ",assessment=" + assessment, "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr1["pin"].ToString() + "' and pin1='" + dr1["pin1"].ToString() + "' and  pin2='" + dr1["pin2"].ToString() + "' and pin3='" + dr1["pin3"].ToString() + "' and pin4='" + dr1["pin4"].ToString() + "' and pin5='" + dr1["pin5"].ToString() + "' and pin6='" + dr1["pin6"].ToString() + "'  and pin7='" + dr1["pin7"].ToString() + "' and pin8 ='" + dr1["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','')", ref dbCmd4);

                                        area = "0#0#0";

                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (DataRow dr1 in dsMKSK.Tables[0].Select("khata_no='" + dr["khata_no"] + "'"))
                            {

                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "mut_no=" + kharedi.Val + ",old_mut_no=mut_no", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr1["pin"].ToString() + "' and pin1='" + dr1["pin1"].ToString() + "' and  pin2='" + dr1["pin2"].ToString() + "' and pin3='" + dr1["pin3"].ToString() + "' and pin4='" + dr1["pin4"].ToString() + "' and pin5='" + dr1["pin5"].ToString() + "' and pin6='" + dr1["pin6"].ToString() + "'  and pin7='" + dr1["pin7"].ToString() + "' and pin8 ='" + dr1["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr1["fname"].ToString() + dr1["mname"].ToString() + dr1["lname"].ToString() + dr1["topan_name"].ToString() + "' ,' ','') ", ref dbCmd4);

                            }
                            if (cnt > 1)
                            {
                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "khata_no='" + khata_no + "'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "'", ref dbCmd4);

                                if (old_khata_no != khata_no.ToString())
                                {
                                    objclscommonfunedit.funExecuteQuery(kharedi.Database, "insert into " + kharedi.Schema + ".pre_holder_detail (ccode,   fname, mname, lname,  khata_no, khata_type, topan_name) select ccode,   fname, mname, lname,  '" + khata_no + "', '2', topan_name from " + kharedi.Schema + ".pre_holder_detail where  ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' ", ref dbCmd4);
                                    objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "khata_type='2'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "'", ref dbCmd4);

                                    old_khata_no = khata_no.ToString();
                                }
                            }
                            if (seller_khata_no != Convert.ToString(dr["khata_no"]))
                            {
                                seller_khata_no = Convert.ToString(dr["khata_no"]);
                                foreach (DataRow dr1 in dsMKBK.Tables[0].Select("seller_khata_no='" + dr["khata_no"] + "'"))
                                {
                                    string fname = "", mname = "", lname = "", topan_name = "";
                                    if (Convert.ToString(dr1["fname"]).Contains("#"))
                                    {
                                        if (Convert.ToString(dr1["name"]).Split(',').Length == 1)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = "";
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 2)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 3)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 4)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = Convert.ToString(dr1["name"]).Split(',')[3];
                                        }

                                    }
                                    else
                                    {
                                        fname = Convert.ToString(dr1["fname"]);
                                        mname = Convert.ToString(dr1["mname"]);
                                        lname = Convert.ToString(dr1["lname"]);
                                        topan_name = Convert.ToString(dr1["topan_name"]);
                                    }
                                    int buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".form7_khata", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' ", "");

                                    if (buyer_cnt == 0)
                                    {
                                        objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname,topan_name,mut_no", "'" + kharedi.Ccode + "','" + Convert.ToString(dr1["pin"]) + "','" + Convert.ToString(dr1["pin1"]) + "','" + Convert.ToString(dr1["pin2"]) + "','" + Convert.ToString(dr1["pin3"]) + "','" + Convert.ToString(dr1["pin4"]) + "','" + Convert.ToString(dr1["pin5"]) + "','" + Convert.ToString(dr1["pin6"]) + "','" + Convert.ToString(dr1["pin7"]) + "','" + Convert.ToString(dr1["pin8"]) + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "'," + kharedi.Val, ref dbCmd4);

                                        buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') ", "");
                                        if (buyer_cnt == 0)
                                        {
                                            objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "ccode,khata_no, fname, mname, lname,topan_name,khata_type", "'" + kharedi.Ccode + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "','2'", ref dbCmd4);
                                            objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "khata_type='2'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "'", ref dbCmd4);

                                        }
                                    }

                                }
                            }
                        }
                        x++;
                    }

                    #region [---form7_orights---]
                    //Now we check whether there are other rights for the current survey number
                    if (Convert.ToString(ds.Tables[0].Rows[i]["other_rights"]) != "")
                        //Other rights found so we insert them in the form7_orights table with the other_rights_code = 25
                        //and other_rights_sub_code = 0
                        objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_form7_orights", "ccode,numeric_pin,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no", "'" + kharedi.Ccode + "'," + strSurvey + ",'" + ds.Tables[0].Rows[i]["pin"].ToString() + "','" + ds.Tables[0].Rows[i]["pin1"].ToString() + "', '" + ds.Tables[0].Rows[i]["pin2"].ToString() + "','" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin6"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin8"].ToString() + "'," + 25 + "," + 0 + ",'" + ds.Tables[0].Rows[i]["other_rights"] + "'," + kharedi.Val + "", ref dbCmd4);
                    #endregion

                }
            }

        }



        // this function is used to generate preview after mutation entry is saved
        // logic is as same as certification function except some point mentioned below
        // 1. history function is not called
        // 2. audit maintaning functions are not used
        // 3. in preview code we used pre tables instead of 7 main tables to show desired effects which are exact replica of 7 tables
        // 4. in preview we are not updating any mutation data for certification flags like mutation certified/rejected, effects are correct / incorrect etc
        //    no main table of 7/12 are updated here - only the post certification 7/12 from preview temp tables is shown to user
        public void preview_saveMrutyupatra(objCertify kharedi, DbCommand dbCmd4, bool fullsale)
        {
            string old_khata_no = "";

            //Here we fetch the login id of the current village code as we need to save it in the audit table for application level auditing
            string loginid = objclscommonfunedit.funReturnSingleValue(kharedi.Database, kharedi.Schema + ".m_officermast", "username", "ccode='" + kharedi.Ccode + "' and user_type='2'", "");

            //ds contains the current survey number that is selected to be certified
            //We fetch it from mut_kharedi table for current mutation number and ccode
            DataSet ds = objclscommonfunedit.funReturnDataSet(kharedi.Database, kharedi.Schema + ".verify_mut_kharedi", " distinct * ", "mut_no=" + kharedi.Val + " and ccode = '" + kharedi.Ccode + "' and  or_code3 =53 and pin='" + kharedi.Pin + "' and pin1='" + kharedi.Pin1 + "' and pin2='" + kharedi.Pin2 + "' and pin3='" + kharedi.Pin3 + "' and pin4='" + kharedi.Pin4 + "' and pin5='" + kharedi.Pin5 + "' and pin6='" + kharedi.Pin6 + "' and pin7='" + kharedi.Pin7 + "' and pin8='" + kharedi.Pin8 + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = kharedi.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = kharedi.Schema;
                    history.Database = kharedi.Database;
                    history.Val = kharedi.Val;
                    history.User = kharedi.User;

                }
            }
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    //Here we find out the numeric value of the survey number and keep it in a "strSurvey" variable and we use it while inserting data
                    //in the form7_khata and form8a tables specifically for the numeric_pin field 
                    char[] charray = ((string)ds.Tables[0].Rows[i]["pin"]).Trim().ToCharArray();
                    string strSurvey = string.Empty;
                    foreach (char ch in charray)
                    {
                        if (ch >= '0' && ch <= '9')
                            strSurvey = strSurvey + ch;
                        else
                            break;
                    }
                    if (strSurvey == string.Empty)//Indicates that the survey number is having only character data and no numeric value so we set it to 0
                        strSurvey = "0";

                    //select sellers records of given survey and assign to dsMKSK dataset                   
                    DataSet dsMKSK = objclscommonfunedit.funReturnDataSet(kharedi.Database, kharedi.Schema + ".verify_mut_kharedi_seller_khata", "distinct *", "mut_no='" + kharedi.Val + "' and ccode = '" + kharedi.Ccode + "' and pin='" + ds.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + ds.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + ds.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + ds.Tables[0].Rows[i]["pin8"].ToString() + "' ", "khata_no,temp_khata_no");

                    //select buyers records of given survey and assign to dsMKBK dataset
                    DataSet dsMKBK = objclscommonfunedit.funReturnDataSet(kharedi.Database, kharedi.Schema + ".verify_mut_kharedi_buyer_khata", "distinct *,array_to_string(regexp_split_to_array(regexp_split_to_table(fname,E'\\,+'),E'\\#+'),',') as name", "mut_no='" + kharedi.Val + "' and ccode = '" + kharedi.Ccode + "' and pin='" + ds.Tables[0].Rows[i]["pin"].ToString() + "' and pin1='" + ds.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + ds.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + ds.Tables[0].Rows[i]["pin6"].ToString() + "'  and pin7='" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8 ='" + ds.Tables[0].Rows[i]["pin8"].ToString() + "'", "");

                    string seller_khata_no = "";
                    string area = "";
                    int x = 0;

                    foreach (DataRow dr in dsMKSK.Tables[0].Rows)
                    {
                        int khata_no = 0;
                        int cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".form7_khata", "Count(distinct pin||pin1||pin2||pin3||pin4||pin5||pin6||pin7||pin8)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "'", "");
                        if (cnt > 1)
                        {
                            khata_no = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".holder_detail", "max(khata_no::int)+1", "ccode = '" + kharedi.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");

                        }
                        else
                        {
                            khata_no = Convert.ToInt32(dr["khata_no"]);

                        }



                        if ((fullsale == true && Convert.ToString(dr["special_case"]) == "") || (Convert.ToString(dr["special_case"]) != "" && Convert.ToString(dr["special_case"]) == "Yes") || (Convert.ToString(dr["special_case"]) != "" && Convert.ToBoolean(dr["special_case"]) == true))
                        {
                            if (cnt > 1)
                            {
                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "khata_no='" + khata_no + "'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "'", ref dbCmd4);
                                if (old_khata_no != khata_no.ToString())
                                {
                                    objclscommonfunedit.funExecuteQuery(kharedi.Database, "insert into " + kharedi.Schema + ".pre_holder_detail (ccode,   fname, mname, lname,  khata_no, khata_type, topan_name) select ccode,   fname, mname, lname,  " + khata_no + ", '2', topan_name from " + kharedi.Schema + ".pre_holder_detail where  ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' ", ref dbCmd4);
                                    old_khata_no = khata_no.ToString();
                                }
                            }

                            area = objclscommonfunedit.funReturnSingleValue(kharedi.Database, kharedi.Schema + ".form7_khata", "total_area_h||'#'||potkharaba||'#'||assessment", "ccode = '" + kharedi.Ccode + "'  and khata_no='" + dr["khata_no"] + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"].ToString() + dr["mname"].ToString() + dr["lname"].ToString() + dr["topan_name"].ToString() + "' ,' ','')", "");

                            objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "marked='Y',mut_no=" + kharedi.Val + ",old_mut_no=mut_no", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"].ToString() + dr["mname"].ToString() + dr["lname"].ToString() + dr["topan_name"].ToString() + "' ,' ','')", ref dbCmd4);


                            decimal total_area_h = Convert.ToDecimal(area.Split('#')[0]);
                            decimal potkharaba = Convert.ToDecimal(area.Split('#')[1]);
                            decimal assessment = Convert.ToDecimal(area.Split('#')[2]);
                            if (seller_khata_no != Convert.ToString(dr["khata_no"]))
                            {
                                seller_khata_no = Convert.ToString(dr["khata_no"]);
                                int j = 0;

                                foreach (DataRow dr1 in dsMKBK.Tables[0].Select("seller_khata_no='" + dr["khata_no"] + "'"))
                                {
                                    string fname = "", mname = "", lname = "", topan_name = "";
                                    if (Convert.ToString(dr1["fname"]).Contains("#"))
                                    {
                                        if (Convert.ToString(dr1["name"]).Split(',').Length == 1)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = "";
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 2)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 3)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 4)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = Convert.ToString(dr1["name"]).Split(',')[3];
                                        }

                                    }
                                    else
                                    {
                                        fname = Convert.ToString(dr1["fname"]);
                                        mname = Convert.ToString(dr1["mname"]);
                                        lname = Convert.ToString(dr1["lname"]);
                                        topan_name = Convert.ToString(dr1["topan_name"]);
                                    }

                                    int buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".form7_khata", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' ", "");

                                    if (buyer_cnt == 0)
                                    {

                                        if (j == 0)
                                        {
                                            j = 1;
                                            objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname,topan_name,mut_no,total_area_h,potkharaba,assessment", "'" + kharedi.Ccode + "','" + Convert.ToString(dr1["pin"]) + "','" + Convert.ToString(dr1["pin1"]) + "','" + Convert.ToString(dr1["pin2"]) + "','" + Convert.ToString(dr1["pin3"]) + "','" + Convert.ToString(dr1["pin4"]) + "','" + Convert.ToString(dr1["pin5"]) + "','" + Convert.ToString(dr1["pin6"]) + "','" + Convert.ToString(dr1["pin7"]) + "','" + Convert.ToString(dr1["pin8"]) + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "'," + kharedi.Val + "," + total_area_h + "," + potkharaba + "," + assessment, ref dbCmd4);
                                            objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "ccode,   khata_no, fname, mname, lname,topan_name,khata_type", "'" + kharedi.Ccode + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "','2'", ref dbCmd4);

                                        }
                                        else
                                        {
                                            objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname,topan_name,mut_no", "'" + kharedi.Ccode + "','" + Convert.ToString(dr1["pin"]) + "','" + Convert.ToString(dr1["pin1"]) + "','" + Convert.ToString(dr1["pin2"]) + "','" + Convert.ToString(dr1["pin3"]) + "','" + Convert.ToString(dr1["pin4"]) + "','" + Convert.ToString(dr1["pin5"]) + "','" + Convert.ToString(dr1["pin6"]) + "','" + Convert.ToString(dr1["pin7"]) + "','" + Convert.ToString(dr1["pin8"]) + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "'," + kharedi.Val, ref dbCmd4);
                                            objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "ccode,   khata_no, fname, mname, lname,topan_name,khata_type", "'" + kharedi.Ccode + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "','2'", ref dbCmd4);

                                        }
                                    }
                                    else
                                    {
                                        total_area_h = Convert.ToDecimal(area.Split('#')[0]);
                                        potkharaba = Convert.ToDecimal(area.Split('#')[1]);
                                        if (total_area_h > 0 || potkharaba > 0)
                                        {

                                            objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + ",assessment=" + assessment, "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr1["pin"].ToString() + "' and pin1='" + dr1["pin1"].ToString() + "' and  pin2='" + dr1["pin2"].ToString() + "' and pin3='" + dr1["pin3"].ToString() + "' and pin4='" + dr1["pin4"].ToString() + "' and pin5='" + dr1["pin5"].ToString() + "' and pin6='" + dr1["pin6"].ToString() + "'  and pin7='" + dr1["pin7"].ToString() + "' and pin8 ='" + dr1["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','')", ref dbCmd4);

                                            area = "0#0#0";

                                        }
                                    }
                                }

                            }
                            else
                            {


                                foreach (DataRow dr1 in dsMKBK.Tables[0].Select("seller_khata_no='" + dr["khata_no"] + "'"))
                                {
                                    string fname = "", mname = "", lname = "", topan_name = "";
                                    if (Convert.ToString(dr1["fname"]).Contains("#"))
                                    {
                                        if (Convert.ToString(dr1["name"]).Split(',').Length == 1)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = "";
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 2)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 3)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 4)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = Convert.ToString(dr1["name"]).Split(',')[3];
                                        }

                                    }
                                    else
                                    {
                                        fname = Convert.ToString(dr1["fname"]);
                                        mname = Convert.ToString(dr1["mname"]);
                                        lname = Convert.ToString(dr1["lname"]);
                                        topan_name = Convert.ToString(dr1["topan_name"]);
                                    }
                                    total_area_h = Convert.ToDecimal(area.Split('#')[0]);
                                    potkharaba = Convert.ToDecimal(area.Split('#')[1]);
                                    if (total_area_h > 0 || potkharaba > 0)
                                    {

                                        objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + ",assessment=" + assessment, "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr1["pin"].ToString() + "' and pin1='" + dr1["pin1"].ToString() + "' and  pin2='" + dr1["pin2"].ToString() + "' and pin3='" + dr1["pin3"].ToString() + "' and pin4='" + dr1["pin4"].ToString() + "' and pin5='" + dr1["pin5"].ToString() + "' and pin6='" + dr1["pin6"].ToString() + "'  and pin7='" + dr1["pin7"].ToString() + "' and pin8 ='" + dr1["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','')", ref dbCmd4);

                                        area = "0#0#0";

                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (DataRow dr1 in dsMKSK.Tables[0].Select("khata_no='" + dr["khata_no"] + "'"))
                            {

                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "mut_no=" + kharedi.Val + ",old_mut_no=mut_no", "ccode = '" + kharedi.Ccode + "' and khata_no='" + khata_no + "' and pin='" + dr1["pin"].ToString() + "' and pin1='" + dr1["pin1"].ToString() + "' and  pin2='" + dr1["pin2"].ToString() + "' and pin3='" + dr1["pin3"].ToString() + "' and pin4='" + dr1["pin4"].ToString() + "' and pin5='" + dr1["pin5"].ToString() + "' and pin6='" + dr1["pin6"].ToString() + "'  and pin7='" + dr1["pin7"].ToString() + "' and pin8 ='" + dr1["pin8"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr1["fname"].ToString() + dr1["mname"].ToString() + dr1["lname"].ToString() + dr1["topan_name"].ToString() + "' ,' ','')", ref dbCmd4);

                            }
                            if (cnt > 1)
                            {
                                objclscommonfunedit.funUpdateValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "khata_no='" + khata_no + "'", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "'", ref dbCmd4);
                                if (old_khata_no != khata_no.ToString())
                                {
                                    objclscommonfunedit.funExecuteQuery(kharedi.Database, "insert into " + kharedi.Schema + ".pre_holder_detail (ccode,   fname, mname, lname,  khata_no, khata_type, topan_name) select ccode,   fname, mname, lname,  " + khata_no + ", '2', topan_name from " + kharedi.Schema + ".pre_holder_detail where  ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' ", ref dbCmd4);
                                    old_khata_no = khata_no.ToString();
                                }
                            }
                            if (seller_khata_no != Convert.ToString(dr["khata_no"]))
                            {
                                seller_khata_no = Convert.ToString(dr["khata_no"]);
                                foreach (DataRow dr1 in dsMKBK.Tables[0].Select("seller_khata_no='" + dr["khata_no"] + "'"))
                                {
                                    string fname = "", mname = "", lname = "", topan_name = "";
                                    if (Convert.ToString(dr1["fname"]).Contains("#"))
                                    {
                                        if (Convert.ToString(dr1["name"]).Split(',').Length == 1)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = "";
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 2)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = "";
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 3)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = "";
                                        }
                                        else if (Convert.ToString(dr1["name"]).Split(',').Length == 4)
                                        {
                                            fname = Convert.ToString(dr1["name"]).Split(',')[0];
                                            mname = Convert.ToString(dr1["name"]).Split(',')[1];
                                            lname = Convert.ToString(dr1["name"]).Split(',')[2];
                                            topan_name = Convert.ToString(dr1["name"]).Split(',')[3];
                                        }

                                    }
                                    else
                                    {
                                        fname = Convert.ToString(dr1["fname"]);
                                        mname = Convert.ToString(dr1["mname"]);
                                        lname = Convert.ToString(dr1["lname"]);
                                        topan_name = Convert.ToString(dr1["topan_name"]);
                                    }

                                    int buyer_cnt = objclscommonfunedit.funReturnSingleValueInt(kharedi.Database, kharedi.Schema + ".form7_khata", "Count(*)", "ccode = '" + kharedi.Ccode + "' and khata_no='" + dr["khata_no"] + "' and   replace(fname||mname||lname||topan_name,' ','') = replace('" + fname + mname + lname + topan_name + "' ,' ','') and pin='" + dr["pin"].ToString() + "' and pin1='" + dr["pin1"].ToString() + "' and  pin2='" + dr["pin2"].ToString() + "' and pin3='" + dr["pin3"].ToString() + "' and pin4='" + dr["pin4"].ToString() + "' and pin5='" + dr["pin5"].ToString() + "' and pin6='" + dr["pin6"].ToString() + "'  and pin7='" + dr["pin7"].ToString() + "' and pin8 ='" + dr["pin8"].ToString() + "' ", "");

                                    if (buyer_cnt == 0)
                                    {
                                        objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname,topan_name,mut_no", "'" + kharedi.Ccode + "','" + Convert.ToString(dr1["pin"]) + "','" + Convert.ToString(dr1["pin1"]) + "','" + Convert.ToString(dr1["pin2"]) + "','" + Convert.ToString(dr1["pin3"]) + "','" + Convert.ToString(dr1["pin4"]) + "','" + Convert.ToString(dr1["pin5"]) + "','" + Convert.ToString(dr1["pin6"]) + "','" + Convert.ToString(dr1["pin7"]) + "','" + Convert.ToString(dr1["pin8"]) + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "'," + kharedi.Val, ref dbCmd4);
                                        objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_holder_detail", "ccode,   khata_no, fname, mname, lname,topan_name,khata_type", "'" + kharedi.Ccode + "','" + khata_no + "','" + fname + "','" + mname + "','" + lname + "','" + topan_name + "','2'", ref dbCmd4);

                                    }

                                }
                            }
                        }
                        x++;
                    }

                    #region [---form7_orights---]
                    //Now we check whether there are other rights for the current survey number
                    if (Convert.ToString(ds.Tables[0].Rows[i]["other_rights"]) != "")
                        //Other rights found so we insert them in the form7_orights table with the other_rights_code = 25
                        //and other_rights_sub_code = 0
                        objclscommonfunedit.funInserSingleValue(kharedi.Database, kharedi.Schema + ".pre_form7_orights", "ccode,numeric_pin,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no", "'" + kharedi.Ccode + "'," + strSurvey + ",'" + ds.Tables[0].Rows[i]["pin"].ToString() + "','" + ds.Tables[0].Rows[i]["pin1"].ToString() + "', '" + ds.Tables[0].Rows[i]["pin2"].ToString() + "','" + ds.Tables[0].Rows[i]["pin3"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin4"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin5"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin6"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin7"].ToString() + "' ,'" + ds.Tables[0].Rows[i]["pin8"].ToString() + "'," + 25 + "," + 0 + ",'" + ds.Tables[0].Rows[i]["other_rights"] + "'," + kharedi.Val + "", ref dbCmd4);
                    #endregion

                }
            }

        }
    }
}
