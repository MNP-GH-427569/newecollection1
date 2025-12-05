using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class ReceivedCashPaymentRequest
    {
        public int excelid { get; set; }
       // public List<ReceivedbulckCashPaymentPropertie> lsttt;
    }

    public class VwChequeInHandRequest
    {
        public string loan_id { get; set; }
    }

    public class PenalChargeRequest
    {
        public string loan_id { get; set; }
    }
}
