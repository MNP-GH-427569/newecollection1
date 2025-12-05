using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class DisbursementCancelResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }
    public class DisbursementCancelGetResponse : BaseResponse
    {
        public List<DisbursementCancelGetProperties> DisbursementCancelList { get; set; }

        public string outputMessage { get; set; }
    }
    public class LoanCancellationRefundGetResponse : BaseResponse
    {
        public List<LoanCancellationRefundProperties> LoanCancellationRefundList { get; set; }

        public string outputMessage { get; set; }
    }
    public class getLCRApprovalDtlResponse : BaseResponse
    {
        public List<LCRProperties> LCRList { get; set; }

    }

}
