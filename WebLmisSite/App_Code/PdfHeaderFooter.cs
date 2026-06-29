using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using iTextSharp.text.pdf;
using iTextSharp.text;
using iTextSharp.tool.xml;
using iTextSharp.tool.xml.pipeline.html;
using iTextSharp.tool.xml.html;
using iTextSharp.tool.xml.pipeline.css;
using iTextSharp.tool.xml.pipeline.end;
using iTextSharp.tool.xml.parser;
/// <summary>
/// Summary description for PdfHeaderFooter
/// </summary>
public class PdfHeaderFooter : PdfPageEventHelper
{
    private string unique_id = "";
    private string fontpath = "";
    public PdfHeaderFooter(string uniqueid, string title)
    {
        //
        // TODO: Add constructor logic here
        //
        unique_id = "Unique Id :" + uniqueid;
        Title = title;
        fontpath = System.Configuration.ConfigurationManager.AppSettings["sakalFont"];

    }
    public string Title { get; set; }
    PdfTemplate total;
    public override void OnOpenDocument(PdfWriter writer, Document document)
    {
        total = writer.DirectContent.CreateTemplate(50, 50);
    }
    public override void OnEndPage(PdfWriter writer, Document document)
    {
        // Add header
        PdfContentByte cb = writer.DirectContent;
        cb.BeginText();

        
        // BaseFont bfMarathi = BaseFont.CreateFont("C:\\Users\\Lenovo\\AppData\\Local\\Microsoft\\Windows\\Fonts\\SakalMarathiNormal_Ship.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
        // BaseFont bfMarathi = BaseFont.CreateFont("C:\\Users\\Lenovo\\AppData\\Local\\Microsoft\\Windows\\Fonts\\SakalMarathiNormal_Ship.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);


       // BaseFont bfMarathi = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
        //C:\Users\eferf\AppData\Local\Microsoft\Windows\Fonts
        BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        cb.SetFontAndSize(bf, 12);

       // cb.SetFontAndSize(bfMarathi, 12);
        // Center header title
        cb.ShowTextAligned(Element.ALIGN_CENTER, Title,
            (document.PageSize.Left + document.PageSize.Right) / 2,
            document.PageSize.Top - 20, 0);
        cb.EndText();

        // Get the current page number
        int pageNumber = writer.PageNumber;

        //string marathiPageNumber = ConvertToMarathiNumerals(pageNumber);
        // Footer text format: Unique ID and Page X/Y
        string uniqueId = unique_id; // Dynamic unique ID
        float footerYPosition = document.BottomMargin / 2; // Footer position

        // Add Unique ID on the left side of the footer
        ColumnText.ShowTextAligned(cb, Element.ALIGN_RIGHT,
            new Phrase(uniqueId, new Font(bf, 8)),
            ((document.PageSize.Right - document.RightMargin) - 50), // Start at the left margin
            (footerYPosition), 0);

        // Add Page X/Y in the center
        string footerText = String.Format("Page {0} Out Of ", pageNumber);
        ColumnText.ShowTextAligned(cb, Element.ALIGN_CENTER,
            new Phrase(footerText, new Font(bf, 8)),
            (document.PageSize.Left + document.PageSize.Right) / 2,
            footerYPosition, 0);

        // Reserve space for the total page count (if required)
        if (total != null)
        {
            cb.AddTemplate(total,
                (document.PageSize.Left + document.PageSize.Right) / 2 + 20,
                footerYPosition);
        }
    }
    private string ConvertToMarathiNumerals(int number)
    {
        string[] marathiDigits = { "०", "१", "२", "३", "४", "५", "६", "७", "८", "९" };
        string numberString = number.ToString();
        string marathiNumber = string.Empty;

        foreach (char digit in numberString)
        {
            if (char.IsDigit(digit))
            {
                marathiNumber += marathiDigits[digit - '0'];
            }
            else
            {
                marathiNumber += digit; // Retain any non-numeric characters
            }
        }

        return marathiNumber;
    }
    //public override void OnEndPage(PdfWriter writer, Document document)
    //{
    //    //Add header
    //    PdfContentByte cb = writer.DirectContent;
    //    cb.BeginText();
    //    BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
    //    cb.SetFontAndSize(bf, 12);

    //    // Center header title
    //    cb.ShowTextAligned(Element.ALIGN_CENTER, Title, (document.PageSize.Left + document.PageSize.Right) / 2, document.PageSize.Top - 20, 0);
    //    cb.EndText();

    //    //        // Add footer with page number
    //    //        cb.BeginText();
    //    //        cb.SetFontAndSize(bf, 10);
    //    //        string footerText = String.Format("Page {0}", writer.PageNumber);
    //    //float x = (document.PageSize.Left + document.PageSize.Right) / 2;
    //    //float y = document.PageSize.GetBottom(30);
    //    //cb.ShowTextAligned(Element.ALIGN_CENTER, footerText, x, y, 0);
    //    //        //cb.ShowTextAligned(Element.ALIGN_CENTER, $"Page {writer.PageNumber}", (document.PageSize.Left + document.PageSize.Right) / 2, document.PageSize.GetBottom(30), 0);
    //    //        cb.EndText();


    //    // PdfContentByte cb = writer.DirectContent;
    //    int pageNumber = writer.PageNumber;

    //    // Footer text format: Page X/Y
    //    //string footerText = String.Format("Page {0}", writer.PageNumber)+"/";
    //    //float textBase = document.BottomMargin / 2;


    //    string footerText = String.Format("Page {0} Out Of", pageNumber);
    //    float textBase = document.BottomMargin / 2;
    //    // Footer alignment and positioning
    //    ColumnText.ShowTextAligned(cb, Element.ALIGN_CENTER,
    //        new Phrase(footerText, FontFactory.GetFont(FontFactory.HELVETICA, 8)),
    //        (document.Left + document.Right) / 2, textBase, 0);

    //    // Reserve space for total page count (Y)
    //    cb.AddTemplate(total, (document.Left + document.Right) / 2 + 30, textBase);
    //}
    public override void OnCloseDocument(PdfWriter writer, Document document)
    {
        // Update the total page count (Y) in the footer

      //BaseFont bfMarathi = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

        // Begin writing text with Marathi font
        //  total.BeginText();
        total.SetTextMatrix(0, 0);

        // Convert total page count to Marathi numerals
     // string marathiPageCount = ConvertToMarathiNumerals(writer.PageNumber);
        BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        //    cb.SetFontAndSize(bf, 12);
        total.BeginText();
        total.SetFontAndSize(bf, 8);
       // total.SetFontAndSize(bfMarathi, 8); // Use Sakal Marathi font with size 8
        total.SetTextMatrix(12, 0);
        total.ShowText(writer.PageNumber.ToString());
        total.EndText();
    }
}