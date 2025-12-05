using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class AccrualReportProperties
    {
        [JsonProperty("LoanNo")]
        public string LOAN_NO { get; set; }
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }
        [JsonProperty("LoanAmt")]
        public decimal LOAN_AMT { get; set; }
        [JsonProperty("TotalInst")]
        public int TOTAL_INST { get; set; }
        [JsonProperty("LoanBal")]
        public decimal LOAN_BAL { get; set; }
        [JsonProperty("DebtBal")]
        public decimal DEBT_BAL { get; set; }
        [JsonProperty("DueNo")]
        public int DUE_NO { get; set; }
        [JsonProperty("Acrued")]
        public decimal ACRUED { get; set; }
        [JsonProperty("OverDue")]
        public decimal OVER_DUE { get; set; }
        [JsonProperty("LoanDt")]
        public DateTime LOAN_DT { get; set; }
        [JsonProperty("PhoneNo")]
        public string PHONE_NO { get; set; }
        [JsonProperty("Branch")]
        public int BRANCH { get; set; }
        [JsonProperty("PrincipleDue")]
        public decimal PRINCIPLE_DUE { get; set; }
        [JsonProperty("InterestDue")]
        public decimal INTEREST_DUE { get; set; }
        [JsonProperty("ChargesDue")]
        public decimal CHARGES_DUE { get; set; }
        [JsonProperty("RealisactionPending")]
        public int REALIZATION_PENDING { get; set; }
     
      
       
       
      
       
       
    }
}
