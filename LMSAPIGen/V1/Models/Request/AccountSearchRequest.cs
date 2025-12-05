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
    public class AccountSearchRequest
    {      
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.AccountNo)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.AccountNo)]
       
        [JsonProperty("AccountNo")]
        public string Account_No { get; set; }
      
    }
}
