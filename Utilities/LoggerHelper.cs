using System.Text;

namespace SauceDemoAutomation.Utilities
{
    public static class LoggerHelper
    {
        private static readonly object lockObject = new();

        private static string logFilePath = string.Empty;

        public static void Initialize()
        {
            string projectDirectory =
                Directory.GetParent(
                    AppContext.BaseDirectory
                )!
                .Parent!
                .Parent!
                .FullName;

            string logDirectory =
                Path.Combine(
                    projectDirectory,
                    "Logs"
                );

            Directory.CreateDirectory(logDirectory);

            string timestamp =
                DateTime.Now.ToString("yyyyMMdd_HHmmss");

            logFilePath =
                Path.Combine(
                    logDirectory,
                    $"Automation_{timestamp}.log"
                );
        }

        public static void Info(string message)
        {
            Write("INFO", message);
        }

        public static void Pass(string message)
        {
            Write("PASS", message);
        }

        public static void Warning(string message)
        {
            Write("WARN", message);
        }

        public static void Error(string message)
        {
            Write("ERROR", message);
        }

        private static void Write(
            string level,
            string message)
        {
            if (string.IsNullOrEmpty(logFilePath))
            {
                Initialize();
            }

            string logMessage =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] " +
                $"{level,-5} {message}";

            lock (lockObject)
            {
                File.AppendAllText(
                    logFilePath,
                    logMessage +
                    Environment.NewLine,
                    Encoding.UTF8
                );
            }

            Console.WriteLine(logMessage);
        }
    }
}