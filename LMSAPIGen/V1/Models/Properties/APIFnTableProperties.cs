using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class APIFnTableProperties
    {
        [JsonProperty("OutputString")]
        public string OUTPUT_STRING { get; set; }
        [JsonProperty("OutputID")]
        public int OUTPUT_ID { get; set; }
        [JsonProperty("OutputDate")]
        public DateTime OUTPUT_DATE { get; set; }     
    }   
}
