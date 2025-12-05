using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class InstCollectionProperties
    {
        [JsonProperty("firmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("branchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("moduleID")]
        public int MODULE_ID { get; set; }
        [JsonProperty("loanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("totalReceived")]
        public decimal TOTAL_RECEIVED { get; set; }
        [JsonProperty("instrumentType")]
        public int INSTRUMENT_TYPE { get; set; }
        [JsonProperty("ledger")]
        public int LEDGER { get; set; }
        [JsonProperty("subLedger")]
        public int SUB_LEDGER { get; set; }
        [JsonProperty("instrumentDate")]
        public DateTime INSTRUMENT_DATE { get; set; }
        [JsonProperty("instrumentReference")]
        public string INSTRUMENT_REFERENCE { get; set; }
        [JsonProperty("chargeDetails")]
        public string CHARGE_DETAILS { get; set; }
        [JsonProperty("transID")]
        public int TRANS_ID { get; set; }
        [JsonProperty("outputStatus")]
        public int OUTPUT_STATUS { get; set; }
        [JsonProperty("outputMessage")]
        public string OUTPUT_MESSAGE { get; set; }
        [JsonProperty("PaymentDetails")]
        public string PAYMENT_DETAILS { get; set; }
        [JsonProperty("LoanDetails")]
        public string LOAN_DETAILS { get; set; }
        [JsonProperty("LoanIdDetails")]
        public string LOAN_ID_DETAILS { get; set; }

        [JsonProperty("UserID")]
        public string USER_ID { get; set; }
    }
}
