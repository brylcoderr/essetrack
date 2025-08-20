using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Windows.Input;
using System.Linq;
using Front_essetrack.payload.api;
using System.Net.Http.Headers;
using System.Net.Http;
using Front_essetrack.payload.modelView;
using Newtonsoft.Json;
using Front_essetrack.Controls;
using Front_essetrack.Models;
using System.Diagnostics;
using System.Threading.Tasks;
using Front_essetrack.Services;

namespace Front_essetrack.Views
{
    /// <summary>
    /// Logique d'interaction pour AddAssetsPopup.xaml
    /// </summary>
    public partial class AddAssetsPopup : UserControl, INotifyPropertyChanged
    {
        private string _client;
        private string _equipmentId;
        private string _assetType;
        private string _status;
        private DateTime? _lastInspectionDate;
        private DateTime? _nextInspectionDate;
        private string _inspectionType;
        private string _facility;
        private string _dh;
        private string _serialNumber;
        private string _crn;
        private string _nationalBoard;
        private string _equipmentDescription;
        private string _equipmentCategory;
        private string _manufacturer;
        private DateTime? _dateBuilt;
        private string _manway;
        private string _aNumber;
        private string _service;
        private ObservableCollection<string> _allClients = new ObservableCollection<string>();
        private ObservableCollection<string> _allStatuses = new ObservableCollection<string>();
        private ObservableCollection<string> _allSurfaces = new ObservableCollection<string>();
        private ObservableCollection<string> _allAssetTypes = new ObservableCollection<string>();
        private ObservableCollection<string> _inspectionTypes;

        private string _surface;
        private string _inspectionRecommendation;

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<AssetViewModel> AssetAdded;
        public event EventHandler PopupClosed;

        // new fields
        public List<ClientApi> Clients = new List<ClientApi>();
        public List<SurfaceApi> Surfaces = new List<SurfaceApi>();
        public List<AssetTypeApi> assetTypeApis = new List<AssetTypeApi>();

        public ObservableCollection<string> InspectionTypes
        {
            get => _inspectionTypes;
            set
            {
                _inspectionTypes = value;
                OnPropertyChanged(nameof(InspectionTypes));
            }
        }

        public ObservableCollection<string> AllClients
        {
            get => _allClients;
            set
            {
                _allClients = value;
                OnPropertyChanged(nameof(AllClients));
            }
        }

        public ObservableCollection<string> AllStatuses
        {
            get => _allStatuses;
            set
            {
                _allStatuses = value;
                OnPropertyChanged(nameof(AllStatuses));
            }
        }

        public ObservableCollection<string> AllSurfaces
        {
            get => _allSurfaces;
            set
            {
                _allSurfaces = value;
                OnPropertyChanged(nameof(AllSurfaces));
            }
        }
        public ObservableCollection<string> AllAssetTypes
        {
            get => _allAssetTypes;
            set
            {
                _allAssetTypes = value;
                OnPropertyChanged(nameof(AllAssetTypes));
            }
        }
        public AddAssetsPopup(IEnumerable<ClientApi> clients, IEnumerable<string> statuses, IEnumerable<SurfaceApi> surfaces, IEnumerable<AssetTypeApi> assetTypes)
        {
            InitializeComponent();
            DataContext = this;
            this.Loaded += AddAssetsPopup_Loaded;
            InspectionTypes = new ObservableCollection<string> { "ve", "vi", "ut", "mt", "pt", "inventory" };
            getAssetType();
            getClients();
            getSurfaces();
            setStatus();
        }

