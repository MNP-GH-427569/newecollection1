using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Request
{
    public class RepaymentScheduleRequest
    {
        
        
        #region Declaration
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.loanAmount)]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.loanamount)]
      
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }



        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.tenure)]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.tenure)]
       
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }




        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.ROI)]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
      
        [JsonProperty("Roi")]
        public decimal ROI { get; set; }



        [Required(ErrorMessage = "Tenure details is required")]
        [JsonProperty("TenureDtls")]
        public string TENURE_DTLS{ get; set; }



        [Required(ErrorMessage ="Scheme is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Scheme")]
     
        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }



        [Required(ErrorMessage = "Interest Start date is required")]
        public string INTEREST_START_DATE { get; set; }

        //[Required(ErrorMessage = "Appliction Id Required")]
        //public int applicationId { get; set; }



        #endregion
    }
}
