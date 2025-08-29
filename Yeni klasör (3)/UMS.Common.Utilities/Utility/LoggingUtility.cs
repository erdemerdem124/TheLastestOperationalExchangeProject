
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace UMS.Common.Utilities.Utility
{
    public static class LoggingUtility
    {
        private static object ConsoleFileLog = new object();
        private static object ExceptionFileLog = new object();
        private static bool PrintToFile = false;
        private static bool InitializeAdditionalConsole = true;
        
        private static string ConsoleFilePath => "FinrixLogs/" + DateTime.Today.ToString("yyyyMMdd") + "_Console.txt";
        private static string ExceptionFilePath => "FinrixLogs/" + DateTime.Today.ToString("yyyyMMdd") + "_Exceptions.txt";

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool AllocConsole();
        
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FreeConsole();
        
        [DllImport("kernel32", SetLastError = true)]
        static extern bool AttachConsole(int dwProcessId);
        
        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();
        
        [DllImport("user32.dll", SetLastError = true)]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);
        
        static LoggingUtility()
        {
            
            if (InitializeAdditionalConsole)
            {
                AllocConsole();
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine("Finrix™ 2020 © All Rights Reserved");
            }
            
            Directory.CreateDirectory("FinrixLogs");
            
            //var MM = (t.GetMethod("Main", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static, null, new Type[] { typeof(string[]) }, null));

            //string[] args = new string[] { "", "" };
            //​
            ////run the Main function with blank parameters...
            //MM.Invoke(null, new object[] { args });
        }
        public static string GetExceptionDetails(Exception ex, int level = 0)
        {
            try { 
            if (ex == null) return string.Empty;

            StringBuilder sb = new StringBuilder();
            string indent = new string(' ', level * 2);

            sb.AppendLine($"{indent}Type: {ex.GetType().FullName}");
            sb.AppendLine($"{indent}Message: {ex.Message}");
            sb.AppendLine($"{indent}Source: {ex.Source}");
            sb.AppendLine($"{indent}StackTrace:");
            sb.AppendLine($"{ex.StackTrace}");

            if (ex.InnerException != null)
            {
                sb.AppendLine($"{indent}Inner Exception:");
                sb.Append(GetExceptionDetails(ex.InnerException, level + 1));
            }

            return sb.ToString();
            }
            catch
            {
                return "ERROR on exception serialization.";
            }
        }
        public static void ConsoleLog(string Message)
        {
            string message = DateTime.UtcNow.AddHours(3).ToString("dd.MM.yyyy HH:mm:ss,fff") + " " + Message + "\r\n";
            
            Console.Write(message);
            
            if (PrintToFile)
            {
                lock (ConsoleFileLog)
                {
                    File.AppendAllText(ConsoleFilePath, message);
                }
            }
        }
        
        public static void LogException(Exception e)
        {
            string message = DateTime.UtcNow.AddHours(3).ToString("dd.MM.yyyy HH:mm:ss,fff") + " " + GetExceptionDetails(e) + "\r\nBaseException: " + e.GetBaseException().ToString() + "\r\n\r\n\r\n";
            
            Console.Write(message);

            lock (ExceptionFileLog)
            {
                File.AppendAllText(ExceptionFilePath, message);
            }
            
        }
        
        public static void LogException(string prefix, Exception e)
        {
            string message = DateTime.UtcNow.AddHours(3).ToString("dd.MM.yyyy HH:mm:ss,fff") + " " + prefix + " " + e.ToString() + "\r\nBaseException: " + e.GetBaseException().ToString() + "\r\n\r\n\r\n";
            
            Console.Write(message);

            lock (ExceptionFileLog)
            {
                File.AppendAllText(ExceptionFilePath, message);
            }
            
        }
    }
}