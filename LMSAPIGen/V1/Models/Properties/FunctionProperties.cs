using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{
    public class FunctionProperties
    {    
        [JsonProperty("FunctionID")]
        public int FUNCTION_ID { get; set; }
        [JsonProperty("FunctionName")]
        public string FUNCTION_NAME { get; set; }
        [JsonProperty("Stage")]
        public string STAGE { get; set; }
    }
    public class TabProperties
    {
        [JsonProperty("TabID")]
        public int TAB_ID { get; set; }
        [JsonProperty("TabName")]
        public string TAB_NAME { get; set; }

    }
    public class ReportSectionProperties
    {
        [JsonProperty("SectionID")]
        public int SECTION_ID { get; set; }
        [JsonProperty("SectionName")]
        public string SECTION_NAME { get; set; }

    }
}
