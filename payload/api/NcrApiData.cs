using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class NcrApiData
    {
        public int Id { get; set; }
        public int? asset_id { get; set; }
        public int? company_asset_id { get; set; }
        public string? title { get; set; }
        public DateTime creation_date { get; set; }
        public string? closure_date { get; set; }
        public string? note { get; set; }
        public string? created_at { get; set; }
        public string? updated_at { get; set; }
        public string? status { get; set; }
        public int? company_id { get; set; }
        public int? owner_id { get; set; }
        public string? created_by { get; set; }
        public int? owner_job_id { get; set; }
        public int? closure_id { get; set; }
        public string? image { get; set; }
    }
}
