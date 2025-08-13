using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Controls.Primitives;
using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Net.Http;
using Front_essetrack.payload;
using Front_essetrack.Services;
namespace Front_essetrack.Views
{
    public partial class AddSurfacePopup : UserControl
    {
        public event EventHandler<Surface> SurfaceCreated;
        public List<AreaApi> areaData = new List<AreaApi>();
        private Point _startPoint;
        private Popup _parentPopup;

        public AddSurfacePopup()
        {
            InitializeComponent();
            LoadAreas();
        }

        private async void LoadAreas()
        {
            /*// Ajoutez vos areas ici
            AreaComboBox.Items.Add(new ComboBoxItem { Content = "Area-01" });
            AreaComboBox.Items.Add(new ComboBoxItem { Content = "Area-02" });
            AreaComboBox.Items.Add(new ComboBoxItem { Content = "Area-03" });
            // ... ajoutez d'autres areas si nécessaire*/
            if (NetworkService.Instance.IsConnectedToInternet()) // 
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

                            var apiResponse = JsonConvert.DeserializeObject<AreaApiResponse>(json);

                            if (apiResponse.data == null || !apiResponse.data.Any())
                            {
                                MessageBox.Show($"No Areas found. Server message: {apiResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                                return;
                            }
                            /*MessageBox.Show($"{jobApiResponse.data[0].type}","Info",MessageBoxButton.OK);*/
                            ObservableCollection<AreaViewModel> assetTypesApis = new ObservableCollection<AreaViewModel>();

                            foreach (var iter in apiResponse.data)
                            {
                                AreaComboBox.Items.Add(new ComboBoxItem { Content = iter.area_title });
                                this.areaData.Add(iter);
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
                //load data from cache CachedAreas
                string cachedData = Properties.Settings.Default.CachedAreas;
                if (!string.IsNullOrEmpty(cachedData))
                {
                    try
                    {
                        var cachedAreas = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedData);
                        if (cachedAreas != null && cachedAreas.Any())
                        {
                            foreach (var area in cachedAreas)
                            {
                                AreaComboBox.Items.Add(new ComboBoxItem { Content = area.Title });
                                // Add to areaData list for offline reference
                                this.areaData.Add(new AreaApi 
                                {
                                    area_title = area.Title
                                });
                            }
                        }
                        else
                        {
                            MessageBox.Show("No cached Areas found.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        MessageBox.Show($"Error parsing cached Areas: {jsonEx.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("No cached Areas available.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }



            }
        }

        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _parentPopup = this.Parent as Popup;
            if (_parentPopup != null)
            {
                _startPoint = e.GetPosition(null);
                Mouse.Capture(this);
                e.Handled = true;

                this.MouseMove += OnMouseMove;
                this.MouseLeftButtonUp += OnMouseLeftButtonUp;
            }
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && _parentPopup != null)
            {
                Point currentPoint = e.GetPosition(null);
                Vector offset = currentPoint - _startPoint;

                _parentPopup.HorizontalOffset += offset.X;
                _parentPopup.VerticalOffset += offset.Y;

                _startPoint = currentPoint;
            }
        }

        private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Mouse.Capture(null);
            this.MouseMove -= OnMouseMove;
            this.MouseLeftButtonUp -= OnMouseLeftButtonUp;
        }

        private void AreaComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Gérer le changement de sélection si nécessaire
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private async void OnAddClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = AreaComboBox.SelectedItem as ComboBoxItem;
            var surfaceName = TitleTextBox.Text.Trim();

            if (selectedItem == null || string.IsNullOrWhiteSpace(surfaceName))
            {
                MessageBox.Show("Please fill in all required fields", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedAreaName = selectedItem.Content.ToString()!;

            // Find the area in the list based on the selected name
            var area = this.areaData.FirstOrDefault(a => a.area_title == selectedAreaName);

            if (area == null)
            {
                MessageBox.Show("Selected area not found in the loaded area list.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Create new surface
            var surface = new Surface
            {
                AreaId = area.area_id!,
                SurfaceName = surfaceName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            if (NetworkService.Instance.IsConnectedToInternet())
            {
                await AddSurfaceToServerAsync(surface.SurfaceName, surface.AreaId!);
                SurfaceCreated?.Invoke(this, surface);
                Window.GetWindow(this)?.Close();
            }
            else
            {
                try
                {
                    // Load current cached surfaces
                    var currentCachedSurfaces = Properties.Settings.Default.CachedSurfaces ?? "[]";
                    var currentList = JsonConvert.DeserializeObject<List<SurfaceViewModel>>(currentCachedSurfaces);
                    currentList ??= new List<SurfaceViewModel>();

                    var newSurface = new SurfaceViewModel
                    {
                        SurfaceName = surfaceName,
                        AreaName = area.area_title,
                        IsSelected = false
                    };

                    // Add to CachedSurfacesAdded (pending surfaces to sync)
                    var cachedSurfacesAddedJson = Properties.Settings.Default.CachedSurfacesAdded ?? "[]";
                    var cachedSurfacesAddedList = JsonConvert.DeserializeObject<List<SurfaceViewModel>>(cachedSurfacesAddedJson) 
                        ?? new List<SurfaceViewModel>();

                    if (!cachedSurfacesAddedList.Any(s => s.SurfaceName != null && 
                        s.SurfaceName.Equals(newSurface.SurfaceName, StringComparison.OrdinalIgnoreCase)))
                    {
                        cachedSurfacesAddedList.Add(newSurface);
                        string jsonDataAdded = JsonConvert.SerializeObject(cachedSurfacesAddedList, Formatting.Indented);
                        Properties.Settings.Default.CachedSurfacesAdded = jsonDataAdded;
                        Properties.Settings.Default.Save();

                        MessageBox.Show($"Surface added to pending cache:\n{JsonConvert.SerializeObject(newSurface, Formatting.Indented)}", 
                            "Debug - Pending Cache", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    // Update CachedSurfaces (all cached surfaces)
                    var cachedSurfaces = Properties.Settings.Default.CachedSurfaces ?? "[]";
                    var cachedSurfacesList = JsonConvert.DeserializeObject<List<SurfaceViewModel>>(cachedSurfaces) 
                        ?? new List<SurfaceViewModel>();

                    if (!cachedSurfacesList.Any(s => s.SurfaceName != null && 
                        s.SurfaceName.Equals(surfaceName, StringComparison.OrdinalIgnoreCase)))
                    {
                        cachedSurfacesList.Add(newSurface);
                        var updatedCache = JsonConvert.SerializeObject(cachedSurfacesList, Formatting.Indented);
                        Properties.Settings.Default.CachedSurfaces = updatedCache;
                        Properties.Settings.Default.Save();

                        MessageBox.Show($"Surface added to main cache successfully", "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Surface already exists in cache!", "Warning", 
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    SurfaceCreated?.Invoke(this, surface);
                    Window.GetWindow(this)?.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to save surface in offline mode:\n{ex.Message}", 
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            SurfaceCreated?.Invoke(this, surface);
            Window.GetWindow(this)?.Close();
        }
    
  
        private async Task AddSurfaceToServerAsync(string title, int? area_id)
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
                        form.Add(new StringContent("add_surface"), "action");
                        form.Add(new StringContent(title), "title");
                        form.Add(new StringContent(area_id.ToString()), "area_id");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        MessageBox.Show("Surface added successfully to the server!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                        // You can deserialize the response if needed:
                        // var result = JsonConvert.DeserializeObject<YourResponseType>(json);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add Surface to the server: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class SurfaceCreatedEventArgs : EventArgs
    {
        public string Area { get; }
        public string Title { get; }

        public SurfaceCreatedEventArgs(string area, string title)
        {
            Area = area;
            Title = title;
        }
    }
}
