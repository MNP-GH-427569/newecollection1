using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanRecieptPurposeChangeProperties
    {
        public string loan_id { get; set; }
        public string customer_name { get; set; }
        public string collection_amount { get; set; }
        public string collection_status { get; set; }
        public string collection_date { get; set; }
        public string purpose { get; set; }

    }

    public class LoanRecieptDropdownProperties
    {
        public string reason { get; set; }
    }


    public class GetLoanRecieptProperties
    {
        public string loan_id { get; set; }
        public string customer_name { get; set; }
        public string collection_amount { get; set; }
        public string reciept_status { get; set; }
        public DateTime collection_date { get; set; }
        public string purpose { get; set; }
        public string remark { get; set; }
        public string enter_by { get; set; }
        public string installment_purpose { get; set; }
        public string enter_name { get; set; }
        public string enter_date { get; set; }
    }

}
