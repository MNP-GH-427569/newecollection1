using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanClassCriteriaDtlProperties
    {                   
        [JsonProperty("LoanClassificationID")]
        public int LOAN_CLASSIFICATION_ID { get; set; }
        [JsonProperty("CriteriaTypeID")]
        public int CRITERIA_TYPE_ID { get; set; }
        [JsonProperty("LoanClassEntryCriteria")]
        public int LOAN_CLASS_ENTRY_CRITERIA { get; set; }
        [JsonProperty("CriteriaBasisID")]
        public int CRITERIA_BASIS_ID { get; set; }
        [JsonProperty("IsReinstate")]
        public int IS_REINSTATE { get; set; }
        [JsonProperty("ReinstateValue")]
        public int REINSTATE_VALUE { get; set; }
        [JsonProperty("ReinstateMonitoringDays")]
        public int REINSTATE_MONITORING_DAYS { get; set; }
        [JsonProperty("IsStopBillingAccrual")]
        public int IS_STOP_BILLING_ACCRUAL { get; set; }
        [JsonProperty("InterestSuspension")]
        public int INTEREST_SUSPENSION { get; set; }
        [JsonProperty("StopLatePayIntFee")]
        public int STOP_LATE_PAY_INT_FEE { get; set; }
        [JsonProperty("StopReschdule")]
        public int STOP_RESCHEDULE { get; set; }
        [JsonProperty("StopPresentation")]
        public int STOP_PRESENTATION { get; set; }
        [JsonProperty("FullAmortization")]
        public int FULL_AMORTIZATION { get; set; }
        [JsonProperty("CriteriaType")]
        public string CRITERIA_TYPE { get; set; }
        [JsonProperty("CriteriaBasis")]
        public string CRITERIA_BASIS { get; set; }
        [JsonProperty("LoanClassification")]
        public string LOAN_CLASSIFICATION { get; set; }
    }
}
