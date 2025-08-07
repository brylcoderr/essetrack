using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows;
using System.Windows.Controls;
using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Newtonsoft.Json;
using Front_essetrack.Services;

namespace Front_essetrack.Views
{
    public partial class AssignedJobsPage : Page, INotifyPropertyChanged
    {
        private List<AssignedJobViewModel> _allAssignedJobs;
        private int _currentPage = 1;
        private int _pageSize = 10;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<AssignedJobViewModel> DisplayedJobs { get; set; }
        public ObservableCollection<PaginationNumber> PaginationNumbers { get; set; }
        public string PaginationText { get; set; }
        public ObservableCollection<string> Titles { get; set; }
        public ObservableCollection<string> Jobs { get; set; }
        public ObservableCollection<string> Statuses { get; set; }
        
        private string _searchText;
        public string SearchText { get => _searchText; set { _searchText = value; OnFilterChanged(); } }

        private bool _showOnlyActive;
        public bool ShowOnlyActive { get => _showOnlyActive; set { _showOnlyActive = value; OnFilterChanged(); } }

        private string _selectedTitle;
        public string SelectedTitle { get => _selectedTitle; set { _selectedTitle = value; OnFilterChanged(); } }
        
        private string _selectedJob;
        public string SelectedJob { get => _selectedJob; set { _selectedJob = value; OnFilterChanged(); } }

        private string _selectedStatus;
        public string SelectedStatus { get => _selectedStatus; set { _selectedStatus = value; OnFilterChanged(); } }

