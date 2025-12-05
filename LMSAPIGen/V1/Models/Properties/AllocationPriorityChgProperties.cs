using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class AllocationPriorityChgProperties
    {                   
        [JsonProperty("ChargeID")]
        public int CHARGE_ID { get; set; }
        [JsonProperty("Priority")]
        public int PRIORITY { get; set; }
        [JsonProperty("ChargeName")]
        public string CHARGE_NAME { get; set; }
    }
}
