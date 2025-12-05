using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class ChargeMasterProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("ChargeID")]
        public int CHARGE_ID { get; set; }
        [JsonProperty("ChargeCode")]
        public string CHARGE_CODE { get; set; }
        [JsonProperty("ChargeDescription")]
        public string CHARGE_DESCRIPTION { get; set; }
        [JsonProperty("KnockOffAllowed")]
        public int KNOCK_OFF_ALLOWED { get; set; }
        [JsonProperty("ChargeCodeNature")]
        public int CHARGE_CODE_NATURE { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("ManualEntryAllowed")]
        public int IS_MANUAL_DB_CR_ALLOWED { get; set; }
        [JsonProperty("WaiveOffAllowed")]
        public int IS_WAIVE_OFF_ALLOWED { get; set; }
        [JsonProperty("UserDefinedCode")]
        public int IS_USER_DEFINCED_CHARGE_CODE { get; set; }
        [JsonProperty("TaxApplicable")]
        public int IS_TAX_APPLICABLE { get; set; }
        [JsonProperty("GSTApplicable")]
        public int IS_GST_APPLICABLE { get; set; }
        [JsonProperty("HsnCode")]
        public string HSNCODE { get; set; }
        [JsonProperty("LedgerID")]
        public int LEDGER_ID { get; set; }
        [JsonProperty("SubLedgerID")]
        public int SUB_LEDGER_ID { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
       
    }
}
