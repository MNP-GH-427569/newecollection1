using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Request
{
    public class AssetModelRequest 
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Asset model is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid asset model name")]
        [JsonProperty("AssetModelName")]
        public string ASSET_MODEL_NAME { get; set; }

        [Required(ErrorMessage = "Payment mode is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid product id")]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }



        [Required(ErrorMessage = "Asset category is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid asset category id")]       
        [JsonProperty("AssetCategoryID")]
        public int ASSET_CATEGORY_ID { get; set; }
       
        //[Required(ErrorMessage = "Net LTV % is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        //[JsonProperty("NetLTVPer")]
        //public decimal NET_LTVPER { get; set; }

        //[Required(ErrorMessage = "Gross LTV % is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        //[JsonProperty("GrossLTVPer")]
        //public decimal GROSS_LTVPER { get; set; }

        [Required(ErrorMessage = "Depreciation % is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = Invalid.validDecimal)]
        [JsonProperty("DepreciationPer")]
        public decimal DEPRECIATION_PER { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid year")]
        [JsonProperty("LifeOfAssetYear")]
        public int LIFE_OF_ASSET_YEAR { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid months")]
        [JsonProperty("LifeOfAssetMonth")]
        public int LIFE_OF_ASSET_MONTH { get; set; }

      
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]     
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = "Please enter branch details")]
        public List< AssetModelBranchRequest>ASSET_BRANCH_DETAILS { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid asset model id")]      
        [JsonProperty("AssetModelID")]
        public int ASSET_MODEL_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }
        public List<AssetModelDocumentProperties> AssetDocumentList { get; set; }

    }
    public class AssetModelBranchRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(-1, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [Required(ErrorMessage = "Dealer is required")]
        [Range(-1, int.MaxValue, ErrorMessage = "Please use valid dealer id")]
        [JsonProperty("DealerID")]
        public int DELAER_ID { get; set; }

        [Required(ErrorMessage = "Asset value from is required")]       
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid asset value from")]
        [JsonProperty("AssetValueFrom")]
        public decimal ASSET_VALUE_FROM { get; set; }

        [Required(ErrorMessage = "Asset value to is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid asset value to")]
        [JsonProperty("AssetValueTo")]
        public decimal ASSET_VALUE_TO { get; set; }

        [Required(ErrorMessage = "Manufacturing year is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid manufacturing year")]
        [JsonProperty("ManufacturingYear")]
        public int MANUFACTURING_YEAR { get; set; }
    }
    public class GetAssetModelsDealerRequest
    {
        public int assetModelID { get; set; }
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("ProductID")]
        public int ProductID { get; set; }
    }
}
