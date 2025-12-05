using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class GetVehicle3rdPartyDtlRequest
    {
        public string loan_id { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }
        public string flag { get; set; }

    }
}
