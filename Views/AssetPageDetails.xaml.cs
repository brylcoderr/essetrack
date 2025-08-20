using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Front_essetrack.payload.modelView;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using Front_essetrack.payload;
using Front_essetrack.Services;
using Front_essetrack.payload.api;

namespace Front_essetrack.Views
{
    /// <summary>
    /// Interaction logic for AssetPageDetails.xaml
    /// </summary>
    public partial class AssetPageDetails : Page
    {
        public AssetViewModel Asset { get; set; }
        private ObservableCollection<AssetFileViewModel> _allFiles;
        private ObservableCollection<ReportViewModel> _allReports = new ObservableCollection<ReportViewModel>();
        private ObservableCollection<NcrViewXML> _allNcrs = new ObservableCollection<NcrViewXML>();
        private ObservableCollection<CommentViewModel> _allComments;
        private AssignedJobViewModel _fromAssignedJob;
        Dictionary<int, string> assetIdToEquipmentIdMap = new Dictionary<int, string>();
        public ObservableCollection<ReportViewModel> Reports { get; set; } = new ObservableCollection<ReportViewModel>();
        public ObservableCollection<NcrViewXML> Ncrs { get; set; } = new ObservableCollection<NcrViewXML>();
        public ObservableCollection<CommentViewModel> Comments { get; set; } = new ObservableCollection<CommentViewModel>();
        public bool FromAssignedJobs { get; set; } = false;

        public AssetPageDetails(AssetViewModel asset, bool fromAssignedJobs = false, AssignedJobViewModel fromAssignedJob = null)
        {
            InitializeComponent();
            Asset = asset ?? throw new ArgumentNullException(nameof(asset));
            FromAssignedJobs = fromAssignedJobs;
            _fromAssignedJob = fromAssignedJob;
            if (Asset.AssetFiles == null)
                Asset.AssetFiles = new ObservableCollection<AssetFileViewModel>();
            if (Asset.Comments == null)
                Asset.Comments = new ObservableCollection<CommentViewModel>();

            _allFiles = new ObservableCollection<AssetFileViewModel>(Asset.AssetFiles);
            _allComments = new ObservableCollection<CommentViewModel>(Asset.Comments);
            Comments = new ObservableCollection<CommentViewModel>(Asset.Comments);

            DataContext = this;

            PopulateAssetDetails();

            AssetFilesDataGrid.ItemsSource = Asset.AssetFiles;
            CommentsDataGrid.ItemsSource = Comments;

            UpdateAssetFilesEmptyState();
            UpdateReportsEmptyState();
            UpdateNcrsEmptyState();
            UpdateCommentsEmptyState();
            _ = LoadReportsAndNcrs();
        }

