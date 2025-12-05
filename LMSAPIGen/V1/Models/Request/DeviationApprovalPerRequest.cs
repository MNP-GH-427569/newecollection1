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
    public class DeviationApprovalPerRequest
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

        [Required(ErrorMessage = "Policy id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid policy id")]
        [JsonProperty("PolicyID")]
        public int POLICY_ID { get; set; }

    
        [JsonProperty("ApprovalLevel")]
        public string APPROVAL_LEVEL { get; set; }

   

        [Required(ErrorMessage = "Please enter user/role details")]
        public List<DeviationApprDtlRequest>DEVIATION_APPR_LINK_DETAILS { get; set; }
    
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid deviation approval person id")]
        [JsonProperty("DevApprPerID")]
        public int DEV_APPR_PER_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        #endregion
    }
    public class DeviationApprDtlRequest
    {
      
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "please use valid role id")]
        [JsonProperty("RoleID")]
        public int ROLE_ID { get; set; }

       
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid employee code")]
        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }

    }
}
