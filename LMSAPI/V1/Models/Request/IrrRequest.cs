using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class IrrRequest
    {
        [JsonProperty("Intrst_start_Dt")]
        [Required(ErrorMessage = "Date Required")]
        public string Intrst_start_Dt { get; set; }

        [JsonProperty("instll_start_Dt")]
        [Required(ErrorMessage = "Date Required")]
        public string instll_start_Dt { get; set; }

        [JsonProperty("emi")]
        public string emi { get; set; }

        [JsonProperty("loan_amount")]
        public string loan_amount { get; set; }

        [JsonProperty("tot_installment")]
        public string tot_installment { get; set; }
    }
}
