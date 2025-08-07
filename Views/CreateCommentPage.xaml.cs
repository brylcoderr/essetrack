using System.Windows.Controls;
using System.Windows;
using Front_essetrack.payload.modelView;
using System.ComponentModel;
using System.Windows.Input;

namespace Front_essetrack.Views
{
    public partial class CreateCommentPage : Page, INotifyPropertyChanged
    {
        public AssetViewModel Asset { get; }
        public string BreadcrumbAssetDetails { get; }
        private string _commentTitle;
        private string _commentText;

        public event PropertyChangedEventHandler PropertyChanged;

        public string CommentTitle
        {
            get => _commentTitle;
            set { _commentTitle = value; OnPropertyChanged(nameof(CommentTitle)); }
        }

        public string CommentText
        {
            get => _commentText;
            set { _commentText = value; OnPropertyChanged(nameof(CommentText)); }
        }

        public CreateCommentPage(AssetViewModel asset)
        {
            InitializeComponent();
            Asset = asset;
            BreadcrumbAssetDetails = $"Asset Details: {Asset.EquipmentId}";
            DataContext = this;
        }

        private void CreateCommentButton_Click(object sender, RoutedEventArgs e)
        {
            // Logic to save the comment
            var newComment = new CommentViewModel
            {
                Title = this.CommentTitle,
                Text = this.CommentText,
                Author = "Current User", // Placeholder
                Date = System.DateTime.Now
            };

            // Add to the asset's comment list
            if (Asset.Comments == null)
            {
                Asset.Comments = new System.Collections.ObjectModel.ObservableCollection<CommentViewModel>();
            }
            Asset.Comments.Add(newComment);

            // Go back to details page
            GoToAssetDetails_Click(null, null);
        }

        private void CreateAndAddAnotherButton_Click(object sender, RoutedEventArgs e)
        {
             var newComment = new CommentViewModel
            {
                Title = this.CommentTitle,
                Text = this.CommentText,
                Author = "Current User",
                Date = System.DateTime.Now
            };
            if (Asset.Comments == null)
            {
                Asset.Comments = new System.Collections.ObjectModel.ObservableCollection<CommentViewModel>();
            }
            Asset.Comments.Add(newComment);
            
            // Clear fields for the next comment
            CommentTitle = string.Empty;
            CommentText = string.Empty;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            GoToAssetDetails_Click(null, null);
        }
        
        private void GoToAssetsPage_Click(object sender, MouseButtonEventArgs e)
        {
            NavigationService?.Navigate(new AssetsPage());
        }

        private void GoToAssetDetails_Click(object sender, MouseButtonEventArgs e)
        {
            // We need to pass the same asset back to the details page
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(new AssetPageDetails(Asset));
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
} 