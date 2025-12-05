using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties

{
    public class TypeMasterProperties
    {      
        [JsonProperty("TypeID")]
        public int TYPE_ID { get; set; }
        [JsonProperty("TypeName")]
        public string TYPE_NAME { get; set; }
        [JsonProperty("TableName")]
        public string TABLE_NAME { get; set; }
        [JsonProperty("ValueField")]
        public string VALUE_FIELD { get; set; }
        [JsonProperty("DisplayField")]
        public string DISPLAY_FIELD { get; set; }       

    }
}
