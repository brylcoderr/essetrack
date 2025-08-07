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
            MessageBox.Show("Design Information Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowComponentsCalculation()
        {
            MessageBox.Show("Components and Material Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowPRDCalculation()
        {
            MessageBox.Show("PRD Inspection Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowVECalculation()
        {
            MessageBox.Show("VE Inspection Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowVesselCMLCalculation()
        {
            MessageBox.Show("Vessel CML Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowPipingCMLCalculation()
        {
            MessageBox.Show("Piping CML Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowNozzlesCMLCalculation()
        {
            MessageBox.Show("Nozzles CML Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowFlangeRateCalculation()
        {
            MessageBox.Show("Flange Rate Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowHeaderBoxCalculation()
        {
            MessageBox.Show("Header Box Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowHeaderBoxCMLCalculation()
        {
            MessageBox.Show("Header Box CML Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowPRDBlockValvesCalculation()
        {
            MessageBox.Show("PRD Block Valves Calculation");
            // TODO: Implémenter les calculs spécifiques
        }

        private void ShowUTCommentsCalculation()
        {
            MessageBox.Show("UT Comments Calculation");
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
                    MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
                        
                        MessageBox.Show("Dessin ajouté avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Le fichier image n'existe pas à l'emplacement spécifié.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'ajout du dessin: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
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
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Handler pour le bouton de configuration (Toggle)
        private void ToggleConfigurations_Click(object sender, RoutedEventArgs e)
        {
            // À personnaliser selon le comportement souhaité
            MessageBox.Show("ToggleConfigurations_Click déclenché");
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
                var result = MessageBox.Show("Are you sure you want to delete this row?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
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
                var result = MessageBox.Show("Are you sure you want to delete this comment?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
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
                var result = MessageBox.Show("Are you sure you want to delete this row?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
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
                var result = MessageBox.Show("Are you sure you want to delete this row?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    viewModel.PRDInspectionRows.Remove(prdInspectionRow);
                }
            }
        }
    }
} 