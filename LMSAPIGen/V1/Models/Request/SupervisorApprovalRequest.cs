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
    public class SupervisorApprovalRequest
    {


        #region Declaration     
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(-1, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [Required(ErrorMessage ="Proposal ID is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid proposal id")]
        [JsonProperty("ProposalID")]
        public string PROPOSAL_ID { get; set; }

       
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.EnteredBy)]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [Required(ErrorMessage = "Supervisor id is required")]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid supervisor id")]
        [JsonProperty("SupervisorID")]
        public string SUPERVISOR_ID { get; set; }
        #endregion
    } 
}
