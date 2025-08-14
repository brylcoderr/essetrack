using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using Front_essetrack.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using LiveCharts;
using LiveCharts.Wpf;
using System.Diagnostics.Metrics;
using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Linq;

namespace Front_essetrack.Views
{
    public partial class DashboardPage : Page, INotifyPropertyChanged
    {
        private readonly UserService _userService;
        public SeriesCollection TimeSpentData { get; set; }
        public ObservableCollection<TaskItem> Tasks { get; set; }
        public ObservableCollection<ClientStats> ClientStats { get; set; }
        public SeriesCollection JobStats { get; set; }
        public ObservableCollection<NewJobStats> NewJobStats { get; set; }
        public string[] MonthLabels { get; set; }
        public JobViewModel viewModel { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public DashboardPage()
        {
            InitializeComponent();
            this.DataContext = this;
            _userService = UserService.Instance;
            JobStats = new SeriesCollection
            {
                new PieSeries
                {
                    Title = "Completed job",
                    Values = new ChartValues<double> { 0 },
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#06B6D4")),
                    StrokeThickness = 0
                },
                new PieSeries
                {
                    Title = "Pending job",
                    Values = new ChartValues<double> { 0 },
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A855F7")),
                    StrokeThickness = 0
                },
                new PieSeries
                {
                    Title = "Canceled job",
                    Values = new ChartValues<double> { 0 },
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0")),
                    StrokeThickness = 0
                }
            };
            InitializeData();
            viewModel = new JobViewModel();
        }

        private void InitializeData()
        {
            // Initialize Month Labels
            MonthLabels = new[] { "J", "F", "M", "A", "M", "J", "J", "A", "S", "O", "N", "D" };

            // Initialize Time Spent Data
            TimeSpentData = new SeriesCollection
            {
                new ColumnSeries
                {
                    Values = new ChartValues<double> { 4, 2.8, 2, 2.5, 0.3, 0.3, 2.5, 1.8, 2.5, 0.3, 1.5, 2.8 },
                }
            };

            // Initialize Client Stats
            ClientStats = new ObservableCollection<ClientStats>
            {
                new ClientStats { Name = "Client A", Value = "42 Jobs" },
                new ClientStats { Name = "Client B", Value = "38 Jobs" },
                new ClientStats { Name = "Client C", Value = "24 Jobs" },
                new ClientStats { Name = "Client D", Value = "16 Jobs" }
            };

            // Initialize Job Stats for the donut chart
            JobStats = new SeriesCollection
            {
                new PieSeries
                {
                    Title = "Completed job",
                    Values = new ChartValues<double> { 0 },
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#06B6D4")),
                    StrokeThickness = 0
                },
                new PieSeries
                {
                    Title = "Pending job",
                    Values = new ChartValues<double> { 0 },
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A855F7")),
                    StrokeThickness = 0
                },
                new PieSeries
                {
                    Title = "Canceled job",
                    Values = new ChartValues<double> { 0 },
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0")),
                    StrokeThickness = 0
                }
            };

            // NewJobStats sera rempli dynamiquement après l'appel API
            NewJobStats = new ObservableCollection<NewJobStats>();
            countCompleteCancledJobs();
            jobPerClient();
        }
        // Propriétés dynamiques pour Overview
        private int _cancelledCount;
        public int CancelledCount { get => _cancelledCount; set { _cancelledCount = value; OnPropertyChanged(nameof(CancelledCount)); } }
        private int _inProgressCount;
        public int InProgressCount { get => _inProgressCount; set { _inProgressCount = value; OnPropertyChanged(nameof(InProgressCount)); } }
        private int _pendingCount;
        public int PendingCount { get => _pendingCount; set { _pendingCount = value; OnPropertyChanged(nameof(PendingCount)); } }
        private int _finishedCount;
        public int FinishedCount { get => _finishedCount; set { _finishedCount = value; OnPropertyChanged(nameof(FinishedCount)); } }
        private double _cancelledPercent;
        public double CancelledPercent { get => _cancelledPercent; set { _cancelledPercent = value; OnPropertyChanged(nameof(CancelledPercent)); } }
        private double _inProgressPercent;
        public double InProgressPercent { get => _inProgressPercent; set { _inProgressPercent = value; OnPropertyChanged(nameof(InProgressPercent)); } }
        private double _pendingPercent;
        public double PendingPercent { get => _pendingPercent; set { _pendingPercent = value; OnPropertyChanged(nameof(PendingPercent)); } }
        private double _finishedPercent;
        public double FinishedPercent { get => _finishedPercent; set { _finishedPercent = value; OnPropertyChanged(nameof(FinishedPercent)); } }
        // Propriétés dynamiques pour l'affichage Overview
        private string _cancelledText;
        public string CancelledText { get => _cancelledText; set { _cancelledText = value; OnPropertyChanged(nameof(CancelledText)); } }
        private string _inProgressText;
        public string InProgressText { get => _inProgressText; set { _inProgressText = value; OnPropertyChanged(nameof(InProgressText)); } }
        private string _pendingText;
        public string PendingText { get => _pendingText; set { _pendingText = value; OnPropertyChanged(nameof(PendingText)); } }
        private string _finishedText;
        public string FinishedText { get => _finishedText; set { _finishedText = value; OnPropertyChanged(nameof(FinishedText)); } }
        // Propriétés pour l'affichage du pourcentage dans la barre
        private string _cancelledPercentText;
        public string CancelledPercentText { get => _cancelledPercentText; set { _cancelledPercentText = value; OnPropertyChanged(nameof(CancelledPercentText)); } }
        private string _inProgressPercentText;
        public string InProgressPercentText { get => _inProgressPercentText; set { _inProgressPercentText = value; OnPropertyChanged(nameof(InProgressPercentText)); } }
        private string _pendingPercentText;
        public string PendingPercentText { get => _pendingPercentText; set { _pendingPercentText = value; OnPropertyChanged(nameof(PendingPercentText)); } }
        private string _finishedPercentText;
        public string FinishedPercentText { get => _finishedPercentText; set { _finishedPercentText = value; OnPropertyChanged(nameof(FinishedPercentText)); } }
        // Ajoute la propriété NewJobPercentText
        private string _newJobPercentText = "+0%";
        public string NewJobPercentText { get => _newJobPercentText; set { _newJobPercentText = value; OnPropertyChanged(nameof(NewJobPercentText)); } }
        public async void countCompleteCancledJobs()
        {
            if (NetworkService.Instance.IsConnectedToInternet())
            {
                try
                {
                    string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                    string token = Properties.Settings.Default.Token;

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

                            if (jobApiResponse.data == null || !jobApiResponse.data.Any())
                            {
                                MessageBox.Show($"No jobs found. Server message: {jobApiResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                                return;
                            }

                            int totalJobs = jobApiResponse.data.Count();
                            int finishedJobs = jobApiResponse.data.Where(j => j.status == "finished").Count();
                            int inProgressJobs = jobApiResponse.data.Where(j => j.status == "in-progress").Count();
                            int cancledJobs = jobApiResponse.data.Where(j => j.status == "cancled").Count();
                            int pendingJobs = jobApiResponse.data.Where(j => j.status == "pending").Count();
                            CancelledCount = cancledJobs;
                            InProgressCount = inProgressJobs;
                            PendingCount = pendingJobs;
                            FinishedCount = finishedJobs;
                            CancelledPercent = totalJobs > 0 ? (double)cancledJobs / totalJobs : 0;
                            InProgressPercent = totalJobs > 0 ? (double)inProgressJobs / totalJobs : 0;
                            PendingPercent = totalJobs > 0 ? (double)pendingJobs / totalJobs : 0;
                            FinishedPercent = totalJobs > 0 ? (double)finishedJobs / totalJobs : 0;
                            StringBuilder percentage = null;
                            foreach (var job in jobApiResponse.data)
                            {
                                if (job.divided_jobs.Count != 0)
                                {
                                    switch (job.status)
                                    {
                                        case "finished":
                                            percentage = new StringBuilder((finishedJobs * 100 / totalJobs).ToString());
                                            CancelledText = percentage.ToString();
                                            break;
                                        case "in-progress":
                                            percentage = new StringBuilder((inProgressJobs * 100 / totalJobs).ToString());
                                            InProgressText = percentage.ToString();
                                            break;
                                        default:
                                            percentage = new StringBuilder("0");
                                            break;
                                    }
                                }
                            }

                            // Dynamise le PieChart
                            JobStats = new SeriesCollection
                            {
                                new PieSeries
                                {
                                    Title = "Completed job",
                                    Values = new ChartValues<double> { finishedJobs },
                                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#06B6D4")),
                                    StrokeThickness = 0
                                },
                                new PieSeries
                                {
                                    Title = "In progress job",
                                    Values = new ChartValues<double> { inProgressJobs },
                                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22D3EE")),
                                    StrokeThickness = 0
                                },
                                new PieSeries
                                {
                                    Title = "Canceled job",
                                    Values = new ChartValues<double> { cancledJobs },
                                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0")),
                                    StrokeThickness = 0
                                }
                            };
                            OnPropertyChanged(nameof(JobStats));

                            var dataArray = jobApiResponse.data.ToArray();
                            Tasks = new ObservableCollection<TaskItem>();
                            OnPropertyChanged(nameof(Tasks));

                            // Define your color palette
                            var colors = new[] { "#EC4899", "#06B6D4", "#60A5FA", "#A855F7", "#FBBF24", "#10B981", "#F59E0B", "#EF4444" };
                            int colorIndex = 0;
                            int maxTasks = 5; // Set maximum number of tasks
                            int taskCount = 0;

                            // Loop through all jobs
                            foreach (var job in dataArray)
                            {
                                if (taskCount >= maxTasks) break; // Stop if we've reached the limit

                                // Check if divided_jobs exists and has items
                                if (job.divided_jobs != null && job.divided_jobs.Any())
                                {
                                    // Loop through each divided job
                                    foreach (var dividedJob in job.divided_jobs)
                                    {
                                        if (taskCount >= maxTasks) break; // Stop if we've reached the limit

                                        // Check if title is not null or empty
                                        if (!string.IsNullOrEmpty(dividedJob.title))
                                        {
                                            Tasks.Add(new TaskItem
                                            {
                                                Title = dividedJob.title,
                                                Color = colors[colorIndex % colors.Length] // Rotate through colors
                                            });

                                            colorIndex++; // Move to next color
                                            taskCount++; // Increment task counter
                                        }
                                    }
                                }
                            }

                            // Affectation dynamique des valeurs et pourcentages proportionnels
                            CancelledCount = cancledJobs;
                            InProgressCount = inProgressJobs;
                            PendingCount = pendingJobs;
                            FinishedCount = finishedJobs;
                            CancelledPercent = totalJobs > 0 ? (double)cancledJobs / totalJobs : 0;
                            InProgressPercent = totalJobs > 0 ? (double)inProgressJobs / totalJobs : 0;
                            PendingPercent = totalJobs > 0 ? (double)pendingJobs / totalJobs : 0;
                            FinishedPercent = totalJobs > 0 ? (double)finishedJobs / totalJobs : 0;
                            // Pourcentage affiché dans la barre
                            CancelledPercentText = (CancelledPercent * 100).ToString("0") + "%";
                            InProgressPercentText = (InProgressPercent * 100).ToString("0") + "%";
                            PendingPercentText = (PendingPercent * 100).ToString("0") + "%";
                            FinishedPercentText = (FinishedPercent * 100).ToString("0") + "%";

                            // DEBUG : Affiche le total de tous les jobs 'new' (pas de filtre user ni période)
                            var now = DateTime.Now;
                            var periods = new[]
                            {
                                new { Label = "Last Month", Date = now.AddMonths(-1) },
                                new { Label = "3 Months ago", Date = now.AddMonths(-3) },
                                new { Label = "6 Months ago", Date = now.AddMonths(-6) },
                                new { Label = "9 Months ago", Date = now.AddMonths(-9) },
                                new { Label = "A Year ago", Date = now.AddYears(-1) }
                            };
                            var newJobColors = new[] { "#60A5FA", "#F472B6", "#4ADE80", "#FBBF24", "#A855F7" };
                            NewJobStats.Clear();
                            int colorIdx = 0;
                            List<int> newJobCounts = new List<int>();
                            foreach (var period in periods)
                            {
                                int count = jobApiResponse.data
                                    .SelectMany(j => j.divided_jobs)
                                    .Count(j => j.status == "new");
                                newJobCounts.Add(count);
                                NewJobStats.Add(new NewJobStats
                                {
                                    Period = period.Label,
                                    Value = count.ToString(),
                                    Color = newJobColors[colorIdx % newJobColors.Length]
                                });
                                colorIdx++;
                            }
                            OnPropertyChanged(nameof(NewJobStats));

                            // Pourcentage dynamique : évolution entre le mois dernier et 3 mois avant
                            double percent = 0;
                            if (newJobCounts.Count >= 2 && newJobCounts[1] > 0)
                            {
                                percent = ((double)(newJobCounts[0] - newJobCounts[1]) / newJobCounts[1]) * 100.0;
                            }
                            else if (newJobCounts.Count >= 2 && newJobCounts[0] > 0)
                            {
                                percent = 100.0;
                            }
                            else
                            {
                                percent = 0;
                            }
                            // Met à jour le pourcentage dans le XAML (via une propriété)
                            NewJobPercentText = (percent >= 0 ? "+" : "") + percent.ToString("0.##") + "%";
                            OnPropertyChanged(nameof(NewJobPercentText));

                            // After processing the data, cache it
                            var dashboardStats = new DashboardStatsCache
                            {
                                TotalJobs = totalJobs,
                                FinishedJobs = finishedJobs,
                                InProgressJobs = inProgressJobs,
                                CanceledJobs = cancledJobs,
                                PendingJobs = pendingJobs,
                                Tasks = Tasks.ToList(),
                                CachedAt = DateTime.Now
                            };

                            // Save to cache
                            Properties.Settings.Default.CachedDashboardStats = JsonConvert.SerializeObject(dashboardStats);
                            Properties.Settings.Default.Save();

                            UpdateDashboardUI(dashboardStats);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load jobs: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                // Load from cache
                try
                {
                    var cachedStatsJson = Properties.Settings.Default.CachedDashboardStats;
                    if (!string.IsNullOrEmpty(cachedStatsJson))
                    {
                        var cachedStats = JsonConvert.DeserializeObject<DashboardStatsCache>(cachedStatsJson);
                        if (cachedStats != null)
                        {
                            UpdateDashboardUI(cachedStats);
                            MessageBox.Show($"Loaded dashboard stats from cache (cached at {cachedStats.CachedAt})", 
                                "Offline Mode", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No cached dashboard data available", 
                            "Offline Mode", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load cached dashboard data: {ex.Message}", 
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }


        public async void jobPerClient()
        {
            if (NetworkService.Instance.IsConnectedToInternet())
            {
                try
                {
                    string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                    string token = Properties.Settings.Default.Token;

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

                            if (jobApiResponse.data == null || !jobApiResponse.data.Any())
                            {
                                MessageBox.Show($"No jobs found. Server message: {jobApiResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                                return;
                            }
                            var dataArray = jobApiResponse.data.ToArray();


                            int maxTasks = 4;
                            int taskCount = 0;
                            Random random = new Random();
                            var usedIndices = new HashSet<int>();


                            while (taskCount < maxTasks && usedIndices.Count < dataArray.Length)
                            {
                                int index = random.Next(0, dataArray.Length);

                                if (usedIndices.Contains(index))
                                    continue; // Skip if already used

                                usedIndices.Add(index);
                                var job = dataArray[index];

                                switch (taskCount)
                                {
                                    case 0:
                                        viewModel.company_titleOne = job.company_title;
                                        viewModel.owner_nameOne = job.owner_name;
                                        break;
                                    case 1:
                                        viewModel.company_titleTwo = job.company_title;
                                        viewModel.owner_nameTwo = job.owner_name;
                                        break;
                                    case 2:
                                        viewModel.company_titleThree = job.company_title;
                                        viewModel.owner_nameThree = job.owner_name;
                                        break;
                                    case 3:
                                        viewModel.company_titleFour = job.company_title;
                                        viewModel.owner_nameFour = job.owner_name;
                                        break;
                                }

                                taskCount++;
                            }

                            // After processing data, cache it
                            var clientStats = new ClientStatsCache
                            {
                                Clients = new List<ClientJobInfo>
                                {
                                    new ClientJobInfo { CompanyTitle = viewModel.company_titleOne, OwnerName = viewModel.owner_nameOne },
                                    new ClientJobInfo { CompanyTitle = viewModel.company_titleTwo, OwnerName = viewModel.owner_nameTwo },
                                    new ClientJobInfo { CompanyTitle = viewModel.company_titleThree, OwnerName = viewModel.owner_nameThree },
                                    new ClientJobInfo { CompanyTitle = viewModel.company_titleFour, OwnerName = viewModel.owner_nameFour }
                                },
                                CachedAt = DateTime.Now
                            };

                            Properties.Settings.Default.CachedClientStats = JsonConvert.SerializeObject(clientStats);
                            Properties.Settings.Default.Save();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load jobs: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                try
                {
                    // Ensure viewModel is initialized
                    if (viewModel == null)
                    {
                        viewModel = new JobViewModel();
                    }

                    var cachedStatsJson = Properties.Settings.Default.CachedClientStats;
                    if (!string.IsNullOrEmpty(cachedStatsJson))
                    {
                        var cachedStats = JsonConvert.DeserializeObject<ClientStatsCache>(cachedStatsJson);
                        if (cachedStats != null && cachedStats.Clients != null && cachedStats.Clients.Any())
                        {
                            // Add null checks when accessing array elements
                            if (cachedStats.Clients.Count > 0)
                            {
                                viewModel.company_titleOne = cachedStats.Clients[0].CompanyTitle;
                                viewModel.owner_nameOne = cachedStats.Clients[0].OwnerName;
                            }
                            if (cachedStats.Clients.Count > 1)
                            {
                                viewModel.company_titleTwo = cachedStats.Clients[1].CompanyTitle;
                                viewModel.owner_nameTwo = cachedStats.Clients[1].OwnerName;
                            }
                            if (cachedStats.Clients.Count > 2)
                            {
                                viewModel.company_titleThree = cachedStats.Clients[2].CompanyTitle;
                                viewModel.owner_nameThree = cachedStats.Clients[2].OwnerName;
                            }
                            if (cachedStats.Clients.Count > 3)
                            {
                                viewModel.company_titleFour = cachedStats.Clients[3].CompanyTitle;
                                viewModel.owner_nameFour = cachedStats.Clients[3].OwnerName;
                            }

                            MessageBox.Show($"Loaded client stats from cache (cached at {cachedStats.CachedAt})", 
                                "Offline Mode", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No cached client data available", 
                            "Offline Mode", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load cached client data: {ex.Message}", 
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UpdateDashboardUI(DashboardStatsCache stats)
        {
            // Update counts
            CancelledCount = stats.CanceledJobs;
            InProgressCount = stats.InProgressJobs;
            PendingCount = stats.PendingJobs;
            FinishedCount = stats.FinishedJobs;

            // Update percentages
            double totalJobs = stats.TotalJobs;
            CancelledPercent = totalJobs > 0 ? stats.CanceledJobs / totalJobs : 0;
            InProgressPercent = totalJobs > 0 ? stats.InProgressJobs / totalJobs : 0;
            PendingPercent = totalJobs > 0 ? stats.PendingJobs / totalJobs : 0;
            FinishedPercent = totalJobs > 0 ? stats.FinishedJobs / totalJobs : 0;

            // Update percentage texts
            CancelledPercentText = (CancelledPercent * 100).ToString("0") + "%";
            InProgressPercentText = (InProgressPercent * 100).ToString("0") + "%";
            PendingPercentText = (PendingPercent * 100).ToString("0") + "%";
            FinishedPercentText = (FinishedPercent * 100).ToString("0") + "%";

            // Update pie chart
            JobStats = new SeriesCollection
            {
                new PieSeries
                {
                    Title = "Completed job",
                    Values = new ChartValues<double> { stats.FinishedJobs },
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#06B6D4")),
                    StrokeThickness = 0
                },
                new PieSeries
                {
                    Title = "In progress job",
                    Values = new ChartValues<double> { stats.InProgressJobs },
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22D3EE")),
                    StrokeThickness = 0
                },
                new PieSeries
                {
                    Title = "Canceled job",
                    Values = new ChartValues<double> { stats.CanceledJobs },
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0")),
                    StrokeThickness = 0
                }
            };
            OnPropertyChanged(nameof(JobStats));

            // Update tasks
            Tasks = new ObservableCollection<TaskItem>(stats.Tasks);
            OnPropertyChanged(nameof(Tasks));
        }
    }


    public class TaskItem
    {
        public string Title { get; set; }
        public string Color { get; set; }
    }

    public class ClientStats
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public class NewJobStats
    {
        public string Period { get; set; }
        public string Value { get; set; }
        public string Color { get; set; }
    }
    public class JobViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _company_titleOne;
        public string company_titleOne
        {
            get => _company_titleOne;
            set { _company_titleOne = value; OnPropertyChanged(nameof(company_titleOne)); }
        }

        private string _owner_nameOne;
        public string owner_nameOne
        {
            get => _owner_nameOne;
            set { _owner_nameOne = value; OnPropertyChanged(nameof(owner_nameOne)); }
        }

        private string _company_titleTwo;
        public string company_titleTwo
        {
            get => _company_titleTwo;
            set { _company_titleTwo = value; OnPropertyChanged(nameof(company_titleTwo)); }
        }

        private string _owner_nameTwo;
        public string owner_nameTwo
        {
            get => _owner_nameTwo;
            set { _owner_nameTwo = value; OnPropertyChanged(nameof(owner_nameTwo)); }
        }

        private string _company_titleThree;
        public string company_titleThree
        {
            get => _company_titleThree;
            set { _company_titleThree = value; OnPropertyChanged(nameof(company_titleThree)); }
        }

        private string _owner_nameThree;
        public string owner_nameThree
        {
            get => _owner_nameThree;
            set { _owner_nameThree = value; OnPropertyChanged(nameof(owner_nameThree)); }
        }

        private string _company_titleFour;
        public string company_titleFour
        {
            get => _company_titleFour;
            set { _company_titleFour = value; OnPropertyChanged(nameof(company_titleFour)); }
        }

        private string _owner_nameFour;
        public string owner_nameFour
        {
            get => _owner_nameFour;
            set { _owner_nameFour = value; OnPropertyChanged(nameof(owner_nameFour)); }
        }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // Add these classes at the top level of your file
    public class DashboardStatsCache
    {
        public int TotalJobs { get; set; }
        public int FinishedJobs { get; set; }
        public int InProgressJobs { get; set; }
        public int CanceledJobs { get; set; }
        public int PendingJobs { get; set; }
        public List<TaskItem> Tasks { get; set; }
        public DateTime CachedAt { get; set; }
    }

    public class ClientStatsCache
    {
        public List<ClientJobInfo> Clients { get; set; }
        public DateTime CachedAt { get; set; }
    }

    public class ClientJobInfo
    {
        public string CompanyTitle { get; set; }
        public string OwnerName { get; set; }
    }

    public class NewJobStatsCache
    {
        public List<NewJobStats> Stats { get; set; }
        public string PercentText { get; set; }
        public DateTime CachedAt { get; set; }
    }
}