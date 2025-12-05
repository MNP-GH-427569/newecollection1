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
    public class AssetCategoryRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Asset category name is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid asset category name")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("AssetCatName")]
        public string ASSET_CATEGORY_NAME { get; set; }

        [Required(ErrorMessage = "Asset category description is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid asset category description")]
        [StringLength(100, ErrorMessage = Invalid.validName)]
        [JsonProperty("AssetCatDesc")]
        public string ASSET_CATEGORY_DESCRIPTION { get; set; }

        [Required(ErrorMessage = "Manufacturer id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid manufacturer id")]
        [JsonProperty("ManufacturerID")]
        public int MANUFACTURER_ID { get; set; }

        [Required(ErrorMessage = "Payment mode is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = "Depreciation method is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid depreciation method")]
        [JsonProperty("DepreciationMethodID")]
        public int DEPRECIATION_METHOD { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid asset category id")]
        [JsonProperty("AssetCatID")]
        public int ASSET_CATEGORY_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

       

    }
}
