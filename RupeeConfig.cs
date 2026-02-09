using System;
using System.IO;

public static class RupeeConfig
{
    private const string ConfigFileName = "rupee_codepage.txt";

    public static byte? LoadSavedCodePage()
    {
        try
        {
            string path = Path.Combine(Environment.CurrentDirectory, ConfigFileName);
            if (!File.Exists(path)) return null;
            var txt = File.ReadAllText(path).Trim();
            if (byte.TryParse(txt, out byte val)) return val;
            return null;
        }
        catch
        {
            return null;
        }
    }

    public static void SaveCodePage(byte code)
    {
        try
        {
            string path = Path.Combine(Environment.CurrentDirectory, ConfigFileName);
            File.WriteAllText(path, code.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Failed to save code page: {ex.Message}");
        }
    }

    public static byte GetSavedOrDefault(byte defaultCode = 16)
    {
        var v = LoadSavedCodePage();
        return v ?? defaultCode;
    }
}