using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class PendingChargeProperties
    {
        [JsonProperty("ChargeDescription")]
        public string CHARGE_DESCRIPTION { get; set; }
        [JsonProperty("ChargeAmt")]
        public decimal CHARGE_AMT { get; set; }
        [JsonProperty("ChargeID")]
        public int CHARGE_ID { get; set; }
    }
}
