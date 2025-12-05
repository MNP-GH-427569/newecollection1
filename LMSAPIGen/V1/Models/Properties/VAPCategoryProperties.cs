using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class VAPCategoryProperties
    {

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("VAPCategoryID")]
        public int VAP_CATEGORY_ID { get; set; }
        [JsonProperty("VAPCategoryName")]
        public string VAP_CATEGORY_NAME { get; set; }
        [JsonProperty("VAPCategoryDescr")]
        public string VAP_CATEGORY_DESCRIPTION { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
    }
}
