using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Request
{
    public class AccrualReportRequest
    {      
        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date, ErrorMessage ="Please use valid date"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("ValueDt")]
        public DateTime VALUE_DT { get; set; }
      
    }
}
