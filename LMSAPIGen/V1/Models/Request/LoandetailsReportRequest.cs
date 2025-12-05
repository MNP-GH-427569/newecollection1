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
    public class LoandetailsReportRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public string Product_ID { get; set; }

        //[Required(ErrorMessage = "Firmid is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 3, ErrorMessage = "Please use valid firmid")]
        [JsonProperty("firmid")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = "From date is required")]
        //[DataType(DataType.Date, ErrorMessage = "Please use valid date"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("FromDt")]
        public string FROM_DT { get; set; }

        //[Required(ErrorMessage = "To date is required")]
        //[DataType(DataType.Date, ErrorMessage = "Please use valid date"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("ToDt")]
        public string TO_DT { get; set; }
    }
    public class SettlmentReportRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        //[JsonProperty("LoanId")]
        public string loan_ID { get; set; }

        //[Required(ErrorMessage = "Settlement date is required")]
        //[DataType(DataType.Date, ErrorMessage = "Please use valid date"), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [JsonProperty("SettlementDt")]
        public string SettlementDate { get; set; }
    }
    public class DealerLoanDataRequest
    {
        [JsonProperty("DealerId")]
        public string dealer_id { get; set; }
        public string checkbox { get; set; }

        [JsonProperty("LoanFromDt")]
        public string Loan_FROM_DT { get; set; }

        [JsonProperty("LoanToDt")]
        public string Loan_TO_DT { get; set; }

        [JsonProperty("PaidFromDt")]
        public string Paid_FROM_DT { get; set; }

        [JsonProperty("PaidToDt")]
        public string Paid_TO_DT { get; set; }
        [JsonProperty("BranchId")]
        public string branch_id { get; set; }
    }

}
