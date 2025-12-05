using System;
using System.Collections.Generic;
using LMSAPI.V1.Models.Properties;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Request
{
   
    public class CollectionRequest
    {

        #region Declaration
        [Required(ErrorMessage = "Customer ID is required")]
        [StringLength(30, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        [Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Strings.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


        [Required(ErrorMessage = "Collection Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Collection Amount")]
        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }

        [Required(ErrorMessage = "Payment details is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Payment details")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }

        
        [JsonProperty("Flag")]
        public string Flag { get; set; }

        #endregion
    }

   public class CollectionRequestAprGb
    {
        #region Declaration
        [Required(ErrorMessage = "Customer ID is required")]
        [StringLength(30, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        [Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Strings.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


        [Required(ErrorMessage = "Collection Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Collection Amount")]
        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }

        [Required(ErrorMessage = "Payment details is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Payment details")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }


        [JsonProperty("Flag")]
        public string Flag { get; set; }

        public string Approved_by { get; set; }

        #endregion
    }
    public class CollectionRequestGB
    {

        public int FirmId { get; set; }
        public int BranchId { get; set; }
        public string LOAN_ID { get; set; }
        public string ReceiptDate { get; set; }
        public string ReceiptNumber { get; set; }
        public decimal CollectionAmount { get; set; }
        public int InstrumentId { get; set; }
        public string InstrumentReferenceNo { get; set; }
        public string InstrumentDate { get; set; }
        public int StatusId { get; set; }
        public int PaidBy { get; set; }
        public string InstallmentRemarks { get; set; }
        public string InstallmentPurpose { get; set; }
        public int SubaccountNo { get; set; }
        public string PaidRemarks { get; set; }
        public string EnterBy { get; set; }
        public decimal ActualMmr { get; set; }
        public decimal BalanceMmr { get; set; }
        public string value_dt { get; set; }
    }

    public class SettlementRequest
    {

        #region Declaration
        [Required(ErrorMessage = "Customer ID is required")]
        [StringLength(30, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        [Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Strings.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


        [Required(ErrorMessage = "Collection Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Collection Amount")]
        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }

        [Required(ErrorMessage = "Payment details is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Payment details")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }
        [JsonProperty("attachement")]
        public string attachement { get; set; }
        [JsonProperty("ProductId")]
        public int PRODUCT_ID { get; set; }

        #endregion
    }
    public class SettlementSaveRequest1
    {
        public string loan_id { get; set; }
        public string Product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
        public string cust_id { get; set; }
        public string cust_name { get; set; }
        public string value_date { get; set; }
        public string loan_date { get; set; }
        public decimal loan_amount { get; set; }
        public decimal installment_paid { get; set; }
        public decimal total_installment { get; set; }
        public decimal unpaid_installment { get; set; }
        public decimal principal_outstanding { get; set; }
        public decimal interest_on_above { get; set; }
        public decimal balance_on_account { get; set; }
        public decimal overdue_interest { get; set; }
        public decimal other_charges { get; set; }
        public decimal settlement_amount { get; set; }
        public decimal final_amount { get; set; }
        public decimal waiveramount { get; set; }
        public string remarks { get; set; }
        public string reason_id { get; set; }
        [JsonProperty("reason_value_field_name")]
        public string reason_value_field_name { get; set; }
        [JsonProperty("reason_field_name_value")]
        public string reason_field_name_value { get; set; }

        public string enter_by { get; set; }
        [Required(ErrorMessage = "Payment details is required")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }
        [JsonProperty("attachement")]
        public string attachement { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string Legally { get; set; }
        [JsonProperty("SettlementFlag")]
        public string SettlementFlag { get; set; }
        [JsonProperty("AdditionalCharge")]
        public decimal AdditionalCharge { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        public int flag { get; set; }

        public int fore_percent { get; set; }

        public List<WaiverBifuricationProperties> loanDataList;
        public List<loansettleadditionalchargeProperties> loanChargeList;
        //[JsonProperty("attachement_ext")]
        //public string attachement_ext { get; set; }
    }
    public class settlementApprovalgetRequest
    {
        public string loan_id { get; set; }
        public string Product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
       


    }
    public class settlementApprovalRequest
    {
        public string loan_id { get; set; }
        public string Product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
        public string User_id { get; set; }
        public int flag { get; set; }
        public decimal waiveramount { get; set; }
        [JsonProperty("AdditionalCharges")]
        public decimal AdditionalCharges { get; set; }
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }
        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }
        [Required(ErrorMessage = "Customer ID is required")]
        [StringLength(30, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("attachement")]
        public string attachement { get; set; }
    }
    public class settlementApprovalRequest1
    {
        public string loan_id { get; set; }
        public string Product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
        public string User_id { get; set; }
        public int flag { get; set; }
        public decimal waiveramount { get; set; }
        [JsonProperty("AdditionalCharges")]
        public decimal AdditionalCharges { get; set; }
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }
        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }
        [Required(ErrorMessage = "Customer ID is required")]
        [StringLength(30, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("attachement")]
        public string attachement { get; set; }
        public int FORE_CLOSURE_PERCENT { get; set; }
    }

    public class SettlementSaveRequest
    {
        public string loan_id { get; set; }
        public string Product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
        public string cust_id { get; set; }
        public string cust_name { get; set; }
        public string value_date { get; set; }
        public string loan_date { get; set; }
        public decimal loan_amount { get; set; }
        public decimal installment_paid { get; set; }
        public decimal total_installment { get; set; }
        public decimal unpaid_installment { get; set; }
        public decimal principal_outstanding { get; set; }
        public decimal  interest_on_above { get; set; }
        public decimal balance_on_account { get; set; }
        public decimal overdue_interest { get; set; }
        public decimal other_charges { get; set; }
        public decimal settlement_amount { get; set; }
        public decimal final_amount { get; set; }
        public decimal waiveramount { get; set; }
        public string remarks { get; set; }
        public string reason_id { get; set; }
        [JsonProperty("reason_value_field_name")]
        public string reason_value_field_name { get; set; }
        [JsonProperty("reason_field_name_value")]
        public string reason_field_name_value { get; set; }

        public string enter_by { get; set; }
        [Required(ErrorMessage = "Payment details is required")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }
        [JsonProperty("attachement")]
        public string attachement { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string Legally { get; set; }
        [JsonProperty("SettlementFlag")]
        public string SettlementFlag { get; set; }
        [JsonProperty("AdditionalCharge")]
        public decimal AdditionalCharge { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        public int flag { get; set; }

        public List<WaiverBifuricationProperties> loanDataList;
        public List<loansettleadditionalchargeProperties> loanChargeList;
        //[JsonProperty("attachement_ext")]
        //public string attachement_ext { get; set; }
    }

    public class CustomerGetRequest
    {
        #region Declaration


        [Required(ErrorMessage = "Login ID is required")]
        //[StringLength(20, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoginID")]
        public string LOGIN_ID { get; set; }

        #endregion
    }
    public class CollectionListRequest
    {
        public List<CollectionRequest> CollectionRequest { get; set; }
    }
}