        public AssignedJobsPage()
{
    InitializeComponent();
    DataContext = this;

    _allAssignedJobs = new List<AssignedJobViewModel>();
    DisplayedJobs = new ObservableCollection<AssignedJobViewModel>();
    PaginationNumbers = new ObservableCollection<PaginationNumber>();
    Titles = new ObservableCollection<string>();
    Jobs = new ObservableCollection<string>();
    Statuses = new ObservableCollection<string>();

    if (NetworkService.Instance.IsConnectedToInternet())
    {
        LoadData();
    }
    else
    {
        LoadDataFromCache();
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

                HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                var jobApiResponse = JsonConvert.DeserializeObject<JobApiResponse>(json);

                if (jobApiResponse?.data != null)
                {
                    _allAssignedJobs = jobApiResponse.data
                        .SelectMany(job => job.divided_jobs.Select(dividedJob => new AssignedJobViewModel
                        {
                            Title = dividedJob.title,
                            Job = job.title,
                            Status = dividedJob.status,
                            AssetsCount = dividedJob.assets?.Count ?? 0,
                            Assets = dividedJob.assets
                        })).ToList();

                    // Save to cache
                    SaveDataToCache(_allAssignedJobs);
                }

                PopulateFilters();
                UpdateJobsList();
            }
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Failed to load Assigned Jobs: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

private void SaveDataToCache(List<AssignedJobViewModel> jobs)
{
    try
    {
        string jsonData = JsonConvert.SerializeObject(jobs);
        Properties.Settings.Default.CachedAssignedJobs = jsonData;
        Properties.Settings.Default.Save();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Failed to save Assigned Jobs to cache: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}

private void LoadDataFromCache()
{
    string cachedData = Properties.Settings.Default.CachedAssignedJobs;
    if (!string.IsNullOrEmpty(cachedData))
    {
        try
        {
            var cachedJobs = JsonConvert.DeserializeObject<List<AssignedJobViewModel>>(cachedData);
            if (cachedJobs != null)
            {
                _allAssignedJobs = cachedJobs;
                PopulateFilters();
                UpdateJobsList();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load cached Assigned Jobs: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

        private void PopulateFilters()
        {
            Titles.Clear();
            Jobs.Clear();
            Statuses.Clear();

            Titles.Add("All");
            Jobs.Add("All");
            Statuses.Add("All");

            _allAssignedJobs.Select(j => j.Title).Distinct().OrderBy(t => t).ToList().ForEach(t => Titles.Add(t));
            _allAssignedJobs.Select(j => j.Job).Distinct().OrderBy(j => j).ToList().ForEach(j => Jobs.Add(j));
            _allAssignedJobs.Select(j => j.Status).Distinct().OrderBy(s => s).ToList().ForEach(s => Statuses.Add(s));

            SelectedTitle = "All";
            SelectedJob = "All";
            SelectedStatus = "All";
            
            OnPropertyChanged(nameof(Titles));
            OnPropertyChanged(nameof(Jobs));
            OnPropertyChanged(nameof(Statuses));
        }

        private void OnFilterChanged()
        {
            _currentPage = 1;
            UpdateJobsList();
        }

        private void UpdateJobsList()
        {
            IEnumerable<AssignedJobViewModel> filteredJobs = _allAssignedJobs ?? new List<AssignedJobViewModel>();

            if (ShowOnlyActive)
                filteredJobs = filteredJobs.Where(j => j.Status != null && j.Status.Equals("started", StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(SearchText))
                filteredJobs = filteredJobs.Where(j => (j.Title != null && j.Title.ToLower().Contains(SearchText.ToLower())) || 
                                                       (j.Job != null && j.Job.ToLower().Contains(SearchText.ToLower())));
            
            if (!string.IsNullOrEmpty(SelectedTitle) && SelectedTitle != "All")
                filteredJobs = filteredJobs.Where(j => j.Title == SelectedTitle);
            
            if (!string.IsNullOrEmpty(SelectedJob) && SelectedJob != "All")
                filteredJobs = filteredJobs.Where(j => j.Job == SelectedJob);

            if (!string.IsNullOrEmpty(SelectedStatus) && SelectedStatus != "All")
                filteredJobs = filteredJobs.Where(j => j.Status != null && j.Status.Equals(SelectedStatus, StringComparison.OrdinalIgnoreCase));

            var paginatedJobs = filteredJobs.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
            
            if (DisplayedJobs == null)
            {
                DisplayedJobs = new ObservableCollection<AssignedJobViewModel>();
            }
            DisplayedJobs.Clear();
            paginatedJobs.ForEach(j => DisplayedJobs.Add(j));

            UpdatePagination(filteredJobs.Count());
            OnPropertyChanged(nameof(DisplayedJobs));
        }

        private void UpdatePagination(int totalItems)
        {
            int totalPages = (int)Math.Ceiling(totalItems / (double)_pageSize);
            _currentPage = Math.Max(1, Math.Min(_currentPage, totalPages == 0 ? 1 : totalPages));
            int startItem = totalItems > 0 ? ((_currentPage - 1) * _pageSize) + 1 : 0;
            int endItem = Math.Min(_currentPage * _pageSize, totalItems);

            PaginationText = $"{startItem}-{endItem} of {totalItems}";
            
            if (PaginationNumbers == null)
            {
                PaginationNumbers = new ObservableCollection<PaginationNumber>();
            }
            PaginationNumbers.Clear();
            for (int i = 1; i <= totalPages; i++)
            {
                PaginationNumbers.Add(new PaginationNumber { Number = i, IsCurrentPage = i == _currentPage });
            }
            
            OnPropertyChanged(nameof(PaginationText));
            OnPropertyChanged(nameof(PaginationNumbers));
        }

        private void OnFilterButtonClick(object sender, RoutedEventArgs e) => FilterPopup.IsOpen = !FilterPopup.IsOpen;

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
                UpdateJobsList();
            }
        }

        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage < (int)Math.Ceiling(_allAssignedJobs.Count / (double)_pageSize))
            {
                _currentPage++;
                UpdateJobsList();
            }
        }

        private void OnPageNumberClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PaginationNumber page)
            {
                _currentPage = page.Number;
                UpdateJobsList();
            }
        }

        private void AssignedJobsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (AssignedJobsGrid.SelectedItem is AssignedJobViewModel selectedJob)
            {
                NavigationService?.Navigate(new AssignedJobDetailsPage(selectedJob));
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}