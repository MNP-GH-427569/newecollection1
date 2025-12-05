using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Request
{
    public class WaiverRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public string BRANCH_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ApplicationID")]
        public string Application_ID { get; set; }


    }
    public class WaiverBranchRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }



    }
    public class WaiverCustRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public string BRANCH_ID { get; set; }

    }
    public class WaiverPaymentRequest
    {

        public List<waiverapprovalproperties> waivedataList { get; set; }


    }

    public class WaiverChargeRequest
    {
        [JsonProperty("LoanId")]
        public string LoanId { get; set; }
        [JsonProperty("ChargeId")]
        public string ChargeId { get; set; }
    }
    public class WaiverEntryRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public string BRANCH_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("LoanID")]
        public string LoanID { get; set; }


    }
    public class CommonReasonRequest
    {

        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("ProductId")]
        public string PRODUCT_ID { get; set; }
        [JsonProperty("ReasonId")]
        public string ReasonId { get; set; }
    }
    public class waiverpostRequest
    {
        [JsonProperty("FirmID")]
        public int FirmID { get; set; }
        [JsonProperty("BranchID")]
        public int BranchID { get; set; }
        [JsonProperty("UserID")]
        public string UserID { get; set; }
        public List<waivedataProperties> waivedataList { get; set; }
        public string ATTACHEMENT { get; set; }
        public string attachement_ext { get; set; }
        public string attachement_type { get; set; }
        public string attachement_name { get; set; }
        public int flag { get; set; }
        public string loanid { get; set; }
    }
}
