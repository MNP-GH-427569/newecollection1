using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class TerminationProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }

        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("Classification")]
        public string CLASSIFICATION { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("ApplicationID")]
        public string APPLICATION_ID { get; set; }
        [JsonProperty("productName")]
        public string product_Name { get; set; }
        [JsonProperty("Maker")]
        public string enter_by { get; set; }
        [JsonProperty("MakerDt")]
        public string entered_date { get; set; }
        [JsonProperty("Status")]
        public string Status { get; set; }
        [JsonProperty("TransType")]
        public string TransType { get; set; }
        [JsonProperty("RequestChannel")]
        public string RequestChannel { get; set; }
        [JsonProperty("RequestTxnType")]
        public string RequestTxnType { get; set; }
        [JsonProperty("Auther")]
        public string approved_by { get; set; }
        [JsonProperty("ApprovedDt")]
        public string ApprovedDt { get; set; }
    }
    public class TerminationDtlProperties
    {
        [JsonProperty("CustName")]
        public string custname { get; set; }
        [JsonProperty("LoanAmt")]
        public decimal loanAmt { get; set; }
        [JsonProperty("AccountingStage")]
        public string accountingStage { get; set; }
        [JsonProperty("NextDueDt")]
        public DateTime nextDueDt { get; set; }
        [JsonProperty("UnpaidInstall")]
        public int unpaidinst { get; set; }
        [JsonProperty("Unrealized")]
        public decimal unrealized { get; set; }
        [JsonProperty("ClosureDt")]
        public DateTime closureDt { get; set; }
        [JsonProperty("InsterestTill")]
        public DateTime interestTill { get; set; }
        [JsonProperty("PenaltyRate")]
        public decimal penaltyRate { get; set; }
        [JsonProperty("OtherCharge")]
        public decimal otherCharge { get; set; }
        [JsonProperty("PartPrePayment")]
        public decimal partprepayment { get; set; }
        [JsonProperty("TotalDue")]
        public decimal totalDue { get; set; }
        [JsonProperty("PerDayInterest")]
        public decimal perdayInterest { get; set; }
        [JsonProperty("WaiveOff")]
        public decimal waiveoff { get; set; }
        [JsonProperty("Refund")]
        public decimal refund { get; set; }
        [JsonProperty("NetClosureAmt")]
        public decimal netClosureAmt { get; set; }
        [JsonProperty("ClosureReason")]
        public string closureReason { get; set; }
        [JsonProperty("PaybaleAdjustments")]
        public decimal payableAdjustments { get; set; }
        [JsonProperty("DispatchMode")]
        public string dispatchMode { get; set; }
        [JsonProperty("Remarks")]
        public string remarks { get; set; }
        [JsonProperty("Maker")]
        public string maker { get; set; }
        [JsonProperty("Auther")]
        public string auther { get; set; }
        [JsonProperty("MakerDt")]
        public string makerDt { get; set; }

        [JsonProperty("AutherDt")]
        public string autherDt { get; set; }
    }
}
