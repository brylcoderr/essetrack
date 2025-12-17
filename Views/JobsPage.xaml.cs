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
    /// <summary>
    /// Logique d'interaction pour JobsPage.xaml
    /// </summary>
    public partial class JobsPage : Page, INotifyPropertyChanged
    {
        private ObservableCollection<AssignedJob> _allJobs;
        private ObservableCollection<AssignedJob> _displayedJobs;
        private ObservableCollection<PaginationNumber> _paginationNumbers;
        private string _searchText;
        private int _currentPage = 1;
        private int _pageSize = 2; // Default page size
        private string _paginationText;
        private List<AssignedJob> _allJobsOffline = new List<AssignedJob>();
        private List<JobApi> _jobApiList = new List<JobApi>();

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<string> Owners { get; set; }
        public ObservableCollection<string> ClientJobNames { get; set; }
        public ObservableCollection<string> Statuses { get; set; }

        private string _selectedOwner;
        public string SelectedOwner
        {
            get => _selectedOwner;
            set { if (_selectedOwner != value) { _selectedOwner = value; OnFilterChanged(); OnPropertyChanged(nameof(SelectedOwner)); } }
        }

        private string _selectedClientJobName;
        public string SelectedClientJobName
        {
            get => _selectedClientJobName;
            set { if (_selectedClientJobName != value) { _selectedClientJobName = value; OnFilterChanged(); OnPropertyChanged(nameof(SelectedClientJobName)); } }
        }

        private string _selectedStatus;
        public string SelectedStatus
        {
            get => _selectedStatus;
            set { if (_selectedStatus != value) { _selectedStatus = value; OnFilterChanged(); OnPropertyChanged(nameof(SelectedStatus)); } }
        }

        public ObservableCollection<AssignedJob> Jobs
        {
            get => _displayedJobs;
            set { _displayedJobs = value; OnPropertyChanged(nameof(Jobs)); }
        }

        public string PaginationText
        {
            get => _paginationText;
            set { _paginationText = value; OnPropertyChanged(nameof(PaginationText)); }
        }
        
        public ObservableCollection<PaginationNumber> PaginationNumbers
        {
            get => _paginationNumbers;
            set { _paginationNumbers = value; OnPropertyChanged(nameof(PaginationNumbers)); }
        }

       public JobsPage()
{
    InitializeComponent();
    DataContext = this;

    _allJobs = new ObservableCollection<AssignedJob>();
    _displayedJobs = new ObservableCollection<AssignedJob>();
    PaginationNumbers = new ObservableCollection<PaginationNumber>();
    Owners = new ObservableCollection<string>();
    ClientJobNames = new ObservableCollection<string>();
    Statuses = new ObservableCollection<string>();

    if (NetworkService.Instance.IsConnectedToInternet())
    {
        LoadJobs();
    }
    else
    {
        LoadJobsFromCache();
    }
}

        private void PopulateFilters()
        {
            var jobs = AppState.IsOnline ? _allJobs.AsEnumerable() : _allJobsOffline;

            var owners = jobs.Select(j => j.Owner).Where(o => !string.IsNullOrEmpty(o)).Distinct().OrderBy(o => o).ToList();
            var clientJobNames = jobs.Select(j => j.Title).Where(t => !string.IsNullOrEmpty(t)).Distinct().OrderBy(t => t).ToList();
            var statuses = jobs.Select(j => j.Status).Where(s => !string.IsNullOrEmpty(s)).Distinct().OrderBy(s => s).ToList();

            Application.Current.Dispatcher.Invoke(() =>
            {
                Owners.Clear();
                Owners.Add("All");
                foreach (var owner in owners) Owners.Add(owner);
                SelectedOwner = "All";

                ClientJobNames.Clear();
                ClientJobNames.Add("All");
                foreach (var name in clientJobNames) ClientJobNames.Add(name);
                SelectedClientJobName = "All";
                
                Statuses.Clear();
                Statuses.Add("All");
                foreach (var status in statuses) Statuses.Add(status);
                SelectedStatus = "All";

                OnPropertyChanged(nameof(Owners));
                OnPropertyChanged(nameof(ClientJobNames));
                OnPropertyChanged(nameof(Statuses));
            });
        }
        
        private void OnFilterButtonClick(object sender, RoutedEventArgs e) => FilterPopup.IsOpen = !FilterPopup.IsOpen;

        private void OnFilterChanged()
        {
            _currentPage = 1;
            if (AppState.IsOnline) UpdateJobsList();
            else UpdateJobsListOffline();
        }
        
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            _searchText = (sender as TextBox)?.Text;
            OnFilterChanged();
        }

        private async void LoadJobs()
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
                form.Add(new StringContent("19"), "id"); // Adjust ID if needed

                HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                // Log raw JSON response for debugging parsing issues
                try
                {
                    System.Diagnostics.Trace.WriteLine($"[Jobs] Raw response length: {json?.Length ?? 0}");
                    string dbgPathAll = System.IO.Path.Combine(System.AppContext.BaseDirectory, "app_debug.log");
                    System.IO.File.AppendAllText(dbgPathAll, $"[Jobs] Raw response length: {json?.Length ?? 0}" + System.Environment.NewLine);
                    string dbgPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "jobs_response.json");
                    System.IO.File.WriteAllText(dbgPath, json ?? "");
                }
                catch { }
                JobApiResponse jobApiResponse = null;
                try
                {
                    jobApiResponse = JsonConvert.DeserializeObject<JobApiResponse>(json);
                }
                catch (Exception desEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[Jobs] Deserialization error: {desEx.Message}");
                    try
                    {
                        string errPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "jobs_deserialize_error.log");
                        System.IO.File.AppendAllText(errPath, $"Deserialization exception: {desEx}" + System.Environment.NewLine + json + System.Environment.NewLine);
                    }
                    catch { }
                    throw; // rethrow to be caught by outer catch
                }

                _jobApiList = jobApiResponse?.data ?? new List<JobApi>();

                _allJobs = new ObservableCollection<AssignedJob>(
                    _jobApiList.Select(job => new AssignedJob
                    {
                        Company = job.company_title,
                        Title = job.title,
                        ETStatus = job.type,
                        Status = job.status,
                        Owner = job.owner_name,
                        Assets = job.divided_jobs?.Sum(dj => dj.assets?.Count ?? 0) ?? 0,
                        AssignedJobs = job.divided_jobs?.Count ?? 0
                    })
                );

                SaveJobsToCache(_allJobs);
            }

            PopulateFilters();
            UpdateJobsList();
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Failed to load jobs: {ex.Message}");
    }
}

