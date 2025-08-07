using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class ClientApi
    {
        public int? id { get; set; }
        public int? company_id   { get; set; }
        public string? type { get; set; }
        public string? name { get; set; }
        public int? owner_id { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set; }
        public string? email { get; set; }
        public string? owner_business_name { get; set; }
        public string? owner_email { get; set; }
        public string? owner_phone { get; set; }


    }
}
