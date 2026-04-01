using System;

namespace StaticLogger
{
    public enum LogLevel
    {
        Comment,
        Warning,
        Error
    }

    public static class Logger
    {
        public static void Log(LogLevel level, string message)
        {
            switch (level)
            {
                case LogLevel.Comment:
                    Console.ResetColor();
                    Console.WriteLine($"Comment: {message}");
                    break;

                case LogLevel.Warning:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Warning: {message}");
                    Console.ResetColor();
                    break;

                case LogLevel.Error:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: {message}");
                    Console.ResetColor();
                    Environment.Exit(1);
                    break;
            }
        }

        public static void Log(LogLevel level, Exception ex)
        {
            Log(level, $"exception occurred: {ex.Message}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Comment log
            Logger.Log(LogLevel.Comment, "This is a comment.");

            // Warning log
            Logger.Log(LogLevel.Warning, "This is a warning.");

            // Exception error log
            try
            {
                int zero = 0;
                int result = 1 / zero;
            }
            catch (Exception ex)
            {
                Logger.Log(LogLevel.Error, ex);
            }
        }
    }
}