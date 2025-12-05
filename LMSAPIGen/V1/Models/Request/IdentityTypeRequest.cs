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
    public class IdentityTypeRequest
    {
   

        [Required(ErrorMessage = "Identity type is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid identity type")]
        [JsonProperty("IdentityType")]
        public string IDENTITY_TYPE { get; set; }

        [Required(ErrorMessage = "Validity is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage ="Please use valid data")]     
        [JsonProperty("Validity")]
        public int VALIDITY { get; set; }

        [Required(ErrorMessage ="Maxlength is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid maxlength")]
        [JsonProperty("Maxlength")]
        public int MAXLENGTH { get; set; }

        [Required(ErrorMessage = "Datatype is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid datatype")]
        [JsonProperty("DataType")]
        public int DATA_TYPE { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]     
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = "Please enter identity type details")]
        public List< IdentityTypeDetailRequest>IDENTITY_DETAILS { get; set; }

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid identity type id")]      
        [JsonProperty("IdentityTypeID")]
        public int IDENTITY_TYPE_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
    public class IdentityTypeDetailRequest
    {
        [Required(ErrorMessage = "Used for is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid used for data")]
        [JsonProperty("UsedFor")]
        public int USED_FOR { get; set; }

    }
}
