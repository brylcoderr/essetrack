using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Front_essetrack.payload.modelView;
using Front_essetrack.payload.api;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace Front_essetrack.Views
{
    public partial class AssignedJobDetailsPage : Page
    {
        private readonly AssignedJobViewModel _job;
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl = "https://app.essetrack.com/report/apis/index.php";
        private readonly string _token;

        public AssignedJobDetailsPage(AssignedJobViewModel job)
        {
            InitializeComponent();
            _job = job;
            _httpClient = new HttpClient();
            _token = Properties.Settings.Default.Token;
            DataContext = job;
            
            // Check if assets are already loaded from JobApi
            if (_job.JobApi?.divided_jobs != null && _job.JobApi.divided_jobs.Any())
            {
                // Assets should already be loaded in the constructor
                var allAssets = new List<AssetApi>();
                foreach (var dividedJob in _job.JobApi.divided_jobs)
                {
                    if (dividedJob.assets != null)
                    {
                        allAssets.AddRange(dividedJob.assets);
                    }
                }
                _job.Assets = allAssets;
                _job.AssetsCount = allAssets.Count;
            }
            else
            {
                // Try to load from cache first, then from API if online
                LoadAssetsFromCacheOrApi();
            }
        }

        private async void LoadAssetsFromCacheOrApi()
        {
            try
            {
                // First try to load job-specific assets from cache
                var jobAssets = LoadJobSpecificAssetsFromCache();
                
                if (jobAssets != null && jobAssets.Count > 0)
                {
                    _job.Assets = jobAssets;
                    _job.AssetsCount = jobAssets.Count;
                    return; // Found job-specific cached assets, we're done
                }
                
                // If no job-specific cache, try to filter from general cache
                var cachedAssets = LoadAssetsFromCache();
                if (cachedAssets != null && cachedAssets.Count > 0)
                {
                    // Filter assets for this specific job
                    var filteredAssets = FilterAssetsForJob(cachedAssets);
                    
                    if (filteredAssets.Count > 0)
                    {
                        _job.Assets = filteredAssets;
                        _job.AssetsCount = filteredAssets.Count;
                        return; // Found filtered cached assets, we're done
                    }
                }
                
                // If no cached assets for this job, try to load from API (online mode)
                await LoadJobAssetsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assets: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private List<AssetApi> LoadJobSpecificAssetsFromCache()
        {
            try
            {
                if (_job.JobApi?.id == null)
                {
                    return new List<AssetApi>();
                }
                
                var jobCache = LoadJobAssetCache();
                var jobId = _job.JobApi.id.ToString();
                
                if (jobCache.ContainsKey(jobId))
                {
                    return jobCache[jobId];
                }
                
                return new List<AssetApi>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading job-specific cached assets: {ex.Message}");
                return new List<AssetApi>();
            }
        }

        private List<AssetApi> LoadAssetsFromCache()
        {
            try
            {
                var cachedAssetsJson = Properties.Settings.Default.CachedAssets;
                
                if (string.IsNullOrEmpty(cachedAssetsJson))
                {
                    return new List<AssetApi>();
                }
                
                var cachedAssets = JsonConvert.DeserializeObject<List<AssetApi>>(cachedAssetsJson);
                return cachedAssets ?? new List<AssetApi>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading cached assets: {ex.Message}");
                return new List<AssetApi>();
            }
        }

        private List<AssetApi> FilterAssetsForJob(List<AssetApi> allAssets)
        {
            // If we have JobApi with divided_jobs, we can match assets properly
            if (_job.JobApi?.divided_jobs != null && _job.JobApi.divided_jobs.Any())
            {
                var jobAssets = new List<AssetApi>();
                
                // Get asset IDs from the job's divided_jobs
                var jobAssetIds = new HashSet<string>();
                foreach (var dividedJob in _job.JobApi.divided_jobs)
                {
                    if (dividedJob.assets != null)
                    {
                        foreach (var asset in dividedJob.assets)
                        {
                            jobAssetIds.Add(asset.equipment_id);
                        }
                    }
                }
                
                // Filter cached assets to only include those that belong to this job
                foreach (var cachedAsset in allAssets)
                {
                    if (jobAssetIds.Contains(cachedAsset.equipment_id))
                    {
                        jobAssets.Add(cachedAsset);
                    }
                }
                
                return jobAssets;
            }
            
            // If we don't have the job structure, try other filtering methods
            // You might need to add additional properties to link assets to jobs
            
            // Option 1: If AssetApi has a job_id property (you would need to add this)
            // if (_job.JobApi?.id != null)
            // {
            //     return allAssets.Where(a => a.job_id == _job.JobApi.id).ToList();
            // }
            
            // Option 2: If you have a company or facility filter
            // if (!string.IsNullOrEmpty(_job.Company))
            // {
            //     return allAssets.Where(a => a.client_name == _job.Company).ToList();
            // }
            
            // For now, return empty list if we can't properly filter
            // This ensures each job shows its own assets, not all assets
            return new List<AssetApi>();
        }

        private void SaveAssetsToCache(List<AssetApi> assets)
        {
            try
            {
                // Load existing cached assets
                var existingAssets = LoadAssetsFromCache();
                
                // Create a structure to store assets with job association
                var cacheData = LoadJobAssetCache();
                
                // Add current job's assets to cache with job ID association
                if (_job.JobApi?.id != null)
                {
                    var jobId = _job.JobApi.id.ToString();
                    if (!cacheData.ContainsKey(jobId))
                    {
                        cacheData[jobId] = new List<AssetApi>();
                    }
                    
                    // Clear existing assets for this job and add new ones
                    cacheData[jobId] = assets;
                }
                
                // Merge all assets from all jobs into the main cache
                var allAssets = new List<AssetApi>(existingAssets);
                
                foreach (var asset in assets)
                {
                    // Check if asset already exists (by equipment_id)
                    if (!allAssets.Any(a => a.equipment_id == asset.equipment_id))
                    {
                        allAssets.Add(asset);
                    }
                    else
                    {
                        // Update existing asset
                        var existingAsset = allAssets.First(a => a.equipment_id == asset.equipment_id);
                        var index = allAssets.IndexOf(existingAsset);
                        allAssets[index] = asset;
                    }
                }
                
                // Save both the general cache and the job-specific cache
                var jsonString = JsonConvert.SerializeObject(allAssets);
                Properties.Settings.Default.CachedAssets = jsonString;
                
                // Save job-asset mapping
                var jobCacheString = JsonConvert.SerializeObject(cacheData);
                Properties.Settings.Default.CachedJobAssets = jobCacheString;
                
                Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving assets to cache: {ex.Message}");
            }
        }
        
        private Dictionary<string, List<AssetApi>> LoadJobAssetCache()
        {
            try
            {
                var jobCacheJson = Properties.Settings.Default.CachedJobAssets;
                
                if (string.IsNullOrEmpty(jobCacheJson))
                {
                    return new Dictionary<string, List<AssetApi>>();
                }
                
                var jobCache = JsonConvert.DeserializeObject<Dictionary<string, List<AssetApi>>>(jobCacheJson);
                return jobCache ?? new Dictionary<string, List<AssetApi>>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading job asset cache: {ex.Message}");
                return new Dictionary<string, List<AssetApi>>();
            }
        }

        private async Task LoadJobAssetsAsync()
        {
            try
            {
                // If assets are already loaded from JobApi, no need to fetch again
                if (_job.JobApi != null && _job.Assets != null && _job.Assets.Count > 0)
                {
                    // Assets already loaded from JobApi
                    return;
                }

                // Setup authentication headers
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
                
                // Fetch the assigned job with its assets from the API
                string endpoint = $"{_apiUrl}/jobs/{_job.JobApi?.id ?? 0}/assets";
                
                var response = await _httpClient.GetStringAsync(endpoint);
                
                // First, let's see what the actual response looks like
                System.Diagnostics.Debug.WriteLine($"API Response: {response}");
                
                List<AssetApi> assets = null;
                
                try
                {
                    // Try to deserialize as direct array first
                    assets = JsonConvert.DeserializeObject<List<AssetApi>>(response);
                }
                catch (JsonException)
                {
                    try
                    {
                        // If that fails, try to deserialize as an object with name/value structure
                        var jsonObject = JsonConvert.DeserializeObject<dynamic>(response);
                        
                        // Check if it has a specific property containing the assets array
                        if (jsonObject.data != null)
                        {
                            assets = JsonConvert.DeserializeObject<List<AssetApi>>(jsonObject.data.ToString());
                        }
                        else if (jsonObject.assets != null)
                        {
                            assets = JsonConvert.DeserializeObject<List<AssetApi>>(jsonObject.assets.ToString());
                        }
                        else if (jsonObject.value != null)
                        {
                            assets = JsonConvert.DeserializeObject<List<AssetApi>>(jsonObject.value.ToString());
                        }
                        else
                        {
                            // If it's a wrapped response, try to extract the array
                            string jsonString = jsonObject.ToString();
                            assets = JsonConvert.DeserializeObject<List<AssetApi>>(jsonString);
                        }
                    }
                    catch (Exception)
                    {
                        // Try alternative approach - maybe it's divided_jobs structure
                        var jobWithAssets = JsonConvert.DeserializeObject<JobApi>(response);
                        if (jobWithAssets?.divided_jobs != null)
                        {
                            assets = new List<AssetApi>();
                            foreach (var dividedJob in jobWithAssets.divided_jobs)
                            {
                                if (dividedJob.assets != null)
                                {
                                    assets.AddRange(dividedJob.assets);
                                }
                            }
                        }
                    }
                }
                
                // Update the job's assets collection
                if (assets != null && assets.Count > 0)
                {
                    _job.Assets = assets;
                    _job.AssetsCount = assets.Count;
                    
                    // Save assets to cache for offline use
                    SaveAssetsToCache(assets);
                }
                else
                {
                    _job.Assets = new List<AssetApi>();
                    _job.AssetsCount = 0;
                }
            }
            catch (HttpRequestException httpEx)
            {
                MessageBox.Show($"Network error loading assets: {httpEx.Message}\n\nTrying to load from cache...", "Network Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Fallback to cache when network fails
                var cachedAssets = LoadAssetsFromCache();
                if (cachedAssets.Count > 0)
                {
                    var jobAssets = FilterAssetsForJob(cachedAssets);
                    _job.Assets = jobAssets;
                    _job.AssetsCount = jobAssets.Count;
                }
            }
            catch (JsonException jsonEx)
            {
                MessageBox.Show($"Error parsing assets data: {jsonEx.Message}\n\nThis usually means the API response format is different than expected.\n\nTrying to load from cache...", "Data Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Fallback to cache when parsing fails
                var cachedAssets = LoadAssetsFromCache();
                if (cachedAssets.Count > 0)
                {
                    var jobAssets = FilterAssetsForJob(cachedAssets);
                    _job.Assets = jobAssets;
                    _job.AssetsCount = jobAssets.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading job assets: {ex.Message}\n\nTrying to load from cache...", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Fallback to cache for any other errors
                var cachedAssets = LoadAssetsFromCache();
                if (cachedAssets.Count > 0)
                {
                    var jobAssets = FilterAssetsForJob(cachedAssets);
                    _job.Assets = jobAssets;
                    _job.AssetsCount = jobAssets.Count;
                }
            }
        }

        // Alternative method to get assets from divided_jobs structure
        private async Task<List<AssetApi>> GetJobAssetsFromDividedJobs(int jobId)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
                
                // Get the full job details which should include divided_jobs
                var response = await _httpClient.GetStringAsync($"{_apiUrl}/jobs/{jobId}");
                var jobApi = JsonConvert.DeserializeObject<JobApi>(response);
                
                // Extract assets from divided_jobs
                var allAssets = new List<AssetApi>();
                if (jobApi?.divided_jobs != null)
                {
                    foreach (var dividedJob in jobApi.divided_jobs)
                    {
                        if (dividedJob.assets != null)
                        {
                            allAssets.AddRange(dividedJob.assets);
                        }
                    }
                }
                
                return allAssets;
            }
            catch (Exception)
            {
                return new List<AssetApi>();
            }
        }

        // Method to check if device is online
        private bool IsOnline()
        {
            try
            {
                using (var client = new System.Net.NetworkInformation.Ping())
                {
                    var reply = client.Send("8.8.8.8", 3000);
                    return reply.Status == System.Net.NetworkInformation.IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }

        // Method to clear cached assets (if needed for testing or maintenance)
        public static void ClearAssetCache()
        {
            Properties.Settings.Default.CachedAssets = string.Empty;
            Properties.Settings.Default.Save();
        }

        private void AssignedJobsBreadcrumbLink_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AssignedJobsPage());
        }

        private void Asset_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is AssetApi asset)
            {
                var assetViewModel = CreateAssetViewModel(asset);
                var assetDetailsPage = new AssetPageDetails(assetViewModel, true, _job);
                NavigationService?.Navigate(assetDetailsPage);
            }
        }

        private void InspectButton_Click(object sender, RoutedEventArgs e)
        {
            if (AssetsListView.SelectedItem is AssetApi selectedAsset)
            {
                var assetViewModel = CreateAssetViewModel(selectedAsset);
                NavigationService?.Navigate(new InspectionPage(assetViewModel));
            }
        }

        private void InspectAsset_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is AssetApi asset)
            {
                var assetViewModel = CreateAssetViewModel(asset);
                NavigationService?.Navigate(new InspectionPage(assetViewModel));
            }
        }

        // Helper method to avoid code duplication when creating AssetViewModel
        private AssetViewModel CreateAssetViewModel(AssetApi asset)
        {
            return new AssetViewModel
            {
                EquipmentId = asset.equipment_id,
                EquipmentDescription = asset.equipement_description,
                Facility = asset.facility,
                Surface = asset.surface_title,
                DH = asset.dh,
                SerialNumber = asset.serial_number,
                CRN = asset.crn,
                NationalBoard = asset.national_board,
                EquipmentCategory = asset.equipement_category,
                Manufacturer = asset.manufacturer,
                DateBuilt = asset.date_built,
                Manway = asset.manway,
                Status = asset.status,
                Service = asset.service,
                InspectionType = asset.inspection_type,
                AssetType = asset.asset_type_id?.ToString(),
                last_inspection_date = asset.last_inspection_date,
                next_inspection_date = asset.next_inspection_date,
                ANumber = asset.a_number,
                Client = asset.client_name
            };
        }

        // Clean up resources when page is unloaded
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _httpClient?.Dispose();
        }
    }
}