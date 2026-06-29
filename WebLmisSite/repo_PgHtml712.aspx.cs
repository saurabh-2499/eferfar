using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using ClassLibrary1;
using System.Web.Caching;
using System.Text;
using System.Drawing;
using DisplayClassLibrary;
using System.Text.RegularExpressions;
using System.IO;



public partial class PgHtml712 : System.Web.UI.Page
{
    Class1 obj712 = new Class1();
    string final_htmldata = string.Empty;
    clsFastDisplay712 clsNew712 = new clsFastDisplay712();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            clsCommonFunction objCommon = new clsCommonFunction((clsUser)Session["User"]);
            clscommonfun objclscommonfun = new clscommonfun((clsUser)Session["User"]);
            string district_details = "";
            // If Cache("district_details" + Convert.ToString(Session["DistCode"]).Trim()) Is Nothing Then

            district_details = objclscommonfun.funReturnSingleValueLink("", "rcis_uni.m_district_census as a join rcis_uni.m_district_census as b on a.district_code=b.district_code", "a.district_code||'#'||a.district_name||'#'||a.db_name||'#'||a.ip||'#'||b.ip", "a.district_code='" + Convert.ToString(Session["DistCode"]).Trim() + "'", "");
            // Cache.Add("district_details" + Convert.ToString(Session["DistCode"]), district_details, Nothing, DateTime.Now.AddHours(12), Cache.NoSlidingExpiration, CacheItemPriority.High, Nothing)

            // Else
            // district_details = Convert.ToString(Cache("district_details" + Convert.ToString(Session["DistCode"]).Trim()))
            // End If

            string drive = System.Configuration.ConfigurationManager.AppSettings["drive"].ToString();
            string startPath;
            string sno = "";

            sno = Convert.ToString(Session["pin"]);
            for (int i = 1; i < 9; i++)
            {
                if (Convert.ToString(Session["pin" + i]) != "")
                {
                    sno += "#"+Convert.ToString(Session["pin" + i]);
                }
                else
                {
                    break;
                }
            }

            sno= Regex.Replace(sno, @"\s+", string.Empty);

