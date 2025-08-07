using Front_essetrack.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class JobApiResponse
    {
        public int status { get; set; }
        public string message { get; set; }
        public List<JobApi> data { get; set; }
    }

}
