using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class SearchLoanRequest
    {
        public string Loan_ID { get; set; }
        public int type { get; set; }
    }
    public class LoanNoSearchRequest
    {
        public string Loan_ID { get; set; }
        public int FirmID { get; set; }
        public int ProductID { get; set; }
        public decimal PayableAmt { get; set; }
    }
    public class GetTaxGstRequest
    {
        public string Loan_ID { get; set; }
        public int ChargeID { get; set; }
        public int type { get; set; }
        public decimal AllocatedAmt { get; set; }
    }
    public class KnockoffGetRequest
    {
        public string ReqID { get; set; }

    }
}
