using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class DealerGetRequest
    {
        public int State_id { get; set; }
        public int Branch_id { get; set; }
        public int flag { get; set; }
    }
}
