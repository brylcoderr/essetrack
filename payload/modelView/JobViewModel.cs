using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.modelView
{
    public class JobViewModel
    {
        public string Company { get; set; }
        public string Title { get; set; }
        public string ETStatus { get; set; }
        public string Owner {  get; set; }
        public string Status { get; set; }
        public int Assets { get; set; }
        public int AssignedJobs { get; set; }
    }
}
