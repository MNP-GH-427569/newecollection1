using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class LoandetailsReportProperties
    {
        [JsonProperty("Scheme")]
        public string SCHEME { get; set; }
        [JsonProperty("Product_id")]
        public int product_id { get; set; }
        [JsonProperty("Product")]
        public string PRODUCT { get; set; }
        [JsonProperty("Branch")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("Branch_Id")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CIFNo")]
        public string CIF_No { get; set; }

        [JsonProperty("Customername")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanAccount")]
        public string loan_account { get; set; }
        [JsonProperty("loanBookingdt")]
        public string loan_date { get; set; }
        [JsonProperty("accountClassification")]
        public string account_classification { get; set; }
        [JsonProperty("assetClassification")]
        public string asset_classification { get; set; }
        [JsonProperty("closureDate")]
        public string closure_date { get; set; }
        [JsonProperty("loanStatus")]
        public string LOAN_STATUS { get; set; }
        [JsonProperty("DPD")]
        public string DPD { get; set; }
        [JsonProperty("disbursedLoanAmt")]
        public decimal DISBURSED_AMOUNT { get; set; }
        [JsonProperty("futureInterest")]
        public decimal future_interest { get; set; }
        [JsonProperty("interestRate")]
        public decimal interest_rate { get; set; }
        [JsonProperty("interestRateType")]
        public string interest_rate_type { get; set; }
        [JsonProperty("interestStartDt")]
        public string interest_start_dt { get; set; }
        [JsonProperty("repayment")]
        public string repayment { get; set; }

        [JsonProperty("restructure")]
        public string restructure { get; set; }
        [JsonProperty("sanctionDt")]
        public string DISBURSED_DATE { get; set; }
        [JsonProperty("sanction_loan")]
        public decimal sanction_loan { get; set; }
        [JsonProperty("tenure")]
        public int tenure { get; set; }
        [JsonProperty("vapid")]
        public int vap_id { get; set; }
    }
    public class settleProperties
    {
        [JsonProperty("Msg")]
        public string Msg { get; set; }


        [JsonProperty("StatusId")]
        public int StatusId { get; set; }
    }
    public class DealerLoanDataProperties
    {

        [JsonProperty("DealerId")]
        public string DEALER_ID { get; set; }
        [JsonProperty("DealerName")]
        public string DEALER_NAME { get; set; }
        [JsonProperty("DisbursalDt")]
        public string disbursal_date { get; set; }
        [JsonProperty("LoanNo")]
        public string loan_no { get; set; }
        [JsonProperty("CustomerName")]
        public string customer_name { get; set; }
        [JsonProperty("disbursalAmount")]
        public string disbursal_amount { get; set; }
        [JsonProperty("paidAmount")]
        public string paid_amount { get; set; }
        [JsonProperty("paidDate")]
        public string paid_date { get; set; }
        [JsonProperty("BranchId")]
        public string BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_Name { get; set; }
    }
}
