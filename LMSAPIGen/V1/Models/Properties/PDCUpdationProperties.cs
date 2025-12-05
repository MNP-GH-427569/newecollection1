using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class PDCUpdationProperties
    {
        [JsonProperty("Level")]
        public int INSTNO { get; set; }           
    }
}
