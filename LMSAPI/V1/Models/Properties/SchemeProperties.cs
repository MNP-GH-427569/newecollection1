using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class SchemeProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }       
        [JsonProperty("SchemeCode")]
        public string SCHEME_CODE { get; set; }
        [JsonProperty("SchemeName")]
        public string SCHEME_NAME { get; set; }
        [JsonProperty("SchemeDesc")]
        public string SCHEME_DESC { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("StartDate")]
        public DateTime START_DATE { get; set; }
        [JsonProperty("EndDate")]
        public DateTime END_DATE { get; set; }
        [JsonProperty("MinNoofGuarantors")]
        public int MIN_NO_OF_GUARANTORS { get; set; }
        [JsonProperty("MinIntPer")]
        public decimal MIN_INT_PER { get; set; }
        [JsonProperty("MaxIntPer")]
        public decimal MAX_INT_PER { get; set; }
        [JsonProperty("MinIRR")]
        public decimal MIN_IRR { get; set; }
        [JsonProperty("MaxIRR")]
        public decimal MAX_IRR { get; set; }       
        [JsonProperty("MinCIRR")]
        public decimal MIN_CIRR { get; set; }
        [JsonProperty("MaxCIRR")]
        public decimal MAX_CIRR { get; set; }
        [JsonProperty("Gender")]
        public string GENDER { get; set; }
        [JsonProperty("ChequeBounceCharge")]
        public decimal CHEQUE_BOUNCE_CHARGE { get; set; }
        [JsonProperty("IntCollMethod")]
        public int INTEREST_COLLECTION_METHOD { get; set; }
        [JsonProperty("SchemeLoanType")]
        public int SCHEME_LOAN_TYPE { get; set; }
        [JsonProperty("WithoutIncomeProof")]
        public int WITHOUT_INCOME_PROOF { get; set; }

        [JsonProperty("IsCoApplicantAllowed")]
        public int IS_COAPPLICANT_ALLOWED { get; set; }
        [JsonProperty("IsTDSApplicable")]
        public int IS_TDS_APPLICABLE { get; set; }
        [JsonProperty("IsLoanSplittable")]
        public int IS_LOAN_SPLITABLE { get; set; }
        [JsonProperty("LoanSplitPer1")]
        public decimal LOAN_SPLIT_PER1 { get; set; }
        [JsonProperty("LoanSplitPer2")]
        public decimal LOAN_SPLIT_PER2 { get; set; }

      

        [JsonProperty("MinAmt")]
        public decimal MIN_AMT { get; set; }

        [JsonProperty("MaxAmt")]
        public decimal MAX_AMT { get; set; }

       
          
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("SchemeType")]
        public int SCHEME_TYPE { get; set; }


        [JsonProperty("IsCreditShieldCharge")]
        public int IS_CREDIT_SHIELD_CHARGE { get; set; }
        [JsonProperty("TypeofScheme")]
        public int TYPE_OF_SCHEME { get; set; }
        [JsonProperty("EligiblePer")]
        public decimal ELIGIBILE_PER { get; set; }



        [JsonProperty("Lady_Guarantor")]
        public int Lady_Guarantor { get; set; }


        [JsonProperty("Outside_Guarantor")]
        public int Outside_Guarantor { get; set; }
        [JsonProperty("IS_GUARANTOR")]
        public int IS_GUARANTOR { get; set; }

       
        [JsonProperty("MinCurrExp")]
        public decimal MinCurrExp { get; set; }

        
        [JsonProperty("MinTotExp")]
        public decimal MinTotExp { get; set; }
        [JsonProperty("PriorityScheme")]
        public int PriorityScheme { get; set; }

        [JsonProperty("residual_flag")]
        public string RESIDUAL_FLAG { get; set; }


    }
    public class SchemeBranchDetailsProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
    }
    public class SchemeVerificationDetailsProperties
    {
        [JsonProperty("VerificationTypeID")]
        public int VERIFICATION_TYPE_ID { get; set; }

        [JsonProperty("VerificationType")]
        public string VERIFICATION_TYPE { get; set; }
    }
    public class SchemeRestAssetCategoryProperties
    {
        [JsonProperty("AssetCategoryID")]
        public int ASSET_CATEGORY_ID { get; set; }

        [JsonProperty("AssetCategoryName")]
        public string ASSET_CATEGORY_NAME { get; set; }
    }

    public class SchemeChargeProperties
    {
      
        [JsonProperty("ChargeID")]
        public int CHARGE_ID { get; set; }

        [JsonProperty("ChargeDescription")]
        public string CHARGE_DESCRIPTION { get; set; }


        [JsonProperty("MinAmt")]
        public decimal MIN_AMT { get; set; }

        [JsonProperty("MaxAmt")]
        public decimal MAX_AMT { get; set; }

   
        [JsonProperty("AmountPer")]
        public decimal AMOUNT_PER { get; set; }

        [JsonProperty("is_direct")]
        public string is_direct { get; set; }
    }
    public class SchemePreClosureProperties
    {
        [JsonProperty("OutstandingPer")]
        public decimal OUTSTANDING_PER { get; set; }

        [JsonProperty("OutstandingPerFrom")]
        public int OUTSTANDING_PER_FROM { get; set; }
        
        [JsonProperty("OutstandingPerTo")]
        public int OUTSTANDING_PER_TO { get; set; }

        [JsonProperty("MinInterest")]
        public decimal MIN_INTEREST { get; set; }

        [JsonProperty("MinInterestType")]
        public int MIN_INTEREST_TYPE { get; set; }

        [JsonProperty("MinLockInPeriod")]
        public int MIN_LOCK_IN_PERIOD { get; set; }

        [JsonProperty("MinLockInPeriodType")]
        public int MIN_LOCK_IN_PERIOD_TYPE { get; set; }
    }
    public class SchemePrePartPaymentProperties
    {
        [JsonProperty("OutstandingPer")]
        public decimal OUTSTANDING_PER { get; set; }

        [JsonProperty("OutstandingPerFrom")]
        public int OUTSTANDING_PER_FROM { get; set; }

        [JsonProperty("OutstandingPerTo")]
        public int OUTSTANDING_PER_TO { get; set; }

        [JsonProperty("MinInterest")]
        public decimal MIN_INTEREST { get; set; }

        [JsonProperty("MinInterestType")]
        public int MIN_INTEREST_TYPE { get; set; }

        [JsonProperty("MinLockInPeriod")]
        public int MIN_LOCK_IN_PERIOD { get; set; }

        [JsonProperty("MinLockInPeriodType")]
        public int MIN_LOCK_IN_PERIOD_TYPE { get; set; }
    }
    public class SchemeAsstCatProperties
    {
      
        [JsonProperty("AssetCategoryID")]
        public int ASSET_CATEGORY_ID { get; set; }

        [JsonProperty("AssetCatName")]
        public string ASSET_CATEGORY_NAME { get; set; }

        [JsonProperty("MinAmt")]
        public decimal MIN_AMT { get; set; }

      
        [JsonProperty("MaxAmt")]
        public decimal MAX_AMT { get; set; }

     
        [JsonProperty("MaxLTVPer")]
        public decimal MAX_LTV_PER { get; set; }

  
        [JsonProperty("MinTenure")]
        public int MIN_TENURE { get; set; }


        [JsonProperty("MinTenureType")]
        public int MIN_TENURE_TYPE { get; set; }

   
        [JsonProperty("MaxTenure")]
        public int MAX_TENURE { get; set; }

     
        [JsonProperty("MaxTenureType")]
        public int MAX_TENURE_TYPE { get; set; }

        [JsonProperty("InstNo")]
        public int INST_NO { get; set; }
    }
    public class SchemeEmployerProperties
    {
        [JsonProperty("EmployerID")]
        public int EMPLOYER_ID { get; set; }
        [JsonProperty("EmployerName")]
        public string EMPLOYER_NAME { get; set; }
    }
    public class SchemePolicyProperties
    {
        [JsonProperty("PolicyID")]
        public int POLICY_ID { get; set; }
        [JsonProperty("PolicyName")]
        public string POLICY_NAME { get; set; }

    }
    public class SchemeEmployementProperties
    {
        [JsonProperty("EmploymentType")]
        public int EMPLOYMENT_TYPE { get; set; }

        [JsonProperty("EmpType")]
        public string Emp_TYPE { get; set; }

        [JsonProperty("MinimumAge")]
        public int MINIMUM_AGE { get; set; }

        [JsonProperty("MaximumAge")]
        public int MAXIMUM_AGE { get; set; }

        [JsonProperty("EmplType")]
        public string EmpTYPE { get; set; }
    }
    public class SchemeOverdueProperties
    {
        [JsonProperty("OverdueID")]
        public int OVERDUE_ID { get; set; }

       
        [JsonProperty("GracePeriod")]
        public int GRACE_PERIOD { get; set; }

        
        [JsonProperty("FixedAmount")]
        public decimal FIXED_AMOUNT { get; set; }

       
        [JsonProperty("FixedAmountType")]
        public int FIXED_AMOUNT_TYPE { get; set; }

        
        [JsonProperty("FixedODPer")]
        public decimal FIXED_OD_PER { get; set; }


        
        [JsonProperty("FixedODPerType")]
        public int FIXED_OD_PER_TYPE { get; set; }

        
        [JsonProperty("AmountFrom")]
        public decimal AMOUNT_FROM { get; set; }

        
        [JsonProperty("AmountTo")]
        public decimal AMOUNT_TO { get; set; }

        
        [JsonProperty("SlabOverdueID")]
        public int SLAB_OVERDUE_ID { get; set; }

        
        [JsonProperty("SlabFixedAmount")]
        public decimal SLAB_FIXED_AMOUNT { get; set; }

        
        [JsonProperty("SlabFixedAmountType")]
        public int SLAB_FIXED_AMOUNT_TYPE { get; set; }

        
        [JsonProperty("SlabFixedODPer")]
        public decimal SLAB_FIXED_OD_PER { get; set; }

       
        [JsonProperty("SlabFixedODPerType")]
        public int SLAB_FIXED_OD_PER_TYPE { get; set; }

        [JsonProperty("ROIOverDue")]
        public int ROI_OVERDUE { get; set; }
    }
    public class SchemeChqBounceDtlProperties
    {
        [JsonProperty("ChequeBounceCharge")]
        public decimal CHEQUE_BOUNCE_CHARGE { get; set; }

        [JsonProperty("GrancePeriod")]
        public int GRACE_PERIOD { get; set; }

        [JsonProperty("ReturnNoFrom")]
        public int RETRUN_NO_FROM { get; set; }

        [JsonProperty("ReturnNoTo")]
        public int RETURN_NO_TO { get; set; }

    }
    public class SchemeOccupationProperties
    {
        [JsonProperty("OccupationId")]
        public int occupation_id { get; set; }
        [JsonProperty("MinLoanAmt")]
        public decimal min_loan_amount { get; set; }
        [JsonProperty("MaxLoanAmt")]
        public decimal max_loan_amount { get; set; }
        [JsonProperty("MaxLTV")]
        public decimal MAX_LTV_PER { get; set; }
        [JsonProperty("MinTenure")]
        public int min_tenure { get; set; }
        [JsonProperty("MinTenureType")]
        public int MIN_TENURE_TYPE { get; set; }
        [JsonProperty("MaxTenure")]
        public int max_tenure { get; set; }
        [JsonProperty("MaxTenureType")]
        public int MAX_TENURE_TYPE { get; set; }
        [JsonProperty("InstNo")]
        public int INST_NO { get; set; }
        [JsonProperty("Occupation")]
        public string occupation { get; set; }
    }
}
