using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Properties
{
    public class LoanStockDtlEntryProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("AssetModelID")]
        public int APPLICATION_ID { get; set; }
        [JsonProperty("AssetModelName")]
        public string CUST_ID { get; set; }        
        [JsonProperty("AssetCatID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("AssetCategory")]
        public string SECOWNER { get; set; }
        [JsonProperty("AssetCategory")]
        public string STOCK { get; set; }
        [JsonProperty("AssetCategory")]
        public int QUANTITY { get; set; }
        //[JsonProperty("AssetCategory")]
        //public string PROPOSAL_ID { get; set; }
        //[JsonProperty("AssetCategory")]
        //public string PROPOSAL_ID { get; set; }
        //[JsonProperty("AssetCategory")]
        //public string PROPOSAL_ID { get; set; }
        //[JsonProperty("AssetCategory")]
        //public string PROPOSAL_ID { get; set; }
        //[JsonProperty("AssetCategory")]
        //public string PROPOSAL_ID { get; set; }
        //[JsonProperty("AssetCategory")]
        //public string PROPOSAL_ID { get; set; }
        //[JsonProperty("AssetCategory")]
        //public string PROPOSAL_ID { get; set; }








        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
      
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
    }
   
}
