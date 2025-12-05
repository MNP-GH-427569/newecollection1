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
    public class CustomerServiceRequest
    {
        [JsonProperty("SearchType")]
        public string SEARCH_TYPE { get; set; }
        [JsonProperty("SearchData")]
        public string SEARCH_DATA { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]

        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        [JsonProperty("FunctionID")]
        public int FUNCTION_ID { get; set; }

        [JsonProperty("CUSTOMER_TYPE")]
        public string CUSTOMER_TYPE { get; set; }


        [JsonProperty("APPLICANT_TYPE")]
        public string APPLICANT_TYPE { get; set; }
    }

    public class CustomerAddressDetailsRequest
    {
        [Required(ErrorMessage = "Loan_id is required")]
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }
    }


    public class SOALoanDetailsRequest
    {
        [Required(ErrorMessage = "loan_id Required")]
        [JsonProperty("loan_id")]
        public string loan_id { get; set; }

    }

    public class SendMailRequest
    {
        [Required(ErrorMessage = "loan_id Required")]
        [JsonProperty("loan_id")]
        public string loan_id { get; set; }
        public string mailto { get; set; }
        public string subject { get; set; }
        public string maildata { get; set; }
        public string file { get; set; }


    }


    public class GetCustomerDetailsRequest
    {
        [Required(ErrorMessage = "Customer_id is required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }
    }

    public class GetInstChargeDetailsRequest
    {
        public string Loan_Id { get; set; }
        public int Flag { get; set; }
        public int Flag2 { get; set; }

    }
    public class PaymentViewerRequest
    {
        public string payment_ref_no { get; set; }
    }

    public class GetBlkUnblkReportRequest
    {
        public string from_date { get; set; }
        public string to_date { get; set; }
        public string action { get; set; }
        public string COM_BLK_UNBLK_STATUS { get; set; }




    }
    public class GetAllStatusRequest
    {
        [Required(ErrorMessage = "Customer_id is required")]
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }


        [Required(ErrorMessage = "Customer_id is required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        public string flag { get; set; }

    }


    public class CustomerAddressUpdateRequest
    {
        [Required(ErrorMessage = "Customer_id is required")]

        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("ALTERNATE_PHONE")]
        public string MOBILE_PHONE { get; set; }

        [JsonProperty("COUNTRY")]
        public int COUNTRY { get; set; }

        [JsonProperty("ADDRESS_TYPE")]
        public int ADDRESS_TYPE { get; set; }


        [JsonProperty("HOUSE_NAME")]
        public string HOUSE_NAME { get; set; }

        [JsonProperty("ADDRESS_LINE_2")]
        public string ADDRESS_LINE_2 { get; set; }

        [JsonProperty("ADDRESS_LINE_3")]
        public string ADDRESS_LINE_3 { get; set; }

        [JsonProperty("ENTER_BY")]
        public string ENTER_BY { get; set; }

        [JsonProperty("DISTRICT_ID")]
        public int DISTRICT_ID { get; set; }


        [JsonProperty("STATE_ID")]
        public int STATE_ID { get; set; }

        [JsonProperty("PINCODE")]
        public int PINCODE { get; set; }
    }

    public class CustomerAddressUpdateAuthorRequest
    {
        [Required(ErrorMessage = "Customer_id is required")]

        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("ALTERNATE_PHONE")]
        public string MOBILE_PHONE { get; set; }

        [JsonProperty("COUNTRY")]
        public int COUNTRY { get; set; }

        [JsonProperty("ADDRESS_TYPE")]
        public int ADDRESS_TYPE { get; set; }


        [JsonProperty("HOUSE_NAME")]
        public string HOUSE_NAME { get; set; }

        [JsonProperty("ADDRESS_LINE_2")]
        public string ADDRESS_LINE_2 { get; set; }

        [JsonProperty("ADDRESS_LINE_3")]
        public string ADDRESS_LINE_3 { get; set; }


        [JsonProperty("AUTHORIZED_BY")]
        public string AUTHORIZED_BY { get; set; }

        


        [JsonProperty("DISTRICT_ID")]
        public int DISTRICT_ID { get; set; }


        [JsonProperty("STATE_ID")]
        public int STATE_ID { get; set; }

        [JsonProperty("PINCODE")]
        public int PINCODE { get; set; }

        [JsonProperty("flag")]
        public string Flag { get; set; }
    }
    public class customerModifyRequest
    {
        public string LOAN_ID { get; set; }
        public string SRCHMOBILENO { get; set; }

    }
    public class CustomerUpdateingRequest
    {
        public string MODIFIED_BY { get; set; }
        public string LOAN_ID { get; set; }

        public int stus { get; set; }


    }

    public class FirstCutSumparkRequest
    {
        public string user_id { get; set; }
        public string user_name { get; set; }

        public string loan_id { get; set; }

        public string customer_name { get; set; }
        public string customer_id { get; set; }

        public string proposal_status { get; set; }


    }
}
