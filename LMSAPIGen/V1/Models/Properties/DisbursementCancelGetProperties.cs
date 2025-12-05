using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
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
        public string ChargeName { get; set; }
        public string TotalDues { get; set; }
        public string TotalAllocatedAmount { get; set; }
        public string AdjustedByOtherPayables { get; set; }
        public string IncomeBooking { get; set; }
        public string IncomeAmount { get; set; }
        public string RefundAmount { get; set; }
        public string AmountTobeCollected { get; set; }
        public string AppliedIncome { get; set; }

    }
    public class DDUpdateGetListProperties
    {
        [JsonProperty("customerName")]
        public string customerName { get; set; }

        [JsonProperty("instAmount")]
        public decimal instAmount { get; set; }

        [JsonProperty("loanAmount")]
        public decimal loanAmount { get; set; }

        [JsonProperty("firstInstDate")]
        public DateTime firstInstDate { get; set; }

        [JsonProperty("loanDate")]
        public DateTime loanDate { get; set; }

    }
    public class DDchequeGetListProperties
    {
        [JsonProperty("paymentModeId")]
        public int paymentModeId { get; set; }

        [JsonProperty("paymentMode")]
        public string paymentMode { get; set; }

        [JsonProperty("accountNo")]
        public int accountNo { get; set; }

        [JsonProperty("accountType")]
        public string accountType { get; set; }

        [JsonProperty("chequeNo")]
        public int chequeNo { get; set; }

        [JsonProperty("chequeDate")]
        public DateTime chequeDate { get; set; }

        [JsonProperty("paidTo")]
        public string paidTo { get; set; }

        [JsonProperty("referenceNumber")]
        public string referenceNumber { get; set; }
        [JsonProperty("disbursementId")]
        public int disbursementId { get; set; }
        [JsonProperty("approvedAmount")]
        public decimal approvedAmount { get; set; }

        [JsonProperty("approvedDate")]
        public DateTime approvedDate { get; set; }
    }
    public class DDPaymentViewerProperties
    {
        [JsonProperty("loanId")]
        public string loanId { get; set; }

        [JsonProperty("loanDate")]
        public DateTime loanDate { get; set; }

        [JsonProperty("applicationId")]
        public string applicationId { get; set; }

        [JsonProperty("loanAmount")]
        public decimal loanAmount { get; set; }

        [JsonProperty("loanStatus")]
        public string loanStatus { get; set; }

        [JsonProperty("approvedDate")]
        public DateTime approvedDate { get; set; }

        [JsonProperty("paymentStatus")]
        public string paymentStatus { get; set; }

        [JsonProperty("disbursedAmount")]
        public decimal disbursedAmount { get; set; }

        [JsonProperty("paidTo")]
        public string paidTo { get; set; }

        [JsonProperty("instrumentNo")]
        public string instrumentNo { get; set; }

        [JsonProperty("paymentMode")]
        public string paymentMode { get; set; }
    }
    public class DDApprovalGetProperties
    {
        [JsonProperty("customerName")]
        public string customerName { get; set; }
        [JsonProperty("loanDate")]
        public DateTime loanDate { get; set; }

        [JsonProperty("loanAmount")]
        public decimal loanAmount { get; set; }
        [JsonProperty("instAmount")]
        public decimal instAmount { get; set; }
        [JsonProperty("firstInstDate")]
        public DateTime firstInstDate { get; set; }
        [JsonProperty("disbursementId")]
        public int disbursementId { get; set; }
        [JsonProperty("paymentMode")]
        public string paymentMode { get; set; }
        [JsonProperty("accountType")]
        public string accountType { get; set; }
        [JsonProperty("accountNo")]
        public string accountNo { get; set; }
        [JsonProperty("chequeNo")]
        public string chequeNo { get; set; }

        [JsonProperty("chequeDate")]
        public DateTime chequeDate { get; set; }
        [JsonProperty("paidTo")]
        public string paidTo { get; set; }
        [JsonProperty("approvedDate")]
        public DateTime approvedDate { get; set; }
        [JsonProperty("approvedAmount")]
        public decimal approvedAmount { get; set; }
        [JsonProperty("ddNumber")]
        public string ddNumber { get; set; }
        [JsonProperty("ddDate")]
        public DateTime ddDate { get; set; }
        [JsonProperty("remarks")]
        public string remarks { get; set; }
        [JsonProperty("requestBy")]
        public string requestBy { get; set; }
        [JsonProperty("requestDate")]
        public DateTime requestDate { get; set; }
    }

    public class DDApprovalDashboardProperties
    {
        [JsonProperty("loanId")]
        public string loanId { get; set; }

        [JsonProperty("applicaionId")]
        public string applicaionId { get; set; }

        [JsonProperty("disbursementId")]
        public int disbursementId { get; set; }

        [JsonProperty("approvedAmount")]
        public decimal approvedAmount { get; set; }

        [JsonProperty("customerName")]
        public string customerName { get; set; }

        [JsonProperty("requestDate")]
        public DateTime requestDate { get; set; }

        [JsonProperty("remarks")]
        public string remarks { get; set; }

        [JsonProperty("status")]
        public string status { get; set; }

        [JsonProperty("loanBranch")]
        public string loanBranch { get; set; }

        [JsonProperty("productName")]
        public string productName { get; set; }

        [JsonProperty("productId")]
        public int productId { get; set; }
    }
}
