using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class AreaApi
    {
        public int? area_id {  get; set; }
        public string? area_title { get; set; }
        public string? area_slug { get; set; }
        public int? district_id { get; set; }
        public string? district_title { get; set; }
        public string? district_slug { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set;}
    }
}
