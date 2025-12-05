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
    public class LoanClassCriteriaDtlRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanClassification)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.LoanClassification)]
      
        [JsonProperty("LoanClassificationID")]
        public int LOAN_CLASSIFICATION_ID { get; set; }

        [Required(ErrorMessage = "Criteria type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid criteria type")]
     
        [JsonProperty("CriteriaType")]
        public int CRITERIA_TYPE { get; set; }

        [Required(ErrorMessage = "Loan classification entry criteria is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid loan classification entry criteria")]
      
        [JsonProperty("LoanClassEntryCriteria")]
        public int LOAN_CLASS_ENTRY_CRITERIA { get; set; }

        [Required(ErrorMessage = "Criteria basis is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid criteria basis")]
      
        [JsonProperty("CriteriaBasis")]
        public int CRITERIA_BASIS { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid reinstate")]
        
        [JsonProperty("IsReinstate")]
        public int IS_REINSTATE { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid reinstate value")]
       
        [JsonProperty("ReinstateValue")]
        public int REINSTATE_VALUE { get; set; }

        
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid reinstate monitoring days")]
       
        [JsonProperty("ReinstateMonitoringDays")]
        public int REINSTATE_MONITORING_DAYS { get; set; }

        
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid stop billing and accrual")]
      
        [JsonProperty("IsStopBillingAccrual")]
        public int IS_STOP_BILLING_ACCRUAL { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid interest suspension")]
       
        [JsonProperty("InterestSuspension")]
        public int INTEREST_SUSPENSION { get; set; }

        
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid stop late payment interest and fee")]
      
        [JsonProperty("StopLatePayIntFee")]
        public int STOP_LATE_PAY_INT_FEE { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid stop reschedule")]
      
        [JsonProperty("StopReschdule")]
        public int STOP_RESCHEDULE { get; set; }

      
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid stop presentation")]
        
        [JsonProperty("StopPresentation")]
        public int STOP_PRESENTATION { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid full amortization")]
      
        [JsonProperty("FullAmortization")]
        public int FULL_AMORTIZATION { get; set; }

    }
}
