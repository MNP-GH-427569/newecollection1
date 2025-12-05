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
    public class EmployeeRequest
    {


        #region Declaration
        //[Required(ErrorMessage = "User ID is required")]
        //[StringLength(8, ErrorMessage = Invalid.validName)]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid user id")]
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }

        //[Required(ErrorMessage = "Product ID is required")]
        [JsonProperty("ProductID")]
        public string Product_ID { get; set; }

        #endregion
    }
}
