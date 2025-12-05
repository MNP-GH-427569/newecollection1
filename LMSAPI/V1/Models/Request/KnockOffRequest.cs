using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.Models.Request
{
    public class KnockOffRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        public int BRANCH_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        public int PRODUCT_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        public string LOAN_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        public string LOAN_ID2 { get; set; }
        public int AutoFlag { get; set; }

        public string CHARGE_DTLS { get; set; }
        // public string ASSET_ID { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        public decimal TRANS_AMT { get; set; }

        [Required(ErrorMessage = "Enterd By is required")]
        public string ENTERED_BY { get; set; }

    }
}
