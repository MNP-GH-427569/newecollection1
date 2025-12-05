using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class TransactionTypeProperties
    {
        [JsonProperty("TransactionTypeID")]
        public int TRANSACTION_TYPE_ID { get; set; }
        [JsonProperty("TransactionType")]
        public string TRANSACTION_TYPE { get; set; }      
    }
}
