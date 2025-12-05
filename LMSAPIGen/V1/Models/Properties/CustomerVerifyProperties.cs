using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class CustomerVerifyProperties
    {
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }

        [JsonProperty("name_pan")]
        public string name_pan { get; set; }

        [JsonProperty("Panmatch")]
        public string Pan_Match { get; set; }
        [JsonProperty("BankMatch")]
        public string Bank_Match { get; set; }
        [JsonProperty("Status")]
        public string Status { get; set; }
    }
}
