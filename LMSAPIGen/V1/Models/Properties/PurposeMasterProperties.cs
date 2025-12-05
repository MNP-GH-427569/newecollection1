using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class PurposeMasterProperties
    {

       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }


        
        [JsonProperty("PurposeName")]
        public string PURPOSE_NAME { get; set; }


       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

    
        [JsonProperty("PurposeID")]
        public int PURPOSE_ID { get; set; }


        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }


       
    }
    public class PurposeDtlsProperties
    {
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [JsonProperty("ProductName")]
        public string PRODUCT_NAME { get; set; }
    }
}
