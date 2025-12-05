using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Request
{
    public class InsuranceAmountRequest
    {
        public string loan_id { get; set; }
        public int product_id { get; set; }
        public string dealer_id { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }
        //public string check_sub_type { get; set; }
        //public string remarks { get; set; }

        public int flag { get; set; }

    }

    public class InsurancePayableRequest
    {
        public List<InsuranceAmountProperties2> InsuranceAmount2List { get; set; }
        public string paymode { get; set; }
        public string check_sub_type { get; set; }
        public string bank_name { get; set; }
        public string bnk_account_no { get; set; }
        public string ifsc_code { get; set; }
        public string remarks { get; set; }

        public string enter_by { get; set; }
        public string enter_date { get; set; }

        public string enter_name { get; set; }
        public string Product_ID { get; set; }
        public string check_ref_no { get; set; }

        public string status { get; set; }

        public string loan_from_date { get; set; }
        public string loan_to_date { get; set; }

    }

    public class InsuranceDropDownRequest
    {
        public string product_id { get; set; }

    }

    public class GetInsurancePayableRequest
    {
        public string loan_id { get; set; }

        public string request_id { get; set; }
        public int flag { get; set; }



    }
    public class GetInsurancePayable7Request
    {
        public string loan_id { get; set; }

        public string payment_cancel_id { get; set; }
        public int flag { get; set; }



    }

    public class DDVRequest
    {
        public string loan_id { get; set; }

        // public string dealer_id { get; set; }
        public int product_id { get; set; }

    }

    public class PaymentReversalRequest
    {
        public List<PaymentReversalProperties> PaymentReversalList { get; set; }



    }

    public class PaymentReversalRequest1
    {
        public List<PaymentReversal1Properties> PaymentReversal1List { get; set; }





    }

    public class DDV1Request
    {
        public int product_id { get; set; }
        public string dealer_id { get; set; }
        public string from_date { get; set; }
        public string to_date { get; set; }
    }


    public class DDV2Request
    {
        public int product_id { get; set; }
        public string request_id { get; set; }
    }


    public class DDV3Request
    {
        public int product_id { get; set; }
        public string request_id { get; set; }
        public string loan_id { get; set; }

        public int flag { get; set; }

    }

    public class PaymentCancelRequest
    {
        public List<PaymentCancelProperties> CancelList { get; set; }



    }


    public class GetPaymentCancelRequest
    {
        public string loan_id { get; set; }
        public string payment_cancel_id { get; set; }

        public int flag { get; set; }

    }

    public class GetPaymentCancel1Request
    {
        public string loan_id { get; set; }
        public string payment_cancel_id { get; set; }

       // public int flag { get; set; }

    }

    public class PaymentCancelSearchRequest
    {
        public string loan_id { get; set; }

        public string payment_cancel_id { get; set; }
        public int flag { get; set; }


    }

    public class PaymentCancelReasonRequest
    {

    }
    public class DatewisereportRequest
    {
        public string from_date { get; set; }
        public string to_date { get; set; }

    }


    public class ProductsRequest
    {
      //  public string product_id { get; set; }


    }

    public class BankdetailsRequest
    {


    }
}

