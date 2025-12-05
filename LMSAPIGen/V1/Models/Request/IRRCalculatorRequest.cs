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
    public class IRRCalculatorRequest
    {
        #region Declaration
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.loanAmount)]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.loanamount)]
       
        [JsonProperty("LoanAmount")]
        public string LOAN_AMOUNT { get; set; }



        //[Required(ErrorMessage = "Total installments is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid total installments")]
      
        [JsonProperty("TotInst")]
        public string TOT_INST { get; set; }


        //[Required(ErrorMessage = "Hire charge is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
      
        [JsonProperty("HireCharge")]
        public string HIRE_CHARGE { get; set; }


        //[Required(ErrorMessage = "Init pay is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid init pay")]
      
        [JsonProperty("InitPay")]
        public string INIT_PAY { get; set; }


        //[Required(ErrorMessage = "Init Rate is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
       
        [JsonProperty("IntRate")]
        public string INT_RATE { get; set; }


        //[Required(ErrorMessage = "Advance installments is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage ="Please use valid advance installments")]
      
        [JsonProperty("AdvInst")]
        public string ADV_INST { get; set; }


        //[Required(ErrorMessage = "Insurance is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid insurance")]
     
        [JsonProperty("Insurance")]
        public string INSURANCE { get; set; }


        //[Required(ErrorMessage = "Installment amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
    
        [JsonProperty("InstVal1")]
        public string INST_VAL1 { get; set; }

       
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
       
        [JsonProperty("InstVal2")]
        public string INST_VAL2 { get; set; }

        
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
      
        [JsonProperty("InstVal3")]
        public string INST_VAL3 { get; set; }

      
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
      
        [JsonProperty("InstVal4")]
        public string INST_VAL4 { get; set; }


        //[Required(ErrorMessage = "Installment no is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid installment no")]
       
        [JsonProperty("InstDur1")]
        public string INST_DUR1 { get; set; }
        
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid installment no")]
     
        [JsonProperty("InstDur2")]
        public string INST_DUR2 { get; set; }
       
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid installment no")]
       
        [JsonProperty("InstDur3")]
        public string INST_DUR3 { get; set; }
    
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid installment no")]
      
        [JsonProperty("InstDur4")]
        public string INST_DUR4 { get; set; }

        //[Required(ErrorMessage = "Interest type is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid interest type")]
      
        [JsonProperty("IntType")]
        public string INT_TYPE { get; set; }
        #endregion
    }
}
