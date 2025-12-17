using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows;
using Front_essetrack.Models;

namespace Front_essetrack.ViewModels
{
    public class InspectionViewModel : INotifyPropertyChanged
    {
        private string _district;
        private string _area;
        private string _facility;
        private string _surface;
        private string _dh;
        private bool _isVEChecked;
        private bool _isVIChecked;
        private bool _isInventoryChecked;
        private bool _isUTChecked;
        private bool _isMTChecked;
        private bool _isPTChecked;
        private string _equipmentID;
        private string _aNumber;
        private string _sn;
        private string _crn;
        private string _nationalBoard;
        private string _equipmentType;
        private string _equipmentCategory;
        private string _description;
        private string _manufacturer;
        private string _service;
        private string _status;
        private string _dateBuilt;
        private string _asmeStamp;
        private string _supportType;
        private string _manwaySize;
        private string _skidNumber;
        private ObservableCollection<PictureRow> _pictures;

        // Collections for rows in order
        private ObservableCollection<LocationRow> _locationRows = new ObservableCollection<LocationRow>();
        private ObservableCollection<StaticDataRow> _staticDataRows = new ObservableCollection<StaticDataRow>();
        private ObservableCollection<DesignInfoRow> _designInfoRows = new ObservableCollection<DesignInfoRow>();
        private ObservableCollection<ComponentRow> _componentRows = new ObservableCollection<ComponentRow>();
        private ObservableCollection<PRDRow> _prdRows = new ObservableCollection<PRDRow>();
        private ObservableCollection<PRDInspectionRow> _prdInspectionRows = new ObservableCollection<PRDInspectionRow>();
        private ObservableCollection<PRDObservationRow> _prdObservationRows = new ObservableCollection<PRDObservationRow>();
        private ObservableCollection<PRDRecommendationRow> _prdRecommendationRows = new ObservableCollection<PRDRecommendationRow>();
        private ObservableCollection<VERow> _veRows = new ObservableCollection<VERow>();
        private ObservableCollection<ExternalObservationRow> _externalObservationRows = new ObservableCollection<ExternalObservationRow>();
        private ObservableCollection<ExternalRecommendationRow> _externalRecommendationRows = new ObservableCollection<ExternalRecommendationRow>();
        private ObservableCollection<YearsInfoRow> _yearsInfoRows = new ObservableCollection<YearsInfoRow>();
        private ObservableCollection<FitnessForServiceRow> _fitnessForServiceRows = new ObservableCollection<FitnessForServiceRow>();
        private ObservableCollection<HeaderBoxRow> _headerBoxItems = new ObservableCollection<HeaderBoxRow>();
        private ObservableCollection<CMLRow> _cmlRows = new ObservableCollection<CMLRow>();
        private ObservableCollection<PipingCMLRow> _pipingCMLRows = new ObservableCollection<PipingCMLRow>();
        private ObservableCollection<NozzlesCMLRow> _nozzlesCMLRows = new ObservableCollection<NozzlesCMLRow>();
    private ObservableCollection<Front_essetrack.payload.modelView.FlangeRateRowViewModel> _flangeRateRows = new ObservableCollection<Front_essetrack.payload.modelView.FlangeRateRowViewModel>();
        private ObservableCollection<HeaderBoxRow> _headerBoxRows = new ObservableCollection<HeaderBoxRow>();
        private ObservableCollection<HeaderBoxCMLRow> _headerBoxCMLRows = new ObservableCollection<HeaderBoxCMLRow>();
        private ObservableCollection<BlockRow> _blockRows = new ObservableCollection<BlockRow>();
        private ObservableCollection<CommentRow> _commentRows = new ObservableCollection<CommentRow>();
        private ObservableCollection<DrawingRow> _drawingRows = new ObservableCollection<DrawingRow>();
        private ObservableCollection<VesselCMLRow> _vesselCMLRows = new ObservableCollection<VesselCMLRow>();

        private ICommand _deleteRowCommand;
        public ICommand DeleteRowCommand => _deleteRowCommand ?? (_deleteRowCommand = new RelayCommand(ExecuteDeleteRow));

