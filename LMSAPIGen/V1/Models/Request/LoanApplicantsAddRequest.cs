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
    public class LoanApplicantsAddRequest
    {

        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }
        public List<LoanApplicantsListRequest> CustDtlList { get; set; }
       

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
    }
    public class LoanApplicantsListRequest
    {
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        [JsonProperty("CustomerId")]
        public string CustomerId { get; set; }

        [JsonProperty("MainID")]
        public int MAIN_ID { get; set; }
    }
    public class LoanDetailsRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public string Product_ID { get; set; }


        //[Required(ErrorMessage = "Application id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public string APPLICATION_ID { get; set; }
    }
}
