using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Request
{
    public class CustomerReportRequest
    {
        [JsonProperty("Approve")]
        public Boolean Approve { get; set; }

        [JsonProperty("Reject")]
        public Boolean Reject { get; set; }

        [JsonProperty("Pending")]
        public Boolean Pending { get; set; }

        [JsonProperty("AllData")]
        public Boolean AllData { get; set; }

        [JsonProperty("FromDate")]
        public String From_Date { get; set; }

        [JsonProperty("ToDate")]
        public String To_Date { get; set; }

    }
}
