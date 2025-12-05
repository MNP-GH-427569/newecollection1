using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class CityMasterProperties
    {
        [JsonProperty("CityID")]
        public int CITY_ID { get; set; }
        [JsonProperty("CountryID")]
        public int COUNTRY_ID { get; set; }
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }
        [JsonProperty("DistrictID")]
        public int DISTRICT_ID { get; set; }
        [JsonProperty("CityName")]
        public string CITY_NAME { get; set; }
        [JsonProperty("CityCode")]
        public string CITY_CODE { get; set; }      
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }     
    }
}
