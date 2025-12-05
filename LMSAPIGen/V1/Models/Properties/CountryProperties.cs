using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class CountryProperties
    {
        [JsonProperty("countryID")]
        public int COUNTRY_Id { get; set; }
        [JsonProperty("countryName")]
        public string COUNTRY_NAME { get; set; }
        [JsonProperty("isdCode")]
        public string COUNTRY_ISD_CODE { get; set; }
        [JsonProperty("isoCode")]
        public string COUNTRY_ISO_CODE { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }         
    }
}
