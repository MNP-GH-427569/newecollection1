using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Request
{
    public class InstrumentRealisationRequest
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

        [Required(ErrorMessage = "Module id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid module id")]
     
        [JsonProperty("moduleID")]
        public int MODULE_ID { get; set; }

            
        [Required(ErrorMessage = "Loan details is required")]
        [JsonProperty("LoanDetails")]
        public string LOAN_DETAILS { get; set; }
        
        [Required(ErrorMessage = "User Id is required")]
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }
        #endregion

    }
    public class InstrumentBulkRealisationRequest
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

        [Required(ErrorMessage = "Module id is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid module id")]

        [JsonProperty("moduleID")]
        public int MODULE_ID { get; set; }

        [Required(ErrorMessage = "User Id is required")]
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }
        [JsonProperty("PaymentModeId")]
        public string paymentId { get; set; }
        public List<BulkRealisationRequest> realisationRequest { get; set; }
        [JsonProperty("ExcelName")]
        public string ExcelName { get; set; }
        #endregion
    }
    public class BulkRealisationRequest
    {
      
        public string custId { get; set; }
        public string instrumentDt { get; set; }
        public string loanId { get; set; }
        public string collectionType { get; set; }
        public int collectionId { get; set; }
        public decimal collectionAmt { get; set; }
        public string effectiveDt { get; set; }
        public string reasonCode { get; set; }
        public string remarks { get; set; }
        public string receiptNo { get; set; }
        public string instruRefNo { get; set; }
        public string receiptPurpose { get; set; }
        public string bounceCancelDt { get; set; }
        public string depositBankAcc { get; set; }

    }
}
