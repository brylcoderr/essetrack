using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Front_essetrack.Services
{
    public interface ISyncEntity
    {
        int Id { get; set; }
        bool IsSynced { get; set; }
    }
}