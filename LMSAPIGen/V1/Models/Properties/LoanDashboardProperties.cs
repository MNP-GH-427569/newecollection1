using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanDashboardProperties
    {
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("ProductName")]
        public string PRODUCT_NAME { get; set; }      
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("LoanStatus")]
        public string LOAN_STATUS { get; set; }
        [JsonProperty("ApplicationId")]
        public string application_id { get; set; }
        [JsonProperty("RequestedDate")]
        public string RequestedDate { get; set; }
        [JsonProperty("Requestedby")]
        public string Requestedby { get; set; }
    }
}
