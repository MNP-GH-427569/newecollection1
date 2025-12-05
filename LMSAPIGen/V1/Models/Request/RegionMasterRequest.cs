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
    public class RegionMasterRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Region name is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid region name")]
        [JsonProperty("RegionName")]
        public string REGION_NAME { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]     
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = "Please enter region details")]
        public List< RegionDetailRequest>REGION_DETAILS { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid region id")]      
        [JsonProperty("RegionID")]
        public int REGION_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
    public class RegionDetailRequest
    {
        [Required(ErrorMessage = "Area is required")]
        [Range(-1, int.MaxValue, ErrorMessage ="Please use valid area id")]
        [JsonProperty("AreaID")]
        public int AREA_ID { get; set; }
      
    }
}
