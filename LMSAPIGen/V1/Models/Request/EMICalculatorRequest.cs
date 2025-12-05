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
    public class EMICalculatorRequest
    {
        
        
        #region Declaration
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.loanAmount)]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.loanamount)]
      
        [JsonProperty("LoanAmount")]
        public string LOAN_AMOUNT { get; set; }



        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.tenure)]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.tenure)]
       
        [JsonProperty("Tenure")]
        public string TENURE { get; set; }



        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.durat)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 7, ErrorMessage = Invalid.duration)]
       
        [JsonProperty("Duration")]
        public string DURATION { get; set; }     


        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.ROI)]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
      
        [JsonProperty("Roi")]
        public string ROI { get; set; }



        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.intType)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 3, ErrorMessage = Invalid.inttype)]
        
        [JsonProperty("IntType")]
        public string INTTYPE{ get; set; }



        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.loanType)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.loanType)]
     
        [JsonProperty("LoanType")]
        public string LOANTYPE { get; set; }



        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.collType)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 5, ErrorMessage = Invalid.colltype)]
        
        [JsonProperty("CollectType")]
        public string COLLECTTYPE { get; set; }


        [JsonProperty("FInstallmentDate")]
        public string FInstallmentDate { get; set; }
        [JsonProperty("IntStartDate")]
        public string IntStartDate { get; set; }
        #endregion
    }
}
