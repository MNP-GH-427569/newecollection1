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
    public class LoanClassificationCriteriaRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Loan classification criteria name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid loan classification criteria name")]
        [JsonProperty("LoanClassCriteriaName")]
        public string LOAN_CLASS_CRITERIA_NAME { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
       
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }       

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = "Please enter criteria details")]
        public List<LoanClassCriteriaDtlRequest> CRITERIA_DETAILS { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid loan classification criteria id")]
      
        [JsonProperty("LoanClassCriteriaID")]
        public int LOAN_CLASS_CRITERIA_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
}
