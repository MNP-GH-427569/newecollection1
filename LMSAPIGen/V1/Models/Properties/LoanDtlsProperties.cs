using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanDtlsProperties
    {
        [JsonProperty("NextInstallment")]
        public decimal NEXT_INSTALLMENT { get; set; }
        [JsonProperty("LateFee")]
        public decimal LATE_FEE { get; set; }
        [JsonProperty("OtherCharges")]
        public decimal OTHER_CHARGES { get; set; }
        [JsonProperty("BounceCharges")]
        public decimal BOUNCE_CHARGES { get; set; }
        [JsonProperty("CurrentDue")]
        public decimal CURRENT_DUE { get; set; }
        [JsonProperty("AmtToBePaid")]
        public decimal AMT_TO_BE_PAID { get; set; }
        [JsonProperty("DueDate")]
      //  [JsonConverter(typeof(DateFormatConverter), "dd-MMM-yyyy")]
        public DateTime DUE_DATE { get; set; }
        [JsonProperty("SettlementValue")]
        public decimal SETTLEMENT_VALUE { get; set; }
        [JsonProperty("OutstandingBalance")]
        public decimal OUTSTANDING_BALANCE { get; set; }
        [JsonProperty("AccInterest")]
        public decimal ACC_INTEREST { get; set; }
        [JsonProperty("FuturePrincipal")]
        public decimal FUTURE_PRINCIPAL { get; set; }
    }
}
