using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Front_essetrack.payload.modelView;
using Front_essetrack.payload.api;
using System.Collections.Generic;

namespace Front_essetrack.Views
{
    public partial class AssignedJobDetailsPage : Page
    {
        private readonly AssignedJobViewModel _job;

        public AssignedJobDetailsPage(AssignedJobViewModel job)
        {
            InitializeComponent();
            _job = job;
            DataContext = job;
        }

        private void AssignedJobsBreadcrumbLink_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AssignedJobsPage());
        }

        private void Asset_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is AssetApi asset)
            {
                // Convert AssetApi to AssetViewModel for the AssetPageDetails
                var assetViewModel = new AssetViewModel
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

                var assetDetailsPage = new AssetPageDetails(assetViewModel, true, _job);
                NavigationService?.Navigate(assetDetailsPage);
            }
        }

        private void InspectButton_Click(object sender, RoutedEventArgs e)
        {
            if (AssetsListView.SelectedItem is AssetApi selectedAsset)
            {
                // Créer un AssetViewModel à partir de selectedAsset
                var assetViewModel = new AssetViewModel
                {
                    EquipmentId = selectedAsset.equipment_id,
                    EquipmentDescription = selectedAsset.equipement_description,
                    Facility = selectedAsset.facility,
                    Surface = selectedAsset.surface_title,
                    DH = selectedAsset.dh,
                    SerialNumber = selectedAsset.serial_number,
                    CRN = selectedAsset.crn,
                    NationalBoard = selectedAsset.national_board,
                    EquipmentCategory = selectedAsset.equipement_category,
                    Manufacturer = selectedAsset.manufacturer,
                    DateBuilt = selectedAsset.date_built,
                    Manway = selectedAsset.manway,
                    Status = selectedAsset.status,
                    Service = selectedAsset.service,
                    InspectionType = selectedAsset.inspection_type,
                    AssetType = selectedAsset.asset_type_id?.ToString(),
                    last_inspection_date = selectedAsset.last_inspection_date,
                    next_inspection_date = selectedAsset.next_inspection_date,
                    ANumber = selectedAsset.a_number,
                    Client = selectedAsset.client_name
                };
                // Naviguer vers la page d'inspection de cet asset
                NavigationService?.Navigate(new InspectionPage(assetViewModel));
            }
        }

        private void InspectAsset_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is AssetApi asset)
            {
                var assetViewModel = new AssetViewModel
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
                NavigationService?.Navigate(new InspectionPage(assetViewModel));
            }
        }
    }
} 