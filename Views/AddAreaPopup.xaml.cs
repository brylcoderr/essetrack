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
            try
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
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[LoadDistricts][Online] Exception: {ex}");
                        MessageBox.Show($"Failed to load Areas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
            }
            else
            {
                try
                {
                // load from cache
                string cachedDistrictsJson = Properties.Settings.Default.CachedDistricts;
                if (!string.IsNullOrEmpty(cachedDistrictsJson))
                {
                    var cachedDistricts = JsonConvert.DeserializeObject<List<District>>(cachedDistrictsJson);
                    if (cachedDistricts != null)
                    {
                       // MessageBox.Show(JsonConvert.SerializeObject(cachedDistricts, Formatting.Indented), "Cached Districts (JSON)", MessageBoxButton.OK, MessageBoxImage.Information);
                        foreach (var iter in cachedDistricts)
                                {
                                    try
                                    {
                                        DistrictComboBox.Items.Add(new ComboBoxItem { Content = iter.DistrictName });
                                        this.districtData.Add(new DistrictsApi
                                        {
                                            id = null, // Assuming id is not available in cached data
                                            title = iter.DistrictName
                                        });
                                    }
                                    catch (Exception innerEx)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"[LoadDistricts][Cache][Item] Exception: {innerEx}");
                                    }
                                }
                    }
                }
                }
                catch (Exception ex)
                {
                System.Diagnostics.Debug.WriteLine($"[LoadDistricts][Offline] Exception: {ex}");
                MessageBox.Show($"Failed to load cached Areas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            }
            catch (Exception ex)
            {
            System.Diagnostics.Debug.WriteLine($"[LoadDistricts][General] Exception: {ex}");
            MessageBox.Show($"Unexpected error in LoadDistricts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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


            var selectedItem = DistrictComboBox.SelectedItem as ComboBoxItem;
            var areaName = TitleTextBox.Text.Trim()!;

            if (selectedItem == null || string.IsNullOrWhiteSpace(areaName))
            {
                MessageBox.Show("Please fill in all required fields", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedDistrictName = selectedItem.Content.ToString()!;
            //  MessageBox.Show(selectedDistrictName, "Error", MessageBoxButton.OK, MessageBoxImage.Error);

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

            if (NetworkService.Instance.IsConnectedToInternet())
            {
                await AddAreaToServerAsync(area.Title, area.DistrictId!);

                //addAreaToDB(area);
                area.DistrictId = district.id!;
                AreaAdded?.Invoke(this, EventArgs.Empty);
                Window.GetWindow(this)?.Close();
            }
            else
            {
                // Add to CachedAreasAdded for server sync later
                try
                {
                    var cachedAreasAdded = Properties.Settings.Default.CachedAreasAdded;
                    var cachedAreasAddedList = new List<Area>();

                    if (!string.IsNullOrEmpty(cachedAreasAdded))
                    {
                        cachedAreasAddedList = JsonConvert.DeserializeObject<List<Area>>(cachedAreasAdded) ?? new List<Area>();
                    }

                    // Keep the district information when adding new area
                    cachedAreasAddedList.Add(new Area
                    {
                        DistrictId = district.id ?? -1, // Use -1 or another placeholder if id is null
                        Title = areaName,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    });

                    string jsonDataAdded = JsonConvert.SerializeObject(cachedAreasAddedList);
                    Properties.Settings.Default.CachedAreasAdded = jsonDataAdded;
                    Properties.Settings.Default.Save();
                    MessageBox.Show($"Area saved to pending cache successfully", "Info", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Update CachedAreas to include the new area with district information
                    var cachedAreas = Properties.Settings.Default.CachedAreas;
                    var cachedAreasList = new List<AreaViewModel>();

                    if (!string.IsNullOrEmpty(cachedAreas))
                    {
                        cachedAreasList = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreas) ?? new List<AreaViewModel>();
                    }

                    cachedAreasList.Add(new AreaViewModel
                    {
                        Title = areaName,
                        District = district.title, // Store the district title
                        IsSelected = false
                    });

                    string jsonData = JsonConvert.SerializeObject(cachedAreasList);
                    Properties.Settings.Default.CachedAreas = jsonData;
                    Properties.Settings.Default.Save();

                    AreaAdded?.Invoke(this, EventArgs.Empty);
                    Window.GetWindow(this)?.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to save area in offline mode: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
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