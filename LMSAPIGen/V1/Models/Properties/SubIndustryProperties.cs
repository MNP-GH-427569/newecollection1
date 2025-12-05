using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class SubIndustryProperties
    {

      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        
        [JsonProperty("SubIndustry")]
        public string SUB_INDUSTRY_NAME { get; set; }

        [JsonProperty("IndustryID")]
        public int INDUSTRY_ID { get; set; }


     
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }


       
        [JsonProperty("SubIndustryID")]
        public int SUB_INDUSTRY_ID { get; set; }


        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }

        [JsonProperty("Industry")]
        public string INDUSTRY_NAME { get; set; }
    }
}
