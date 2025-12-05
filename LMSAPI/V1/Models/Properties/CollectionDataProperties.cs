using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class CollectionDataProperties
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
    public class CollectionBulkPropoerties
    {
        [JsonProperty("ExcelId")]
        public int EXCEL_ID { get; set; }
        [JsonProperty("FirmId")]
        public int FIRM_ID { get; set; }
        [JsonProperty("BranchId")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CustId")]
        public string CUST_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
        [JsonProperty("TransId")]
        public int trans_id { get; set; }

        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }
        [JsonProperty("PaymentDtl")]
        public string PAYMENT_DTL { get; set; }
        [JsonProperty("EnterBY")]
        public string ENTER_BY { get; set; }
        [JsonProperty("EnterDate")]
        public string ENTER_DATE { get; set; }
        [JsonProperty("instrumentReference")]
        public string INSTRUMENTREFERENCE { get; set; }
        [JsonProperty("RecieptNo")]
        public string RECEIPTNO { get; set; }
        [JsonProperty("LoanAccNo")]
        public string LOANACCOUNTNUMBER { get; set; }
        [JsonProperty("PaymentMode")]
        public string PAYMENTMODE { get; set; }
        [JsonProperty("RecieptPurpose")]
        public string RECEIPTPURPOSE { get; set; }
        [JsonProperty("Status")]
        public string STATUS { get; set; }
        [JsonProperty("BounceCancelReason")]
        public string BOUNCECANCELREASON { get; set; }
        [JsonProperty("BounceCancelDate")]
        public string BOUNCECANCELDATE { get; set; }
        [JsonProperty("Remarks")]
        public string REMARKS { get; set; }
        [JsonProperty("DepositDate")]
        public string DEPOSITDATE { get; set; }
        [JsonProperty("RecordNo")]
        public string RECORDNO { get; set; }
        [JsonProperty("TransactionDate")]
        public string TRANSACTIONDATE { get; set; }
        [JsonProperty("AccNo")]
        public string ACCNUMBER { get; set; }
        [JsonProperty("StatusId")]
        public int STATUS_ID { get; set; }
        [JsonProperty("ReasonForFail")]
        public string EXCEPTION_REMARKS { get; set; }
    }

    public class CollectionReversalBulkPropoerties  
    {
        [JsonProperty("excelid")]
        public int excel_id { get; set; }
        [JsonProperty("firmid")]
        public int firm_id { get; set; }
        [JsonProperty("branchid")]
        public int branch_id { get; set; }
        [JsonProperty("recordnumber")]
        public string record_number { get; set; }
        [JsonProperty("loanid")]
        public string loan_id { get; set; }
        [JsonProperty("transid")]
        public string trans_id { get; set; }
        [JsonProperty("loanaccountno")]
        public int loan_account_no { get; set; }
        [JsonProperty("receiptno")]
        public string receipt_no { get; set; }
        [JsonProperty("instrument_ref_no")]
        public string instrument_ref_no { get; set; }
        [JsonProperty("paymentmode")]
        public string payment_mode { get; set; }
        [JsonProperty("transactiondate")]
        public string transaction_date { get; set; }
        [JsonProperty("depositdate")]
        public string depositdate { get; set; }
        [JsonProperty("collectionamount")]
        public decimal collection_amount { get; set; }
        [JsonProperty("receiptpurpose")]
        public string receipt_purpose { get; set; }
        [JsonProperty("bouncecancelreason")]
        public string bounce_cancel_reason { get; set; }
        [JsonProperty("bouncecanceldate")]
        public string bounce_cancel_date { get; set; }
        [JsonProperty("depositacctno")]
        public string deposit_acct_no { get; set; }
        [JsonProperty("remark")]
        public string remark { get; set; }
        [JsonProperty("statusid")]
        public int status_id { get; set; }
        [JsonProperty("Status")]
        public string STATUS { get; set; }
        [JsonProperty("ReasonForFail")]
        public string status_id_remarks { get; set; }
        [JsonProperty("enterby")]
        public string enter_by { get; set; }
        [JsonProperty("enterdate")]
        public string enter_date { get; set; }

    }
    public class ChargeBulkProperties
    {
        [JsonProperty("ExcelId")]
        public int EXCEL_ID { get; set; }
        [JsonProperty("FirmId")]
        public int FIRM_ID { get; set; }
        [JsonProperty("BranchId")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CustId")]
        public string CUST_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
        [JsonProperty("AccNo")]
        public string ACCOUNT_NO { get; set; }
        [JsonProperty("AccType")]
        public string ACCOUNT_TYPE { get; set; }
        [JsonProperty("CollectionAmt")]
        public string COLLECTION_AMOUNT { get; set; }
        [JsonProperty("EnterBy")]
        public string ENTER_BY { get; set; }
        [JsonProperty("EnterDate")]
        public string ENTER_DATE { get; set; }
        [JsonProperty("RecordNo")]
        public string RECORD_NUMBER { get; set; }
        [JsonProperty("BusinessPartner")]
        public string BUSINESS_PARTNER { get; set; }
        [JsonProperty("RecPayCharge")]
        public string REC_PAY_CHARGECODE { get; set; }
        [JsonProperty("RecPayAmt")]
        public string REC_PAY_AMT { get; set; }
        [JsonProperty("RecPayDate")]
        public string REC_PAY_DATE { get; set; }
        [JsonProperty("Remark")]
        public string REMARK { get; set; }
        [JsonProperty("Reason")]
        public string REASON { get; set; }
        [JsonProperty("StatusId")]
        public int STATUS_ID { get; set; }
    }
    public class ExpenseEntryProperties
    {
        [JsonProperty("ExcelId")]
        public int EXCEL_ID { get; set; }
        [JsonProperty("FirmId")]
        public int FIRM_ID { get; set; }
        [JsonProperty("VOUCHER_ID")]
        public int VOUCHER_ID { get; set; }
        [JsonProperty("BranchId")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("branch_name")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("account_name")]
        public string ACCOUNT_NAME { get; set; }
        [JsonProperty("sub_account")]
        public string SUB_ACCOUNT { get; set; }
        [JsonProperty("debit")]
        public string DEBIT { get; set; }
        [JsonProperty("credit")]
        public string CREDIT { get; set; }
        [JsonProperty("description")]
        public string DESCRIPTION { get; set; }
        [JsonProperty("trans_date")]
        public string TRANS_DATE { get; set; }
        [JsonProperty("reference_id")]
        public string REFERENCE_ID { get; set; }
        [JsonProperty("segment_id")]
        public string SEGMENT_ID { get; set; }
        [JsonProperty("expense_type")]
        public string EXPENSE_TYPE { get; set; }
        [JsonProperty("expense_name")]
        public string EXPENSE_NAME { get; set; }
        [JsonProperty("payment_party_name")]
        public string PAYMENT_PARTY_NAME { get; set; }
        [JsonProperty("STATUS_ID")]
        public string STATUS_ID { get; set; }

        [JsonProperty("EXCEPTION_REMARKS")]
        public string EXCEPTION_REMARKS { get; set; }
       
    }

    public class GetUploadeddataProperties
    {
        public int excel_id { get; set; }
        public string excel_name { get; set; }
        public string enter_by { get; set; }
    }

    public class GetAllUploadeddataProperties
    {
        [JsonProperty("Record_number")]
        public string record_number { get; set; }

        [JsonProperty("Customer_id")]
        public string cust_id { get; set; }

        [JsonProperty("Loan_number")]
        public string loan_id { get; set; }

        [JsonProperty("ledger_id")]
        public int account_no { get; set; }

        [JsonProperty("transaction_type")]
        public string account_type { get; set; }

        [JsonProperty("Rec_Pay_amt")]
        public decimal rec_pay_amt { get; set; }

        [JsonProperty("Business_Partner")]
        public string business_partner { get; set; }

        [JsonProperty("Rec_Pay_chargecode")]
        public string rec_pay_chargecode { get; set; }

        [JsonProperty("Rec_Pay_date")]
        public string rec_pay_date { get; set; }

        [JsonProperty("Remark")]
        public string remark { get; set; }

        [JsonProperty("Reason")]
        public string reason { get; set; }
       
    }
    public class ExpenseEntryInvalidLoanid
    {
        [JsonProperty("Loan ID")]
        public string Loan_Id { get; set; }
    }
    public class SettlementtDtlProperties
    {
        public string loan_id { get; set; }
        public string Product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
        public string cust_id { get; set; }
        public string cust_name { get; set; }
        public string value_date { get; set; }
        public string loan_date { get; set; }
        public decimal loan_amount { get; set; }
        public decimal installment_paid { get; set; }
        public decimal total_installment { get; set; }
        public decimal unpaid_installment { get; set; }
        public decimal principal_outstanding { get; set; }
        public decimal interest_on_above { get; set; }
        public decimal balance_on_account { get; set; }
        public decimal overdue_interest { get; set; }
        public decimal other_charges { get; set; }
        public decimal settlement_amount { get; set; }
        public decimal final_amount { get; set; }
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
        [JsonProperty("SettlementFlag")]
        public string SettlementFlag { get; set; }
        [JsonProperty("AdditionalCharge")]
        public decimal AdditionalCharge { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        public string REQUESTED_NAME { get; set; }
        [JsonProperty("SALES_PRICE")]
        public string SALES_PRICE { get; set; }
        //public string attachement_ext { get; set; }
        public string linkedloanid { get; set; }
        public int document_id { get; set; }
        public int FORE_CLOSURE_PERCENT { get; set; }
    }

    public class WaiverBifuricationProperties
    {
        [JsonProperty("ChargeId")]
        public string ChargeId { get; set; }
        [JsonProperty("ChargeName")]
        public string ChargeName { get; set; }
        [JsonProperty("ChargeAmount")]
        public decimal ChargeAmount { get; set; }
        [JsonProperty("ClosureChargeAmount")]
        public string ClosureChargeAmount { get; set; }
    }
    public class loansettleadditionalchargeProperties
    {
        [JsonProperty("ChargeId")]
        public string ChargeId { get; set; }
        [JsonProperty("ChargeName")]
        public string ChargeName { get; set; }
        [JsonProperty("ChargeRate")]
        public string ChargeRate { get; set; }
        [JsonProperty("ComputedOn")]
        public string ComputedOn { get; set; }
        [JsonProperty("Amount")]
        public string Amount { get; set; }
        [JsonProperty("TotalChargedAmount")]
        public string TotalChargedAmount { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        [JsonProperty("LoanState")]
        public string LoanState { get; set; }
        [JsonProperty("CustState")]
        public string CustState { get; set; }
        [JsonProperty("gstrate")]
        public string gstrate { get; set; }
        [JsonProperty("gststatus")]
        public string gststatus { get; set; }
        [JsonProperty("cessrate")]
        public string cessrate { get; set; }
        [JsonProperty("cessstatus")]
        public string cessstatus { get; set; }
        

    }
    
    public class linkedloanProperties
    {
        public string loanid { get; set; }
    }


    public class ChargeBulkProperties1
    {
        [JsonProperty("ExcelId")]
        public int EXCEL_ID { get; set; }
        [JsonProperty("FirmId")]
        public int FIRM_ID { get; set; }
        [JsonProperty("BranchId")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CustId")]
        public string CUST_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
        [JsonProperty("AccNo")]
        public string ACCOUNT_NO { get; set; }
        [JsonProperty("AccType")]
        public string ACCOUNT_TYPE { get; set; }
        [JsonProperty("CollectionAmt")]
        public string COLLECTION_AMOUNT { get; set; }
        [JsonProperty("EnterBy")]
        public string ENTER_BY { get; set; }
        [JsonProperty("EnterDate")]
        public string ENTER_DATE { get; set; }
        [JsonProperty("RecordNo")]
        public string RECORD_NUMBER { get; set; }
        [JsonProperty("BusinessPartner")]
        public string BUSINESS_PARTNER { get; set; }
        [JsonProperty("RecPayCharge")]
        public string REC_PAY_CHARGECODE { get; set; }
        [JsonProperty("RecPayAmt")]
        public string REC_PAY_AMT { get; set; }
        [JsonProperty("RecPayDate")]
        public string REC_PAY_DATE { get; set; }
        [JsonProperty("Remark")]
        public string REMARK { get; set; }
        [JsonProperty("Reason")]
        public string REASON { get; set; }
        [JsonProperty("StatusId")]
        public int STATUS_ID { get; set; }
        [JsonProperty("sub_code")]
        public int sub_code { get; set; }

    }
}
