# TVS RP 3230 Printer Test Utility

A comprehensive C# console application for testing and printing receipts on the TVS-E RP 3230 thermal printer.

## Features

- **Text & Image Printing Guarantee**: Uses specialized rendering to convert receipts into images before printing, ensuring correct layout and font rendering on thermal printers.
- **Support for Tamil Language**: Generates Tamil receipts by rendering Unicode text to images (using Nirmala UI font) and converting them to ESC/POS bitmap commands.
- **QR Code Printing**: Generates scannable UPI QR codes as high-quality bitmap images.
- **Direct Printing**: Supports direct connection via COM port or Windows Print Spooler.
- **Multiple Currency Formats**: Configurable for Rupee symbol (₹), "Rs", or "INR".
- **PDF Export**: Can save receipts as PDF files using PdfSharp.

## Requirements

- .NET 8.0 SDK or Runtime
- Windows OS (for GDI+ and Windows Print API support)
- TVS RP 3230 (or compatible ESC/POS thermal printer)

## Setup

1. Install the TVS RP 3230 printer drivers.
2. Build the project:
   ```bash
   dotnet build
   ```
3. Run the utility:
   ```bash
   dotnet run
   ```

## Usage

Select options from the main menu:
- **Option 3**: Print a standard test bill with UPI QR code.
- **Option 9**: Print a sample receipt in Tamil (Image Mode).
- **Option 4**: Save receipts to PDF for digital records.

## Troubleshooting

- If Tamil text prints as boxes/question marks, ensure you are using Option 9 (Image Mode).
- If the printer does not cut paper, check the `EscPosCommands.FullCut()` implementation.
