using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class OwnerApi
    {
        public int? id {  get; set; }
        public string? business_name { get; set; }
        public string? email { get; set; }
        public string? phone { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set;}
        public string? token_key { get; set; }
        public int? registered {  get; set; }
    }
}
