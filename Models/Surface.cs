using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Text.Json.Serialization;
using Front_essetrack.Services;

namespace Front_essetrack.Models
{
    public class Surface : ISyncEntity, INotifyPropertyChanged
    {
        private int _id;
        private string _surfaceName = string.Empty;
        private DateTime? _createdAt;
        private DateTime? _updatedAt;
        private int? _areaId;
        private Area? _area;
        private bool _isSelected;

        public bool isInserted { get; set; } = false;
            [Column("is_synced")]
    public bool IsSynced { get; set; } = false;

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        public string SurfaceName
        {
            get => _surfaceName;
            set
            {
                _surfaceName = value;
                OnPropertyChanged(nameof(SurfaceName));
            }
        }

        public DateTime? CreatedAt
        {
            get => _createdAt;
            set
            {
                _createdAt = value;
                OnPropertyChanged(nameof(CreatedAt));
            }
        }

        public DateTime? UpdatedAt
        {
            get => _updatedAt;
            set
            {
                _updatedAt = value;
                OnPropertyChanged(nameof(UpdatedAt));
            }
        }

        public int? AreaId
        {
            get => _areaId;
            set
            {
                _areaId = value;
                OnPropertyChanged(nameof(AreaId));
            }
        }

        [ForeignKey("AreaId")]
        [JsonIgnore]
        public virtual Area? area
        {
            get => _area;
            set
            {
                _area = value;
                OnPropertyChanged(nameof(area));
            }
        }

        [NotMapped]
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
