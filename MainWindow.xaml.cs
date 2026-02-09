using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace TvsRp3230PrinterTest
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            RefreshPorts();
        }

        private void RefreshPorts()
        {
            try
            {
                string[] ports = SerialPort.GetPortNames();
                ComboPorts.ItemsSource = ports;
                if (ports.Length > 0) ComboPorts.SelectedIndex = 0;
            }
            catch { }
        }

        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (DashView == null) return;

            DashView.Visibility = Visibility.Collapsed;
            TamilView.Visibility = Visibility.Collapsed;
            SettingsView.Visibility = Visibility.Collapsed;
            HelpView.Visibility = Visibility.Collapsed;

            if (sender == NavBoard) DashView.Visibility = Visibility.Visible;
            else if (sender == NavTamil) TamilView.Visibility = Visibility.Visible;
            else if (sender == NavSettings) SettingsView.Visibility = Visibility.Visible;
            else if (sender == NavHelp) HelpView.Visibility = Visibility.Visible;
        }

        private void Log(string message, bool isError = false)
        {
            LogText.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
            LogText.Foreground = isError ? System.Windows.Media.Brushes.Tomato : (System.Windows.Media.SolidColorBrush)Application.Current.Resources["TextDimBrush"];
        }

        private void BtnPrintTest_Click(object sender, RoutedEventArgs e)
        {
            Log("Printing standard test bill via USB...");
            string receiptContent = RupeeSymbolPrinter.GenerateReceiptWithCurrency("rs");
            
            if (WindowsPrintAPI.PrintFormattedReceipt("TVS-E RP 3230", receiptContent))
            {
                Log("✅ Standard bill printed successfully.");
            }
            else
            {
                Log("❌ Local USB printing failed. Check printer name 'TVS-E RP 3230'.", true);
            }
        }

        private void BtnTamilPrint_Click(object sender, RoutedEventArgs e)
        {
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

            Log("Processing Tamil receipt images...");

            try
            {
                byte[] imageCommand = TamilBillToImageConverter.ConvertToEscPosImage(data);
                var finalCommand = new List<byte>();
                finalCommand.AddRange(EscPosCommands.Reset());
                finalCommand.AddRange(imageCommand);
                finalCommand.AddRange(EscPosCommands.FullCut());

                if (RadioWifi.IsChecked == true)
                {
                    string ip = IpInput.Text;
                    DirectPrinterConnection.PRINTER_IP = ip;
                    Log($"Sending to WiFi printer at {ip}...");

                    if (DirectPrinterConnection.SendRawCommand(finalCommand.ToArray()))
                    {
                        Log($"✅ Tamil Bill printed via WiFi ({ip})");
                    }
                    else
                    {
                        Log($"❌ WiFi connection failed. Is {ip} reachable?", true);
                    }
                }
                else
                {
                    Log("Sending to USB printer...");
                    if (WindowsPrintAPI.PrintToPrinterUTF8("TVS-E RP 3230", finalCommand.ToArray()))
                    {
                        Log("✅ Tamil Bill printed via USB.");
                    }
                    else
                    {
                        Log("❌ USB printing failed. Check printer connection.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"Error: {ex.Message}", true);
            }
        }

        private void BtnDeviceMgr_Click(object sender, RoutedEventArgs e)
        {
            try { System.Diagnostics.Process.Start("devmgmt.msc"); }
            catch { Log("Could not open Device Manager", true); }
        }

        private void BtnOpenGuide_Click(object sender, RoutedEventArgs e)
        {
            string pdfPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "POS Receipts", "TVS_RP3230_WiFi_Guide.pdf");
            if (File.Exists(pdfPath))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(pdfPath) { UseShellExecute = true });
            }
            else
            {
                Log("Guide PDF not found on Desktop. Generate it first.", true);
            }
        }
    }
}
