//1.21/12/2015  189 for processing waras mutation select currently only live names of dieseased person from from7_khata and holder_detail by putting condition marked <>'Y'
//2.21/12/2015  189 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
//3.21/12/2015  189 potkharaba not updated : retrive and insert potkharaba area
//4.11012016 update for tblrordetails 
//189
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
    public class clsWaras
    {
        clscommonfunedit objclscommonfunedit;
        clsHistory objHistory;
        clsAgristack objAgristack;
        objCertify history = new objCertify();
        DataSet DS_MK = new DataSet();
        DataSet dsMutKharedi = new DataSet();
        DataSet dsMutKharediBuyer = new DataSet();
        DataSet dsMutOtherRights = new DataSet();
        DataSet ds1 = new DataSet();
        DataSet ds8a = new DataSet();
        DataSet flag = new DataSet();
        DataSet ds_h = new DataSet();

        // DataSet DS_MK = new DataSet();
        DataSet DS_MKB = new DataSet();
        DataSet DS_MKB_existing_khatedar = new DataSet();
        DataSet DS_MKS = new DataSet();
        DataSet DS_HD = new DataSet();
        DataSet DS_F7K = new DataSet();

        string loginid = string.Empty;

        clsUser objUser = new clsUser();

        public clsWaras(clsUser _objUser)
        {
            objUser = _objUser;
            objclscommonfunedit = new clscommonfunedit(objUser);
            objHistory = new clsHistory(objUser);
            objAgristack = new clsAgristack(objUser);
        }

        //mutation certification function (waras, maytache nav kami karne, APAK, Ekume, rajpatrane navat badal, vishvastanche nav badlne) 
        //first parameter of function (waras) contains information about mutation and village like mutation number,database name, schema name, ccode, village name,selected pin, current user etc.
        //second parameter of function is command object. Used to implement transaction
        public string certifyWaras(objCertify waras, DbCommand dbCmd4)
        {
            //This is a flag that will be used to return a success / failure of the certification logic in the pgEntryVerify page
            //By default we set it to true and in case if an error occurs then we return a false

            int ii = 1;
            waras.Flag = "true";
            //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
            //this objUser contains database name,district code, user name and user type
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //Here we fetch the login id (sevarth) of the current user (circle officer) as we need to save it in the audit table for application level auditing
            loginid = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".m_officermast", "username", "ccode='" + waras.Ccode + "' and user_type='2'", "");
            //Here we fetch all survey numbers of current mutation which are yet not certified
            //for this we use condition or_code4<>2 means not certified state
            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi as a join " + waras.Schema + ".mut_kharedi_seller as b on a.ccode=b.ccode and a.mut_no=b.mut_no", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,b.seller_khata_no", "a.mut_no=" + waras.Val + " and a.ccode = '" + waras.Ccode + "' and a.or_code4<>2 and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) not in  (select pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + waras.Schema + ".form7_khata where ccode='"+waras.Ccode+"' and khata_no='500001' )", "b.seller_khata_no");
            //create dataview dt. Assign value of ds_h to dataview and convert it into datatable with distinct survey list            
            DataView dv = ds_h.Tables[0].DefaultView;
            DataTable dt = dv.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8");

            //loop on survey numbers
            if (dt.Rows.Count > 0)
            {
                //initialisation and declaration of name variable which used to avoid multiple time processing of same name
                string name = "";
                string buyer_name = "";
                //initialisation and declaration of seller_khata_no variable which used to avoid multiple time processing of same khata number
                string seller_khata_no = "";
                //Here we loop through the ds and save the records in the history schema for important 7 related tables
                for (int w = 0; w <= dt.Rows.Count - 1; w++)
                {
                    //Assignment of values to properties of history class object 
                    history.Ccode = waras.Ccode;
                    history.Pin = dt.Rows[w]["pin"].ToString();
                    history.Pin1 = dt.Rows[w]["pin1"].ToString();
                    history.Pin2 = dt.Rows[w]["pin2"].ToString();
                    history.Pin3 = dt.Rows[w]["pin3"].ToString();
                    history.Pin4 = dt.Rows[w]["pin4"].ToString();
                    history.Pin5 = dt.Rows[w]["pin5"].ToString();
                    history.Pin6 = dt.Rows[w]["pin6"].ToString();
                    history.Pin7 = dt.Rows[w]["pin7"].ToString();
                    history.Pin8 = dt.Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;
                    //Here we invoke the insert function present in the clsHistory class which actually inserts
                    //data from the important 7 related tables into the history schema's 7 related tables
                    objHistory.insertdata_history(history, dbCmd4);

                    //Here we select all distinct records of current survey and mutation from mut_kharedi_buyer table
                    DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and (replace(replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ',''),'	','')) not in (select replace(replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ',''),'	','') from " + history.Schema + ".form7_khata where  marked<>'Y' and  (ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select ccode,seller_khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi_seller where ccode='" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and mut_no=" + history.Val + ") )", "usrno");

                   
                    //Here we take join of mut_kharedi_seller and form7_khata to find out live sellers (not marked in form7_khata) and ckeck for seller_name (mut_kharedi_seller) is "Yes" to bracket the seller 
                    DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller as a join " + history.Schema + ".form7_khata as b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.seller_khata_no=b.khata_no", "distinct a.*", "a.mut_no='" + history.Val + "' and a.ccode = '" + history.Ccode + "'and a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8 + "' and b.marked<>'Y' and seller_name='YES'", "seller_khata_no");


                    if (DS_MKS == null || DS_MKS.Tables.Count == 0 || DS_MKS.Tables[0].Rows.Count==0)
                    {
                        throw new System.OperationCanceledException("या सर्वे क्रमांकावर सदर खातेदार उपलब्ध नसल्यामुळे फेरफार प्रमाणित होऊ शकत नाही.");
                    }
                    //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                    foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                    {
                        int cnt = 0;
                        //find out count of current seller in the current survey with selected khata 
                        cnt = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata", "Count(*)", "ccode = '" + history.Ccode + "' and    pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') ", "");
                        //if count is more than 1 then delete the marked record from the khata
                        if (cnt > 1)
                        {
                            cnt = objclscommonfunedit.funDeleteRecordSevarthID(history.Database, history.Schema + ".form7_khata", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and marked='Y'", waras.User, ref dbCmd4);

                        }
                        //if count is 1 then check is seller is live or not 
                        //if seler found as marked then throw OperationCanceledException exception.
                        else if (cnt == 1)
                        {
                            cnt = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata", "Count(*)", "ccode = '" + history.Ccode + "' and    pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "'  ,' ','') and marked<>'Y' ", "");

                            if (cnt == 0)
                                throw new System.OperationCanceledException("या सर्वे क्रमांकावर सदर खातेदार  (खाते क्रमांक:" + Convert.ToString(drow["seller_khata_no"]) + ", नाव : " + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + " ) उपलब्ध नसल्यामुळे सदर फेरफार प्रमाणित होऊ शकत नाही. हा फेरफार घेतल्यानंतर एडिट अथवा रि-एडिट आज्ञावली मधून अथवा इफेरफार मधून आदेशाच्या फेरफाराने या खातेसंदर्भात काही दुरुस्त्या उदा. खाते क्रमांक बदलणे अथवा नाव बदलणे इत्यादी झाल्यामुळे आता फेरफार माहिती व सद्य स्थितीतील ७/१२ वर फरक निर्माण झाला आहे. यामुळे हा फेरफार मंजूर करता येणार नाही. टीप: पुन्हा नवीन फेरफार घेऊन पुढील कार्यवाही करावी.");
                        }
                        //if count found 0 then throw OperationCanceledException exception.
                        else if (cnt == 0)
                        {
                            throw new System.OperationCanceledException("या सर्वे क्रमांकावर सदर खातेदार  (खाते क्रमांक:" + Convert.ToString(drow["seller_khata_no"]) + ", नाव : " + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + " ) उपलब्ध नसल्यामुळे सदर फेरफार प्रमाणित होऊ शकत नाही. हा फेरफार घेतल्यानंतर एडिट अथवा रि-एडिट आज्ञावली मधून अथवा इफेरफार मधून आदेशाच्या फेरफाराने या खातेसंदर्भात काही दुरुस्त्या उदा. खाते क्रमांक बदलणे अथवा नाव बदलणे इत्यादी झाल्यामुळे आता फेरफार माहिती व सद्य स्थितीतील ७/१२ वर फरक निर्माण झाला आहे. यामुळे हा फेरफार मंजूर करता येणार नाही. टीप: पुन्हा नवीन फेरफार घेऊन पुढील कार्यवाही करावी.");

                        }
                        //mark current seller as 'Y' in the current survey and set current_mut_no to old and new mutation number to current mutation                      
                        objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", loginid, ref dbCmd4);

                    }
                    //declare and set old_khata_no to blank string. This variable user to khata processing 
                    string old_khata_no = "";
                    //loop on sellers records
                    foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                    {

                        string sellers_khata_type = "3";

                        sellers_khata_type = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".holder_detail ", "max(khata_type)", "ccode='" + history.Ccode + "' and khata_no='" + drow["seller_khata_no"] + "' and khata_type in (2,3,4,5,6)", "");
                        if (sellers_khata_type == "")
                        {
                            sellers_khata_type = "3";
                        }

                        if (DS_MKS.Tables[0].Rows.Count > 0)
                        {
                            //here we fetch current users details from form7_khata like khata_type,usr_no, area etc. by taking join of holder_detail and form7_khata
                            DS_F7K = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_khata a," + history.Schema + ".holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(round(avg(a.total_area_h),4),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.ccode = '" + history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') and  a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8.ToString() + "' and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.marked<>'Y'  Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                            //here we fetch max usr number of current khata of current survey from form7_khata
                            DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".holder_detail a," + history.Schema + ".form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(drow["fname"]) + Convert.ToString(drow["mname"]) + Convert.ToString(drow["lname"]) + Convert.ToString(drow["topan_name"]) + "',' ','') and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                            //if DS_F7K having rows count is gretter than 0 then proceed
                            if (DS_F7K.Tables[0].Rows.Count > 0)
                            {
                                //assign current sellers khata number to mkhata_no  variable
                                string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                                //assign usrno number to usrcount variable  
                                int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0]["usrno"].ToString());
                                //survey number loop
                                for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++)
                                {
                                    //if old_khata_no not matching with current khata number then proceed. This confirms only one time khata processing for khata number
                                    if (old_khata_no != DS_F7K.Tables[0].Rows[0]["khata_no"].ToString())
                                    {
                                        //declaration of some variables used to area calculation
                                        decimal total_area_h = 0, assessment = 0, potkharaba = 0;
                                        int anne = 0, pai = 0;
                                        //fecth area of current user on khata number of selected survey
                                        DataSet f7_area = objclscommonfunedit.funReturnDataSet_waras(history.Database, history.Schema, history.Ccode, DS_F7K.Tables[0].Rows[i]["khata_no"].ToString(), DS_F7K.Tables[0].Rows[i]["pin"].ToString(), DS_F7K.Tables[0].Rows[i]["pin1"].ToString(), DS_F7K.Tables[0].Rows[i]["pin2"].ToString(), DS_F7K.Tables[0].Rows[i]["pin3"].ToString(), DS_F7K.Tables[0].Rows[i]["pin4"].ToString(), DS_F7K.Tables[0].Rows[i]["pin5"].ToString(), DS_F7K.Tables[0].Rows[i]["pin6"].ToString(), DS_F7K.Tables[0].Rows[i]["pin7"].ToString(), DS_F7K.Tables[0].Rows[i]["pin8"].ToString(), DS_MKS.Tables[0]);
                                        if (f7_area != null)
                                        {
                                            //Assign area value to the variables like total_area_h,assessemnt,anne,pai,potkharaba
                                            foreach (DataRow drx in f7_area.Tables[0].Rows)
                                            {
                                                total_area_h += Convert.ToDecimal(drx[0]);
                                                assessment += Convert.ToDecimal(drx[1]);
                                                anne += Convert.ToInt32(drx[2]);
                                                pai += Convert.ToInt32(drx[3]);
                                                potkharaba += Convert.ToDecimal(drx[4]);
                                            }
                                        }
                                        //assign max usr number to usrnoMax variable
                                        //this variable is used for maintaining order of names 
                                        int usrnoMax = usrcount;
                                        //loop on dskhata_usrno to find out max usr number and assign it to usrnoMax variable
                                        foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                            usrnoMax = Convert.ToInt32(dr["usrno"]);
                                        //if khata type is 1 and buyer are exist then update khata type to 2
                                        //it means buyer or buyers are going to add in individual khata to we update its khata type to 2 (jont)
                                        if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB.Tables[0].Rows.Count > 1)
                                            objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".holder_detail", "khata_type =" + sellers_khata_type, "ccode = '" + history.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') AND khata_type = 1 and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", loginid, ref dbCmd4);

                                        DS_MKB_existing_khatedar = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ','') not in  (select replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ','') from " + history.Schema + ".form7_khata where ccode='" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and marked<>'Y')", "usrno");
                 
                                        //if buyer exist then proceed (row count of DS_MKB is gretter than 0)
                                        if (DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 0 && DS_MKB_existing_khatedar != null && DS_MKB_existing_khatedar.Tables[0].Rows.Count > 0)
                                        {
                                            //variable declarations
                                            int k = 0;
                                            int first_name = 0;
                                            for (int j = 0; j <= DS_MKB.Tables[0].Rows.Count - 1; j++) // loop on buyers dataset
                                            {
                                                //check is buyer is already exist in the khata
                                                Int32 i5 = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata", "COUNT(*)", "ccode='" + history.Ccode + "'  and  pin='" + DS_F7K.Tables[0].Rows[i]["pin"].ToString() + "' and  pin1='" + DS_F7K.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_F7K.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_F7K.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_F7K.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_F7K.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_F7K.Tables[0].Rows[i]["pin6"].ToString() + "' and pin7='" + DS_F7K.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8='" + DS_F7K.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[k][20] +"#"+ DS_MKB.Tables[0].Rows[k][21] +"#"+ DS_MKB.Tables[0].Rows[k][22] +"#"+ DS_MKB.Tables[0].Rows[k][23] + "' ,' ','')  and marked<>'Y'", ""));
                                                //if buyer not found in sellers khata then proceed
                                                if (i5 == 0)
                                                {
                                                    //if khata type of seller is 1 and buyer is also 1 then insert buyer name in form7_khata with sellers area
                                                    if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && j == 0 && DS_MKB.Tables[0].Rows.Count == 1)//***************for single New Khata
                                                        objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", loginid, ref dbCmd4);
                                                    else
                                                    {
                                                        //if first_name is 0 means first buyer name is going to insert into form7_khata 
                                                        if (first_name == 0)
                                                        {
                                                            //set first name variable to 1
                                                            first_name = 1;
                                                            // insert buyer name in form7_khata with sellers area
                                                            objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "' ,round( " + total_area_h + ",4),round(" + assessment + ",2)," + anne + "," + pai + ",round(" + potkharaba + ",4)", loginid, ref dbCmd4);
                                                        }
                                                        else
                                                            //insert buyer name in form7_khata with 0 area because we already inserted first buyer name with sellers area
                                                            objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "'", loginid, ref dbCmd4);
                                                    }
                                                    //increment the variables (to fullfill loops requirement)
                                                    k++;
                                                    usrnoMax++;
                                                }
                                                //if buyer found then skip the code and increment the variables (to fullfill loops requirement)
                                                else
                                                {
                                                    k++;
                                                    usrnoMax++;
                                                }
                                            }
                                        }
                                        //when no buyer is found then this code executes (for maytache nav karne, APAK, Akume and hakk sod mutation where there will be no buyer)
                                        else
                                        {
                                            //loop on sellers data set
                                            foreach (DataRow dr in DS_MKS.Tables[0].Select("seller_khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'"))
                                            {

                                                //get count of current khata numbers total rows from holder_details
                                                int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                                                //if count is 2 then proceed (only two names in khata and from them one is seller)
                                                if (hd_cnt == 2)
                                                {
                                                    //get max khata number from holder_details
                                                    int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                    //update current khata number's khata type to 1                                                   
                                                    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "'", waras.User, ref dbCmd4);

                                                    //if seller_khata_no is not matching with current khata numebsr and name does not contain seller name then proceed (this is for aoid multiple time processing on same khata and name)
                                                    if (seller_khata_no != Convert.ToString(dr["seller_khata_no"]) || (seller_khata_no != Convert.ToString(dr["seller_khata_no"]) && !name.Contains(Convert.ToString(DS_MKS.Tables[0].Rows[0][6]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][7]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][8]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][9]))))
                                                    {
                                                        if (seller_khata_no != "")
                                                        {
                                                            ii++;
                                                        }
                                                        //assign current seller khata number value to seller_khata_no variable
                                                        seller_khata_no = Convert.ToString(dr["seller_khata_no"]);
                                                        //add current seller name in name field 
                                                        name += Convert.ToString(DS_MKS.Tables[0].Rows[0][6]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][7]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][8]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][9]);
                                                        //update khata number with max khata number of all rows of current khata number which name is not matching with sellers name
                                                        //this step is required to divide this khata into two independent khata's
                                                        objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_no='" + (maxkhatano + ii) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", waras.User, ref dbCmd4);
                                                    }
                                                    if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                    {
                                                        //if seller have area gretter than 0 then update this area and muttaion number against buyer name
                                                        objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + ii) + "' , total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai + ", old_mut_no=mut_no,mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", waras.User, ref dbCmd4);
                                                    }
                                                    else
                                                    {
                                                        //if seller have 0 area then update mutation number against buyer name
                                                        objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + ii) + "', old_mut_no=mut_no,mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", waras.User, ref dbCmd4);

                                                    }
                                                }
                                                else
                                                {
                                                    //get count of names of khata number which are live and not sellers
                                                    int hd_cnt1 = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "count(*)", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");
                                                    //if count is one then proceed
                                                    if (hd_cnt1 == 1)
                                                    {
                                                        //select name other than seller
                                                        string name1 = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".form7_khata", " replace(fname||mname||lname||topan_name,' ','')", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");
                                                        //fecth maxkhata number from  holder detail and assign to maxkhatano variable
                                                        int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");

                                                        //if seller_khata_no is not matching with current khata numeber and name variable not contain seller name then proceed (this is for avoid multiple time processing on same khata and name)

                                                        if (seller_khata_no != Convert.ToString(dr["seller_khata_no"]) || (seller_khata_no != Convert.ToString(dr["seller_khata_no"]) && !name.Contains(Convert.ToString(DS_MKS.Tables[0].Rows[0][6]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][7]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][8]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][9]))))
                                                        {
                                                            if (seller_khata_no != "")
                                                            {
                                                                ii++;
                                                            }

                                                            //assign current seller khata number value to seller_khata_no variable
                                                            seller_khata_no = Convert.ToString(dr["seller_khata_no"]);


                                                            //add current seller name in name field 
                                                            name += Convert.ToString(DS_MKS.Tables[0].Rows[0][6]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][7]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][8]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][9]);
                                                            //update khata number to max khata number and khata type to 1 against fetched name
                                                            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_no='" + (maxkhatano + ii) + "',khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name1 + "',' ','')", waras.User, ref dbCmd4);
                                                        }
                                                        //if seller has area then proceed
                                                        if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                        {
                                                            //update seller area and mut_no against fectched name
                                                            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + ii) + "' , total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai, "ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name1 + "',' ','')", waras.User, ref dbCmd4);
                                                        }
                                                        else
                                                        {
                                                            //if seller has zero area then update old_mut_no with mut_no and mut_no with current mutation number
                                                            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + ii) + "'", "ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name1 + "',' ','')", waras.User, ref dbCmd4);

                                                        }
                                                    }
                                                    else
                                                    {
                                                        //if hd_cnt1 is not 1 and seller are is non zero then proceed
                                                        if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                        {
                                                            //fetch names of the khata other than seller
                                                            DataSet DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "'  and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and seller_name='YES')", "");
                                                            if (DS_buyer.Tables[0].Rows.Count > 0)
                                                            {
                                                                //update sellers area against the first name of fetched names
                                                                objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai, "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", waras.User, ref dbCmd4);
                                                            }
                                                        }
                                                    }

                                                }
                                                //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and mutation_no='" + waras.Val + "'", "");
                                                //if (cnt_mut_no == 0)
                                                //{
                                                //    objclscommonfunedit.funInserSingleValueSevarthID(waras.Database, waras.Schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + waras.Pin + "', '" + waras.Pin1 + "','" + waras.Pin2 + "' ,'" + waras.Pin3 + "' ,'" + waras.Pin4 + "' ,'" + waras.Pin5 + "' ,'" + waras.Pin6 + "' ,'" + waras.Pin7 + "','" + waras.Pin8 + "','" + waras.Val + "','" + waras.Val + "'", waras.User, ref dbCmd4);
                                                //}



                                            }
                                            continue;
                                        }
                                        //this code block used to add buyer in holder detail table
                                        if ((DS_F7K.Tables[0].Rows[i][0].ToString() != mkhata_no) || (i == 0))
                                        {
                                            //assign max usr number to usrnoMax1 variable
                                            int usrnoMax1 = Convert.ToInt32(DS_F7K.Tables[0].Rows[i]["usrno"].ToString());
                                            foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                usrnoMax1 = Convert.ToInt32(dr["usrno"]);

                                            //assign total number of buyers to m variable
                                            int m = DS_MKB.Tables[0].Rows.Count;
                                            //declare and set n variable to 0
                                            int n = 0;
                                            //check buyer name is already exist in current khata
                                            Int32 iCount = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".holder_detail", "COUNT(*)", "ccode = '" + history.Ccode + "' and khata_no='" + drow["seller_khata_no"].ToString() + "' and  replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[0]["fname"] + "#" + DS_MKB.Tables[0].Rows[0]["mname"] + "#" + DS_MKB.Tables[0].Rows[0]["lname"] + "#" + DS_MKB.Tables[0].Rows[0]["topan_name"] + "',' ','')", ""));
                                            //if not found then proceed
                                            if (iCount == 0)
                                            {
                                                //check buyers are more than 1
                                                if (m > 1)
                                                {
                                                    //loop on buyer count
                                                    while (m > 0)
                                                    {
                                                        //insert all buyer names in holder detail with sellers khata number and khata_type=2
                                                        objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + history.Val + "," + sellers_khata_type, loginid, ref dbCmd4);
                                                        usrnoMax1++;
                                                        n++;
                                                        m--;
                                                    }
                                                }
                                                else
                                                {
                                                    //this code block executes for single buyer
                                                    //insert buyer name in holder detail with sellers khata number and khata_type
                                                    objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + "," + DS_F7K.Tables[0].Rows[i][1].ToString() + "", loginid, ref dbCmd4);
                                                    usrnoMax1++;
                                                    n++;
                                                }
                                            }
                                            else
                                            {
                                                DataSet MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  replace(fname||mname||lname||topan_name,' ','') not in (select replace(fname||mname||lname||topan_name,' ','') from " + history.Schema + ".holder_detail where ccode='" + history.Ccode + "' and khata_no='" + drow["seller_khata_no"].ToString() + "' ) ", "usrno");
                                                if (MKB != null && MKB.Tables.Count > 0)
                                                    foreach (DataRow dr in MKB.Tables[0].Rows)
                                                    {
                                                        objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,khata_type", "'" + history.Ccode + "' ,'" + dr["fname"] + "','" + dr["mname"] + "','" + dr["lname"] + "','" + dr["topan_name"] + "'," + drow["seller_khata_no"].ToString() + ", '" + sellers_khata_type + "'", loginid, ref dbCmd4);
                                                        usrnoMax1++;
                                                    }
                                            }
                                        }
                                        //assign sellers khata number to mkhata_no variable
                                        mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                        //assign sellers khata number to old_khata_no variable
                                        old_khata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                    }
                                }
                            }
                        }
                    }

                    //4.11012016 update for tblrordetails 


                    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".tbl_tah_permission", "circle_sevarthid='" + loginid + "',	certify_date=now(),	certify_status=true", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and certify_status=false", waras.User, ref dbCmd4);


                 
                
                
                
                }
                //update all rows of tblerordetails having current mutation number with pending_mut_flag to 'F'
                objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".tblrordetails", "pending_mut_flag='F'", " ccode = '" + history.Ccode + "' and mutationno=" + history.Val, loginid, ref dbCmd4);
                //update all rows of mut_kharedi having current mutation number with or_code4=2
                objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val), loginid, ref dbCmd4);
                //update mutregister having current mutation number with mut_status_code=2
                objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + waras.Ccode + "'and mut_no=" + Convert.ToInt32(waras.Val), loginid, ref dbCmd4);

                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int w = 0; w <= dt.Rows.Count - 1; w++)
                    {
                        //Assignment of values to properties of history class object 
                        history.Ccode = waras.Ccode;
                        history.Pin = dt.Rows[w]["pin"].ToString();
                        history.Pin1 = dt.Rows[w]["pin1"].ToString();
                        history.Pin2 = dt.Rows[w]["pin2"].ToString();
                        history.Pin3 = dt.Rows[w]["pin3"].ToString();
                        history.Pin4 = dt.Rows[w]["pin4"].ToString();
                        history.Pin5 = dt.Rows[w]["pin5"].ToString();
                        history.Pin6 = dt.Rows[w]["pin6"].ToString();
                        history.Pin7 = dt.Rows[w]["pin7"].ToString();
                        history.Pin8 = dt.Rows[w]["pin8"].ToString();
                        history.Schema = waras.Schema;
                        history.Database = waras.Database;
                        history.Val = waras.Val;
                        history.User = waras.User;

                       // objAgristack.CreateHistory_non_reg_mutations(history.Schema, history.Ccode, history.Pin, history.Pin1, history.Pin2, history.Pin3, history.Pin4, history.Pin5, history.Pin6, history.Pin7, history.Pin8, Convert.ToInt32(history.Val), ref dbCmd4);
                        //objAgristack.MaintainFarmIDs_waras_types(history.Schema, history.talukaCode, history.Ccode, history.Pin, history.Pin1, history.Pin2, history.Pin3, history.Pin4, history.Pin5, history.Pin6, history.Pin7, history.Pin8, Convert.ToInt32(history.Val), ref dbCmd4);
                       // objAgristack.Waras_types_Parent_Child_Record_Creation(history.Schema, history.Ccode, history.Pin, history.Pin1, history.Pin2, history.Pin3, history.Pin4, history.Pin5, history.Pin6, history.Pin7, history.Pin8, Convert.ToInt32(history.Val), ref dbCmd4);
                    }
                }
        

            }
            //return true shows mutation is properly certified
            return "true";

        }


        public string certifyHakkSod(objCertify waras, DbCommand dbCmd4)
        {
            //This is a flag that will be used to return a success / failure of the certification logic in the pgEntryVerify page
            //By default we set it to true and in case if an error occurs then we return a false

            int ii = 1;
            waras.Flag = "true";
            //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
            //this objUser contains database name,district code, user name and user type
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //Here we fetch the login id (sevarth) of the current user (circle officer) as we need to save it in the audit table for application level auditing
            loginid = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".m_officermast", "username", "ccode='" + waras.Ccode + "' and user_type='2'", "");
            //Here we fetch all survey numbers of current mutation which are yet not certified
            //for this we use condition or_code4<>2 means not certified state
            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi as a join " + waras.Schema + ".mut_kharedi_seller as b on a.ccode=b.ccode and a.mut_no=b.mut_no", "distinct a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,b.seller_khata_no", "a.mut_no=" + waras.Val + " and a.ccode = '" + waras.Ccode + "' and a.pin='" + waras.Pin + "'  and a.pin1='" + waras.Pin1 + "'  and a.pin2='" + waras.Pin2 + "'  and a.pin3='" + waras.Pin3 + "'  and a.pin4='" + waras.Pin4 + "'  and a.pin5='" + waras.Pin5 + "'  and a.pin6='" + waras.Pin6 + "'  and a.pin7='" + waras.Pin7 + "'  and a.pin8='" + waras.Pin8 + "' and a.or_code4<>2", "b.seller_khata_no");
            //create dataview dt. Assign value of ds_h to dataview and convert it into datatable with distinct survey list            
            DataView dv = ds_h.Tables[0].DefaultView;
            DataTable dt = dv.ToTable(true, "pin", "pin1", "pin2", "pin3", "pin4", "pin5", "pin6", "pin7", "pin8");

            //loop on survey numbers
            if (dt.Rows.Count > 0)
            {
                //initialisation and declaration of name variable which used to avoid multiple time processing of same name
                string name = "";
                string buyer_name = "";
                //initialisation and declaration of seller_khata_no variable which used to avoid multiple time processing of same khata number
                string seller_khata_no = "";
                //Here we loop through the ds and save the records in the history schema for important 7 related tables
                for (int w = 0; w <= dt.Rows.Count - 1; w++)
                {
                    //Assignment of values to properties of history class object 
                    history.Ccode = waras.Ccode;
                    history.Pin = dt.Rows[w]["pin"].ToString();
                    history.Pin1 = dt.Rows[w]["pin1"].ToString();
                    history.Pin2 = dt.Rows[w]["pin2"].ToString();
                    history.Pin3 = dt.Rows[w]["pin3"].ToString();
                    history.Pin4 = dt.Rows[w]["pin4"].ToString();
                    history.Pin5 = dt.Rows[w]["pin5"].ToString();
                    history.Pin6 = dt.Rows[w]["pin6"].ToString();
                    history.Pin7 = dt.Rows[w]["pin7"].ToString();
                    history.Pin8 = dt.Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;
                    //Here we invoke the insert function present in the clsHistory class which actually inserts
                    //data from the important 7 related tables into the history schema's 7 related tables
                    objHistory.insertdata_history(history, dbCmd4);

                    int survey_count = 0;
                    survey_count = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata ", "count(distinct ccode||'#'||pin||'#'||pin1||'#'||pin2||'#'||pin3||'#'||pin4||'#'||pin5||'#'||pin6||'#'||pin7||'#'||pin8)", " (ccode,khata_no) in (select distinct ccode,seller_khata_no from " + history.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and seller_name='YES') ", "");

                    if (survey_count > 1)
                    {
                        DataSet ds_khata_no = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller ", "distinct seller_khata_no", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  and seller_name='YES' ", "");

                        if (ds_khata_no != null)
                        {
                            int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");

                            foreach (DataRow dr in ds_khata_no.Tables[0].Rows)
                            {
                                maxkhatano++;

                                objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "old_mut_no=mut_no,mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = (select replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_buyer where ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' )", waras.User, ref dbCmd4);
                                                   

                                string existing_khata_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".holder_detail", "distinct khata_no", "ccode = '" + history.Ccode + "' and  old_mut_no=" + history.Val + " and (replace(fname||mname||lname,' ','')) in (select replace(fname||mname||lname,' ','') from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))  ", "");

                                string wrong_khata_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".holder_detail", "distinct khata_no", "ccode = '" + history.Ccode + "' and  old_mut_no=" + history.Val + " and (replace(fname||mname||lname,' ','')) not in (select replace(fname||mname||lname,' ','') from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))  ", "");

                                if (existing_khata_no != "" && wrong_khata_no == "")
                                {
                                    maxkhatano = Convert.ToInt32(existing_khata_no);
                                }
                                else
                                {
                                    int isExist = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no='" + maxkhatano + "'", "");
                                    if (isExist == 0)
                                    {
                                        objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".holder_detail (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, khata_no, khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no)(select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + maxkhatano + ", case when count(*) over ( partition by ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no ) >1 then 2 else 1 end , gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, " + waras.Val + " from " + waras.Schema + ".holder_detail where   ccode = '" + waras.Ccode + "'  and  khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (replace(fname||mname||lname||topan_name,' ','')) not in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "')  and (replace(fname||mname||lname||topan_name,' ','')) not in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".form7_khata where  ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked='Y'  and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);
                                    }
                                }

                                objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no, fname, mname, lname, usrno, total_area_h, assessment, mut_no, topan_name, marked, old_mut_no, potkharaba) (select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, '" + maxkhatano + "', fname, mname, lname, usrno,  case when (ROW_NUMBER() OVER(ORDER BY fname, mname, lname,topan_name) )=1 then  (select sum(total_area_h) from " + waras.Schema + ".form7_khata  where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y') else 0 end, assessment, " + waras.Val + ", topan_name, marked, mut_no,  case when (ROW_NUMBER() OVER(ORDER BY fname, mname, lname,topan_name) )=1 then  (select sum(potkharaba) from " + waras.Schema + ".form7_khata  where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y') else 0 end from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);

                                //maxkhatano++;
                                //objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no, fname, mname, lname, usrno, total_area_h, assessment, mut_no, topan_name, marked, old_mut_no, potkharaba) (select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, '" + maxkhatano + "', fname, mname, lname, usrno, total_area_h, assessment, " + waras.Val + ", topan_name, 'Y', mut_no, potkharaba from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ',''))  in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_name='YES' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);
                                //objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".holder_detail (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, khata_no, khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no)(select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + maxkhatano + ", case when count(*)>1 then '2' else '1' end, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, " + waras.Val + " from " + waras.Schema + ".holder_detail where   ccode = '" + waras.Ccode + "'  and  khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (replace(fname||mname||lname||topan_name,' ','')) in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_name='YES' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);

                                objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  marked<>'Y'   and  khata_no='" + maxkhatano + "'  and (replace(fname||mname||lname||topan_name,' ','')) in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y'  and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and mut_no=" + history.Val + ")", waras.User, ref dbCmd4);
                                objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "', marked='Y'", "ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  marked<>'Y'   and  khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' ", waras.User, ref dbCmd4);



                            }
                        }
                    }
                    else
                    {

                        //Here we select all distinct records of current survey and mutation from mut_kharedi_buyer table
                        DS_MKB = null;// objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", "usrno");
                        //Here we take join of mut_kharedi_seller and form7_khata to find out live sellers (not marked in form7_khata) and ckeck for seller_name (mut_kharedi_seller) is "Yes" to bracket the seller 
                        DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller as a join " + history.Schema + ".form7_khata as b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.seller_khata_no=b.khata_no", "distinct a.*", "a.mut_no='" + history.Val + "' and a.ccode = '" + history.Ccode + "'and a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8 + "' and b.marked<>'Y' and seller_name='YES'", "seller_khata_no");

                        objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (replace(fname||mname||lname||topan_name,' ','')) in   ( select Replace(fname,' ','') from " + history.Schema + ".mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", waras.User, ref dbCmd4);

                        //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                        foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                        {
                            int cnt = 0;
                            //find out count of current seller in the current survey with selected khata 
                            cnt = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata", "Count(*)", "ccode = '" + history.Ccode + "' and    pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') ", "");
                            //if count is more than 1 then delete the marked record from the khata
                            if (cnt > 1)
                            {
                                cnt = objclscommonfunedit.funDeleteRecordSevarthID(history.Database, history.Schema + ".form7_khata", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and marked='Y'", waras.User, ref dbCmd4);

                            }
                            //if count is 1 then check is seller is live or not 
                            //if seler found as marked then throw OperationCanceledException exception.
                            else if (cnt == 1)
                            {
                                cnt = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata", "Count(*)", "ccode = '" + history.Ccode + "' and    pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "'  ,' ','') and marked<>'Y' ", "");

                                if (cnt == 0)
                                    throw new System.OperationCanceledException("या सर्वे क्रमांकावर सदर खातेदार  (खाते क्रमांक:" + Convert.ToString(drow["seller_khata_no"]) + ", नाव : " + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + " ) उपलब्ध नसल्यामुळे सदर फेरफार प्रमाणित होऊ शकत नाही. हा फेरफार घेतल्यानंतर एडिट अथवा रि-एडिट आज्ञावली मधून अथवा इफेरफार मधून आदेशाच्या फेरफाराने या खातेसंदर्भात काही दुरुस्त्या उदा. खाते क्रमांक बदलणे अथवा नाव बदलणे इत्यादी झाल्यामुळे आता फेरफार माहिती व सद्य स्थितीतील ७/१२ वर फरक निर्माण झाला आहे. यामुळे हा फेरफार मंजूर करता येणार नाही. टीप: पुन्हा नवीन फेरफार घेऊन पुढील कार्यवाही करावी.");
                            }
                            //if count found 0 then throw OperationCanceledException exception.
                            else if (cnt == 0)
                            {
                                throw new System.OperationCanceledException("या सर्वे क्रमांकावर सदर खातेदार  (खाते क्रमांक:" + Convert.ToString(drow["seller_khata_no"]) + ", नाव : " + drow[6] + " " + drow[7] + " " + drow[8] + " " + drow[9] + " ) उपलब्ध नसल्यामुळे सदर फेरफार प्रमाणित होऊ शकत नाही. हा फेरफार घेतल्यानंतर एडिट अथवा रि-एडिट आज्ञावली मधून अथवा इफेरफार मधून आदेशाच्या फेरफाराने या खातेसंदर्भात काही दुरुस्त्या उदा. खाते क्रमांक बदलणे अथवा नाव बदलणे इत्यादी झाल्यामुळे आता फेरफार माहिती व सद्य स्थितीतील ७/१२ वर फरक निर्माण झाला आहे. यामुळे हा फेरफार मंजूर करता येणार नाही. टीप: पुन्हा नवीन फेरफार घेऊन पुढील कार्यवाही करावी.");

                            }
                            //mark current seller as 'Y' in the current survey and set current_mut_no to old and new mutation number to current mutation                      
                            objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", loginid, ref dbCmd4);

                        }
                        //declare and set old_khata_no to blank string. This variable user to khata processing 
                        string old_khata_no = "";
                        //loop on sellers records
                        foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                        {

                            if (DS_MKS.Tables[0].Rows.Count > 0)
                            {
                                //here we fetch current users details from form7_khata like khata_type,usr_no, area etc. by taking join of holder_detail and form7_khata
                                DS_F7K = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_khata a," + history.Schema + ".holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(round(avg(a.total_area_h),4),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.ccode = '" + history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') and  a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8.ToString() + "' and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.marked<>'Y'  Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                                //here we fetch max usr number of current khata of current survey from form7_khata
                                DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".holder_detail a," + history.Schema + ".form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(drow["fname"]) + Convert.ToString(drow["mname"]) + Convert.ToString(drow["lname"]) + Convert.ToString(drow["topan_name"]) + "',' ','') and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                                //if DS_F7K having rows count is gretter than 0 then proceed
                                if (DS_F7K.Tables[0].Rows.Count > 0)
                                {
                                    //assign current sellers khata number to mkhata_no  variable
                                    string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                                    //assign usrno number to usrcount variable  
                                    int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0]["usrno"].ToString());
                                    //survey number loop
                                    for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++)
                                    {
                                        //if old_khata_no not matching with current khata number then proceed. This confirms only one time khata processing for khata number
                                        if (old_khata_no != DS_F7K.Tables[0].Rows[0]["khata_no"].ToString())
                                        {
                                            //declaration of some variables used to area calculation
                                            decimal total_area_h = 0, assessment = 0, potkharaba = 0;
                                            int anne = 0, pai = 0;
                                            //fecth area of current user on khata number of selected survey
                                            DataSet f7_area = objclscommonfunedit.funReturnDataSet_waras(history.Database, history.Schema, history.Ccode, DS_F7K.Tables[0].Rows[i]["khata_no"].ToString(), DS_F7K.Tables[0].Rows[i]["pin"].ToString(), DS_F7K.Tables[0].Rows[i]["pin1"].ToString(), DS_F7K.Tables[0].Rows[i]["pin2"].ToString(), DS_F7K.Tables[0].Rows[i]["pin3"].ToString(), DS_F7K.Tables[0].Rows[i]["pin4"].ToString(), DS_F7K.Tables[0].Rows[i]["pin5"].ToString(), DS_F7K.Tables[0].Rows[i]["pin6"].ToString(), DS_F7K.Tables[0].Rows[i]["pin7"].ToString(), DS_F7K.Tables[0].Rows[i]["pin8"].ToString(), DS_MKS.Tables[0]);
                                            if (f7_area != null)
                                            {
                                                //Assign area value to the variables like total_area_h,assessemnt,anne,pai,potkharaba
                                                foreach (DataRow drx in f7_area.Tables[0].Rows)
                                                {
                                                    total_area_h += Convert.ToDecimal(drx[0]);
                                                    assessment += Convert.ToDecimal(drx[1]);
                                                    anne += Convert.ToInt32(drx[2]);
                                                    pai += Convert.ToInt32(drx[3]);
                                                    potkharaba += Convert.ToDecimal(drx[4]);
                                                }
                                            }
                                            //assign max usr number to usrnoMax variable
                                            //this variable is used for maintaining order of names 
                                            int usrnoMax = usrcount;
                                            //loop on dskhata_usrno to find out max usr number and assign it to usrnoMax variable
                                            foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                usrnoMax = Convert.ToInt32(dr["usrno"]);
                                            //if khata type is 1 and buyer are exist then update khata type to 2
                                            //it means buyer or buyers are going to add in individual khata to we update its khata type to 2 (jont)
                                            if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 1)
                                                objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".holder_detail", "khata_type =2", "ccode = '" + history.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') AND khata_type = 1 and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", loginid, ref dbCmd4);
                                            //if buyer exist then proceed (row count of DS_MKB is gretter than 0)
                                            if (DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 0)
                                            {
                                                //variable declarations
                                                int k = 0;
                                                int first_name = 0;
                                                for (int j = 0; j <= DS_MKB.Tables[0].Rows.Count - 1; j++) // loop on buyers dataset
                                                {
                                                    //check is buyer is already exist in the khata
                                                    Int32 i5 = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata", "COUNT(*)", "ccode='" + history.Ccode + "'  and  pin='" + DS_F7K.Tables[0].Rows[i]["pin"].ToString() + "' and  pin1='" + DS_F7K.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_F7K.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_F7K.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_F7K.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_F7K.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_F7K.Tables[0].Rows[i]["pin6"].ToString() + "' and pin7='" + DS_F7K.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8='" + DS_F7K.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[k][20] + DS_MKB.Tables[0].Rows[k][21] + DS_MKB.Tables[0].Rows[k][22] + DS_MKB.Tables[0].Rows[k][23] + "' ,' ','')  and marked<>'Y'", ""));
                                                    //if buyer not found in sellers khata then proceed
                                                    if (i5 == 0)
                                                    {
                                                        //if khata type of seller is 1 and buyer is also 1 then insert buyer name in form7_khata with sellers area
                                                        if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && j == 0 && DS_MKB.Tables[0].Rows.Count == 1)//***************for single New Khata
                                                            objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", loginid, ref dbCmd4);
                                                        else
                                                        {
                                                            //if first_name is 0 means first buyer name is going to insert into form7_khata 
                                                            if (first_name == 0)
                                                            {
                                                                //set first name variable to 1
                                                                first_name = 1;
                                                                // insert buyer name in form7_khata with sellers area
                                                                objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "' ,round( " + total_area_h + ",4),round(" + assessment + ",2)," + anne + "," + pai + ",round(" + potkharaba + ",4)", loginid, ref dbCmd4);
                                                            }
                                                            else
                                                                //insert buyer name in form7_khata with 0 area because we already inserted first buyer name with sellers area
                                                                objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "'", loginid, ref dbCmd4);
                                                        }
                                                        //increment the variables (to fullfill loops requirement)
                                                        k++;
                                                        usrnoMax++;
                                                    }
                                                    //if buyer found then skip the code and increment the variables (to fullfill loops requirement)
                                                    else
                                                    {
                                                        k++;
                                                        usrnoMax++;
                                                    }
                                                }
                                            }
                                            //when no buyer is found then this code executes (for maytache nav karne, APAK, Akume and hakk sod mutation where there will be no buyer)
                                            else
                                            {
                                                //loop on sellers data set
                                                foreach (DataRow dr in DS_MKS.Tables[0].Rows)
                                                {

                                                    //get count of current khata numbers total rows from holder_details
                                                    int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                                                    //if count is 2 then proceed (only two names in khata and from them one is seller)
                                                    if (hd_cnt == 2)
                                                    {
                                                        //get max khata number from holder_details
                                                        int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                        //update current khata number's khata type to 1                                                   
                                                        objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "'", waras.User, ref dbCmd4);

                                                        //if seller_khata_no is not matching with current khata numebsr and name does not contain seller name then proceed (this is for aoid multiple time processing on same khata and name)
                                                        if (seller_khata_no != Convert.ToString(dr["seller_khata_no"]) || (seller_khata_no != Convert.ToString(dr["seller_khata_no"]) && !name.Contains(Convert.ToString(DS_MKS.Tables[0].Rows[0][6]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][7]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][8]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][9]))))
                                                        {
                                                            if (seller_khata_no != "")
                                                            {
                                                                ii++;
                                                            }
                                                            //assign current seller khata number value to seller_khata_no variable
                                                            seller_khata_no = Convert.ToString(dr["seller_khata_no"]);
                                                            //add current seller name in name field 
                                                            name += Convert.ToString(DS_MKS.Tables[0].Rows[0][6]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][7]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][8]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][9]);
                                                            //update khata number with max khata number of all rows of current khata number which name is not matching with sellers name
                                                            //this step is required to divide this khata into two independent khata's
                                                            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_no='" + (maxkhatano + ii) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", waras.User, ref dbCmd4);
                                                        }
                                                        if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                        {
                                                            //if seller have area gretter than 0 then update this area and muttaion number against buyer name
                                                            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + ii) + "' , total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai + ", old_mut_no=mut_no,mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", waras.User, ref dbCmd4);
                                                        }
                                                        else
                                                        {
                                                            //if seller have 0 area then update mutation number against buyer name
                                                            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + ii) + "', old_mut_no=mut_no,mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", waras.User, ref dbCmd4);

                                                        }
                                                    }
                                                    else
                                                    {
                                                        //get count of names of khata number which are live and not sellers
                                                        int hd_cnt1 = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "count(*)", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");
                                                        //if count is one then proceed
                                                        if (hd_cnt1 == 1)
                                                        {
                                                            //select name other than seller
                                                            string name1 = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".form7_khata", " replace(fname||mname||lname||topan_name,' ','')", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");
                                                            //fecth maxkhata number from  holder detail and assign to maxkhatano variable
                                                            int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");

                                                            //if seller_khata_no is not matching with current khata numeber and name variable not contain seller name then proceed (this is for avoid multiple time processing on same khata and name)

                                                            if (seller_khata_no != Convert.ToString(dr["seller_khata_no"]) || (seller_khata_no != Convert.ToString(dr["seller_khata_no"]) && !name.Contains(Convert.ToString(DS_MKS.Tables[0].Rows[0][6]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][7]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][8]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][9]))))
                                                            {
                                                                if (seller_khata_no != "")
                                                                {
                                                                    ii++;
                                                                }

                                                                //assign current seller khata number value to seller_khata_no variable
                                                                seller_khata_no = Convert.ToString(dr["seller_khata_no"]);


                                                                //add current seller name in name field 
                                                                name += Convert.ToString(DS_MKS.Tables[0].Rows[0][6]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][7]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][8]) + Convert.ToString(DS_MKS.Tables[0].Rows[0][9]);
                                                                //update khata number to max khata number and khata type to 1 against fetched name
                                                                objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_no='" + (maxkhatano + ii) + "',khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name1 + "',' ','')", waras.User, ref dbCmd4);
                                                            }
                                                            //if seller has area then proceed
                                                            if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                            {
                                                                //update seller area and mut_no against fectched name
                                                                objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + ii) + "' , total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai, "ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name1 + "',' ','')", waras.User, ref dbCmd4);
                                                            }
                                                            else
                                                            {
                                                                //if seller has zero area then update old_mut_no with mut_no and mut_no with current mutation number
                                                                objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + ii) + "'", "ccode = '" + waras.Ccode + "'  and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name1 + "',' ','')", waras.User, ref dbCmd4);

                                                            }
                                                        }
                                                        else
                                                        {
                                                            //if hd_cnt1 is not 1 and seller are is non zero then proceed
                                                            if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                            {
                                                                //fetch names of the khata other than seller
                                                                DataSet DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "'  and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and seller_name='YES')", "");
                                                                if (DS_buyer.Tables[0].Rows.Count > 0)
                                                                {
                                                                    //update sellers area against the first name of fetched names
                                                                    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai, "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", waras.User, ref dbCmd4);
                                                                }
                                                            }
                                                        }

                                                    }
                                                    //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and mutation_no='" + waras.Val + "'", "");
                                                    //if (cnt_mut_no == 0)
                                                    //{
                                                    //    objclscommonfunedit.funInserSingleValueSevarthID(waras.Database, waras.Schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + waras.Pin + "', '" + waras.Pin1 + "','" + waras.Pin2 + "' ,'" + waras.Pin3 + "' ,'" + waras.Pin4 + "' ,'" + waras.Pin5 + "' ,'" + waras.Pin6 + "' ,'" + waras.Pin7 + "','" + waras.Pin8 + "','" + waras.Val + "','" + waras.Val + "'", waras.User, ref dbCmd4);
                                                    //}



                                                }
                                                continue;
                                            }
                                            //this code block used to add buyer in holder detail table
                                            if ((DS_F7K.Tables[0].Rows[i][0].ToString() != mkhata_no) || (i == 0))
                                            {
                                                //assign max usr number to usrnoMax1 variable
                                                int usrnoMax1 = Convert.ToInt32(DS_F7K.Tables[0].Rows[i]["usrno"].ToString());
                                                foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                    usrnoMax1 = Convert.ToInt32(dr["usrno"]);
                                                int m = 0;
                                                //assign total number of buyers to m variable
                                                if (DS_MKB != null)
                                                {
                                                    m = DS_MKB.Tables[0].Rows.Count;
                                                }
                                                //declare and set n variable to 0
                                                int n = 0;
                                                //check buyer name is already exist in current khata
                                                Int32 iCount = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".holder_detail", "COUNT(*)", "ccode = '" + history.Ccode + "' and khata_no='" + drow["seller_khata_no"].ToString() + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[0]["fname"] + DS_MKB.Tables[0].Rows[0]["mname"] + DS_MKB.Tables[0].Rows[0]["lname"] + DS_MKB.Tables[0].Rows[0]["topan_name"] + "',' ','')", ""));
                                                //if not found then proceed
                                                if (iCount == 0)
                                                {
                                                    //check buyers are more than 1
                                                    if (m > 1)
                                                    {
                                                        //loop on buyer count
                                                        while (m > 0)
                                                        {
                                                            //insert all buyer names in holder detail with sellers khata number and khata_type=2
                                                            objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + history.Val + ",'3'", loginid, ref dbCmd4);
                                                            usrnoMax1++;
                                                            n++;
                                                            m--;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //this code block executes for single buyer
                                                        //insert buyer name in holder detail with sellers khata number and khata_type
                                                        objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + "," + DS_F7K.Tables[0].Rows[i][1].ToString() + "", loginid, ref dbCmd4);
                                                        usrnoMax1++;
                                                        n++;
                                                    }
                                                }
                                            }
                                            //assign sellers khata number to mkhata_no variable
                                            mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                            //assign sellers khata number to old_khata_no variable
                                            old_khata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                        }
                                    }
                                }
                            }
                        }
                    }



                }
                //update all rows of mut_kharedi having current mutation number with or_code4=2
                objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + history.Ccode + "' and  mut_no=" + Convert.ToInt32(history.Val) + " and pin='" + waras.Pin + "' and  pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", loginid, ref dbCmd4);
               
                
                //objAgristack.CreateHistory_non_reg_mutations(history.Schema, history.Ccode, history.Pin, history.Pin1, history.Pin2, history.Pin3, history.Pin4, history.Pin5, history.Pin6, history.Pin7, history.Pin8, Convert.ToInt32(history.Val), ref dbCmd4);
               // objAgristack.MaintainFarmIDs_waras_types(history.Schema, history.talukaCode, history.Ccode, history.Pin, history.Pin1, history.Pin2, history.Pin3, history.Pin4, history.Pin5, history.Pin6, history.Pin7, history.Pin8, Convert.ToInt32(history.Val), ref dbCmd4);
               // objAgristack.Hakksod_types_Parent_Child_Record_Creation(history.Schema, history.Ccode, history.Pin, history.Pin1, history.Pin2, history.Pin3, history.Pin4, history.Pin5, history.Pin6, history.Pin7, history.Pin8, Convert.ToInt32(history.Val), ref dbCmd4);
                 
            }


        
            //return true shows mutation is properly certified
            return "true";

        }

        // this function is used to generate preview after mutation entry is saved
        // logic is as same as certification function except some point mentioned below
        // 1. history function is not called
        // 2. audit maintaning functions are not used
        // 3. in preview code we used pre tables to show desired effects which are exact replica of 7 tables
        // 4. in preview we are not updating any mutation data for certification flags like mutation certified/rejected, effects are correct / incorrect etc
        //    no main table of 7/12 are updated here - only the post certification 7/12 from preview temp tables is shown to user

        public string precertifyWaras(objCertify waras, DbCommand dbCmd4)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");

            if (ds_h.Tables[0].Rows.Count > 0)
            {
                for (int w = 0; w <= ds_h.Tables[0].Rows.Count - 1; w++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[w]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[w]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[w]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[w]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[w]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[w]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[w]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[w]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;


                    DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");


                    if (DS_MK.Tables[0].Rows.Count > 0)
                    {
                        for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                        {
                            if (waras.Mut_type == "15")
                            {
                                DS_MKB = null;
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (fname||mname||lname||topan_name) in ( select Replace(fname,' ','') from " + history.Schema + ".mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", ref dbCmd4);

                            }
                            else
                            {
                              //  DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", "usrno");
                                DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and (replace(replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ',''),'	','')) not in (select replace(replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ',''),'	','') from " + history.Schema + ".form7_khata where marked<>'Y' and (ccode,khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select ccode,seller_khata_no,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi_seller where ccode='" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and mut_no=" + history.Val + ") )", "usrno");

                            }

                            DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller as a join " + history.Schema + ".form7_khata as b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.seller_khata_no=b.khata_no", "distinct a.*", "a.mut_no='" + history.Val + "' and a.ccode = '" + history.Ccode + "'and a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8 + "' and b.marked<>'Y' and seller_name='YES'", "");

                            //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                            foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                            {

                                int mut_no = 0;
                                mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_form7_khata", "mut_no", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", "");
                                //objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_mut_no", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + history.Ccode + "' ,'" + history.Pin + "', '" + history.Pin1 + "','" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "' ,'" + history.Pin7 + "','" + history.Pin8 + "'," + mut_no + "," + mut_no, ref dbCmd4);

                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", ref dbCmd4);
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_holder_detail", "marked='Y'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", ref dbCmd4);

                            }
                            string old_khata_no = "";
                            foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                            {
                                if (DS_MKS.Tables[0].Rows.Count > 0)
                                {
                                    DS_F7K = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_khata a," + history.Schema + ".pre_holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(round(avg(a.total_area_h),4),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.ccode = '" + history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') and  a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8.ToString() + "' and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.marked<>'Y'  Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                                    DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_holder_detail a," + history.Schema + ".pre_form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(drow["fname"]) + Convert.ToString(drow["mname"]) + Convert.ToString(drow["lname"]) + Convert.ToString(drow["topan_name"]) + "',' ','') and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                                    if (DS_F7K.Tables[0].Rows.Count > 0)
                                    {

                                        string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                                        int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0][13].ToString());

                                        for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++) //survey number loop
                                        {
                                            if (old_khata_no != DS_F7K.Tables[0].Rows[0]["khata_no"].ToString())
                                            {
                                                decimal total_area_h = 0, assessment = 0, potkharaba = 0;
                                                int anne = 0, pai = 0;
                                                DataSet f7_area = objclscommonfunedit.funReturnDataSet_waras(history.Database, history.Schema, history.Ccode, DS_F7K.Tables[0].Rows[i]["khata_no"].ToString(), DS_F7K.Tables[0].Rows[i]["pin"].ToString(), DS_F7K.Tables[0].Rows[i]["pin1"].ToString(), DS_F7K.Tables[0].Rows[i]["pin2"].ToString(), DS_F7K.Tables[0].Rows[i]["pin3"].ToString(), DS_F7K.Tables[0].Rows[i]["pin4"].ToString(), DS_F7K.Tables[0].Rows[i]["pin5"].ToString(), DS_F7K.Tables[0].Rows[i]["pin6"].ToString(), DS_F7K.Tables[0].Rows[i]["pin7"].ToString(), DS_F7K.Tables[0].Rows[i]["pin8"].ToString(), DS_MKS.Tables[0]);
                                                if (f7_area != null)
                                                {
                                                    foreach (DataRow drx in f7_area.Tables[0].Rows)
                                                    {
                                                        total_area_h += Convert.ToDecimal(drx[0]);
                                                        assessment += Convert.ToDecimal(drx[1]);
                                                        anne += Convert.ToInt32(drx[2]);
                                                        pai += Convert.ToInt32(drx[3]);
                                                        potkharaba += Convert.ToDecimal(drx[4]);
                                                    }
                                                }
                                                int usrnoMax = usrcount;
                                                foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                    usrnoMax = Convert.ToInt32(dr["usrno"]);
                                                if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 1)
                                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_holder_detail", "khata_type =2", "ccode = '" + history.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') AND khata_type = 1 and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", ref dbCmd4);

                                                if (DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 0)
                                                {
                                                    int k = 0;
                                                    int first_name = 0;
                                                    for (int j = 0; j <= DS_MKB.Tables[0].Rows.Count - 1; j++) // new waras names 
                                                    {
                                                        Int32 i5 = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_form7_khata", "COUNT(*)", "ccode='" + history.Ccode + "'  and  pin='" + DS_F7K.Tables[0].Rows[i]["pin"].ToString() + "' and  pin1='" + DS_F7K.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_F7K.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_F7K.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_F7K.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_F7K.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_F7K.Tables[0].Rows[i]["pin6"].ToString() + "' and pin7='" + DS_F7K.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8='" + DS_F7K.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[k][20] +'#'+ DS_MKB.Tables[0].Rows[k][21] +'#'+ DS_MKB.Tables[0].Rows[k][22] +'#'+ DS_MKB.Tables[0].Rows[k][23] + "' ,' ','') and marked<>'Y'", ""));
                                                        if (i5 == 0)
                                                        {
                                                            if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && j == 0 && DS_MKB.Tables[0].Rows.Count == 1)//***************for single New Khata
                                                                objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", ref dbCmd4);
                                                            else
                                                            {
                                                                if (first_name == 0)
                                                                {
                                                                    first_name = 1;
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "',round( " + total_area_h + ",4),round(" + assessment + ",2)," + anne + "," + pai + ",round(" + potkharaba + ",4)", ref dbCmd4);
                                                                }
                                                                else
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "'", ref dbCmd4);
                                                            }
                                                            k++;
                                                            usrnoMax++;
                                                        }
                                                        else
                                                        {
                                                            k++;
                                                            usrnoMax++;
                                                        }
                                                        //  this.funForm7_MutEntry((string)ViewState["ccode"], Convert.ToString(history.Val), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin1"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin2"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin3"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin4"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin5"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin6"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin7"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin8"]));
                                                    }
                                                }
                                                else
                                                {
                                                    foreach (DataRow dr in DS_MKS.Tables[0].Select("seller_khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'"))
                                                    {
                                                        if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                        {
                                                            DataSet DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".pre_form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "'  and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "fname,mname,lname,topan_name");
                                                            if (DS_buyer.Tables[0].Rows.Count > 0)
                                                            {
                                                                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema, waras.Schema + ".pre_form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai, "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", ref dbCmd4);
                                                            }
                                                        }
                                                        int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                                                        if (hd_cnt == 2)
                                                        {
                                                            int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                            objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "'", ref dbCmd4);
                                                            objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                                                            objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "',mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')  and marked<>'Y'", ref dbCmd4);
                                                        }
                                                        else
                                                        {
                                                            int hd_cnt1 = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "count(*)", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");
                                                            if (hd_cnt1 == 1)
                                                            {
                                                                string name = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".form7_khata", " replace(fname||mname||lname||topan_name,' ','')", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");

                                                                int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "',khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", ref dbCmd4);
                                                                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "',mut_no=" + waras.Val + ",old_mut_no=mut_no", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", ref dbCmd4);

                                                            }

                                                        }
                                                        //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".pre_form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and mutation_no='" + waras.Val + "'", "");
                                                        //if (cnt_mut_no == 0)
                                                        //{
                                                        //    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + waras.Pin + "', '" + waras.Pin1 + "','" + waras.Pin2 + "' ,'" + waras.Pin3 + "' ,'" + waras.Pin4 + "' ,'" + waras.Pin5 + "' ,'" + waras.Pin6 + "' ,'" + waras.Pin7 + "','" + waras.Pin8 + "','" + waras.Val + "','" + waras.Val + "'", ref dbCmd4);
                                                        //}
                                                    }
                                                    continue;
                                                }


                                                if ((DS_F7K.Tables[0].Rows[i][0].ToString() != mkhata_no) || (i == 0))
                                                {
                                                    int usrnoMax1 = Convert.ToInt32(DS_F7K.Tables[0].Rows[i]["usrno"].ToString());
                                                    foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                        usrnoMax1 = Convert.ToInt32(dr["usrno"]);

                                                    int m = 0;
                                                    if (DS_MKB != null)
                                                    {
                                                        m = DS_MKB.Tables[0].Rows.Count;
                                                    }
                                                    int n = 0;
                                                    Int32 iCount = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_holder_detail", "COUNT(*)", "ccode = '" + history.Ccode + "' and khata_no='" + drow["seller_khata_no"].ToString() + "' and  replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[0]["fname"] +"#"+ DS_MKB.Tables[0].Rows[0]["mname"] +"#"+ DS_MKB.Tables[0].Rows[0]["lname"] +"#"+ DS_MKB.Tables[0].Rows[0]["topan_name"] + "',' ','')", ""));
                                                    if (iCount == 0)
                                                    {
                                                        if (m > 1)
                                                        {
                                                            while (m > 0)
                                                            {
                                                                objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + history.Val + ",'3'", ref dbCmd4);
                                                                usrnoMax1++;
                                                                n++;
                                                                m--;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + "," + DS_F7K.Tables[0].Rows[i][1].ToString() + "", ref dbCmd4);
                                                            usrnoMax1++;
                                                            n++;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        DataSet MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  replace(fname||mname||lname||topan_name,' ','') not in (select replace(fname||mname||lname||topan_name,' ','') from " + history.Schema + ".holder_detail where ccode='" + history.Ccode + "' and khata_no='" + drow["seller_khata_no"].ToString() + "' ) ", "usrno");
                                                        if (MKB != null && MKB.Tables.Count > 0)
                                                            foreach (DataRow dr in MKB.Tables[0].Rows)
                                                            {
                                                                objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,khata_type", "'" + history.Ccode + "' ,'" + dr["fname"] + "','" + dr["mname"] + "','" + dr["lname"] + "','" + dr["topan_name"] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + ",'3'", ref dbCmd4);
                                                                usrnoMax1++;
                                                            }
                                                    }
                                                }
                                                mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                                old_khata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                            }
                                        }
                                    }
                                }
                            }


                        }
                    }


                }

            }

            return "true";

        }

        public string precertifyHakkSod(objCertify waras, DbCommand dbCmd4)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");

            if (ds_h.Tables[0].Rows.Count > 0)
            {
                for (int w = 0; w <= ds_h.Tables[0].Rows.Count - 1; w++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[w]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[w]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[w]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[w]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[w]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[w]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[w]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[w]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;

                    int survey_count = 0;
                    survey_count = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata ", "count(distinct ccode||'#'||pin||'#'||pin1||'#'||pin2||'#'||pin3||'#'||pin4||'#'||pin5||'#'||pin6||'#'||pin7||'#'||pin8)", " (ccode,khata_no) in (select distinct ccode,seller_khata_no from " + history.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and seller_name='YES') ", "");

                    if (survey_count > 1)
                    {
                        DataSet ds_khata_no = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller ", "distinct seller_khata_no", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  and seller_name='YES' ", "");

                        if (ds_khata_no != null)
                        {
                            int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");

                            foreach (DataRow dr in ds_khata_no.Tables[0].Rows)
                            {
                                maxkhatano++;

                                string existing_khata_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".holder_detail", "distinct khata_no", "ccode = '" + history.Ccode + "' and  old_mut_no=" + history.Val + " and (replace(fname||mname||lname,' ','')) in (select replace(fname||mname||lname,' ','') from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))  ", "");

                                string wrong_khata_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".holder_detail", "distinct khata_no", "ccode = '" + history.Ccode + "' and  old_mut_no=" + history.Val + " and (replace(fname||mname||lname,' ','')) not in (select replace(fname||mname||lname,' ','') from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))  ", "");

                                if (existing_khata_no != "" && wrong_khata_no == "")
                                {
                                    maxkhatano = Convert.ToInt32(existing_khata_no);
                                }
                                else
                                {
                                    objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".pre_holder_detail (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, khata_no, khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no)(select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + maxkhatano + ", case when count(*) over ( partition by ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no ) >1 then 2 else 1 end , gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, " + waras.Val + " from " + waras.Schema + ".holder_detail where   ccode = '" + waras.Ccode + "'  and  khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (replace(fname||mname||lname||topan_name,' ','')) not in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "')  and (replace(fname||mname||lname||topan_name,' ','')) not in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".form7_khata where  ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked='Y'  and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);
                                }

                                objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".pre_form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no, fname, mname, lname, usrno, total_area_h, assessment, mut_no, topan_name, marked, old_mut_no, potkharaba) (select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, '" + maxkhatano + "', fname, mname, lname, usrno, case when (ROW_NUMBER() OVER(ORDER BY fname, mname, lname,topan_name) )=1 then  (select sum(total_area_h) from " + waras.Schema + ".pre_form7_khata  where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y') else 0 end, assessment, " + waras.Val + ", topan_name, marked, mut_no, case when (ROW_NUMBER() OVER(ORDER BY fname, mname, lname,topan_name) )=1 then   (select sum(potkharaba) from " + waras.Schema + ".pre_form7_khata  where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y') else 0 end from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);

                                //maxkhatano++;
                                //objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no, fname, mname, lname, usrno, total_area_h, assessment, mut_no, topan_name, marked, old_mut_no, potkharaba) (select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, '" + maxkhatano + "', fname, mname, lname, usrno, total_area_h, assessment, " + waras.Val + ", topan_name, 'Y', mut_no, potkharaba from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ',''))  in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_name='YES' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);
                                //objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".holder_detail (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, khata_no, khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no)(select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + maxkhatano + ", case when count(*)>1 then '2' else '1' end, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, " + waras.Val + " from " + waras.Schema + ".holder_detail where   ccode = '" + waras.Ccode + "'  and  khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (replace(fname||mname||lname||topan_name,' ','')) in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_name='YES' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);

                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  marked<>'Y'   and  khata_no='" + maxkhatano + "'  and (replace(fname||mname||lname||topan_name,' ','')) in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and  khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and mut_no=" + history.Val + ")", ref dbCmd4);
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "', marked='Y'", "ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  marked<>'Y'   and  khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' ", ref dbCmd4);

                                //int a = 2 / Convert.ToInt32("sdf");

                            }
                        }
                    }
                    else
                    {
                        DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");


                        if (DS_MK.Tables[0].Rows.Count > 0)
                        {
                            for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                            {
                                if (waras.Mut_type == "15")
                                {
                                    DS_MKB = null;
                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (fname||mname||lname||topan_name) in ( select Replace(fname,' ','') from " + history.Schema + ".mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", ref dbCmd4);

                                }
                                else
                                {
                                    DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", "usrno");

                                }

                                DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller as a join " + history.Schema + ".form7_khata as b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.seller_khata_no=b.khata_no", "distinct a.*", "a.mut_no='" + history.Val + "' and a.ccode = '" + history.Ccode + "'and a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8 + "' and b.marked<>'Y' and seller_name='YES' and  (a.fname,a.mname,a.lname) not in (SELECT fname,mname,lname FROM " + history.Schema + ".mut_kharedi_buyer where ccode='" + history.Ccode + "' and mut_no=" + history.Val + ")", "");

                                //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                                foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                                {

                                    int mut_no = 0;
                                    mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_form7_khata", "mut_no", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", "");
                                    //objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_mut_no", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + history.Ccode + "' ,'" + history.Pin + "', '" + history.Pin1 + "','" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "' ,'" + history.Pin7 + "','" + history.Pin8 + "'," + mut_no + "," + mut_no, ref dbCmd4);

                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", ref dbCmd4);
                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_holder_detail", "marked='Y'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", ref dbCmd4);

                                }
                                string old_khata_no = "";
                                string khata_no = "";
                                foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                                {
                                    if (DS_MKS.Tables[0].Rows.Count > 0)
                                    {
                                        DS_F7K = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_khata a," + history.Schema + ".pre_holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(round(avg(a.total_area_h),4),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.ccode = '" + history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') and  a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8.ToString() + "' and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.marked<>'Y'  Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                                        DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_holder_detail a," + history.Schema + ".pre_form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(drow["fname"]) + Convert.ToString(drow["mname"]) + Convert.ToString(drow["lname"]) + Convert.ToString(drow["topan_name"]) + "',' ','') and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                                        if (DS_F7K.Tables[0].Rows.Count > 0)
                                        {

                                            string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                                            int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0][13].ToString());

                                            for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++) //survey number loop
                                            {
                                                if (old_khata_no != DS_F7K.Tables[0].Rows[0]["khata_no"].ToString())
                                                {
                                                    decimal total_area_h = 0, assessment = 0, potkharaba = 0;
                                                    int anne = 0, pai = 0;
                                                    DataSet f7_area = objclscommonfunedit.funReturnDataSet_waras(history.Database, history.Schema, history.Ccode, DS_F7K.Tables[0].Rows[i]["khata_no"].ToString(), DS_F7K.Tables[0].Rows[i]["pin"].ToString(), DS_F7K.Tables[0].Rows[i]["pin1"].ToString(), DS_F7K.Tables[0].Rows[i]["pin2"].ToString(), DS_F7K.Tables[0].Rows[i]["pin3"].ToString(), DS_F7K.Tables[0].Rows[i]["pin4"].ToString(), DS_F7K.Tables[0].Rows[i]["pin5"].ToString(), DS_F7K.Tables[0].Rows[i]["pin6"].ToString(), DS_F7K.Tables[0].Rows[i]["pin7"].ToString(), DS_F7K.Tables[0].Rows[i]["pin8"].ToString(), DS_MKS.Tables[0]);
                                                    if (f7_area != null)
                                                    {
                                                        foreach (DataRow drx in f7_area.Tables[0].Rows)
                                                        {
                                                            total_area_h += Convert.ToDecimal(drx[0]);
                                                            assessment += Convert.ToDecimal(drx[1]);
                                                            anne += Convert.ToInt32(drx[2]);
                                                            pai += Convert.ToInt32(drx[3]);
                                                            potkharaba += Convert.ToDecimal(drx[4]);
                                                        }
                                                    }
                                                    int usrnoMax = usrcount;
                                                    foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                        usrnoMax = Convert.ToInt32(dr["usrno"]);
                                                    if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 1)
                                                        objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_holder_detail", "khata_type =2", "ccode = '" + history.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') AND khata_type = 1 and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", ref dbCmd4);

                                                    if (DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 0)
                                                    {
                                                        int k = 0;
                                                        int first_name = 0;
                                                        for (int j = 0; j <= DS_MKB.Tables[0].Rows.Count - 1; j++) // new waras names 
                                                        {
                                                            Int32 i5 = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_form7_khata", "COUNT(*)", "ccode='" + history.Ccode + "'  and  pin='" + DS_F7K.Tables[0].Rows[i]["pin"].ToString() + "' and  pin1='" + DS_F7K.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_F7K.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_F7K.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_F7K.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_F7K.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_F7K.Tables[0].Rows[i]["pin6"].ToString() + "' and pin7='" + DS_F7K.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8='" + DS_F7K.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[k][20] + DS_MKB.Tables[0].Rows[k][21] + DS_MKB.Tables[0].Rows[k][22] + DS_MKB.Tables[0].Rows[k][23] + "' ,' ','') and marked<>'Y'", ""));
                                                            if (i5 == 0)
                                                            {
                                                                if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && j == 0 && DS_MKB.Tables[0].Rows.Count == 1)//***************for single New Khata
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", ref dbCmd4);
                                                                else
                                                                {
                                                                    if (first_name == 0)
                                                                    {
                                                                        first_name = 1;
                                                                        objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "',round( " + total_area_h + ",4),round(" + assessment + ",2)," + anne + "," + pai + ",round(" + potkharaba + ",4)", ref dbCmd4);
                                                                    }
                                                                    else
                                                                        objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "'", ref dbCmd4);
                                                                }
                                                                k++;
                                                                usrnoMax++;
                                                            }
                                                            else
                                                            {
                                                                k++;
                                                                usrnoMax++;
                                                            }
                                                            //  this.funForm7_MutEntry((string)ViewState["ccode"], Convert.ToString(history.Val), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin1"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin2"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin3"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin4"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin5"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin6"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin7"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin8"]));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        
                                                        foreach (DataRow dr in DS_MKS.Tables[0].Rows)
                                                        {
                                                            if (khata_no != Convert.ToString(dr["seller_khata_no"]))
                                                            {
                                                                if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                                {
                                                                    DataSet DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".pre_form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "'  and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "fname,mname,lname,topan_name");
                                                                    if (DS_buyer.Tables[0].Rows.Count > 0)
                                                                    {
                                                                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema, waras.Schema + ".pre_form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai, "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", ref dbCmd4);
                                                                    }
                                                                }


                                                                int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                                                                if (hd_cnt == 2)
                                                                {
                                                                    int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                                    objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "'", ref dbCmd4);
                                                                    objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                                                                    objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "',mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')  and marked<>'Y'", ref dbCmd4);

                                                                }
                                                                else
                                                                {
                                                                    int hd_cnt1 = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "count(*)", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");
                                                                    if (hd_cnt1 == 1)
                                                                    {
                                                                        string name = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".form7_khata", " replace(fname||mname||lname||topan_name,' ','')", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");

                                                                        int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "',khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", ref dbCmd4);
                                                                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "',mut_no=" + waras.Val + ",old_mut_no=mut_no", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", ref dbCmd4);

                                                                    }

                                                                }
                                                                khata_no = Convert.ToString(dr["seller_khata_no"]);
                                                            }
                                                            //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".pre_form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and mutation_no='" + waras.Val + "'", "");
                                                            //if (cnt_mut_no == 0)
                                                            //{
                                                            //    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + waras.Pin + "', '" + waras.Pin1 + "','" + waras.Pin2 + "' ,'" + waras.Pin3 + "' ,'" + waras.Pin4 + "' ,'" + waras.Pin5 + "' ,'" + waras.Pin6 + "' ,'" + waras.Pin7 + "','" + waras.Pin8 + "','" + waras.Val + "','" + waras.Val + "'", ref dbCmd4);
                                                            //}
                                                        }
                                                        continue;
                                                    }


                                                    if ((DS_F7K.Tables[0].Rows[i][0].ToString() != mkhata_no) || (i == 0))
                                                    {
                                                        int usrnoMax1 = Convert.ToInt32(DS_F7K.Tables[0].Rows[i]["usrno"].ToString());
                                                        foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                            usrnoMax1 = Convert.ToInt32(dr["usrno"]);

                                                        int m = 0;
                                                        if (DS_MKB != null)
                                                        {
                                                            m = DS_MKB.Tables[0].Rows.Count;
                                                        }
                                                        int n = 0;
                                                        Int32 iCount = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_holder_detail", "COUNT(*)", "ccode = '" + history.Ccode + "' and khata_no='" + drow["seller_khata_no"].ToString() + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[0]["fname"] + DS_MKB.Tables[0].Rows[0]["mname"] + DS_MKB.Tables[0].Rows[0]["lname"] + DS_MKB.Tables[0].Rows[0]["topan_name"] + "',' ','')", ""));
                                                        if (iCount == 0)
                                                        {
                                                            if (m > 1)
                                                            {
                                                                while (m > 0)
                                                                {
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + history.Val + ",'3'", ref dbCmd4);
                                                                    usrnoMax1++;
                                                                    n++;
                                                                    m--;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + "," + DS_F7K.Tables[0].Rows[i][1].ToString() + "", ref dbCmd4);
                                                                usrnoMax1++;
                                                                n++;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            DataSet MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  replace(fname||mname||lname||topan_name,' ','') not in (select replace(fname||mname||lname||topan_name,' ','') from " + history.Schema + ".holder_detail where ccode='" + history.Ccode + "' and khata_no='" + drow["seller_khata_no"].ToString() + "' ) ", "usrno");
                                                            if (MKB != null && MKB.Tables.Count > 0)
                                                                foreach (DataRow dr in MKB.Tables[0].Rows)
                                                                {
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,khata_type", "'" + history.Ccode + "' ,'" + dr["fname"] + "','" + dr["mname"] + "','" + dr["lname"] + "','" + dr["topan_name"] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + ",'3'", ref dbCmd4);
                                                                    usrnoMax1++;
                                                                }
                                                        }
                                                    }
                                                    mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                                    old_khata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                                }
                                            }
                                        }
                                    }
                                }


                            }
                        }
                    }


                }

            }

            return "true";

        }

        //this function is used to certify registered hakk sod mutation.
        //here logic is same as per waras mutation certification function except we use mut_kharedi_seller_khata instead of mut_kharedi_seller 
        //and mut_kharedi_buyer_khata instead of mut_kharedi_buyer
        public string certifyWaras_reg(objCertify waras, DbCommand dbCmd4)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  ", "");

            if (ds_h.Tables[0].Rows.Count > 0)
            {
                for (int w = 0; w <= ds_h.Tables[0].Rows.Count - 1; w++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[w]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[w]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[w]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[w]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[w]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[w]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[w]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[w]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;
                    objHistory.insertdata_history(history, dbCmd4);

                    #region [---pre_form7_orights---]
                    //Now we check whether there are other rights for the current survey number
                    if (Convert.ToString(ds_h.Tables[0].Rows[w]["other_rights"]) != "")
                        //Other rights found so we insert them in the .pre_form7_orights table with the other_rights_code = 25
                        //and other_rights_sub_code = 0
                        objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".form7_orights", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no", "'" + history.Ccode + "','" + ds_h.Tables[0].Rows[w]["pin"].ToString() + "','" + ds_h.Tables[0].Rows[w]["pin1"].ToString() + "', '" + ds_h.Tables[0].Rows[w]["pin2"].ToString() + "','" + ds_h.Tables[0].Rows[w]["pin3"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin4"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin5"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin6"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin7"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin8"].ToString() + "'," + 25 + "," + 0 + ",'" + ds_h.Tables[0].Rows[w]["other_rights"] + "'," + history.Val + "", loginid, ref dbCmd4);
                    #endregion


                    //int survey_count = 0;
                    //survey_count = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata ", "count(distinct ccode||'#'||pin||'#'||pin1||'#'||pin2||'#'||pin3||'#'||pin4||'#'||pin5||'#'||pin6||'#'||pin7||'#'||pin8)", " (ccode,khata_no) in (select distinct ccode,khata_no from " + history.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' ) ", "");

                    //if (survey_count > 1)
                    //{
                    //    DataSet ds_khata_no = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller_khata ", "distinct khata_no", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'   ", "");

                    //    if (ds_khata_no != null)
                    //    {
                    //        int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                    //        string existing_khata_no_temp = "";
                    //        foreach (DataRow dr in ds_khata_no.Tables[0].Rows)
                    //        {
                    //            maxkhatano++;

                    //            string existing_khata_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".holder_detail", "distinct khata_no", "ccode = '" + history.Ccode + "' and  old_mut_no=" + history.Val + " and (replace(fname||mname||lname,' ','')) in (select replace(fname||mname||lname,' ','') from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "'))  ", "");

                    //            string wrong_khata_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".holder_detail", "distinct khata_no", "ccode = '" + history.Ccode + "' and  old_mut_no=" + history.Val + " and (replace(fname||mname||lname,' ','')) not in (select replace(fname||mname||lname,' ','') from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "'))  ", "");

                    //            //08/09/2023
                    //            if (existing_khata_no != existing_khata_no_temp || existing_khata_no=="")
                    //            {
                    //                if (existing_khata_no != "" && wrong_khata_no == "")
                    //                {
                    //                    maxkhatano = Convert.ToInt32(existing_khata_no);
                    //                }
                    //                else
                    //                {
                    //                    objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".holder_detail (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, khata_no, khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no)(select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + maxkhatano + ", case when count(*) over ( partition by ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no ) >1 then 2 else 1 end , gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, " + waras.Val + " from " + waras.Schema + ".holder_detail where   ccode = '" + waras.Ccode + "'  and  khata_no='" + Convert.ToString(dr["khata_no"]) + "' and (replace(fname||mname||lname||topan_name,' ','')) not in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "')  and (replace(fname||mname||lname||topan_name,' ','')) not in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".form7_khata where  ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked='Y'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "'))", ref dbCmd4);
                    //                }
                    //                objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no, fname, mname, lname, usrno, total_area_h, assessment, mut_no, topan_name, marked, old_mut_no, potkharaba) (select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, '" + maxkhatano + "', fname, mname, lname, usrno,  case when (ROW_NUMBER() OVER(ORDER BY fname, mname, lname,topan_name) )=1 then  (select sum(total_area_h) from " + waras.Schema + ".form7_khata  where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y') else 0 end, assessment, " + waras.Val + ", topan_name, marked, mut_no,  case when (ROW_NUMBER() OVER(ORDER BY fname, mname, lname,topan_name) )=1 then  (select sum(potkharaba) from " + waras.Schema + ".form7_khata  where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y') else 0 end from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "'))", ref dbCmd4);
                    //                existing_khata_no_temp = existing_khata_no;
                    //            }
                    //            else
                    //            {
                    //                string total_area_h = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".form7_khata", "sum(total_area_h)", "ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y'  ", "");
                    //                string potkharaba = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".form7_khata", "sum(potkharaba)", "ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y'  ", "");

                    //                objclscommonfunedit.funExecuteQuery(history.Database, "update " + waras.Schema + ".form7_khata set total_area_h=(total_area_h+" + total_area_h + "),potkharaba=(potkharaba+" + potkharaba + ") where ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  and khata_no='" + existing_khata_no + "' and (total_area_h<>0 or potkharaba<>0) and marked<>'Y'", ref dbCmd4);
                    //             }

                               
                    //            //maxkhatano++;
                    //            //objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no, fname, mname, lname, usrno, total_area_h, assessment, mut_no, topan_name, marked, old_mut_no, potkharaba) (select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, '" + maxkhatano + "', fname, mname, lname, usrno, total_area_h, assessment, " + waras.Val + ", topan_name, 'Y', mut_no, potkharaba from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ',''))  in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_name='YES' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);
                    //            //objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".holder_detail (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, khata_no, khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no)(select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + maxkhatano + ", case when count(*)>1 then '2' else '1' end, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, " + waras.Val + " from " + waras.Schema + ".holder_detail where   ccode = '" + waras.Ccode + "'  and  khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (replace(fname||mname||lname||topan_name,' ','')) in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_name='YES' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);

                    //            objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  marked<>'Y'   and  khata_no='" + maxkhatano + "'  and (replace(fname||mname||lname||topan_name,' ','')) in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_buyer_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and mut_no=" + history.Val + ")", waras.User, ref dbCmd4);
                    //            objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "', marked='Y'", "ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  marked<>'Y'   and  khata_no='" + Convert.ToString(dr["khata_no"]) + "' ", waras.User, ref dbCmd4);



                    //        }
                    //    }
                    //}
                    //else
                    //{

                        DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");

                        if (DS_MK.Tables[0].Rows.Count > 0)
                        {
                            for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                            {
                                //if (DS_MK.Tables[0].Rows[0].ItemArray[0].ToString() == "64")
                                //{
                                // Waras_certify(dbCmd4);

                                // DataSet DS_MKS = new DataSet();
                                //  DataSet DS_F7K = new DataSet();
                                //  DataSet DS_MKB = new DataSet();
                                DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and buyer_doc_type1=64", "");
                                DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller_khata as a join " + history.Schema + ".form7_khata as b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.khata_no=b.khata_no", "distinct a.*", "a.mut_no='" + history.Val + "' and a.ccode = '" + history.Ccode + "'and a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8 + "' and b.marked<>'Y'  and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.fname,a.mname,a.lname,a.topan_name) not in (select a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.fname,a.mname,a.lname,a.topan_name from " + history.Schema + ".mut_kharedi_buyer_khata as a where a.mut_no='" + history.Val + "' and a.ccode = '" + history.Ccode + "'and a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8 + "' )", "");

                                objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (fname||mname||lname||topan_name)  in ( select fname||mname||lname||topan_name from " + history.Schema + ".mut_kharedi_buyer_khata where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", waras.User, ref dbCmd4);


                                //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                                foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                                {

                                    int mut_no = 0;
                                    mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata", "mut_no", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow["fname"] + drow["mname"] + drow["lname"] + drow["topan_name"] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", "");
                                    // objclscommonfunedit.funInserSingleValueSevarthID(history.Database, history.Schema + ".form7_mut_no", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + history.Ccode + "' ,'" + history.Pin + "', '" + history.Pin1 + "','" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "' ,'" + history.Pin7 + "','" + history.Pin8 + "'," + mut_no + "," + mut_no, waras.User, ref dbCmd4);

                                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow["fname"] + drow["mname"] + drow["lname"] + drow["topan_name"] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", waras.User, ref dbCmd4);

                                }
                                string old_khata_no = "";
                                int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");

                                foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                                {
                                    if (DS_MKS.Tables[0].Rows.Count > 0)
                                    {
                                        DS_F7K = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".form7_khata a," + history.Schema + ".holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(round(avg(a.total_area_h),4),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.ccode = '" + history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + drow["fname"] + drow["mname"] + drow["lname"] + drow["topan_name"] + "',' ','') and  a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8.ToString() + "' and a.khata_no='" + Convert.ToString(drow["khata_no"]) + "' and a.marked<>'Y'  Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                                        DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".holder_detail a," + history.Schema + ".form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(drow["fname"]) + Convert.ToString(drow["mname"]) + Convert.ToString(drow["lname"]) + Convert.ToString(drow["topan_name"]) + "',' ','') and a.khata_no='" + Convert.ToString(drow["khata_no"]) + "' and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                                        if (DS_F7K.Tables[0].Rows.Count > 0)
                                        {

                                            string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                                            int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0][13].ToString());

                                            for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++) //survey number loop
                                            {
                                                if (old_khata_no != DS_F7K.Tables[0].Rows[0]["khata_no"].ToString())
                                                {
                                                    decimal total_area_h = 0, assessment = 0, potkharaba = 0;
                                                    int anne = 0, pai = 0;
                                                    DataSet f7_area = objclscommonfunedit.funReturnDataSet_waras_reg(history.Database, history.Schema, history.Ccode, DS_F7K.Tables[0].Rows[i]["khata_no"].ToString(), DS_F7K.Tables[0].Rows[i]["pin"].ToString(), DS_F7K.Tables[0].Rows[i]["pin1"].ToString(), DS_F7K.Tables[0].Rows[i]["pin2"].ToString(), DS_F7K.Tables[0].Rows[i]["pin3"].ToString(), DS_F7K.Tables[0].Rows[i]["pin4"].ToString(), DS_F7K.Tables[0].Rows[i]["pin5"].ToString(), DS_F7K.Tables[0].Rows[i]["pin6"].ToString(), DS_F7K.Tables[0].Rows[i]["pin7"].ToString(), DS_F7K.Tables[0].Rows[i]["pin8"].ToString(), DS_MKS.Tables[0]);
                                                    if (f7_area != null)
                                                    {
                                                        foreach (DataRow drx in f7_area.Tables[0].Rows)
                                                        {
                                                            total_area_h += Convert.ToDecimal(drx[0]);
                                                            assessment += Convert.ToDecimal(drx[1]);
                                                            anne += Convert.ToInt32(drx[2]);
                                                            pai += Convert.ToInt32(drx[3]);
                                                            potkharaba += Convert.ToDecimal(drx[4]);
                                                        }
                                                    }
                                                    int usrnoMax = usrcount;
                                                    foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                        usrnoMax = Convert.ToInt32(dr["usrno"]);
                                                    if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 1)
                                                        objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".holder_detail", "khata_type =2", "ccode = '" + history.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow["fname"] + drow["mname"] + drow["lname"] + drow["topan_name"] + "',' ','') AND khata_type = 1 and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", waras.User, ref dbCmd4);


                                                    foreach (DataRow dr in DS_MKS.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[0]["khata_no"].ToString() + "'"))
                                                    {

                                                        if (old_khata_no != DS_F7K.Tables[0].Rows[i]["khata_no"].ToString())
                                                        {
                                                            maxkhatano++;
                                                        }
                                                        if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                        {
                                                            DataSet DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["khata_no"] + "' and (fname,mname,lname,topan_name) not in (select distinct fname,mname,lname,topan_name  from " + history.Schema + ".mut_kharedi_seller_khata where ccode='" + waras.Ccode + "' and mut_no=" + waras.Val + " and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "')", "");
                                                            if (DS_buyer.Tables[0].Rows.Count > 0)
                                                            {
                                                                objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai, "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", waras.Val, ref dbCmd4);
                                                            }
                                                        }
                                                        int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["khata_no"] + "'", "");
                                                        if (hd_cnt == 2)
                                                        {

                                                            objclscommonfunedit.funExecuteQuery(waras.Database, "Insert into " + waras.Schema + ".holder_detail select distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + (maxkhatano) + ", 1, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no from " + waras.Schema + ".holder_detail where ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0]["fname"] + DS_MKS.Tables[0].Rows[0]["mname"] + DS_MKS.Tables[0].Rows[0]["lname"] + DS_MKS.Tables[0].Rows[0]["topan_name"] + "',' ','')", ref dbCmd4);

                                                            objclscommonfunedit.funExecuteQuery(waras.Database, "Insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h,assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba) (select distinct ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, " + (maxkhatano) + ", fname, mname, lname, usrno, total_area_h,assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba from " + waras.Schema + ".form7_khata where ccode = '" + waras.Ccode + "' and  marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "' and khata_no ='" + dr["khata_no"] + "' and replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0]["fname"] + DS_MKS.Tables[0].Rows[0]["mname"] + DS_MKS.Tables[0].Rows[0]["lname"] + DS_MKS.Tables[0].Rows[0]["topan_name"] + "',' ',''))", ref dbCmd4);

                                                            objclscommonfunedit.funExecuteQuery(waras.Database, "Insert into " + waras.Schema + ".holder_detail select distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + (maxkhatano + 1) + ", khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no from " + waras.Schema + ".holder_detail where ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0]["fname"] + DS_MKS.Tables[0].Rows[0]["mname"] + DS_MKS.Tables[0].Rows[0]["lname"] + DS_MKS.Tables[0].Rows[0]["topan_name"] + "',' ','')", ref dbCmd4);

                                                            objclscommonfunedit.funExecuteQuery(waras.Database, "Insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h,assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba)  (select distinct ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, " + (maxkhatano + 1) + ", fname, mname, lname, usrno, total_area_h,assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba from " + waras.Schema + ".form7_khata where ccode = '" + waras.Ccode + "' and  marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "' and  khata_no ='" + dr["khata_no"] + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0]["fname"] + DS_MKS.Tables[0].Rows[0]["mname"] + DS_MKS.Tables[0].Rows[0]["lname"] + DS_MKS.Tables[0].Rows[0]["topan_name"] + "',' ',''))", ref dbCmd4);

                                                            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "marked='Y',mut_no=" + waras.Val + ",old_mut_no=mut_no", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and marked='' and  pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  ", waras.User, ref dbCmd4);

                                                            //    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + (maxkhatano + 1) + "'", waras.User, ref dbCmd4);
                                                            //    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + 1) + "',mut_no="+waras.Val+",old_mut_no=mut_no", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and  pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  ", waras.User, ref dbCmd4);

                                                            //    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_no='" + (maxkhatano + 2) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + (maxkhatano + 1) + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0]["fname"] + DS_MKS.Tables[0].Rows[0]["mname"] + DS_MKS.Tables[0].Rows[0]["lname"] + DS_MKS.Tables[0].Rows[0]["topan_name"] + "',' ','')", waras.User, ref dbCmd4);
                                                            //    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + 2) + "',old_mut_no=mut_no,mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "' and khata_no ='" + (maxkhatano + 2) + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0]["fname"] + DS_MKS.Tables[0].Rows[0]["mname"] + DS_MKS.Tables[0].Rows[0]["lname"] + DS_MKS.Tables[0].Rows[0]["topan_name"] + "',' ','')  and marked<>'Y'", waras.User, ref dbCmd4);

                                                        }
                                                        else
                                                        {
                                                            int hd_cnt1 = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "count(*)", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller_khata where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "')", "");
                                                            if (hd_cnt1 == 1)
                                                            {
                                                                string name = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".form7_khata", " replace(fname||mname||lname||topan_name,' ','')", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller_khata where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "')", "");



                                                                objclscommonfunedit.funExecuteQuery(waras.Database, "Insert into " + waras.Schema + ".holder_detail select distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + (maxkhatano) + ", 1, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no from " + waras.Schema + ".holder_detail where ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and replace(fname||mname||lname||topan_name,' ','') <> replace('" + name + "',' ','')", ref dbCmd4);


                                                                objclscommonfunedit.funExecuteQuery(waras.Database, "Insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h,assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba)  (select distinct ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, " + (maxkhatano) + ", fname, mname, lname, usrno, total_area_h,assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba from " + waras.Schema + ".form7_khata where ccode = '" + waras.Ccode + "' and  marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "' and khata_no ='" + dr["khata_no"] + "' and replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0]["fname"] + DS_MKS.Tables[0].Rows[0]["mname"] + DS_MKS.Tables[0].Rows[0]["lname"] + DS_MKS.Tables[0].Rows[0]["topan_name"] + "',' ',''))", ref dbCmd4);

                                                                objclscommonfunedit.funExecuteQuery(waras.Database, "Insert into " + waras.Schema + ".holder_detail select distinct ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + (maxkhatano + 1) + ", khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no from " + waras.Schema + ".holder_detail where ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", ref dbCmd4);

                                                                objclscommonfunedit.funExecuteQuery(waras.Database, "Insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, fname, mname, lname, usrno, total_area_h,assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba) ( select distinct ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, " + (maxkhatano + 1) + ", fname, mname, lname, usrno, total_area_h,assessment, anne, pai, mut_no, topan_name, marked, old_mut_no,nave_area, nave_assessment, nave_anne, nave_pai, khata_type,potkharaba from " + waras.Schema + ".form7_khata where ccode = '" + waras.Ccode + "' and  marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "' and  khata_no ='" + dr["khata_no"] + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0]["fname"] + DS_MKS.Tables[0].Rows[0]["mname"] + DS_MKS.Tables[0].Rows[0]["lname"] + DS_MKS.Tables[0].Rows[0]["topan_name"] + "',' ',''))", ref dbCmd4);
                                                                objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "marked='Y',mut_no=" + waras.Val + ",old_mut_no=mut_no", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and marked='' and  pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  ", waras.User, ref dbCmd4);

                                                                //objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_no='" + (maxkhatano + 2) + "',khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + (maxkhatano + 1) + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", waras.User, ref dbCmd4);
                                                                //objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + 2) + "',mut_no=" + waras.Val + ",old_mut_no=mut_no", "ccode = '" + waras.Ccode + "' and khata_no ='" + (maxkhatano + 1) + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", waras.User, ref dbCmd4);
                                                            }


                                                        }
                                                        //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and mutation_no='" + waras.Val + "'", "");
                                                        //if (cnt_mut_no == 0)
                                                        //{
                                                        //    objclscommonfunedit.funInserSingleValueSevarthID(waras.Database, waras.Schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + waras.Pin + "', '" + waras.Pin1 + "','" + waras.Pin2 + "' ,'" + waras.Pin3 + "' ,'" + waras.Pin4 + "' ,'" + waras.Pin5 + "' ,'" + waras.Pin6 + "' ,'" + waras.Pin7 + "','" + waras.Pin8 + "','" + waras.Val + "','" + waras.Val + "'", waras.User, ref dbCmd4);
                                                        //}                                                       
                                                        old_khata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                                        break;
                                                    }
                                                    continue;
                                                    mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();

                                                }
                                            }
                                        }
                                    }
                                }


                            }
                        }
                   // }

                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + history.Ccode + "'and  mut_no=" + history.Val + " and  pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  ", loginid, ref dbCmd4);

                }


               // objAgristack.CreateHistory(waras.Schema, waras.Ccode, waras.Pin, waras.Pin1, waras.Pin2, waras.Pin3, waras.Pin4, waras.Pin5, waras.Pin6, waras.Pin7, waras.Pin8, Convert.ToInt32(waras.Val), ref dbCmd4);
               // objAgristack.MaintainFarmIDs_undefined_share_sale_purchase(waras.Schema, waras.talukaCode, waras.Ccode, waras.Pin, waras.Pin1, waras.Pin2, waras.Pin3, waras.Pin4, waras.Pin5, waras.Pin6, waras.Pin7, waras.Pin8, Convert.ToInt32(waras.Val), ref dbCmd4);
               // objAgristack.UnDefinedShare_SalePurchase_Parent_Child_Record_Creation(waras.Schema, waras.Ccode, waras.Pin, waras.Pin1, waras.Pin2, waras.Pin3, waras.Pin4, waras.Pin5, waras.Pin6, waras.Pin7, waras.Pin8, Convert.ToInt32(waras.Val), ref dbCmd4);
      


            }

            return "true";

        }

        //this function is used to generate preview of registered hakk sod mutation.
        //here logic is same as per waras mutation preview function except we use mut_kharedi_seller_khata instead of mut_kharedi_seller 
        //and mut_kharedi_buyer_khata instead of mut_kharedi_buyer
        public string precertifyWaras_reg(objCertify waras, DbCommand dbCmd4)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);

            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,other_rights", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");

            if (ds_h.Tables[0].Rows.Count > 0)
            {
                for (int w = 0; w <= ds_h.Tables[0].Rows.Count - 1; w++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[w]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[w]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[w]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[w]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[w]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[w]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[w]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[w]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;

                    #region [---pre_form7_orights---]
                    //Now we check whether there are other rights for the current survey number
                    if (Convert.ToString(ds_h.Tables[0].Rows[w]["other_rights"]) != "")
                        //Other rights found so we insert them in the .pre_form7_orights table with the other_rights_code = 25
                        //and other_rights_sub_code = 0
                        objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_orights", "ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,other_rights_code,other_rights_sub_code,tenant_name,mut_no", "'" + history.Ccode + "','" + ds_h.Tables[0].Rows[w]["pin"].ToString() + "','" + ds_h.Tables[0].Rows[w]["pin1"].ToString() + "', '" + ds_h.Tables[0].Rows[w]["pin2"].ToString() + "','" + ds_h.Tables[0].Rows[w]["pin3"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin4"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin5"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin6"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin7"].ToString() + "' ,'" + ds_h.Tables[0].Rows[w]["pin8"].ToString() + "'," + 25 + "," + 0 + ",'" + ds_h.Tables[0].Rows[w]["other_rights"] + "'," + history.Val + "", ref dbCmd4);
                    #endregion

                    int survey_count = 0;
                    survey_count = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".form7_khata ", "count(distinct ccode||'#'||pin||'#'||pin1||'#'||pin2||'#'||pin3||'#'||pin4||'#'||pin5||'#'||pin6||'#'||pin7||'#'||pin8)", " (ccode,khata_no) in (select distinct ccode,khata_no from " + history.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' ) ", "");

                    if (survey_count > 1)
                    {
                        DataSet ds_khata_no = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller_khata ", "distinct khata_no", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'   ", "");

                        if (ds_khata_no != null)
                        {
                            int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");

                            foreach (DataRow dr in ds_khata_no.Tables[0].Rows)
                            {
                                maxkhatano++;

                                string existing_khata_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".holder_detail", "distinct khata_no", "ccode = '" + history.Ccode + "' and  old_mut_no=" + history.Val + " and (replace(fname||mname||lname,' ','')) in (select replace(fname||mname||lname,' ','') from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "'))  ", "");

                                string wrong_khata_no = objclscommonfunedit.funReturnSingleValue(history.Database, history.Schema + ".holder_detail", "distinct khata_no", "ccode = '" + history.Ccode + "' and  old_mut_no=" + history.Val + " and (replace(fname||mname||lname,' ','')) not in (select replace(fname||mname||lname,' ','') from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "'))  ", "");

                                if (existing_khata_no != "" && wrong_khata_no == "")
                                {
                                    maxkhatano = Convert.ToInt32(existing_khata_no);
                                }
                                else
                                {
                                    objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".pre_holder_detail (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, khata_no, khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no)(select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + maxkhatano + ", case when count(*) over ( partition by ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no ) >1 then 2 else 1 end , gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, " + waras.Val + " from " + waras.Schema + ".holder_detail where   ccode = '" + waras.Ccode + "'  and  khata_no='" + Convert.ToString(dr["khata_no"]) + "' and (replace(fname||mname||lname||topan_name,' ','')) not in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "')  and (replace(fname||mname||lname||topan_name,' ','')) not in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".form7_khata where  ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked='Y'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "'))", ref dbCmd4);
                                }

                                objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".pre_form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no, fname, mname, lname, usrno, total_area_h, assessment, mut_no, topan_name, marked, old_mut_no, potkharaba) (select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, '" + maxkhatano + "', fname, mname, lname, usrno,  case when (ROW_NUMBER() OVER(ORDER BY fname, mname, lname,topan_name) )=1 then  (select sum(total_area_h) from " + waras.Schema + ".form7_khata  where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y') else 0 end, assessment, " + waras.Val + ", topan_name, marked, mut_no,  case when (ROW_NUMBER() OVER(ORDER BY fname, mname, lname,topan_name) )=1 then  (select sum(potkharaba) from " + waras.Schema + ".form7_khata  where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y') else 0 end from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and marked<>'Y' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','')) not in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'  and khata_no='" + Convert.ToString(dr["khata_no"]) + "'))", ref dbCmd4);

                                //maxkhatano++;
                                //objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".form7_khata (ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,khata_no, fname, mname, lname, usrno, total_area_h, assessment, mut_no, topan_name, marked, old_mut_no, potkharaba) (select ccode, numeric_pin, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, '" + maxkhatano + "', fname, mname, lname, usrno, total_area_h, assessment, " + waras.Val + ", topan_name, 'Y', mut_no, potkharaba from " + waras.Schema + ".form7_khata where  ccode = '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, khata_no, replace(fname||mname||lname||topan_name,' ',''))  in (select distinct ccode,pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, seller_khata_no, replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_name='YES' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);
                                //objclscommonfunedit.funExecuteQuery(history.Database, "insert into " + waras.Schema + ".holder_detail (ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, khata_no, khata_type, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, old_mut_no)(select ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, numeric_pin, usrno, name_of_holder, fname, mname, lname, category_code, caste_code, caste_sub_code, " + maxkhatano + ", case when count(*)>1 then '2' else '1' end, gender, caste, epic_code, resident_non, major_minor, literate_non, dateofbirth, closed_khata, topan_name, marked, " + waras.Val + " from " + waras.Schema + ".holder_detail where   ccode = '" + waras.Ccode + "'  and  khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "' and (replace(fname||mname||lname||topan_name,' ','')) in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_seller where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and marked<>'Y' and seller_name='YES' and seller_khata_no='" + Convert.ToString(dr["seller_khata_no"]) + "'))", ref dbCmd4);

                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  marked<>'Y'   and  khata_no='" + maxkhatano + "'  and (replace(fname||mname||lname||topan_name,' ','')) in (select distinct replace(fname||mname||lname||topan_name,' ','') from " + waras.Schema + ".mut_kharedi_buyer_khata where mut_no='" + history.Val + "' and ccode =  '" + waras.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and khata_no='" + Convert.ToString(dr["khata_no"]) + "' and mut_no=" + history.Val + ")", ref dbCmd4);
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "', marked='Y'", "ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and  marked<>'Y'   and  khata_no='" + Convert.ToString(dr["khata_no"]) + "' ", ref dbCmd4);



                            }
                        }
                    }
                    else
                    {

                        DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");

                        if (DS_MK.Tables[0].Rows.Count > 0)
                        {
                            for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                            {
                                //if (DS_MK.Tables[0].Rows[0].ItemArray[0].ToString() == "64")
                                //{
                                // Waras_certify(dbCmd4);

                                // DataSet DS_MKS = new DataSet();
                                //  DataSet DS_F7K = new DataSet();
                                //  DataSet DS_MKB = new DataSet();
                                DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and buyer_doc_type1=64", "");
                                DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".mut_kharedi_seller_khata as a join " + history.Schema + ".form7_khata as b on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 and a.khata_no=b.khata_no", "distinct a.*", "a.mut_no='" + history.Val + "' and a.ccode = '" + history.Ccode + "'and a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8 + "' and b.marked<>'Y' and (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.fname,a.mname,a.lname,a.topan_name) not in (select a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.fname,a.mname,a.lname,a.topan_name from " + history.Schema + ".mut_kharedi_buyer_khata as a where a.mut_no='" + history.Val + "' and a.ccode = '" + history.Ccode + "'and a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8 + "' )", "");

                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (fname||mname||lname||topan_name) in ( select fname||mname||lname||topan_name from " + history.Schema + ".mut_kharedi_buyer_khata where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", ref dbCmd4);

                                //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                                foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                                {

                                    int mut_no = 0;
                                    mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_form7_khata", "mut_no", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow["fname"] + drow["mname"] + drow["lname"] + drow["topan_name"] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", "");
                                    // objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_mut_no", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + history.Ccode + "' ,'" + history.Pin + "', '" + history.Pin1 + "','" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "' ,'" + history.Pin7 + "','" + history.Pin8 + "'," + mut_no + "," + mut_no, ref dbCmd4);

                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow["fname"] + drow["mname"] + drow["lname"] + drow["topan_name"] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", ref dbCmd4);
                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_holder_detail", "marked='Y'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow["fname"] + drow["mname"] + drow["lname"] + drow["topan_name"] + "',' ','') and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", ref dbCmd4);

                                }
                                string old_khata_no = "";
                                foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                                {
                                    if (DS_MKS.Tables[0].Rows.Count > 0)
                                    {
                                        DS_F7K = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_khata a," + history.Schema + ".pre_holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(round(avg(a.total_area_h),4),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.ccode = '" + history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + drow["fname"] + drow["mname"] + drow["lname"] + drow["topan_name"] + "',' ','') and  a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8.ToString() + "' and a.khata_no='" + Convert.ToString(drow["khata_no"]) + "' and a.marked<>'Y'  Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                                        DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_holder_detail a," + history.Schema + ".pre_form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(drow["fname"]) + Convert.ToString(drow["mname"]) + Convert.ToString(drow["lname"]) + Convert.ToString(drow["topan_name"]) + "',' ','') and a.khata_no='" + Convert.ToString(drow["khata_no"]) + "' and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                                        if (DS_F7K.Tables[0].Rows.Count > 0)
                                        {

                                            string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                                            int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0][13].ToString());

                                            for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++) //survey number loop
                                            {
                                                if (old_khata_no != DS_F7K.Tables[0].Rows[0]["khata_no"].ToString())
                                                {
                                                    decimal total_area_h = 0, assessment = 0, potkharaba = 0;
                                                    int anne = 0, pai = 0;
                                                    DataSet f7_area = objclscommonfunedit.funReturnDataSet_waras_reg(history.Database, history.Schema, history.Ccode, DS_F7K.Tables[0].Rows[i]["khata_no"].ToString(), DS_F7K.Tables[0].Rows[i]["pin"].ToString(), DS_F7K.Tables[0].Rows[i]["pin1"].ToString(), DS_F7K.Tables[0].Rows[i]["pin2"].ToString(), DS_F7K.Tables[0].Rows[i]["pin3"].ToString(), DS_F7K.Tables[0].Rows[i]["pin4"].ToString(), DS_F7K.Tables[0].Rows[i]["pin5"].ToString(), DS_F7K.Tables[0].Rows[i]["pin6"].ToString(), DS_F7K.Tables[0].Rows[i]["pin7"].ToString(), DS_F7K.Tables[0].Rows[i]["pin8"].ToString(), DS_MKS.Tables[0]);
                                                    if (f7_area != null)
                                                    {
                                                        foreach (DataRow drx in f7_area.Tables[0].Rows)
                                                        {
                                                            total_area_h += Convert.ToDecimal(drx[0]);
                                                            assessment += Convert.ToDecimal(drx[1]);
                                                            anne += Convert.ToInt32(drx[2]);
                                                            pai += Convert.ToInt32(drx[3]);
                                                            potkharaba += Convert.ToDecimal(drx[4]);
                                                        }
                                                    }
                                                    int usrnoMax = usrcount;
                                                    foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                        usrnoMax = Convert.ToInt32(dr["usrno"]);
                                                    if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 1)
                                                        objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_holder_detail", "khata_type =2", "ccode = '" + history.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow["fname"] + drow["mname"] + drow["lname"] + drow["topan_name"] + "',' ','') AND khata_type = 1 and khata_no='" + Convert.ToString(drow["khata_no"]) + "'", ref dbCmd4);

                                                    if (DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 0)
                                                    {
                                                        int k = 0;
                                                        int first_name = 0;
                                                        for (int j = 0; j <= DS_MKB.Tables[0].Rows.Count - 1; j++) // new waras names 
                                                        {
                                                            Int32 i5 = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_form7_khata", "COUNT(*)", "ccode='" + history.Ccode + "'  and  pin='" + DS_F7K.Tables[0].Rows[i]["pin"].ToString() + "' and  pin1='" + DS_F7K.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_F7K.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_F7K.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_F7K.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_F7K.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_F7K.Tables[0].Rows[i]["pin6"].ToString() + "' and pin7='" + DS_F7K.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8='" + DS_F7K.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[k][20] + DS_MKB.Tables[0].Rows[k][21] + DS_MKB.Tables[0].Rows[k][22] + DS_MKB.Tables[0].Rows[k][23] + "' ,' ','') and marked<>'Y'", ""));
                                                            if (i5 == 0)
                                                            {
                                                                if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && j == 0 && DS_MKB.Tables[0].Rows.Count == 1)//***************for single New Khata
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", ref dbCmd4);
                                                                else
                                                                {
                                                                    if (first_name == 0)
                                                                    {
                                                                        first_name = 1;
                                                                        objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "',round( " + total_area_h + ",4),round(" + assessment + ",2)," + anne + "," + pai + ",round(" + potkharaba + ",4)", ref dbCmd4);
                                                                    }
                                                                    else
                                                                        objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "'", ref dbCmd4);
                                                                }
                                                                k++;
                                                                usrnoMax++;
                                                            }
                                                            else
                                                            {
                                                                k++;
                                                                usrnoMax++;
                                                            }
                                                            //  this.funForm7_MutEntry((string)ViewState["ccode"], Convert.ToString(history.Val), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin1"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin2"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin3"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin4"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin5"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin6"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin7"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin8"]));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        foreach (DataRow dr in DS_MKS.Tables[0].Rows)
                                                        {
                                                            if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                            {
                                                                DataSet DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".pre_form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["khata_no"] + "' and (fname,mname,lname,topan_name) not in (select distinct fname,mname,lname,topan_name  from " + history.Schema + ".mut_kharedi_seller_khata where ccode='" + waras.Ccode + "' and mut_no=" + waras.Val + " and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "')", "");
                                                                if (DS_buyer.Tables[0].Rows.Count > 0)
                                                                {
                                                                    objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema, waras.Schema + ".pre_form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai, "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", ref dbCmd4);
                                                                }
                                                            }
                                                            int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["khata_no"] + "'", "");
                                                            if (hd_cnt == 2)
                                                            {
                                                                int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "'", ref dbCmd4);
                                                                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                                                                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "', mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')  and marked<>'Y'", ref dbCmd4);
                                                            }
                                                            else
                                                            {
                                                                int hd_cnt1 = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "count(*)", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller_khata where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "')", "");
                                                                if (hd_cnt1 == 1)
                                                                {
                                                                    string name = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".form7_khata", " replace(fname||mname||lname||topan_name,' ','')", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".mut_kharedi_seller_khata where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "')", "");

                                                                    int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                                    objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "',khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", ref dbCmd4);
                                                                    objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "',mut_no=" + waras.Val + ",old_mut_no=mut_no", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", ref dbCmd4);

                                                                }

                                                            }
                                                            //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".pre_form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and mutation_no='" + waras.Val + "'", "");
                                                            //if (cnt_mut_no == 0)
                                                            //{
                                                            //    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + waras.Pin + "', '" + waras.Pin1 + "','" + waras.Pin2 + "' ,'" + waras.Pin3 + "' ,'" + waras.Pin4 + "' ,'" + waras.Pin5 + "' ,'" + waras.Pin6 + "' ,'" + waras.Pin7 + "','" + waras.Pin8 + "','" + waras.Val + "','" + waras.Val + "'", ref dbCmd4);
                                                            //}
                                                        }
                                                        //commented on 22-10-2024
                                                       // continue;
                                                    }


                                                    if ((DS_F7K.Tables[0].Rows[i][0].ToString() != mkhata_no) || (i == 0))
                                                    {
                                                        int usrnoMax1 = Convert.ToInt32(DS_F7K.Tables[0].Rows[i]["usrno"].ToString());
                                                        foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                            usrnoMax1 = Convert.ToInt32(dr["usrno"]);
                                                        int m = 0;
                                                        if (DS_MKB != null)
                                                            m = DS_MKB.Tables[0].Rows.Count;
                                                        int n = 0;
                                                        if (m > 0)
                                                        {
                                                            Int32 iCount = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_holder_detail", "COUNT(*)", "ccode = '" + history.Ccode + "' and khata_no='" + drow["khata_no"].ToString() + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[0]["fname"] + DS_MKB.Tables[0].Rows[0]["mname"] + DS_MKB.Tables[0].Rows[0]["lname"] + DS_MKB.Tables[0].Rows[0]["topan_name"] + "',' ','')", ""));
                                                            if (iCount == 0)
                                                            {
                                                                if (m > 1)
                                                                {
                                                                    while (m > 0)
                                                                    {
                                                                        objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + history.Val + ",'3'", ref dbCmd4);
                                                                        usrnoMax1++;
                                                                        n++;
                                                                        m--;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + "," + DS_F7K.Tables[0].Rows[i][1].ToString() + "", ref dbCmd4);
                                                                    usrnoMax1++;
                                                                    n++;
                                                                }
                                                            }
                                                        }
                                                    }
                                                    mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                                    old_khata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                                }
                                            }
                                        }
                                    }
                                }


                            }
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
        public string talathi_certifyWaras(objCertify waras, DbCommand dbCmd4)
        {


            DataBaseHandler dbHandler = new DataBaseHandler(objUser);

            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");

            if (ds_h.Tables[0].Rows.Count > 0)
            {
                for (int w = 0; w <= ds_h.Tables[0].Rows.Count - 1; w++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[w]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[w]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[w]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[w]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[w]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[w]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[w]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[w]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[w]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;


                    DS_MK = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi", "distinct or_code3", "mut_no=" + history.Val + " and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "'", "");


                    if (DS_MK.Tables[0].Rows.Count > 0)
                    {
                        for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                        {
                            if (waras.Mut_type == "15")
                            {
                                DS_MKB = null;
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema, history.Schema + ".pre_form7_khata", "old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  (fname||mname||lname||topan_name) in   ( select Replace(fname,' ','') from " + history.Schema + ".verify_mut_kharedi_buyer where mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ) and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "'", ref dbCmd4);

                            }
                            else
                            {
                                DS_MKB = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_buyer", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' ", "usrno");
                            }
                            DS_MKS = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".verify_mut_kharedi_seller", "distinct *", "mut_no='" + history.Val + "' and ccode = '" + history.Ccode + "'and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8 + "' and seller_name='YES'", "");

                            //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                            foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                            {
                                int mut_no = 0;
                                mut_no = objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_form7_khata", "mut_no", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", "");
                                //objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_mut_no", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + history.Ccode + "' ,'" + history.Pin + "', '" + history.Pin1 + "','" + history.Pin2 + "' ,'" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "' ,'" + history.Pin7 + "','" + history.Pin8 + "'," + mut_no + "," + mut_no, ref dbCmd4);

                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + history.Val + "'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "' ,' ','') and  marked<>'Y' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and  pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "'  and pin7='" + history.Pin7 + "' and pin8 ='" + history.Pin8.ToString() + "' and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", ref dbCmd4);
                                objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_holder_detail", "marked='Y'", "ccode = '" + history.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", ref dbCmd4);

                            }
                            string old_khata_no = "";
                            foreach (DataRow drow in DS_MKS.Tables[0].Rows)
                            {
                                if (DS_MKS.Tables[0].Rows.Count > 0)
                                {
                                    DS_F7K = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_form7_khata a," + history.Schema + ".pre_holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(round(avg(a.total_area_h),4),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.ccode = '" + history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') and  a.pin='" + history.Pin + "' and a.pin1='" + history.Pin1 + "' and  a.pin2='" + history.Pin2 + "' and a.pin3='" + history.Pin3 + "' and a.pin4='" + history.Pin4 + "' and a.pin5='" + history.Pin5 + "' and a.pin6='" + history.Pin6 + "'  and a.pin7='" + history.Pin7 + "' and a.pin8 ='" + history.Pin8.ToString() + "' and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.marked<>'Y'  Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                                    DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(history.Database, history.Schema + ".pre_holder_detail a," + history.Schema + ".pre_form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)history.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(drow["fname"]) + Convert.ToString(drow["mname"]) + Convert.ToString(drow["lname"]) + Convert.ToString(drow["topan_name"]) + "',' ','') and a.khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "' and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                                    if (DS_F7K.Tables[0].Rows.Count > 0)
                                    {

                                        string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                                        int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0][13].ToString());

                                        for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++) //survey number loop
                                        {
                                            if (old_khata_no != DS_F7K.Tables[0].Rows[0]["khata_no"].ToString())
                                            {
                                                decimal total_area_h = 0, assessment = 0, potkharaba = 0;
                                                int anne = 0, pai = 0;

                                                DataSet f7_area = objclscommonfunedit.funReturnDataSet_waras(history.Database, history.Schema, history.Ccode, DS_F7K.Tables[0].Rows[i]["khata_no"].ToString(), DS_F7K.Tables[0].Rows[i]["pin"].ToString(), DS_F7K.Tables[0].Rows[i]["pin1"].ToString(), DS_F7K.Tables[0].Rows[i]["pin2"].ToString(), DS_F7K.Tables[0].Rows[i]["pin3"].ToString(), DS_F7K.Tables[0].Rows[i]["pin4"].ToString(), DS_F7K.Tables[0].Rows[i]["pin5"].ToString(), DS_F7K.Tables[0].Rows[i]["pin6"].ToString(), DS_F7K.Tables[0].Rows[i]["pin7"].ToString(), DS_F7K.Tables[0].Rows[i]["pin8"].ToString(), DS_MKS.Tables[0]);
                                                if (f7_area != null)
                                                {
                                                    foreach (DataRow drx in f7_area.Tables[0].Rows)
                                                    {
                                                        total_area_h += Convert.ToDecimal(drx[0]);
                                                        assessment += Convert.ToDecimal(drx[1]);
                                                        anne += Convert.ToInt32(drx[2]);
                                                        pai += Convert.ToInt32(drx[3]);
                                                        potkharaba += Convert.ToDecimal(drx[4]);
                                                    }
                                                }
                                                int usrnoMax = usrcount;
                                                foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                    usrnoMax = Convert.ToInt32(dr["usrno"]);
                                                if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 1)
                                                    objclscommonfunedit.funUpdateValue(history.Database, history.Schema + ".pre_holder_detail", "khata_type =2", "ccode = '" + history.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + drow[6] + drow[7] + drow[8] + drow[9] + "',' ','') AND khata_type = 1 and khata_no='" + Convert.ToString(drow["seller_khata_no"]) + "'", ref dbCmd4);

                                                if (DS_MKB != null && DS_MKB.Tables[0].Rows.Count > 0)
                                                {
                                                    int k = 0;
                                                    int first_name = 0;
                                                    for (int j = 0; j <= DS_MKB.Tables[0].Rows.Count - 1; j++) // new waras names 
                                                    {
                                                        Int32 i5 = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_form7_khata", "COUNT(*)", "ccode='" + history.Ccode + "'  and  pin='" + DS_F7K.Tables[0].Rows[i]["pin"].ToString() + "' and  pin1='" + DS_F7K.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_F7K.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_F7K.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_F7K.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_F7K.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_F7K.Tables[0].Rows[i]["pin6"].ToString() + "' and pin7='" + DS_F7K.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8='" + DS_F7K.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[k][20] +"#"+ DS_MKB.Tables[0].Rows[k][21] +"#"+ DS_MKB.Tables[0].Rows[k][22] +"#"+ DS_MKB.Tables[0].Rows[k][23] + "' ,' ','')  and marked<>'Y'", ""));
                                                        if (i5 == 0)
                                                        {
                                                            if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && j == 0 && DS_MKB.Tables[0].Rows.Count == 1)//***************for single New Khata
                                                                objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", ref dbCmd4);
                                                            else
                                                            {
                                                                if (first_name == 0)
                                                                {
                                                                    first_name = 1;
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "',round( " + total_area_h + ",4),round(" + assessment + ",2)," + anne + "," + pai + ",round(" + potkharaba + ",4)", ref dbCmd4);
                                                                }
                                                                else
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no", "'" + history.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + history.Val + "'", ref dbCmd4);
                                                            }
                                                            k++;
                                                            usrnoMax++;
                                                        }
                                                        else
                                                        {
                                                            k++;
                                                            usrnoMax++;
                                                        }
                                                        //  this.funForm7_MutEntry((string)ViewState["ccode"], Convert.ToString(history.Val), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin1"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin2"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin3"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin4"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin5"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin6"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin7"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin8"]));
                                                    }
                                                }
                                                else
                                                {
                                                    foreach (DataRow dr in DS_MKS.Tables[0].Rows)
                                                    {
                                                        if (Convert.ToDouble(total_area_h) > 0.000 || Convert.ToDouble(potkharaba) > 0.000)
                                                        {
                                                            DataSet DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".pre_form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "'  and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".verify_mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and seller_name='YES')", "");
                                                            if (DS_buyer.Tables[0].Rows.Count > 0)
                                                            {
                                                                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema, waras.Schema + ".pre_form7_khata", "total_area_h=" + total_area_h + ",potkharaba=" + potkharaba + " , assessment=" + assessment + ",anne=" + anne + ",pai=" + pai, "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", ref dbCmd4);
                                                            }
                                                        }
                                                        int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                                                        if (hd_cnt == 2)
                                                        {
                                                            int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                            objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "'", ref dbCmd4);
                                                            objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                                                            objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "',mut_no=" + waras.Val, "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                                                        }
                                                        else
                                                        {
                                                            int hd_cnt1 = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "count(*)", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".verify_mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");
                                                            if (hd_cnt1 == 1)
                                                            {
                                                                string name = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".form7_khata", " replace(fname||mname||lname||topan_name,' ','')", "ccode = '" + waras.Ccode + "' and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and khata_no ='" + dr["seller_khata_no"] + "' and marked<>'Y' and (Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','')) not in (select Replace(Replace(fname||mname||lname||topan_name,' ',''),'   ','') from " + waras.Schema + ".verify_mut_kharedi_seller where ccode = '" + waras.Ccode + "' and mut_no=" + waras.Val + " and  pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'  and seller_name='YES')", "");

                                                                int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                                                                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "',khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", ref dbCmd4);
                                                                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "',mut_no=" + waras.Val + ",old_mut_no=mut_no", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + name + "',' ','')", ref dbCmd4);

                                                            }


                                                        }
                                                        //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".pre_form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and mutation_no='" + waras.Val + "'", "");
                                                        //if (cnt_mut_no == 0)
                                                        //{
                                                        //    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + waras.Pin + "', '" + waras.Pin1 + "','" + waras.Pin2 + "' ,'" + waras.Pin3 + "' ,'" + waras.Pin4 + "' ,'" + waras.Pin5 + "' ,'" + waras.Pin6 + "' ,'" + waras.Pin7 + "','" + waras.Pin8 + "','" + waras.Val + "','" + waras.Val + "'", ref dbCmd4);
                                                        //}
                                                    }
                                                    //commented on 22-10-2024
                                                   // continue;
                                                }

                                                if ((DS_F7K.Tables[0].Rows[i][0].ToString() != mkhata_no) || (i == 0))
                                                {
                                                    int usrnoMax1 = Convert.ToInt32(DS_F7K.Tables[0].Rows[i]["usrno"].ToString());
                                                    foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                                        usrnoMax1 = Convert.ToInt32(dr["usrno"]);
                                                    int m = DS_MKB.Tables[0].Rows.Count;
                                                    int n = 0;
                                                    if (m > 0)
                                                    {
                                                        Int32 iCount = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(history.Database, history.Schema + ".pre_holder_detail", "COUNT(*)", "ccode = '" + history.Ccode + "' and khata_no='" + drow["seller_khata_no"].ToString() + "' and  replace(fname||'#'||mname||'#'||lname||'#'||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[0]["fname"] +"#"+ DS_MKB.Tables[0].Rows[0]["mname"] +"#"+ DS_MKB.Tables[0].Rows[0]["lname"] +"#"+ DS_MKB.Tables[0].Rows[0]["topan_name"] + "',' ','')", ""));
                                                        if (iCount == 0)
                                                        {
                                                            if (m > 1)
                                                            {
                                                                while (m > 0)
                                                                {
                                                                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + history.Val + ",'3'", ref dbCmd4);
                                                                    usrnoMax1++;
                                                                    n++;
                                                                    m--;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + history.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + "," + DS_F7K.Tables[0].Rows[i][1].ToString() + "", ref dbCmd4);
                                                                usrnoMax1++;
                                                                n++;
                                                            }
                                                        }
                                                    }
                                                }
                                                mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                                old_khata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                            }
                                        }
                                    }
                                }
                            }


                        }
                    }


                }

            }

            return "true";


        }

        //this function is used to generate preview of order waras mutation before mutation save
        //here logic is same as per waras mutation certification function except user(Talathi) have facility to select specific survey numbers
        //while mutation entry 
        public string talathi_certifyOrderWaras(objCertify waras, DbCommand dbCmd4)
        {
            waras.Flag = "true";

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);

            DS_MK = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi", "or_code3", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'", "");

            if (DS_MK.Tables[0].Rows.Count > 0)
            {
                for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                {
                    if (DS_MK.Tables[0].Rows[0].ItemArray[0].ToString() == "64")
                    {
                        // Waras_certify(dbCmd4);

                        DataSet DS_MKS = new DataSet();
                        DataSet DS_F7K = new DataSet();
                        DataSet DS_MKB = new DataSet();
                        DS_MKB = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi_buyer", "*", "mut_no='" + waras.Val + "' and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8.ToString() + "' and buyer_doc_type1=64", "");
                        DS_MKS = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi_seller", "*", "mut_no='" + waras.Val + "' and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and seller_usrno=64 and seller_name='YES'", "");
                        //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + waras.Val + "'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + "',' ','') and marked<>'Y' and    (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".verify_mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    )", ref dbCmd4);
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "marked='Y'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                        if (DS_MKS.Tables[0].Rows.Count > 0)
                        {
                            //1.21/12/2015 for processing waras mutation select currently only live names of dieseased person from from7_khata and holder_detail by putting condition marked <>'Y'
                            DS_F7K = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".form7_khata a," + waras.Schema + ".pre_holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(avg(a.total_area_h),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.marked<>'Y' and a.ccode = '" + waras.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')  and  (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".verify_mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    ) Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                            DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".holder_detail a," + waras.Schema + ".pre_form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)waras.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(DS_MKS.Tables[0].Rows[0]["fname"]) + Convert.ToString(DS_MKS.Tables[0].Rows[0]["mname"]) + Convert.ToString(DS_MKS.Tables[0].Rows[0]["lname"]) + Convert.ToString(DS_MKS.Tables[0].Rows[0]["topan_name"]) + "',' ','') and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                            if (DS_F7K.Tables[0].Rows.Count > 0)
                            {
                                string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                                int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0][13].ToString());

                                for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++) //survey number loop
                                {
                                    int usrnoMax = usrcount;
                                    foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                        usrnoMax = Convert.ToInt32(dr["usrno"]);
                                    if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB.Tables[0].Rows.Count > 1)
                                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_type =2", "ccode = '" + waras.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','') AND khata_type = 1", ref dbCmd4);

                                    if (DS_MKB.Tables[0].Rows.Count > 0)
                                    {
                                        int k = 0;
                                        for (int j = 0; j <= DS_MKB.Tables[0].Rows.Count - 1; j++) // new waras names 
                                        {
                                            Int32 i5 = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "COUNT(*)", "ccode='" + waras.Ccode + "'  and  pin='" + DS_F7K.Tables[0].Rows[i]["pin"].ToString() + "' and  pin1='" + DS_F7K.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_F7K.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_F7K.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_F7K.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_F7K.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_F7K.Tables[0].Rows[i]["pin6"].ToString() + "' and pin7='" + DS_F7K.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8='" + DS_F7K.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[k][20] + DS_MKB.Tables[0].Rows[k][21] + DS_MKB.Tables[0].Rows[k][22] + DS_MKB.Tables[0].Rows[k][23] + "',' ','')  and marked<>'Y'", ""));
                                            if (i5 == 0)
                                            {
                                                //3.21/12/2015  potkharaba not updated : retrive and insert potkharaba area
                                                if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && j == 0)//***************for single New Khata
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_khata", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + waras.Ccode + "','" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + waras.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", ref dbCmd4);
                                                else
                                                {
                                                    if (j == 0)
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + waras.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + waras.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", ref dbCmd4);
                                                    else
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no", "'" + waras.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + waras.Val + "'", ref dbCmd4);
                                                }
                                                k++;
                                                usrnoMax++;
                                            }
                                            //  this.funForm7_MutEntry((string)ViewState["ccode"], Convert.ToString(waras.Val), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin1"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin2"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin3"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin4"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin5"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin6"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin7"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin8"]));
                                        }
                                    }

                                    if ((DS_F7K.Tables[0].Rows[i][0].ToString() != mkhata_no) || (i == 0))
                                    {
                                        int usrnoMax1 = Convert.ToInt32(DS_F7K.Tables[0].Rows[i]["usrno"].ToString());
                                        foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                            usrnoMax1 = Convert.ToInt32(dr["usrno"]);
                                        int m = DS_MKB.Tables[0].Rows.Count;
                                        int n = 0;
                                        Int32 iCount = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "COUNT(*)", "ccode = '" + waras.Ccode + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[0]["fname"] + DS_MKB.Tables[0].Rows[0]["mname"] + DS_MKB.Tables[0].Rows[0]["lname"] + DS_MKB.Tables[0].Rows[0]["topan_name"] + "',' ','')", ""));
                                        if (iCount == 0)
                                        {
                                            if (m > 1)
                                            {
                                                while (m > 0)
                                                {
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + waras.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'3'", ref dbCmd4);
                                                    usrnoMax1++;
                                                    n++;
                                                    m--;
                                                }
                                            }
                                            else
                                            {
                                                objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + waras.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + "," + DS_F7K.Tables[0].Rows[i][1].ToString() + "", ref dbCmd4);
                                                usrnoMax1++;
                                                n++;
                                            }
                                        }
                                    }
                                    mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                }
                            }
                        }

                        // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=1", "ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'", ref dbCmd4);
                    }


                }

            }


            if (waras.Flag == "true")
            {
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + waras.Ccode + "'and  mut_no=" + Convert.ToInt32(waras.Val) + " and remark='Itar-M'", ref dbCmd4);
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + waras.Ccode + "'and mut_no=" + Convert.ToInt32(waras.Val) + "", ref dbCmd4);
                // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".tblrordetails", "pending_mut_flag='F'", "ccode='" + waras.Ccode + "' AND mutationno=" + waras.Val + "", ref dbCmd4);
                // Application["view"] = "1";
                // Session["CircleClick"] = "1";

                if (waras.Mut_type != "9")
                {
                    string QueryString = "";
                    QueryString += "'repo_Pg712.aspx?DatabaseName=" + waras.Database;
                    QueryString += "&pin=" + waras.Pin;
                    QueryString += "&pin1=" + waras.Pin1;
                    QueryString += "&pin2=" + waras.Pin2;
                    QueryString += "&pin3=" + waras.Pin3;
                    QueryString += "&pin4=" + waras.Pin4;
                    QueryString += "&pin5=" + waras.Pin5;
                    QueryString += "&pin6=" + waras.Pin6;
                    QueryString += "&pin7=" + waras.Pin7;
                    QueryString += "&pin8=" + waras.Pin8;
                    QueryString += "&vcode=" + waras.Ccode;
                    QueryString += "&vname=" + waras.Vname;
                    QueryString += "&mschema=" + waras.Schema + "'";

                }

            }

            return "true";


        }

        //this function is used to certify order waras mutation.
        //here logic is same as per waras mutation certification function except user(Talathi) have facility to select specific survey numbers
        //while mutation entry
        public string certifyWaras_Order(objCertify waras, DbCommand dbCmd4)
        {


            waras.Flag = "true";

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);

            loginid = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".m_officermast", "username", "ccode='" + waras.Ccode + "' and user_type='2'", "");

            ds_h = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi", "*", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "'and  or_code3 =64", "");

            if (ds_h.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i <= ds_h.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = waras.Ccode;
                    history.Pin = ds_h.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds_h.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds_h.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds_h.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds_h.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds_h.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds_h.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds_h.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds_h.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = waras.Schema;
                    history.Database = waras.Database;
                    history.Val = waras.Val;
                    history.User = waras.User;
                    objHistory.insertdata_history(history, dbCmd4);
                }
            }

            DS_MK = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi", "or_code3", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'", "");

            if (DS_MK.Tables[0].Rows.Count > 0)
            {
                for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                {
                    //if (DS_MK.Tables[0].Rows[0].ItemArray[0].ToString() == "64")
                    //{
                    // Waras_certify(dbCmd4);

                    // DataSet DS_MKS = new DataSet();
                    //  DataSet DS_F7K = new DataSet();
                    //  DataSet DS_MKB = new DataSet();
                    DS_MKB = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi_buyer", "*", "mut_no='" + waras.Val + "' and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8.ToString() + "' and buyer_doc_type1=64", "");
                    DS_MKS = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi_seller", "*", "mut_no='" + waras.Val + "' and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and seller_usrno=64 and seller_name='YES'", "");

                    //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                    objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + waras.Val + "'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','') and marked<>'Y' and    (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    )", ref dbCmd4);
                    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "marked='Y'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", loginid, ref dbCmd4);
                    if (DS_MKS.Tables[0].Rows.Count > 0)
                    {
                        //DS_F7K = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".form7_khata a," + waras.Schema + ".holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(avg(a.total_area_h),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.ccode = '" + waras.Ccode + "' and replace(a.fname||a.mname||a.lname,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + "',' ','') and a.marked<>'Y' and b.marked<>'Y' Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                        DS_F7K = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".form7_khata a," + waras.Schema + ".holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(avg(a.total_area_h),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.marked<>'Y' and a.ccode = '" + waras.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')  and  (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    ) Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                        DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".holder_detail a," + waras.Schema + ".form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)waras.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(DS_MKS.Tables[0].Rows[0]["fname"]) + Convert.ToString(DS_MKS.Tables[0].Rows[0]["mname"]) + Convert.ToString(DS_MKS.Tables[0].Rows[0]["lname"]) + Convert.ToString(DS_MKS.Tables[0].Rows[0]["topan_name"]) + "',' ','') and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                        if (DS_F7K.Tables[0].Rows.Count > 0)
                        {
                            string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                            int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0][13].ToString());

                            for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++) //survey number loop
                            {
                                int usrnoMax = usrcount;
                                foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                    usrnoMax = Convert.ToInt32(dr["usrno"]);
                                if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB.Tables[0].Rows.Count > 1)
                                    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_type =2", "ccode = '" + waras.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','') AND khata_type = 1", loginid, ref dbCmd4);

                                if (DS_MKB.Tables[0].Rows.Count > 0)
                                {
                                    int k = 0;
                                    for (int j = 0; j <= DS_MKB.Tables[0].Rows.Count - 1; j++) // new waras names 
                                    {
                                        Int32 i5 = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "COUNT(*)", "ccode='" + waras.Ccode + "'  and  pin='" + DS_F7K.Tables[0].Rows[i]["pin"].ToString() + "' and  pin1='" + DS_F7K.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_F7K.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_F7K.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_F7K.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_F7K.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_F7K.Tables[0].Rows[i]["pin6"].ToString() + "' and pin7='" + DS_F7K.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8='" + DS_F7K.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[k][20] + DS_MKB.Tables[0].Rows[k][21] + DS_MKB.Tables[0].Rows[k][22] + DS_MKB.Tables[0].Rows[k][23] + "',' ','')  and marked<>'Y'", ""));
                                        if (i5 == 0)
                                        {
                                            if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && j == 0)//***************for single New Khata
                                                objclscommonfunedit.funInserSingleValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + waras.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + waras.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", loginid, ref dbCmd4);
                                            else
                                            {
                                                if (j == 0)
                                                    objclscommonfunedit.funInserSingleValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + waras.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + waras.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", loginid, ref dbCmd4);
                                                else
                                                    objclscommonfunedit.funInserSingleValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no", "'" + waras.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + waras.Val + "'", loginid, ref dbCmd4);
                                            }
                                            k++;
                                            usrnoMax++;
                                        }
                                        //  this.funForm7_MutEntry((string)ViewState["ccode"], Convert.ToString(waras.Val), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin1"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin2"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin3"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin4"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin5"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin6"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin7"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin8"]));
                                    }
                                }

                                if ((DS_F7K.Tables[0].Rows[i][0].ToString() != mkhata_no) || (i == 0))
                                {
                                    int usrnoMax1 = Convert.ToInt32(DS_F7K.Tables[0].Rows[i]["usrno"].ToString());
                                    foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                        usrnoMax1 = Convert.ToInt32(dr["usrno"]);
                                    int m = DS_MKB.Tables[0].Rows.Count;
                                    int n = 0;
                                    Int32 iCount = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "COUNT(*)", "ccode = '" + waras.Ccode + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[0]["fname"] + DS_MKB.Tables[0].Rows[0]["mname"] + DS_MKB.Tables[0].Rows[0]["lname"] + DS_MKB.Tables[0].Rows[0]["topan_name"] + "',' ','')", ""));
                                    if (iCount == 0)
                                    {
                                        if (m > 1)
                                        {
                                            while (m > 0)
                                            {
                                                objclscommonfunedit.funInserSingleValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + waras.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + waras.Val + ",'3'", loginid, ref dbCmd4);
                                                usrnoMax1++;
                                                n++;
                                                m--;
                                            }
                                        }
                                        else
                                        {
                                            objclscommonfunedit.funInserSingleValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + waras.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + "," + DS_F7K.Tables[0].Rows[i][1].ToString() + "", loginid, ref dbCmd4);
                                            usrnoMax1++;
                                            n++;
                                        }
                                    }
                                }
                                mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                            }
                        }
                    }

                    //objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=1", "ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'", loginid, ref dbCmd4);
                    // }


                    flag = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".tblrordetails", "*", "mutationno='" + waras.Val + "' and ccode = '" + waras.Ccode + "' ", "");
                    //4.11012016 update for tblrordetails 
                    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".tblrordetails", "pending_mut_flag='F'", " ccode = '" + waras.Ccode + "' and mutationno=" + waras.Val, loginid, ref dbCmd4);
                    //int y = 0;
                    //foreach (DataRow dr in flag.Tables[0].Rows)
                    //{
                    //    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".tblrordetails", "pending_mut_flag='F'", " ccode = '" + waras.Ccode + "' and  pin='" + flag.Tables[0].Rows[y]["pin"].ToString() + "' and pin1='" + flag.Tables[0].Rows[y]["pin1"].ToString() + "' and  pin2='" + flag.Tables[0].Rows[y]["pin2"].ToString() + "' and pin3='" + flag.Tables[0].Rows[y]["pin3"].ToString() + "' and pin4='" + flag.Tables[0].Rows[y]["pin4"].ToString() + "' and pin5='" + flag.Tables[0].Rows[y]["pin5"].ToString() + "' and pin6='" + flag.Tables[0].Rows[y]["pin6"].ToString() + "'  and pin7='" + flag.Tables[0].Rows[y]["pin7"].ToString() + "' and pin8 ='" + flag.Tables[0].Rows[y]["pin8"].ToString() + "'", loginid, ref dbCmd4);
                    //    y++;
                    //}
                }
            }


            if (waras.Flag == "true")
            {
                objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + waras.Ccode + "'and  mut_no=" + Convert.ToInt32(waras.Val), loginid, ref dbCmd4);
                objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + waras.Ccode + "'and mut_no=" + Convert.ToInt32(waras.Val) + "", loginid, ref dbCmd4);
                // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".tblrordetails", "pending_mut_flag='F'", "ccode='" + waras.Ccode + "' AND mutationno=" + waras.Val + "", ref dbCmd4);
                // Application["view"] = "1";
                // Session["CircleClick"] = "1";

                if (waras.Mut_type != "9")
                {
                    string QueryString = "";
                    QueryString += "'repo_Pg712.aspx?DatabaseName=" + waras.Database;
                    QueryString += "&pin=" + waras.Pin;
                    QueryString += "&pin1=" + waras.Pin1;
                    QueryString += "&pin2=" + waras.Pin2;
                    QueryString += "&pin3=" + waras.Pin3;
                    QueryString += "&pin4=" + waras.Pin4;
                    QueryString += "&pin5=" + waras.Pin5;
                    QueryString += "&pin6=" + waras.Pin6;
                    QueryString += "&pin7=" + waras.Pin7;
                    QueryString += "&pin8=" + waras.Pin8;
                    QueryString += "&vcode=" + waras.Ccode;
                    QueryString += "&vname=" + waras.Vname;
                    QueryString += "&mschema=" + waras.Schema + "'";

                }

            }

            return "true";


        }

        //this function is used to generate preview of order waras mutation after mutation save
        //here logic is same as per waras mutation certification function except user(Talathi) have facility to select specific survey numbers
        //while mutation entry
        public string precertifyWaras_Order(objCertify waras, DbCommand dbCmd4)
        {


            waras.Flag = "true";

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);



            DS_MK = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi", "distinct or_code3", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'", "");

            if (DS_MK.Tables[0].Rows.Count > 0)
            {
                for (int x = 0; x <= DS_MK.Tables[0].Rows.Count - 1; x++)
                {
                    if (DS_MK.Tables[0].Rows[0].ItemArray[0].ToString() == "64")
                    {
                        // Waras_certify(dbCmd4);

                        DataSet DS_MKS = new DataSet();
                        DataSet DS_F7K = new DataSet();
                        DataSet DS_MKB = new DataSet();
                        DS_MKB = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi_buyer", "distinct *", "mut_no='" + waras.Val + "' and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8.ToString() + "' and buyer_doc_type1=64", "");
                        DS_MKS = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi_seller", "distinct *", "mut_no='" + waras.Val + "' and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and seller_usrno=64 and seller_name='YES'", "");
                        //2.21/12/2015 mut_no update in form7_khata of those records which are currently live of dieseased person from from7_khata  by putting condition marked <>'Y'
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + waras.Val + "'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','') and marked<>'Y' and    (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    )", ref dbCmd4);
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "marked='Y'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                        if (DS_MKS.Tables[0].Rows.Count > 0)
                        {
                            //1.21/12/2015 for processing waras mutation select currently only live names of dieseased person from from7_khata and holder_detail by putting condition marked <>'Y'
                            // DS_F7K = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".form7_khata a," + waras.Schema + ".pre_holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(avg(a.total_area_h),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),avg(potkharaba)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.marked<>'Y' and b.marked<>'Y' and a.ccode = '" + waras.Ccode + "' and replace(a.fname||a.mname||a.lname,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + "',' ','') Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                            DS_F7K = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".form7_khata a," + waras.Schema + ".pre_holder_detail b", "a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no,count(*) as usrno,round(avg(a.total_area_h),4),round(avg(a.assessment),2),avg(a.anne),avg(a.pai),round(avg(a.potkharaba),4)", "a.ccode = b.ccode and a.khata_no = b.khata_no and a.marked<>'Y' and a.ccode = '" + waras.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')  and  (a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    ) Group by a.khata_no,b.khata_type,a.numeric_pin,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8,a.mut_no", "");
                            DataSet dskhata_usrno = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".holder_detail a," + waras.Schema + ".pre_form7_khata b", "a.khata_no,(max(a.usrno))+1 as usrno ", "a.ccode=b.ccode and a.ccode = '" + (string)waras.Ccode + "' and replace(a.fname||a.mname||a.lname||a.topan_name,' ','') = replace('" + Convert.ToString(DS_MKS.Tables[0].Rows[0]["fname"]) + Convert.ToString(DS_MKS.Tables[0].Rows[0]["mname"]) + Convert.ToString(DS_MKS.Tables[0].Rows[0]["lname"]) + Convert.ToString(DS_MKS.Tables[0].Rows[0]["topan_name"]) + "',' ','') and a.fname = b.fname and a.mname = b.mname and a.lname = b.lname and a.topan_name = b.topan_name and a.khata_no=b.khata_no Group by a.khata_no", "khata_no");
                            if (DS_F7K.Tables[0].Rows.Count > 0)
                            {
                                string mkhata_no = DS_F7K.Tables[0].Rows[0]["khata_no"].ToString();
                                int usrcount = Convert.ToInt32(DS_F7K.Tables[0].Rows[0][13].ToString());

                                for (int i = 0; i <= DS_F7K.Tables[0].Rows.Count - 1; i++) //survey number loop
                                {
                                    int usrnoMax = usrcount;
                                    foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                        usrnoMax = Convert.ToInt32(dr["usrno"]);
                                    if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && DS_MKB.Tables[0].Rows.Count > 1)
                                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_type =2", "ccode = '" + waras.Ccode + "'and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','') AND khata_type = 1", ref dbCmd4);

                                    if (DS_MKB.Tables[0].Rows.Count > 0)
                                    {
                                        int k = 0;
                                        for (int j = 0; j <= DS_MKB.Tables[0].Rows.Count - 1; j++) // new waras names 
                                        {
                                            Int32 i5 = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_khata", "COUNT(*)", "ccode='" + waras.Ccode + "'  and  pin='" + DS_F7K.Tables[0].Rows[i]["pin"].ToString() + "' and  pin1='" + DS_F7K.Tables[0].Rows[i]["pin1"].ToString() + "' and  pin2='" + DS_F7K.Tables[0].Rows[i]["pin2"].ToString() + "' and pin3='" + DS_F7K.Tables[0].Rows[i]["pin3"].ToString() + "' and pin4='" + DS_F7K.Tables[0].Rows[i]["pin4"].ToString() + "' and pin5='" + DS_F7K.Tables[0].Rows[i]["pin5"].ToString() + "' and pin6='" + DS_F7K.Tables[0].Rows[i]["pin6"].ToString() + "' and pin7='" + DS_F7K.Tables[0].Rows[i]["pin7"].ToString() + "' and pin8='" + DS_F7K.Tables[0].Rows[i]["pin8"].ToString() + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[k][20] + DS_MKB.Tables[0].Rows[k][21] + DS_MKB.Tables[0].Rows[k][22] + DS_MKB.Tables[0].Rows[k][23] + "',' ','')  and marked<>'Y'", ""));
                                            if (i5 == 0)
                                            {
                                                //3.21/12/2015  potkharaba not updated : retrive and insert potkharaba area
                                                if (DS_F7K.Tables[0].Rows[i][1].ToString() == "1" && j == 0)//***************for single New Khata
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_khata", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + waras.Ccode + "','" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + waras.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + " ," + DS_F7K.Tables[0].Rows[i][18] + "", ref dbCmd4);
                                                else
                                                {
                                                    if (j == 0)
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no,total_area_h,assessment,anne,pai,potkharaba", "'" + waras.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + waras.Val + "', " + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][14]) + "," + Convert.ToDecimal(DS_F7K.Tables[0].Rows[i][15]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][16]) + "," + Convert.ToInt32(DS_F7K.Tables[0].Rows[i][17]) + "," + DS_F7K.Tables[0].Rows[i][18] + "", ref dbCmd4);
                                                    else
                                                        objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_khata", "ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,mut_no", "'" + waras.Ccode + "' ,'" + DS_F7K.Tables[0].Rows[i][3].ToString() + "', '" + DS_F7K.Tables[0].Rows[i][4].ToString() + "','" + DS_F7K.Tables[0].Rows[i][5].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][6].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][7].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][8].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][9].ToString() + "' ,'" + DS_F7K.Tables[0].Rows[i][10].ToString() + "','" + DS_F7K.Tables[0].Rows[i][11].ToString() + "','" + DS_MKB.Tables[0].Rows[k][20] + "','" + DS_MKB.Tables[0].Rows[k][21] + "','" + DS_MKB.Tables[0].Rows[k][22] + "','" + DS_MKB.Tables[0].Rows[k][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'" + waras.Val + "'", ref dbCmd4);
                                                }
                                                k++;
                                                usrnoMax++;
                                            }
                                            //  this.funForm7_MutEntry((string)ViewState["ccode"], Convert.ToString(waras.Val), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin1"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin2"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin3"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin4"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin5"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin6"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin7"]), Convert.ToString(DS_F7K.Tables[0].Rows[i]["pin8"]));
                                        }
                                    }

                                    if ((DS_F7K.Tables[0].Rows[i][0].ToString() != mkhata_no) || (i == 0))
                                    {
                                        int usrnoMax1 = Convert.ToInt32(DS_F7K.Tables[0].Rows[i]["usrno"].ToString());
                                        foreach (DataRow dr in dskhata_usrno.Tables[0].Select("khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "'"))
                                            usrnoMax1 = Convert.ToInt32(dr["usrno"]);
                                        int m = DS_MKB.Tables[0].Rows.Count;
                                        int n = 0;
                                        Int32 iCount = Convert.ToInt32(objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "COUNT(*)", "ccode = '" + waras.Ccode + "' and khata_no='" + DS_F7K.Tables[0].Rows[i]["khata_no"].ToString() + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKB.Tables[0].Rows[0]["fname"] + DS_MKB.Tables[0].Rows[0]["mname"] + DS_MKB.Tables[0].Rows[0]["lname"] + DS_MKB.Tables[0].Rows[0]["topan_name"] + "',' ','')", ""));
                                        if (iCount == 0)
                                        {
                                            if (m > 1)
                                            {
                                                while (m > 0)
                                                {
                                                    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + waras.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + ",'3'", ref dbCmd4);
                                                    usrnoMax1++;
                                                    n++;
                                                    m--;
                                                }
                                            }
                                            else
                                            {
                                                objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_holder_detail", "ccode,fname,mname,lname,topan_name,khata_no,usrno, old_mut_no,khata_type", "'" + waras.Ccode + "' ,'" + DS_MKB.Tables[0].Rows[n][20] + "','" + DS_MKB.Tables[0].Rows[n][21] + "','" + DS_MKB.Tables[0].Rows[n][22] + "','" + DS_MKB.Tables[0].Rows[n][23] + "'," + DS_F7K.Tables[0].Rows[i][0].ToString() + "," + usrnoMax1 + "," + DS_F7K.Tables[0].Rows[i][12].ToString() + "," + DS_F7K.Tables[0].Rows[i][1].ToString() + "", ref dbCmd4);
                                                usrnoMax1++;
                                                n++;
                                            }
                                        }
                                    }
                                    mkhata_no = DS_F7K.Tables[0].Rows[i]["khata_no"].ToString();
                                }
                            }
                        }

                        // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=1", "ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'", ref dbCmd4);
                    }


                }

            }


            if (waras.Flag == "true")
            {
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + waras.Ccode + "'and  mut_no=" + Convert.ToInt32(waras.Val) + " and remark='Itar-M'", ref dbCmd4);
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + waras.Ccode + "'and mut_no=" + Convert.ToInt32(waras.Val) + "", ref dbCmd4);
                // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".tblrordetails", "pending_mut_flag='F'", "ccode='" + waras.Ccode + "' AND mutationno=" + waras.Val + "", ref dbCmd4);
                // Application["view"] = "1";
                // Session["CircleClick"] = "1";

                if (waras.Mut_type != "9")
                {
                    string QueryString = "";
                    QueryString += "'repo_Pg712.aspx?DatabaseName=" + waras.Database;
                    QueryString += "&pin=" + waras.Pin;
                    QueryString += "&pin1=" + waras.Pin1;
                    QueryString += "&pin2=" + waras.Pin2;
                    QueryString += "&pin3=" + waras.Pin3;
                    QueryString += "&pin4=" + waras.Pin4;
                    QueryString += "&pin5=" + waras.Pin5;
                    QueryString += "&pin6=" + waras.Pin6;
                    QueryString += "&pin7=" + waras.Pin7;
                    QueryString += "&pin8=" + waras.Pin8;
                    QueryString += "&vcode=" + waras.Ccode;
                    QueryString += "&vname=" + waras.Vname;
                    QueryString += "&mschema=" + waras.Schema + "'";

                }

            }

            return "true";

        }



        public string talathi_certifyMayat(objCertify waras, DbCommand dbCmd4)
        {

            waras.Flag = "true";
            DataSet DS_MKS = new DataSet();
            DataSet DS_F7K = new DataSet();
            DataSet DS_MKB = new DataSet();
            DataSet DS_buyer = new DataSet();
            string nave_area = string.Empty;
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);

            //DS_MK = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi", "or_code3", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'", "");
            DS_MKS = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi_seller", "*", "mut_no='" + waras.Val + "' and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");
            if (DS_MKS.Tables[0].Rows.Count > 0)
            {
                objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + waras.Val + "'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','') and marked<>'Y' and    (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".verify_mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    )", ref dbCmd4);
                foreach (DataRow dr in DS_MKS.Tables[0].Rows)
                {
                    // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + waras.Val + "'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + "',' ','') and marked<>'Y' and    (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".verify_mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    )", ref dbCmd4);
                    nave_area = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".pre_form7_khata", "(total_area_h||'#'||potkharaba ||'#'||assessment) as  nave_area", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'", "");

                    string[] area = nave_area.Split('#');
                    if (Convert.ToDouble(area[0]) > 0.000 || Convert.ToDouble(area[1]) > 0.000)
                    {
                        DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".pre_form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                        if (DS_buyer.Tables[0].Rows.Count > 0)
                        {
                            objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema, waras.Schema + ".pre_form7_khata", "total_area_h=" + (Convert.ToDouble(DS_buyer.Tables[0].Rows[0]["total_area_h"].ToString()) + Convert.ToDouble(area[0])) + ",potkharaba=" + (Convert.ToDouble(DS_buyer.Tables[0].Rows[0]["potkharaba"].ToString()) + Convert.ToDouble(area[1])) + " , assessment=" + (Convert.ToDouble(DS_buyer.Tables[0].Rows[0]["assessment"].ToString()) + Convert.ToDouble(area[2])) + " ", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", ref dbCmd4);
                        }
                    }
                    int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                    if (hd_cnt == 2)
                    {
                        int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "'", ref dbCmd4);
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                    }
                    //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".pre_form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and mutation_no='" + waras.Val + "'", "");
                    //if (cnt_mut_no == 0)
                    //{
                    //    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + waras.Pin + "', '" + waras.Pin1 + "','" + waras.Pin2 + "' ,'" + waras.Pin3 + "' ,'" + waras.Pin4 + "' ,'" + waras.Pin5 + "' ,'" + waras.Pin6 + "' ,'" + waras.Pin7 + "','" + waras.Pin8 + "','" + waras.Val + "','" + waras.Val + "'", ref dbCmd4);
                    //}
                }

            }
            if (waras.Flag == "true")
            {
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + waras.Ccode + "'and  mut_no=" + Convert.ToInt32(waras.Val) + " and remark='Itar-M'", ref dbCmd4);
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + waras.Ccode + "'and mut_no=" + Convert.ToInt32(waras.Val) + "", ref dbCmd4);
                // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".tblrordetails", "pending_mut_flag='F'", "ccode='" + waras.Ccode + "' AND mutationno=" + waras.Val + "", ref dbCmd4);
                // Application["view"] = "1";
                // Session["CircleClick"] = "1";

                if (waras.Mut_type != "9")
                {
                    string QueryString = "";
                    QueryString += "'repo_Pg712.aspx?DatabaseName=" + waras.Database;
                    QueryString += "&pin=" + waras.Pin;
                    QueryString += "&pin1=" + waras.Pin1;
                    QueryString += "&pin2=" + waras.Pin2;
                    QueryString += "&pin3=" + waras.Pin3;
                    QueryString += "&pin4=" + waras.Pin4;
                    QueryString += "&pin5=" + waras.Pin5;
                    QueryString += "&pin6=" + waras.Pin6;
                    QueryString += "&pin7=" + waras.Pin7;
                    QueryString += "&pin8=" + waras.Pin8;
                    QueryString += "&vcode=" + waras.Ccode;
                    QueryString += "&vname=" + waras.Vname;
                    QueryString += "&mschema=" + waras.Schema + "'";

                }

            }
            return "true";

        }
        public string pre_certifyMayat(objCertify waras, DbCommand dbCmd4)
        {

            waras.Flag = "true";
            DataSet DS_MKS = new DataSet();
            DataSet DS_F7K = new DataSet();
            DataSet DS_MKB = new DataSet();
            DataSet DS_buyer = new DataSet();
            string nave_area = string.Empty;
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);

            //DS_MK = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi", "or_code3", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'", "");
            DS_MKS = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi_seller", "*", "mut_no='" + waras.Val + "' and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' ", "");
            if (DS_MKS.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in DS_MKS.Tables[0].Rows)
                {
                    objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + waras.Val + "'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','') and marked<>'Y'   and khata_no ='" + dr["seller_khata_no"] + "' and    (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    )", ref dbCmd4);
                
                    // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + waras.Val + "'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + "',' ','') and marked<>'Y' and    (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".verify_mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    )", ref dbCmd4);
                    nave_area = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".pre_form7_khata", "(total_area_h||'#'||potkharaba ||'#'||assessment) as  nave_area", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'", "");

                    string[] area = nave_area.Split('#');
                    if (Convert.ToDouble(area[0]) > 0.000 || Convert.ToDouble(area[1]) > 0.000)
                    {
                        DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".pre_form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                        if (DS_buyer.Tables[0].Rows.Count > 0)
                        {
                            objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema, waras.Schema + ".pre_form7_khata", "total_area_h=" + (Convert.ToDouble(DS_buyer.Tables[0].Rows[0]["total_area_h"].ToString()) + Convert.ToDouble(area[0])) + ",potkharaba=" + (Convert.ToDouble(DS_buyer.Tables[0].Rows[0]["potkharaba"].ToString()) + Convert.ToDouble(area[1])) + ", assessment=" + (Convert.ToDouble(DS_buyer.Tables[0].Rows[0]["assessment"].ToString()) + Convert.ToDouble(area[2])) + "  ", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", ref dbCmd4);
                        }
                    }
                    int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                    if (hd_cnt == 2)
                    {
                        int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "'", ref dbCmd4);
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_holder_detail", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                        objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", ref dbCmd4);
                    }
                    //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".pre_form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "' and mutation_no='" + waras.Val + "'", "");
                    //if (cnt_mut_no == 0)
                    //{
                    //    objclscommonfunedit.funInserSingleValue(waras.Database, waras.Schema + ".pre_form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + waras.Pin + "', '" + waras.Pin1 + "','" + waras.Pin2 + "' ,'" + waras.Pin3 + "' ,'" + waras.Pin4 + "' ,'" + waras.Pin5 + "' ,'" + waras.Pin6 + "' ,'" + waras.Pin7 + "','" + waras.Pin8 + "','" + waras.Val + "','" + waras.Val + "'", ref dbCmd4);
                    //}
                }

            }
            if (waras.Flag == "true")
            {
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + waras.Ccode + "'and  mut_no=" + Convert.ToInt32(waras.Val) + " and remark='Itar-M'", ref dbCmd4);
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + waras.Ccode + "'and mut_no=" + Convert.ToInt32(waras.Val) + "", ref dbCmd4);
                // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".tblrordetails", "pending_mut_flag='F'", "ccode='" + waras.Ccode + "' AND mutationno=" + waras.Val + "", ref dbCmd4);
                // Application["view"] = "1";
                // Session["CircleClick"] = "1";

                if (waras.Mut_type != "9")
                {
                    string QueryString = "";
                    QueryString += "'repo_Pg712.aspx?DatabaseName=" + waras.Database;
                    QueryString += "&pin=" + waras.Pin;
                    QueryString += "&pin1=" + waras.Pin1;
                    QueryString += "&pin2=" + waras.Pin2;
                    QueryString += "&pin3=" + waras.Pin3;
                    QueryString += "&pin4=" + waras.Pin4;
                    QueryString += "&pin5=" + waras.Pin5;
                    QueryString += "&pin6=" + waras.Pin6;
                    QueryString += "&pin7=" + waras.Pin7;
                    QueryString += "&pin8=" + waras.Pin8;
                    QueryString += "&vcode=" + waras.Ccode;
                    QueryString += "&vname=" + waras.Vname;
                    QueryString += "&mschema=" + waras.Schema + "'";

                }

            }
            return "true";
        }
        public string certifyMayat(objCertify waras, DbCommand dbCmd4)
        {

            waras.Flag = "true";
            DataSet DS_MKS = new DataSet();
            DataSet DS_F7K = new DataSet();
            DataSet DS_MKB = new DataSet();
            DataSet DS_buyer = new DataSet();
            string nave_area = string.Empty;
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            string loginid = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".m_officermast", "username", "ccode='" + waras.Ccode + "' and user_type='2'", "");
            //DS_MK = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".verify_mut_kharedi", "or_code3", "mut_no=" + waras.Val + " and ccode = '" + waras.Ccode + "'and pin='" + waras.Pin + "' and pin1='" + waras.Pin1 + "' and  pin2='" + waras.Pin2 + "' and pin3='" + waras.Pin3 + "' and pin4='" + waras.Pin4 + "' and pin5='" + waras.Pin5 + "' and pin6='" + waras.Pin6 + "'  and pin7='" + waras.Pin7 + "' and pin8 ='" + waras.Pin8 + "'", "");
            DS_MKS = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".mut_kharedi_seller", "*", "mut_no='" + waras.Val + "' and ccode = '" + waras.Ccode + "'", "");
            if (DS_MKS.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in DS_MKS.Tables[0].Rows)
                {
                    objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + waras.Val + "'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'   and khata_no ='" + dr["seller_khata_no"] + "'", loginid, ref dbCmd4);

                    // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".pre_form7_khata", "marked='Y', old_mut_no=mut_no, mut_no='" + waras.Val + "'", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + "',' ','') and marked<>'Y' and    (pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8) in (select  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8 from  " + waras.Schema + ".verify_mut_kharedi  where  ccode  ='" + waras.Ccode + "' and  mut_no  =" + waras.Val + "    )", ref dbCmd4);
                    nave_area = objclscommonfunedit.funReturnSingleValue(waras.Database, waras.Schema + ".form7_khata", "(total_area_h||'#'||potkharaba ||'#'||assessment) as  nave_area", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'   and khata_no ='" + dr["seller_khata_no"] + "'", "");

                    string[] area = nave_area.Split('#');
                    if (Convert.ToDouble(area[0]) > 0.000 || Convert.ToDouble(area[1]) > 0.000)
                    {
                        DS_buyer = objclscommonfunedit.funReturnDataSet(waras.Database, waras.Schema + ".form7_khata", "*", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                        if (DS_buyer.Tables[0].Rows.Count > 0)
                        {
                            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "total_area_h=" + (Convert.ToDouble(DS_buyer.Tables[0].Rows[0]["total_area_h"].ToString()) + Convert.ToDouble(area[0])) + ",potkharaba=" + (Convert.ToDouble(DS_buyer.Tables[0].Rows[0]["potkharaba"].ToString()) + Convert.ToDouble(area[1])) + ", assessment=" + (Convert.ToDouble(DS_buyer.Tables[0].Rows[0]["assessment"].ToString()) + Convert.ToDouble(area[2])) + " ", "ccode = '" + waras.Ccode + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and marked<>'Y' and    pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "'  and khata_no ='" + dr["seller_khata_no"] + "' and  fname  ='" + DS_buyer.Tables[0].Rows[0]["fname"] + "' and  mname  ='" + DS_buyer.Tables[0].Rows[0]["mname"] + "' and  lname  ='" + DS_buyer.Tables[0].Rows[0]["lname"] + "' and  topan_name  ='" + DS_buyer.Tables[0].Rows[0]["topan_name"] + "'", loginid, ref dbCmd4);
                        }
                    }
                    int hd_cnt = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "count(*)", "ccode = '" + waras.Ccode + "'  and khata_no ='" + dr["seller_khata_no"] + "'", "");
                    if (hd_cnt == 2)
                    {
                        int maxkhatano = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".holder_detail", "max(khata_no::int)", "ccode = '" + waras.Ccode + "'  and khata_no  not  like '%TKN%' and khata_no<>'0' and khata_no <>'' and  khata_no<>'500001'", "");
                        objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_type=1", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "'", loginid, ref dbCmd4);
                        objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".holder_detail", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", loginid, ref dbCmd4);
                        objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".form7_khata", "khata_no='" + (maxkhatano + 1) + "'", "ccode = '" + waras.Ccode + "' and khata_no ='" + dr["seller_khata_no"] + "' and  replace(fname||mname||lname||topan_name,' ','') <> replace('" + DS_MKS.Tables[0].Rows[0][6] + DS_MKS.Tables[0].Rows[0][7] + DS_MKS.Tables[0].Rows[0][8] + DS_MKS.Tables[0].Rows[0][9] + "',' ','')", loginid, ref dbCmd4);
                    }
                    //int cnt_mut_no = objclscommonfunedit.funReturnSingleValueInt(waras.Database, waras.Schema + ".form7_mut_no", "count(*)", "ccode = '" + waras.Ccode + "' and pin='" + dr["pin"] + "' and pin1='" + dr["pin1"] + "' and  pin2='" + dr["pin2"] + "' and pin3='" + dr["pin3"] + "' and pin4='" + dr["pin4"] + "' and pin5='" + dr["pin5"] + "' and pin6='" + dr["pin6"] + "'  and pin7='" + dr["pin7"] + "' and pin8 ='" + dr["pin8"] + "' and mutation_no='" + waras.Val + "'", "");
                    //if (cnt_mut_no == 0)
                    //{
                    //    objclscommonfunedit.funInserSingleValueSevarthID(waras.Database, waras.Schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + waras.Ccode + "','" + dr["pin"] + "', '" + dr["pin1"] + "','" + dr["pin2"] + "' ,'" + dr["pin3"] + "' ,'" + dr["pin4"] + "' ,'" + dr["pin5"] + "' ,'" + dr["pin6"] + "' ,'" + dr["pin7"] + "','" + dr["pin8"] + "','" + waras.Val + "','" + waras.Val + "'", waras.User, ref dbCmd4);
                    //}
                }

            }
            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".tblrordetails", "pending_mut_flag='F'", " ccode = '" + waras.Ccode + "' and mutationno=" + waras.Val, loginid, ref dbCmd4);
            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + waras.Ccode + "'and  mut_no=" + Convert.ToInt32(waras.Val), loginid, ref dbCmd4);
            objclscommonfunedit.funUpdateValueSevarthID(waras.Database, waras.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + waras.Ccode + "'and mut_no=" + Convert.ToInt32(waras.Val) + "", loginid, ref dbCmd4);
            if (waras.Flag == "true")
            {
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mut_kharedi", "or_code4=2", "ccode = '" + waras.Ccode + "'and  mut_no=" + Convert.ToInt32(waras.Val) + " and remark='Itar-M'", ref dbCmd4);
                //objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".mutregister", "mut_status_code=2", "ccode = '" + waras.Ccode + "'and mut_no=" + Convert.ToInt32(waras.Val) + "", ref dbCmd4);
                // objclscommonfunedit.funUpdateValue(waras.Database, waras.Schema + ".tblrordetails", "pending_mut_flag='F'", "ccode='" + waras.Ccode + "' AND mutationno=" + waras.Val + "", ref dbCmd4);
                // Application["view"] = "1";
                // Session["CircleClick"] = "1";

                if (waras.Mut_type != "9")
                {
                    string QueryString = "";
                    QueryString += "'repo_Pg712.aspx?DatabaseName=" + waras.Database;
                    QueryString += "&pin=" + waras.Pin;
                    QueryString += "&pin1=" + waras.Pin1;
                    QueryString += "&pin2=" + waras.Pin2;
                    QueryString += "&pin3=" + waras.Pin3;
                    QueryString += "&pin4=" + waras.Pin4;
                    QueryString += "&pin5=" + waras.Pin5;
                    QueryString += "&pin6=" + waras.Pin6;
                    QueryString += "&pin7=" + waras.Pin7;
                    QueryString += "&pin8=" + waras.Pin8;
                    QueryString += "&vcode=" + waras.Ccode;
                    QueryString += "&vname=" + waras.Vname;
                    QueryString += "&mschema=" + waras.Schema + "'";

                }

            }
            return "true";
        }

    }


}