        private ObservableCollection<string> _imagePaths;

        // --- Configuration Toggles ---
        private bool _locationActive = true;
        private bool _staticDataActive = true;
        private bool _designInformationActive = true;
        private bool _flangeRateActive = true;
        private bool _componentsActive = true;
        private bool _headerBoxActive = true;
        private bool _prdActive = true;
        private bool _prdInspectionActive = true;
        private bool _prdObservationsActive = true;
        private bool _prdRecommendationsActive = true;
        private bool _veInspectionActive = true;
        private bool _externalObservationsActive = true;
        private bool _externalRecommendationsActive = true;
        private bool _fitnessActive = true;
        private bool _picturesActive = true;
        private bool _drawActive = true;
        private bool _yearsInfoActive = true;
        private bool _vesselCMLActive = true;
        private bool _headerBoxCMLActive = true;
        private bool _nozzlesCMLActive = true;
        private bool _pipingCMLActive = true;
        private bool _utCommentsActive = true;
        private bool _uTEqProcActive = true;
        private bool _signOffInfoActive = true;

        public bool LocationActive
        {
            get => _locationActive;
            set { _locationActive = value; OnPropertyChanged(); }
        }
        public bool StaticDataActive
        {
            get => _staticDataActive;
            set { _staticDataActive = value; OnPropertyChanged(); }
        }
        public bool DesignInformationActive
        {
            get => _designInformationActive;
            set { _designInformationActive = value; OnPropertyChanged(); }
        }
        public bool FlangeRateActive
        {
            get => _flangeRateActive;
            set { _flangeRateActive = value; OnPropertyChanged(); }
        }
        public bool ComponentsActive
        {
            get => _componentsActive;
            set { _componentsActive = value; OnPropertyChanged(); }
        }
        public bool HeaderBoxActive
        {
            get => _headerBoxActive;
            set { _headerBoxActive = value; OnPropertyChanged(); }
        }
        public bool PRDActive
        {
            get => _prdActive;
            set { _prdActive = value; OnPropertyChanged(); }
        }
        public bool PRDInspectionActive
        {
            get => _prdInspectionActive;
            set { _prdInspectionActive = value; OnPropertyChanged(); }
        }
        public bool PRDObservationsActive
        {
            get => _prdObservationsActive;
            set { _prdObservationsActive = value; OnPropertyChanged(); }
        }
        public bool PRDRecommendationsActive
        {
            get => _prdRecommendationsActive;
            set { _prdRecommendationsActive = value; OnPropertyChanged(); }
        }
        public bool VEInspectionActive
        {
            get => _veInspectionActive;
            set { _veInspectionActive = value; OnPropertyChanged(); }
        }
        public bool ExternalObservationsActive
        {
            get => _externalObservationsActive;
            set { _externalObservationsActive = value; OnPropertyChanged(); }
        }
        public bool ExternalRecommendationsActive
        {
            get => _externalRecommendationsActive;
            set { _externalRecommendationsActive = value; OnPropertyChanged(); }
        }
        public bool FitnessActive
        {
            get => _fitnessActive;
            set { _fitnessActive = value; OnPropertyChanged(); }
        }
        public bool PicturesActive
        {
            get => _picturesActive;
            set { _picturesActive = value; OnPropertyChanged(); }
        }
        public bool DrawActive
        {
            get => _drawActive;
            set { _drawActive = value; OnPropertyChanged(); }
        }
        public bool YearsInfoActive
        {
            get => _yearsInfoActive;
            set { _yearsInfoActive = value; OnPropertyChanged(); }
        }
        public bool VesselCMLActive
        {
            get => _vesselCMLActive;
            set { _vesselCMLActive = value; OnPropertyChanged(); }
        }
        public bool HeaderBoxCMLActive
        {
            get => _headerBoxCMLActive;
            set { _headerBoxCMLActive = value; OnPropertyChanged(); }
        }
        public bool NozzlesCMLActive
        {
            get => _nozzlesCMLActive;
            set { _nozzlesCMLActive = value; OnPropertyChanged(); }
        }
        public bool PipingCMLActive
        {
            get => _pipingCMLActive;
            set { _pipingCMLActive = value; OnPropertyChanged(); }
        }
        public bool UTCommentsActive
        {
            get => _utCommentsActive;
            set { _utCommentsActive = value; OnPropertyChanged(); }
        }
        public bool UTEqProcActive
        {
            get => _uTEqProcActive;
            set { _uTEqProcActive = value; OnPropertyChanged(); }
        }
        public bool SignOffInfoActive
        {
            get => _signOffInfoActive;
            set { _signOffInfoActive = value; OnPropertyChanged(); }
        }

