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
using System.IO;
using System.Data.Common;
using System.Text.RegularExpressions;
using NIC.WebLMISLibrary;
using Npgsql;
using System.Text;

public partial class pgAreaChangeMutationOrder : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try { 
        clsCommonFunction obj = new clsCommonFunction((clsUser)Session["User"]);
        DataSet dsdeal = obj.funReturnDataSet(Convert.ToString(Session["DataBaseName"]), Convert.ToString(Session["SchemaName"]) + ".mut_deal", "distinct deal_text_original", "ccode='" + Convert.ToString(Session["ccode"]) + "' and mut_no=" + Convert.ToString(Session["mut_no"]) + "", "");
        if (dsdeal.Tables[0].Rows.Count > 0 && dsdeal.Tables[0].Rows[0][0].ToString()!="")
        {
            Response.Write("<div style='margin-top:50px; width:800px;border:thick solid #000000'>");
            Response.Write(dsdeal.Tables[0].Rows[0][0].ToString());
            Response.Write("</div>");
        }
        else
        {
            StringBuilder sb = new StringBuilder();
            Response.Clear();
            sb.Append("<body>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
            sb.Append("<thead>");
            sb.Append("<tr width='100%' valign='top' align='center'><td><font size='5' face='Sakal Marathi Normal'><b>&nbsp; सदर अहवाल नेटवर्क अडथळा / काही तांत्रिक कारणामुळे दाखवला जाऊ शकत नाही.</b></td><br /> </font></tr>");
            sb.Append("</thead>");
            sb.Append("<tbody>");
            Response.Write(sb.ToString());
            return;
        }
        }
        catch
        {
            StringBuilder sb = new StringBuilder();
            Response.Clear();
            sb.Append("<body>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'>");
            sb.Append("<thead>");
            sb.Append("<tr width='100%' valign='top' align='center'><td><font size='5' face='Sakal Marathi Normal'><b>&nbsp; सदर अहवाल नेटवर्क अडथळा / काही तांत्रिक कारणामुळे दाखवला जाऊ शकत नाही.</b></td><br /> </font></tr>");
            sb.Append("</thead>");
            sb.Append("<tbody>");
            Response.Write(sb.ToString());
            return;
        }

    }
}