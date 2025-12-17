using System;
using System.ComponentModel;

namespace Front_essetrack.payload.modelView
{
    public class YearsInformationViewModel : INotifyPropertyChanged
    {
    public event PropertyChangedEventHandler? PropertyChanged;

        private DateTime? _baselineYear;
        private DateTime? _previousYear;
        private DateTime? _currentYear;

        public DateTime? BaselineYear
        {
            get => _baselineYear;
            set
            {
                _baselineYear = value;
                OnPropertyChanged(nameof(BaselineYear));
            }
        }

        public DateTime? PreviousYear
        {
            get => _previousYear;
            set
            {
                _previousYear = value;
                OnPropertyChanged(nameof(PreviousYear));
            }
        }

        public DateTime? CurrentYear
        {
            get => _currentYear;
            set
            {
                _currentYear = value;
                OnPropertyChanged(nameof(CurrentYear));
            }
        }

        public YearsInformationViewModel()
        {
            // Initialize with default values if needed
            CurrentYear = DateTime.Now;
            PreviousYear = DateTime.Now.AddYears(-1);
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}