using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using Front_essetrack.Services;

namespace Front_essetrack.Views
{
    /// <summary>
    /// Logique d'interaction pour NcrPage.xaml
    /// </summary>
    public partial class NcrPage : Page, INotifyPropertyChanged
    {
        private NcrViewModel _ncrViewModel;
        public NcrViewModel NcrViewModel
        {
            get { return _ncrViewModel; }
            set
            {
                _ncrViewModel = value;
                OnPropertyChanged(nameof(NcrViewModel));
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get { return _isLoading; }
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }

        private Grid PopupContainer;
        private List<NcrViewXML> allNcrs;

        private int _currentPage = 1;
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged(nameof(CurrentPage));
                RefreshGrid();
            }
        }

        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set
            {
                _pageSize = value;
                OnPropertyChanged(nameof(PageSize));
                CurrentPage = 1; 
                RefreshGrid();
            }
        }

        private int _totalItems;
        public int TotalItems
        {
            get => _totalItems;
            set
            {
                _totalItems = value;
                OnPropertyChanged(nameof(TotalItems));
            }
        }

        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

        private string _paginationSummary;
        public string PaginationSummary
        {
            get => _paginationSummary;
            set
            {
                _paginationSummary = value;
                OnPropertyChanged(nameof(PaginationSummary));
            }
        }

        private bool _canGoToPreviousPage;
        public bool CanGoToPreviousPage
        {
            get => _canGoToPreviousPage;
            set
            {
                _canGoToPreviousPage = value;
                OnPropertyChanged(nameof(CanGoToPreviousPage));
            }
        }

        private bool _canGoToNextPage;
        public bool CanGoToNextPage
        {
            get => _canGoToNextPage;
            set
            {
                _canGoToNextPage = value;
                OnPropertyChanged(nameof(CanGoToNextPage));
            }
        }

        public ObservableCollection<PaginationNumber> PaginationNumbers { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public NcrPage()
        {
            InitializeComponent();
            NcrViewModel = new NcrViewModel();
            PaginationNumbers = new ObservableCollection<PaginationNumber>();
            DataContext = this;

            LoadNcrsAsync();
        }

        private async void LoadNcrsAsync()
        {
            try
            {
                if (NetworkService.Instance.IsConnectedToInternet())
                {
                    await LoadNcrsFromServer();
                    
                    // After loading from server, check if there are pending offline NCRs
                    await SyncPendingOfflineNcrs();
                }
                else
                {
                    LoadNcrsFromCache();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadNcrsAsync] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"Failed to load data: {ex.Message}");
                
                // Fallback to cache if server load fails
                LoadNcrsFromCache();
            }
        }

       private async Task LoadNcrsFromServer()
{
    IsLoading = true;

    string apiUrl = "https://app.essetrack.com/report/apis/index.php";
    string token = Properties.Settings.Default.Token;

    try
    {
        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // First, get all assets to create mapping
            Dictionary<int, string> assetIdToEquipmentIdMap = new Dictionary<int, string>();
            
            using (var assetForm = new MultipartFormDataContent())
            {
                assetForm.Add(new StringContent("getAllAssetsbyCompanyID"), "action");
                HttpResponseMessage assetResponse = await client.PostAsync(apiUrl, assetForm);
                
                if (assetResponse.IsSuccessStatusCode)
                {
                    string assetJson = await assetResponse.Content.ReadAsStringAsync();
                    var assetApiResponse = JsonConvert.DeserializeObject<AssetResponse>(assetJson);
                    
                    if (assetApiResponse?.data != null)
                    {
                        foreach (var asset in assetApiResponse.data)
                        {
                            assetIdToEquipmentIdMap[asset.id.Value] = asset?.equipment_id;

                        }
                    }
                }
            }

            // Now get NCRs
            using (var form = new MultipartFormDataContent())
            {
                form.Add(new StringContent("getNCRs"), "action");

                HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                if (json.Trim().Equals("No Data Found", StringComparison.OrdinalIgnoreCase))
                {
                    allNcrs = new List<NcrViewXML>();
                    RefreshGrid();
                    return;
                }

                NcrApiResponse apiResponse = null;
                try
                {
                    apiResponse = JsonConvert.DeserializeObject<NcrApiResponse>(json);
                }
                catch (JsonException)
                {
                    allNcrs = new List<NcrViewXML>();
                    RefreshGrid();
                    return;
                }

                if (apiResponse?.data == null || !apiResponse.data.Any())
                {
                    allNcrs = new List<NcrViewXML>();
                    RefreshGrid();
                    return;
                }

                allNcrs = apiResponse.data.Select(iter => {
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

                // Save to cache
                SaveNcrsToCache(allNcrs);
                RefreshGrid();
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[LoadNcrsFromServer] Exception: {ex}");
        throw;
    }
    finally
    {
        IsLoading = false;
    }
}

        private async Task SyncPendingOfflineNcrs()
{
    try
    {
        string cachedNcrsAdded = Properties.Settings.Default.CachedNcrsAdded;
        if (string.IsNullOrEmpty(cachedNcrsAdded))
            return;

        var pendingNcrs = JsonConvert.DeserializeObject<List<Ncr>>(cachedNcrsAdded);
        if (pendingNcrs == null || !pendingNcrs.Any())
            return;

        foreach (var pendingNcr in pendingNcrs)
        {
            bool exists = allNcrs.Any(n => 
                n.title?.Equals(pendingNcr.Title, StringComparison.OrdinalIgnoreCase) == true);
            
            if (!exists)
            {
                allNcrs.Add(new NcrViewXML
                {
                    company_asset_id = pendingNcr.CompanyAssetId,
                    asset_equipment_id = pendingNcr.AssetEquipmentId, // Use the stored equipment_id
                    title = pendingNcr.Title,
                    creation_date = pendingNcr.CreationDate,
                    note = pendingNcr.Note,
                    status = pendingNcr.Status,
                    image = pendingNcr.ImagePath
                });
            }
        }

        RefreshGrid();
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[SyncPendingOfflineNcrs] Exception: {ex}");
    }
}
        private void MergePendingOfflineNcrs()
        {
            try
            {
                string cachedNcrsAdded = Properties.Settings.Default.CachedNcrsAdded;
                if (string.IsNullOrEmpty(cachedNcrsAdded))
                    return;

                var pendingNcrs = JsonConvert.DeserializeObject<List<Ncr>>(cachedNcrsAdded);
                if (pendingNcrs == null || !pendingNcrs.Any())
                    return;

                if (allNcrs == null)
                    allNcrs = new List<NcrViewXML>();

                foreach (var pendingNcr in pendingNcrs)
                {
                    // Check if this NCR already exists
                    bool exists = allNcrs.Any(n => 
                        n.title?.Equals(pendingNcr.Title, StringComparison.OrdinalIgnoreCase) == true);
                    
                    if (!exists)
                    {
                        allNcrs.Add(new NcrViewXML
{
    company_asset_id = pendingNcr.CompanyAssetId,
    asset_equipment_id = pendingNcr.AssetEquipmentId,  // Add this line
    title = pendingNcr.Title,
    creation_date = pendingNcr.CreationDate,
    note = pendingNcr.Note,
    status = pendingNcr.Status,
    image = pendingNcr.ImagePath
});
                        
                        System.Diagnostics.Debug.WriteLine($"[MergePendingOfflineNcrs] Merged pending NCR: {pendingNcr.Title}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MergePendingOfflineNcrs] Exception: {ex}");
            }
        }

        private void SaveNcrsToCache(List<NcrViewXML> ncrs)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(ncrs);
                Properties.Settings.Default.CachedNcrs = jsonData;
                Properties.Settings.Default.Save();
                
                System.Diagnostics.Debug.WriteLine($"[SaveNcrsToCache] Saved {ncrs.Count} NCRs to cache");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SaveNcrsToCache] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"Failed to save NCRs to cache: {ex.Message}");
            }
        }

        private void LoadNcrsFromCache()
        {
            string cachedData = Properties.Settings.Default.CachedNcrs;
            if (!string.IsNullOrEmpty(cachedData))
            {
                try
                {
                    var cachedNcrs = JsonConvert.DeserializeObject<List<NcrViewXML>>(cachedData);
                    if (cachedNcrs != null)
                    {
                        allNcrs = cachedNcrs;
                        
                        // Also check for pending offline NCRs
                        MergePendingOfflineNcrs();
                        
                        RefreshGrid();
                        
                        System.Diagnostics.Debug.WriteLine($"[LoadNcrsFromCache] Loaded {allNcrs.Count} NCRs from cache");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[LoadNcrsFromCache] Exception: {ex}");
                    System.Diagnostics.Debug.WriteLine($"Failed to load cached NCRs: {ex.Message}");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[LoadNcrsFromCache] No cached data found");
                
                // Still check for pending NCRs
                allNcrs = new List<NcrViewXML>();
                MergePendingOfflineNcrs();
                
                if (allNcrs.Any())
                {
                    RefreshGrid();
                }
            }
        }

        private void RefreshGrid()
        {
            if (allNcrs == null) return;
            
            var filteredNcrs = allNcrs;

            // Search filter (now for equipment_id instead of asset id)
    var searchText = searchBox.Text;
    if (!string.IsNullOrWhiteSpace(searchText))
    {
        filteredNcrs = filteredNcrs.Where(n => 
            !string.IsNullOrEmpty(n.asset_equipment_id) && 
            n.asset_equipment_id.ToLower().Contains(searchText.ToLower())).ToList();
    }

            // Status filter
            if (StatusFilter.SelectedItem is ComboBoxItem statusItem && statusItem.Content?.ToString() != "—")
            {
                string statusText = statusItem.Content?.ToString() ?? "";
                if (!string.IsNullOrEmpty(statusText))
                {
                    var status = statusText.ToLower();
                    filteredNcrs = filteredNcrs.Where(n => n.status.ToLower() == status).ToList();
                }
            }

            // Title filter
            var titleText = TitleFilter.Text;
            if (!string.IsNullOrWhiteSpace(titleText))
            {
                filteredNcrs = filteredNcrs.Where(n => n.title.ToLower().Contains(titleText.ToLower())).ToList();
            }
            
            TotalItems = filteredNcrs.Count;

            var pagedNcrs = filteredNcrs.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
            NcrGrid.ItemsSource = new ObservableCollection<NcrViewXML>(pagedNcrs);

            int from = (TotalItems == 0) ? 0 : (CurrentPage - 1) * PageSize + 1;
            int to = Math.Min(CurrentPage * PageSize, TotalItems);
            PaginationSummary = $"Showing {from}-{to} of {TotalItems}";
            CanGoToPreviousPage = CurrentPage > 1;
            CanGoToNextPage = CurrentPage < TotalPages;
            UpdatePaginationControls();
        }

        private void UpdatePaginationControls()
        {
            PaginationNumbers.Clear();
            if (TotalPages == 0) return;

            if (TotalPages <= 7)
            {
                for (int i = 1; i <= TotalPages; i++)
                {
                    PaginationNumbers.Add(new PaginationNumber { Number = i, IsCurrentPage = i == CurrentPage });
                }
            }
            else
            {
                // Always show first page
                PaginationNumbers.Add(new PaginationNumber { Number = 1, IsCurrentPage = 1 == CurrentPage });

                if (CurrentPage > 4)
                {
                    PaginationNumbers.Add(new PaginationNumber { Number = -1 }); // Separator
                }

                int start = Math.Max(2, CurrentPage - 2);
                int end = Math.Min(TotalPages - 1, CurrentPage + 2);

                if (CurrentPage <= 4)
                {
                    start = 2;
                    end = 5;
                }
                else if (CurrentPage >= TotalPages - 3)
                {
                    start = TotalPages - 4;
                    end = TotalPages - 1;
                }

                for (int i = start; i <= end; i++)
                {
                    PaginationNumbers.Add(new PaginationNumber { Number = i, IsCurrentPage = i == CurrentPage });
                }

                if (CurrentPage < TotalPages - 3)
                {
                    PaginationNumbers.Add(new PaginationNumber { Number = -1 }); // Separator
                }

                // Always show last page
                PaginationNumbers.Add(new PaginationNumber { Number = TotalPages, IsCurrentPage = TotalPages == CurrentPage });
            }
        }

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                RefreshGrid();
            }
        }

        private void AddNcr_Click(object sender, RoutedEventArgs e)
        {
            var popup = new AddNcrPopup();

            popup.NcrAdded += (s, args) =>
            {
                LoadNcrsAsync(); 
                if (PopupContainer != null)
                {
                    PopupContainer.Visibility = Visibility.Collapsed;
                    PopupContainer.Children.Clear();
                }
            };

            popup.RequestClose += (s, args) =>
            {
                if (PopupContainer != null)
                {
                    PopupContainer.Visibility = Visibility.Collapsed;
                    PopupContainer.Children.Clear();
                }
            };

            if (this.Content is Grid rootGrid)
            {
                PopupContainer = new Grid
                {
                    Name = "PopupHost",
                    Background = Brushes.Transparent,
                    Visibility = Visibility.Collapsed
                };
                Grid.SetRowSpan(PopupContainer, rootGrid.RowDefinitions.Count > 0 ? rootGrid.RowDefinitions.Count : 1);
                Grid.SetColumnSpan(PopupContainer, rootGrid.ColumnDefinitions.Count > 0 ? rootGrid.ColumnDefinitions.Count : 1);
                rootGrid.Children.Add(PopupContainer);
                
                popup.HorizontalAlignment = HorizontalAlignment.Center;
                popup.VerticalAlignment = VerticalAlignment.Center;

                PopupContainer.Children.Clear();
                PopupContainer.Children.Add(popup);
                PopupContainer.Visibility = Visibility.Visible;
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Ncr ncr)
            {
                System.Diagnostics.Debug.WriteLine($"Editing NCR: {ncr.Title}");
                // Future navigation to an edit page can be implemented here.
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Ncr ncr)
            {
                System.Diagnostics.Debug.WriteLine($"Confirm delete: Are you sure you want to delete NCR: {ncr.Title}?");
                var result = MessageBoxResult.No; // default: do not confirm (do not delete)
                if (result == MessageBoxResult.Yes)
                {
                    // Call your delete logic here, then refresh the list.
                    System.Diagnostics.Debug.WriteLine($"NCR '{ncr.Title}' would be deleted.");
                    LoadNcrsAsync();
                }
            }
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e) 
        {
            RefreshGrid();
        }
        
        private void OnFilterButtonClick(object sender, RoutedEventArgs e) 
        {
            FilterPopup.IsOpen = !FilterPopup.IsOpen;
        }
        
        private void OnPageSizeChanged(object sender, SelectionChangedEventArgs e)
        {
            var comboBox = sender as ComboBox;
            if (comboBox?.SelectedItem is ComboBoxItem item)
            {
                if (item.Content is TextBlock textBlock)
                {
                    PageSize = int.Parse(textBlock.Text);
                }
                else
                {
                    PageSize = int.Parse(item.Content.ToString());
                }
            }
        }
        
        private void OnPreviousPageClick(object sender, RoutedEventArgs e)
        {
            if (CanGoToPreviousPage)
            {
                CurrentPage--;
            }
        }
        
        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            if (CanGoToNextPage)
            {
                CurrentPage++;
            }
        }
        
        private void TitleFilter_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshGrid();
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshGrid();
        }

        private void OnPageNumberClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int page)
            {
                if (page > 0)
                {
                    CurrentPage = page;
                }
            }
        }
    }
}