using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Request
{
    public class DSARequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]       
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid DSA id")]    
        [JsonProperty("DSAId")]
        public int DSA_ID { get; set; }

        [Required(ErrorMessage = "DSA code is required")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid DSA code")]
        [JsonProperty("DSACode")]
        public string DSA_CODE { get; set; }

        [Required(ErrorMessage = "DSA name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid DSA name")]
        [JsonProperty("DSAName")]
        public string DSA_NAME { get; set; }

        [JsonProperty("ValidDate")]
        public DateTime VALID_DATE { get; set; }


        [Required(ErrorMessage = "Address is required")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [JsonProperty("Address")]
        public string ADDRESS { get; set; }


        [JsonProperty("ContactNo")]
        [StringLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.validName)]        
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid contact no")]
        public string CONTACTNO { get; set; }

  

        [JsonProperty("EmailID")]
        [RegularExpression(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$", ErrorMessage = "Please use valid email id")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        public string EMAILID { get; set; }
    

        [RegularExpression(Constants.Strings.panNoFormat, ErrorMessage = "Please use valid pan no")]
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [JsonProperty("PANNo")]
        public string PANNO { get; set; }

        [Required(ErrorMessage = "GST type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid GST type")]
        [JsonProperty("GstTypeID")]
        public int GST_TYPE { get; set; }


        [JsonProperty("GSTNo")]
        [StringLength(20, ErrorMessage = Invalid.validName)]
        public string GSTNO { get; set; }


        [Required(ErrorMessage = "Identity type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Plese use valid identity type")]        
        [JsonProperty("IdentityTypeID")]
        public int IDENTITY_TYPE_ID { get; set; }

     
        [Required(ErrorMessage = "Identity no is required")]        
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid identity no")]
        [StringLength(15, ErrorMessage = Invalid.validName)]
        [JsonProperty("IdentityNo")]
        public string IDENTITY_NO { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Plese use valid GL account no")]     
        [JsonProperty("GLAccountNo")]
        public int GL_ACCOUNT_NO { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Plese use valid sub account no")]      
        [JsonProperty("SubAccNo")]
        public int SUB_ACC_NO { get; set; }

      

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage ="Please use valid credit limit")]       
        [JsonProperty("CreditLimit")]
        public decimal CREDIT_LIMIT { get; set; }

        [Required(ErrorMessage = "Agent type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Plese use valid agent type")]
        [JsonProperty("AgentType")]
        public int AGENT_TYPE { get; set; }

      
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Plese use valid agent id")]
        [JsonProperty("AgentId")]
        public string AGENT_ID { get; set; }


        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid incentive %")]
        [JsonProperty("IncentivePer")]
        public decimal INCENTIVE_PER { get; set; }


        [Required(ErrorMessage = "Please enter branch details")]
        public List<DSABranchRequest> BRANCH_DETAILS { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
      
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }
        [JsonProperty("ZIPCODE_ID")]
        public int zipcodeid { get; set; }
        [JsonProperty("Pincode")]
        public int pincode { get; set; }

        [JsonProperty("CountryID")]
        public int COUNTRY_ID { get; set; }

        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }

        [JsonProperty("DistrictID")]
        public int DISTRICT_ID { get; set; }

    }
   
    public class DSABranchRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]

        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
    }
}
