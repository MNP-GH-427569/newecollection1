using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Resources;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace ECOLLECTION.V1.Models.Request
{

    public class ECollectionRequest
    {
        public string loan_id { get; set; }


    }



    public class PostCollectionRequest
    {
        public string receipt_date { get; set; }

        public string loan_id { get; set; }

        public string collection_amount { get; set; }

        public string customer_name { get; set; }

        public string trans_id { get; set; }

    }

    public class InsertCollectionRequest
    {
        public string loan_id { get; set; }
        public string Remitter_acc_no { get; set; }
        public string Remitter_acc_name { get; set; }
        public string ifsc_code { get; set; }
        public string utr { get; set; }
        public decimal txn_amnt { get; set; }
        public string req_dt_time { get; set; }
        public string pmode { get; set; }
        public string tran_id { get; set; }
        public string receipt_no { get; set; }
    }
    public class EasyPayRequest
    {
        public string loan_id { get; set; }

    }





    public class LogRequest
    {
        public string loan_id { get; set; }

        public string receipt_date { get; set; }

        public string collection_amount { get; set; }

        public string customer_name { get; set; }

        public string trans_id { get; set; }
        public string PAYMENT_DTLS { get; set; }
        public string status { get; set; }



    }


    public class Post1Request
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

    public class Post2Request
    {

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
    public class ReinitiateRequest
    {

    }
}
