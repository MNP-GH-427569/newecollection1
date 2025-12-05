using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Request
{
    public class CAMReportRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }


        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }
    }
    public class CAMReportRequest1
    {
       
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }
   
        [JsonProperty("ProductID")]
        public string Product_ID { get; set; }
       
        [JsonProperty("ApplicationID")]
        public string APPLICATION_ID { get; set; }
    }
    public class LoanTrackDtlRequest
    {
        [Required(ErrorMessage = "Product id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = "Customer id is required")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        public List<LoanTrackDetailRequest> LoantrackDtl { get; set; }

        [Required(ErrorMessage = "Function id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid function id")]
        [JsonProperty("FunctionID")]
        public int FunctionID { get; set; }

        [Required(ErrorMessage = "Firmid Required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid firm id")]
        [JsonProperty("FirmID")]
        public int firmid { get; set; }
    }
    public class LoanTrackDetailRequest
    {
        [Required(ErrorMessage = "AccountNo is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid accountno")]
        [JsonProperty("AccountNo")]
        public string ACCOUNT_NO { get; set; }

        [Required(ErrorMessage = "Applicant name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.nameFormat, ErrorMessage = "Please use valid applicant name")]
        [JsonProperty("ApplicantName")]
        public string APPLICANT_NAME { get; set; }

        [Required(ErrorMessage = "Bank name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid bank name")]
        [JsonProperty("BankName")]
        public string BANK_NAME { get; set; }


        [Required(ErrorMessage = "LoanAmount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("LoanAmount")]
        public decimal Loan_Amount { get; set; }

        [Required(ErrorMessage = "Product is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Product")]
        [JsonProperty("Product")]
        public string PRODUCT { get; set; }

        [Required(ErrorMessage = "Tenure is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("Tenure")]
        public decimal Tenure { get; set; }

        [Required(ErrorMessage = "EMI is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("EMI")]
        public decimal EMI { get; set; }

        [Required(ErrorMessage = "Loan Start Date is required")]
        [DataType(DataType.Date, ErrorMessage = "Please use valid loan start date"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("LoanStartDt")]
        public DateTime LOAN_DT { get; set; }

        [Required(ErrorMessage = "Balance is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("Balance")]
        public decimal Balance { get; set; }

        [Required(ErrorMessage = "EmiPaid is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("EMIPaid")]
        public decimal EMI_PAID { get; set; }


        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid bounce details")]
        [JsonProperty("BounceDetails")]
        public string BOUNCE_DETAILS { get; set; }
    }
    public class NetWorthDtlRequest
    {
        [Required(ErrorMessage = "Product id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [JsonProperty("Remarks")]
        public string REMARKS { get; set; }
        public List<NetWorthDetailRequest> NetWorthDtl { get; set; }

        [Required(ErrorMessage = "Function id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid function id")]
        [JsonProperty("FunctionID")]
        public int FunctionID { get; set; }

        [Required(ErrorMessage = "Firmid Required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid firm id")]
        [JsonProperty("FirmID")]
        public int firmid { get; set; }

    }
    public class NetWorthDetailRequest
    {
        [Required(ErrorMessage = "Customer id is required")]
       // [RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }

        [Required(ErrorMessage = "Particular id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid particular id")]
        [JsonProperty("ParticularID")]
        public int PARTICULAR_ID { get; set; }

        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.nameFormat, ErrorMessage = "Please use valid applicant name")]
        [JsonProperty("Others")]
        public string OTHERS { get; set; }

        [JsonProperty("Type")]
        public string TYPE { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("Amount")]
        public decimal Amount { get; set; }
    }
    public class ITRDtlRequest
    {
        [Required(ErrorMessage = "Product id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = "Customer id is required")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }

        [JsonProperty("AY")]
        public string AY { get; set; }

        [DataType(DataType.Date, ErrorMessage = "Please use valid itr filing date"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("ITRFilingDt")]
        public DateTime ITRFILING_DT { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TotIncome")]
        public decimal TotalIncome { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TaxSavings")]
        public decimal TaxSavings { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TaxTotalInc")]
        public decimal TaxTotalInc { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TaxAdvance")]
        public decimal TaxAdvance { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TDS")]
        public decimal TDS { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("Challan")]
        public decimal Challan { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("GrossRevenue")]
        public decimal Gross { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("NetProfit")]
        public decimal NetProfit { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        public List<ITRIncomeDtl> ITRIncDtl { get; set; }

    }
    public class ITRIncomeDtl
    {
        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = "Income id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid income id")]
        [JsonProperty("IncomeID")]
        public int INCOME_ID { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("IncomeAmount")]
        public decimal INCOME_AMOUNT { get; set; }


    }
    public class LegalDtlRequest
    {
        [Required(ErrorMessage = "Product id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = "Customer id is required")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }

        [JsonProperty("OpinionBy")]
        public string OpinionBy { get; set; }

        [JsonProperty("CompliedBy")]
        public string CompliedBy { get; set; }

        [JsonProperty("Deviation")]
        public string Deviation { get; set; }

        [JsonProperty("DeviationReason")]
        [RegularExpression(Constants.Strings.nameFormat, ErrorMessage = "Please use valid deviation reason")]
        public string DeviationReason { get; set; }

        [JsonProperty("Remarks")]
        public string Remarks { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }


    }
    public class CollSecDtlRequest
    {
        [Required(ErrorMessage = "Product id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = "Customer id is required")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }

        [JsonProperty("PropAddr")]
        public string PropAddr { get; set; }

        [JsonProperty("PropType")]
        public string PropType { get; set; }

        [JsonProperty("Extent")]
        public string Extent { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("DistressVal")]
        public decimal DistressVal { get; set; }

        [JsonProperty("PropOwner")]
        public string PropOwner { get; set; }

        [Required(ErrorMessage = "Relation id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("RelationID")]
        public int RELATION_ID { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("LTV")]
        public decimal LTV { get; set; }

        [JsonProperty("Remarks")]
        public string Remarks { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        public int status_id { get; set; }


    }
    public class BusiProfileDtlRequest
    {
        [Required(ErrorMessage = "Product id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        public List<BusiProfileDtlDataRequest> BusiProfileDtlList { get; set; }

        [Required(ErrorMessage = "Function id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid function id")]
        [JsonProperty("FunctionID")]
        public int FunctionID { get; set; }

        [Required(ErrorMessage = "Firmid Required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid firm id")]
        [JsonProperty("FirmID")]
        public int firmid { get; set; }

    }
    public class BusiProfileDtlDataRequest
    {
        [Required(ErrorMessage = "Customer id is required")]
       // [RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }

        [JsonProperty("BUSINESSNAME")]
        public string BUSINESS_NAME { get; set; }

        [JsonProperty("OWNERSTATUS")]
        public string OWNER_STATUS { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("SharePer")]
        public decimal SHARE_PER { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("AvgSales")]
        public decimal AVG_SALES { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("Margin")]
        public decimal MARGIN { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("StockVal")]
        public decimal STOCK_VAL { get; set; }

        [JsonProperty("PurFrom")]
        public string PUR_FROM { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("PurFreq")]
        public decimal PUR_FREQ { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid no of employees")]
        [JsonProperty("NoOfEmp")]
        public int NOOF_EMP { get; set; }

        [JsonProperty("ClientDtl")]
        public string CLIENT_DTL { get; set; }

        [JsonProperty("Remarks")]
        public string Remarks { get; set; }

        [JsonProperty("CustType")]
        public string CUST_TYPE { get; set; }
    }
    public class FinancialDtlRequest
    {
        [Required(ErrorMessage = "Product id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = "Customer id is required")]
       // [RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TotalTurnOverGST")]
        public decimal TOTAL_TURN_GST { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TotalTurnOverOthers")]
        public decimal TOTAL_TURN_OTHERS { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("AvgTurnOverGST")]
        public decimal AVG_TURN_GST { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("AvgTurnOverOthers")]
        public decimal AVG_TURN_OTHERS { get; set; }

        [JsonProperty("Remarks")]
        public string Remarks { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        public List<FinancialDtlDataRequest> FinDtlList { get; set; }


    }
    public class FinancialDtlDataRequest
    {
        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [JsonProperty("Month")]
        public string Month { get; set; }

        [JsonProperty("Year")]
        public string Year { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TurnOverGST")]
        public decimal TURN_GST { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("TurnOverOthers")]
        public decimal TURN_OTHERS { get; set; }
    }
    public class CollateralSecurity
    {
        //[Required(ErrorMessage = "Product id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public string PRODUCT_ID { get; set; }

        //[Required(ErrorMessage = "Application id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public string APPLICATION_ID { get; set; }

        //[Required(ErrorMessage = "Status id is required")]

        [JsonProperty("StatusID")]
        public string status_id { get; set; }
    }
    public class LoanTrackDetail
    {
        //[Required(ErrorMessage = "Product id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public string PRODUCT_ID { get; set; }

        //[Required(ErrorMessage = "Application id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public string APPLICATION_ID { get; set; }
    }
    public class CustomerProfileDtlRequest
    {
        [Required(ErrorMessage = "Product id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Application id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid application id")]
        [JsonProperty("ApplicationID")]
        public int APPLICATION_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        public List<CustomerProfileDtlDataRequest> CustProfileDtlList { get; set; }

        [Required(ErrorMessage = "Function id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid function id")]
        [JsonProperty("FunctionID")]
        public int FunctionID { get; set; }

        [Required(ErrorMessage = "Firmid Required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid firm id")]
        [JsonProperty("FirmID")]
        public int firmid { get; set; }

    }
    public class CustomerProfileDtlDataRequest
    {
        [Required(ErrorMessage = "Customer Name is required")]
        [JsonProperty("CUSTOMERNAME")]
        public string CUSTOMER_NAME { get; set; }

        [DataType(DataType.Date, ErrorMessage = "Please use valid DOB"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("DOB")]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [JsonProperty("ADDRESS")]
        public string ADDRESS { get; set; }

        [JsonProperty("POSTOFFICE")]
        public string POSTOFFICE { get; set; }

        [JsonProperty("RESYRS")]
        public int RESYRS { get; set; }

        [JsonProperty("OWNERSTATUS")]
        public string OWNER_STATUS { get; set; }

        [JsonProperty("LOCALITY")]
        public string LOCALITY { get; set; }

        [JsonProperty("LANDMARK")]
        public string LANDMARK { get; set; }

        [JsonProperty("GLStatus")]
        public int GLSTATUS { get; set; }

        [JsonProperty("GLCustomerID")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string GLCustomerID { get; set; }

        [JsonProperty("NATUREOFBUS")]
        public string NATUREOFBUS { get; set; }

        [JsonProperty("NOOFYRSCURRBUS")]
        public int NOOFYRSCURRBUS { get; set; }

        [JsonProperty("TOTEXP")]
        public int TOTEXP { get; set; }

        [JsonProperty("QUALIFICATION")]
        public string QUALIFICATION { get; set; }

        [JsonProperty("MARITAL")]
        public int MARITAL { get; set; }

        [JsonProperty("NOOFEARNMEMB")]
        public int NOOFEARNMEMB { get; set; }

        [JsonProperty("NOOFDEP")]
        public int NOOFDEP { get; set; }

        [JsonProperty("PHONE")]
        public string PHONE { get; set; }

        [Required(ErrorMessage = "Customer id is required")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerId { get; set; }

        [JsonProperty("CustType")]
        public string CUST_TYPE { get; set; }

    }
}
