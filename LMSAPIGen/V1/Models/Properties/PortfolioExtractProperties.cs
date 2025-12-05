using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class PortfolioExtractProperties
    {
        [JsonProperty("TenantID")]
        public int Tenant_id { get; set; }
        [JsonProperty("LoanAccountNo")]
        public string loan_account_no { get; set; }
        [JsonProperty("LoanID")]
        public string loan_id { get; set; }
        [JsonProperty("CustomerId")]
        public string customer_id { get; set; }
        [JsonProperty("ProductID")]
        public int product_id { get; set; }
        [JsonProperty("ProductCode")]
        public string product_code { get; set; }
        [JsonProperty("ProductName")]
        public string product_name { get; set; }
        [JsonProperty("ProductDesc")]
        public string product_desc { get; set; }
        [JsonProperty("ProductType")]
        public string product_type { get; set; }
        [JsonProperty("SchemeID")]
        public int scheme_id { get; set; }
        [JsonProperty("SchemeCode")]
        public string scheme_code { get; set; }
        [JsonProperty("SchemeDesc")]
        public string scheme_desc { get; set; }
        [JsonProperty("SchemeName")]
        public string scheme_name { get; set; }
        [JsonProperty("CustomerName")]
        public string customer_name { get; set; }
        [JsonProperty("ApplicationDate")]
        public DateTime application_date { get; set; }
        [JsonProperty("ApprovedDate")]
        public DateTime approved_date { get; set; }
        [JsonProperty("DisbursedDate")]
        public DateTime disbursed_date { get; set; }
        [JsonProperty("LoanBoardingDate")]
        public DateTime Loan_boarding_date { get; set; }
        [JsonProperty("IntStartDate")]
        public DateTime int_start_date { get; set; }
        [JsonProperty("DueDay")]
        public int due_day { get; set; }
        [JsonProperty("MaturityDate")]
        public DateTime Maturity_date { get; set; }
        [JsonProperty("ClsDate")]
        public DateTime cls_dt { get; set; }
        [JsonProperty("ApplicationFormNo")]
        public string application_form_no { get; set; }
        [JsonProperty("AssetCost")]
        public decimal asset_cost { get; set; }
        [JsonProperty("DownPaymentAmt")]
        public decimal down_payment_amount { get; set; }
        [JsonProperty("Ltv")]
        public decimal ltv { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal loan_amount { get; set; }
        [JsonProperty("ReqAmount")]
        public decimal requested_amount { get; set; }
        [JsonProperty("SancAmount")]
        public decimal sanctioned_amount { get; set; }
        [JsonProperty("DisbAmt")]
        public decimal disbused_amount { get; set; }
        [JsonProperty("DisbFlag")]
        public string DISBURSAL_FLAG { get; set; }
        [JsonProperty("DisbStatus")]
        public string DISBURSAL_STATUS { get; set; }
        [JsonProperty("OriginalTenure")]
        public int ORIGINAL_TENURE { get; set; }
        [JsonProperty("CurrentTenure")]
        public int CURRENT_TENURE { get; set; }
        [JsonProperty("BalInst")]
        public int BALANCE_INSTALLMENTS { get; set; }
        [JsonProperty("InstType")]
        public string INSTALLMENT_TYPE { get; set; }
        [JsonProperty("IntRecoveryFrequency")]
        public string INTEREST_RECOVERY_FREQUENCY { get; set; }
        [JsonProperty("PrincRecoveryFrequency")]
        public string PRINCIPAL_RECOVERY_FREQUENCY { get; set; }
        [JsonProperty("NoofInst")]
        public int NUMBER_OF_INSTALLMENTS { get; set; }
        [JsonProperty("RePaymentMode")]
        public string REPAYMENT_MODE { get; set; }
        [JsonProperty("LoanStatus")]
        public string LOAN_STATUS { get; set; }
        [JsonProperty("DaysPastDue")]
        public int DAYS_PAST_DUE { get; set; }
        [JsonProperty("AssetClassification")]
        public string ASSET_CLASSIFICATION { get; set; }
        [JsonProperty("AccountingClassification")]
        public string ACCOUNTING_CLASSIFICATION { get; set; }
        [JsonProperty("LoanPurpose")]
        public string LOAN_PURPOSE { get; set; }
        [JsonProperty("InterestType")]
        public string INTEREST_TYPE { get; set; }
        [JsonProperty("CustIntRate")]
        public decimal CUSTOMER_INTEREST_RATE { get; set; }
        [JsonProperty("EffIntRate")]
        public decimal EFFECTIVE_INTEREST_RATE { get; set; }
        [JsonProperty("AnchorCode")]
        public string ANCHOR_CODE { get; set; }
        [JsonProperty("AnchorRate")]
        public decimal ANCHOR_RATE { get; set; }
        [JsonProperty("FixedVariable")]
        public string FIXED_VARIABLE { get; set; }
        [JsonProperty("NetMarkup")]
        public decimal NET_MARKUP { get; set; }
        [JsonProperty("LatePayIntRate")]
        public decimal LATE_PAYMENT_INTEREST_RATE { get; set; }
        [JsonProperty("AdjAmtDisbursal")]
        public decimal ADJUSTED_AMOUNT_AT_DISBURSAL { get; set; }
        [JsonProperty("AdvInstAmt")]
        public decimal ADVANCE_INSTL_AMOUNT { get; set; }
        [JsonProperty("BilledAdvInstlAmt")]
        public decimal BILLED_ADVINSTL_AMOUNT { get; set; }
        [JsonProperty("BilledPrincAmt")]
        public decimal BILLED_PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("BilledIntAmt")]
        public decimal BILLED_INTEREST_AMOUNT { get; set; }
        [JsonProperty("ReceivedPrincipal")]
        public decimal RECEIVED_PRINCIPAL { get; set; }
        [JsonProperty("ReceivedInterest")]
        public decimal RECEIVED_INTEREST { get; set; }
        [JsonProperty("AccruedIntAmt")]
        public decimal ACCRUED_INTEREST_AMOUNT { get; set; }
        [JsonProperty("InstlRecdAdvAmt")]
        public decimal INSTL_RECD_INADV_AMOUNT { get; set; }
        [JsonProperty("AdjInstlRecdAdvAmt")]
        public decimal ADJ_INSTL_RECD_INADV_AMT { get; set; }
        [JsonProperty("LPIBilledAmt")]
        public decimal LPI_BILLED_AMOUNT { get; set; }
        [JsonProperty("LPIRecvdAmt")]
        public decimal LPI_RECEIVED_AMOUNT { get; set; }
        [JsonProperty("LPFBilledAmt")]
        public decimal LPF_BILLED_AMOUNT { get; set; }
        [JsonProperty("LPFRecvdAmt")]
        public decimal LPF_RECEIVED_AMOUNT { get; set; }
        [JsonProperty("BounceChgBilledAmt")]
        public decimal BOUNCE_CHARGE_BILLED_AMT { get; set; }
        [JsonProperty("BounceChgRecvdAmt")]
        public decimal BOUNCE_CHARGE_RECD_AMT { get; set; }
        [JsonProperty("OthRecChgBilledAmt")]
        public decimal OTH_REC_CHARGES_BILLED_AMT { get; set; }
        [JsonProperty("OthRecChgRecvdAmt")]
        public decimal OTH_REC_CHARGES_RECD_AMT { get; set; }
        [JsonProperty("OutStandingExcessAmt")]
        public decimal OUTSTANDING_EXCESS_AMOUNT { get; set; }
        [JsonProperty("OthPayChgAmt")]
        public decimal OTH_PAYABLE_CHARGE_AMOUNT { get; set; }
        [JsonProperty("PemiBilledAmt")]
        public decimal PEMI_BILLED_AMOUNT { get; set; }
        [JsonProperty("PemiRecvdAmt")]
        public decimal PEMI_RECD_AMOUNT { get; set; }
        [JsonProperty("CapitalizedInt")]      
        public decimal CAPITALIZED_INTEREST { get; set; }
        [JsonProperty("TotalIntAmt")]
        public decimal TOTAL_INTEREST_AMOUNT { get; set; }
        [JsonProperty("PrepaymentAmt")]
        public decimal PREPAYMENT_AMOUNT { get; set; }
        [JsonProperty("TermBalPrincwaiveOff")]
        public decimal TERMINATION_BAL_PRIN_WAIVEOFF { get; set; }
        [JsonProperty("UnAllocatedamt")]
        public decimal UNALLOCATED_AMOUNT { get; set; }
        [JsonProperty("UnBilledPricAmt")]
        public decimal UNBILLED_PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("OverDuePricAmt")]
        public decimal OVERDUE_PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("OverDueIntAmt")]
        public decimal OVERDUE_INTEREST_AMOUNT { get; set; }
        [JsonProperty("BilledInstAmt")]
        public decimal BILLED_INSTALMENT_AMOUNT { get; set; }
        [JsonProperty("OverdueInstAmt")]
        public decimal OVERDUE_INSTALMENT_AMOUNT { get; set; }
        [JsonProperty("AccruedNotRecvdInt")]
        public decimal ACCRUED_NOT_RECD_INT { get; set; }
        [JsonProperty("AccruedNotBilledInt")]
        public decimal ACCRUED_NOT_BILLED_INT { get; set; }
        [JsonProperty("LPIPayable")]
        public decimal LPI_PAYABLE { get; set; }
        [JsonProperty("LPFPayable")]
        public decimal LPF_PAYABLE { get; set; }
        [JsonProperty("UnBilledIntAmt")]
        public decimal UNBILLED_INTEREST_AMOUNT { get; set; }
        [JsonProperty("PricProvAmt")]
        public decimal PRIN_PROV_AMOUNT { get; set; }
        [JsonProperty("IntProvAmt")]
        public decimal INT_PROV_AMOUNT { get; set; }
        [JsonProperty("NoOfOverdueInst")]
        public decimal NUMBER_OF_OVERDUE_INSTL { get; set; }
        [JsonProperty("NoOfInstReturn")]
        public decimal NUMBER_OF_INSTRUMENT_RETURN { get; set; }
        [JsonProperty("ActualClosureAmt")]
        public decimal ACTUAL_CLOSURE_AMOUNT { get; set; }
        [JsonProperty("TotalClosureAmtColl")]
        public decimal TOTAL_CLOSURE_AMOUNT_COLLECTED { get; set; }
        [JsonProperty("TerminTotPrinIntWaiverAmt")]
        public decimal TERMIN_TOT_PRININT_WAIVER_AMT { get; set; }
        [JsonProperty("TerminTotalOthChgWaiverAmt")]
        public decimal TERMIN_TOTAL_OTHCHG_WAIVER_AMT { get; set; }
        [JsonProperty("LastPayDate")]
        public DateTime LAST_PAYMENT_DATE { get; set; }
        [JsonProperty("LastInstBilledDate")]
        public DateTime LAST_INSTALLMENT_BILLED_DATE { get; set; }
        [JsonProperty("NextInstDueDate")]
        public DateTime NEXT_INSTALLMENT_DUE_DATE { get; set; }
        [JsonProperty("Tiered")]
        public string Tiered { get; set; }
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("HostBranchCode")]
        public string HOST_BRANCH_CODE { get; set; }
        [JsonProperty("CurrencyCode")]
        public string CURRENCY_CODE { get; set; }      
    }
}
