using System.ComponentModel;

namespace Front_essetrack.Models
{
    public class PaginationNumber : INotifyPropertyChanged
    {
        private int _number;
        private bool _isCurrentPage;
        private bool _isSelected;

        public int Number
        {
            get => _number;
            set
            {
                _number = value;
                OnPropertyChanged(nameof(Number));
            }
        }

        public bool IsCurrentPage
        {
            get => _isCurrentPage;
            set
            {
                _isCurrentPage = value;
                IsSelected = value;
                OnPropertyChanged(nameof(IsCurrentPage));
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
} 