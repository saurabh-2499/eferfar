using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
namespace Captcha
{
    /// <summary> 
    /// Summary description for CaptchaImage. 
    /// </summary> 
    public class CaptchaImage : IDisposable
    {
        // Public properties (all read-only). 
        public string Text
        {
            get { return this.m_text; }
        }
        public Bitmap Image
        {
            get { return this.m_image; }
        }
        public int Width
        {
            get { return this.m_width; }
        }
        public int Height
        {
            get { return this.m_height; }
        }

        // Internal properties. 
        private string m_text;
        private int m_width;
        private int m_height;
        private string familyName;
        private Bitmap m_image;

        // For generating random numbers. 
        private Random random = new Random();

        //' ==================================================================== 
        //' Initializes a new instance of the CaptchaImage class using the 
        //' specified text, width and height. 
        //' ==================================================================== 
        //Public Sub New(ByVal s As String, ByVal width As Integer, ByVal height As Integer) 
        // Me.m_text = s 
        // Me.SetDimensions(width, height) 
        // Me.GenerateImage() 
        //End Sub 

        // ==================================================================== 
        // Initializes a new instance of the CaptchaImage class using the 
        // specified text, width, height and font family. 
        // ==================================================================== 
        public CaptchaImage(string s, int width, int height, string familyName)
        {
            this.m_text = s;
            this.SetDimensions(width, height);
            this.SetFamilyName(familyName);
            this.GenerateImage();
        }
        ~CaptchaImage()
        {

            // ==================================================================== 
            // This member overrides Object.Finalize. 
            // ==================================================================== 
            Dispose(false);
        }

        // ==================================================================== 
        // Releases all resources used by this object. 
        // ==================================================================== 
        public void Dispose()
        {
            GC.SuppressFinalize(this);
            this.Dispose(true);
        }

        // ==================================================================== 
        // Custom Dispose method to clean up unmanaged resources. 
        // ==================================================================== 
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.m_image.Dispose();
            }
            // Dispose of the bitmap. 
        }

        // ==================================================================== 
        // Sets the image width and height. 
        // ==================================================================== 
        private void SetDimensions(int width, int height)
        {
            // Check the width and height. 
            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException("width", width, "Argument out of range, must be greater than zero.");
            }
            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException("height", height, "Argument out of range, must be greater than zero.");
            }
            this.m_width = width;
            this.m_height = height;
        }

        // ==================================================================== 
        // Sets the font used for the image text. 
        // ==================================================================== 
        private void SetFamilyName(string familyName)
        {
            // If the named font is not installed, default to a system font. 
            try
            {
                Font font = new Font(this.familyName, 12f);
                this.familyName = familyName;
                font.Dispose();
            }
            catch (Exception)
            {
                this.familyName = System.Drawing.FontFamily.GenericSerif.Name;
            }
        }

        // ==================================================================== 
        // Creates the bitmap image. 
        // ==================================================================== 
        private void GenerateImage()
        {
            // Create a new 32-bit bitmap image. 
            Bitmap bitmap = new Bitmap(this.m_width, this.m_height, PixelFormat.Format32bppArgb);

            // Create a graphics object for drawing. 
            Graphics g = Graphics.FromImage(bitmap);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, this.m_width, this.m_height);

            // Fill in the background. 
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.SmallConfetti, Color.LightGray, Color.White);
            g.FillRectangle(hatchBrush, rect);

            // Set up the text font. 
            SizeF size = default(SizeF);
            float fontSize = rect.Height + 1;
            Font font = default(Font);
            // Adjust the font size until the text fits within the image. 
            do
            {
                fontSize -= 1;
                font = new Font(this.familyName, fontSize, FontStyle.Bold);
                size = g.MeasureString(this.m_text, font);
            }
            while (size.Width > rect.Width);

            // Set up the text format. 
            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;

            // Create a path using the text and warp it randomly. 
            GraphicsPath path = new GraphicsPath();
            path.AddString(this.m_text, font.FontFamily, (int)font.Style, font.Size, rect, format);
            float v = 4f;
            PointF[] points = { new PointF(this.random.Next(rect.Width) / v, this.random.Next(rect.Height) / v), new PointF(rect.Width - this.random.Next(rect.Width) / v, this.random.Next(rect.Height) / v), new PointF(this.random.Next(rect.Width) / v, rect.Height - this.random.Next(rect.Height) / v), new PointF(rect.Width - this.random.Next(rect.Width) / v, rect.Height - this.random.Next(rect.Height) / v) };
            Matrix matrix = new Matrix();
            matrix.Translate(0f, 0f);
            path.Warp(points, rect, matrix, WarpMode.Perspective, 0f);

            // Draw the text. 
            hatchBrush = new HatchBrush(HatchStyle.LargeConfetti, Color.Black, Color.Black);
            g.FillPath(hatchBrush, path);

            // Add some random noise. 
            int m = Math.Max(rect.Width, rect.Height);
            for (int i = 0; i <= (int)(rect.Width * rect.Height / 30f) - 1; i++)
            {
                int x = this.random.Next(rect.Width);
                int y = this.random.Next(rect.Height);
                int w = this.random.Next(m / 50);
                int h = this.random.Next(m / 50);
                g.FillEllipse(hatchBrush, x, y, w, h);
            }

            // Clean up. 
            font.Dispose();
            hatchBrush.Dispose();
            g.Dispose();

            // Set the image. 
            this.m_image = bitmap;
        }
    }
} 

