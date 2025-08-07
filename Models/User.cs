using System;
using Front_essetrack.Services;
using System.ComponentModel.DataAnnotations.Schema;


namespace Front_essetrack.Models
{
    public class User : ISyncEntity
    {
        public int Id { get; set; }  // Added Id property to satisfy ISyncEntity

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public DateTime LastModified { get; set; }

        public string AvatarPath { get; set; } = "/Front_essetrack;component/Assets/Avatar_homme.png";

            [Column("is_synced")]
    public bool IsSynced { get; set; } = false;

        public User()
        {
            LastModified = DateTime.Now;
        }
    }
}
