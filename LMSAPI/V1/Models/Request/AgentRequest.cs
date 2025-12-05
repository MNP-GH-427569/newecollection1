using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class AgentRequest
    {
        [Required(ErrorMessage = "required")]
        [JsonProperty("AGENCY_ID")]
        public string AGENCY_ID { get; set; }
    }
}
