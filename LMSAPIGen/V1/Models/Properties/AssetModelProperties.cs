using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class AssetModelProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("AssetModelID")]
        public int ASSET_MODEL_ID { get; set; }
        [JsonProperty("AssetModelName")]
        public string ASSET_MODEL_NAME { get; set; }
        
        [JsonProperty("AssetCatID")]
        public int ASSET_CATEGORY_ID { get; set; }            
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("AssetCategory")]
        public string ASSET_CATEGORY { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("ManufacturerID")]
        public int MANUFACTURER_ID { get; set; }
        [JsonProperty("DepreciationPer")]
        public decimal DEPRECIATION_PER { get; set; }      
        [JsonProperty("LifeOfAssetYear")]
        public int LIFE_OF_ASSET_YEAR { get; set; }
        [JsonProperty("LifeOfAssetMonth")]
        public int LIFE_OF_ASSET_MONTH { get; set; }
        [JsonProperty("SellingPrice")]
        public decimal SELLING_PRICE { get; set; }
        [JsonProperty("ManufacturerPrice")]
        public decimal MANUFACTURER_PRICE { get; set; }
        [JsonProperty("DocId")]
        public int DOC_ID { get; set; }
    }

    public class AssetModelBranchProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("Branch")]
        public string BRANCH { get; set; }
        [JsonProperty("DealerID")]
        public int DEALER_ID { get; set; }
        [JsonProperty("DEALER")]
        public string DEALER { get; set; }
        [JsonProperty("AssetValueFrom")]
        public decimal ASSET_VALUE_FROM { get; set; }
        [JsonProperty("AssetValueTo")]
        public decimal ASSET_VALUE_TO { get; set; }
        [JsonProperty("ManufacturYear")]
        public int MANUFACTURING_YEAR { get; set; }
    }
    public class AssetModelDtlProperties
    {      
        [JsonProperty("AssetValueFrom")]
        public decimal ASSET_VALUE_FROM { get; set; }
        [JsonProperty("AssetValueTo")]
        public decimal ASSET_VALUE_TO { get; set; }
        [JsonProperty("ManufacturYear")]
        public int MANUFACTURING_YEAR { get; set; }
    }
}