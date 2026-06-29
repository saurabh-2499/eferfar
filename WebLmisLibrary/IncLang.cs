using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

namespace NIC.WebLMISLibrary
{
    public class IncLang
    {

        public class Trans
        {
            public string itext { get; set; }
            public string transliteration { get; set; }
            public string locale { get; set; }
            public string transRev { get; set; }
        }
        public class TransIL2IL
        {
            public string outlocale { get; set; }
            public string itext { get; set; }
            public string transliteration { get; set; }
            public string locale { get; set; }
            public string transILtoIL { get; set; }

            public string StrHindi { get; set; }
            public string InLocale { get; set; }
            public string OutLocale { get; set; }
        }
        public String translationmulti(string itext, string transliteration, string locale, string transRev)
        {
            //string sURL = "https://gisttransserver.in/transliteration.aspx?itext=" + itext + "&transliteration=" + transliteration + "&locale=" + locale + "&transRev " + transRev + "";
            string sURL = "http://10.10.248.110/TransWebAPI/transliteration.aspx?itext=" + itext + "&transliteration=" + transliteration + "&locale=" + locale + "&transRev " + transRev + "";

            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                   | SecurityProtocolType.Tls11
                   | SecurityProtocolType.Tls12
                   | SecurityProtocolType.Ssl3;
            WebRequest wrGETURL = WebRequest.Create(sURL);

            //wrGETURL.Method = "GET";
            //wrGETURL.Headers.Add("Authorization", "Bearer " + access_token + "");
            //wrGETURL.PreAuthenticate = true;
            //wrGETURL.ContentType = "application/json";

            HttpWebResponse webresponse = wrGETURL.GetResponse() as HttpWebResponse;

            Encoding enc = System.Text.Encoding.GetEncoding("utf-8");
            // read response stream from response object
            StreamReader loResponseStream = new StreamReader(webresponse.GetResponseStream(), enc);
            // read string from stream data
            string strResult = loResponseStream.ReadToEnd();
            // close the stream object
            loResponseStream.Close();
            // close the response object
            webresponse.Close();


            return strResult;
        }


        public String CallMethod1(string itext, string locale, string transliteration, string transRev)     //Marathi to english
        {
            String result = "";
            HttpWebResponse callResponse = null;
            int statusCode = 0;
            try
            {
                // string url = "http://gtsdolr.in/PostSingleResult.aspx?";
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                       | SecurityProtocolType.Tls11
                       | SecurityProtocolType.Tls12
                       | SecurityProtocolType.Ssl3;
                //string url = "https://gistlangserver2.in/posttransliteration.aspx?";
                string url = "http://10.10.248.110/TransWebAPI/PostSingleResult.aspx";

                //string accessToken = "MXRKVWN4UkpHaUVLQXVFYWpkZ0JBMHRjbEw0YTpjSXdIV25XQ1B1S05nbzB1SU13X2FnTk1FWUVh";
                //string contentType = "application/x-www-form-urlencoded";

                System.Net.ServicePointManager.ServerCertificateValidationCallback +=
    delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
                            System.Security.Cryptography.X509Certificates.X509Chain chain,
                            System.Net.Security.SslPolicyErrors sslPolicyErrors)
    {
        return true; // **** Always accept
    };

                HttpWebRequest wrLogon = (HttpWebRequest)WebRequest.Create(url);
                wrLogon.Accept = "application/json";
                wrLogon.AllowAutoRedirect = false;
                wrLogon.KeepAlive = true;
                wrLogon.Method = "POST";

                Trans obj = new Trans() { itext = itext, locale = locale, transliteration = transliteration, transRev = transRev };
                JavaScriptSerializer jss = new JavaScriptSerializer();
                var mycontent = jss.Serialize(obj);

                var data = Encoding.UTF8.GetBytes(mycontent);

                wrLogon.ContentType = "application/json";
                wrLogon.ContentLength = data.Length;
                using (var stream = wrLogon.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                callResponse = (HttpWebResponse)wrLogon.GetResponse();

                statusCode = (int)callResponse.StatusCode;
                Stream objStream = callResponse.GetResponseStream();
                StreamReader objReader = new StreamReader(objStream);
                result = objReader.ReadToEnd();
                callResponse.Close();
            }
            catch (WebException wex)
            {
                return Convert.ToString("1 - " + wex);

            }
            catch (Exception ex)
            {
                return Convert.ToString("2 - " + ex);
            }
            return result;
        }


