using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class DisbursementCancelGetProperties
    {
        public string CUSTOMER_ID { get; set; }

        public string CUSTOMER_NAME { get; set; }

        public string APPLICATION_ID { get; set; }

        public string LOAN_AMOUNT { get; set; }

        public string LOAN_DATE { get; set; }

        public string DISBURSED_AMOUNT { get; set; }

        public string REASON_FOR_CANCEL { get; set; }

        public string disbursementId { get; set; }
        public string APPROVED_REMARK_ID
        {
            get; set;
        }

        public string REMARKS { get; set; }
        public string cancellation_type { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_NAME { get; set; }
        public string REQUESTED_ON { get; set; }
        public string VALUE_DATE { get; set; }
        [JsonProperty("CancellationCharge")]
        public string CancellationCharge { get; set; }
        [JsonProperty("InterestAmount")]
        public string InterestAmount { get; set; }
    }

    public class LoanCancellationRefundProperties
    {
        public string ChargeId { get; set; }
        public string ChargeName{ get; set; }
        public string TotalDues{ get; set; }
        public string TotalAllocatedAmount{ get; set; }
        public string AdjustedByOtherPayables{ get; set; }
        public string IncomeBooking{ get; set; }
        public string IncomeAmount{ get; set; }
        public string RefundAmount{ get; set; }
        public string AmountTobeCollected{ get; set; }
        public string AppliedIncome{ get; set; }

    }
    public class LCRProperties
    {
        public string LOAN_ID { get; set; }
        public string VALUE_DATE { get; set; }
        public string CUSTOMER_ID { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public string APPLICATIONID { get; set; }
        public string LOAN_AMOUNT { get; set; }
        public string LOAN_DATE { get; set; }
        public string DISBURSEMENTID { get; set; }
        public string DISBURSEMENT_AMOUNT { get; set; }
        public string CANCELLATION_TYPE { get; set; }
        public string REASON { get; set; }
        public string REMARKS { get; set; }
        public string STATUS_ID { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_ON { get; set; }
        public string APPROVED_BY { get; set; }
        public string APPROVED_ON { get; set; }
        public string LOAN_CANCELLATION_ID { get; set; }
        public string FIRMID { get; set; }
        public string PRODUCTID { get; set; }
        public string CANCELLATION_CHARGE { get; set; }
        public string INTEREST_AMOUNT { get; set; }
    }


}
