using System;

namespace SingletonLogger
{
    public enum LogLevel
    {
        Comment,
        Warning,
        Error
    }

    public sealed class Logger
    {
        private static Logger? _instance;
        private static readonly object _lock = new object();

        private Logger() { }

        public static Logger Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new Logger();
                    }
                }
                return _instance;
            }
        }

        public void Log(LogLevel level, string message)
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

        public void Log(LogLevel level, Exception ex)
        {
            string message = $"exception occurred: {ex.Message}";
            Log(level, message);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Logger logger = Logger.Instance;

            // Comment log
            logger.Log(LogLevel.Comment, "This is a comment.");

            // Warning log
            logger.Log(LogLevel.Warning, "This is a warning.");

            // Exception error log
            try
            {
                int zero = 0;
                int result = 1 / zero;
            }
            catch (Exception ex)
            {
                logger.Log(LogLevel.Error, ex);
            }
        }
    }
}