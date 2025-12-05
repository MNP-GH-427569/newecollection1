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
    public class AccountStatementRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]      
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = "Loan No is required")]
        //[StringLength(16, ErrorMessage = Invalid.validName)]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid loan no")]
        [JsonProperty("LoanNo")]
        public string LOAN_NO { get; set; }

        //[Required(ErrorMessage = "Account no is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid account no")]       
        [JsonProperty("AccountNo")]
        public string ACCOUNT_NO { get; set; }

        //[Required(ErrorMessage = "From date is required")]
        
        [JsonProperty("FromDt")]
        public string FROM_DT { get; set; }

        [Required(ErrorMessage = "To date is required")]
       
        [JsonProperty("ToDt")]
        public string TO_DT { get; set; }

    }
}
