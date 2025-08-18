using Front_essetrack.payload.modelView;
using Front_essetrack.payload;
using Front_essetrack.payload.api;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Front_essetrack.Models;
using System.ComponentModel;
using Front_essetrack.Services;
using Front_essetrack.Views.Shared;

namespace Front_essetrack.Views
{
    public class SyncAreaViewModel : INotifyPropertyChanged
    {
        private string _syncStatus = "";
        private bool _isSyncEnabled = true;
        private string _statusColor = "#666666";

        public string area_title { get; set; }
        public string district_title { get; set; }
        public Area OriginalArea { get; set; }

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
    /// Interaction logic for PendingSyncAreas.xaml
    /// </summary>
    public partial class PendingSyncAreas : Page
    {
        private ObservableCollection<SyncAreaViewModel> pendingAreas;
        private readonly HttpClient httpClient;
        private NotificationsPopup notificationsPopup;

        public PendingSyncAreas()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncAreas] Constructor started");
                
                InitializeComponent();
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncAreas] InitializeComponent completed");
                
                // Initialize HttpClient with error handling
                try
                {
                    httpClient = new HttpClient();
                    httpClient.Timeout = TimeSpan.FromSeconds(30);
                    System.Diagnostics.Debug.WriteLine("[PendingSyncAreas] HttpClient initialized");
                }
                catch (Exception httpEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[PendingSyncAreas] HttpClient initialization error: {httpEx}");
                }
                
                // Initialize collections
                pendingAreas = new ObservableCollection<SyncAreaViewModel>();
                
