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
    public class InstrReturnReasonRequest
    {

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Payment mode is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid payment mode")]
      
        [JsonProperty("PaymentModeID")]
        public int PAYMENT_MODE_ID { get; set; }

        [Required(ErrorMessage = "Reason code is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid reason code")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [JsonProperty("ReasonCode")]
        public string REASON_CODE { get; set; }

        [Required(ErrorMessage = "Reason description is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid description")]
        [JsonProperty("Reasondescription")]
        public string REASON_DESCRIPTION { get; set; }

        [Required(ErrorMessage = "Transaction type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid transaction type")]
       
        [JsonProperty("TransactionTypeID")]
        public int TRANSACTIONTYPE_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid data")]
       
        [JsonProperty("IsChargeable")]
        public int IS_CHARGEABLE { get; set; }


        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid amount")]
      
        [JsonProperty("Amount")]
        public decimal AMOUNT { get; set; }


        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
       
        [JsonProperty("AmountPer")]
        public decimal AMOUNT_PERCENTAGE { get; set; }

        [Required(ErrorMessage = "Charge applicable type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid charge applicable type")]
       
        [JsonProperty("ChargeApplTypeID")]
        public int CHARGE_APPL_TYPE_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
       
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid instrument return reason id")]
      
        [JsonProperty("InstrRetReasonID")]
        public int INSTRUMENT_RET_REASON_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

      

    }
}
