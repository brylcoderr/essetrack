using Front_essetrack.Models;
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
    public partial class DistrictsPage : Page, INotifyPropertyChanged
    {
        private List<DistrictViewModel> _allDistricts;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<DistrictViewModel> DisplayedDistricts { get; set; }
        public ObservableCollection<PaginationNumber> PaginationNumbers { get; set; }
        public string PaginationText { get; set; }
        public ObservableCollection<string> ClientNames { get; set; }

        private string _searchText;
        public string SearchText { get => _searchText; set { _searchText = value; OnFilterChanged(); } }

        private string _selectedClient;
        public string SelectedClient { get => _selectedClient; set { _selectedClient = value; OnFilterChanged(); } }

        private bool _isAllSelected;
        public bool IsAllSelected { get => _isAllSelected; set { _isAllSelected = value; SelectAll(value); } }

       public DistrictsPage()
{
    _allDistricts = new List<DistrictViewModel>();
    DisplayedDistricts = new ObservableCollection<DistrictViewModel>();
    PaginationNumbers = new ObservableCollection<PaginationNumber>();
    ClientNames = new ObservableCollection<string>();

    InitializeComponent();
    DataContext = this;

    // if (NetworkService.Instance.IsConnectedToInternet())
    // {
        LoadData();
    // }
    // else
    // {
    //     LoadDataFromCache();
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
                            form.Add(new StringContent("getAllDistricts"), "action");
                            HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                            response.EnsureSuccessStatusCode();
                            string json = await response.Content.ReadAsStringAsync();
                            var apiResponse = JsonConvert.DeserializeObject<DistrictApiResponse>(json);

                            if (apiResponse?.data != null)
                            {
                                _allDistricts = apiResponse.data.Select(d => new DistrictViewModel
                                {
                                    DistrictName = d.title,
                                    ClientName = d.owner_company?.name
                                }).ToList();

                                SaveDataToCache(_allDistricts);
                            }
                        }

                        PopulateFilters();
                        UpdateDistrictsList();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load districts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
     }
    else
    {
        LoadDataFromCache();
    }
}

private void SaveDataToCache(List<DistrictViewModel> districts)
{
    try
    {
        string jsonData = JsonConvert.SerializeObject(districts);
        Properties.Settings.Default.CachedDistricts = jsonData;
        Properties.Settings.Default.Save();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Failed to save districts to cache: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

private void LoadDataFromCache()
{
    string cachedData = Properties.Settings.Default.CachedDistricts;
    if (!string.IsNullOrEmpty(cachedData))
    {
        try
        {
            var cachedDistricts = JsonConvert.DeserializeObject<List<DistrictViewModel>>(cachedData);
            if (cachedDistricts != null)
            {
                _allDistricts = cachedDistricts;
                PopulateFilters();
                UpdateDistrictsList();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load cached districts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}


        private void PopulateFilters()
        {
            ClientNames.Clear();
            ClientNames.Add("All");

            _allDistricts.Where(d => !string.IsNullOrEmpty(d.ClientName))
                         .Select(d => d.ClientName)
                         .Distinct()
                         .OrderBy(n => n)
                         .ToList()
                         .ForEach(n => ClientNames.Add(n));

            SelectedClient = "All";
            OnPropertyChanged(nameof(ClientNames));
        }

        private void OnFilterChanged()
        {
            _currentPage = 1;
            UpdateDistrictsList();
        }

        private void UpdateDistrictsList()
        {
            if (_allDistricts == null) return;

            IEnumerable<DistrictViewModel> filteredDistricts = _allDistricts;

            if (!string.IsNullOrEmpty(SearchText))
            {
                filteredDistricts = filteredDistricts.Where(d =>
                    (d.DistrictName != null && d.DistrictName.ToLower().Contains(SearchText.ToLower())) ||
                    (d.ClientName != null && d.ClientName.ToLower().Contains(SearchText.ToLower())));
            }

            if (!string.IsNullOrEmpty(SelectedClient) && SelectedClient != "All")
            {
                filteredDistricts = filteredDistricts.Where(d => d.ClientName == SelectedClient);
            }

            var paginatedDistricts = filteredDistricts.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();

            DisplayedDistricts.Clear();
            paginatedDistricts.ForEach(d => DisplayedDistricts.Add(d));

            UpdatePagination(filteredDistricts.Count());
            OnPropertyChanged(nameof(DisplayedDistricts));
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
            foreach (var item in DisplayedDistricts)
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
            if (_currentPage > 1) { _currentPage--; UpdateDistrictsList(); }
        }

        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages) { _currentPage++; UpdateDistrictsList(); }
        }

        private void OnPageNumberClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PaginationNumber page)
            {
                _currentPage = page.Number;
                UpdateDistrictsList();
            }
        }

        private void OnAddDistrictClick(object sender, RoutedEventArgs e)
        {
            var addDistrictPopup = new AddDistrictPopup();
            
            var popupWindow = new Window
            {
                Content = addDistrictPopup,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = System.Windows.Media.Brushes.Transparent,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            addDistrictPopup.DistrictAdded += (s, ev) => 
            {
                popupWindow.Close();
                LoadData();
            };
            
            popupWindow.ShowDialog();
        }

        private void DistrictsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}