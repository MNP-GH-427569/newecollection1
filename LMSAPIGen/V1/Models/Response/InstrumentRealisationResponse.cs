using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class InstrumentRealisationResponse : BaseResponse
    {
        public List<PendingClearanceProperties> pendingClearanceList { get; set; }  
        public string outputMessage { get; set; }
    }
    public class BulkRealisationResponse : BaseResponse
    {
        public List<BulkRealisationProperties> BulkRealisations { get; set; }
    }
}
