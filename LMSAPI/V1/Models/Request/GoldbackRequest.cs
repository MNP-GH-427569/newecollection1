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
    public class GoldbackRequest
    {
        public string Loan_Id { get; set; }

    }

    public class InstallmentGBMakerGetRequest
    {
        public string Loan_Id { get; set; }

    }

    public class GoldTractorRequest
    {

        public string Loan_Id { get; set; }
        public string CUSTOMER_ID { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public string LOAN_DATE { get; set; }
        public string LOAN_AMOUNT { get; set; }
        public string NO_OF_INSTALLMENTS_PAID { get; set; }
        public decimal CURRENT_DUE { get; set; }
        public string Duedate { get; set; }
        public string REPAYMENT_FREQUENCY { get; set; }
        public string INSTALLMENT_AMOUNT { get; set; }
        public string PRODUCT_NAME { get; set; }
        public string SCHEME_NAME { get; set; }
        public string MMR_AMOUNT { get; set; }
        public string emi_type { get; set; }
        public string effective_date { get; set; }
        public string TREATMENT_DETAILS { get; set; }
        public string ADDITIONAL_CHARGES { get; set; }
        public string REASON { get; set; }
        public string REMARKS { get; set; }
        public string TRANSACTION_DATE { get; set; }
        public string APPROVAL_ATTACHMENT { get; set; }
        public string requested_by { get; set; }

    }




    public class GoldTractorRequestt
    {
        public string Loan_Id { get; set; }
        public string CUSTOMER_ID { get; set; }

        public string CUSTOMER_NAME { get; set; }

        public string LOAN_DATE { get; set; }
        public string LOAN_AMOUNT { get; set; }

        public string NO_OF_INSTALLMENTS_PAID { get; set; }
        public string CURRENT_DUE { get; set; }
        public string Duedate { get; set; }
        public string REPAYMENT_FREQUENCY { get; set; }
        public string INSTALLMENT_AMOUNT { get; set; }
        public string PRODUCT_NAME { get; set; }
        public string SCHEME_NAME { get; set; }
        public string MMR_AMOUNT { get; set; }
        public string emi_type { get; set; }
        public string effective_date { get; set; }

        public string TREATMENT_DETAILS { get; set; }

        public string ADDITIONAL_CHARGES { get; set; }

        public string REASON { get; set; }

        public string REMARKS { get; set; }

        public string TRANSACTION_DATE { get; set; }

        public string APPROVAL_ATTACHMENT { get; set; }
        public string requested_by { get; set; }
        public string approved_by { get; set; }

        public string approved_reject_remarks { get; set; }

        public string RESCHEDULE_ID { get; set; }



    }


    public class GoldTractorRepaymentRequestt
    {


        public string Loan_Id { get; set; }
    }




    public class RepayGrequest
    {


        public string Loan_Id { get; set; }
    }


    public class InstallmentRequest
    {

        public string installment_purpose { get; set; }
        [Required(ErrorMessage = "Customer ID is required")]
        [StringLength(30, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        [Required(ErrorMessage = "Loan ID is required")]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


        //[Required(ErrorMessage = "Collection Amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Collection Amount")]
        //[JsonProperty("CollectionAmt")]
        //public decimal COLLECTION_AMT { get; set; }

        //[Required(ErrorMessage = "Payment details is required")]
        //[StringLength(4000, ErrorMessage = Invalid.validName)]
        //[JsonProperty("PaymentDtls")]
        //public string PAYMENT_DTLS { get; set; }

        //public int flag { get; set; }
        //public decimal amount { get; set; }
    }




}
