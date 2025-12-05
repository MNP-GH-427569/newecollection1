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
    public class CustomerGroupRequest
    {

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = "Group code is required")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [MaxLength(6, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid group code")]
        [JsonProperty("GroupCode")]
        public string GROUP_CODE { get; set; }

        [Required(ErrorMessage = "Group Description is required")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [MaxLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Group Description")]
        [JsonProperty("GroupDescription")]
        public string GROUP_DESCRIPTION { get; set; }

   
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid Applicant exposure limit")]
        [JsonProperty("ApplicantExpLimit")]
        public int APPLICANT_EXPOSURE_LIMIT { get; set; }

       
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid multilier")]
        [JsonProperty("Multiplier")]
        public int MULTIPLIER { get; set; }

 
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid Group Exposure Limit")]
        [JsonProperty("GroupExposureLimit")]
        public int GROUP_EXPOSURE_LIMIT { get; set; }

 


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
     

        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid Group ID")]
        [JsonProperty("GroupID")]
        public int GROUP_ID { get; set; }


        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }      
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }
        

      

    }
}
