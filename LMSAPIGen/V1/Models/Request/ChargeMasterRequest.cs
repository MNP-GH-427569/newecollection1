using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Request
{
    public class ChargeMasterRequest
    {

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Charge code is required")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [MaxLength(6, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Charge code")]
        [JsonProperty("ChargeCode")]
        public string CHARGE_CODE { get; set; }

        [Required(ErrorMessage = "Charge Description is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [MaxLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Charge Description")]
        [JsonProperty("ChargeDescription")]
        public string CHARGE_DESCRIPTION { get; set; }

   
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid KnockOff Allowed or not")]
        [JsonProperty("KnockOffAllowed")]
        public int KNOCK_OFF_ALLOWED { get; set; }

        [Required(ErrorMessage = "Charge Code Nature is required")]       
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Charge Code Nature")]
        [JsonProperty("ChargeCodeNature")]
        public int CHARGE_CODE_NATURE { get; set; }

 
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid Manual Entry Allowed or not")]
        [JsonProperty("ManualEntryAllowed")]
        public int IS_MANUAL_DB_CR_ALLOWED { get; set; }

 
        [Range(Constants.Ints.rangeValidatorFrom_0,1, ErrorMessage = "Please use valid Waive Off Allowed or not")]
        [JsonProperty("WaiveOffAllowed")]
        public int IS_WAIVE_OFF_ALLOWED { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid User Defined Charge Code")]
        [JsonProperty("UserDefinedCode")]
        public int IS_USER_DEFINCED_CHARGE_CODE { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid Tax Applicable")]
        [JsonProperty("TaxApplicable")]
        public int IS_TAX_APPLICABLE { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid GST")]
        [JsonProperty("GSTApplicable")]
        public int IS_GST_APPLICABLE { get; set; }


        [Required(ErrorMessage = "HSN Code is required")]       
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid HSN code")]
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [JsonProperty("HsnCode")]
        public string HSNCODE { get; set; }

        [Required(ErrorMessage = "Ledger ID is required")]       
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Ledger ID")]
        [JsonProperty("LedgerID")]
        public int LEDGER_ID { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid SubLedger ID")]
        [JsonProperty("SubLedgerID")]
        public int SUB_LEDGER_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid Charge ID")]
        [JsonProperty("ChargeID")]
        public int CHARGE_ID { get; set; }


        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }      
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }
        

      

    }
}
