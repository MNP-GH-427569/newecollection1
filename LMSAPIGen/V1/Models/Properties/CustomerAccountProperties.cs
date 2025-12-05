using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class CustomerAccountProperties
    {
        [JsonProperty("customerId")]
        public string Customer_Id { get; set; }

        [JsonProperty("customerName")]
        public string Customer_Name { get; set; }

        [JsonProperty("bankId")]
        public int Bank_Id { get; set; }

        [JsonProperty("bankName")]
        public string Bank_Name { get; set; }

        [JsonProperty("ifsc")]
        public string ifsc { get; set; }

        [JsonProperty("accountNumber")]
        public string Account_Number { get; set; }

        [JsonProperty("opening_year")]
        public string opening_year { get; set; }

        [JsonProperty("account_holder_name")]
        public string account_holder_name { get; set; }

        [JsonProperty("account_type")]
        public string account_type { get; set; }

        [JsonProperty("account_type_name")]
        public string account_type_name { get; set; }

        [JsonProperty("account_nature")]
        public string account_nature { get; set; }

        [JsonProperty("account_nature_name")]
        public string account_nature_name { get; set; }
    }
}
