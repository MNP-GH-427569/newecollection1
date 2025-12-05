using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class AccountStatementProperties
    {
        [JsonProperty("Transid")]
        public int TRANSID { get; set; }
        [JsonProperty("Tradt")]
        public string TRADT { get; set; }
        [JsonProperty("Valuedt")]
        public string VALUEDT { get; set; }
        [JsonProperty("Descr")]
        public string DESCRIPTION { get; set; }
        [JsonProperty("Debit")]
        public decimal DEBIT { get; set; }
        [JsonProperty("Credit")]
        public decimal CREDIT { get; set; }

        [JsonProperty("Balance")]
        public decimal BALANCE { get; set; }
    }
    public class DocumentReceivedProperties
    {
        [JsonProperty("OriginalRcvd")]
        public string ORIGINAL_RCVD { get; set; }
        [JsonProperty("originalrcvddt")]
        public string ORIGINAL_RCVDDT { get; set; }
        [JsonProperty("CopyRcvd")]
        public string COPYRCVD { get; set; }
        [JsonProperty("CopyRcvddt")]
        public string COPYRCVDDT { get; set; }
        [JsonProperty("DocumentId")]
        public string Document_id { get; set; }
        [JsonProperty("DocumentName")]
        public string Document_Name { get; set; }
    }
    public class DcoumentPendingProperties
    {
        [JsonProperty("DocumentId")]
        public string Document_id { get; set; }
        [JsonProperty("DocumentName")]
        public string Document_Name { get; set; }
    }
}
