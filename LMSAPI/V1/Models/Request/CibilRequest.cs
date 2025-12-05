using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using LMSAPI.V1.Models.Properties;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Request
{
    public class CibilRequest
    {
        [JsonProperty("flag")]
        [Required(ErrorMessage = "Required")]
        public int flag { get; set; }

        [JsonProperty("jsonContent")]
        [Required(ErrorMessage = "Required")]
        public object jsonContent { get; set; }

        [JsonProperty("BureauScore")]
        [Required(ErrorMessage = "Required")]
        public string BureauScore { get; set; }


       // [JsonProperty("xmlContent")]
       //// [Required(ErrorMessage = "Required")]
       // public XmlDocument xmlContent { get; set; }

    }
}
