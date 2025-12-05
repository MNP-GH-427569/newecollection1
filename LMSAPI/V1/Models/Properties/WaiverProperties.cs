using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class WaiverProperties
    {
        [JsonProperty("WAIVE_ID")]
        public int WAIVE_ID { get; set; }
        [JsonProperty("application_id")]
        public string application_id { get; set; }
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("WaiverAmount")]
        public decimal WAIVER_AMOUNT { get; set; }
        [JsonProperty("ReceivableDate")]
        public string ReceivableDate { get; set; }
        [JsonProperty("Descr")]
        public string Descr { get; set; }
        [JsonProperty("STATUS")]
        public string STATUS { get; set; }
        [JsonProperty("CHARGES")]
        public int CHARGES { get; set; }
        [JsonProperty("DUE_AMOUNT")]
        public decimal DUE_AMOUNT { get; set; }
        [JsonProperty("OVERDUE_AMOUNT")]
        public decimal OVERDUE_AMOUNT { get; set; }
        [JsonProperty("TAX_AMOUNT")]
        public decimal TAX_AMOUNT { get; set; }
        [JsonProperty("TAX_WAIVED_AMT")]
        public decimal TAX_WAIVED_AMT { get; set; }
        [JsonProperty("CHARGE_CODE")]
        public string CHARGE_CODE { get; set; }
        [JsonProperty("reason_code")]
        public string reason_code { get; set; }
        [JsonProperty("reason_name")]
        public string reason_name { get; set; }
        [JsonProperty("BusinessPartner")]
        string BusinessPartner { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string ATTACHEMENT_EXTENSION { get; set; }
        public string ATTACHEMENT_NAME { get; set; }
        public string ATTACHEMENT_TYPE { get; set; }
        public string VALUE_DATE { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_ON { get; set; }
        public string REQUESTED_NAME { get; set; }
        public int document_id { get; set; }

    }
    public class CustomerProperties
    {
        [JsonProperty("applicationId")]
        public int Application_Id { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }
    }
    public class WaiverEntryProperties
    {
        [JsonProperty("loan_id")]
        public string loan_id { get; set; }
        [JsonProperty("ReceivableDate")]
        public DateTime? ReceivableDate { get; set; }
        [JsonProperty("BusinessPartner")]
        public string BusinessPartner { get; set; }
        [JsonProperty("ChargeDescription")]
        public string ChargeDescription { get; set; }
        [JsonProperty("DueAmount")]
        public decimal DueAmount { get; set; }
        [JsonProperty("TaxAmount")]
        public decimal TaxAmount { get; set; }
        [JsonProperty("OverDueAmout")]
        public decimal OverDueAmout { get; set; }
        [JsonProperty("ChargeCode")]
        public string ChargeCode { get; set; }
        [JsonProperty("ChargeAmt")]
        public decimal ChargeAmt { get; set; }
        [JsonProperty("WaiverTaxInd")]
        public string WaiverTaxInd { get; set; }
        [JsonProperty("TRANS_ID")]
        public int TRANS_ID { get; set; }


    }
    public class waivedataProperties
    {

        [JsonProperty("WaiveData")]
        public string WaiveData { get; set; }
        [JsonProperty("Waiveamount")]
        public decimal Waiveamount { get; set; }

    }
    public class waiverapprovalproperties
    {
        [JsonProperty("WAIVE_ID")]
        public int WAIVE_ID { get; set; }    
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }     
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }      
        [JsonProperty("ApplicationID")]
        public int Application_ID { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("ReasonCode")]
        public string ReasonCode { get; set; }
    }
    public class CommonReasonProperties
    {
        [JsonProperty("reason_id")]
        public int reason_id { get; set; }
        [JsonProperty("reason_code")]
        public string reason_code { get; set; }
        [JsonProperty("reason_name")]
        public string reason_name { get; set; }
        [JsonProperty("VALUE_APPLICABLE_IND")]
        public string VALUE_APPLICABLE_IND { get; set; }
        [JsonProperty("VALUE_FIELD_NAME")]
        public string VALUE_FIELD_NAME { get; set; }
    }

    public class WaiverDocumentProperties
    {
        public ObjectId Id { get; set; }
        public int DocumentNo { get; set; }
        public string ApplicationId { get; set; }
        public string Extension { get; set; }
        public byte[] Data { get; set; }
    }

}
