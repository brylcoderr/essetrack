using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Front_essetrack.Models;
using Front_essetrack.database;
using Front_essetrack.payload.modelView;
using Front_essetrack.payload;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Net.Http;
using Front_essetrack.payload.api;
using Front_essetrack.Services;
using System.Threading.Tasks;

namespace Front_essetrack.Views
{
    /// <summary>
    /// Logique d'interaction pour AddDistrictPopup.xaml
    /// </summary>
    public partial class AddDistrictPopup : UserControl
    {
        private readonly AppDbContext _dbContext;
        public event EventHandler<District> DistrictAdded;
        public List<ClientApi> clientsData = new List<ClientApi>();

        public AddDistrictPopup()
        {
            InitializeComponent();
            _dbContext = new AppDbContext();
            LoadClients();
        }

        private async void LoadClients()
        {
            try
            {
                if (NetworkService.Instance.IsConnectedToInternet())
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
                                form.Add(new StringContent("getAllClientsbyCompanyID"));

                                HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                                response.EnsureSuccessStatusCode();

                                string json = await response.Content.ReadAsStringAsync();
                                var apiResponse = JsonConvert.DeserializeObject<ClientResponseApi>(json);

                                if (apiResponse.data == null || !apiResponse.data.Any())
                                {
                                    System.Diagnostics.Debug.WriteLine($"No Clients found. Server message: {apiResponse.message}");
                                    return;
                                }

                                // Clear existing items
                                ClientComboBox.Items.Clear();
                                this.clientsData.Clear();

                                // Add placeholder item
                                ClientComboBox.Items.Add(new ComboBoxItem { Content = "Select a Client", IsEnabled = false });
                                ClientComboBox.SelectedIndex = 0;

                                foreach (var iter in apiResponse.data)
                                {
                                    ClientComboBox.Items.Add(new ComboBoxItem { Content = iter.name });
                                    this.clientsData.Add(iter);
                                }

                                // Cache the clients for offline use
                                CacheClients(apiResponse.data);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[LoadClients][Online] Exception: {ex}");
                        System.Diagnostics.Debug.WriteLine($"Failed to load Clients: {ex.Message}");
                        LoadClientsFromCache();
                    }
                }
                else
                {
                    LoadClientsFromCache();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadClients][General] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"Unexpected error in LoadClients: {ex.Message}");
            }
        }

        private void LoadClientsFromCache()
        {
            try
            {
                string cachedClientsJson = Properties.Settings.Default.CachedClients;
                if (!string.IsNullOrEmpty(cachedClientsJson))
                {
                    var cachedClients = JsonConvert.DeserializeObject<List<ClientApi>>(cachedClientsJson);
                    if (cachedClients != null && cachedClients.Any())
                    {
                        // Clear existing items
                        ClientComboBox.Items.Clear();
                        this.clientsData.Clear();

                        // Add placeholder item
                        ClientComboBox.Items.Add(new ComboBoxItem { Content = "Select a Client", IsEnabled = false });
                        ClientComboBox.SelectedIndex = 0;

                        foreach (var client in cachedClients)
                        {
                            ClientComboBox.Items.Add(new ComboBoxItem { Content = client.name });
                            this.clientsData.Add(client);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LoadClientsFromCache] Exception: {ex}");
                System.Diagnostics.Debug.WriteLine($"Error loading cached clients: {ex.Message}");
            }
        }

        private void CacheClients(List<ClientApi> clients)
        {
            try
            {
                string jsonData = JsonConvert.SerializeObject(clients);
                Properties.Settings.Default.CachedClients = jsonData;
                Properties.Settings.Default.Save();
                
                System.Diagnostics.Debug.WriteLine($"[CacheClients] Cached {clients.Count} clients");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CacheClients] Exception: {ex}");
            }
        }

        private async void OnAddClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = ClientComboBox.SelectedItem as ComboBoxItem;
            var districtName = NameTextBox.Text.Trim();

            if (selectedItem == null || string.IsNullOrWhiteSpace(districtName) || selectedItem.IsEnabled == false)
            {
                System.Diagnostics.Debug.WriteLine("Please fill in all required fields");
                return;
            }

            string selectedClientName = selectedItem.Content?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(selectedClientName))
            {
                System.Diagnostics.Debug.WriteLine("Client name is empty");
                return;
            }

            // Find the client in the list based on the selected name
            var client = this.clientsData.FirstOrDefault(c => c.name == selectedClientName);

            if (client == null)
            {
                System.Diagnostics.Debug.WriteLine("Selected client not found in the loaded client list.");
                return;
            }


            // Create new district
            var district = new District
            {
                clientId = client.id,
                DistrictName = districtName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // Append to unified offline file (always, regardless of online/offline)
            var logData = $"Client: {client.name}\nDistrict Name: {districtName}";
            Front_essetrack.Services.UnifiedOfflineLogger.AppendData("District", logData);

            if (NetworkService.Instance.IsConnectedToInternet())
            {
                bool success = await AddDistrictToServerAsync(district.DistrictName, district.clientId);
                
                if (success)
                {
                    // Save to local database
                    await AddDistrictToDBAsync(district);
                    
                    // Update the main cache with the new district
                    UpdateMainCacheWithNewDistrict(district, client.name);
                    
                    DistrictAdded?.Invoke(this, district);
                    Window.GetWindow(this)?.Close();
                }
            }
            else
            {
                try
                {
                    // Save to local database first
                    await AddDistrictToDBAsync(district);
                    
                    // Add to CachedDistrictsAdded for server sync later
                    var cachedDistrictsAdded = Properties.Settings.Default.CachedDistrictsAdded ?? "[]";
                    var cachedDistrictsAddedList = JsonConvert.DeserializeObject<List<District>>(cachedDistrictsAdded) 
                        ?? new List<District>();

                    // Keep the client information when adding new district
                    cachedDistrictsAddedList.Add(new District
                    {
                        clientId = client.id,
                        DistrictName = districtName,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    });

                    string jsonDataAdded = JsonConvert.SerializeObject(cachedDistrictsAddedList);
                    Properties.Settings.Default.CachedDistrictsAdded = jsonDataAdded;
                    Properties.Settings.Default.Save();
                    
                    System.Diagnostics.Debug.WriteLine($"District saved to pending cache for sync when online");

                    // Update the main cache with the new district
                    UpdateMainCacheWithNewDistrict(district, client.name);

                    DistrictAdded?.Invoke(this, district);
                    Window.GetWindow(this)?.Close();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to save district in offline mode: {ex.Message}");
                }
            }
        }

        private void UpdateMainCacheWithNewDistrict(District district, string clientName)
        {
            try
            {
                var cachedDistricts = Properties.Settings.Default.CachedDistricts ?? "[]";
                var cachedDistrictsList = JsonConvert.DeserializeObject<List<DistrictViewModel>>(cachedDistricts) 
                    ?? new List<DistrictViewModel>();

                // Check if district already exists
                if (!cachedDistrictsList.Any(d => d.DistrictName?.Equals(district.DistrictName, StringComparison.OrdinalIgnoreCase) == true))
                {
                    cachedDistrictsList.Add(new DistrictViewModel
                    {
                        DistrictName = district.DistrictName,
                        ClientName = clientName,
                        IsSelected = false
                    });

                    string jsonData = JsonConvert.SerializeObject(cachedDistrictsList);
                    Properties.Settings.Default.CachedDistricts = jsonData;
                    Properties.Settings.Default.Save();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UpdateMainCacheWithNewDistrict] Exception: {ex}");
            }
        }

        private async Task<bool> AddDistrictToServerAsync(string districtName, int? clientId)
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
                        form.Add(new StringContent("add_district"));
                        form.Add(new StringContent(districtName));
                        
                        if (clientId.HasValue)
                        {
                            form.Add(new StringContent(clientId.Value.ToString()));
                        }

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        string json = await response.Content.ReadAsStringAsync();
                        
                        System.Diagnostics.Debug.WriteLine($"[AddDistrictToServerAsync] Response: {json}");

                        if (response.IsSuccessStatusCode)
                        {
                            try
                            {
                                dynamic jsonResponse = JsonConvert.DeserializeObject(json);
                                if (jsonResponse != null && jsonResponse.status == 0)
                                {
                                    System.Diagnostics.Debug.WriteLine("District added successfully to the server!");
                                    return true;
                                }
                                else if (jsonResponse != null && jsonResponse.message != null)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Server message: {jsonResponse.message}");
                                    return false;
                                }
                            }
                            catch (Exception parseEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"[AddDistrictToServerAsync] Parse error: {parseEx}");
                                System.Diagnostics.Debug.WriteLine("District added but response parsing failed");
                                return true;
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to add District. Status: {response.StatusCode}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to add district to the server: {ex.Message}");
                return false;
            }

            return false;
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private async Task AddDistrictToDBAsync(District district)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    db.Districts.Add(district);
                    await db.SaveChangesAsync();
                    System.Diagnostics.Debug.WriteLine($"[AddDistrictToDBAsync] District saved to database: {district.DistrictName}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AddDistrictToDBAsync] Error adding district to database: {ex.Message}\n{ex.InnerException}");
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window != null)
            {
                window.DragMove();
            }
        }

        private void ClientComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Cette m�thode est n�cessaire pour le binding XAML mais n'a pas besoin d'impl�mentation sp�cifique
        }
    }
}
