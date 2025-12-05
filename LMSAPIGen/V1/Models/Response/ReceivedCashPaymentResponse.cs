using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class ReceivedCashPaymentResponse
    {
        public string message { get; set; }
        public List<ReceivedCashPaymentProperties> lst;
    }
}
