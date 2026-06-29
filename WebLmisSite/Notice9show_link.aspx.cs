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

public partial class Notice9show_link : System.Web.UI.Page
{

    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
        HttpContext.Current.Response.Cache.SetValidUntilExpires(false);
        HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
       HttpContext.Current.Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
        HttpContext.Current.Response.Cache.SetNoStore();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        hdfMutno.Value = Convert.ToString(Session["MutationDetail"]).Split('#')[0];
        try
        {
            if (Session["srodocno"] != null && Session["srodocyear"] != null)
            {
                string path = "C:\\MAHARASHTRA\\";
                path += Session["DistCode"] + "\\";// +@"";
                path += Session["tehsilcode"] + "\\";// +@"";
                //path += "NoticeIX\\" + @"" + (gvsronotice.SelectedRow.Cells[1].Text).Trim().Replace('-', '_').ToString();
                path += "NoticeIX\\" + Convert.ToString(Session["srodocno"]) + "_" + Convert.ToString(Session["srodocyear"]) + "_" + hdfMutno.Value.ToString() + ".pdf";    //(gvsronotice.SelectedRow.Cells[1].Text).Trim().Replace('-', '_').ToString();
                Session["path"] = path;

                lblmessage.Text = "";
                if (Session["path"] != null)
                {
                    //string path = Convert.ToString(Session["path"]);
                    System.IO.FileInfo file = new System.IO.FileInfo(path);
                    if (file.Exists)
                    {
                        Response.Clear();
                        Response.ClearContent();
                        Response.AddHeader("Content-Length", file.Length.ToString());
                        Response.ContentType = "application/pdf";// '"application/msword" '"application/msword";
                        Response.WriteFile(path);
                        //Response.Flush();
                        //Response.End();
                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                    }

                    else
                    {
                        lblmessage.Text = "File Not Found!!!";

                    }
                }
                else
                {
                    lblmessage.Text = " Check the path of pdf file!!";
                }
            }

        }

        catch (Exception ex)
        {
            lblmessage.Text = ex.Message.ToString();

        }
    }
}
