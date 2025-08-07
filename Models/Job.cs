using System.ComponentModel.DataAnnotations;
using Front_essetrack.Services;
using System.ComponentModel.DataAnnotations.Schema;

namespace Front_essetrack.Models
{
    public class Job : ISyncEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Company { get; set; }
        public string Title { get; set; }
        public string ETStatus { get; set; }
        public string Owner { get; set; }
        public string Status { get; set; }
        public string Client { get; set; }
        public string District { get; set; }
        public string Area { get; set; }
        public string AssignedTo { get; set; }
        public DateTime DueDate { get; set; }
        public int Assets { get; set; }
        public int AssignedJobs { get; set; }
           [Column("is_synced")]
    public bool IsSynced { get; set; } = false;

    }
} 