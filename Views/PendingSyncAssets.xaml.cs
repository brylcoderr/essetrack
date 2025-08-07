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

namespace Front_essetrack.Views
{
    /// <summary>
    /// Interaction logic for PendingSyncAssets.xaml
    /// </summary>
    public partial class PendingSyncAssets : Page
    {

        public PendingSyncAssets()
        {
            InitializeComponent();
            //LoadAssets();
        }

        private async void LoadAssets()
        {


            try
            {
                string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                string token = Properties.Settings.Default.Token;

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    // 1st request - get assets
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
                        ObservableCollection<SyncAssets> assets = new ObservableCollection<SyncAssets>();
                        foreach (var iter in apiResponse.data)
                        {


                            var asset = new SyncAssets
                            {
                                area_name = iter.area_title,
                                equipement_id = iter.equipment_id,
                                district_name = iter.district_title,
                                surface_name = iter.surface_title,
                            };

                            assets.Add(asset);
                        }

                        AssetItemsControl.ItemsSource = assets;
                    }


                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}
