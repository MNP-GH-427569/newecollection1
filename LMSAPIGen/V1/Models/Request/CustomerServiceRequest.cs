using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Request
{
    public class CustomerServiceRequest
    {
        [JsonProperty("SearchType")]
        public string SEARCH_TYPE { get; set; }
        [JsonProperty("SearchData")]
        public string SEARCH_DATA { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]

        [JsonProperty("ProductID")]
        public string PRODUCT_ID { get; set; }

        [JsonProperty("FunctionID")]
        public string FUNCTION_ID { get; set; }

        [JsonProperty("CUSTOMER_TYPE")]
        public string CUSTOMER_TYPE { get; set; }


        [JsonProperty("APPLICANT_TYPE")]
        public string APPLICANT_TYPE { get; set; }
    }

    public class CustomerAddressDetailsRequest
    {

        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }
    }

    public class GetCustomerUpdatedDetailsRequest
    {
        [Required(ErrorMessage = "CUST_ID Required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

    }


    public class GetCustomerDetailsRequest
    {
        [Required(ErrorMessage = "CUST_ID is required")]

        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }
    }

    public class CustomerAddressUpdateAuthorRequest
    {
        [Required(ErrorMessage = "CUST_ID is required")]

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



        [JsonProperty("DISTRICT_ID")]
        public int DISTRICT_ID { get; set; }


        [JsonProperty("STATE_ID")]
        public int STATE_ID { get; set; }

        [JsonProperty("PINCODE")]
        public int PINCODE { get; set; }

        [JsonProperty("flag")]
        public string Flag { get; set; }


        [JsonProperty("AUTHORIZED_BY")]
        public string AUTHORIZED_BY { get; set; }
    }

    public class GetCustomerAddressUpdateRequest
    {
        [Required(ErrorMessage = "CUST_ID Required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }
    }

    public class CustomerAddressUpdateRequest
    {
        [Required(ErrorMessage = "CUST_ID is required")]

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



        [JsonProperty("DISTRICT_ID")]
        public int DISTRICT_ID { get; set; }

        [JsonProperty("ENTER_BY")]
        public string ENTER_BY { get; set; }

        [JsonProperty("STATE_ID")]
        public int STATE_ID { get; set; }

        [JsonProperty("PINCODE")]
        public int PINCODE { get; set; }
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

    public class CustomerServiceUpdateRequest
    {
        [Required(ErrorMessage = "CUST_ID required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("First_Name")]
        public string First_Name { get; set; }

        [JsonProperty("Last_Name")]
        public string Last_Name { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }


        [JsonProperty("ENTER_BY")]
        public string ENTER_BY { get; set; }



    }

    public class CustomerServiceUpdateAuthorRequest
    {
        [Required(ErrorMessage = "CUST_ID is required")]

        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("First_Name")]
        public string First_Name { get; set; }

        [JsonProperty("Last_Name")]
        public string Last_Name { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }


        [JsonProperty("Flag")]
        public string Flag { get; set; }

        [JsonProperty("Authorized_by")]
        public string Authorized_by { get; set; }




    }


    public class CommunicationUpdateMakerRequest
    {
        [Required(ErrorMessage = "CUST_ID required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("PRIMARY_EMAIL_ID")]
        public string PRIMARY_EMAIL_ID { get; set; }

        [JsonProperty("ALTERNATE_PHONE")]
        public string ALTERNATE_PHONE { get; set; }

        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }


        [JsonProperty("ENTER_BY")]
        public string ENTER_BY { get; set; }
    }


    public class GetCommunicationUpdateRequest
    {
        [Required(ErrorMessage = "CUST_ID Required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }
    }


    public class CustomerServiceCommunicationUpdateAuthorRequest
    {
        [Required(ErrorMessage = "CUST_ID required")]
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }

        [JsonProperty("PRIMARY_EMAIL_ID")]
        public string PRIMARY_EMAIL_ID { get; set; }

        [JsonProperty("ALTERNATE_PHONE")]
        public string ALTERNATE_PHONE { get; set; }

        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }


        [JsonProperty("Flag")]
        public string flag { get; set; }

        [JsonProperty("COM_AUTHORIZED_BY")]
        public string COM_AUTHORIZED_BY { get; set; }
    }

    public class GetCommunicationBlk_UnblkRequest
    {
        [Required(ErrorMessage = "LOAN_ID required")]
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }


    }

    public class CommunicationBlkUnblkAuthorRequest
    {
        [Required(ErrorMessage = "LOAN_ID required")]
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CUSTOMER_NAME")]
        public string CUSTOMER_NAME { get; set; }

        [JsonProperty("ACTION")]
        public string ACTION { get; set; }

        [JsonProperty("COMMUNICATION_TYPE")]
        public string COMMUNICATION_TYPE { get; set; }

        [JsonProperty("REASON")]
        public string REASON { get; set; }

        [JsonProperty("REMARKS")]
        public string REMARKS { get; set; }

        [JsonProperty("flag")]
        public string flag { get; set; }

        [JsonProperty("AUTHORIZED_BY")]
        public string AUTHORIZED_BY { get; set; }






    }

    public class CommunicationBlkUnblkRequest
    {
        [Required(ErrorMessage = "LOAN_ID required")]
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CUSTOMER_NAME")]
        public string CUSTOMER_NAME { get; set; }

        [JsonProperty("ACTION")]
        public string ACTION { get; set; }

        [JsonProperty("COMMUNICATION_TYPE")]
        public string COMMUNICATION_TYPE { get; set; }

        [JsonProperty("REASON")]
        public string REASON { get; set; }

        [JsonProperty("REMARKS")]
        public string REMARKS { get; set; }

        [JsonProperty("ENTERED_BY")]
        public string ENTERED_BY { get; set; }



    }
    public class GetInstChargeDetailsRequest
    {
        public string Loan_Id { get; set; }
        public string Flag { get; set; }
        public string Flag2 { get; set; }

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
    public class customerModifyRequest
    {
        public string LOAN_ID { get; set; }
        public string SRCHMOBILENO { get; set; }

    }
    public class CustomerUpdateingRequest
    {
        public string MODIFIED_BY { get; set; }
        public string LOAN_ID { get; set; }


    }
}
