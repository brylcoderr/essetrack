using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Front_essetrack.payload.api;
using Front_essetrack.Services;

namespace Front_essetrack.Services
{
    public class ReportSyncService
    {
        private static readonly string OfflineReportDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "essetrack_offline_reports.json");
        private static readonly string OfflineReportImagesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "essetrack_offline_report_images.json");
        private static readonly string ApiUrl = "https://app.essetrack.com/report/apis/index.php";

        public static void SaveReportOffline(object reportData)
        {
            var reports = LoadOfflineReports();
            reports.Add(reportData);
            File.WriteAllText(OfflineReportDataPath, JsonConvert.SerializeObject(reports));
        }

        public static void SaveReportImageOffline(object imageData)
        {
            var images = LoadOfflineImages();
            images.Add(imageData);
            File.WriteAllText(OfflineReportImagesPath, JsonConvert.SerializeObject(images));
        }

        public static List<object> LoadOfflineReports()
        {
            if (!File.Exists(OfflineReportDataPath)) return new List<object>();
            var json = File.ReadAllText(OfflineReportDataPath);
            return JsonConvert.DeserializeObject<List<object>>(json) ?? new List<object>();
        }

        public static List<object> LoadOfflineImages()
        {
            if (!File.Exists(OfflineReportImagesPath)) return new List<object>();
            var json = File.ReadAllText(OfflineReportImagesPath);
            return JsonConvert.DeserializeObject<List<object>>(json) ?? new List<object>();
        }

        public static void ClearOfflineReports() => File.Delete(OfflineReportDataPath);
        public static void ClearOfflineImages() => File.Delete(OfflineReportImagesPath);

        public static async Task SyncOfflineReportsAsync(string token)
        {
            var reports = LoadOfflineReports();
            if (reports.Count == 0) return;
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                foreach (var report in reports)
                {
                    var form = new MultipartFormDataContent();
                    form.Add(new StringContent("saveReportData"), "action");
                    form.Add(new StringContent(JsonConvert.SerializeObject(report)), "data");
                    var response = await client.PostAsync(ApiUrl, form);
                    if (!response.IsSuccessStatusCode)
                        continue;
                }
            }
            ClearOfflineReports();
        }

        public static async Task SyncOfflineImagesAsync(string token)
        {
            var images = LoadOfflineImages();
            if (images.Count == 0) return;
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                foreach (var image in images)
                {
                    var form = new MultipartFormDataContent();
                    form.Add(new StringContent("saveReportImages"), "action");
                    form.Add(new StringContent(JsonConvert.SerializeObject(image)), "data");
                    var response = await client.PostAsync(ApiUrl, form);
                    if (!response.IsSuccessStatusCode)
                        continue;
                }
            }
            ClearOfflineImages();
        }
    }
}
