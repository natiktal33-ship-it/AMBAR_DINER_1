using System;
using System.IO;

public static class Logger
{
    private static readonly string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_log.txt");

    public static void LogError(Exception ex, string context)
    {
        string message = $"[{DateTime.Now}] CONTEXT: {context}{Environment.NewLine}" +
                         $"ERROR: {ex.Message}{Environment.NewLine}" +
                         $"STACK TRACE: {ex.StackTrace}{Environment.NewLine}" +
                         new string('-', 50) + Environment.NewLine;

        File.AppendAllText(logPath, message);
    }
}