using Front_essetrack.Models;
using Front_essetrack.payload;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Front_essetrack.Services;

namespace Front_essetrack.Views
{
    public partial class SurfacesPage : Page, INotifyPropertyChanged
    {
        private List<SurfaceViewModel> _allSurfaces;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<SurfaceViewModel> DisplayedSurfaces { get; set; }
        public ObservableCollection<PaginationNumber> PaginationNumbers { get; set; }
        public string PaginationText { get; set; }
        public ObservableCollection<string> AreaNames { get; set; }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnFilterChanged();
            }
        }

        private string _selectedAreaName;
        public string SelectedAreaName
        {
            get => _selectedAreaName;
            set
            {
                _selectedAreaName = value;
                OnFilterChanged();
            }
        }

        private bool _isAllSelected;
        public bool IsAllSelected
        {
            get => _isAllSelected;
            set
            {
                _isAllSelected = value;
                SelectAll(value);
            }
        }

        public SurfacesPage()
        {
            _allSurfaces = new List<SurfaceViewModel>();
            DisplayedSurfaces = new ObservableCollection<SurfaceViewModel>();
            PaginationNumbers = new ObservableCollection<PaginationNumber>();
            AreaNames = new ObservableCollection<string>();

            InitializeComponent();
            DataContext = this;

            LoadSurfacesAsync();
        }

        private async void LoadSurfacesAsync()
        {
            try
            {
                bool isConnected = NetworkService.Instance.IsConnectedToInternet();

                // Append decision to app_debug.log so published EXE shows which path was taken
                try
                {
                    string logPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "app_debug.log");
                    System.IO.File.AppendAllText(logPath, $"[LoadSurfacesAsync] IsConnectedToInternet: {isConnected}" + System.Environment.NewLine);
                }
                catch { }

                if (isConnected)
                {
                    await LoadSurfacesFromServer();

                    // After loading from server, check if there are pending offline surfaces
                    await SyncPendingOfflineSurfaces();
                }
                else
                {
                    LoadSurfacesFromCache();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadSurfacesAsync] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"Failed to load data: {ex.Message}");

                // Fallback to cache if server load fails
                LoadSurfacesFromCache();
            }
        }

        private async Task LoadSurfacesFromServer()
        {
            string apiUrl = "https://app.essetrack.com/report/apis/index.php";
            string token = Properties.Settings.Default.Token;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        string sample = token != null && token.Length > 8 ? token.Substring(0, 8) + "..." : token ?? "null";
                        System.Diagnostics.Trace.WriteLine($"[HTTP] LoadSurfacesFromServer - token present: {(!string.IsNullOrEmpty(token))}, length={token?.Length ?? 0}, sample={sample}");
                        string logPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "app_debug.log");
                        System.IO.File.AppendAllText(logPath, $"[HTTP] LoadSurfacesFromServer - token present: {(!string.IsNullOrEmpty(token))}, length={token?.Length ?? 0}, sample={sample}" + System.Environment.NewLine);
                    }
                    catch { }

                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    using (var form = new MultipartFormDataContent())
                    {
                        form.Add(new StringContent("getAllSurfaces"), "action");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);

                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Log response details to app_debug.log to help diagnose published EXE behavior
                        try
                        {
                            var sb = new System.Text.StringBuilder();
                            sb.AppendLine($"[LoadSurfacesFromServer] HTTP Status: {(int)response.StatusCode} ({response.ReasonPhrase})");
                            sb.AppendLine($"[LoadSurfacesFromServer] Response body length: {responseBody?.Length ?? 0}");
                            string logPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "app_debug.log");
                            System.IO.File.AppendAllText(logPath, sb.ToString() + System.Environment.NewLine);
                        }
                        catch { /* swallow logging errors */ }

                        if (!response.IsSuccessStatusCode)
                        {
                            System.Diagnostics.Debug.WriteLine($"[LoadSurfacesFromServer] Non-success status: {(int)response.StatusCode}");
                            // Attempt to save server response for debugging
                            try
                            {
                                string dbgPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "surfaces_response.json");
                                System.IO.File.WriteAllText(dbgPath, responseBody ?? "");
                            }
                            catch { }

                            LoadSurfacesFromCache();
                            return;
                        }

                        var apiResponse = JsonConvert.DeserializeObject<SurfaceApiResponse>(responseBody);

                        if (apiResponse?.data != null)
                        {
                            _allSurfaces = apiResponse.data.Select(s => new SurfaceViewModel
                            {
                                Id = s.id,
                                SurfaceName = s.surface_name,
                                AreaName = s.area_title,
                                IsSelected = false
                            }).ToList();

                            SaveSurfacesToCache(_allSurfaces);
                            PopulateFilters();
                            UpdateSurfacesList();
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine("[LoadSurfacesFromServer] No data returned from API (data==null)");
                            LoadSurfacesFromCache();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadSurfacesFromServer] Exception: {ex}");
                throw; // Re-throw to be handled by LoadSurfacesAsync
            }
        }

        private async Task SyncPendingOfflineSurfaces()
        {
            try
            {
                string cachedSurfacesAdded = Properties.Settings.Default.CachedSurfacesAdded;
                if (string.IsNullOrEmpty(cachedSurfacesAdded))
                    return;

                var pendingSurfaces = JsonConvert.DeserializeObject<List<Surface>>(cachedSurfacesAdded);
                if (pendingSurfaces == null || !pendingSurfaces.Any())
                    return;

                System.Diagnostics.Debug.WriteLine($"[SyncPendingOfflineSurfaces] Found {pendingSurfaces.Count} pending surfaces to sync");

                // Ensure these surfaces are in the main cache
                foreach (var pendingSurface in pendingSurfaces)
                {
                    // Check if this surface exists in the loaded data
                    bool exists = _allSurfaces.Any(s =>
                        s.SurfaceName?.Equals(pendingSurface.SurfaceName, StringComparison.OrdinalIgnoreCase) == true);

                    if (!exists)
                    {
                        // Add the pending surface to the display
                        var areaName = GetAreaNameForSurface(pendingSurface);
                        _allSurfaces.Add(new SurfaceViewModel
                        {
                            SurfaceName = pendingSurface.SurfaceName,
                            AreaName = areaName,
                            IsSelected = false
                        });

                        System.Diagnostics.Debug.WriteLine($"[SyncPendingOfflineSurfaces] Added pending surface to display: {pendingSurface.SurfaceName}");
                    }
                }

                // Update the display
                PopulateFilters();
                UpdateSurfacesList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncPendingOfflineSurfaces] Exception: {ex}");
            }
        }

        private string GetAreaNameForSurface(Surface surface)
        {
            try
            {
                // Try to get from cached areas by matching title
                string cachedAreasJson = Properties.Settings.Default.CachedAreas;
                if (!string.IsNullOrEmpty(cachedAreasJson))
                {
                    var cachedAreas = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedAreasJson);
                    // Since AreaViewModel might not have Id, we'll need to match by area name
                    // from the cached surfaces instead
                    string cachedSurfacesJson = Properties.Settings.Default.CachedSurfaces;
                    if (!string.IsNullOrEmpty(cachedSurfacesJson))
                    {
                        var cachedSurfaces = JsonConvert.DeserializeObject<List<SurfaceViewModel>>(cachedSurfacesJson);
                        var matchedSurface = cachedSurfaces?.FirstOrDefault(s =>
                            s.SurfaceName?.Equals(surface.SurfaceName, StringComparison.OrdinalIgnoreCase) == true);
                        if (matchedSurface != null && !string.IsNullOrEmpty(matchedSurface.AreaName))
                        {
                            return matchedSurface.AreaName;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[GetAreaNameForSurface] Exception: {ex}");
            }

            return "Unknown Area";
        }

        private void SaveSurfacesToCache(List<SurfaceViewModel> surfaces)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(surfaces);
                Properties.Settings.Default.CachedSurfaces = jsonData;
                Properties.Settings.Default.Save();

                System.Diagnostics.Debug.WriteLine($"[SaveSurfacesToCache] Saved {surfaces.Count} surfaces to cache");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SaveSurfacesToCacheAsync] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"Failed to save Surfaces to cache: {ex.Message}");
            }
        }

        private void LoadSurfacesFromCache()
        {
            string cachedData = Properties.Settings.Default.CachedSurfaces;
            if (!string.IsNullOrEmpty(cachedData))
            {
                try
                {
                    var cachedSurfaces = JsonConvert.DeserializeObject<List<SurfaceViewModel>>(cachedData);
                    if (cachedSurfaces != null)
                    {
                        _allSurfaces = cachedSurfaces;

                        // Also check for pending offline surfaces
                        MergePendingOfflineSurfaces();

                        PopulateFilters();
                        UpdateSurfacesList();

                        System.Diagnostics.Debug.WriteLine($"[LoadSurfacesFromCache] Loaded {_allSurfaces.Count} surfaces from cache");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[LoadSurfacesFromCache] JSON Error: {ex}");
                    System.Diagnostics.Debug.WriteLine($"Failed to load cached Surfaces: {ex.Message}");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[LoadSurfacesFromCache] No cached data found");
            }
        }

        private void MergePendingOfflineSurfaces()
        {
            try
            {
                string cachedSurfacesAdded = Properties.Settings.Default.CachedSurfacesAdded;
                if (string.IsNullOrEmpty(cachedSurfacesAdded))
                    return;

                var pendingSurfaces = JsonConvert.DeserializeObject<List<Surface>>(cachedSurfacesAdded);
                if (pendingSurfaces == null || !pendingSurfaces.Any())
                    return;

                foreach (var pendingSurface in pendingSurfaces)
                {
                    // Check if this surface already exists
                    bool exists = _allSurfaces.Any(s =>
                        s.SurfaceName?.Equals(pendingSurface.SurfaceName, StringComparison.OrdinalIgnoreCase) == true);

                    if (!exists)
                    {
                        var areaName = GetAreaNameForSurface(pendingSurface);
                        _allSurfaces.Add(new SurfaceViewModel
                        {
                            SurfaceName = pendingSurface.SurfaceName,
                            AreaName = areaName,
                            IsSelected = false
                        });

                        System.Diagnostics.Debug.WriteLine($"[MergePendingOfflineSurfaces] Merged pending surface: {pendingSurface.SurfaceName}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MergePendingOfflineSurfaces] Exception: {ex}");
            }
        }

        private void PopulateFilters()
        {
            AreaNames.Clear();
            AreaNames.Add("All");

            _allSurfaces.Where(s => !string.IsNullOrEmpty(s.AreaName))
                        .Select(s => s.AreaName)
                        .Distinct()
                        .OrderBy(a => a)
                        .ToList()
                        .ForEach(a => AreaNames.Add(a ?? ""));

            SelectedAreaName = "All";
            OnPropertyChanged(nameof(AreaNames));
        }

        private void OnFilterChanged()
        {
            _currentPage = 1;
            UpdateSurfacesList();
        }

        private void UpdateSurfacesList()
        {
            if (_allSurfaces == null) return;

            IEnumerable<SurfaceViewModel> filteredSurfaces = _allSurfaces;

            if (!string.IsNullOrEmpty(SearchText))
                filteredSurfaces = filteredSurfaces.Where(s => s.SurfaceName != null && s.SurfaceName.ToLower().Contains(SearchText.ToLower()));

            if (!string.IsNullOrEmpty(SelectedAreaName) && SelectedAreaName != "All")
                filteredSurfaces = filteredSurfaces.Where(s => s.AreaName == SelectedAreaName);

            var paginatedSurfaces = filteredSurfaces.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();

            DisplayedSurfaces.Clear();
            paginatedSurfaces.ForEach(s => DisplayedSurfaces.Add(s));

            UpdatePagination(filteredSurfaces.Count());
            OnPropertyChanged(nameof(DisplayedSurfaces));
        }

        private void UpdatePagination(int totalItems)
        {
            _totalPages = (int)Math.Ceiling(totalItems / (double)_pageSize);
            _currentPage = Math.Max(1, Math.Min(_currentPage, _totalPages == 0 ? 1 : _totalPages));
            int startItem = totalItems > 0 ? ((_currentPage - 1) * _pageSize) + 1 : 0;
            int endItem = Math.Min(_currentPage * _pageSize, totalItems);

            PaginationText = $"{startItem}-{endItem} of {totalItems}";

            PaginationNumbers.Clear();
            for (int i = 1; i <= _totalPages; i++)
            {
                PaginationNumbers.Add(new PaginationNumber { Number = i, IsCurrentPage = i == _currentPage });
            }

            OnPropertyChanged(nameof(PaginationText));
            OnPropertyChanged(nameof(PaginationNumbers));
        }

        private void SelectAll(bool select)
        {
            foreach (var item in DisplayedSurfaces)
            {
                item.IsSelected = select;
            }
        }

        private void OnFilterButtonClick(object sender, RoutedEventArgs e) => FilterPopup.IsOpen = !FilterPopup.IsOpen;

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e) => SearchText = (sender as TextBox)?.Text ?? "";

        private void OnPageSizeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem item)
            {
                if (item.Content is TextBlock textBlock && int.TryParse(textBlock.Text, out int newSize))
                {
                    _pageSize = newSize;
                    OnFilterChanged();
                }
            }
        }

        private void OnPreviousPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                UpdateSurfacesList();
            }
        }

        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                UpdateSurfacesList();
            }
        }

        private void OnPageNumberClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PaginationNumber page)
            {
                _currentPage = page.Number;
                UpdateSurfacesList();
            }
        }

        private void OnAddSurfaceClick(object sender, RoutedEventArgs e)
        {
            var addSurfacePopup = new AddSurfacePopup();
            addSurfacePopup.SurfaceCreated += (s, ev) =>
            {
                LoadSurfacesAsync();
            };

            var window = new Window
            {
                Content = addSurfacePopup,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = System.Windows.Media.Brushes.Transparent,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Window.GetWindow(this)
            };
            window.ShowDialog();
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}