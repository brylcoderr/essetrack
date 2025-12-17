using Front_essetrack.payload.modelView;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Front_essetrack.Views
{
    public partial class CreateAssetNcrPage : Page
    {
        public AssetViewModel Asset { get; set; }
        private string _selectedImagePath;

        public CreateAssetNcrPage(AssetViewModel asset)
        {
            InitializeComponent();
            Asset = asset;
            DataContext = this;
            
            // Set asset in ComboBox and make it readonly
            AssetComboBox.ItemsSource = new[] { Asset.EquipmentId };
            AssetComboBox.SelectedItem = Asset.EquipmentId;
            AssetComboBox.IsEnabled = false;

            CreationDatePicker.SelectedDate = DateTime.Now;
        }

        private void GoToAssetDetails_Click(object sender, MouseButtonEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void ChooseFileButton_Click(object sender, RoutedEventArgs e)
        {
            HandleFileSelection();
        }

        private void DropZone_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            HandleFileSelection();
        }
        
        private void DropZone_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0)
                {
                    _selectedImagePath = files[0];
                    UpdateImagePreview();
                }
            }
        }

        private void HandleFileSelection()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*",
                Title = "Select an Image"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedImagePath = dialog.FileName;
                UpdateImagePreview();
            }
        }

        private void UpdateImagePreview()
        {
            if (string.IsNullOrEmpty(_selectedImagePath) || !File.Exists(_selectedImagePath)) return;
            
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(_selectedImagePath);
                bitmap.EndInit();
                bitmap.Freeze();

                PreviewImage.Source = bitmap;
                PreviewImage.Visibility = Visibility.Visible;
                DropZoneText.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Could not load image: {ex.Message}");
            }
        }

        private void CreateNcrButton_Click(object sender, RoutedEventArgs e)
        {
            // Logic to save the NCR
            System.Diagnostics.Debug.WriteLine("NCR Created (simulation).");
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void CreateAndAddAnotherButton_Click(object sender, RoutedEventArgs e)
        {
            // Logic to save the NCR
            System.Diagnostics.Debug.WriteLine("NCR Created (simulation). Clearing form.");
            // Clear the form to add another
            TitleTextBox.Text = string.Empty;
            NoteTextBox.Text = string.Empty;
            _selectedImagePath = null;
            PreviewImage.Source = null;
            PreviewImage.Visibility = Visibility.Collapsed;
            DropZoneText.Visibility = Visibility.Visible;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
} 