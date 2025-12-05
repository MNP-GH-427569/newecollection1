using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class DisbursementProperties
    {                  
        [JsonProperty("DisbursedDate")]
        public string DISBURSED_DATE { get; set; }           
        [JsonProperty("DisbursedAmount")]
        public decimal DISBURSED_AMOUNT { get; set; }
        [JsonProperty("PaymentDetails")]
        public string PAYMENT_DETAILS { get; set; }   
    }
    public class AccountStatementDtlProperties
    {
        [JsonProperty("AccountName")]
        public string ACCOUNT_NAME { get; set; }
        [JsonProperty("Debit")]
        public decimal DEBIT { get; set; }
        [JsonProperty("Credit")]
        public decimal CREDIT { get; set; }

        [JsonProperty("Balance")]
        public decimal BALANCE { get; set; }
    }
    public class CustomerDataProperties
    {
        [JsonProperty("CustName")]
        public string FIRST_NAME { get; set; }
        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("house_name")]
        public string HOUSE_NAME { get; set; }
        [JsonProperty("address_line_2")]
        public string ADDRESS_LINE_2 { get; set; }
        [JsonProperty("address_line_3")]
        public string ADDRESS_LINE_3 { get; set; }
        [JsonProperty("Address_Line_4")]
        public string ADDRESS_LINE_4 { get; set; }
        [JsonProperty("Pincode")]
        public int PINCODE { get; set; }
        [JsonProperty("MobilePhone")]
        public string MOBILE_PHONE { get; set; }
        [JsonProperty("PrimaryEmail")]
        public String PRIMARY_EMAIL_ID { get; set; }
    }
    public class CollateralProperties
    {
        [JsonProperty("CollateralSubType")]
        public string COLLATERAL_SUB_TYPE { get; set; }
        [JsonProperty("CollateralType")]
        public string COLLATERAL_TYPE { get; set; }
        [JsonProperty("AssetReferenceNo")]
        public string ASSET_REFERENCE_NUMBER { get; set; }
        [JsonProperty("CollateralDetails")]
        public string COLLATERAL_DETAILS { get; set; }
    }
    public class LoanInstDetailsProperties
    {
        [JsonProperty("CurrentOverDue")]
        public decimal CURRENT_OVER_DUE { get; set; }
        [JsonProperty("LateFee")]
        public decimal LATE_FEE { get; set; }
        [JsonProperty("CurrentLPFReceivable")]
        public decimal CURRENT_LPF_RECEIVABLE { get; set; }
        [JsonProperty("IntAccured")]
        public decimal INT_ACCURED { get; set; }
        [JsonProperty("BalancePrincipal")]
        public decimal BALANCE_PRINCIPAL { get; set; }
        [JsonProperty("TotalOutstanding")]
        public decimal TOTAL_OUTSTANDING { get; set; }
    }
    public class LoanDetailsProperties
    {
        [JsonProperty("ApprovedAmount")]
        public decimal APPROVED_AMOUNT { get; set; }
        [JsonProperty("PLRate")]
        public decimal PLRRATE { get; set; }
        [JsonProperty("IntRate")]
        public decimal INT_RATE { get; set; }
        [JsonProperty("IntPaid")]
        public decimal INST_PAID { get; set; }
        [JsonProperty("InstPaidAmt")]
        public decimal INST_PAID_AMT { get; set; }
        [JsonProperty("PendingInst")]
        public decimal PENDING_INST { get; set; }
        [JsonProperty("PendingInstAmt")]
        public decimal PENDING_INST_AMT { get; set; }
    }
    public class LoanDataProperties
    {
        [JsonProperty("CoApplicantName")]
        public string CO_APPLICANT_NAME { get; set; }
        [JsonProperty("Product")]
        public string PRODUCT { get; set; }
        [JsonProperty("Currency")]
        public string CURRENCY { get; set; }
        [JsonProperty("AgreementId")]
        public string AGREEMENT_ID { get; set; }
        [JsonProperty("CustRelationshipID")]
        public string CUST_RELATIONSHIP_ID { get; set; }
        [JsonProperty("InstAmount")]
        public decimal INST_AMOUNT { get; set; }
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }
        [JsonProperty("InstStartDate")]
        public string INST_START_DATE { get; set; }
        [JsonProperty("InstEndDate")]
        public string INST_END_DATE { get; set; }
        [JsonProperty("LoanStatus")]
        public string LOAN_STATUS { get; set; }
        [JsonProperty("Branch")]
        public string BRANCH { get; set; }
        [JsonProperty("RepayFrequency")]
        public string REPAY_FREQUENCY { get; set; }
        [JsonProperty("InstPlan")]
        public string INST_PLAN { get; set; }
        [JsonProperty("AdvInst")]
        public int ADV_INST { get; set; }
        [JsonProperty("DisbursalStatus")]
        public string DISBURSAL_STATUS { get; set; }
        [JsonProperty("DisbursalPayStatus")]
        public string DISBURSAL_PAY_STATUS { get; set; }
    }
}
