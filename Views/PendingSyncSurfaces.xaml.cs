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

namespace Front_essetrack.Views
{
    /// <summary>
    /// Interaction logic for PendingSyncSurfaces.xaml
    /// </summary>
    public partial class PendingSyncSurfaces : Page
    {
        public PendingSyncSurfaces()
        {
            InitializeComponent();
            //LoadSurfaces();
        }
        private async void LoadSurfaces()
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
                        form.Add(new StringContent("getAllSurfaces"), "action");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        var jobApiResponse = JsonConvert.DeserializeObject<SurfaceApiResponse>(json);

                        if (jobApiResponse.data == null || !jobApiResponse.data.Any())
                        {
                            MessageBox.Show($"No surfaces found. Server message: {jobApiResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                        /*MessageBox.Show($"{jobApiResponse.data[0].type}","Info",MessageBoxButton.OK);*/
                        ObservableCollection<SyncSurfaces> surfaces = new ObservableCollection<SyncSurfaces>();

                        foreach (var iter in jobApiResponse.data)
                        {

                            var viewModel = new SyncSurfaces
                            {
                                area_name = iter.area_title,
                                district_name = iter.district_title,
                                surface_name = iter.surface_name
                            };

                            surfaces.Add(viewModel);

                        }
                        SurfaceItemsControl.ItemsSource = surfaces;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load surfaces: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
