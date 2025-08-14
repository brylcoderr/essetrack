using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using Front_essetrack.payload.modelView;
using System.Threading.Tasks;
using Front_essetrack.Services;
using Front_essetrack.Properties;

namespace Front_essetrack.Views
{
    /// <summary>
    /// Logique d'interaction pour AssetsTypePage.xaml
    /// </summary>
    public partial class AssetsTypePage : Page, INotifyPropertyChanged
    {
        private List<AssetTypeViewModel> _allAssetTypes;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;

        public event PropertyChangedEventHandler PropertyChanged;
        
        public ObservableCollection<AssetTypeViewModel> DisplayedAssetTypes { get; set; }
        public ObservableCollection<PaginationNumber> PaginationNumbers { get; set; }
        public string PaginationText { get; set; }
        
        private string _searchText;
        public string SearchText { get => _searchText; set { _searchText = value; OnFilterChanged(); } }

        public AssetsTypePage()
        {
            _allAssetTypes = new List<AssetTypeViewModel>();
            DisplayedAssetTypes = new ObservableCollection<AssetTypeViewModel>();
            PaginationNumbers = new ObservableCollection<PaginationNumber>();

            InitializeComponent();
            DataContext = this;

            if (NetworkService.Instance.IsConnectedToInternet())
            {
                LoadData();
            }
            else
            {
                LoadDatafromCache();
            }
        }

        private async void LoadData()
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
                        var apiResponse = JsonConvert.DeserializeObject<AssetTypeResponse>(json);

                        if (apiResponse?.data != null)
                        {
                            _allAssetTypes = apiResponse.data.Select(a => new AssetTypeViewModel
                            {
                                Id = a.id,
                                AssetTypeName = a.title
                            }).ToList();
                            SaveDataToCache(_allAssetTypes);
                        }
                    }
                    UpdateAssetTypesList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load asset types: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                LoadDatafromCache();
            }
        }

        private void SaveDataToCache(List<AssetTypeViewModel> assetTypes)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(assetTypes);
                Properties.Settings.Default.CachedAssetTypes = jsonData;
                Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save asset types to cache: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDatafromCache()
        {
            string cachedData = Properties.Settings.Default.CachedAssetTypes;
            if (!string.IsNullOrEmpty(cachedData))
            {
                try
                {
                    var cachedAssetTypes = JsonConvert.DeserializeObject<List<AssetTypeViewModel>>(cachedData);
                    if (cachedAssetTypes != null)
                    {
                        _allAssetTypes = cachedAssetTypes;
                        UpdateAssetTypesList();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load cached asset types: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void OnFilterChanged()
        {
            _currentPage = 1;
            UpdateAssetTypesList();
        }

        private void UpdateAssetTypesList()
        {
            if (_allAssetTypes == null) return;

            IEnumerable<AssetTypeViewModel> filteredAssetTypes = _allAssetTypes;

            if (!string.IsNullOrEmpty(SearchText))
                filteredAssetTypes = filteredAssetTypes.Where(a => a.AssetTypeName != null && a.AssetTypeName.ToLower().Contains(SearchText.ToLower()));

            var paginatedAssetTypes = filteredAssetTypes.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
            
            DisplayedAssetTypes.Clear();
            paginatedAssetTypes.ForEach(a => DisplayedAssetTypes.Add(a));

            UpdatePagination(filteredAssetTypes.Count());
            OnPropertyChanged(nameof(DisplayedAssetTypes));
        }
        
        private void UpdatePagination(int totalItems)
        {
            _totalPages = (int)Math.Ceiling(totalItems / (double)_pageSize);
            _currentPage = Math.Max(1, Math.Min(_currentPage, _totalPages == 0 ? 1 : _totalPages));
            int startItem = totalItems > 0 ? ((_currentPage - 1) * _pageSize) + 1 : 0;
            int endItem = Math.Min(_currentPage * _pageSize, totalItems);

            PaginationText = $"{startItem}-{endItem} of {totalItems}";
            
            PaginationNumbers.Clear();
            for (int i = 1; i <= _totalPages; i++)
            {
                PaginationNumbers.Add(new PaginationNumber { Number = i, IsCurrentPage = i == _currentPage });
            }

            OnPropertyChanged(nameof(PaginationText));
            OnPropertyChanged(nameof(PaginationNumbers));
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e) => SearchText = (sender as TextBox)?.Text;
        
        private void OnPageSizeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem item)
            {
                string contentValue = (item.Content as TextBlock)?.Text ?? item.Content?.ToString();

                if (int.TryParse(contentValue, out int newSize))
                {
                    _pageSize = newSize;
                    OnFilterChanged();
                }
            }
        }
        
        private void OnPreviousPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1) { _currentPage--; UpdateAssetTypesList(); }
        }

        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages) { _currentPage++; UpdateAssetTypesList(); }
        }

        private void OnPageNumberClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is PaginationNumber page)
            {
                _currentPage = page.Number;
                UpdateAssetTypesList();
            }
        }

        // private void OnAddAssetTypeClick(object sender, RoutedEventArgs e)
        // {
        //     var addAssetTypePopup = new AddAssetsTypePopup();
        //     addAssetTypePopup.AssetTypeCreated += (s, ev) =>
        //     {
        //         if (NetworkService.Instance.IsConnectedToInternet())
        //         {
        //             LoadData();
        //         }
        //         else
        //         {
        //             LoadDatafromCache();
        //         }
        //     };

        //     var window = new Window
        //     {
        //         Title = "Add Asset Type",
        //         Content = addAssetTypePopup,
        //         SizeToContent = SizeToContent.WidthAndHeight,
        //         WindowStyle = WindowStyle.None,
        //         AllowsTransparency = true,
        //         Background = System.Windows.Media.Brushes.Transparent,
        //         WindowStartupLocation = WindowStartupLocation.CenterOwner,
        //         Owner = Window.GetWindow(this)
        //     };
        //     window.ShowDialog();
        // }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class AssetType : INotifyPropertyChanged
    {
        private string _title;
        private bool _isSelected;
        private ObservableCollection<Asset> _assets;

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }

        public ObservableCollection<Asset> Assets
        {
            get => _assets ?? (_assets = new ObservableCollection<Asset>());
            set
            {
                _assets = value;
                OnPropertyChanged(nameof(Assets));
            }
        }

        public int AssetsCount => Assets?.Count ?? 0;

        public void AddAsset(Asset asset)
        {
            if (asset == null) return;
            
            // Check if this asset is already linked to this asset type
            if (Assets.Any(a => a.EquipmentId.Equals(asset.EquipmentId, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Asset with Equipment ID '{asset.EquipmentId}' is already linked to this asset type.");
            }

            Assets.Add(asset);
            OnPropertyChanged(nameof(AssetsCount));
        }

        public void RemoveAsset(Asset asset)
        {
            if (asset == null) return;
            
            if (Assets.Remove(asset))
            {
                OnPropertyChanged(nameof(AssetsCount));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}