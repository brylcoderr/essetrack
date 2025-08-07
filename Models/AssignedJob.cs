using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Front_essetrack.payload.api;
using Front_essetrack.Services;
using System.ComponentModel.DataAnnotations.Schema;


namespace Front_essetrack.Models
{
    public class AssignedJob : ISyncEntity
    {
        [Key]
        public int Id { get; set; }
        public bool IsSelected { get; set; }
        public string Title { get; set; }
        public string Job { get; set; }
        public string Status { get; set; }
        public int Assets { get; set; }
        public string Owner { get; set; }
        public string Company { get; set; }
        public string ETStatus { get; set; }
        public int AssignedJobs { get; set; }
            [Column("is_synced")]
    public bool IsSynced { get; set; } = false;

        public List<AssignedJobApi> AssignedJobsList { get; set; } = new List<AssignedJobApi>();
    }
} 