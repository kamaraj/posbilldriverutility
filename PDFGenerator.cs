using System;
using System.IO;
using System.Text;

/// <summary>
/// Generates PDF files from receipt content
/// Uses iText7 library for PDF generation
/// </summary>
public class PDFGenerator
{
    /// <summary>
    /// Save receipt content as a text file (can be converted to PDF)
    /// </summary>
    public static string SaveReceiptAsTextFile(string receiptContent)
    {
        try
        {
            // Create output directory if it doesn't exist
            string outputDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts");
            Directory.CreateDirectory(outputDir);

            // Generate filename with timestamp
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string filename = Path.Combine(outputDir, $"Receipt_{timestamp}.txt");

            // Save content to file
            File.WriteAllText(filename, receiptContent, Encoding.UTF8);

            Console.WriteLine($"✅ Receipt saved to: {filename}");
            return filename;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error saving receipt: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Generate a simple HTML version of the receipt (can be opened in browser and printed to PDF)
    /// </summary>
    public static string GenerateHTMLReceipt(string receiptContent)
    {
        var html = new StringBuilder();
        
        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html>");
        html.AppendLine("<head>");
        html.AppendLine("<meta charset=\"UTF-8\">");
        html.AppendLine("<title>Receipt</title>");
        html.AppendLine("<style>");
        html.AppendLine("body { font-family: 'Courier New', monospace; margin: 20px; }");
        html.AppendLine("pre { white-space: pre-wrap; word-wrap: break-word; }");
        html.AppendLine(".receipt { border: 1px solid #000; padding: 20px; max-width: 400px; margin: auto; }");
        html.AppendLine("@media print { body { margin: 0; } }");
        html.AppendLine("</style>");
        html.AppendLine("</head>");
        html.AppendLine("<body>");
        html.AppendLine("<div class=\"receipt\">");
        html.AppendLine("<pre>");
        html.Append(receiptContent);
        html.AppendLine("</pre>");
        html.AppendLine("</div>");
        html.AppendLine("</body>");
        html.AppendLine("</html>");
        
        return html.ToString();
    }

    /// <summary>
    /// Save receipt as HTML file (user can open in browser and print to PDF)
    /// </summary>
    public static string SaveReceiptAsHTML(string receiptContent)
    {
        try
        {
            // Create output directory
            string outputDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts");
            Directory.CreateDirectory(outputDir);

            // Generate filename with timestamp
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string filename = Path.Combine(outputDir, $"Receipt_{timestamp}.html");

            // Generate HTML content
            string htmlContent = GenerateHTMLReceipt(receiptContent);

            // Save HTML file
            File.WriteAllText(filename, htmlContent, Encoding.UTF8);

            Console.WriteLine($"✅ Receipt saved as HTML: {filename}");
            return filename;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error saving HTML receipt: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Print receipt to Microsoft Print to PDF printer
    /// </summary>
    /// <summary>
    /// Print receipt to PDF using PdfSharp (reliable)
    /// </summary>
    public static bool PrintToPDF(string receiptContent, string outputPath = null)
    {
        try
        {
            string result = PdfPosBillGenerator.SaveReceiptAsPdf(receiptContent, outputPath);
            
            if (!string.IsNullOrEmpty(result))
            {
                Console.WriteLine($"✅ Receipt saved as PDF: {result}");
                return true;
            }
            else
            {
                Console.WriteLine("❌ Failed to save as PDF");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error generating PDF: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Get the receipts folder path
    /// </summary>
    public static string GetReceiptsFolderPath()
    {
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts");
    }
}
