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
    public class clsAreaChangeForm7Khata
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

        public clsAreaChangeForm7Khata(clsUser _objUser)
        {
            objUser = _objUser;
            objclscommonfunedit = new clscommonfunedit(objUser);
            objHistory = new clsHistory(objUser);
        }

        //mutation certification function (area change/n times area conversion (for form7_khata)) 
        //first parameter of function (areaChange) contains information about mutation and village like mutation number,database name, schema name, ccode, village name,selected pin, current user etc.
        //second parameter of function is command object. Used to implement transaction
       
        public string certifyAreaChange(objCertify areaChange, DbCommand dbCmd4)
        {
            //create object of DBHandler, this is parameterised constructor, objUser object is parameter of this constructor
            //this objUser contains database name,district code, user name and user type           
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            //Here we fetch the login id (sevarth) of the current user (circle officer) as we need to save it in the audit table for application level auditing           
            userid = objclscommonfunedit.funReturnSingleValue(areaChange.Database, areaChange.Schema + ".m_officermast", "username", "ccode='" + areaChange.Ccode + "' and user_type='2' ", "");
            //Here we fetch all survey numbers of current mutation which are yet not certified
            //for this we use condition or_code4<>2 means not certified state           
            ds = objclscommonfunedit.funReturnDataSet(areaChange.Database, areaChange.Schema + ".mut_kharedi as mk join " + areaChange.Schema + ".mutregister as mr on mk.ccode=mr.ccode and mk.mut_no=mr.mut_no ", "distinct mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,mk.ref_no2", "mk.mut_no=" + areaChange.Val + " and mk.ccode = '" + areaChange.Ccode + "' and mk.or_code4<>2 ", "");
            //Here we update mut_status_code to 2 in mutregister            
            objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".mutregister", "mut_status_code=2 ", "ccode = '" + areaChange.Ccode + "' and mut_no=" + areaChange.Val, userid, ref dbCmd4);
            try
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    //Assignment of values to properties of history class object 
                  
                    history.Ccode = areaChange.Ccode;
                    history.Pin = ds.Tables[0].Rows[0]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[0]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[0]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[0]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[0]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[0]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[0]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[0]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[0]["pin8"].ToString();
                    history.Schema = areaChange.Schema;
                    history.Database = areaChange.Database;
                    history.Val = areaChange.Val;
                    history.User = areaChange.User;
                    //Here we invoke the insert function present in the clsHistory class which actually inserts
                    //data from the important 7 related tables into the history schema's 7 related tables//                      
                    objHistory.insertdata_history(history, history.Val, dbCmd4);
                    //insert current mutation number into history mutation number                    
                    objclscommonfunedit.funInserSingleValue(history.Database, history.Schema + ".form7_mut_no", "", "(select distinct ccode, 0, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no, '', 0, mut_no from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and or_code4 in ('0','1')) ", ref dbCmd4);

                    //if (Convert.ToString(ds.Tables[0].Rows[i]["ref_no2"]) == "*100")
                    //{
                   // objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".form7_area", "jirayat_area_h=round(jirayat_area_h*100,4), bagayat_area_h=round(bagayat_area_h*100,4), tari_area_h=round(tari_area_h*100,4), varkas_area_h=round(varkas_area_h*100,4),  itar_area_h=round(itar_area_h*100,4), total_area_h=round(total_area_h*100,4), net_culti_area_h=round(net_culti_area_h*100,4), jirayat_area_sqm=1, potkharaba_a_h=round(potkharaba_a_h*100,4), potkharaba_b_h=round(potkharaba_b_h*100,4), total_potkharaba_h=round(total_potkharaba_h*100,4),  na_area_h=round(na_area_h*100,4) ", "ccode = '" + history.Ccode + "' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='*100')", userid, ref dbCmd4);
                    //objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".form7_khata", "total_area_h=round(total_area_h*100,4), potkharaba=round(potkharaba*100,4) ", "ccode = '" + history.Ccode + "' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='*100')", userid, ref dbCmd4);
                    //objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mut_kharedi", "or_code4=2,table_name=''", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val) + "  and table_name<>'Correct' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='*100')", userid, ref dbCmd4);

                    //}
                    //else if (Convert.ToString(ds.Tables[0].Rows[i]["ref_no2"]) == "/100")
                    //{
                    //objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".form7_area", "jirayat_area_h=round(jirayat_area_h/100,4), bagayat_area_h=round(bagayat_area_h/100,4), tari_area_h=round(tari_area_h/100,4), varkas_area_h=round(varkas_area_h/100,4),  itar_area_h=round(itar_area_h/100,4), total_area_h=round(total_area_h/100,4), net_culti_area_h=round(net_culti_area_h/100,4), jirayat_area_sqm=1, potkharaba_a_h=round(potkharaba_a_h/100,4), potkharaba_b_h=round(potkharaba_b_h/100,4), total_potkharaba_h=round(total_potkharaba_h/100,4),  na_area_h=0 ", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val) + " and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='/100')", userid, ref dbCmd4);

                    //update all area fields of form7_khata by dividing them by 100 for this use ref_no2='/100' condion on mut_kharedi to find out which surveys should be fecth for update  
                    objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".form7_khata", "total_area_h=round(total_area_h/100,4), potkharaba=round(potkharaba/100,4) ", "ccode = '" + history.Ccode + "' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='/100') and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no) in (select distinct f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7k.khata_no from " + history.Schema + ".form7_area as f7a join " + history.Schema + ".form7_khata as f7k on f7a.ccode=f7k.ccode and f7a.pin=f7k.pin and f7a.pin1=f7k.pin1 and f7a.pin2=f7k.pin2 and f7a.pin3=f7k.pin3 and f7a.pin4=f7k.pin4 and f7a.pin5=f7k.pin5 and f7a.pin6=f7k.pin6 and f7a.pin7=f7k.pin7 and f7a.pin8=f7k.pin8 where f7a.ccode='" + history.Ccode + "' and f7k.marked<>'Y' and (f7k.total_area_h+f7k.potkharaba)>f7a.total_area_h*10)", userid, ref dbCmd4);
                    //update  or_code4=2 of mut_kharedi table  for those survey numbers  having  ref_no2='/100'                   
                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mut_kharedi", "or_code4=2,table_name=''", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val) + "  and table_name<>'Correct' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='/100')", userid, ref dbCmd4);

                    //}
                    //else if (Convert.ToString(ds.Tables[0].Rows[i]["ref_no2"]) == "*10000")
                    //{
                   // objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".form7_area", "jirayat_area_h=round(jirayat_area_h*10000,4), bagayat_area_h=round(bagayat_area_h*10000,4), tari_area_h=round(tari_area_h*10000,4), varkas_area_h=round(varkas_area_h*10000,4),  itar_area_h=round(itar_area_h*10000,4), total_area_h=round(total_area_h*10000,4), net_culti_area_h=round(net_culti_area_h*10000,4), jirayat_area_sqm=1, potkharaba_a_h=round(potkharaba_a_h*10000,4), potkharaba_b_h=round(potkharaba_b_h*10000,4), total_potkharaba_h=round(total_potkharaba_h*10000,4),  na_area_h=0 ", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val) + " and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='*10000')", userid, ref dbCmd4);
                    //objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".form7_khata", "total_area_h=round(total_area_h*10000,4), potkharaba=round(potkharaba*10000,4) ", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val) + " and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='*10000')", userid, ref dbCmd4);
                    //objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mut_kharedi", "or_code4=2,table_name=''", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val) + "  and  table_name<>'Correct' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='*10000')", userid, ref dbCmd4);

                    //}
                    //else if (Convert.ToString(ds.Tables[0].Rows[i]["ref_no2"]) == "/10000")
                    //{
                    //objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".form7_area", "jirayat_area_h=round(jirayat_area_h/10000,4), bagayat_area_h=round(bagayat_area_h/10000,4), tari_area_h=round(tari_area_h/10000,4), varkas_area_h=round(varkas_area_h/10000,4),  itar_area_h=round(itar_area_h/10000,4), total_area_h=round(total_area_h/10000,4), net_culti_area_h=round(net_culti_area_h/10000,4), jirayat_area_sqm=1, potkharaba_a_h=round(potkharaba_a_h/10000,4), potkharaba_b_h=round(potkharaba_b_h/10000,4), total_potkharaba_h=round(total_potkharaba_h/10000,4),  na_area_h=0 ", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val) + " and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='/10000')", userid, ref dbCmd4);
                    //update all area fields of form7_khata by dividing them by 10000 for this use ref_no2='/10000' condion on mut_kharedi to find out which surveys should be fecth for update  
                    objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".form7_khata", "total_area_h=round(total_area_h/10000,4), potkharaba=round(potkharaba/10000,4) ", "ccode = '" + history.Ccode + "' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='/10000') and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no) in (select distinct f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7k.khata_no from " + history.Schema + ".form7_area as f7a join " + history.Schema + ".form7_khata as f7k on f7a.ccode=f7k.ccode and f7a.pin=f7k.pin and f7a.pin1=f7k.pin1 and f7a.pin2=f7k.pin2 and f7a.pin3=f7k.pin3 and f7a.pin4=f7k.pin4 and f7a.pin5=f7k.pin5 and f7a.pin6=f7k.pin6 and f7a.pin7=f7k.pin7 and f7a.pin8=f7k.pin8 where f7a.ccode='" + history.Ccode + "' and f7k.marked<>'Y' and (f7k.total_area_h+f7k.potkharaba)>f7a.total_area_h*10)", userid, ref dbCmd4);
                    //update  or_code4=2 of mut_kharedi table  for those survey numbers  having  ref_no2='/10000'               
                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mut_kharedi", "or_code4=2,table_name=''", "ccode = '" + history.Ccode + "'and  mut_no=" + Convert.ToInt32(history.Val) + "  and table_name<>'Correct' and   (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8) in (select distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8 from " + history.Schema + ".mut_kharedi where ccode='" + history.Ccode + "' and mut_no=" + history.Val + " and ref_no2='/10000')", userid, ref dbCmd4);
                    //}            
                    //update circle_id field of mutregister by circle's sevarthid
                    objclscommonfunedit.funUpdateValueSevarthID(history.Database, history.Schema + ".mutregister", "circle_id='" + history.User + "'", "ccode='" + history.Ccode + "' and mut_no='" + history.Val + "'", history.User, ref dbCmd4);

                }
            }
            catch (Exception ex)
            {
                //if error occures then reset mut_status_code to 1               
                objclscommonfunedit.funUpdateValueSevarthID(areaChange.Database, areaChange.Schema + ".mutregister", "mut_status_code=1 ", "ccode = '" + areaChange.Ccode + "' and mut_no=" + areaChange.Val, userid);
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
        public string previewAreaChange(objCertify areaChange, DbCommand dbCmd4)
        {

            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            ds = objclscommonfunedit.funReturnDataSet(areaChange.Database, areaChange.Schema + ".mut_kharedi", " distinct * ", "mut_no=" + areaChange.Val + " and ccode = '" + areaChange.Ccode + "' and pin='" + areaChange.Pin + "' and pin1='" + areaChange.Pin1 + "' and pin2='" + areaChange.Pin2 + "' and pin3='" + areaChange.Pin3 + "' and pin4='" + areaChange.Pin4 + "' and pin5='" + areaChange.Pin5 + "' and pin6='" + areaChange.Pin6 + "' and pin7='" + areaChange.Pin7 + "' and pin8='" + areaChange.Pin8 + "'", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    history.Ccode = areaChange.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = areaChange.Schema;
                    history.Database = areaChange.Database;
                    history.Val = areaChange.Val;
                    history.User = areaChange.User;

                    if (Convert.ToString(ds.Tables[0].Rows[i]["ref_no2"]) == "*100")
                    {
                       // objclscommonfunedit.funUpdateValue(areaChange.Database, areaChange.Schema + ".pre_form7_area", "jirayat_area_h=round(jirayat_area_h*100,4), bagayat_area_h=round(bagayat_area_h*100,4), tari_area_h=round(tari_area_h*100,4), varkas_area_h=round(varkas_area_h*100,4),  itar_area_h=round(itar_area_h*100,4), total_area_h=round(total_area_h*100,4), net_culti_area_h=round(net_culti_area_h*100,4), jirayat_area_sqm=1, potkharaba_a_h=round(potkharaba_a_h*100,4), potkharaba_b_h=round(potkharaba_b_h*100,4), total_potkharaba_h=round(total_potkharaba_h*100,4),  na_area_h=round(na_area_h*100,4) ", "ccode = '" + areaChange.Ccode + "'and   pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", ref dbCmd4);
                        objclscommonfunedit.funUpdateValue(areaChange.Database, areaChange.Schema + ".pre_form7_khata", "total_area_h=round(total_area_h*100,4), potkharaba=round(potkharaba*100,4) ", "ccode = '" + areaChange.Ccode + "'and   pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", ref dbCmd4);

                    }
                    else
                        if (Convert.ToString(ds.Tables[0].Rows[i]["ref_no2"]) == "/100")
                        {
                          //  objclscommonfunedit.funUpdateValue(areaChange.Database, areaChange.Schema + ".pre_form7_area", "jirayat_area_h=round(jirayat_area_h/100,4), bagayat_area_h=round(bagayat_area_h/100,4), tari_area_h=round(tari_area_h/100,4), varkas_area_h=round(varkas_area_h/100,4),  itar_area_h=round(itar_area_h/100,4), total_area_h=round(total_area_h/100,4), net_culti_area_h=round(net_culti_area_h/100,4), jirayat_area_sqm=1, potkharaba_a_h=round(potkharaba_a_h/100,4), potkharaba_b_h=round(potkharaba_b_h/100,4), total_potkharaba_h=round(total_potkharaba_h/100,4),  na_area_h=0 ", "ccode = '" + areaChange.Ccode + "'and   pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", ref dbCmd4);
                            objclscommonfunedit.funUpdateValue(areaChange.Database, areaChange.Schema + ".pre_form7_khata", "total_area_h=round(total_area_h/100,4), potkharaba=round(potkharaba/100,4) ", "ccode = '" + areaChange.Ccode + "'and  pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no) in (select distinct f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7k.khata_no from " + history.Schema + ".form7_area as f7a join " + history.Schema + ".form7_khata as f7k on f7a.ccode=f7k.ccode and f7a.pin=f7k.pin and f7a.pin1=f7k.pin1 and f7a.pin2=f7k.pin2 and f7a.pin3=f7k.pin3 and f7a.pin4=f7k.pin4 and f7a.pin5=f7k.pin5 and f7a.pin6=f7k.pin6 and f7a.pin7=f7k.pin7 and f7a.pin8=f7k.pin8 where f7a.ccode='" + history.Ccode + "' and f7k.marked<>'Y' and (f7k.total_area_h+f7k.potkharaba)>f7a.total_area_h*10)", ref dbCmd4);

                        }
                        else if (Convert.ToString(ds.Tables[0].Rows[i]["ref_no2"]) == "*10000")
                        {
                           // objclscommonfunedit.funUpdateValue(areaChange.Database, areaChange.Schema + ".pre_form7_area", "jirayat_area_h=round(jirayat_area_h*10000,4), bagayat_area_h=round(bagayat_area_h*10000,4), tari_area_h=round(tari_area_h*10000,4), varkas_area_h=round(varkas_area_h*10000,4),  itar_area_h=round(itar_area_h*10000,4), total_area_h=round(total_area_h*10000,4), net_culti_area_h=round(net_culti_area_h*10000,4), jirayat_area_sqm=1, potkharaba_a_h=round(potkharaba_a_h*10000,4), potkharaba_b_h=round(potkharaba_b_h*10000,4), total_potkharaba_h=round(total_potkharaba_h*10000,4),  na_area_h=0 ", "ccode = '" + areaChange.Ccode + "'and   pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", ref dbCmd4);
                            objclscommonfunedit.funUpdateValue(areaChange.Database, areaChange.Schema + ".pre_form7_khata", "total_area_h=round(total_area_h*10000,4), potkharaba=round(potkharaba*10000,4) ", "ccode = '" + areaChange.Ccode + "'and  pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", ref dbCmd4);

                        }
                        else if (Convert.ToString(ds.Tables[0].Rows[i]["ref_no2"]) == "/10000")
                        {
                          //  objclscommonfunedit.funUpdateValue(areaChange.Database, areaChange.Schema + ".pre_form7_area", "jirayat_area_h=round(jirayat_area_h/10000,4), bagayat_area_h=round(bagayat_area_h/10000,4), tari_area_h=round(tari_area_h/10000,4), varkas_area_h=round(varkas_area_h/10000,4),  itar_area_h=round(itar_area_h/10000,4), total_area_h=round(total_area_h/10000,4), net_culti_area_h=round(net_culti_area_h/10000,4), jirayat_area_sqm=1, potkharaba_a_h=round(potkharaba_a_h/10000,4), potkharaba_b_h=round(potkharaba_b_h/10000,4), total_potkharaba_h=round(total_potkharaba_h/10000,4),  na_area_h=0 ", "ccode = '" + areaChange.Ccode + "'and   pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "'", ref dbCmd4);
                            objclscommonfunedit.funUpdateValue(areaChange.Database, areaChange.Schema + ".pre_form7_khata", "total_area_h=round(total_area_h/10000,4), potkharaba=round(potkharaba/10000,4) ", "ccode = '" + areaChange.Ccode + "'and  pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "' and (pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,khata_no) in (select distinct f7a.pin,f7a.pin1,f7a.pin2,f7a.pin3,f7a.pin4,f7a.pin5,f7a.pin6,f7a.pin7,f7a.pin8,f7k.khata_no from " + history.Schema + ".form7_area as f7a join " + history.Schema + ".form7_khata as f7k on f7a.ccode=f7k.ccode and f7a.pin=f7k.pin and f7a.pin1=f7k.pin1 and f7a.pin2=f7k.pin2 and f7a.pin3=f7k.pin3 and f7a.pin4=f7k.pin4 and f7a.pin5=f7k.pin5 and f7a.pin6=f7k.pin6 and f7a.pin7=f7k.pin7 and f7a.pin8=f7k.pin8 where f7a.ccode='" + history.Ccode + "' and f7k.marked<>'Y' and (f7k.total_area_h+f7k.potkharaba)>f7a.total_area_h*10)", ref dbCmd4);

                        }
                    objclscommonfunedit.funInserSingleValue(areaChange.Database, areaChange.Schema + ".pre_form7_mut_no", "ccode,numeric_pin,pin, pin1, pin2, pin3, pin4, pin5, pin6,pin7, pin8,mut_no,mutation_no", "'" + areaChange.Ccode + "'," + ((Regex.Replace(history.Pin, "[^0-9]+", string.Empty) == String.Empty) ? "0" : Regex.Replace(history.Pin, "[^0-9]+", string.Empty)) + ",'" + history.Pin + "','" + history.Pin1 + "', '" + history.Pin2 + "','" + history.Pin3 + "' ,'" + history.Pin4 + "' ,'" + history.Pin5 + "' ,'" + history.Pin6 + "' ,'" + history.Pin7 + "' ,'" + history.Pin8 + "'," + history.Val + "," + history.Val, ref dbCmd4);


                }

            }





            return "true";


        }
    }
}
