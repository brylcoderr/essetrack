using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Front_essetrack.Models;
using Front_essetrack.Services;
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
using Front_essetrack.Views.Shared;

namespace Front_essetrack.Views
{
    public class SyncDistrictViewModel : INotifyPropertyChanged
    {
        private string _syncStatus = "";
        private bool _isSyncEnabled = true;
        private string _statusColor = "#666666";

        public string district_name { get; set; }
        public string client_name { get; set; }
        public District OriginalDistrict { get; set; }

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
    /// Interaction logic for PendingSyncDistricts.xaml
    /// </summary>
    public partial class PendingSyncDistricts : Page
    {
        private ObservableCollection<SyncDistrictViewModel> pendingDistricts;
        private readonly HttpClient httpClient;
        private NotificationsPopup notificationsPopup;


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
                System.Diagnostics.Debug.WriteLine("[PendingSyncDistricts] NotificationsPopup initialized successfully");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncDistricts] MainLayout not found");
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[PendingSyncDistricts] Failed to initialize notifications: {ex.Message}");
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

        public PendingSyncDistricts()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncDistricts] Constructor started");
                
                InitializeComponent();
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncDistricts] InitializeComponent completed");
                
                // Initialize HttpClient with error handling
                try
                {
                    httpClient = new HttpClient();
                    httpClient.Timeout = TimeSpan.FromSeconds(30);
                    System.Diagnostics.Debug.WriteLine("[PendingSyncDistricts] HttpClient initialized");
                }
                catch (Exception httpEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[PendingSyncDistricts] HttpClient initialization error: {httpEx}");
                }
                
                // Initialize collections
                pendingDistricts = new ObservableCollection<SyncDistrictViewModel>();
                
                // Defer loading to Loaded event to ensure UI is ready
                this.Loaded += PendingSyncDistricts_Loaded;
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncDistricts] Constructor completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncDistricts] Constructor error: {ex}");
                System.Diagnostics.Debug.WriteLine($"[PendingSyncDistricts] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Error initializing sync page: {ex.Message}", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void PendingSyncDistricts_Loaded(object sender, RoutedEventArgs e)
{
    try
    {
        System.Diagnostics.Debug.WriteLine("[PendingSyncDistricts] Page loaded, starting LoadDistricts");
        
        // Initialize notifications popup reference
        InitializeNotificationsPopup();
        
        // Load districts
        LoadDistricts();
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[PendingSyncDistricts_Loaded] Error: {ex}");
        MessageBox.Show($"Error loading pending districts: {ex.Message}", 
            "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

        private async void LoadDistricts()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[LoadDistricts] Starting to load districts");
                
                // Ensure UI elements exist
                if (DistrictItemsControl == null || SyncStatusText == null)
                {
                    System.Diagnostics.Debug.WriteLine("[LoadDistricts] UI elements not ready");
                    return;
                }
                
                // Check network connectivity first
                if (!NetworkService.Instance.IsConnectedToInternet())
                {
                    MessageBox.Show("You need to be online to sync pending districts.", 
                        "Offline", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                string cachedDistrictsAdded = Properties.Settings.Default.CachedDistrictsAdded;
                System.Diagnostics.Debug.WriteLine($"[LoadDistricts] CachedDistrictsAdded content: {cachedDistrictsAdded?.Length ?? 0} chars");
                
                if (string.IsNullOrEmpty(cachedDistrictsAdded))
                {
                    System.Diagnostics.Debug.WriteLine("[LoadDistricts] No cached districts found");
                    
                    Dispatcher.Invoke(() =>
                    {
                        DistrictItemsControl.ItemsSource = null;
                        SyncStatusText.Text = "No pending districts to sync";
                    });
                    
                    MessageBox.Show("No pending districts found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                List<District> cachedDistrictsAddedList = null;
                try
                {
                    cachedDistrictsAddedList = JsonConvert.DeserializeObject<List<District>>(cachedDistrictsAdded);
                    System.Diagnostics.Debug.WriteLine($"[LoadDistricts] Deserialized {cachedDistrictsAddedList?.Count ?? 0} districts");
                }
                catch (JsonException jsonEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[LoadDistricts] JSON deserialization error: {jsonEx}");
                    MessageBox.Show($"Error reading cached districts: {jsonEx.Message}", 
                        "Data Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                if (cachedDistrictsAddedList == null || !cachedDistrictsAddedList.Any())
                {
                    System.Diagnostics.Debug.WriteLine("[LoadDistricts] Deserialized list is null or empty");
                    
                    Dispatcher.Invoke(() =>
                    {
                        DistrictItemsControl.ItemsSource = null;
                        SyncStatusText.Text = "No pending districts to sync";
                    });
                    
                    MessageBox.Show("No pending districts found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Clear and repopulate the collection
                pendingDistricts.Clear();

                foreach (var district in cachedDistrictsAddedList)
                {
                    try
                    {
                        string clientName = await GetClientNameForDistrict(district);
                        
                        var syncDistrict = new SyncDistrictViewModel
                        {
                            district_name = district.DistrictName ?? "Unnamed District",
                            client_name = clientName,
                            OriginalDistrict = district,
                            SyncStatus = "Pending",
                            StatusColor = "#666666"
                        };
                        
                        pendingDistricts.Add(syncDistrict);
                        
                        System.Diagnostics.Debug.WriteLine($"[LoadDistricts] Added district: '{syncDistrict.district_name}' for client: '{syncDistrict.client_name}'");
                    }
                    catch (Exception districtEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"[LoadDistricts] Error adding district: {districtEx}");
                    }
                }

                // Update UI on dispatcher thread
                Dispatcher.Invoke(() =>
                {
                    DistrictItemsControl.ItemsSource = pendingDistricts;
                    SyncStatusText.Text = $"Found {pendingDistricts.Count} pending districts for sync";
                });
                
                System.Diagnostics.Debug.WriteLine($"[LoadDistricts] Successfully loaded {pendingDistricts.Count} districts for sync");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadDistricts] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"[LoadDistricts] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Failed to load pending districts: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<string> GetClientNameForDistrict(District district)
        {
            try
            {
                // First try to get from cached clients
                if (district.clientId.HasValue)
                {
                    string cachedClientsJson = Properties.Settings.Default.CachedClients;
                    if (!string.IsNullOrEmpty(cachedClientsJson))
                    {
                        var cachedClients = JsonConvert.DeserializeObject<List<ClientApi>>(cachedClientsJson);
                        var client = cachedClients?.FirstOrDefault(c => c.id == district.clientId.Value);
                        if (client != null && !string.IsNullOrEmpty(client.name))
                        {
                            return client.name;
                        }
                    }
                }

                // Try to get from cached districts
                string cachedDistrictsJson = Properties.Settings.Default.CachedDistricts;
                if (!string.IsNullOrEmpty(cachedDistrictsJson))
                {
                    var cachedDistrictsList = JsonConvert.DeserializeObject<List<DistrictViewModel>>(cachedDistrictsJson);
                    var matchedDistrict = cachedDistrictsList?.FirstOrDefault(d => 
                        d.DistrictName?.Equals(district.DistrictName, StringComparison.OrdinalIgnoreCase) == true);
                    
                    if (matchedDistrict != null && !string.IsNullOrEmpty(matchedDistrict.ClientName))
                    {
                        return matchedDistrict.ClientName;
                    }
                }

                return "Unknown Client";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetClientNameForDistrict] Exception: {ex}");
                return "Unknown Client";
            }
        }

        private async void SyncDistrictButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var districtToSync = button?.Tag as SyncDistrictViewModel;
            
            if (districtToSync == null) return;

            if (!NetworkService.Instance.IsConnectedToInternet())
            {
                MessageBox.Show("No internet connection. Please connect to sync districts.", 
                    "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await SyncSingleDistrict(districtToSync);
        }

        private async void SyncAllButton_Click(object sender, RoutedEventArgs e)
{
    if (!NetworkService.Instance.IsConnectedToInternet())
    {
        MessageBox.Show("No internet connection. Please connect to sync districts.", 
            "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
    }

    if (pendingDistricts == null || !pendingDistricts.Any())
    {
        MessageBox.Show("No districts to sync.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        return;
    }

    SyncAllButton.IsEnabled = false;
    SyncStatusText.Text = "Syncing all districts...";

    int successCount = 0;
    int totalCount = pendingDistricts.Count;

    foreach (var district in pendingDistricts.ToList())
    {
        if (district.IsSyncEnabled && district.SyncStatus != "Synced")
        {
            bool result = await SyncSingleDistrict(district);
            if (result)
                successCount++;
            
            await Task.Delay(500);
        }
    }

    // ADD BATCH NOTIFICATION
    Application.Current.Dispatcher.Invoke(() =>
    {
        notificationsPopup?.AddBatchSyncNotification(successCount, totalCount, "districts");
    });

    SyncAllButton.IsEnabled = true;
    SyncStatusText.Text = $"Sync completed: {successCount}/{totalCount} districts synced successfully.";

    if (successCount == totalCount)
    {
        MessageBox.Show($"All districts synced successfully!", "Success", 
            MessageBoxButton.OK, MessageBoxImage.Information);
        ClearAllSyncedDistricts();
    }
    else if (successCount > 0)
    {
        MessageBox.Show($"Sync completed with some errors. {successCount}/{totalCount} districts synced.", 
            "Partial Success", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
    else
    {
        MessageBox.Show($"Failed to sync districts. Please check your connection and try again.", 
            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

        private async Task<bool> SyncSingleDistrict(SyncDistrictViewModel districtViewModel)
{
    try
    {
        districtViewModel.SyncStatus = "Syncing...";
        districtViewModel.StatusColor = "#FFA500"; // Orange
        districtViewModel.IsSyncEnabled = false;

        bool syncResult = await SyncDistrictToServer(districtViewModel.OriginalDistrict);

        if (syncResult)
        {
            districtViewModel.SyncStatus = "Synced ✓";
            districtViewModel.StatusColor = "#4CAF50"; // Green
            
            // ADD SUCCESS NOTIFICATION
            Application.Current.Dispatcher.Invoke(() =>
            {
                notificationsPopup?.AddDistrictSyncNotification(
                    districtViewModel.district_name, 
                    districtViewModel.client_name, 
                    true
                );
            });
            
            await RemoveDistrictFromPendingList(districtViewModel.OriginalDistrict);
            return true;
        }
        else
        {
            districtViewModel.SyncStatus = "Failed ✗";
            districtViewModel.StatusColor = "#F44336"; // Red
            districtViewModel.IsSyncEnabled = true;
            
            // ADD FAILURE NOTIFICATION
            Application.Current.Dispatcher.Invoke(() =>
            {
                notificationsPopup?.AddDistrictSyncNotification(
                    districtViewModel.district_name, 
                    districtViewModel.client_name, 
                    false
                );
            });
            
            return false;
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[SyncSingleDistrict] Exception: {ex}");
        districtViewModel.SyncStatus = "Error ✗";
        districtViewModel.StatusColor = "#F44336"; // Red
        districtViewModel.IsSyncEnabled = true;
        
        // ADD ERROR NOTIFICATION
        Application.Current.Dispatcher.Invoke(() =>
        {
            notificationsPopup?.AddDistrictSyncErrorNotification(
                districtViewModel.district_name, 
                districtViewModel.client_name, 
                ex.Message
            );
        });
        
        return false;
    }
}

        private async Task<bool> SyncDistrictToServer(District district)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Starting sync for district: '{district.DistrictName}'");
                
                string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                string token = Properties.Settings.Default.Token;
                
                // Ensure we have a valid token
                if (string.IsNullOrEmpty(token))
                {
                    System.Diagnostics.Debug.WriteLine("[SyncDistrictToServer] No token found in settings");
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
                        // Use the same action as in AddDistrictPopup.xaml.cs
                        form.Add(new StringContent("add_district"), "action");
                        form.Add(new StringContent(district.DistrictName ?? ""), "title");
                        
                        // Handle client_id
                        if (district.clientId.HasValue && district.clientId.Value > 0)
                        {
                            form.Add(new StringContent(district.clientId.Value.ToString()), "client_id");
                            System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Using client_id: {district.clientId.Value}");
                        }
                        else
                        {
                            // Try to get client_id from API if we're online
                            var clientId = await GetClientIdFromServer(district);
                            if (!string.IsNullOrEmpty(clientId))
                            {
                                form.Add(new StringContent(clientId), "client_id");
                                System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Found client_id from server: {clientId}");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] No valid client_id found for district: {district.DistrictName}");
                                MessageBox.Show($"Cannot find client for district '{district.DistrictName}'. Please verify client exists on server.", 
                                    "Client Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return false;
                            }
                        }

                        System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Sending district: {district.DistrictName}");

                        try
                        {
                            HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                            string responseContent = await response.Content.ReadAsStringAsync();
                            
                            System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Response status: {response.StatusCode}");
                            System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Response content: {responseContent}");

                            if (response.IsSuccessStatusCode)
                            {
                                try
                                {
                                    // Parse the JSON response
                                    dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
                                    
                                    // Check for status = 0 (success) based on your API response format
                                    if (jsonResponse != null && jsonResponse.status == 0)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Successfully synced district: {district.DistrictName}");
                                        
                                        // Optionally get the new district ID from server
                                        if (jsonResponse.data?.district?.id != null)
                                        {
                                            int newDistrictId = jsonResponse.data.district.id;
                                            System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] New district ID from server: {newDistrictId}");
                                        }
                                        
                                        return true;
                                    }
                                    else if (jsonResponse != null)
                                    {
                                        // API returned an error status
                                        string errorMessage = jsonResponse.message?.ToString() ?? 
                                                            jsonResponse.data?.message?.ToString() ?? 
                                                            "Unknown error";
                                        System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] API error: {errorMessage}");
                                        
                                        // Check for specific error messages
                                        if (errorMessage.Contains("already exists", StringComparison.OrdinalIgnoreCase))
                                        {
                                            // District already exists, consider it synced
                                            System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] District already exists on server");
                                            return true;
                                        }
                                        
                                        return false;
                                    }
                                }
                                catch (JsonException jsonEx)
                                {
                                    System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] JSON parsing error: {jsonEx.Message}");
                                    
                                    // Fallback: check for success indicators in raw response
                                    if (responseContent.Contains("\"status\":0") || 
                                        responseContent.Contains("created successfully", StringComparison.OrdinalIgnoreCase))
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Detected success in raw response");
                                        return true;
                                    }
                                }
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] HTTP error: {response.StatusCode}");
                                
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
                            System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] HTTP exception: {httpEx.Message}");
                            MessageBox.Show($"Network error: {httpEx.Message}", "Connection Error", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        catch (TaskCanceledException)
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Request timeout");
                            MessageBox.Show("Request timed out. Please check your connection.", "Timeout", 
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncDistrictToServer] Exception: {ex}");
                MessageBox.Show($"Sync failed: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private async Task<string> GetClientIdFromServer(District district)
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
                        form.Add(new StringContent("getAllClientsbyCompanyID"), "action");
                        
                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        if (response.IsSuccessStatusCode)
                        {
                            string json = await response.Content.ReadAsStringAsync();
                            var apiResponse = JsonConvert.DeserializeObject<ClientResponseApi>(json);
                            
                            if (apiResponse?.data != null)
                            {
                                // Get the client name for this district
                                var clientName = await GetClientNameForDistrict(district);
                                
                                // Try to match client by name
                                var matchedClient = apiResponse.data.FirstOrDefault(c => 
                                    c.name?.Equals(clientName, StringComparison.OrdinalIgnoreCase) == true);
                                
                                if (matchedClient != null && matchedClient.id != null)
                                {
                                    return matchedClient.id.ToString();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetClientIdFromServer] Exception: {ex}");
            }
            
            return null;
        }

        private async Task RemoveDistrictFromPendingList(District syncedDistrict)
        {
            try
            {
                string cachedDistrictsAdded = Properties.Settings.Default.CachedDistrictsAdded;
                if (!string.IsNullOrEmpty(cachedDistrictsAdded))
                {
                    var cachedDistrictsAddedList = JsonConvert.DeserializeObject<List<District>>(cachedDistrictsAdded);
                    if (cachedDistrictsAddedList != null)
                    {
                        // Remove the synced district
                        var removed = cachedDistrictsAddedList.RemoveAll(d => 
                            d.DistrictName?.Equals(syncedDistrict.DistrictName, StringComparison.OrdinalIgnoreCase) == true);
                        
                        Properties.Settings.Default.CachedDistrictsAdded = JsonConvert.SerializeObject(cachedDistrictsAddedList);
                        Properties.Settings.Default.Save();
                        
                        System.Diagnostics.Debug.WriteLine($"[RemoveDistrictFromPendingList] Removed {removed} district(s) named '{syncedDistrict.DistrictName}' from pending list");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RemoveDistrictFromPendingList] Exception: {ex}");
            }
        }

        private void ClearAllSyncedDistricts()
        {
            try
            {
                // Clear all pending districts if all synced successfully
                Properties.Settings.Default.CachedDistrictsAdded = JsonConvert.SerializeObject(new List<District>());
                Properties.Settings.Default.Save();
                
                // Clear the UI
                pendingDistricts?.Clear();
                SyncStatusText.Text = "All districts synced successfully!";
                
                System.Diagnostics.Debug.WriteLine("[ClearAllSyncedDistricts] Cleared all synced districts from pending list");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ClearAllSyncedDistricts] Exception: {ex}");
            }
        }

        // Method to refresh the districts list
        public void RefreshPendingDistricts()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[RefreshPendingDistricts] Refreshing pending districts list...");
                
                // Clear current list
                if (pendingDistricts != null)
                {
                    pendingDistricts.Clear();
                }
                
                // Reload districts
                LoadDistricts();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RefreshPendingDistricts] Exception: {ex}");
            }
        }

        private async void RemoveDistrictButton_Click(object sender, RoutedEventArgs e)
{
    try
    {
        if (sender is Button button && button.Tag is SyncDistrictViewModel districtToRemove)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to remove '{districtToRemove.district_name}' from the pending sync list?\n\nThis will permanently delete it from local storage and it won't be synced to the server.",
                "Confirm Removal",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                System.Diagnostics.Debug.WriteLine($"[RemoveDistrictButton_Click] Removing district: {districtToRemove.district_name}");
                
                // ADD REMOVAL NOTIFICATION
                Application.Current.Dispatcher.Invoke(() =>
                {
                    notificationsPopup?.AddDistrictRemovalNotification(
                        districtToRemove.district_name,
                        districtToRemove.client_name
                    );
                });
                
                // Remove from the UI collection
                pendingDistricts.Remove(districtToRemove);
                
                // Remove from cached storage
                await RemoveDistrictFromPendingList(districtToRemove.OriginalDistrict);
                
                // Update status text
                if (pendingDistricts.Count == 0)
                {
                    SyncStatusText.Text = "No pending districts to sync";
                    MessageBox.Show("All pending districts have been removed.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    SyncStatusText.Text = $"Found {pendingDistricts.Count} pending districts for sync";
                }
                
                System.Diagnostics.Debug.WriteLine($"[RemoveDistrictButton_Click] Successfully removed district. Remaining count: {pendingDistricts.Count}");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("[RemoveDistrictButton_Click] Invalid button or district data");
            MessageBox.Show("Unable to identify the district to remove.", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[RemoveDistrictButton_Click] Exception: {ex}");
        MessageBox.Show($"Error removing district: {ex.Message}", "Error", 
            MessageBoxButton.OK, MessageBoxImage.Error);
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
    }
}