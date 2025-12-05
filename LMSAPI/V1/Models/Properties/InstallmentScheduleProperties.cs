using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class InstallmentScheduleProperties
    {
        [JsonProperty("InstallmentNo")]
        public string INSTALLMENT_NO { get; set; }
        [JsonProperty("DueDate")]
        public string DUE_DATE { get; set; }      
        [JsonProperty("InstallmentAmount")]
        public decimal INSTALLMENT_AMOUNT { get; set; }
        [JsonProperty("OpeningBalance")]
        public decimal OPENING_BALANCE { get; set; }
        [JsonProperty("PrincipalAmount")]
        public decimal PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("InterestAmount")]
        public decimal INTEREST_AMOUNT { get; set; }
        [JsonProperty("ClosingBalance")]
        public decimal CLOSING_BALANCE { get; set; }
        [JsonProperty("EFFECTIVE_INTEREST_RATE")]
        public string EFFECTIVE_INTEREST_RATE { get; set; }
        [JsonProperty("EFFECTIVE_RATE_DAYS")]
        public string EFFECTIVE_RATE_DAYS { get; set; }
        
    }
}
