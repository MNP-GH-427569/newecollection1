using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Request
{
    public class EquifaxRequest
    {
        [JsonProperty("equifaxScore")]
        public string equifaxScore { get; set; }

        [JsonProperty("history_value")]
        public List<History48Properties> history_value { get; set; }

    }
}
