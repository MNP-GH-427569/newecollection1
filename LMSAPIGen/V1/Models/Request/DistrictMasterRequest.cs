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
    public class DistrictMasterRequest
    {
     

        [Required(ErrorMessage = "District name is required")]
        [JsonProperty("DistrictName")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid district name")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [MaxLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        public string DISTRICT_NAME { get; set; }

        
        [Required(ErrorMessage = "State is required")]       
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid state name")]
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }
       

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid district id")]       
        [JsonProperty("DistrictID")]
        public int DISTRICT_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }
    }
}
