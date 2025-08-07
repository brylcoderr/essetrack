using System.ComponentModel.DataAnnotations;
using Front_essetrack.Services;
using System.ComponentModel.DataAnnotations.Schema;


namespace Front_essetrack.Models
{
    public class AssetType : ISyncEntity
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        [Column("is_synced")]
        public bool IsSynced { get; set; } = false;

    }
} 