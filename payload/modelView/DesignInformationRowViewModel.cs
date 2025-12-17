using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.ComponentModel;

namespace Front_essetrack.payload.modelView
{
    public class DesignInformationRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

    private string _side = string.Empty;
    private string _service = string.Empty;
    private string _pressureValue = string.Empty;
    private string _pressureUnit = string.Empty;
    private string _tempValue = string.Empty;
    private string _tempUnit = string.Empty;
    private string _mdmt = string.Empty;
    private string _unit = string.Empty;
    private string _efficiency = string.Empty;
    private string _corrosionAllowance = string.Empty;
        private bool _pwht;

        public string Side
        {
            get => _side;
            set
            {
                _side = value;
                OnPropertyChanged(nameof(Side));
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

        public string PressureValue
        {
            get => _pressureValue;
            set
            {
                _pressureValue = value;
                OnPropertyChanged(nameof(PressureValue));
            }
        }

        public string PressureUnit
        {
            get => _pressureUnit;
            set
            {
                _pressureUnit = value;
                OnPropertyChanged(nameof(PressureUnit));
            }
        }

        public string TempValue
        {
            get => _tempValue;
            set
            {
                _tempValue = value;
                OnPropertyChanged(nameof(TempValue));
            }
        }

        public string TempUnit
        {
            get => _tempUnit;
            set
            {
                _tempUnit = value;
                OnPropertyChanged(nameof(TempUnit));
            }
        }

        public string MDMT
        {
            get => _mdmt;
            set
            {
                _mdmt = value;
                OnPropertyChanged(nameof(MDMT));
            }
        }

        public string Unit
        {
            get => _unit;
            set
            {
                _unit = value;
                OnPropertyChanged(nameof(Unit));
            }
        }

        public string Efficiency
        {
            get => _efficiency;
            set
            {
                _efficiency = value;
                OnPropertyChanged(nameof(Efficiency));
            }
        }

        public string CorrosionAllowance
        {
            get => _corrosionAllowance;
            set
            {
                _corrosionAllowance = value;
                OnPropertyChanged(nameof(CorrosionAllowance));
            }
        }

        public bool PWHT
        {
            get => _pwht;
            set
            {
                _pwht = value;
                OnPropertyChanged(nameof(PWHT));
            }
        }

        // Option lists for dropdowns
        public ObservableCollection<string> SideOptions { get; } = new ObservableCollection<string>
        {
            "Tube", "Piping", "Coil 1", "Shell", "Coil 2", "Coil 3", "Shell 1", "Shell 2", "Tube 1", "Tube 2"
        };

        public ObservableCollection<string> ServiceOptions { get; } = new ObservableCollection<string>
        {
            "Sour Gas", "Sweet Gas", "Fuel Gas", "Oil", "Sour Oil", "Sweet Emulsion",
            "Sour Emulsion", "Lube Oil", "Propane", "Glycol", "Amine", "Heat Medium",
            "Produced Water", "LPG", "Lift Gas", "Air", "Steam"
        };

        public ObservableCollection<string> PressureUnitOptions { get; } = new ObservableCollection<string>
        {
            "PSA", "KPA"
        };

        public ObservableCollection<string> TempUnitOptions { get; } = new ObservableCollection<string>
        {
            "F", "C"
        };

        public ObservableCollection<string> UnitOptions { get; } = new ObservableCollection<string>
        {
            "F", "C"
        };

        public ObservableCollection<string> EfficiencyOptions { get; } = new ObservableCollection<string>
        {
            "RT-1", "RT-2", "RT-3", "RT-4", "SPOT", "NONE", "NIL", "Unkown", "Pipe",
            "100%", "85%", "70%", "60%", "50%"
        };

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ComponentRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

    private string _component = string.Empty;
    private string _type = string.Empty;
    private string _material = string.Empty;
    private string _nominal = string.Empty;
    private string _diameterValue = string.Empty;
    private string _diameterType = string.Empty;
    private string _comments = string.Empty;

        public string Component
        {
            get => _component;
            set
            {
                _component = value;
                OnPropertyChanged(nameof(Component));
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        public string Material
        {
            get => _material;
            set
            {
                _material = value;
                OnPropertyChanged(nameof(Material));
            }
        }

        public string Nominal
        {
            get => _nominal;
            set
            {
                _nominal = value;
                OnPropertyChanged(nameof(Nominal));
            }
        }

        public string DiameterValue
        {
            get => _diameterValue;
            set
            {
                _diameterValue = value;
                OnPropertyChanged(nameof(DiameterValue));
            }
        }

        public string DiameterType
        {
            get => _diameterType;
            set
            {
                _diameterType = value;
                OnPropertyChanged(nameof(DiameterType));
            }
        }

        public string Comments
        {
            get => _comments;
            set
            {
                _comments = value;
                OnPropertyChanged(nameof(Comments));
            }
        }

        // Option lists for dropdowns
        public ObservableCollection<string> ComponentsOptions { get; } = new ObservableCollection<string>
        {
            "Shell", "Head", "Header Box", "Shell 1", "Shell 2", "Shell 3",
            "Head 1", "Head 2", "Head 3", "Header Box 1", "Header Box 2", "Header Box 3"
        };

        public ObservableCollection<string> TypeOptions { get; } = new ObservableCollection<string>
        {
            "Pipe", "Plate", "Ellipsoidal", "Hemispherical", "Flat", "Torispherical"
        };

        public ObservableCollection<string> MaterialOptions { get; } = new ObservableCollection<string>
        {
            "SA106-B", "SA234 WPB", "SA283-C", "SA283D", "SA285-C", "SA333-6",
            "SA36", "SA414-G", "SA515-70", "SA516-70", "SA53-B", "SA-283-B"
        };

        public ObservableCollection<string> DiameterTypeOptions { get; } = new ObservableCollection<string>
        {
            "outside", "inside"
        };

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class HeaderBoxRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

    private string _component = string.Empty;
    private string _material = string.Empty;
    private string _nominal = string.Empty;
    private string _shortDiameter = string.Empty;
    private string _longDiameter = string.Empty;
    private string _unit = string.Empty;
    private string _comments = string.Empty;

        public string Component
        {
            get => _component;
            set
            {
                _component = value;
                OnPropertyChanged(nameof(Component));
            }
        }

        public string Material
        {
            get => _material;
            set
            {
                _material = value;
                OnPropertyChanged(nameof(Material));
            }
        }

        public string Nominal
        {
            get => _nominal;
            set
            {
                _nominal = value;
                OnPropertyChanged(nameof(Nominal));
            }
        }

        public string ShortDiameter
        {
            get => _shortDiameter;
            set
            {
                _shortDiameter = value;
                OnPropertyChanged(nameof(ShortDiameter));
            }
        }

        public string LongDiameter
        {
            get => _longDiameter;
            set
            {
                _longDiameter = value;
                OnPropertyChanged(nameof(LongDiameter));
            }
        }

        public string Unit
        {
            get => _unit;
            set
            {
                _unit = value;
                OnPropertyChanged(nameof(Unit));
            }
        }

        public string Comments
        {
            get => _comments;
            set
            {
                _comments = value;
                OnPropertyChanged(nameof(Comments));
            }
        }

        // Option lists for dropdowns
        public ObservableCollection<string> HeaderBoxComponentsOptions { get; } = new ObservableCollection<string>
        {
            "Header Box", "Header Box 1", "Header Box 2", "Header Box 3"
        };

        public ObservableCollection<string> MaterialOptions { get; } = new ObservableCollection<string>
        {
            "SA106-B", "SA234 WPB", "SA283-C", "SA283D", "SA285-C", "SA333-6",
            "SA36", "SA414-G", "SA515-70", "SA516-70", "SA53-B", "SA-283-B"
        };

        public ObservableCollection<string> UnitOptions { get; } = new ObservableCollection<string>
        {
            "inches", "milimeters"
        };

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    
    public class VEInspectionRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

    private string _item = string.Empty;
    private string _condition = string.Empty;
    private string _comments = string.Empty;
    private bool _ncr;
    private string _type = string.Empty;

        public string Item 
        { 
            get => _item; 
            set 
            { 
                _item = value; 
                OnPropertyChanged(nameof(Item)); 
            } 
        }
        
        public string Condition 
        { 
            get => _condition; 
            set 
            { 
                _condition = value; 
                OnPropertyChanged(nameof(Condition)); 
            } 
        }
        
        public string Comments 
        { 
            get => _comments; 
            set 
            { 
                _comments = value; 
                OnPropertyChanged(nameof(Comments)); 
            } 
        }
        
        public bool NCR 
        { 
            get => _ncr; 
            set 
            { 
                _ncr = value; 
                OnPropertyChanged(nameof(NCR)); 
            } 
        }
        
        public string Type 
        { 
            get => _type; 
            set 
            { 
                _type = value; 
                OnPropertyChanged(nameof(Type)); 
            } 
        }
        
        // Option lists for dropdowns
        public ObservableCollection<string> ConditionOptions { get; } = new ObservableCollection<string>
        {
            "N/A", "Accept", "Reject", "Observation"
        };
        
        public ObservableCollection<string> TypeOptions { get; } = new ObservableCollection<string>
        {
            "N/A", 
            "NCR Admin / Regulatory", 
            "NCR Operational", 
            "Needs Repair", 
            "Needs Operational / Maintenance", 
            "Needs Deferred Repair"
        };
        
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class VIInspectionRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

    private string _item = string.Empty;
    private string _condition = string.Empty;
    private string _comments = string.Empty;
    private bool _ncr;
    private string _type = string.Empty;

        public string Item 
        { 
            get => _item; 
            set 
            { 
                _item = value; 
                OnPropertyChanged(nameof(Item)); 
            } 
        }
        
        public string Condition 
        { 
            get => _condition; 
            set 
            { 
                _condition = value; 
                OnPropertyChanged(nameof(Condition)); 
            } 
        }
        
        public string Comments 
        { 
            get => _comments; 
            set 
            { 
                _comments = value; 
                OnPropertyChanged(nameof(Comments)); 
            } 
        }
        
        public bool NCR 
        { 
            get => _ncr; 
            set 
            { 
                _ncr = value; 
                OnPropertyChanged(nameof(NCR)); 
            } 
        }
        
        public string Type 
        { 
            get => _type; 
            set 
            { 
                _type = value; 
                OnPropertyChanged(nameof(Type)); 
            } 
        }
        
        // Option lists for dropdowns
        public ObservableCollection<string> ConditionOptions { get; } = new ObservableCollection<string>
        {
            "N/A", "Accept", "Reject", "Observation"
        };
        
        public ObservableCollection<string> TypeOptions { get; } = new ObservableCollection<string>
        {
            "N/A", 
            "NCR Admin / Regulatory", 
            "NCR Operational", 
            "Needs Repair", 
            "Needs Operational / Maintenance", 
            "Needs Deferred Repair"
        };
        
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    
    public class VesselCMLRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

    private string _cml = string.Empty;
    private string _side = string.Empty;
    private string _component = string.Empty;
    private string _type = string.Empty;
    private string _nominal = string.Empty;
    private string _tMin = string.Empty;
    private string _currentYearLow = string.Empty;
    private string _currentYearAvg = string.Empty;
    private string _previousYearLow = string.Empty;
    private string _previousYearAvg = string.Empty;
    private string _baselineYearLow = string.Empty;
    private string _baselineYearAvg = string.Empty;
    private string _stcr = string.Empty;
    private string _ltcr = string.Empty;
    private string _rl = string.Empty;
    private string _percentLoss = string.Empty;

        public string CML
        {
            get => _cml;
            set
            {
                _cml = value;
                OnPropertyChanged(nameof(CML));
            }
        }

        public string Side
        {
            get => _side;
            set
            {
                _side = value;
                OnPropertyChanged(nameof(Side));
            }
        }

        public string Component
        {
            get => _component;
            set
            {
                _component = value;
                OnPropertyChanged(nameof(Component));
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        public string Nominal
        {
            get => _nominal;
            set
            {
                _nominal = value;
                OnPropertyChanged(nameof(Nominal));
            }
        }

        public string TMin
        {
            get => _tMin;
            set
            {
                _tMin = value;
                OnPropertyChanged(nameof(TMin));
            }
        }

        public string CurrentYearLow
        {
            get => _currentYearLow;
            set
            {
                _currentYearLow = value;
                OnPropertyChanged(nameof(CurrentYearLow));
            }
        }

        public string CurrentYearAvg
        {
            get => _currentYearAvg;
            set
            {
                _currentYearAvg = value;
                OnPropertyChanged(nameof(CurrentYearAvg));
            }
        }

        public string PreviousYearLow
        {
            get => _previousYearLow;
            set
            {
                _previousYearLow = value;
                OnPropertyChanged(nameof(PreviousYearLow));
            }
        }

        public string PreviousYearAvg
        {
            get => _previousYearAvg;
            set
            {
                _previousYearAvg = value;
                OnPropertyChanged(nameof(PreviousYearAvg));
            }
        }

        public string BaselineYearLow
        {
            get => _baselineYearLow;
            set
            {
                _baselineYearLow = value;
                OnPropertyChanged(nameof(BaselineYearLow));
            }
        }

        public string BaselineYearAvg
        {
            get => _baselineYearAvg;
            set
            {
                _baselineYearAvg = value;
                OnPropertyChanged(nameof(BaselineYearAvg));
            }
        }

        public string STCR
        {
            get => _stcr;
            set
            {
                _stcr = value;
                OnPropertyChanged(nameof(STCR));
            }
        }

        public string LTCR
        {
            get => _ltcr;
            set
            {
                _ltcr = value;
                OnPropertyChanged(nameof(LTCR));
            }
        }

        public string RL
        {
            get => _rl;
            set
            {
                _rl = value;
                OnPropertyChanged(nameof(RL));
            }
        }

        public string PercentLoss
        {
            get => _percentLoss;
            set
            {
                _percentLoss = value;
                OnPropertyChanged(nameof(PercentLoss));
            }
        }

        // Option lists for dropdowns
        public ObservableCollection<string> SideOptions { get; } = new ObservableCollection<string>
        {
            "Shell"
        };

        public ObservableCollection<string> ComponentOptions { get; } = new ObservableCollection<string>
        {
            "Shell"
        };

        public VesselCMLRowViewModel()
        {
            // Initialize all string fields to avoid nullability warnings
            _cml = "";
            _side = "Shell";
            _component = "Shell";
            _type = "Pipe";
            _nominal = "";
            _tMin = "";
            _currentYearLow = "";
            _currentYearAvg = "";
            _previousYearLow = "";
            _previousYearAvg = "";
            _baselineYearLow = "";
            _baselineYearAvg = "";
            _stcr = "";
            _ltcr = "";
            _rl = "";
            _percentLoss = "";
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class HeaderBoxCMLRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string _cml;
        private string _side;
        private string _component;
        private string _type;
        private string _nominal;
        private string _tMin;
        private string _currentYearLow;
        private string _currentYearAvg;
        private string _previousYearLow;
        private string _previousYearAvg;
        private string _baselineYearLow;
        private string _baselineYearAvg;
        private string _stcr;
        private string _ltcr;
        private string _rl;
        private string _percentLoss;

        public string CML
        {
            get => _cml;
            set
            {
                _cml = value;
                OnPropertyChanged(nameof(CML));
            }
        }

        public string Side
        {
            get => _side;
            set
            {
                _side = value;
                OnPropertyChanged(nameof(Side));
            }
        }

        public string Component
        {
            get => _component;
            set
            {
                _component = value;
                OnPropertyChanged(nameof(Component));
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        public string Nominal
        {
            get => _nominal;
            set
            {
                _nominal = value;
                OnPropertyChanged(nameof(Nominal));
            }
        }

        public string TMin
        {
            get => _tMin;
            set
            {
                _tMin = value;
                OnPropertyChanged(nameof(TMin));
            }
        }

        public string CurrentYearLow
        {
            get => _currentYearLow;
            set
            {
                _currentYearLow = value;
                OnPropertyChanged(nameof(CurrentYearLow));
            }
        }

        public string CurrentYearAvg
        {
            get => _currentYearAvg;
            set
            {
                _currentYearAvg = value;
                OnPropertyChanged(nameof(CurrentYearAvg));
            }
        }

        public string PreviousYearLow
        {
            get => _previousYearLow;
            set
            {
                _previousYearLow = value;
                OnPropertyChanged(nameof(PreviousYearLow));
            }
        }

        public string PreviousYearAvg
        {
            get => _previousYearAvg;
            set
            {
                _previousYearAvg = value;
                OnPropertyChanged(nameof(PreviousYearAvg));
            }
        }

        public string BaselineYearLow
        {
            get => _baselineYearLow;
            set
            {
                _baselineYearLow = value;
                OnPropertyChanged(nameof(BaselineYearLow));
            }
        }

        public string BaselineYearAvg
        {
            get => _baselineYearAvg;
            set
            {
                _baselineYearAvg = value;
                OnPropertyChanged(nameof(BaselineYearAvg));
            }
        }

        public string STCR
        {
            get => _stcr;
            set
            {
                _stcr = value;
                OnPropertyChanged(nameof(STCR));
            }
        }

        public string LTCR
        {
            get => _ltcr;
            set
            {
                _ltcr = value;
                OnPropertyChanged(nameof(LTCR));
            }
        }

        public string RL
        {
            get => _rl;
            set
            {
                _rl = value;
                OnPropertyChanged(nameof(RL));
            }
        }

        public string PercentLoss
        {
            get => _percentLoss;
            set
            {
                _percentLoss = value;
                OnPropertyChanged(nameof(PercentLoss));
            }
        }

        // Option lists for dropdowns
        public ObservableCollection<string> SideOptions { get; } = new ObservableCollection<string>
        {
            "Shell"
        };

        public ObservableCollection<string> ComponentOptions { get; } = new ObservableCollection<string>
        {
            "Shell"
        };

        public HeaderBoxCMLRowViewModel()
        {
            // Initialize all string fields to avoid nullability warnings
            _cml = "";
            _side = "Shell";
            _component = "Shell";
            _type = "Pipe";
            _nominal = "";
            _tMin = "";
            _currentYearLow = "";
            _currentYearAvg = "";
            _previousYearLow = "";
            _previousYearAvg = "";
            _baselineYearLow = "";
            _baselineYearAvg = "";
            _stcr = "";
            _ltcr = "";
            _rl = "";
            _percentLoss = "";
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class NozzlesCMLRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string _cml;
        private string _side;
        private string _shape;
        private string _type;
        private string _diameter;
        private string _schedule;
        private string _nominal;
        private string _tMin;
        private string _currentYearLow;
        private string _currentYearAvg;
        private string _previousYearLow;
        private string _previousYearAvg;
        private string _baselineYearLow;
        private string _baselineYearAvg;
        private string _stcr;
        private string _ltcr;
        private string _rl;
        private string _percentLoss;

        public string CML
        {
            get => _cml;
            set
            {
                _cml = value;
                OnPropertyChanged(nameof(CML));
            }
        }

        public string Side
        {
            get => _side;
            set
            {
                _side = value;
                OnPropertyChanged(nameof(Side));
            }
        }

        public string Shape
        {
            get => _shape;
            set
            {
                _shape = value;
                OnPropertyChanged(nameof(Shape));
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        public string Diameter
        {
            get => _diameter;
            set
            {
                _diameter = value;
                OnPropertyChanged(nameof(Diameter));
            }
        }

        public string Schedule
        {
            get => _schedule;
            set
            {
                _schedule = value;
                OnPropertyChanged(nameof(Schedule));
            }
        }

        public string Nominal
        {
            get => _nominal;
            set
            {
                _nominal = value;
                OnPropertyChanged(nameof(Nominal));
            }
        }

        public string TMin
        {
            get => _tMin;
            set
            {
                _tMin = value;
                OnPropertyChanged(nameof(TMin));
            }
        }

        public string CurrentYearLow
        {
            get => _currentYearLow;
            set
            {
                _currentYearLow = value;
                OnPropertyChanged(nameof(CurrentYearLow));
            }
        }

        public string CurrentYearAvg
        {
            get => _currentYearAvg;
            set
            {
                _currentYearAvg = value;
                OnPropertyChanged(nameof(CurrentYearAvg));
            }
        }

        public string PreviousYearLow
        {
            get => _previousYearLow;
            set
            {
                _previousYearLow = value;
                OnPropertyChanged(nameof(PreviousYearLow));
            }
        }

        public string PreviousYearAvg
        {
            get => _previousYearAvg;
            set
            {
                _previousYearAvg = value;
                OnPropertyChanged(nameof(PreviousYearAvg));
            }
        }

        public string BaselineYearLow
        {
            get => _baselineYearLow;
            set
            {
                _baselineYearLow = value;
                OnPropertyChanged(nameof(BaselineYearLow));
            }
        }

        public string BaselineYearAvg
        {
            get => _baselineYearAvg;
            set
            {
                _baselineYearAvg = value;
                OnPropertyChanged(nameof(BaselineYearAvg));
            }
        }

        public string STCR
        {
            get => _stcr;
            set
            {
                _stcr = value;
                OnPropertyChanged(nameof(STCR));
            }
        }

        public string LTCR
        {
            get => _ltcr;
            set
            {
                _ltcr = value;
                OnPropertyChanged(nameof(LTCR));
            }
        }

        public string RL
        {
            get => _rl;
            set
            {
                _rl = value;
                OnPropertyChanged(nameof(RL));
            }
        }

        public string PercentLoss
        {
            get => _percentLoss;
            set
            {
                _percentLoss = value;
                OnPropertyChanged(nameof(PercentLoss));
            }
        }

        // Option lists for dropdowns
        public ObservableCollection<string> SideOptions { get; } = new ObservableCollection<string>
        {
            "Shell"
        };

        public ObservableCollection<string> ShapeOptions { get; } = new ObservableCollection<string> 
        { 
            "45° Elbow", "90° Elbow", "Tee", "180°", "360°" 
        };

        public ObservableCollection<string> TypeOptions { get; } = new ObservableCollection<string> 
        { 
            "Nozzle" 
        };

        public ObservableCollection<string> DiameterOptions { get; } = new ObservableCollection<string> 
        { 
            "0.84", "1.05", "1.315", "1.66", "1.9", "2.375", "2.875", 
            "3.5", "4", "4.5", "5", "5.563", "6.625", "8.625", "10.75", 
            "12.75", "14", "16", "18", "20", "22", "22" 
        };

        public ObservableCollection<string> ScheduleOptions { get; } = new ObservableCollection<string> 
        { 
            "5s", "5", "10s", "10", "20", "30", "STD", "40", "60", 
            "XS", "80", "100", "120", "140", "160", "XXS" 
        };

        public NozzlesCMLRowViewModel()
        {
            // Initialize all string fields to avoid nullability warnings
            _cml = "";
            _side = "Shell";
            _shape = "45° Elbow";
            _type = "Nozzle";
            _diameter = "0.84";
            _schedule = "5s";
            _nominal = "";
            _tMin = "";
            _currentYearLow = "";
            _currentYearAvg = "";
            _previousYearLow = "";
            _previousYearAvg = "";
            _baselineYearLow = "";
            _baselineYearAvg = "";
            _stcr = "";
            _ltcr = "";
            _rl = "";
            _percentLoss = "";
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class PipingCMLRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string _cml = "";
        private string _side = "";
        private string _shape = "";
        private string _type = "";
        private string _diameter = "";
        private string _schedule = "";
        private string _nominal = "";
        private string _tMin = "";
        private string _currentYearLow = "";
        private string _currentYearAvg = "";
        private string _previousYearLow = "";
        private string _previousYearAvg = "";
        private string _baselineYearLow = "";
        private string _baselineYearAvg = "";
        private string _stcr = "";
        private string _ltcr = "";
        private string _rl = "";
        private string _percentLoss = "";

        public string CML
        {
            get => _cml;
            set
            {
                _cml = value;
                OnPropertyChanged(nameof(CML));
            }
        }

        public string Side
        {
            get => _side;
            set
            {
                _side = value;
                OnPropertyChanged(nameof(Side));
            }
        }

        public string Shape
        {
            get => _shape;
            set
            {
                _shape = value;
                OnPropertyChanged(nameof(Shape));
            }
        }

        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        public string Diameter
        {
            get => _diameter;
            set
            {
                _diameter = value;
                OnPropertyChanged(nameof(Diameter));
            }
        }

        public string Schedule
        {
            get => _schedule;
            set
            {
                _schedule = value;
                OnPropertyChanged(nameof(Schedule));
            }
        }

        public string Nominal
        {
            get => _nominal;
            set
            {
                _nominal = value;
                OnPropertyChanged(nameof(Nominal));
            }
        }

        public string TMin
        {
            get => _tMin;
            set
            {
                _tMin = value;
                OnPropertyChanged(nameof(TMin));
            }
        }

        public string CurrentYearLow
        {
            get => _currentYearLow;
            set
            {
                _currentYearLow = value;
                OnPropertyChanged(nameof(CurrentYearLow));
            }
        }

        public string CurrentYearAvg
        {
            get => _currentYearAvg;
            set
            {
                _currentYearAvg = value;
                OnPropertyChanged(nameof(CurrentYearAvg));
            }
        }

        public string PreviousYearLow
        {
            get => _previousYearLow;
            set
            {
                _previousYearLow = value;
                OnPropertyChanged(nameof(PreviousYearLow));
            }
        }

        public string PreviousYearAvg
        {
            get => _previousYearAvg;
            set
            {
                _previousYearAvg = value;
                OnPropertyChanged(nameof(PreviousYearAvg));
            }
        }

        public string BaselineYearLow
        {
            get => _baselineYearLow;
            set
            {
                _baselineYearLow = value;
                OnPropertyChanged(nameof(BaselineYearLow));
            }
        }

        public string BaselineYearAvg
        {
            get => _baselineYearAvg;
            set
            {
                _baselineYearAvg = value;
                OnPropertyChanged(nameof(BaselineYearAvg));
            }
        }

        public string STCR
        {
            get => _stcr;
            set
            {
                _stcr = value;
                OnPropertyChanged(nameof(STCR));
            }
        }

        public string LTCR
        {
            get => _ltcr;
            set
            {
                _ltcr = value;
                OnPropertyChanged(nameof(LTCR));
            }
        }

        public string RL
        {
            get => _rl;
            set
            {
                _rl = value;
                OnPropertyChanged(nameof(RL));
            }
        }

        public string PercentLoss
        {
            get => _percentLoss;
            set
            {
                _percentLoss = value;
                OnPropertyChanged(nameof(PercentLoss));
            }
        }

        // Dropdown options
        public List<string> SideOptions { get; } = new List<string> { "Shell" };

        public List<string> ShapeOptions { get; } = new List<string> 
        { 
            "45° Elbow", 
            "90° Elbow", 
            "Tee", 
            "180°", 
            "360°", 
            "Horizontal Band", 
            "Vertical Band", 
            "Bridle", 
            "Level Column", 
            "Level Bottle", 
            "Dampener" 
        };

        public List<string> TypeOptions { get; } = new List<string> { "Nozzle" };

        public List<string> DiameterOptions { get; } = new List<string> 
        { 
            "0.84", 
            "1.05", 
            "1.315", 
            "1.66", 
            "1.9", 
            "2.375", 
            "2.875", 
            "3.5", 
            "4", 
            "4.5", 
            "5", 
            "5.563", 
            "6.625", 
            "8.625", 
            "10.75", 
            "12.75", 
            "14", 
            "16", 
            "18", 
            "20", 
            "22", 
            "24" 
        };

        public List<string> ScheduleOptions { get; } = new List<string> 
        { 
            "5s", 
            "5", 
            "10s", 
            "10", 
            "20", 
            "30", 
            "STD", 
            "40", 
            "60", 
            "XS", 
            "80", 
            "100", 
            "120", 
            "140", 
            "160", 
            "XXS" 
        };

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class InspectionStatusRowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string _ve = "white";
        private string _nde = "white";
        private string _vi = "white";

        public string VE
        {
            get => _ve;
            set
            {
                _ve = value;
                OnPropertyChanged(nameof(VE));
            }
        }

        public string NDE
        {
            get => _nde;
            set
            {
                _nde = value;
                OnPropertyChanged(nameof(NDE));
            }
        }

        public string VI
        {
            get => _vi;
            set
            {
                _vi = value;
                OnPropertyChanged(nameof(VI));
            }
        }

        // Color options for VE dropdown
        public List<string> VEOptions { get; } = new List<string> 
        { 
            "white", 
            "green", 
            "yellow", 
            "blue" 
        };

        // Color options for NDE dropdown
        public List<string> NDEOptions { get; } = new List<string> 
        { 
            "white", 
            "green", 
            "yellow", 
            "blue" 
        };

        // Color options for VI dropdown
        public List<string> VIOptions { get; } = new List<string> 
        { 
            "white", 
            "green", 
            "yellow", 
            "blue" 
        };

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class InspectionStatusViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string _ve = "white";
        private string _nde = "white";
        private string _vi = "white";

        public string VE
        {
            get => _ve;
            set
            {
                _ve = value;
                OnPropertyChanged(nameof(VE));
            }
        }

        public string NDE
        {
            get => _nde;
            set
            {
                _nde = value;
                OnPropertyChanged(nameof(NDE));
            }
        }

        public string VI
        {
            get => _vi;
            set
            {
                _vi = value;
                OnPropertyChanged(nameof(VI));
            }
        }

        // Color options for all dropdowns
        public List<string> ColorOptions { get; } = new List<string> 
        { 
            "white", 
            "green", 
            "yellow", 
            "blue" 
        };

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class DesignInformationViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public InspectionStatusViewModel InspectionStatus { get; } = new InspectionStatusViewModel();

        public ObservableCollection<InspectionStatusRowViewModel> InspectionStatusRows { get; } =
            new ObservableCollection<InspectionStatusRowViewModel>();

        public ObservableCollection<DesignInformationRowViewModel> DesignInfoRows { get; } =
            new ObservableCollection<DesignInformationRowViewModel>();

        public ObservableCollection<ComponentRowViewModel> ComponentsRows { get; } = 
            new ObservableCollection<ComponentRowViewModel>();
        
        public ObservableCollection<HeaderBoxRowViewModel> HeaderBoxRows { get; } = 
            new ObservableCollection<HeaderBoxRowViewModel>();
            
        public ObservableCollection<ComponentRowViewModel> ComponentsDetailsRows { get; } = 
            new ObservableCollection<ComponentRowViewModel>();
            
        public ObservableCollection<VEInspectionRowViewModel> VEInspectionRows { get; } = 
            new ObservableCollection<VEInspectionRowViewModel>();
            
        public ObservableCollection<VIInspectionRowViewModel> VIInspectionRows { get; } = 
            new ObservableCollection<VIInspectionRowViewModel>();
            
        public ObservableCollection<VesselCMLRowViewModel> VesselCMLRows { get; } = 
            new ObservableCollection<VesselCMLRowViewModel>();
            
        public ObservableCollection<HeaderBoxCMLRowViewModel> HeaderBoxCMLRows { get; } = 
            new ObservableCollection<HeaderBoxCMLRowViewModel>();
            
        public ObservableCollection<NozzlesCMLRowViewModel> NozzlesCMLRows { get; } = 
            new ObservableCollection<NozzlesCMLRowViewModel>();
            
        public ObservableCollection<PipingCMLRowViewModel> PipingCMLRows { get; } = 
            new ObservableCollection<PipingCMLRowViewModel>();
            
        public ObservableCollection<FlangeRateRowViewModel> FlangeRateRows { get; } = 
            new ObservableCollection<FlangeRateRowViewModel>();
            
        public ObservableCollection<UTCommentsRowViewModel> UTCommentsRows { get; } = 
            new ObservableCollection<UTCommentsRowViewModel>();
            
        public ObservableCollection<PressureReliefDeviceRowViewModel> PressureReliefDeviceRows { get; } = 
            new ObservableCollection<PressureReliefDeviceRowViewModel>();
            
        public ObservableCollection<PressureReliefDeviceInletOutletRowViewModel> PressureReliefDeviceInletOutletRows { get; } = 
            new ObservableCollection<PressureReliefDeviceInletOutletRowViewModel>();
            
        public ObservableCollection<PressureReliefDeviceInspectionRowViewModel> PressureReliefDeviceInspectionRows { get; } = 
            new ObservableCollection<PressureReliefDeviceInspectionRowViewModel>();

    private RelayCommand? _addRowCommand;
    private RelayCommand? _addFiveRowsCommand;
    private RelayCommand? _removeRowCommand;

    private RelayCommand? _addComponentRowCommand;
    private RelayCommand? _addFiveComponentRowsCommand;
    private RelayCommand? _removeComponentRowCommand;
        
    private RelayCommand? _addHeaderBoxRowCommand;
    private RelayCommand? _addFiveHeaderBoxRowsCommand;
    private RelayCommand? _removeHeaderBoxRowCommand;
        
    private RelayCommand? _addComponentDetailsRowCommand;
    private RelayCommand? _addFiveComponentDetailsRowsCommand;
    private RelayCommand? _removeComponentDetailsRowCommand;
        
    private RelayCommand? _addVesselCMLRowCommand;
    private RelayCommand? _removeVesselCMLRowCommand;
        
    private RelayCommand? _addHeaderBoxCMLRowCommand;
    private RelayCommand? _addFiveHeaderBoxCMLRowsCommand;
    private RelayCommand? _removeHeaderBoxCMLRowCommand;
        
    private RelayCommand? _addNozzlesCMLRowCommand;
    private RelayCommand? _addFiveNozzlesCMLRowsCommand;
    private RelayCommand? _removeNozzlesCMLRowCommand;
        
    private RelayCommand? _addPipingCMLRowCommand;
    private RelayCommand? _addFivePipingCMLRowsCommand;
    private RelayCommand? _removePipingCMLRowCommand;

    private RelayCommand? _addFlangeRateRowCommand;
    private RelayCommand? _addFiveFlangeRateRowsCommand;
    private RelayCommand? _removeFlangeRateRowCommand;

    private RelayCommand? _addUTCommentsRowCommand;
    private RelayCommand? _addFiveUTCommentsRowsCommand;
    private RelayCommand? _removeUTCommentsRowCommand;

    private RelayCommand? _addPressureReliefDeviceRowCommand;
    private RelayCommand? _addFivePressureReliefDeviceRowsCommand;
    private RelayCommand? _removePressureReliefDeviceRowCommand;

        public ICommand AddRowCommand => _addRowCommand ??= new RelayCommand(_ => AddRow());
        public ICommand AddFiveRowsCommand => _addFiveRowsCommand ??= new RelayCommand(_ => AddFiveRows());
        public ICommand RemoveRowCommand => _removeRowCommand ??= new RelayCommand(RemoveRow);

        public ICommand AddComponentRowCommand => _addComponentRowCommand ??= new RelayCommand(_ => AddComponentRow());
        public ICommand AddFiveComponentRowsCommand => _addFiveComponentRowsCommand ??= new RelayCommand(_ => AddFiveComponentRows());
        public ICommand RemoveComponentRowCommand => _removeComponentRowCommand ??= new RelayCommand(RemoveComponentRow);
        
        public ICommand AddHeaderBoxRowCommand => _addHeaderBoxRowCommand ??= new RelayCommand(_ => AddHeaderBoxRow());
        public ICommand AddFiveHeaderBoxRowsCommand => _addFiveHeaderBoxRowsCommand ??= new RelayCommand(_ => AddFiveHeaderBoxRows());
        public ICommand RemoveHeaderBoxRowCommand => _removeHeaderBoxRowCommand ??= new RelayCommand(RemoveHeaderBoxRow);
        
        public ICommand AddComponentDetailsRowCommand => _addComponentDetailsRowCommand ??= new RelayCommand(_ => AddComponentDetailsRow());
        public ICommand AddFiveComponentDetailsRowsCommand => _addFiveComponentDetailsRowsCommand ??= new RelayCommand(_ => AddFiveComponentDetailsRows());
        public ICommand RemoveComponentDetailsRowCommand => _removeComponentDetailsRowCommand ??= new RelayCommand(RemoveComponentDetailsRow);
        
        public ICommand AddVesselCMLRowCommand => _addVesselCMLRowCommand ??= new RelayCommand(_ => AddVesselCMLRow());
        public ICommand RemoveVesselCMLRowCommand => _removeVesselCMLRowCommand ??= new RelayCommand(RemoveVesselCMLRow);
        
        public ICommand AddHeaderBoxCMLRowCommand => _addHeaderBoxCMLRowCommand ??= new RelayCommand(_ => AddHeaderBoxCMLRow());
        public ICommand AddFiveHeaderBoxCMLRowsCommand => _addFiveHeaderBoxCMLRowsCommand ??= new RelayCommand(_ => AddFiveHeaderBoxCMLRows());
        public ICommand RemoveHeaderBoxCMLRowCommand => _removeHeaderBoxCMLRowCommand ??= new RelayCommand(RemoveHeaderBoxCMLRow);
        
        public ICommand AddNozzlesCMLRowCommand => _addNozzlesCMLRowCommand ??= new RelayCommand(_ => AddNozzlesCMLRow());
        public ICommand AddFiveNozzlesCMLRowsCommand => _addFiveNozzlesCMLRowsCommand ??= new RelayCommand(_ => AddFiveNozzlesCMLRows());
        public ICommand RemoveNozzlesCMLRowCommand => _removeNozzlesCMLRowCommand ??= new RelayCommand(RemoveNozzlesCMLRow);
        
        public ICommand AddPipingCMLRowCommand => _addPipingCMLRowCommand ??= new RelayCommand(_ => AddPipingCMLRow());
        public ICommand AddFivePipingCMLRowsCommand => _addFivePipingCMLRowsCommand ??= new RelayCommand(_ => AddFivePipingCMLRows());
        public ICommand RemovePipingCMLRowCommand => _removePipingCMLRowCommand ??= new RelayCommand(RemovePipingCMLRow);

        public ICommand AddFlangeRateRowCommand => _addFlangeRateRowCommand ??= new RelayCommand(_ => AddFlangeRateRow());
        public ICommand AddFiveFlangeRateRowsCommand => _addFiveFlangeRateRowsCommand ??= new RelayCommand(_ => AddFiveFlangeRateRows());
        public ICommand RemoveFlangeRateRowCommand => _removeFlangeRateRowCommand ??= new RelayCommand(RemoveFlangeRateRow);

        public ICommand AddUTCommentsRowCommand => _addUTCommentsRowCommand ??= new RelayCommand(_ => AddUTCommentsRow());
        public ICommand AddFiveUTCommentsRowsCommand => _addFiveUTCommentsRowsCommand ??= new RelayCommand(_ => AddFiveUTCommentsRows());
        public ICommand RemoveUTCommentsRowCommand => _removeUTCommentsRowCommand ??= new RelayCommand(RemoveUTCommentsRow);

        public ICommand AddPressureReliefDeviceRowCommand => _addPressureReliefDeviceRowCommand ??= new RelayCommand(_ => AddPressureReliefDeviceRow());
        public ICommand AddFivePressureReliefDeviceRowsCommand => _addFivePressureReliefDeviceRowsCommand ??= new RelayCommand(_ => AddFivePressureReliefDeviceRows());
        public ICommand RemovePressureReliefDeviceRowCommand => _removePressureReliefDeviceRowCommand ??= new RelayCommand(RemovePressureReliefDeviceRow);

        public DesignInformationViewModel()
        {
            // Add a default inspection status row
            InspectionStatusRows.Add(new InspectionStatusRowViewModel
            {
                VE = "white",
                NDE = "white", 
                VI = "white"
            });

            // Add a default row with first options selected
            var newRow = new DesignInformationRowViewModel
            {
                Side = "Tube",  // First option
                Service = "Sour Gas", // First option
                PressureUnit = "PSA", // First option
                TempUnit = "F", // First option
                Unit = "F", // First option
                Efficiency = "RT-1", // First option
                CorrosionAllowance = "",
                PWHT = false
            };

            DesignInfoRows.Add(newRow);

            AddComponentRow();

            AddHeaderBoxRow();

            AddComponentDetailsRow();

            string[] inspectionItems = new string[] {
                "Name Plate", "Shell", "Heads", "Nozzles", "Support", 
                "Anchor Bolts", "Grounding", "Ladder/Platform", "Pipping", 
                "Valves", "Flange Connections", "Pressure Gauge", 
                "Temperature Gauge", "Sight Glass/Level Gauge", "Auxiliary Equipment", 
                "Insulation Condition", "Alignment", "Leaks", "NDE Inspecton"
            };
            
            foreach (var item in inspectionItems)
            {
                VEInspectionRows.Add(new VEInspectionRowViewModel 
                { 
                    Item = item,
                    Condition = "N/A",
                    Type = "N/A",
                    NCR = false
                });
            }

            // Initialize Visual Internal Inspection rows with predefined items
            string[] viInspectionItems = new string[] {
                "NAME PLATE", 
                "SHELL", 
                "HEAD", 
                "NOZZLES", 
                "MANWAY", 
                "GASKET SURFACE", 
                "INTERNAL COMPONENTS", 
                "WELD SEAMS", 
                "HEATING COIL", 
                "DEMISTER PAD", 
                "INTERNAL COATING", 
                "TUBE SHEET", 
                "TUBE BUNDLE", 
                "TRAYS", 
                "FILTER", 
                "BAFFLES", 
                "OTHERS", 
                "FIRE TUBE", 
                "NDE INSPECTION"
            };
            
            foreach (var item in viInspectionItems)
            {
                VIInspectionRows.Add(new VIInspectionRowViewModel 
                { 
                    Item = item,
                    Condition = "N/A",
                    Type = "N/A",
                    NCR = false
                });
            }
            
            // Initialize some default VesselCML rows
            for (int i = 0; i < 5; i++)
            {
                VesselCMLRows.Add(new VesselCMLRowViewModel());
            }
            
            // Initialize some default HeaderBoxCML rows
            for (int i = 0; i < 5; i++)
            {
                HeaderBoxCMLRows.Add(new HeaderBoxCMLRowViewModel());
            }
            
            // Initialize some default FlangeRate rows
            for (int i = 0; i < 3; i++)
            {
                FlangeRateRows.Add(new FlangeRateRowViewModel
                {
                    Side = "Shell",
                    Service = "Sour Gas",
                    FlangeRate = "150",
                    Temperature = "100",
                    Pressure = ""
                });
            }

            // Initialize a default UT Comments row
            UTCommentsRows.Add(new UTCommentsRowViewModel
            {
                Comments = ""
            });

            // Initialize a default Pressure Relief Device row
            PressureReliefDeviceRows.Add(new PressureReliefDeviceRowViewModel
            {
                PRDSide = "Shell",
                Description = "",
                ModelNumber = "",
                SN = "",
                CRN = "",
                SetPressure = "",
                Capacity = "",
                PRDLocation = "",
                ServiceDate = null,
                ServiceCompany = "",
                TagNumber = "",
                PRDId = "",
                Manufacturer = "",
                SetPressureUnit = "PSI",
                CapacityUnit = "SCFM",
                Comments = ""
            });

            // Initialize exactly 2 rows for Pressure Relief Device Inlet/Outlet (fixed rows)
            PressureReliefDeviceInletOutletRows.Add(new PressureReliefDeviceInletOutletRowViewModel
            {
                Title = "INLET",
                SizeValue = "",
                SizeUnit = "in",
                Type = "",
                FlangeRateValue = "-",
                FlangeRateUnit = "-",
                BlockValve = "no",
                CarsealLocked = "no",
                CarsealNumber = ""
            });

            PressureReliefDeviceInletOutletRows.Add(new PressureReliefDeviceInletOutletRowViewModel
            {
                Title = "OUTLET",
                SizeValue = "",
                SizeUnit = "in",
                Type = "",
                FlangeRateValue = "-",
                FlangeRateUnit = "-",
                BlockValve = "no",
                CarsealLocked = "no",
                CarsealNumber = ""
            });

            // Initialize exactly 16 rows for Pressure Relief Device Inspection (fixed rows)
            for (int i = 0; i < PressureReliefDeviceInspectionRowViewModel.PredefinedItems.Length; i++)
            {
                PressureReliefDeviceInspectionRows.Add(new PressureReliefDeviceInspectionRowViewModel
                {
                    Item = PressureReliefDeviceInspectionRowViewModel.PredefinedItems[i],
                    Condition = "N/A",
                    NCR = false,
                    Type = "N/A"
                });
            }
        }

        private void AddRow()
        {
            var newRow = new DesignInformationRowViewModel
            {
                Side = "Tube",
                Service = "Sour Gas",
                PressureUnit = "PSA",
                TempUnit = "F",
                Unit = "F",
                Efficiency = "RT-1",
                CorrosionAllowance = "",
                PWHT = false
            };

            DesignInfoRows.Add(newRow);
            OnPropertyChanged(nameof(DesignInfoRows));
        }

        private void AddFiveRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddRow();
            }
        }

        private void RemoveRow(object? parameter)
        {
            if (parameter is DesignInformationRowViewModel row)
            {
                DesignInfoRows.Remove(row);
                OnPropertyChanged(nameof(DesignInfoRows));
            }
        }

        private void AddComponentRow()
        {
            var newRow = new ComponentRowViewModel
            {
                Component = "Shell",
                Type = "Pipe",
                Material = "SA106-B",
                DiameterType = "outside"
            };
            
            ComponentsRows.Add(newRow);
            OnPropertyChanged(nameof(ComponentsRows));
        }

        private void AddFiveComponentRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddComponentRow();
            }
        }

        private void RemoveComponentRow(object? parameter)
        {
            if (parameter is ComponentRowViewModel row)
            {
                ComponentsRows.Remove(row);
                OnPropertyChanged(nameof(ComponentsRows));
            }
        }

        private void AddHeaderBoxRow()
        {
            var newRow = new HeaderBoxRowViewModel
            {
                Component = "Header Box",
                Material = "SA106-B",
                Unit = "inches"
            };
            
            HeaderBoxRows.Add(newRow);
            OnPropertyChanged(nameof(HeaderBoxRows));
        }

        private void AddFiveHeaderBoxRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddHeaderBoxRow();
            }
        }

        private void RemoveHeaderBoxRow(object? parameter)
        {
            if (parameter is HeaderBoxRowViewModel row)
            {
                HeaderBoxRows.Remove(row);
                OnPropertyChanged(nameof(HeaderBoxRows));
            }
        }

        private void AddComponentDetailsRow()
        {
            var newRow = new ComponentRowViewModel
            {
                Component = "Shell",
                Type = "Pipe",
                Material = "SA106-B",
                DiameterType = "outside"
            };
            
            ComponentsDetailsRows.Add(newRow);
            OnPropertyChanged(nameof(ComponentsDetailsRows));
        }

        private void AddFiveComponentDetailsRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddComponentDetailsRow();
            }
        }

        private void RemoveComponentDetailsRow(object? parameter)
        {
            if (parameter is ComponentRowViewModel row)
            {
                ComponentsDetailsRows.Remove(row);
                OnPropertyChanged(nameof(ComponentsDetailsRows));
            }
        }

        private void AddVesselCMLRow()
        {
            var newRow = new VesselCMLRowViewModel();
            VesselCMLRows.Add(newRow);
            OnPropertyChanged(nameof(VesselCMLRows));
        }

        private void RemoveVesselCMLRow(object? parameter)
        {
            if (parameter is VesselCMLRowViewModel row)
            {
                VesselCMLRows.Remove(row);
                OnPropertyChanged(nameof(VesselCMLRows));
            }
        }

        private void AddHeaderBoxCMLRow()
        {
            var newRow = new HeaderBoxCMLRowViewModel();
            HeaderBoxCMLRows.Add(newRow);
            OnPropertyChanged(nameof(HeaderBoxCMLRows));
        }

        private void AddFiveHeaderBoxCMLRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddHeaderBoxCMLRow();
            }
        }

        private void RemoveHeaderBoxCMLRow(object? parameter)
        {
            if (parameter is HeaderBoxCMLRowViewModel row)
            {
                HeaderBoxCMLRows.Remove(row);
                OnPropertyChanged(nameof(HeaderBoxCMLRows));
            }
        }

        private void AddNozzlesCMLRow()
        {
            var newRow = new NozzlesCMLRowViewModel();
            NozzlesCMLRows.Add(newRow);
            OnPropertyChanged(nameof(NozzlesCMLRows));
        }

        private void AddFiveNozzlesCMLRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddNozzlesCMLRow();
            }
        }

        private void RemoveNozzlesCMLRow(object? parameter)
        {
            if (parameter is NozzlesCMLRowViewModel row)
            {
                NozzlesCMLRows.Remove(row);
                OnPropertyChanged(nameof(NozzlesCMLRows));
            }
        }

        private void AddPipingCMLRow()
        {
            var newRow = new PipingCMLRowViewModel();
            PipingCMLRows.Add(newRow);
            OnPropertyChanged(nameof(PipingCMLRows));
        }

        private void AddFivePipingCMLRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddPipingCMLRow();
            }
        }

        private void RemovePipingCMLRow(object? parameter)
        {
            if (parameter is PipingCMLRowViewModel row)
            {
                PipingCMLRows.Remove(row);
                OnPropertyChanged(nameof(PipingCMLRows));
            }
        }

        private void AddFlangeRateRow()
        {
            var newRow = new FlangeRateRowViewModel
            {
                Side = "Shell",
                Service = "Sour Gas",
                FlangeRate = "150",
                Temperature = "100",
                Pressure = ""
            };
            FlangeRateRows.Add(newRow);
            OnPropertyChanged(nameof(FlangeRateRows));
        }

        private void AddFiveFlangeRateRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddFlangeRateRow();
            }
        }

        private void RemoveFlangeRateRow(object? parameter)
        {
            if (parameter is FlangeRateRowViewModel row)
            {
                FlangeRateRows.Remove(row);
                OnPropertyChanged(nameof(FlangeRateRows));
            }
        }

        private void AddUTCommentsRow()
        {
            var newRow = new UTCommentsRowViewModel
            {
                Comments = ""
            };
            UTCommentsRows.Add(newRow);
            OnPropertyChanged(nameof(UTCommentsRows));
        }

        private void AddFiveUTCommentsRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddUTCommentsRow();
            }
        }

        private void RemoveUTCommentsRow(object? parameter)
        {
            if (parameter is UTCommentsRowViewModel row)
            {
                UTCommentsRows.Remove(row);
                OnPropertyChanged(nameof(UTCommentsRows));
            }
        }

        private void AddPressureReliefDeviceRow()
        {
            var newRow = new PressureReliefDeviceRowViewModel
            {
                PRDSide = "Shell",
                Description = "",
                ModelNumber = "",
                SN = "",
                CRN = "",
                SetPressure = "",
                Capacity = "",
                PRDLocation = "",
                ServiceDate = null,
                ServiceCompany = "",
                TagNumber = "",
                PRDId = "",
                Manufacturer = "",
                SetPressureUnit = "PSI",
                CapacityUnit = "SCFM",
                Comments = ""
            };
            PressureReliefDeviceRows.Add(newRow);
            OnPropertyChanged(nameof(PressureReliefDeviceRows));
        }

        private void AddFivePressureReliefDeviceRows()
        {
            for (int i = 0; i < 5; i++)
            {
                AddPressureReliefDeviceRow();
            }
        }

        private void RemovePressureReliefDeviceRow(object? parameter)
        {
            if (parameter is PressureReliefDeviceRowViewModel row)
            {
                PressureReliefDeviceRows.Remove(row);
                OnPropertyChanged(nameof(PressureReliefDeviceRows));
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);

        public void Execute(object? parameter) => _execute(parameter);
    }
}