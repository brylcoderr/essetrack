using Front_essetrack.payload.api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload
{
    public class AreaApiResponse
    {
        public int status { get; set; }
        public string message { get; set; }
        public List<AreaApi> data { get; set; }
    }
}
