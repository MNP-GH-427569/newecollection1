using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class AllocationPriorityProperties
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("AllocationPriorityID")]
        public int ALLOCATION_PRIORITY_ID { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("Loan_ClassificationID")]
        public int LOAN_CLASSIFICATION_ID { get; set; }       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("Product")]
        public string PRODUCT { get; set; }
        [JsonProperty("LoanClassification")]
        public string LOAN_CLASSIFICATION { get; set; }
       

    }
}
