using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class ChargeBulkUploadResponse: BaseResponse
    {
        public List<ChargeBulkProperties> bulkProperties { get; set; }
    }
    public class GetUploadeddataResponse : BaseResponse
    {
        public List<GetUploadeddataProperties> Properties { get; set; }

        public List<GetAllUploadeddataProperties> bulkdata { get; set; }

    }

    public class ChargeBulkUploadResponse1 : BaseResponse
    {
        public List<ChargeBulkProperties1> bulkProperties { get; set; }
    }
}
