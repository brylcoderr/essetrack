using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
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
    public class SyncAssetViewModel : INotifyPropertyChanged
    {
        private string _syncStatus = "";
        private bool _isSyncEnabled = true;
        private string _statusColor = "#666666";

        public string equipment_id { get; set; }
        public string district_name { get; set; }
        public string area_name { get; set; }
        public string surface_name { get; set; }
        public string facility { get; set; }
        public string manufacturer { get; set; }
        public string equipement_description { get; set; }
        public string client_name { get; set; }
        public string asset_type_name { get; set; }
        public Asset OriginalAsset { get; set; }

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
    /// Interaction logic for PendingSyncAssets.xaml
    /// </summary>
    public partial class PendingSyncAssets : Page
    {
        private ObservableCollection<SyncAssetViewModel> pendingAssets;
        private readonly HttpClient httpClient;
        private NotificationsPopup notificationsPopup;

        public PendingSyncAssets()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncAssets] Constructor started");
                
                InitializeComponent();
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncAssets] InitializeComponent completed");
                
                // Initialize HttpClient with error handling
                try
                {
                    httpClient = new HttpClient();
                    httpClient.Timeout = TimeSpan.FromSeconds(30);
                    System.Diagnostics.Debug.WriteLine("[PendingSyncAssets] HttpClient initialized");
                }
                catch (Exception httpEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[PendingSyncAssets] HttpClient initialization error: {httpEx}");
                }
                
                // Initialize collections
                pendingAssets = new ObservableCollection<SyncAssetViewModel>();
                
                // Defer loading to Loaded event to ensure UI is ready
                this.Loaded += PendingSyncAssets_Loaded;
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncAssets] Constructor completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncAssets] Constructor error: {ex}");
                System.Diagnostics.Debug.WriteLine($"[PendingSyncAssets] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Error initializing sync page: {ex.Message}", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void PendingSyncAssets_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncAssets] Page loaded, starting LoadAssets");
                
                // Initialize notifications popup reference
                InitializeNotificationsPopup();
                
                // Load assets
                LoadAssets();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncAssets_Loaded] Error: {ex}");
                MessageBox.Show($"Error loading pending assets: {ex.Message}", 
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
                        System.Diagnostics.Debug.WriteLine("[PendingSyncAssets] NotificationsPopup initialized successfully");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("[PendingSyncAssets] MainLayout not found");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncAssets] Failed to initialize notifications: {ex.Message}");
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

        private async void LoadAssets()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[LoadAssets] Starting to load assets");
                
                // Ensure UI elements exist
                if (AssetItemsControl == null || SyncStatusText == null)
                {
                    System.Diagnostics.Debug.WriteLine("[LoadAssets] UI elements not ready");
                    return;
                }
                
                // Check network connectivity first
                if (!NetworkService.Instance.IsConnectedToInternet())
                {
                    MessageBox.Show("You need to be online to sync pending assets.", 
                        "Offline", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                string cachedAssetsAdded = Properties.Settings.Default.CachedAssetsAdded;
                System.Diagnostics.Debug.WriteLine($"[LoadAssets] CachedAssetsAdded content: {cachedAssetsAdded?.Length ?? 0} chars");
                
                if (string.IsNullOrEmpty(cachedAssetsAdded))
                {
                    System.Diagnostics.Debug.WriteLine("[LoadAssets] No cached assets found");
                    
                    Dispatcher.Invoke(() =>
                    {
                        AssetItemsControl.ItemsSource = null;
                        if (EmptyStatePanel != null)
                            EmptyStatePanel.Visibility = Visibility.Visible;
                        SyncStatusText.Text = "No pending assets to sync";
                    });
                    
                    MessageBox.Show("No pending assets found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                List<Asset> cachedAssetsAddedList = null;
                try
                {
                    cachedAssetsAddedList = JsonConvert.DeserializeObject<List<Asset>>(cachedAssetsAdded);
                    System.Diagnostics.Debug.WriteLine($"[LoadAssets] Deserialized {cachedAssetsAddedList?.Count ?? 0} assets");
                }
                catch (JsonException jsonEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[LoadAssets] JSON deserialization error: {jsonEx}");
                    MessageBox.Show($"Error reading cached assets: {jsonEx.Message}", 
                        "Data Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                if (cachedAssetsAddedList == null || !cachedAssetsAddedList.Any())
                {
                    System.Diagnostics.Debug.WriteLine("[LoadAssets] Deserialized list is null or empty");
                    
                    Dispatcher.Invoke(() =>
                    {
                        AssetItemsControl.ItemsSource = null;
                        if (EmptyStatePanel != null)
                            EmptyStatePanel.Visibility = Visibility.Visible;
                        SyncStatusText.Text = "No pending assets to sync";
                    });
                    
                    MessageBox.Show("No pending assets found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Clear and repopulate the collection
                pendingAssets.Clear();

                foreach (var asset in cachedAssetsAddedList)
                {
                    try
                    {
                        var syncAsset = new SyncAssetViewModel
                        {
                            equipment_id = asset.EquipmentId ?? "N/A",
                            client_name = await GetClientNameForAsset(asset),
                            asset_type_name = await GetAssetTypeNameForAsset(asset),
                            surface_name = await GetSurfaceNameForAsset(asset),
                            facility = asset.Facility ?? "N/A",
                            manufacturer = asset.Manufacturer ?? "N/A",
                            equipement_description = asset.EquipmentDescription ?? "",
                            OriginalAsset = asset,
                            SyncStatus = "Pending",
                            StatusColor = "#666666"
                        };
                        
                        pendingAssets.Add(syncAsset);
                        
                        System.Diagnostics.Debug.WriteLine($"[LoadAssets] Added asset: '{syncAsset.equipment_id}' from client: '{syncAsset.client_name}'");
                    }
                    catch (Exception assetEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"[LoadAssets] Error adding asset: {assetEx}");
                    }
                }

                // Update UI on dispatcher thread
                Dispatcher.Invoke(() =>
                {
                    AssetItemsControl.ItemsSource = pendingAssets;
                    if (EmptyStatePanel != null)
                        EmptyStatePanel.Visibility = Visibility.Collapsed;
                    SyncStatusText.Text = $"Found {pendingAssets.Count} pending assets for sync";
                });
                
                System.Diagnostics.Debug.WriteLine($"[LoadAssets] Successfully loaded {pendingAssets.Count} assets for sync");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadAssets] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"[LoadAssets] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Failed to load pending assets: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<string> GetClientNameForAsset(Asset asset)
        {
            try
            {
                // First try to get from cached assets (main cache)
                string cachedAssetsJson = Properties.Settings.Default.CachedAssets;
                if (!string.IsNullOrEmpty(cachedAssetsJson))
                {
                    var cachedAssetsList = JsonConvert.DeserializeObject<List<AssetViewModel>>(cachedAssetsJson);
                    var matchedAsset = cachedAssetsList?.FirstOrDefault(ca => 
                        !string.IsNullOrEmpty(ca.Client));
                    
                    if (matchedAsset != null && !string.IsNullOrEmpty(matchedAsset.Client))
                    {
                        return matchedAsset.Client;
                    }
                }

                // Fallback to the asset's stored client ID
                if (!string.IsNullOrEmpty(asset.Client))
                {
                    return $"Client {asset.Client}";
                }

                return "Unknown Client";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetClientNameForAsset] Exception: {ex}");
                return "Unknown Client";
            }
        }

        private async Task<string> GetAssetTypeNameForAsset(Asset asset)
        {
            try
            {
                // First try to get from cached assets (main cache)
                string cachedAssetsJson = Properties.Settings.Default.CachedAssets;
                if (!string.IsNullOrEmpty(cachedAssetsJson))
                {
                    var cachedAssetsList = JsonConvert.DeserializeObject<List<AssetViewModel>>(cachedAssetsJson);
                    var matchedAsset = cachedAssetsList?.FirstOrDefault(ca => 
                        !string.IsNullOrEmpty(ca.AssetType));
                    
                    if (matchedAsset != null && !string.IsNullOrEmpty(matchedAsset.AssetType))
                    {
                        return matchedAsset.AssetType;
                    }
                }

                // Fallback to the asset's stored asset type ID
                if (!string.IsNullOrEmpty(asset.AssetType))
                {
                    return $"Asset Type {asset.AssetType}";
                }

                return "Unknown Asset Type";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetAssetTypeNameForAsset] Exception: {ex}");
                return "Unknown Asset Type";
            }
        }

        private async Task<string> GetSurfaceNameForAsset(Asset asset)
        {
            try
            {
                // First try to get from cached assets (main cache)
                string cachedAssetsJson = Properties.Settings.Default.CachedAssets;
                if (!string.IsNullOrEmpty(cachedAssetsJson))
                {
                    var cachedAssetsList = JsonConvert.DeserializeObject<List<AssetViewModel>>(cachedAssetsJson);
                    var matchedAsset = cachedAssetsList?.FirstOrDefault(ca => 
                        !string.IsNullOrEmpty(ca.Surface));
                    
                    if (matchedAsset != null && !string.IsNullOrEmpty(matchedAsset.Surface))
                    {
                        return matchedAsset.Surface;
                    }
                }

                // Fallback to the asset's stored surface ID
                if (!string.IsNullOrEmpty(asset.Surface))
                {
                    return $"Surface {asset.Surface}";
                }

                return "Unknown Surface";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetSurfaceNameForAsset] Exception: {ex}");
                return "Unknown Surface";
            }
        }

        private async void SyncAssetButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var assetToSync = button?.Tag as SyncAssetViewModel;
            
            if (assetToSync == null) return;

            if (!NetworkService.Instance.IsConnectedToInternet())
            {
                MessageBox.Show("No internet connection. Please connect to sync assets.", 
                    "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await SyncSingleAsset(assetToSync);
        }

        private async void SyncAllButton_Click(object sender, RoutedEventArgs e)
        {
            if (!NetworkService.Instance.IsConnectedToInternet())
            {
                MessageBox.Show("No internet connection. Please connect to sync assets.", 
                    "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (pendingAssets == null || !pendingAssets.Any())
            {
                MessageBox.Show("No assets to sync.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SyncAllButton.IsEnabled = false;
            SyncStatusText.Text = "Syncing all assets...";

            int successCount = 0;
            int totalCount = pendingAssets.Count;

            foreach (var asset in pendingAssets.ToList())
            {
                if (asset.IsSyncEnabled && asset.SyncStatus != "Synced")
                {
                    bool result = await SyncSingleAsset(asset);
                    if (result)
                        successCount++;
                    
                    // Add a small delay between syncs to avoid overwhelming the server
                    await Task.Delay(500);
                }
            }

            // ADD BATCH NOTIFICATION
            Application.Current.Dispatcher.Invoke(() =>
            {
                notificationsPopup?.AddBatchSyncNotification(successCount, totalCount, "assets");
            });

            SyncAllButton.IsEnabled = true;
            SyncStatusText.Text = $"Sync completed: {successCount}/{totalCount} assets synced successfully.";

            if (successCount == totalCount)
            {
                MessageBox.Show($"All assets synced successfully!", "Success", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                
                // Clear the pending list if all synced successfully
                ClearAllSyncedAssets();
            }
            else if (successCount > 0)
            {
                MessageBox.Show($"Sync completed with some errors. {successCount}/{totalCount} assets synced.", 
                    "Partial Success", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show($"Failed to sync assets. Please check your connection and try again.", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<bool> SyncSingleAsset(SyncAssetViewModel assetViewModel)
        {
            try
            {
                assetViewModel.SyncStatus = "Syncing...";
                assetViewModel.StatusColor = "#FFA500"; // Orange
                assetViewModel.IsSyncEnabled = false;

                bool syncResult = await SyncAssetToServer(assetViewModel.OriginalAsset);

                if (syncResult)
                {
                    assetViewModel.SyncStatus = "Synced ✓";
                    assetViewModel.StatusColor = "#4CAF50"; // Green
                    
                    // ADD SUCCESS NOTIFICATION with detailed asset info
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        notificationsPopup?.AddAssetSyncNotification(
                            assetViewModel.equipment_id, 
                            assetViewModel.client_name,
                            assetViewModel.asset_type_name,
                            true
                        );
                    });
                    
                    // Remove the asset from cached assets added since it's now synced
                    await RemoveAssetFromPendingList(assetViewModel.OriginalAsset);
                    
                    return true;
                }
                else
                {
                    assetViewModel.SyncStatus = "Failed ✗";
                    assetViewModel.StatusColor = "#F44336"; // Red
                    assetViewModel.IsSyncEnabled = true;
                    
                    // ADD FAILURE NOTIFICATION with detailed asset info
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        notificationsPopup?.AddAssetSyncNotification(
                            assetViewModel.equipment_id, 
                            assetViewModel.client_name,
                            assetViewModel.asset_type_name,
                            false
                        );
                    });
                    
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncSingleAsset] Exception: {ex}");
                assetViewModel.SyncStatus = "Error ✗";
                assetViewModel.StatusColor = "#F44336"; // Red
                assetViewModel.IsSyncEnabled = true;
                
                // ADD ERROR NOTIFICATION with detailed asset info
                Application.Current.Dispatcher.Invoke(() =>
                {
                    notificationsPopup?.AddAssetSyncNotification(
                        assetViewModel.equipment_id, 
                        assetViewModel.client_name,
                        assetViewModel.asset_type_name,
                        false
                    );
                });
                
                return false;
            }
        }

        private async Task<bool> SyncAssetToServer(Asset asset)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Starting sync for asset: '{asset.EquipmentId}'");
                
                string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                string token = Properties.Settings.Default.Token;
                
                // Ensure we have a valid token
                if (string.IsNullOrEmpty(token))
                {
                    System.Diagnostics.Debug.WriteLine("[SyncAssetToServer] No token found in settings");
                    MessageBox.Show("Authentication token not found. Please login again.", "Auth Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                using (HttpClient client = new HttpClient())
                {
                    // Set timeout
                    client.Timeout = TimeSpan.FromMinutes(2);
                    
                    // Add authorization header
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    
                    // Create multipart form data content (same as AddAssetToServerAsync)
                    using (var form = new MultipartFormDataContent())
                    {
                        // Create form data exactly like in AddAssetsPopup
                        var formData = new Dictionary<string, string>
                        {
                            ["action"] = "add_asset",
                            ["client_id"] = asset.Client ?? "",
                            ["equipment_id"] = asset.EquipmentId ?? "",
                            ["surface_id"] = asset.Surface ?? "",
                            ["asset_type_id"] = asset.AssetType ?? "",
                            ["last_inspection_date"] = asset.LastInspectionDate ?? "",
                            ["next_inspection_date"] = asset.NextInspectionDate ?? "",
                            ["date_built"] = asset.DateBuilt ?? "",
                            ["inspection_observation"] = asset.inspection_observation ?? "",
                            ["inspection_recommendation"] = asset.inspection_recommendation ?? "",
                            ["inspection_type"] = asset.InspectionType ?? "",
                            ["facility"] = asset.Facility ?? "",
                            ["dh"] = asset.DH ?? "",
                            ["serial_number"] = asset.SerialNumber ?? "",
                            ["crn"] = asset.CRN ?? "",
                            ["national_board"] = asset.NationalBoard ?? "",
                            ["equipement_description"] = asset.EquipmentDescription ?? "",
                            ["equipement_category"] = asset.EquipmentCategory ?? "",
                            ["manufacturer"] = asset.Manufacturer ?? "",
                            ["manway"] = asset.Manway ?? "",
                            ["a_number"] = asset.ANumber ?? "",
                            ["status"] = asset.Status ?? "",
                            ["service"] = asset.Service ?? ""
                        };

                        // Add all form content
                        foreach (var kvp in formData)
                        {
                            form.Add(new StringContent(kvp.Value), kvp.Key);
                        }

                        System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Sending asset: {asset.EquipmentId}");

                        try
                        {
                            HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                            string responseContent = await response.Content.ReadAsStringAsync();
                            
                            System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Response status: {response.StatusCode}");
                            System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Response content: {responseContent}");

                            if (response.IsSuccessStatusCode)
                            {
                                try
                                {
                                    // Parse the JSON response
                                    dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
                                    
                                    // Check for status = 0 (success) and success message
                                    if (jsonResponse != null && jsonResponse.status == 0)
                                    {
                                        // Check for the exact success message structure
                                        string message = jsonResponse.data?.message?.ToString() ?? "";
                                        
                                        if (message == "Company asset created successfully.")
                                        {
                                            System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Successfully synced asset: {asset.EquipmentId}");
                                            
                                            // Get the new asset ID from server response
                                            if (jsonResponse.data?.data?.id != null)
                                            {
                                                int newAssetId = jsonResponse.data.data.id;
                                                string equipmentId = jsonResponse.data.data.equipment_id?.ToString() ?? "";
                                                System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] New asset ID from server: {newAssetId}, Equipment ID: {equipmentId}");
                                            }
                                            
                                            return true;
                                        }
                                        else
                                        {
                                            System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Unexpected success message: {message}");
                                            // Still consider it successful if status is 0, but log the difference
                                            return true;
                                        }
                                    }
                                    else if (jsonResponse != null)
                                    {
                                        // API returned an error status
                                        string errorMessage = jsonResponse.data?.message?.ToString() ?? 
                                                            jsonResponse.message?.ToString() ?? 
                                                            $"API returned status: {jsonResponse.status}";
                                        System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] API error: {errorMessage}");
                                        
                                        // Check for specific error messages that indicate asset already exists
                                        if (errorMessage.Contains("already exists", StringComparison.OrdinalIgnoreCase) ||
                                            errorMessage.Contains("duplicate", StringComparison.OrdinalIgnoreCase) ||
                                            errorMessage.Contains("Equipment ID already exists", StringComparison.OrdinalIgnoreCase))
                                        {
                                            // Asset already exists, consider it synced
                                            System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Asset already exists on server");
                                            return true;
                                        }
                                        
                                        MessageBox.Show($"Failed to sync asset '{asset.EquipmentId}': {errorMessage}", 
                                            "Sync Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                                        return false;
                                    }
                                    else
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Null JSON response");
                                        return false;
                                    }
                                }
                                catch (JsonException jsonEx)
                                {
                                    System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] JSON parsing error: {jsonEx.Message}");
                                    
                                    // Fallback: check for success indicators in raw response
                                    if (responseContent.Contains("\"status\":0") && 
                                        responseContent.Contains("created successfully", StringComparison.OrdinalIgnoreCase))
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Detected success in raw response");
                                        return true;
                                    }
                                }
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] HTTP error: {response.StatusCode}");
                                
                                // Check if it's an authentication issue
                                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                                {
                                    MessageBox.Show("Authentication failed. Please login again.", "Auth Error", 
                                        MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                                else
                                {
                                    MessageBox.Show($"Server error ({response.StatusCode}): {responseContent}", 
                                        "Server Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                        catch (HttpRequestException httpEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] HTTP exception: {httpEx.Message}");
                            MessageBox.Show($"Network error: {httpEx.Message}", "Connection Error", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        catch (TaskCanceledException)
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Request timeout");
                            MessageBox.Show("Request timed out. Please check your connection.", "Timeout", 
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncAssetToServer] Exception: {ex}");
                MessageBox.Show($"Sync failed: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private async Task RemoveAssetFromPendingList(Asset syncedAsset)
        {
            try
            {
                string cachedAssetsAdded = Properties.Settings.Default.CachedAssetsAdded;
                if (!string.IsNullOrEmpty(cachedAssetsAdded))
                {
                    var cachedAssetsAddedList = JsonConvert.DeserializeObject<List<Asset>>(cachedAssetsAdded);
                    if (cachedAssetsAddedList != null)
                    {
                        // Remove the synced asset by Equipment ID
                        var removed = cachedAssetsAddedList.RemoveAll(a => 
                            a.EquipmentId?.Equals(syncedAsset.EquipmentId, StringComparison.OrdinalIgnoreCase) == true);
                        
                        Properties.Settings.Default.CachedAssetsAdded = JsonConvert.SerializeObject(cachedAssetsAddedList);
                        Properties.Settings.Default.Save();
                        
                        System.Diagnostics.Debug.WriteLine($"[RemoveAssetFromPendingList] Removed {removed} asset(s) with Equipment ID '{syncedAsset.EquipmentId}' from pending list");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RemoveAssetFromPendingList] Exception: {ex}");
            }
        }

        private void ClearAllSyncedAssets()
        {
            try
            {
                // Clear all pending assets if all synced successfully
                Properties.Settings.Default.CachedAssetsAdded = JsonConvert.SerializeObject(new List<Asset>());
                Properties.Settings.Default.Save();
                
                // Clear the UI
                pendingAssets?.Clear();
                if (EmptyStatePanel != null)
                    EmptyStatePanel.Visibility = Visibility.Visible;
                SyncStatusText.Text = "All assets synced successfully!";
                
                System.Diagnostics.Debug.WriteLine("[ClearAllSyncedAssets] Cleared all synced assets from pending list");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ClearAllSyncedAssets] Exception: {ex}");
            }
        }

        private async void RemoveAssetButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button button && button.Tag is SyncAssetViewModel assetToRemove)
                {
                    var result = MessageBox.Show(
                        $"Are you sure you want to remove asset '{assetToRemove.equipment_id}' from the pending sync list?\n\nThis will permanently delete it from local storage and it won't be synced to the server.",
                        "Confirm Removal",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        System.Diagnostics.Debug.WriteLine($"[RemoveAssetButton_Click] Removing asset: {assetToRemove.equipment_id}");
                        
                        // Remove from the UI collection
                        pendingAssets.Remove(assetToRemove);
                        
                        // Remove from cached storage
                        await RemoveAssetFromPendingList(assetToRemove.OriginalAsset);
                        
                        // Update status text and UI
                        if (pendingAssets.Count == 0)
                        {
                            SyncStatusText.Text = "No pending assets to sync";
                            if (EmptyStatePanel != null)
                                EmptyStatePanel.Visibility = Visibility.Visible;
                            
                            // Optionally show a message when all assets are removed
                            MessageBox.Show("All pending assets have been removed.", "Info", 
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            SyncStatusText.Text = $"Found {pendingAssets.Count} pending assets for sync";
                            if (EmptyStatePanel != null)
                                EmptyStatePanel.Visibility = Visibility.Collapsed;
                        }
                        
                        System.Diagnostics.Debug.WriteLine($"[RemoveAssetButton_Click] Successfully removed asset. Remaining count: {pendingAssets.Count}");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[RemoveAssetButton_Click] Invalid button or asset data");
                    MessageBox.Show("Unable to identify the asset to remove.", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RemoveAssetButton_Click] Exception: {ex}");
                MessageBox.Show($"Error removing asset: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshPendingAssets();
        }

        // Method to refresh the assets list
        public void RefreshPendingAssets()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[RefreshPendingAssets] Refreshing pending assets list...");
                
                // Clear current list
                if (pendingAssets != null)
                {
                    pendingAssets.Clear();
                }
                
                // Reload assets
                LoadAssets();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RefreshPendingAssets] Exception: {ex}");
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
    }
}