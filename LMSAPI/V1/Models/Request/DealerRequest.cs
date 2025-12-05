using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Request
{
    public class DealerRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

     
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid dealer id")]
    
        [JsonProperty("DealerID")]
        public int DEALER_ID { get; set; }

    

        [Required(ErrorMessage = "Dealer name is required")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid dealer name")]
        [JsonProperty("DealerName")]
        public string DEALER_NAME { get; set; }

        //[Required(ErrorMessage = "Account holder name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
       // [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid account holder name")]
        [JsonProperty("AccountHolderName")]
        public string ACCOUNT_HOLDER_NAME { get; set; }

        //[Required(ErrorMessage = "PAN holder name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid PAN holder name")]
        [JsonProperty("PANHolderName")]
        public string PAN_HOLDER_NAME { get; set; }


        [Required(ErrorMessage = "Dealer type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = "Please use valid dealer id")]       
        [JsonProperty("DealerTypeID")]
        public int DEALER_TYPE { get; set; }

        //[Required(ErrorMessage = "VAP category is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid VAP category")]     
        [JsonProperty("VAPCategoryID")]
        public int VAP_CATEGORY_ID { get; set; }

        [Required(ErrorMessage = "Address is required")]
      ////  [StringLength(100, ErrorMessage = Invalid.validName)]
        [JsonProperty("Address")]
        public string ADDRESS { get; set; }


        [JsonProperty("PhoneNo")]
        [StringLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.validName)]
        
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid phone no")]
        public string PHONENO { get; set; }

        [StringLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid mobile no")]
        [JsonProperty("MobileNo")]
        public string MOBILENO { get; set; }


        [JsonProperty("EmailID")]
        [RegularExpression(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$", ErrorMessage = "Please use valid email id")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        public string EMAILID { get; set; }

       

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Country)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage =Invalid.Country)]       
        [JsonProperty("CountryID")]
        public int COUNTRY_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.State)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.State)]        
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }

        [Required(ErrorMessage = "District is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Plese use valid district")]      
        [JsonProperty("DistrictID")]
        public int DISTRICT_ID { get; set; }

        [Required(ErrorMessage ="Pincode is required")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Please use valid pincode")]
        public int PinCode { get; set; }

        [Required(ErrorMessage = "Zipcode Id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid zipcode")]
        [JsonProperty("ZipcodeID")]
        public int ZIP_CODE_ID { get; set; }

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



        [Required(ErrorMessage = "Bank is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Plese use valid bank")]        
        [JsonProperty("BankID")]
        public int BANK_ID { get; set; }

        [Required(ErrorMessage = "Branch is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Plese use valid branch")]
       
        [JsonProperty("BankBranchID")]
        public int BANK_BRANCH { get; set; }

        [Required(ErrorMessage = "Account no is required")]        
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid account no")]
        [StringLength(20, ErrorMessage = Invalid.validName)]
        [JsonProperty("AccountNo")]
        public string ACCOUNT_NO { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Plese use valid GL account no")]     
        [JsonProperty("GLAccountNo")]
        public int GL_ACCOUNT_NO { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Plese use valid sub account no")]      
        [JsonProperty("SubAccNo")]
        public int SUB_ACC_NO { get; set; }

        [Required(ErrorMessage = "Registration no is required")]
        [StringLength(30, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid registration no")]
        [JsonProperty("RegistrationNo")]
        public string REGISTRATION_NO { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Plese use valid credit period")]
       
        [JsonProperty("CreditPeriod")]
        public int CREDIT_PERIOD { get; set; }

        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage ="Please use valid credit amount")]
       
        [JsonProperty("CreditAmount")]
        public int CREDIT_AMOUNT { get; set; }

        [Required(ErrorMessage = "Account type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Plese use valid account type")]        
        [JsonProperty("AccountTypeID")]
        public int ACCOUNT_TYPE_ID { get; set; }

        [Required(ErrorMessage = "Please enter branch details")]
        public List<DealerBranchRequest> BRANCH_DETAILS { get; set; }

        [Required(ErrorMessage = "Please enter product details")]
        public List<DealerProductRequest> PRODUCT_DETAILS { get; set; }

        public List<DealerPartnerRequest> PARTNER_DETAILS { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 5, ErrorMessage = Invalid.Status)]
      
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        [JsonProperty("Flag")]
        public int FLAG { get; set; }

        [JsonProperty("DealerImage")]
        public string DEALER_IMAGE { get; set; }

        [JsonProperty("DealerCode")]
        public string DEALER_CODE { get; set; }

        public List<DealerAttachmentProperties> DealerDataList { get; set; }

    }
    public class DealerProductRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]

        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


    }
    public class DealerPartnerRequest
    {
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid partner name")]
        [JsonProperty("PartnerName")]
        public string PARTNER_NAME { get; set; }
   
    }
    public class InactiveDealerRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]

        [JsonProperty("BranchID")]
        public int Branch_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]

        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
    }
}
