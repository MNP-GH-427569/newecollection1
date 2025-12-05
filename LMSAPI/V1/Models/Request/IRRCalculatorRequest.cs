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
    public class IRRCalculatorRequest
    {
        #region Declaration
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.loanAmount)]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.loanamount)]
       
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }



        [Required(ErrorMessage = "Total installments is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid total installments")]
      
        [JsonProperty("TotInst")]
        public int TOT_INST { get; set; }


        [Required(ErrorMessage = "Hire charge is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
      
        [JsonProperty("HireCharge")]
        public decimal HIRE_CHARGE { get; set; }


        [Required(ErrorMessage = "Init pay is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid init pay")]
      
        [JsonProperty("InitPay")]
        public decimal INIT_PAY { get; set; }


        [Required(ErrorMessage = "Init Rate is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
       
        [JsonProperty("IntRate")]
        public decimal INT_RATE { get; set; }


        [Required(ErrorMessage = "Advance installments is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage ="Please use valid advance installments")]
      
        [JsonProperty("AdvInst")]
        public int ADV_INST { get; set; }


        [Required(ErrorMessage = "Insurance is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid insurance")]
     
        [JsonProperty("Insurance")]
        public decimal INSURANCE { get; set; }


        [Required(ErrorMessage = "Installment amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
    
        [JsonProperty("InstVal1")]
        public decimal INST_VAL1 { get; set; }

       
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
       
        [JsonProperty("InstVal2")]
        public decimal INST_VAL2 { get; set; }

        
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
      
        [JsonProperty("InstVal3")]
        public decimal INST_VAL3 { get; set; }

      
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
      
        [JsonProperty("InstVal4")]
        public decimal INST_VAL4 { get; set; }


        [Required(ErrorMessage = "Installment no is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid installment no")]
       
        [JsonProperty("InstDur1")]
        public int INST_DUR1 { get; set; }
        
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid installment no")]
     
        [JsonProperty("InstDur2")]
        public int INST_DUR2 { get; set; }
       
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid installment no")]
       
        [JsonProperty("InstDur3")]
        public int INST_DUR3 { get; set; }
    
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid installment no")]
      
        [JsonProperty("InstDur4")]
        public int INST_DUR4 { get; set; }

        [Required(ErrorMessage = "Interest type is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid interest type")]
      
        [JsonProperty("IntType")]
        public int INT_TYPE { get; set; }
        #endregion
    }
}
