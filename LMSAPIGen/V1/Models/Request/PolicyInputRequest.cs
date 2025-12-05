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
    public class PolicyInputRequest
    {


        #region Declaration
        //[Required(ErrorMessage = "Policy ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid policy id")]
        [JsonProperty("PolicyID")]
        public string POLICY_ID { get; set; }

        //[Required(ErrorMessage = "Input details is required")]
        [JsonProperty("InputDetails")]
        public string INPUT_DETAILS { get; set; }

        //[Required(ErrorMessage = "Product ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Product id")]
        [JsonProperty("ProductID")]
        public string PRODUCT_ID { get; set; }
        #endregion
    }
    public class PolicyDataRequest
    {


        #region Declaration
       
        [Required(ErrorMessage = "Input details is required")]
        [JsonProperty("InputDetails")]
        public string INPUT_DETAILS { get; set; }
        #endregion
    }
}
