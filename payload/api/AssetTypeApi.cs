using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class AssetTypeApi
    {
       public int? id {  get; set; }
       public int? owner_id { get; set; }
       public int? company_id { get; set; }
       public string? title { get; set; }
       public DateTime? created_at { get; set; }
       public DateTime? updated_at { get; set; }
       public string? slug { get; set; }

    }
}
