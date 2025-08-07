using System;
using System.Windows;
using System.Windows.Controls;

namespace Front_essetrack.Views
{
    /// <summary>
    /// Logique d'interaction pour Readforeview.xaml
    /// </summary>
    public partial class Readforeview : Page
    {
        public Readforeview()
        {
            InitializeComponent();
        }
        
        private void About_Click(object sender, RoutedEventArgs e)
        {
            // Ici vous pouvez ajouter le code pour afficher plus d'informations sur le job
            MessageBox.Show("Informations détaillées sur ce job", "À propos", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
