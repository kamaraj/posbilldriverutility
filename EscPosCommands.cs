namespace TvsRp3230PrinterTest
{
    public static class EscPosCommands
    {
    public const byte ESC = 0x1B;
    public const byte GS = 0x1D;

    // Text formatting
    public static byte[] Bold(bool enable) => new[] { ESC, (byte)'E', (byte)(enable ? 1 : 0) };
    public static byte[] Underline(bool enable) => new[] { ESC, (byte)'-', (byte)(enable ? 1 : 0) };
    public static byte[] DoubleHeight() => new[] { ESC, (byte)'!', (byte)0x10 };
    public static byte[] DoubleWidth() => new[] { ESC, (byte)'!', (byte)0x20 };
    public static byte[] NormalSize() => new[] { ESC, (byte)'!', (byte)0x00 };

    // Alignment
    public static byte[] AlignLeft() => new[] { ESC, (byte)'a', (byte)0 };
    public static byte[] AlignCenter() => new[] { ESC, (byte)'a', (byte)1 };
    public static byte[] AlignRight() => new[] { ESC, (byte)'a', (byte)2 };

    // Paper cut
    public static byte[] FullCut() => new[] { GS, (byte)'V', (byte)0 };
    public static byte[] PartialCut() => new[] { GS, (byte)'V', (byte)1 };

    // Reset
    public static byte[] Reset() => new[] { ESC, (byte)'@' };

    // Character set selection for Rupee symbol
    // TVS RP 3230 supports specific code pages
    public static byte[] SelectCodePageIndian() => new[] { ESC, (byte)'t', (byte)16 };  // Code page 16 (some printers)
    public static byte[] SelectCodePageCP1252() => new[] { ESC, (byte)'t', (byte)32 };  // Windows Latin-1

    // Generic selector to try arbitrary code pages
    public static byte[] SelectCodePage(byte code) => new[] { ESC, (byte)'t', code };
    
    // Direct Rupee symbol (0x92 works in some code pages)
    public static byte[] RupeeSymbolDirect() => new[] { (byte)0x92 };
    
    // UTF-8 Rupee symbol (Unicode U+20B9 encoded as UTF-8: E2 82 B9)
    public static byte[] RupeeSymbolUTF8() => new[] { (byte)0xE2, (byte)0x82, (byte)0xB9 };

    /// <summary>
    /// Generates ESC/POS command to print a raster bit image (GS v 0)
    /// </summary>
    /// <param name="pixels">Raw pixel data (4 bytes per pixel: B, G, R, A)</param>
    /// <param name="width">Image width in pixels</param>
    /// <param name="height">Image height in pixels</param>
    public static byte[] PrintBitmap(byte[] pixels, int width, int height)
    {
        // Raster mode '0' (Normal)
        // Command: GS v 0 m xL xH yL yH d1...dk
        List<byte> commands = new List<byte>();
        
        // Width in bytes (rounded up)
        int widthBytes = (width + 7) / 8;
        
        // Header
        commands.Add(GS);
        commands.Add((byte)'v');
        commands.Add((byte)'0');
        commands.Add((byte)0); // m=0 (Normal)
        
        // xL, xH (Width in bytes)
        commands.Add((byte)(widthBytes % 256));
        commands.Add((byte)(widthBytes / 256));
        
        // yL, yH (Height in dots)
        commands.Add((byte)(height % 256));
        commands.Add((byte)(height / 256));
        
        // Data
        // Convert 32-bit (RGBA/BGRA) pixels to 1-bit monochrome
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < widthBytes; x++)
            {
                byte slice = 0;
                for (int b = 0; b < 8; b++)
                {
                    int pixelX = x * 8 + b;
                    if (pixelX < width)
                    {
                        int pixelIdx = (y * width + pixelX) * 4;
                        // Check if pixel is dark (luminance or just R/G/B channel)
                        // Assuming white background (high values) and black text (low values)
                        // 1 = Black, 0 = White in ESC/POS
                        byte r = pixels[pixelIdx];   // B
                        byte g = pixels[pixelIdx + 1]; // G
                        byte bl = pixels[pixelIdx + 2]; // R
                        
                        // Simple luminance - threshold at 180 for bolder Tamil text
                        bool isBlack = ((r + g + bl) / 3) < 180;
                        
                        if (isBlack)
                        {
                            slice |= (byte)(1 << (7 - b));
                        }
                    }
                }
                commands.Add(slice);
            }
        }
        
        return commands.ToArray();
    }
    }
}
