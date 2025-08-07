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

namespace Front_essetrack.Views
{
    /// <summary>
    /// Logique d'interaction pour AddDistrictPopup.xaml
    /// </summary>
    public partial class AddDistrictPopup : UserControl
    {
        private readonly AppDbContext _dbContext;
        public event EventHandler<District> DistrictAdded;
        public  List<ClientApi> clientsData = new List<ClientApi>();
        public AddDistrictPopup()
        {
            InitializeComponent();
            _dbContext = new AppDbContext();
            LoadClients();
        }

        private async void LoadClients()
        {
            /* try
             {
                 var clients = _dbContext.Districts
                     .Select(d => d.client)
                     .Where(c => c != null)
                     .Distinct()
                     .OrderBy(c => c)
                     .ToList();

                 ClientComboBox.Items.Clear();
                 foreach (var client in clients)
                 {
                     ClientComboBox.Items.Add(new ComboBoxItem { Content = client });
                 }
             }
             catch (Exception ex)
             {
                 MessageBox.Show($"Error loading clients: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
             }*/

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

                        var apiResponse = JsonConvert.DeserializeObject<ClientResponseApi>(json);

                        if (apiResponse.data == null || !apiResponse.data.Any())
                        {
                            MessageBox.Show($"No Areas found. Server message: {apiResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                        /*MessageBox.Show($"{jobApiResponse.data[0].type}","Info",MessageBoxButton.OK);*/
                        ObservableCollection<AreaViewModel> assetTypesApis = new ObservableCollection<AreaViewModel>();

                        foreach (var iter in apiResponse.data)
                        {
                            ClientComboBox.Items.Add(new ComboBoxItem { Content = iter.name });
                            this.clientsData.Add(iter);
                        }
                        
                        //AreasGrid.ItemsSource = assetTypesApis;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load Areas: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        private async void OnAddClick(object sender, RoutedEventArgs e)
        {
            var selectedItem = ClientComboBox.SelectedItem as ComboBoxItem;
            var districtName = NameTextBox.Text.Trim();

            if (selectedItem == null || string.IsNullOrWhiteSpace(districtName))
            {
                MessageBox.Show("Please fill in all required fields", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedClientName = selectedItem.Content.ToString()!;

            // Find the client in the list based on the selected name
            var client = this.clientsData.FirstOrDefault(c => c.name == selectedClientName)!;

            if (client == null)
            {
                MessageBox.Show("Selected client not found in the loaded client list.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Create new district
            var district = new District
            {
                clientId = client.id!,
                DistrictName = districtName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            await AddDistrictToServerAsync(district.DistrictName, district.clientId!);
            // Raise event and close the popup
            DistrictAdded?.Invoke(this, district);
            Window.GetWindow(this)?.Close();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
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
            // Cette méthode est nécessaire pour le binding XAML mais n'a pas besoin d'implémentation spécifique
        }

        private async Task AddDistrictToServerAsync(string districtName, int? clientId)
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
                        form.Add(new StringContent("add_district"), "action");
                        form.Add(new StringContent(districtName), "title");
                        form.Add(new StringContent(clientId.ToString()), "client_id");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        MessageBox.Show("District added successfully to the server!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                        // You can deserialize the response if needed:
                        // var result = JsonConvert.DeserializeObject<YourResponseType>(json);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add district to the server: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
