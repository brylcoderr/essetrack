using System.ComponentModel.DataAnnotations;
using Front_essetrack.Services;
using System.ComponentModel.DataAnnotations.Schema;


namespace Front_essetrack.Models
{
    public class Client : ISyncEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public int NumberOfAssets { get; set; }
        public int PercentageOfCompletion { get; set; }
        public int TotalAssignedJobs { get; set; }
        public List<Job> Jobs { get; set; } = new List<Job>();
            [Column("is_synced")]
    public bool IsSynced { get; set; } = false;

    }
} 