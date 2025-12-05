using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class KnowOffReceivableProperties
    {
        [JsonProperty("Balance")]
        public decimal Balance { get; set; }
        [JsonProperty("ChargeName")]
        public string charge_name { get; set; }

        [JsonProperty("ChargeID")]
        public string charge_id { get; set; }
        [JsonProperty("Priorityid")]
        public string priority_id { get; set; }

        [JsonProperty("traDt")]
        public DateTime traDt { get; set; }

        [JsonProperty("AllocatedAmt")]
        public decimal Allocated_amount { get; set; }

        [JsonProperty("ChargeAmt")]
        public decimal ChargeAmt { get; set; }

        [JsonProperty("TaxAmt")]
        public decimal TaxAmt { get; set; }

        [JsonProperty("TaxableAmt")]
        public decimal TaxableAmt { get; set; }

        [JsonProperty("GstRate")]
        public decimal gstRate { get; set; }

        [JsonProperty("CessRate")]
        public decimal CessRate { get; set; }

        [JsonProperty("GstAmt")]
        public decimal gstAmount { get; set; }

        [JsonProperty("Cess")]
        public decimal cess { get; set; }
        [JsonProperty("TransID")]
        public int trans_id { get; set; }
        public int ref_id { get; set; }
        public string loanIdto { get; set; }
    }
    public class KnowOffPayableProperties
    {
        [JsonProperty("Amount")]
        public decimal Amount { get; set; }
        [JsonProperty("AccountName")]
        public string account_name { get; set; }

    }
}
