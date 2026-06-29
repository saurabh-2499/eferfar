using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Net;
using System.IO;
using System.Security.Cryptography;

namespace NIC.WebLMISLibrary
{
    public class clsAadharSeeding
    {
        clscommonfunedit objclscommonfunedit ;
        clsHistory objHistory ;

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


        //28-02-2024 start
         string key = "4v3p6s9v1y4q7t0z";
         string iv = "d0e2b3f8c4a7e9d1";
         public string EncryptString1(string plainText, string key, string iv)
         {
             using (Aes aesAlg = Aes.Create())
             {
                 aesAlg.Key = Encoding.UTF8.GetBytes(key);
                 aesAlg.IV = Encoding.UTF8.GetBytes(iv);

                 ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                 using (MemoryStream msEncrypt = new MemoryStream())
                 {
                     using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                     {
                         using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                         {
                             swEncrypt.Write(plainText);
                         }
                     }
                     byte[] encryptedBytes = msEncrypt.ToArray();
                     return BytesToHexString(encryptedBytes);
                 }
             }
         }

         public  string DecryptString1(string cipherText, string key, string iv)
         {
             byte[] cipherBytes = HexStringToBytes(cipherText);

             using (Aes aesAlg = Aes.Create())
             {
                 aesAlg.Key = Encoding.UTF8.GetBytes(key);
                 aesAlg.IV = Encoding.UTF8.GetBytes(iv);

                 ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                 using (MemoryStream msDecrypt = new MemoryStream(cipherBytes))
                 {
                     using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                     {
                         using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                         {
                             return srDecrypt.ReadToEnd();
                         }
                     }
                 }
             }
         }

         private static string BytesToHexString(byte[] bytes)
         {
             StringBuilder hex = new StringBuilder(bytes.Length * 2);
             foreach (byte b in bytes)
             {
                 hex.AppendFormat("{0:x2}", b);
             }
             return hex.ToString();
         }

         private static byte[] HexStringToBytes(string hex)
         {
             byte[] bytes = new byte[hex.Length / 2];
             for (int i = 0; i < hex.Length; i += 2)
             {
                 bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
             }
             return bytes;
         }

        //28-02-2024 end

         //constructor - used for intitialise other class objects      
         public clsAadharSeeding(clsUser _objUser)
        {
            objUser = _objUser;
             objclscommonfunedit = new clscommonfunedit(objUser);
             objHistory = new clsHistory(objUser);
        }

