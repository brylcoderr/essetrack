using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Front_essetrack.Services;
using Newtonsoft.Json;
using System.Windows.Media;
using Front_essetrack.Views.Shared;

namespace Front_essetrack.Views
{
    public class SyncNcrViewModel : INotifyPropertyChanged
    {
        private string _syncStatus = "";
        private bool _isSyncEnabled = true;
        private string _statusColor = "#666666";

        public string ncr_title { get; set; }
        public string asset_equipment_id { get; set; }
        public string creation_date { get; set; }
        public string note { get; set; }
        public Ncr OriginalNcr { get; set; }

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
    /// Interaction logic for PendingSyncNcr.xaml
    /// </summary>
    public partial class PendingSyncNcr : Page
    {
        private ObservableCollection<SyncNcrViewModel> pendingNcrs;
        private readonly HttpClient httpClient;

        public PendingSyncNcr()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncNcr] Constructor started");
                
                InitializeComponent();
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncNcr] InitializeComponent completed");
                
                // Initialize HttpClient with error handling
                try
                {
                    httpClient = new HttpClient();
                    httpClient.Timeout = TimeSpan.FromSeconds(30);
                    System.Diagnostics.Debug.WriteLine("[PendingSyncNcr] HttpClient initialized");
                }
                catch (Exception httpEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[PendingSyncNcr] HttpClient initialization error: {httpEx}");
                }
                
                // Initialize collections
                pendingNcrs = new ObservableCollection<SyncNcrViewModel>();
                
                // Defer loading to Loaded event to ensure UI is ready
                this.Loaded += PendingSyncNcr_Loaded;
                
