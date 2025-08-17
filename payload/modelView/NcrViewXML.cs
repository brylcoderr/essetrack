using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.modelView
{
    public class NcrViewXML
    {
        public int? company_asset_id { get; set; }
        
        public string? asset_equipment_id { get; set; } 
        public string? title { get; set; }
        public string? creation_date { get; set; }
        public string? note { get; set; }
        public string? image {  get; set; }
        public string? status { get; set; }
    }
}
