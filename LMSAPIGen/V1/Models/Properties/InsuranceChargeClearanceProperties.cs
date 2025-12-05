using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class InsuranceChargeClearanceProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("CustName")]
        public string customer_name { get; set; }
        [JsonProperty("ChargeId")]
        public int charge_id { get; set; }
        [JsonProperty("NetAmt")]
        public decimal net_amount { get; set; }
        [JsonProperty("ApplicationId")]
        public int application_id { get; set; }
    }
}
