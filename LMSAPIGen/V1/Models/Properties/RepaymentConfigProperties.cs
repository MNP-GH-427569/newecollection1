using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class RepaymentConfigProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("RepymntConfigID")]
        public int REPYMNT_CONFIG_ID { get; set; }
        [JsonProperty("RepaymentModeID")]
        public int REPAYMENT_MODE_ID { get; set; }
        [JsonProperty("PresentationBufferDays")]
        public int PRESENTATION_BUFFER_DAYS { get; set; }
       
        [JsonProperty("MinGapDaysRescheduling")]
        public int MIN_GAP_DAYS_RESCHEDULING { get; set; }
        [JsonProperty("MinDaysRepayModeChange")]
        public int MIN_DAYS_REPAY_MODE_CHANGE { get; set; }
        [JsonProperty("InstKeptSame")]
        public int INST_KEPT_SAME { get; set; }
        [JsonProperty("PaymentModeID")]
        public int PAYMENT_MODE_ID { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }               
        [JsonProperty("PaymentMode")]
        public string PAYMENT_MODE { get; set; }
        [JsonProperty("RepaymentMode")]
        public string REPAYMENT_MODE { get; set; }
    }
}
