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
            InspectionTypes = new ObservableCollection<string> { "VE", "VI", "UT", "MT", "PT", "INVENTORY" };
            getAssetType();
            getClients();
            getSurfaces();
            setStatus();
        }

        private void InitializeInspectionTypeComboBox()
        {
            if (InspectionTypeField != null)
            {
                InspectionTypeField.SetItems(InspectionTypes);
            }
        }

        private void AddAssetsPopup_Loaded(object sender, RoutedEventArgs e)
        {
            MainScrollViewer?.ScrollToVerticalOffset(0);
            InitializeInspectionTypeComboBox();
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
                OnPropertyChanged(nameof(AssetType));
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
            var selectedClient = clientCombobox.SelectedItem as ComboBoxItem; // must be required
            var selectAssetType = assettypeCombobox.SelectedItem as ComboBoxItem;// must be required
            var selectedStatuses = statusesCombobox.SelectedItem as ComboBoxItem;// must be required
            var selectedSurface = surfaceCombobox.SelectedItem as ComboBoxItem;// must be required
            var equipmentID = equipmentIDField.Text.Trim();// must be required
            var lastInspectionDt = LastInspectionDatePicker.Text.Trim();
            var nextInspectionDt = NextInspectionDatePicker.Text.Trim();
            var inspectionObservation = InspectionObservationField?.Text?.Trim() ?? "";
            var inspectionRecommendation = InspectionRecommendationField.Text.Trim();
            var selectedInspectionTypes = InspectionTypeField?.SelectedItems?.Cast<string>().ToList() ?? new List<string>();
            string inspectionTypeJson = JsonConvert.SerializeObject(selectedInspectionTypes);


            var facility = FacilityField.Text.Trim();
            var dh = DHField.Text.Trim();
            var serialNumber = SerialNumberField.Text.Trim();
            var crn = CRNField.Text.Trim();
            var nationalBoard = NationalBoardField.Text.Trim();
            var equipDescription = EquipmentDescriptionField.Text.Trim();
            var equipCategory = EquipmentCategoryField.Text.Trim();
            var manufacturer = ManufacturerField.Text.Trim();
            var dateBuilt = DateBuiltPicker.Text.Trim();
            var mwap = MawpField.Text.Trim();
            var anumber = ANumberField.Text.Trim();
            var service = SerivceField.Text.Trim();
            MessageBox.Show("inspection type : " + inspectionTypeJson + " \n Client : " + selectedClient.Content.ToString());
            bool IsEmpty(string value) => string.IsNullOrWhiteSpace(value);

            if (
                IsEmpty(equipmentID) ||
                IsEmpty(selectedClient.Content.ToString()) ||
                IsEmpty(selectAssetType.Content.ToString()) ||
                IsEmpty(selectedStatuses.Content.ToString()) ||
                IsEmpty(selectedSurface.Content.ToString())
                )
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var client = this.Clients.FirstOrDefault(c => c.name == selectedClient?.Content.ToString())!;
            var assetType = this.assetTypeApis.FirstOrDefault(c => c.title == selectAssetType?.Content.ToString())!;
            var status = AllStatuses.FirstOrDefault(s => s == selectedStatuses?.Content.ToString());
            var surface = this.Surfaces.FirstOrDefault(c => c.surface_name == selectedSurface?.Content.ToString())!;
            var asset = new Asset
            {
                Client = client.id.ToString(),
                Surface = surface.id.ToString(),
                EquipmentId = equipmentID,
                AssetType = assetType.ToString(),
                LastInspectionDate = lastInspectionDt,
                NextInspectionDate = nextInspectionDt,
                inspection_observation = inspectionObservation,
                inspection_recommendation = inspectionRecommendation,
                InspectionType = inspectionTypeJson ?? "",
                Facility = facility ?? "",
                DH = dh ?? "",
                SerialNumber = serialNumber ?? "",
                CRN = crn ?? "",
                NationalBoard = nationalBoard ?? "",
                EquipmentDescription = equipDescription ?? "",
                EquipmentCategory = equipCategory ?? "",
                Manufacturer = manufacturer ?? "",
                DateBuilt = dateBuilt,
                Manway = mwap ?? "",
                ANumber = anumber ?? "",
                Service = service,
                Status = selectedStatuses?.Content.ToString(),
            };
            await AddAssetToServerAsync(asset);
            var assetViewModel = new Front_essetrack.payload.modelView.AssetViewModel
            {
                Client = asset.Client,
                EquipmentId = asset.EquipmentId,
                AssetType = asset.AssetType,
                last_inspection_date = Front_essetrack.Views.AssetsPage.ParseDate(asset.LastInspectionDate),
                next_inspection_date = Front_essetrack.Views.AssetsPage.ParseDate(asset.NextInspectionDate),
                Facility = asset.Facility,
                Surface = asset.Surface,
                DH = asset.DH,
                SerialNumber = asset.SerialNumber,
                CRN = asset.CRN,
                NationalBoard = asset.NationalBoard,
                EquipmentDescription = asset.EquipmentDescription,
                EquipmentCategory = asset.EquipmentCategory,
                Manufacturer = asset.Manufacturer,
                DateBuilt = asset.DateBuilt,
                Manway = asset.Manway,
                ANumber = asset.ANumber,
                Service = asset.Service,
                Status = asset.Status,
                InspectionType = asset.InspectionType
            };
            AssetAdded?.Invoke(this, assetViewModel);
            if (closePopup)
                PopupClosed?.Invoke(this, EventArgs.Empty);
            if (resetForm)
            {
                clientCombobox.SelectedIndex = 0;
                equipmentIDField.Text = string.Empty;
                assettypeCombobox.SelectedIndex = 0;
                LastInspectionDatePicker.SelectedDate = null;
                NextInspectionDatePicker.SelectedDate = null;
                InspectionObservationField.Text = string.Empty;
                InspectionRecommendationField.Text = string.Empty;
                InspectionTypeField.ClearSelection();
                FacilityField.Text = string.Empty;
                DHField.Text = string.Empty;
                SerialNumberField.Text = string.Empty;
                CRNField.Text = string.Empty;
                NationalBoardField.Text = string.Empty;
                EquipmentDescriptionField.Text = string.Empty;
                EquipmentCategoryField.Text = string.Empty;
                ManufacturerField.Text = string.Empty;
                DateBuiltPicker.SelectedDate = null;
                MawpField.Text = string.Empty;
                ANumberField.Text = string.Empty;
                SerivceField.Text = string.Empty;
                statusesCombobox.SelectedIndex = 0;
            }
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            PopupClosed?.Invoke(this, EventArgs.Empty);
        }

        private void OnBorderMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (Parent is UIElement parent)
            {
                Window.GetWindow(parent)?.DragMove();
            }
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            // Désactivé : ne force plus aucun scroll automatique
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private async Task AddAssetToServerAsync(Asset asset)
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
                        form.Add(new StringContent("add_asset"), "action");
                        form.Add(new StringContent(asset.Client.ToString()), "client_id");
                        form.Add(new StringContent(asset.EquipmentId.ToString()), "equipment_id");
                        form.Add(new StringContent(asset.Surface.ToString()), "surface_id");
                        form.Add(new StringContent(asset.AssetType.ToString()), "asset_type_id");
                        form.Add(new StringContent(asset.LastInspectionDate.ToString()), "last_inspection_date");
                        form.Add(new StringContent(asset.NextInspectionDate.ToString()), "next_inspection_date");
                        form.Add(new StringContent(asset.inspection_observation.ToString()), "inspection_observation");
                        form.Add(new StringContent(asset.inspection_recommendation.ToString()), "inspection_recommendation");
                        form.Add(new StringContent(asset.InspectionType.ToString()), "inspection_type");
                        form.Add(new StringContent(asset.Facility.ToString()), "facility");
                        form.Add(new StringContent(asset.DH.ToString()), "dh");
                        form.Add(new StringContent(asset.SerialNumber.ToString()), "serial_number");
                        form.Add(new StringContent(asset.CRN.ToString()), "crn");
                        form.Add(new StringContent(asset.NationalBoard.ToString()), "national_board");
                        form.Add(new StringContent(asset.EquipmentDescription.ToString()), "equipement_description");
                        form.Add(new StringContent(asset.EquipmentCategory.ToString()), "equipement_category");
                        form.Add(new StringContent(asset.Manufacturer.ToString()), "manufacturer");
                        form.Add(new StringContent(asset.DateBuilt.ToString()), "date_built");
                        form.Add(new StringContent(asset.Manway.ToString()), "manway");
                        form.Add(new StringContent(asset.ANumber.ToString()), "a_number");
                        form.Add(new StringContent(asset.Status.ToString()), "status");
                        form.Add(new StringContent(asset.Service.ToString()), "service");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        MessageBox.Show("asset added successfully to the server!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add asset to the server: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
                            clientCombobox.Items.Add(new ComboBoxItem { Content = iter.name });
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
                            surfaceCombobox.Items.Add(new ComboBoxItem { Content = iter.surface_name });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load clients: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
                            assettypeCombobox.Items.Add(new ComboBoxItem { Content = iter.title });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load Districts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void setStatus()
        {
            statusesCombobox.Items.Add(new ComboBoxItem { Content = "in-service" });
            statusesCombobox.Items.Add(new ComboBoxItem { Content = "out-of-service" });
            statusesCombobox.Items.Add(new ComboBoxItem { Content = "disconnected" });
        }
        private void ClientComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }
    }

}