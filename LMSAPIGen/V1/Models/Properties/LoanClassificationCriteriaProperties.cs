using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanClassificationCriteriaProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("LoanClassCriteriaName")]
        public string LOAN_CLASS_CRITERIA_NAME { get; set; }

        [JsonProperty("LoanClassCriteriaID")]
        public int LOAN_CLASS_CRITERIA_ID { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }        
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("Product")]
        public string PRODUCT { get; set; }       
    }
}
