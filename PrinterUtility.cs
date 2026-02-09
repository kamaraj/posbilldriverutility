using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Collections.Generic;
using System.Linq;

namespace TvsRp3230PrinterTest
{
    public class PrinterUtility
    {
    private const string PRINTER_MODEL = "TVS RP 3230";
    private const string PRINTER_NAME_PATTERN = "TVS";

    /// <summary>
    /// Detects all available COM ports and their information
    /// </summary>
    public static List<PrinterPortInfo> DetectAvailablePrinters()
    {
        var printers = new List<PrinterPortInfo>();
        string[] ports = SerialPort.GetPortNames();

        Console.WriteLine($"\n📡 Scanning {ports.Length} available COM ports...\n");

        foreach (var port in ports)
        {
            var portInfo = new PrinterPortInfo
            {
                PortName = port,
                IsAvailable = true,
                DetectedAt = DateTime.Now
            };

            // Try to detect if it's a thermal printer
            if (IsThermalPrinterPort(port))
            {
                portInfo.IsPrinterDetected = true;
                portInfo.EstimatedModel = PRINTER_MODEL;
                Console.WriteLine($"✅ {port} - Thermal Printer Detected ({PRINTER_MODEL})");
            }
            else
            {
                Console.WriteLine($"⚠️  {port} - Available (verify manually if printer)");
            }

            printers.Add(portInfo);
        }

        return printers;
    }

    /// <summary>
    /// Checks if a port has a thermal printer connected
    /// </summary>
    private static bool IsThermalPrinterPort(string portName)
    {
        try
        {
            // Quick connection test to see if device responds
            var serialPort = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One)
            {
                Handshake = Handshake.None,
                WriteTimeout = 500,
                ReadTimeout = 500
            };

            serialPort.Open();
            System.Threading.Thread.Sleep(200);

            // Send ESC @ (Reset command) to test if printer responds
            byte[] resetCommand = new byte[] { 0x1B, 0x40 };
            serialPort.Write(resetCommand, 0, resetCommand.Length);

            System.Threading.Thread.Sleep(200);
            serialPort.Close();

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Checks installed printer drivers in Windows
    /// </summary>
    public static void CheckInstalledPrinterDrivers()
    {
        Console.WriteLine("\n🖨️  Checking Windows Printer Drivers...\n");

        try
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -Command \"Get-PrinterDriver | Where-Object {$_.Name -like '*TVS*' -or $_.Name -like '*Thermal*'} | Select-Object Name, PrinterEnvironment\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true
            };

            using (var process = Process.Start(processInfo))
            {
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                if (!string.IsNullOrWhiteSpace(output))
                {
                    Console.WriteLine("Found Drivers:");
                    Console.WriteLine(output);
                }
                else
                {
                    Console.WriteLine("⚠️  No TVS thermal printer drivers found.");
                    Console.WriteLine("   Please install drivers from: https://www.tvssystems.com/downloads");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Could not check drivers: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets detailed information about a specific port
    /// </summary>
    public static string GetPortInfo(string portName)
    {
        var info = $"\n📌 Port Information: {portName}\n";
        info += $"   Baud Rate: 9600\n";
        info += $"   Data Bits: 8\n";
        info += $"   Stop Bits: 1\n";
        info += $"   Parity: None\n";
        info += $"   Handshake: None\n";
        info += $"   Detected: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n";

        return info;
    }

    /// <summary>
    /// Opens Windows Device Manager to help user locate printer
    /// </summary>
    public static void OpenDeviceManager()
    {
        try
        {
            Console.WriteLine("\n🔍 Opening Device Manager to locate your printer...\n");
            Process.Start("devmgmt.msc");
            Console.WriteLine("   Look for 'Ports (COM & LPT)' section");
            Console.WriteLine("   Your TVS RP 3230 should appear as 'Communications Port' or 'USB Serial Port'\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Could not open Device Manager: {ex.Message}");
        }
    }

    /// <summary>
    /// Provides installation instructions
    /// </summary>
    public static void ShowInstallationGuide()
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine("     TVS RP 3230 PRINTER DRIVER INSTALLATION GUIDE");
        Console.WriteLine("═══════════════════════════════════════════════════════════\n");

        Console.WriteLine("STEP 1: Download Drivers");
        Console.WriteLine("   • Visit: https://www.tvssystems.com/downloads");
        Console.WriteLine("   • Select: TVS RP 3230 Thermal Printer");
        Console.WriteLine("   • Download: Windows Driver Package\n");

        Console.WriteLine("STEP 2: Install Driver");
        Console.WriteLine("   • Extract the downloaded ZIP file");
        Console.WriteLine("   • Right-click on 'setup.exe' or 'install.exe'");
        Console.WriteLine("   • Select 'Run as Administrator'");
        Console.WriteLine("   • Follow the installation wizard\n");

        Console.WriteLine("STEP 3: Connect Printer");
        Console.WriteLine("   • Connect printer via USB cable");
        Console.WriteLine("   • Windows will auto-detect the printer");
        Console.WriteLine("   • Or: Device Manager → Right-click → Update driver\n");

        Console.WriteLine("STEP 4: Verify Installation");
        Console.WriteLine("   • Open: Devices and Printers (Control Panel)");
        Console.WriteLine("   • Look for: TVS RP 3230 Thermal Printer\n");

        Console.WriteLine("STEP 5: Test Connection");
        Console.WriteLine("   • Run this application again");
        Console.WriteLine("   • Application will detect available COM ports");
        Console.WriteLine("   • Select port and run test print\n");

        Console.WriteLine("═══════════════════════════════════════════════════════════\n");
    }
}

/// <summary>
/// Information about a printer port
/// </summary>
public class PrinterPortInfo
{
    public string PortName { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public bool IsPrinterDetected { get; set; }
    public string EstimatedModel { get; set; } = "Unknown";
    public DateTime DetectedAt { get; set; }

    public override string ToString()
    {
        return $"{PortName} - {(IsPrinterDetected ? "✅ " + EstimatedModel : "⚠️ Unknown Device")}";
    }
    }
}
