using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanSearchProperties
    {
        

        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("Classification")]
        public string CLASSIFICATION { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
         [JsonProperty("ApplicationID")]
        public string APPLICATION_ID { get; set; }
    }
}
