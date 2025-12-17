using Newtonsoft.Json;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Front_essetrack.payload.modelView;
using Front_essetrack.payload.api;
using Front_essetrack.Services;

namespace Front_essetrack.Views
{
    public partial class Reports : Page
    {
        public ObservableCollection<AssetViewModel> Assets { get; set; }

        public Reports()
        {
            InitializeComponent();
            Assets = new ObservableCollection<AssetViewModel>();
            DataContext = this;
            _ = LoadData();
        }

        private async Task LoadData()
        {
            string apiUrl = "https://app.essetrack.com/report/apis/index.php";
            string token = Properties.Settings.Default.Token;

            try
            {
                System.Diagnostics.Debug.WriteLine($"[LoadData] Starting asset load with token: {(string.IsNullOrEmpty(token) ? "MISSING" : "OK")}");
                
                if (string.IsNullOrEmpty(token))
                {
                    System.Diagnostics.Debug.WriteLine("[LoadData] ERROR: No authentication token found. User may not be logged in.");
                    MessageBox.Show("Authentication required. Please login first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    client.Timeout = TimeSpan.FromSeconds(30);

                    // First call: Get assets
                    using (var assetForm = new MultipartFormDataContent())
                    {
                        assetForm.Add(new StringContent("getAllAssetsbyCompanyID"), "action");
                        System.Diagnostics.Debug.WriteLine("[LoadData] Calling API with getAllAssetsbyCompanyID action");
                        
                        HttpResponseMessage assetResponse = await client.PostAsync(apiUrl, assetForm);
                        System.Diagnostics.Debug.WriteLine($"[LoadData] API Response Status: {assetResponse.StatusCode}");
                        
                        if (!assetResponse.IsSuccessStatusCode)
                        {
                            string errorContent = await assetResponse.Content.ReadAsStringAsync();
                            System.Diagnostics.Debug.WriteLine($"[LoadData] API Error: {assetResponse.StatusCode} - {errorContent}");
                            MessageBox.Show($"API Error: {assetResponse.StatusCode}\n{errorContent}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        string assetJson = await assetResponse.Content.ReadAsStringAsync();
                        System.Diagnostics.Debug.WriteLine($"[LoadData] Raw response: {assetJson.Substring(0, Math.Min(500, assetJson.Length))}...");
                        
                        var apiResponse = JsonConvert.DeserializeObject<AssetResponse>(assetJson);
                        System.Diagnostics.Debug.WriteLine($"[LoadData] Parsed response - Data count: {apiResponse?.data?.Count ?? 0}, Message: {apiResponse?.message}");

                        if (apiResponse?.data == null || !apiResponse.data.Any())
                        {
                            System.Diagnostics.Debug.WriteLine($"[LoadData] No Assets found. Server message: {apiResponse?.message}");
                            MessageBox.Show($"No assets found from server.\nMessage: {apiResponse?.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }

                        System.Diagnostics.Debug.WriteLine($"[LoadData] Found {apiResponse.data.Count} assets from API");

                        // Second call: Get asset types
                        using (var typeForm = new MultipartFormDataContent())
                        {
                            typeForm.Add(new StringContent("getAllAssetTypes"), "action");
                            System.Diagnostics.Debug.WriteLine("[LoadData] Calling API with getAllAssetTypes action");
                            
                            HttpResponseMessage typeResponse = await client.PostAsync(apiUrl, typeForm);
                            System.Diagnostics.Debug.WriteLine($"[LoadData] Asset Types Response Status: {typeResponse.StatusCode}");
                            
                            if (!typeResponse.IsSuccessStatusCode)
                            {
                                string errorContent = await typeResponse.Content.ReadAsStringAsync();
                                System.Diagnostics.Debug.WriteLine($"[LoadData] Asset Types API Error: {typeResponse.StatusCode} - {errorContent}");
                            }
                            
                            string typeJson = await typeResponse.Content.ReadAsStringAsync();
                            var assetTypeResponse = JsonConvert.DeserializeObject<AssetTypeResponse>(typeJson);
                            System.Diagnostics.Debug.WriteLine($"[LoadData] Asset Types count: {assetTypeResponse?.data?.Count ?? 0}");

                            Assets.Clear();
                            int addedCount = 0;
                            foreach (var asset in apiResponse.data)
                            {
                                try
                                {
                                    var assetType = assetTypeResponse?.data?.FirstOrDefault(a => a.id == asset.asset_type_id);
                                    Assets.Add(new AssetViewModel
                                    {
                                        EquipmentId = asset.equipment_id,
                                        Facility = asset.facility,
                                        Surface = asset.surface_title,
                                        AssetType = assetType?.title,
                                        DH = asset.dh,
                                        SerialNumber = asset.serial_number,
                                        CRN = asset.crn,
                                        NationalBoard = asset.national_board,
                                        EquipmentCategory = asset.equipement_category,
                                        EquipmentDescription = asset.equipement_description,
                                        Manufacturer = asset.manufacturer,
                                        DateBuilt = asset.date_built,
                                        Manway = asset.manway,
                                        Status = asset.status,
                                        Service = asset.service,
                                        InspectionType = asset.inspection_type,
                                        last_inspection_date = asset.last_inspection_date,
                                        next_inspection_date = asset.next_inspection_date,
                                        ANumber = asset.a_number,
                                        Client = asset.client_name,
                                        Inspector = $"{Properties.Settings.Default.FirstName} {Properties.Settings.Default.LastName}"
                                    });
                                    addedCount++;
                                }
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine($"[LoadData] Error mapping asset {asset?.equipment_id}: {ex.Message}");
                                }
                            }
                            System.Diagnostics.Debug.WriteLine($"[LoadData] Successfully added {addedCount} assets to collection");
                        }
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadData] Network Error: {ex.Message}");
                MessageBox.Show($"Network Error: {ex.Message}\n\nPlease check your internet connection.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (JsonException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadData] JSON Parse Error: {ex.Message}");
                MessageBox.Show($"Server response format error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadData] Unexpected Error: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Failed to load Assets: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Show details popup
        private void ShowAssetDetails(AssetViewModel asset)
        {
            if (asset == null) return;

            string details = $"Equipment ID: {asset.EquipmentId}\n" +
                             $"Description: {asset.EquipmentDescription}\n" +
                             $"Category: {asset.EquipmentCategory}\n" +
                             $"Manufacturer: {asset.Manufacturer}\n" +
                             $"Status: {asset.Status}\n" +
                             $"Service: {asset.Service}\n" +
                             $"Client: {asset.Client}\n" +
                             $"Surface: {asset.Surface}\n" +
                             $"Last Inspection: {asset.last_inspection_date}\n" +
                             $"Next Inspection: {asset.next_inspection_date}";

            System.Diagnostics.Debug.WriteLine($"Asset Details: {details}");
        }

private void ViewDetails_Click(object sender, RoutedEventArgs e)
{
    if (sender is Button button && button.DataContext is AssetViewModel asset)
    {
        // Create a ReportViewModel (if you don't already have one)
        var reportViewModel = new ReportViewModel
        {
            Inspector = $"{Properties.Settings.Default.FirstName} {Properties.Settings.Default.LastName}",
            // Set other properties as needed
        };
        
        // Create and show the DetailsWindow with both view models
        var detailsWindow = new DetailsWindow(asset, reportViewModel);
        detailsWindow.ShowDialog();
    }
}



    }
}
