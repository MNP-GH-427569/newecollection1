using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
namespace LMSAPIGen.V1.Models.Request
{
    public class UserCategoryRequest
    {
        //[Required(ErrorMessage = "Category Id is required")]
        [JsonProperty("categoryID")]
        public string categoryID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public string PRODUCT_ID { get; set; }
    }   
}
