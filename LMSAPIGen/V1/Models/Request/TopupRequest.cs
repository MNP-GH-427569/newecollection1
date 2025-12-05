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
    public class TopupRequest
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

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [RegularExpression(Constants.Strings.nameFormat, ErrorMessage = "Please use valid loan no")]
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

       

        [Required(ErrorMessage = "Settlement value is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid settlement value")]
        [JsonProperty("settlementValue")]
        public decimal SETTLEMENT_VALUE { get; set; }


        [Required(ErrorMessage = "Topup Amount is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid Topup Amount")]
        [JsonProperty("TopupAmount")]
        public decimal TOP_UP_AMOUNT { get; set; }


        [Required(ErrorMessage = "Instrument type is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid instrument type")]
        [JsonProperty("instrumentType")]
        public int INSTRUMENT_TYPE { get; set; }


        [Required(ErrorMessage = "Ledger is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid ledger")]
        [JsonProperty("ledger")]
        public int LEDGER { get; set; }


        [Required(ErrorMessage = "Sub ledger is required")]
        [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid sub ledger")]
        [JsonProperty("subLedger")]
        public int SUB_LEDGER { get; set; }

        [JsonProperty("instrumentDate")]
        public string INSTRUMENT_DATE { get; set; }

        [Required(ErrorMessage = "Instrument reference is required")]
        [RegularExpression(Constants.Strings.nameFormat, ErrorMessage = "Please use valid instrument reference")]
        [JsonProperty("instrumentReference")]
        public string INSTRUMENT_REFERENCE { get; set; }

     
        [Required(ErrorMessage = "Payment details is required")]
        [JsonProperty("PaymentDetails")]
        public string PAYMENT_DETAILS { get; set; }
       
        [Required(ErrorMessage = "User Id is required")]
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }
        #endregion

    }
}
