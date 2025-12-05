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
    public class DepreciationRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }


        //[Required(ErrorMessage = "Asset model is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid asset model id")]
        [JsonProperty("AssetModelID")]
        public string ASSET_MODEL_ID { get; set; }


        //[Required(ErrorMessage = "Depreciation % is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("DepreciationPer")]
        public string DEPRECIATION_PER { get; set; }

        //[Required(ErrorMessage = "Asset value from is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid asset value from")]
        //[JsonProperty("AssetValueFrom")]
        //public decimal ASSET_VALUE_FROM { get; set; }

        //[Required(ErrorMessage = "Asset value to is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid asset value to")]
        //[JsonProperty("AssetValueTo")]
        //public decimal ASSET_VALUE_TO { get; set; }

        //[Required(ErrorMessage = "Year is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid year")]
        [JsonProperty("Year")]
        public string YEAR { get; set; }

        //[Required(ErrorMessage = "Manufacturing Year is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Manufacturing year")]
        [JsonProperty("ManufacturingYear")]
        public string MANUFACTURING_YEAR { get; set; }

    }
}
