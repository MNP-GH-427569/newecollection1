using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class PasswordProperties
    {
        [JsonProperty("CURRENT_PASSWORD")]
        public string CURRENT_PASSWORD { get; set; }
        [JsonProperty("PASSWORD1")]
        public string PASSWORD1 { get; set; }
        [JsonProperty("PASSWORD2")]
        public string PASSWORD2 { get; set; }
        [JsonProperty("PASSWORD3")]
        public string PASSWORD3 { get; set; }
        [JsonProperty("PASSWORD4")]
        public string PASSWORD4 { get; set; }
        

    }
}
