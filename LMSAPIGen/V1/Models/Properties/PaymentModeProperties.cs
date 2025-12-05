using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class PaymentModeProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("PaymentModeID")]
        public int PAYMENT_MODE_ID { get; set; }
        [JsonProperty("PaymentMode")]
        public string PAYMENT_MODE { get; set; }
        [JsonProperty("LedgerID")]
        public int LEDGER_ID { get; set; }
        [JsonProperty("ClearanceMethod")]
        public int CLEARANCE_METHOD { get; set; }
        [JsonProperty("IsAutomatedPresentation")]
        public int IS_AUTOMATED_PRESENTATION { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
    }
    public class GetpaymentModesProperties
    {
        public int payment_id { get; set; }
        public string payment_mode { get; set; }
        public string descr { get; set; }
        public string amount_above { get; set; }
        public string amount_below { get; set; }
        public string amount_range { get; set; }
        public int payment_mode_id { get; set; }

    }
}