        private void InitializeInspectionTypeComboBox()
        {
            try
            {
                if (InspectionTypeField != null)
                {
                    InspectionTypeField.SetItems(InspectionTypes);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing inspection type combo: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AddAssetsPopup_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                MainScrollViewer?.ScrollToVerticalOffset(0);
                InitializeInspectionTypeComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in popup loaded: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        public string Client
        {
            get => _client;
            set
            {
                _client = value;
                OnPropertyChanged(nameof(Client));
                OnPropertyChanged(nameof(CanAdd));
            }
        }

        public string EquipmentId
        {
            get => _equipmentId;
            set
            {
                _equipmentId = value;
                OnPropertyChanged(nameof(EquipmentId));
                OnPropertyChanged(nameof(CanAdd));
            }
        }

        public string AssetType
        {
            get => _assetType;
            set
            {
                _assetType = value;
                OnPropertyChanged(nameof(AssetType));
                OnPropertyChanged(nameof(CanAdd));
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
                OnPropertyChanged(nameof(CanAdd));
            }
        }

        public string Surface
        {
            get => _surface;
            set
            {
                _surface = value;
                OnPropertyChanged(nameof(Surface));
                OnPropertyChanged(nameof(CanAdd));
            }
        }

        public DateTime? LastInspectionDate
        {
            get => _lastInspectionDate;
            set
            {
                _lastInspectionDate = value;
                OnPropertyChanged(nameof(LastInspectionDate));
            }
        }

        public DateTime? NextInspectionDate
        {
            get => _nextInspectionDate;
            set
            {
                _nextInspectionDate = value;
                OnPropertyChanged(nameof(NextInspectionDate));
            }
        }

        public string InspectionType
        {
            get => _inspectionType;
            set
            {
                _inspectionType = value;
                OnPropertyChanged(nameof(InspectionType));
            }
        }

        public List<string> SelectedInspectionTypes
        {
            get => InspectionTypeField?.SelectedItems ?? new List<string>();
        }

        public string Facility
        {
            get => _facility;
            set
            {
                _facility = value;
                OnPropertyChanged(nameof(Facility));
            }
        }

        public string DH
        {
            get => _dh;
            set
            {
                _dh = value;
                OnPropertyChanged(nameof(DH));
            }
        }

        public string SerialNumber
        {
            get => _serialNumber;
            set
            {
                _serialNumber = value;
                OnPropertyChanged(nameof(SerialNumber));
            }
        }

        public string CRN
        {
            get => _crn;
            set
            {
                _crn = value;
                OnPropertyChanged(nameof(CRN));
            }
        }

        public string NationalBoard
        {
            get => _nationalBoard;
            set
            {
                _nationalBoard = value;
                OnPropertyChanged(nameof(NationalBoard));
            }
        }

        public string EquipmentDescription
        {
            get => _equipmentDescription;
            set
            {
                _equipmentDescription = value;
                OnPropertyChanged(nameof(EquipmentDescription));
            }
        }

        public string EquipmentCategory
        {
            get => _equipmentCategory;
            set
            {
                _equipmentCategory = value;
                OnPropertyChanged(nameof(EquipmentCategory));
            }
        }

        public string Manufacturer
        {
            get => _manufacturer;
            set
            {
                _manufacturer = value;
                OnPropertyChanged(nameof(Manufacturer));
            }
        }

        public DateTime? DateBuilt
        {
            get => _dateBuilt;
            set
            {
                _dateBuilt = value;
                OnPropertyChanged(nameof(DateBuilt));
            }
        }

        public string Manway
        {
            get => _manway;
            set
            {
                _manway = value;
                OnPropertyChanged(nameof(Manway));
            }
        }

        public string ANumber
        {
            get => _aNumber;
            set
            {
                _aNumber = value;
                OnPropertyChanged(nameof(ANumber));
            }
        }

        public string Service
        {
            get => _service;
            set
            {
                _service = value;
                OnPropertyChanged(nameof(Service));
            }
        }

        public string InspectionRecommendation
        {
            get => _inspectionRecommendation;
            set
            {
                if (_inspectionRecommendation != value)
                {
                    _inspectionRecommendation = value;
                    OnPropertyChanged(nameof(InspectionRecommendation));
                }
            }
        }

        public bool CanAdd => !string.IsNullOrWhiteSpace(Client) &&
                            !string.IsNullOrWhiteSpace(EquipmentId) &&
                            !string.IsNullOrWhiteSpace(AssetType) &&
                            !string.IsNullOrWhiteSpace(Status);


        private async void OnAddClick(object sender, RoutedEventArgs e)
        {
            await AddAssetInternal(resetForm: false, closePopup: true);
        }

        private async void OnCreateAndAddAnotherClick(object sender, RoutedEventArgs e)
        {
            await AddAssetInternal(resetForm: true, closePopup: false);
        }

        private async Task AddAssetInternal(bool resetForm, bool closePopup)
{
    try
    {
        // Validate required fields with null checks
        if (clientCombobox?.SelectedItem is not ComboBoxItem selectedClient)
        {
            MessageBox.Show("Please select a client.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (assettypeCombobox?.SelectedItem is not ComboBoxItem selectAssetType)
        {
            MessageBox.Show("Please select an asset type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (statusesCombobox?.SelectedItem is not ComboBoxItem selectedStatuses)
        {
            MessageBox.Show("Please select a status.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (surfaceCombobox?.SelectedItem is not ComboBoxItem selectedSurface)
        {
            MessageBox.Show("Please select a surface.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var equipmentID = equipmentIDField?.Text?.Trim();
        if (string.IsNullOrWhiteSpace(equipmentID))
        {
            MessageBox.Show("Equipment ID is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Extract IDs directly from the ComboBox tags
        string clientId = selectedClient.Tag?.ToString() ?? string.Empty;
        string assetTypeId = selectAssetType.Tag?.ToString() ?? string.Empty;
        string surfaceId = selectedSurface.Tag?.ToString() ?? string.Empty;
        string statusValue = selectedStatuses.Content?.ToString() ?? string.Empty;

        // Validate that we have valid IDs
        if (string.IsNullOrEmpty(clientId) || clientId == "0")
        {
            MessageBox.Show("Invalid client ID. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (string.IsNullOrEmpty(assetTypeId) || assetTypeId == "0")
        {
            MessageBox.Show("Invalid asset type ID. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (string.IsNullOrEmpty(surfaceId) || surfaceId == "0")
        {
            MessageBox.Show("Invalid surface ID. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        // Find the objects for display names
        var client = this.Clients?.FirstOrDefault(c => c?.id.ToString() == clientId);
        var assetType = this.assetTypeApis?.FirstOrDefault(c => c?.id.ToString() == assetTypeId);
        var surface = this.Surfaces?.FirstOrDefault(c => c?.id.ToString() == surfaceId);

        // Handle dates safely
        var lastInspectionDt = LastInspectionDatePicker?.SelectedDate?.ToString("yyyy-MM-dd") ?? "";
        var nextInspectionDt = NextInspectionDatePicker?.SelectedDate?.ToString("yyyy-MM-dd") ?? "";
        var dateBuilt = DateBuiltPicker?.SelectedDate?.ToString("yyyy-MM-dd") ?? "";

        // Handle inspection types safely
        var selectedInspectionTypes = new List<string>();
        try
        {
            selectedInspectionTypes = InspectionTypeField?.SelectedItems?.Cast<string>().ToList() ?? new List<string>();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Warning: Could not get inspection types: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        string inspectionTypeJson = JsonConvert.SerializeObject(selectedInspectionTypes);

        // Create asset with the actual IDs from the ComboBox tags
        var asset = new Asset
        {
            Client = clientId?.ToString() ?? "",
            Surface = surfaceId?.ToString() ?? "",
            EquipmentId = equipmentID?.ToString() ?? "",
            AssetType = assetTypeId?.ToString() ?? "",
            LastInspectionDate = lastInspectionDt,
            NextInspectionDate = nextInspectionDt,
            inspection_observation = InspectionObservationField?.Text?.Trim() ?? "",
            inspection_recommendation = InspectionRecommendationField?.Text?.Trim() ?? "",
            InspectionType = inspectionTypeJson,
            Facility = FacilityField?.Text?.Trim() ?? "",
            DH = DHField?.Text?.Trim() ?? "",
            SerialNumber = SerialNumberField?.Text?.Trim() ?? "",
            CRN = CRNField?.Text?.Trim() ?? "",
            NationalBoard = NationalBoardField?.Text?.Trim() ?? "",
            EquipmentDescription = EquipmentDescriptionField?.Text?.Trim() ?? "",
            EquipmentCategory = EquipmentCategoryField?.Text?.Trim() ?? "",
            Manufacturer = ManufacturerField?.Text?.Trim() ?? "",
            DateBuilt = dateBuilt,
            Manway = MawpField?.Text?.Trim() ?? "",
            ANumber = ANumberField?.Text?.Trim() ?? "",
            Service = SerivceField?.Text?.Trim() ?? "",
            Status = statusValue
        };

        // Check if online or offline
        if (NetworkService.Instance.IsConnectedToInternet())
        {
            // Try to add asset to server first
            bool serverSuccess = await AddAssetToServerAsync(asset);
            if (!serverSuccess)
            {
                MessageBox.Show("Failed to add asset to server. Operation cancelled.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
        else
        {
            // Add to CachedAssetsAdded for server sync later
            try
            {
                var cachedAssetsAdded = Properties.Settings.Default.CachedAssetsAdded;
                var cachedAssetsAddedList = new List<Asset>();

                if (!string.IsNullOrEmpty(cachedAssetsAdded))
                {
                    cachedAssetsAddedList = JsonConvert.DeserializeObject<List<Asset>>(cachedAssetsAdded) ?? new List<Asset>();
                }

                cachedAssetsAddedList.Add(asset);

                string jsonDataAdded = JsonConvert.SerializeObject(cachedAssetsAddedList);
                Properties.Settings.Default.CachedAssetsAdded = jsonDataAdded;
                Properties.Settings.Default.Save();

                MessageBox.Show("Asset saved to pending cache for sync when online", "Offline Mode", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save asset in offline mode: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        // Create view model for UI update
        var assetViewModel = new AssetViewModel
        {
            Client = client?.name ?? selectedClient?.Content?.ToString() ?? "",
            EquipmentId = asset.EquipmentId,
            AssetType = assetType?.title ?? selectAssetType?.Content?.ToString() ?? "",
            last_inspection_date = LastInspectionDatePicker?.SelectedDate.HasValue == true
                ? DateOnly.FromDateTime(LastInspectionDatePicker.SelectedDate.Value)
                : null,
            next_inspection_date = NextInspectionDatePicker?.SelectedDate.HasValue == true
                ? DateOnly.FromDateTime(NextInspectionDatePicker.SelectedDate.Value)
                : null,
            Facility = asset.Facility,
            Surface = surface?.surface_name ?? selectedSurface?.Content?.ToString() ?? "",
            DH = asset.DH,
            SerialNumber = asset.SerialNumber,
            CRN = asset.CRN,
            NationalBoard = asset.NationalBoard,
            EquipmentDescription = asset.EquipmentDescription,
            EquipmentCategory = asset.EquipmentCategory,
            Manufacturer = asset.Manufacturer,
            DateBuilt = dateBuilt,
            Manway = asset.Manway,
            ANumber = asset.ANumber,
            Service = asset.Service,
            Status = asset.Status,
            InspectionType = asset.InspectionType
        };

        // Update main cache with the new asset
        UpdateMainCacheWithNewAsset(assetViewModel);

        // Notify success
        AssetAdded?.Invoke(this, assetViewModel);
        
        if (NetworkService.Instance.IsConnectedToInternet())
        {
            MessageBox.Show("Asset added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        if (closePopup)
            PopupClosed?.Invoke(this, EventArgs.Empty);

        if (resetForm)
            ResetForm();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error in AddAssetInternal: {ex.Message}\n\nStack Trace: {ex.StackTrace}", "Critical Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}


private void UpdateMainCacheWithNewAsset(AssetViewModel assetViewModel)
{
    try
    {
        var cachedAssets = Properties.Settings.Default.CachedAssets;
        var cachedAssetsList = new List<AssetViewModel>();

        if (!string.IsNullOrEmpty(cachedAssets))
        {
            cachedAssetsList = JsonConvert.DeserializeObject<List<AssetViewModel>>(cachedAssets) ?? new List<AssetViewModel>();
        }

        // Check if asset already exists (by EquipmentId)
        if (!cachedAssetsList.Any(a => a.EquipmentId?.Equals(assetViewModel.EquipmentId, StringComparison.OrdinalIgnoreCase) == true))
        {
            cachedAssetsList.Add(assetViewModel);

            string jsonData = JsonConvert.SerializeObject(cachedAssetsList);
            Properties.Settings.Default.CachedAssets = jsonData;
            Properties.Settings.Default.Save();
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewAsset] Exception: {ex}");
    }
}

        private void ResetForm()
        {
            try
            {
                if (clientCombobox != null) clientCombobox.SelectedIndex = -1;
                if (equipmentIDField != null) equipmentIDField.Text = string.Empty;
                if (assettypeCombobox != null) assettypeCombobox.SelectedIndex = -1;
                if (LastInspectionDatePicker != null) LastInspectionDatePicker.SelectedDate = null;
                if (NextInspectionDatePicker != null) NextInspectionDatePicker.SelectedDate = null;
                if (InspectionObservationField != null) InspectionObservationField.Text = string.Empty;
                if (InspectionRecommendationField != null) InspectionRecommendationField.Text = string.Empty;
                if (InspectionTypeField != null) InspectionTypeField.ClearSelection();
                if (FacilityField != null) FacilityField.Text = string.Empty;
                if (DHField != null) DHField.Text = string.Empty;
                if (SerialNumberField != null) SerialNumberField.Text = string.Empty;
                if (CRNField != null) CRNField.Text = string.Empty;
                if (NationalBoardField != null) NationalBoardField.Text = string.Empty;
                if (EquipmentDescriptionField != null) EquipmentDescriptionField.Text = string.Empty;
                if (EquipmentCategoryField != null) EquipmentCategoryField.Text = string.Empty;
                if (ManufacturerField != null) ManufacturerField.Text = string.Empty;
                if (DateBuiltPicker != null) DateBuiltPicker.SelectedDate = null;
                if (MawpField != null) MawpField.Text = string.Empty;
                if (ANumberField != null) ANumberField.Text = string.Empty;
                if (SerivceField != null) SerivceField.Text = string.Empty;
                if (statusesCombobox != null) statusesCombobox.SelectedIndex = -1;
                if (surfaceCombobox != null) surfaceCombobox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resetting form: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            try
            {
                PopupClosed?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in cancel click: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnBorderMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (Parent is UIElement parent)
                {
                    Window.GetWindow(parent)?.DragMove();
                }
            }
            catch (Exception ex)
            {
                // Silently handle drag move errors
                Debug.WriteLine($"Error in drag move: {ex.Message}");
            }
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            // Disabled: no automatic scrolling
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in OnPropertyChanged: {ex.Message}");
            }
        }


        public async Task<bool> SyncCachedAssetsAsync()
{
    try
    {
        var cachedAssetsAdded = Properties.Settings.Default.CachedAssetsAdded;
        if (string.IsNullOrEmpty(cachedAssetsAdded))
            return true; // Nothing to sync

        var cachedAssetsList = JsonConvert.DeserializeObject<List<Asset>>(cachedAssetsAdded);
        if (cachedAssetsList == null || !cachedAssetsList.Any())
            return true; // Nothing to sync

        var successfulSyncs = new List<Asset>();
        
        foreach (var asset in cachedAssetsList)
        {
            try
            {
                bool success = await AddAssetToServerAsync(asset);
                if (success)
                {
                    successfulSyncs.Add(asset);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SyncCachedAssetsAsync] Error syncing asset {asset.EquipmentId}: {ex}");
                // Continue with other assets
            }
        }

        // Remove successfully synced assets from cache
        if (successfulSyncs.Any())
        {
            var remainingAssets = cachedAssetsList.Except(successfulSyncs).ToList();
            
            if (remainingAssets.Any())
            {
                string jsonDataRemaining = JsonConvert.SerializeObject(remainingAssets);
                Properties.Settings.Default.CachedAssetsAdded = jsonDataRemaining;
            }
            else
            {
                Properties.Settings.Default.CachedAssetsAdded = "";
            }
            
            Properties.Settings.Default.Save();
            
            MessageBox.Show($"Successfully synced {successfulSyncs.Count} cached assets to server", 
                          "Sync Complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        return successfulSyncs.Count == cachedAssetsList.Count; // True if all synced successfully
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error syncing cached assets: {ex.Message}", "Sync Error", MessageBoxButton.OK, MessageBoxImage.Error);
        return false;
    }
}

        private async Task<bool> AddAssetToServerAsync(Asset asset)
        {
            string apiUrl = "https://app.essetrack.com/report/apis/index.php";
            string token = "";
            try
            {
                token = Properties.Settings.Default.Token;
                if (string.IsNullOrEmpty(token))
                {
                    MessageBox.Show("Authentication token is missing. Please login again.", "Authentication Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting token: {ex.Message}", "Authentication Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Set timeout
                    client.Timeout = TimeSpan.FromMinutes(2);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    using (var form = new MultipartFormDataContent())
                    {
                        // Create a dictionary to show what we're sending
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
                        // Show what data we're sending
                        string debugData = string.Join("\n", formData.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
                        // Add all form content
                        foreach (var kvp in formData)
                        {
                            form.Add(new StringContent(kvp.Value), kvp.Key);
                        }
                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        string responseContent = await response.Content.ReadAsStringAsync();
                        if (!response.IsSuccessStatusCode)
                        {
                            MessageBox.Show($"Server returned error status: {response.StatusCode}\nResponse: {responseContent}", "Server Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }
                        try
                        {
                            var apiResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);

                            if (apiResponse == null)
                            {
                                MessageBox.Show("Server returned empty or invalid JSON response", "Server Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                return false;
                            }
                            //check if the response indicates success message from the server is "Company asset created successfully."
                            if (apiResponse.status == 0 && apiResponse.data != null && apiResponse.data.message == "Company asset created successfully." && apiResponse.data.data != null)
                            {
                                return true;
                            }
                            else
                            {
                                string errorMessage = apiResponse.data?.message?.ToString() ?? "Unknown error occurred";
                                MessageBox.Show($"Failed to add asset: {errorMessage}", "Server Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                return false;
                            }
                        }
                        catch (JsonException jsonEx)
                        {
                            MessageBox.Show($"Error parsing server response: {jsonEx.Message}\nResponse: {responseContent}", "Parse Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }
                    }
                }
            }
            catch (HttpRequestException httpEx)
            {
                MessageBox.Show($"Network error: {httpEx.Message}", "Network Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            catch (TaskCanceledException tcEx)
            {
                MessageBox.Show($"Request timeout: {tcEx.Message}", "Timeout Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error sending to server: {ex.Message}\n\nStack Trace: {ex.StackTrace}", "Server Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
        private void ClientComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
                {
                    Client = selectedItem.Content?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in ClientComboBox_SelectionChanged: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AssetTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
                {
                    AssetType = selectedItem.Content?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in AssetTypeComboBox_SelectionChanged: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void StatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
                {
                    Status = selectedItem.Content?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in StatusComboBox_SelectionChanged: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SurfaceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem selectedItem)
                {
                    Surface = selectedItem.Content?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in SurfaceComboBox_SelectionChanged: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void EquipmentIdTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (sender is TextBox textBox)
                {
                    EquipmentId = textBox.Text;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in EquipmentIdTextBox_TextChanged: {ex.Message}", "Debug", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        public async void getAssetType()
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
                        form.Add(new StringContent("getAllAssetTypes"), "action");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        var assetTypeResponse = JsonConvert.DeserializeObject<AssetTypeResponse>(json);

                        if (assetTypeResponse.data == null || !assetTypeResponse.data.Any())
                        {
                            MessageBox.Show($"No Districts found. Server message: {assetTypeResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }

                        foreach (var iter in assetTypeResponse.data)
                        {

                            this.assetTypeApis.Add(iter);
                            assettypeCombobox.Items.Add(new ComboBoxItem { Content = iter.title, Tag = iter.id });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load Districts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async void getClients()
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
                        form.Add(new StringContent("getAllClientsbyCompanyID"), "action");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        var clientResponse = JsonConvert.DeserializeObject<ClientResponseApi>(json);

                        if (clientResponse.data == null || !clientResponse.data.Any())
                        {
                            MessageBox.Show($"No clients found. Server message: {clientResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }

                        foreach (var iter in clientResponse.data)
                        {
                            this.Clients.Add(iter);
                            clientCombobox.Items.Add(new ComboBoxItem { Content = iter.name, Tag = iter.id });
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load Districts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async void getSurfaces()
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
                        form.Add(new StringContent("getAllSurfaces"), "action");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        var surfaceResponse = JsonConvert.DeserializeObject<SurfaceApiResponse>(json);

                        if (surfaceResponse.data == null || !surfaceResponse.data.Any())
                        {
                            MessageBox.Show($"No clients found. Server message: {surfaceResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                        foreach (var iter in surfaceResponse.data)
                        {

                            this.Surfaces.Add(iter);
                            surfaceCombobox.Items.Add(new ComboBoxItem { Content = iter.surface_name, Tag = iter.id });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load clients: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        public void setStatus()
        {
            statusesCombobox.Items.Add(new ComboBoxItem { Content = "in-service" });
            statusesCombobox.Items.Add(new ComboBoxItem { Content = "out-of-service" });
            statusesCombobox.Items.Add(new ComboBoxItem { Content = "disconnected" });
        }


        private bool CheckAssetExistsInCache(string equipmentId)
{
    try
    {
        // Check in main cached assets
        var cachedAssets = Properties.Settings.Default.CachedAssets;
        if (!string.IsNullOrEmpty(cachedAssets))
        {
            var cachedAssetsList = JsonConvert.DeserializeObject<List<AssetViewModel>>(cachedAssets);
            if (cachedAssetsList != null && cachedAssetsList.Any(a => 
                string.Equals(a.EquipmentId, equipmentId, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
        }

        // Check in pending cached assets (offline additions)
        var cachedAssetsAdded = Properties.Settings.Default.CachedAssetsAdded;
        if (!string.IsNullOrEmpty(cachedAssetsAdded))
        {
            var cachedAssetsAddedList = JsonConvert.DeserializeObject<List<Asset>>(cachedAssetsAdded);
            if (cachedAssetsAddedList != null && cachedAssetsAddedList.Any(a => 
                string.Equals(a.EquipmentId, equipmentId, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
        }

        return false;
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Error checking asset existence in cache: {ex.Message}");
        return false;
    }
}
    }

}