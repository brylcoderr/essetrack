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

        public PendingSyncAreas()
        {
            InitializeComponent();
            httpClient = new HttpClient();
            
            // Add timeout to prevent hanging
            httpClient.Timeout = TimeSpan.FromSeconds(30);
            
            LoadAreas();
        }

        // Call this method whenever connection is re-established
        public static void CheckAndPreserveOfflineData()
        {
            try
            {
                string cachedAreasAdded = Properties.Settings.Default.CachedAreasAdded;
                if (string.IsNullOrEmpty(cachedAreasAdded))
                    return;

                var offlineAreas = JsonConvert.DeserializeObject<List<Area>>(cachedAreasAdded);
                if (offlineAreas == null || !offlineAreas.Any())
                    return;

                // Get current main cache
                string cachedAreas = Properties.Settings.Default.CachedAreas;
                List<AreaViewModel> allAreas = new List<AreaViewModel>();
                
                if (!string.IsNullOrEmpty(cachedAreas))
                {
                    allAreas = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreas) ?? new List<AreaViewModel>();
                }

                bool hasChanges = false;
                foreach (var offlineArea in offlineAreas)
                {
                    // Check if this offline area exists in main cache
                    bool exists = allAreas.Any(a => 
                        a.Title?.Equals(offlineArea.Title, StringComparison.OrdinalIgnoreCase) == true);
                    
                    if (!exists)
                    {
                        // Re-add the offline area to main cache
                        var areaViewModel = new AreaViewModel
                        {
                            Title = offlineArea.Title,
                            District = GetCachedDistrictName(offlineArea.DistrictId)
                        };
                        allAreas.Add(areaViewModel);
                        hasChanges = true;
                        
                        System.Diagnostics.Debug.WriteLine($"[CheckAndPreserveOfflineData] Restored offline area: {offlineArea.Title}");
                    }
                }

                if (hasChanges)
                {
                    // Save the updated main cache
                    Properties.Settings.Default.CachedAreas = JsonConvert.SerializeObject(allAreas);
                    Properties.Settings.Default.Save();
                    
                    System.Diagnostics.Debug.WriteLine($"[CheckAndPreserveOfflineData] Preserved {offlineAreas.Count} offline areas");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CheckAndPreserveOfflineData] Exception: {ex}");
            }
        }

        private static string GetCachedDistrictName(int? districtId)
        {
            try
            {
                if (!districtId.HasValue)
                    return "Unknown District";

                string cachedDistrictsJson = Properties.Settings.Default.CachedDistricts;
                if (!string.IsNullOrEmpty(cachedDistrictsJson))
                {
                    var cachedDistricts = JsonConvert.DeserializeObject<List<District>>(cachedDistrictsJson);
                    if (cachedDistricts != null)
                    {
                        var district = cachedDistricts.FirstOrDefault(d => d.Id == districtId.Value);
                        if (district != null)
                        {
                            return district.DistrictName;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetCachedDistrictName] Exception: {ex}");
            }
            
            return "Unknown District";
        }

        private List<DistrictsApi> LoadDistrictData()
        {
            var districtList = new List<DistrictsApi>();
            
            try
            {
                // Try to load from CachedAreas first (which has district names)
                string cachedAreasJson = Properties.Settings.Default.CachedAreas;
                if (!string.IsNullOrEmpty(cachedAreasJson))
                {
                    var cachedAreas = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreasJson);
                    if (cachedAreas != null)
                    {
                        var distinctDistricts = cachedAreas.Select(a => a.District).Distinct().ToList();
                        foreach (var districtName in distinctDistricts)
                        {
                            districtList.Add(new DistrictsApi
                            {
                                id = null,
                                title = districtName
                            });
                        }
                    }
                }

                // Also try to load from CachedDistricts
                string cachedDistrictsJson = Properties.Settings.Default.CachedDistricts;
                if (!string.IsNullOrEmpty(cachedDistrictsJson))
                {
                    var cachedDistricts = JsonConvert.DeserializeObject<List<District>>(cachedDistrictsJson);
                    if (cachedDistricts != null)
                    {
                        foreach (var district in cachedDistricts)
                        {
                            if (!districtList.Any(d => d.title == district.DistrictName))
                            {
                                districtList.Add(new DistrictsApi
                                {
                                    id = null,
                                    title = district.DistrictName
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadDistrictData] Exception: {ex}");
            }

            return districtList;
        }

        private string GetDistrictNameById(int? districtId, List<DistrictsApi> districtData)
        {
            if (districtId == null || districtId == -1)
            {
                return "Unknown District";
            }

            try
            {
                string cachedAreasJson = Properties.Settings.Default.CachedAreas;
                if (!string.IsNullOrEmpty(cachedAreasJson))
                {
                    var cachedAreas = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreasJson);
                    if (cachedAreas != null)
                    {
                        var lastArea = cachedAreas.LastOrDefault();
                        if (lastArea != null)
                        {
                            return lastArea.District;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetDistrictNameById] Exception: {ex}");
            }

            return $"District ID: {districtId}";
        }

        private async Task PreserveOfflineAreas()
        {
            // If you have any specific logic for preserving offline areas, add it here
            // This method was referenced in the first LoadAreas method but wasn't defined
            try
            {
                System.Diagnostics.Debug.WriteLine("[PreserveOfflineAreas] Preserving offline areas...");
                
                // Call the static method to ensure offline areas are preserved
                EnsureOfflineAreasInMainCache();
                
                System.Diagnostics.Debug.WriteLine("[PreserveOfflineAreas] Offline areas preserved successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PreserveOfflineAreas] Exception: {ex}");
            }
        }

        private async void LoadAreas()
        {
            try
            {
                // First, let's preserve any areas that were added offline before they get overwritten
                await PreserveOfflineAreas();
                
                string cachedAreasAdded = Properties.Settings.Default.CachedAreasAdded;
                
                if (string.IsNullOrEmpty(cachedAreasAdded))
                {
                    MessageBox.Show("No pending areas found for sync.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var cachedAreasAddedList = JsonConvert.DeserializeObject<List<Area>>(cachedAreasAdded);
                
                if (cachedAreasAddedList == null || !cachedAreasAddedList.Any())
                {
                    MessageBox.Show("No pending areas found for sync.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                pendingAreas = new ObservableCollection<SyncAreaViewModel>();

                foreach (var area in cachedAreasAddedList)
                {
                    string districtTitle = GetDistrictNameForOfflineArea(area);
                    
                    var syncArea = new SyncAreaViewModel
                    {
                        area_title = area.Title ?? "Unnamed Area",
                        district_title = districtTitle,
                        OriginalArea = area,
                        SyncStatus = "Pending"
                    };
                    pendingAreas.Add(syncArea);
                    
                    System.Diagnostics.Debug.WriteLine($"[LoadAreas] Added area: '{syncArea.area_title}' in district: '{syncArea.district_title}'");
                }

                AreasItemsControl.ItemsSource = pendingAreas;
                
                System.Diagnostics.Debug.WriteLine($"[LoadAreas] Loaded {pendingAreas.Count} areas for sync");
                MessageBox.Show($"Loaded {pendingAreas.Count} pending areas for sync.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadAreas] Exception: {ex}");
                MessageBox.Show($"Failed to load pending areas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetDistrictNameForOfflineArea(Area area)
        {
            try
            {
                // Method 1: Try to get from current CachedAreas (AreaViewModel list)
                string cachedAreasJson = Properties.Settings.Default.CachedAreas;
                if (!string.IsNullOrEmpty(cachedAreasJson))
                {
                    var cachedAreasList = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreasJson);
                    if (cachedAreasList != null)
                    {
                        var matchedArea = cachedAreasList.FirstOrDefault(ca => 
                            ca.Title?.Equals(area.Title, StringComparison.OrdinalIgnoreCase) == true);
                        
                        if (matchedArea != null && !string.IsNullOrEmpty(matchedArea.District))
                        {
                            System.Diagnostics.Debug.WriteLine($"[GetDistrictNameForOfflineArea] Found district from CachedAreas: '{matchedArea.District}' for area '{area.Title}'");
                            return matchedArea.District;
                        }
                    }
                }

                // Method 2: Try to get from CachedDistricts using DistrictId
                if (area.DistrictId.HasValue)
                {
                    string cachedDistrictsJson = Properties.Settings.Default.CachedDistricts;
                    if (!string.IsNullOrEmpty(cachedDistrictsJson))
                    {
                        var cachedDistricts = JsonConvert.DeserializeObject<List<District>>(cachedDistrictsJson);
                        if (cachedDistricts != null)
                        {
                            var district = cachedDistricts.FirstOrDefault(d => d.Id == area.DistrictId.Value);
                            if (district != null && !string.IsNullOrEmpty(district.DistrictName))
                            {
                                System.Diagnostics.Debug.WriteLine($"[GetDistrictNameForOfflineArea] Found district from CachedDistricts: '{district.DistrictName}' for area '{area.Title}'");
                                return district.DistrictName;
                            }
                        }
                    }
                }

                // Method 3: Try to get from DistrictsApi cache
                var districtData = LoadDistrictData();
                if (districtData != null && districtData.Any())
                {
                    // If we have a district ID, try to match
                    if (area.DistrictId.HasValue)
                    {
                        var district = districtData.FirstOrDefault(d => d.id == area.DistrictId.Value);
                        if (district != null && !string.IsNullOrEmpty(district.title))
                        {
                            System.Diagnostics.Debug.WriteLine($"[GetDistrictNameForOfflineArea] Found district from DistrictsApi: '{district.title}' for area '{area.Title}'");
                            return district.title;
                        }
                    }
                    
                    // Fallback: Use first available district name
                    var firstDistrict = districtData.FirstOrDefault(d => !string.IsNullOrEmpty(d.title));
                    if (firstDistrict != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"[GetDistrictNameForOfflineArea] Using fallback district: '{firstDistrict.title}' for area '{area.Title}'");
                        return firstDistrict.title;
                    }
                }

                System.Diagnostics.Debug.WriteLine($"[GetDistrictNameForOfflineArea] No district found for area '{area.Title}', using Unknown District");
                return "Unknown District";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetDistrictNameForOfflineArea] Exception: {ex}");
                return "Unknown District";
            }
        }

        private async void SyncAreaButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var areaToSync = button?.Tag as SyncAreaViewModel;
            
            if (areaToSync == null) return;

            await SyncSingleArea(areaToSync);
        }

        private async void SyncAllButton_Click(object sender, RoutedEventArgs e)
        {
            if (pendingAreas == null || !pendingAreas.Any())
            {
                MessageBox.Show("No areas to sync.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SyncAllButton.IsEnabled = false;
            SyncStatusText.Text = "Syncing all areas...";

            int successCount = 0;
            int totalCount = pendingAreas.Count;

            foreach (var area in pendingAreas.ToList()) // ToList() to avoid collection modification issues
            {
                if (area.IsSyncEnabled && area.SyncStatus != "Synced")
                {
                    await SyncSingleArea(area);
                    if (area.SyncStatus == "Synced")
                        successCount++;
                }
            }

            SyncAllButton.IsEnabled = true;
            SyncStatusText.Text = $"Sync completed: {successCount}/{totalCount} areas synced successfully.";

            if (successCount == totalCount)
            {
                MessageBox.Show($"All areas synced successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show($"Sync completed with some errors. {successCount}/{totalCount} areas synced.", 
                    "Partial Success", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async Task<bool> SyncSingleArea(SyncAreaViewModel areaViewModel)
        {
            try
            {
                areaViewModel.SyncStatus = "Syncing...";
                areaViewModel.StatusColor = "#FFA500"; // Orange
                areaViewModel.IsSyncEnabled = false;

                // Here you would implement your actual sync logic
                // For example, send the area to your API
                bool syncResult = await SyncAreaToServer(areaViewModel.OriginalArea);

                if (syncResult)
                {
                    areaViewModel.SyncStatus = "Synced";
                    areaViewModel.StatusColor = "#4CAF50"; // Green
                    
                    // Remove the area from cached areas added since it's now synced
                    await RemoveAreaFromPendingList(areaViewModel.OriginalArea);
                    
                    return true;
                }
                else
                {
                    areaViewModel.SyncStatus = "Failed";
                    areaViewModel.StatusColor = "#F44336"; // Red
                    areaViewModel.IsSyncEnabled = true;
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncSingleArea] Exception: {ex}");
                areaViewModel.SyncStatus = "Error";
                areaViewModel.StatusColor = "#F44336"; // Red
                areaViewModel.IsSyncEnabled = true;
                return false;
            }
        }

        private async Task<bool> SyncAreaToServer(Area area)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Starting sync for area: '{area.Title}'");
                
                // Your API endpoint
                string apiEndpoint = "https://app.essetrack.com/report/apis/index.php";
                
                // Configure HTTP client headers
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("User-Agent", "EssetrackApp/1.0");
                
                // Test connection first with a simple ping
                try
                {
                    var pingResponse = await httpClient.GetAsync(apiEndpoint);
                    System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Ping response status: {pingResponse.StatusCode}");
                }
                catch (Exception pingEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Ping failed: {pingEx.Message}");
                    return false;
                }

                // Prepare form data (most PHP APIs prefer form data)
                var formData = new List<KeyValuePair<string, string>>();
                
                // Add basic area information
                if (!string.IsNullOrEmpty(area.Title))
                    formData.Add(new KeyValuePair<string, string>("area_title", area.Title));
                
                if (area.DistrictId.HasValue)
                    formData.Add(new KeyValuePair<string, string>("district_id", area.DistrictId.ToString()));

                // Add timestamp
                formData.Add(new KeyValuePair<string, string>("created_at", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                formData.Add(new KeyValuePair<string, string>("sync_type", "offline_sync"));
                
                // You might need to add these based on your API requirements
                formData.Add(new KeyValuePair<string, string>("action", "sync_area"));
                
                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Sending form data:");
                foreach (var item in formData)
                {
                    System.Diagnostics.Debug.WriteLine($"  {item.Key}: {item.Value}");
                }

                var formContent = new FormUrlEncodedContent(formData);
                var response = await httpClient.PostAsync(apiEndpoint, formContent);
                
                var responseContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Response status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Response content: {responseContent}");
                
                if (response.IsSuccessStatusCode)
                {
                    // Check if response indicates success
                    var responseContentLower = responseContent.ToLower();
                    
                    // Common success indicators
                    bool hasSuccess = responseContentLower.Contains("success") ||
                                     responseContentLower.Contains("created") ||
                                     responseContentLower.Contains("inserted") ||
                                     responseContentLower.Contains("saved") ||
                                     responseContentLower.Contains("\"status\":\"ok\"") ||
                                     responseContentLower.Contains("\"error\":false");
                    
                    // Common error indicators
                    bool hasError = responseContentLower.Contains("error") ||
                                   responseContentLower.Contains("fail") ||
                                   responseContentLower.Contains("invalid") ||
                                   responseContentLower.Contains("\"status\":\"error\"");
                    
                    if (hasSuccess && !hasError)
                    {
                        System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Successfully synced area: {area.Title}");
                        return true;
                    }
                    else if (hasError)
                    {
                        System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] API returned error for area: {area.Title}");
                        return false;
                    }
                    else
                    {
                        // No clear success/error indicators, check if we got a meaningful response
                        if (!string.IsNullOrWhiteSpace(responseContent) && responseContent.Length > 10)
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Got response, assuming success for area: {area.Title}");
                            return true;
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Empty or minimal response for area: {area.Title}");
                            return false;
                        }
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] HTTP error for area: {area.Title}. Status: {response.StatusCode}");
                    return false;
                }
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] HTTP exception syncing area {area.Title}: {httpEx.Message}");
                return false;
            }
            catch (TaskCanceledException timeoutEx)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] Timeout syncing area {area.Title}: {timeoutEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncAreaToServer] General exception syncing area {area.Title}: {ex}");
                return false;
            }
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

        // Method to refresh the areas list - call this when coming back online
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

        // Method to ensure offline areas are preserved in the main cache
        public static void EnsureOfflineAreasInMainCache()
        {
            try
            {
                string cachedAreasAdded = Properties.Settings.Default.CachedAreasAdded;
                if (string.IsNullOrEmpty(cachedAreasAdded))
                    return;

                var offlineAreas = JsonConvert.DeserializeObject<List<Area>>(cachedAreasAdded);
                if (offlineAreas == null || !offlineAreas.Any())
                    return;

                // Get current main cache
                string cachedAreas = Properties.Settings.Default.CachedAreas;
                List<AreaViewModel> allAreas = new List<AreaViewModel>();
                
                if (!string.IsNullOrEmpty(cachedAreas))
                {
                    allAreas = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreas) ?? new List<AreaViewModel>();
                }

                bool hasChanges = false;
                foreach (var offlineArea in offlineAreas)
                {
                    // Check if this offline area exists in main cache
                    var existingArea = allAreas.FirstOrDefault(a => 
                        a.Title?.Equals(offlineArea.Title, StringComparison.OrdinalIgnoreCase) == true);
                    
                    if (existingArea == null)
                    {
                        // Area doesn't exist in main cache, add it
                        var districtName = GetCachedDistrictName(offlineArea.DistrictId);
                        
                        var areaViewModel = new AreaViewModel
                        {
                            Title = offlineArea.Title,
                            District = districtName
                            // Add other properties if needed
                        };
                        allAreas.Add(areaViewModel);
                        hasChanges = true;
                        
                        System.Diagnostics.Debug.WriteLine($"[EnsureOfflineAreasInMainCache] Added missing offline area: '{offlineArea.Title}' with district '{districtName}'");
                    }
                    else if (string.IsNullOrEmpty(existingArea.District) || existingArea.District == "Unknown District")
                    {
                        // Area exists but district name is missing, update it
                        var districtName = GetCachedDistrictName(offlineArea.DistrictId);
                        if (districtName != "Unknown District")
                        {
                            existingArea.District = districtName;
                            hasChanges = true;
                            
                            System.Diagnostics.Debug.WriteLine($"[EnsureOfflineAreasInMainCache] Updated district for area: '{offlineArea.Title}' to '{districtName}'");
                        }
                    }
                }

                if (hasChanges)
                {
                    // Save the updated main cache
                    Properties.Settings.Default.CachedAreas = JsonConvert.SerializeObject(allAreas);
                    Properties.Settings.Default.Save();
                    
                    System.Diagnostics.Debug.WriteLine($"[EnsureOfflineAreasInMainCache] Updated main cache with offline areas");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EnsureOfflineAreasInMainCache] Exception: {ex}");
            }
        }

        // Cleanup method - call this when the page is being disposed
        public void Cleanup()
        {
            httpClient?.Dispose();
        }

        // Alternative: Use the Unloaded event for cleanup
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            httpClient?.Dispose();
        }
    }
}