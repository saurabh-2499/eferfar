using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Text.RegularExpressions;
using NIC.WebLMISLibrary;
using System.Data.Common;
using System.Data;
using System.Net;
using System.Configuration;
using Npgsql;
using System.Globalization;
using Npgsql;
using Microsoft.Reporting;
using Microsoft.Reporting.WebForms;
using System.Collections.Generic;

using System.Text;
public partial class pgAreaWiseCount : System.Web.UI.Page
{

    #region [-- Local Variables --]

    clsCommonFunction objclsCommFun;
        #endregion


    protected void Page_PreInit(Object sender, EventArgs e)
    {
        if (Convert.ToString(Session["user_type"]) == "T")
        {
            this.MasterPageFile = "~/InnerMaster.master";
        }
        else if (Convert.ToString(Session["user_type"]) == "C")
        {
            this.MasterPageFile = "~/circlemaster.master";
        }

        else if (Convert.ToString(Session["user_type"]) == "DBA")
        {
            this.MasterPageFile = "~/Copy of InnerMaster.master";
        }

        objclsCommFun = new clsCommonFunction((clsUser)Session["User"]);

    }


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                Cache[Page.Request.FilePath + "page_heading"] = "क्षेत्र निहाय खातेदारांची संख्या";

                objclsCommFun.funDeleteRecord(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata_main", "ccode='" + Convert.ToString(Session["ccode"]) + "'");

                objclsCommFun.funInsertValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".form7_khata_main", "", "select a.ccode,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, " +
             "  a.khata_no,a.fname,a.mname,a.lname,a.topan_name, c.khata_type, sum(a.total_area_h) as area  FROM " + Convert.ToString(Session["SchemaName"]) + ".form7_khata as a " +
             "  join " + Convert.ToString(Session["SchemaName"]) + ".form7_area as b " +
"on a.ccode=b.ccode and a.pin=b.pin and a.pin1=b.pin1 and a.pin2=b.pin2 and a.pin3=b.pin3 and a.pin4=b.pin4 " +
" and a.pin5=b.pin5 and a.pin6=b.pin6 and a.pin7=b.pin7 and a.pin8=b.pin8 " +
 "  join " + Convert.ToString(Session["SchemaName"]) + ".form7 as d " +
"on a.ccode=d.ccode and a.pin=d.pin and a.pin1=d.pin1 and a.pin2=d.pin2 and a.pin3=d.pin3 and a.pin4=d.pin4 " +
" and a.pin5=d.pin5 and a.pin6=d.pin6 and a.pin7=d.pin7 and a.pin8=d.pin8 " +
        "	   join " + Convert.ToString(Session["SchemaName"]) + ".holder_detail as c on a.ccode=c.ccode and a.khata_no=c.khata_no and a.fname=c.fname and a.mname=c.mname and a.lname=c.lname and a.topan_name=c.topan_name " +
" where b.ccode='"+Convert.ToString(Session["ccode"])+"' and b.na_area_h=0  and a.marked<>'Y' and d.khand_no<>'2' and c.khata_type::int between 1 and 6  group by a.ccode,a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8, " +
             "  a.khata_no,a.fname,a.mname,a.lname,a.topan_name, c.khata_type");
              

                DataSet dskhata_1 ;
                DataSet dskhata_2 ;
                DataSet dskhata_3 ;

                DataSet dskhata_total ;
                DataSet dskhata_duplicate ;
                DataSet dskhata_distinct_total ;
                


                dskhata_1 = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select count(*),sum(area), (case when khata_type in ('2','3','4','5','6') then "+
                 "'2' else khata_type end) new_khata_type "+
                 " from "+Convert.ToString(Session["SchemaName"])+".form7_khata_main where ccode='"+Convert.ToString(Session["ccode"])+"' and khata_type::int<=6 "+
                 " and khata_no in (select khata_no from (select khata_no,sum(area) as _area  from "+
                 Convert.ToString(Session["SchemaName"]) + ".form7_khata_main where ccode='" + Convert.ToString(Session["ccode"]) + "'  group by khata_no)as tmp  where _area>0 and _area<=0.1) group by new_khata_type order by new_khata_type ");

                dskhata_2 = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select count(*),sum(area), (case when khata_type in ('2','3','4','5','6') then " +
              "'2' else khata_type end) new_khata_type " +
              " from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_type::int<=6 " +
              " and khata_no in (select khata_no from (select khata_no,sum(area) as _area  from " +
              Convert.ToString(Session["SchemaName"]) + ".form7_khata_main where ccode='" + Convert.ToString(Session["ccode"]) + "'  group by khata_no)as tmp  where _area>0.1 and _area<=0.4) group by new_khata_type order by new_khata_type ");

                dskhata_3 = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select count(*),sum(area), (case when khata_type in ('2','3','4','5','6') then " +
              "'2' else khata_type end) new_khata_type " +
              " from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_type::int<=6 " +
              " and khata_no in (select khata_no from (select khata_no,sum(area) as _area  from " +
              Convert.ToString(Session["SchemaName"]) + ".form7_khata_main where ccode='" + Convert.ToString(Session["ccode"]) + "'  group by khata_no)as tmp  where _area>0.4) group by new_khata_type order by new_khata_type ");


