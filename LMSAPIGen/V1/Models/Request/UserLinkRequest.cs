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
    public class UserLinkRequest
    {


        #region Declaration     
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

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


        [Required(ErrorMessage = "Link Name is required")]
        [StringLength(50, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid link name")]
        [JsonProperty("LinkName")]
        public string LINK_NAME { get; set; }


        [Required(ErrorMessage = "Template is required")]
        [StringLength(1000, ErrorMessage = Invalid.validName)]
     //   [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid template")]
        [JsonProperty("Template")]
        public string TEMPLATE { get; set; }

        [Required(ErrorMessage = "Notification type is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Notification type")]
        [JsonProperty("NotificationType")]
        public int NOTIFICATION_TYPE { get; set; }


        [Required(ErrorMessage = "Notification sender is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Notification sender")]
        [JsonProperty("NotificationSender")]
        public int NOTIFICATION_SENDER { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Please enter user/role details")]
        public List<UserLinkDtlRequest> USER_LINK_DETAILS { get; set; }


        public List<UserLinkTemplateRequest> USER_LINK_TEMPLATE_DETAILS { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid user link id")]
        [JsonProperty("UserLinkID")]
        public int USER_LINK_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        #endregion
    }
    public class UserLinkDtlRequest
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
    public class UserLinkTemplateRequest
    {

      
        [JsonProperty("TemplateField")]
        public string TEMPLATE_FIELD { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid field id")]
        [JsonProperty("FormFieldID")]
        public int FIELD_ID { get; set; }

    }
}
