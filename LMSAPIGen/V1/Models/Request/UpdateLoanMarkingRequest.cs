using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class UpdateLoanMarkingRequest
    {
        public string Req_ID { get; set; }
        public string Loan_ID { get; set; }
        public int Status { get; set; }
        public string Enter_Date { get; set; }
        public string Enter_by { get; set; }
        public string Remarks { get; set; }
    }
}
