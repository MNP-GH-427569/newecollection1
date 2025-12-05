using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class CommonMasterProperties
    {
        [JsonProperty("CommonDataID")]
        public int COMMON_DATA_ID { get; set; }
        [JsonProperty("CommonDataName")]
        public string COMMON_DATA_NAME { get; set; }
        [JsonProperty("Description")]
        public string DESCRIPTION { get; set; }
    }
}
