using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class QuotationProperties
    {
        [JsonProperty("proposal_id")]
        public string proposal_id { get; set; }

        [JsonProperty("application_id")]
        public string application_id { get; set; }

        [JsonProperty("quotation_amt")]
        public string quotation_amt { get; set; }

        [JsonProperty("proposal_date")]
        public string proposal_date { get; set; }
    }
}
