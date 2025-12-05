using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class GetVehicle3rdPartyDtlResponse
    {
        public List<GetVehicle3rdPartyDtlProperties> List { get; set; }
        public string message { get; set; }

    }
}
