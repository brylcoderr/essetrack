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

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<SurfaceViewModel> DisplayedSurfaces { get; set; }
        public ObservableCollection<PaginationNumber> PaginationNumbers { get; set; }
        public string PaginationText { get; set; }
        public ObservableCollection<string> AreaNames { get; set; }

        private string _searchText;
        public string SearchText { get => _searchText; set { _searchText = value; OnFilterChanged(); } }

        private string _selectedAreaName;
        public string SelectedAreaName { get => _selectedAreaName; set { _selectedAreaName = value; OnFilterChanged(); } }

        private bool _isAllSelected;
        public bool IsAllSelected { get => _isAllSelected; set { _isAllSelected = value; SelectAll(value); } }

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
                            form.Add(new StringContent("getAllSurfaces"), "action");
                            HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                            response.EnsureSuccessStatusCode();
                            string json = await response.Content.ReadAsStringAsync();
                            var apiResponse = JsonConvert.DeserializeObject<SurfaceApiResponse>(json);

                            if (apiResponse?.data != null)
                            {
                                _allSurfaces = apiResponse.data.Select(s => new SurfaceViewModel
                                {
                                    Id = s.id,
                                    SurfaceName = s.surface_name,
                                    AreaName = s.area_title,
                                }).ToList();

                                // Save to cache
                                SaveSurfacesToCache(_allSurfaces);
                            }
                        }

                        PopulateFilters();
                        UpdateSurfacesList();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load surfaces: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                LoadSurfacesFromCache();
            }
        }

        private void SaveSurfacesToCache(List<SurfaceViewModel> surfaces)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(surfaces);
                Properties.Settings.Default.CachedSurfaces = jsonData;
                Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save Surfaces to cache: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
                        PopulateFilters();
                        UpdateSurfacesList();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load cached Surfaces: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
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
                        .ForEach(a => AreaNames.Add(a));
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
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e) => SearchText = (sender as TextBox)?.Text;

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
            if (_currentPage > 1) { _currentPage--; UpdateSurfacesList(); }
        }

        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages) { _currentPage++; UpdateSurfacesList(); }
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
