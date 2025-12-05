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
    public class RoleRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }


        [Required(ErrorMessage = "Role name is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid role name")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("RoleName")]
        public string ROLE_NAME { get; set; }

        [Required(ErrorMessage = "Role Description is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid role description")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [JsonProperty("RoleDescription")]
        public string ROLE_DESCRIPTION { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
    
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid role id")]      
       
        [JsonProperty("RoleID")]
        public int ROLE_ID { get; set; }

    }
}
