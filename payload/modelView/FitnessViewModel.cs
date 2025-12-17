using System.ComponentModel;

namespace Front_essetrack.payload.modelView
{
    public class FitnessViewModel : INotifyPropertyChanged
    {
    public event PropertyChangedEventHandler? PropertyChanged;

        private bool _isVesselFitForService = true;
        private bool _isInService = false;
        private bool _isOutOfService = false;
        private bool _isIdle = false;
        private bool _isScrap = false;
        private string _recommendedInspectionInterval = "";

        public bool IsVesselFitForService
        {
            get => _isVesselFitForService;
            set
            {
                _isVesselFitForService = value;
                if (value) IsVesselNotFitForService = false;
                OnPropertyChanged(nameof(IsVesselFitForService));
            }
        }

        public bool IsVesselNotFitForService
        {
            get => !_isVesselFitForService;
            set
            {
                _isVesselFitForService = !value;
                OnPropertyChanged(nameof(IsVesselNotFitForService));
                OnPropertyChanged(nameof(IsVesselFitForService));
            }
        }

        public bool IsInService
        {
            get => _isInService;
            set
            {
                _isInService = value;
                OnPropertyChanged(nameof(IsInService));
            }
        }

        public bool IsOutOfService
        {
            get => _isOutOfService;
            set
            {
                _isOutOfService = value;
                OnPropertyChanged(nameof(IsOutOfService));
            }
        }

        public bool IsIdle
        {
            get => _isIdle;
            set
            {
                _isIdle = value;
                OnPropertyChanged(nameof(IsIdle));
            }
        }

        public bool IsScrap
        {
            get => _isScrap;
            set
            {
                _isScrap = value;
                OnPropertyChanged(nameof(IsScrap));
            }
        }

        public string RecommendedInspectionInterval
        {
            get => _recommendedInspectionInterval;
            set
            {
                _recommendedInspectionInterval = value;
                OnPropertyChanged(nameof(RecommendedInspectionInterval));
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}  