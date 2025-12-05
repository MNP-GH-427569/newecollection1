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
    public class RepaymentConfigRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage ="Re-Payment mode is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid Re-payment mode")]        
        [JsonProperty("RepaymentModeID")]
        public int REPAYMENT_MODE_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid presentation buffer days")]
      
        [JsonProperty("PresentationBufferDays")]
        public int PRESENTATION_BUFFER_DAYS { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid min gap days for rescheduling")]
      
        [JsonProperty("MinGapDaysRescheduling")]
        public int MIN_GAP_DAYS_RESCHEDULING { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid min days for repayment mode change")]
       
        [JsonProperty("MinDaysRepayModeChange")]
        public int MIN_DAYS_REPAY_MODE_CHANGE { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_1,2, ErrorMessage = "please use valid installments to be kept same")]
       
        [JsonProperty("InstKeptSame")]
        public int INST_KEPT_SAME { get; set; }

        [Required(ErrorMessage = "Payment mode is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid payment mode")]
      
        [JsonProperty("PaymentModeID")]
        public int PAYMENT_MODE_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
      
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid repayment configuration id")]
       
        [JsonProperty("RepymntConfigID")]
        public int REPAYMENT_CONFIG_ID { get; set; }



    }
}
