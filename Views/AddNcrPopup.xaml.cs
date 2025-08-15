using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Front_essetrack.Services;

namespace Front_essetrack.Views
{
    public partial class AddNcrPopup : UserControl
    {
        public event EventHandler NcrAdded;
        public event EventHandler RequestClose;
        private string _selectedImagePath;
        public List<AssetApi> assetApi = new List<AssetApi>();

        public AddNcrPopup()
        {
            InitializeComponent();
            LoadAssets();
        }

        private void Title_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                Window parentWindow = Window.GetWindow(this);
                if (parentWindow != null)
                {
                    parentWindow.DragMove();
                }
            }
        }

        private async void LoadAssets()
        {
            try
            {
                if (NetworkService.Instance.IsConnectedToInternet())
                {
                    await LoadAssetsFromServer();
                }
                else
                {
                    LoadAssetsFromCache();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadAssets][General] Exception: {ex}");
                MessageBox.Show($"Unexpected error in LoadAssets: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadAssetsFromServer()
        {
            string apiUrl = "https://app.essetrack.com/report/apis/index.php";
            string token = Properties.Settings.Default.Token;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    
                    using (var assetForm = new MultipartFormDataContent())
                    {
                        assetForm.Add(new StringContent("getAllAssetsbyCompanyID"), "action");
                        HttpResponseMessage assetResponse = await client.PostAsync(apiUrl, assetForm);
                        assetResponse.EnsureSuccessStatusCode();
                        string assetJson = await assetResponse.Content.ReadAsStringAsync();
                        var apiResponse = JsonConvert.DeserializeObject<AssetResponse>(assetJson);

                        if (apiResponse?.data == null || !apiResponse.data.Any())
                        {
                            MessageBox.Show($"No Assets found. Server message: {apiResponse?.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }

                        // Clear existing items
                        AssetComboBox.Items.Clear();
                        this.assetApi.Clear();

                        // Add placeholder item
                        AssetComboBox.Items.Add(new ComboBoxItem { Content = "Select an Asset", IsEnabled = false });
                        AssetComboBox.SelectedIndex = 0;

                        foreach (var iter in apiResponse.data)
                        {
                            this.assetApi.Add(iter);
                            AssetComboBox.Items.Add(new ComboBoxItem { Content = iter.equipment_id });
                        }

                        // Cache the assets for offline use
                        CacheAssets(apiResponse.data);
                        
                        System.Diagnostics.Debug.WriteLine($"[LoadAssetsFromServer] Loaded {apiResponse.data.Count} assets from server");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadAssetsFromServer] Exception: {ex}");
                MessageBox.Show($"Failed to load data from server: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                
                // Fallback to cache if server load fails
                LoadAssetsFromCache();
            }
        }

        private void LoadAssetsFromCache()
        {
            try
            {
                var cachedAssets = Properties.Settings.Default.CachedAssets;
                if (!string.IsNullOrEmpty(cachedAssets))
                {
                    // Deserialize as dynamic objects to get the cached ID
                    dynamic cachedAssetList = JsonConvert.DeserializeObject(cachedAssets);
                    if (cachedAssetList != null)
                    {
                        // Clear existing items
                        AssetComboBox.Items.Clear();
                        this.assetApi.Clear();

                        // Add placeholder item
                        AssetComboBox.Items.Add(new ComboBoxItem { Content = "Select an Asset", IsEnabled = false });
                        AssetComboBox.SelectedIndex = 0;

                        foreach (var asset in cachedAssetList)
                        {
                            var assetApiItem = new AssetApi
                            {
                                id = asset.Id != null ? (int)asset.Id : 0, // Use the cached ID
                                equipment_id = asset.EquipmentId?.ToString() ?? "",
                                client_name = asset.Client?.ToString() ?? ""
                            };

                            this.assetApi.Add(assetApiItem);
                            AssetComboBox.Items.Add(new ComboBoxItem { Content = asset.EquipmentId?.ToString() ?? "" });
                        }
                        
                        System.Diagnostics.Debug.WriteLine($"[LoadAssetsFromCache] Loaded {cachedAssetList.Count} assets from cache");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[LoadAssetsFromCache] No cached assets found");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadAssetsFromCache] Exception: {ex}");
                MessageBox.Show($"Error loading cached assets: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CacheAssets(List<AssetApi> assets)
        {
            try
            {
                // Create a custom cache structure that includes the ID
                var assetCache = assets.Select(a => new
                {
                    Id = a.id,
                    EquipmentId = a.equipment_id,
                    Client = a.client_name
                }).ToList();

                string jsonData = JsonConvert.SerializeObject(assetCache);
                Properties.Settings.Default.CachedAssets = jsonData;
                Properties.Settings.Default.Save();
                
                System.Diagnostics.Debug.WriteLine($"[CacheAssets] Cached {assetCache.Count} assets");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CacheAssets] Exception: {ex}");
            }
        }

        private void UploadButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*",
                Title = "Select an Image"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedImagePath = openFileDialog.FileName;
                FileNameTextBlock.Text = Path.GetFileName(_selectedImagePath);

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(_selectedImagePath);
                bitmap.EndInit();

                PreviewImage.Source = bitmap;
                PreviewImage.Visibility = Visibility.Visible;
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedAsset = AssetComboBox.SelectedItem as ComboBoxItem;
            
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) || selectedAsset == null || selectedAsset.IsEnabled == false)
            {
                MessageBox.Show("Please fill in all required fields (Title and Asset).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var asset = this.assetApi.FirstOrDefault(c => c.equipment_id == selectedAsset?.Content.ToString());
            if (asset == null)
            {
                MessageBox.Show("Selected asset not found in the loaded asset list.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Add comprehensive debugging
            System.Diagnostics.Debug.WriteLine($"[SaveButton_Click] Selected asset details:");
            System.Diagnostics.Debug.WriteLine($"  - asset.id: {asset.id}");
            System.Diagnostics.Debug.WriteLine($"  - asset.equipment_id: {asset.equipment_id}");
            System.Diagnostics.Debug.WriteLine($"  - asset.client_name: {asset.client_name}");
            System.Diagnostics.Debug.WriteLine($"  - IsConnectedToInternet: {NetworkService.Instance.IsConnectedToInternet()}");

            var creationDate = creationDatePicker.Text.Trim();

            // Determine the CompanyAssetId to use
            int? companyAssetId = null;
            
            if (asset.id > 0)
            {
                // Use the actual asset ID from server
                companyAssetId = asset.id;
            }
            else if (int.TryParse(asset.equipment_id, out int equipmentIdInt))
            {
                // Fallback: Use equipment_id if it's numeric
                companyAssetId = equipmentIdInt;
            }
            else
            {
                // Last resort: Generate a hash from equipment_id for consistency
                companyAssetId = Math.Abs(asset.equipment_id.GetHashCode());
            }

            System.Diagnostics.Debug.WriteLine($"[SaveButton_Click] Final CompanyAssetId: {companyAssetId}");

            // Create NCR model
            var ncr = new Ncr
            {
                CompanyAssetId = companyAssetId,
                AssetEquipmentId = asset.equipment_id,
                Title = TitleTextBox.Text,
                CreationDate = creationDate,
                Note = NoteTextBox.Text,
                ImagePath = _selectedImagePath,
                Status = "pending",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            if (NetworkService.Instance.IsConnectedToInternet())
            {
                bool success = await AddNcrToServerAsync(ncr);
                
                if (success)
                {
                    // Update the main cache with the new NCR
                    UpdateMainCacheWithNewNcr(ncr);
                    
                    NcrAdded?.Invoke(this, EventArgs.Empty);
                    RequestClose?.Invoke(this, EventArgs.Empty);
                }
            }
            else
            {
                // Offline: Save NCR to pending sync cache
                try
                {
                    var cachedNcrsAdded = Properties.Settings.Default.CachedNcrsAdded ?? "[]";
                    var cachedNcrsAddedList = JsonConvert.DeserializeObject<List<Ncr>>(cachedNcrsAdded) 
                        ?? new List<Ncr>();

                    cachedNcrsAddedList.Add(ncr);

                    string jsonDataAdded = JsonConvert.SerializeObject(cachedNcrsAddedList);
                    Properties.Settings.Default.CachedNcrsAdded = jsonDataAdded;
                    Properties.Settings.Default.Save();
                    
                    MessageBox.Show($"NCR saved to pending cache for sync when online", "Offline Mode", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Update the main cache with the new NCR
                    UpdateMainCacheWithNewNcr(ncr);

                    NcrAdded?.Invoke(this, EventArgs.Empty);
                    RequestClose?.Invoke(this, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[SaveButton_Click] Offline save exception: {ex}");
                    MessageBox.Show($"Failed to save NCR in offline mode: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UpdateMainCacheWithNewNcr(Ncr ncr)
        {
            try
            {
                // Add debugging
                System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewNcr] NCR CompanyAssetId: {ncr.CompanyAssetId}");
                System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewNcr] NCR CompanyAssetId HasValue: {ncr.CompanyAssetId.HasValue}");
                
                var cachedNcrs = Properties.Settings.Default.CachedNcrs ?? "[]";
                var cachedNcrsList = JsonConvert.DeserializeObject<List<NcrViewXML>>(cachedNcrs) 
                    ?? new List<NcrViewXML>();

                // Check if NCR already exists
                if (!cachedNcrsList.Any(n => n.title?.Equals(ncr.Title, StringComparison.OrdinalIgnoreCase) == true))
                {
                    var assetId = ncr.CompanyAssetId.HasValue ? ncr.CompanyAssetId.Value : 0;
                    System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewNcr] Using asset ID: {assetId}");
                    
                    cachedNcrsList.Add(new NcrViewXML
                    {
                        company_asset_id = assetId,
                        title = ncr.Title,
                        creation_date = ncr.CreationDate, // This should be string already
                        note = ncr.Note,
                        status = ncr.Status,
                        image = ncr.ImagePath
                    });

                    string jsonData = JsonConvert.SerializeObject(cachedNcrsList);
                    Properties.Settings.Default.CachedNcrs = jsonData;
                    Properties.Settings.Default.Save();
                    
                    System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewNcr] Successfully added NCR to cache");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewNcr] NCR with same title already exists, skipping");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewNcr] Exception: {ex}");
            }
        }

        private async Task<bool> AddNcrToServerAsync(Ncr ncr)
        {
            string apiUrl = "https://app.essetrack.com/report/apis/index.php";
            string token = Properties.Settings.Default.Token;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    using (var form = new MultipartFormDataContent())
                    {
                        form.Add(new StringContent("add_ncr"), "action");
                        
                        // Handle nullable int? properly
                        string companyAssetIdStr = ncr.CompanyAssetId.HasValue 
                            ? ncr.CompanyAssetId.Value.ToString() 
                            : "0";
                        form.Add(new StringContent(companyAssetIdStr), "company_asset_id");
                        
                        System.Diagnostics.Debug.WriteLine($"[AddNcrToServerAsync] Sending company_asset_id: {companyAssetIdStr}");
                        
                        form.Add(new StringContent(ncr.Title), "title");
                        form.Add(new StringContent(ncr.CreationDate), "creation_date");
                        form.Add(new StringContent(ncr.Note ?? ""), "note");

                        if (!string.IsNullOrEmpty(ncr.ImagePath) && File.Exists(ncr.ImagePath))
                        {
                            byte[] imageData = File.ReadAllBytes(ncr.ImagePath);
                            form.Add(new ByteArrayContent(imageData, 0, imageData.Length), "service", Path.GetFileName(ncr.ImagePath));
                        }

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        string json = await response.Content.ReadAsStringAsync();
                        
                        System.Diagnostics.Debug.WriteLine($"[AddNcrToServerAsync] Response: {json}");

                        if (response.IsSuccessStatusCode)
                        {
                            try
                            {
                                dynamic jsonResponse = JsonConvert.DeserializeObject(json);
                                if (jsonResponse != null && jsonResponse.status == 1)
                                {
                                    MessageBox.Show("NCR created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                                    return true;
                                }
                                else if (jsonResponse != null && jsonResponse.message != null)
                                {
                                    MessageBox.Show($"Server message: {jsonResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return false;
                                }
                            }
                            catch (Exception parseEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"[AddNcrToServerAsync] Parse error: {parseEx}");
                                MessageBox.Show("NCR added but response parsing failed", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return true;
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Failed to add NCR. Status: {response.StatusCode}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }
                    }
                }
                
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AddNcrToServerAsync] Exception: {ex}");
                MessageBox.Show($"An error occurred while creating the NCR: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            RequestClose?.Invoke(this, EventArgs.Empty);
        }
    }

    public class Ncr
    {
        public int Id { get; set; }
        public int? CompanyAssetId { get; set; } 
        public string AssetEquipmentId { get; set; }
        public string Title { get; set; }
        public string CreationDate { get; set; }
        public string Note { get; set; }
        public string Status { get; set; }
        public string ImagePath { get; set; }
        public DateTime? CreatedAt { get; set; }  
        public DateTime? UpdatedAt { get; set; }  
    }

    
}