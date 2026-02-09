using System;
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Drawing;

namespace TvsRp3230PrinterTest
{
    public static class PdfPosBillGenerator
    {
    public static string SaveReceiptAsPdf(string receiptText, string fileName = null)
    {
        try
        {
            string pdfPath;
            if (!string.IsNullOrEmpty(fileName) && Path.IsPathRooted(fileName))
            {
                pdfPath = fileName;
                string folder = Path.GetDirectoryName(pdfPath);
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
            }
            else
            {
                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string pdfFile = fileName ?? $"Receipt_{timestamp}.pdf";
                pdfPath = Path.Combine(folder, pdfFile);
            }

            // Register System.Text.EncodingProvider for CodePages if needed (for PdfSharp on .NET Core/.NET 5+)
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (PdfDocument document = new PdfDocument())
            {
                document.Info.Title = "POS Receipt";
                PdfPage page = document.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(page);
                
                // Use a standard monospaced font - Regular is default
                XFont font = new XFont("Courier", 10); 

                double y = 40;
                double lineHeight = font.GetHeight();
                
                // Split by newline characters to handle both \r\n and \n
                string[] lines = receiptText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

                foreach (string line in lines)
                {
                    // Check if we need a new page
                    if (y + lineHeight > page.Height - XUnit.FromPoint(40))
                    {
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        y = 40;
                    }

                    gfx.DrawString(line, font, XBrushes.Black, new XRect(XUnit.FromPoint(40), XUnit.FromPoint(y), page.Width - XUnit.FromPoint(80), XUnit.FromPoint(lineHeight)), XStringFormats.TopLeft);
                    y += lineHeight + 2;
                }

                document.Save(pdfPath);
            }
            return pdfPath;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error generating PDF: {ex.Message}");
            return null;
        }
    }
    }
}
