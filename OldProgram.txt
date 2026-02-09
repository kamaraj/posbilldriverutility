using System;
using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Text;
using System.Collections.Generic;

class Program
{
    private static SerialPort? serialPort;
    const string PRINTER_NAME = "TVS RP 3230";
    const int BAUD_RATE = 9600;
    const int DATA_BITS = 8;
    const StopBits STOP_BITS = StopBits.One;
    const Parity PARITY = Parity.None;

    static void Main(string[] args)
    {
        // Ensure UTF-8 encoding for Rupee symbol and other Unicode characters
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine($"=== {PRINTER_NAME} Thermal Printer Test ===\n");

        try
        {
            // If command-line argument provided, use it directly
            if (args.Length > 0)
            {
                HandleMenuOption(args[0]);
            }
            else
            {
                // Show interactive menu
                ShowMainMenu();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void HandleMenuOption(string option)
    {
        switch (option.Trim())
        {
            case "1":
                DetectPrinters();
                break;
            case "2":
                PrinterUtility.CheckInstalledPrinterDrivers();
                break;
            case "3":
                ConnectAndPrint();
                break;
            case "4":
                SaveReceiptToPDF();
                break;
            case "5":
                PrinterUtility.ShowInstallationGuide();
                break;
            case "6":
                PrinterUtility.OpenDeviceManager();
                break;
            case "7":
                Console.WriteLine("\nGoodbye! 👋\n");
                break;
            case "8":
                TestRupeeSymbol();
                break;
            case "9":
                PrintTamilReceipt();
                break;
            case "10":
                PrintTamilReceiptWiFi();
                break;
            case "11":
                SaveWiFiGuideAsPdf();
                break;
            default:
                Console.WriteLine("❌ Invalid option. Please use: 1-11");
                ShowMainMenu();
                break;
        }
    }

    static void ShowMainMenu()
    {
        while (true)
        {
            Console.WriteLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine("          PRINTER MANAGEMENT MENU");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine("1. 🔍 Detect Printers (Auto-detect COM ports)");
            Console.WriteLine("2. 🖨️  Check Drivers (Windows printer drivers)");
            Console.WriteLine("3. 📌 Print Test Bill (Connect & test print)");
            Console.WriteLine("4.  Save to PDF File (Generate PDF receipt)");
            Console.WriteLine("5. 📖 Installation Guide");
            Console.WriteLine("6. 🔧 Open Device Manager");
            Console.WriteLine("7. ❌ Exit");
            Console.WriteLine("8. 💱 Test Rupee Symbol (Probe code pages)");
            Console.WriteLine("9. 🇮🇳 Print Tamil Receipt (Interactive)");
            Console.WriteLine("10. 📶 Quick WiFi Tamil Print (Direct 10.58.9.138)");
            Console.WriteLine("11. 📄 Save WiFi Guide as PDF");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.Write("Select option (1-11): ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DetectPrinters();
                    break;
                case "2":
                    PrinterUtility.CheckInstalledPrinterDrivers();
                    break;
                case "3":
                    ConnectAndPrint();
                    break;
                case "4":
                    SaveReceiptToPDF();
                    break;
                case "5":
                    PrinterUtility.ShowInstallationGuide();
                    break;
                case "6":
                    PrinterUtility.OpenDeviceManager();
                    break;
                case "7":
                    Console.WriteLine("\nGoodbye! 👋\n");
                    return;
                case "8":
                    TestRupeeSymbol();
                    break;
                case "9":
                    PrintTamilReceipt();
                    break;
                case "10":
                    PrintTamilReceiptWiFi();
                    break;
                case "11":
                    SaveWiFiGuideAsPdf();
                    break;
                default:
                    Console.WriteLine("❌ Invalid option. Please try again.");
                    break;
            }
        }
    }

    static void DetectPrinters()
    {
        var printers = PrinterUtility.DetectAvailablePrinters();

        if (printers.Count == 0)
        {
            Console.WriteLine("\n❌ No COM ports detected!");
            Console.WriteLine("   • Check printer is powered on");
            Console.WriteLine("   • Check USB cable is connected");
            Console.WriteLine("   • Verify drivers are installed");
            return;
        }

        Console.WriteLine($"\n✅ Found {printers.Count} port(s)");
        for (int i = 0; i < printers.Count; i++)
        {
            Console.WriteLine($"   {i + 1}. {printers[i]}");
        }

        Console.Write("\nSelect port to test (or press Enter to skip): ");
        if (int.TryParse(Console.ReadLine(), out int portIndex) && portIndex > 0 && portIndex <= printers.Count)
        {
            var selectedPort = printers[portIndex - 1].PortName;
            Console.WriteLine(PrinterUtility.GetPortInfo(selectedPort));
        }
    }

    static void ConnectAndPrint()
    {
        Console.WriteLine("\n🖨️  Print Test Bill Option\n");
        
        // Ask if user wants QR Code version
        Console.WriteLine("Choose receipt format:");
        Console.WriteLine("1. Standard receipt with currency symbol");
        Console.WriteLine("2. Receipt with UPI QR Code (for scanning)");
        Console.Write("Enter choice (1-2, default=2): ");
        
        string formatChoice = Console.ReadLine() ?? "2";
        bool includeQRCode = formatChoice != "1";
        
        // Choose currency format
        char rupeeChar = '\u20B9';  // Unicode escape for ₹
        Console.WriteLine("\nSelect currency symbol format:");
        Console.WriteLine("1. Rs (Standard - WILL print on all printers)");
        Console.WriteLine($"2. {rupeeChar} (Unicode - Rupee symbol)");
        Console.WriteLine("3. INR (ISO code)");
        Console.Write("Enter choice (1-3, default=1): ");
        
        string choice = Console.ReadLine() ?? "1";
        string currencyFormat = choice switch
        {
            "2" => "unicode",
            "3" => "inr",
            _ => "rs"
        };
        
        Console.WriteLine("📝 Generating receipt...");
        

        
        if (includeQRCode)
        {
            // Use byte array generation to include bit-image QR code
            Console.WriteLine("   (Using Bit-Image QR Code generation)");
            var receiptBytes = RupeeSymbolPrinter.GenerateReceiptBytesWithQRCodeImage(currencyFormat);

            Console.WriteLine("🖨️  Printing via Windows Print API (Binary Mode)...\n");

            if (WindowsPrintAPI.PrintToPrinterUTF8("TVS-E RP 3230", receiptBytes))
            {
                Console.WriteLine("\n✅ Receipt printed successfully!");
                Console.WriteLine($"   Format: With QR Code (Image)");
                Console.WriteLine($"   Currency format: {currencyFormat}");
                Console.WriteLine("   Check your printer for the output.");
            }
            else
            {
                Console.WriteLine("\n❌ Failed to print via Windows Print API.");
                Console.WriteLine("   Trying direct network socket as fallback...\n");
                
                if (DirectPrinterConnection.SendRawCommand(receiptBytes))
                {
                     Console.WriteLine("✅ Sent to printer network socket (fallback).");
                }
                else
                {
                    Console.WriteLine("❌ Network socket fallback failed.");
                }
            }
        }
        else
        {
            // Standard text generation
            string receiptContent = RupeeSymbolPrinter.GenerateReceiptWithCurrency(currencyFormat);

            Console.WriteLine("🖨️  Printing via Windows Print API...\n");
            
            if (WindowsPrintAPI.PrintFormattedReceipt("TVS-E RP 3230", receiptContent))
            {
                Console.WriteLine("\n✅ Receipt printed successfully!");
                Console.WriteLine($"   Format: Standard");
                Console.WriteLine($"   Currency format: {currencyFormat}");
                Console.WriteLine("   Check your printer for the output.");
            }
            else
            {
                Console.WriteLine("\n❌ Failed to print via Windows Print API.");
                Console.WriteLine("   Trying direct network socket as fallback...\n");
                
                if (DirectPrinterConnection.PrintDirectly(receiptContent))
                {
                    Console.WriteLine("✅ Sent to printer network socket (fallback).");
                }
                else
                {
                    Console.WriteLine("❌ Network socket fallback failed.");
                    Console.WriteLine("   Attempting ESC/POS native byte fallback (tries native 0x92 rupee)...\n");

                    // Build ESC/POS byte sequence (uses native rupee 0x92 if code page supports it)
                    byte savedCode = RupeeConfig.LoadSavedCodePage() ?? 16;
                    var escposBytes = RupeeSymbolPrinter.GenerateReceiptEscPosBytes(currencyFormat == "unicode" ? "unicode" : "escpos", savedCode);
                    if (DirectPrinterConnection.SendRawCommand(escposBytes))
                    {
                        Console.WriteLine("✅ Sent ESC/POS byte sequence to printer (native rupee attempt). Please check the printer output.");
                    }
                    else
                    {
                        Console.WriteLine("❌ ESC/POS byte fallback failed. All print methods failed.");
                    }
                }
            }
        }
    }

    static void SaveReceiptToPDF()
    {
        Console.WriteLine("\n📄 Save Receipt to PDF\n");
        
        // Choose receipt format
        Console.WriteLine("Choose receipt format:");
        Console.WriteLine("1. Standard receipt with currency symbol");
        Console.WriteLine("2. Receipt with UPI QR Code (for scanning)");
        Console.Write("Enter choice (1-2, default=2): ");
        
        string formatChoice = Console.ReadLine() ?? "2";
        bool includeQRCode = formatChoice != "1";
        
        // Choose currency format
        char rupeeChar = '\u20B9';  // Unicode escape for ₹
        Console.WriteLine("\nSelect currency symbol format:");
        Console.WriteLine("1. Rs (Standard - WILL print on all printers)");
        Console.WriteLine($"2. {rupeeChar} (Unicode - Rupee symbol)");
        Console.WriteLine("3. INR (ISO code)");
        Console.Write("Enter choice (1-3, default=1): ");
        
        string choice = Console.ReadLine() ?? "1";
        string currencyFormat = choice switch
        {
            "2" => "unicode",
            "3" => "inr",
            _ => "rs"
        };

        Console.WriteLine("\nChoose output format:");
        Console.WriteLine("1. PDF (Professional format)");
        Console.WriteLine("2. HTML (Open in browser)");
        Console.WriteLine("3. Text (Plain text file)");
        Console.Write("Enter choice (1-3, default=2): ");
        
        string formatChoice2 = Console.ReadLine() ?? "2";
        
        Console.WriteLine("📝 Generating receipt...");
        
        // Generate appropriate receipt format
        string receiptContent = includeQRCode 
            ? RupeeSymbolPrinter.GenerateReceiptWithQRCode(currencyFormat)
            : RupeeSymbolPrinter.GenerateReceiptWithCurrency(currencyFormat);

        switch (formatChoice2)
        {
            case "1":
                Console.WriteLine("📄 Saving to PDF...\n");
                string pdfPath = PdfPosBillGenerator.SaveReceiptAsPdf(receiptContent);
                if (pdfPath != null)
                {
                    Console.WriteLine("✅ Receipt saved as PDF successfully!");
                    Console.WriteLine($"   Location: {pdfPath}");
                }
                break;
                
            case "2":
                Console.WriteLine("🌐 Saving as HTML...\n");
                string htmlPath = PDFGenerator.SaveReceiptAsHTML(receiptContent);
                if (htmlPath != null)
                {
                    Console.WriteLine("✅ HTML receipt saved!");
                    Console.WriteLine($"   Location: {htmlPath}");
                    Console.WriteLine("   File saved to Desktop\\POS Receipts folder");
                }
                break;
                
            default:
                Console.WriteLine("📝 Saving as Text...\n");
                string textPath = PDFGenerator.SaveReceiptAsTextFile(receiptContent);
                if (textPath != null)
                {
                    Console.WriteLine("✅ Text receipt saved!");
                    Console.WriteLine($"   Location: {textPath}");
                    Console.WriteLine("   File saved to Desktop\\POS Receipts folder");
                }
                break;
        }
    }

    static void SaveReceiptToPDFOld()
    {
        // Legacy PDF save method - kept for reference
        Console.WriteLine("📄 Saving Receipt to PDF...\n");
        
        Console.WriteLine("📝 Generating receipt...");
        string receiptContent = GenerateReceiptText();

        string receiptFolder = PDFGenerator.GetReceiptsFolderPath();
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string pdfPath = System.IO.Path.Combine(receiptFolder, $"Receipt_{timestamp}.pdf");

        Console.WriteLine("\n✅ HTML version saved (can be printed to PDF):");
        Console.WriteLine($"   Location: {pdfPath}");
        Console.WriteLine("   Open in browser and use Print → Save as PDF");
    }

    static string GenerateReceiptText()
    {
        var sb = new StringBuilder();
        
        // Unicode escape sequence for Rupee symbol (₹)
        char rupeeChar = '\u20B9';
        string currencySymbol = rupeeChar.ToString();

        sb.AppendLine("Tamilnadu Store");
        sb.AppendLine("No. 45, Anna Salai");
        sb.AppendLine("Chennai, Tamil Nadu (600002)");
        sb.AppendLine("GSTIN: 33AAACT1234B1Z0");
        sb.AppendLine("Phone: +91 44 2345 6789");
        sb.AppendLine();

        sb.AppendLine("------------------------------------------");
        sb.AppendLine();

        string indianDateTime = DateTime.Now.ToString("dd/MM/yyyy, HH:mm");
        sb.AppendLine(indianDateTime.PadRight(25) + "Ref# 17");
        sb.AppendLine("POS A".PadRight(25) + "Cashier: POS A");
        sb.AppendLine();

        sb.AppendLine("------------------------------------------");
        sb.AppendLine();

        sb.AppendLine("QTY/ITEM".PadRight(18) + "Cash".PadRight(11) + "Card");
        sb.AppendLine();

        sb.AppendLine("Leather Wallet".PadRight(18) + $"{currencySymbol}1,250".PadRight(11) + $"{currencySymbol}1,299");
        sb.AppendLine("Cotton T-Shirt".PadRight(18) + $"{currencySymbol}599".PadRight(11) + $"{currencySymbol}649");
        sb.AppendLine("Jeans Pants".PadRight(18) + $"{currencySymbol}2,199".PadRight(11) + $"{currencySymbol}2,299");
        sb.AppendLine("Sports Shoes".PadRight(18) + $"{currencySymbol}2,999".PadRight(11) + $"{currencySymbol}3,099");
        sb.AppendLine();

        sb.AppendLine("------------------------------------------");
        sb.AppendLine();

        sb.AppendLine("SubTotal".PadRight(18) + $"{currencySymbol}7,047".PadRight(11) + $"{currencySymbol}7,346");
        sb.AppendLine("CGST @ 9%".PadRight(18) + $"{currencySymbol}634".PadRight(11) + $"{currencySymbol}661");
        sb.AppendLine("SGST @ 9%".PadRight(18) + $"{currencySymbol}634".PadRight(11) + $"{currencySymbol}661");
        sb.AppendLine();

        sb.AppendLine("Total Due".PadRight(18) + $"{currencySymbol}8,315".PadRight(11) + $"{currencySymbol}8,668");
        sb.AppendLine();

        sb.AppendLine("------------------------------------------");
        sb.AppendLine();

        sb.AppendLine("Cash:".PadRight(35) + $"{currencySymbol}8,315");
        sb.AppendLine("Card:".PadRight(35) + $"{currencySymbol}8,668");
        sb.AppendLine();

        sb.AppendLine("------------------------------------------");
        sb.AppendLine();

        sb.AppendLine("        Thank You For Visiting Us!");
        sb.AppendLine("                   POS 1");
        sb.AppendLine("            Powered by: TamilPOS");
        sb.AppendLine();

        sb.AppendLine("        UPI: tamil.store.404@upi");
        sb.AppendLine("      Scan QR code below to pay");
        sb.AppendLine();
        sb.AppendLine("            [QR CODE]");
        sb.AppendLine();

        sb.AppendLine("              TN-STR-001");
        sb.AppendLine();

        return sb.ToString();
    }

    static string SelectPrinterPort(List<PrinterPortInfo> ports)
    {
        if (ports.Count == 1)
        {
            return ports[0].PortName;
        }

        Console.WriteLine("\nSelect printer port:");
        for (int i = 0; i < ports.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {ports[i]}");
        }
        Console.Write("Enter selection (1-{0}): ", ports.Count);

        if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= ports.Count)
        {
            return ports[choice - 1].PortName;
        }

        return null!;
    }

    static void TestRupeeSymbol()
    {
        Console.WriteLine("\n💱 Rupee Symbol Probe — will try multiple code pages and ask you to confirm the printed result.");
        Console.WriteLine("Ensure the printer is powered and ready. Press Enter to begin.");
        Console.ReadLine();

        // Candidate code pages to try (printer manufacturers vary). Expanded list for automatic probing.
        byte[] candidates = new byte[] { 11, 14, 15, 16, 17, 18, 19, 20, 32 };
        byte? found = null; 

        foreach (var code in candidates)
        {
            Console.WriteLine($"\n➡️ Sending test for code page: {code}");
            var testBytes = RupeeSymbolPrinter.GenerateRupeeTestBytes(code);
            bool ok = DirectPrinterConnection.SendRawCommand(testBytes);
            if (!ok)
            {
                Console.WriteLine("❌ Failed to send test bytes to printer. Check connection and try next code page.");
                continue;
            }

            Console.WriteLine("✅ Test bytes sent. Check the printer for the output labeled 'Rupee Test'.");
            Console.Write("Did the rupee symbol print correctly for this test? (y/N): ");
            string? resp = Console.ReadLine();
            if (!string.IsNullOrEmpty(resp) && (resp.Equals("y", StringComparison.OrdinalIgnoreCase) || resp.Equals("yes", StringComparison.OrdinalIgnoreCase)))
            {
                found = code;
                RupeeConfig.SaveCodePage(code);
                Console.WriteLine($"✅ Detected working code page: {code} (saved to 'rupee_codepage.txt')");
                break;
            }
            else
            {
                Console.WriteLine("Continuing to next code page...");
            }
        }

        if (found == null)
        {
            Console.WriteLine("\n⚠️ No working code page detected. You can retry with more candidates or try manual configuration.");
        }
        else
        {
            Console.WriteLine("\n🎉 Success — you now have a working code page for native rupee printing!");
        }
    }



    static bool ConnectPrinter(string portName)
    {
        try
        {
            Console.WriteLine($"Attempting to connect to {portName}...");
            Console.WriteLine($"  Settings: 9600 baud, 8 data bits, 1 stop bit, No parity");

            serialPort = new SerialPort(portName, BAUD_RATE, PARITY, DATA_BITS, STOP_BITS)
            {
                Handshake = Handshake.None,
                WriteTimeout = 1000,
                ReadTimeout = 1000
            };

            serialPort.Open();
            Thread.Sleep(500); // Wait for printer to be ready
            
            if (serialPort.IsOpen)
            {
                Console.WriteLine($"✅ Port {portName} opened successfully!");
                return true;
            }
            else
            {
                Console.WriteLine($"❌ Port {portName} failed to open.");
                return false;
            }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"❌ Access denied to {portName}. Port may be in use by another application.");
            Console.WriteLine("   Try closing other applications accessing this port.");
            return false;
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"❌ Port {portName} not found. Verify the port name from Device Manager.");
            Console.WriteLine("   Check if it's COM3, COM4, COM5, etc.");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Connection error: {ex.GetType().Name}: {ex.Message}");
            return false;
        }
    }