            string  passkey = SFix.key_creator(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["TalukaCode"]).Trim(), Convert.ToString(Session["ccode"]).Trim(), sno);

            string pin_hash = SFix.EncryptData(sno, passkey).Replace("\\", "").Replace("/", "").Replace("#", "").Replace("_", "");
            string Directory_path = drive + @"\\ROR\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]) + @"\\" + Convert.ToString(Session["ccode"]) + @"\\7";
            startPath = drive + @"\\ROR\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]) + @"\\" + Convert.ToString(Session["ccode"]) + @"\\7" + @"\\" + sno+"#.html";

            string startPath_hash = drive + @"\\ROR\\" + Convert.ToString(Session["DistCode"]).Trim() + @"\\" + Convert.ToString(Session["TalukaCode"]) + @"\\" + Convert.ToString(Session["ccode"]) + @"\\7" + @"\\" + pin_hash + ".html";

            if (System.IO.File.Exists(startPath_hash))
            {
                //string htmlText = NIC.WebLMISLibrary.SFixLibrary.DecryptString(System.IO.File.ReadAllText(startPath));

                string htmlText = System.IO.File.ReadAllText(startPath_hash);
               
                   htmlText = SFix.DecryptString(htmlText, passkey);              

                string pending_mut_no = objclscommonfun.funReturnSingleValue(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi as mk join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mk.ccode=mv.ccode", "string_agg(mk.mut_no::text,', ')", "mk.ccode='" + Convert.ToString(Session["ccode"]) + "' and mk.mut_no>mv.pending_mut_no_cnt and or_code4 in (0,1) and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'", "");

                if (htmlText.Contains("प्रलंबित"))
                {
                    final_htmldata = htmlText.Replace(" प्रलंबित फ़ेरफ़ार क्र. : ", " प्रलंबित फ़ेरफ़ार क्र. : " + pending_mut_no + ",").Replace("'1'", "'3'").Replace("size='1.5", "size='3");
                }
                else
                {
                    //final_htmldata = htmlText.Replace("<tr width='100%'><td width='20%' valign='top'  align='left'> <font size='2' face='Sakal Marathi Normal' >गाव :", "<tr width='100%'><td colspan='3' width='100%' valign='top' forecolor='Red' align='left'> <font size='2' face='Sakal Marathi Normal' >प्रलंबित फेरफार :" + pending_mut_no + "</td></tr><tr width='100%'><td width='20%' valign='top'  align='left'> <font size='2' face='Sakal Marathi Normal' >गाव :");

                    final_htmldata = htmlText.Replace("size='1.5'", "size='3'").Replace("<tr><td width='100%' valign='top' align='left' colspan='3'><font size='2' face='Sakal Marathi Normal'> <b> &nbsp;भुमापन क्रमांक व उपविभाग :", "<tr width='100%'><td colspan='3' width='100%' valign='top' align='left'> <font size='2' color='Red' face='Sakal Marathi Normal' > प्रलंबित फ़ेरफ़ार क्र. : " + pending_mut_no + "</td></tr><tr><td width='100%' valign='top' align='left' colspan='3'><font size='2' face='Sakal Marathi Normal'> <b> &nbsp;भुमापन क्रमांक व उपविभाग :");
                }
            }
            
            else if (System.IO.File.Exists(startPath))
            {
                //string htmlText = NIC.WebLMISLibrary.SFixLibrary.DecryptString(System.IO.File.ReadAllText(startPath));

                string htmlText = System.IO.File.ReadAllText(startPath);

                //if(!htmlText.Contains("गाव"))
                //{
                //    htmlText = SFix.DecryptString(htmlText, passkey);
               
                //}
                if (htmlText.Contains("गाव नमुना सात"))
                {
                    if (!(htmlText.Contains("सूचना :- सदरचे क्षेत्र अकृषक क्षेत्रामध्ये रुपांतरीत झाले असल्याने या क्षेत्रासाठी गाव नमुना न.१२ ची आवश्यकता नाही") && htmlText.Contains("हे.आर.चौ.मी")))
                    {
                        string pending_mut_no = objclscommonfun.funReturnSingleValue(Convert.ToString(Session["DistCode"]).Trim(), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi as mk join " + Convert.ToString(Session["SchemaName"]) + ".m_village_census as mv on mk.ccode=mv.ccode", "string_agg(mk.mut_no::text,', ')", "mk.ccode='" + Convert.ToString(Session["ccode"]) + "' and mk.mut_no>mv.pending_mut_no_cnt and or_code4 in (0,1) and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'", "");

                        if (htmlText.Contains("प्रलंबित"))
                        {
                            final_htmldata = htmlText.Replace(" प्रलंबित फ़ेरफ़ार क्र. : ", " प्रलंबित फ़ेरफ़ार क्र. : " + pending_mut_no + ",").Replace("size='1.5", "size='3");
                        }
                        else
                        {
                            final_htmldata = htmlText.Replace("<tr><td width='100%' valign='top' align='left' colspan='3'><font size='2' face='Sakal Marathi Normal'> <b> &nbsp;भुमापन क्रमांक व उपविभाग :", "<tr width='100%'><td colspan='3' width='100%' valign='top' align='left'> <font size='2' color='Red' face='Sakal Marathi Normal' > प्रलंबित फ़ेरफ़ार क्र. : " + pending_mut_no + "</td></tr><tr><td width='100%' valign='top' align='left' colspan='3'><font size='2' face='Sakal Marathi Normal'> <b> &nbsp;भुमापन क्रमांक व उपविभाग :");
                        }
                    }
                    else
                    {
                        final_htmldata = obj712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3", false, false).Replace("size='1'", "size='3'").Replace("size='1.5'", "size='3'");
           
                    }
                }
                else
                {
                    final_htmldata = obj712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3", false, false).Replace("size='1'", "size='3'").Replace("size='1.5'", "size='3'");
           
                }

               
            }
            else
            {
                bool isTempTable712 = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["useTempTable712"]);

                if (isTempTable712)
                {
                    final_htmldata = clsNew712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3", false).Replace("size='1'", "size='3'").Replace("size='1.5'", "size='3'");
                 
                }
                else
                {
                    //int cnt = Convert.ToInt32(objclscommonfun.funReturnSingleValue_Database_ip(Convert.ToString(district_details.Split('#')[3]), Convert.ToString(district_details.Split('#')[2]), Convert.ToString(Session["SchemaName"]) + ".Form7_khata", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and pin='" + Convert.ToString(Session["pin"]) + "' and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "'", ""));
                    //if (cnt >= 50)
                    //{
                    //    clsNew712 = new clsFastDisplay712();
                    //    final_htmldata = clsNew712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[4]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3",false).Replace("size='1'", "size='3'");
                    //}
                    //else
                    //{
                    final_htmldata = obj712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3", false, false).Replace("size='1'", "size='3'").Replace("size='1.5'", "size='3'");
                    //}
                }

                if (final_htmldata.Contains("गाव नमुना सात"))
                {
                    if (!(final_htmldata.Contains("सूचना :- सदरचे क्षेत्र अकृषक क्षेत्रामध्ये रुपांतरीत झाले असल्याने या क्षेत्रासाठी गाव नमुना न.१२ ची आवश्यकता नाही") && final_htmldata.Contains("हे.आर.चौ.मी")))
                    {
                        if (!Directory.Exists(Directory_path))
                            Directory.CreateDirectory(Directory_path);
                        System.IO.File.WriteAllText(startPath, final_htmldata, Encoding.UTF8);
                    }
                }
           }


            //string ecnoded_str = NIC.WebLMISLibrary.SFixLibrary.EncryptData(final_htmldata);
            //string encode_sno = NIC.WebLMISLibrary.SFixLibrary.EncryptData(sno);
            //System.IO.File.WriteAllText(startPath , ecnoded_str, Encoding.UTF8);


            //if (Convert.ToString(Session["date_12_view"]) != string.Empty)
            //{
            //    final_htmldata = obj712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "3", false).Replace("size='1'", "size='3'");
            //}
            //else if (Convert.ToString(Session["date_12_view"]) == string.Empty)
            //{
            //    final_htmldata = obj712.display_712(Convert.ToString("host=" + Convert.ToString(district_details.Split('#')[3]) + ";#" + Convert.ToString(district_details.Split('#')[2])), Convert.ToString(Session["SchemaName"]), Convert.ToString(Session["pin"]), Convert.ToString(Session["pin1"]), Convert.ToString(Session["pin2"]), Convert.ToString(Session["pin3"]), Convert.ToString(Session["pin4"]), Convert.ToString(Session["pin5"]), Convert.ToString(Session["pin6"]), Convert.ToString(Session["pin7"]), Convert.ToString(Session["pin8"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["ccode"]), Convert.ToString(Session["reportType"]), "1").Replace("size='1'", "size='3'");
            //}

            //Response.Write(final_htmldata);
            try
            {
                //Bitmap finalImage = HtmlToImageConverter.CreateImage(final_htmldata, false);
                // MemoryStream ms = new MemoryStream();
                //    finalImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                //    string base64Data = Convert.ToBase64String(ms.ToArray());
                //    Img712.ImageUrl = "data:image/gif;base64," + base64Data;

                Response.Write(final_htmldata);
            }
            catch (Exception ex)
            {
                ExceptionHandling excpt = new ExceptionHandling(); string error = "";
                if (Session["UserName"] != null)
                    error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                else
                    error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
                string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
                ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
            }

        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling(); string error = "";
            if (Session["UserName"] != null)
                error = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                error = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + error + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}
