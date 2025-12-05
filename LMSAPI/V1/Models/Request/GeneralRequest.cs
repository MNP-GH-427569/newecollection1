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
    public class GeneralRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "flag is required")]
        public int flag { get; set; }

    }
    public class DetailsByLoginRequest
    {
        [JsonProperty("EmpCode")]
        public string EMP_CODE { get; set; }
    }
}
