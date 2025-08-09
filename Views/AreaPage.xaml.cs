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
using System.Windows;
using System.Windows.Controls;
using Front_essetrack.Services;
namespace Front_essetrack.Views
{
    public partial class AreaPage : Page, INotifyPropertyChanged
    {
        private List<AreaViewModel> _allAreas;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<AreaViewModel> DisplayedAreas { get; set; }
        public ObservableCollection<PaginationNumber> PaginationNumbers { get; set; }
        public string PaginationText { get; set; }
        public ObservableCollection<string> DistrictNames { get; set; }

        private string _searchText;
        public string SearchText { get => _searchText; set { _searchText = value; OnFilterChanged(); } }

        private string _selectedDistrict;
        public string SelectedDistrict { get => _selectedDistrict; set { _selectedDistrict = value; OnFilterChanged(); } }

        private bool _isAllSelected;
        public bool IsAllSelected { get => _isAllSelected; set { _isAllSelected = value; SelectAll(value); } }

        public AreaPage()
        {
            _allAreas = new List<AreaViewModel>();
            DisplayedAreas = new ObservableCollection<AreaViewModel>();
            PaginationNumbers = new ObservableCollection<PaginationNumber>();
            DistrictNames = new ObservableCollection<string>();

            InitializeComponent();
            DataContext = this;

            
            // if (NetworkService.Instance.IsConnectedToInternet())
            // {
                   LoadData();
            // }
            // else
            // {
            //     LoadDatafromCache();
                
            // }
            
        }

        private async void LoadData()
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

                        if (apiResponse?.data != null)
                        {
                            _allAreas = apiResponse.data.Select(a => new AreaViewModel
                            {
                                Title = a.area_title,
                                District = a.district_title
                            }).ToList();
                            SaveDataToCache(_allAreas);
                        }
                    }

                    PopulateFilters();
                    UpdateAreasList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load Areas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
             }
            else
            {
                LoadDatafromCache();
                
            }
        }
        private void SaveDataToCache(List<AreaViewModel> areas)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(areas);
                // MessageBox.Show($"Areas saved to cache: {jsonData}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                 Properties.Settings.Default.CachedAreas = jsonData;
                 Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save Areas to cache: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadDatafromCache()
        {
            string cachedData = Properties.Settings.Default.CachedAreas;
            if (!string.IsNullOrEmpty(cachedData))
            {
                try
                {
                    var cachedAreas = JsonConvert.DeserializeObject<List<AreaViewModel>>(cachedData);
                    if (cachedAreas != null)
                    {
                        _allAreas = cachedAreas;
                        PopulateFilters();
                        UpdateAreasList();
                        
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load cached Areas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void PopulateFilters()
        {
            DistrictNames.Clear();
            DistrictNames.Add("All");

            _allAreas.Where(a => !string.IsNullOrEmpty(a.District))
                     .Select(a => a.District)
                     .Distinct()
                     .OrderBy(d => d)
                     .ToList()
                     .ForEach(d => DistrictNames.Add(d));
            
            SelectedDistrict = "All";
            OnPropertyChanged(nameof(DistrictNames));
        }

        private void OnFilterChanged()
        {
            _currentPage = 1;
            UpdateAreasList();
        }

        private void UpdateAreasList()
        {
            if (_allAreas == null) return;
            
            IEnumerable<AreaViewModel> filteredAreas = _allAreas;

            if (!string.IsNullOrEmpty(SearchText))
            {
                filteredAreas = filteredAreas.Where(a => 
                    (a.Title != null && a.Title.ToLower().Contains(SearchText.ToLower())) ||
                    (a.District != null && a.District.ToLower().Contains(SearchText.ToLower())));
            }

            if (!string.IsNullOrEmpty(SelectedDistrict) && SelectedDistrict != "All")
            {
                filteredAreas = filteredAreas.Where(a => a.District == SelectedDistrict);
            }
            
            var paginatedAreas = filteredAreas.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
            
            DisplayedAreas.Clear();
            paginatedAreas.ForEach(a => DisplayedAreas.Add(a));

            UpdatePagination(filteredAreas.Count());
            OnPropertyChanged(nameof(DisplayedAreas));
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
            foreach (var item in DisplayedAreas)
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
                string contentValue = (item.Content as TextBlock)?.Text ?? item.Content?.ToString();

                if (int.TryParse(contentValue, out int newSize))
                {
                    _pageSize = newSize;
                    OnFilterChanged();
                }
            }
        }
        
        private void OnPreviousPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1) { _currentPage--; UpdateAreasList(); }
        }

        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages) { _currentPage++; UpdateAreasList(); }
        }

        private void OnPageNumberClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PaginationNumber page)
            {
                _currentPage = page.Number;
                UpdateAreasList();
            }
        }
        
        private void OnAddAreaClick(object sender, RoutedEventArgs e)
        {
            var addAreaPopup = new AddAreaPopup();
            var popupWindow = new Window
            {
                Content = addAreaPopup,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = System.Windows.Media.Brushes.Transparent,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            addAreaPopup.AreaAdded += (s, ev) => 
            {
                popupWindow.Close();
                LoadData();
            };
            
            popupWindow.ShowDialog();
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}