using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class DocumentChkDtlsProperties
    {
        [JsonProperty("DocumentID")]
        public int DOCUMENT_ID { get; set; }

        [JsonProperty("Days")]
        public int DAYS { get; set; }

        [JsonProperty("Document")]
        public string DOCUMENT_NAME { get; set; }
    }
}
