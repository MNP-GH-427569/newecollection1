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

    public class ChequeRegisterRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public string FirmId { get; set; }
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public string BranchId { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        //[StringLength(16, ErrorMessage = Invalid.validName)]
        [JsonProperty("RefID")]
        public string RefId { get; set; }
    }
    public class ChequeUpdateRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FirmId { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public int BranchId { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(16, ErrorMessage = Invalid.validName)]
        [JsonProperty("RefID")]
        public string RefId { get; set; }

        [JsonProperty("ChequeNo")]
        public string Chequeno { get; set; }
        [JsonProperty("TRANSID")]
        public int TRANS_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(200, ErrorMessage = Invalid.validName)]
        [JsonProperty("Reason")]
        public string reason { get; set; }
        public string EnterBy { get; set; }

    }
}
