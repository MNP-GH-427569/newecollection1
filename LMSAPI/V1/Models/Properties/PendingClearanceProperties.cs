using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class PendingClearanceProperties
    {
        [JsonProperty("PaymentMode")]
        public string PAYMENT_MODE { get; set; }
        [JsonProperty("CollectionAmount")]
        public decimal COLLECTION_AMOUNT { get; set; }
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("ReceiptDate")]
        public DateTime RECEIPT_DATE { get; set; }
        [JsonProperty("CollectionID")]
        public int COLLECTION_ID { get; set; }
    }
    public class BulkRealisationProperties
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
        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }
        [JsonProperty("CollectionId")]
        public int COLLECTION_ID { get; set; }
        [JsonProperty("LoanDtl")]
        public string LOAN_DTL { get; set; }
        [JsonProperty("EnterBy")]
        public string ENTER_BY { get; set; }
        [JsonProperty("EnterDate")]
        public string ENTER_DATE { get; set; }
        [JsonProperty("EffectiveDt")]
        public string EFFECTIVE_DATE { get; set; }
        [JsonProperty("ReceiptNo")]
        public string RECEIPTNO { get; set; }
        [JsonProperty("PaymentMode")]
        public string PAYMENTMODE { get; set; }
        [JsonProperty("Remarks")]
        public string REMARKS { get; set; }
        [JsonProperty("StatusId")]
        public int STATUS_ID { get; set; }
        [JsonProperty("ReasonCode")]
        public string REASON_CODE { get; set; }
        [JsonProperty("ReasonDesc")]
        public string REASON_NAME { get; set; }
        [JsonProperty("ExceptionRemarks")]
        public string EXCEPTION_REMARKS { get; set; }
        [JsonProperty("InstrumentRefNo")]
        public string instrument_reference_no { get; set; }
    }
    public class MsgProperties
    {
        public string loan_id { get; set; }
        public decimal collection_amount { get; set; }
        public int product_id { get; set; }
        public int collection_id { get; set; }
    }

    public class AutoMsgProperties
    {
       
        public int excelid { get; set; }
    }
}
