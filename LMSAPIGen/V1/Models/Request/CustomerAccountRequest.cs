using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class CustomerAccountRequest
    {
        [JsonProperty("customerId")]
        public string Customer_Id { get; set; }
    }
}