        public InspectionViewModel()
        {
            _imagePaths = new ObservableCollection<string>();
            // Initialize collections in order
            LocationRows = new ObservableCollection<LocationRow>();
            StaticDataRows = new ObservableCollection<StaticDataRow>();
            DesignInfoRows = new ObservableCollection<DesignInfoRow>();
            ComponentRows = new ObservableCollection<ComponentRow>();
            PRDRows = new ObservableCollection<PRDRow>();
            PRDInspectionRows = new ObservableCollection<PRDInspectionRow>();
            PRDObservationRows = new ObservableCollection<PRDObservationRow>();
            PRDRecommendationRows = new ObservableCollection<PRDRecommendationRow>();
            VERows = new ObservableCollection<VERow>();
            ExternalObservationRows = new ObservableCollection<ExternalObservationRow>();
            ExternalRecommendationRows = new ObservableCollection<ExternalRecommendationRow>();
            YearsInfoRows = new ObservableCollection<YearsInfoRow>();
            FitnessForServiceRows = new ObservableCollection<FitnessForServiceRow>();
            HeaderBoxItems = new ObservableCollection<HeaderBoxRow>();
            Pictures = new ObservableCollection<PictureRow>();
            CMLRows = new ObservableCollection<CMLRow>();
            PipingCMLRows = new ObservableCollection<PipingCMLRow>();
            NozzlesCMLRows = new ObservableCollection<NozzlesCMLRow>();
            // Add 3 default rows for NozzlesCMLRows
            NozzlesCMLRows.Add(new NozzlesCMLRow());
            NozzlesCMLRows.Add(new NozzlesCMLRow());
            NozzlesCMLRows.Add(new NozzlesCMLRow());
            FlangeRateRows = new ObservableCollection<Front_essetrack.payload.modelView.FlangeRateRowViewModel>();
            HeaderBoxRows = new ObservableCollection<HeaderBoxRow>();
            HeaderBoxCMLRows = new ObservableCollection<HeaderBoxCMLRow>();
            // Add 3 default rows for HeaderBoxCMLRows
            HeaderBoxCMLRows.Add(new HeaderBoxCMLRow());
            HeaderBoxCMLRows.Add(new HeaderBoxCMLRow());
            HeaderBoxCMLRows.Add(new HeaderBoxCMLRow());
            BlockRows = new ObservableCollection<BlockRow>();
            CommentRows = new ObservableCollection<CommentRow>();
            DrawingRows = new ObservableCollection<DrawingRow>();
            VesselCMLRows = new ObservableCollection<VesselCMLRow>();
            // Add a default row for FlangeRateRows
            FlangeRateRows.Add(new Front_essetrack.payload.modelView.FlangeRateRowViewModel());

            // Add initial rows
            AddLocationRow();
            AddStaticDataRow();
            AddDesignInfoRow();
            AddPRDRow();
            AddPRDInspectionRow();

            // Add the three pre-filled rows for Components
            HeaderBoxItems.Add(new HeaderBoxRow
            {
                Components = "Shell",
                Type = "Pipe",
                Material = "SA106-B",
                DiameterType = "Outside",
                Nominal = "",
                ShortDiameter = "",
                Comments = "",
                Action = ""
            });

            HeaderBoxItems.Add(new HeaderBoxRow
            {
                Components = "Channel",
                Type = "Pipe",
                Material = "SA106-B",
                DiameterType = "Outside",
                Nominal = "",
                ShortDiameter = "",
                Comments = "",
                Action = ""
            });

            HeaderBoxItems.Add(new HeaderBoxRow
            {
                Components = "Tube",
                Type = "Pipe",
                Material = "SA106-B",
                DiameterType = "Outside",
                Nominal = "",
                ShortDiameter = "",
                Comments = "",
                Action = ""
            });
        }

