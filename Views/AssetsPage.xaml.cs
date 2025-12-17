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
using System.Collections.ObjectModel;
using System.ComponentModel;
using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using Front_essetrack.payload;
using Front_essetrack.Services;

namespace Front_essetrack.Views
{
    public partial class AssetsPage : Page, INotifyPropertyChanged
    {
        private ObservableCollection<Asset> _allAssets;
        private ObservableCollection<Asset> _assets;
        private ObservableCollection<PaginationNumber> _paginationNumbers;
        private ObservableCollection<AssetTypeApi> _assetTypeTitle;
        private ObservableCollection<ClientApi> clientName;
        private ObservableCollection<SurfaceApi> _surfaceName;
        private string _searchText = "";
        private int _currentPage = 1;
        private int _pageSize = 20;
        private string _paginationText;
        private bool _isAllSelected;
        private ObservableCollection<Asset> _filteredAssets;
        private bool _isLoading;
        private ObservableCollection<AssetViewModel> _allAssetViewModels;
        private ObservableCollection<AssetViewModel> _assetViewModels;
        private ObservableCollection<AssetViewModel> _filteredAssetViewModels;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<Asset> Assets
        {
            get => _assets;
            set
            {
                _assets = value;
                OnPropertyChanged(nameof(Assets));
            }
        }

        public ObservableCollection<PaginationNumber> PaginationNumbers
        {
            get => _paginationNumbers;
            set
            {
                _paginationNumbers = value;
                OnPropertyChanged(nameof(PaginationNumbers));
            }
        }

        public string PaginationText
        {
            get => _paginationText;
            set
            {
                _paginationText = value;
                OnPropertyChanged(nameof(PaginationText));
            }
        }

        public bool IsAllSelected
        {
            get => _isAllSelected;
            set
            {
                _isAllSelected = value;
                if (Assets != null)
                {
                    foreach (var asset in Assets)
                    {
                        asset.IsSelected = value;
                    }
                }
                OnPropertyChanged(nameof(IsAllSelected));
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(nameof(IsLoading)); }
        }

        public ObservableCollection<AssetViewModel> AssetViewModels
        {
            get => _assetViewModels;
            set
            {
                _assetViewModels = value;
                OnPropertyChanged(nameof(AssetViewModels));
            }
        }

