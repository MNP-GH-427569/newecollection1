using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class ApprovalRequest
    {
        [JsonProperty("UserId")]
        public string UserId { get; set; }

        [JsonProperty("FunctionId")]
        public string FunctionId { get; set; }

        [JsonProperty("FirmId")]
        public int FirmId { get; set; }

        [JsonProperty("BranchId")]
        public int BranchId { get; set; }

        [JsonProperty("ProductId")]
        public int ProductId { get; set; }

        [JsonProperty("OptionId")]
        public int OptionId { get; set; }
    }
}
