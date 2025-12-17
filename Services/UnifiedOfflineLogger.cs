using System;
using System.IO;
using System.Text;

namespace Front_essetrack.Services
{
    public static class UnifiedOfflineLogger
    {
        private static readonly string UnifiedOfflineFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "essetrack_unified_offline.txt");

        public static void AppendData(string formType, string data)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"==== {formType} ====");
            sb.AppendLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine(data);
            sb.AppendLine();
            File.AppendAllText(UnifiedOfflineFilePath, sb.ToString());
        }
    }
}