    static void TestPrinter()
    {
        try
        {
            Console.WriteLine("Sending test print...\n");

            // Reset printer
            SendCommand(EscPosCommands.Reset());
            Thread.Sleep(100);

            // Store Header
            SendCommand(EscPosCommands.AlignCenter());
            SendCommand(EscPosCommands.Bold(true));
            SendText("Tamilnadu Store");
            SendCommand(EscPosCommands.Bold(false));
            SendText("No. 45, Anna Salai");
            SendText("Chennai, Tamil Nadu (600002)");
            SendText("GSTIN: 33AAACT1234B1Z0");
            SendText("Phone: +91 44 2345 6789");
            SendText("\n");

            // Separator line
            SendText("------------------------------------------");
            SendText("\n");

            // Date, Time and Reference (Indian format: DD/MM/YYYY, HH:MM)
            string indianDateTime = DateTime.Now.ToString("dd/MM/yyyy, HH:mm");
            SendCommand(EscPosCommands.AlignLeft());
            SendText(indianDateTime.PadRight(25) + "Ref# 17");
            SendText("POS A".PadRight(25) + "Cashier: POS A");
            SendText("\n");

            // Column headers separator
            SendText("------------------------------------------");
            SendText("\n");

            // Column headers
            SendText("QTY/ITEM".PadRight(18) + "Cash".PadRight(11) + "Card");
            SendText("\n");

            // Items with Indian pricing
            SendText("Leather Wallet".PadRight(18) + "₹1,250".PadRight(11) + "₹1,299");
            SendText("Cotton T-Shirt".PadRight(18) + "₹599".PadRight(11) + "₹649");
            SendText("Jeans Pants".PadRight(18) + "₹2,199".PadRight(11) + "₹2,299");
            SendText("Sports Shoes".PadRight(18) + "₹2,999".PadRight(11) + "₹3,099");
            SendText("\n");

            // Separator
            SendText("------------------------------------------");
            SendText("\n");

            // Totals
            SendText("SubTotal".PadRight(18) + "₹7,047".PadRight(11) + "₹7,346");
            SendText("CGST @ 9%".PadRight(18) + "₹634".PadRight(11) + "₹661");
            SendText("SGST @ 9%".PadRight(18) + "₹634".PadRight(11) + "₹661");
            SendText("\n");

            // Total Due (Bold)
            SendCommand(EscPosCommands.Bold(true));
            SendText("Total Due".PadRight(18) + "₹8,315".PadRight(11) + "₹8,668");
            SendCommand(EscPosCommands.Bold(false));
            SendText("\n");

            // Separator
            SendText("------------------------------------------");
            SendText("\n");

            // Payment Methods
            SendText("Cash:".PadRight(35) + "₹8,315");
            SendText("Card:".PadRight(35) + "₹8,668");
            SendText("\n");

            // Separator
            SendText("------------------------------------------");
            SendText("\n");

            // Footer
            SendCommand(EscPosCommands.AlignCenter());
            SendCommand(EscPosCommands.Bold(true));
            SendText("Thank You For Visiting Us!");
            SendCommand(EscPosCommands.Bold(false));
            SendText("POS 1");
            SendText("Powered by: TamilPOS");
            SendText("\n");

            SendText("UPI: tamil.store.404");
            SendText("Scan QR code below to pay");
            SendText("\n\n");

            // Generate UPI QR Code
            string upiId = "tamil.store.404@upi";
            string payeeName = "Tamilnadu Store";
            decimal amount = 8315.00m; // Cash amount
            string transactionRef = "TN-STR-001-070226";
            string description = "Receipt Payment";

            string upiString = UPIQRCodeGenerator.GenerateUPIQRCode(upiId, payeeName, amount, transactionRef, description);
            
            // Generate QR Code ASCII for printer
            var qrAsciiLines = UPIQRCodeGenerator.GenerateQRCodeASCII(upiString, 40);
            
            // Send ASCII QR Code to printer
            SendCommand(EscPosCommands.AlignCenter());
            foreach (var line in qrAsciiLines)
            {
                SendText(line);
                SendText("\n");
            }

            SendText("\n");

            // Store info
            SendCommand(EscPosCommands.AlignCenter());
            SendText("TN-STR-001");
            SendText("\n\n");

            // Paper cut
            SendCommand(EscPosCommands.PartialCut());
            
            Console.WriteLine("Receipt printed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Print error: {ex.Message}");
        }
    }

