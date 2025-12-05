using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace ECOLLECTIONPUBLIC.V1.Models.Request
{
    public class CollectionRequest
    {
       
        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(30, ErrorMessage = Invalid.validName)]
        //[JsonProperty("CustID")]
        //public string CUST_ID { get; set; }

        [Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Strings.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public string loan_id { get; set; }
        public string Remitter_acc_no { get; set; }
        public string Remitter_acc_name { get; set; }
        public string ifsc_code { get; set; }
        public string UTR { get; set; }
        //[Required(ErrorMessage = "Collection Amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Collection Amount")]
        //[JsonProperty("CollectionAmt")]
        public string Txn_amnt { get; set; }
        public string Req_dt_time { get; set; }
        public string Pmode { get; set; }
        public string Tran_id { get; set; }
        public string receipt_no { get; set; }

        //[Required(ErrorMessage = "Payment details is required")]
        ////[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Payment details")]
        //[StringLength(4000, ErrorMessage = Invalid.validName)]
        //[JsonProperty("PaymentDtls")]
        //public string PAYMENT_DTLS { get; set; }


        //[JsonProperty("Flag")]
        //public string Flag { get; set; }
    }



    public class CollectionRequest2
    {
        #region Declaration
       
        [JsonProperty("CustID")]
        public string customer_id { get; set; }
       

        [Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Strings.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


        [Required(ErrorMessage = "Collection Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Collection Amount")]
        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }

        [Required(ErrorMessage = "Payment details is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Payment details")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }
       



        [JsonProperty("Flag")]
        public string Flag { get; set; }

        #endregion
    }

}



