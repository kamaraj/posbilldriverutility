using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace TvsRp3230PrinterTest
{
    public class TamilBillToImageConverter
    {
    private const int PRINTER_WIDTH_PX = 576; // Standard 80mm printer width at 203 DPI
    private const string DEFAULT_TAMIL_FONT = "Nirmala UI";

    public class BillItem
    {
        public string Name { get; set; }
        public string Quantity { get; set; }
        public string Price { get; set; }

        public BillItem(string name, string qty, string price)
        {
            Name = name;
            Quantity = qty;
            Price = price;
        }
    }

    public class BillData
    {
        public string StoreName { get; set; } = "தமிழ்நாடு ஸ்டோர்";
        public string Address1 { get; set; } = "எண். 45, அண்ணா சாலை";
        public string Address2 { get; set; } = "சென்னை, தமிழ்நாடு - 600002";
        public string Phone { get; set; } = "+91 44 2345 6789";
        public string BillNumber { get; set; } = "101";
        public List<BillItem> Items { get; set; } = new List<BillItem>();
        public string TotalLabel { get; set; } = "மொத்தம்:";
        public string TotalAmount { get; set; } = "0.00";
        public string FooterMessage { get; set; } = "நன்றி! மீண்டும் வருக!";
        public string PoweredBy { get; set; } = "தயாரிப்பு: தமிழ் POS";
        public bool IncludeQRCode { get; set; } = true;
        public string UPIId { get; set; } = "tamil.store.404@upi";
    }

    /// <summary>
    /// Converts bill data into ESC/POS compatible byte array (via Image)
    /// </summary>
    public static byte[] ConvertToEscPosImage(BillData data)
    {
        using (Bitmap bitmap = CreateBillBitmap(data))
        {
            // Lock bitmap to get raw pixel data
            var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            var bmpData = bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            
            int bytesCount = Math.Abs(bmpData.Stride) * bmpData.Height;
            byte[] rgbValues = new byte[bytesCount];
            Marshal.Copy(bmpData.Scan0, rgbValues, 0, bytesCount);
            bitmap.UnlockBits(bmpData);

            // Convert raw pixels to ESC/POS raster bit image command
            return EscPosCommands.PrintBitmap(rgbValues, rect.Width, rect.Height);
        }
    }

    /// <summary>
    /// Renders the bill to a Bitmap
    /// </summary>
    public static Bitmap CreateBillBitmap(BillData data)
    {
        // Estimate height (can be dynamic)
        int estimatedHeight = 350 + (data.Items.Count * 30) + (data.IncludeQRCode ? 300 : 0);
        Bitmap bitmap = new Bitmap(PRINTER_WIDTH_PX, estimatedHeight);
        
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            // For thermal printers (1-bit), anti-aliasing can cause "noise" or "fuzziness".
            // SingleBitPerPixelGridFit produces the sharpest results for 203 DPI heads.
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.Clear(Color.White);

            float y = 10;
            float margin = 10;
            float printableWidth = PRINTER_WIDTH_PX - (margin * 2);

            // Font loading - slightly increased sizes for better clarity
            Font fontHeader = GetFont(DEFAULT_TAMIL_FONT, 22, FontStyle.Bold);  // Increased from 20
            Font fontRegular = GetFont(DEFAULT_TAMIL_FONT, 13, FontStyle.Regular); // Increased from 12
            Font fontBold = GetFont(DEFAULT_TAMIL_FONT, 13, FontStyle.Bold);       // Increased from 12
            Font fontSmall = GetFont(DEFAULT_TAMIL_FONT, 11, FontStyle.Regular);  // Increased from 10

            Brush brush = Brushes.Black;
            StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat leftFormat = new StringFormat { Alignment = StringAlignment.Near };
            StringFormat rightFormat = new StringFormat { Alignment = StringAlignment.Far };

            // Header - Store Name
            g.DrawString(data.StoreName, fontHeader, brush, new RectangleF(0, y, PRINTER_WIDTH_PX, 40), centerFormat);
            y += 45;

            // Address Lines
            g.DrawString(data.Address1, fontRegular, brush, new RectangleF(0, y, PRINTER_WIDTH_PX, 25), centerFormat);
            y += 25;
            g.DrawString(data.Address2, fontRegular, brush, new RectangleF(0, y, PRINTER_WIDTH_PX, 25), centerFormat);
            y += 25;
            g.DrawString("தொலைபேசி: " + data.Phone, fontRegular, brush, new RectangleF(0, y, PRINTER_WIDTH_PX, 25), centerFormat);
            y += 35;

            // Separator line
            g.DrawLine(Pens.Black, margin, y, PRINTER_WIDTH_PX - margin, y);
            y += 10;

            // Date and Bill Number
            string dateStr = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            g.DrawString($"தேதி: {dateStr}", fontSmall, brush, new RectangleF(margin, y, 300, 20), leftFormat);
            g.DrawString($"ரசீது: {data.BillNumber}", fontSmall, brush, new RectangleF(300, y, printableWidth - 300 + margin, 20), rightFormat);
            y += 30;

            // Table Header
            g.DrawLine(Pens.Black, margin, y, PRINTER_WIDTH_PX - margin, y);
            y += 5;
            g.DrawString("பொருள்", fontBold, brush, new RectangleF(margin, y, 280, 25), leftFormat);
            g.DrawString("அளவு", fontBold, brush, new RectangleF(300, y, 80, 25), centerFormat);
            g.DrawString("விலை", fontBold, brush, new RectangleF(390, y, printableWidth - 390 + margin, 25), rightFormat);
            y += 30;
            g.DrawLine(Pens.Black, margin, y, PRINTER_WIDTH_PX - margin, y);
            y += 10;

            // Items
            foreach (var item in data.Items)
            {
                g.DrawString(item.Name, fontRegular, brush, new RectangleF(margin, y, 280, 28), leftFormat);
                g.DrawString(item.Quantity, fontRegular, brush, new RectangleF(300, y, 80, 28), centerFormat);
                g.DrawString(item.Price, fontRegular, brush, new RectangleF(390, y, printableWidth - 390 + margin, 28), rightFormat);
                y += 30; // Increased spacing
            }

            y += 15;
            g.DrawLine(Pens.Black, margin, y, PRINTER_WIDTH_PX - margin, y);
            y += 15;

            // Totals
            g.DrawString(data.TotalLabel, fontBold, brush, new RectangleF(200, y, 180, 30), rightFormat);
            g.DrawString("₹" + data.TotalAmount, fontBold, brush, new RectangleF(390, y, printableWidth - 390 + margin, 30), rightFormat);
            y += 45;

            // Footer
            g.DrawString(data.FooterMessage, fontBold, brush, new RectangleF(0, y, PRINTER_WIDTH_PX, 30), centerFormat);
            y += 35;
            g.DrawString(data.PoweredBy, fontSmall, brush, new RectangleF(0, y, PRINTER_WIDTH_PX, 25), centerFormat);
            y += 30;

            // QR Code
            if (data.IncludeQRCode)
            {
                y += 10;
                string upiUrl = $"upi://pay?pa={data.UPIId}&pn={Uri.EscapeDataString(data.StoreName)}&am={data.TotalAmount}&cu=INR";
                using (Bitmap qrBitmap = CreateQRCode(upiUrl, 200))
                {
                    if (qrBitmap != null)
                    {
                        g.DrawImage(qrBitmap, (PRINTER_WIDTH_PX - 200) / 2, y);
                        y += 210;
                    }
                }
                g.DrawString("செலுத்த ஸ்கேன் செய்க", fontSmall, brush, new RectangleF(0, y, PRINTER_WIDTH_PX, 20), centerFormat);
                y += 20;
            }

            // Final check on height - if it's much smaller than bitmap, we should crop it
            // but for simple bills, returning the full estimated height usually works fine for thermal printers
            // as they just feed more paper.
        }

        return bitmap;
    }

    private static Bitmap CreateQRCode(string content, int size)
    {
        try
        {
            var writer = new ZXing.BarcodeWriterPixelData
            {
                Format = ZXing.BarcodeFormat.QR_CODE,
                Options = new ZXing.Common.EncodingOptions
                {
                    Height = size,
                    Width = size,
                    Margin = 1
                }
            };
            var pixelData = writer.Write(content);
            
            Bitmap bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb);
            var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
            try
            {
                Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }
            return bitmap;
        }
        catch
        {
            return null;
        }
    }

    private static Font GetFont(string family, float size, FontStyle style)
    {
        try
        {
            return new Font(family, size, style);
        }
        catch
        {
            return new Font("Arial", size, style);
        }
    }

    /// <summary>
    /// Saves the bill as a PNG image for preview
    /// </summary>
    public static string SaveBillAsImage(BillData data, string folderPath)
    {
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        string fileName = $"TamilBill_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        string fullPath = Path.Combine(folderPath, fileName);

        using (Bitmap bitmap = CreateBillBitmap(data))
        {
            bitmap.Save(fullPath, ImageFormat.Png);
        }

        return fullPath;
    }
    }
}
