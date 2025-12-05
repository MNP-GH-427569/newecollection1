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
    public class IndustryRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]      
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Industry is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid industry")]
        [JsonProperty("Industry")]
        public string INDUSTRY_NAME { get; set; }

        [Required(ErrorMessage = "Economic Sector is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = "Please use valid economic sector")]       
        [JsonProperty("EconomicSectorID")]
        public int ECONOMIC_SECTOR { get; set; }

        [Required(ErrorMessage = "Industry negative or not is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid negative industry or not")]     
        [JsonProperty("IsIndustryNegative")]
        public int IS_INDUSTRY_NEGATIVE { get; set; }

       

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]     
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
     

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid industry id")]      
        [JsonProperty("IndustryID")]
        public int INDUSTRY_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
}
