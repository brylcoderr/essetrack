using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class DistrictsApi
    {
        public int? id {  get; set; }
        public int? owner_id { get; set; }
        public int? company_id { get; set; }
        public int? cmp_owner_id { get; set; }
        public string? title { get; set; }
        public string? slug { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set; }
        public OwnerApi? owner { get; set; } = new OwnerApi();
        public OwnerCompany? owner_company { get; set; } = new OwnerCompany();
    }
}
