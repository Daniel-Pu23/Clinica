using System;
using System.IO;

namespace Clinica.Infrastructure.Config
{
    internal static class Logger
    {
        private static readonly string LogFile = Path.Combine(AppContext.BaseDirectory, "clinica_log.txt");

        public static void Log(string message)
        {
            try
            {
                var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
                File.AppendAllText(LogFile, line);
            }
            catch
            {
                // ignore logging failures
            }
        }
    }
}
