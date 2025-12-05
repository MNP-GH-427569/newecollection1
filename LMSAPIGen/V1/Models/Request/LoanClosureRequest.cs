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
    public class LoanClosureRequest
    {
        #region Declaration
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("firmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("branchID")]
        public int BRANCH_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(16, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


        [Required(ErrorMessage = "Transaction Id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid transaction id")]
        [JsonProperty("TransID")]
        public int TRANS_ID { get; set; }

        [Required(ErrorMessage = "Transaction date is required")]
        [JsonProperty("TransDate")]
        public DateTime TRANS_DATE { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid amount")]
        [JsonProperty("TransAmt")]
        public decimal TRANS_AMT { get; set; }


        [Required(ErrorMessage = "Enterd By is required")]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [Required(ErrorMessage = "Remarks Id is required")]
        [JsonProperty("Remark_ID")]
        public int REMARKS_ID { get; set; }

        //  [Required(ErrorMessage = "Remarks text is required")]
        [JsonProperty("Remark_Text")]
        public string REMARKS_TEXT { get; set; }
        #endregion
    }

    public class LoanClosureGetRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        //[StringLength(Constants.Ints.keyLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("FirmID")]
        public int FirmID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        //[StringLength(Constants.Ints.keyLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string Loan_ID { get; set; }

        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid waiver amount")]
        [JsonProperty("waiveramount")]
        public decimal WAIVER_AMOUNT { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]

        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        [JsonProperty("Cur_Date")]
        public string Cur_Date { get; set; }

        //[Required(ErrorMessage = "User id is required")]
        //[Range(1, int.MaxValue, ErrorMessage = "please use valid user id")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = "Invalid user id")]
        //[JsonProperty("UserID")]
        //public string USER_ID { get; set; }
    }
    public class LoanClosureApprovalRequest
    {
        #region Declaration
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("firmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("branchID")]
        public int BRANCH_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(16, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


        [Required(ErrorMessage = "Request Id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid request id")]
        [JsonProperty("ReqID")]
        public int REQ_ID { get; set; }

        [Required(ErrorMessage = "Approve status is required")]
        [Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid status")]
        [JsonProperty("ApproveStatus")]
        public int APPROVE_STATUS { get; set; }

        [Required(ErrorMessage = "Enterd By is required")]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [Required(ErrorMessage = "Remark ID is required")]
        [JsonProperty("Approved_remark_id")]
        public string APPROVED_REMARK_ID { get; set; }

        // [Required(ErrorMessage = "Remark Text is required")]
        [JsonProperty("Approved_remark_text")]
        public string APPROVED_REMARKS_TEXT { get; set; }
        #endregion
    }
    public class LoanClosureApprovalGetRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FIRM_ID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("Product_ID")]
        public int Product_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BRANCH_ID")]
        public int BRANCH_ID { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Please use valid enter by")]
        public string UserId { get; set; }
        public int FunctionID { get; set; }
    }
}
