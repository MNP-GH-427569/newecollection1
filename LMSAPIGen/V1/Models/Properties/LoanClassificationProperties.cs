using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanClassificationProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("LoanClassificationID")]
        public int LOAN_CLASSIFICATION_ID { get; set; }
        [JsonProperty("LoanClassificationName")]
        public string LOAN_CLASSIFICATION_NAME { get; set; }
        [JsonProperty("LoanClassificationCode")]
        public string LOAN_CLASS_CODE { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
    }
}
