using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class RefundCancelProperties
    {
    }
    public class GetLoanDetailsForRefundCancelProperties
    {
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
        [JsonProperty("RefundId")]
        public string REFUND_ID { get; set; }
        [JsonProperty("Descr")]
        public string descr { get; set; }
        [JsonProperty("customername")]
        public string customer_name { get; set; }
        [JsonProperty("loanamount")]
        public decimal loan_amount { get; set; }
        [JsonProperty("loandate")]
        public DateTime loan_date { get; set; }
        [JsonProperty("loanstatus")]
        public string loanstatus { get; set; }
        [JsonProperty("refundamount")]
        public decimal refund_amount { get; set; }
        [JsonProperty("paymentmode")]
        public string payment_mode { get; set; }
        [JsonProperty("bankname")]
        public string bank_name { get; set; }
        [JsonProperty("customeraccno")]
        public string customer_acc_no { get; set; }
        [JsonProperty("ifsc")]
        public string ifsc { get; set; }
        [JsonProperty("accounttype")]
        public string account_type { get; set; }
        [JsonProperty("beneficiaryname")]
        public string beneficiaryname { get; set; }
        [JsonProperty("utrnumber")]
        public string utr_number { get; set; }
        [JsonProperty("product")]
        public string product { get; set; }
        [JsonProperty("customerid")]
        public string customer_id { get; set; }
        [JsonProperty("paymentdate")]
        public DateTime paymentdate { get; set; }
        [JsonProperty("bankid")]
        public int bankid { get; set; }
        [JsonProperty("paymodeid")]
        public int paymodeid { get; set; }






    }
    public class RefundCancelDocProperties
    {
        public ObjectId Id { get; set; }
        public int DocumentNo { get; set; }
        public string LoanID { get; set; }
        public string Extension { get; set; }
        public byte[] Data { get; set; }

    }
    public class GetLoansForRefundCancelApprovalProperties
    {
        [JsonProperty("loanid")]
        public string loan_id { get; set; }
        [JsonProperty("cancelrequestid")]
        public int request_id { get; set; }
        [JsonProperty("refundid")]
        public int refund_id { get; set; }
        [JsonProperty("refundamount")]
        public decimal refund_amount { get; set; }
        [JsonProperty("cancelreason")]
        public string req_cancel_remarks { get; set; }
        [JsonProperty("requestedby")]
        public string requested_by { get; set; }
        [JsonProperty("requesteddate")]
        public DateTime req_date { get; set; }
        [JsonProperty("paymentmode")]
        public string payment_mode { get; set; }
        [JsonProperty("docid")]
        public int doc_id { get; set; }
        [JsonProperty("bankname")]
        public string bank_name { get; set; }
        [JsonProperty("customeraccno")]
        public string customer_acc_no { get; set; }
        [JsonProperty("ifsc")]
        public string ifsc { get; set; }
        [JsonProperty("accounttype")]
        public string account_type { get; set; }
        [JsonProperty("beneficiaryname")]
        public string beneficiaryname { get; set; }
        [JsonProperty("utrnumber")]
        public string utr_number { get; set; }
        [JsonProperty("attachment")]
        public byte[] attachment { get; set; }
        [JsonProperty("attachmentext")]
        public string attachment_ext { get; set; }
        [JsonProperty("paymode")]
        public string pay_mode { get; set; }
        [JsonProperty("customername")]
        public string customer_name { get; set; }
        [JsonProperty("loanamount")]
        public decimal loan_amount { get; set; }
        [JsonProperty("loandate")]
        public DateTime loan_date { get; set; }
        [JsonProperty("loanstatus")]
        public string loanstatus { get; set; }
        [JsonProperty("customerid")]
        public string customer_id { get; set; }
        [JsonProperty("paymentdate")]
        public DateTime paymentdate { get; set; }
        [JsonProperty("productname")]
        public string productname { get; set; }
        [JsonProperty("requestedbyname")]
        public string empname { get; set; }

    }
}
