using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Front_essetrack.Views
{
    /// <summary>
    /// Interaction logic for Rejected.xaml
    /// </summary>
    public partial class Rejected : Page
    {
        public Rejected()
        {
            InitializeComponent();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Informations détaillées sur ce job rejeté", "À propos", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
