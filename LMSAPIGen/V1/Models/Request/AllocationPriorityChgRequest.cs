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
    public class AllocationPriorityChgRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Charges)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Charges)]
      
        [JsonProperty("ChargeID")]
        public int CHARGE_ID { get; set; }

        [Required(ErrorMessage = "Priority is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "please use valid priority")]
       
        [JsonProperty("Priority")]
        public int PRIORITY { get; set; }
       
    }
}