        public ObservableCollection<string> ImagePaths
        {
            get => _imagePaths;
            set
            {
                _imagePaths = value;
                OnPropertyChanged(nameof(ImagePaths));
            }
        }

        public void AddImagePath(string path)
        {
            if (!string.IsNullOrEmpty(path))
            {
                _imagePaths.Add(path);
                OnPropertyChanged(nameof(ImagePaths));
            }
        }

        public ObservableCollection<PictureRow> Pictures
        {
            get => _pictures;
            set
            {
                _pictures = value;
                OnPropertyChanged(nameof(Pictures));
            }
        }

        public string District
        {
            get => _district;
            set
            {
                _district = value;
                OnPropertyChanged(nameof(District));
            }
        }

        public string Area
        {
            get => _area;
            set
            {
                _area = value;
                OnPropertyChanged(nameof(Area));
            }
        }

        public string Facility
        {
            get => _facility;
            set
            {
                _facility = value;
                OnPropertyChanged(nameof(Facility));
            }
        }

        public string Surface
        {
            get => _surface;
            set
            {
                _surface = value;
                OnPropertyChanged(nameof(Surface));
            }
        }

        public string DH
        {
            get => _dh;
            set
            {
                _dh = value;
                OnPropertyChanged(nameof(DH));
            }
        }

        public string EquipmentID
        {
            get => _equipmentID;
            set
            {
                _equipmentID = value;
                OnPropertyChanged(nameof(EquipmentID));
            }
        }

        public string ANumber
        {
            get => _aNumber;
            set
            {
                _aNumber = value;
                OnPropertyChanged(nameof(ANumber));
            }
        }

        public string SN
        {
            get => _sn;
            set
            {
                _sn = value;
                OnPropertyChanged(nameof(SN));
            }
        }

        public string CRN
        {
            get => _crn;
            set
            {
                _crn = value;
                OnPropertyChanged(nameof(CRN));
            }
        }

        public string NationalBoard
        {
            get => _nationalBoard;
            set
            {
                _nationalBoard = value;
                OnPropertyChanged(nameof(NationalBoard));
            }
        }

        public string EquipmentType
        {
            get => _equipmentType;
            set
            {
                _equipmentType = value;
                OnPropertyChanged(nameof(EquipmentType));
            }
        }

        public string EquipmentCategory
        {
            get => _equipmentCategory;
            set
            {
                _equipmentCategory = value;
                OnPropertyChanged(nameof(EquipmentCategory));
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged(nameof(Description));
            }
        }

        public string Manufacturer
        {
            get => _manufacturer;
            set
            {
                _manufacturer = value;
                OnPropertyChanged(nameof(Manufacturer));
            }
        }

