using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class DistrictMasterProperties
    {
        [JsonProperty("DistrictID")]
        public int DISTRICT_ID { get; set; }
        [JsonProperty("DistrictName")]
        public string DISTRICT_NAME { get; set; }
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("StateName")]
        public string STATE_NAME { get; set; }
    }
}
