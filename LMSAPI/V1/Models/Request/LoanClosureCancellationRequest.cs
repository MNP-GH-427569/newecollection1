using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class LoanClosureCancellationRequest
    {       
        public int FIRM_ID { get; set; }
        public int Product_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public string LOAN_ID { get; set; }
        
    }
    public class JsuitCostConfirmationRequest
    {
        public string LOAN_ID { get; set; }
    }
    public class PostLoanCancellationRequest
    {
        public int FIRM_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public int PRODUCT_ID { get; set; }
        public string LOAN_ID { get; set; }
        public int CLOSURE_ID { get; set; }
        public string ENTERED_BY { get; set; }
        public int REMARKS_ID { get; set; }
        public string REMARKS_TEXT { get; set; }
        public string RECEIPT_HANDLING { get; set; }
        public string CANCELLATION_DATE { get; set; }
        public int Flag { get; set; }
    }
}
