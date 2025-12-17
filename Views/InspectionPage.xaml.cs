using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Front_essetrack.payload.modelView;
using Front_essetrack.ViewModels;
using Front_essetrack.Models;
using System.Linq;
using Microsoft.Win32;
using System.Windows.Media.Imaging;
using System;
using System.IO;
using System.Windows.Input;
using System.Reflection;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Front_essetrack.Services;

namespace Front_essetrack.Views
{
    public partial class InspectionPage : Page
    {
        private readonly AssignedJobViewModel _job;
        private readonly InspectionViewModel _viewModel;
        private ObservableCollection<VEInspectionRow> _veInspectionRows;
        private string _selectedImagePath;

        public InspectionPage(AssignedJobViewModel job)
        {
            InitializeComponent();
            _job = job;
            
            // Créer et initialiser le ViewModel
            _viewModel = new InspectionViewModel
            {
                District = job.JobApi?.title ?? "",
                Area = "",
                Facility = "",
                Surface = "",
                DH = "",
                EquipmentID = "",
                ANumber = "",
                SN = "",
                CRN = "",
                NationalBoard = "",
                EquipmentType = "",
                EquipmentCategory = "",
                Description = "",
                Service = "",
                Status = job.Status ?? "",
                DateBuilt = "",
                ASMEStamp = "",
                SupportType = "",
                ManwaySize = "",
                SkidNumber = ""
            };

            DataContext = _viewModel;

            // Initialize collections
            _viewModel.Pictures = new ObservableCollection<PictureRow>();

            // Initialiser chaque section avec une seule ligne par défaut
            _viewModel.DesignInfoRows.Clear();
            _viewModel.AddDesignInfoRow();
            _viewModel.PRDInspectionRows.Clear();
            _viewModel.AddPRDInspectionRow();
            _viewModel.PRDObservationRows.Clear();
            _viewModel.AddPRDObservationRow();
            _viewModel.PRDRecommendationRows.Clear();
            _viewModel.AddPRDRecommendationRow();
            _viewModel.VERows.Clear();
            _viewModel.AddVERow();
            _viewModel.ExternalObservationRows.Clear();
            _viewModel.AddExternalObservationRow();
            _viewModel.ExternalRecommendationRows.Clear();
            _viewModel.AddExternalRecommendationRow();
            _viewModel.YearsInfoRows.Clear();
            _viewModel.AddYearsInfoRow();
            _viewModel.FitnessForServiceRows.Clear();
            _viewModel.AddFitnessForServiceRow();
            _viewModel.HeaderBoxItems.Clear();
            _viewModel.AddHeaderBoxRow();
            _viewModel.CMLRows.Clear();
            _viewModel.AddCMLRow();
            _viewModel.PipingCMLRows.Clear();
            _viewModel.AddPipingCMLRow();
            _viewModel.NozzlesCMLRows.Clear();
            _viewModel.AddNozzlesCMLRow();
            _viewModel.FlangeRateRows.Clear();
            _viewModel.AddFlangeRateRow();
            _viewModel.HeaderBoxRows.Clear();
            _viewModel.AddHeaderBoxRow();
            _viewModel.HeaderBoxCMLRows.Clear();
            _viewModel.AddHeaderBoxCMLRow();
            _viewModel.BlockRows.Clear();
            _viewModel.AddBlockRow();
            _viewModel.CommentRows.Clear();
            _viewModel.AddCommentRow();
            _viewModel.DrawingRows.Clear();
            _viewModel.AddDrawingRow();
            _viewModel.VesselCMLRows.Clear();
            _viewModel.AddVesselCMLRow();

            _veInspectionRows = new ObservableCollection<VEInspectionRow>();
            VEInspectionItemsControl.ItemsSource = _veInspectionRows;

            // Ajouter la ligne par défaut
            AddDefaultVEInspectionRow();
        }

