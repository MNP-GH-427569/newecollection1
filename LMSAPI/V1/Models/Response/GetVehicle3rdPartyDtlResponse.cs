using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class GetVehicle3rdPartyDtlResponse : BaseResponse

    {
        public List<GetVehicle3rdPartyDtlProperties> List { get; set; }
        public string message { get; set; }

    }
}
