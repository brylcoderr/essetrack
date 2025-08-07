using Front_essetrack.Services;
using System.ComponentModel.DataAnnotations.Schema;


namespace Front_essetrack.Models
{
    public class ModernPaginationNumber : ISyncEntity
    {
        public int Id { get; set; }  // ✅ Required by ISyncEntity

        public int Page { get; set; }
        public string DisplayText { get; set; }
        public bool IsSeparator { get; set; }
        public bool IsCurrent { get; set; }
            [Column("is_synced")]
    public bool IsSynced { get; set; } = false;
    }
}
