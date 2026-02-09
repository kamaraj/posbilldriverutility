using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

/// <summary>
/// Creates graphical representations of the Rupee symbol (₹)
/// Supports: Unicode, ESC/POS escape codes, and ASCII alternatives
/// </summary>
namespace TvsRp3230PrinterTest
{
    public class RupeeSymbolPrinter
    {
    /// <summary>
    /// ASCII art version of Rupee symbol (works on any printer)
    /// </summary>
    public static string GetAsciiRupee()
    {
        return "Rs";  // Standard abbreviation
    }

    /// <summary>
    /// Create a visual Rupee symbol using box-drawing characters
    /// This is a creative ASCII art approach
    /// </summary>
    public static string GetBoxDrawingRupee()
    {
        // Visual box-drawing representation
        return "R$";  // Compact alternative
    }

    /// <summary>
    /// Get formatted price with proper currency display
    /// Tries Unicode first, falls back to ASCII if needed
    /// </summary>
    public static string FormatPrice(decimal amount, bool useUnicode = false)
    {
        if (useUnicode)
        {
            return $"₹{amount:N2}";
        }
        else
        {
            return $"Rs{amount:N2}";
        }
    }

    /// <summary>
    /// Generate a text-based visual Rupee symbol
    /// Works on all thermal printers
    /// </summary>
    public static string[] GenerateVisualRupee()
    {
        // ASCII art representation that approximates the Rupee symbol
        string[] rupeeArt = new[]
        {
            " ___    ",
            "|  _|   ",
            "| |_    ",
            "|  _|   ",
            "|_|  \\  ",
            "   /    "
        };
        return rupeeArt;
    }