private void SaveJobsToCache(ObservableCollection<AssignedJob> jobs)
{
    try
    {
        string jsonData = JsonConvert.SerializeObject(jobs);
        Properties.Settings.Default.CachedJobs = jsonData;
        Properties.Settings.Default.Save();
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Failed to save jobs to cache: {ex.Message}");
    }
}

        private void UpdateJobsList()
        {
            IEnumerable<AssignedJob> filteredJobs = _allJobs ?? new ObservableCollection<AssignedJob>();

            if (!string.IsNullOrEmpty(SelectedOwner) && SelectedOwner != "All")
                filteredJobs = filteredJobs.Where(j => j.Owner == SelectedOwner);

            if (!string.IsNullOrEmpty(SelectedClientJobName) && SelectedClientJobName != "All")
                filteredJobs = filteredJobs.Where(j => j.Title == SelectedClientJobName);
            
            if (!string.IsNullOrEmpty(SelectedStatus) && SelectedStatus != "All")
                filteredJobs = filteredJobs.Where(j => j.Status.Equals(SelectedStatus, StringComparison.OrdinalIgnoreCase));
            
            if (!string.IsNullOrEmpty(_searchText))
                filteredJobs = filteredJobs.Where(j => j.Title != null && j.Title.ToLower().Contains(_searchText.ToLower()));

            var paginatedJobs = filteredJobs.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
            Jobs = new ObservableCollection<AssignedJob>(paginatedJobs);
            UpdatePagination(filteredJobs.Count());
        }

       private void LoadJobsFromCache()
{
    string cachedData = Properties.Settings.Default.CachedJobs;
    if (!string.IsNullOrEmpty(cachedData))
    {
        try
        {
            var cachedJobs = JsonConvert.DeserializeObject<ObservableCollection<AssignedJob>>(cachedData);
            if (cachedJobs != null)
            {
                _allJobs = cachedJobs;
                PopulateFilters();
                UpdateJobsList();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load cached jobs: {ex.Message}");
        }
    }
}
        
        private void UpdateJobsListOffline()
        {
            IEnumerable<AssignedJob> filteredJobs = _allJobsOffline ?? new List<AssignedJob>();

            if (!string.IsNullOrEmpty(SelectedOwner) && SelectedOwner != "All")
                filteredJobs = filteredJobs.Where(j => j.Owner == SelectedOwner);

            if (!string.IsNullOrEmpty(SelectedClientJobName) && SelectedClientJobName != "All")
                filteredJobs = filteredJobs.Where(j => j.Title == SelectedClientJobName);

            if (!string.IsNullOrEmpty(SelectedStatus) && SelectedStatus != "All")
                filteredJobs = filteredJobs.Where(j => j.Status.Equals(SelectedStatus, StringComparison.OrdinalIgnoreCase));
            
            if (!string.IsNullOrEmpty(_searchText))
                filteredJobs = filteredJobs.Where(j => j.Title != null && j.Title.ToLower().Contains(_searchText.ToLower()));

            var paginatedJobs = filteredJobs.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
            Jobs = new ObservableCollection<AssignedJob>(paginatedJobs);
            UpdatePaginationOffline(filteredJobs.Count());
        }
        
        #region Pagination
        private void OnPageSizeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem item)
            {
                string contentValue = (item.Content as TextBlock)?.Text ?? item.Content?.ToString();

                if (int.TryParse(contentValue, out int newPageSize))
                {
                    _pageSize = newPageSize;
                    OnFilterChanged();
                }
            }
        }

        private void OnPreviousPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                if (AppState.IsOnline) UpdateJobsList();
                else UpdateJobsListOffline();
            }
        }

        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            var totalItems = AppState.IsOnline ? _allJobs.Count() : _allJobsOffline.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)_pageSize);
            if (_currentPage < totalPages)
            {
                _currentPage++;
                if (AppState.IsOnline) UpdateJobsList();
                else UpdateJobsListOffline();
            }
        }

        private void OnPageNumberClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PaginationNumber page)
            {
                _currentPage = page.Number;
                if (AppState.IsOnline) UpdateJobsList();
                else UpdateJobsListOffline();
            }
        }

        private void UpdatePagination(int totalItems)
        {
            var totalPages = (int)Math.Ceiling(totalItems / (double)_pageSize);
            _currentPage = Math.Max(1, Math.Min(_currentPage, totalPages == 0 ? 1 : totalPages));
            var startItem = totalItems > 0 ? ((_currentPage - 1) * _pageSize) + 1 : 0;
            var endItem = Math.Min(_currentPage * _pageSize, totalItems);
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
            OnPropertyChanged(nameof(PaginationNumbers));
            OnPropertyChanged(nameof(PaginationText));
        }

        private void UpdatePaginationOffline(int totalItems) => UpdatePagination(totalItems);
        #endregion

        #region UI Event Handlers
        private void JobsDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Ne rien faire sur double-clic pour éviter la navigation et le bug d'affichage
        }
        
        private void OnJobSelected(object sender, SelectionChangedEventArgs e)
        {
            if (JobsDataGrid.SelectedItem is AssignedJob selectedJob)
            {
                AssignedJobsPopupTitle.Text = $"Assigned Jobs for {selectedJob.Title}";
                var jobApi = _jobApiList.FirstOrDefault(j => j.title == selectedJob.Title && j.owner_name == selectedJob.Owner);
                if (jobApi != null && jobApi.divided_jobs != null && jobApi.divided_jobs.Any())
                {
                    AssignedJobsList.ItemsSource = jobApi.divided_jobs.Select(j => $"{j.title} - {j.status}").ToList();
                }
                else
                {
                    AssignedJobsList.ItemsSource = new List<string> { "No assigned jobs." };
                }
                AssignedJobsPopup.IsOpen = true;
            }
        }

        private void CloseAssignedJobsPopup_Click(object sender, RoutedEventArgs e) => AssignedJobsPopup.IsOpen = false;
        
        #endregion

        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}