
using System.Windows;
using Front_essetrack.payload.modelView;

namespace Front_essetrack.Views
{
    public partial class DetailsWindow : Window
    {
        private readonly DesignInformationViewModel _designInfo;
        private readonly AssetViewModel _asset;
        private readonly ReportViewModel _report;

        public DetailsWindow(AssetViewModel asset, ReportViewModel reportViewModel)
        {
            _asset = asset ?? throw new ArgumentNullException(nameof(asset));
            _report = reportViewModel ?? throw new ArgumentNullException(nameof(reportViewModel));
            _designInfo = new DesignInformationViewModel();

            InitializeComponent();

            // Create a composite view model or set multiple data contexts
            var compositeViewModel = new
            {
                Asset = _asset,
                Report = _report,
                DesignInfo = _designInfo,
                Fitness = new FitnessViewModel(),
                YearsInfo = new YearsInformationViewModel()
            };

            DataContext = compositeViewModel;
        }

        // Automatically save report data when window is closed
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            SaveReportData();
        }

        // Call this method when saving the report (e.g., on Save button click or form submit)
        private void SaveReportData()
        {
            // Compose the report data object (excluding images)
            var reportData = new
            {
                Asset = _asset,
                Report = _report,
                DesignInfo = _designInfo,
                // Add other relevant fields as needed
            };

            if (!Front_essetrack.Services.NetworkService.Instance.IsConnectedToInternet())
            {
                // Save offline if not online
                Front_essetrack.Services.ReportSyncService.SaveReportOffline(reportData);
            }
            else
            {
                // If online, you can call the sync method directly or use the normal API flow
                // (not implemented here to avoid UI changes)
            }
        }

        // Call this method to save a report image (as base64) offline if not online
        private void SaveReportImage(string base64Image, string imageName, int reportId)
        {
            var imageData = new
            {
                report_id = reportId,
                image_name = imageName,
                image_base64 = base64Image
            };

            if (!Front_essetrack.Services.NetworkService.Instance.IsConnectedToInternet())
            {
                Front_essetrack.Services.ReportSyncService.SaveReportImageOffline(imageData);
            }
            else
            {
                // If online, you can call the sync method directly or use the normal API flow
                // (not implemented here to avoid UI changes)
            }
        }
    }
}