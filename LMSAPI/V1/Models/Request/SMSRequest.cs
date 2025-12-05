using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Request
{
    public class SMSRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Message)]      
        [MaxLength(Constants.Ints.smsmessageLength, ErrorMessage = Invalid.MessageLength)]
        public string Message { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.mobileNo)]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.mobileNo)]
        [MinLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.mobileNoLength)]
        [MaxLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.mobileNoLength)]
        [StringLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.mobileNoLength)]
        public string mobileNo { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.smsaccountType)]
        [Range(Constants.Ints.rangeValidatorFrom_1, Constants.Ints.zeroOneMaxValue, ErrorMessage = Invalid.smsaccountType)]
        public GlobalValues.GlobalVariables.Constants.SMSAccMode accountType { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
    }
}
