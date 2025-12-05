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
    public class UpdateDealerRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid dealer id")]
        [JsonProperty("DealerID")]
        public int DEALER_ID { get; set; }

        [Required(ErrorMessage = "Required")]
        [JsonProperty("ProductId")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Required")]
        [JsonProperty("Status")]
        public int Status { get; set; }

        [Required(ErrorMessage = "Required")]
        [JsonProperty("Enter_by")]
        public string Enter_by { get; set; }

        public string REMARKS { get; set; }
    }
}
