using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Properties
{
    public class FeildInvestigaionProperties
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Customer)]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.Customer)]
        [StringLength(Constants.Ints.custidLength, ErrorMessage = Invalid.Customer)]
        [MinLength(Constants.Ints.custidLength, ErrorMessage = Invalid.Customer)]
        [MaxLength(Constants.Ints.custidLength, ErrorMessage = Invalid.Customer)]
        [JsonProperty("CustID")]
        public string custID { get; set; }

        [Required(ErrorMessage = "Verification Type is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Verification Type")]
        [JsonProperty("VerificationType")]
        public int verification_type { get; set; }

    }
}
