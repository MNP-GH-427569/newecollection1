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
    public class SchemeRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }


        [Required(ErrorMessage = "Scheme code is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid scheme code")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [JsonProperty("SchemeCode")]
        public string SCHEME_CODE { get; set; }

        [Required(ErrorMessage = "Scheme name is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Scheme name")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [JsonProperty("SchemeName")]
        public string SCHEME_NAME { get; set; }

        [Required(ErrorMessage = "Scheme description is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Scheme description")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [JsonProperty("SchemeDesc")]
        public string SCHEME_DESC { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [JsonProperty("StartDate")]
        [DataType(DataType.Date, ErrorMessage = "Please use valid start date"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? START_DATE { get; set; }


        //[Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("EndDate")]
        public DateTime? END_DATE { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid minimum no of guarantors")]
        [JsonProperty("MinNoofGuarantors")]
        public int MIN_NO_OF_GUARANTORS { get; set; }


        [Required(ErrorMessage = "Min Interest % is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("MinIntPer")]
        public decimal MIN_INT_PER { get; set; }


        [Required(ErrorMessage = "Max Interest % is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("MaxIntPer")]
        public decimal MAX_INT_PER { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid minimum CIRR")]
        [JsonProperty("MinCIRR")]
        public decimal MIN_CIRR { get; set; }



        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid maximum CIRR")]
        [JsonProperty("MaxCIRR")]
        public decimal MAX_CIRR { get; set; }


        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid minimum IRR")]
        [JsonProperty("MinIRR")]
        public decimal MIN_IRR { get; set; }


    
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid maximum IRR")]
        [JsonProperty("MaxIRR")]
        public decimal MAX_IRR { get; set; }


        [Required(ErrorMessage = "Gender is required")]
        [RegularExpression(Constants.Strings.genderFormat, ErrorMessage = "Please use valid gender")]
        [JsonProperty("Gender")]
        public string GENDER { get; set; }

        [Required(ErrorMessage = "Interest collection method is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid interest collection method ")]
        [JsonProperty("IntCollMethod")]
        public int INTEREST_COLLECTION_METHOD { get; set; }

     

        [Required(ErrorMessage = "Scheme loan type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 3, ErrorMessage = "Please use valid scheme loan type ")]
        [JsonProperty("SchemeLoanType")]
        public int SCHEME_LOAN_TYPE { get; set; }

        [Required(ErrorMessage = "Income proof applicable or not is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid income proof applicable or not ")]
        [JsonProperty("WithoutIncomeProof")]
        public int WITHOUT_INCOME_PROOF { get; set; }

        [Required(ErrorMessage = "Co Applicant allowed is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid co applicant is allowed or not ")]
        [JsonProperty("IsCoApplicantAllowed")]
        public int IS_COAPPLICANT_ALLOWED { get; set; }

        [Required(ErrorMessage = "TDS applicable is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid TDS applicable or not ")]
        [JsonProperty("IsTDSApplicable")]
        public int IS_TDS_APPLICABLE { get; set; }

        [Required(ErrorMessage = "Loan splitable or not is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid loan splittable or not ")]
        [JsonProperty("IS_LOAN_SPLITABLE")]
        public int IS_LOAN_SPLITABLE { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("LoanSplitPer1")]
        public decimal LOAN_SPLIT_PER1 { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("LoanSplitPer2")]
        public decimal LOAN_SPLIT_PER2 { get; set; }


        [Required(ErrorMessage = "Credit shield charge compulsory or not is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid Credit shield charge compulsory or not")]
        [JsonProperty("IsCreditShieldCharge")]
        public int IS_CREDIT_SHIELD_CHARGE { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]

        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid scheme id")]

        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }

        [Required(ErrorMessage = "Scheme type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid scheme type")]
        [JsonProperty("SchemeType")]
        public int SCHEME_TYPE { get; set; }

        [Required(ErrorMessage = "Type of scheme is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid type of scheme")]
        [JsonProperty("TypeOfScheme")]
        public int TYPE_OF_SCHEME { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("EligiblePer")]
        public decimal ELIGIBLE_PER { get; set; }

        [Required(ErrorMessage = "Please enter branch details")]
        public List<SchemeBranchDetailsRequest> SCHEME_BRANCH_DETAILS { get; set; }
       
        public List<SchemeChargeRequest> SCHEME_CHARGE_DETAILS { get; set; }

        [Required(ErrorMessage = "Please enter asset category details")]
        public List<SchemeAsstCatRequest> SCHEME_ASSET_CAT_DETAILS { get; set; }

        public List<SchemeRestAssetCategoryRequest> SCHEME_REST_ASSET_CAT_DETAILS { get; set; }

        [Required(ErrorMessage = "Please enter employer details")]
        public List<SchemeEmployerRequest> SCHEME_EMPLOYER_DETAILS { get; set; }

       
        public List<SchemePolicyDetailsRequest> SCHEME_POLICY_DETAILS { get; set; }

       
        public List<SchemeOverdueDetailsRequest> SCHEME_OVERDUE_DETAILS { get; set; }

        public List<SchemeChqBounceDtlRequest> SCHEME_CHQ_BOUNCE_CHG_DETAILS { get; set; }

        public List<SchemePreClosureRequest> SCHEME_PRECLOSURE_DETAILS { get; set; }

        public List<SchemePrePartPaymentRequest> SCHEME_PRE_PART_PAYMENT_DETAILS { get; set; }

        public List<SchemeVerficationTypeRequest> SCHEME_VERIFICATION_DETAILS { get; set; }

        [Required(ErrorMessage = "Please enter employment details")]
        public List<SchemeEmployementDetailsRequest> SCHEME_EMPLOYMENT_DETAILS { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }


        [JsonProperty("Is_Guarantor")]
        public int Is_Guarantor { get; set; }

        [JsonProperty("Lady_Guarantor")]
        public int Lady_Guarantor { get; set; }

        [JsonProperty("Outside_Guarantor")]
        public int Outside_Guarantor { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("MinCurrExp")]
        public decimal MinCurrExp { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("MinTotExp")]
        public decimal MinTotExp { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please check Priority Scheme ")]
        [JsonProperty("Priority_Scheme")]
        public int Priority_Scheme { get; set; }


    }
    public class SchemeVerficationTypeRequest
    {        
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid verification type")]
        [JsonProperty("VerificationTypeID")]
        public int VERIFICATION_TYPE_ID { get; set; }

    }
    public class SchemeBranchDetailsRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(-1, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

    }
    public class SchemeRestAssetCategoryRequest
    {
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid asset category")]
        [JsonProperty("AssetCategoryID")]
        public int ASSET_CATEGORY_ID { get; set; }      
    }
    public class SchemeChargeRequest
    {
        
        [Range(-1, int.MaxValue, ErrorMessage = "Please use valid charge")]
        [JsonProperty("ChargeID")]
        public int CHARGE_ID { get; set; }


        [Required(ErrorMessage = "Min amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid minumum amount")]
        [JsonProperty("MinAmt")]
        public decimal MIN_AMT { get; set; }

        [Required(ErrorMessage = "Max amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid maximum amount")]
        [JsonProperty("MaxAmt")]
        public decimal MAX_AMT { get; set; }


        [Required(ErrorMessage = "Amount % is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("AmountPer")]
        public decimal AMOUNT_PER { get; set; }

        [JsonProperty("IS_DIRECT")]
        public int IS_DIRECT { get; set; }
    }
    public class SchemePreClosureRequest
    {

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("OutstandingPer")]
        public decimal OUTSTANDING_PER { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("OutstandingPerFrom")]
        public decimal OUTSTANDING_PER_FROM { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("OutstandingPerTo")]
        public decimal OUTSTANDING_PER_TO { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid minimum interest")]
        [JsonProperty("MinInterest")]
        public decimal MIN_INTEREST { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid minimum interest type")]
        [JsonProperty("MinInterestType")]
        public int MIN_INTEREST_TYPE { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid minimum lock in period")]
        [JsonProperty("MinLockInPeriod")]
        public int MIN_LOCK_IN_PERIOD { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid minimum lock in period type")]
        [JsonProperty("MinLockInPeriodType")]
        public int MIN_LOCK_IN_PERIOD_TYPE { get; set; }
    }
    public class SchemePrePartPaymentRequest
    {

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("OutstandingPer")]
        public decimal OUTSTANDING_PER { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("OutstandingPerFrom")]
        public decimal OUTSTANDING_PER_FROM { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("OutstandingPerTo")]
        public decimal OUTSTANDING_PER_TO { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid minimum interest")]
        [JsonProperty("MinInterest")]
        public decimal MIN_INTEREST { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid minimum interest type")]
        [JsonProperty("MinInterestType")]
        public int MIN_INTEREST_TYPE { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid minimum lock in period")]
        [JsonProperty("MinLockInPeriod")]
        public int MIN_LOCK_IN_PERIOD { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid minimum lock in period type")]
        [JsonProperty("MinLockInPeriodType")]
        public int MIN_LOCK_IN_PERIOD_TYPE { get; set; }
    }
    public class SchemeAsstCatRequest
    {
        [Required(ErrorMessage = "Asset category is required")]
        [Range(-1, int.MaxValue, ErrorMessage = "Please use valid asset category")]
        [JsonProperty("AssetCategoryID")]
        public int ASSET_CATEGORY_ID { get; set; }

        [Required(ErrorMessage = "Minimum amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid minumum amount")]
        [JsonProperty("MinAmt")]
        public decimal MIN_AMT { get; set; }

        [Required(ErrorMessage = "Maximum amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid maximum amount")]
        [JsonProperty("MaxAmt")]
        public decimal MAX_AMT { get; set; }

        //[Required(ErrorMessage = "Max LTV % is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("MaxLTVPer")]
        public decimal MAX_LTV_PER { get; set; }

      
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid installment no")]
        [JsonProperty("InstNo")]
        public int INST_NO { get; set; }

        [Required(ErrorMessage = "Minimum tenure is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.tenure)]
        [JsonProperty("MinTenure")]
        public int MIN_TENURE { get; set; }

       
        [Required(ErrorMessage = "Minimum tenure type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid tenure type")]
        [JsonProperty("MinTenureType")]
        public int MIN_TENURE_TYPE { get; set; }

        [Required(ErrorMessage = "Maximum tenure is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.tenure)]
        [JsonProperty("MaxTenure")]
        public int MAX_TENURE { get; set; }

        [Required(ErrorMessage = "Maximum tenure type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid tenure type")]
        [JsonProperty("MaxTenureType")]
        public int MAX_TENURE_TYPE { get; set; }


    }
    public class SchemeEmployerRequest
    {
        [Required(ErrorMessage = "Employer is required")]
        [Range(-1, int.MaxValue, ErrorMessage = "Please use valid employer")]
        [JsonProperty("EmployerID")]
        public int EMPLOYER_ID { get; set; }
    }
    public class SchemePolicyDetailsRequest
    {
        [Required(ErrorMessage = "Policy is required")]
        [Range(-1, int.MaxValue, ErrorMessage = "Please use valid policy")]
        [JsonProperty("PolicyID")]
        public int POLICY_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid override or not ")]
        [JsonProperty("IsOverride")]
        public int IS_OVERRIDE { get; set; }
    }
    public class SchemeEmployementDetailsRequest
    {
        [Required(ErrorMessage = "Employment type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid employment type")]
        [JsonProperty("EmploymentType")]
        public int EMPLOYMENT_TYPE { get; set; }

        [Required(ErrorMessage = "Minimum age is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 100, ErrorMessage = "Please use valid minimum age")]
        [JsonProperty("MinimumAge")]
        public int MINIMUM_AGE { get; set; }

        [Required(ErrorMessage = "Maximum age is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 100, ErrorMessage = "Please use valid maximum age")]
        [JsonProperty("MaximumAge")]
        public int MAXIMUM_AGE { get; set; }
    }
    public class SchemeOverdueDetailsRequest
    {
        [Required(ErrorMessage = "Overdue is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid overdue")]
        [JsonProperty("OverdueID")]
        public int OVERDUE_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid grace period")]
        [JsonProperty("GracePeriod")]
        public int GRACE_PERIOD { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid fixed amount")]
        [JsonProperty("FixedAmount")]
        public decimal FIXED_AMOUNT { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid fixed amount type")]
        [JsonProperty("FixedAmountType")]
        public int FIXED_AMOUNT_TYPE { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("FixedODPer")]
        public decimal FIXED_OD_PER { get; set; }


        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid fixed OD type")]
        [JsonProperty("FixedODPerType")]
        public int FIXED_OD_PER_TYPE { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid ROI+Overdue")]
        [JsonProperty("ROIOverDue")]
        public int ROI_OVERDUE { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid amount from")]
        [JsonProperty("AmountFrom")]
        public decimal AMOUNT_FROM { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid amount to")]
        [JsonProperty("AmountTo")]
        public decimal AMOUNT_TO { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid slab overdue id")]
        [JsonProperty("SlabOverdueID")]
        public int SLAB_OVERDUE_ID { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid slab fixed amount")]
        [JsonProperty("SlabFixedAmount")]
        public decimal SLAB_FIXED_AMOUNT { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid slab fixed amount type")]
        [JsonProperty("SlabFixedAmountType")]
        public int SLAB_FIXED_AMOUNT_TYPE { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("SlabFixedODPer")]
        public decimal SLAB_FIXED_OD_PER { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid slab fixed OD per type")]
        [JsonProperty("SlabFixedODPerType")]
        public int SLAB_FIXED_OD_PER_TYPE { get; set; }


    }
    public class SlabOverDueDetailsRequest
    {
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid amount from")]
        [JsonProperty("AmountFrom")]
        public decimal AMOUNT_FROM { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid amount to")]
        [JsonProperty("AmountTo")]
        public decimal AMOUNT_TO { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid slab overdue id")]
        [JsonProperty("SlabOverdueID")]
        public int SLAB_OVERDUE_ID { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid slab fixed amount")]
        [JsonProperty("SlabFixedAmount")]
        public decimal SLAB_FIXED_AMOUNT { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid slab fixed amount type")]
        [JsonProperty("SlabFixedAmountType")]
        public int SLAB_FIXED_AMOUNT_TYPE { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("SlabFixedODPer")]
        public decimal SLAB_FIXED_OD_PER { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid slab fixed OD per type")]
        [JsonProperty("SlabFixedODPerType")]
        public int SLAB_FIXED_OD_PER_TYPE { get; set; }
    }
    public class SchemeChqBounceDtlRequest
    {

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("ChequeBounceCharge")]
        public decimal CHEQUE_BOUNCE_CHARGE { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid grace period")]
        [JsonProperty("GrancePeriod")]
        public int GRACE_PERIOD { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid return no from")]
        [JsonProperty("ReturnNoFrom")]
        public int RETRUN_NO_FROM { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid return no to")]
        [JsonProperty("ReturnNoTo")]
        public int RETURN_NO_TO { get; set; }
      
    }
}
