using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Front_essetrack.Views;

namespace Front_essetrack
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Content = new LoginPage();
            // Log startup info to help diagnose issues when running the published exe
            LogStartupInfo();
        }

        private void OnClientsClick(object sender, RoutedEventArgs e)
        {
            if (sender is TreeViewItem)
            {
                MainFrame.Navigate(new ClientPage());
            }
        }
    }

    partial class MainWindow
    {
        private async void LogStartupInfo()
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine($"Timestamp: {System.DateTime.Now:O}");
                sb.AppendLine($"BaseDirectory: {System.AppContext.BaseDirectory}");
                sb.AppendLine($"CurrentDirectory: {System.Environment.CurrentDirectory}");

                try
                {
                    string token = Front_essetrack.Properties.Settings.Default.Token ?? "(empty)";
                    sb.AppendLine($"Settings.Token: {(token.Length > 50 ? token.Substring(0, 50) + "..." : token)}");
                }
                catch (System.Exception ex)
                {
                    sb.AppendLine($"Error reading Settings.Token: {ex.Message}");
                }

                try
                {
                    string cachedSurfaces = Front_essetrack.Properties.Settings.Default.CachedSurfaces ?? "";
                    sb.AppendLine($"CachedSurfaces length: {cachedSurfaces.Length}");
                }
                catch (System.Exception ex)
                {
                    sb.AppendLine($"Error reading CachedSurfaces: {ex.Message}");
                }

                // Quick internet connectivity check
                try
                {
                    using (var client = new System.Net.Http.HttpClient())
                    {
                        client.Timeout = System.TimeSpan.FromSeconds(5);
                        var resp = await client.GetAsync("https://www.google.com");
                        sb.AppendLine($"Internet reachable: {resp.IsSuccessStatusCode}");
                        sb.AppendLine($"Google status code: {(int)resp.StatusCode}");
                    }
                }
                catch (System.Exception ex)
                {
                    sb.AppendLine($"Internet check failed: {ex.Message}");
                }

                string logPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "app_debug.log");
                System.IO.File.AppendAllText(logPath, sb.ToString() + System.Environment.NewLine + "----" + System.Environment.NewLine);
            }
            catch { /* swallow logging errors to avoid blocking startup */ }
        }
    }
}