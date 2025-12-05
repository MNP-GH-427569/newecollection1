using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class InstrReturnReasonProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("InstrRetReasonID")]
        public int INSTRUMENT_RET_REASON_ID { get; set; }
        [JsonProperty("PaymentModeID")]
        public int PAYMENT_MODE_ID { get; set; }
        [JsonProperty("ReasonCode")]
        public string REASON_CODE { get; set; }       
        [JsonProperty("Reasondescription")]
        public string REASON_DESCRIPTION { get; set; }
        [JsonProperty("TransactionTypeID")]
        public int TRANSACTIONTYPE_ID { get; set; }
        [JsonProperty("IsChargeable")]
        public int IS_CHARGEABLE { get; set; }
        [JsonProperty("Amount")]
        public decimal AMOUNT { get; set; }
        [JsonProperty("AmountPer")]
        public decimal AMOUNT_PERCENTAGE { get; set; }
        [JsonProperty("ChargeApplTypeID")]
        public int CHARGE_APPL_TYPE_ID { get; set; }       
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }        
        [JsonProperty("PaymentMode")]
        public string PAYMENT_MODE { get; set; }
        [JsonProperty("ChargeApplType")]
        public string CHARGE_APPLICABLE_TYPE { get; set; }
    }
}
