using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class DisbursalPaymentDtlProperties
    {
        [JsonProperty("LoanId")]
        public string Loan_ID { get; set; }
        [JsonProperty("ApplicationNo")]
        public string Application_No { get; set; }
        [JsonProperty("LoanAccountNo")]
        public string Loan_Account_No { get; set; }
        [JsonProperty("ApplicantType")]
        public string Applicant_Type { get; set; }
        [JsonProperty("ApplicantName")]
        public string Applicant_Name { get; set; }
        [JsonProperty("Disbursal_date")]
        public string Disbursal_date { get; set; }
        [JsonProperty("DisbursalID")]
        public string Disbursal_ID { get; set; }
        [JsonProperty("PaymentID")]
        public string Payment_ID { get; set; }
        [JsonProperty("EffPaymentDt")]
        public string Eff_PaymentDt { get; set; }
        [JsonProperty("Disbursal_Status")]
        public string Disbursal_Status { get; set; }
        [JsonProperty("DisbursalAmount")]
        public string Disbursal_Amount { get; set; }
        [JsonProperty("AdjustmentAmount")]
        public string Adjustment_Amount { get; set; }
        [JsonProperty("Payment_Amount")]
        public string Payment_Amount { get; set; }
        [JsonProperty("CreditPeriod")]
        public string Credit_Period { get; set; }
        [JsonProperty("PaymentMode")]
        public string Payment_Mode { get; set; }
        [JsonProperty("InFavorof")]
        public string InFavorof { get; set; }
        [JsonProperty("Instrumentdt")]
        public string Instrument_dt { get; set; }

        [JsonProperty("instrumentNo")]
        public string instrument_No { get; set; }
    }
}
