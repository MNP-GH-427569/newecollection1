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
    public class LoanGetDataRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]   
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }

        [Required(ErrorMessage = "Type ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 5, ErrorMessage = "Please use valid type id")]
        [JsonProperty("TypeID")]
        public int TYPE_ID { get; set; }

        [JsonProperty("ValueDate")]
        public string  valueDt { get; set; }
    }
   
    public class LoanGetDataRequest1
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }

        [Required(ErrorMessage = "Type ID is required")]
       // [Range(Constants.Ints.rangeValidatorFrom_1, 5, ErrorMessage = "Please use valid type id")]
        [JsonProperty("TypeID")]
        public int TYPE_ID { get; set; }

        [JsonProperty("ValueDate")]
        public string valueDt { get; set; }

        public int fore_percent { get; set; }

    }
    public class CheckDealerRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
    }
    public class FloreclousreRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string loanId { get; set; }
        public int userId { get; set; }
        [JsonProperty("FuturePrincipleDue")]
        public decimal future_principle_due { get; set; }
        [JsonProperty("PrincipleDueEmi")]
        public decimal principle_due_on_emi { get; set; }
        [JsonProperty("InterestDueEmi")]
        public decimal intrest_due_on_emi { get; set; }
        [JsonProperty("InterestDuePeriod")]
        public decimal intrest_due_gap_period { get; set; }
        [JsonProperty("ChargePaid")]
        public decimal charges_paid { get; set; }
        [JsonProperty("ChargeDue")]
        public decimal charge_due { get; set; }
        [JsonProperty("ForcloserCharge")]
        public decimal forcloser_charges { get; set; }
        [JsonProperty("UnrealizedReceipt")]
        public decimal unrealized_receipts { get; set; }



    }
    public class CollectionBulkRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        public string userId { get; set; }

        public int branchId { get; set; }
        public int paymentmodeId { get; set; }
        public int ledgerId { get; set; }
        public int subledgerId { get; set; }

        public List<BulkCollection> collections { get; set; }
        public string valueDt { get; set; }
        public string InstrumentReferenceNumber { get; set; }
        // [Required(ErrorMessage = "Excel Name is required")]
        //[JsonProperty("ExcelName")]
        public string ExcelName { get; set; }
        //public string ExcelName { get; set; }


    }
    public class BulkCollection
    {
        public string loanId { get; set; }
        public string custId { get; set; }
        public decimal collAmt { get; set; }
        public string ReceiptNo { get; set; }
        public string LoanAccountNumber { get; set; }
        public string PaymentMode { get; set; }
        public string ReceiptPurpose { get; set; }
        public string Status { get; set; }
        public string BounceCancelReason { get; set; }
        public string BounceCancelDate { get; set; }
        public string Remarks { get; set; }
        public string DEPOSITDATE { get; set; }
        public string RECORDNO { get; set; }
        public string TRANSACTIONDATE { get; set; }
        public string ACCNO { get; set; }
        public string InstrumentReferenceNumber { get; set; }
    }

    public class SettlmentChargeRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }

        
        [JsonProperty("BranchID")]
        public int BranchID { get; set; }
        [JsonProperty("InputData")]
        public string InputData { get; set; }


    }
}
