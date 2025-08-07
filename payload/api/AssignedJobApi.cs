using Front_essetrack.Models;
using Front_essetrack.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class AssignedJobApi
    {
        public int id { get; set; }
        public string title { get; set; }
        public int company_job_id { get; set; }
        public int inspector_id { get; set; }
        public int technical_id { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public int rep_reports_id { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }

        /*public Job Job { get; set; }*/
        public ICollection<AssetApi> assets { get; set; } = new List<AssetApi>();
    }
}
