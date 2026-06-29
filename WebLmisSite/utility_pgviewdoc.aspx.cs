using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pgDocument : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string ext = Path.GetExtension(Convert.ToString(Session["viewdocpath"]));


        byte[] buffer = File.ReadAllBytes(Convert.ToString(Session["viewdocpath"]));

        foreach (KeyValuePair<string, string> ele2 in clsContentType.MIMETypesDictionary)
        {
             if(ele2.Key==ext.Replace(".",""))
             {
                 Response.ContentType = ele2.Value;
             }
        }



        Response.AddHeader("content-length", buffer.Length.ToString());
        Response.BinaryWrite(buffer);
        Response.Flush();
        Response.Close();
    }
}