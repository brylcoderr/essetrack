using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Front_essetrack.payload.modelView
{
    public class PressureReliefDeviceInletOutletRowViewModel : INotifyPropertyChanged
    {
        private string _title = string.Empty;
        private string _sizeValue = string.Empty;
        private string _sizeUnit = "in";
        private string _type = string.Empty;
        private string _flangeRateValue = "-";
        private string _flangeRateUnit = "-";
        private string _blockValve = "no";
        private string _carsealLocked = "no";
        private string _carsealNumber = string.Empty;

        // Title (INLET or OUTLET)
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        // Size Value
        public string SizeValue
        {
            get => _sizeValue;
            set
            {
                _sizeValue = value;
                OnPropertyChanged(nameof(SizeValue));
            }
        }

        // Size Unit
        public string SizeUnit
        {
            get => _sizeUnit;
            set
            {
                _sizeUnit = value;
                OnPropertyChanged(nameof(SizeUnit));
            }
        }

        // Type
        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged(nameof(Type));
            }
        }

        // Flange Rate Value
        public string FlangeRateValue
        {
            get => _flangeRateValue;
            set
            {
                _flangeRateValue = value;
                OnPropertyChanged(nameof(FlangeRateValue));
            }
        }

        // Flange Rate Unit
        public string FlangeRateUnit
        {
            get => _flangeRateUnit;
            set
            {
                _flangeRateUnit = value;
                OnPropertyChanged(nameof(FlangeRateUnit));
            }
        }

        // Block Valve
        public string BlockValve
        {
            get => _blockValve;
            set
            {
                _blockValve = value;
                OnPropertyChanged(nameof(BlockValve));
            }
        }

        // Carseal / Locked
        public string CarsealLocked
        {
            get => _carsealLocked;
            set
            {
                _carsealLocked = value;
                OnPropertyChanged(nameof(CarsealLocked));
            }
        }

        // Carseal#
        public string CarsealNumber
        {
            get => _carsealNumber;
            set
            {
                _carsealNumber = value;
                OnPropertyChanged(nameof(CarsealNumber));
            }
        }

        // Options for dropdowns
        public ObservableCollection<string> SizeUnitOptions { get; } = new ObservableCollection<string> { "in", "mm" };
        
        public ObservableCollection<string> TypeOptions { get; } = new ObservableCollection<string> 
        { 
            "MNPT", "FNPT", "RF", "RTJ", "FF", "Threaded" 
        };
        
        public ObservableCollection<string> FlangeRateValueOptions { get; } = new ObservableCollection<string> 
        { 
            "-", "150", "300", "400", "600", "900", "1500", "2500" 
        };
        
        public ObservableCollection<string> FlangeRateUnitOptions { get; } = new ObservableCollection<string> 
        { 
            "-", "lb" 
        };
        
        public ObservableCollection<string> BlockValveOptions { get; } = new ObservableCollection<string> 
        { 
            "no", "yes" 
        };
        
        public ObservableCollection<string> CarsealLockedOptions { get; } = new ObservableCollection<string> 
        { 
            "yes", "no" 
        };

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}