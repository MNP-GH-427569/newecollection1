using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class ReceivedCashPaymentProperties
    {
        public string loan_id { get; set; }
        public string primary_phone { get; set; }
        public string collection_amount { get; set; }
        public string payment_modes { get; set; }
        public DateTime receipt_date { get; set; }
        public string receipt_number { get; set; }
    }
}
