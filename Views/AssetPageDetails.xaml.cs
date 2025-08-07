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
        private ObservableCollection<CommentViewModel> _allComments;
        private AssignedJobViewModel _fromAssignedJob;

        public ObservableCollection<ReportViewModel> Reports { get; set; } = new ObservableCollection<ReportViewModel>();
        public ObservableCollection<CommentViewModel> Comments { get; set; } = new ObservableCollection<CommentViewModel>();
        public bool FromAssignedJobs { get; set; } = false;

        public AssetPageDetails(AssetViewModel asset, bool fromAssignedJobs = false, AssignedJobViewModel fromAssignedJob = null)
        {
            InitializeComponent();
            Asset = asset;
            FromAssignedJobs = fromAssignedJobs;
            _fromAssignedJob = fromAssignedJob;
            if (Asset.AssetFiles == null)
                Asset.AssetFiles = new ObservableCollection<AssetFileViewModel>();
            if (Asset.Comments == null)
                Asset.Comments = new ObservableCollection<CommentViewModel>();

            _allFiles = new ObservableCollection<AssetFileViewModel>(Asset.AssetFiles);
            _allComments = new ObservableCollection<CommentViewModel>(Asset.Comments);
            Comments = new ObservableCollection<CommentViewModel>(Asset.Comments);

            DataContext = this; // Set DataContext to the page itself
            
            PopulateAssetDetails();

            AssetFilesDataGrid.ItemsSource = Asset.AssetFiles;
            CommentsDataGrid.ItemsSource = Comments;

            UpdateAssetFilesEmptyState();
            UpdateReportsEmptyState();
            UpdateCommentsEmptyState();
        }

        private void PopulateAssetDetails()
        {
            LabelsPanel.Children.Clear();
            ValuesPanel.Children.Clear();

            if (Asset == null) return;

            var properties = typeof(AssetViewModel).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                // Ignore collections as they are displayed in other sections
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

            // Add a space before each uppercase letter, then convert to title case.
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
                // Si c'est une image, on peut afficher le chemin, sinon une icône générique
                if (fileType == "JPG" || fileType == "JPEG" || fileType == "PNG" || fileType == "BMP" || fileType == "GIF")
                    imagePreview = filePath;
                else
                    imagePreview = "🗎"; // Icône générique ou chemin vers une icône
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

        private void ReportsSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var text = ReportsSearchBox.Text?.ToLower() ?? "";
            Reports.Clear();
            foreach (var report in _allReports.Where(r =>
                (r.Title?.ToLower().Contains(text) ?? false) ||
                (r.GetType().ToString()?.ToLower().Contains(text) ?? false))) // Simple search on Title and Type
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
    }
}
