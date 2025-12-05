using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Request
{
    public class DisbursalPaymentDtlRequest
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }

        public string checkbox { get; set; }
        [JsonProperty("DisbursalFromDt")]
        public string Disbursal_FROM_DT { get; set; }

        [JsonProperty("DisbursalToDt")]
        public string Disbursal_TO_DT { get; set; }

        [JsonProperty("BranchId")]
        public string branch_id { get; set; }
    }
}
