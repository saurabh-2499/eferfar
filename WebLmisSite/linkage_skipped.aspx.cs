using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using System.Text;
using System.Data;

public partial class linkage_skipped : System.Web.UI.Page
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
                Cache[Page.Request.FilePath + "page_heading"] = "सहदुय्यम निबंधकाकडून स्किप केलेले दस्त";


                DataSet ds = new DataSet();

                ds = objclsCommFun.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), "SELECT  documentnumber,b.documentyear, reason, description,pins,name	FROM " + Convert.ToString(Session["SchemaName"]) + ".tblchk_skipeddocuments as a join  " + Convert.ToString(Session["SchemaName"]) + ".tblchk_propertydetails as b 	on a.uniquedocnumber=b.uniquedocnumber	join (select uniquedocnumber,string_agg(replace(pins,'-',''),', ') as pins,  string_agg(fname||' '||mname||' '||lname,', ') as name from		   " + Convert.ToString(Session["SchemaName"]) + ".tblchk_sellerdetails where  uniquedocnumber in (SELECT  uniquedocnumber	FROM  " + Convert.ToString(Session["SchemaName"]) + ".tblchk_skipeddocuments where ccode='" + Convert.ToString(Session["ccode"]) + "') group by uniquedocnumber) as c 	on a.uniquedocnumber=c.uniquedocnumber	 where a.ccode='" + Convert.ToString(Session["ccode"]) + "'");
                StringBuilder html = new StringBuilder();
                html.Append("<html xmlns='http://www.w3.org/1999/xhtml'>");
                html.Append("<head>");
                html.Append("<title></title>");

                html.Append("<center>");
                html.Append("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");

                html.Append("<tr>");
                html.Append("<td colspan='3'; style='width: 20%; height: 50px;font-family: Sakal Marathi; text-align: center;vertical-align:middle;'><strong>");

                html.Append("<strong><span style='font-family: Sakal Marathi'>  गाव:</span></strong>");
                html.Append(Convert.ToString(Session["villagename"]));
                html.Append("</td>");
                html.Append("</tr>");

                html.Append("</table>");
                html.Append("</center>");
                //Table start.

                //Building the Header row.
                html.Append("<table border='1'; style='width: 100%;'; cellpadding='0'; cellspacing='0';  bordercolorlight='#000000'; bordercolordark='#FFFFFF';>");
                html.Append("<tr>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("दस्त क्रमांक</strong>");
                html.Append("</td>");

                html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("दस्त वर्ष</strong> ");
                html.Append("</td>");

                html.Append("<td style='width: 35%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("दस्त स्किप केल्याचे कारण </strong>");
                html.Append("</td>");

                html.Append("<td style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("सर्वे क्रमांक </strong>");
                html.Append("</td>");

                html.Append("<td style='width: 25%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                html.Append("देणाऱ्यांची नावे </strong>");
                html.Append("</td>");


                html.Append("</td>");

                html.Append("</tr>");

                if (ds != null)
                {
                    //Building the Data rows.
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                       
                        html.Append("<tr>");
                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(dr["documentnumber"]);
                        html.Append("</td>");
                        html.Append("<td  style='width: 10%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(dr["documentyear"]);
                        html.Append("</td>");

                        html.Append("<td  style='width: 35%;font-family: Sakal Marathi;text-align:left;vertical-align:top;border-right: #000000 thin solid;'>");
                         html.Append(dr["reason"] + " : "+ dr["description"] );
                        html.Append("</td>");

                          html.Append("<td  style='width: 20%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                          html.Append(Convert.ToString(dr["pins"]).Replace(", ,","").TrimEnd(' ').TrimEnd(','));
                        html.Append("</td>");

                            html.Append("<td  style='width: 25%;font-family: Sakal Marathi;text-align:center;vertical-align:top;border-right: #000000 thin solid;'>");
                        html.Append(dr["name"]);
                        html.Append("</td>");
                        html.Append("</tr>");
                        html.Append("</table>");

                        html.Append("</td>");



                    }
                }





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