using System;
using System.Runtime.InteropServices;
using System.Text;

namespace TvsRp3230PrinterTest
{
    public class WindowsPrintAPI
    {
    [DllImport("winspool.drv", CharSet = CharSet.Ansi)]
    private static extern bool OpenPrinter(string szPrinter, out IntPtr hPrinter, IntPtr pd);

    [DllImport("winspool.drv", CharSet = CharSet.Ansi)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", CharSet = CharSet.Ansi)]
    private static extern bool StartDocPrinter(IntPtr hPrinter, int level, [In] ref DOCINFOA pDocInfo);

    [DllImport("winspool.drv", CharSet = CharSet.Ansi)]
    private static extern bool EndDocPrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", CharSet = CharSet.Ansi)]
    private static extern bool WritePrinter(IntPtr hPrinter, byte[] pBuf, uint cbBuf, out uint pcWritten);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    public struct DOCINFOA
    {
        [MarshalAs(UnmanagedType.LPStr)]
        public string pDocName;
        [MarshalAs(UnmanagedType.LPStr)]
        public string pOutputFile;
        [MarshalAs(UnmanagedType.LPStr)]
        public string pDatatype;
    }

    /// <summary>
    /// Print directly to a printer using Windows Print API
    /// </summary>
    public static bool PrintToPrinter(string printerName, string content)
    {
        IntPtr hPrinter = IntPtr.Zero;
        
        try
        {
            // Open the printer
            if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
            {
                Console.WriteLine($"❌ Failed to open printer: {printerName}");
                return false;
            }

            Console.WriteLine($"✅ Opened printer: {printerName}");

            // Prepare document info
            DOCINFOA docInfo = new DOCINFOA()
            {
                pDocName = "TestReceipt",
                pOutputFile = null,
                pDatatype = "RAW"
            };

            // Start the document
            if (!StartDocPrinter(hPrinter, 1, ref docInfo))
            {
                Console.WriteLine("❌ Failed to start printing");
                ClosePrinter(hPrinter);
                return false;
            }

            Console.WriteLine("✅ Started print job");

            // Convert content to bytes
            byte[] data = Encoding.ASCII.GetBytes(content);

            // Write to printer
            if (!WritePrinter(hPrinter, data, (uint)data.Length, out uint bytesWritten))
            {
                Console.WriteLine($"❌ Failed to write to printer");
                EndDocPrinter(hPrinter);
                ClosePrinter(hPrinter);
                return false;
            }

            Console.WriteLine($"✅ Wrote {bytesWritten} bytes to printer");

            // End the document
            if (!EndDocPrinter(hPrinter))
            {
                Console.WriteLine("❌ Failed to end printing");
                ClosePrinter(hPrinter);
                return false;
            }

            Console.WriteLine("✅ Completed print job");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
            return false;
        }
        finally
        {
            if (hPrinter != IntPtr.Zero)
            {
                ClosePrinter(hPrinter);
            }
        }
    }

    /// <summary>
    /// Prints content directly using proper byte handling for Unicode characters
    /// </summary>
    public static bool PrintToPrinterUTF8(string printerName, byte[] data)
    {
        IntPtr hPrinter = IntPtr.Zero;
        
        try
        {
            if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
            {
                Console.WriteLine($"❌ Failed to open printer: {printerName}");
                return false;
            }

            Console.WriteLine($"✅ Opened printer: {printerName}");

            DOCINFOA docInfo = new DOCINFOA()
            {
                pDocName = "TestReceipt",
                pOutputFile = null,
                pDatatype = "RAW"
            };

            if (!StartDocPrinter(hPrinter, 1, ref docInfo))
            {
                Console.WriteLine("❌ Failed to start printing");
                ClosePrinter(hPrinter);
                return false;
            }

            Console.WriteLine("✅ Started print job");

            // Write raw bytes directly (preserves UTF-8 encoding)
            if (!WritePrinter(hPrinter, data, (uint)data.Length, out uint bytesWritten))
            {
                Console.WriteLine($"❌ Failed to write to printer");
                EndDocPrinter(hPrinter);
                ClosePrinter(hPrinter);
                return false;
            }

            Console.WriteLine($"✅ Wrote {bytesWritten} bytes to printer");

            if (!EndDocPrinter(hPrinter))
            {
                Console.WriteLine("❌ Failed to end printing");
                ClosePrinter(hPrinter);
                return false;
            }

            Console.WriteLine("✅ Completed print job");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
            return false;
        }
        finally
        {
            if (hPrinter != IntPtr.Zero)
            {
                ClosePrinter(hPrinter);
            }
        }
    }

    /// <summary>
    /// Print with ESC/POS formatting and automatic paper cut through Windows Print API
    /// Uses UTF-8 encoding to support Unicode characters like Rupee symbol (₹)
    /// </summary>
    public static bool PrintFormattedReceipt(string printerName, string content)
    {
        // Build ESC/POS command sequence as bytes
        var commands = new System.Collections.Generic.List<byte>();

        // Reset printer
        commands.AddRange(EscPosCommands.Reset());
        
        // Convert content to UTF-8 bytes (preserves ₹ character)
        byte[] data = Encoding.UTF8.GetBytes(content);
        commands.AddRange(data);
        
        // Add spacing before cut
        commands.AddRange(Encoding.UTF8.GetBytes("\n\n"));
        
        // Full cut through paper
        commands.AddRange(EscPosCommands.FullCut());

        // Use direct byte printing to preserve UTF-8 encoding
        return PrintToPrinterUTF8(printerName, commands.ToArray());
    }

    /// <summary>
    /// Print to Microsoft Print to PDF printer
    /// Saves the output to a PDF file at the specified path
    /// </summary>
    public static bool PrintToPDFPrinter(string printerName, string content, string outputPath)
    {
        IntPtr hPrinter = IntPtr.Zero;
        
        try
        {
            // Check if output path directory exists
            string outputDir = System.IO.Path.GetDirectoryName(outputPath);
            if (!System.IO.Directory.Exists(outputDir))
            {
                System.IO.Directory.CreateDirectory(outputDir);
            }

            if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
            {
                Console.WriteLine($"❌ Failed to open PDF printer: {printerName}");
                Console.WriteLine("   Make sure Windows 10+ is installed or 'Microsoft Print to PDF' feature is enabled");
                return false;
            }

            Console.WriteLine($"✅ Opened PDF printer: {printerName}");

            // Create document info with output file path
            DOCINFOA docInfo = new DOCINFOA()
            {
                pDocName = "Receipt",
                pOutputFile = outputPath,  // This tells the printer to save to this file
                pDatatype = "RAW"
            };

            if (!StartDocPrinter(hPrinter, 1, ref docInfo))
            {
                Console.WriteLine("❌ Failed to start PDF generation");
                ClosePrinter(hPrinter);
                return false;
            }

            Console.WriteLine("✅ Started PDF generation");

            // Build ESC/POS command sequence
            var commands = new System.Collections.Generic.List<byte>();
            commands.AddRange(EscPosCommands.Reset());
            
            byte[] data = Encoding.UTF8.GetBytes(content);
            commands.AddRange(data);
            commands.AddRange(Encoding.UTF8.GetBytes("\n\n"));
            commands.AddRange(EscPosCommands.FullCut());

            byte[] finalData = commands.ToArray();

            if (!WritePrinter(hPrinter, finalData, (uint)finalData.Length, out uint bytesWritten))
            {
                Console.WriteLine($"❌ Failed to write to PDF printer");
                EndDocPrinter(hPrinter);
                ClosePrinter(hPrinter);
                return false;
            }

            Console.WriteLine($"✅ Wrote {bytesWritten} bytes to PDF printer");

            if (!EndDocPrinter(hPrinter))
            {
                Console.WriteLine("❌ Failed to complete PDF generation");
                ClosePrinter(hPrinter);
                return false;
            }

            Console.WriteLine("✅ Completed PDF generation");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ PDF generation error: {ex.Message}");
            return false;
        }
        finally
        {
            if (hPrinter != IntPtr.Zero)
            {
                ClosePrinter(hPrinter);
            }
        }
    }
    }
}
