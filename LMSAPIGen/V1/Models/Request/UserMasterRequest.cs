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
    public class UserMasterRequest
    {


        #region Declaration     
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(-1, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [Required(ErrorMessage ="Category ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid category id")]
        [JsonProperty("CategoryID")]
        public int CATEGORY_ID { get; set; }

        //[Required(ErrorMessage = "Sub Category ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid sub category id")]
        [JsonProperty("SubCategoryID")]
        public string SUB_CATEGORY { get; set; }


        //[Required(ErrorMessage = "User name is required")]
        //[StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid user name")]
        //[JsonProperty("UserName")]
        //public string USER_NAME { get; set; }

        [Required(ErrorMessage = "User abbreviation is required")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid user abbreviation")]
        [JsonProperty("UserAbbr")]
        public string USER_ABBREVIATION { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(20, ErrorMessage = Invalid.validName)]
       // [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid password")]
        [JsonProperty("Password")]
        public string PASSWORD { get; set; }

        [Required(ErrorMessage = "Employee name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid employee name")]
        [JsonProperty("EmpName")]
        public string EMP_NAME { get; set; }

        [Required(ErrorMessage = "Employee code is required")]
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid employee code")]
        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }

        [JsonProperty("ContactNo")]
        [StringLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid contact no")]
        public string CONTACTNO { get; set; }

        [StringLength(100, ErrorMessage = Invalid.validName)]        
        [JsonProperty("EmailID")]
        public string EMAILID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        //[Required(ErrorMessage = "Please enter menu details")]
        public List<UserRoleRequest> USER_ROLE_DETAILS { get; set; }
    
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid user id")]
        [JsonProperty("UserID")]
        public int USER_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        #endregion
    }
    public class UserRoleRequest
    {
        //[Required(ErrorMessage = "Role id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid role id")]
        [JsonProperty("RoleID")]
        public int ROLE_ID { get; set; }
    }
    public class UserMasterRequest1
    {
        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }

    }
}
