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
    public class PDCUpdateRequest
    {


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]     
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        
        [JsonProperty("ModifiedBy")]
        public string MODIFIED_BY { get; set; }

    }
    public class PDCAddRequest
    {
        public int firmId { get; set; }
        public int branchId { get; set; }
        public int moduleId { get; set; }
        public string inputData { get; set; }
        public string userId { get; set; }
    }
}
