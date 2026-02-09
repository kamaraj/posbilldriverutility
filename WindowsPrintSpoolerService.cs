using System;
using System.Diagnostics;
using System.Text;
using System.IO;

public class WindowsPrintSpoolerService
{
    public const string PRINTER_NAME = "TVS-E RP 3230";

    /// <summary>
    /// Gets list of installed printers
    /// </summary>
    public static List<string> GetInstalledPrinters()
    {
        var printers = new List<string>();
        
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -Command \"Get-Printer | Select-Object -ExpandProperty Name\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true
            };

            using (var process = Process.Start(psi))
            {
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                foreach (var line in output.Split('\n'))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        printers.Add(line.Trim());
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error getting printers: {ex.Message}");
        }

        return printers;
    }

    /// <summary>
    /// Sends raw text to printer using Windows Print Spooler
    /// </summary>
    public static bool PrintText(string text, string printerName = PRINTER_NAME)
    {
        try
        {
            // Create a temporary file with the text to print
            string tempFile = Path.Combine(Path.GetTempPath(), $"print_{Guid.NewGuid()}.txt");
            
            File.WriteAllText(tempFile, text, Encoding.ASCII);
            
            Console.WriteLine($"📄 Temp file: {tempFile}");
            Console.WriteLine($"🖨️  Printing to: {printerName}");

            // Use notepad to print the file
            var psi = new ProcessStartInfo
            {
                FileName = "notepad.exe",
                Arguments = $"/p \"{tempFile}\"",
                UseShellExecute = true,
                CreateNoWindow = true
            };

            var process = Process.Start(psi);
            process.WaitForExit(5000); // Wait up to 5 seconds

            // Clean up temp file
            try
            {
                System.Threading.Thread.Sleep(1000);
                File.Delete(tempFile);
            }
            catch { }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Print error: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Sends content directly to printer using PowerShell Out-Printer
    /// </summary>
    public static bool PrintViaLPR(string content, string printerName = PRINTER_NAME)
    {
        try
        {
            // Write content to temp file instead of using string in PowerShell command
            string tempFile = Path.Combine(Path.GetTempPath(), $"receipt_{Guid.NewGuid()}.txt");
            File.WriteAllText(tempFile, content, Encoding.ASCII);

            Console.WriteLine($"📋 Sending to printer: {printerName}");
            Console.WriteLine($"📄 Using file: {tempFile}");

           // Use PowerShell to print via Windows Print Spooler
            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -Command \"Get-Content -Path '{tempFile}' | Out-Printer -PrinterName '{printerName}'\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (var process = Process.Start(psi))
            {
                process.WaitForExit(5000);
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                if (!string.IsNullOrWhiteSpace(error) && !error.Contains("Out-Printer"))
                {
                    Console.WriteLine($"⚠️  {error}");
                }
                
                if (!string.IsNullOrWhiteSpace(output))
                {
                    Console.WriteLine($"✓ {output}");
                }
            }

            // Cleanup
            try
            {
                System.Threading.Thread.Sleep(1000);
                File.Delete(tempFile);
                Console.WriteLine("✅ File cleaned up.");
            }
            catch { }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Print error: {ex.Message}");
            return false;
        }
    }
}
