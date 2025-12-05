using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Properties
{
    public class LoanClosureProperties
    {
        [JsonProperty("firmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("branchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CollectionAmount")]
        public decimal COLLECTION_AMOUNT { get; set; }
        [JsonProperty("ReceiptDate")]
        public DateTime RECEIPT_DATE { get; set; }
        [JsonProperty("transID")]
        public int TRANS_ID { get; set; }
        [JsonProperty("ReceptNo")]
        public string RECEIPT_NUMBER { get; set; }

        [JsonProperty("instrument_reference_no")]
        public string instrument_reference_no { get; set; }

        [JsonProperty("payment_mode")]
        public string payment_mode { get; set; }

        [JsonProperty("account_type")]
        public string account_type { get; set; }
    }
    public class LoanClosureApprovalGetProperties
    {
        [JsonProperty("RequestID")]
        public int REQUEST_ID { get; set; }
        [JsonProperty("branchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("transID")]
        public int TRANS_ID { get; set; }
        [JsonProperty("Amount")]
        public decimal AMOUNT { get; set; }

        [JsonProperty("Remark_id")]
        public int remark_id { get; set; }

        [JsonProperty("Remark_text")]
        public string remark_text { get; set; }

        [JsonProperty("instrument_reference_no")]
        public string instrument_reference_no { get; set; }

        [JsonProperty("payment_mode")]
        public string payment_mode { get; set; }

        [JsonProperty("account_type")]

        public string account_type { get; set; }
        [JsonProperty("receipt_number")]
        public string receipt_number { get; set; }
    }

    public class LoanClosureCancellationGetProperties
    {
        public int FIRM_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public string LoanID { get; set; }
        public string CollectionAmount { get; set; }
        public int final_amount { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public int transID { get; set; }
        public string ReceptNo { get; set; }
        public string Action { get; set; }
        public string instrument_reference_no { get; set; }
        public string payment_mode { get; set; }
        public string account_type { get; set; }
        public string cust_id { get; set; }
        public string cust_name { get; set; }
        public DateTime? loan_date { get; set; }
        public decimal loan_amount { get; set; }
        public decimal installment_paid { get; set; }
        public decimal total_installment { get; set; }
        public decimal unpaid_installment { get; set; }
        public decimal principal_outstanding { get; set; }
        public decimal interest_on_above { get; set; }
        public decimal balance_on_account { get; set; }
        public decimal overdue_interest { get; set; }
        public decimal other_charges { get; set; }
        public decimal waiver_amount { get; set; }
        public string remarks { get; set; }
        public string reason_id { get; set; }
        public string enter_by { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_ON { get; set; }
        public string Legally { get; set; }
        public string SettlementFlag { get; set; }
        [JsonProperty("AdditionalCharge")]
        public decimal AdditionalCharge { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        public int document_id { get; set; }

    }
    public class LoanClosureCancellationApprovalProperties
    {
        public int FIRM_ID { get; set; }
        public int BRANCH_ID { get; set; }
        public string Amount { get; set; }
        public string LoanID { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public int transID { get; set; }
        public string receipt_number { get; set; }
        public int closure_cancellation_id { get; set; }
        public string Action { get; set; }
        public string instrument_reference_no { get; set; }
        public string payment_mode { get; set; }
        public string account_type { get; set; }
        public string cust_id { get; set; }
        public string cust_name { get; set; }
        public DateTime? loan_date { get; set; }
        public decimal loan_amount { get; set; }
        public decimal installment_paid { get; set; }
        public decimal total_installment { get; set; }
        public decimal unpaid_installment { get; set; }
        public decimal principal_outstanding { get; set; }
        public decimal interest_on_above { get; set; }
        public decimal balance_on_account { get; set; }
        public decimal overdue_interest { get; set; }
        public decimal other_charges { get; set; }
        public decimal waiver_amount { get; set; }
        public string remarks { get; set; }
        public string reason_id { get; set; }
        public string enter_by { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_NAME { get; set; }
        public string REQUESTED_ON { get; set; }
        public string CANCELLATION_DATE { get; set; }
        public string RECEIPT_HANDLING { get; set; }
        public string SettlementFlag { get; set; }
        [JsonProperty("AdditionalCharge")]
        public decimal AdditionalCharge { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        public int final_amount { get; set; }
    }
    public class getLoanClosureCancellationTerminationviewerProperties
    {
        [JsonProperty("LoanId")]
        public string LoanId { get; set; }
        [JsonProperty("CustomerName")]
        public string CustomerName { get; set; }
        [JsonProperty("ClosureDate")]
        public string ClosureDate { get; set; }
        [JsonProperty("InterestTillDate")]
        public string InterestTillDate { get; set; }
        [JsonProperty("PenaltyRate")]
        public string PenaltyRate { get; set; }
        [JsonProperty("AdditionalCharges")]
        public string AdditionalCharges { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        [JsonProperty("PartPayment30Days")]
        public string PartPayment30Days { get; set; }
        [JsonProperty("TotalDues")]
        public string TotalDues { get; set; }
        [JsonProperty("PerDayInterest")]
        public string PerDayInterest { get; set; }
        [JsonProperty("WaiveOff")]
        public string WaiveOff { get; set; }
        [JsonProperty("Refunds")]
        public string Refunds { get; set; }
        [JsonProperty("NetClosureAmount")]
        public string NetClosureAmount { get; set; }
        [JsonProperty("ClosureReason")]
        public string ClosureReason { get; set; }
        [JsonProperty("WaiverApprovedBy")]
        public string WaiverApprovedBy { get; set; }
        [JsonProperty("DispatchMode")]
        public string DispatchMode { get; set; }
        [JsonProperty("Remarks")]
        public string Remarks { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        [JsonProperty("Maker")]
        public string Maker { get; set; }
        [JsonProperty("Author")]
        public string Author { get; set; }
        [JsonProperty("BalanceInstallments")]
        public string BalanceInstallments { get; set; }
        [JsonProperty("NextDueDate")]
        public string NextDueDate { get; set; }
        
        
    }
    public class getLoanClosureCancellationTerminationviewerProperties1
    {
        [JsonProperty("LoanId")]
        public string LoanId { get; set; }
        [JsonProperty("CustomerName")]
        public string CustomerName { get; set; }
        [JsonProperty("ClosureDate")]
        public string ClosureDate { get; set; }
        [JsonProperty("InterestTillDate")]
        public string InterestTillDate { get; set; }
        [JsonProperty("PenaltyRate")]
        public string PenaltyRate { get; set; }
        [JsonProperty("AdditionalCharges")]
        public string AdditionalCharges { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        [JsonProperty("PartPayment30Days")]
        public string PartPayment30Days { get; set; }
        [JsonProperty("TotalDues")]
        public string TotalDues { get; set; }
        [JsonProperty("PerDayInterest")]
        public string PerDayInterest { get; set; }
        [JsonProperty("WaiveOff")]
        public string WaiveOff { get; set; }
        [JsonProperty("Refunds")]
        public string Refunds { get; set; }
        [JsonProperty("NetClosureAmount")]
        public string NetClosureAmount { get; set; }
        [JsonProperty("ClosureReason")]
        public string ClosureReason { get; set; }
        [JsonProperty("WaiverApprovedBy")]
        public string WaiverApprovedBy { get; set; }
        [JsonProperty("DispatchMode")]
        public string DispatchMode { get; set; }
        [JsonProperty("Remarks")]
        public string Remarks { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        [JsonProperty("Maker")]
        public string Maker { get; set; }
        [JsonProperty("Author")]
        public string Author { get; set; }
        [JsonProperty("BalanceInstallments")]
        public string BalanceInstallments { get; set; }
        [JsonProperty("NextDueDate")]
        public string NextDueDate { get; set; }

        public int ForePercent { get; set; }

    }

    public class LoanClosureDocumentProperties
    {
        public ObjectId Id { get; set; }
        public int DocumentNo { get; set; }
        public int ApplicationId { get; set; }
        public string Extension { get; set; }
        public byte[] Data { get; set; }
    }
    public class LoanClosureDocumentProperties1
    {
        public ObjectId _id { get; set; }
        public int DocumentId { get; set; }
        public string CustomerId { get; set; }
        public string Extension { get; set; }
        public byte[] Data { get; set; }
    }
}
