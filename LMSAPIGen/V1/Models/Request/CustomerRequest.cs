using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Properties;
using Newtonsoft.Json;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;

namespace LMSAPIGen.V1.Models.Request
{
    public class CustomerRequest 
    {
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }
        [JsonProperty("Panmatch")]
        public string Pan_Match { get; set; }
        [JsonProperty("BankMatch")]
        public string Bank_Match { get; set; }
        [JsonProperty("Status")]
        public string Status { get; set; }
    }
}
