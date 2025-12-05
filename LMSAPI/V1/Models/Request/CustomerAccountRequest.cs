using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace LMSAPI.V1.Models.Request
{
    public class CustomerAccountRequest
    {
        [JsonProperty("customerId")]
        public string Customer_Id { get; set; }
    }
}
