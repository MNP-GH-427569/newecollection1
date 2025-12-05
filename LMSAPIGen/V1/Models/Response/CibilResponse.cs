using APIBaseClassLibrary.V1.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class CibilResponse :BaseResponse
    {
        [JsonProperty("colour")]
        public string colour { get; set; }
    }
}
