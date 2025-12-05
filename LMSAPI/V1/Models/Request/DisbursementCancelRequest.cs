using LMSAPI.V1.Models.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class DisbursementCancelRequest
    {
        [JsonProperty("firmId")]
        public int FirmId { get; set; }
        [JsonProperty("branchId")]
        public int BranchId { get; set; }
        [JsonProperty("LoanId")]
        public string LoanId  { get; set; }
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
        public int  Flag { get; set; }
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
        public int FIRM_ID { get; set; }
        [JsonProperty("Product_ID")]
        public int Product_ID { get; set; }
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("BranchID")]
        public int BranchID { get; set; }
        [JsonProperty("InputData")]
        public string InputData { get; set; }

    }
    public class getLCRApprovalDtlRequest
    {
        public string loan_id { get; set; }

    }

}
