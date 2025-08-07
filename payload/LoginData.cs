using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload
{
    public class LoginData
    {
        public int id { get; set; }
        public int company_id { get; set; }
        public string type { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string last_name { get; set; }
        public string token_key { get; set; }
    }
}
