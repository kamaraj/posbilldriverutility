using System;
using System.IO;
using System.Text;

namespace TvsRp3230PrinterTest
{
    public class PDFGenerator
    {
        public static string SaveReceiptAsTextFile(string receiptContent)
        {
            try
            {
                string outputDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts");
                Directory.CreateDirectory(outputDir);
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filename = Path.Combine(outputDir, $"Receipt_{timestamp}.txt");
                File.WriteAllText(filename, receiptContent, Encoding.UTF8);
                return filename;
            }
            catch { return null; }
        }

        public static string GenerateHTMLReceipt(string receiptContent)
        {
            var html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html><html><head><meta charset=\"UTF-8\"><title>Receipt</title><style>body { font-family: 'Courier New', monospace; margin: 20px; } pre { white-space: pre-wrap; word-wrap: break-word; } .receipt { border: 1px solid #000; padding: 20px; max-width: 400px; margin: auto; } @media print { body { margin: 0; } }</style></head><body><div class=\"receipt\"><pre>");
            html.Append(receiptContent);
            html.AppendLine("</pre></div></body></html>");
            return html.ToString();
        }

        public static string SaveReceiptAsHTML(string receiptContent)
        {
            try
            {
                string outputDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts");
                Directory.CreateDirectory(outputDir);
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filename = Path.Combine(outputDir, $"Receipt_{timestamp}.html");
                File.WriteAllText(filename, GenerateHTMLReceipt(receiptContent), Encoding.UTF8);
                return filename;
            }
            catch { return null; }
        }

        public static bool PrintToPDF(string receiptContent, string outputPath = null)
        {
            try
            {
                string result = PdfPosBillGenerator.SaveReceiptAsPdf(receiptContent, outputPath);
                return !string.IsNullOrEmpty(result);
            }
            catch { return false; }
        }

        public static string GetReceiptsFolderPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts");
        }
    }
}
