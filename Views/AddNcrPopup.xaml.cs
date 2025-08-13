using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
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
            //StatusComboBox.SelectedIndex = 0; // Default to "Open"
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
            if (NetworkService.Instance.IsConnectedToInternet())
            {
                try
                {
                    string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                    string token = Properties.Settings.Default.Token;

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
                            foreach (var iter in apiResponse.data)
                            {

                                this.assetApi.Add(iter);
                                AssetComboBox.Items.Add(new ComboBoxItem { Content = iter.equipment_id });
                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                // load from local cache
                var cachedAssets = Properties.Settings.Default.CachedAssets;
                if (string.IsNullOrEmpty(cachedAssets))
                {
                    MessageBox.Show("No cached assets available. Please connect to the internet to load assets.", 
                        "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                try
                {
                    var cachedAssetList = JsonConvert.DeserializeObject<List<AssetViewModel>>(cachedAssets);
                    if (cachedAssetList != null && cachedAssetList.Any())
                    {
                        foreach (var asset in cachedAssetList)
                        {
                            // Convert AssetViewModel to AssetApi
                            var assetApi = new AssetApi
                            {
                                id = 0, // AssetViewModel does not have id; set to 0 or another default/lookup value
                                equipment_id = asset.EquipmentId,
                                client_name = asset.Client
                                // Add other necessary properties
                            };

                            this.assetApi.Add(assetApi);
                            AssetComboBox.Items.Add(new ComboBoxItem { Content = asset.EquipmentId });
                        }

                        MessageBox.Show($"Loaded {cachedAssetList.Count} assets from cache", 
                            "Debug Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("No cached assets found.", "Info", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (JsonException jsonEx)
                {
                    MessageBox.Show($"Error parsing cached assets: {jsonEx.Message}", 
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unexpected error loading cached assets: {ex.Message}", 
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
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
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) || AssetComboBox.SelectedItem == null)
            {
            MessageBox.Show("Please fill in all required fields (Title and Asset).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
            }

            var selectedAsset = AssetComboBox.SelectedItem as ComboBoxItem;
            var asset = this.assetApi.FirstOrDefault(c => c.equipment_id == selectedAsset?.Content.ToString())!;
            var creationDate = creationDatePicker.Text.Trim();

            if (NetworkService.Instance.IsConnectedToInternet())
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
                    form.Add(new StringContent(asset.id.ToString()!), "company_asset_id");
                    form.Add(new StringContent(TitleTextBox.Text), "title");
                    form.Add(new StringContent(creationDate), "creation_date");
                    //form.Add(new StringContent((StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString()!), "status");
                    form.Add(new StringContent(NoteTextBox.Text), "note");

                    if (!string.IsNullOrEmpty(_selectedImagePath))
                    {
                    byte[] imageData = File.ReadAllBytes(_selectedImagePath);
                    form.Add(new ByteArrayContent(imageData, 0, imageData.Length), "service", Path.GetFileName(_selectedImagePath));
                    }

                    HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                    response.EnsureSuccessStatusCode();

                    string json = await response.Content.ReadAsStringAsync();
                    // Assuming a simple success response
                    dynamic result = JsonConvert.DeserializeObject(json);

                    MessageBox.Show("NCR created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    NcrAdded?.Invoke(this, EventArgs.Empty);
                    RequestClose?.Invoke(this, EventArgs.Empty);
                }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while creating the NCR: {ex.InnerException}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            }
            else
            {
            // Offline: Save NCR to local cache
            try
            {
                // Define a simple NCR cache model
                var offlineNcr = new
                {
                AssetId = asset.id,
                AssetEquipmentId = asset.equipment_id,
                Title = TitleTextBox.Text,
                CreationDate = creationDate,
                Note = NoteTextBox.Text,
                ImagePath = _selectedImagePath,
                CachedAt = DateTime.Now
                };

                // Load existing cache
                var cachedNcrsJson = Properties.Settings.Default.CachedNcrs;
                List<object> cachedNcrs;
                if (!string.IsNullOrEmpty(cachedNcrsJson))
                {
                cachedNcrs = JsonConvert.DeserializeObject<List<object>>(cachedNcrsJson) ?? new List<object>();
                }
                else
                {
                cachedNcrs = new List<object>();
                }

                cachedNcrs.Add(offlineNcr);

                // Save back to settings
                Properties.Settings.Default.CachedNcrs = JsonConvert.SerializeObject(cachedNcrs);
                Properties.Settings.Default.Save();

                MessageBox.Show("No internet connection. NCR saved locally and will be uploaded when online.", "Offline Save", MessageBoxButton.OK, MessageBoxImage.Information);
                NcrAdded?.Invoke(this, EventArgs.Empty);
                RequestClose?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save NCR locally: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            RequestClose?.Invoke(this, EventArgs.Empty);
        }
    }
}