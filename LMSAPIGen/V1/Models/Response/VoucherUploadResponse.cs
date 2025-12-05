using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class VoucherUploadResponse : BaseResponse
    {
    }
    public class VoucherUploadReqResponse : BaseResponse
    {
        public List<VoucherUploadProperties> success_list { get; set; }

        public List<VoucherUploadProperties> failed_list { get; set; }

    }
}
