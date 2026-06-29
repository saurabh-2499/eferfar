using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;


    public partial class frm_attachments : System.Web.UI.Page
    {
        byte[] file;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //byte[][] files = (byte[][])Session["files"];
                //DataTable dt = new DataTable();
                //dt.Columns.Add("index");
                //dt.Columns.Add("file");
                //dt.Columns["file"].DataType = typeof(byte[]);
                //for (int j = 0; j < files.Length; j++)
                //{
                //    DataRow dr = dt.NewRow();
                //    dr["index"] = j;
                //    dr["file"] = files[j];
                //    dt.Rows.Add(dr);
                //}
                //if (dt != null)
                //{

                //    gdvWarasNames.DataSource = dt;
                //    gdvWarasNames.DataBind();

                //}
                //Session["dt"] = dt;

                DataSet dtFiles = new DataSet();
                dtFiles = (DataSet)Session["files"];
                if (dtFiles != null)
                {

                    gdvWarasNames.DataSource = dtFiles;
                    gdvWarasNames.DataBind();

                }
                Session["dtFiles"] = dtFiles;
            }
        }

        protected void gdvWarasNames_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            //GridViewRow row = gdvWarasNames.SelectedRow;
            //int rindex = gdvWarasNames.SelectedRow.RowIndex;
            //DataTable dts = (DataTable)Session["dt"];
            //foreach (DataRow dr in dts.Select("index = '" + rindex + "'"))
            //{
            //    file = (byte[])dr["file"];
            //    string mimeType = "application/pdf";

            //    Response.Buffer = true;
            //    Response.Clear();
            //    Response.ClearContent();    // Add this line
            //    Response.ClearHeaders();    // Add this line
            //    Response.ContentType = mimeType;
            //    Response.AddHeader("content-disposition", "inline; filename=Application_" + rindex + ".pdf");
            //    Response.BinaryWrite(file);
            //    Response.Flush();

            //new 28.8.18
             //int rindex = Convert.ToInt32(e.CommandArgument);
            int rindex = gdvWarasNames.SelectedRow.RowIndex;


            DataSet dts = (DataSet)Session["dtFiles"];
                       // file = (byte[])dr["file"];
                file = (byte[])dts.Tables[0].Rows[rindex]["file"];
                        string mimeType = "application/octet-stream";
                        Response.Buffer = true;
                        Response.Clear();
                        Response.ClearContent();    // Add this line
                        Response.ClearHeaders();    // Add this line
                        Response.ContentType = mimeType;
                        Response.AddHeader("content-disposition", "inline; filename=Application_" + Convert.ToString(dts.Tables[0].Rows[rindex]["अपलोडेड फाईलचे नाव"]) + ".pdf");
                        Response.BinaryWrite(file);
                        Response.Flush();
            }
          
        }
      
    


