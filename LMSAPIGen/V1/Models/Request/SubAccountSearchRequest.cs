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
    public class SubAccountSearchRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
       
        [JsonProperty("FirmID")]
        public string Firm_ID { get; set; }

       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        
        [JsonProperty("BranchID")]
        public string Branch_ID { get; set; }


        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.AccountNo)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.AccountNo)]
       
        [JsonProperty("AccountNo")]
        public string Account_No { get; set; }

       
      
    }
    public class SubAccountRequest
    {
        public int id { get; set; }
    }
}
