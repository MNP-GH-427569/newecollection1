using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Request
{
    public class CustomerReportRequest
    {
        [JsonProperty("Approve")]
        public string Approve { get; set; }

        [JsonProperty("Reject")]
        public string Reject { get; set; }

        [JsonProperty("Pending")]
        public string Pending { get; set; }

        [JsonProperty("AllData")]
        public string AllData { get; set; }

        [JsonProperty("FromDate")]
        public string From_Date { get; set; }

        [JsonProperty("ToDate")]
        public string To_Date { get; set; }
    }
}
