using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class LoanMarkingRequest
    {
        public string Loan_ID { get; set; }
        public int Form_status { get; set; }
    }
}
