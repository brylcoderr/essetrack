using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Front_essetrack.payload;
using Front_essetrack.Models;
using Front_essetrack.Services;
using Front_essetrack.Views.Shared;  
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Front_essetrack.Views
{
    public class SyncSurfaceViewModel : INotifyPropertyChanged
    {
        private string _syncStatus = "";
        private bool _isSyncEnabled = true;
        private string _statusColor = "#666666";

        public string surface_name { get; set; }
        public string area_name { get; set; }
        public string district_name { get; set; }
        public Surface OriginalSurface { get; set; }

        public string SyncStatus
        {
            get => _syncStatus;
            set
            {
                _syncStatus = value;
                OnPropertyChanged(nameof(SyncStatus));
            }
        }

        public bool IsSyncEnabled
        {
            get => _isSyncEnabled;
            set
            {
                _isSyncEnabled = value;
                OnPropertyChanged(nameof(IsSyncEnabled));
            }
        }

        public string StatusColor
        {
            get => _statusColor;
            set
            {
                _statusColor = value;
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Interaction logic for PendingSyncSurfaces.xaml
    /// </summary>
    public partial class PendingSyncSurfaces : Page
    {
        private ObservableCollection<SyncSurfaceViewModel> pendingSurfaces;
        private readonly HttpClient httpClient;
        private NotificationsPopup notificationsPopup;

        public PendingSyncSurfaces()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncSurfaces] Constructor started");
                
                InitializeComponent();
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncSurfaces] InitializeComponent completed");
                
                // Initialize HttpClient with error handling
                try
                {
                    httpClient = new HttpClient();
                    httpClient.Timeout = TimeSpan.FromSeconds(30);
                    System.Diagnostics.Debug.WriteLine("[PendingSyncSurfaces] HttpClient initialized");
                }
                catch (Exception httpEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[PendingSyncSurfaces] HttpClient initialization error: {httpEx}");
                }
                
                // Initialize collections
                pendingSurfaces = new ObservableCollection<SyncSurfaceViewModel>();
                
                // Defer loading to Loaded event to ensure UI is ready
                this.Loaded += PendingSyncSurfaces_Loaded;
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncSurfaces] Constructor completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncSurfaces] Constructor error: {ex}");
                System.Diagnostics.Debug.WriteLine($"[PendingSyncSurfaces] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Error initializing sync page: {ex.Message}", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void PendingSyncSurfaces_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncSurfaces] Page loaded, starting LoadSurfaces");
                
                // Initialize notifications popup reference
                InitializeNotificationsPopup();
                
                // Load surfaces
                LoadSurfaces();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncSurfaces_Loaded] Error: {ex}");
                MessageBox.Show($"Error loading pending surfaces: {ex.Message}", 
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
         private void InitializeNotificationsPopup()
        {
            try
            {
                var mainWindow = Application.Current.MainWindow;
                if (mainWindow != null)
                {
                    var mainLayout = FindVisualChild<MainLayout>(mainWindow);
                    if (mainLayout != null)
                    {
                        notificationsPopup = mainLayout.NotificationsPopupControl;
                        System.Diagnostics.Debug.WriteLine("[PendingSyncSurfaces] NotificationsPopup initialized successfully");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("[PendingSyncSurfaces] MainLayout not found");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncSurfaces] Failed to initialize notifications: {ex.Message}");
            }
        }
        private static T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                
                if (child is T typedChild)
                    return typedChild;

                var result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }
            
            return null;
        }


        private async void LoadSurfaces()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[LoadSurfaces] Starting to load surfaces");
                
                // Ensure UI elements exist
                if (SurfaceItemsControl == null || SyncStatusText == null)
                {
                    System.Diagnostics.Debug.WriteLine("[LoadSurfaces] UI elements not ready");
                    return;
                }
                
                // Check network connectivity first
                if (!NetworkService.Instance.IsConnectedToInternet())
                {
                    MessageBox.Show("You need to be online to sync pending surfaces.", 
                        "Offline", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                string cachedSurfacesAdded = Properties.Settings.Default.CachedSurfacesAdded;
                System.Diagnostics.Debug.WriteLine($"[LoadSurfaces] CachedSurfacesAdded content: {cachedSurfacesAdded?.Length ?? 0} chars");
                
                if (string.IsNullOrEmpty(cachedSurfacesAdded))
                {
                    System.Diagnostics.Debug.WriteLine("[LoadSurfaces] No cached surfaces found");
                    
                    Dispatcher.Invoke(() =>
                    {
                        SurfaceItemsControl.ItemsSource = null;
                        SyncStatusText.Text = "No pending surfaces to sync";
                    });
                    
                    MessageBox.Show("No pending surfaces found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                List<Surface> cachedSurfacesAddedList = null;
                try
                {
                    cachedSurfacesAddedList = JsonConvert.DeserializeObject<List<Surface>>(cachedSurfacesAdded);
                    System.Diagnostics.Debug.WriteLine($"[LoadSurfaces] Deserialized {cachedSurfacesAddedList?.Count ?? 0} surfaces");
                }
                catch (JsonException jsonEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[LoadSurfaces] JSON deserialization error: {jsonEx}");
                    MessageBox.Show($"Error reading cached surfaces: {jsonEx.Message}", 
                        "Data Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                if (cachedSurfacesAddedList == null || !cachedSurfacesAddedList.Any())
                {
                    System.Diagnostics.Debug.WriteLine("[LoadSurfaces] Deserialized list is null or empty");
                    
                    Dispatcher.Invoke(() =>
                    {
                        SurfaceItemsControl.ItemsSource = null;
                        SyncStatusText.Text = "No pending surfaces to sync";
                    });
                    
                    MessageBox.Show("No pending surfaces found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Clear and repopulate the collection
                pendingSurfaces.Clear();

                foreach (var surface in cachedSurfacesAddedList)
                {
                    try
                    {
                        var surfaceInfo = await GetSurfaceInfoForDisplay(surface);
                        
                        var syncSurface = new SyncSurfaceViewModel
                        {
                            surface_name = surface.SurfaceName ?? "Unnamed Surface",
                            area_name = surfaceInfo.AreaName,
                            district_name = surfaceInfo.DistrictName,
                            OriginalSurface = surface,
                            SyncStatus = "Pending",
                            StatusColor = "#666666"
                        };
                        
                        pendingSurfaces.Add(syncSurface);
                        
                        System.Diagnostics.Debug.WriteLine($"[LoadSurfaces] Added surface: '{syncSurface.surface_name}' in area: '{syncSurface.area_name}'");
                    }
                    catch (Exception surfaceEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"[LoadSurfaces] Error adding surface: {surfaceEx}");
                    }
                }

                // Update UI on dispatcher thread
                Dispatcher.Invoke(() =>
                {
                    SurfaceItemsControl.ItemsSource = pendingSurfaces;
                    SyncStatusText.Text = $"Found {pendingSurfaces.Count} pending surfaces for sync";
                });
                
                System.Diagnostics.Debug.WriteLine($"[LoadSurfaces] Successfully loaded {pendingSurfaces.Count} surfaces for sync");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadSurfaces] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"[LoadSurfaces] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Failed to load pending surfaces: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<(string AreaName, string DistrictName)> GetSurfaceInfoForDisplay(Surface surface)
        {
            string areaName = "Unknown Area";
            string districtName = "Unknown District";

            try
            {
                // Try to get from cached surfaces first
                string cachedSurfacesJson = Properties.Settings.Default.CachedSurfaces;
                if (!string.IsNullOrEmpty(cachedSurfacesJson))
                {
                    var cachedSurfacesList = JsonConvert.DeserializeObject<List<SurfaceViewModel>>(cachedSurfacesJson);
                    var matchedSurface = cachedSurfacesList?.FirstOrDefault(s => 
                        s.SurfaceName?.Equals(surface.SurfaceName, StringComparison.OrdinalIgnoreCase) == true);
                    
                    if (matchedSurface != null && !string.IsNullOrEmpty(matchedSurface.AreaName))
                    {
                        areaName = matchedSurface.AreaName;
                        
                        // Try to get district from area
                        string cachedAreasJson = Properties.Settings.Default.CachedAreas;
                        if (!string.IsNullOrEmpty(cachedAreasJson))
                        {
                            var cachedAreas = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreasJson);
                            var area = cachedAreas?.FirstOrDefault(a => 
                                a.Title?.Equals(areaName, StringComparison.OrdinalIgnoreCase) == true);
                            if (area != null && !string.IsNullOrEmpty(area.District))
                            {
                                districtName = area.District;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetSurfaceInfoForDisplay] Exception: {ex}");
            }

            return (areaName, districtName);
        }

        private async void SyncSurfaceButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var surfaceToSync = button?.Tag as SyncSurfaceViewModel;
            
            if (surfaceToSync == null) return;

            if (!NetworkService.Instance.IsConnectedToInternet())
            {
                MessageBox.Show("No internet connection. Please connect to sync surfaces.", 
                    "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await SyncSingleSurface(surfaceToSync);
        }

        private async void SyncAllButton_Click(object sender, RoutedEventArgs e)
        {
            if (!NetworkService.Instance.IsConnectedToInternet())
            {
                MessageBox.Show("No internet connection. Please connect to sync surfaces.", 
                    "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (pendingSurfaces == null || !pendingSurfaces.Any())
            {
                MessageBox.Show("No surfaces to sync.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SyncAllButton.IsEnabled = false;
            SyncStatusText.Text = "Syncing all surfaces...";

            int successCount = 0;
            int totalCount = pendingSurfaces.Count;

            foreach (var surface in pendingSurfaces.ToList())
            {
                if (surface.IsSyncEnabled && surface.SyncStatus != "Synced")
                {
                    bool result = await SyncSingleSurface(surface);
                    if (result)
                        successCount++;
                    
                    await Task.Delay(500);
                }
            }

            // ADD BATCH NOTIFICATION
            Application.Current.Dispatcher.Invoke(() =>
            {
                notificationsPopup?.AddBatchSyncNotification(successCount, totalCount, "surfaces");
            });

            SyncAllButton.IsEnabled = true;
            SyncStatusText.Text = $"Sync completed: {successCount}/{totalCount} surfaces synced successfully.";

            if (successCount == totalCount)
            {
                MessageBox.Show($"All surfaces synced successfully!", "Success", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                ClearAllSyncedSurfaces();
            }
            else if (successCount > 0)
            {
                MessageBox.Show($"Sync completed with some errors. {successCount}/{totalCount} surfaces synced.", 
                    "Partial Success", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show($"Failed to sync surfaces. Please check your connection and try again.", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<bool> SyncSingleSurface(SyncSurfaceViewModel surfaceViewModel)
        {
            try
            {
                surfaceViewModel.SyncStatus = "Syncing...";
                surfaceViewModel.StatusColor = "#FFA500"; // Orange
                surfaceViewModel.IsSyncEnabled = false;

                bool syncResult = await SyncSurfaceToServer(surfaceViewModel.OriginalSurface);

                if (syncResult)
                {
                    surfaceViewModel.SyncStatus = "Synced ✓";
                    surfaceViewModel.StatusColor = "#4CAF50"; // Green
                    
                    // ADD SUCCESS NOTIFICATION
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        notificationsPopup?.AddSyncNotification(
                            surfaceViewModel.surface_name, 
                            surfaceViewModel.area_name, 
                            true,
                            "Surface"
                        );
                    });
                    
                    await RemoveSurfaceFromPendingList(surfaceViewModel.OriginalSurface);
                    return true;
                }
                else
                {
                    surfaceViewModel.SyncStatus = "Failed ✗";
                    surfaceViewModel.StatusColor = "#F44336"; // Red
                    surfaceViewModel.IsSyncEnabled = true;
                    
                    // ADD FAILURE NOTIFICATION
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        notificationsPopup?.AddSyncNotification(
                            surfaceViewModel.surface_name, 
                            surfaceViewModel.area_name, 
                            false,
                            "Surface"
                        );
                    });
                    
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncSingleSurface] Exception: {ex}");
                surfaceViewModel.SyncStatus = "Error ✗";
                surfaceViewModel.StatusColor = "#F44336"; // Red
                surfaceViewModel.IsSyncEnabled = true;
                
                // ADD ERROR NOTIFICATION
                Application.Current.Dispatcher.Invoke(() =>
                {
                    notificationsPopup?.AddSyncNotification(
                        surfaceViewModel.surface_name, 
                        surfaceViewModel.area_name, 
                        false,
                        "Surface"
                    );
                });
                
                return false;
            }
        }

        private async Task<bool> SyncSurfaceToServer(Surface surface)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Starting sync for surface: '{surface.SurfaceName}'");
                
                string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                string token = Properties.Settings.Default.Token;
                
                // Ensure we have a valid token
                if (string.IsNullOrEmpty(token))
                {
                    System.Diagnostics.Debug.WriteLine("[SyncSurfaceToServer] No token found in settings");
                    MessageBox.Show("Authentication token not found. Please login again.", "Auth Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                using (HttpClient client = new HttpClient())
                {
                    // Set timeout
                    client.Timeout = TimeSpan.FromSeconds(30);
                    
                    // Add authorization header
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    
                    // Create multipart form data content
                    using (var form = new MultipartFormDataContent())
                    {
                        // Use the same action as in AddSurfacePopup.xaml.cs
                        form.Add(new StringContent("add_surface"), "action");
                        form.Add(new StringContent(surface.SurfaceName ?? ""), "title");
                        
                        // Handle area_id
                        if (surface.AreaId.HasValue && surface.AreaId.Value > 0)
                        {
                            form.Add(new StringContent(surface.AreaId.Value.ToString()), "area_id");
                            System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Using area_id: {surface.AreaId.Value}");
                        }
                        else
                        {
                            // Try to get area_id from API if we're online
                            var areaId = await GetAreaIdFromServer(surface);
                            if (!string.IsNullOrEmpty(areaId))
                            {
                                form.Add(new StringContent(areaId), "area_id");
                                System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Found area_id from server: {areaId}");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] No valid area_id found for surface: {surface.SurfaceName}");
                                MessageBox.Show($"Cannot find area for surface '{surface.SurfaceName}'. Please verify area exists on server.", 
                                    "Area Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return false;
                            }
                        }

                        System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Sending surface: {surface.SurfaceName}");

                        try
                        {
                            HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                            string responseContent = await response.Content.ReadAsStringAsync();
                            
                            System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Response status: {response.StatusCode}");
                            System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Response content: {responseContent}");

                            if (response.IsSuccessStatusCode)
                            {
                                try
                                {
                                    // Parse the JSON response
                                    dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
                                    
                                    // Check for status = 0 (success) based on your API response format
                                    if (jsonResponse != null && jsonResponse.status == 0)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Successfully synced surface: {surface.SurfaceName}");
                                        
                                        // Optionally get the new surface ID from server
                                        if (jsonResponse.data?.surface?.id != null)
                                        {
                                            int newSurfaceId = jsonResponse.data.surface.id;
                                            System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] New surface ID from server: {newSurfaceId}");
                                        }
                                        
                                        return true;
                                    }
                                    else if (jsonResponse != null)
                                    {
                                        // API returned an error status
                                        string errorMessage = jsonResponse.message?.ToString() ?? 
                                                            jsonResponse.data?.message?.ToString() ?? 
                                                            "Unknown error";
                                        System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] API error: {errorMessage}");
                                        
                                        // Check for specific error messages
                                        if (errorMessage.Contains("already exists", StringComparison.OrdinalIgnoreCase))
                                        {
                                            // Surface already exists, consider it synced
                                            System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Surface already exists on server");
                                            return true;
                                        }
                                        
                                        return false;
                                    }
                                }
                                catch (JsonException jsonEx)
                                {
                                    System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] JSON parsing error: {jsonEx.Message}");
                                    
                                    // Fallback: check for success indicators in raw response
                                    if (responseContent.Contains("\"status\":0") || 
                                        responseContent.Contains("created successfully", StringComparison.OrdinalIgnoreCase))
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Detected success in raw response");
                                        return true;
                                    }
                                }
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] HTTP error: {response.StatusCode}");
                                
                                // Check if it's an authentication issue
                                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                                {
                                    MessageBox.Show("Authentication failed. Please login again.", "Auth Error", 
                                        MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                        catch (HttpRequestException httpEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] HTTP exception: {httpEx.Message}");
                            MessageBox.Show($"Network error: {httpEx.Message}", "Connection Error", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        catch (TaskCanceledException)
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Request timeout");
                            MessageBox.Show("Request timed out. Please check your connection.", "Timeout", 
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncSurfaceToServer] Exception: {ex}");
                MessageBox.Show($"Sync failed: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private async Task<string> GetAreaIdFromServer(Surface surface)
        {
            try
            {
                string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                string token = Properties.Settings.Default.Token;
                
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    
                    using (var form = new MultipartFormDataContent())
                    {
                        form.Add(new StringContent("getAllAreas"), "action");
                        
                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        if (response.IsSuccessStatusCode)
                        {
                            string json = await response.Content.ReadAsStringAsync();
                            var apiResponse = JsonConvert.DeserializeObject<AreaApiResponse>(json);
                            
                            if (apiResponse?.data != null)
                            {
                                // Get the area name for this surface
                                var surfaceInfo = await GetSurfaceInfoForDisplay(surface);
                                
                                // Try to match area by name
                                var matchedArea = apiResponse.data.FirstOrDefault(a => 
                                    a.area_title?.Equals(surfaceInfo.AreaName, StringComparison.OrdinalIgnoreCase) == true);
                                
                                if (matchedArea != null && matchedArea.area_id != null)
                                {
                                    return matchedArea.area_id.ToString();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetAreaIdFromServer] Exception: {ex}");
            }
            
            return null;
        }

        private async Task RemoveSurfaceFromPendingList(Surface syncedSurface)
        {
            try
            {
                string cachedSurfacesAdded = Properties.Settings.Default.CachedSurfacesAdded;
                if (!string.IsNullOrEmpty(cachedSurfacesAdded))
                {
                    var cachedSurfacesAddedList = JsonConvert.DeserializeObject<List<Surface>>(cachedSurfacesAdded);
                    if (cachedSurfacesAddedList != null)
                    {
                        // Remove the synced surface
                        var removed = cachedSurfacesAddedList.RemoveAll(s => 
                            s.SurfaceName?.Equals(syncedSurface.SurfaceName, StringComparison.OrdinalIgnoreCase) == true);
                        
                        Properties.Settings.Default.CachedSurfacesAdded = JsonConvert.SerializeObject(cachedSurfacesAddedList);
                        Properties.Settings.Default.Save();
                        
                        System.Diagnostics.Debug.WriteLine($"[RemoveSurfaceFromPendingList] Removed {removed} surface(s) named '{syncedSurface.SurfaceName}' from pending list");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RemoveSurfaceFromPendingList] Exception: {ex}");
            }
        }

        private void ClearAllSyncedSurfaces()
        {
            try
            {
                // Clear all pending surfaces if all synced successfully
                Properties.Settings.Default.CachedSurfacesAdded = JsonConvert.SerializeObject(new List<Surface>());
                Properties.Settings.Default.Save();
                
                // Clear the UI
                pendingSurfaces?.Clear();
                SyncStatusText.Text = "All surfaces synced successfully!";
                
                System.Diagnostics.Debug.WriteLine("[ClearAllSyncedSurfaces] Cleared all synced surfaces from pending list");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ClearAllSyncedSurfaces] Exception: {ex}");
            }
        }

        // Method to refresh the surfaces list
        public void RefreshPendingSurfaces()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[RefreshPendingSurfaces] Refreshing pending surfaces list...");
                
                // Clear current list
                if (pendingSurfaces != null)
                {
                    pendingSurfaces.Clear();
                }
                
                // Reload surfaces
                LoadSurfaces();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RefreshPendingSurfaces] Exception: {ex}");
            }
        }

        // Cleanup method
        public void Cleanup()
        {
            httpClient?.Dispose();
        }

        // Use the Unloaded event for cleanup
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            httpClient?.Dispose();
        }


private async void RemoveSurfaceButton_Click(object sender, RoutedEventArgs e)
{
    try
    {
        if (sender is Button button && button.Tag is SyncSurfaceViewModel surfaceToRemove)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to remove '{surfaceToRemove.surface_name}' from the pending sync list?\n\nThis will permanently delete it from local storage and it won't be synced to the server.",
                "Confirm Removal",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                System.Diagnostics.Debug.WriteLine($"[RemoveSurfaceButton_Click] Removing surface: {surfaceToRemove.surface_name}");
                
                // Remove from the UI collection
                pendingSurfaces.Remove(surfaceToRemove);
                
                // Remove from cached storage
                await RemoveSurfaceFromPendingList(surfaceToRemove.OriginalSurface);
                
                // Update status text
                if (pendingSurfaces.Count == 0)
                {
                    SyncStatusText.Text = "No pending surfaces to sync";
                    
                    // Optionally show a message when all surfaces are removed
                    MessageBox.Show("All pending surfaces have been removed.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    SyncStatusText.Text = $"Found {pendingSurfaces.Count} pending surfaces for sync";
                }
                
                System.Diagnostics.Debug.WriteLine($"[RemoveSurfaceButton_Click] Successfully removed surface. Remaining count: {pendingSurfaces.Count}");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("[RemoveSurfaceButton_Click] Invalid button or surface data");
            MessageBox.Show("Unable to identify the surface to remove.", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[RemoveSurfaceButton_Click] Exception: {ex}");
        MessageBox.Show($"Error removing surface: {ex.Message}", "Error", 
            MessageBoxButton.OK, MessageBoxImage.Error);
    }
}



    }
}