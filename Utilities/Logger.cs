using System;
using System.IO;

namespace AgriculturalManagementSystem.Utilities
{
    public static class Logger
    {
        public static void Log(string message)
        {
            string logFilePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "errorLog.txt"
            );

            using (StreamWriter writer = new StreamWriter(logFilePath, true))
            {
                writer.WriteLine("Date: " + DateTime.Now);
                writer.WriteLine("Message: " + message);
                writer.WriteLine("--------------------------------");
            }
        }
    }
}