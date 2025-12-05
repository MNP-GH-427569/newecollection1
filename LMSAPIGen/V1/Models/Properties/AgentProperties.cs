using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class AgentProperties
    {
        [JsonProperty("AGENT_ID")]
        public string AGENT_ID { get; set; }

        [JsonProperty("AGENT_NAME")]
        public string AGENT_NAME { get; set; }

        [JsonProperty("AGENCY_ID")]
        public string AGENCY_ID { get; set; }

        [JsonProperty("AGENT_CODE")]
        public string AGENT_CODE { get; set; }

        [JsonProperty("ADDRESS")]
        public string ADDRESS { get; set; }

        [JsonProperty("PHONE")]
        public string PHONE { get; set; }

        [JsonProperty("FIRM_ID")]
        public string FIRM_ID { get; set; }

        [JsonProperty("STATUS")]
        public string STATUS { get; set; }
    }
}
