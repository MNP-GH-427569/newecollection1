using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Request
{
    public class ClosedloanGetdetailRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }

        [Required(ErrorMessage = "Type ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 5, ErrorMessage = "Please use valid type id")]
        [JsonProperty("TypeID")]
        public int TYPE_ID { get; set; }

        [JsonProperty("ValueDate")]
        public string valueDt { get; set; }
      
    }
}
