using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class LoanMarkingRequest
    {
        public string Loan_ID { get; set; }
        public int Form_status { get; set; }
    }
}
