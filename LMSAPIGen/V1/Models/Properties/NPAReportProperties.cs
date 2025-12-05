using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class NPAReportProperties
    {
        [JsonProperty("ProposalId")]
        public string PROPOSAL_ID { get; set; }
        [JsonProperty("BranchId")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("Branch")]
        public string BRANCH { get; set; }
        [JsonProperty("LoanNo")]
        public string LOAN_NO { get; set; }
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("TotInst")]
        public int TOT_INST { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("Principle")]
        public decimal PRINCIPLE { get; set; }
        [JsonProperty("Interest")]
        public decimal INTEREST { get; set; }
        [JsonProperty("AFC")]
        public decimal AFC { get; set; }
        [JsonProperty("OtherCharges")]
        public decimal OTHER_CHARGES { get; set; }
        [JsonProperty("BankCharges")]
        public decimal BANK_CHARGES { get; set; }
        [JsonProperty("Postage")]
        public decimal POSTAGE { get; set; }
        [JsonProperty("Legal")]
        public decimal LEGAL { get; set; }
        [JsonProperty("GrossOS")]
        public decimal GROSS_OS { get; set; }
        [JsonProperty("DueNo")]
        public decimal DUENO { get; set; }
        [JsonProperty("AcruedInt")]
        public decimal ACRUED_INTEREST { get; set; }
        [JsonProperty("AcruedAFC")]
        public decimal ACRUED_AFC { get; set; }
        [JsonProperty("OverDueProcess")]
        public decimal OVERDUE_PROCESS { get; set; }
        [JsonProperty("OverDueReverse")]
        public decimal OVERDUE_REVERSE { get; set; }
        [JsonProperty("ExpiryDate")]
        public DateTime EXPIRY_DATE { get; set; }
        [JsonProperty("EMI")]
        public decimal EMI { get; set; }
        [JsonProperty("CurrentDate")]
        public DateTime CURRENT_DATE { get; set; }
        [JsonProperty("NPADate")]
        public DateTime NPA_DATE { get; set; }
        [JsonProperty("SecurityVal")]
        public decimal SECURITY_VAL { get; set; }
        [JsonProperty("WDV")]
        public decimal WDV { get; set; }
        [JsonProperty("AGE")]
        public int AGE { get; set; }
        [JsonProperty("Classification")]
        public string CLASSIFICATION { get; set; }
        [JsonProperty("ProvisionPer")]
        public decimal PROVISIONPER { get; set; }
        [JsonProperty("Provision")]
        public decimal PROVISION { get; set; }
        [JsonProperty("IncomeDerecog")]
        public decimal INCOME_DERECOG { get; set; }
        [JsonProperty("BSAsset")]
        public decimal BSASSET { get; set; }
    }
}
