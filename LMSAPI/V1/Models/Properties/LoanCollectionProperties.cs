using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Utilities;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class LoanCollectionProperties
    {
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("ReceiptDate")]
        public DateTime RECEIPT_DATE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("CollAmt")]
        public decimal COLLECTION_AMOUNT { get; set; }
        [JsonProperty("CollectedBy")]
        public string COLLECTED_BY { get; set; }
        [JsonProperty("CurrentDue")]
        public decimal CURRENT_DUE { get; set; }
    }
    public class LoanStateCollProperties
    {
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }
        [JsonProperty("StateName")]
        public string STATE_NAME { get; set; }
        [JsonProperty("LoanCount")]
        public int LOAN_COUNT { get; set; }
        [JsonProperty("CollAmt")]
        public decimal COLL_AMT { get; set; }
    }
    public class LoanBranchCollProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("LoanCount")]
        public int LOAN_COUNT { get; set; }
        [JsonProperty("CollAmt")]
        public decimal COLL_AMT { get; set; }
    }
    public class LoandataProperties
    {
        [JsonProperty("TotalOtherCharges")]
        public decimal TOTAL_OTHER_CHARGES { get; set; }
        [JsonProperty("TotalOverDue")]
        public decimal TOTAL_OVERDUE { get; set; }
        [JsonProperty("TotalInterest")]
        public decimal TOTAL_INTEREST { get; set; }
        [JsonProperty("TotalPrinciple")]
        public decimal TOTAL_PRINCIPLE { get; set; }
        [JsonProperty("TotalPayable")]
        public decimal TOTAL_PAYABLE { get; set; }
        [JsonProperty("TotalOutstanding")]
        public decimal TOTAL_OUTSTANDING { get; set; }
        [JsonProperty("SettlementValue")]
        public decimal SETTLEMENT_VALUE { get; set; }
        [JsonProperty("waiveramt")]
        public decimal waiver_amount { get; set; }

        [JsonProperty("Forclosureamount")]
        public decimal Forclosureamount { get; set; }
        [JsonProperty("LateFee")]
        public decimal LateFee { get; set; }

        [JsonProperty("Total")]
        public decimal Total { get; set; }
        [JsonProperty("asset_sale_price")]
        public decimal asset_sale_price {get;set;}

        [JsonProperty("linkedloanid")]
        public string linkedloanid { get; set; }
    }
    public class LoandetailsProperties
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
    }
    public class InstallmentDtlProperties
    {
        [JsonProperty("mxinst")]
        public decimal mx_inst { get; set; }

        [JsonProperty("mxTenure")]
        public decimal mx_Tenure { get; set; }

        [JsonProperty("balance")]
        public decimal Balance { get; set; }
    }
    public class ForeclosurePropoerties
    {
        [JsonProperty("FuturePrincipleDue")]
        public decimal future_principle_due { get; set; }
        [JsonProperty("PrincipleDueEmi")]
        public decimal principle_due_on_emi { get; set; }
      
        [JsonProperty("InterestDuePeriod")]
        public decimal intrest_due_gap_period { get; set; }
        [JsonProperty("ChargePaid")]
        public decimal charges_paid { get; set; }
        [JsonProperty("ChargeDue")]
        public decimal charge_due { get; set; }
        [JsonProperty("ForcloserCharge")]
        public decimal forcloser_charges { get; set; }
        [JsonProperty("UnrealizedReceipt")]
        public decimal unrealized_receipts { get; set; }



        [JsonProperty("LatePaymentFeeCharge")]
        public decimal latePaymentFeeCharge { get; set; }
        [JsonProperty("LatepaymentInterestCharge")]
        public decimal latepaymentinterestcharge { get; set; }
        [JsonProperty("ChequeCharge")]
        public decimal chequecharge { get; set; }
        [JsonProperty("OtherCharge")]
        public decimal othercharge { get; set; }
        [JsonProperty("PendingInstallment")]
        public decimal pendinginstallment { get; set; }
        [JsonProperty("Refund")]
        public decimal refund { get; set; }
        [JsonProperty("WavierAmt")]
        public decimal wavieramt { get; set; }
        [JsonProperty("TotalReceivable")]
        public decimal totalreceivable { get; set; }

        [JsonProperty("PerdayIntrst")]
        public decimal perdayintrst { get; set; }
        [JsonProperty("InterestChargeTill")]
        public decimal IntrstTill { get; set; }

        [JsonProperty("TotalOutstanding")]
        public decimal TotalOutstanding { get; set; }
        [JsonProperty("ForeClosureChargePercentage")]
        public string Foreclosurechargepercentage { get; set; }

    }
    public class InterestCertificateProperties
    {
        public decimal principal { get; set; }
        public decimal interest { get; set; }
        public string interestOnlyInstallment { get; set; }
        public decimal propertyValue { get; set; }
        public string fromyr { get; set; }
        public string toyr { get; set; }
        public int typeflag { get; set; }
        public string principalAmt { get; set; }
        public string interestAmt { get; set; }
        public string valueAmt { get; set; }
        public string productName { get; set; }

        public string coapplicant { get; set; }
    }

}
