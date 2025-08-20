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
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    // First call: Get assets
                    using (var assetForm = new MultipartFormDataContent())
                    {
                        assetForm.Add(new StringContent("getAllAssetsbyCompanyID"), "action");
                        HttpResponseMessage assetResponse = await client.PostAsync(apiUrl, assetForm);
                        assetResponse.EnsureSuccessStatusCode();
                        string assetJson = await assetResponse.Content.ReadAsStringAsync();
                        var apiResponse = JsonConvert.DeserializeObject<AssetResponse>(assetJson);

                        if (apiResponse?.data == null || !apiResponse.data.Any())
                        {
                            MessageBox.Show($"No Assets found. Server message: {apiResponse?.message}",
                                "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }

                        // Second call: Get asset types
                        using (var typeForm = new MultipartFormDataContent())
                        {
                            typeForm.Add(new StringContent("getAllAssetTypes"), "action");
                            HttpResponseMessage typeResponse = await client.PostAsync(apiUrl, typeForm);
                            typeResponse.EnsureSuccessStatusCode();
                            string typeJson = await typeResponse.Content.ReadAsStringAsync();
                            var assetTypeResponse = JsonConvert.DeserializeObject<AssetTypeResponse>(typeJson);

                            Assets.Clear();
                            foreach (var asset in apiResponse.data)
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
                                    Client = asset.client_name
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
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

            MessageBox.Show(details, "Asset Details", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is AssetViewModel asset)
            {
                ShowAssetDetails(asset);
            }
        }


        
    }
}
