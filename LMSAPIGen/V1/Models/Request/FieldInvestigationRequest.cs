using LMSAPIGen.V1.Models.Properties;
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
    public class FieldInvestigationRequest
    {
       

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ApplicationID")]
        public int Application_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        //[JsonProperty("FieldInvestigationID")]
        //public int FieldInvestigation_ID { get; set; }
        

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Customer)]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.Customer)]
        //[StringLength(Constants.Ints.custidLength, ErrorMessage = Invalid.Customer)]
        //[MinLength(Constants.Ints.custidLength, ErrorMessage = Invalid.Customer)]
        //[MaxLength(Constants.Ints.custidLength, ErrorMessage = Invalid.Customer)]
        //[JsonProperty("CustID")]
        //public string custID { get; set; }

        [Required(ErrorMessage = "Verification Type is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Verification Type")]
        [JsonProperty("VerificationType")]
        public List<FeildInvestigaionProperties> verification { get; set; }

        [Required(ErrorMessage = "Verification Agency is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Verification Agency")]
        [JsonProperty("Agency")]
        public int Agency { get; set; }



        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]

        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

      
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
       

    }
}
