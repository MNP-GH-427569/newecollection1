using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanOutstandingProperties
    {       
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }
        [JsonProperty("LoanAmt")]
        public decimal LOAN_AMT { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("LoanBalance")]
        public decimal LOAN_BALANCE { get; set; }
        [JsonProperty("DebtorsBalance")]
        public decimal DEBTORS_BALANCE { get; set; }
        [JsonProperty("DueNo")]
        public int DUE_NO { get; set; }
        [JsonProperty("AdvanceAmt")]
        public decimal ADVANCE_AMT { get; set; }
        [JsonProperty("AmountPendingClearance")]
        public decimal AMOUNTPENDING_CLEARANCE { get; set; }
        [JsonProperty("ChargesPending")]
        public decimal CHARGES_PENDING { get; set; }
        [JsonProperty("ChargeReceived")]
        public decimal CHARGE_RECEIVED { get; set; }
        [JsonProperty("LateFeePending")]
        public decimal LATEFEE_PENDING { get; set; }
        [JsonProperty("LateFeeReceived")]
        public decimal LATEFEE_RECEIVED { get; set; }
        [JsonProperty("NoOfBounces")]
        public int NOOF_BOUNCES { get; set; }
        [JsonProperty("BounceChargePending")]
        public decimal BOUNCECHARGE_PENDING { get; set; }
        [JsonProperty("BounceChargeReceived")]
        public decimal BOUNCECHARGE_RECEIVED { get; set; }
        [JsonProperty("LoanClassification")]
        public string LOAN_CLASSIFICATION { get; set; }
        [JsonProperty("PreClosureCharges")]
        public decimal PRE_CLOSURE_CHARGES { get; set; }
        [JsonProperty("SettlementValue")]
        public decimal SETTLEMENT_VALUE { get; set; }
        [JsonProperty("SettlementStatus")]
        public int SETTLEMENT_STATUS { get; set; }
    }

}
