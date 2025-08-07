using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.dto
{
    public class LoginData
    {
        public int? id { get; set; }
        public int? company_id { get; set; }
        public string? type { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }
        public string? last_name { get; set; }
        public string? token_key { get; set; }
        public string? password { get; set; }
        public string? company_name { get; set; }
        public string? type_role { get; set; }
        public string? signature_code { get; set; }
        public string? signature_image { get; set; }
    }
}
