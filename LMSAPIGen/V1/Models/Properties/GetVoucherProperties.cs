using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class GetVoucherProperties
    {
        [JsonProperty("Branchname")]
        public string branch_name { get; set; }


        [JsonProperty("Transid")]
        public int trans_id { get; set; }


        [JsonProperty("Accountno")]
        public string account_no { get; set; }

        [JsonProperty("Accountname")]
        public string account_name { get; set; }

        [JsonProperty("Description")]
        public string descr { get; set; }

        [JsonProperty("Debit")]
        public decimal debit { get; set; }

        [JsonProperty("Credit")]
        public decimal credit { get; set; }
    }
}