       public AssetsPage()
{
    _allAssetViewModels = new ObservableCollection<AssetViewModel>();
    AssetViewModels = new ObservableCollection<AssetViewModel>();
    PaginationNumbers = new ObservableCollection<PaginationNumber>();

    InitializeComponent();
    DataContext = this;

    LoadData();
    UpdateAssetsList();
}

private async void LoadData()
{
    try
    {
        if (NetworkService.Instance.IsConnectedToInternet())
        {
            await LoadDataFromServer();
            
            // After loading from server, check if there are pending offline assets
            // await SyncPendingOfflineAssets();
        }
        else
        {
            LoadDatafromCache();
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[LoadData] Exception: {ex}");
        System.Diagnostics.Debug.WriteLine($"Failed to load data: {ex.Message}");
        
        // Fallback to cache if server load fails
        LoadDatafromCache();
    }
}



private async Task LoadDataFromServer()
{
    string apiUrl = "https://app.essetrack.com/report/apis/index.php";
    string token = Properties.Settings.Default.Token;

    try
    {
        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // First call: Get assets
            using (var assetForm = new MultipartFormDataContent())
            {
                assetForm.Add(new StringContent("getAllAssetsbyCompanyID"), "action");
                HttpResponseMessage assetResponse = await client.PostAsync(apiUrl, assetForm);
                assetResponse.EnsureSuccessStatusCode();
                string assetJson = await assetResponse.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<AssetResponse>(assetJson);

                if (apiResponse?.data == null || !apiResponse.data.Any())
                {
                    System.Diagnostics.Debug.WriteLine("[LoadDataFromServer] No assets returned from API");
                    LoadDatafromCache();
                    return;
                }

                // Second call: Get asset types
                using (var typeForm = new MultipartFormDataContent())
                {
                    typeForm.Add(new StringContent("getAllAssetTypes"), "action");
                    HttpResponseMessage typeResponse = await client.PostAsync(apiUrl, typeForm);
                    typeResponse.EnsureSuccessStatusCode();
                    string typeJson = await typeResponse.Content.ReadAsStringAsync();
                    var assetTypeResponse = JsonConvert.DeserializeObject<AssetTypeResponse>(typeJson);

                    var assetsCollection = new ObservableCollection<AssetViewModel>();

                    foreach (var asset in apiResponse.data)
                    {
                        var assetType = assetTypeResponse?.data?.FirstOrDefault(a => a.id == asset.asset_type_id);
                        assetsCollection.Add(new AssetViewModel
                        {
                            Id = (int)asset.id, // Add this line to set the Id
                            EquipmentId = asset.equipment_id,
                            Facility = asset.facility,
                            Surface = asset.surface_title,
                            AssetType = assetType?.title,
                            DH = asset.dh,
                            SerialNumber = asset.serial_number,
                            CRN = asset.crn,
                            NationalBoard = asset.national_board,
                            EquipmentCategory = asset.equipement_category,
                            EquipmentDescription = asset.equipement_description,
                            Manufacturer = asset.manufacturer,
                            DateBuilt = asset.date_built,
                            Manway = asset.manway,
                            Status = asset.status,
                            Service = asset.service,
                            InspectionType = asset.inspection_type,
                            last_inspection_date = asset.last_inspection_date,
                            next_inspection_date = asset.next_inspection_date,
                            ANumber = asset.a_number,
                            Client = asset.client_name
                        });
                    }

                    SaveDataToCache(assetsCollection);

                    _allAssetViewModels = assetsCollection;
                    AssetViewModels = new ObservableCollection<AssetViewModel>(_allAssetViewModels);
                    AssetsGrid.ItemsSource = AssetViewModels;
                    _filteredAssetViewModels = new ObservableCollection<AssetViewModel>(_allAssetViewModels);
                    UpdatePaginatedAssetViewModels();
                }
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[LoadDataFromServer] Exception: {ex}");
        throw; // Re-throw to be handled by LoadData
    }
}

private void SaveDataToCache(ObservableCollection<AssetViewModel> assets)
{
    try
    {
        string jsonData = JsonConvert.SerializeObject(assets);
        Properties.Settings.Default.CachedAssets = jsonData;
        Properties.Settings.Default.Save();
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Failed to save Assets to cache: {ex.Message}");
    }
}

private void LoadDatafromCache()
{
    string cachedData = Properties.Settings.Default.CachedAssets;
    if (!string.IsNullOrEmpty(cachedData))
    {
        try
        {
            var cachedAssets = JsonConvert.DeserializeObject<ObservableCollection<AssetViewModel>>(cachedData);
            if (cachedAssets != null)
            {
                _allAssetViewModels = cachedAssets;
                
                // Also check for pending offline assets
                MergePendingOfflineAssets();
                
                AssetViewModels = new ObservableCollection<AssetViewModel>(_allAssetViewModels);
                AssetsGrid.ItemsSource = AssetViewModels;
                _filteredAssetViewModels = new ObservableCollection<AssetViewModel>(_allAssetViewModels);
                UpdatePaginatedAssetViewModels();
                
                System.Diagnostics.Debug.WriteLine($"[LoadDatafromCache] Loaded {_allAssetViewModels.Count} assets from cache");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LoadDatafromCache] Exception: {ex}");
            System.Diagnostics.Debug.WriteLine($"Failed to load cached Assets: {ex.Message}");
        }
    }
    else
    {
        System.Diagnostics.Debug.WriteLine("[LoadDatafromCache] No cached data found");
    }
}



// private async Task SyncPendingOfflineAssets()
// {
//     try
//     {
//         string cachedAssetsAdded = Properties.Settings.Default.CachedAssetsAdded;
//         if (string.IsNullOrEmpty(cachedAssetsAdded))
//             return;

//         var pendingAssets = JsonConvert.DeserializeObject<List<Asset>>(cachedAssetsAdded);
//         if (pendingAssets == null || !pendingAssets.Any())
//             return;

//         System.Diagnostics.Debug.WriteLine($"[SyncPendingOfflineAssets] Found {pendingAssets.Count} pending assets to sync");

//         var successfulSyncs = new List<Asset>();

//         foreach (var pendingAsset in pendingAssets)
//         {
//             try
//             {
//                 bool success = await AddAssetToServerAsync(pendingAsset);
//                 if (success)
//                 {
//                     successfulSyncs.Add(pendingAsset);
                    
//                     // Check if this asset exists in the loaded data
//                     bool exists = _allAssetViewModels.Any(a => 
//                         a.EquipmentId?.Equals(pendingAsset.EquipmentId, StringComparison.OrdinalIgnoreCase) == true);
                    
//                     if (!exists)
//                     {
//                         // Convert Asset to AssetViewModel and add to display
//                         var assetViewModel = ConvertAssetToViewModel(pendingAsset);
//                         _allAssetViewModels.Insert(0, assetViewModel);
                        
//                         System.Diagnostics.Debug.WriteLine($"[SyncPendingOfflineAssets] Added synced asset to display: {pendingAsset.EquipmentId}");
//                     }
//                 }
//             }
//             catch (Exception ex)
//             {
//                 System.Diagnostics.Debug.WriteLine($"[SyncPendingOfflineAssets] Error syncing asset {pendingAsset.EquipmentId}: {ex}");
//             }
//         }

//         // Remove successfully synced assets from pending cache
//         if (successfulSyncs.Any())
//         {
//             var remainingAssets = pendingAssets.Except(successfulSyncs).ToList();
            
//             if (remainingAssets.Any())
//             {
//                 string jsonDataRemaining = JsonConvert.SerializeObject(remainingAssets);
//                 Properties.Settings.Default.CachedAssetsAdded = jsonDataRemaining;
//             }
//             else
//             {
//                 Properties.Settings.Default.CachedAssetsAdded = "";
//             }
            
//             Properties.Settings.Default.Save();
            
//             // Update the display
//             AssetViewModels = new ObservableCollection<AssetViewModel>(_allAssetViewModels);
//             AssetsGrid.ItemsSource = AssetViewModels;
//             _filteredAssetViewModels = new ObservableCollection<AssetViewModel>(_allAssetViewModels);
//             UpdatePaginatedAssetViewModels();
            
//             System.Diagnostics.Debug.WriteLine($"Successfully synced {successfulSyncs.Count} cached assets to server", 
//                           "Sync Complete", MessageBoxButton.OK, MessageBoxImage.Information);
//         }
//     }
//     catch (Exception ex)
//     {
//         System.Diagnostics.Debug.WriteLine($"[SyncPendingOfflineAssets] Exception: {ex}");
//     }
// }



private void MergePendingOfflineAssets()
{
    try
    {
        string cachedAssetsAdded = Properties.Settings.Default.CachedAssetsAdded;
        if (string.IsNullOrEmpty(cachedAssetsAdded))
            return;

        var pendingAssets = JsonConvert.DeserializeObject<List<Asset>>(cachedAssetsAdded);
        if (pendingAssets == null || !pendingAssets.Any())
            return;

        foreach (var pendingAsset in pendingAssets)
        {
            // Check if this asset already exists
            bool exists = _allAssetViewModels.Any(a => 
                a.EquipmentId?.Equals(pendingAsset.EquipmentId, StringComparison.OrdinalIgnoreCase) == true);
            
            if (!exists)
            {
                var assetViewModel = ConvertAssetToViewModel(pendingAsset);
                _allAssetViewModels.Insert(0, assetViewModel);
                
                System.Diagnostics.Debug.WriteLine($"[MergePendingOfflineAssets] Merged pending asset: {pendingAsset.EquipmentId}");
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[MergePendingOfflineAssets] Exception: {ex}");
    }
}

private AssetViewModel ConvertAssetToViewModel(Asset asset)
{
    return new AssetViewModel
    {
        Client = GetClientNameById(asset.Client),
        EquipmentId = asset.EquipmentId,
        AssetType = GetAssetTypeNameById(asset.AssetType),
        Surface = GetSurfaceNameById(asset.Surface),
        Facility = asset.Facility,
        DH = asset.DH,
        SerialNumber = asset.SerialNumber,
        CRN = asset.CRN,
        NationalBoard = asset.NationalBoard,
        EquipmentDescription = asset.EquipmentDescription,
        EquipmentCategory = asset.EquipmentCategory,
        Manufacturer = asset.Manufacturer,
        DateBuilt = asset.DateBuilt,
        Manway = asset.Manway,
        Status = asset.Status,
        Service = asset.Service,
        InspectionType = asset.InspectionType,
        ANumber = asset.ANumber,
        last_inspection_date = ParseDate(asset.LastInspectionDate),
        next_inspection_date = ParseDate(asset.NextInspectionDate)
    };
}



private string GetClientNameById(string clientId)
{
    try
    {
        if (string.IsNullOrEmpty(clientId))
            return "Unknown Client";

        // Try to find from existing data first
        var existingClient = _allAssetViewModels?.FirstOrDefault(a => 
            !string.IsNullOrEmpty(a.Client))?.Client;
        
        if (!string.IsNullOrEmpty(existingClient))
            return existingClient;

        // If not found, you could implement a lookup from cached client data
        // For now, return a fallback
        return $"Client {clientId}";
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[GetClientNameById] Exception: {ex}");
        return "Unknown Client";
    }
}

private string GetAssetTypeNameById(string assetTypeId)
{
    try
    {
        if (string.IsNullOrEmpty(assetTypeId))
            return "Unknown Asset Type";

        // Try to find from existing data first
        var existingAssetType = _allAssetViewModels?.FirstOrDefault(a => 
            !string.IsNullOrEmpty(a.AssetType))?.AssetType;
        
        if (!string.IsNullOrEmpty(existingAssetType))
            return existingAssetType;

        return $"Asset Type {assetTypeId}";
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[GetAssetTypeNameById] Exception: {ex}");
        return "Unknown Asset Type";
    }
}

private string GetSurfaceNameById(string surfaceId)
{
    try
    {
        if (string.IsNullOrEmpty(surfaceId))
            return "Unknown Surface";

        // Try to find from existing data first
        var existingSurface = _allAssetViewModels?.FirstOrDefault(a => 
            !string.IsNullOrEmpty(a.Surface))?.Surface;
        
        if (!string.IsNullOrEmpty(existingSurface))
            return existingSurface;

        return $"Surface {surfaceId}";
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[GetSurfaceNameById] Exception: {ex}");
        return "Unknown Surface";
    }
}

private async Task<bool> AddAssetToServerAsync(Asset asset)
{
    string apiUrl = "https://app.essetrack.com/report/apis/index.php";
    string token = Properties.Settings.Default.Token;

    try
    {
        using (HttpClient client = new HttpClient())
        {
            client.Timeout = TimeSpan.FromMinutes(2);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            
            using (var form = new MultipartFormDataContent())
            {
                var formData = new Dictionary<string, string>
                {
                    ["action"] = "add_asset",
                    ["client_id"] = asset.Client ?? "",
                    ["equipment_id"] = asset.EquipmentId ?? "",
                    ["surface_id"] = asset.Surface ?? "",
                    ["asset_type_id"] = asset.AssetType ?? "",
                    ["last_inspection_date"] = asset.LastInspectionDate ?? "",
                    ["next_inspection_date"] = asset.NextInspectionDate ?? "",
                    ["date_built"] = asset.DateBuilt ?? "",
                    ["inspection_observation"] = asset.inspection_observation ?? "",
                    ["inspection_recommendation"] = asset.inspection_recommendation ?? "",
                    ["inspection_type"] = asset.InspectionType ?? "",
                    ["facility"] = asset.Facility ?? "",
                    ["dh"] = asset.DH ?? "",
                    ["serial_number"] = asset.SerialNumber ?? "",
                    ["crn"] = asset.CRN ?? "",
                    ["national_board"] = asset.NationalBoard ?? "",
                    ["equipement_description"] = asset.EquipmentDescription ?? "",
                    ["equipement_category"] = asset.EquipmentCategory ?? "",
                    ["manufacturer"] = asset.Manufacturer ?? "",
                    ["manway"] = asset.Manway ?? "",
                    ["a_number"] = asset.ANumber ?? "",
                    ["status"] = asset.Status ?? "",
                    ["service"] = asset.Service ?? ""
                };

                foreach (var kvp in formData)
                {
                    form.Add(new StringContent(kvp.Value), kvp.Key);
                }

                HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                string responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var apiResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);
                        if (apiResponse?.status == 0 && apiResponse?.data?.message == "Company asset created successfully.")
                        {
                            return true;
                        }
                    }
                    catch (JsonException)
                    {
                        return false;
                    }
                }
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[AddAssetToServerAsync] Exception: {ex}");
    }

    return false;
}


        private void UpdateAssetsList()
        {
            if (_allAssetViewModels == null) return;
            FilterAndUpdateAssetViewModels();
        }

        private void FilterAndUpdateAssetViewModels()
        {
            if (_allAssetViewModels == null) return;
            _filteredAssetViewModels = new ObservableCollection<AssetViewModel>(
                _allAssetViewModels.Where(a =>
                    (a.Client ?? "").ToLower().Contains(_searchText) ||
                    (a.EquipmentId ?? "").ToLower().Contains(_searchText) ||
                    (a.Surface ?? "").ToLower().Contains(_searchText) ||
                    (a.AssetType ?? "").ToLower().Contains(_searchText) ||
                    (a.InspectionType ?? "").ToLower().Contains(_searchText))
            );
            var totalItems = _filteredAssetViewModels.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)_pageSize));
            var startItem = Math.Min(totalItems, ((_currentPage - 1) * _pageSize) + 1);
            var endItem = Math.Min(totalItems, _currentPage * _pageSize);
            AssetViewModels = new ObservableCollection<AssetViewModel>(
                _filteredAssetViewModels.Skip((_currentPage - 1) * _pageSize).Take(_pageSize)
            );
            AssetsGrid.ItemsSource = AssetViewModels;
            PaginationText = $"{startItem}-{endItem} of {totalItems}";
            PaginationNumbers = GetCompressedPaginationNumbers(totalPages, _currentPage);
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                _searchText = textBox.Text.ToLower();
                _currentPage = 1;
                FilterAndUpdateAssetViewModels();
            }
        }

