using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Front_essetrack.payload.api
{
    public class SignatureApi
    {
        public Boolean? success {  get; set; }
        public int? status { get; set; }
        public string? signature { get; set; }

    }
}
