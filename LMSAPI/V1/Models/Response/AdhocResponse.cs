using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Response
{
    public class AdhocResponse:BaseResponse
    {
        public string outputMessage { get; set; }
    }
    public class AdhocChargeResponse:BaseResponse
    {
        public List<AdhocChargeProperties> chargeProperties { get; set; }
    }

    public class GetChrgDtlsResponse : BaseResponse
    {
        public List<GetChargeDtlsProperties> GetChrgDtlsProperties { get; set; }
    }





    public class GetResponse : BaseResponse
    {
        public List<GetProperties> get;
        [JsonProperty("amt")]
        public decimal amt { get; set; }
        [JsonProperty("chrge")]
        public string chrge { get; set; }
        [JsonProperty("chid")]
        public int chid { get; set; }
        [JsonProperty("mode")]
        public string mode { get; set; }
    }

    public class ViewerResponse : BaseResponse
    {
        public List<ViewerProperties> Viewer;
        [JsonProperty("amt")]
        public decimal amt { get; set; }
        [JsonProperty("chid")]
        public int chid { get; set; }
        [JsonProperty("chrge")]
        public string chrge { get; set; }
        [JsonProperty("mode")]
        public string mode { get; set; }

    }
    public class casetypeResponse : BaseResponse
    {
        [JsonProperty("amt")]
        public decimal amt { get; set; }
        [JsonProperty("chid")]
        public int chid { get; set; }
        [JsonProperty("chrge")]
        public string chrge { get; set; }

    }
    public class seizingResponse : BaseResponse
    {
        [JsonProperty("amt")]
        public decimal amt { get; set; }
        [JsonProperty("chid")]
        public int chid { get; set; }
        [JsonProperty("chrge")]
        public string chrge { get; set; }

    }
    public class legalchargesResponse : BaseResponse
    {
        public List<legalchargeProperties> legal;
    }

}
