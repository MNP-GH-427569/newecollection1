using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class StateMasterProperties
    {
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }
        [JsonProperty("StateName")]
        public string STATE_NAME { get; set; }
        [JsonProperty("StateCode")]
        public string STATE_CODE { get; set; }
        [JsonProperty("CountryID")]
        public string COUNTRY_ID { get; set; }
        [JsonProperty("GSTStateCode")]
        public string GST_STATE_CODE { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("CountryName")]
        public string COUNTRY_NAME { get; set; }        

    }
}
