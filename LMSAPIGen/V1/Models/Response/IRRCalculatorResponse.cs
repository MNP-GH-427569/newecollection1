using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Response
{
    public class IRRCalculatorResponse : BaseResponse
    {
        [JsonProperty("IRRAMOUNT")]
        public decimal irr_Amount { get; set; }

    }
}
