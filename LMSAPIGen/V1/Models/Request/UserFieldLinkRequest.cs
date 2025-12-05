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
    public class UserFieldLinkRequest
    {


        #region Declaration     
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Event id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid event id")]
        [JsonProperty("FunctionEventID")]
        public int FUNCTION_EVENT_ID { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid field id")]
        [JsonProperty("FormFieldID")]
        public int FORM_FIELD_ID { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid form field range id")]
        [JsonProperty("FormFieldRangeID")]
        public int FORM_FIELD_RANGE_ID { get; set; }

     
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid function id")]
        [JsonProperty("ToFunctionID")]
        public int TO_FUNCTION_ID { get; set; }


        [Required(ErrorMessage = "Link Name is required")]
        [StringLength(50, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid link name")]
        [JsonProperty("LinkName")]
        public string LINK_NAME { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 15, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = "Please enter user/role details")]
        public List<UserFieldLinkDtlRequest> USER_FIELD_LINK_DETAILS { get; set; }
    
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid user field link id")]
        [JsonProperty("UserFieldLinkID")]
        public int USER_FIELD_LINK_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        #endregion
    }
    public class UserFieldLinkDtlRequest
    {
      
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid role id")]
        [JsonProperty("RoleID")]
        public int ROLE_ID { get; set; }

       
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid employee code")]
        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "please use valid type")]
        [JsonProperty("UserType")]
        public int USER_TYPE { get; set; }
    }
}
