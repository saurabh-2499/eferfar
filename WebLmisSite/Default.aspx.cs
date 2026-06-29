using iTextSharp.text;
using iTextSharp.text.pdf;
using NIC.WebLMISLibrary;
using Npgsql;
using System;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

public partial class _Default : System.Web.UI.Page
{
   
    clsCommonFunction objclscommonfun,obj;
   
    protected void page_Init(object sender, EventArgs e)
    {
        base.OnPreInit(e);
        objclscommonfun = new clsCommonFunction((clsUser)Session["User"]);
        obj = new clsCommonFunction((clsUser)Session["User"]);
    }
   
    protected void Page_Load(object sender, EventArgs e)
    {
        string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(Session["DataBaseName"])].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);
        using (DbConnection connection = new NpgsqlConnection(_connectionString))
        {
            connection.Open();
            using (DbTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    DbCommand dbCmd4;
                    using (dbCmd4 = connection.CreateCommand())
                    {
                                objclscommonfun.funInserSingleValueSevarthID((string)Session["DatabaseName"], (string)Session["SchemaName"] + ".test", "id,name", "1,'xyz'", Convert.ToString(Session["UserName"]), ref dbCmd4);

                                DataTable dtMutNo = obj.funReturnDataTable(Convert.ToString(Session["SchemaName"]) + ".test", "*", "1=1", "", ref dbCmd4);
                       
                        
                            transaction.Rollback();
                       
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return;
                }
            }
            connection.Close();
        }
        //Tiff to PDF conversion code
        //string Source = @"C:\Users\Admin\Downloads\147-633-2024.tif";
        //string DestPath = @"C:\Users\Admin\Downloads\147-633-2024.pdf";
        //byte[] bt = File.ReadAllBytes(Source);
        //MemoryStream ms = new MemoryStream(bt);
        //Document doc = new Document(PageSize.A4, 0, 0, 0, 0);
        //PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(DestPath, FileMode.Create));
        //Bitmap bmp = new Bitmap(ms);
        //int pages = bmp.GetFrameCount(FrameDimension.Page);
        //doc.Open();
        //PdfContentByte cb = writer.DirectContent;
        //for (int i = 0; i < pages; i++)
        //{
        //    bmp.SelectActiveFrame(FrameDimension.Page, i);
        //    iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(bmp, ImageFormat.Bmp);

        //    img.ScalePercent(57.0F / img.DpiX * 100);
        //    img.SetAbsolutePosition(10, 50);
        //    cb.AddImage(img);
        //    doc.NewPage();
        //}
        //doc.Close();


        //HTML to image conversion code
        //var webBrowser = new WebBrowser();
        //Bitmap m_Bitmap = new Bitmap(400, 600);
        //PointF point = new PointF(0, 0);
        //SizeF maxSize = new System.Drawing.SizeF(500, 500);
        //HtmlRender.Render(Graphics.FromImage(m_Bitmap),
        //                                        "<html><body><p>This is some html code</p>"
        //                                        + "<p>This is another html line</p></body>",
        //                                         point, maxSize);

      //  m_Bitmap.Save(@"C:\Test.png", ImageFormat.Png);

       
    }
}