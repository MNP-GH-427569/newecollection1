using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class BankBranchDetailsProperties
    {
        [JsonProperty("IfscCode")]
        public string IFSC_CODE { get; set; }
        [JsonProperty("Branch")]
        public string BRANCH { get; set; }
        [JsonProperty("BankName")]
        public string BANK_NAME { get; set; }
        [JsonProperty("BankID")]
        public int BANK_ID { get; set; }
        [JsonProperty("BankBranchID")]
        public int BANK_BRANCH_ID { get; set; }
    }
}
