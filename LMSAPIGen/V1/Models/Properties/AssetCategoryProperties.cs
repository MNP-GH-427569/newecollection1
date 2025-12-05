using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{
    public class AssetCategoryProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("AssetCatID")]
        public int ASSET_CATEGORY_ID { get; set; }
        [JsonProperty("AssetCatName")]
        public string ASSET_CATEGORY_NAME { get; set; }
        [JsonProperty("AssetCatDesc")]
        public string ASSET_CATEGORY_DESCRIPTION { get; set; }
        [JsonProperty("ManufacturerID")]
        public int MANUFACTURER_ID { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("DepreciationMethodID")]
        public int DEPRECIATION_METHOD { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("Manufacturer")]
        public string MANUFACTURER { get; set; }
        [JsonProperty("Product")]
        public string PRODUCT { get; set; }
        [JsonProperty("DepreciationMethod")]
        public string DEPRECIATIONMETHOD { get; set; }
    }
}
