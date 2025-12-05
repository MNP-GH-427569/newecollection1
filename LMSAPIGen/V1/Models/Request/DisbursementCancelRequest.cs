using LMSAPIGen.V1.Models.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class DisbursementCancelRequest
    {
        [JsonProperty("firmId")]
        public int FirmId { get; set; }
        [JsonProperty("branchId")]
        public int BranchId { get; set; }
        [JsonProperty("LoanId")]
        public string LoanId { get; set; }
        [JsonProperty("ModuleId")]
        public string ModuleId { get; set; }
        [JsonProperty("enteredBy")]
        public string EnteredBy { get; set; }
        [JsonProperty("functionId")]
        public int functionId { get; set; }
        [JsonProperty("productId")]
        public int productId { get; set; }
        [JsonProperty("inputdata")]
        public string inputdata { get; set; }
        [JsonProperty("Flag")]
        public int Flag { get; set; }
        public List<LoanCancellationRefundProperties> LoanCancellationRefundList { get; set; }
    }
    public class DisbursementCancelGetRequest
    {
        [JsonProperty("firmId")]
        public int FirmId { get; set; }
        [JsonProperty("branchId")]
        public int BranchId { get; set; }
        [JsonProperty("LoanId")]
        public string LoanId { get; set; }

    }
    public class LoanCancellationRefundGetRequest
    {
        [JsonProperty("FIRM_ID")]
        public string FIRM_ID { get; set; }
        [JsonProperty("Product_ID")]
        public string Product_ID { get; set; }
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("BranchID")]
        public string BranchID { get; set; }
        [JsonProperty("InputData")]
        public string InputData { get; set; }

    }
    public class DDUpdateRequest
    {
        [JsonProperty("Loanid")]
        public string Loanid { get; set; }
        [JsonProperty("firmId")]
        public string firmId { get; set; }
        [JsonProperty("branchid")]
        public string branchid {get;set;}
        [JsonProperty("product")]
        public string product { get; set; }
        [JsonProperty("flag")]
        public string flag { get; set; }
        [JsonProperty("status")]
        public string status { get; set; }
        [JsonProperty("functionId")]
        public string functionId { get; set; }
        [JsonProperty("userId")]
        public string userId { get; set; }

    }
}
