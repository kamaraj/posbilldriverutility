using System;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;

public class DirectPrinterConnection
{
    public static string PRINTER_IP = "192.168.1.150"; // Default, will be updated by user input
    private const int PRINTER_PORT = 9100;

    /// <summary>
    /// Sends ESC/POS formatted receipt directly to the printer via network socket
    /// </summary>
    public static bool PrintDirectly(string content)
    {
        try
        {
            Console.WriteLine($"🌐 Connecting to printer at {PRINTER_IP}:{PRINTER_PORT}");

            using (var client = new TcpClient())
            {
                // Connect with timeout
                var result = client.BeginConnect(PRINTER_IP, PRINTER_PORT, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(5));

                if (!success)
                {
                    Console.WriteLine("❌ Connection timeout. Printer may be offline or unreachable.");
                    client.Close();
                    return false;
                }

                client.EndConnect(result);
                Console.WriteLine("✅ Connected to printer!");

                using (var stream = client.GetStream())
                {
                    // Build complete ESC/POS formatted command sequence
                    var commands = new List<byte>();

                    // Reset printer
                    commands.AddRange(EscPosCommands.Reset());
                    
                    // Set left alignment
                    commands.AddRange(EscPosCommands.AlignLeft());
                    
                    // Convert text to UTF-8 bytes (preserve Unicode characters like '₹')
                    byte[] data = Encoding.UTF8.GetBytes(content);
                    commands.AddRange(data);
                    
                    // Add spacing before cut
                    commands.AddRange(Encoding.UTF8.GetBytes("\n\n\n"));
                    
                    // Partial paper cut
                    commands.AddRange(EscPosCommands.PartialCut());

                    byte[] finalCommand = commands.ToArray();

                    // Send data to printer
                    stream.Write(finalCommand, 0, finalCommand.Length);
                    stream.Flush();

                    Console.WriteLine($"✅ Sent {finalCommand.Length} bytes to printer (including ESC/POS commands)");
                    
                    System.Threading.Thread.Sleep(1000); // Give printer time to process
                }

                return true;
            }
        }
        catch (SocketException ex)
        {
            Console.WriteLine($"❌ Socket error: {ex.Message}");
            Console.WriteLine("   The printer may be offline or the address may be incorrect.");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Connection error: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Sends ESC/POS byte commands directly to printer
    /// </summary>
    public static bool SendRawCommand(byte[] command)
    {
        try
        {
            using (var client = new TcpClient())
            {
                var result = client.BeginConnect(PRINTER_IP, PRINTER_PORT, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(5));

                if (!success)
                {
                    client.Close();
                    return false;
                }

                client.EndConnect(result);

                using (var stream = client.GetStream())
                {
                    stream.Write(command, 0, command.Length);
                    stream.Flush();
                    System.Threading.Thread.Sleep(100);
                }

                return true;
            }
        }
        catch
        {
            return false;
        }
    }
}