                // Defer loading to Loaded event to ensure UI is ready
                this.Loaded += PendingSyncAreas_Loaded;
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncAreas] Constructor completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncAreas] Constructor error: {ex}");
                System.Diagnostics.Debug.WriteLine($"[PendingSyncAreas] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Error initializing sync page: {ex.Message}", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PendingSyncAreas_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncAreas] Page loaded, starting LoadAreas");
                
                // Initialize notifications popup reference
                InitializeNotificationsPopup();
                
                // Load areas
                LoadAreas();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncAreas_Loaded] Error: {ex}");
                MessageBox.Show($"Error loading pending areas: {ex.Message}", 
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
                        System.Diagnostics.Debug.WriteLine("[PendingSyncAreas] NotificationsPopup initialized successfully");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("[PendingSyncAreas] MainLayout not found");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncAreas] Failed to initialize notifications: {ex.Message}");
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

        public void SetNotificationsPopup(NotificationsPopup popup)
        {
            notificationsPopup = popup;
        }

        private async void LoadAreas()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[LoadAreas] Starting to load areas");
                
                // Ensure UI elements exist
                if (AreasItemsControl == null || SyncStatusText == null)
                {
                    System.Diagnostics.Debug.WriteLine("[LoadAreas] UI elements not ready");
                    return;
                }
                
                // Check network connectivity first
                if (!NetworkService.Instance.IsConnectedToInternet())
                {
                    MessageBox.Show("You need to be online to sync pending areas.", 
                        "Offline", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                string cachedAreasAdded = Properties.Settings.Default.CachedAreasAdded;
                System.Diagnostics.Debug.WriteLine($"[LoadAreas] CachedAreasAdded content: {cachedAreasAdded?.Length ?? 0} chars");
                
                if (string.IsNullOrEmpty(cachedAreasAdded))
                {
                    System.Diagnostics.Debug.WriteLine("[LoadAreas] No cached areas found");
                    
                    Dispatcher.Invoke(() =>
                    {
                        AreasItemsControl.ItemsSource = null;
                        SyncStatusText.Text = "No pending areas to sync";
                    });
                    
                    MessageBox.Show("No pending areas found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                List<Area> cachedAreasAddedList = null;
                try
                {
                    cachedAreasAddedList = JsonConvert.DeserializeObject<List<Area>>(cachedAreasAdded);
                    System.Diagnostics.Debug.WriteLine($"[LoadAreas] Deserialized {cachedAreasAddedList?.Count ?? 0} areas");
                }
                catch (JsonException jsonEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[LoadAreas] JSON deserialization error: {jsonEx}");
                    MessageBox.Show($"Error reading cached areas: {jsonEx.Message}", 
                        "Data Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                if (cachedAreasAddedList == null || !cachedAreasAddedList.Any())
                {
                    System.Diagnostics.Debug.WriteLine("[LoadAreas] Deserialized list is null or empty");
                    
                    Dispatcher.Invoke(() =>
                    {
                        AreasItemsControl.ItemsSource = null;
                        SyncStatusText.Text = "No pending areas to sync";
                    });
                    
                    MessageBox.Show("No pending areas found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Clear and repopulate the collection
                pendingAreas.Clear();

                foreach (var area in cachedAreasAddedList)
                {
                    try
                    {
                        string districtTitle = await GetDistrictTitleForArea(area);
                        
                        var syncArea = new SyncAreaViewModel
                        {
                            area_title = area.Title ?? "Unnamed Area",
                            district_title = districtTitle,
                            OriginalArea = area,
                            SyncStatus = "Pending",
                            StatusColor = "#666666"
                        };
                        
                        pendingAreas.Add(syncArea);
                        
                        System.Diagnostics.Debug.WriteLine($"[LoadAreas] Added area: '{syncArea.area_title}' in district: '{syncArea.district_title}'");
                    }
                    catch (Exception areaEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"[LoadAreas] Error adding area: {areaEx}");
                    }
                }

                // Update UI on dispatcher thread
                Dispatcher.Invoke(() =>
                {
                    AreasItemsControl.ItemsSource = pendingAreas;
                    SyncStatusText.Text = $"Found {pendingAreas.Count} pending areas for sync";
                });
                
                System.Diagnostics.Debug.WriteLine($"[LoadAreas] Successfully loaded {pendingAreas.Count} areas for sync");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadAreas] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"[LoadAreas] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Failed to load pending areas: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<string> GetDistrictTitleForArea(Area area)
        {
            try
            {
                // First try to get from cached districts
                if (area.DistrictId.HasValue)
                {
                    string cachedDistrictsJson = Properties.Settings.Default.CachedDistricts;
                    if (!string.IsNullOrEmpty(cachedDistrictsJson))
                    {
                        // Use DistrictsApi to match the API response structure
                        var cachedDistricts = JsonConvert.DeserializeObject<List<DistrictsApi>>(cachedDistrictsJson);
                        var district = cachedDistricts?.FirstOrDefault(d => d.id == area.DistrictId.Value);
                        if (district != null && !string.IsNullOrEmpty(district.title))
                        {
                            return district.title;
                        }
                    }
                }

                // Try to get from cached areas
                string cachedAreasJson = Properties.Settings.Default.CachedAreas;
                if (!string.IsNullOrEmpty(cachedAreasJson))
                {
                    var cachedAreasList = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreasJson);
                    var matchedArea = cachedAreasList?.FirstOrDefault(ca => 
                        ca.Title?.Equals(area.Title, StringComparison.OrdinalIgnoreCase) == true);
                    
                    if (matchedArea != null && !string.IsNullOrEmpty(matchedArea.District))
                    {
                        return matchedArea.District;
                    }
                }

                return "Unknown District";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetDistrictTitleForArea] Exception: {ex}");
                return "Unknown District";
            }
        }

        private async void SyncAreaButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var areaToSync = button?.Tag as SyncAreaViewModel;
            
            if (areaToSync == null) return;

            if (!NetworkService.Instance.IsConnectedToInternet())
            {
                MessageBox.Show("No internet connection. Please connect to sync areas.", 
                    "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await SyncSingleArea(areaToSync);
        }

        private async void SyncAllButton_Click(object sender, RoutedEventArgs e)
        {
            if (!NetworkService.Instance.IsConnectedToInternet())
            {
                MessageBox.Show("No internet connection. Please connect to sync areas.", 
                    "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (pendingAreas == null || !pendingAreas.Any())
            {
                MessageBox.Show("No areas to sync.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SyncAllButton.IsEnabled = false;
            SyncStatusText.Text = "Syncing all areas...";

            int successCount = 0;
            int totalCount = pendingAreas.Count;

            foreach (var area in pendingAreas.ToList())
            {
                if (area.IsSyncEnabled && area.SyncStatus != "Synced")
                {
                    bool result = await SyncSingleArea(area);
                    if (result)
                        successCount++;
                    
                    // Add a small delay between syncs to avoid overwhelming the server
                    await Task.Delay(500);
                }
            }

            // ADD BATCH NOTIFICATION
            Application.Current.Dispatcher.Invoke(() =>
            {
                notificationsPopup?.AddBatchSyncNotification(successCount, totalCount, "Area");
            });

            SyncAllButton.IsEnabled = true;
            SyncStatusText.Text = $"Sync completed: {successCount}/{totalCount} areas synced successfully.";

            if (successCount == totalCount)
            {
                MessageBox.Show($"All areas synced successfully!", "Success", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                
                // Clear the pending list if all synced successfully
                ClearAllSyncedAreas();
            }
            else if (successCount > 0)
            {
                MessageBox.Show($"Sync completed with some errors. {successCount}/{totalCount} areas synced.", 
                    "Partial Success", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show($"Failed to sync areas. Please check your connection and try again.", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<bool> SyncSingleArea(SyncAreaViewModel areaViewModel)
        {
            try
            {
                areaViewModel.SyncStatus = "Syncing...";
                areaViewModel.StatusColor = "#FFA500"; // Orange
                areaViewModel.IsSyncEnabled = false;

                bool syncResult = await SyncAreaToServer(areaViewModel.OriginalArea);

                if (syncResult)
                {
                    areaViewModel.SyncStatus = "Synced ✓";
                    areaViewModel.StatusColor = "#4CAF50"; // Green
                    
                    // ADD SUCCESS NOTIFICATION
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        notificationsPopup?.AddSyncNotification(
                            areaViewModel.area_title, 
                            areaViewModel.district_title, 
                            true, 
                            "Area"
                        );
                    });
                    
                    // Remove the area from cached areas added since it's now synced
                    await RemoveAreaFromPendingList(areaViewModel.OriginalArea);
                    
                    return true;
                }
                else
                {
                    areaViewModel.SyncStatus = "Failed ✗";
                    areaViewModel.StatusColor = "#F44336"; // Red
                    areaViewModel.IsSyncEnabled = true;
                    
                    // ADD FAILURE NOTIFICATION
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        notificationsPopup?.AddSyncNotification(
                            areaViewModel.area_title, 
                            areaViewModel.district_title, 
                            false, 
                            "Area"
                        );
                    });
                    
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncSingleArea] Exception: {ex}");
                areaViewModel.SyncStatus = "Error ✗";
                areaViewModel.StatusColor = "#F44336"; // Red
                areaViewModel.IsSyncEnabled = true;
                
                // ADD ERROR NOTIFICATION
                Application.Current.Dispatcher.Invoke(() =>
                {
                    notificationsPopup?.AddSyncNotification(
                        areaViewModel.area_title, 
                        areaViewModel.district_title, 
                        false, 
                        "Area"
                    );
                });
                
                return false;
            }
        }

        private async Task<bool> SyncAreaToServer(Area area)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Starting sync for area: '{area.Title}'");
                
                string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                string token = Properties.Settings.Default.Token;
                
                // Ensure we have a valid token
                if (string.IsNullOrEmpty(token))
                {
                    System.Diagnostics.Debug.WriteLine("[SyncAreaToServer] No token found in settings");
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
                    
                    // Create multipart form data content (matching AddAreaToServerAsync pattern)
                    using (var form = new MultipartFormDataContent())
                    {
                        // Use the same action as in AddAreaPopup.xaml.cs
                        form.Add(new StringContent("add_area"), "action");
                        form.Add(new StringContent(area.Title ?? ""), "title");
                        
                        // Handle district_id
                        if (area.DistrictId.HasValue && area.DistrictId.Value > 0)
                        {
                            form.Add(new StringContent(area.DistrictId.Value.ToString()), "district_id");
                            System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Using district_id: {area.DistrictId.Value}");
                        }
                        else
                        {
                            // Try to get district_id from API if we're online
                            var districtId = await GetDistrictIdFromServer(area);
                            if (!string.IsNullOrEmpty(districtId))
                            {
                                form.Add(new StringContent(districtId), "district_id");
                                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Found district_id from server: {districtId}");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] No valid district_id found for area: {area.Title}");
                                MessageBox.Show($"Cannot find district for area '{area.Title}'. Please verify district exists on server.", 
                                    "District Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return false;
                            }
                        }

                        System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Sending area: {area.Title}");

                        try
                        {
                            HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                            string responseContent = await response.Content.ReadAsStringAsync();
                            
                            System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Response status: {response.StatusCode}");
                            System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Response content: {responseContent}");

                            if (response.IsSuccessStatusCode)
                            {
                                try
                                {
                                    // Parse the JSON response
                                    dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
                                    
                                    // Check for status = 0 (success) based on your API response format
                                    if (jsonResponse != null && jsonResponse.status == 0)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Successfully synced area: {area.Title}");
                                        
                                        // Optionally get the new area ID from server
                                        if (jsonResponse.data?.area?.id != null)
                                        {
                                            int newAreaId = jsonResponse.data.area.id;
                                            System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] New area ID from server: {newAreaId}");
                                        }
                                        
                                        return true;
                                    }
                                    else if (jsonResponse != null)
                                    {
                                        // API returned an error status
                                        string errorMessage = jsonResponse.message?.ToString() ?? 
                                                            jsonResponse.data?.message?.ToString() ?? 
                                                            "Unknown error";
                                        System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] API error: {errorMessage}");
                                        
                                        // Check for specific error messages
                                        if (errorMessage.Contains("already exists", StringComparison.OrdinalIgnoreCase))
                                        {
                                            // Area already exists, consider it synced
                                            System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Area already exists on server");
                                            return true;
                                        }
                                        
                                        return false;
                                    }
                                }
                                catch (JsonException jsonEx)
                                {
                                    System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] JSON parsing error: {jsonEx.Message}");
                                    
                                    // Fallback: check for success indicators in raw response
                                    if (responseContent.Contains("\"status\":0") || 
                                        responseContent.Contains("created successfully", StringComparison.OrdinalIgnoreCase))
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Detected success in raw response");
                                        return true;
                                    }
                                }
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] HTTP error: {response.StatusCode}");
                                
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
                            System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] HTTP exception: {httpEx.Message}");
                            MessageBox.Show($"Network error: {httpEx.Message}", "Connection Error", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        catch (TaskCanceledException)
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Request timeout");
                            MessageBox.Show("Request timed out. Please check your connection.", "Timeout", 
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Exception: {ex}");
                MessageBox.Show($"Sync failed: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private async Task<string> GetDistrictIdFromServer(Area area)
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
                        form.Add(new StringContent("getAllDistricts"), "action");
                        
                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        if (response.IsSuccessStatusCode)
                        {
                            string json = await response.Content.ReadAsStringAsync();
                            var apiResponse = JsonConvert.DeserializeObject<DistrictApiResponse>(json);
                            
                            if (apiResponse?.data != null)
                            {
                                // Get the district name for this area
                                var districtName = await GetDistrictTitleForArea(area);
                                
                                // Try to match district by name
                                var matchedDistrict = apiResponse.data.FirstOrDefault(d => 
                                    d.title?.Equals(districtName, StringComparison.OrdinalIgnoreCase) == true);
                                
                                if (matchedDistrict != null && matchedDistrict.id != null)
                                {
                                    return matchedDistrict.id.ToString();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetDistrictIdFromServer] Exception: {ex}");
            }
            
            return null;
        }

        private async Task RemoveAreaFromPendingList(Area syncedArea)
        {
            try
            {
                string cachedAreasAdded = Properties.Settings.Default.CachedAreasAdded;
                if (!string.IsNullOrEmpty(cachedAreasAdded))
                {
                    var cachedAreasAddedList = JsonConvert.DeserializeObject<List<Area>>(cachedAreasAdded);
                    if (cachedAreasAddedList != null)
                    {
                        // Remove the synced area
                        var removed = cachedAreasAddedList.RemoveAll(a => 
                            a.Title?.Equals(syncedArea.Title, StringComparison.OrdinalIgnoreCase) == true);
                        
                        Properties.Settings.Default.CachedAreasAdded = JsonConvert.SerializeObject(cachedAreasAddedList);
                        Properties.Settings.Default.Save();
                        
                        System.Diagnostics.Debug.WriteLine($"[RemoveAreaFromPendingList] Removed {removed} area(s) named '{syncedArea.Title}' from pending list");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RemoveAreaFromPendingList] Exception: {ex}");
            }
        }

        private void ClearAllSyncedAreas()
        {
            try
            {
                // Clear all pending areas if all synced successfully
                Properties.Settings.Default.CachedAreasAdded = JsonConvert.SerializeObject(new List<Area>());
                Properties.Settings.Default.Save();
                
                // Clear the UI
                pendingAreas?.Clear();
                SyncStatusText.Text = "All areas synced successfully!";
                
                System.Diagnostics.Debug.WriteLine("[ClearAllSyncedAreas] Cleared all synced areas from pending list");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ClearAllSyncedAreas] Exception: {ex}");
            }
        }

        // Method to refresh the areas list
        public void RefreshPendingAreas()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[RefreshPendingAreas] Refreshing pending areas list...");
                
                // Clear current list
                if (pendingAreas != null)
                {
                    pendingAreas.Clear();
                }
                
                // Reload areas
                LoadAreas();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RefreshPendingAreas] Exception: {ex}");
            }
        }

        // Cleanup method - call this when the page is being disposed
        public void Cleanup()
        {
            httpClient?.Dispose();
        }

        // Use the Unloaded event for cleanup
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            httpClient?.Dispose();
        }

        private async void RemoveAreaButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button button && button.Tag is SyncAreaViewModel areaToRemove)
                {
                    var result = MessageBox.Show(
                        $"Are you sure you want to remove '{areaToRemove.area_title}' from the pending sync list?\n\nThis will permanently delete it from local storage and it won't be synced to the server.",
                        "Confirm Removal",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        System.Diagnostics.Debug.WriteLine($"[RemoveAreaButton_Click] Removing area: {areaToRemove.area_title}");
                        
                        // Remove from the UI collection
                        pendingAreas.Remove(areaToRemove);
                        
                        // Remove from cached storage
                        await RemoveAreaFromPendingList(areaToRemove.OriginalArea);
                        
                        // ADD REMOVAL NOTIFICATION
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            notificationsPopup?.AddAreaRemovalNotification(
                                areaToRemove.area_title, 
                                areaToRemove.district_title
                            );
                        });
                        
                        // Update status text
                        if (pendingAreas.Count == 0)
                        {
                            SyncStatusText.Text = "No pending areas to sync";
                            
                            // Optionally show a message when all areas are removed
                            MessageBox.Show("All pending areas have been removed.", "Info", 
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            SyncStatusText.Text = $"Found {pendingAreas.Count} pending areas for sync";
                        }
                        
                        System.Diagnostics.Debug.WriteLine($"[RemoveAreaButton_Click] Successfully removed area. Remaining count: {pendingAreas.Count}");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[RemoveAreaButton_Click] Invalid button or area data");
                    MessageBox.Show("Unable to identify the area to remove.", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RemoveAreaButton_Click] Exception: {ex}");
                MessageBox.Show($"Error removing area: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}