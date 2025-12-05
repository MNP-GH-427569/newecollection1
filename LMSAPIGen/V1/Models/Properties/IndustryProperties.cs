using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class IndustryProperties
    {
      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

       
        [JsonProperty("Industry")]
        public string INDUSTRY_NAME { get; set; }

       
        [JsonProperty("EconomicSectorID")]
        public int ECONOMIC_SECTOR { get; set; }

      
        [JsonProperty("IsIndustryNegative")]
        public int IS_INDUSTRY_NEGATIVE { get; set; }

      
       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("IndustryID")]
        public int INDUSTRY_ID { get; set; }


        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }

        [JsonProperty("EconomicSector")]
        public string ECONOMICSECTOR { get; set; }
    }
}
