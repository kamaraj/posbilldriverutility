using ZXing;
using System.IO;

namespace TvsRp3230PrinterTest
{
    public class UPIQRCodeGenerator
    {
    /// <summary>
    /// Generates UPI QR Code from payment parameters
    /// </summary>
    public static string GenerateUPIQRCode(
        string upiId,
        string payeeName,
        decimal amount,
        string transactionRef,
        string description)
    {
        // Create UPI payment string
        string upiString = $"upi://pay?pa={upiId}&pn={Uri.EscapeDataString(payeeName)}&tr={transactionRef}&tn={Uri.EscapeDataString(description)}&am={amount:F2}&cu=INR";

        Console.WriteLine($"UPI String: {upiString}");

        return upiString;
    }

    /// <summary>
    /// Converts UPI string to ASCII QR code for thermal printer
    /// </summary>
    public static List<string> GenerateQRCodeASCII(string upiString, int width = 40)
    {
        var asciiLines = new List<string>();
        
        try
        {
            var writer = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new global::ZXing.Common.EncodingOptions
                {
                    Width = width,
                    Height = width,
                    Margin = 1
                }
            };

            var pixelData = writer.Write(upiString);

            // Convert pixel data to ASCII art
            for (int y = 0; y < pixelData.Height; y++)
            {
                string line = "";
                for (int x = 0; x < pixelData.Width; x++)
                {
                    int pixelIndex = y * pixelData.Width + x;
                    // Check if pixel is black (assuming 0 = black, 255 = white in grayscale)
                    bool isBlack = pixelData.Pixels[pixelIndex * 4] < 128; // Check R channel
                    line += isBlack ? "██" : "  ";
                }
                asciiLines.Add(line);
            }

            Console.WriteLine("QR Code generated successfully in ASCII format.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating QR code: {ex.Message}");
            // Return placeholder if QR generation fails
            asciiLines.Add("  [QR CODE]");
        }

        return asciiLines;
    }

    /// <summary>
    /// Generates QR Code as ESC/POS bit image commands (GS v 0)
    /// </summary>
    public static byte[] GenerateQRCodeBytes(string upiString, int width = 200)
    {
        try
        {
            var writer = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new global::ZXing.Common.EncodingOptions
                {
                    Width = width,
                    Height = width,
                    Margin = 0
                }
            };

            var pixelData = writer.Write(upiString);

            // Convert raw pixels (BGRA) into ESC/POS raster bit image command
            return EscPosCommands.PrintBitmap(pixelData.Pixels, pixelData.Width, pixelData.Height);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating QR code image: {ex.Message}");
            return new byte[0];
        }
    }
    }
}