        public String CallMethod2(string itext, string locale, string transliteration, string transILtoIL, string outlocale, string StrHindi)   //ILToIL
        {
            String result = "";
            HttpWebResponse callResponse = null;
            int statusCode = 0;
            try
            {
                // string url = "http://gtsdolr.in/PostSingleResult.aspx?";
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                       | SecurityProtocolType.Tls11
                       | SecurityProtocolType.Tls12
                       | SecurityProtocolType.Ssl3;
                //string url = "https://gistlangserver2.in/posttransliteration.aspx?";
                string url = "http://10.10.248.110/TransWebAPI/posttransliteration.aspx?";

                //string accessToken = "MXRKVWN4UkpHaUVLQXVFYWpkZ0JBMHRjbEw0YTpjSXdIV25XQ1B1S05nbzB1SU13X2FnTk1FWUVh";
                //string contentType = "application/x-www-form-urlencoded";

                System.Net.ServicePointManager.ServerCertificateValidationCallback +=
    delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
                            System.Security.Cryptography.X509Certificates.X509Chain chain,
                            System.Net.Security.SslPolicyErrors sslPolicyErrors)
    {
        return true; // **** Always accept
    };

                HttpWebRequest wrLogon = (HttpWebRequest)WebRequest.Create(url);
                wrLogon.Accept = "application/json";
                wrLogon.AllowAutoRedirect = false;
                wrLogon.KeepAlive = true;
                wrLogon.Method = "POST";

                TransIL2IL obj = new TransIL2IL() { itext = itext, locale = locale, transliteration = transliteration, transILtoIL = transILtoIL, outlocale = outlocale };
                JavaScriptSerializer jss = new JavaScriptSerializer();
                var mycontent = jss.Serialize(obj);

                var data = Encoding.UTF8.GetBytes(mycontent);

                wrLogon.ContentType = "application/json";
                wrLogon.ContentLength = data.Length;
                using (var stream = wrLogon.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                callResponse = (HttpWebResponse)wrLogon.GetResponse();

                statusCode = (int)callResponse.StatusCode;
                Stream objStream = callResponse.GetResponseStream();
                StreamReader objReader = new StreamReader(objStream);
                result = objReader.ReadToEnd();
                callResponse.Close();
            }
            catch (WebException wex)
            {
                return Convert.ToString("1 - " + wex);

            }
            catch (Exception ex)
            {
                return Convert.ToString("2 - " + ex);
            }
            return result;
        }

        public String CallMethod3(string itext, string Locale, string SelLAng)     //ILToIL
        {
            String result = "";
            HttpWebResponse callResponse = null;
            int statusCode = 0;
            try
            {
                // string url = "http://gtsdolr.in/PostSingleResult.aspx";
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                       | SecurityProtocolType.Tls11
                       | SecurityProtocolType.Tls12
                       | SecurityProtocolType.Ssl3;
                string url = "http://10.10.248.110/TransWebAPI/posttransILToIL.aspx";

                //string accessToken = "MXRKVWN4UkpHaUVLQXVFYWpkZ0JBMHRjbEw0YTpjSXdIV25XQ1B1S05nbzB1SU13X2FnTk1FWUVh";
                //string contentType = "application/x-www-form-urlencoded";

                System.Net.ServicePointManager.ServerCertificateValidationCallback +=
    delegate (object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate,
                            System.Security.Cryptography.X509Certificates.X509Chain chain,
                            System.Net.Security.SslPolicyErrors sslPolicyErrors)
    {
        return true; // **** Always accept
    };

                HttpWebRequest wrLogon = (HttpWebRequest)WebRequest.Create(url);
                wrLogon.Accept = "application/json";
                wrLogon.AllowAutoRedirect = false;
                wrLogon.KeepAlive = true;
                wrLogon.Method = "POST";

                TransIL2IL obj = new TransIL2IL() { itext = itext, InLocale = Locale, OutLocale = SelLAng };
                JavaScriptSerializer jss = new JavaScriptSerializer();
                var mycontent = jss.Serialize(obj);

                var data = Encoding.UTF8.GetBytes(mycontent);

                wrLogon.ContentType = "application/json";
                wrLogon.ContentLength = data.Length;
                using (var stream = wrLogon.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                callResponse = (HttpWebResponse)wrLogon.GetResponse();

                statusCode = (int)callResponse.StatusCode;
                Stream objStream = callResponse.GetResponseStream();
                StreamReader objReader = new StreamReader(objStream);
                result = objReader.ReadToEnd();
                callResponse.Close();
            }
            catch (WebException wex)
            {
                return Convert.ToString("1 - " + wex);

            }
            catch (Exception ex)
            {
                return Convert.ToString("2 - " + ex);
            }
            return result;
        }

    }
}