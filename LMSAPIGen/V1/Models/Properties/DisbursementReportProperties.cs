using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class DisbursementReportProperties
    {
        [JsonProperty("BranchId")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("Branch")]
        public string BRANCH { get; set; }
        [JsonProperty("ProductType")]
        public string PRODUCT_TYPE { get; set; }
        [JsonProperty("Product")]
        public string PRODUCT { get; set; }
        [JsonProperty("ProductCode")]
        public string PRODUCT_CODE { get; set; }
        [JsonProperty("ProductName")]
        public string PRODUCT_NAME { get; set; }
        [JsonProperty("SchemeName")]
        public string SCHEME_NAME { get; set; }
        [JsonProperty("CustomerId")]
        public string CUSTOMERID { get; set; }
        [JsonProperty("ApplicationID")]
        public string APPLICATION_ID { get; set; }
        [JsonProperty("AccountNo")]
        public string ACCOUNT_NO { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("Purpose")]
        public string PURPOSE { get; set; }
        [JsonProperty("SanctionDate")]
        public DateTime SANCTION_DATE { get; set; }
        [JsonProperty("SanctionAmount")]
        public decimal SANCTION_AMOUNT { get; set; }
        [JsonProperty("DisbStatus")]
        public string DISB_STATUS { get; set; }
        [JsonProperty("CurrCode")]
        public string CURR_CODE { get; set; }
        [JsonProperty("DisbAmount")]
        public decimal DISB_AMOUNT { get; set; }
        [JsonProperty("DisbDate")]
        public DateTime DISB_DATE { get; set; }
        [JsonProperty("LoanPaidAmount")]
        public decimal LOAN_PAID_AMOUNT { get; set; }
        [JsonProperty("VAPAmount")]
        public decimal VAP_AMOUNT { get; set; }
        [JsonProperty("TotDed")]
        public decimal TOT_DED { get; set; }
        [JsonProperty("IntChargeMethod")]
        public string INT_CHARGE { get; set; }
        [JsonProperty("InstallType")]
        public string INSTALL_TYPE { get; set; }
        [JsonProperty("InterestRateType")]
        public string INTEREST_RATE_TYPE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("IRR")]
        public decimal IRR { get; set; }
        [JsonProperty("Tenure")]
        public decimal TENURE { get; set; }
        [JsonProperty("INSTALAMOUNT")]
        public decimal INSTALAMOUNT { get; set; }
        [JsonProperty("ADVEMI")]
        public decimal ADVEMI { get; set; }
        [JsonProperty("SOURCERELMGR")]
        public string SOURCERELMGR { get; set; }
        [JsonProperty("SOURCENAME")]
        public string SOURCENAME { get; set; }
        [JsonProperty("EMIStartDate")]
        public DateTime EMI_Start_Date { get; set; }
        [JsonProperty("PSLFlag")]
        public string PSL_FLAG { get; set; }
        [JsonProperty("FinanceMode")]
        public string FINANCE_MODE { get; set; }
        [JsonProperty("AssetModel")]
        public string ASSET_MODEL { get; set; }
        [JsonProperty("RegNo")]
        public string REG_NO { get; set; }
        [JsonProperty("EngineNo")]
        public string ENGINE_NO { get; set; }
        [JsonProperty("ChassisNo")]
        public string CHASSIS_NO { get; set; }
        [JsonProperty("RepayMode")]
        public string REPAY_MODE { get; set; }
        [JsonProperty("HostBranchCode")]
        public string HOST_BRANCH_CODE { get; set; }
        [JsonProperty("LeadBy")]
        public string LEAD_BY { get; set; }
        [JsonProperty("Charges")]
        public decimal Charges { get; set; }

        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
    }
}
