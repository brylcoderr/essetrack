using Front_essetrack.payload.modelView;
using Front_essetrack.payload;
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
    /// Interaction logic for PendingSyncAreas.xaml
    /// </summary>
    public partial class PendingSyncAreas : Page
    {
        public PendingSyncAreas()
        {
            InitializeComponent();
            //LoadAreas();
        }


        private async void LoadAreas()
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
                        form.Add(new StringContent("getAllAreas"), "action");
                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();
                        string json = await response.Content.ReadAsStringAsync();
                        var jobApiResponse = JsonConvert.DeserializeObject<AreaApiResponse>(json);

                        if (jobApiResponse.data == null || !jobApiResponse.data.Any())
                        {
                            MessageBox.Show($"No Areas found. Server message: {jobApiResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }

                        ObservableCollection<SyncAreas> areas = new ObservableCollection<SyncAreas>();

                        foreach (var iter in jobApiResponse.data)
                        {
                            var area = new SyncAreas
                            {
                                area_title = iter.area_title,
                                district_title = iter.district_title
                            };
                            areas.Add(area);
                        }

                        // Set the ItemsSource instead of DataContext
                        AreasItemsControl.ItemsSource = areas;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load Areas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }



}
