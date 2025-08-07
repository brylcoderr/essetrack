using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Front_essetrack.Services;


namespace Front_essetrack.Models
{
    public class Area : ISyncEntity, INotifyPropertyChanged
    {
        private bool _isSelected;
        public string? district { get; set; }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? Title { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
            [Column("is_synced")]
    public bool IsSynced { get; set; } = false;


        public int? DistrictId { get; set; }

        [ForeignKey("DistrictId")]
        [JsonIgnore]
        public District? District { get; set; }
        public virtual ICollection<Surface>? Surfaces { get; set; }
        public bool? isInserted { get; set; } = false;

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