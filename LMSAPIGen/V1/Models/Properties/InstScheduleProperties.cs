using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class InstScheduleProperties
    {
        [JsonProperty("ClosingBalance")]
        public int CLOSING_BALANCE { get; set; }
        [JsonProperty("InstallmentNo")]
        public int INSTALLMENT_NO { get; set; }
        [JsonProperty("InstallmentAmount")]
        public int INSTALLMENT_AMOUNT { get; set; }
        [JsonProperty("PrincipleAmount")]
        public decimal PRINCIPLE_AMOUNT { get; set; }
        [JsonProperty("InterestAmount")]
        public decimal INTEREST_AMOUNT { get; set; }
        [JsonProperty("IRR")]
        public decimal IRR { get; set; }
        [JsonProperty("VAP")]
        public int VAP { get; set; }
        [JsonProperty("DUEDATE")]
        public string due_date { get; set; }
    }
}
