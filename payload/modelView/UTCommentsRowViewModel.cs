using System.ComponentModel;

namespace Front_essetrack.payload.modelView
{
    public class UTCommentsRowViewModel : INotifyPropertyChanged
    {
        private string _comments = string.Empty;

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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}