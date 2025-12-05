using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class DealerImageProperties
    {
        [JsonProperty("dealer_id")]
        public int dealer_id { get; set; }

        [JsonProperty("image_id")]
        public int image_id { get; set; }

        [JsonProperty("image")]
        public byte[] image { get; set; }

    }
}
