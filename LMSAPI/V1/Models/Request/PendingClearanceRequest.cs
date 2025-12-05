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
    public class PendingClearanceRequest
    {
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
       
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        
        [JsonProperty("ProductID")]
        public int Product_ID { get; set; }

        [JsonProperty("LoanID")]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        public string LOAN_ID { get; set; }

        [JsonProperty("ReceiptDate")]
        public DateTime RECEIPT_DATE { get; set; }

        [JsonProperty("PaymentModeID")]
       
        public int PAYMENT_MODE_ID { get; set; }

        [JsonProperty("SearchType")]
        public string SEARCH_TYPE { get; set; }
        [JsonProperty("SearchData")]
        public string SEARCH_DATA { get; set; }

    }
}