                dskhata_total = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select count(ccode||fname||mname||lname||topan_name) from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main " +
                                "where ccode='" + Convert.ToString(Session["ccode"]) + "' and (ccode,khata_no) in (select ccode,khata_no from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main  where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_type::int between 1 and 6 ) ");


             //   dskhata_distinct_total = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select count(distinct ccode||fname||mname||lname||topan_name) from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main " +
                // "where ccode='" + Convert.ToString(Session["ccode"]) + "' and (ccode,khata_no) in (select ccode,khata_no from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main  where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_type::int between 1 and 6 ) ");

                dskhata_distinct_total = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select count(*) from (select count(ccode||fname||mname||lname||topan_name) from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main " +
"where ccode='" + Convert.ToString(Session["ccode"]) + "' and (ccode,khata_no) in (select ccode,khata_no from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main  where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_type::int between 1 and 6 ) group by ccode||fname||mname||lname||topan_name having count(ccode||fname||mname||lname||topan_name)=1) tmp"); 

                dskhata_duplicate = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "select count(*) from (select count(ccode||fname||mname||lname||topan_name) from  " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main " +
"where ccode='" + Convert.ToString(Session["ccode"]) + "' and (ccode,khata_no) in (select ccode,khata_no from " + Convert.ToString(Session["SchemaName"]) + ".form7_khata_main  where ccode='" + Convert.ToString(Session["ccode"]) + "' and khata_type::int between 1 and 6 ) group by ccode||fname||mname||lname||topan_name having count(ccode||fname||mname||lname||topan_name)>1) tmp"); 


                StringBuilder html = new StringBuilder();
                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<head>");
                html.Append("<title></title>");

                html.Append("<center>");
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr>");
                html.Append("<td  style='width: 100%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle;'><strong>");

                html.Append("<strong><span style='font-family: Sakal Marathi'>  गाव:</span></strong>");
                html.Append(Convert.ToString(Session["villagename"]));
                html.Append("</td>");
                html.Append("</tr>");

                html.Append("</table>");
                html.Append("</center>");
                //Table start.
              
                //Building the Header row.
                html.Append("<table border='1' style='width: 100%;' cellpadding='0' cellspacing='0'  bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                html.Append("<tr>");

                html.Append("<td style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("क्षेत्र");
                html.Append("</td>");

                html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("खाते प्रकार");
                html.Append("</td>");

                html.Append("<td style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("एकूण संख्या");
                html.Append("</td>");

                html.Append("<td  style='width: 15%;'>");
                html.Append("एकूण क्षेत्र");
                html.Append("</td>");

                html.Append("</tr>");



                if (dskhata_1 != null && dskhata_1.Tables[0].Rows.Count > 0)
                {

                    foreach (DataRow row in dskhata_1.Tables[0].Rows)
                    {
                        
                            html.Append("<tr>");

                            html.Append("<td style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                            html.Append("० पासून ०.२५ एकर");
                            html.Append("</td>");
                          
                            html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");

                            if (Convert.ToString(row["new_khata_type"]) == "1")
                            {
                                html.Append("वयक्तिक खातेदार");
                            }

                            if (Convert.ToString(row["new_khata_type"]) == "2")
                            {
                                html.Append("सामाईक खातेदार");
                            }
                            html.Append("</td>");

                            html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                            html.Append(row["count"]);
                            html.Append("</td>");

                            html.Append("<td  style='width: 15%;'>");
                            html.Append(row["sum"]);
                            html.Append("</td>");
                            html.Append("</tr>");
                      
                    }
                }
                else
                {
                        html.Append("<tr>");
                       
                        html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append("वयक्तिक खातेदार");
                        html.Append("</td>");
                        html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append("0");
                        html.Append("</td>");
                        html.Append("<td  style='width: 15%;'>");
                        html.Append("0");
                        html.Append("</td>");
                        html.Append("</tr>");


                        html.Append("<tr>");
                      
                        html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append("सामाईक खातेदार");
                        html.Append("</td>");
                        html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append("0");
                        html.Append("</td>");
                        html.Append("<td  style='width: 15%;'>");
                        html.Append("0");
                        html.Append("</td>");
                        html.Append("</tr>");

                      
                   
                }

                if (dskhata_2 != null && dskhata_2.Tables[0].Rows.Count > 0)
                {

                    foreach (DataRow row in dskhata_2.Tables[0].Rows)
                    {

                        html.Append("<tr>");

                        html.Append("<td style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append("०.२५ पासून ०.४० एकर");
                        html.Append("</td>");

                        html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");

                        if (Convert.ToString(row["new_khata_type"]) == "1")
                        {
                            html.Append("वयक्तिक खातेदार");
                        }

                        if (Convert.ToString(row["new_khata_type"]) == "2")
                        {
                            html.Append("सामाईक खातेदार");
                        }
                        html.Append("</td>");

                        html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(row["count"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 15%;'>");
                        html.Append(row["sum"]);
                        html.Append("</td>");
                        html.Append("</tr>");

                    }
                }
                else
                {
                    html.Append("<tr>");

                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("वयक्तिक खातेदार");
                    html.Append("</td>");
                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("0");
                    html.Append("</td>");
                    html.Append("<td  style='width: 15%;'>");
                    html.Append("0");
                    html.Append("</td>");
                    html.Append("</tr>");


                    html.Append("<tr>");

                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("सामाईक खातेदार");
                    html.Append("</td>");
                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("0");
                    html.Append("</td>");
                    html.Append("<td  style='width: 15%;'>");
                    html.Append("0");
                    html.Append("</td>");
                    html.Append("</tr>");



                }

                if (dskhata_3 != null && dskhata_3.Tables[0].Rows.Count > 0)
                {

                    foreach (DataRow row in dskhata_3.Tables[0].Rows)
                    {

                        html.Append("<tr>");

                        html.Append("<td style='width: 50%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append("०.४० एकर पेक्षा जास्त");
                        html.Append("</td>");

                        html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");

                        if (Convert.ToString(row["new_khata_type"]) == "1")
                        {
                            html.Append("वयक्तिक खातेदार");
                        }

                        if (Convert.ToString(row["new_khata_type"]) == "2")
                        {
                            html.Append("सामाईक खातेदार");
                        }
                        html.Append("</td>");

                        html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(row["count"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 15%;'>");
                        html.Append(row["sum"]);
                        html.Append("</td>");
                        html.Append("</tr>");

                    }
                }
                else
                {
                    html.Append("<tr>");

                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("वयक्तिक खातेदार");
                    html.Append("</td>");
                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("0");
                    html.Append("</td>");
                    html.Append("<td  style='width: 15%;'>");
                    html.Append("0");
                    html.Append("</td>");
                    html.Append("</tr>");


                    html.Append("<tr>");

                    html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("सामाईक खातेदार");
                    html.Append("</td>");
                    html.Append("<td  style='width: 15%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                    html.Append("0");
                    html.Append("</td>");
                    html.Append("<td  style='width: 15%;'>");
                    html.Append("0");
                    html.Append("</td>");
                    html.Append("</tr>");



                }

                html.Append("<tr>");
                html.Append("<td  style='width: 50%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:middle;'><strong>");
                html.Append("<strong><span style='font-family: Sakal Marathi'> एकच खाते असलेल्या नावांची संख्या   :  </span></strong>");
                if (dskhata_distinct_total != null && dskhata_distinct_total.Tables[0].Rows.Count > 0)
                {
                    html.Append("  " + Convert.ToString(dskhata_distinct_total.Tables[0].Rows[0][0]));
                }
                else
                {
                    html.Append("-");
                }
                html.Append("</td>");
                html.Append("</tr>");


                html.Append("<tr>");
                html.Append("<td  style='width: 50%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:middle;'><strong>");
                html.Append("<strong><span style='font-family: Sakal Marathi'> एकापेक्षा जास्त खाती असलेल्या नावांची संख्या   :  </span></strong>");
                if (dskhata_duplicate != null && dskhata_duplicate.Tables[0].Rows.Count > 0)
                {
                    html.Append("  " + Convert.ToString(dskhata_duplicate.Tables[0].Rows[0][0]));
                }
                else
                {
                    html.Append("-");
                }
                html.Append("</td>");
                html.Append("</tr>");


                html.Append("<tr>");
                html.Append("<td  style='width: 50%; height: 50px;font-family: Sakal Marathi; text-align: left;vertical-align:middle;'><strong>");
                html.Append("<strong><span style='font-family: Sakal Marathi'> एकूण खातेदाराची संख्या   :  </span></strong>");
                if (dskhata_total != null && dskhata_total.Tables[0].Rows.Count > 0)
                {
                    html.Append("  " + Convert.ToString(dskhata_total.Tables[0].Rows[0][0]));
                }
                else
                {
                    html.Append("-");
                }
                html.Append("</td>");
                html.Append("</tr>");

                //Table end.
                html.Append("</table>");

                //Append the HTML string to Label.
                Label1.Controls.Add(new Literal { Text = html.ToString() });

            }
        }
        catch (Exception ex)
        {
            ExceptionHandling excpt = new ExceptionHandling();
            if (Session["UserName"] != null)
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, Convert.ToString(Session["UserName"]), System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            else
                Session["Error"] = excpt.Setex(ex, Page.Request.FilePath, "Unknown", System.Reflection.MethodBase.GetCurrentMethod().Name + "#" + ex.TargetSite.Name + "#" + ex.StackTrace.Substring(ex.StackTrace.LastIndexOf(' ')), "", Request.Url.Authority, Convert.ToString(Session["ccode"]), Convert.ToString(Session["mut_no"]));
            string popupScript = "<script language='javascript'>alert('" + Convert.ToString(Session["Error"]) + "');</script>";
            ClientScript.RegisterStartupScript(GetType(), "PopupScript", popupScript);
        }
    }
}