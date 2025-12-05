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
    public class LoanDataRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        //[StringLength(Constants.Ints.keyLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        //[StringLength(Constants.Ints.keyLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("ProductID")]
        public string Product_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        //[StringLength(16, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string Loan_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]

        [JsonProperty("BranchID")]
        public string BRANCH_ID { get; set; }

        [JsonProperty("Cur_Date")]
        public string Cur_Date { get; set; }

        //[Required(ErrorMessage = "User id is required")]
        //[Range(1, int.MaxValue, ErrorMessage = "please use valid user id")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = "Invalid user id")]
        //[JsonProperty("UserID")]
        //public string USER_ID { get; set; }


    }
    public class MorotoriumRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        //[StringLength(Constants.Ints.keyLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        //[StringLength(Constants.Ints.keyLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("ProductID")]
        public string Product_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        //[StringLength(16, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string Loan_ID { get; set; }




    }
    







    
}