         //mutation certification function (same effect in other rights) 
         //first parameter of function (aadhar) contains information about mutation and village like mutation number,database name, schema name, ccode, village name,selected pin, current user etc.
         //second parameter of function is command object. Used to implement transaction      
        public string certifyAadharSeeding(objCertify aadhar, DbCommand dbCmd4)
        {
            history.Flag = "true";
            //cerated object of DBHandler class
            DataBaseHandler dbHandler = new DataBaseHandler(objUser);
            ds = objclscommonfunedit.funReturnDataSet(aadhar.Database, aadhar.Schema + ".mut_kharedi", "distinct pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,or_code2", "mut_no=" + aadhar.Val + " and ccode = '" + aadhar.Ccode + "' and or_code4 in (0,1)", "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                //Here we loop through the ds and save the records in the history schema for important 7 related tables
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    //Assignment of values to properties of history class object 
                    history.Ccode = aadhar.Ccode;
                    history.Pin = ds.Tables[0].Rows[i]["pin"].ToString();
                    history.Pin1 = ds.Tables[0].Rows[i]["pin1"].ToString();
                    history.Pin2 = ds.Tables[0].Rows[i]["pin2"].ToString();
                    history.Pin3 = ds.Tables[0].Rows[i]["pin3"].ToString();
                    history.Pin4 = ds.Tables[0].Rows[i]["pin4"].ToString();
                    history.Pin5 = ds.Tables[0].Rows[i]["pin5"].ToString();
                    history.Pin6 = ds.Tables[0].Rows[i]["pin6"].ToString();
                    history.Pin7 = ds.Tables[0].Rows[i]["pin7"].ToString();
                    history.Pin8 = ds.Tables[0].Rows[i]["pin8"].ToString();
                    history.Schema = aadhar.Schema;
                    history.Database = aadhar.Database;
                    history.Val = aadhar.Val;
                    history.User = aadhar.User;
                    //Here we invoke the insert function present in the clsHistory class which actually inserts
                    //data from the important 7 related tables into the history schema's 7 related tables
                    objHistory.insertdata_history(history, dbCmd4);

                    //insert current muttaion number in form7_mut_no (history mutation number)
                    objclscommonfunedit.funInserSingleValueSevarthID(aadhar.Database, aadhar.Schema + ".form7_mut_no", "ccode,pin,pin1,pin2,pin3,pin4,pin5,pin6,pin7,pin8,mutation_no", "'" + aadhar.Ccode + "','" + history.Pin + "','" + history.Pin1 + "','" + history.Pin2 + "','" + history.Pin3 + "','" + history.Pin4 + "','" + history.Pin5 + "','" + history.Pin6 + "','" + history.Pin7 + "','" + history.Pin8 + "'," + aadhar.Val, aadhar.User, ref dbCmd4);
                    //here we are selecting survey wise owner deatils from mut_kharedi_seller
                    ds1 = objclscommonfunedit.funReturnDataSet(aadhar.Database, aadhar.Schema + ".mut_kharedi_seller", "distinct seller_name,seller_khata_no,remark", "mut_no=" + aadhar.Val + " and ccode = '" + aadhar.Ccode + "' and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "' and tenure_code<>100 ", "");
                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        //loop on owners details
                        for (int k = 0; k <= ds1.Tables[0].Rows.Count - 1; k++)
                        {
                            //update aadhar number in epic_code against ccode,name and khata_no
                            objclscommonfunedit.funUpdateValueSevarthID(aadhar.Database, aadhar.Schema + ".holder_detail", "epic_code='" + ds1.Tables[0].Rows[k]["remark"].ToString() + "'", "ccode='" + aadhar.Ccode + "' and Replace(Replace(fname||mname||lname||topan_name,' ',''),'    ','')=Replace(Replace('" + Convert.ToString(ds1.Tables[0].Rows[k]["seller_name"]) + "',' ',''),'    ','') and khata_no='" + Convert.ToString(ds1.Tables[0].Rows[k]["seller_khata_no"]) + "'", aadhar.User, ref dbCmd4);
                            //update tenure_code=100 (flagging to show process in complete) in mut_kharedi_seller table against ccode,name and khata_no
                            objclscommonfunedit.funUpdateValueSevarthID(aadhar.Database, aadhar.Schema + ".mut_kharedi_seller", "tenure_code=100 ", "ccode='" + aadhar.Ccode + "' and mut_no=" + aadhar.Val + " and seller_name='" + Convert.ToString(ds1.Tables[0].Rows[k]["seller_name"]) + "' and seller_khata_no='" + Convert.ToString(ds1.Tables[0].Rows[k]["seller_khata_no"]) + "'", aadhar.User, ref dbCmd4);
                            //update seeding_status=true (flagging to show process in complete) in khata_aadhaar_seeding table against ccode,name,khata_no and batch_no
                            objclscommonfunedit.funUpdateValue(aadhar.Database, aadhar.Schema, aadhar.Schema + ".khata_aadhaar_seeding", "seeding_status=true ", "ccode='" + aadhar.Ccode + "' and khata_holders_name='" + Convert.ToString(ds1.Tables[0].Rows[k]["seller_name"]) + "' and khata_no='" + Convert.ToString(ds1.Tables[0].Rows[k]["seller_khata_no"]) + "' and batch_no=" + Convert.ToString(ds.Tables[0].Rows[k]["or_code2"]) , ref dbCmd4);
                        }
                    }
                    //update or_code4=2 of mut_kharedi against current survey (certification flag)                       
                    objclscommonfunedit.funUpdateValueSevarthID(aadhar.Database, aadhar.Schema + ".mut_kharedi", "or_code4=2,table_name=''", "ccode = '" + aadhar.Ccode + "'and  mut_no=" + Convert.ToInt32(aadhar.Val) + " and pin='" + history.Pin + "' and pin1='" + history.Pin1 + "' and pin2='" + history.Pin2 + "' and pin3='" + history.Pin3 + "' and pin4='" + history.Pin4 + "' and pin5='" + history.Pin5 + "' and pin6='" + history.Pin6 + "' and pin7='" + history.Pin7 + "' and pin8='" + history.Pin8 + "' and table_name<>'Correct'", aadhar.User, ref dbCmd4);
                   }
                //update mut_status_code=0 of mutregister against current mutation (certification flag)        
                objclscommonfunedit.funUpdateValueSevarthID(aadhar.Database, aadhar.Schema + ".mutregister", "mut_status_code=0", "ccode='" + aadhar.Ccode + "' AND mut_no=" + aadhar.Val , aadhar.User, ref dbCmd4);

            }
            return "true";
        }

