using Front_essetrack.Models;
using Front_essetrack.Views;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using District = Front_essetrack.Models.District;
using Surface = Front_essetrack.Models.Surface;
using Asset = Front_essetrack.Models.Asset;

namespace Front_essetrack.database
{
    public class AppDbContext : DbContext
    {
        private static readonly string DatabaseFileName = "AppDatabase.db";
        public static string GetDatabasePath()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(baseDirectory, DatabaseFileName);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string databasePath = GetDatabasePath();
            Console.WriteLine(databasePath);
            optionsBuilder.UseSqlite($"Data Source={databasePath}");
        }
        public void EnsureDatabaseCreated()
        {
            try
            {
                Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database creation error: {ex.Message}");
                throw;
            }
        }

        // Static method to initialize database
        public static void InitializeDatabase()
        {
            using (var context = new AppDbContext())
            {
                context.EnsureDatabaseCreated();
            }
        }

        // Optional: Method to get the current database path (for debugging)
        public static string GetCurrentDatabaseLocation()
        {
            return GetDatabasePath();
        }
        // DbSet for each entity
        public DbSet<Surface> Surfaces { get; set; }

        public DbSet<District> Districts { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<AssignedJob> AssignedJobs { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Asset> Assets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // District to Areas relationship
            modelBuilder.Entity<District>()
                .HasMany(d => d.Areas)
                .WithOne(a => a.District)
                .HasForeignKey(a => a.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            // Area to Surfaces relationship
            modelBuilder.Entity<Area>()
                .HasMany(a => a.Surfaces)
                .WithOne(s => s.area)
                .HasForeignKey(s => s.AreaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}