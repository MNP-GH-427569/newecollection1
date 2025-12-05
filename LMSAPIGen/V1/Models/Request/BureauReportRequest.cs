using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;

namespace LMSAPIGen.V1.Models.Request
{
    public class BureauReportRequest
    {
        [Required(ErrorMessage = "Date required")]
        [JsonProperty("FromDate")]
        public string FromDate { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [JsonProperty("ToDate")]
        public string ToDate { get; set; }

        [JsonProperty("Type")]
        public string Type { get; set; }
    }
}
