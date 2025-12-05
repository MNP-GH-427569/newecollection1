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
    public class ZipCodeRequest
    {     
        [Required(ErrorMessage = "Post office is required")]
        [JsonProperty("PostOffice")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid post office")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)] 
        public string POST_OFFICE { get; set; }

        [Required(ErrorMessage = "Zip code is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid zip code")]
        [JsonProperty("Zipcode")]
        public int ZIP_CODE { get; set; }


        [Required(ErrorMessage = "District is required")]       
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid district")]
        [JsonProperty("DistrictID")]
        public int DISTRICT_ID { get; set; }

        [Required(ErrorMessage = "Negative area or not is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid negative area or not")]
        [JsonProperty("IsNegativeArea")]
        public int IS_NEGATIVE_AREA { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid zip code id")]       
        [JsonProperty("ZipcodeID")]
        public int ZIP_CODE_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }
    }
}
