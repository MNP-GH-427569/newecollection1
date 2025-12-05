using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class InstallmentPendingProperties
    {
        [JsonProperty("InstallmentNo")]
        public int INSTALLMENT_NO { get; set; }

        [JsonProperty("DueDate")]
         public DateTime DUE_DATE { get; set; }
        [JsonProperty("InstallmentAmount")]
        public decimal INSTALLMENT_AMOUNT { get; set; }
        [JsonProperty("PrincipalAmount")]
        public decimal PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("InterestAmount")]
        public decimal INTEREST_AMOUNT { get; set; }
        [JsonProperty("ServiceAmount")]
        public decimal SERVICE_AMOUNT { get; set; }
        [JsonProperty("VAPAmount")]
        public decimal VAP_AMOUNT { get; set; }
        [JsonProperty("OverDue")]
        public decimal OVER_DUE { get; set; }
        [JsonProperty("CollectedAmount")]
        public decimal COLLECTED_AMOUNT { get; set; }
        [JsonProperty("NetDue")]
        public decimal NET_DUE { get; set; }
    }
}
