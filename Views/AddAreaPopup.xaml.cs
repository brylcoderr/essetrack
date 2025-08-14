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
                                    MessageBox.Show($"No Districts found. Server message: {apiResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                                    return;
                                }

                                // Clear existing items first
                                DistrictComboBox.Items.Clear();
                                this.districtData.Clear();

                                // Add placeholder item
                                DistrictComboBox.Items.Add(new ComboBoxItem { Content = "Select a District", IsEnabled = false });
                                DistrictComboBox.SelectedIndex = 0;

                                foreach (var iter in apiResponse.data)
                                {
                                    DistrictComboBox.Items.Add(new ComboBoxItem { Content = iter.title });
                                    this.districtData.Add(iter);
                                }

                                // Cache the districts for offline use
                                CacheDistricts(apiResponse.data);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[LoadDistricts][Online] Exception: {ex}");
                        MessageBox.Show($"Failed to load Districts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        LoadDistrictsFromCache();
                    }
                }
                else
                {
                    LoadDistrictsFromCache();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadDistricts][General] Exception: {ex}");
                MessageBox.Show($"Unexpected error in LoadDistricts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDistrictsFromCache()
        {
            try
            {
                string cachedDistrictsJson = Properties.Settings.Default.CachedDistricts;
                if (!string.IsNullOrEmpty(cachedDistrictsJson))
                {
                    var cachedDistricts = JsonConvert.DeserializeObject<List<District>>(cachedDistrictsJson);
                    if (cachedDistricts != null && cachedDistricts.Any())
                    {
                        // Clear existing items
                        DistrictComboBox.Items.Clear();
                        this.districtData.Clear();

                        // Add placeholder item
                        DistrictComboBox.Items.Add(new ComboBoxItem { Content = "Select a District", IsEnabled = false });
                        DistrictComboBox.SelectedIndex = 0;

                        foreach (var iter in cachedDistricts)
                        {
                            try
                            {
                                DistrictComboBox.Items.Add(new ComboBoxItem { Content = iter.DistrictName });
                                this.districtData.Add(new DistrictsApi
                                {
                                    id = iter.Id,
                                    title = iter.DistrictName
                                });
                            }
                            catch (Exception innerEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"[LoadDistrictsFromCache][Item] Exception: {innerEx}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadDistrictsFromCache] Exception: {ex}");
                MessageBox.Show($"Failed to load cached Districts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CacheDistricts(List<DistrictsApi> districts)
        {
            try
            {
                var districtList = districts.Select(d => new District
                {
                    Id = d.id ?? 0,  // Handle nullable int by providing default value
                    DistrictName = d.title
                }).ToList();

                string jsonData = JsonConvert.SerializeObject(districtList);
                Properties.Settings.Default.CachedDistricts = jsonData;
                Properties.Settings.Default.Save();
                
                System.Diagnostics.Debug.WriteLine($"[CacheDistricts] Cached {districtList.Count} districts");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CacheDistricts] Exception: {ex}");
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
            var areaName = TitleTextBox.Text.Trim();

            if (selectedItem == null || string.IsNullOrWhiteSpace(areaName) || selectedItem.IsEnabled == false)
            {
                MessageBox.Show("Please fill in all required fields", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedDistrictName = selectedItem.Content.ToString();

            // Find the district in the list based on the selected name
            var district = this.districtData.FirstOrDefault(c => c.title == selectedDistrictName);

            if (district == null)
            {
                MessageBox.Show("Selected district not found in the loaded district list.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Create new area
            var area = new Area
            {
                DistrictId = district.id,
                Title = areaName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            if (NetworkService.Instance.IsConnectedToInternet())
            {
                bool success = await AddAreaToServerAsync(area.Title, area.DistrictId);
                
                if (success)
                {
                    // Update the main cache with the new area
                    UpdateMainCacheWithNewArea(area, district.title);
                    
                    AreaAdded?.Invoke(this, EventArgs.Empty);
                    Window.GetWindow(this)?.Close();
                }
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
                        DistrictId = district.id,
                        Title = areaName,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    });

                    string jsonDataAdded = JsonConvert.SerializeObject(cachedAreasAddedList);
                    Properties.Settings.Default.CachedAreasAdded = jsonDataAdded;
                    Properties.Settings.Default.Save();
                    
                    MessageBox.Show($"Area saved to pending cache for sync when online", "Offline Mode", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Update the main cache with the new area
                    UpdateMainCacheWithNewArea(area, district.title);

                    AreaAdded?.Invoke(this, EventArgs.Empty);
                    Window.GetWindow(this)?.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to save area in offline mode: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UpdateMainCacheWithNewArea(Area area, string districtTitle)
        {
            try
            {
                var cachedAreas = Properties.Settings.Default.CachedAreas;
                var cachedAreasList = new List<AreaViewModel>();

                if (!string.IsNullOrEmpty(cachedAreas))
                {
                    cachedAreasList = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreas) ?? new List<AreaViewModel>();
                }

                // Check if area already exists
                if (!cachedAreasList.Any(a => a.Title?.Equals(area.Title, StringComparison.OrdinalIgnoreCase) == true))
                {
                    cachedAreasList.Add(new AreaViewModel
                    {
                        Title = area.Title,
                        District = districtTitle,
                        IsSelected = false
                    });

                    string jsonData = JsonConvert.SerializeObject(cachedAreasList);
                    Properties.Settings.Default.CachedAreas = jsonData;
                    Properties.Settings.Default.Save();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewArea] Exception: {ex}");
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

        private async Task<bool> AddAreaToServerAsync(string areaName, int? districtId)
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
                        
                        if (districtId.HasValue)
                        {
                            form.Add(new StringContent(districtId.Value.ToString()), "district_id");
                        }

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        string json = await response.Content.ReadAsStringAsync();
                        
                        System.Diagnostics.Debug.WriteLine($"[AddAreaToServerAsync] Response: {json}");

                        if (response.IsSuccessStatusCode)
                        {
                            try
                            {
                                dynamic jsonResponse = JsonConvert.DeserializeObject(json);
                                if (jsonResponse != null && jsonResponse.status == 0)
                                {
                                    MessageBox.Show("Area added successfully to the server!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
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
                                System.Diagnostics.Debug.WriteLine($"[AddAreaToServerAsync] Parse error: {parseEx}");
                                MessageBox.Show("Area added but response parsing failed", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return true;
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Failed to add Area. Status: {response.StatusCode}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add Area to the server: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return false;
        }

        private async void addAreaToDB(Area area)
        {
            try
            {
                using (var db = new AppDbContext())
                {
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