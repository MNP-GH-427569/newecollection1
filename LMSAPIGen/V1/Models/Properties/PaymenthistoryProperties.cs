using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class PaymenthistoryProperties
    {
        [JsonProperty("PaymentHistory")]
        public string PaymentHistory { get; set; }
    }
}