        public string Service
        {
            get => _service;
            set
            {
                _service = value;
                OnPropertyChanged(nameof(Service));
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public string DateBuilt
        {
            get => _dateBuilt;
            set
            {
                _dateBuilt = value;
                OnPropertyChanged(nameof(DateBuilt));
            }
        }

        public string ASMEStamp
        {
            get => _asmeStamp;
            set
            {
                _asmeStamp = value;
                OnPropertyChanged(nameof(ASMEStamp));
            }
        }

        public string SupportType
        {
            get => _supportType;
            set
            {
                _supportType = value;
                OnPropertyChanged(nameof(SupportType));
            }
        }

        public string ManwaySize
        {
            get => _manwaySize;
            set
            {
                _manwaySize = value;
                OnPropertyChanged(nameof(ManwaySize));
            }
        }

        public string SkidNumber
        {
            get => _skidNumber;
            set
            {
                _skidNumber = value;
                OnPropertyChanged(nameof(SkidNumber));
            }
        }

        public ObservableCollection<NozzlesCMLRow> NozzlesCMLRows
        {
            get => _nozzlesCMLRows;
            set
            {
                _nozzlesCMLRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Front_essetrack.payload.modelView.FlangeRateRowViewModel> FlangeRateRows
        {
            get => _flangeRateRows;
            set
            {
                _flangeRateRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<HeaderBoxRow> HeaderBoxRows
        {
            get => _headerBoxRows;
            set
            {
                _headerBoxRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<HeaderBoxCMLRow> HeaderBoxCMLRows
        {
            get => _headerBoxCMLRows;
            set
            {
                _headerBoxCMLRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<BlockRow> BlockRows
        {
            get => _blockRows;
            set
            {
                _blockRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<CommentRow> CommentRows
        {
            get => _commentRows;
            set
            {
                _commentRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<DrawingRow> DrawingRows
        {
            get => _drawingRows;
            set
            {
                _drawingRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<VesselCMLRow> VesselCMLRows
        {
            get => _vesselCMLRows;
            set
            {
                _vesselCMLRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<YearsInfoRow> YearsInfoRows
        {
            get => _yearsInfoRows;
            set
            {
                _yearsInfoRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<LocationRow> LocationRows
        {
            get => _locationRows;
            set
            {
                _locationRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<StaticDataRow> StaticDataRows
        {
            get => _staticDataRows;
            set
            {
                _staticDataRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<DesignInfoRow> DesignInfoRows
        {
            get => _designInfoRows;
            set
            {
                _designInfoRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ComponentRow> ComponentRows
        {
            get => _componentRows;
            set
            {
                _componentRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<PRDRow> PRDRows
        {
            get => _prdRows;
            set
            {
                _prdRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<PRDInspectionRow> PRDInspectionRows
        {
            get => _prdInspectionRows;
            set
            {
                _prdInspectionRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<PRDObservationRow> PRDObservationRows
        {
            get => _prdObservationRows;
            set
            {
                _prdObservationRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<PRDRecommendationRow> PRDRecommendationRows
        {
            get => _prdRecommendationRows;
            set
            {
                _prdRecommendationRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<VERow> VERows
        {
            get => _veRows;
            set
            {
                _veRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ExternalObservationRow> ExternalObservationRows
        {
            get => _externalObservationRows;
            set
            {
                _externalObservationRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ExternalRecommendationRow> ExternalRecommendationRows
        {
            get => _externalRecommendationRows;
            set
            {
                _externalRecommendationRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<FitnessForServiceRow> FitnessForServiceRows
        {
            get => _fitnessForServiceRows;
            set
            {
                _fitnessForServiceRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<HeaderBoxRow> HeaderBoxItems
        {
            get => _headerBoxItems;
            set
            {
                _headerBoxItems = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<CMLRow> CMLRows
        {
            get => _cmlRows;
            set
            {
                _cmlRows = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<PipingCMLRow> PipingCMLRows
        {
            get => _pipingCMLRows;
            set
            {
                _pipingCMLRows = value;
                OnPropertyChanged();
            }
        }

        // Add methods for each collection
        public void AddLocationRow()
        {
            LocationRows.Add(new LocationRow());
        }

        public void AddStaticDataRow()
        {
            StaticDataRows.Add(new StaticDataRow());
        }

        public void AddDesignInfoRow()
        {
            DesignInfoRows.Add(new DesignInfoRow());
        }

        public void AddComponentRow()
        {
            ComponentRows.Add(new ComponentRow());
        }

        public void AddPRDRow()
        {
            PRDRows.Add(new PRDRow());
        }

        public void AddPRDInspectionRow()
        {
            PRDInspectionRows.Add(new PRDInspectionRow());
        }

        public void AddPRDObservationRow()
        {
            PRDObservationRows.Add(new PRDObservationRow());
        }

        public void AddPRDRecommendationRow()
        {
            PRDRecommendationRows.Add(new PRDRecommendationRow());
        }

        public void AddVERow()
        {
            VERows.Add(new VERow());
        }

        public void AddExternalObservationRow()
        {
            ExternalObservationRows.Add(new ExternalObservationRow());
        }

        public void AddExternalRecommendationRow()
        {
            ExternalRecommendationRows.Add(new ExternalRecommendationRow());
        }

        public void AddYearsInfoRow()
        {
            YearsInfoRows.Add(new YearsInfoRow());
        }

        public void AddFitnessForServiceRow()
        {
            FitnessForServiceRows.Add(new FitnessForServiceRow());
        }

        public void AddHeaderBoxRow()
        {
            HeaderBoxItems.Add(new HeaderBoxRow());
        }

        public void AddCMLRow()
        {
            CMLRows.Add(new CMLRow());
        }

        public void AddPipingCMLRow()
        {
            PipingCMLRows.Add(new PipingCMLRow());
        }

        public void AddNozzlesCMLRow()
        {
            NozzlesCMLRows.Add(new NozzlesCMLRow());
        }

        public void AddFlangeRateRow()
        {
            FlangeRateRows.Add(new Front_essetrack.payload.modelView.FlangeRateRowViewModel());
        }

        public void AddHeaderBoxCMLRow()
        {
            HeaderBoxCMLRows.Add(new HeaderBoxCMLRow());
        }

        public void AddBlockRow()
        {
            BlockRows.Add(new BlockRow());
        }

        public void AddCommentRow()
        {
            CommentRows.Add(new CommentRow());
        }

        public void AddDrawingRow()
        {
            DrawingRows.Add(new DrawingRow
            {
                Drawing = $"Drawing {DrawingRows.Count + 1}",
                Description = "Click to add description",
                ImagePath = ""
            });
        }

        public void AddDrawingRow(string imagePath)
        {
            DrawingRows.Add(new DrawingRow
            {
                Drawing = $"Drawing {DrawingRows.Count + 1}",
                Description = $"Drawing created on {DateTime.Now:yyyy-MM-dd HH:mm}",
                ImagePath = imagePath
            });
        }

        public void AddVesselCMLRow()
        {
            VesselCMLRows.Add(new VesselCMLRow());
        }

        public void AddYearInformation()
        {
            YearsInfoRows.Add(new YearsInfoRow());
        }

        public void AddPictureRow()
        {
            Pictures.Add(new PictureRow
            {
                Title = $"Picture {Pictures.Count + 1}",
                Description = "Click to add description",
                ImagePath = ""
            });
        }

        public void AddPicturePath(string path, string description = "")
        {
            if (!string.IsNullOrEmpty(path))
            {
                Pictures.Add(new PictureRow
                {
                    Title = $"Picture {Pictures.Count + 1}",
                    Description = description,
                    ImagePath = path
                });
            }
        }

        public void AddNozzlesCML_Click(object sender, RoutedEventArgs e)
        {
            AddNozzlesCMLRow();
        }

        public void AddComponentRow(string components = "", string type = "", string material = "", 
                                string nominal = "", string diameterValue = "", string diameterType = "", 
                                string comments = "", string action = "")
        {
            HeaderBoxItems.Add(new HeaderBoxRow
            {
                Components = components,
                Type = type,
                Material = material,
                Nominal = nominal,
                ShortDiameter = diameterValue,
                DiameterType = diameterType,
                Comments = comments,
                Action = action
            });
        }

        public void AddPicture()
        {
            AddPictureRow();
        }

        public void AddFlangeRate()
        {
            AddFlangeRateRow();
        }

        public void AddHeaderBox()
        {
            AddHeaderBoxRow();
        }

        public void AddHeaderBoxCML()
        {
            AddHeaderBoxCMLRow();
        }

        public void AddBlock()
        {
            AddBlockRow();
        }

        public void AddComment()
        {
            AddCommentRow();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void ExecuteDeleteRow(object parameter)
        {
            if (parameter is LocationRow locationRow)
                LocationRows.Remove(locationRow);
            else if (parameter is StaticDataRow staticDataRow)
                StaticDataRows.Remove(staticDataRow);
            else if (parameter is DesignInfoRow designInfoRow)
                DesignInfoRows.Remove(designInfoRow);
            else if (parameter is ComponentRow componentRow)
                ComponentRows.Remove(componentRow);
            else if (parameter is PRDRow prdRow)
                PRDRows.Remove(prdRow);
            else if (parameter is PRDInspectionRow prdInspectionRow)
                PRDInspectionRows.Remove(prdInspectionRow);
            else if (parameter is PRDObservationRow prdObservationRow)
                PRDObservationRows.Remove(prdObservationRow);
            else if (parameter is PRDRecommendationRow prdRecommendationRow)
                PRDRecommendationRows.Remove(prdRecommendationRow);
            else if (parameter is VERow veRow)
                VERows.Remove(veRow);
            else if (parameter is ExternalObservationRow externalObservationRow)
                ExternalObservationRows.Remove(externalObservationRow);
            else if (parameter is ExternalRecommendationRow externalRecommendationRow)
                ExternalRecommendationRows.Remove(externalRecommendationRow);
            else if (parameter is YearsInfoRow yearsInfoRow)
                YearsInfoRows.Remove(yearsInfoRow);
            else if (parameter is FitnessForServiceRow fitnessForServiceRow)
                FitnessForServiceRows.Remove(fitnessForServiceRow);
            else if (parameter is HeaderBoxRow headerBoxRow && headerBoxRow.GetType() == typeof(HeaderBoxRow))
                HeaderBoxItems.Remove(headerBoxRow);
            else if (parameter is PictureRow pictureRow)
                Pictures.Remove(pictureRow);
            else if (parameter is CMLRow cmlRow && cmlRow.GetType() == typeof(CMLRow))
                CMLRows.Remove(cmlRow);
            else if (parameter is PipingCMLRow pipingCMLRow)
                PipingCMLRows.Remove(pipingCMLRow);
            else if (parameter is NozzlesCMLRow nozzlesCMLRow)
                NozzlesCMLRows.Remove(nozzlesCMLRow);
            else if (parameter is Front_essetrack.payload.modelView.FlangeRateRowViewModel flangeRateRow)
                FlangeRateRows.Remove(flangeRateRow);
            else if (parameter is HeaderBoxCMLRow headerBoxCMLRow)
                HeaderBoxCMLRows.Remove(headerBoxCMLRow);
            else if (parameter is BlockRow blockRow)
                BlockRows.Remove(blockRow);
            else if (parameter is CommentRow commentRow)
                CommentRows.Remove(commentRow);
            else if (parameter is DrawingRow drawingRow)
                DrawingRows.Remove(drawingRow);
            else if (parameter is VesselCMLRow vesselCMLRow)
                VesselCMLRows.Remove(vesselCMLRow);
        }

        public void ReplacePicture(int index, string imagePath)
        {
            if (index < 0 || index >= Pictures.Count) return;

            var pictureRow = Pictures[index];
            pictureRow.ImagePath = imagePath;
            pictureRow.Description = "Image Updated: " + System.IO.Path.GetFileName(imagePath);
            OnPropertyChanged(nameof(Pictures));
        }
    }

    public class PRDObservation : INotifyPropertyChanged
    {
        private string _items;
        private string _condition;
        private string _ref;
        private string _type;

        public string Items
        {
            get => _items;
            set
            {
                _items = value;
                OnPropertyChanged();
            }
        }

        public string Condition
        {
            get => _condition;
            set
            {
                _condition = value;
                OnPropertyChanged();
            }
        }

        public string Ref
        {
            get => _ref;
            set
            {
                _ref = value;
                OnPropertyChanged();
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class PRDRecommendation : INotifyPropertyChanged
    {
        private string _items;
        private string _condition;
        private string _ref;
        private string _type;

        public string Items
        {
            get => _items;
            set
            {
                _items = value;
                OnPropertyChanged();
            }
        }

        public string Condition
        {
            get => _condition;
            set
            {
                _condition = value;
                OnPropertyChanged();
            }
        }

        public string Ref
        {
            get => _ref;
            set
            {
                _ref = value;
                OnPropertyChanged();
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }
    }
}