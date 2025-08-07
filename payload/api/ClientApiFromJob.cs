using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class ClientApiFromJob
    {
        public int id { get; set; }
        public int company_id { get; set; }
        public string title { get; set; }
        public string type { get; set; }
        public int cmp_owner_id { get; set; }
        public int? owner_job_id { get; set; }
        public string? excel_document { get; set; }
        public string? status { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set; }
        public string? description { get; set; }
        public string? token_key { get; set; }
        public string? company_title { get; set; }
        public string? owner_type { get; set; }
        public string? owner_name { get; set; }
        public string? owner_id { get; set; }
        public string? owner_business_name { get; set; }
        public string? owner_email { get; set; }

        public ICollection<AssignedJobApi> divided_jobs { get; set; } = new List<AssignedJobApi>();
    }
}
