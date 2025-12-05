using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{
    public class SchemePolicyDataProperties
    {
        [JsonProperty("MaxInterest")]
        public decimal MAX_INTEREST { get; set; }
        [JsonProperty("MinInterest")]
        public decimal MIN_INTEREST { get; set; }       
        [JsonProperty("MinTenure")]
        public int MIN_TENURE { get; set; }
        [JsonProperty("MaxTenure")]
        public int MAX_TENURE { get; set; }
        [JsonProperty("MinLoanAmt")]
        public decimal MIN_LOAN_AMOUNT { get; set; }
        [JsonProperty("MaxLoanAmt")]
        public decimal MAX_LOAN_AMOUNT { get; set; }
        [JsonProperty("MaxLTVPer")]
        public decimal MAX_LTV_PER { get; set; }
    }
}
