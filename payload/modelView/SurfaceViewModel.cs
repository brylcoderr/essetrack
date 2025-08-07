using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Front_essetrack.payload.modelView
{
    public class SurfaceViewModel : INotifyPropertyChanged
    {
        private bool _isSelected;

        public int? Id { get; set; }
        public string? SurfaceName { get; set; }
        public string? AreaName { get; set; }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
