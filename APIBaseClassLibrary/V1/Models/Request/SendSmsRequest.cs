using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace APIBaseClassLibrary.V1.Models.Request
{
    public class SendSmsRequest
    {
        //public string ApiDetail { get; set; }

        //[Required(ErrorMessage = Required.Message)]
        //// [MinLength(Constants.Ints.messageLength, ErrorMessage = Invalid.messageLength)]
        //[MaxLength(Constants.Ints.smsmessageLength, ErrorMessage = Invalid.MessageLength)]
        //public string Message { get; set; }

        //[Required(ErrorMessage = Required.mobileNo)]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.mobileNo)]
        //[MinLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.mobileNoLength)]
        //[MaxLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.mobileNoLength)]
        //[StringLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.mobileNoLength)]
        //public string mobileNo { get; set; }


        //[Required(ErrorMessage = Required.smsaccountType)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, Constants.Ints.zeroOneMaxValue, ErrorMessage = Invalid.smsaccountType)]
        //public int accountType { get; set; }
        //public int firm_id { get; set; }
        //public string code { get; set; }

        public int clientID { get; set; }
        public int messageType { get; set; }
        public string receipientNo { get; set; }
        public string message { get; set; }
       
    }
}
