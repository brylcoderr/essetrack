using System.Configuration;
using System.Data;
using System.Windows;
using Front_essetrack.database;

namespace Front_essetrack
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            AppDbContext.InitializeDatabase();
        }
    }

}
