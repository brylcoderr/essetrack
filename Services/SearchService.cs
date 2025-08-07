using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Front_essetrack.Models;
using Front_essetrack.database;
using Microsoft.EntityFrameworkCore;

namespace Front_essetrack.Services
{
    public class SearchService
    {
        private static SearchService _instance;
        private readonly AppDbContext _dbContext;

        public static SearchService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SearchService();
                }
                return _instance;
            }
        }

        private SearchService()
        {
            _dbContext = new AppDbContext();
        }

        public async Task<SearchResults> SearchAsync(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return new SearchResults();

            searchText = searchText.ToLower();
            var results = new SearchResults();

            // Jobs
            results.Jobs = await _dbContext.Jobs
                .Where(j =>
                    (j.Name != null && j.Name.ToLower().Contains(searchText)) ||
                    (j.Company != null && j.Company.ToLower().Contains(searchText)) ||
                    (j.Title != null && j.Title.ToLower().Contains(searchText)) ||
                    (j.ETStatus != null && j.ETStatus.ToLower().Contains(searchText)) ||
                    (j.Owner != null && j.Owner.ToLower().Contains(searchText)) ||
                    (j.Status != null && j.Status.ToLower().Contains(searchText)) ||
                    (j.Client != null && j.Client.ToLower().Contains(searchText)) ||
                    (j.District != null && j.District.ToLower().Contains(searchText)) ||
                    (j.Area != null && j.Area.ToLower().Contains(searchText)) ||
                    (j.AssignedTo != null && j.AssignedTo.ToLower().Contains(searchText))
                )
                .Take(10)
                .ToListAsync();

            // AssignedJobs
            results.AssignedJobs = await _dbContext.AssignedJobs
                .Where(a =>
                    (a.Title != null && a.Title.ToLower().Contains(searchText)) ||
                    (a.Job != null && a.Job.ToLower().Contains(searchText)) ||
                    (a.Status != null && a.Status.ToLower().Contains(searchText)) ||
                    (a.Owner != null && a.Owner.ToLower().Contains(searchText)) ||
                    (a.Company != null && a.Company.ToLower().Contains(searchText)) ||
                    (a.ETStatus != null && a.ETStatus.ToLower().Contains(searchText))
                )
                .Take(10)
                .ToListAsync();

            // Clients
            results.Clients = await _dbContext.Clients
                .Where(c =>
                    (c.Name != null && c.Name.ToLower().Contains(searchText)) ||
                    (c.Status != null && c.Status.ToLower().Contains(searchText))
                )
                .Take(10)
                .ToListAsync();

            // Districts
            results.Districts = await _dbContext.Districts
                .Where(d =>
                    (d.DistrictName != null && d.DistrictName.ToLower().Contains(searchText)) ||
                    (d.client != null && d.client.ToLower().Contains(searchText))
                )
                .Take(10)
                .ToListAsync();

            // Areas
            results.Areas = await _dbContext.Areas
                .Where(a =>
                    (a.Title != null && a.Title.ToLower().Contains(searchText)) ||
                    (a.district != null && a.district.ToLower().Contains(searchText))
                )
                .Take(10)
                .ToListAsync();

            // Surfaces
            results.Surfaces = await _dbContext.Surfaces
                .Where(s =>
                    (s.SurfaceName != null && s.SurfaceName.ToLower().Contains(searchText)) ||
                    s.Id.ToString().Contains(searchText) ||
                    s.AreaId.ToString().Contains(searchText) ||
                    (s.CreatedAt != null && s.CreatedAt.ToString().ToLower().Contains(searchText)) ||
                    (s.UpdatedAt != null && s.UpdatedAt.ToString().ToLower().Contains(searchText))
                )
                .Take(10)
                .ToListAsync();

            // NCR (si tu ajoutes le modèle plus tard)
            // results.Ncrs = await _dbContext.Ncrs.Where(...).Take(10).ToListAsync();

            return results;
        }
    }

    public class SearchResults
    {
        public List<Job> Jobs { get; set; } = new List<Job>();
        public List<AssignedJob> AssignedJobs { get; set; } = new List<AssignedJob>();
        public List<Client> Clients { get; set; } = new List<Client>();
        public List<District> Districts { get; set; } = new List<District>();
        public List<Area> Areas { get; set; } = new List<Area>();
        public List<Surface> Surfaces { get; set; } = new List<Surface>();
        // public List<Ncr> Ncrs { get; set; } = new List<Ncr>();

        public bool HasResults => Jobs.Any() || AssignedJobs.Any() || Clients.Any() || Districts.Any() || Areas.Any() || Surfaces.Any();
    }
} 