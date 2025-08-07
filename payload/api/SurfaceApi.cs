using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class SurfaceApi
    {
        public int? id {  get; set; }
        public string? surface_name { get; set; }
        public string? surface_slug { get; set; }
        public int? area_id { get; set; }
        public string? area_title { get; set; }
        public string? area_slug { get; set; }
        public string? district_id { get; set; }
        public string? district_title { get; set; }
        public string? district_slug { get;set; }
    }
}
