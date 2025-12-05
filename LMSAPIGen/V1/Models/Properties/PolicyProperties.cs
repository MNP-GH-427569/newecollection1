using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace LMSAPIGen.V1.Models.Properties
{
    public class PolicyProperties
    {
        [JsonProperty("PolicyID")]
        public int POLICY_ID { get; set; }
        [JsonProperty("PolicyName")]
        public string POLICY_NAME { get; set; }
        [JsonProperty("Isoverride")]
        public int IS_OVERRIDE { get; set; }
    }
}
