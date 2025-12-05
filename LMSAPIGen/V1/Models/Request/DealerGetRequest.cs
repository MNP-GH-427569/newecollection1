using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class DealerGetRequest
    {
        public string State_id { get; set; }
        public string Branch_id { get; set; }
        public string flag { get; set; }
    }
}
