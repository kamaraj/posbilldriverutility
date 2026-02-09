using System;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;

namespace TvsRp3230PrinterTest
{
    public class DirectPrinterConnection
    {
        public static string PRINTER_IP = "10.58.9.138"; 
        private const int PRINTER_PORT = 9100;

        public static bool SendRawCommand(byte[] command)
        {
            try
            {
                using (var client = new TcpClient(PRINTER_IP, PRINTER_PORT))
                using (var stream = client.GetStream())
                {
                    stream.Write(command, 0, command.Length);
                    stream.Flush();
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool PrintDirectly(string content)
        {
            try
            {
                using (var client = new TcpClient(PRINTER_IP, PRINTER_PORT))
                using (var stream = client.GetStream())
                {
                    byte[] data = Encoding.UTF8.GetBytes(content);
                    stream.Write(data, 0, data.Length);
                    stream.Flush();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}
