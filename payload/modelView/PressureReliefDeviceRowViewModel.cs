using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Front_essetrack.payload.modelView
{
    public class PressureReliefDeviceRowViewModel : INotifyPropertyChanged
    {
        private string _prdSide = string.Empty;
        private string _description = string.Empty;
        private string _modelNumber = string.Empty;
        private string _sn = string.Empty;
        private string _crn = string.Empty;
        private string _setPressure = string.Empty;
        private string _capacity = string.Empty;
        private string _prdLocation = string.Empty;
        private DateTime? _serviceDate;
        private string _serviceCompany = string.Empty;
        private string _tagNumber = string.Empty;
        private string _prdId = string.Empty;
        private string _manufacturer = string.Empty;
        private string _setPressureUnit = "PSI";
        private string _capacityUnit = "SCFM";
        private string _comments = string.Empty;

        public string PRDSide
        {
            get => _prdSide;
            set
            {
                if (_prdSide != value)
                {
                    _prdSide = value;
                    OnPropertyChanged(nameof(PRDSide));
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public string ModelNumber
        {
            get => _modelNumber;
            set
            {
                if (_modelNumber != value)
                {
                    _modelNumber = value;
                    OnPropertyChanged(nameof(ModelNumber));
                }
            }
        }

        public string SN
        {
            get => _sn;
            set
            {
                if (_sn != value)
                {
                    _sn = value;
                    OnPropertyChanged(nameof(SN));
                }
            }
        }

        public string CRN
        {
            get => _crn;
            set
            {
                if (_crn != value)
                {
                    _crn = value;
                    OnPropertyChanged(nameof(CRN));
                }
            }
        }

        public string SetPressure
        {
            get => _setPressure;
            set
            {
                if (_setPressure != value)
                {
                    _setPressure = value;
                    OnPropertyChanged(nameof(SetPressure));
                }
            }
        }

        public string Capacity
        {
            get => _capacity;
            set
            {
                if (_capacity != value)
                {
                    _capacity = value;
                    OnPropertyChanged(nameof(Capacity));
                }
            }
        }

        public string PRDLocation
        {
            get => _prdLocation;
            set
            {
                if (_prdLocation != value)
                {
                    _prdLocation = value;
                    OnPropertyChanged(nameof(PRDLocation));
                }
            }
        }

        public DateTime? ServiceDate
        {
            get => _serviceDate;
            set
            {
                if (_serviceDate != value)
                {
                    _serviceDate = value;
                    OnPropertyChanged(nameof(ServiceDate));
                }
            }
        }

        public string ServiceCompany
        {
            get => _serviceCompany;
            set
            {
                if (_serviceCompany != value)
                {
                    _serviceCompany = value;
                    OnPropertyChanged(nameof(ServiceCompany));
                }
            }
        }

        public string TagNumber
        {
            get => _tagNumber;
            set
            {
                if (_tagNumber != value)
                {
                    _tagNumber = value;
                    OnPropertyChanged(nameof(TagNumber));
                }
            }
        }

        public string PRDId
        {
            get => _prdId;
            set
            {
                if (_prdId != value)
                {
                    _prdId = value;
                    OnPropertyChanged(nameof(PRDId));
                }
            }
        }

        public string Manufacturer
        {
            get => _manufacturer;
            set
            {
                if (_manufacturer != value)
                {
                    _manufacturer = value;
                    OnPropertyChanged(nameof(Manufacturer));
                }
            }
        }

        public string SetPressureUnit
        {
            get => _setPressureUnit;
            set
            {
                if (_setPressureUnit != value)
                {
                    _setPressureUnit = value;
                    OnPropertyChanged(nameof(SetPressureUnit));
                }
            }
        }

        public string CapacityUnit
        {
            get => _capacityUnit;
            set
            {
                if (_capacityUnit != value)
                {
                    _capacityUnit = value;
                    OnPropertyChanged(nameof(CapacityUnit));
                }
            }
        }

        public string Comments
        {
            get => _comments;
            set
            {
                if (_comments != value)
                {
                    _comments = value;
                    OnPropertyChanged(nameof(Comments));
                }
            }
        }

        // Options for dropdowns
        public ObservableCollection<string> PRDSideOptions { get; } = new ObservableCollection<string>
        {
            "Shell"
        };

        public ObservableCollection<string> SetPressureUnitOptions { get; } = new ObservableCollection<string>
        {
            "PSI", "KPA"
        };

        public ObservableCollection<string> CapacityUnitOptions { get; } = new ObservableCollection<string>
        {
            "SCFM", "CFM", "GPM", "USGPM", "LPM", "M3/MIN", "M3/HR", "BTU/HR"
        };

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}