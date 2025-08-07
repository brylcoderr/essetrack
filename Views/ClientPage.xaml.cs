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
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Front_essetrack.Services;

namespace Front_essetrack.Views
{
    public partial class ClientPage : Page, INotifyPropertyChanged
    {
        private List<ClientViewModel> _allClients;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;
        private List<JobApi> _allJobs = new List<JobApi>();

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<ClientViewModel> DisplayedClients { get; set; }
        public ObservableCollection<PaginationNumber> PaginationNumbers { get; set; }
        public string PaginationText { get; set; }
        public ObservableCollection<string> ClientNames { get; set; }
        public ObservableCollection<string> Statuses { get; set; }

        private string _searchText;
        public string SearchText { get => _searchText; set { _searchText = value; OnFilterChanged(); } }

        private string _selectedClientName;
        public string SelectedClientName { get => _selectedClientName; set { _selectedClientName = value; OnFilterChanged(); } }

        private string _selectedStatus;
        public string SelectedStatus { get => _selectedStatus; set { _selectedStatus = value; OnFilterChanged(); } }
        
       public ClientPage()
{
    _allClients = new List<ClientViewModel>();
    DisplayedClients = new ObservableCollection<ClientViewModel>();
    PaginationNumbers = new ObservableCollection<PaginationNumber>();
    ClientNames = new ObservableCollection<string>();
    Statuses = new ObservableCollection<string>();

    InitializeComponent();
    DataContext = this;

    if (NetworkService.Instance.IsConnectedToInternet())
    {
        LoadData();
    }
    else
    {
        LoadDatafromCache();
    }
}

private async void LoadData()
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
                form.Add(new StringContent("getAllJobsbyCompanyID"), "action");
                form.Add(new StringContent("19"), "id");

                HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                var jobApiResponse = JsonConvert.DeserializeObject<JobApiResponse>(json);

                if (jobApiResponse?.data != null)
                {
                    var groupedClients = jobApiResponse.data
                        .Where(j => !string.IsNullOrWhiteSpace(j.owner_name) && j.divided_jobs != null && j.divided_jobs.Any())
                        .GroupBy(j => j.owner_name)
                        .ToList();

                    _allClients = groupedClients.Select(g =>
                    {
                        var jobs = g.ToList();
                        int totalAssets = jobs.Sum(j => j.divided_jobs?.Sum(dj => dj.assets?.Count ?? 0) ?? 0);

                        string status = jobs.Any(j => j.status == "in-progress") ? "in-progress" :
                                        jobs.All(j => j.status == "finished") ? "finished" : jobs.First().status;

                        double avgCompletion = 0;
                        if (jobs.Count > 0)
                        {
                            avgCompletion = jobs.Select(j =>
                            {
                                if (j.status == "finished") return 100.0;
                                if (j.status == "in-progress") return 50.0;
                                return 0.0;
                            }).Average();
                        }

                        return new ClientViewModel
                        {
                            Name = g.Key,
                            Status = status,
                            NumberOfAssets = totalAssets,
                            PercentageOfCompletion = avgCompletion.ToString("F0")
                        };
                    }).ToList();

                    _allJobs = jobApiResponse.data.ToList();

                    SaveDataToCache(_allClients); // Save fetched data to cache
                }
            }