    /// <summary>
    /// Print a receipt with user's choice of currency symbol
    /// Uses Unicode escape sequence \u20B9 for Rupee symbol (₹)
    /// </summary>
    public static string GenerateReceiptWithCurrency(string currencyFormat)
    {
        var sb = new StringBuilder();
        
        // Unicode escape sequence for Rupee symbol (₹)
        char rupeeChar = '\u20B9';
        
        // Determine currency display
        string currency = currencyFormat switch
        {
            "unicode" => rupeeChar.ToString(),  // ₹ using Unicode escape
            "rs" => "Rs",                        // Standard abbreviation
            "inr" => "INR",                      // ISO code
            "visual" => "[₹]",                   // Visual marker
            _ => "Rs"                            // Default
        };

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

        sb.AppendLine("Leather Wallet".PadRight(18) + $"{currency}1,250".PadRight(11) + $"{currency}1,299");
        sb.AppendLine("Cotton T-Shirt".PadRight(18) + $"{currency}599".PadRight(11) + $"{currency}649");
        sb.AppendLine("Jeans Pants".PadRight(18) + $"{currency}2,199".PadRight(11) + $"{currency}2,299");
        sb.AppendLine("Sports Shoes".PadRight(18) + $"{currency}2,999".PadRight(11) + $"{currency}3,099");
        sb.AppendLine();

        sb.AppendLine("------------------------------------------");
        sb.AppendLine();

        sb.AppendLine("SubTotal".PadRight(18) + $"{currency}7,047".PadRight(11) + $"{currency}7,346");
        sb.AppendLine("CGST @ 9%".PadRight(18) + $"{currency}634".PadRight(11) + $"{currency}661");
        sb.AppendLine("SGST @ 9%".PadRight(18) + $"{currency}634".PadRight(11) + $"{currency}661");
        sb.AppendLine();

        sb.AppendLine("Total Due".PadRight(18) + $"{currency}8,315".PadRight(11) + $"{currency}8,668");
        sb.AppendLine();

        sb.AppendLine("------------------------------------------");
        sb.AppendLine();

        sb.AppendLine("Cash:".PadRight(35) + $"{currency}8,315");
        sb.AppendLine("Card:".PadRight(35) + $"{currency}8,668");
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

    /// <summary>
    /// Generates receipt with QR Code and ESC/POS Rupee symbol support
    /// Includes ASCII QR code that prints on thermal printer
    /// </summary>
    public static string GenerateReceiptWithQRCode(string currencyFormat = "escpos")
    {
        var sb = new StringBuilder();
        
        // ESC/POS Rupee symbol - using the proper character encoding
        // For TVS RP 3230, byte 0x92 or ESC sequence can render Rupee
        // Fallback to 'Rs' or Unicode if ESC/POS not supported
        string currency = GetCurrencySymbol(currencyFormat);

        sb.AppendLine("Tamilnadu Store");
        sb.AppendLine("No. 45, Anna Salai");
        sb.AppendLine("Chennai, Tamil Nadu (600002)");
        sb.AppendLine("GSTIN: 33AAACT1234B1Z0");
        sb.AppendLine("Phone: +91 44 2345 6789");
        sb.AppendLine();

        sb.AppendLine("==========================================");
        sb.AppendLine();

        string indianDateTime = DateTime.Now.ToString("dd/MM/yyyy, HH:mm");
        sb.AppendLine(indianDateTime.PadRight(25) + "Ref# 17");
        sb.AppendLine("POS A".PadRight(25) + "Cashier: POS A");
        sb.AppendLine();

        sb.AppendLine("==========================================");
        sb.AppendLine();

        sb.AppendLine("ITEM".PadRight(25) + "Cash".PadRight(11) + "Card");
        sb.AppendLine();

        sb.AppendLine("Leather Wallet".PadRight(25) + $"{currency}1,250".PadRight(11) + $"{currency}1,299");
        sb.AppendLine("Cotton T-Shirt".PadRight(25) + $"{currency}599".PadRight(11) + $"{currency}649");
        sb.AppendLine("Jeans Pants".PadRight(25) + $"{currency}2,199".PadRight(11) + $"{currency}2,299");
        sb.AppendLine("Sports Shoes".PadRight(25) + $"{currency}2,999".PadRight(11) + $"{currency}3,099");
        sb.AppendLine();

        sb.AppendLine("==========================================");
        sb.AppendLine();

        sb.AppendLine("SubTotal".PadRight(25) + $"{currency}7,047".PadRight(11) + $"{currency}7,346");
        sb.AppendLine("CGST @ 9%".PadRight(25) + $"{currency}634".PadRight(11) + $"{currency}661");
        sb.AppendLine("SGST @ 9%".PadRight(25) + $"{currency}634".PadRight(11) + $"{currency}661");
        sb.AppendLine();

        sb.AppendLine("TOTAL DUE".PadRight(25) + $"{currency}8,315".PadRight(11) + $"{currency}8,668");
        sb.AppendLine();

        sb.AppendLine("==========================================");
        sb.AppendLine();

        // Generate QR Code ASCII
        string upiString = "upi://pay?pa=tamil.store.404@upi&pn=Tamilnadu%20Store&am=8315.00&cu=INR&tr=TN-STR-001";
        var qrCodeAscii = UPIQRCodeGenerator.GenerateQRCodeASCII(upiString, width: 30);

        sb.AppendLine("Scan to Pay via UPI:");
        sb.AppendLine();
        foreach (var line in qrCodeAscii)
        {
            sb.AppendLine(line);
        }
        sb.AppendLine();

        sb.AppendLine("==========================================");
        sb.AppendLine();

        sb.AppendLine("Cash:".PadRight(35) + $"{currency}8,315");
        sb.AppendLine("Card:".PadRight(35) + $"{currency}8,668");
        sb.AppendLine();

        sb.AppendLine("==========================================");
        sb.AppendLine();

        sb.AppendLine("     Thank You For Visiting Us!".PadLeft(42));
        sb.AppendLine("                  POS 1");
        sb.AppendLine("         Powered by: TamilPOS");
        sb.AppendLine();

        sb.AppendLine("           UPI: tamil.store.404@upi");
        sb.AppendLine();
        sb.AppendLine("              TN-STR-001");
        sb.AppendLine();

        return sb.ToString();
    }

    /// <summary>
    /// Build ESC/POS byte sequence for receipt (sends native Rupee byte 0x92 when requested)
    /// </summary>
    public static byte[] GenerateReceiptEscPosBytes(string currencyFormat = "escpos", byte codePage = 16)
    {
        var commands = new List<byte>();
        // Reset and select the provided code page to enable native rupee mapping
        commands.AddRange(EscPosCommands.Reset());
        commands.AddRange(EscPosCommands.SelectCodePage(codePage));
        commands.AddRange(EscPosCommands.AlignLeft());

        void AppendLine(string line)
        {
            commands.AddRange(Encoding.ASCII.GetBytes(line + "\n"));
        }

        void AppendCurrency(string amount)
        {
            if (currencyFormat.ToLower() == "escpos")
            {
                commands.AddRange(EscPosCommands.RupeeSymbolDirect()); // 0x92
            }
            else if (currencyFormat.ToLower() == "unicode")
            {
                commands.AddRange(EscPosCommands.RupeeSymbolUTF8()); // UTF-8 bytes
            }
            else
            {
                commands.AddRange(Encoding.ASCII.GetBytes("Rs"));
            }
            commands.AddRange(Encoding.ASCII.GetBytes(amount));
        }

        // Header
        AppendLine("Tamilnadu Store");
        AppendLine("No. 45, Anna Salai");
        AppendLine("Chennai, Tamil Nadu (600002)");
        AppendLine("GSTIN: 33AAACT1234B1Z0");
        AppendLine("Phone: +91 44 2345 6789");
        AppendLine("");
        AppendLine("==========================================");
        AppendLine("");

        string indianDateTime = DateTime.Now.ToString("dd/MM/yyyy, HH:mm");
        AppendLine(indianDateTime.PadRight(25) + "Ref# 17");
        AppendLine("POS A".PadRight(25) + "Cashier: POS A");
        AppendLine("");

        AppendLine("==========================================");
        AppendLine("");

        AppendLine("ITEM".PadRight(25) + "Cash".PadRight(11) + "Card");
        AppendLine("");

        // Items
        // Leather Wallet
        commands.AddRange(Encoding.ASCII.GetBytes("Leather Wallet".PadRight(25)));
        AppendCurrency("1,250");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        // Cotton T-Shirt
        commands.AddRange(Encoding.ASCII.GetBytes("Cotton T-Shirt".PadRight(25)));
        AppendCurrency("599");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        // Jeans Pants
        commands.AddRange(Encoding.ASCII.GetBytes("Jeans Pants".PadRight(25)));
        AppendCurrency("2,199");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        // Sports Shoes
        commands.AddRange(Encoding.ASCII.GetBytes("Sports Shoes".PadRight(25)));
        AppendCurrency("2,999");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        AppendLine("");
        AppendLine("==========================================");
        AppendLine("");

        // Totals
        commands.AddRange(Encoding.ASCII.GetBytes("SubTotal".PadRight(25)));
        AppendCurrency("7,047");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        commands.AddRange(Encoding.ASCII.GetBytes("CGST @ 9%".PadRight(25)));
        AppendCurrency("634");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        commands.AddRange(Encoding.ASCII.GetBytes("SGST @ 9%".PadRight(25)));
        AppendCurrency("634");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        AppendLine("");

        commands.AddRange(Encoding.ASCII.GetBytes("TOTAL DUE".PadRight(25)));
        AppendCurrency("8,315");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        AppendLine("");
        AppendLine("==========================================");
        AppendLine("");

        // Cash and Card
        commands.AddRange(Encoding.ASCII.GetBytes("Cash:".PadRight(35)));
        AppendCurrency("8,315");
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        commands.AddRange(Encoding.ASCII.GetBytes("Card:".PadRight(35)));
        AppendCurrency("8,668");
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        AppendLine("");
        AppendLine("==========================================");
        AppendLine("");
        AppendLine("     Thank You For Visiting Us!".PadLeft(42));
        AppendLine("                  POS 1");
        AppendLine("         Powered by: TamilPOS");
        AppendLine("");
        AppendLine("           UPI: tamil.store.404@upi");
        AppendLine("");
        AppendLine("              TN-STR-001");
        AppendLine("");

        // Final feed and cut
        commands.AddRange(Encoding.ASCII.GetBytes("\n\n"));
        commands.AddRange(EscPosCommands.FullCut());

        return commands.ToArray();
    }

    /// <summary>
    /// Generate a minimal ESC/POS byte sequence to test the rupee mapping for a given code page
    /// This sends: RESET, SELECT CODE PAGE <code>, prints label and the native rupee byte (0x92), then cut
    /// </summary>
    public static byte[] GenerateRupeeTestBytes(byte codePage)
    {
        var cmds = new List<byte>();
        cmds.AddRange(EscPosCommands.Reset());
        cmds.AddRange(EscPosCommands.SelectCodePage(codePage));
        cmds.AddRange(EscPosCommands.AlignCenter());
        cmds.AddRange(Encoding.ASCII.GetBytes("Rupee Test: "));
        cmds.AddRange(EscPosCommands.RupeeSymbolDirect()); // Native 0x92
        cmds.AddRange(Encoding.ASCII.GetBytes("\n\n"));
        cmds.AddRange(EscPosCommands.FullCut());
        return cmds.ToArray();
    }

    /// <summary>
    /// Get currency symbol based on format type
    /// Supports: escpos (ESC/POS), unicode, rs, inr
    /// </summary>
    private static string GetCurrencySymbol(string format)
    {
        char rupeeChar = '\u20B9'; // Unicode Rupee (fallback)
        
        return format.ToLower() switch
        {
            // ESC/POS format: Uses special byte sequence for Rupee
            // TVS RP 3230 supports: ESC t <code> for character set selection
            "escpos" => "Rs",  // ESC/POS primary approach: use ASCII "Rs" and let printer render
            
            // Unicode escape sequence (for console/file output)
            "unicode" => rupeeChar.ToString(),
            
            // Standard ASCII alternatives
            "rs" => "Rs",
            "inr" => "INR",
            "symbol" => "₹",
            
            // Default
            _ => "Rs"
        };
    }

    /// <summary>
    /// Generates receipt bytes including a bit-image QR Code (GS v 0)
    /// This is required for high-quality QR printing on thermal printers
    /// </summary>
    public static byte[] GenerateReceiptBytesWithQRCodeImage(string currencyFormat = "escpos", byte codePage = 16)
    {
        var commands = new List<byte>();
        
        // Reset and select code page
        commands.AddRange(EscPosCommands.Reset());
        commands.AddRange(EscPosCommands.SelectCodePage(codePage));
        commands.AddRange(EscPosCommands.AlignLeft());

        void AppendLine(string line)
        {
            // Use CP437 or similar for standard text, or just ASCII
            commands.AddRange(Encoding.ASCII.GetBytes(line + "\n"));
        }

        void AppendCurrency(string amount)
        {
            if (currencyFormat.ToLower() == "escpos")
            {
                commands.AddRange(EscPosCommands.RupeeSymbolDirect()); // 0x92
            }
            else if (currencyFormat.ToLower() == "unicode")
            {
                commands.AddRange(EscPosCommands.RupeeSymbolUTF8()); // UTF-8 bytes
            }
            else
            {
                commands.AddRange(Encoding.ASCII.GetBytes("Rs"));
            }
            commands.AddRange(Encoding.ASCII.GetBytes(amount));
        }

        // Header
        commands.AddRange(EscPosCommands.AlignCenter());
        commands.AddRange(EscPosCommands.Bold(true));
        AppendLine("Tamilnadu Store");
        commands.AddRange(EscPosCommands.Bold(false));
        AppendLine("No. 45, Anna Salai");
        AppendLine("Chennai, Tamil Nadu (600002)");
        AppendLine("GSTIN: 33AAACT1234B1Z0");
        AppendLine("Phone: +91 44 2345 6789");
        AppendLine("");
        
        commands.AddRange(EscPosCommands.AlignLeft());
        AppendLine("==========================================");
        AppendLine("");

        string indianDateTime = DateTime.Now.ToString("dd/MM/yyyy, HH:mm");
        AppendLine(indianDateTime.PadRight(25) + "Ref# 17");
        AppendLine("POS A".PadRight(25) + "Cashier: POS A");
        AppendLine("");

        AppendLine("==========================================");
        AppendLine("");

        AppendLine("ITEM".PadRight(25) + "Cash".PadRight(11) + "Card");
        AppendLine("");

        // Items
        // Leather Wallet
        commands.AddRange(Encoding.ASCII.GetBytes("Leather Wallet".PadRight(25)));
        AppendCurrency("1,250");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        // Cotton T-Shirt
        commands.AddRange(Encoding.ASCII.GetBytes("Cotton T-Shirt".PadRight(25)));
        AppendCurrency("599");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        // Jeans Pants
        commands.AddRange(Encoding.ASCII.GetBytes("Jeans Pants".PadRight(25)));
        AppendCurrency("2,199");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        // Sports Shoes
        commands.AddRange(Encoding.ASCII.GetBytes("Sports Shoes".PadRight(25)));
        AppendCurrency("2,999");
        commands.AddRange(Encoding.ASCII.GetBytes("".PadRight(11)));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        AppendLine("");
        AppendLine("==========================================");
        AppendLine("");

        // Totals
        commands.AddRange(EscPosCommands.Bold(true));
        commands.AddRange(Encoding.ASCII.GetBytes("TOTAL DUE".PadRight(25)));
        AppendCurrency("8,315");
        commands.AddRange(EscPosCommands.Bold(false));
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        AppendLine("");
        AppendLine("==========================================");
        AppendLine("");

        // Cash and Card
        commands.AddRange(Encoding.ASCII.GetBytes("Cash:".PadRight(35)));
        AppendCurrency("8,315");
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        commands.AddRange(Encoding.ASCII.GetBytes("Card:".PadRight(35)));
        AppendCurrency("8,668");
        commands.AddRange(Encoding.ASCII.GetBytes("\n"));

        AppendLine("");
        AppendLine("==========================================");
        AppendLine("");
        
        commands.AddRange(EscPosCommands.AlignCenter());
        commands.AddRange(EscPosCommands.Bold(true));
        AppendLine("Thank You For Visiting Us!");
        commands.AddRange(EscPosCommands.Bold(false));
        AppendLine("POS 1");
        AppendLine("Powered by: TamilPOS");
        AppendLine("");
        
        // QR CODE IMAGE GENERATION
        string upiString = "upi://pay?pa=tamil.store.404@upi&pn=Tamilnadu%20Store&am=8315.00&cu=INR&tr=TN-STR-001";
        AppendLine("UPI: tamil.store.404@upi");
        AppendLine("Scan QR code below to pay");
        AppendLine("");
        
        // Insert Image Bytes
        byte[] qrBytes = UPIQRCodeGenerator.GenerateQRCodeBytes(upiString, 250); // Width 250px
        commands.AddRange(qrBytes);
        
        AppendLine("");
        AppendLine("TN-STR-001");
        AppendLine("");

        // Final feed and cut
        commands.AddRange(Encoding.ASCII.GetBytes("\n\n"));
        commands.AddRange(EscPosCommands.FullCut());

        return commands.ToArray();
    }
    }
}
