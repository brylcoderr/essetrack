using System;
using System.Configuration;
using System.Data;
using System.Runtime.InteropServices;
using System.Windows;
using Front_essetrack.database;

namespace Front_essetrack
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        public App()
        {
            // Allocate a console window so we can capture runtime errors and debug output when running the GUI
            try
            {
                AllocConsole();

                // Redirect Console output and Debug/Trace listeners to the console
                var outWriter = new System.IO.StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true };
                Console.SetOut(outWriter);
                Console.SetError(outWriter);

                System.Diagnostics.Trace.Listeners.Add(new System.Diagnostics.TextWriterTraceListener(Console.Out));
                System.Diagnostics.Trace.AutoFlush = true;
            }
            catch { }
            // Register unhandled exception handlers so crashes are logged to disk for debugging
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            AppDbContext.InitializeDatabase();
            Front_essetrack.Services.NetworkService.Instance.ConnectionStatusChanged += async (s, isOnline) =>
            {
                if (isOnline)
                {
                    var token = Front_essetrack.Properties.Settings.Default.Token;
                    await Front_essetrack.Services.ReportSyncService.SyncOfflineReportsAsync(token);
                    await Front_essetrack.Services.ReportSyncService.SyncOfflineImagesAsync(token);

                    // Automatic sync for all pending offline entities using SyncEntityAsync
                    var syncService = new Front_essetrack.Services.SyncService();
                    await syncService.SyncEntityAsync<Models.Asset>("assets");
                    await syncService.SyncEntityAsync<Models.District>("districts");
                    await syncService.SyncEntityAsync<Models.Area>("areas");
                    await syncService.SyncEntityAsync<Models.Surface>("surfaces");
                    await syncService.SyncEntityAsync<Models.Ncr>("ncrs");
                }
            };

            // Also attempt to sync immediately at startup if we're already online
            try
            {
                if (Front_essetrack.Services.NetworkService.Instance.IsConnectedToInternet())
                {
                    Task.Run(async () =>
                    {
                        try
                        {
                            var token = Front_essetrack.Properties.Settings.Default.Token;
                            await Front_essetrack.Services.ReportSyncService.SyncOfflineReportsAsync(token);
                            await Front_essetrack.Services.ReportSyncService.SyncOfflineImagesAsync(token);

                            var syncService = new Front_essetrack.Services.SyncService();
                            await syncService.SyncEntityAsync<Models.Asset>("assets");
                            await syncService.SyncEntityAsync<Models.District>("districts");
                            await syncService.SyncEntityAsync<Models.Area>("areas");
                            await syncService.SyncEntityAsync<Models.Surface>("surfaces");
                            await syncService.SyncEntityAsync<Models.Ncr>("ncrs");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"[App] Startup auto-sync error: {ex}");
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[App] Error checking network at startup: {ex}");
            }
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogException(e.Exception, "DispatcherUnhandledException");
            e.Handled = false;
        }

        private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            LogException(e.Exception, "UnobservedTaskException");
        }

        private void CurrentDomain_UnhandledException(object? sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogException(ex, "CurrentDomain_UnhandledException");
            }
        }

        private void LogException(Exception ex, string source)
        {
            try
            {
                var logPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "crash_log.txt");
                var text = $"[{System.DateTime.Now:yyyy-MM-dd HH:mm:ss}] {source}: {ex}\n";
                System.IO.File.AppendAllText(logPath, text);
            }
            catch { }
        }
    }

}
