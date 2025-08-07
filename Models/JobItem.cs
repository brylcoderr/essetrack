using Front_essetrack.Services;
using System.ComponentModel.DataAnnotations.Schema;


namespace Front_essetrack.Models
{
    public class JobItem : ISyncEntity
    {
        public int Id { get; set; }  // ✅ Required for ISyncEntity

        public string Company { get; set; }
        public string Title { get; set; }
        public string ETStatus { get; set; }
        public string Owner { get; set; }
        public string Client { get; set; }
        public string Status { get; set; }
        public int Assets { get; set; }
        public int AssignedJobs { get; set; }

           [Column("is_synced")]
    public bool IsSynced { get; set; } = false;
    }
}
