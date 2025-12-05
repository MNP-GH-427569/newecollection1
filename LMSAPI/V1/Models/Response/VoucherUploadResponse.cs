using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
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