                System.Diagnostics.Debug.WriteLine("[PendingSyncNcr] Constructor completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PendingSyncNcr] Constructor error: {ex}");
                System.Diagnostics.Debug.WriteLine($"[PendingSyncNcr] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Error initializing sync page: {ex.Message}", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void PendingSyncNcr_Loaded(object sender, RoutedEventArgs e)
{
    try
    {
        System.Diagnostics.Debug.WriteLine("[PendingSyncNcr] Page loaded, starting LoadNcrs");
        
        // Initialize notifications popup reference
        InitializeNotificationsPopup();
        
        // Load NCRs
        LoadNcrs();
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[PendingSyncNcr_Loaded] Error: {ex}");
        MessageBox.Show($"Error loading pending NCRs: {ex.Message}", 
            "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

        private async void LoadNcrs()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[LoadNcrs] Starting to load NCRs");
                
                // Ensure UI elements exist
                if (NcrItemsControl == null || SyncStatusText == null)
                {
                    System.Diagnostics.Debug.WriteLine("[LoadNcrs] UI elements not ready");
                    return;
                }
                
                // Check network connectivity first
                if (!NetworkService.Instance.IsConnectedToInternet())
                {
                    MessageBox.Show("You need to be online to sync pending NCRs.", 
                        "Offline", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                string cachedNcrsAdded = Properties.Settings.Default.CachedNcrsAdded;
                System.Diagnostics.Debug.WriteLine($"[LoadNcrs] CachedNcrsAdded content: {cachedNcrsAdded?.Length ?? 0} chars");
                
                if (string.IsNullOrEmpty(cachedNcrsAdded))
                {
                    System.Diagnostics.Debug.WriteLine("[LoadNcrs] No cached NCRs found");
                    
                    Dispatcher.Invoke(() =>
                    {
                        NcrItemsControl.ItemsSource = null;
                        SyncStatusText.Text = "No pending NCRs to sync";
                    });
                    
                    MessageBox.Show("No pending NCRs found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                List<Ncr> cachedNcrsAddedList = null;
                try
                {
                    cachedNcrsAddedList = JsonConvert.DeserializeObject<List<Ncr>>(cachedNcrsAdded);
                    System.Diagnostics.Debug.WriteLine($"[LoadNcrs] Deserialized {cachedNcrsAddedList?.Count ?? 0} NCRs");
                }
                catch (JsonException jsonEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[LoadNcrs] JSON deserialization error: {jsonEx}");
                    MessageBox.Show($"Error reading cached NCRs: {jsonEx.Message}", 
                        "Data Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                
                if (cachedNcrsAddedList == null || !cachedNcrsAddedList.Any())
                {
                    System.Diagnostics.Debug.WriteLine("[LoadNcrs] Deserialized list is null or empty");
                    
                    Dispatcher.Invoke(() =>
                    {
                        NcrItemsControl.ItemsSource = null;
                        SyncStatusText.Text = "No pending NCRs to sync";
                    });
                    
                    MessageBox.Show("No pending NCRs found for sync.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Clear and repopulate the collection
                pendingNcrs.Clear();

                foreach (var ncr in cachedNcrsAddedList)
                {
                    try
                    {
                        var syncNcr = new SyncNcrViewModel
                        {
                            ncr_title = ncr.Title ?? "Unnamed NCR",
                            asset_equipment_id = ncr.AssetEquipmentId ?? "Unknown Asset",
                            creation_date = ncr.CreationDate ?? DateTime.Now.ToString("yyyy-MM-dd"),
                            note = ncr.Note ?? "",
                            OriginalNcr = ncr,
                            SyncStatus = "Pending",
                            StatusColor = "#666666"
                        };
                        
                        pendingNcrs.Add(syncNcr);
                        
                        System.Diagnostics.Debug.WriteLine($"[LoadNcrs] Added NCR: '{syncNcr.ncr_title}' for asset: '{syncNcr.asset_equipment_id}'");
                    }
                    catch (Exception ncrEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"[LoadNcrs] Error adding NCR: {ncrEx}");
                    }
                }

                // Update UI on dispatcher thread
                Dispatcher.Invoke(() =>
                {
                    NcrItemsControl.ItemsSource = pendingNcrs;
                    SyncStatusText.Text = $"Found {pendingNcrs.Count} pending NCRs for sync";
                });
                
                System.Diagnostics.Debug.WriteLine($"[LoadNcrs] Successfully loaded {pendingNcrs.Count} NCRs for sync");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadNcrs] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"[LoadNcrs] Stack trace: {ex.StackTrace}");
                
                MessageBox.Show($"Failed to load pending NCRs: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void SyncNcrButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var ncrToSync = button?.Tag as SyncNcrViewModel;
            
            if (ncrToSync == null) return;

            if (!NetworkService.Instance.IsConnectedToInternet())
            {
                MessageBox.Show("No internet connection. Please connect to sync NCRs.", 
                    "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await SyncSingleNcr(ncrToSync);
        }



        // 1. Add a property to hold reference to the notifications popup
private NotificationsPopup notificationsPopup;


private void InitializeNotificationsPopup()
{
    try
    {
        // Find the MainLayout in the visual tree
        var mainWindow = Application.Current.MainWindow;
        if (mainWindow != null)
        {
            // Find MainLayout in the window
            var mainLayout = FindVisualChild<MainLayout>(mainWindow);
            if (mainLayout != null)
            {
                // Access the NotificationsPopupControl from MainLayout
                notificationsPopup = mainLayout.NotificationsPopupControl;
                System.Diagnostics.Debug.WriteLine("[PendingSyncNcr] NotificationsPopup initialized successfully");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[PendingSyncNcr] MainLayout not found");
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[PendingSyncNcr] Failed to initialize notifications: {ex.Message}");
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
// 2. Add this method to set the notifications popup reference
public void SetNotificationsPopup(NotificationsPopup popup)
{
    notificationsPopup = popup;
}

      private async void SyncAllButton_Click(object sender, RoutedEventArgs e)
{
    if (!NetworkService.Instance.IsConnectedToInternet())
    {
        MessageBox.Show("No internet connection. Please connect to sync NCRs.", 
            "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
    }

    if (pendingNcrs == null || !pendingNcrs.Any())
    {
        MessageBox.Show("No NCRs to sync.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        return;
    }

    SyncAllButton.IsEnabled = false;
    SyncStatusText.Text = "Syncing all NCRs...";

    int successCount = 0;
    int totalCount = pendingNcrs.Count;

    foreach (var ncr in pendingNcrs.ToList())
    {
        if (ncr.IsSyncEnabled && ncr.SyncStatus != "Synced")
        {
            bool result = await SyncSingleNcr(ncr);
            if (result)
                successCount++;
            
            // Add a small delay between syncs to avoid overwhelming the server
            await Task.Delay(500);
        }
    }

    // Send batch sync notification
    Application.Current.Dispatcher.Invoke(() =>
    {
        notificationsPopup?.AddBatchSyncNotification(successCount, totalCount);
    });

    SyncAllButton.IsEnabled = true;
    SyncStatusText.Text = $"Sync completed: {successCount}/{totalCount} NCRs synced successfully.";

    if (successCount == totalCount)
    {
        MessageBox.Show($"All NCRs synced successfully!", "Success", 
            MessageBoxButton.OK, MessageBoxImage.Information);
        
        // Clear the pending list if all synced successfully
        ClearAllSyncedNcrs();
    }
    else if (successCount > 0)
    {
        MessageBox.Show($"Sync completed with some errors. {successCount}/{totalCount} NCRs synced.", 
            "Partial Success", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
    else
    {
        MessageBox.Show($"Failed to sync NCRs. Please check your connection and try again.", 
            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

        private async Task<bool> SyncSingleNcr(SyncNcrViewModel ncrViewModel)
{
    try
    {
        ncrViewModel.SyncStatus = "Syncing...";
        ncrViewModel.StatusColor = "#FFA500"; // Orange
        ncrViewModel.IsSyncEnabled = false;

        bool syncResult = await SyncNcrToServer(ncrViewModel.OriginalNcr);

        if (syncResult)
        {
            ncrViewModel.SyncStatus = "Synced ✓";
            ncrViewModel.StatusColor = "#4CAF50"; // Green
            
            // Send success notification
            Application.Current.Dispatcher.Invoke(() =>
            {
                notificationsPopup?.AddSyncNotification(
                    ncrViewModel.ncr_title, 
                    ncrViewModel.asset_equipment_id, 
                    true
                );
            });
            
            // Remove the NCR from cached NCRs added since it's now synced
            await RemoveNcrFromPendingList(ncrViewModel.OriginalNcr);
            
            return true;
        }
        else
        {
            ncrViewModel.SyncStatus = "Failed ✗";
            ncrViewModel.StatusColor = "#F44336"; // Red
            ncrViewModel.IsSyncEnabled = true;
            
            // Send failure notification
            Application.Current.Dispatcher.Invoke(() =>
            {
                notificationsPopup?.AddSyncNotification(
                    ncrViewModel.ncr_title, 
                    ncrViewModel.asset_equipment_id, 
                    false
                );
            });
            
            return false;
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[SyncSingleNcr] Exception: {ex}");
        ncrViewModel.SyncStatus = "Error ✗";
        ncrViewModel.StatusColor = "#F44336"; // Red
        ncrViewModel.IsSyncEnabled = true;
        
        // Send error notification
        Application.Current.Dispatcher.Invoke(() =>
        {
            notificationsPopup?.AddSyncNotification(
                ncrViewModel.ncr_title, 
                ncrViewModel.asset_equipment_id, 
                false
            );
        });
        
        return false;
    }
}

        private async Task<bool> SyncNcrToServer(Ncr ncr)
{
    try
    {
        System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Starting sync for NCR: '{ncr.Title}'");
        
        string apiUrl = "https://app.essetrack.com/report/apis/index.php";
        string token = Properties.Settings.Default.Token;
        
        if (string.IsNullOrEmpty(token))
        {
            System.Diagnostics.Debug.WriteLine("[SyncNcrToServer] No token found");
            MessageBox.Show("Authentication token not found. Please login again.", "Auth Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }

        using (HttpClient client = new HttpClient())
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            
            using (var form = new MultipartFormDataContent())
            {
                form.Add(new StringContent("add_ncr"), "action");
                
                string companyAssetIdToUse = null;

// Always try to get the real asset ID from server first
var serverAssetId = await GetAssetIdFromServer(ncr.AssetEquipmentId);
if (!string.IsNullOrEmpty(serverAssetId))
{
    companyAssetIdToUse = serverAssetId;
    System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✓ Found server asset ID: {companyAssetIdToUse} for equipment: {ncr.AssetEquipmentId}");
}
else
{
    // If server lookup fails, only use cached ID if it's a reasonable value (not a hash)
    if (ncr.CompanyAssetId.HasValue && ncr.CompanyAssetId.Value > 0 && ncr.CompanyAssetId.Value < 100000)
    {
        // Validate this ID exists on server
        if (await ValidateAssetIdExists(ncr.CompanyAssetId.Value.ToString()))
        {
            companyAssetIdToUse = ncr.CompanyAssetId.Value.ToString();
            System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✓ Validated cached asset ID: {companyAssetIdToUse}");
        }
        else
        {
            System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✗ Cached asset ID {ncr.CompanyAssetId.Value} not found on server");
        }
    }
    else if (ncr.CompanyAssetId.HasValue)
    {
        System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✗ Rejecting cached asset ID {ncr.CompanyAssetId.Value} (likely a hash value)");
    }
}

if (string.IsNullOrEmpty(companyAssetIdToUse))
{
    System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✗ No valid asset_id found for equipment: '{ncr.AssetEquipmentId}'");
    MessageBox.Show($"Asset '{ncr.AssetEquipmentId}' not found on server. Cannot sync NCR '{ncr.Title}'.\n\nPlease ensure the asset exists and try again.", 
        "Asset Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
    return false;
}
                
                // 2. VALIDATE TITLE
                string title = ncr.Title?.Trim();
                if (string.IsNullOrEmpty(title))
                {
                    System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Title is empty");
                    MessageBox.Show("NCR title cannot be empty.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                
                // 3. FIX DATE FORMAT
                string formattedDate;
                try
                {
                    if (!string.IsNullOrEmpty(ncr.CreationDate))
                    {
                        // Try to parse the existing date and reformat it
                        if (DateTime.TryParse(ncr.CreationDate, out DateTime parsedDate))
                        {
                            // Convert to ISO 8601 format with UTC timezone like the server expects
                            formattedDate = parsedDate.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ");
                        }
                        else
                        {
                            // If parsing fails, use current date
                            formattedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ");
                        }
                    }
                    else
                    {
                        // Use current UTC date if no date provided
                        formattedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ");
                    }
                    
                    System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Formatted date: {formattedDate}");
                }
                catch (Exception dateEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Date formatting error: {dateEx.Message}");
                    formattedDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ");
                }
                
                // 4. ADD VALIDATED DATA TO FORM
                form.Add(new StringContent(companyAssetIdToUse), "company_asset_id");
                form.Add(new StringContent(title), "title");
                form.Add(new StringContent(formattedDate), "creation_date");
                form.Add(new StringContent(ncr.Note ?? ""), "note");

                // 5. VALIDATE AND ADD IMAGE
                if (!string.IsNullOrEmpty(ncr.ImagePath))
                {
                    if (File.Exists(ncr.ImagePath))
                    {
                        try
                        {
                            byte[] imageData = File.ReadAllBytes(ncr.ImagePath);
                            if (imageData.Length > 0)
                            {
                                form.Add(new ByteArrayContent(imageData, 0, imageData.Length), "service", Path.GetFileName(ncr.ImagePath));
                                System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Added image: {Path.GetFileName(ncr.ImagePath)} ({imageData.Length} bytes)");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Image file is empty: {ncr.ImagePath}");
                            }
                        }
                        catch (Exception imgEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Image read error: {imgEx.Message}");
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Image file not found: {ncr.ImagePath}");
                    }
                }

                // 6. LOG WHAT WE'RE SENDING
                System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Sending data:");
                System.Diagnostics.Debug.WriteLine($"  - action: add_ncr");
                System.Diagnostics.Debug.WriteLine($"  - company_asset_id: {companyAssetIdToUse}");
                System.Diagnostics.Debug.WriteLine($"  - title: {title}");
                System.Diagnostics.Debug.WriteLine($"  - creation_date: {formattedDate}");
                System.Diagnostics.Debug.WriteLine($"  - note: {ncr.Note ?? "(empty)"}");

                // 7. SEND REQUEST
                HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                string responseContent = await response.Content.ReadAsStringAsync();
                
                System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Full Response: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
                        
                        if (jsonResponse != null)
                        {
                            int status = (int)jsonResponse.status;
                            System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] API Status: {status}");
                            
                            if (status == 1)
                            {
                                System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✓ SUCCESS: NCR '{ncr.Title}' synced successfully");
                                
                                if (jsonResponse.data?.data?.id != null)
                                {
                                    int newNcrId = (int)jsonResponse.data.data.id;
                                    System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] New NCR ID: {newNcrId}");
                                }
                                
                                return true;
                            }
                            else
                            {
                                // Get detailed error message
                                string errorMessage = "Unknown validation error";
                                
                                if (jsonResponse.message != null)
                                {
                                    errorMessage = jsonResponse.message.ToString();
                                }
                                else if (jsonResponse.data?.message != null)
                                {
                                    errorMessage = jsonResponse.data.message.ToString();
                                }
                                else if (jsonResponse.errors != null)
                                {
                                    errorMessage = jsonResponse.errors.ToString();
                                }
                                
                                System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✗ Validation Error: {errorMessage}");
                                MessageBox.Show($"Validation Error: {errorMessage}\n\nNCR: {title}\nAsset: {ncr.AssetEquipmentId}", 
                                    "Server Validation Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                                
                                return false;
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✗ NULL JSON response");
                            return false;
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✗ JSON parsing error: {jsonEx.Message}");
                        System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Raw response: {responseContent}");
                        return false;
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✗ HTTP Error: {response.StatusCode}");
                    System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] Error response: {responseContent}");
                    
                    MessageBox.Show($"HTTP Error {response.StatusCode}: {response.ReasonPhrase}", "Network Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    
                    return false;
                }
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[SyncNcrToServer] ✗ Exception: {ex.Message}");
        MessageBox.Show($"Sync failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        return false;
    }
}

// Helper method to validate asset ID exists on server
private async Task<bool> ValidateAssetIdExists(string assetId)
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
                form.Add(new StringContent("getAllAssetsbyCompanyID"), "action");
                
                HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<AssetResponse>(json);
                    
                    if (apiResponse?.data != null)
                    {
                        return apiResponse.data.Any(a => a.id.ToString() == assetId);
                    }
                }
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[ValidateAssetIdExists] Exception: {ex}");
    }
    
    return false;
}

        private async Task<string> GetAssetIdFromServer(string equipmentId)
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
                        form.Add(new StringContent("getAllAssetsbyCompanyID"), "action");
                        
                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        if (response.IsSuccessStatusCode)
                        {
                            string json = await response.Content.ReadAsStringAsync();
                            var apiResponse = JsonConvert.DeserializeObject<AssetResponse>(json);
                            
                            if (apiResponse?.data != null)
                            {
                                // Try to match asset by equipment_id
                                var matchedAsset = apiResponse.data.FirstOrDefault(a => 
                                    a.equipment_id?.Equals(equipmentId, StringComparison.OrdinalIgnoreCase) == true);
                                
                                if (matchedAsset != null)
                                {
                                    return matchedAsset.id.ToString();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetAssetIdFromServer] Exception: {ex}");
            }
            
            return null;
        }

        

        private void ClearAllSyncedNcrs()
        {
            try
            {
                // Clear all pending NCRs if all synced successfully
                Properties.Settings.Default.CachedNcrsAdded = JsonConvert.SerializeObject(new List<Ncr>());
                Properties.Settings.Default.Save();
                
                // Clear the UI
                pendingNcrs?.Clear();
                SyncStatusText.Text = "All NCRs synced successfully!";
                
                System.Diagnostics.Debug.WriteLine("[ClearAllSyncedNcrs] Cleared all synced NCRs from pending list");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ClearAllSyncedNcrs] Exception: {ex}");
            }
        }

        // Method to refresh the NCRs list
        public void RefreshPendingNcrs()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[RefreshPendingNcrs] Refreshing pending NCRs list...");
                
                // Clear current list
                if (pendingNcrs != null)
                {
                    pendingNcrs.Clear();
                }
                
                // Reload NCRs
                LoadNcrs();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RefreshPendingNcrs] Exception: {ex}");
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

       private async void RemoveNcrButton_Click(object sender, RoutedEventArgs e)
{
    try
    {
        if (sender is Button button && button.Tag is SyncNcrViewModel ncrToRemove)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to remove '{ncrToRemove.ncr_title}' from the pending sync list?\n\nThis will permanently delete it from local storage and it won't be synced to the server.",
                "Confirm Removal",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                System.Diagnostics.Debug.WriteLine($"[RemoveNcrButton_Click] Removing NCR: {ncrToRemove.ncr_title}");
                
                // Remove from the UI collection
                pendingNcrs.Remove(ncrToRemove);
                
                // Remove from cached storage
                await RemoveNcrFromPendingList(ncrToRemove.OriginalNcr);
                
                // Update status text
                if (pendingNcrs.Count == 0)
                {
                    SyncStatusText.Text = "No pending NCRs to sync";
                    
                    // Optionally show a message when all NCRs are removed
                    MessageBox.Show("All pending NCRs have been removed.", "Info", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    SyncStatusText.Text = $"Found {pendingNcrs.Count} pending NCRs for sync";
                }
                
                System.Diagnostics.Debug.WriteLine($"[RemoveNcrButton_Click] Successfully removed NCR. Remaining count: {pendingNcrs.Count}");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("[RemoveNcrButton_Click] Invalid button or NCR data");
            MessageBox.Show("Unable to identify the NCR to remove.", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[RemoveNcrButton_Click] Exception: {ex}");
        MessageBox.Show($"Error removing NCR: {ex.Message}", "Error", 
            MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

// Updated RemoveNcrFromPendingList method to match the district pattern
private async Task RemoveNcrFromPendingList(Ncr ncrToRemove)
{
    try
    {
        System.Diagnostics.Debug.WriteLine($"[RemoveNcrFromPendingList] Removing NCR: '{ncrToRemove.Title}' from pending list");

        string cachedNcrsAdded = Properties.Settings.Default.CachedNcrsAdded;
        if (!string.IsNullOrEmpty(cachedNcrsAdded))
        {
            var cachedNcrsAddedList = JsonConvert.DeserializeObject<List<Ncr>>(cachedNcrsAdded);
            if (cachedNcrsAddedList != null)
            {
                // Remove the NCR from the list
                int removedCount = cachedNcrsAddedList.RemoveAll(n => 
                    n.Title?.Equals(ncrToRemove.Title, StringComparison.OrdinalIgnoreCase) == true &&
                    n.AssetEquipmentId?.Equals(ncrToRemove.AssetEquipmentId, StringComparison.OrdinalIgnoreCase) == true);
                
                if (removedCount > 0)
                {
                    // Save updated list back to settings
                    Properties.Settings.Default.CachedNcrsAdded = JsonConvert.SerializeObject(cachedNcrsAddedList);
                    Properties.Settings.Default.Save();
                    
                    System.Diagnostics.Debug.WriteLine($"[RemoveNcrFromPendingList] Successfully removed {removedCount} NCR(s) from pending list");
                    
                    
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[RemoveNcrFromPendingList] NCR '{ncrToRemove.Title}' not found in pending list");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[RemoveNcrFromPendingList] Failed to deserialize cached NCRs");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("[RemoveNcrFromPendingList] No cached NCRs found");
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[RemoveNcrFromPendingList] Exception: {ex}");
        throw; // Re-throw to be handled by the calling method
    }
}
    }
}