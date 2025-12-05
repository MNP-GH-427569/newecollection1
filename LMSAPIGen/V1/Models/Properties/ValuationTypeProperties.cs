using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class ValuationTypeProperties
    {

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("ValuationTypeID")]
        public int VALUATION_TYPE_ID { get; set; }
        [JsonProperty("ValuationType")]
        public string VALUATION_TYPE { get; set; }
       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
    }
}
