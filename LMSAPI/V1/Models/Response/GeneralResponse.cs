using APIBaseClassLibrary.V1.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class GeneralResponse
    {

    }
    public class DetailsByLoginResponse : BaseResponse
    {
        [JsonProperty("Product_id")]
        public int Product_id { get; set; }
    }
}
