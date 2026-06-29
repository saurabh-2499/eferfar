using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Data.Common;
using Npgsql;
using System.Text;

public partial class pg712Changes : System.Web.UI.Page
{
    clscommonfun con;
    clsCommonFunction obj;

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();

        con = new clscommonfun((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dt__form7_khata = new DataTable();
            DataTable dt__form7_orights = new DataTable();

            string isPreview = Request.QueryString["isPreview"].ToString();
            if (Convert.ToBoolean(isPreview))
            {
                dt__form7_khata = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".pre_form7_khata", "khata_no, fname||' '|| mname||' '|| lname||' '||topan_name as name, usrno, total_area_h, marked, potkharaba", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt32(Session["mut_no"]) + " and pin='" + Convert.ToString(Session["pin"]) + "'  and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' ", "");

                dt__form7_orights = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".pre_form7_orights as a left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights as b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub as c on a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code", "other_rights_name,other_rights_sub_name,tenant_name,marked", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt32(Session["mut_no"]) + " and pin='" + Convert.ToString(Session["pin"]) + "'  and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' ", "");
            }
            else
            {
                dt__form7_khata = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata", "khata_no, fname||' '|| mname||' '|| lname||' '||topan_name as name, usrno, total_area_h, marked, potkharaba", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt32(Session["mut_no"]) + " and pin='" + Convert.ToString(Session["pin"]) + "'  and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' ", "");

                dt__form7_orights = obj.funReturnDataTable(Convert.ToString(Session["DatabaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_orights as a left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights as b on a.other_rights_code=b.other_rights_code left join " + Convert.ToString(Session["SchemaName"]) + ".m_other_rights_sub as c on a.other_rights_code=c.other_rights_code and a.other_rights_sub_code=c.other_rights_sub_code", "other_rights_name,other_rights_sub_name,tenant_name,marked", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToInt32(Session["mut_no"]) + " and pin='" + Convert.ToString(Session["pin"]) + "'  and pin1='" + Convert.ToString(Session["pin1"]) + "' and pin2='" + Convert.ToString(Session["pin2"]) + "' and pin3='" + Convert.ToString(Session["pin3"]) + "' and pin4='" + Convert.ToString(Session["pin4"]) + "' and pin5='" + Convert.ToString(Session["pin5"]) + "' and pin6='" + Convert.ToString(Session["pin6"]) + "' and pin7='" + Convert.ToString(Session["pin7"]) + "' and pin8='" + Convert.ToString(Session["pin8"]) + "' ", "");
          
            }

            StringBuilder html = new StringBuilder();
            html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
            html.Append("<head>");
            html.Append("<title></title>");

            html.Append("<center>");

            

                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr  style='background-color: #F3B42C;'>");
                html.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle; font-size: x-large; font-weight: bold;'><strong>");

                if (Convert.ToBoolean(isPreview))
                {
                    html.Append("<strong><span style='font-family: Sakal Marathi'> सर्व्हे क्रमांक " + Convert.ToString(Session["pins"]) + " वरील फेरफार क्र. " + Convert.ToString(Session["mut_no"]) + " मुळे होणारे भोगवटादार व इतर अधिकारातील बदल  </span></strong>");
                }
                else
                {
                    html.Append("<strong><span style='font-family: Sakal Marathi'> सर्व्हे क्रमांक " + Convert.ToString(Session["pins"]) + " वरील फेरफार क्र. " + Convert.ToString(Session["mut_no"]) + " मुळे झालेले भोगवटादार व इतर अधिकारातील बदल  </span></strong>");
              
                }
                html.Append("</td>");
                html.Append("</tr>");

                html.Append("</table>");

            if (dt__form7_khata != null && dt__form7_khata.Rows.Count > 0)
            {
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr>");
                html.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle; font-size: x-large; font-weight: bold;'><strong>");

                html.Append("<strong><span style='font-family: Sakal Marathi'> खातेदारांची माहिती </span></strong>");
               
                html.Append("</td>");
                html.Append("</tr>");

                html.Append("</table>");
                html.Append("</center>");
                //Table start.

                //Building the Header row.
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr>");
                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid; font-size: x-large; font-weight: bold;'>");
                html.Append("खाते क्रमांक</strong>");
                html.Append("</td>");

                html.Append("<td  style='width: 40%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid; font-size: x-large; font-weight: bold;'>");
                html.Append("नाव  </strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid; font-size: x-large; font-weight: bold;'>");
                html.Append("नावे क्षेत्र</strong>");
                html.Append("</td>");

                html.Append("<td style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid; font-size: x-large; font-weight: bold;'>");
                html.Append("नावे पोटखराब क्षेत्र</strong>");
                html.Append("</td>");
                html.Append("</tr>");


                foreach (DataRow dr in dt__form7_khata.Rows)
                {
                    if (Convert.ToString(dr["marked"]) == "Y")
                    {
                        html.Append("<tr  style='background-color: #F0FF33;'>");
                    }
                    else
                    {
                        html.Append("<tr  style='background-color: #92F32C;'>");
                    }
                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;font-size: larger; font-weight: bold;'>");
                    html.Append(Convert.ToString(dr["khata_no"])+"</strong>");
                    html.Append("</td>");

                    html.Append("<td  style='width: 40%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;font-size: larger; font-weight: bold;'>");
                    html.Append(Convert.ToString(dr["name"])+" </strong> ");
                    html.Append("</td>");

                    html.Append("<td style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;font-size: larger; font-weight: bold;'>");
                    html.Append(Convert.ToString(dr["total_area_h"]) + "</strong>");
                    html.Append("</td>");

                    html.Append("<td style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;font-size: larger; font-weight: bold;'>");
                    html.Append(Convert.ToString(dr["potkharaba"]) + "</strong>");
                    html.Append("</td>");
                    html.Append("</tr>");

                }
                
                //Table end.
                html.Append("</table>");
            }


            if (dt__form7_orights != null && dt__form7_orights.Rows.Count > 0)
            {
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr>");
                html.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle; font-size: x-large; font-weight: bold;'><strong>");

                html.Append("<strong><span style='font-family: Sakal Marathi'> इतर अधिकारातील माहिती  </span></strong>");
               
                html.Append("</td>");
                html.Append("</tr>");

                html.Append("</table>");
                html.Append("</center>");
                //Table start.

                //Building the Header row.
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr>");
                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid; font-size: x-large; font-weight: bold;'>");
                html.Append("इतर अधिकारातील प्रकार </strong>");
                html.Append("</td>");

                html.Append("<td  style='width: 30%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid; font-size: x-large; font-weight: bold;'>");
                html.Append("इतर अधिकारातील उप प्रकार  </strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid; font-size: x-large; font-weight: bold;'>");
                html.Append("इतर अधिकारातील मजकूर </strong>");
                html.Append("</td>");

              
                html.Append("</tr>");


                foreach (DataRow dr in dt__form7_orights.Rows)
                {
                    if (Convert.ToString(dr["marked"]) == "Y")
                    {
                        html.Append("<tr  style='background-color: #F0FF33;'>");
                    }
                    else
                    {
                        html.Append("<tr  style='background-color: #92F32C;'>");
                    }
                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;font-size: larger; font-weight: bold;'>");
                    html.Append(Convert.ToString(dr["other_rights_name"]) + "</strong>");
                    html.Append("</td>");

                    html.Append("<td  style='width: 30%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;font-size: larger; font-weight: bold;'>");
                    html.Append(Convert.ToString(dr["other_rights_sub_name"]) + " </strong> ");
                    html.Append("</td>");

                    html.Append("<td style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;font-size: larger; font-weight: bold;'>");
                    html.Append(Convert.ToString(dr["tenant_name"]) + "</strong>");
                    html.Append("</td>");

                    html.Append("</tr>");

                }

                //Table end.
                html.Append("</table>");
            }


            if ((dt__form7_khata == null || dt__form7_khata.Rows.Count == 0) && (dt__form7_orights == null || dt__form7_orights.Rows.Count == 0))
            {
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr  style='background-color: #33FFF0;'>");
                html.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle; font-size: x-large; font-weight: bold;'><strong>");


                html.Append("<strong><span style='font-family: Sakal Marathi'> चालू फेरफाराने सदर ७/१२ वर भोगवटादार व इतर अधिकारात कोणतेही बदल झालेले नाहीत. </span></strong>");

            
                html.Append("</td>");
                html.Append("</tr>");

                html.Append("</table>");
            }


            html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

            html.Append("<tr  >");
            html.Append("<td colspan='3' style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:middle;'><strong>");


            html.Append("<strong><span style='font-family: Sakal Marathi'> टीप :- भोगवटादार व इतर अधिकारातील कंस नोंदी दर्शवण्यासाठी पिवळा रंग वापरला आहे, चालू नोंदी या हिरव्या रंगात दर्शविल्या आहेत. कृपया याची नोंदी घ्यावी. </span></strong>");


            html.Append("</td>");
            html.Append("</tr>");

            html.Append("</table>");
            //Append the HTML string to Label.
            // Label1.Controls.Add(new Literal { Text = html.ToString() });
            Response.Write(html.ToString());
        }


    }
}
