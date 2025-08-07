using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Controls.Primitives;
using Front_essetrack.Models;
using Front_essetrack.payload.api;
using Front_essetrack.payload.modelView;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Net.Http;
using Front_essetrack.payload;

namespace Front_essetrack.Views
{
    public partial class AddSurfacePopup : UserControl
    {
        public event EventHandler<Surface> SurfaceCreated;
        public List<AreaApi> areaData = new List<AreaApi>();
        private Point _startPoint;
        private Popup _parentPopup;

        public AddSurfacePopup()
        {
            InitializeComponent();
            LoadAreas();
        }

        private async void LoadAreas()
        {
            /*// Ajoutez vos areas ici
            AreaComboBox.Items.Add(new ComboBoxItem { Content = "Area-01" });
            AreaComboBox.Items.Add(new ComboBoxItem { Content = "Area-02" });
            AreaComboBox.Items.Add(new ComboBoxItem { Content = "Area-03" });
            // ... ajoutez d'autres areas si nécessaire*/
            string apiUrl = "https://app.essetrack.com/report/apis/index.php";
            string token = Properties.Settings.Default.Token;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    using (var form = new MultipartFormDataContent())
                    {
                        form.Add(new StringContent("getAllAreas"), "action");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        var apiResponse = JsonConvert.DeserializeObject<AreaApiResponse>(json);

                        if (apiResponse.data == null || !apiResponse.data.Any())
                        {
                            MessageBox.Show($"No Areas found. Server message: {apiResponse.message}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                        /*MessageBox.Show($"{jobApiResponse.data[0].type}","Info",MessageBoxButton.OK);*/
                        ObservableCollection<AreaViewModel> assetTypesApis = new ObservableCollection<AreaViewModel>();

                        foreach (var iter in apiResponse.data)
                        {
                            AreaComboBox.Items.Add(new ComboBoxItem { Content = iter.area_title });
                            this.areaData.Add(iter);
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

        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _parentPopup = this.Parent as Popup;
            if (_parentPopup != null)
            {
                _startPoint = e.GetPosition(null);
                Mouse.Capture(this);
                e.Handled = true;

                this.MouseMove += OnMouseMove;
                this.MouseLeftButtonUp += OnMouseLeftButtonUp;
            }
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && _parentPopup != null)
            {
                Point currentPoint = e.GetPosition(null);
                Vector offset = currentPoint - _startPoint;

                _parentPopup.HorizontalOffset += offset.X;
                _parentPopup.VerticalOffset += offset.Y;

                _startPoint = currentPoint;
            }
        }

        private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Mouse.Capture(null);
            this.MouseMove -= OnMouseMove;
            this.MouseLeftButtonUp -= OnMouseLeftButtonUp;
        }

        private void AreaComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Gérer le changement de sélection si nécessaire
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private async void OnAddClick(object sender, RoutedEventArgs e)
        {
            /* if (AreaComboBox.SelectedIndex <= 0)
             {
                 MessageBox.Show("Please select an Area", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                 return;
             }

             if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
             {
                 MessageBox.Show("Please enter a Title", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                 return;
             }

             var selectedArea = ((ComboBoxItem)AreaComboBox.SelectedItem).Content.ToString();
             var title = TitleTextBox.Text;*/

            var selectedItem = AreaComboBox.SelectedItem as ComboBoxItem;
            var surfaceName = TitleTextBox.Text.Trim();

            if (selectedItem == null || string.IsNullOrWhiteSpace(surfaceName))
            {
                MessageBox.Show("Please fill in all required fields", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedClientName = selectedItem.Content.ToString()!;

            // Find the client in the list based on the selected name
            var area = this.areaData.FirstOrDefault(c => c.area_title == selectedClientName)!;

            if (area == null)
            {
                MessageBox.Show("Selected client not found in the loaded client list.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Create new district
            var surface = new Surface
            {
                AreaId = area.area_id!,
                SurfaceName = surfaceName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await AddSurfaceToServerAsync(surface.SurfaceName, surface.AreaId!);

            SurfaceCreated?.Invoke(this, surface);

            // Réinitialiser les champs
            AreaComboBox.SelectedIndex = 0;
            TitleTextBox.Text = string.Empty;
            Window.GetWindow(this)?.Close();
        }
        private async Task AddSurfaceToServerAsync(string title, int? area_id)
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
                        form.Add(new StringContent("add_surface"), "action");
                        form.Add(new StringContent(title), "title");
                        form.Add(new StringContent(area_id.ToString()), "area_id");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode();

                        string json = await response.Content.ReadAsStringAsync();

                        MessageBox.Show("Surface added successfully to the server!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                        // You can deserialize the response if needed:
                        // var result = JsonConvert.DeserializeObject<YourResponseType>(json);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add Surface to the server: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class SurfaceCreatedEventArgs : EventArgs
    {
        public string Area { get; }
        public string Title { get; }

        public SurfaceCreatedEventArgs(string area, string title)
        {
            Area = area;
            Title = title;
        }
    }
}
