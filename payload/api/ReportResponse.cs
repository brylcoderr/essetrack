using Front_essetrack.Models;
using Front_essetrack.payload.modelView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class ReportResponse
    {
        
        public int status { get; set; }
        public string message { get; set; }
        
        public List<ReportApi> data { get; set; }
    }

}
