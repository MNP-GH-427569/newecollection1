using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class BankMasterProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("BankID")]
        public int BANK_ID { get; set; }       
        [JsonProperty("BankName")]
        public string BANK_NAME { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
    }
}
