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
    public class APIFunctionRequest
    {
 
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [JsonProperty("ModuleID")]
        public int MODULE_ID { get; set; }

        [JsonProperty("InputData")]
        public string INPUT_DATA { get; set; }     

        [JsonProperty("FunctionID")]
        public int FUNCTION_ID { get; set; }
    }
}
