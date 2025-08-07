using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Front_essetrack.Services;


namespace Front_essetrack.Models
{
    [Table("assets")]
    public class Asset : ISyncEntity, INotifyPropertyChanged
    {
        private bool _isSelected;

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }  // ✅ Non-nullable, matches ISyncEntity

        public int? company_id { get; set; }
        public string? inspection_observation { get; set; }
        public string? inspection_recommendation { get; set; }
        public string? facility { get; set; }
        public int? surface_id { get; set; }
        public string? dh { get; set; }
        public string? equipment_id { get; set; }
        public string? serial_number { get; set; }
        public string? crn { get; set; }
        public string? national_board { get; set; }
        public string? equipement_description { get; set; }
        public string? equipement_category { get; set; }
        public string? manufacturer { get; set; }
        public string? date_built { get; set; }
        public string? manway { get; set; }
        public string? status { get; set; }
        public string? service { get; set; }
        public string? inspection_type { get; set; }
        public int? asset_type_id { get; set; }
        public DateOnly? last_inspection_date { get; set; }
        public DateOnly? next_inspection_date { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set; }
        public string? a_number { get; set; }
        public int? cmp_owner_id { get; set; }
        public bool? isInserted { get; set; } = false;

        [Column("is_synced")]
        public bool IsSynced { get; set; } = false;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
