using System;
using System.IO;
using Front_essetrack.Services;
using System.ComponentModel.DataAnnotations.Schema;


namespace Front_essetrack.Models
{
    public class Ncr : ISyncEntity
    {
        public int Id { get; set; }
        public int? AssetId { get; set; }
        public int CompanyAssetId { get; set; }
        public string Title { get; set; }
        public string CreationDate { get; set; }
        public string ClosureDate { get; set; }
        public string Note { get; set; }
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }
        public string Status { get; set; }
        public int CompanyId { get; set; }
        public int? OwnerId { get; set; }
        public string CreatedBy { get; set; }
        public int? OwnerJobId { get; set; }
        public int? ClosureId { get; set; }
        public string Image { get; set; }
            [Column("is_synced")]
    public bool IsSynced { get; set; } = false;


        public string ImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(Image))
                {
                    return null;
                }
                // This assumes images are stored in an "Assets" folder relative to the executable.
                // Adjust the path as necessary if the storage location is different.
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string assetsDir = Path.Combine(baseDir, "Assets");
                return Path.Combine(assetsDir, Image);
            }
        }
    }
} 