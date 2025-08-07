using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.dto
{
    public class LoginResponse
    {
        public int status { get; set; }
        public LoginData data { get; set; }
        public string message { get; set; }
        public string token { get; set; }
    }
}
