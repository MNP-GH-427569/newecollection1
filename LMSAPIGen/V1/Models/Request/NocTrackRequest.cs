using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class NocTrackRequest
    {
        public string Loan_ID { get; set; }

    }
    public class PostNocRequest
    {
        //public string Loan_ID { get; set; }
        //public string CUSTOMER_ID { get; set; }
        //public string CUSTOMER_NAME { get; set; }
        //public string MOBILE_PHONE { get; set; }
        //public int LOAN_AMOUNT { get; set; }

        //public string CLS_DT { get; set; }
        //public string BRANCH_NAME { get; set; }
        //public string STATE_NAME { get; set; }
        //public string NOC_DATE { get; set; }
        //public string DISPATCHED_DATE { get; set; }
        //public string COURIER_AGENCY_NAME { get; set; }
        //public string POD_NUMBER { get; set; }
        //public string ADDRESS_TYPE { get; set; }
        //public string CUSTOMER_ADDRESS { get; set; }
        public string inputdata { get; set; }

    }
    public class NocCustAddressRequest
    {
        public string Cust_ID { get; set; }
        public string Address_Type { get; set; }
    }

}
