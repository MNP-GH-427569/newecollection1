using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class DisbursementDBProperties
    {
        //[JsonProperty("Count")]
        //public decimal count { get; set; }
        [JsonProperty("DueNo")]
        public decimal dueno { get; set; }

        [JsonProperty("value")]
        public decimal value { get; set; }
        [JsonProperty("name")]
        public string NAME { get; set; }

    }
    public class BucketDBproperties
    {
        [JsonProperty("LoanNo")]
        public string LOAN_NO { get; set; }
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }

        [JsonProperty("LOAN_AMT")]
        public decimal LOAN_AMT { get; set; }

        [JsonProperty("Loandate")]
        public string LOAN_DT { get; set; }
    }
}
