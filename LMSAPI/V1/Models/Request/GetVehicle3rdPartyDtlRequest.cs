using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class GetVehicle3rdPartyDtlRequest
    {
        public string loan_id { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }
        public int flag { get; set; }

    }
}
