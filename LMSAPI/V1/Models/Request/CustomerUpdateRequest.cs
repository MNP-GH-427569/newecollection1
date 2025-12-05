using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;

namespace LMSAPI.V1.Models.Request
{
    public class CustomerUpdateRequest
    {
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        [JsonProperty("Status")]
        public int Status { get; set; }

        [JsonProperty("VerifiedBy")]
        public string VerifiedBy { get; set; }
       
    }
}
