using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{
    public class FunctionEventProperties
    {    
        [JsonProperty("EventID")]
        public int EVENT_ID { get; set; }
        [JsonProperty("EventName")]
        public string EVENT_NAME { get; set; }      
    }
}
