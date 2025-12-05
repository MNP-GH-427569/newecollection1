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
    public class PaymentModeRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]       
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
   
        [Required(ErrorMessage = "Payment mode is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
     //   [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid payment mode")]
        [JsonProperty("PaymentMode")]
        public string PAYMENT_MODE { get; set; }


        [Required(ErrorMessage = "Ledger is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid ledger")]
        [JsonProperty("LedgerID")]
        public int LEDGER_ID { get; set; }

        [Required(ErrorMessage = "Clearance method is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid clearance method")]
        [JsonProperty("ClearanceMethod")]
        public int CLEARANCE_METHOD { get; set; }

        [Required(ErrorMessage = "Automated presentation is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid automated presentation or not")]
        [JsonProperty("IsAutomatedPresentation")]
        public int IS_AUTOMATED_PRESENTATION { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid payment mode")]
        [JsonProperty("PaymentModeID")]
        public int PAYMENT_MODE_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
}
