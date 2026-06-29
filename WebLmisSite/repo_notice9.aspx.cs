using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NIC.WebLMISLibrary;
using Npgsql;
using System.Text;
using System.Data;
using System.Data.Common;

public partial class repo_notice9 : System.Web.UI.Page
{
    clsCommonFunction obj;
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
     
        obj = new clsCommonFunction((clsUser)Session["User"]);       
    }

    protected void btnImgNotice_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("notice_pgsellerDate.aspx?notice_issue_date=false", false);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
             string pincase = "rtrim(((CASE WHEN pin<>'' THEN cast(pin as text)|| '/' WHEN pin='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin1<>'' THEN cast(pin1 as text)|| '/' WHEN pin1='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin2<>'' THEN cast(pin2 as text)|| '/' WHEN pin2='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin3<>'' THEN cast(pin3 as text)|| '/' WHEN pin3='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin4<>'' THEN cast(pin4 as text)|| '/' WHEN pin4='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin5<>'' THEN cast(pin5 as text)|| '/' WHEN pin5='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin6<>'' THEN cast(pin6 as text)|| '/' WHEN pin6='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin7<>'' THEN cast(pin7 as text)|| '/' WHEN pin7='' THEN '' END)  ||";
            pincase += "(CASE WHEN pin8<>'' THEN cast(pin8 as text)|| '/' WHEN pin8='' THEN '' END)),'/')";

            string deal = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "distinct deal_text,length(deal_text) as len", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + "", "len desc limit 1");
            string pins = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_kharedi", "string_agg(" + pincase + ",', ')", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + "", "");
            DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".new_notice_names", "distinct firstname, middlename, surname, address, pincode", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + "", "");

       //     ////23012026 notice generation code 
       //     ////server
       //     DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".new_notice_names", "distinct firstname, middlename, surname, address, pincode", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + " and  TRIM( firstname || ' ' || COALESCE(middlename || ' ', '') ||  surname) not in (select * from dblink( 'dbname=linkgedb_emuroll user=emutation_admin  password=nlrmpemut$234 host=10.10.248.153 port=6432','SELECT receiver_name_marathi_eferfar FROM rcis_uni.post_notice_eferfar where ccode_eferfar=''" + Convert.ToString(Session["ccode"]) + "'' and mut_no_eferfar=" + Convert.ToString(Session["notice_mutno"]) + " ') AS b(receiver_name_marathi_eferfar TEXT ) ) ", "");
       //     ////local

       ////    DataSet ds = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".new_notice_names", "distinct firstname, middlename, surname, address, pincode", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + " and  TRIM( firstname || ' ' || COALESCE(middlename || ' ', '') ||  surname) not in (select * from dblink( 'dbname=LinkageDB user=postgres password=postgres host=10.153.8.75 port=5432','SELECT receiver_name_marathi_eferfar FROM rcis_uni.post_notice_eferfar where ccode_eferfar=''" + Convert.ToString(Session["ccode"]) + "'' and mut_no_eferfar=" + Convert.ToString(Session["notice_mutno"]) + " ') AS b(receiver_name_marathi_eferfar TEXT ) ) ", "");


            string talathi_id = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mutregister", "distinct talathi_id", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + "", "");
           
           
            string[] array1;
            string newstr = "";
            if (!Page.IsPostBack)
            {
                if (deal != null)
                {
                    array1 = deal.Replace("#", "\n").Replace("@", "").Replace("&nbsp;", "").ToString().Split('\n');
                        for (int j = 0; j < array1.Length; j++)
                        {
                            newstr += array1[j] + "<br />&nbsp;";
                        }
                        // array2 = newstr.Split(new Char[] { '-', '-' });
                        deal = newstr;                       
                       
                    Response.Write("<body>");
                    Response.Write("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");

                    Response.Write("<thead>");

                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;नमुना ९</b></td><br /> </font></tr>");
                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;[ नियम १४ व २४ पहा ]</b></td><br /> </font></tr>");
                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'><b>&nbsp;महाराष्ट्र जमीन  महसुल अधिनियम, १९६६ यांच्या कलम १५० ( २ ) अन्वये सूचना </b></td><br /> </font></tr>");

                    Response.Write("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    Response.Write("<td width='50%' valign='top'>");
                    Response.Write("<p align='left'><font size='2' face='Sakal Marathi Normal'>&nbsp;ज्याअर्थी <b>तालुका :- </b> &nbsp;" + Convert.ToString(Session["TalukaName"]) + "</font></td>");
                    Response.Write("<td width='50%' valign='top' align='right'><font size='2' face='Sakal Marathi Normal' ><b>&nbsp; गाव :- &nbsp;</b>" + Convert.ToString(Session["villagename"]) + "</font></td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");
                    Response.Write("<br/>");

                    Response.Write("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    Response.Write("<td width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;गावच्या फेरफाराच्या नोंदवहीत खाली विनिर्दिष्ट केल्याप्रमाणे जमिनीतील अधिकारांच्या संपादनासंबंधी नोंद करण्यात आली आहे &nbsp;</font></td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");

                    Response.Write("</thead>");
                    Response.Write("<tbody>");

                    Response.Write("<table border='1' cellpadding='0' cellspacing='0' width='100%' bordercolorlight='#000000' bordercolordark='#FFFFFF'>");
                    Response.Write("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
                    Response.Write("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;&nbsp;फेरफाराच्या नोंदवहीतील नोंदीचा <br />&nbsp;&nbsp;अनुक्रमांक किंवा तारीख </b> </font></td>");
                    Response.Write("<td width='70%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;संपादन केलेल्या अधिकाराचे स्वरुप</b> </font></td>");



                    string gutwari = "";
                    DataBaseHandler dbHandler1 = new DataBaseHandler((clsUser)Session["User"]);
                    string commandTextremark = "select gutwari from " + Session["SchemaName"] + ".m_village_census where  ccode='" + Convert.ToString(Session["ccode"]) + "'";
                    DbCommand dbCmdremark = dbHandler1.SetCommandText(commandTextremark, CommandType.Text);
                    gutwari = dbHandler1.ExecuteScalarstring(dbCmdremark);
                    if (gutwari != "" && gutwari == "Y")
                    {
                        Response.Write("<td width='10%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;ज्यातील अधिकार संपादन करण्यात आले आहे ते गट क्रमांक </b> </font></td>");

                    }
                    else
                    {
                        Response.Write("<td width='10%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;ज्यातील अधिकार संपादन करण्यात आले आहे ते भुमापन व उपविभाग क्रमांक </b> </font></td>");

                    }


                    // Response.Write("<td width='20%' valign='top' align='center'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;ज्यातील अधिकार संपादन करण्यात आले आहे ते भुमापन क्रमांक किंवा उपविभाग क्रमांक </b> </font></td>");
                    Response.Write("</tr>");
                    Response.Write("<tr width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'> </font>");
                    Response.Write("<td width='10%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>&nbsp;" + Convert.ToString(Session["notice_mutno"]) + " &nbsp;&nbsp;</font></td>");
                    Response.Write("<td width='70%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'>&nbsp;" + deal.Replace("@", "").Replace("&nbsp;", "") + " &nbsp;</font></td>");
                    Response.Write("<td width='20%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal'><b>&nbsp;</b>" + pins + "&nbsp;</font></td>");
                    Response.Write("</tr>");
                    Response.Write("<br />");
                    Response.Write("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    Response.Write("<td width='100%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;आणि ज्याअर्थी , तुमचा उक्त फेरफारात हितसंबंध आहे असे अधिकार अभिलेखावरुन / फेरफाराच्या नोंदवहीवरुन मला वाटते ; आणि ज्याअर्थी उक्त फेरफारात तुमचा हितसंबंध आहे असे मानण्यास मला संयुक्तिक कारण आहे. &nbsp;<br /> त्याअर्थी  आता मी,&nbsp;" + Convert.ToString(Session["fullname"]).Trim() + " <br /> ज्या ठिकाणी उपरोक्त जमीन आहे त्या गावाचा ग्राम महसूल अधिकारी  याव्दारे , उक्त फेरफाराच्या नोंदी संबंधी तुम्हांस सूचना देत आहे व ही सूचना मिळाल्यापासून पंधरा दिवसांच्या आत , उक्त नोंदीसंबंधी तुमची हरकत कोणतीही असल्यास , ती तोंडी किंवा लेखी पाठविण्यास तुम्हांस फर्मावित आहे. ग्राम महसूल अधिकारी<b> " + Convert.ToString(Session["villagename"]) + "</b> यांच्याकडे  उक्त पंधरा दिवसांच्या मुदतीत कोणतीही हरकत त्यांचेकडे न मिळाल्यास , उक्त नोंदीस तुमची संमती आहे , असे गृहीत धरले जाईल , कृपया याची नोंद घ्यावी . </font></td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");

                    Response.Write("<br />");
                    Response.Write("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");


                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    Response.Write("<td width='50%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>ठिकाण :&nbsp;&nbsp;</b>" + Convert.ToString(Session["villagename"]) + "</font></td>");
                    Response.Write("</tr>");



                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    Response.Write("<td width='50%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>दिनांक :&nbsp;&nbsp;</b>");
                    try
                    {

                        Response.Write(NoticeDate());
                    }
                    catch (Exception ex)
                    {
                        StringBuilder sb = new StringBuilder();
                        Response.Clear();
                        sb.Append("<body>");
                        sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                        sb.Append("<thead>");
                        sb.Append("<tr width='100%' valign='top' align='center'><td><font size='5' face='Sakal Marathi Normal'><b>&nbsp; सदर अहवाल नेटवर्क अडथळा / काही तांत्रिक कारणामुळे दाखवला जाऊ शकत नाही, कृपया, पुन्हा नोटीस तयार करा.</b></td><br /> </font></tr>");
                        sb.Append("</thead>");
                        sb.Append("<tbody>");
                        Response.Write(sb.ToString());
                        return;
                    }

                    Response.Write("</font></td>");
                    Response.Write("<td width='50%' valign='top' align='right'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>ग्राम महसूल अधिकारी ( सही व शिक्का )</b></font></td>");
                    Response.Write("</tr>");
                    Response.Write("</table>");

                    Response.Write("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                    Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                    Response.Write("<td width='33%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>नाव </b> </font></td>");
                    Response.Write("<td width='33%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>पत्ता&nbsp;</b><br /> </font></td>");
                    Response.Write("<td width='34%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;<b>सही</b></font></td>");
                    Response.Write("</tr>");
                    Response.Write("<br />");
                    Response.Write("<br />");
                    if (ds != null)
                    {
                        foreach (DataRow dr1 in ds.Tables[0].Rows)
                        {
                            Response.Write("<tr width='100%' valign='top' align='center'><td><font size='2' face='Sakal Marathi Normal'>");
                            Response.Write("<td width='33%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;" + dr1["firstname"].ToString() + "&nbsp;&nbsp" + dr1["middlename"].ToString() + "&nbsp;&nbsp" + dr1["surname"].ToString() + " </font></td>");
                            Response.Write("<td width='33%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;&nbsp;" + dr1["address"] + "<br /> </font></td>");
                            Response.Write("<td width='34%' valign='top' align='left'><font size='2' face='Sakal Marathi Normal' >&nbsp;</font></td>");
                            Response.Write("</tr>");
                        }
                    }

                    Response.Write("</table>");

                    Response.Write("</tbody>");
                    Response.Write("</table>");
                    Response.Write("<body>");

                    obj.funUpdateValue(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".new_notice_names", "statusflag='0'", "ccode='" + Convert.ToString(Session["ccode"]) + "' and statusflag<>'0' and mut_no=" + Convert.ToString(Session["notice_mutno"]));
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    Response.Clear();
                    sb.Append("<body>");
                    sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
                    sb.Append("<thead>");
                    sb.Append("<tr width='100%' valign='top' align='center'><td><font size='10' face='Sakal Marathi Normal'><b>&nbsp; सदर अहवाल नेटवर्क अडथळा / काही तांत्रिक कारणामुळे दाखवला जाऊ शकत नाही, कृपया थोड्या वेळाने प्रयत्न करा.</b></td><br /> </font></tr>");
                    sb.Append("</thead>");
                    sb.Append("<tbody>");
                    Response.Write(sb.ToString());
                }
            }
        }
        catch(Exception ex)
        {
            StringBuilder sb = new StringBuilder();
            Response.Clear();
            sb.Append("<body>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
            sb.Append("<thead>");
            sb.Append("<tr width='100%' valign='top' align='center'><td><font size='10' face='Sakal Marathi Normal'><b>&nbsp; सदर अहवाल नेटवर्क अडथळा / काही तांत्रिक कारणामुळे दाखवला जाऊ शकत नाही, कृपया थोड्या वेळाने प्रयत्न करा.</b></td><br /> </font></tr>");
            sb.Append("</thead>");
            sb.Append("<tbody>");
            Response.Write(sb.ToString());
        }
    }
    public string NoticeDate()
    {

        string Date = obj.funReturnSingleValue(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"] + ".mutregister", "case when mut_date>'2017-02-18' then notice_inti_date else mut_date end", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]), "");

        if (Date == "")
        {
            int cnt = obj.funReturnSingleValueInt(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"] + ".mut_deal", "count(*)", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + " and deal_text<>''", "");
            if (cnt != 0)
            {
                obj.funUpdateValueSevarthID(Convert.ToString(Session["DataBaseName"]), Session["SchemaName"] + ".mutregister", "notice_inti_date=now()", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + " and  mut_status_code=1 and notice_inti_date is null  and mut_no in (select mut_no from " + (string)Session["SchemaName"] + ".mut_deal where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + ")   and mut_no in (select mut_no from " + (string)Session["SchemaName"] + ".new_notice_names where ccode='" + (string)Session["ccode"] + "' and mut_no=" + Convert.ToString(Session["notice_mutno"]) + ")", Convert.ToString(Session["UserName"]));
            }
            return System.DateTime.Now.ToString("dd/MM/yyyy");
        }
        else
        {
            return Convert.ToDateTime(Date).ToString("dd/MM/yyyy");
        }

    }
}