        private void OnFilterClick(object sender, RoutedEventArgs e)
        {
            FilterPopup.IsOpen = !FilterPopup.IsOpen;

            if (FilterPopup.IsOpen)
            {
                PopulateFilterComboBoxes();
            }
        }

        private void OnFilterChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                ApplyFilters();
            }
        }

        private void PopulateFilterComboBoxes()
        {
            ClientFilter.Items.Clear();
            ClientFilter.Items.Add(new ComboBoxItem { Content = "�" });
            var clients = _allAssetViewModels.Select(a => a.Client).Where(c => !string.IsNullOrEmpty(c)).Distinct().OrderBy(c => c);
            foreach (var client in clients)
            {
                ClientFilter.Items.Add(new ComboBoxItem { Content = client });
            }

            AssetTypeFilter.Items.Clear();
            AssetTypeFilter.Items.Add(new ComboBoxItem { Content = "�" });
            var assetTypes = _allAssetViewModels.Select(a => a.AssetType).Where(t => !string.IsNullOrEmpty(t)).Distinct().OrderBy(t => t);
            foreach (var assetType in assetTypes)
            {
                AssetTypeFilter.Items.Add(new ComboBoxItem { Content = assetType });
            }

            FacilityFilter.Items.Clear();
            FacilityFilter.Items.Add(new ComboBoxItem { Content = "�" });
            var facilities = _allAssetViewModels.Select(a => a.Facility).Where(f => !string.IsNullOrEmpty(f)).Distinct().OrderBy(f => f);
            foreach (var facility in facilities)
            {
                FacilityFilter.Items.Add(new ComboBoxItem { Content = facility });
            }

            StatusFilter.Items.Clear();
            StatusFilter.Items.Add(new ComboBoxItem { Content = "�" });
            var statuses = _allAssetViewModels.Select(a => a.Status).Where(s => !string.IsNullOrEmpty(s)).Distinct().OrderBy(s => s);
            foreach (var status in statuses)
            {
                StatusFilter.Items.Add(new ComboBoxItem { Content = status });
            }

            ServiceFilter.Items.Clear();
            ServiceFilter.Items.Add(new ComboBoxItem { Content = "�" });
            var services = _allAssetViewModels.Select(a => a.Service).Where(sv => !string.IsNullOrEmpty(sv)).Distinct().OrderBy(sv => sv);
            foreach (var service in services)
            {
                ServiceFilter.Items.Add(new ComboBoxItem { Content = service });
            }
        }

        private void ApplyFilters()
        {
            var filteredAssets = _allAssetViewModels.AsEnumerable();

            if (ClientFilter.SelectedItem is ComboBoxItem clientItem && clientItem.Content?.ToString() != "—")
            {
                string clientText = clientItem.Content?.ToString() ?? "";
                if (!string.IsNullOrEmpty(clientText))
                    filteredAssets = filteredAssets.Where(a => a.Client == clientText);
            }
            if (AssetTypeFilter.SelectedItem is ComboBoxItem assetTypeItem && assetTypeItem.Content?.ToString() != "—")
            {
                string assetTypeText = assetTypeItem.Content?.ToString() ?? "";
                if (!string.IsNullOrEmpty(assetTypeText))
                    filteredAssets = filteredAssets.Where(a => a.AssetType == assetTypeText);
            }
            if (FacilityFilter.SelectedItem is ComboBoxItem facilityItem && facilityItem.Content?.ToString() != "—")
            {
                string facilityText = facilityItem.Content?.ToString() ?? "";
                if (!string.IsNullOrEmpty(facilityText))
                    filteredAssets = filteredAssets.Where(a => a.Facility == facilityText);
            }
            if (StatusFilter.SelectedItem is ComboBoxItem statusItem && statusItem.Content?.ToString() != "—")
            {
                string statusText = statusItem.Content?.ToString() ?? "";
                if (!string.IsNullOrEmpty(statusText))
                    filteredAssets = filteredAssets.Where(a => a.Status == statusText);
            }
            if (ServiceFilter.SelectedItem is ComboBoxItem serviceItem && serviceItem.Content?.ToString() != "—")
            {
                string serviceText = serviceItem.Content?.ToString() ?? "";
                if (!string.IsNullOrEmpty(serviceText))
                    filteredAssets = filteredAssets.Where(a => a.Service == serviceText);
            }

            _filteredAssetViewModels = new ObservableCollection<AssetViewModel>(filteredAssets);
            _currentPage = 1;
            UpdatePaginatedAssetViewModels();
        }

        private void UpdatePaginatedAssetViewModels()
        {
            if (_filteredAssetViewModels == null || _filteredAssetViewModels.Count == 0)
            {
                AssetViewModels = new ObservableCollection<AssetViewModel>();
                AssetsGrid.ItemsSource = AssetViewModels;
                PaginationText = "0-0 of 0";
                PaginationNumbers = new ObservableCollection<PaginationNumber>();
                return;
            }
            var totalItems = _filteredAssetViewModels.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)_pageSize));
            var startItem = Math.Min(totalItems, ((_currentPage - 1) * _pageSize) + 1);
            var endItem = Math.Min(totalItems, _currentPage * _pageSize);
            var paginated = _filteredAssetViewModels.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
            AssetViewModels = new ObservableCollection<AssetViewModel>(paginated);
            AssetsGrid.ItemsSource = AssetViewModels;
            PaginationText = $"{(totalItems == 0 ? 0 : startItem)}-{(totalItems == 0 ? 0 : endItem)} of {totalItems}";
            PaginationNumbers = GetCompressedPaginationNumbers(totalPages, _currentPage);
        }

        private ObservableCollection<PaginationNumber> GetCompressedPaginationNumbers(int totalPages, int currentPage)
        {
            var pages = new ObservableCollection<PaginationNumber>();
            if (totalPages <= 7)
            {
                for (int i = 1; i <= totalPages; i++)
                {
                    pages.Add(new PaginationNumber { Number = i, IsCurrentPage = i == currentPage });
                }
            }
            else
            {
                pages.Add(new PaginationNumber { Number = 1, IsCurrentPage = currentPage == 1 });
                if (currentPage > 4)
                    pages.Add(new PaginationNumber { Number = -1 }); // ...
                int start = Math.Max(2, currentPage - 2);
                int end = Math.Min(totalPages - 1, currentPage + 2);
                for (int i = start; i <= end; i++)
                {
                    pages.Add(new PaginationNumber { Number = i, IsCurrentPage = i == currentPage });
                }
                if (currentPage < totalPages - 3)
                    pages.Add(new PaginationNumber { Number = -1 }); // ...
                pages.Add(new PaginationNumber { Number = totalPages, IsCurrentPage = currentPage == totalPages });
            }
            return pages;
        }

        private void OnAddAssetClick(object sender, RoutedEventArgs e)
        {
            // Reconstruire les listes � partir du tableau pour alimenter correctement le popup
            clientName = new ObservableCollection<ClientApi>(
                _allAssetViewModels
                    .Where(a => !string.IsNullOrEmpty(a.Client))
                    .Select(a => new ClientApi { owner_business_name = a.Client, name = a.Client })
                    .GroupBy(c => c.owner_business_name)
                    .Select(g => g.First())
            );

            _surfaceName = new ObservableCollection<SurfaceApi>(
                _allAssetViewModels
                    .Where(a => !string.IsNullOrEmpty(a.Surface))
                    .Select(a => new SurfaceApi { surface_name = a.Surface })
                    .GroupBy(s => s.surface_name)
                    .Select(g => g.First())
            );

            // Debug : afficher les surfaces trouv�es
            // System.Diagnostics.Debug.WriteLine("Surfaces trouv�es : " + string.Join(", ", _surfaceName.Select(s => s.surface_name)));

            _assetTypeTitle = new ObservableCollection<AssetTypeApi>(
                _allAssetViewModels
                    .Where(a => !string.IsNullOrEmpty(a.AssetType))
                    .Select(a => new AssetTypeApi { title = a.AssetType })
                    .GroupBy(t => t.title)
                    .Select(g => g.First())
            );

            var popup = new AddAssetsPopup(clientName,
                                           _allAssetViewModels.Select(a => a.Status).Distinct().ToList(),
                                           _surfaceName,
                                           _assetTypeTitle);
            popup.AssetAdded += (s, asset) =>
            {
                // Check if an asset with the same Equipment ID already exists
                var assetExists = _allAssetViewModels.Any(a =>a!.EquipmentId != null &&
                    a.EquipmentId.Equals(asset.EquipmentId, StringComparison.OrdinalIgnoreCase));

                if (assetExists)
                {
                    System.Diagnostics.Debug.WriteLine($"An asset with Equipment ID '{asset.EquipmentId}' already exists. Equipment IDs must be unique.");
                    return;
                }

                // Check if this client already has an asset with this Equipment ID
                var clientAssetExists = _allAssetViewModels.Any(a => a!.Client != null &&
                    a.Client.Equals(asset.Client, StringComparison.OrdinalIgnoreCase) &&
                    a.EquipmentId.Equals(asset.EquipmentId, StringComparison.OrdinalIgnoreCase));

                if (clientAssetExists)
                {
                    System.Diagnostics.Debug.WriteLine($"Client '{asset.Client}' already has an asset with Equipment ID '{asset.EquipmentId}'.");
                    return;
                }

                _allAssetViewModels.Insert(0, asset);
                // Mise � jour dynamique de la liste filtr�e et pagination
                ApplyFilters();
                PopupContainer.Visibility = Visibility.Collapsed;
            };
            popup.PopupClosed += (s, args) =>
            {
                PopupContainer.Visibility = Visibility.Collapsed;
            };

            PopupContent.Content = popup;
            PopupContainer.Visibility = Visibility.Visible;
        }

        private void OnSelectAllClick(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox)
            {
                var isChecked = checkBox.IsChecked ?? false;
                foreach (var asset in Assets)
                {
                    asset.IsSelected = isChecked;
                }
                IsAllSelected = isChecked;
            }
        }

        private void OnCheckBoxClick(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox)
            {
                IsAllSelected = Assets.All(a => a.IsSelected);
            }
        }

        private void OnColumnHeaderClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string columnName)
            {
            }
        }

        private void OnPreviousPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                UpdatePaginatedAssetViewModels();
            }
        }

        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            var totalPages = (int)Math.Ceiling((_filteredAssetViewModels?.Count ?? 0) / (double)_pageSize);
            if (_currentPage < totalPages)
            {
                _currentPage++;
                UpdatePaginatedAssetViewModels();
            }
        }

        private void OnPageNumberClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PaginationNumber page)
            {
                if (page.Number == -1) return; // Ignore les s�parateurs '...'
                _currentPage = page.Number;
                UpdatePaginatedAssetViewModels();
            }
        }

        private void OnPageSizeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem item)
            {
                string contentValue = (item.Content as TextBlock)?.Text ?? item.Content?.ToString();

                int newPageSize = _pageSize;
                int.TryParse(contentValue, out newPageSize);
                // Toujours r�initialiser la page et rafra�chir, m�me si la valeur ne change pas
                _pageSize = newPageSize;
                _currentPage = 1;
                UpdatePaginatedAssetViewModels();
            }
        }

        private void OnDataGridSorting(object sender, DataGridSortingEventArgs e)
        {
            if (e.Column.DisplayIndex == 0)
            {
                e.Handled = true;
                return;
            }

            e.Handled = true;

            ListSortDirection direction;
            if (e.Column.SortDirection == null)
                direction = ListSortDirection.Ascending;
            else if (e.Column.SortDirection == ListSortDirection.Ascending)
                direction = ListSortDirection.Descending;
            else
                direction = ListSortDirection.Ascending;

            foreach (var col in ((DataGrid)sender).Columns)
            {
                if (col != e.Column) col.SortDirection = null;
            }

            e.Column.SortDirection = direction;

            var propertyName = ((DataGridTemplateColumn)e.Column).SortMemberPath;

            var sortedList = direction == ListSortDirection.Ascending
                ? _allAssetViewModels.OrderBy(x => GetPropertyValue(x, propertyName))
                : _allAssetViewModels.OrderByDescending(x => GetPropertyValue(x, propertyName));

            _allAssetViewModels = new ObservableCollection<AssetViewModel>(sortedList);
            UpdateAssetsList();
        }

        private object GetPropertyValue(object obj, string propertyName)
        {
            var property = obj.GetType().GetProperty(propertyName);
            var value = property?.GetValue(obj);

            return value switch
            {
                null => "",
                DateTime dateTime => dateTime == DateTime.MinValue ? "00/00/0000" : dateTime.ToString("MM/dd/yyyy"),
                _ => value.ToString()
            };
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void OnPopupContainerMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window != null)
            {
                window.DragMove();
            }
            e.Handled = true;
        }

        private AssetViewModel ConvertToViewModel(Asset asset)
        {
            return new AssetViewModel
            {
                Facility = asset.Facility,
                Surface = asset.Surface,
                DH = asset.DH,
                EquipmentId = asset.EquipmentId,
                SerialNumber = asset.SerialNumber,
                CRN = asset.CRN,
                NationalBoard = asset.NationalBoard,
                EquipmentDescription = asset.EquipmentDescription,
                EquipmentCategory = asset.EquipmentCategory,
                Manufacturer = asset.Manufacturer,
                DateBuilt = asset.DateBuilt,
                Manway = asset.Manway,
                Status = asset.Status,
                Service = asset.Service,
                InspectionType = asset.InspectionType,
                AssetType = asset.AssetType,
                ANumber = asset.ANumber,
                Client = asset.Client,
                last_inspection_date = ParseDate(asset.LastInspectionDate),
                next_inspection_date = ParseDate(asset.NextInspectionDate)
            };
        }

        public static DateOnly? ParseDate(string? dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr))
                return null;
            if (DateOnly.TryParse(dateStr, out var date))
                return date;
            if (DateTime.TryParse(dateStr, out var dt))
                return DateOnly.FromDateTime(dt);
            return null;
        }

        private void AssetsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (AssetsGrid.SelectedItem is AssetViewModel selectedAsset)
            {
                // System.Diagnostics.Debug.WriteLine($"Navigating to asset with Id: {selectedAsset.Id}");
                var detailsPage = new AssetPageDetails(selectedAsset);
                NavigationService?.Navigate(detailsPage);
            }
        }
    }

    public class Asset : INotifyPropertyChanged
    {
        private bool _isSelected;
        public string? Client { get; set; }
        public string? EquipmentId { get; set; }
        public string? Surface { get; set; }
        public string? AssetType { get; set; }
        public string? LastInspectionDate { get; set; }
        public string? NextInspectionDate { get; set; }
        public string? inspection_observation { get; set; }
        public string? inspection_recommendation { get; set; }
        public string? InspectionType { get; set; }
        public string? Facility { get; set; }
        [JsonProperty("dh")]
        public string? DH { get; set; }
        public string? SerialNumber { get; set; }
        public string? CRN { get; set; }
        [JsonProperty("national_board")]
        public string? NationalBoard { get; set; }
        public string? EquipmentDescription { get; set; }
        public string? EquipmentCategory { get; set; }
        public string? Manufacturer { get; set; }
        public string? DateBuilt { get; set; }
        public string? Manway { get; set; }
        public string? ANumber { get; set; }
        public string? Status { get; set; }
        public string? Service { get; set; }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
