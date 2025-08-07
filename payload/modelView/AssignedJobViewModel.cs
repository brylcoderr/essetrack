using Front_essetrack.payload.api;
using System.Collections.Generic;
using System.Linq;

namespace Front_essetrack.payload.modelView
{
    public class AssignedJobViewModel
    {
        // Properties for JobsPage
        public string Company { get; set; }
        public string ETStatus { get; set; }
        public string Owner { get; set; }
        public int AssignedJobs { get; set; }
        public JobApi JobApi { get; }

        // Properties for AssignedJobsPage
        public string Job { get; set; }
        public int AssetsCount { get; set; }

        // Common Properties
        public string Title { get; set; }
        public string Status { get; set; }
        public ICollection<AssetApi> Assets { get; set; }

        // Constructor for JobsPage
        public AssignedJobViewModel(JobApi jobApi)
        {
            JobApi = jobApi;
            if (jobApi != null)
            {
                this.Assets = jobApi.divided_jobs.FirstOrDefault()?.assets;
            }
        }

        // Parameterless constructor for AssignedJobsPage
        public AssignedJobViewModel() { }
    }
}
