using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class DealerProductProperties
    {                   
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }       
        [JsonProperty("ProductName")]
        public string PRODUCT_NAME { get; set; }
    }
    public class DealerCreditProperties
    {
        [JsonProperty("CreditPeriod")]
        public int CREDIT_PERIOD { get; set; }
        [JsonProperty("CreditAmount")]
        public decimal CREDIT_AMOUNT { get; set; }
    }
    public class DealerPartnerProperties
    {      
        [JsonProperty("PartnerName")]
        public string PARTNER_NAME { get; set; }
    }
}
