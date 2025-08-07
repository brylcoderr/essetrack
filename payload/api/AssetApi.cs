using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class AssetApi
    {
        public int? id { get; set; }
        public int? company_id { get; set; }
        public string? inspection_observation { get; set; }
        public string? inspection_recommendation { get; set; }
        public string? facility { get; set; }
        public int? surface_id { get; set; }
        public string? dh { get; set; }
        public string? equipment_id { get; set; }
        public string? serial_number { get; set; }
        public string? crn { get; set; }
        public string? national_board { get; set; }
        public string? equipement_description { get; set; }
        public string? equipement_category { get; set; }
        public string? manufacturer { get; set; }
        public string? date_built { get; set; }
        public string? manway { get; set; }
        public string? status { get; set; }
        public string? service { get; set; }
        public string? inspection_type { get; set; }
        public int? asset_type_id { get; set; }
        public DateOnly? last_inspection_date { get; set; }
        public DateOnly? next_inspection_date { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set; }
        public string? a_number { get; set; }
        public int? cmp_owner_id { get; set; }

        public string? client_type { get; set; }
        public string? client_name { get; set; }
        public string? surface_title { get; set; }
        public string? area_title { get; set; }
        public string? district_title { get; set; }

    }
}
