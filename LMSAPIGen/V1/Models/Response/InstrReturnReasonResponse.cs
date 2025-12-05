using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class InstrReturnReasonResponse:BaseResponse
    {
        public List<InstrReturnReasonProperties> instrReturnList { get; set; }
        public List<CommonMasterProperties> chargeTypeList { get; set; }
        public List<PaymentModeProperties> paymodeList { get; set; }
        public List<TransactionTypeProperties> transTypeList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
    }
}
