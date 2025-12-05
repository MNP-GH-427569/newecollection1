using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using APIBaseClassLibrary.V1.Models.Response;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class TerminationResponse: BaseResponse
    {
        public List<TerminationProperties> dataProperties { get; set; }
    }
    public class TerminationDtlResponse : BaseResponse
    {
        public List<TerminationDtlProperties> dataProperties { get; set; }

    }
}
