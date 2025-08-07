using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.ComponentModel;
using Front_essetrack.Services;



namespace Front_essetrack.Models
{
    [Table("t_district")]
    public class District : ISyncEntity, INotifyPropertyChanged
    {
        private bool _isSelected;
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int? clientId { get; set; }
        [Required]
        public string? DistrictName { get; set; }
        [ForeignKey("ClientId")]
        [JsonIgnore]
        public string? client { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public virtual ICollection<Area>? Areas { get; set; }
        public bool? isInserted { get; set; } = false;
            [Column("is_synced")]
    public bool IsSynced { get; set; } = false;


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