    static void SendCommand(byte[] command)
    {
        if (serialPort?.IsOpen == true)
        {
            serialPort.Write(command, 0, command.Length);
        }
    }

    static void SendText(string text)
    {
        if (serialPort?.IsOpen == true)
        {
            byte[] data = Encoding.ASCII.GetBytes(text);
            serialPort.Write(data, 0, data.Length);
        }
    }

    static void DisconnectPrinter()
    {
        try
        {
            if (serialPort?.IsOpen == true)
            {
                Thread.Sleep(500); // Allow printer time to finish
                serialPort.Close();
                serialPort.Dispose();
                Console.WriteLine("Printer disconnected.");
            }
        }   
        catch (Exception ex)
        {
            Console.WriteLine($"Disconnect error: {ex.Message}");
        }
    }

    static void PrintTamilReceipt()
    {
        Console.WriteLine("\n🇮🇳 Tamil Receipt Printing\n");
        Console.WriteLine("Select options:");
        Console.WriteLine("1. 🖨️  Print Tamil Bill directly");
        Console.WriteLine("2. 🖼️  Save Tamil Bill as PNG image");
        Console.WriteLine("3. 🔤 Direct Text Mode (Experimental)");
        Console.Write("Enter choice (1-3): ");
        
        string choice = Console.ReadLine() ?? "1";
        
        if (choice == "3")
        {
             PrintTamilDirectText();
             return;
        }

        // Prepare sample data
        var data = new TamilBillToImageConverter.BillData
        {
            StoreName = "தமிழ்நாடு ஸ்டோர்",
            Address1 = "எண். 45, அண்ணா சாலை",
            Address2 = "சென்னை, தமிழ்நாடு - 600002",
            Items = new List<TamilBillToImageConverter.BillItem>
            {
                new TamilBillToImageConverter.BillItem("பருத்தி சட்டை", "1", "599.00"),
                new TamilBillToImageConverter.BillItem("ஜீன்ஸ் பேண்ட்", "1", "1250.00"),
                new TamilBillToImageConverter.BillItem("தோல் பணப்பைகள்", "1", "450.00")
            },
            TotalAmount = "2,299.00",
            IncludeQRCode = true
        };

        if (choice == "2")
        {
            string desktopPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts");
            string imagePath = TamilBillToImageConverter.SaveBillAsImage(data, desktopPath);
            Console.WriteLine($"\n✅ Tamil Receipt image saved successfully!");
            Console.WriteLine($"   Location: {imagePath}");
            return;
        }

        Console.WriteLine("\n🌐 Select connection type:");
        Console.WriteLine("1. USB (via Windows Driver)");
        Console.WriteLine("2. WiFi (Direct IP: 192.168.1.1)");
        Console.Write("Enter choice (1-2): ");
        string connType = Console.ReadLine() ?? "1";

        Console.WriteLine("\n📝 Converting Tamil bill to printer image...");
        
        try
        {
            byte[] imageCommand = TamilBillToImageConverter.ConvertToEscPosImage(data);
            
            var finalCommand = new List<byte>();
            finalCommand.AddRange(EscPosCommands.Reset());
            finalCommand.AddRange(imageCommand);
            finalCommand.AddRange(EscPosCommands.FullCut());

            if (connType == "2")
            {
                Console.Write("Enter Printer IP Address (as seen on Self-Test): ");
                string ip = Console.ReadLine() ?? "192.168.1.150";
                DirectPrinterConnection.PRINTER_IP = ip;

                Console.WriteLine($"🖨️ Sending to WiFi printer at {DirectPrinterConnection.PRINTER_IP}...");
                if (DirectPrinterConnection.SendRawCommand(finalCommand.ToArray()))
                {
                    Console.WriteLine("✅ Tamil Receipt Printed Successfully via WiFi!");
                }
                else
                {
                    Console.WriteLine($"❌ WiFi Printing failed. Check if printer IP {DirectPrinterConnection.PRINTER_IP} is reachable.");
                    Console.WriteLine("   (Hint: Ensure your PC is on the same WiFi network)");
                }
            }
            else
            {
                Console.WriteLine("🖨️ Sending to Windows USB printer...");
                if (WindowsPrintAPI.PrintToPrinterUTF8("TVS-E RP 3230", finalCommand.ToArray()))
                {
                    Console.WriteLine("✅ Tamil Receipt Printed Successfully via USB!");
                }
                else
                {
                    Console.WriteLine("❌ Printing failed. Check if printer 'TVS-E RP 3230' is installed.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }

    static void PrintTamilDirectText()
    {
         Console.WriteLine("🖨️ Sending Direct Tamil UTF-8 Text...");
         Console.WriteLine("   Warning: This only works if your printer has Tamil fonts built-in.");
         
         var sb = new StringBuilder();
         sb.AppendLine("தமிழ்நாடு ஸ்டோர்");
         sb.AppendLine("எண். 45, அண்ணா சாலை");
         sb.AppendLine("சென்னை, தமிழ்நாடு - 600002");
         sb.AppendLine("--------------------------------");
         sb.AppendLine("பொருள்              விலை");
         sb.AppendLine("--------------------------------");
         sb.AppendLine("பருத்தி சட்டை        599.00");
         sb.AppendLine("ஜீன்ஸ் பேண்ட்        1250.00");
         sb.AppendLine("--------------------------------");
         sb.AppendLine("மொத்தம்:            1849.00");
         sb.AppendLine("--------------------------------");
         sb.AppendLine("நன்றி! மீண்டும் வருக!");
         sb.AppendLine("\n\n");
         
         byte[] utf8Bytes = Encoding.UTF8.GetBytes(sb.ToString());
         
         var cmd = new List<byte>();
         cmd.AddRange(EscPosCommands.Reset());
         cmd.AddRange(utf8Bytes);
         cmd.AddRange(EscPosCommands.FullCut());
         
         if (WindowsPrintAPI.PrintToPrinterUTF8("TVS-E RP 3230", cmd.ToArray()))
         {
             Console.WriteLine("✅ Sent Tamil text bytes. Check the printer.");
         }
         else
         {
             Console.WriteLine("❌ Failed to send text.");
         }
    }

    static void PrintTamilReceiptWiFi()
    {
        Console.WriteLine("\n📶 Quick WiFi Tamil Print (Direct 10.58.9.138)\n");
        string ip = "10.58.9.138";
        DirectPrinterConnection.PRINTER_IP = ip;

        // Prepare sample data
        var data = new TamilBillToImageConverter.BillData
        {
            StoreName = "தமிழ்நாடு ஸ்டோர்",
            Address1 = "எண். 45, அண்ணா சாலை",
            Address2 = "சென்னை, தமிழ்நாடு - 600002",
            Items = new List<TamilBillToImageConverter.BillItem>
            {
                new TamilBillToImageConverter.BillItem("பருத்தி சட்டை", "1", "599.00"),
                new TamilBillToImageConverter.BillItem("ஜீன்ஸ் பேண்ட்", "1", "1250.00"),
                new TamilBillToImageConverter.BillItem("தோல் பணப்பைகள்", "1", "450.00")
            },
            TotalAmount = "2,299.00",
            IncludeQRCode = true
        };

        Console.WriteLine($"📝 Converting Tamil bill to printer image for WiFi {ip}...");
        
        try
        {
            byte[] imageCommand = TamilBillToImageConverter.ConvertToEscPosImage(data);
            
            var finalCommand = new List<byte>();
            finalCommand.AddRange(EscPosCommands.Reset());
            finalCommand.AddRange(imageCommand);
            finalCommand.AddRange(EscPosCommands.FullCut());

            Console.WriteLine($"🖨️ Sending to WiFi printer at {DirectPrinterConnection.PRINTER_IP}...");
            if (DirectPrinterConnection.SendRawCommand(finalCommand.ToArray()))
            {
                Console.WriteLine("✅ Tamil Receipt Printed Successfully via WiFi!");
            }
            else
            {
                Console.WriteLine($"❌ WiFi Printing failed. Check if printer IP {DirectPrinterConnection.PRINTER_IP} is reachable.");
                Console.WriteLine("   (Hint: Ensure your PC is on the same WiFi network and Hotspot is ON)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }

    static void SaveWiFiGuideAsPdf()
    {
        Console.WriteLine("\n📄 Converting WiFi Configuration Guide to PDF...\n");
        
        string mdPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WIFI_CONFIG_GUIDE.md");
        
        // Check current directory if not found in bin
        if (!File.Exists(mdPath))
        {
            mdPath = Path.Combine(Directory.GetCurrentDirectory(), "WIFI_CONFIG_GUIDE.md");
        }

        if (!File.Exists(mdPath))
        {
            Console.WriteLine("❌ Error: WIFI_CONFIG_GUIDE.md not found in the project folder.");
            return;
        }

        try
        {
            string content = File.ReadAllText(mdPath);
            string desktopPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts");
            string pdfName = "TVS_RP3230_WiFi_Guide.pdf";
            string fullPath = Path.Combine(desktopPath, pdfName);

            string savedPath = PdfPosBillGenerator.SaveReceiptAsPdf(content, fullPath);

            if (savedPath != null)
            {
                Console.WriteLine("✅ WiFi Configuration Guide successfully converted to PDF!");
                Console.WriteLine($"   Location: {savedPath}");
            }
            else
            {
                Console.WriteLine("❌ Failed to create PDF file.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error during conversion: {ex.Message}");
        }
    }

    static void DrawItem(System.Drawing.Graphics g, System.Drawing.Font f, System.Drawing.Brush b, ref float y, string name, string qty, string price)
    {
        var leftFormat = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Near };
        var centerFormat = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center };
        var rightFormat = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Far };

        g.DrawString(name, f, b, new System.Drawing.RectangleF(10, y, 250, 25), leftFormat);
        g.DrawString(qty, f, b, new System.Drawing.RectangleF(260, y, 100, 25), centerFormat);
        g.DrawString(price, f, b, new System.Drawing.RectangleF(370, y, 196, 25), rightFormat);
        y += 25;
    }
}
