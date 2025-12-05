using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class ZipcodeProperties
    {

        [JsonProperty("PostOffice")]
        
        public string POST_OFFICE { get; set; }


       
        [JsonProperty("DistrictID")]
        public int DISTRICT_ID { get; set; }

        
        [JsonProperty("Zipcode")]
        public int ZIP_CODE { get; set; }

        [JsonProperty("IsNegativeArea")]
        public int IS_NEGATIVE_AREA { get; set; }


        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }


        [JsonProperty("ZipcodeID")]
        public int ZIP_CODE_ID { get; set; }

        [JsonProperty("District")]

        public string DISTRICT { get; set; }
        [JsonProperty("State")]

        public string STATE { get; set; }
        [JsonProperty("Country")]

        public string COUNTRY { get; set; }

        [JsonProperty("CountryID")]
        public int COUNTRY_ID { get; set; }

        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }

      
    }
}