        private async Task LoadReportsAndNcrs()
        {
            string apiUrl = "https://app.essetrack.com/report/apis/index.php";
            string token = Properties.Settings.Default.Token;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    // ✅ 1. Fetch Reports for this Asset
                    using (var reportForm = new MultipartFormDataContent())
                    {
                        reportForm.Add(new StringContent("getReportsforAssetID"), "action");
                        reportForm.Add(new StringContent(Asset.Id.ToString()), "asset_id");

                        HttpResponseMessage reportResponse = await client.PostAsync(apiUrl, reportForm);
                        string reportJson = await reportResponse.Content.ReadAsStringAsync();

                        // Debug log
                        // MessageBox.Show($"Raw Report JSON: {reportJson}", "Debug", MessageBoxButton.OK, MessageBoxImage.Information);

                        Reports.Clear();
                        _allReports.Clear();

                        try
                        {
                            var reportsApi = JsonConvert.DeserializeObject<ReportResponse>(reportJson);

                            if (reportsApi?.data != null && reportsApi.data.Any())
                            {
                                // ✅ 2. For each report, fetch detailed information using its token
                                foreach (var reportApi in reportsApi.data)
                                {
                                    if (!string.IsNullOrEmpty(reportApi.token))
                                    {
                                        try
                                        {
                                            // Fetch detailed report info using the token
                                            var reportDetails = await GetReportDetailsByToken(client, apiUrl, reportApi.token);
                                            
                                            if (reportDetails != null)
                                            {
                                                var reportViewModel = new ReportViewModel
                                                {
                                                    Status = reportApi.status ?? "NEW", // Use status from original report list
                                                    Job = reportDetails.company_job?.id.ToString(),
                                                    AssignedJob = reportDetails.divided_company_job?.id.ToString() ?? reportApi.divided_company_job_id?.ToString() ?? "July 23 - 01 - Khalel Dawod",
                                                    Inspector = reportDetails.inspector?.username ,
                                                    Technical = reportDetails.technical?.username ,
                                                    CadDesigner = reportDetails.owner?.id?.ToString() ?? reportApi.owner_id?.ToString() ?? "-",
                                                    Template = Asset.CRN
                                                };
                                                
                                                Reports.Add(reportViewModel);
                                                _allReports.Add(reportViewModel);
                                            }
                                        }
                                        catch (Exception detailEx)
                                        {
                                            // If fetching details fails, create a basic report with available info
                                            MessageBox.Show($"Failed to fetch details for report {reportApi.token}: {detailEx.Message}", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                                            
                                            var basicReportViewModel = new ReportViewModel
                                            {
                                                Status = reportApi.status ?? "NEW",
                                                Job = reportApi.company_job_id.ToString() ?? "July 23 - Khalel Dawod",
                                                AssignedJob = reportApi.divided_company_job_id?.ToString() ?? "July 23 - 01 - Khalel Dawod",
                                                Inspector = reportApi.inspector_id.ToString() ?? "Tony Stark",
                                                Technical = reportApi.technical_id.ToString() ?? "John Wick",
                                                CadDesigner = reportApi.owner_id?.ToString() ?? "-",
                                                Template = reportApi.token ?? "ve-ut-vi-crl"
                                            };
                                            
                                            Reports.Add(basicReportViewModel);
                                            _allReports.Add(basicReportViewModel);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // ✅ No reports found
                                MessageBox.Show("No reports found for this asset.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                        catch (Exception parseEx)
                        {
                            MessageBox.Show($"Failed to parse reports JSON: {parseEx.Message}", "Parse Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }

                    UpdateReportsEmptyState();

                    // ✅ 3. Fetch NCRs
                    using (var ncrForm = new MultipartFormDataContent())
                    {
                        ncrForm.Add(new StringContent("getNCRs"), "action");

                        HttpResponseMessage ncrResponse = await client.PostAsync(apiUrl, ncrForm);
                        string ncrJson = await ncrResponse.Content.ReadAsStringAsync();

                        MessageBox.Show($"Raw NCR JSON: {ncrJson}", "Debug", MessageBoxButton.OK, MessageBoxImage.Information);

                        try
                        {
                            var ncrApi = JsonConvert.DeserializeObject<NcrApiResponse>(ncrJson);

                            Ncrs.Clear();
                            _allNcrs.Clear();

                            if (ncrApi?.data != null)
                            {
                                var filteredNcrs = ncrApi.data
                                    .Where(n => n.asset_id == Asset.Id)
                                    .ToList();

                                if (filteredNcrs.Any())
                                {
                                    var mappedNcrs = filteredNcrs.Select(iter =>
                                    {
                                        string equipmentId = "";
                                        if (iter.company_asset_id.HasValue && assetIdToEquipmentIdMap.ContainsKey(iter.company_asset_id.Value))
                                        {
                                            equipmentId = assetIdToEquipmentIdMap[iter.company_asset_id.Value];
                                        }
                                        else
                                        {
                                            equipmentId = iter.company_asset_id?.ToString() ?? "";
                                        }

                                        return new NcrViewXML
                                        {
                                            company_asset_id = iter.company_asset_id,
                                            asset_equipment_id = equipmentId,
                                            title = iter.title,
                                            creation_date = iter.creation_date.ToString("yyyy-MM-dd"),
                                            note = iter.note,
                                            image = iter.image,
                                            status = iter.status
                                        };
                                    }).ToList();

                                    foreach (var vm in mappedNcrs)
                                    {
                                        Ncrs.Add(vm);
                                        _allNcrs.Add(vm);
                                    }

                                    UpdateNcrsEmptyState();
                                }
                                else
                                {
                                    MessageBox.Show("No NCRs found for this asset.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                                }
                            }
                        }
                        catch (Exception parseEx)
                        {
                            MessageBox.Show($"Failed to parse NCRs JSON: {parseEx.Message}", "Parse Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load reports/NCRs: {ex.Message}\nStack Trace: {ex.StackTrace}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ✅ Helper method to fetch report details by token
        private async Task<CompanyAssetRepReport> GetReportDetailsByToken(HttpClient client, string apiUrl, string reportToken)
        {
            using (var detailForm = new MultipartFormDataContent())
            {
                detailForm.Add(new StringContent("getCompanyAssetDetails"), "action");
                detailForm.Add(new StringContent(reportToken), "token");

                HttpResponseMessage detailResponse = await client.PostAsync(apiUrl, detailForm);
                string detailJson = await detailResponse.Content.ReadAsStringAsync();

                // Debug log for detail response
                 MessageBox.Show($"Raw Detail JSON for token {reportToken}: {detailJson}", "Debug", MessageBoxButton.OK, MessageBoxImage.Information);

                if (detailResponse.IsSuccessStatusCode && !string.IsNullOrEmpty(detailJson))
                {
                    try
                    {
                        var detailResponse_obj = JsonConvert.DeserializeObject<ReportDetailResponse>(detailJson);
                        if (detailResponse_obj?.status == 1 && detailResponse_obj?.data?.company_asset_rep_report != null)
                        {
                            string rep_details_json = JsonConvert.SerializeObject(detailResponse_obj.data.company_asset_rep_report);
                            var reportDetails = JsonConvert.DeserializeObject<CompanyAssetRepReport>(rep_details_json);
                            return reportDetails;
                            
                        }
                        else
                        {
                            throw new Exception($"API returned unsuccessful status or no data: {detailResponse_obj?.message}");
                        }
                    }
                    catch (Exception parseEx)
                    {
                        throw new Exception($"Failed to parse detail JSON: {parseEx.Message}");
                    }
                }
                else
                {
                    throw new Exception($"API call failed with status: {detailResponse.StatusCode}");
                }
            }
        }

        private void PopulateAssetDetails()
        {
            LabelsPanel.Children.Clear();
            ValuesPanel.Children.Clear();

            if (Asset == null) return;

            var properties = typeof(AssetViewModel).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                if (prop.Name == nameof(Asset.AssetFiles) || prop.Name == nameof(Asset.Comments))
                {
                    continue;
                }

                string labelText = FormatLabel(prop.Name);
                var value = prop.GetValue(Asset);
                string valueText = "";

                if (value is DateOnly date)
                {
                    valueText = date.ToString("yyyy-MM-dd");
                }
                else
                {
                    valueText = value?.ToString() ?? "N/A";
                }

                var label = new TextBlock
                {
                    Text = labelText,
                    Style = (Style)FindResource("LabelStyle"),
                    Margin = new Thickness(0, 0, 0, 18)
                };

                var valueLabel = new TextBlock
                {
                    Text = valueText,
                    Style = (Style)FindResource("ValueStyle"),
                    Margin = new Thickness(0, 0, 0, 18)
                };

                LabelsPanel.Children.Add(label);
                ValuesPanel.Children.Add(valueLabel);
            }
        }

        private string FormatLabel(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return string.Empty;

            string spacedName = Regex.Replace(propertyName, "(\\B[A-Z])", " $1");
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(spacedName.Replace("_", " "));
        }

        private void AddImageFileButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Title = "Select Image or File";
            dialog.Filter = "All Files|*.*|Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            dialog.Multiselect = false;
            if (dialog.ShowDialog() == true)
            {
                var filePath = dialog.FileName;
                var fileName = System.IO.Path.GetFileName(filePath);
                var fileType = System.IO.Path.GetExtension(filePath)?.TrimStart('.').ToUpper();
                string imagePreview = null;
                if (fileType == "JPG" || fileType == "JPEG" || fileType == "PNG" || fileType == "BMP" || fileType == "GIF")
                    imagePreview = filePath;
                else
                    imagePreview = "🗎";
                Asset.AssetFiles.Add(new AssetFileViewModel
                {
                    Title = fileName,
                    Type = fileType,
                    Image = imagePreview
                });
            }
            UpdateAssetFilesEmptyState();
        }

        private void DeleteImageFileButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is AssetFileViewModel file)
            {
                Asset.AssetFiles.Remove(file);
                UpdateAssetFilesEmptyState();
            }
        }

        private void EditImageFileButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is AssetFileViewModel file)
            {
                var editPage = new AssetFileEditPage(Asset, file, -1, _fromAssignedJob);
                NavigationService?.Navigate(editPage);
            }
        }

        private void UpdateAssetFilesEmptyState()
        {
            AssetFilesEmptyState.Visibility = Asset.AssetFiles.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            AssetFilesDataGrid.Visibility = Asset.AssetFiles.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        }

        private void UpdateReportsEmptyState()
        {
            ReportsEmptyState.Visibility = Reports.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            ReportsDataGrid.Visibility = Reports.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        }
        private void UpdateNcrsEmptyState()
        {
            NcrsEmptyState.Visibility = Ncrs.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            NcrsDataGrid.Visibility = Ncrs.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ReportsSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var text = ReportsSearchBox.Text?.ToLower() ?? "";
            Reports.Clear();
            foreach (var report in _allReports.Where(r =>
                (r.Title?.ToLower().Contains(text) ?? false) ||
                (r.GetType().ToString()?.ToLower().Contains(text) ?? false)))
            {
                Reports.Add(report);
            }
            UpdateReportsEmptyState();
        }

        private void AssetFilesSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var text = AssetFilesSearchBox.Text?.ToLower() ?? "";
            Asset.AssetFiles.Clear();
            foreach (var file in _allFiles.Where(f =>
                (f.Title?.ToLower().Contains(text) ?? false) ||
                (f.Type?.ToLower().Contains(text) ?? false)))
            {
                Asset.AssetFiles.Add(file);
            }
            UpdateAssetFilesEmptyState();
        }

        private void AssetsLink_Click(object sender, MouseButtonEventArgs e)
        {
            var assetsPage = new AssetsPage();
            NavigationService?.Navigate(assetsPage);
        }

        private void EditAssetFile_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is AssetFileViewModel file)
            {
                int index = Asset.AssetFiles.IndexOf(file);
                var editPage = new AssetFileEditPage(Asset, file, index);
                NavigationService?.Navigate(editPage);
            }
        }

        private void DeleteAssetFile_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is AssetFileViewModel file)
            {
                Asset.AssetFiles.Remove(file);
                UpdateAssetFilesEmptyState();
            }
        }

        private void AddCommentButton_Click(object sender, RoutedEventArgs e)
        {
            var createCommentPage = new CreateCommentPage(Asset);
            NavigationService?.Navigate(createCommentPage);
        }

        private void CommentsSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var text = CommentsSearchBox.Text?.ToLower() ?? "";
            Comments.Clear();
            foreach (var comment in _allComments.Where(c =>
                (c.Title?.ToLower().Contains(text) ?? false) ||
                (c.Text?.ToLower().Contains(text) ?? false) ||
                (c.Author?.ToLower().Contains(text) ?? false)))
            {
                Comments.Add(comment);
            }
            UpdateCommentsEmptyState();
        }

        private void UpdateCommentsEmptyState()
        {
            CommentsEmptyState.Visibility = Comments.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            CommentsDataGrid.Visibility = Comments.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        }

        private void CreateNcr_Click(object sender, RoutedEventArgs e)
        {
            var createNcrPage = new CreateAssetNcrPage(Asset);
            NavigationService?.Navigate(createNcrPage);
        }

        private void BackToAssignedJobs_Click(object sender, RoutedEventArgs e)
        {
            if (_fromAssignedJob != null)
            {
                NavigationService?.Navigate(new AssignedJobDetailsPage(_fromAssignedJob));
            }
            else
            {
                NavigationService?.Navigate(new AssignedJobsPage());
            }
        }

        private void ViewNcr_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is NcrApiData ncr)
            {
                MessageBox.Show($"Viewing NCR with ID: {ncr.Id}", "NCR Details", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    // ✅ Classes to handle the detail response based on actual API structure
    public class ReportDetailResponse
    {
        public int status { get; set; }
        public string message { get; set; }
        public ReportDetailData data { get; set; }
    }

    public class ReportDetailData
    {
        public CompanyAssetRepReport company_asset_rep_report { get; set; }
    }

    public class CompanyAssetRepReport
    {
        public int id { get; set; }
        public CompanyAssets company_assets { get; set; }
        public RepReports rep_reports { get; set; }
        public Inspector inspector { get; set; }
        public Technical technical { get; set; }
        public CompanyJob company_job { get; set; }
        public DividedCompanyJob divided_company_job { get; set; }
        public Owner owner { get; set; }
    }

    public class CompanyAssets
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class RepReports
    {
        public int report_id { get; set; }
    }

    public class Inspector
    {
        public int id { get; set; }
        public string username { get; set; }
    }

    public class Technical
    {
        public int id { get; set; }
        public string username { get; set; }
    }

    public class CompanyJob
    {
        public int id { get; set; }
    }

    public class DividedCompanyJob
    {
        public int id { get; set; }
    }

    public class Owner
    {
        public int? id { get; set; }
    }
}