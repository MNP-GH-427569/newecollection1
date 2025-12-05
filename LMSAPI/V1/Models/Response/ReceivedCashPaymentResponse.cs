using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class ReceivedCashPaymentResponse : BaseResponse
    {
        public string message { get; set; }
        public List<ReceivedCashPaymentProperties> lst;
    }

    public class VwChequeInHandResponse: BaseResponse
    {
        public decimal amount { get; set; }
    }

    public class PenalChargeResponse : BaseResponse
    {
        public string Pena_charge { get; set; }

    }
}
