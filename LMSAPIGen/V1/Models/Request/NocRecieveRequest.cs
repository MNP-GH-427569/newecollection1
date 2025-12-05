using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class NocRecieveRequest
    {
        public string LOAN_ID { get; set; }

    }

    public class PostRecieveRequest
    {
        public string Loan_ID { get; set; }
        public string STATUS { get; set; }
        public string RETURNED_DATE { get; set; }
        public string REASON { get; set; }
        public string REMARKS { get; set; }
    }
}
