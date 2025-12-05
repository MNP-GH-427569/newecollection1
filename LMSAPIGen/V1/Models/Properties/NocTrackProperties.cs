using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class NocTrackProperties
    {
        public string Loan_ID { get; set; }
        public string CUSTOMER_ID { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public int LOAN_AMOUNT { get; set; }
        public DateTime CLS_DT { get; set; }
        public string MOBILE_PHONE { get; set; }
        public string BRANCH_NAME { get; set; }
        public string STATE_NAME { get; set; }
        public DateTime NOC_DATE { get; set; }

    }
}
