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
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Front_essetrack.database;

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
                                form.Add(new StringContent("getAllAreas"), "action");

                                HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                                response.EnsureSuccessStatusCode();

                                string json = await response.Content.ReadAsStringAsync();
                                var apiResponse = JsonConvert.DeserializeObject<AreaApiResponse>(json);

                                if (apiResponse.data == null || !apiResponse.data.Any())
                                {
                                    System.Diagnostics.Debug.WriteLine($"No Areas found. Server message: {apiResponse.message}");
                                    return;
                                }

                                // Clear existing items
                                AreaComboBox.Items.Clear();
                                this.areaData.Clear();

                                // Add placeholder item
                                AreaComboBox.Items.Add(new ComboBoxItem { Content = "Select an Area", IsEnabled = false });
                                AreaComboBox.SelectedIndex = 0;

                                foreach (var iter in apiResponse.data)
                                {
                                    AreaComboBox.Items.Add(new ComboBoxItem { Content = iter.area_title });
                                    this.areaData.Add(iter);
                                }

                                // Cache the areas for offline use
                                CacheAreas(apiResponse.data);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[LoadAreas][Online] Exception: {ex}");
                        System.Diagnostics.Debug.WriteLine($"Failed to load Areas: {ex.Message}");
                        LoadAreasFromCache();
                    }
                }
                else
                {
                    LoadAreasFromCache();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadAreas][General] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"Unexpected error in LoadAreas: {ex.Message}");
            }
        }

        private void LoadAreasFromCache()
        {
            try
            {
                string cachedData = Properties.Settings.Default.CachedAreas;
                if (!string.IsNullOrEmpty(cachedData))
                {
                    var cachedAreas = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedData);
                    if (cachedAreas != null && cachedAreas.Any())
                    {
                        // Clear existing items
                        AreaComboBox.Items.Clear();
                        this.areaData.Clear();

                        // Add placeholder item
                        AreaComboBox.Items.Add(new ComboBoxItem { Content = "Select an Area", IsEnabled = false });
                        AreaComboBox.SelectedIndex = 0;

                        foreach (var area in cachedAreas)
                        {
                            AreaComboBox.Items.Add(new ComboBoxItem { Content = area.Title });
                            // Add to areaData list for offline reference
                            this.areaData.Add(new AreaApi 
                            {
                                area_title = area.Title,
                                area_id = 0  // Use 0 as default for offline areas
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadAreasFromCache] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"Error loading cached areas: {ex.Message}");
            }
        }

        private void CacheAreas(List<AreaApi> areas)
        {
            try
            {
                var areaViewModels = areas.Select(a => new AreaViewModel
                {
                    Title = a.area_title,
                    District = a.district_title
                }).ToList();

                string jsonData = JsonConvert.SerializeObject(areaViewModels);
                Properties.Settings.Default.CachedAreas = jsonData;
                Properties.Settings.Default.Save();
                
                System.Diagnostics.Debug.WriteLine($"[CacheAreas] Cached {areaViewModels.Count} areas");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CacheAreas] Exception: {ex}");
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
            // Handle selection change if needed
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private async Task AddSurfaceToDBAsync(Surface surface)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    db.Surfaces.Add(surface);
                    await db.SaveChangesAsync();
                    System.Diagnostics.Debug.WriteLine($"[AddSurfaceToDBAsync] Surface saved to database: {surface.SurfaceName}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AddSurfaceToDBAsync] Error adding surface to database: {ex.Message}\n{ex.InnerException}");
            }
        }

        private async void OnAddClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = AreaComboBox.SelectedItem as ComboBoxItem;
            var surfaceName = TitleTextBox.Text.Trim();

            if (selectedItem == null || string.IsNullOrWhiteSpace(surfaceName) || selectedItem.IsEnabled == false)
            {
                System.Diagnostics.Debug.WriteLine("Please fill in all required fields");
                return;
            }

            string selectedAreaName = selectedItem.Content?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(selectedAreaName))
            {
                System.Diagnostics.Debug.WriteLine("Area name is empty");
                return;
            }

            // Find the area in the list based on the selected name
            var area = this.areaData.FirstOrDefault(a => a.area_title == selectedAreaName);

            if (area == null)
            {
                System.Diagnostics.Debug.WriteLine("Selected area not found in the loaded area list.");
                return;
            }


            // Create new surface with proper initialization
            var surface = new Surface
            {
                Id = 0, // Initialize Id to 0 for new surfaces
                AreaId = area.area_id,
                SurfaceName = surfaceName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // Append to unified offline file (always, regardless of online/offline)
            var logData = $"Area: {area.area_title}\nSurface Name: {surfaceName}";
            Front_essetrack.Services.UnifiedOfflineLogger.AppendData("Surface", logData);

            if (NetworkService.Instance.IsConnectedToInternet())
            {
                bool success = await AddSurfaceToServerAsync(surface.SurfaceName, surface.AreaId);
                
                if (success)
                {
                    // Save to local database
                    await AddSurfaceToDBAsync(surface);
                    
                    // Update the main cache with the new surface
                    UpdateMainCacheWithNewSurface(surface, area.area_title);
                    
                    SurfaceCreated?.Invoke(this, surface);
                    var window = Window.GetWindow(this);
                    window?.Close();
                }
            }
            else
            {
                try
                {
                    // Save to local database first
                    await AddSurfaceToDBAsync(surface);
                    
                    // Get existing cached surfaces added or initialize empty list
                    var cachedSurfacesAdded = Properties.Settings.Default.CachedSurfacesAdded;
                    List<Surface> cachedSurfacesAddedList;

                    // Handle empty or null cached data
                    if (string.IsNullOrEmpty(cachedSurfacesAdded))
                    {
                        cachedSurfacesAddedList = new List<Surface>();
                    }
                    else
                    {
                        try
                        {
                            // Use JsonSerializerSettings to handle null values
                            var settings = new JsonSerializerSettings
                            {
                                NullValueHandling = NullValueHandling.Ignore,
                                DefaultValueHandling = DefaultValueHandling.Populate
                            };
                            
                            cachedSurfacesAddedList = JsonConvert.DeserializeObject<List<Surface>>(cachedSurfacesAdded, settings) 
                                ?? new List<Surface>();
                        }
                        catch (JsonException jsonEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"[OnAddClick] JSON deserialization error: {jsonEx}");
                            // If JSON is corrupted, start fresh
                            cachedSurfacesAddedList = new List<Surface>();
                        }
                    }

                    // Create surface for offline cache with proper initialization
                    var offlineSurface = new Surface
                    {
                        Id = 0, // Initialize Id to 0 for offline surfaces
                        AreaId = area.area_id,
                        SurfaceName = surfaceName,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };

                    cachedSurfacesAddedList.Add(offlineSurface);

                    // Serialize with settings to handle potential issues
                    var serializationSettings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Include,
                        DefaultValueHandling = DefaultValueHandling.Include
                    };

                    string jsonDataAdded = JsonConvert.SerializeObject(cachedSurfacesAddedList, serializationSettings);
                    Properties.Settings.Default.CachedSurfacesAdded = jsonDataAdded;
                    Properties.Settings.Default.Save();
                    
                    System.Diagnostics.Debug.WriteLine($"Surface saved to pending cache for sync when online");

                    // Update the main cache with the new surface
                    UpdateMainCacheWithNewSurface(surface, area.area_title);

                    SurfaceCreated?.Invoke(this, surface);
                    Window.GetWindow(this)?.Close();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[OnAddClick][Offline] Exception: {ex}");
                    System.Diagnostics.Debug.WriteLine($"Failed to save surface in offline mode: {ex.Message}");
                }
            }
        }

        private void UpdateMainCacheWithNewSurface(Surface surface, string areaName)
        {
            try
            {
                var cachedSurfaces = Properties.Settings.Default.CachedSurfaces ?? "[]";
                var cachedSurfacesList = JsonConvert.DeserializeObject<List<SurfaceViewModel>>(cachedSurfaces) 
                    ?? new List<SurfaceViewModel>();

                // Check if surface already exists
                if (!cachedSurfacesList.Any(s => s.SurfaceName?.Equals(surface.SurfaceName, StringComparison.OrdinalIgnoreCase) == true))
                {
                    cachedSurfacesList.Add(new SurfaceViewModel
                    {
                        SurfaceName = surface.SurfaceName,
                        AreaName = areaName,
                        IsSelected = false
                    });

                    string jsonData = JsonConvert.SerializeObject(cachedSurfacesList);
                    Properties.Settings.Default.CachedSurfaces = jsonData;
                    Properties.Settings.Default.Save();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewSurface] Exception: {ex}");
            }
        }

        private async Task<bool> AddSurfaceToServerAsync(string title, int? area_id)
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
                        
                        if (area_id.HasValue)
                        {
                            form.Add(new StringContent(area_id.Value.ToString()), "area_id");
                        }

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        string json = await response.Content.ReadAsStringAsync();
                        
                        System.Diagnostics.Debug.WriteLine($"[AddSurfaceToServerAsync] Response: {json}");

                        if (response.IsSuccessStatusCode)
                        {
                            try
                            {
                                dynamic jsonResponse = JsonConvert.DeserializeObject(json);
                                if (jsonResponse != null && jsonResponse.status == 0)
                                {
                                    System.Diagnostics.Debug.WriteLine("Surface added successfully to the server!");
                                    return true;
                                }
                                else if (jsonResponse != null && jsonResponse.message != null)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Server message: {jsonResponse.message}");
                                    return false;
                                }
                            }
                            catch (Exception parseEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"[AddSurfaceToServerAsync] Parse error: {parseEx}");
                                System.Diagnostics.Debug.WriteLine("Surface added but response parsing failed");
                                return true;
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to add Surface. Status: {response.StatusCode}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to add Surface to the server: {ex.Message}");
                return false;
            }

            return false;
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