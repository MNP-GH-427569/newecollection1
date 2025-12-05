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
    public class EmployeeDataRequest
    {      
        //[Required(ErrorMessage = "Supervisor id is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid supervisor id")]
        [JsonProperty("SupervisorID")]
        public string SUPERVISOR_ID { get; set; }
      
    }
}