        // Nouveau constructeur pour inspection d'un asset seul
        public InspectionPage(AssetViewModel asset)
        {
            InitializeComponent();
            _viewModel = new InspectionViewModel
            {
                Facility = asset.Facility ?? "",
                Surface = asset.Surface ?? "",
                DH = asset.DH ?? "",
                EquipmentID = asset.EquipmentId ?? "",
                ANumber = asset.ANumber ?? "",
                SN = asset.SerialNumber ?? "",
                CRN = asset.CRN ?? "",
                NationalBoard = asset.NationalBoard ?? "",
                EquipmentType = asset.AssetType ?? "",
                EquipmentCategory = asset.EquipmentCategory ?? "",
                Description = asset.EquipmentDescription ?? "",
                Manufacturer = asset.Manufacturer ?? "",
                Service = asset.Service ?? "",
                Status = asset.Status ?? "",
                DateBuilt = asset.DateBuilt ?? "",
                // Ajoute d'autres champs si besoin
            };
            DataContext = _viewModel;
            _veInspectionRows = new ObservableCollection<VEInspectionRow>();
            VEInspectionItemsControl.ItemsSource = _veInspectionRows;
            AddDefaultVEInspectionRow();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
            {
                NavigationService.GoBack();
            }
        }

        private void AddRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddHeaderBoxRow();
            }
        }

        private void AddRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddHeaderBoxRow();
                }
            }
        }

        // Design Information Row Management
        private void AddDesignInfoRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddDesignInfoRow();
            }
        }

        private void AddDesignInfoRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddDesignInfoRow();
                }
            }
        }

        // Components and Material Row Management
        private void AddComponentRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddComponentRow();
            }
        }

        private void AddComponentRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddComponentRow();
                }
            }
        }

        // Pressure Relief Device Row Management
        private void AddPRDRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddPRDRow();
            }
        }

        private void AddPRDRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddPRDRow();
                }
            }
        }

        // VE Inspection Row Management
        private void AddVEInspection_Click(object sender, RoutedEventArgs e)
        {
            _veInspectionRows.Add(new VEInspectionRow());
        }

        private void AddVEInspections_Click(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < 5; i++)
            {
                _veInspectionRows.Add(new VEInspectionRow());
            }
        }

        // PRD Recommendation Row Management
        private void AddPRDRecommendationRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddPRDRecommendationRow();
            }
        }

        private void AddPRDRecommendationRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddPRDRecommendationRow();
                }
            }
        }

        private void DeleteRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && 
                element.DataContext is HeaderBoxRow headerBoxRow &&
                DataContext is InspectionViewModel viewModel)
            {
                viewModel.HeaderBoxItems.Remove(headerBoxRow);
            }
        }

        private void AddExternalObservationRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddExternalObservationRow();
            }
        }

        private void AddExternalObservationRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddExternalObservationRow();
                }
            }
        }

        private void AddExternalRecommendationRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddExternalRecommendationRow();
            }
        }

        private void AddExternalRecommendationRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddExternalRecommendationRow();
                }
            }
        }

        // Picture handlers
        private void AddPicture_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.bmp)|*.png;*.jpeg;*.jpg;*.bmp|All files (*.*)|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                _selectedImagePath = filePath;
                
                // Use the AddPicturePath method
                _viewModel.AddPicturePath(filePath);
            }
        }

        private void AddPictures_Click(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < 5; i++)
            {
                if (_viewModel != null)
                {
                    _viewModel.AddPicture();
                }
            }
        }

        // CML handlers
      
        private void AddNozzlesCML_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddNozzlesCMLRow();
            }
        }

        private void AddNozzlesCMLs_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddNozzlesCMLRow();
                }
            }
        }

        // Flange Rate handlers
        private void AddFlangeRate_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddFlangeRateRow();
            }
        }

        private void AddFlangeRates_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddFlangeRateRow();
                }
            }
        }

        // Header Box handlers
        private void AddHeaderBox_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddHeaderBoxRow();
            }
        }

        private void AddHeaderBoxes_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddHeaderBoxRow();
                }
            }
        }

        // Header Box CML handlers
        private void AddHeaderBoxCML_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddHeaderBoxCMLRow();
            }
        }

        private void AddHeaderBoxCMLs_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddHeaderBoxCMLRow();
                }
            }
        }

        // Block handlers
        private void AddBlock_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddBlockRow();
            }
        }

        private void AddBlocks_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddBlockRow();
                }
            }
        }

        // Comment handlers
        private void AddComment_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddCommentRow();
            }
        }

        private void AddComments_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddCommentRow();
                }
            }
        }

        // PRD Inspection Row Management
        private void AddPRDInspectionRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddPRDInspectionRow();
            }
        }

        private void AddPRDInspectionRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddPRDInspectionRow();
                }
            }
        }

        // PRD Observation handlers
        private void AddPRDObservation_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddPRDObservationRow();
            }
        }

        private void AddPRDObservations_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddPRDObservationRow();
                }
            }
        }

        // PRD Recommendation handlers
        private void AddPRDRecommendation_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddPRDRecommendationRow();
            }
        }

        private void AddPRDRecommendations_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddPRDRecommendationRow();
                }
            }
        }

        // External Observation handlers
        private void AddExternalObservation_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddExternalObservationRow();
            }
        }

        private void AddExternalObservations_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddExternalObservationRow();
                }
            }
        }

        // External Recommendation handlers
        private void AddExternalRecommendation_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddExternalRecommendationRow();
            }
        }

        private void AddExternalRecommendations_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddExternalRecommendationRow();
                }
            }
        }

        // Drawing handlers
        private void AddDraw_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddDrawingRow();
            }
        }

        private void AddDraws_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddDrawingRow();
                }
            }
        }

        // Vessel CML handlers
        private void AddVesselCML_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddVesselCMLRow();
            }
        }

        private void AddVesselCMLs_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddVesselCMLRow();
                }
            }
        }

        private void AddVesselCMLRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddVesselCMLRow();
                }
            }
        }

        // Year Information handlers
        private void AddYearInformation_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddYearInformation();
            }
        }

        private void AddYearInformations_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddYearInformation();
                }
            }
        }

        private void ShowCalculation_Click(object sender, RoutedEventArgs e)
        {
            // Récupérer le bouton qui a été cliqué
            var button = sender as Button;
            if (button == null) return;

            // Récupérer le parent StackPanel qui contient le bouton
            var stackPanel = button.Parent as StackPanel;
            if (stackPanel == null) return;

            // Récupérer le TextBlock qui contient le titre de la section
            var sectionHeader = stackPanel.Children.OfType<TextBlock>().FirstOrDefault();
            if (sectionHeader == null) return;

            // Afficher les calculs en fonction de la section
            switch (sectionHeader.Text)
            {
                case "Design Information":
                    ShowDesignInformationCalculation();
                    break;
                case "Components and Material":
                    ShowComponentsCalculation();
                    break;
                case "Pressure Relief Device Inspection":
                    ShowPRDCalculation();
                    break;
                case "Visual External (VE) Inspection":
                    ShowVECalculation();
                    break;
                case "Vessel CML":
                    ShowVesselCMLCalculation();
                    break;
                case "Piping CML":
                    ShowPipingCMLCalculation();
                    break;
                case "Nozzles CML":
                    ShowNozzlesCMLCalculation();
                    break;
                case "Design Information Piping (Flange Rate)":
                    ShowFlangeRateCalculation();
                    break;
                case "Components and Material Header Box":
                    ShowHeaderBoxCalculation();
                    break;
                case "Header Box CML":
                    ShowHeaderBoxCMLCalculation();
                    break;
                case "PRD Block Valves / Services":
                    ShowPRDBlockValvesCalculation();
                    break;
                case "UT Comments":
                    ShowUTCommentsCalculation();
                    break;
            }
        }

        private void ShowDesignInformationCalculation()
        {
            System.Diagnostics.Debug.WriteLine("Design Information Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowComponentsCalculation()
        {
            System.Diagnostics.Debug.WriteLine("Components and Material Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowPRDCalculation()
        {
            System.Diagnostics.Debug.WriteLine("PRD Inspection Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowVECalculation()
        {
            System.Diagnostics.Debug.WriteLine("VE Inspection Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowVesselCMLCalculation()
        {
            System.Diagnostics.Debug.WriteLine("Vessel CML Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowPipingCMLCalculation()
        {
            System.Diagnostics.Debug.WriteLine("Piping CML Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowNozzlesCMLCalculation()
        {
            System.Diagnostics.Debug.WriteLine("Nozzles CML Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowFlangeRateCalculation()
        {
            System.Diagnostics.Debug.WriteLine("Flange Rate Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowHeaderBoxCalculation()
        {
            System.Diagnostics.Debug.WriteLine("Header Box Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowHeaderBoxCMLCalculation()
        {
            System.Diagnostics.Debug.WriteLine("Header Box CML Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowPRDBlockValvesCalculation()
        {
            System.Diagnostics.Debug.WriteLine("PRD Block Valves Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowUTCommentsCalculation()
        {
            System.Diagnostics.Debug.WriteLine("UT Comments Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void AddDefaultVEInspectionRow()
        {
            _veInspectionRows.Add(new VEInspectionRow
            {
                Item = "Name Plate",
                Condition = "N/A",
                Comments = "",
                Type = "",
                ActionItemMaintenance = false,
                NCR = false
            });
        }

        private void DeleteVEInspectionRow_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var row = button.DataContext as VEInspectionRow;
            _veInspectionRows.Remove(row);
        }

        private void ChooseImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.bmp)|*.png;*.jpeg;*.jpg;*.bmp|All files (*.*)|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _selectedImagePath = openFileDialog.FileName;
                    
                    // Get the selected picture from the sender
                    if (sender is FrameworkElement element && element.DataContext is PictureRow pictureRow)
                    {
                        // Update the selected image instead of adding a new one
                        pictureRow.ImagePath = _selectedImagePath;
                        pictureRow.Description = "Image Updated: " + Path.GetFileName(_selectedImagePath);
                        
                        // Notify UI of the change
                        pictureRow.OnPropertyChanged(nameof(pictureRow.ImagePath));
                        pictureRow.OnPropertyChanged(nameof(pictureRow.Description));
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading image: {ex.Message}");
                }
            }
        }

        private void StartDrawingButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new DrawingPage());
        }

        // Méthode pour ajouter un dessin depuis la page DrawingPage
        public void AddDrawingFromPath(string imagePath)
        {
            if (_viewModel != null && !string.IsNullOrEmpty(imagePath))
            {
                try
                {
                    // Vérifier si le fichier existe
                    if (File.Exists(imagePath))
                    {
                        // Créer un nom de fichier permanent dans le répertoire de destination
                        string drawingsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "EsseTrack", "Drawings");
                        Directory.CreateDirectory(drawingsDir);
                        
                        string fileName = $"Drawing_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                        string permanentPath = Path.Combine(drawingsDir, fileName);
                        
                        // Copier le fichier vers l'emplacement permanent
                        File.Copy(imagePath, permanentPath, true);
                        
                        // Ajouter le dessin à la collection
                        _viewModel.DrawingRows.Add(new Models.DrawingRow
                        {
                            Drawing = $"Dessin {_viewModel.DrawingRows.Count + 1}",
                            Description = $"Dessin créé le {DateTime.Now:yyyy-MM-dd à HH:mm:ss}",
                            ImagePath = permanentPath
                        });
                        
                        // Notifier le changement dans la collection
                        _viewModel.OnPropertyChanged(nameof(_viewModel.DrawingRows));
                        
                        // Forcer la mise à jour de l'interface
                        this.UpdateLayout();
                        
                        System.Diagnostics.Debug.WriteLine("Dessin ajouté avec succès!");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Le fichier image n'existe pas à l'emplacement spécifié.");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erreur lors de l'ajout du dessin: {ex.Message}");
                }
            }
        }

        private void Picture_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is PictureRow pictureRow)
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = "Image files (*.png;*.jpeg;*.jpg;*.bmp)|*.png;*.jpeg;*.jpg;*.bmp|All files (*.*)|*.*",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    try
                    {
                        _selectedImagePath = openFileDialog.FileName;
                        
                        // Update the selected image in the same slot
                        pictureRow.ImagePath = _selectedImagePath;
                        pictureRow.Description = "Image Updated: " + Path.GetFileName(_selectedImagePath);
                        
                        // Notify UI of the change
                        pictureRow.OnPropertyChanged(nameof(pictureRow.ImagePath));
                        pictureRow.OnPropertyChanged(nameof(pictureRow.Description));
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error loading image: {ex.Message}");
                    }
                }
            }
        }

        // Handler pour le bouton de configuration (Toggle)
        private void ToggleConfigurations_Click(object sender, RoutedEventArgs e)
        {
            // À personnaliser selon le comportement souhaité
            System.Diagnostics.Debug.WriteLine("ToggleConfigurations_Click déclenché");
        }

        // Handler pour les CheckBox de configuration
        private void ConfigCheckbox_Click(object sender, RoutedEventArgs e)
        {
            // À personnaliser selon le comportement souhaité
            // Par exemple, mettre à jour la visibilité d'une section
        }

        private void ToggleConfig_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is string propertyName)
            {
                var vm = this.DataContext;
                if (vm != null)
                {
                    var prop = vm.GetType().GetProperty(propertyName);
                    if (prop != null && prop.PropertyType == typeof(bool))
                    {
                        bool current = (bool)prop.GetValue(vm);
                        prop.SetValue(vm, !current);
                    }
                }
            }
        }

        // Components and Material Header Box Row Management
        private void AddHeaderBoxRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddHeaderBoxRow();
            }
        }

        private void AddHeaderBoxRows_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddHeaderBoxRow();
                }
            }
        }

        private void AddVesselCMLRow_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddVesselCMLRow();
            }
        }

        private void AddPipingCML_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.AddPipingCMLRow();
            }
        }

        private void AddPipingCMLs_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    _viewModel.AddPipingCMLRow();
                }
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void DeleteComponentRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element &&
                element.DataContext is HeaderBoxRow headerBoxRow &&
                DataContext is InspectionViewModel viewModel)
            {
                System.Diagnostics.Debug.WriteLine("Confirm delete: Are you sure you want to delete this row?");
                var result = MessageBoxResult.No; // default: do not confirm (do not delete)
                if (result == MessageBoxResult.Yes)
                {
                    viewModel.HeaderBoxItems.Remove(headerBoxRow);
                }
            }
        }

        private void DeleteComment_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element &&
                element.DataContext is CommentRow commentRow &&
                DataContext is InspectionViewModel viewModel)
            {
                System.Diagnostics.Debug.WriteLine("Confirm delete: Are you sure you want to delete this comment?");
                var result = MessageBoxResult.No; // default: do not confirm (do not delete)
                if (result == MessageBoxResult.Yes)
                {
                    viewModel.CommentRows.Remove(commentRow);
                }
            }
        }

        private void DeleteDesignInfoRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element &&
                element.DataContext is DesignInfoRow designInfoRow &&
                DataContext is InspectionViewModel viewModel)
            {
                System.Diagnostics.Debug.WriteLine("Confirm delete: Are you sure you want to delete this row?");
                var result = MessageBoxResult.No; // default: do not confirm (do not delete)
                if (result == MessageBoxResult.Yes)
                {
                    viewModel.DesignInfoRows.Remove(designInfoRow);
                }
            }
        }

        private void DeletePRDInspectionRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element &&
                element.DataContext is PRDInspectionRow prdInspectionRow &&
                DataContext is InspectionViewModel viewModel)
            {
                System.Diagnostics.Debug.WriteLine("Confirm delete: Are you sure you want to delete this row?");
                var result = MessageBoxResult.No; // default: do not confirm (do not delete)
                if (result == MessageBoxResult.Yes)
                {
                    viewModel.PRDInspectionRows.Remove(prdInspectionRow);
                }
            }
        }

        /// <summary>
        /// Export Report as PDF
        /// </summary>
        private async void ExportReportPDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf|Text files (*.txt)|*.txt|All files (*.*)|*.*",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    FileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string filePath = saveFileDialog.FileName;
                    
                    // Collect all report data from ViewModel
                    var reportData = CollectReportData();
                    
                    if (reportData != null)
                    {
                        // Export to PDF (placeholder for PDF generation library)
                        ExportDataToPDF(reportData, filePath);
                        
                        MessageBox.Show($"Report exported successfully to:\n{filePath}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        System.Diagnostics.Debug.WriteLine($"[ExportPDF] Report exported to: {filePath}");
                    }
                    else
                    {
                        MessageBox.Show("Failed to collect report data. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting report: {ex.Message}\n\nDetails: {ex.InnerException?.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                System.Diagnostics.Debug.WriteLine($"[ExportPDF] Error: {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// Save Report (offline or online)
        /// </summary>
        private async void SaveReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[SaveReport] Starting save operation...");
                
                // Collect all report data from ViewModel including drawings
                var reportData = CollectReportData();
                
                // Save offline first
                ReportSyncService.SaveReportOffline(reportData);
                System.Diagnostics.Debug.WriteLine("[SaveReport] Report saved offline");
                
                // If online, try to sync to server
                if (NetworkService.Instance.IsConnectedToInternet())
                {
                    string token = Properties.Settings.Default.Token;
                    if (!string.IsNullOrEmpty(token))
                    {
                        // Sync reports and drawings
                        await ReportSyncService.SyncOfflineReportsAsync(token);
                        await ReportSyncService.SyncOfflineImagesAsync(token);
                        System.Diagnostics.Debug.WriteLine("[SaveReport] Report and drawings synced to server");
                        MessageBox.Show("Report with drawings saved and synced to server successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Report saved offline. Please login to sync with server.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Report with drawings saved offline. It will be synced when you're back online.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving report: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                System.Diagnostics.Debug.WriteLine($"[SaveReport] Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Submit Report for Review
        /// </summary>
        private async void SubmitForReview_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[SubmitForReview] Starting submit operation...");
                
                // First save the report
                var reportData = CollectReportData();
                ReportSyncService.SaveReportOffline(reportData);
                
                // Check if online
                if (!NetworkService.Instance.IsConnectedToInternet())
                {
                    MessageBox.Show("You must be online to submit a report for review. Please connect to the internet.", "Offline", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Get token
                string token = Properties.Settings.Default.Token;
                if (string.IsNullOrEmpty(token))
                {
                    MessageBox.Show("Authentication required. Please login again.", "Not Authenticated", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Show confirmation dialog
                var result = MessageBox.Show("Are you sure you want to submit this report for review?\n\nThis action cannot be undone.", 
                    "Confirm Submission", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result != MessageBoxResult.Yes)
                {
                    System.Diagnostics.Debug.WriteLine("[SubmitForReview] Submission cancelled by user");
                    return;
                }
                
                // Submit to server
                bool submitSuccess = await SubmitReportToServerAsync(reportData, token);
                
                if (submitSuccess)
                {
                    MessageBox.Show("Report submitted for review successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    System.Diagnostics.Debug.WriteLine("[SubmitForReview] Report submitted successfully");
                    
                    // Navigate back after successful submission
                    if (NavigationService?.CanGoBack == true)
                    {
                        NavigationService.GoBack();
                    }
                }
                else
                {
                    MessageBox.Show("Failed to submit report. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting report: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                System.Diagnostics.Debug.WriteLine($"[SubmitForReview] Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Collect all report data from ViewModel
        /// </summary>
        private object CollectReportData()
        {
            try
            {
                // Collect all drawings as base64 encoded images for upload
                var drawings = new List<object>();
                if (_viewModel?.DrawingRows != null)
                {
                    foreach (var drawing in _viewModel.DrawingRows)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(drawing.ImagePath) && File.Exists(drawing.ImagePath))
                            {
                                byte[] imageData = File.ReadAllBytes(drawing.ImagePath);
                                string base64Image = Convert.ToBase64String(imageData);
                                drawings.Add(new
                                {
                                    drawing.Drawing,
                                    drawing.Description,
                                    image_data = base64Image,
                                    image_name = Path.GetFileName(drawing.ImagePath),
                                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                                });
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"[CollectReportData] Error collecting drawing: {ex.Message}");
                        }
                    }
                }

                // Collect design information rows
                var designInfoRows = new List<object>();
                if (_viewModel?.DesignInfoRows != null)
                {
                    foreach (var row in _viewModel.DesignInfoRows)
                    {
                        designInfoRows.Add(new
                        {
                            row.Side,
                            row.Service,
                            row.PressureValue,
                            row.PressureUnit,
                            row.TempValue,
                            row.TempUnit,
                            row.MDMT,
                            row.Unit,
                            row.Efficiency,
                            row.CorrosionAllowance,
                            row.PWHT
                        });
                    }
                }

                // Collect pictures
                var pictures = new List<object>();
                if (_viewModel?.Pictures != null)
                {
                    foreach (var picture in _viewModel.Pictures)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(picture.ImagePath) && File.Exists(picture.ImagePath))
                            {
                                byte[] imageData = File.ReadAllBytes(picture.ImagePath);
                                string base64Image = Convert.ToBase64String(imageData);
                                pictures.Add(new
                                {
                                    picture.Description,
                                    image_data = base64Image,
                                    image_name = Path.GetFileName(picture.ImagePath),
                                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                                });
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"[CollectReportData] Error collecting picture: {ex.Message}");
                        }
                    }
                }

                // Create a comprehensive dictionary with all report data
                var reportDict = new Dictionary<string, object>
                {
                    { "job_id", _job?.JobApi?.id ?? 0 },
                    { "assigned_job_id", _job?.JobApi?.divided_jobs?.FirstOrDefault()?.id ?? 0 },
                    { "district", _viewModel?.District ?? "N/A" },
                    { "area", _viewModel?.Area ?? "N/A" },
                    { "facility", _viewModel?.Facility ?? "N/A" },
                    { "surface", _viewModel?.Surface ?? "N/A" },
                    { "dh", _viewModel?.DH ?? "N/A" },
                    { "equipment_id", _viewModel?.EquipmentID ?? "N/A" },
                    { "a_number", _viewModel?.ANumber ?? "N/A" },
                    { "sn", _viewModel?.SN ?? "N/A" },
                    { "crn", _viewModel?.CRN ?? "N/A" },
                    { "national_board", _viewModel?.NationalBoard ?? "N/A" },
                    { "equipment_type", _viewModel?.EquipmentType ?? "N/A" },
                    { "equipment_category", _viewModel?.EquipmentCategory ?? "N/A" },
                    { "description", _viewModel?.Description ?? "N/A" },
                    { "manufacturer", _viewModel?.Manufacturer ?? "N/A" },
                    { "service", _viewModel?.Service ?? "N/A" },
                    { "status", _viewModel?.Status ?? "N/A" },
                    { "date_built", _viewModel?.DateBuilt ?? "N/A" },
                    { "manway", _viewModel?.ManwaySize ?? "N/A" },
                    { "support_type", _viewModel?.SupportType ?? "N/A" },
                    { "asme_stamp", _viewModel?.ASMEStamp ?? "N/A" },
                    { "design_info_rows", designInfoRows },
                    { "drawings", drawings },
                    { "pictures", pictures },
                    { "created_at", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "created_by", Properties.Settings.Default.Email ?? "Unknown" },
                    { "created_by_name", $"{Properties.Settings.Default.FirstName} {Properties.Settings.Default.LastName}" }
                };
                
                return reportDict;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[CollectReportData] Error: {ex.Message}");
                // Return a minimal safe object if collection fails
                return new
                {
                    error = "Failed to collect report data",
                    error_message = ex.Message,
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                };
            }
        }

        /// <summary>
        /// Submit report to server
        /// </summary>
        private async Task<bool> SubmitReportToServerAsync(object reportData, string token)
        {
            try
            {
                string apiUrl = "https://app.essetrack.com/report/apis/index.php";
                
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    client.Timeout = TimeSpan.FromMinutes(5);
                    
                    using (var form = new MultipartFormDataContent())
                    {
                        form.Add(new StringContent("submitReportForReview"), "action");
                        form.Add(new StringContent(JsonConvert.SerializeObject(reportData)), "data");
                        
                        var response = await client.PostAsync(apiUrl, form);
                        
                        if (response.IsSuccessStatusCode)
                        {
                            string responseContent = await response.Content.ReadAsStringAsync();
                            System.Diagnostics.Debug.WriteLine($"[SubmitReportToServer] Response: {responseContent}");
                            return true;
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"[SubmitReportToServer] Error: {response.StatusCode} - {response.ReasonPhrase}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SubmitReportToServer] Exception: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Export data to PDF file
        /// </summary>
        private void ExportDataToPDF(object reportData, string filePath)
        {
            try
            {
                if (reportData == null)
                {
                    throw new ArgumentNullException(nameof(reportData), "Report data cannot be null");
                }

                if (string.IsNullOrEmpty(filePath))
                {
                    throw new ArgumentNullException(nameof(filePath), "File path cannot be null or empty");
                }

                // Convert report data to JSON string with proper null handling
                string jsonData;
                try
                {
                    var settings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Include,
                        Formatting = Formatting.Indented,
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                    };
                    jsonData = JsonConvert.SerializeObject(reportData, settings);
                }
                catch (Exception jsonEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[ExportDataToPDF] JSON serialization error: {jsonEx.Message}");
                    jsonData = "Failed to serialize report data: " + jsonEx.Message;
                }
                
                // Create formatted report content
                StringBuilder pdfContent = new StringBuilder();
                pdfContent.AppendLine("╔═══════════════════════════════════════════════════════════╗");
                pdfContent.AppendLine("║         ESSETRACK INSPECTION REPORT                         ║");
                pdfContent.AppendLine("╚═══════════════════════════════════════════════════════════╝");
                pdfContent.AppendLine();
                pdfContent.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                pdfContent.AppendLine($"Generated By: {Properties.Settings.Default.FirstName} {Properties.Settings.Default.LastName}");
                pdfContent.AppendLine("─────────────────────────────────────────────────────────────");
                pdfContent.AppendLine();
                pdfContent.AppendLine("REPORT DATA:");
                pdfContent.AppendLine();
                pdfContent.AppendLine(jsonData);
                
                // Save as text file (can be enhanced with actual PDF library later)
                string outputPath = filePath.EndsWith(".pdf") ? filePath.Replace(".pdf", ".txt") : filePath;
                File.WriteAllText(outputPath, pdfContent.ToString());
                
                System.Diagnostics.Debug.WriteLine($"[ExportDataToPDF] Report exported successfully to: {outputPath}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ExportDataToPDF] Critical Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[ExportDataToPDF] Stack Trace: {ex.StackTrace}");
                throw;
            }
        }
    }
} 