using LMSAPIGen.V1.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class ClosedloandetailProperties
    {
        [JsonProperty("NextInstallment")]
        public decimal NEXT_INSTALLMENT { get; set; }
        [JsonProperty("LateFee")]
        public decimal LATE_FEE { get; set; }
        [JsonProperty("OtherCharges")]
        public decimal OTHER_CHARGES { get; set; }
        [JsonProperty("CurrentDue")]
        public decimal CURRENT_DUE { get; set; }
        [JsonProperty("AmtToBePaid")]
        public decimal AMT_TO_BE_PAID { get; set; }
        [JsonProperty("DueDate")]
        [JsonConverter(typeof(DateFormatConverter), "dd/MM/yyyy")]
        public DateTime DUE_DATE { get; set; }
        [JsonProperty("SettlementValue")]
        public decimal SETTLEMENT_VALUE { get; set; }
        [JsonProperty("OutstandingBalance")]
        public decimal OUTSTANDING_BALANCE { get; set; }
        [JsonProperty("AccInterest")]
        public decimal ACC_INTEREST { get; set; }
        [JsonProperty("InstallmentAmount")]
        public decimal InstallmentAmount { get; set; }
        [JsonProperty("PendingAmount")]
        public decimal PendingAmount { get; set; }
    }
    public class GetClosedLoanTerminationviewerProperties
    {
        [JsonProperty("LoanId")]
        public string LoanId { get; set; }
        [JsonProperty("CustomerName")]
        public string CustomerName { get; set; }
        [JsonProperty("ClosureDate")]
        public string ClosureDate { get; set; }
        [JsonProperty("InterestTillDate")]
        public string InterestTillDate { get; set; }
        [JsonProperty("PenaltyRate")]
        public string PenaltyRate { get; set; }
        [JsonProperty("AdditionalCharges")]
        public string AdditionalCharges { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        [JsonProperty("PartPayment30Days")]
        public string PartPayment30Days { get; set; }
        [JsonProperty("TotalDues")]
        public string TotalDues { get; set; }
        [JsonProperty("PerDayInterest")]
        public string PerDayInterest { get; set; }
        [JsonProperty("WaiveOff")]
        public string WaiveOff { get; set; }
        [JsonProperty("Refunds")]
        public string Refunds { get; set; }
        [JsonProperty("NetClosureAmount")]
        public string NetClosureAmount { get; set; }
        [JsonProperty("ClosureReason")]
        public string ClosureReason { get; set; }
        [JsonProperty("WaiverApprovedBy")]
        public string WaiverApprovedBy { get; set; }
        [JsonProperty("DispatchMode")]
        public string DispatchMode { get; set; }
        [JsonProperty("Remarks")]
        public string Remarks { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        [JsonProperty("Maker")]
        public string Maker { get; set; }
        [JsonProperty("Author")]
        public string Author { get; set; }
        [JsonProperty("BalanceInstallments")]
        public string BalanceInstallments { get; set; }
        [JsonProperty("NextDueDate")]
        public string NextDueDate { get; set; }
        [JsonProperty("IsLegalleMoved")]
        public string Is_legally_moved { get; set; }
        [JsonProperty("IsSettlement")]
        public string Is_settlement { get; set; }
    }
}