            PopulateFilters();
            UpdateClientsList();
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Failed to load data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

private void SaveDataToCache(List<ClientViewModel> clients)
{
    try
    {
        string jsonData = JsonConvert.SerializeObject(clients);
        Properties.Settings.Default.CachedClients = jsonData;
        Properties.Settings.Default.Save();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Failed to save Clients to cache: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

private void LoadDatafromCache()
{
    string cachedData = Properties.Settings.Default.CachedClients;
    if (!string.IsNullOrEmpty(cachedData))
    {
        try
        {
            var cachedClients = JsonConvert.DeserializeObject<List<ClientViewModel>>(cachedData);
            if (cachedClients != null)
            {
                _allClients = cachedClients;
                PopulateFilters();
                UpdateClientsList();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load cached Clients: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}


        private string CalculateCompletionPercentage(string status, int total, int finished, int inProgress)
        {
            if (total == 0) return "0";
            switch (status)
            {
                case "finished":
                    return ((double)finished * 100 / total).ToString("F0");
                case "in-progress":
                    return ((double)inProgress * 100 / total).ToString("F0");
                default:
                    return "0";
            }
        }
        
        private void PopulateFilters()
        {
            ClientNames.Clear();
            Statuses.Clear();

            ClientNames.Add("All");
            Statuses.Add("All");

            _allClients.Select(c => c.Name)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n)
                .ToList()
                .ForEach(n => ClientNames.Add(n));

            _allClients.Select(c => c.Status)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s)
                .ToList()
                .ForEach(s => Statuses.Add(s));

            SelectedClientName = "All";
            SelectedStatus = "All";
            
            OnPropertyChanged(nameof(ClientNames));
            OnPropertyChanged(nameof(Statuses));
        }

        private void OnFilterChanged()
        {
            _currentPage = 1;
            UpdateClientsList();
        }

        private void UpdateClientsList()
        {
            IEnumerable<ClientViewModel> filteredClients = _allClients ?? new List<ClientViewModel>();

            if (!string.IsNullOrEmpty(SearchText))
                filteredClients = filteredClients.Where(c => c.Name != null && c.Name.ToLower().Contains(SearchText.ToLower()));

            if (!string.IsNullOrEmpty(SelectedClientName) && SelectedClientName != "All")
                filteredClients = filteredClients.Where(c => c.Name == SelectedClientName);

            if (!string.IsNullOrEmpty(SelectedStatus) && SelectedStatus != "All")
                filteredClients = filteredClients.Where(c => c.Status != null && c.Status.Equals(SelectedStatus, StringComparison.OrdinalIgnoreCase));
            
            var paginatedClients = filteredClients.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
            
            DisplayedClients.Clear();
            paginatedClients.ForEach(c => DisplayedClients.Add(c));

            UpdatePagination(filteredClients.Count());
            OnPropertyChanged(nameof(DisplayedClients));
        }

        private void UpdatePagination(int totalItems)
        {
            _totalPages = (int)Math.Ceiling(totalItems / (double)_pageSize);
            _currentPage = Math.Max(1, Math.Min(_currentPage, _totalPages == 0 ? 1 : _totalPages));
            int startItem = totalItems > 0 ? ((_currentPage - 1) * _pageSize) + 1 : 0;
            int endItem = Math.Min(_currentPage * _pageSize, totalItems);

            PaginationText = $"{startItem}-{endItem} of {totalItems}";
            
            if (PaginationNumbers == null) PaginationNumbers = new ObservableCollection<PaginationNumber>();
            PaginationNumbers.Clear();
            for (int i = 1; i <= _totalPages; i++)
            {
                PaginationNumbers.Add(new PaginationNumber { Number = i, IsCurrentPage = i == _currentPage });
            }

            OnPropertyChanged(nameof(PaginationText));
            OnPropertyChanged(nameof(PaginationNumbers));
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
            if (_currentPage > 1)
            {
                _currentPage--;
                UpdateClientsList();
            }
        }

        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                UpdateClientsList();
            }
        }

        private void OnPageNumberClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PaginationNumber page)
            {
                _currentPage = page.Number;
                UpdateClientsList();
            }
        }
        
        private void OnColumnHeaderClick(object sender, RoutedEventArgs e)
        {
            // Placeholder for sorting logic
        }

        private void OnOptionsClick(object sender, RoutedEventArgs e)
        {
            // Placeholder for options logic
        }

        private void OnDetailsClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string clientName && !string.IsNullOrWhiteSpace(clientName))
            {
                // Find all jobs for this client
                var jobs = _allJobs.Where(j => j.owner_name == clientName && j.divided_jobs != null && j.divided_jobs.Any()).ToList();
                if (jobs.Count == 0) return;
                // Prepare details for DataGrid
                var jobDetails = jobs.Select(j => new
                {
                    status = j.status,
                    assetCount = j.divided_jobs?.Sum(dj => dj.assets?.Count ?? 0) ?? 0,
                    completion = j.status == "finished" ? "100" : (j.status == "in-progress" ? "50" : "0")
                }).ToList();
                // Remove duplicate statuses for display if needed
                var uniqueJobDetails = jobDetails
                    .GroupBy(j => j.status)
                    .Select(g => new
                    {
                        status = g.Key,
                        assetCount = g.Sum(x => x.assetCount),
                        completion = g.Average(x => double.TryParse(x.completion, out var d) ? d : 0).ToString("F0")
                    })
                    .ToList();
                ClientDetailsTitle.Text = $"Client: {clientName}";
                ClientJobsDataGrid.ItemsSource = uniqueJobDetails;
                ClientDetailsPopup.IsOpen = true;
            }
        }

        private void OnCloseClientDetailsClick(object sender, RoutedEventArgs e)
        {
            ClientDetailsPopup.IsOpen = false;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
