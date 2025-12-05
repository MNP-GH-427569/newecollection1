using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties

{
    public class SchemeDataProperties
    {
        [JsonProperty("MaxIntPer")]
        public decimal MAX_INT_PER { get; set; }
        [JsonProperty("MinIntPer")]
        public decimal MIN_INT_PER { get; set; }
        [JsonProperty("IsCoApplicantAllowed")]
        public int IS_COAPPLICANT_ALLOWED { get; set; }
        [JsonProperty("NoofGuarantors")]
        public int MIN_NO_OF_GUARANTORS { get; set; }
        [JsonProperty("MinTenure")]
        public int MIN_TENURE { get; set; }
        [JsonProperty("MaxTenure")]
        public int MAX_TENURE { get; set; }
        [JsonProperty("MinAmt")]
        public decimal MIN_AMT { get; set; }
        [JsonProperty("MaxAmt")]
        public decimal MAX_AMT { get; set; }
        [JsonProperty("SCHEME_ID")]
        public int scheme_id { get; set; }
        [JsonProperty("SchemeName")]
        public string SCHEME_NAME { get; set; }

        public int lady_guarantor { get; set; }
        public int outstanding_per { get; set; }

        public int amount_per { get; set; }

        
        public decimal MinCurrExp { get; set; }


       
        public decimal MinTotExp { get; set; }
    }
}
