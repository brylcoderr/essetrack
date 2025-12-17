using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class ReportApi
    {
        public int id { get; set; }
        public int company_asset_id { get; set; }   
        public int rep_reports_id { get; set; }
        public string token { get; set; }
        public string status { get; set; }
        public int inspector_id { get; set; }
        public int technical_id { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set; }
        public int company_job_id { get; set; }
        public int? divided_company_job_id { get; set; }
        public int? owner_id { get; set; }
        public string note { get; set; }
        public DateTime? submited_at { get; set; }
        public DateTime? completed_at { get; set; }
        public DateTime? rejected_at { get; set; }
        public DateTime? used_at { get; set; }
        public string paid_status { get; set; }
        public string? template { get; set; } // Assuming this is a string, adjust as necessary

    }
}