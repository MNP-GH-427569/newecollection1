using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class CollRequestDataProperties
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
        [JsonProperty("REQUESTED_BY")]
        public string REQUESTED_BY { get; set; }
        [JsonProperty("REQUESTED_NAME")]
        public string REQUESTED_NAME { get; set; }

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
}