        public void sendsms(string databasename, string schemaname,string village_name ,string ccode, int mut_no,string survey_no, string mobno, string type)
        {
            try
            {
                var url = "";
                string template_id = "";
                string text = "";

                if (type == "Intimation")
                {
                    template_id = "1707170020753509967";
                    text = "आपण हितसंबंधीत असणाऱ्या " + village_name.ToString() + " या गावाच्या जमिनीवर फेरफार क्र. " + mut_no + " प्रलंबित आहे. अधिक माहितीसाठी https://digitalsatbara.mahabhumi.gov.in/aaplichawdi या URL ला भेट द्यावी. Regards, eferfar, Rev. Dept.";                  
                }
                else if (type == "Notice")
                {
                    template_id = "1707170547216673363";
                    text = "आपण हितसंबंधित असणाऱ्या " + village_name.ToString() + " गावाच्या स.क्र./ग.क्र. " + survey_no + " जमिनीवर फेरफार क्र. " + mut_no + " प्रलंबित आहे. अधिक माहितीसाठी https://digitalsatbara.mahabhumi.gov.in/aaplichawdi या URL ला भेट द्यावी. Regards, eferfar, Rev. Dept.";                   
                }
                else if (type == "Objection")
                {
                    template_id = "1707170547224239229";
                     text = "आपण हितसंबंधित असणाऱ्या " + village_name.ToString() + " गावाच्या,फेरफार  क्र." +mut_no + " वर हरकत प्राप्त झाली आहे. कृपया अधिक माहितीसाठी ग्राम महसूल अधिकारी कार्यालयास भेट द्यावी. Regards, eferfar, Rev. Dept.";             
                }
                else if (type == "certified")
                {
                    template_id = "1707170547232779287";
                    text = "आपण हितसंबंधित असणाऱ्या " + village_name.ToString() + " गावाच्या जमिनीवरचा फेरफार क्र. " + mut_no + " बाबत निर्णय करण्यात आला आहे. Regards, eferfar, Rev. Dept.";            
                }

                url = "https://push3.aclgateway.com/servlet/com.aclwireless.pushconnectivity.listeners.TextListener?appid=mahaitdlr&userId=MahaITDLR&pass=mahait_8&contenttype=3&from=MHLAND&alert=1&selfid=true&intflag=false&to=" + mobno + "&text=" + text + "&dtm=" + template_id + "&dpi=1701162866674017074";
                string strResult = string.Empty;

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                       | SecurityProtocolType.Ssl3;
                WebRequest wrGETURL = WebRequest.Create(url);
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                HttpWebResponse webresponse = wrGETURL.GetResponse() as HttpWebResponse;
                StreamReader loResponseStream = new StreamReader(webresponse.GetResponseStream());
                // read string from stream data
                strResult = loResponseStream.ReadToEnd();
                // close the stream object
                loResponseStream.Close();
                // close the response object
                webresponse.Close();
                objclscommonfunedit.funInserSingleRecord(Convert.ToString(databasename), Convert.ToString(schemaname) + ".sms_details", " ccode, mut_no, sms_url, template_id, sms_type, sms_date,result", "'" + ccode.ToString() + "'," + mut_no + ",'" + url + "','" + template_id + "','" + type + "',Now(),'"+strResult+"'");

            }
            catch (Exception ex)
            {
                //ShowMessage(ex.Message);
            }

        }
         
    }
}
