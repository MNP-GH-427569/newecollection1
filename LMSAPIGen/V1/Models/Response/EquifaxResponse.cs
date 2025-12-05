using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using APIBaseClassLibrary.V1.Models.Response;

namespace LMSAPIGen.V1.Models.Response
{
    public class EquifaxResponse  : BaseResponse
    {
        [JsonProperty("colour")]
        public string colour { get; set; }
    }
}
