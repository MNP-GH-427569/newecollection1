using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class LatePaymentReportProperties
    {
        [JsonProperty("dueDate")]
        public string due_date { get; set; }
        [JsonProperty("dueType")]
        public string due_type { get; set; }
        [JsonProperty("dueAmount")]
        public string due_amount { get; set; }
        [JsonProperty("totalPenalty")]
        public string total_Penalty { get; set; }
        [JsonProperty("penaltyType")]
        public string penalty_type { get; set; }
        [JsonProperty("fromDate")]
        public string from_dt { get; set; }
        [JsonProperty("toDate")]
        public string to_dt { get; set; }
        [JsonProperty("noDays")]
        public string no_days { get; set; }
        [JsonProperty("penaltyRate")]
        public string penalty_rate { get; set; }
        [JsonProperty("overDueAmount")]
        public string overDue_amount { get; set; }
        [JsonProperty("LPPAmount")]
        public string LPP_amount { get; set; }

        [JsonProperty("LoanAccountNo")]
        public string loan_acc_no { get; set; }

    }
}
