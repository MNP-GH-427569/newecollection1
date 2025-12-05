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
    public class BankBranchDetailsRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid branch")]
        [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("Branch")]
        public string BRANCH { get; set; }

        [Required(ErrorMessage = "IFSC code is required")]       
        [RegularExpression(Constants.Strings.ifsccodeFormat, ErrorMessage = "Please use valid ifsc code")]
        [StringLength(12, ErrorMessage = Invalid.validName)]
        [JsonProperty("IfscCode")]
        public string IFSC_CODE { get; set; }

        
        [JsonProperty("BankBranchID")]
        public int BANK_BRANCH_ID { get; set; }

    }
}
