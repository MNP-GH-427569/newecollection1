using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class DocumentChkLstProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
    

        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        [JsonProperty("DocumentChkListName")]
        public string DOCUMENT_CHECK_LIST_NAME { get; set; }

        [JsonProperty("TransactionTypeID")]
        public int TRANSACTION_TYPE_ID { get; set; }

        
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [JsonProperty("DocumentChkListID")]
        public int DOCUMENT_CHECK_LIST_ID { get; set; }     

        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }

    
    }
}
