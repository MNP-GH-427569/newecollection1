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
    public class ManufacturerRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        [Required(ErrorMessage = "Manufacturer code is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Manufacturer code")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [JsonProperty("ManufacturerCode")]
        public string MANUFACTURER_CODE { get; set; }

        [Required(ErrorMessage = "Manufacturer name is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Manufacturer name")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("ManufacturerName")]
        public string MANUFACTURER_NAME { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
    
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

          
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid Manufacturer id")]             
        [JsonProperty("ManufacturerID")]
        public int MANUFACTURER_ID { get; set; }

    }
}
