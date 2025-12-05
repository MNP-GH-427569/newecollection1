using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{
    public class RoleFunctionProperties
    {    
        [JsonProperty("FunctionID")]
        public int FUNCTION_ID { get; set; }
        [JsonProperty("FunctionName")]
        public string FUNCTION_NAME { get; set; }
        [JsonProperty("RouterLink")]
        public string ROUTER_LINK { get; set; }
        [JsonProperty("Href")]
        public string HREF { get; set; }
        [JsonProperty("HasSubMenu")]
        public string HAS_SUB_MENU { get; set; }
        [JsonProperty("ParentID")]
        public int PARENT_ID { get; set; }
        [JsonProperty("Icon")]
        public string ICON { get; set; }       
    }
}
