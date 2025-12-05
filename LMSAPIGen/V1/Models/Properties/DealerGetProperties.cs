using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace LMSAPIGen.V1.Models.Properties
{
    public class DealerGetProperties
    {
        [JsonProperty("FIRMID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("DEALER_ID")]
        public int DEALER_ID { get; set; }
        [JsonProperty("DEALER_NAME")]
        public string DEALER_NAME { get; set; }
        [JsonProperty("DEALER_TYPE")]
        public int DEALER_TYPE { get; set; }
        [JsonProperty("STATE_ID")]
        public int STATE_ID { get; set; }
        [JsonProperty("BRANCH_ID")]
        public int BRANCH_ID { get; set; }
        
    }
}
