using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.modelView
{
    public class ClientViewModel
    {
        public string? Name { get; set; }
        public string? Status { get; set; }

        public int? NumberOfAssets { get; set; }

        public string? PercentageOfCompletion { get; set; }
    }
}
