using Front_essetrack.Models;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Front_essetrack.Views
{
    /// <summary>
    /// Logique d'interaction pour AddAssetsTypePopup.xaml
    /// </summary>
    public partial class AddAssetsTypePopup : UserControl
    {
        public event EventHandler<AssetType> AssetTypeCreated;

        public AddAssetsTypePopup()
        {
            InitializeComponent();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void OnAddClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Please enter a title for the asset type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newAssetType = new AssetType { Title = TitleTextBox.Text };
            AssetTypeCreated?.Invoke(this, newAssetType);
            
            Window.GetWindow(this)?.Close();
        }
    }
}
