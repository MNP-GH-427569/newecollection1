using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class PostResendRequest
    {
        public string Loan_ID { get; set; }
        public string DISPATCHED_DATE { get; set; }
        public string COURIER_AGENCY_NAME { get; set; }
        public string RESEND_POD_NUMBER { get; set; }
        public string CUSTOMER_ADDRESS { get; set; }
        public string REPROCESSING_DATE { get; set; }
        public string RESEND_REMARK { get; set; }
    }
}
