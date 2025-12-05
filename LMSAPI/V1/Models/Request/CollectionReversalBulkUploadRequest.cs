using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Request
{
    public class CollectionRevBulkUploadRequest
    {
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

        [Required(ErrorMessage = "Enter By is required")]
        [JsonProperty("EnterBy")]
        public string EnterBy { get; set; }

        //[Required(ErrorMessage = "Excel Name is required")]
        [JsonProperty("ExcelName")]
        public string ExcelName { get; set; }
        public List<CollectionReversalBulk> CollectionReversalBulk { get; set; }

    }
    public class CollectionReversalBulk
    {
        public int TransId { get; set; }
        public string LoanId { get; set; }
        public int RecordNo { get; set; }
        public string TransactionValueDate { get; set; }
        public string DepositDate { get; set; }
        public string InstrumentReferenceNo { get; set; }
        public string ReceiptNo { get; set; }
        public string LoanAcctNo { get; set; }
        public string PaymentMode { get; set; }
        public decimal CollectionAmt { get; set; }
        public string ReceiptPurpose { get; set; }
        public string Status { get; set; }
        public string BounceCancelReason { get; set; }
        public string BounceCancelDate { get; set; }
        public string Remarks { get; set; }
        public string DepositBankAcctNo { get; set; }
    }
}
