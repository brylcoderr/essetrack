using System;
using System.Windows;
using System.Windows.Controls;
using Front_essetrack.Models;
using Front_essetrack.Services;

namespace Front_essetrack.Views.Shared
{
    public partial class SearchResultsPopup : UserControl
    {
        private readonly SearchService _searchService;
        public event Action? ClosePopupRequested;

        public SearchResultsPopup()
        {
            InitializeComponent();
            _searchService = SearchService.Instance;
            DataContext = new SearchResults();
        }

        public async void UpdateSearchResults(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                DataContext = new SearchResults();
                return;
            }

            try
            {
                var results = await _searchService.SearchAsync(searchText);
                DataContext = results;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur lors de la recherche : {ex.Message}");
                DataContext = new SearchResults();
            }
        }

        private void OnAssetClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Asset asset)
            {
                TryNavigateToPage(typeof(AssetsPage));
                ClosePopupRequested?.Invoke();
            }
        }

        private void OnDistrictClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is District district)
            {
                TryNavigateToPage(typeof(DistrictsPage));
                ClosePopupRequested?.Invoke();
            }
        }

        private void OnAreaClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Area area)
            {
                TryNavigateToPage(typeof(AreaPage));
                ClosePopupRequested?.Invoke();
            }
        }

        private void OnSurfaceClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Surface surface)
            {
                TryNavigateToPage(typeof(SurfacesPage));
                ClosePopupRequested?.Invoke();
            }
        }

        private void OnJobClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Job job)
            {
                TryNavigateToPage(typeof(JobsPage));
                ClosePopupRequested?.Invoke();
            }
        }

        private void OnClientClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Client client)
            {
                TryNavigateToPage(typeof(ClientPage));
                ClosePopupRequested?.Invoke();
            }
        }

        private void TryNavigateToPage(Type pageType)
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null && mainWindow.Content is MainLayout mainLayout)
            {
                var page = Activator.CreateInstance(pageType) as Page;
                if (page != null)
                    mainLayout.NavigateTo(page);
            }
        }
    }
} 