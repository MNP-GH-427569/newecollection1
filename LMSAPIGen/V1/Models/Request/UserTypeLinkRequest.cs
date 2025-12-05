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
    public class UserTypeLinkRequest
    {

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid User ID")]
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }

        
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid User Type Link ID")]
        [JsonProperty("UserTypeLinkID")]
        public int USER_TYPE_LINK_ID { get; set; }


        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }      
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        public List<UserTypeLinkRequestDtl> USER_TYPE_LINK_DTLS { get; set; }


    }
    public class UserTypeLinkRequestDtl
    {

    

        [Required(ErrorMessage = "Type ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Type ID")]
        [JsonProperty("TypeID")]
        public int TYPE_ID { get; set; }

        [Required(ErrorMessage = "Link Value is required")]
        [Range(-1, int.MaxValue, ErrorMessage = "Please use valid Link Value")]
        [JsonProperty("LinkValue")]
        public int LINK_VALUE { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 3, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

     

    }

    public class UserBranchLinkRequest
    {

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid User ID")]
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
       
        public List<UserBranchLinkRequestDtl> USER_BRANCH_LINK_DTLS { get; set; }


    }
    public class UserBranchLinkRequestDtl
    {
        [Required(ErrorMessage = "BranchId is required")]
        [Range(-1, int.MaxValue, ErrorMessage = "Please use valid BranchId")]
        [JsonProperty("BranchId")]
        public int Branch_Id { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 3, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("EndDate")]
        public DateTime END_DATE { get; set; }

    }
    public class UserBranchLinkApprovalRequest
    {
        [Required(ErrorMessage = "User ID is required")]
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid User ID")]
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [JsonProperty("ApprovedBy")]
        public string APPROVED_BY { get; set; }

        public int REQUEST_ID { get; set; }

        public List<UserBranchLinkApprovalRequestDtl> USER_BRANCH_LINK_APPROVAL_DTLS { get; set; }


    }
    public class UserBranchLinkApprovalRequestDtl
    {
        [Required(ErrorMessage = "BranchId is required")]
        [Range(-1, int.MaxValue, ErrorMessage = "Please use valid BranchId")]
        [JsonProperty("BranchId")]
        public int Branch_Id { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
       // [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

    }
}
