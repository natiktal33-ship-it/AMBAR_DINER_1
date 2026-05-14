using System;
using System.IO;

public static class Logger
{
    private static readonly string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_log.txt");

    public static void LogError(Exception ex, string context)
    {
        string message = $"[{DateTime.Now}] ERROR | CONTEXT: {context}{Environment.NewLine}" +
                         $"MESSAGE: {ex.Message}{Environment.NewLine}" +
                         $"STACK TRACE: {ex.StackTrace}{Environment.NewLine}" +
                         new string('-', 50) + Environment.NewLine;

        File.AppendAllText(logPath, message);
    }

    public static void LogWarning(string message)
    {
        string logMessage = $"[{DateTime.Now}] WARNING{Environment.NewLine}" +
                           $"MESSAGE: {message}{Environment.NewLine}" +
                           new string('-', 50) + Environment.NewLine;

        File.AppendAllText(logPath, logMessage);
    }

    public static void LogInfo(string message)
    {
        string logMessage = $"[{DateTime.Now}] INFO{Environment.NewLine}" +
                           $"MESSAGE: {message}{Environment.NewLine}" +
                           new string('-', 50) + Environment.NewLine;

        File.AppendAllText(logPath, logMessage);
    }
}