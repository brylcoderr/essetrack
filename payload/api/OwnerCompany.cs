using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class OwnerCompany
    {
        public int? id {  get; set; }
        public string? type { get; set; }
        public string? name { get; set; }
        public int? owner_id { get; set; }
        public string? email { get; set; }
        public string? owner_business_nam { get; set; }
    }
}
