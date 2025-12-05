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
    public class StateMasterRequest
    {
        [Required(ErrorMessage ="State code is required")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [MaxLength(6, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid state code")]
        [JsonProperty("StateCode")]
        public string STATE_CODE { get; set; }

        [Required(ErrorMessage = "State name is required")]
        [JsonProperty("StateName")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid state name")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [MaxLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        public string STATE_NAME { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Country)]       
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Country)]
        [JsonProperty("CountryID")]
        public int COUNTRY_ID { get; set; }

        [Required(ErrorMessage = "GST State code is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid role description")]
        [StringLength(2, ErrorMessage = Invalid.validName)]
        [MaxLength(2, ErrorMessage = Invalid.validName)]
        [JsonProperty("GSTStateCode")]
        public string GST_STATE_CODE { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]       
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid state id")]       
        [JsonProperty("StateID")]
        public int STATE_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }
    }
}
