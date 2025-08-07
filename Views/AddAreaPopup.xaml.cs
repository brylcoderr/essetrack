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
using Front_essetrack.database;
using Front_essetrack.Services;
namespace Front_essetrack.Views
{
    /// <summary>
    /// Logique d'interaction pour AddAreaPopup.xaml
    /// </summary>
    public partial class AddAreaPopup : UserControl
    {
        private Window _popupWindow;
        public event EventHandler AreaAdded;
        public List<DistrictsApi> districtData = new List<DistrictsApi>();
        private readonly AppDbContext _dbContext;
        public AddAreaPopup()
        {
            InitializeComponent();
            LoadDistricts();
        }

        private async void LoadDistricts()
        {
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
                            form.Add(new StringContent("getAllDistricts"), "action");

                            HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                            response.EnsureSuccessStatusCode();

                            string json = await response.Content.ReadAsStringAsync();

                            var apiResponse = JsonConvert.DeserializeObject<DistrictApiResponse>(json);

                            if (apiResponse.data == null || !apiResponse.data.Any())
                            {
                                MessageBox.Show($"No Areas found. Server message: {apiResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                                return;
                            }

                            foreach (var iter in apiResponse.data)
                            {
                                DistrictComboBox.Items.Add(new ComboBoxItem { Content = iter.title });
                                this.districtData.Add(iter);
                            }

                            //AreasGrid.ItemsSource = assetTypesApis;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load Areas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
 // Liste des districts (à remplacer par vos données réelles)
            var districts = new List<string>
            {
                "GP -",
                "ABC",
                "BHI District",
                "GP - Resthaven/Kakwa"
            };

            foreach (var district in districts)
            {
                DistrictComboBox.Items.Add(new ComboBoxItem
                {
                    Content = district,
                    Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139))
                });
            }
            }
           
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_popupWindow != null)
            {
                _popupWindow.DragMove();
            }
        }

        public void Show()
        {
            _popupWindow = new Window
            {
                Content = this,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = null,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };

            _popupWindow.ShowDialog();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private async void OnAddClick(object sender, RoutedEventArgs e)
        {
            if (NetworkService.Instance.IsConnectedToInternet())
            {


            var selectedItem = DistrictComboBox.SelectedItem as ComboBoxItem;
            var areaName = TitleTextBox.Text.Trim()!;

            if (selectedItem == null || string.IsNullOrWhiteSpace(areaName))
            {
                MessageBox.Show("Please fill in all required fields", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedDistrictName = selectedItem.Content.ToString()!;

            // Find the client in the list based on the selected name
            var district = this.districtData.FirstOrDefault(c => c.title == selectedDistrictName)!;

            if (district == null)
            {
                MessageBox.Show("Selected client not found in the loaded client list.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Create new district
            var area = new Area
            {
                DistrictId = district.id!,
                Title = areaName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            // Add area to the cache
                await AddAreaToServerAsync(area.Title, area.DistrictId!);

                //addAreaToDB(area);
                area.DistrictId = district.id!;
                AreaAdded?.Invoke(this, EventArgs.Empty);
                Window.GetWindow(this)?.Close();
             }
            else
            {
                MessageBox.Show("You are offline. The area will be added to the local database.", "Offline Mode", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DistrictComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ValidateForm();
        }

        private bool ValidateForm()
        {
            bool isValid = true;

            // Validation du District
            if (DistrictComboBox?.SelectedIndex <= 0)
            {
                isValid = false;
            }

            // Validation du Title
            if (TitleTextBox == null || string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                isValid = false;
            }

            return isValid;
        }




        private async Task AddAreaToServerAsync(string areaName, int? districtId)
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
                        form.Add(new StringContent("add_area"), "action");
                        form.Add(new StringContent(areaName), "title");
                        form.Add(new StringContent(districtId.ToString()), "district_id");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        MessageBox.Show("Area added successfully to the server!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add Area to the server: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void addAreaToDB(Area area)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    /*var exists =  db.Districts.FirstOrDefault(d => d.Id == area.DistrictId)!;
                    if (!exists)
                    {
                        MessageBox.Show("District ID not found in the database.", "Foreign Key Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }*/

                    db.Areas.Add(area);
                    await db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding area to db: {ex.InnerException}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }


    }

    public class AreaEventArgs : EventArgs
    {
        public string District { get; }
        public string Title { get; }

        public AreaEventArgs(string district, string title)
        {
            District = district;
            Title = title;
        }
    }
}