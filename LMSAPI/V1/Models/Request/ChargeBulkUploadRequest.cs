using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;


namespace LMSAPI.V1.Models.Request
{
    public class ChargeBulkUploadRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Invalid Firm ID")]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        public string userId { get; set; }
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int branchId { get; set; }
        public string excelName { get; set; }

        public List<ChargeBulk> chargeBulk { get; set; }

    }
    public class ChargeBulkUploadRequest1
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Invalid Firm ID")]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        public string userId { get; set; }
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int branchId { get; set; }
        public string excelName { get; set; }
        public int excel_id { get; set; }
        public int flag { get; set; }
        public int approval_status { get; set; }

        public List<ChargeBulk> chargeBulk { get; set; }

    }

    public class GetUploadeddataRequest
    {
        public int flag { get; set; }
        public int excel_id { get; set; }

    }
    public class ChargeBulk
    {
        [Required(ErrorMessage = "Loan No is required")]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid loan no")]
        public string loanId { get; set; }
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string custId { get; set; }
        public int accNo { get; set; }
        //  [RegularExpression(@"^[C|D]{1}$", ErrorMessage ="Invalid Transaction Type")]
        public string accType { get; set; }
        [Required(ErrorMessage = "Collection Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Collection Amount")]
        [JsonProperty("CollectionAmt")]
        public decimal collAmt { get; set; }

        public string RECORD_NUMBER { get; set; }

        public string BUSINESS_PARTNER { get; set; }
        [RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string REC_PAY_CHARGECODE { get; set; }
        public decimal REC_PAY_AMT { get; set; }

        //[Required]
        //[DataType(DataType.Date)]
        //[DisplayFormat(DataFormatString = "{0:DD/MM/YYYY}")]
        //[RegularExpression("^([0]?[0-9]|[12][0-9]|[3][01])[./-]([0]?[1-9]|[1][0-2])[./-]([0-9]{4}|[0-9]{2})$", ErrorMessage = Invalid.REC_PAY_AMT)]

        //[DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd/mm/yyyy}", ApplyFormatInEditMode = true)]
        //[DataType(DataType.Date), DisplayFormat(DataFormatString = "{dd/mm/yyyy}", ApplyFormatInEditMode = true)]
        // [DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd/mm/yyyy}", ApplyFormatInEditMode = true)]

        public string REC_PAY_DATE { get; set; }

        public string REMARK { get; set; }
        public string REASON { get; set; }

    }

    public class ChargeBulkUploadRequest2
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Invalid Firm ID")]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        public string userId { get; set; }
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int branchId { get; set; }
        public string excelName { get; set; }
        public int excel_id { get; set; }
        public int flag { get; set; }
        public int approval_status { get; set; }

        public List<ChargeBulk1> chargeBulk { get; set; }

    }


    public class ChargeBulk1
    {
        [Required(ErrorMessage = "Loan No is required")]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid loan no")]
        public string loanId { get; set; }

       // public string ledger { get; set; }
        public string subcode { get; set; }
       // public string product_id { get; set; }
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string custId { get; set; }
        public int accNo { get; set; }
        //  [RegularExpression(@"^[C|D]{1}$", ErrorMessage ="Invalid Transaction Type")]
        public string accType { get; set; }
        [Required(ErrorMessage = "Collection Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Collection Amount")]
        [JsonProperty("CollectionAmt")]
        public decimal collAmt { get; set; }

        public string RECORD_NUMBER { get; set; }

        public string BUSINESS_PARTNER { get; set; }
        [RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string REC_PAY_CHARGECODE { get; set; }
        public decimal REC_PAY_AMT { get; set; }

        //[Required]
        //[DataType(DataType.Date)]
        //[DisplayFormat(DataFormatString = "{0:DD/MM/YYYY}")]
        //[RegularExpression("^([0]?[0-9]|[12][0-9]|[3][01])[./-]([0]?[1-9]|[1][0-2])[./-]([0-9]{4}|[0-9]{2})$", ErrorMessage = Invalid.REC_PAY_AMT)]

        //[DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd/mm/yyyy}", ApplyFormatInEditMode = true)]
        //[DataType(DataType.Date), DisplayFormat(DataFormatString = "{dd/mm/yyyy}", ApplyFormatInEditMode = true)]
        // [DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd/mm/yyyy}", ApplyFormatInEditMode = true)]

        public string REC_PAY_DATE { get; set; }

        public string REMARK { get; set; }
        public string REASON { get; set; }

    }


}
